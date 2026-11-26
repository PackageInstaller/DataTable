using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Setting;

public class SettingItem_KiboCatchAimAssistStrength : SettingItemOptionInt
{
	private const string KEY_DEFAULT_STRENGTH_PC = "PC_AIMASSIST_DEFAULT_STRENGTH";

	private const string KEY_DEFAULT_STRENGTH_MOBILE = "MOBILE_AIMASSIST_DEFAULT_STRENGTH";

	public override void ApplyCommon()
	{
		KiboCatchAimAssistSetting.Refresh();
	}

	public override bool GetIsBlock()
	{
		return !GameSettingManager.GetSettingValue(SettingType.KiboCatchAimAssist, defaultValue: false);
	}

	public override int GetDefaultValue()
	{
		TDGame data = TDGameTable.GetData(AppConfigManager.IsMobilePlatform ? "MOBILE_AIMASSIST_DEFAULT_STRENGTH" : "PC_AIMASSIST_DEFAULT_STRENGTH");
		if (data != null)
		{
			return data.intVal;
		}
		return base.GetDefaultValue();
	}
}
