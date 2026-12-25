using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public static class OldWorldClassicUtil
{
	public static bool OldWorldClassicOpen
	{
		get
		{
			int p;
			return GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_OldWorldClassicTruly, out p);
		}
	}
}
