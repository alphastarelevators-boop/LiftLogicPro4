using DevExpress.Mvvm;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Threading;

namespace LiftLogicPro.ViewModels.Main
{
    public class MainViewModel : ViewModelBase
    {
        // خصائص الجلسة
        public string LoggedInEmployeeName => AppSession.UserName ?? "غير معروف";
        public string SelectedBranchName => AppSession.BranchName ?? "لم يحدد";

        public string CurrentTime
        {
            get => GetProperty(() => CurrentTime);
            set => SetProperty(() => CurrentTime, value);
        }

        public double MenuWidth
        {
            get => GetProperty(() => MenuWidth);
            set => SetProperty(() => MenuWidth, value);
        }

        public Visibility TextVisibility
        {
            get => GetProperty(() => TextVisibility);
            set => SetProperty(() => TextVisibility, value);
        }

        public bool IsFlyoutOpen
        {
            get => GetProperty(() => IsFlyoutOpen);
            set => SetProperty(() => IsFlyoutOpen, value);
        }

        public string FlyoutHeader
        {
            get => GetProperty(() => FlyoutHeader);
            set => SetProperty(() => FlyoutHeader, value);
        }

        public ObservableCollection<NavMenuItem> FlyoutItems { get; set; } = new ObservableCollection<NavMenuItem>();

        public DelegateCommand ToggleMenuCommand { get; private set; }
        public DelegateCommand<string> CategoryClickCommand { get; private set; }

        public MainViewModel()
        {
            MenuWidth = 260;
            TextVisibility = Visibility.Visible;

            // تحديث الوقت
            DispatcherTimer timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            timer.Tick += (s, e) => CurrentTime = DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss tt");
            timer.Start();

            // إشعار الواجهة بالبيانات فور التشغيل لضمان ظهور الاسم والفرع
            RaisePropertiesChanged(nameof(LoggedInEmployeeName), nameof(SelectedBranchName));

            ToggleMenuCommand = new DelegateCommand(() => {
                if (MenuWidth == 260) { MenuWidth = 70; TextVisibility = Visibility.Collapsed; }
                else { MenuWidth = 260; TextVisibility = Visibility.Visible; IsFlyoutOpen = false; }
            });

            CategoryClickCommand = new DelegateCommand<string>(OnCategoryClick);
        }

        private void OnCategoryClick(string category)
        {
            if (MenuWidth > 70) return; // لا تظهر القائمة الجانبية إذا كانت القائمة كبيرة

            FlyoutHeader = category;
            FlyoutItems.Clear();

            // إضافة الأيقونات بمسار DevExpress المباشر
            if (category == "الرئيسية")
            {
                FlyoutItems.Add(new NavMenuItem { Title = "العملاء", IconPath = "pack://application:,,,/DevExpress.Images.v23.2;component/Images/Customer/Customer_16x16.png" });
                FlyoutItems.Add(new NavMenuItem { Title = "الموردين", IconPath = "pack://application:,,,/DevExpress.Images.v23.2;component/Images/Business%20Objects/BOUser_16x16.png" });
            }
            else if (category == "الحسابات")
            {
                FlyoutItems.Add(new NavMenuItem { Title = "سند قبض", IconPath = "pack://application:,,,/DevExpress.Images.v23.2;component/Images/Actions/Add_16x16.png" });
            }

            IsFlyoutOpen = true;
        }
    }

    public class NavMenuItem
    {
        public string Title { get; set; }
        public string IconPath { get; set; } // مسار الصورة المباشر
    }
}