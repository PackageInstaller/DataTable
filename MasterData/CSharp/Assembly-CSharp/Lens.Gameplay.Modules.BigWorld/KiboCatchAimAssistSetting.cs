using Lens.Framework.Managers;
using Lens.Gameplay.Setting;

namespace Lens.Gameplay.Modules.BigWorld;

public static class KiboCatchAimAssistSetting
{
	public static void Refresh()
	{
		if (!GameSettingManager.GetSettingValue(SettingType.KiboCatchAimAssist, defaultValue: false))
		{
			BattleConfigManager.DisableKiboCatchAimAssist();
			return;
		}
		EAimAssistStrength settingValue = (EAimAssistStrength)GameSettingManager.GetSettingValue(SettingType.KiboCatchAimAssistStrength, 2);
		if (!BattleConfigManager.ApplyKiboCatchAimAssistPreset(GetCurrentPlatform(), settingValue))
		{
			BattleConfigManager.DisableKiboCatchAimAssist();
		}
	}

	private static EAimAssistPlatform GetCurrentPlatform()
	{
		if (InputManager.IsEnableGamePad)
		{
			return EAimAssistPlatform.Gamepad;
		}
		if (!AppConfigManager.IsPcPlatform)
		{
			return EAimAssistPlatform.Mobile;
		}
		return EAimAssistPlatform.PC;
	}
}
