using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class TurnTableUtil
{
	public static string GetPanelResPath(ILBOperationalActivityBase p1)
	{
		string result = OperateActivityUITask.PrefabFolderPath + "WishPanel.prefab";
		if (p1 != null && p1._0024fke() == OperationalActivityType.OperationalActivityType_FateTurntableActivity && p1._0024Fke() != null && p1._0024Fke().OperationalActivityParms.Count > 0)
		{
			if (p1._0024Fke().OperationalActivityParms.get_Item(0).P2 == 1)
			{
				return OperateActivityUITask.PrefabFolderPath + "CatWishPanel.prefab";
			}
			return result;
		}
		return result;
	}

	public static void OpenTurnTablePanel(ILBOperationalActivityBase p1, UIIntent p2 = null)
	{
		if (p1 != null && p1._0024fke() == OperationalActivityType.OperationalActivityType_FateTurntableActivity && p1._0024Fke() != null && p1._0024Fke().OperationalActivityParms.Count > 0)
		{
			if (p1._0024Fke().OperationalActivityParms.get_Item(0).P2 == 1)
			{
				TurnTableOB1UITask.StartTask(p1._0024Eke(), p2);
			}
			else
			{
				TurnTableOB0UITask.StartTask(p1._0024Eke(), p2);
			}
		}
	}
}
