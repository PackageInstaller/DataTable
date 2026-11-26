using Lens.Framework.Managers;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Setting;

public class SettingItem_GIQuality : SettingItemOptionInt, IDeviceLoadSettings
{
	public override void ApplyCommon()
	{
		string qualityString = GetQualityString(value);
		if (!string.IsNullOrEmpty(qualityString))
		{
			if (qualityString.Equals("0"))
			{
				AzurPipelineQualityIDs.GI.ChangeQuality(EAzurQuality.Disabled);
			}
			else
			{
				DeviceQualityValueHandler.SetAgentLevel(AzurPipelineQualityIDs.GI, qualityString);
			}
		}
	}

	public string GetQualityString(int value)
	{
		string result = string.Empty;
		switch (value)
		{
		case 1:
			result = "0";
			break;
		case 2:
			result = "1";
			break;
		case 3:
			result = "2";
			break;
		case 4:
			result = "3";
			break;
		case 5:
			result = "4";
			break;
		}
		return result;
	}
}
