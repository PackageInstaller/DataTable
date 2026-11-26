using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Setting;

public class SettingItem_KiboCatchAimAssist : SettingItemBoolean
{
	private const string KEY_DEFAULT_OPEN_PC = "PC_AIMASSIST_DEFAULT_OPEN";

	private const string KEY_DEFAULT_OPEN_MOBILE = "MOBILE_AIMASSIST_DEFAULT_OPEN";

	public override void ApplyCommon()
	{
		KiboCatchAimAssistSetting.Refresh();
	}

	public override void SetValueByPage(bool v)
	{
		base.SetValueByPage(v);
		GameSettingManager.RefreshUI(SettingType.KiboCatchAimAssistStrength);
	}

	public override bool GetDefaultValue()
	{
		TDGame data = TDGameTable.GetData(AppConfigManager.IsMobilePlatform ? "MOBILE_AIMASSIST_DEFAULT_OPEN" : "PC_AIMASSIST_DEFAULT_OPEN");
		if (data != null)
		{
			return data.boolVal;
		}
		return base.GetDefaultValue();
	}
}
