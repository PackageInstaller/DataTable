using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class CellHeroTalentMaterialFill : UIModule
{
	protected const string GO_COMPOSITING = "goCompositing";

	protected const string GO_ACCESS_WAY = "goAccessWay";

	protected const string GO_MATERIAL_ENOUGH = "goMaterialEnough";

	protected const string LIST_COMPOSITING_NEED_MATERIAL = "listCompositingNeedMaterial";

	protected const string BTN_COMPOSITING = "btnCompositing";

	protected const string BTN_GO_LOCATION = "btnGoLocation";

	protected const string GO_ARROW = "goArrow";

	protected const string TXT_LOCATION_NAME = "txtLocationName";

	protected const string LST_MATERIAL = "lstMaterial";

	protected const string TARGET_MATERIAL = "targetMaterial";

	protected const string BTN_HAD_GO_TO = "btnHadGoTo";

	protected const string BTN_SPACE_JUMP = "btnSpaceJump";

	protected const string ON_SELECT = "onSelect";

	protected const string ON_DE_SELECT = "onDeSelect";

	protected GameObjectBinderWrapBool m_goCompositing;

	protected GameObjectBinderWrapBool m_goAccessWay;

	protected GameObjectBinderWrapBool m_goMaterialEnough;

	protected LListBinderModuleWrap<CellBasicItem> m_listCompositingNeedMaterial;

	protected LButtonBinderWrap<UnityAction> m_btnCompositing;

	protected LButtonBinderWrap<UnityAction> m_btnGoLocation;

	protected GameObjectBinderWrapBool m_goArrow;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLocationName;

	protected LListBinderModuleWrap<CellBasicItem> m_lstMaterial;

	protected UIBindingBinderWrap<CellBasicItem> m_targetMaterial;

	protected GameObjectBinderWrapBool m_btnHadGoTo;

	protected GameObjectBinderWrapBool m_btnSpaceJump;

	protected LButtonBinderWrap<UnityAction> m_onSelect;

	protected LButtonBinderWrap<UnityAction> m_onDeSelect;

	protected const string STATUS_CTRL = "statusCtrl";

	protected LStatusCtrl m_statusCtrl;

	private int jumpID;

	private TDCommonItem runeItem;

	private CellHeroTalentMaterialData MaterialData;

	private List<CommonItem> totalCosts = new List<CommonItem>(4);

	private bool m_selected;

	public override void BindComponent()
	{
		base.BindComponent();
		m_statusCtrl = bind.GetComponent<LStatusCtrl>("statusCtrl");
		m_goCompositing = new GameObjectBinderWrapBool("goCompositing", bind);
		m_goAccessWay = new GameObjectBinderWrapBool("goAccessWay", bind);
		m_goMaterialEnough = new GameObjectBinderWrapBool("goMaterialEnough", bind);
		m_listCompositingNeedMaterial = new LListBinderModuleWrap<CellBasicItem>("listCompositingNeedMaterial", bind, this);
		m_btnCompositing = new LButtonBinderWrap<UnityAction>("btnCompositing", bind);
		m_btnGoLocation = new LButtonBinderWrap<UnityAction>("btnGoLocation", bind);
		m_goArrow = new GameObjectBinderWrapBool("goArrow", bind);
		m_txtLocationName = new LTextMeshProUGUIBinderWrap<string>("txtLocationName", bind);
		m_lstMaterial = new LListBinderModuleWrap<CellBasicItem>("lstMaterial", bind, this);
		m_targetMaterial = new UIBindingBinderWrap<CellBasicItem>("targetMaterial", bind, this);
		m_btnHadGoTo = new GameObjectBinderWrapBool("btnHadGoTo", bind);
		m_btnSpaceJump = new GameObjectBinderWrapBool("btnSpaceJump", bind);
		m_onSelect = new LButtonBinderWrap<UnityAction>("onSelect", bind);
		m_onDeSelect = new LButtonBinderWrap<UnityAction>("onDeSelect", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listCompositingNeedMaterial.Dispose();
		m_lstMaterial.Dispose();
		m_targetMaterial.Dispose();
	}

	public override void Created()
	{
		m_lstMaterial.SetOnAddAction(OnAdd_CostMaterial);
		m_btnGoLocation.Add = OnClick_GoLocation;
		m_btnCompositing.Add = OnClick_Compose;
		m_statusCtrl.Bind(bind);
		OnCreatedForGamepad();
	}

	public override void Destroy()
	{
		OnDestroyForGamepad();
		base.Destroy();
	}

	private void OnAdd_CostMaterial(GameObject go, int index, bool isAn, CellBasicItem cell)
	{
		cell.SetDataContent(GetItemParams(index), index);
	}

	private CellBasicItemParams GetItemParams(int index)
	{
		if (index >= totalCosts.Count)
		{
			return null;
		}
		CommonItem commonItem = totalCosts.get_Item(index);
		return new CellBasicItemParams
		{
			itemId = (int)commonItem.itemId,
			itemType = (int)commonItem.itemType,
			itemNum = (int)commonItem.itemNum
		};
	}

	public void SetData(CellHeroTalentMaterialData data)
	{
		MaterialData = data;
		m_targetMaterial.Value.SetDataContent(new CellBasicItemParams
		{
			itemId = data.TargetCost.itemId,
			itemNum = data.TargetCost.itemNum,
			itemType = data.TargetCost.itemType,
			needItemNum = data.TargetCost.itemNum
		}, 0);
		UpdateStatus();
	}

	private void UpdateStatus()
	{
		switch (MaterialData.MaterialType)
		{
		case CellHeroTalentMaterialData.EMaterialType.Enough:
			m_statusCtrl.ChangeStatus(2);
			break;
		case CellHeroTalentMaterialData.EMaterialType.CanCompound:
			m_statusCtrl.ChangeStatus(0);
			break;
		case CellHeroTalentMaterialData.EMaterialType.FindJump:
			m_statusCtrl.ChangeStatus(1);
			UpdateItemLocation(MaterialData.TargetCost.itemId, MaterialData.TargetCost.itemType);
			break;
		default:
			MJLog.LogError("星赐合成非法数据");
			break;
		}
		UpdateMaterialCompose();
	}

	private void UpdateItemLocation(int itemID, int itemType)
	{
		int jumpId = 0;
		string jumpDesc = "";
		GetWayList(itemID, itemType, out jumpId, out jumpDesc);
		jumpID = jumpId;
		m_txtLocationName.Value = jumpDesc;
		m_btnHadGoTo.Value = jumpId > 0;
		m_btnSpaceJump.Value = jumpId == 0;
	}

	private void GetWayList(int itemID, int itemType, out int jumpId, out string jumpDesc)
	{
		jumpId = 0;
		jumpDesc = "";
		switch ((DataConst.ResType)itemType)
		{
		case DataConst.ResType.commonItem:
		{
			TDCommonItem data2 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemID);
			List<int> wayList2 = data2.GetWayList();
			List<LangString> wayDescList2 = data2.GetWayDescList();
			int wayMaterialFill2 = data2.wayMaterialFill;
			wayMaterialFill2 = ((wayMaterialFill2 != 0) ? (wayMaterialFill2 - 1) : 0);
			jumpId = ((wayList2 != null && wayList2.Count > wayMaterialFill2) ? wayList2.get_Item(wayMaterialFill2) : 0);
			jumpDesc = ((wayDescList2 != null && wayDescList2.Count > wayMaterialFill2) ? wayDescList2.get_Item(wayMaterialFill2).value : "");
			break;
		}
		case DataConst.ResType.currency:
		{
			TDCurrency data = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(itemID);
			List<int> wayList = data.GetWayList();
			List<LangString> wayDescList = data.GetWayDescList();
			int wayMaterialFill = data.wayMaterialFill;
			wayMaterialFill = ((wayMaterialFill != 0) ? (wayMaterialFill - 1) : 0);
			jumpId = ((wayList != null && wayList.Count > wayMaterialFill) ? wayList.get_Item(wayMaterialFill) : 0);
			jumpDesc = ((wayDescList != null && wayDescList.Count > wayMaterialFill) ? wayDescList.get_Item(wayMaterialFill).value : "");
			break;
		}
		}
	}

	private void UpdateMaterialCompose()
	{
		totalCosts.Clear();
		List<RewardData> compoundMaterial = MaterialData.CompoundMaterial;
		if (compoundMaterial != null && compoundMaterial.Count > 0)
		{
			foreach (RewardData item in MaterialData.CompoundMaterial)
			{
				totalCosts.Add(new CommonItem
				{
					itemId = (uint)item.itemId,
					itemType = (uint)item.itemType,
					itemNum = (uint)item.itemNum
				});
			}
		}
		m_lstMaterial.Count = totalCosts.Count;
	}

	private void OnClick_GoLocation()
	{
		if (jumpID > 0)
		{
			RewardData targetCost = MaterialData.TargetCost;
			int itemNum = AzurWorld.ItemMgr.GetItemNum(targetCost.itemType, targetCost.itemId);
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("itemId", targetCost.itemId);
			luaTable.Set("itemType", targetCost.itemType);
			luaTable.Set("itemNum", Math.Max(0, targetCost.itemNum - itemNum));
			AzurWorld.JumpMgr.JumpTo(jumpID, luaTable, ignoreProxyType: false);
		}
	}

	private void OnClick_Compose()
	{
		if (MaterialData.MaterialType != CellHeroTalentMaterialData.EMaterialType.CanCompound)
		{
			return;
		}
		List<RewardData> compoundMaterial = MaterialData.CompoundMaterial;
		if (compoundMaterial != null && compoundMaterial.Count == 0)
		{
			return;
		}
		int itemId = MaterialData.TargetCost.itemId;
		int itemType = MaterialData.TargetCost.itemType;
		_ = MaterialData.TargetCost;
		List<RewardData> compoundMaterial2 = MaterialData.CompoundMaterial;
		if (TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId).type == 424)
		{
			List<RewardData> list = null;
			foreach (RewardData item in compoundMaterial2)
			{
				TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(item.itemId);
				if (data.type == 6 || data.type == 7)
				{
					if (list == null)
					{
						list = new List<RewardData>(2);
					}
					list.Add(item);
				}
			}
			if (list != null && list.Count > 0)
			{
				OpenGiftQueue(list, itemType, itemId);
			}
			else
			{
				StoreManager.GetStore<RuneStore>().RequestComposeRune(itemId, totalCosts, 1, equip: false);
			}
		}
		else if (compoundMaterial2 != null && compoundMaterial2.Count != 0)
		{
			OpenGiftQueue(compoundMaterial2, itemType, itemId);
		}
	}

	private void OpenGiftQueue(List<RewardData> costList, int targetItemType, int targetItemId)
	{
		if (costList == null || costList.Count == 0)
		{
			return;
		}
		List<int> list = new List<int>(costList.Count);
		List<int> list2 = new List<int>(costList.Count);
		List<ulong[]> list3 = new List<ulong[]>(costList.Count);
		foreach (RewardData cost in costList)
		{
			if (cost.itemNum > 0)
			{
				list.Add(cost.itemId);
				list2.Add(cost.itemNum);
				list3.Add(GetGiftUseArgs(cost.itemId, targetItemType, targetItemId));
			}
		}
		AzurWorld.BagMgr.ReqBatchUseItem(list, list2, list3, isShowReward: false, (Rewards rewards) =>
		{
			if (rewards != null)
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_bag_useSuccess"));
				ShowRewards(rewards);
			}
		});
	}

	private ulong[] GetGiftUseArgs(int giftItemId, int targetItemType, int targetItemId)
	{
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(giftItemId);
		if (data == null || data.type != 6)
		{
			return null;
		}
		return new ulong[2]
		{
			(ulong)targetItemType,
			(ulong)targetItemId
		};
	}

	public void ShowRewards(Rewards rewards)
	{
		if (rewards != null && rewards.rewards.Count > 0)
		{
			List<WorldRewardData> list = new List<WorldRewardData>();
			WorldHelper.GetRewardData(rewards, list);
			if (list.Count != 0)
			{
				WorldAdapter.showRewards(list, isFly: false, null, rewards.src);
			}
		}
	}

	private void OnCreatedForGamepad()
	{
		m_onSelect.Add = OnSelect;
		m_onDeSelect.Add = OnDeSelect;
	}

	private void OnDestroyForGamepad()
	{
		m_onSelect.Remove = OnSelect;
		m_onDeSelect.Remove = OnDeSelect;
	}

	private void OnSelect()
	{
		if (inputActionBinding != null)
		{
			inputActionBinding.enabled = true;
		}
		if (navigationBinding != null)
		{
			navigationBinding.enabled = true;
		}
		m_selected = true;
	}

	private void OnDeSelect()
	{
		if (m_selected && bShow)
		{
			if (inputActionBinding != null)
			{
				inputActionBinding.enabled = false;
			}
			if (navigationBinding != null)
			{
				navigationBinding.enabled = false;
			}
			m_selected = false;
		}
	}

	public void SetBtnListBeNav(bool canBeNav)
	{
		if (!bShow || !m_selected)
		{
			return;
		}
		m_targetMaterial.Value.SetQualityBtnBeNav(canBeNav);
		Dictionary<GameObject, CellBasicItem> cells = m_lstMaterial.ModuleTable.GetCells();
		if (cells == null)
		{
			return;
		}
		foreach (KeyValuePair<GameObject, CellBasicItem> item in cells)
		{
			item.Value.SetQualityBtnBeNav(canBeNav);
		}
		m_selected = false;
	}
}
