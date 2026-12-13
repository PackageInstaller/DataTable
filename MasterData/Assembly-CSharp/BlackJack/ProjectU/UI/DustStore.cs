using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DustStore : UIControllerBase
{
	public ConfigDataCardPoolInfo m_curPool;

	public Action onClose;

	public UIItemList<DustGoodsItem> m_goodsItems = new UIItemList<DustGoodsItem>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBack;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClose;

	[AutoBind("./Detail/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtDes;

	[AutoBind("./Detail/ShiZhiJing/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtValue;

	[AutoBind("./Detail/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	[AutoBind("./Detail/ItemGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemProtype;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnBack.onClick.AddListener(OnClose);
		m_btnClose.onClick.AddListener(OnClose);
		m_goodsItems.Create(m_itemRoot, m_itemRoot.transform, m_itemProtype, 5);
	}

	public void Show(ConfigDataCardPoolInfo _1)
	{
		m_uiState.SetToUIStateExtra("Show");
		m_curPool = _1;
		UpdateView();
	}

	public void OnClose()
	{
		m_uiState.SetToUIStateExtra("Close");
		if (onClose != null)
		{
			onClose();
		}
	}

	public void UpdateView()
	{
		m_goodsItems.ClearItem();
		int num = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().GamePlayer._0024BaD(m_curPool.ID);
		m_txtValue.text = num.ToString();
		foreach (ConfigDataSelectTimesExchangeInfo exchangeData in m_curPool.ExchangeDataList)
		{
			DustGoodsItem dustGoodsItem = m_goodsItems.CreateItem();
			dustGoodsItem.Show(exchangeData, num);
			dustGoodsItem.onExchange = OnExchangeAck;
		}
	}

	public void OnExchangeAck()
	{
		UpdateView();
	}
}
