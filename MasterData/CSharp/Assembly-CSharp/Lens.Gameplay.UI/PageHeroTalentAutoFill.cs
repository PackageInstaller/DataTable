using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageHeroTalentAutoFill")]
public class PageHeroTalentAutoFill : Page, IEscSystem, IUISystem
{
	protected const string BTN_CLOSE = "btnClose";

	protected const string LST_COST = "lstCost";

	protected const string BTN_CONFIRM = "btnConfirm";

	protected const string BTN_CANCEL = "btnCancel";

	protected const string TOG_USE_GIFT = "togUseGift";

	protected const string BG_BTN_CLOSE = "bgBtnClose";

	protected const string GO_TG_USE_GIFT = "goTgUseGift";

	protected const string BTN_NOT_ENOUGH_MATERIAL = "btnNotEnoughMaterial";

	protected const string GO_BTN_CONFIRM = "goBtnConfirm";

	protected const string GOB_BN_NOT_ENOUGH_MATERIAL = "gobBnNotEnoughMaterial";

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	protected LTableViewBinderWrapTable m_lstCost;

	protected LButtonBinderWrap<UnityAction> m_btnConfirm;

	protected LButtonBinderWrap<UnityAction> m_btnCancel;

	protected LToggleBinderWrap<UnityAction<bool>> m_togUseGift;

	protected LButtonBinderWrap<UnityAction> m_bgBtnClose;

	protected GameObjectBinderWrapBool m_goTgUseGift;

	protected LButtonBinderWrap<UnityAction> m_btnNotEnoughMaterial;

	protected GameObjectBinderWrapBool m_goBtnConfirm;

	protected GameObjectBinderWrapBool m_gobBnNotEnoughMaterial;

	private UnityAction<GameObject, int, bool, CellHeroTalentMaterialFill> m_lstCost_CellHeroTalentMaterialFill_action;

	private TableComponent<CellHeroTalentMaterialFill> m_lstCostCellHeroTalentMaterialFillTable;

	private int[] slotIds;

	private int[] runeIds;

	private ulong heroGuid;

	private readonly List<int> m_EquipSlotIds = new List<int>(6);

	private bool m_IsUseGift;

	private List<CellHeroTalentMaterialData> cellParams;

	private Dictionary<int, Dictionary<int, int>> m_CostMap = new Dictionary<int, Dictionary<int, int>>(6);

	private Dictionary<int, Dictionary<int, int>> m_CurCost = new Dictionary<int, Dictionary<int, int>>(6);

	private Dictionary<int, Dictionary<int, int>> m_TmpCost = new Dictionary<int, Dictionary<int, int>>(6);

	private const string GAMEPAD_AREA_DEFAULT = "Default";

	private const string GAMEPAD_AREA_CELL_NAV = "CellNav";

	private bool m_SkipNextShowUpdateCosts;

	private bool m_IsRuneEquipRequestPending;

	private void AddlstCostAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "cellMaterialFill")
		{
			CellHeroTalentMaterialFill arg = m_lstCostCellHeroTalentMaterialFillTable.Spawn(go);
			m_lstCost_CellHeroTalentMaterialFill_action?.Invoke(go, index, isAn, arg);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnClose = new LButtonBinderWrap<UnityAction>("btnClose", bind);
		m_lstCost = new LTableViewBinderWrapTable("lstCost", bind);
		m_btnConfirm = new LButtonBinderWrap<UnityAction>("btnConfirm", bind);
		m_btnCancel = new LButtonBinderWrap<UnityAction>("btnCancel", bind);
		m_togUseGift = new LToggleBinderWrap<UnityAction<bool>>("togUseGift", bind);
		m_bgBtnClose = new LButtonBinderWrap<UnityAction>("bgBtnClose", bind);
		m_goTgUseGift = new GameObjectBinderWrapBool("goTgUseGift", bind);
		m_btnNotEnoughMaterial = new LButtonBinderWrap<UnityAction>("btnNotEnoughMaterial", bind);
		m_goBtnConfirm = new GameObjectBinderWrapBool("goBtnConfirm", bind);
		m_gobBnNotEnoughMaterial = new GameObjectBinderWrapBool("gobBnNotEnoughMaterial", bind);
		m_lstCostCellHeroTalentMaterialFillTable = AddComponent<TableComponent<CellHeroTalentMaterialFill>>();
		m_lstCost.SetOnAddAction(AddlstCostAction);
	}

	public override void Created()
	{
		m_btnClose.Add = OnClick_Close;
		m_btnCancel.Add = OnClick_Close;
		m_bgBtnClose.Add = OnClick_Close;
		m_togUseGift.Add = OnClick_UseGift;
		m_btnConfirm.Add = OnClick_Confirm;
		m_btnNotEnoughMaterial.Add = OnClick_NotEnoughMaterial;
		m_lstCost.SetOnAddAction(OnAdd_CostItemList);
	}

	private void OnAdd_CostItemList(GameObject go, int index, bool isAn, string type)
	{
		m_lstCostCellHeroTalentMaterialFillTable.Spawn(go).SetData(cellParams.get_Item(index));
	}

	private CellHeroTalentMaterialData GetMaterialData(RewardData cost, bool isUseGift, Dictionary<int, Dictionary<int, int>> costMap, Dictionary<int, Dictionary<int, int>> curCost, int sortIndex, bool isAddMap = false)
	{
		m_TmpCost.Clear();
		RuneStore store = StoreManager.GetStore<RuneStore>();
		CellHeroTalentMaterialData.EMaterialType eMaterialType = CellHeroTalentMaterialData.EMaterialType.None;
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(cost.itemId);
		eMaterialType = (store.OnCheckCanGetByGiftBag(cost, isUseGift: false, costMap, curCost, m_TmpCost, isAddMap) ? CellHeroTalentMaterialData.EMaterialType.Enough : ((data.type == 424 && store.OnCheckCanCompose(cost.itemId, cost.itemNum, costMap, curCost, m_TmpCost, isUseGift, isAddMap)) ? CellHeroTalentMaterialData.EMaterialType.CanCompound : ((!isUseGift || !store.OnCheckCanGetByGiftBag(cost, isUseGift: true, costMap, curCost, m_TmpCost, isAddMap)) ? CellHeroTalentMaterialData.EMaterialType.FindJump : CellHeroTalentMaterialData.EMaterialType.CanCompound)));
		List<RewardData> compoundMaterial = store.OnGetRewardList(m_TmpCost, cost);
		return new CellHeroTalentMaterialData
		{
			SortIndex = sortIndex,
			TargetCost = cost,
			MaterialType = eMaterialType,
			CompoundMaterial = compoundMaterial
		};
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (options is LuaUIOptions luaUIOptions)
		{
			LuaTable luaTable = luaUIOptions.table.SafeGet<LuaTable>("slotIds");
			slotIds = new int[luaTable.Length];
			for (int i = 0; i < luaTable.Length; i++)
			{
				slotIds[i] = luaTable.SafeGet<int, int>(i + 1);
			}
			LuaTable luaTable2 = luaUIOptions.table.SafeGet<LuaTable>("runeIds");
			runeIds = new int[luaTable2.Length];
			for (int j = 0; j < luaTable2.Length; j++)
			{
				runeIds[j] = luaTable2.SafeGet<int, int>(j + 1);
			}
			heroGuid = luaUIOptions.table.SafeGet<ulong>("heroGuid");
			m_IsRuneEquipRequestPending = false;
			m_IsUseGift = true;
			UpdateCosts(isInit: true);
			m_SkipNextShowUpdateCosts = true;
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.BagChange, OnEventMessageBagChange);
		LuaShitManager.L_PlayerStore.DoStoreListenCallFunc("refreshAttr", OnEventMessageRefreshAttr);
		OnOpenForGamepad();
	}

	public override void OnClose()
	{
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.BagChange, OnEventMessageBagChange);
		LuaShitManager.L_PlayerStore.DoStoreUnListenCallFunc("refreshAttr", OnEventMessageRefreshAttr);
		OnCloseForGamepad();
		base.OnClose();
	}

	private void OnEventMessageBagChange(EBagEvent eventId, VarList args)
	{
		if (!m_IsRuneEquipRequestPending)
		{
			UpdateCosts();
		}
	}

	private void OnEventMessageRefreshAttr()
	{
		if (!m_IsRuneEquipRequestPending)
		{
			UpdateCosts();
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (!m_SkipNextShowUpdateCosts)
		{
			UpdateCosts(isInit: true);
		}
		m_SkipNextShowUpdateCosts = false;
	}

	private void UpdateCosts(bool isInit = false)
	{
		RuneStore store = StoreManager.GetStore<RuneStore>();
		if (isInit)
		{
			bool flag = store.OnGetCheckIsEnoughAllGrant(runeIds.ToList(), useGiftBag: false, canCompose: true);
			m_goTgUseGift.Value = !flag;
		}
		m_CostMap.Clear();
		m_CurCost.Clear();
		if (cellParams == null)
		{
			cellParams = new List<CellHeroTalentMaterialData>(4);
		}
		cellParams.Clear();
		m_EquipSlotIds.Clear();
		List<int> canGrantList = null;
		if (m_IsUseGift)
		{
			store.OnGetCheckAllCanGrantList(runeIds.ToList(), useGiftBag: true, canCompose: true, out canGrantList, out var _);
		}
		int num = runeIds.Length;
		for (int i = 0; i < num; i++)
		{
			if (canGrantList != null && canGrantList.get_Item(i) == 0)
			{
				continue;
			}
			m_EquipSlotIds.Add(slotIds[i]);
			int key = runeIds[i];
			m_CurCost.Clear();
			TDTalentRune data = TDBaseTable<TDTalentRuneTable, TDTalentRune, int>.GetData(key);
			RewardData cost = new RewardData
			{
				itemId = data.runeItem,
				itemType = 3,
				itemNum = 1
			};
			CellHeroTalentMaterialData materialData = GetMaterialData(cost, m_IsUseGift, m_CostMap, m_CurCost, 1, isAddMap: true);
			cellParams.Add(materialData);
			foreach (List<int> item in data.equipRuneCoin)
			{
				RewardData cost2 = new RewardData
				{
					itemId = item.get_Item(0),
					itemType = 10,
					itemNum = item.get_Item(1)
				};
				CellHeroTalentMaterialData materialData2 = GetMaterialData(cost2, m_IsUseGift, m_CostMap, m_CurCost, 2, isAddMap: true);
				cellParams.Add(materialData2);
			}
			RewardData cost3 = new RewardData
			{
				itemId = 2,
				itemType = 10,
				itemNum = data.equipRuneThroughCoin
			};
			CellHeroTalentMaterialData materialData3 = GetMaterialData(cost3, m_IsUseGift, m_CostMap, m_CurCost, 3, isAddMap: true);
			cellParams.Add(materialData3);
			if (!string.IsNullOrEmpty(data.equipRuneCost))
			{
				RewardData rewardData = DataUtil.ParseRewardConfig(data.equipRuneCost).get_Item(0);
				RewardData cost4 = new RewardData
				{
					itemId = rewardData.itemId,
					itemType = rewardData.itemType,
					itemNum = rewardData.itemNum
				};
				CellHeroTalentMaterialData materialData4 = GetMaterialData(cost4, m_IsUseGift, m_CostMap, m_CurCost, 4, isAddMap: true);
				cellParams.Add(materialData4);
			}
			StoreManager.GetStore<RuneStore>().OnMergeCostMap(m_CostMap, m_CurCost);
		}
		cellParams.Sort();
		OnMergeCellParams(cellParams);
		bool flag2 = m_EquipSlotIds.Count > 0;
		foreach (CellHeroTalentMaterialData cellParam in cellParams)
		{
			if (cellParam.MaterialType == CellHeroTalentMaterialData.EMaterialType.FindJump)
			{
				flag2 = false;
				break;
			}
		}
		if (flag2)
		{
			m_goBtnConfirm.Value = true;
			m_gobBnNotEnoughMaterial.Value = false;
		}
		else
		{
			m_goBtnConfirm.Value = false;
			m_gobBnNotEnoughMaterial.Value = true;
		}
		m_lstCost.Count = cellParams.Count;
	}

	private void OnMergeCellParams(List<CellHeroTalentMaterialData> cellList)
	{
		if (cellList == null)
		{
			return;
		}
		for (int num = cellList.Count - 1; num >= 1; num--)
		{
			CellHeroTalentMaterialData cellHeroTalentMaterialData = cellList.get_Item(num);
			for (int num2 = num - 1; num2 >= 0; num2--)
			{
				CellHeroTalentMaterialData cellHeroTalentMaterialData2 = cellList.get_Item(num2);
				if (cellHeroTalentMaterialData2.TargetCost.itemType == cellHeroTalentMaterialData.TargetCost.itemType && cellHeroTalentMaterialData.TargetCost.itemId == cellHeroTalentMaterialData2.TargetCost.itemId)
				{
					cellHeroTalentMaterialData2.TargetCost.itemNum += cellHeroTalentMaterialData.TargetCost.itemNum;
					MergeCompoundMaterial(cellHeroTalentMaterialData2, cellHeroTalentMaterialData);
					cellList.RemoveAt(num);
					break;
				}
			}
		}
		for (int i = 0; i < cellList.Count; i++)
		{
			CellHeroTalentMaterialData cellHeroTalentMaterialData3 = cellList.get_Item(i);
			if (AzurWorld.ItemMgr.GetItemNum(cellHeroTalentMaterialData3.TargetCost.itemType, cellHeroTalentMaterialData3.TargetCost.itemId) >= cellHeroTalentMaterialData3.TargetCost.itemNum)
			{
				cellHeroTalentMaterialData3.MaterialType = CellHeroTalentMaterialData.EMaterialType.Enough;
				continue;
			}
			List<RewardData> compoundMaterial = cellHeroTalentMaterialData3.CompoundMaterial;
			if (compoundMaterial != null && compoundMaterial.Count > 0)
			{
				cellHeroTalentMaterialData3.MaterialType = CellHeroTalentMaterialData.EMaterialType.CanCompound;
			}
			else
			{
				cellHeroTalentMaterialData3.MaterialType = CellHeroTalentMaterialData.EMaterialType.FindJump;
			}
		}
	}

	private void MergeCompoundMaterial(CellHeroTalentMaterialData targetCell, CellHeroTalentMaterialData sourceCell)
	{
		if (sourceCell.CompoundMaterial == null || sourceCell.CompoundMaterial.Count == 0)
		{
			return;
		}
		int count = targetCell.CompoundMaterial.Count;
		if (targetCell.CompoundMaterial == null)
		{
			targetCell.CompoundMaterial = new List<RewardData>();
		}
		for (int i = 0; i < sourceCell.CompoundMaterial.Count; i++)
		{
			RewardData item = sourceCell.CompoundMaterial.get_Item(i);
			bool flag = false;
			for (int j = 0; j < count; j++)
			{
				RewardData value = targetCell.CompoundMaterial.get_Item(j);
				if (value.itemType == item.itemType && value.itemId == item.itemId)
				{
					value.itemNum += item.itemNum;
					flag = true;
					targetCell.CompoundMaterial.set_Item(j, value);
					break;
				}
			}
			if (!flag)
			{
				targetCell.CompoundMaterial.Add(item);
			}
		}
	}

	private void OnClick_Close()
	{
		UIManager.Close(name);
	}

	private void OnClick_UseGift(bool isOn)
	{
		m_IsUseGift = isOn;
		UpdateCosts();
	}

	private void OnClick_Confirm()
	{
		if (m_IsRuneEquipRequestPending || m_EquipSlotIds.Count == 0)
		{
			return;
		}
		List<TypeItem> list = new List<TypeItem>(10);
		for (int i = 0; i < cellParams.Count; i++)
		{
			CellHeroTalentMaterialData cellHeroTalentMaterialData = cellParams.get_Item(i);
			List<RewardData> compoundMaterial = cellHeroTalentMaterialData.CompoundMaterial;
			RewardData targetCost = cellHeroTalentMaterialData.TargetCost;
			if (cellHeroTalentMaterialData.MaterialType == CellHeroTalentMaterialData.EMaterialType.CanCompound)
			{
				if (targetCost.itemType == 3 && TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(cellHeroTalentMaterialData.TargetCost.itemId).type == 424)
				{
					foreach (RewardData item4 in compoundMaterial)
					{
						if (TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(item4.itemId).type == 424)
						{
							TypeItem item = new TypeItem
							{
								itemId = (uint)item4.itemId,
								itemNum = (uint)item4.itemNum,
								itemType = (uint)item4.itemType
							};
							list.Add(item);
						}
					}
					continue;
				}
				uint itemNum = (uint)AzurWorld.ItemMgr.GetItemNum(targetCost.itemType, targetCost.itemId);
				if (itemNum != 0)
				{
					TypeItem item2 = new TypeItem
					{
						itemId = (uint)targetCost.itemId,
						itemNum = itemNum,
						itemType = (uint)targetCost.itemType
					};
					list.Add(item2);
				}
			}
			if (cellHeroTalentMaterialData.MaterialType == CellHeroTalentMaterialData.EMaterialType.Enough && compoundMaterial != null)
			{
				TypeItem item3 = new TypeItem
				{
					itemId = (uint)targetCost.itemId,
					itemNum = (uint)targetCost.itemNum,
					itemType = (uint)targetCost.itemType
				};
				list.Add(item3);
			}
		}
		TypeItem[] costItems = list.ToArray();
		m_IsRuneEquipRequestPending = true;
		AzurWorld.heroMgr.RequestHeroRuneEquip(heroGuid, m_EquipSlotIds.ToArray(), costItems, m_IsUseGift, (int code, object response) =>
		{
			if (code == 0)
			{
				UIManager.Close(name);
				UIManager.Close("pageHeroTalentInfo");
				UIManager.Close("pageAutoRuneConfirm");
			}
			else
			{
				m_IsRuneEquipRequestPending = false;
				UpdateCosts();
			}
		});
	}

	private void OnClick_NotEnoughMaterial()
	{
		AzurWorld.FlymsgManager.ShowNormalMsgByKey("notice_stargift_auto_material_not_enough");
	}

	private void OnOpenForGamepad()
	{
		UIPageAreaStateMachine.instance.AddKeyListener(name, "Default", EInputKeyType.EGamepadUI_R3, OnGamepadR3);
	}

	private void OnCloseForGamepad()
	{
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "Default", EInputKeyType.EGamepadUI_R3, OnGamepadR3);
	}

	private void OnGamepadR3(bool _)
	{
		SwitchGamepadArea(isPush: true);
	}

	private void SwitchGamepadArea(bool isPush)
	{
		if (!bShow)
		{
			return;
		}
		Dictionary<GameObject, CellHeroTalentMaterialFill> cells = m_lstCostCellHeroTalentMaterialFillTable.GetCells();
		if (cells == null || cells.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<GameObject, CellHeroTalentMaterialFill> item in cells)
		{
			item.Value.SetBtnListBeNav(isPush);
		}
		if (isPush)
		{
			UIPageAreaStateMachine.instance.PushArea(name, "CellNav");
		}
		else
		{
			UIPageAreaStateMachine.instance.PopArea(name, "CellNav");
		}
	}

	public void OnEsc()
	{
		if (InputManager.IsEnableGamePad && UIPageAreaStateMachine.instance.IsCurrentArea(name, "CellNav"))
		{
			SwitchGamepadArea(isPush: false);
		}
		else
		{
			UIManager.Close(name);
		}
	}
}
