using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class TurnTableUtil
{
	public static string GetPanelResPath(ILBOperationalActivityBase _1)
	{
		string result = OperateActivityUITask.PrefabFolderPath + "WishPanel.prefab";
		if (_1 != null && _1._0024eCe() == OperationalActivityType.OperationalActivityType_FateTurntableActivity && _1._0024ECe() != null && _1._0024ECe().OperationalActivityParms.Count > 0)
		{
			if (_1._0024ECe().OperationalActivityParms.get_Item(0).P2 == 1)
			{
				return OperateActivityUITask.PrefabFolderPath + "CatWishPanel.prefab";
			}
			return result;
		}
		return result;
	}

	public static void OpenTurnTablePanel(ILBOperationalActivityBase _1, UIIntent _1 = null)
	{
		if (_1 != null && _1._0024eCe() == OperationalActivityType.OperationalActivityType_FateTurntableActivity && _1._0024ECe() != null && _1._0024ECe().OperationalActivityParms.Count > 0)
		{
			if (_1._0024ECe().OperationalActivityParms.get_Item(0).P2 == 1)
			{
				TurnTableOB1UITask.StartTask(_1._0024DCe(), _1);
			}
			else
			{
				TurnTableOB0UITask.StartTask(_1._0024DCe(), _1);
			}
		}
	}
}
