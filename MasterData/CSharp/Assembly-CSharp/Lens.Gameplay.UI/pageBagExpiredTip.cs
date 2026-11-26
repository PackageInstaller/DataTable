using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageBagExpiredTip")]
public class pageBagExpiredTip : Page
{
	protected const string LIST_EXPIRED_ITEMS = "list_expiredItems";

	protected const string LIST_REWARD = "list_reward";

	protected const string GO_REWARD = "go_reward";

	protected const string TXT_EXPIRE = "txt_expire";

	protected LListBinderModuleWrap<CellBasicItem> m_listExpiredItems;

	protected LListBinderModuleWrap<CellBasicItem> m_listReward;

	protected GameObjectBinderWrapBool m_goReward;

	protected LTextMeshProUGUIBinderWrap<string> m_txtExpire;

	protected const string MODULE_COMMON_TIP_MEDIUM = "moduleCommonTipMedium";

	protected RectTransform m_moduleCommonTipMedium;

	private ModuleCommonTipBase m_moduleCommonTipBase;

	private List<CellBasicItemParams> m_itemData = new List<CellBasicItemParams>();

	private List<CellBasicItemParams> m_rewardData = new List<CellBasicItemParams>();

	public Action m_closeCallBack;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleCommonTipMedium = bind.GetComponent<RectTransform>("moduleCommonTipMedium");
		m_listExpiredItems = new LListBinderModuleWrap<CellBasicItem>("list_expiredItems", bind, this);
		m_listReward = new LListBinderModuleWrap<CellBasicItem>("list_reward", bind, this);
		m_goReward = new GameObjectBinderWrapBool("go_reward", bind);
		m_txtExpire = new LTextMeshProUGUIBinderWrap<string>("txt_expire", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listExpiredItems.Dispose();
		m_listReward.Dispose();
	}

	public override void Created()
	{
		m_moduleCommonTipBase = AddModule<ModuleCommonTipBase, GameObject>(this, m_moduleCommonTipMedium.gameObject);
		m_listExpiredItems.SetOnAddAction(AddlistExpiredItems);
		m_listReward.SetOnAddAction(AddlistRewardAction);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_txtExpire.Value = TDWordsTable.GetData("ui_BagExpired_text_01").words.value;
		InitCommonTipModule();
		if (options is pageBagExpiredTipUIOptions pageBagExpiredTipUIOptions2)
		{
			m_closeCallBack = pageBagExpiredTipUIOptions2.closeCallBack;
			m_itemData = pageBagExpiredTipUIOptions2.itemList ?? new List<CellBasicItemParams>();
			m_rewardData = pageBagExpiredTipUIOptions2.rewardList ?? new List<CellBasicItemParams>();
		}
		InitItemList();
		InitReward();
	}

	public override void OnShow()
	{
		base.OnShow();
	}

	public override void OnHide()
	{
		base.OnHide();
	}

	public override void OnClose()
	{
		base.OnClose();
		if (m_closeCallBack != null)
		{
			m_closeCallBack();
		}
	}

	private void OnClosePage()
	{
		UIManager.Close(name);
	}

	private void AddlistExpiredItems(GameObject go, int index, bool isAnim, CellBasicItem cell)
	{
		cell.SetDataContent(m_itemData.get_Item(index), index);
	}

	private void AddlistRewardAction(GameObject go, int index, bool isAnim, CellBasicItem cell)
	{
		cell.SetDataContent(m_rewardData.get_Item(index), index);
	}

	public void InitCommonTipModule()
	{
		ModuleCommonTipBase.ModuleCommonTipBaseParams moduleCommonTipBaseParams = new ModuleCommonTipBase.ModuleCommonTipBaseParams();
		moduleCommonTipBaseParams.txtTitle = TDWordsTable.GetData("notice_title_hint").words.value;
		moduleCommonTipBaseParams.txtCancel = null;
		moduleCommonTipBaseParams.txtConfirm = TDWordsTable.GetData("ui_BagExpired_btn_01").words.value;
		moduleCommonTipBaseParams.hideConfirm = false;
		moduleCommonTipBaseParams.hideCancel = true;
		m_moduleCommonTipBase.SetInitModule(moduleCommonTipBaseParams);
		m_moduleCommonTipBase.SetGeneralCallBack(OnClosePage, OnClosePage, OnClosePage);
	}

	public void InitItemList()
	{
		Dictionary<int, CellBasicItemParams> dictionary = new Dictionary<int, CellBasicItemParams>();
		for (int i = 0; i < m_itemData.Count; i++)
		{
			CellBasicItemParams cellBasicItemParams = m_itemData.get_Item(i);
			if (dictionary.TryGetValue(cellBasicItemParams.itemId, out var value))
			{
				value.itemNum += Mathf.Max(1, cellBasicItemParams.itemNum);
				if (value.itemType <= 0 && cellBasicItemParams.itemType > 0)
				{
					value.itemType = cellBasicItemParams.itemType;
				}
				continue;
			}
			dictionary.set_Item(cellBasicItemParams.itemId, new CellBasicItemParams
			{
				itemType = cellBasicItemParams.itemType,
				itemId = cellBasicItemParams.itemId,
				guid = cellBasicItemParams.guid,
				itemNum = Mathf.Max(1, cellBasicItemParams.itemNum),
				limitType = 1,
				bShowLimitTxt = false,
				deadTime = cellBasicItemParams.deadTime
			});
		}
		m_itemData = new List<CellBasicItemParams>(dictionary.Values);
		SortItemList(m_itemData);
		m_listExpiredItems.Count = m_itemData.Count;
	}

	public void InitReward()
	{
		m_goReward.Value = m_rewardData.Count > 0;
		m_listReward.Count = m_rewardData.Count;
	}

	public void SortItemList(List<CellBasicItemParams> rewardData)
	{
		if (rewardData == null || rewardData.Count <= 1)
		{
			return;
		}
		rewardData.Sort((CellBasicItemParams a, CellBasicItemParams b) =>
		{
			TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(a.itemId);
			TDCommonItem data2 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(b.itemId);
			int num = data.bagType.CompareTo(data2.bagType);
			if (num != 0)
			{
				return num;
			}
			num = data.subType.CompareTo(data2.subType);
			if (num != 0)
			{
				return num;
			}
			num = data.rarity.CompareTo(data2.rarity);
			return (num != 0) ? num : a.itemId.CompareTo(b.itemId);
		});
	}
}
