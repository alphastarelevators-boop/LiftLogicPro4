using DevExpress.Mvvm;
using LiftLogicPro.ViewModels.Connection;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;

namespace LiftLogicPro.ViewModels.Login
{
    public class LoginViewModel : ViewModelBase
    {
        // الخصائص
        public string UserInput { get => GetProperty(() => UserInput); set => SetProperty(() => UserInput, value); }
        public string Password { get => GetProperty(() => Password); set => SetProperty(() => Password, value); }
        public string StatusMessage { get => GetProperty(() => StatusMessage); set => SetProperty(() => StatusMessage, value); }

        // قائمة الفروع - تم التأكد من اسم الخصائص للربط مع XAML
        public ObservableCollection<BranchModel> UserBranches { get; set; } = new ObservableCollection<BranchModel>();

        // الخاصية المرتبطة بالفرع المختار
        public object SelectedBranchValue
        {
            get => GetProperty(() => SelectedBranchValue);
            set => SetProperty(() => SelectedBranchValue, value);
        }

        public DelegateCommand LoginCommand { get; set; }

        public LoginViewModel()
        {
            LoginCommand = new DelegateCommand(ExecuteLogin);
            // اختياري: يمكنك تحميل كل الفروع هنا للتجربة إذا أردت
        }

        private void ExecuteLogin()
        {
            try
            {
                // 1. قراءة الاتصال
                if (!File.Exists("connection.json")) { StatusMessage = "❌ ملف الاتصال مفقود"; return; }
                string json = File.ReadAllText("connection.json");
                var connSettings = JsonSerializer.Deserialize<ConnectionSettings>(json);
                string connectionString = $"Server={connSettings.ServerName};Database={connSettings.DatabaseName};User Id={connSettings.UserId};Password={connSettings.Password};TrustServerCertificate=True;";

                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // 2. التحقق من المستخدم
                    string userQuery = @"
                        SELECT ID, Employee_Name 
                        FROM Employees 
                        WHERE (CAST(ID AS NVARCHAR) = TRIM(@UserInput) OR User_Name = TRIM(@UserInput)) 
                        AND password = @Password AND Allow_Login = 1";

                    int loggedInUserId = 0;
                    string loggedInUserName = "";

                    using (var cmd = new SqlCommand(userQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@UserInput", UserInput ?? "");
                        cmd.Parameters.AddWithValue("@Password", Password ?? "");

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                loggedInUserId = reader.GetInt32(0);
                                loggedInUserName = reader.GetString(1);
                            }
                        }
                    }

                    if (loggedInUserId == 0)
                    {
                        StatusMessage = "❌ خطأ في اسم المستخدم أو كلمة المرور";
                        return;
                    }

                    // 3. تحميل الفروع لهذا المستخدم إذا كانت القائمة فارغة
                    if (UserBranches.Count == 0)
                    {
                        LoadBranches(connection, loggedInUserId);

                        if (UserBranches.Count > 0)
                        {
                            StatusMessage = "✅ اختر الفرع الآن من القائمة.";
                            // لفتح القائمة تلقائياً للمستخدم (اختياري)
                        }
                        else
                        {
                            StatusMessage = "⚠️ لا توجد فروع مرتبطة بهذا المستخدم في جدول Branch_User";
                        }
                        return;
                    }

                    // 4. التحقق من اختيار الفرع
                    if (SelectedBranchValue == null)
                    {
                        StatusMessage = "⚠️ يجب اختيار فرع للدخول";
                        return;
                    }

                    // 5. حفظ الجلسة والانتقال
                    int branchId = (int)SelectedBranchValue;
                    AppSession.UserID = loggedInUserId;
                    AppSession.UserName = loggedInUserName;
                    AppSession.BranchID = branchId;
                    AppSession.BranchName = UserBranches.FirstOrDefault(b => b.ID == branchId)?.BranchName;

                    OpenMainWindow();
                }
            }
            catch (Exception ex)
            {
                StatusMessage = "❌ خطأ تقني: " + ex.Message;
            }
        }

        private void LoadBranches(SqlConnection conn, int userId)
        {
            UserBranches.Clear();
            string query = @"
                SELECT B.ID, B.Branch 
                FROM Branches B
                INNER JOIN Branch_User BU ON B.ID = BU.BranchToUser
                WHERE BU.User_cod = @UserId";

            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        UserBranches.Add(new BranchModel
                        {
                            ID = reader.GetInt32(0),
                            BranchName = reader.GetString(1)
                        });
                    }
                }
            }
            // إخطار الواجهة بتحديث القائمة
            RaisePropertyChanged(() => UserBranches);
        }

        private void OpenMainWindow()
        {
            Application.Current.Dispatcher.Invoke(() => {
                var main = new Views.Main.MainWindow();
                main.Show();
                // إغلاق نافذة تسجيل الدخول
                Window loginWin = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w is Views.Login.LoginView);
                loginWin?.Close();
            });
        }
    }

    public class BranchModel
    {
        public int ID { get; set; }
        public string BranchName { get; set; }
    }
}