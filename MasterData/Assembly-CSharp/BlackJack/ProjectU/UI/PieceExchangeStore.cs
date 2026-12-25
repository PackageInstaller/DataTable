using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PieceExchangeStore : UIControllerBase
{
	public ConfigDataCardPoolInfo m_curPool;

	public Action onClose;

	public UIItemList<ExchangePiecesItem> m_goodsItems = new UIItemList<ExchangePiecesItem>();

	private List<(List<ItemInfo> before, List<ItemInfo> after, int cfgId, bool isNew)> m_exchangeItems;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBack;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClose;

	[AutoBind("./Detail/CurrencyGroup/NumText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtExhcangeItem1Num;

	[AutoBind("./Detail/CurrencyGroup/NumText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtExhcangeItemNum;

	[AutoBind("./Detail/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	[AutoBind("./Detail/ScrollView/Viewport/Content/DetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemProtype;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnBack.onClick.AddListener(OnClose);
		m_btnClose.onClick.AddListener(OnClose);
		m_goodsItems.Create(m_itemRoot, m_itemRoot.transform, m_itemProtype, 5);
	}

	public void Show(ConfigDataCardPoolInfo p1, List<(List<ItemInfo> before, List<ItemInfo> after, int cfgId, bool isNew)> p2)
	{
		m_curPool = p1;
		m_exchangeItems = p2;
		UpdateView(p2);
	}

	public void OnClose()
	{
		if (onClose != null)
		{
			onClose();
		}
	}

	public UIProcess CreateShowUIProcess(bool p1)
	{
		if (m_uiState != null)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiState, p1 ? "Show" : "Close", p3: false, p4: true);
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
		}
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			gameObject.SetActive(value: true);
			action(obj: true);
		});
	}

	public void UpdateView(List<(List<ItemInfo> before, List<ItemInfo> after, int cfgId, bool isNew)> p1)
	{
		m_goodsItems.ClearItem();
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		int p2 = 0;
		CommonLogicUtil.ConvertDropIdToBagItemBase(m_curPool.SelectMaxStarUpCharacterExtraDropId, out var p3);
		if (p3 != null && p3.Count > 0)
		{
			p2 = playerContext.GamePlayer._0024Sud(p3.get_Item(0).m_itemId, p3.get_Item(0).m_type);
		}
		m_txtExhcangeItemNum.text = p2.ToString();
		ConfigDataConfigableConst configDataConfigableConst = ConfigDataLoader.Instance.GetConfigDataConfigableConst(668);
		if (configDataConfigableConst != null)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(configDataConfigableConst.Value, out p3);
			if (p3 != null && p3.Count > 0)
			{
				p2 = playerContext.GamePlayer._0024Sud(p3.get_Item(0).m_itemId, p3.get_Item(0).m_type);
			}
			m_txtExhcangeItem1Num.SetTextSafely(p2);
		}
		foreach (var item in p1)
		{
			ExchangePiecesItem exchangePiecesItem = m_goodsItems.CreateItem();
			exchangePiecesItem.Show(item);
			exchangePiecesItem.onExchange = OnExchangeAck;
		}
	}

	public void OnExchangeAck()
	{
		UpdateView(m_exchangeItems);
	}
}
