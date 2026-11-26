using Lens.Gameplay.Managers;

namespace Azur.Gameplay.UI;

public class GamepadConfigRule
{
	public bool HandleSpecialPageVirtualCursor(out bool virtualResult)
	{
		Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
		virtualResult = topPage != null;
		if (topPage != null)
		{
			GamepadPageConfig config = UIManager.gamepadConfigMap.GetConfig(topPage.name);
			if (config.IsValid())
			{
				virtualResult = config.enableVirtualCursor;
			}
			if (topPage.name == "pageFormationMain" && LuaShitManager.FormationManager.DoFunc<int>("getEditStatus") == 3)
			{
				virtualResult = false;
			}
			if (topPage.name == "pagePhoto" || topPage.name == "pageSituation" || topPage.name == "pageStandeeShoot")
			{
				bool flag = LuaShitManager.PhotoManager.DoFunc<bool>("isPhotoCursorEnabled");
				virtualResult = flag;
			}
			if (topPage.name == "PageHomeDormRoleInteraction")
			{
				return false;
			}
			if (topPage.name == "PageHomeDormRoleWipePlay")
			{
				return false;
			}
			if (topPage.name == "PageHomeDormQte")
			{
				return false;
			}
		}
		Page topPage2 = UIManager.GetTopPage(EUIGroup.Freedom);
		if (topPage2 != null && !UIManager.gamepadConfigMap.IsIgnorePage(topPage2.name))
		{
			GamepadPageConfig config2 = UIManager.gamepadConfigMap.GetConfig(topPage2.name);
			if (config2.IsValid())
			{
				virtualResult = config2.enableVirtualCursor;
			}
		}
		return true;
	}

	public bool IsWebViewPageShowed()
	{
		if (!UIManager.IsPageShowed("pageCommonWeb"))
		{
			return UIManager.IsPageShowed("pageFullScreenWeb");
		}
		return true;
	}
}
