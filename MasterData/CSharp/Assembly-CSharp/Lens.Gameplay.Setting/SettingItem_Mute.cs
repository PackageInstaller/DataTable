using AK.Wwise;

namespace Lens.Gameplay.Setting;

public class SettingItem_Mute : SettingItemBoolean
{
	public override void ApplyCommon()
	{
		int num = ((!value) ? 100 : 0);
		AudioManager.SetRTPCValue("RTPC_System_Volume_ALL", num, 0uL);
	}

	public override void SetValueByPage(bool v)
	{
		base.SetValueByPage(v);
		GameSettingManager.RefreshUI(SettingType.Bgm);
		GameSettingManager.RefreshUI(SettingType.Se);
		GameSettingManager.RefreshUI(SettingType.Cv);
	}
}
