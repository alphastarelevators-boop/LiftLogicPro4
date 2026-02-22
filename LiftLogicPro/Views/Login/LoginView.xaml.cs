using System.Windows;
using DevExpress.Xpf.Core;
using LiftLogicPro.ViewModels.Login; // استدعاء الـ ViewModel

namespace LiftLogicPro.Views.Login
{
    /// <summary>
    /// Interaction logic for LoginView.xaml
    /// </summary>
    public partial class LoginView : ThemedWindow
    {
        public LoginView()
        {
            InitializeComponent();

            // ربط الشاشة بالـ ViewModel الخاص بها
            // هذا السطر هو المحرك الأساسي الذي يجعل الـ ComboBox والـ Buttons تعمل
            this.DataContext = new LoginViewModel();
        }
    }
}