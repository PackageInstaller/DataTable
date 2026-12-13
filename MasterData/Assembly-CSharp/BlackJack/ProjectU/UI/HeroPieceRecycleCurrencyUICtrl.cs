using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HeroPieceRecycleCurrencyUICtrl : UIControllerBase
{
	private GameObjectPool<HeroPieceItemUICtrl> m_heroPiecePool = new GameObjectPool<HeroPieceItemUICtrl>();

	private List<BagItem> m_bagPieceItem = new List<BagItem>();

	private HeroPieceItemUICtrl m_chooseItemCtrl;

	private int m_exchangeCount;

	private readonly int EXCHANGE_BATCH_COUNT = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DustOfTimeCurrencyExchangeBatchCount);

	private readonly int MIN_CHOOSE_PIECE_COUNT = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DustOfTimeCurrencyExchangeBatchCount);

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind("./Detail/ShiZhiChenState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_modState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBack;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClose;

	[AutoBind("./Detail/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnExplain;

	[AutoBind("./Detail/NumGorup/Gorup/ShiZhiChenIcon1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_currencyIcon;

	[AutoBind("./Detail/NumGorup/Gorup/ReduceButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_reduceBtn;

	[AutoBind("./Detail/NumGorup/Gorup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCount;

	[AutoBind("./Detail/NumGorup/Gorup/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_addBtn;

	[AutoBind("./Detail/CostGorup/Gorup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_costPieceIcon;

	[AutoBind("./Detail/CostGorup/Gorup/CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_costCountText;

	[AutoBind("./Detail/ExchangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnExchange;

	[AutoBind("./Detail/ExchangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_exchangeBtnState;

	[AutoBind("./Detail/ItemListScrollView/NoneGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_emptyState;

	[AutoBind("./Detail/ItemListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goHeroPieceExItemRoot;

	[AutoBind("./Detail/ItemListScrollView/Viewport/Content/HeroPieceExchangeItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_goHeroPieceExItem;

	[AutoBind("./Detail/ItemListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_scrollRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroPiecePool.Setup(m_goHeroPieceExItem, m_goHeroPieceExItemRoot);
		m_btnExchange.AddClickListener(OnExchangeBtnClick);
		m_reduceBtn.AddClickListener(OnReduceBtnClick);
		m_addBtn.AddClickListener(OnAddBtnClick);
	}

	public override void Clear()
	{
		base.Clear();
		m_heroPiecePool.Deactive();
	}

	public void ShowUI(bool _1 = true)
	{
		m_bagPieceItem.Clear();
		m_heroPiecePool.Deactive();
		List<int> list = GameStaticVar.gamePlayer._0024pOd().ToList();
		foreach (int item in list)
		{
			int num = ConfigDataBagInfo.CharFragmentID2CharID.get_Item(item);
			if (!(ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(num).Rarity != "SSR"))
			{
				BagItem bagItem = GameStaticVar.gamePlayer._0024KcD<BagItem>(ItemType.ItemType_CharacterFragment, item);
				if (bagItem != null)
				{
					m_bagPieceItem.Add(bagItem);
				}
			}
		}
		m_bagPieceItem = (from bagItem2 in m_bagPieceItem
			orderby bagItem2.m_count descending, bagItem2.m_itemId
			select bagItem2).ToList();
		foreach (BagItem item2 in m_bagPieceItem)
		{
			HeroPieceItemUICtrl heroPieceItemUICtrl = m_heroPiecePool.Allocate();
			heroPieceItemUICtrl.Init(heroPieceItemUICtrl);
			heroPieceItemUICtrl.ShowHeroPiece(item2.m_itemId, item2.m_count, _1: false);
			heroPieceItemUICtrl.SetGrey(item2.m_count < MIN_CHOOSE_PIECE_COUNT);
			heroPieceItemUICtrl.EventOnUIItemClick = OnItemClick;
		}
		m_chooseItemCtrl = null;
		m_exchangeCount = 1;
		UpdateExchangeCount();
		UpdateBtnState();
		m_currencyIcon.SetSpriteSafely(UIUtility.GetItemIcon(30, ItemType.ItemType_Currency));
		m_emptyState.SetActiveSafely(list.Count <= 0);
		m_modState.SetToUIStateExtra("ShiZhiChen", true);
		if (_1)
		{
			m_commonUIState.SetToUIStateExtra("Show");
		}
	}

	public void CloseUI(Action _1 = null)
	{
		m_commonUIState.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag)
			{
				_1?.Invoke();
			}
		});
	}

	private void OnItemClick(UIControllerBase _1)
	{
		m_chooseItemCtrl = _1 as HeroPieceItemUICtrl;
		if (m_chooseItemCtrl == null)
		{
			return;
		}
		if (m_chooseItemCtrl.IsSelected)
		{
			m_chooseItemCtrl.SetSelect(_1: false);
			m_chooseItemCtrl = null;
		}
		else
		{
			if (m_chooseItemCtrl.PieceCount < MIN_CHOOSE_PIECE_COUNT)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HeroPieceNotEnough);
				return;
			}
			m_heroPiecePool.GetList().ForEach((HeroPieceItemUICtrl heroPieceItemUICtrl) =>
			{
				if (heroPieceItemUICtrl.gameObject.activeSelf)
				{
					heroPieceItemUICtrl.SetSelect(heroPieceItemUICtrl.miPieceID == m_chooseItemCtrl.miPieceID);
				}
			});
		}
		m_exchangeCount = 1;
		UpdateExchangeCount();
		UpdateBtnState();
	}

	private void UpdateExchangeCount()
	{
		if (m_chooseItemCtrl == null)
		{
			m_costCountText.SetTextSafely("0/0");
			m_costPieceIcon.SetActiveSafely(_1: false);
		}
		else
		{
			m_costCountText.SetTextSafely($"{m_exchangeCount * EXCHANGE_BATCH_COUNT}/{m_chooseItemCtrl.PieceCount}");
			m_costPieceIcon.SetActiveSafely(_1: true);
		}
		m_txtCount.SetTextSafely(m_exchangeCount * EXCHANGE_BATCH_COUNT);
	}

	private void UpdateBtnState()
	{
		if (m_chooseItemCtrl == null)
		{
			m_addBtn.GetComponent<CommonUIStateController>()?.SetToUIStateExtra("Grey");
			m_reduceBtn.GetComponent<CommonUIStateController>()?.SetToUIStateExtra("Grey");
			m_exchangeBtnState.SetToUIStateExtra("Grey");
			return;
		}
		bool flag = m_exchangeCount < m_chooseItemCtrl.PieceCount / EXCHANGE_BATCH_COUNT && m_chooseItemCtrl.IsSelected;
		m_addBtn.GetComponent<CommonUIStateController>()?.SetToUIStateExtra(flag ? "Normal" : "Grey");
		bool flag2 = m_exchangeCount > 1 && m_chooseItemCtrl.IsSelected;
		m_reduceBtn.GetComponent<CommonUIStateController>()?.SetToUIStateExtra(flag2 ? "Normal" : "Grey");
		m_costPieceIcon.SetSpriteSafely(AssetUtility.GetSprite(ConfigDataLoader.Instance.GetConfigDataItemInfo(m_chooseItemCtrl.miPieceID).ItemIcon));
		m_exchangeBtnState.SetToUIStateExtra(m_chooseItemCtrl.IsSelected ? "Normal" : "Grey");
	}

	private void OnExchangeBtnClick()
	{
		new DustOfTimeRecycleHeroPieceNetTask(m_chooseItemCtrl.miPieceID, m_exchangeCount).Send((DustOfTimeRecycleHeroPieceNetTask dustOfTimeRecycleHeroPieceNetTask) =>
		{
			if (dustOfTimeRecycleHeroPieceNetTask.Result == 0)
			{
				ShowRewardUITask.StartUITask(new List<BagItem>
				{
					new BagItem
					{
						m_type = ItemType.ItemType_Currency,
						m_itemId = 30,
						m_count = (int)dustOfTimeRecycleHeroPieceNetTask.ExchangeCurrencyCount
					}
				});
				ShowUI(_1: false);
			}
		});
	}

	private void OnReduceBtnClick()
	{
		m_exchangeCount = Mathf.Max(1, m_exchangeCount - 1);
		UpdateExchangeCount();
		UpdateBtnState();
	}

	private void OnAddBtnClick()
	{
		m_exchangeCount = Mathf.Min(m_exchangeCount + 1, (m_chooseItemCtrl?.PieceCount / EXCHANGE_BATCH_COUNT) ?? 1);
		UpdateExchangeCount();
		UpdateBtnState();
	}
}
