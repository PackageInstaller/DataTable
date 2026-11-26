using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageSelectCard")]
public class PageSelectCard : Page, IEscSystem, IUISystem
{
	public class PageSelectCardOptions : UIOptions
	{
		public int EggGuid;

		public Action CardRefreshAction;
	}

	protected const string LIST_CARD = "list_card";

	protected const string BTN_CLOSE = "btn_close";

	protected const string BTN_MOREN = "btn_moren";

	protected const string BTN_CONFIRM = "btn_confirm";

	protected const string TXT_CARD_NAME = "txt_card_name";

	protected const string BTN_CARD_DESC = "btn_card_desc";

	protected const string GO_CARD_TIP = "go_card_tip";

	protected const string BTN_BG = "btn_bg";

	protected const string TXT_CARD_DETAIL = "txt_card_detail";

	protected LListBinderModuleWrap<CellIconBag> m_listCard;

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	protected LButtonBinderWrap<UnityAction> m_btnMoren;

	protected LButtonBinderWrap<UnityAction> m_btnConfirm;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCardName;

	protected LButtonBinderWrap<UnityAction> m_btnCardDesc;

	protected GameObjectBinderWrapBool m_goCardTip;

	protected LButtonBinderWrap<UnityAction> m_btnBg;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCardDetail;

	private int egg_guid;

	private List<CellBasicItemParams> m_allCardList;

	private int m_selectIndex;

	private int m_morenItemId;

	private int m_morenIndex;

	private int m_useItemId;

	private int m_useIndex;

	private LuaFunction m_onCardRefresh;

	private Action m_onCardRefreshFunc;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listCard = new LListBinderModuleWrap<CellIconBag>("list_card", bind, this);
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_btnMoren = new LButtonBinderWrap<UnityAction>("btn_moren", bind);
		m_btnConfirm = new LButtonBinderWrap<UnityAction>("btn_confirm", bind);
		m_txtCardName = new LTextMeshProUGUIBinderWrap<string>("txt_card_name", bind);
		m_btnCardDesc = new LButtonBinderWrap<UnityAction>("btn_card_desc", bind);
		m_goCardTip = new GameObjectBinderWrapBool("go_card_tip", bind);
		m_btnBg = new LButtonBinderWrap<UnityAction>("btn_bg", bind);
		m_txtCardDetail = new LTextMeshProUGUIBinderWrap<string>("txt_card_detail", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listCard.Dispose();
	}

	public override void Created()
	{
		m_listCard.SetOnAddAction(OnRefreshCardList);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (options is LuaUIOptions luaUIOptions)
		{
			egg_guid = luaUIOptions.table.Get<string, int>("egg_guid");
			m_onCardRefresh = luaUIOptions.table.Get<LuaFunction>("card_refresh");
		}
		else if (options is PageSelectCardOptions pageSelectCardOptions)
		{
			egg_guid = pageSelectCardOptions.EggGuid;
			m_onCardRefreshFunc = pageSelectCardOptions.CardRefreshAction;
		}
		PetEggData eggData = StoreManager.GetStore<PetStore>().GetEggData((uint)egg_guid);
		m_morenItemId = (int)StoreManager.GetStore<PetStore>().GetDefaultCatchCardId();
		m_useItemId = ((eggData.cardId == 0) ? m_morenItemId : ((int)eggData.cardId));
		m_btnClose.Add = OnClickToClose;
		m_btnMoren.Add = OnClickToMoren;
		m_btnConfirm.Add = OnClickToConfirm;
		m_btnCardDesc.Add = OnClickToTip;
		m_btnBg.Add = OnClickToClose;
		RefreshCardList();
		RefreshCellSelect(m_selectIndex);
		RefreshCellReceive(m_useIndex);
		InitStatus();
	}

	public override void OnClose()
	{
		m_btnClose.Remove = OnClickToClose;
		m_btnMoren.Remove = OnClickToMoren;
		m_btnConfirm.Remove = OnClickToConfirm;
		m_btnCardDesc.Remove = OnClickToTip;
		m_btnBg.Remove = OnClickToClose;
		m_onCardRefresh = null;
		m_onCardRefreshFunc = null;
		m_allCardList = null;
		base.OnClose();
	}

	private void RefreshCardList()
	{
		m_allCardList = new List<CellBasicItemParams>();
		List<TDCommonItem> allDataByType = TDCommonItemTable.GetAllDataByType(410);
		for (int i = 0; i < allDataByType.Count; i++)
		{
			TDCommonItem tDCommonItem = allDataByType.get_Item(i);
			int itemNumByItemId = AzurWorld.BagMgr.getItemNumByItemId(tDCommonItem.id);
			string itemName = tDCommonItem.name.ToString();
			string itemDesc = tDCommonItem.specialDesc.ToString();
			string customIcon = ((tDCommonItem.icon != null && tDCommonItem.icon.Length != 0) ? tDCommonItem.icon[0] : string.Empty);
			m_allCardList.Add(new CellBasicItemParams
			{
				itemId = tDCommonItem.id,
				itemType = 3,
				itemName = itemName,
				itemDesc = itemDesc,
				itemNum = itemNumByItemId,
				customIcon = customIcon,
				qualityLineActive = true,
				noTip = true
			});
		}
		m_allCardList.Sort((CellBasicItemParams a, CellBasicItemParams b) =>
		{
			TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(a.itemId);
			TDCommonItem data2 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(b.itemId);
			int num = ((data.subId > 0) ? TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetData(data.subId).rarityOrder : 0);
			int value = ((data2.subId > 0) ? TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetData(data2.subId).rarityOrder : 0);
			int num2 = num.CompareTo(value);
			return (num2 != 0) ? num2 : a.itemId.CompareTo(b.itemId);
		});
		m_listCard.Count = m_allCardList.Count;
	}

	private void OnRefreshCardList(GameObject go, int index, bool isAnim, CellIconBag cell)
	{
		if (m_allCardList != null && index >= 0 && index < m_allCardList.Count)
		{
			CellBasicItemParams cellBasicItemParams = m_allCardList.get_Item(index);
			if (cellBasicItemParams.itemId == m_useItemId)
			{
				m_useIndex = index;
			}
			if (cellBasicItemParams.itemId == m_morenItemId)
			{
				m_morenIndex = index;
			}
			cell.SetGeneralContent(cellBasicItemParams.itemType, cellBasicItemParams.itemId, cellBasicItemParams.itemNum, () =>
			{
				OnClickCard(index);
			}, null, noTip: true);
		}
	}

	private void OnClickCard(int index)
	{
		if (m_selectIndex == index)
		{
			return;
		}
		if (m_allCardList.get_Item(index).itemNum == 0)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_eggSelectCard_click_text_1"));
			return;
		}
		PetEggData eggData = StoreManager.GetStore<PetStore>().GetEggData((uint)egg_guid);
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(m_allCardList.get_Item(index).itemId);
		if (data.subId > 0)
		{
			if (TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetData(data.subId).starColorProb == 10000 && eggData?.affixList != null && (eggData.affixList.Contains(8u) || eggData.affixList.Contains(12u)))
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_petegg_card_select_tips_01"));
				return;
			}
			int selectIndex = m_selectIndex;
			m_selectIndex = index;
			RefreshCellSelect(selectIndex);
			RefreshCellSelect(m_selectIndex);
			isStarCard();
			m_txtCardName.Value = m_allCardList.get_Item(index).itemName;
			m_txtCardDetail.Value = m_allCardList.get_Item(index).itemDesc;
		}
	}

	private void RefreshCellSelect(int index)
	{
		if (index >= 0 && m_listCard.ModuleTable.TryGetCell(index, out var cell))
		{
			cell.SetSelect(index == m_selectIndex);
		}
	}

	private void RefreshCellReceive(int index)
	{
		if (index >= 0 && m_listCard.ModuleTable.TryGetCell(index, out var cell))
		{
			cell.SetReceiveActive(index == m_useIndex);
		}
	}

	private void isStarCard()
	{
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(m_allCardList.get_Item(m_selectIndex).itemId);
		if (data.subId > 0)
		{
			int starColorProb = TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetData(data.subId).starColorProb;
			m_goCardTip.Value = starColorProb == 10000;
		}
	}

	private void OnClickToClose()
	{
		UIManager.Close(name);
	}

	private void OnClickToMoren()
	{
		if (m_morenIndex == m_selectIndex)
		{
			return;
		}
		CellBasicItemParams cellBasicItemParams = m_allCardList.get_Item(m_selectIndex);
		if (cellBasicItemParams.itemNum == 0)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_eggSelectCard_btn_notice_3"));
			return;
		}
		AzurWorld.petMgr.ReqSetDefaultCatchCard((uint)cellBasicItemParams.itemId, (int errorCode, object rspData) =>
		{
			if (errorCode == 0)
			{
				if (m_listCard.ModuleTable.TryGetCell(m_morenIndex, out var cell))
				{
					cell.scriptObject.DoAction("setMorenActive", t1: false, "");
				}
				if (m_listCard.ModuleTable.TryGetCell(m_selectIndex, out cell))
				{
					cell.scriptObject.DoAction("setMorenActive", t1: true, TDWordsTable.Get("product_select_card_default_1"));
					m_morenIndex = m_selectIndex;
				}
				m_onCardRefresh?.Action();
				m_onCardRefreshFunc?.Invoke();
			}
		});
	}

	private void OnClickToConfirm()
	{
		CellBasicItemParams cellBasicItemParams = m_allCardList.get_Item(m_selectIndex);
		if (cellBasicItemParams.itemNum == 0)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_eggSelectCard_btn_notice_5"));
			return;
		}
		PetEggData eggData = StoreManager.GetStore<PetStore>().GetEggData((uint)egg_guid);
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(m_allCardList.get_Item(m_selectIndex).itemId);
		if (data.subId <= 0)
		{
			return;
		}
		if (TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetData(data.subId).starColorProb == 10000 && eggData?.affixList != null && (eggData.affixList.Contains(8u) || eggData.affixList.Contains(12u)))
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_petegg_card_select_tips_01"));
			return;
		}
		AzurWorld.petMgr.ReqSetEggCatchCard((uint)egg_guid, (uint)cellBasicItemParams.itemId, (int errorCode, object rspData) =>
		{
			if (errorCode == 0)
			{
				m_onCardRefresh?.Action();
				m_onCardRefreshFunc?.Invoke();
				OnClickToClose();
			}
		});
	}

	private void OnClickToTip()
	{
		CellBasicItemParams cellBasicItemParams = m_allCardList.get_Item(m_selectIndex);
		LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", cellBasicItemParams.itemType, cellBasicItemParams.itemId);
	}

	private void InitStatus()
	{
		m_txtCardName.Value = m_allCardList.get_Item(m_selectIndex).itemName;
		m_txtCardDetail.Value = m_allCardList.get_Item(m_selectIndex).itemDesc;
		if (m_listCard.ModuleTable.TryGetCell(m_morenIndex, out var cell))
		{
			cell.scriptObject.DoAction("setMorenActive", t1: true, TDWordsTable.Get("product_select_card_default_2"));
		}
		isStarCard();
	}

	public void OnEsc()
	{
		OnClickToClose();
	}
}
