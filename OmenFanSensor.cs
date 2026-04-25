using System;
using FanControl.Plugins;

namespace FanControl.OmenPlugin
{
    /// <summary>
    /// 风扇转速传感器。
    /// 通过 BIOS 命令 0x2D 读取指定风扇的实时转速（单位：RPM，原始值 × 100）。
    /// </summary>
    public class OmenFanSensor : IPluginSensor
    {
        private readonly int _fanIndex;

        public OmenFanSensor(int fanIndex)
        {
            _fanIndex = fanIndex;
            Value = 0f;
        }

        public string Identifier => $"Omen/FanSensor/{_fanIndex}";

        public float? Value { get; private set; }

        public string Name => $"Omen Fan {_fanIndex + 1}";

        public string Id => $"Fan_{_fanIndex}";

        /// <summary>
        /// 更新风扇转速值。
        /// 调用 BIOS 命令 0x2D 获取所有风扇转速数据，提取当前风扇的原始值并转换为 RPM。
        /// </summary>
        public void Update()
        {
            try
            {
                // 0x2D: 读取风扇转速，返回 128 字节数据，每个风扇占 1 字节（值 × 100 = RPM）
                var data = OmenBios.SendCommand(0x2D, new byte[] { 0x00, 0x00, 0x00, 0x00 }, 128);
                if (data != null && data.Length > _fanIndex)
                {
                    byte rawValue = data[_fanIndex];
                    Value = rawValue * 100f;
                    OmenPlugin.Log($"Fan{_fanIndex + 1} Raw={rawValue} Value={Value:F0} (x100)");
                }
                else
                {
                    OmenPlugin.Log($"Fan{_fanIndex + 1} No data (length={data?.Length})");
                    Value = null;
                }
            }
            catch (Exception ex)
            {
                OmenPlugin.Log($"Fan{_fanIndex + 1} Error: {ex.Message}");
                Value = null;
            }
        }
    }
}
