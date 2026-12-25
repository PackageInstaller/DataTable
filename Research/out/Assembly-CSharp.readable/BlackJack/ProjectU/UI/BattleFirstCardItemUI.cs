using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BattleFirstCardItemUI : UIControllerBase
{
	public int m_cardInstanceId;

	public int m_cardId;

	public int m_cardIndex;

	public SouShenCardSimpleItemUIController m_simpleItemCtrl;

	public Action<int> EventOnDetailButtonClick;

	public Action<int, int> EventOnClickInBattle;

	private static string m_res = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/CardFxLongCardUIPrefab.prefab";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./CardItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardItemDummy;

	[AutoBind("./CardItemDummy/SearchGodCardPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cardItemBtn;

	[AutoBind("./CardItemDummy/SearchGodCardPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_searchGodCardPrefab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_simpleItemCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardSimpleItemUIController>(m_searchGodCardPrefab);
		m_cardItemBtn.OnClick.AddListener(OnButtonClick);
	}

	public static GameObject GetCardGameObject()
	{
		return AssetUtility.GetAsset<GameObject>(m_res);
	}

	public void Init()
	{
		m_simpleItemCtrl.Init();
		SouShenCardSimpleItemUIController simpleItemCtrl = m_simpleItemCtrl;
		simpleItemCtrl.EventOnDetailButtonClick = (Action<int>)Delegate.Combine(simpleItemCtrl.EventOnDetailButtonClick, new Action<int>(OnDetailButtonClick));
	}

	public void UpdateItem(int p1, int p2, bool p3, int p4 = 1, bool p5 = false, bool p6 = true, int p7 = 0)
	{
		m_cardIndex = p1;
		m_cardId = p2;
		m_cardInstanceId = p7;
		int num = 0;
		if (p7 != 0)
		{
			ControllerId activeHandCardControllerId = Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId;
			BattleSouShenCard p8 = BattleStaticVar.mainBattle._0024BWC(activeHandCardControllerId, p7);
			num = BattleStaticVar.mainBattle._0024iWC(activeHandCardControllerId, p8);
		}
		else
		{
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(m_cardId);
			num = ((configDataSouShenCardInfo != null) ? (configDataSouShenCardInfo.InitCost / 100) : 0);
		}
		m_simpleItemCtrl.UpdateItem(m_cardId, p5, p6, num);
	}

	private void OnDetailButtonClick(int p1)
	{
		if (EventOnDetailButtonClick != null)
		{
			EventOnDetailButtonClick(p1);
		}
	}

	private void OnButtonClick()
	{
		if (EventOnClickInBattle != null)
		{
			EventOnClickInBattle(m_cardIndex, (m_cardInstanceId == 0) ? m_cardId : m_cardInstanceId);
		}
	}
}
