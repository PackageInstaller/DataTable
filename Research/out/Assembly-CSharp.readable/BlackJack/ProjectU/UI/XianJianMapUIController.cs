using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.ActivityCamp;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XianJianMapUIController : UIControllerBase
{
	private CommonCurrencyItemsUIController m_currencyCtrl;

	private Transform m_campTipObj;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./MapRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mapRoot;

	[AutoBind("./MapRoot/Margin/CampButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_campButton;

	[AutoBind("./MapRoot/PlayerCurrencyPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrencyPanel;

	[AutoBind("./MapRoot/Margin/CampButton/CampTips", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_campTipsRoot;

	public UIProcess CreateWorldShowState(WorldUIShowState p1, bool p2 = false, bool p3 = false)
	{
		string p4 = "Show";
		switch (p1)
		{
		case WorldUIShowState.WorldMap:
			p4 = "Show";
			break;
		case WorldUIShowState.WorldMapOut:
			p4 = "Show";
			break;
		case WorldUIShowState.WorldMapIn:
			p4 = "Show";
			break;
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p4, p2, p3);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
		ShowCurrencyItem();
		UpdateRedPoint();
	}

	public void UpdateRedPoint()
	{
		m_campTipObj = null;
		if (m_campTipsRoot != null)
		{
			DialogueShowTypeEnum tipType = ActivityCampMapTask.GetTipType();
			for (int i = 0; i < m_campTipsRoot.transform.childCount; i++)
			{
				m_campTipsRoot.transform.GetChild(i).SetActiveSafely(p2: false);
			}
			Transform campTipObj = null;
			switch (tipType)
			{
			case DialogueShowTypeEnum.DialogueShowTypeEnum_Master:
				campTipObj = m_campTipsRoot.transform.Find("Master");
				break;
			case DialogueShowTypeEnum.DialogueShowTypeEnum_Branch:
				campTipObj = m_campTipsRoot.transform.Find("Branch");
				break;
			case DialogueShowTypeEnum.DialogueShowTypeEnum_Think:
				campTipObj = m_campTipsRoot.transform.Find("Think");
				break;
			case DialogueShowTypeEnum.DialogueShowTypeEnum_Ask:
				campTipObj = m_campTipsRoot.transform.Find("Ask");
				break;
			case DialogueShowTypeEnum.DialogueShowTypeEnum_Chat:
				campTipObj = m_campTipsRoot.transform.Find("Chat");
				break;
			}
			m_campTipObj = campTipObj;
		}
	}

	public void OnEnterWorldUIStateEnd()
	{
		ShowCampTip();
	}

	public void ShowCampTip()
	{
		if (!(m_campTipObj != null))
		{
			return;
		}
		CommonUIStateController uiState = m_campTipObj.GetComponent<CommonUIStateController>();
		if (uiState != null)
		{
			uiState.SetToUIStateExtra("Show", p2: false, p3: true, (bool p1) =>
			{
				uiState.SetToUIStateExtra("Standby");
			});
		}
		else
		{
			m_campTipObj.SetActiveSafely(p2: true);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<CommonCurrencyItemsUIController>(m_playerCurrencyPanel.gameObject);
		m_currencyCtrl.Init(3, null);
	}

	private void ShowCurrencyItem()
	{
		List<int> list = new List<int>();
		int? recycleStoreInstanceId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(ActivityCampMapTask.CurrentActivityID());
		if (!recycleStoreInstanceId.HasValue)
		{
			Debug.LogError("ActivityCampUICtrl storeId is null !");
			return;
		}
		foreach (ExchangeItemInfo item in ConfigDataLoader.Instance.GetConfigDataStoreInfo(recycleStoreInstanceId.Value).ItemCurrencyShow)
		{
			list.Add(item.ItemId);
		}
		m_currencyCtrl.RefreshItems(list);
	}
}
