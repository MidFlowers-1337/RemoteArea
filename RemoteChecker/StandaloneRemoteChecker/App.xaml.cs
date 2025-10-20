using System.Windows;
using System;

namespace StandaloneRemoteChecker
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            // 添加全局异常处理
            this.DispatcherUnhandledException += (sender, args) =>
            {
                MessageBox.Show($"应用程序错误: {args.Exception.Message}\n\n{args.Exception.StackTrace}", 
                    "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                args.Handled = true;
            };

            base.OnStartup(e);
        }
    }
}