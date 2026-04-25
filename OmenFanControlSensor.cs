using System;
using FanControl.Plugins;

namespace FanControl.OmenPlugin
{
    /// <summary>
    /// 风扇控制传感器。
    /// 接收 FanControl 的 0-100% 输入，映射为 BIOS 级别 0-64，通过命令 0x2E 设置风扇转速。
    /// 每次设置前发送心跳命令（0x10）以防止 BIOS 自动切回自动模式。
    /// </summary>
    public class OmenFanControlSensor : IPluginControlSensor
    {
        private readonly int _fanIndex;
        private float? _val;
        // 静态字段保存两个风扇的目标级别，因为 0x2E 命令需要同时设置两个风扇
        private static byte _fan1Level;
        private static byte _fan2Level;

        public OmenFanControlSensor(int fanIndex)
        {
            _fanIndex = fanIndex;
            Value = 0f;
        }

        public float? Value { get; private set; }

        public string Name => $"Omen Control {_fanIndex + 1}";

        public string Id => $"Control_{_fanIndex}";

        /// <summary>
        /// 重置控制：退出手动模式，恢复为 BIOS 自动/节能模式。
        /// </summary>
        public void Reset()
        {
            try
            {
                // 0x1A: 退出手动模式，恢复为 Eco/Auto
                OmenBios.SendCommand(0x1A, new byte[] { 0xFF, 0x00 }, 0);
            }
            catch { }
        }

        /// <summary>
        /// 设置风扇转速。
        /// 1. 发送心跳（0x10）维持手动控制权限
        /// 2. 将 0-100% 映射到 0-64 BIOS 级别
        /// 3. 通过 0x2E 命令同步设置两个风扇
        /// </summary>
        /// <param name="val">FanControl 传入的目标百分比（0-100）</param>
        public void Set(float val)
        {
            // 心跳：读取风扇数量（0x10），防止 BIOS 切回自动模式
            // 注：转速读取（0x2D）已由 OmenFanSensor.Update() 周期性调用
            try { OmenBios.SendCommand(0x10, new byte[] { 0x00, 0x00, 0x00, 0x00 }, 4); } catch { }

            _val = val;
            // 将 0-100% 映射到 0-64 BIOS 级别（约 0-6400 RPM）
            byte fanLevel = (byte)Math.Round((val / 100.0) * 64.0);
            if (fanLevel > 64) fanLevel = 64;
            if (fanLevel < 0) fanLevel = 0;
            OmenPlugin.Log($"Set({_fanIndex + 1}) Input={val:F1}% → Mapped={fanLevel}/64");

            if (_fanIndex == 0)
                _fan1Level = fanLevel;
            else
                _fan2Level = fanLevel;

            try
            {
                // 0x2E: 设置风扇转速，同时设置两个风扇的级别
                OmenPlugin.Log($"Set({_fanIndex + 1}) Sending cmd=0x2E Fan1={_fan1Level} Fan2={_fan2Level}");
                OmenBios.SendCommand(0x2E, new byte[] { _fan1Level, _fan2Level }, 0);
            }
            catch (Exception ex)
            {
                OmenPlugin.Log($"Set({_fanIndex + 1}) Error: {ex.Message}");
            }
        }

        public void Update() => Value = _val;
    }
}
