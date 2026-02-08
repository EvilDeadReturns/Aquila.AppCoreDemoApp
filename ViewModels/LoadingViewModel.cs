using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aquila.AppCore.Core;
namespace DemoApp.ViewModels
{
    public class LoadingViewModel
    {
        private readonly IPreloader _preloader;

        public string StatusText { get; set; } = "Preparing application...";

        public LoadingViewModel(IPreloader preloader)
        {
            _preloader = preloader;
        }

        public async Task StartAsync()
        {
            StatusText = "Loading billing data...";
            await _preloader.StartAsync();
        }
    }

}
