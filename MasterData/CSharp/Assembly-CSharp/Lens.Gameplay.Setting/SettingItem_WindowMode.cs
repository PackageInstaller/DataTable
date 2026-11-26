using Lens.Gameplay.Utility;

namespace Lens.Gameplay.Setting;

public class SettingItem_WindowMode : SettingItemOptionInt
{
	public override void ApplyCommon()
	{
		GameSettingManager.GetSettingData<SettingItem_Resolution>(SettingType.Resolution)?.Apply();
	}

	public override void SetValueByPage(int v)
	{
		value = v;
		SettingItem_Resolution settingData = GameSettingManager.GetSettingData<SettingItem_Resolution>(SettingType.Resolution);
		if (settingData != null)
		{
			settingData.SetValue(GameSettingManager.GetResolutionData(v));
			GameSettingManager.RefreshUI(SettingType.Resolution);
		}
		Apply();
	}

	public override void LoadSaveData(string uid)
	{
		int num = ResolutionUtility.s_windowMode + 1;
		value = num;
		InternalSave();
	}

	public override void SaveToLocal()
	{
	}
}
