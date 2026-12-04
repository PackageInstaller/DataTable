using cfg.client;

namespace CSnap.Client;

public class NavigateLink : NavigateScreen
{
	public override bool DoNavigate(int navId)
	{
		Navigate navigate = PbConfigManager.GetTables().TbNavigate.Get(navId);
		if (navigate != null)
		{
			PlatformAPI.OpenWeb(navigate.SParam1);
			return true;
		}
		return false;
	}

	public override bool DoCustomNavigate(string param1, string param2)
	{
		PlatformAPI.OpenWeb(param1);
		return true;
	}
}
