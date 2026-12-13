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

	public void UpdateItem(int _1, int _1, bool _1, int _1 = 1, bool _1 = false, bool _1 = true, int _1 = 0)
	{
		m_cardIndex = _1;
		m_cardId = _1;
		m_cardInstanceId = _1;
		int num = 0;
		if (_1 != 0)
		{
			ControllerId activeHandCardControllerId = Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId;
			BattleSouShenCard battleSouShenCard = BattleStaticVar.mainBattle._0024YQC(activeHandCardControllerId, _1);
			num = BattleStaticVar.mainBattle._0024frC(activeHandCardControllerId, battleSouShenCard);
		}
		else
		{
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(m_cardId);
			num = ((configDataSouShenCardInfo != null) ? (configDataSouShenCardInfo.InitCost / 100) : 0);
		}
		m_simpleItemCtrl.UpdateItem(m_cardId, _1, _1, num);
	}

	private void OnDetailButtonClick(int _1)
	{
		if (EventOnDetailButtonClick != null)
		{
			EventOnDetailButtonClick(_1);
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
