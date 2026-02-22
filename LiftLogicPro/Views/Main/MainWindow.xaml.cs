using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Accordion;

namespace LiftLogicPro.Views.Main
{
    public partial class MainWindow : ThemedWindow
    {
        // متغير لمتابعة حالة القائمة (مفتوحة أم مطوية)
        private bool isCollapsed = false;

        public MainWindow()
        {
            InitializeComponent();
            this.Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // 1. جلب البيانات من الجلسة (AppSession)
            txtEmployeeName.Text = AppSession.UserName ?? "مدير النظام";
            txtBranchName.Text = AppSession.BranchName ?? "الفرع الرئيسي";

            // 2. تشغيل ساعة النظام في الشريط السفلي
            DispatcherTimer timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += (s, ev) => {
                txtTime.Text = DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss tt");
            };
            timer.Start();

            // 3. تخزين أسماء المجموعات في الـ Tag لاسترجاعها عند التوسيع
            foreach (AccordionItem group in accMenu.Items)
            {
                group.Tag = group.Header;
            }
        }

        // منطق زر الطي والتوسيع
        private void BtnToggleMenu_Click(object sender, RoutedEventArgs e)
        {
            isCollapsed = !isCollapsed;

            if (isCollapsed)
            {
                // حالة الطي: عرض صغير جداً للأيقونات فقط
                colMenu.Width = new GridLength(70);
                foreach (AccordionItem group in accMenu.Items)
                {
                    group.Header = null;      // إخفاء النص (تبقى الأيقونة Glyph ظاهرة)
                    group.IsExpanded = false; // غلق أي مجموعة مفتوحة
                }
            }
            else
            {
                // حالة التوسيع: العرض الكامل مع النصوص
                colMenu.Width = new GridLength(260);
                foreach (AccordionItem group in accMenu.Items)
                {
                    group.Header = group.Tag; // استعادة النص من التاج
                }
            }
        }

        // منطق الضغط على المجموعة (يفتح القائمة المنبثقة فقط إذا كانت القائمة مطوية)
        private void Group_Click(object sender, MouseButtonEventArgs e)
        {
            if (isCollapsed && sender is AccordionItem clickedGroup)
            {
                // منع الحدث من الوصول للأكورديون (عشان ما يحاولش يفتح المجموعة داخلياً)
                e.Handled = true;

                // 1. إعداد عنوان القائمة المنبثقة
                PopupTitle.Text = clickedGroup.Tag?.ToString();
                PopupItemsPanel.Children.Clear();

                // 2. توليد أزرار العناصر الفرعية ديناميكياً
                foreach (AccordionItem child in clickedGroup.Items)
                {
                    Button btn = new Button
                    {
                        Background = Brushes.Transparent,
                        BorderThickness = new Thickness(0),
                        HorizontalContentAlignment = HorizontalAlignment.Right,
                        Padding = new Thickness(12, 10, 12, 10),
                        Cursor = Cursors.Hand,
                        Margin = new Thickness(0, 2, 0, 2)
                    };

                    // تصميم محتوى الزر (نص + أيقونة)
                    StackPanel stack = new StackPanel { Orientation = Orientation.Horizontal };

                    // إضافة النص
                    stack.Children.Add(new TextBlock
                    {
                        Text = child.Header?.ToString(),
                        VerticalAlignment = VerticalAlignment.Center,
                        FontSize = 13,
                        Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#333333"))
                    });

                    // إضافة الأيقونة الصغيرة
                    if (child.Glyph != null)
                    {
                        stack.Children.Add(new Image
                        {
                            Source = child.Glyph,
                            Width = 16,
                            Height = 16,
                            Margin = new Thickness(10, 0, 0, 0)
                        });
                    }

                    btn.Content = stack;

                    // حدث الضغط على العنصر داخل القائمة المنبثقة
                    btn.Click += (s, args) => {
                        SubMenuPopup.IsOpen = false; // إغلاق القائمة المنبثقة
                        HandleNavigation(child.Header?.ToString()); // وظيفة التنقل بين الشاشات
                    };

                    PopupItemsPanel.Children.Add(btn);
                }

                // 3. تحديد مكان الظهور بجانب المجموعة المحددة وفتحها
                SubMenuPopup.PlacementTarget = clickedGroup;
                SubMenuPopup.IsOpen = true;
            }
        }

        // وظيفة التنقل بين الشاشات (Navigation)
        private void HandleNavigation(string viewName)
        {
            // هنا ستضيف كود فتح الشاشات بناءً على الاسم
            // مثال:
            // if (viewName == "العملاء") mainFrame.Navigate(new CustomersView());

            // مؤقتاً للتأكد من العمل:
            // MessageBox.Show("جاري فتح شاشة: " + viewName);
        }
    }
}