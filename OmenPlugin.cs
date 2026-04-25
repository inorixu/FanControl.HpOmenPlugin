using FanControl.Plugins;
using System;
using System.Linq;

namespace FanControl.OmenPlugin
{
    /// <summary>
    /// FanControl 插件主入口。
    /// 负责初始化 HP Omen BIOS WMI 连接，并向 FanControl 注册风扇传感器和控制传感器。
    /// </summary>
    public class OmenPlugin : IPlugin, IDisposable
    {
        private const string LOG_FILE = "OmenPlugin.log";
        private bool _initialized;
        private bool _disposed;

        public string Name => "HP Omen";

        internal static string LogFile => System.IO.Path.Combine(System.IO.Path.GetTempPath(), LOG_FILE);

        internal static void Log(string msg)
        {
            // 默认禁用日志以提升性能。
            // 如需启用，取消下一行注释：
            // try { System.IO.File.AppendAllText(LogFile, $"[{DateTime.Now:HH:mm:ss}] {msg}\n"); } catch { }
        }

        /// <summary>
        /// 插件初始化：建立与 HP Omen BIOS WMI 的连接。
        /// </summary>
        public void Initialize()
        {
            _initialized = OmenBios.Initialize();
        }

        /// <summary>
        /// 加载传感器：查询风扇数量并向 FanControl 注册风扇转速传感器和控制传感器。
        /// </summary>
        public void Load(IPluginSensorsContainer container)
        {
            Log("Load called");
            if (!_initialized)
            {
                Log("Load - not initialized, skipping");
                return;
            }

            int fanCount = 2;
            try
            {
                var result = OmenBios.SendCommand(0x10, new byte[] { 0x00, 0x00, 0x00, 0x00 }, 4);
                if (result != null && result.Length > 0)
                    fanCount = result[0];
                Log($"GetFanCount={fanCount}");
            }
            catch (Exception ex)
            {
                Log($"GetFanCount error: {ex.Message}");
            }

            var fanSensors = Enumerable.Range(0, fanCount).Select(i => new OmenFanSensor(i)).ToArray();
            var controlSensors = Enumerable.Range(0, fanCount).Select(i => new OmenFanControlSensor(i)).ToArray();

            container.FanSensors.AddRange(fanSensors);
            container.ControlSensors.AddRange(controlSensors);
            Log($"Load - registered {fanSensors.Length} fan sensors, {controlSensors.Length} control sensors");
        }

        /// <summary>
        /// 关闭插件：释放 WMI 连接资源。
        /// </summary>
        public void Close()
        {
            if (_initialized)
            {
                OmenBios.Close();
                _initialized = false;
            }
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing) { }
                Close();
                _disposed = true;
            }
        }

        ~OmenPlugin() { Dispose(false); }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
