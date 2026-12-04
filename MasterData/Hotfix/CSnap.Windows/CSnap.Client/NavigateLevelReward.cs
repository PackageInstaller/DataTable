using CSnap.Core;

namespace CSnap.Client;

public class NavigateLevelReward : NavigateScreen
{
	public override bool DoNavigate(int navId)
	{
		if (PbConfigManager.GetTables().TbNavigate.Get(navId) != null)
		{
			UIUserInfoParamData uIUserInfoParamData = new UIUserInfoParamData();
			uIUserInfoParamData.tabIndex = 2;
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("UserInfoWindowController"))
			{
				Signals.Get<UserInfoWindowRefresh>().Dispatch(uIUserInfoParamData);
			}
			else
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("UserInfoWindowController", uIUserInfoParamData);
			}
			return true;
		}
		return false;
	}
}
