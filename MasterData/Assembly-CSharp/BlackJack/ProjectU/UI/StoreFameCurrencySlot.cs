using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class StoreFameCurrencySlot : UIControllerBase, IPointerClickHandler, IEventSystemHandler
{
	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtValue;

	public void Show()
	{
		this.SetActiveSafely(p2: true);
		Refresh();
	}

	public void Refresh()
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		HomeBuilding homeBuilding = gamePlayer._0024bce<HomeBuilding>(HomeBuildingType.HomeBuildingType_Prestige);
		int num = 0;
		if (homeBuilding != null)
		{
			foreach (RectificationParam rectificationParam in homeBuilding.GetRectificationParams())
			{
				if (rectificationParam.P1 == 34)
				{
					num = rectificationParam.P2;
					break;
				}
			}
		}
		int num2 = (int)gamePlayer._0024IKD(CurrencyType.CurrencyType_OldWorldCoin2);
		m_txtValue.text = $"{num2}/{ConfigDataCurrencyInfo.Type2Data.get_Item(CurrencyType.CurrencyType_OldWorldCoin2).GotMaxDaily + num}";
	}

	public void OnPointerClick(PointerEventData p1)
	{
		ItemGetApproachUITask.StartFromCurrency(ItemType.ItemType_Currency, 34, null);
	}
}
