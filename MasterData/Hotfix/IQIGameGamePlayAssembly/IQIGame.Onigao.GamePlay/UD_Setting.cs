using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_Setting : UIBaseData
{
	public UISettingTabType tabType;

	public bool showBattleButton;

	public override void OnPoolReset()
	{
		tabType = UISettingTabType.SettingGame;
		showBattleButton = false;
	}

	public static UD_Setting Create(UISettingTabType tabType)
	{
		UD_Setting uD_Setting = ClassPool<UD_Setting>.Get();
		uD_Setting.tabType = tabType;
		return uD_Setting;
	}

	public static UD_Setting CreateByBattle(UISettingTabType tabType)
	{
		UD_Setting uD_Setting = ClassPool<UD_Setting>.Get();
		uD_Setting.tabType = tabType;
		uD_Setting.showBattleButton = true;
		return uD_Setting;
	}
}
