using CommunityToolkit.Mvvm.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using ToastFish.ViewModel;

namespace ToastFish
{
    /// <summary>
    /// App.xaml 的交互逻辑
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            // 配置依赖注入服务
            Ioc.Default.ConfigureServices(
                new ServiceCollection()
                    // 注册您的 Model 为单例服务（整个应用生命周期只创建一个实例）
                    .AddSingleton<ToastFishModel>()
                    .BuildServiceProvider());
        }
    }
}
