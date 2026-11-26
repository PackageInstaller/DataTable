using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Setting;

public class SettingItem_TextureQuality : SettingItemOptionInt, IDeviceLoadSettings
{
	private const int Memery = 16384;

	private const int GraphicsMemory = 8192;

	public override void ApplyCommon()
	{
		DeviceGradingManager.SetQualityValue("TextureQuality", value.ToString());
	}

	public string GetQualityString(int value)
	{
		return value.ToString();
	}

	public override int GetDefaultValue()
	{
		int systemMemorySize = SystemInfo.systemMemorySize;
		int graphicsMemorySize = SystemInfo.graphicsMemorySize;
		if (systemMemorySize <= 16384 || graphicsMemorySize <= 8192)
		{
			return 1;
		}
		return 2;
	}

	public override void SetValueByPage(int v)
	{
		base.SetValueByPage(v);
		GameSettingManager.RefreshUI(SettingType.GraphicsMemory);
	}
}
