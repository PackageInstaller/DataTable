using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Modules;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Cysharp.Text;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using XLua;

namespace Azur.Gameplay.UI;

public class ModuleTaskSubmit : UIModule
{
	private class Const
	{
		public const int TargetItem = 2501;

		public const int TypeItem = 2513;

		public const int ChooseItem = 2514;
	}

	private const string CHOOSE_MAIN_AREA = "chooseMainArea";

	private const string CHOOSE_SUBMIT_AREA = "chooseSubmitArea";

	private const string ITEM_AREA = "itemArea";

	private const string SUBMIT_AREA = "submitArea";

	private ModuleFormationPetProperty m_ModuleFormationPetProperty;

	private ModuleBagTip m_ModuleBagTip;

	private TableForLList<CellSubmitBase, CellSubmitOptionsBase> m_BagItemList = new TableForLList<CellSubmitBase, CellSubmitOptionsBase>();

	private TableForLList<CellSubmitBase, CellSubmitOptionsBase> m_SubmitItemList = new TableForLList<CellSubmitBase, CellSubmitOptionsBase>();

	private List<GenericItemInfo> m_ItemInfos = new List<GenericItemInfo>();

	private List<GenericItemInfo> m_SubmitInfosCache = new List<GenericItemInfo>();

	private TaskSubmitUIData m_SubmitData;

	private bool m_CanSubmit;

	private int m_SelectedCount;

	private UIInputActionBinding m_PageInputBinding;

	private UINavigationBinding m_PageNavBinding;

	private InputManager.KeyCallback m_SquareKeyCallback;

	private InputManager.KeyCallback m_R3KeyCallback;

	private GameObject m_R3Icon;

	private string m_curMainArea;

	private string m_curSubmitArea;

	public ModuleTaskSubmitReference mono { get; private set; }

	public PageTaskSubmitOptions openOptions { get; private set; }

	private List<CellSubmitOptionsBase> m_BagItemListData => m_BagItemList.optionsList;

	private List<CellSubmitOptionsBase> m_SubmitItemListData => m_SubmitItemList.optionsList;

	private int m_needCount => m_SubmitData.data.itemCount;

	public string curMainArea => m_curMainArea;

	public override void Created()
	{
	}

	public override void Initialize(GameObject p1)
	{
		base.Initialize(p1);
		mono = gameObject.GetComponent<ModuleTaskSubmitReference>();
		BindButton(mono.fastSelectButton, OnFastSelectClick);
		BindButton(mono.submitButton, OnSubmitClick);
		BindButton(mono.submitButton_Large, OnSubmitClick);
		BindButton(mono.bgButton, OnBgButtonClick);
		m_PageInputBinding = gameObject.GetComponentInParent<UIInputActionBinding>();
		m_PageNavBinding = gameObject.GetComponentInParent<UINavigationBinding>();
		m_ModuleFormationPetProperty = AddModule<ModuleFormationPetProperty, GameObject>(this, mono.moduleFormationPetProperty);
		m_ModuleBagTip = AddModule<ModuleBagTip, GameObject>(this, mono.moduleBagTip);
		HideInfo();
	}

	public void UnregisterListener()
	{
		EventAdapter<EBagEvent>.GetInstance().UnregisterEvent(EBagEvent.BagChange, OnBagChange);
		foreach (CellSubmitBase item in m_BagItemList.GetItems())
		{
			item.UnregisterListener();
		}
		foreach (CellSubmitBase item2 in m_SubmitItemList.GetItems())
		{
			item2.UnregisterListener();
		}
		if (m_PageInputBinding != null)
		{
			if (m_SquareKeyCallback != null)
			{
				UIPageAreaStateMachine.instance.RemoveKeyListener(m_PageInputBinding.runtimePageName, m_curMainArea, EInputKeyType.EGamepadUI_Square, m_SquareKeyCallback);
				m_SquareKeyCallback = null;
			}
			if (m_R3KeyCallback != null)
			{
				UIPageAreaStateMachine.instance.RemoveKeyListener(m_PageInputBinding.runtimePageName, m_curMainArea, EInputKeyType.EGamepadUI_R3, m_R3KeyCallback);
				m_R3KeyCallback = null;
			}
		}
	}

	private void OnBagChange(EBagEvent e, VarList varList)
	{
		RefreshSubmitItemsCurCount();
	}

	private void RefreshSubmitItemsCurCount()
	{
		if (m_SubmitData.needSelect || !m_SubmitData.canStack)
		{
			return;
		}
		m_CanSubmit = true;
		foreach (CellSubmitBase item in m_SubmitItemList.GetItems())
		{
			if (item.itemId != 0 && item.options.itemShowType == ESubmitItemShowType.SubmitTarget)
			{
				int itemNum = ItemHelper.GetItemConfig(m_SubmitData.data.itemBigType, item.itemId).itemNum;
				int needCount = item.options.needCount;
				int num = math.min(itemNum, needCount);
				item.SetCount(num, needCount);
				m_CanSubmit = m_CanSubmit && num >= needCount;
			}
		}
	}

	public void InitModule(PageTaskSubmitOptions options)
	{
		openOptions = options;
		TaskSubmitEventData taskSubmitEventData = AzurWorld.TaskMgr.GetTaskSubmitEventData(options.taskId, options.nodeId, options.npcId);
		if (taskSubmitEventData == null)
		{
			MJLog.LogError(ZString.Format("未找到提交道具任务数据！{0}, {1}, {2}", options.taskId, options.nodeId, options.npcId));
			return;
		}
		LList itemBagList = GetItemBagList(taskSubmitEventData.itemBigType);
		LList itemSubmitList = GetItemSubmitList(taskSubmitEventData.itemBigType);
		m_BagItemList.Init(this, itemBagList);
		m_SubmitItemList.Init(this, itemSubmitList);
		m_SubmitData.data = taskSubmitEventData;
		m_SubmitData.canStack = taskSubmitEventData.itemBigType != EItemType.Pet && taskSubmitEventData.itemBigType != EItemType.PetEgg && taskSubmitEventData.itemBigType != EItemType.Accessory;
		m_SubmitData.showTipsQuality = TDGameExtend.intVal(TDGameTable.GetData("TASK_SUBMIT_ITEM_QUALITY_TIPS"));
		if (taskSubmitEventData.conditionId == 2501)
		{
			m_SubmitData.showType = ESubmitPageShowType.TargetItem;
		}
		else if (taskSubmitEventData.conditionId == 2513)
		{
			m_SubmitData.showType = ESubmitPageShowType.TypeItem;
		}
		else if (taskSubmitEventData.conditionId == 2514)
		{
			m_SubmitData.showType = ESubmitPageShowType.ChooseItem;
		}
		else
		{
			MJLog.LogError(ZString.Format("未知的提交道具类型 {0}", taskSubmitEventData.conditionId));
		}
		m_SubmitData.needSelect = m_SubmitData.showType != ESubmitPageShowType.TargetItem || !m_SubmitData.canStack;
		m_SubmitData.itemShowType = (m_SubmitData.needSelect ? ESubmitItemShowType.Select : ESubmitItemShowType.SubmitTarget);
		InitUI();
		SetGamepadDefaultArea();
		SetupGamepad();
		AddGamepadListener();
		EventAdapter<EBagEvent>.GetInstance().RegisterEvent(EBagEvent.BagChange, OnBagChange);
	}

	private void InitUI()
	{
		GetItemInfos();
		RefreshBagItems();
		RefreshSubmitItems();
		RefreshText();
	}

	private void GetItemInfos()
	{
		m_ItemInfos.Clear();
		EItemType itemBigType = m_SubmitData.data.itemBigType;
		if (m_SubmitData.showType == ESubmitPageShowType.TargetItem)
		{
			if (m_SubmitData.canStack)
			{
				mono.itemBagListObj.SetActive(value: false);
			}
			else
			{
				ItemHelper.GetItemsByItemIds(m_ItemInfos, itemBigType, m_SubmitData.data.itemIds);
			}
		}
		else if (m_SubmitData.showType == ESubmitPageShowType.TypeItem)
		{
			ItemHelper.GetItemsByType(m_ItemInfos, itemBigType, m_SubmitData.data.itemSmallType);
		}
		else if (m_SubmitData.showType == ESubmitPageShowType.ChooseItem)
		{
			ItemHelper.GetItemsByItemIds(m_ItemInfos, itemBigType, m_SubmitData.data.itemIds);
		}
		if (m_SubmitData.data.itemBigType == EItemType.Pet || !m_SubmitData.canStack)
		{
			mono.bottomListContentBg.SetActive(value: false);
		}
		else
		{
			mono.bottomListContentBg.SetActive(value: true);
		}
	}

	private void RefreshBagItems()
	{
		m_BagItemListData.Clear();
		int itemBigType = (int)m_SubmitData.data.itemBigType;
		foreach (GenericItemInfo itemInfo in m_ItemInfos)
		{
			CellSubmitOptionsBase item = new CellSubmitOptionsBase
			{
				itemType = m_SubmitData.data.itemBigType,
				itemId = itemInfo.itemId,
				itemNum = itemInfo.itemNum,
				curCount = 0,
				quality = itemInfo.quality,
				guid = itemInfo.guid,
				itemShowType = ESubmitItemShowType.Select,
				itemSubType = itemBigType,
				clickCallback = OnBagItemAddClick,
				longPressCallback = OnBagItemAddClick,
				clickRemoveCallback = OnBagItemRemoveClick,
				activeMask = itemInfo.hide
			};
			m_BagItemListData.Add(item);
		}
		m_BagItemListData.Sort(CellSubmitOptionsBase.CompareOptions);
		m_BagItemList.ReloadData();
		mono.emptyObj.SetActive(m_BagItemListData.Count == 0);
	}

	private void RefreshSubmitItems()
	{
		m_SubmitItemListData.Clear();
		m_CanSubmit = false;
		m_SelectedCount = 0;
		if (!m_SubmitData.needSelect)
		{
			int num = 0;
			foreach (TaskSubItemData itemData in m_SubmitData.data.itemDatas)
			{
				int num2 = 0;
				if (m_SubmitData.canStack)
				{
					num2 = math.min(ItemHelper.GetItemConfig(m_SubmitData.data.itemBigType, itemData.itemId).itemNum, itemData.count);
				}
				num += num2;
				CellSubmitOptionsBase item = new CellSubmitOptionsBase
				{
					itemType = m_SubmitData.data.itemBigType,
					itemId = itemData.itemId,
					needCount = itemData.count,
					curCount = num2,
					itemShowType = m_SubmitData.itemShowType,
					clickCallback = OnSubmitItemAddClick,
					clickRemoveCallback = OnSubmitItemRemoveClick,
					showInfoTipsEntrance = 1
				};
				m_SubmitItemListData.Add(item);
			}
			m_CanSubmit = num >= m_needCount;
		}
		else
		{
			for (int i = 0; i < m_SubmitData.data.itemCount; i++)
			{
				CellSubmitOptionsBase item2 = new CellSubmitOptionsBase
				{
					itemType = m_SubmitData.data.itemBigType,
					itemShowType = ESubmitItemShowType.WaitAdd
				};
				m_SubmitItemListData.Add(item2);
			}
		}
		m_SubmitItemList.ReloadData();
	}

	private void RefreshText()
	{
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(openOptions.taskId);
		mono.txtTitle.SetText(data.name.value);
		TDTaskTarget data2 = TDBaseTable<TDTaskTargetTable, TDTaskTarget, long>.GetData(m_SubmitData.data.conditionInfoId);
		if (data2 != null)
		{
			mono.txtDesc.SetText(data2.deliverText.value);
		}
		bool flag = m_SubmitData.showType != ESubmitPageShowType.TargetItem || (m_SubmitData.showType == ESubmitPageShowType.TargetItem && m_SubmitData.data.itemBigType == EItemType.Pet);
		mono.txtConditionObj.SetActive(flag);
		mono.submitBg.SetActive(!flag);
		if (flag)
		{
			List<TaskInfoData> nodeInfoParam = AzurWorld.TaskMgr.GetNodeInfoParam(openOptions.taskId, openOptions.nodeId);
			if (nodeInfoParam != null && nodeInfoParam.Count > 0)
			{
				if (data2.desc != null)
				{
					m_SubmitData.conditionDesc = data2.desc.value;
					SetConditionDesc(m_SubmitData.conditionDesc, 0, m_needCount);
				}
			}
			else
			{
				MJLog.LogError(ZString.Format("No NodeInfoParam {0}, {1}", openOptions.taskId, openOptions.nodeId));
			}
		}
		mono.btnsToogle.isOn = m_SubmitData.needSelect;
	}

	private void SetConditionDesc(string desc, int curNum, int maxNum)
	{
		string arg = ((curNum < maxNum) ? "#ff878f" : "#a1ffd2");
		if (desc != null)
		{
			if (m_SubmitData.showType == ESubmitPageShowType.TargetItem && m_SubmitData.data.itemBigType == EItemType.Pet)
			{
				mono.txtConditionDesc.SetText(desc);
			}
			else
			{
				mono.txtConditionDesc.SetTextFormat("{0}  <color={1}>{2}/{3}</color>", desc, arg, curNum, maxNum);
			}
		}
	}

	private void RefreshConditionDesc()
	{
		SetConditionDesc(m_SubmitData.conditionDesc, GetCurrentSubmitNumber(), m_needCount);
	}

	private int GetMaxSelectNumber(int itemId)
	{
		int num = 0;
		int num2 = 0;
		if (m_SubmitData.showType == ESubmitPageShowType.TargetItem)
		{
			foreach (TaskSubItemData itemData in m_SubmitData.data.itemDatas)
			{
				if (itemData.itemId == itemId)
				{
					num = itemData.count;
					break;
				}
			}
			num2 = GetCurrentSubmitNumber(itemId);
			return num - num2;
		}
		num2 = GetCurrentSubmitNumber();
		return m_SubmitData.data.itemCount - num2;
	}

	private int GetCurrentSubmitNumber(int itemId = 0)
	{
		int num = 0;
		foreach (CellSubmitBase item in m_SubmitItemList.GetItems())
		{
			int itemId2 = item.itemId;
			if (itemId2 != 0 && (itemId == 0 || itemId2 == itemId))
			{
				num += item.GetCount();
			}
		}
		return num;
	}

	private CellSubmitBase GetBagItem(LuaTable cellTable)
	{
		GameObject go = cellTable.Get<GameObject>("gameObject");
		return m_BagItemList.GetItemByObject(go);
	}

	private CellSubmitBase GetSubmitItem(LuaTable cellTable)
	{
		GameObject go = cellTable.Get<GameObject>("gameObject");
		return m_SubmitItemList.GetItemByObject(go);
	}

	private CellSubmitBase GetBagItemBySubmitCell(LuaTable submitCellTable)
	{
		CellSubmitBase submitItem = GetSubmitItem(submitCellTable);
		foreach (CellSubmitBase item in m_BagItemList.GetItems())
		{
			if (item.itemId == submitItem.itemId && item.guid == submitItem.guid)
			{
				return item;
			}
		}
		return null;
	}

	private void OnBagItemAddClick(LuaTable cellTable)
	{
		CellSubmitBase bagItem = GetBagItem(cellTable);
		if (!bagItem.canSubmit && bagItem.options.itemType == EItemType.Pet)
		{
			HandleLimitPet(bagItem);
			return;
		}
		OnBagItemAdd(bagItem, 1);
		ShowInfo(bagItem);
	}

	private void HandleLimitPet(CellSubmitBase item)
	{
		if (GetMaxSelectNumber(item.itemId) <= 0)
		{
			WorldAdapter.ShowFlyMsg("tips_task_submitpet_enough", isWordsKey: true);
			return;
		}
		if (item.maxCount <= item.selectCount)
		{
			WorldAdapter.ShowFlyMsg("ui_task_submit_none", isWordsKey: true);
			return;
		}
		PetData petItem = AzurWorld.petMgr.GetPetItem(item.guid);
		if (petItem == null)
		{
			return;
		}
		string empty = string.Empty;
		if (petItem.isLock)
		{
			empty = "notice_task_submitpet_lock";
		}
		else
		{
			switch (petItem.GetGamePlayStatus())
			{
			default:
				return;
			case PetState.PetWorking:
			case PetState.PetResting:
			case PetState.PetHub:
				empty = "notice_task_submitpet_work";
				break;
			case PetState.PetRoulette:
			case PetState.PetRide:
				empty = "notice_task_submitpet_mount";
				break;
			case PetState.PetHero:
				empty = "notice_task_submitpet_equip";
				break;
			case PetState.PetPuzzleRoulette:
				return;
			}
		}
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		pageCommonTipParams.txtContent = TDWordsTable.Get(empty);
		pageCommonTipParams.confirmCallback = () =>
		{
			LuaShitManager.PetManager.DoAction("clearAllKiboLimitState", item.guid);
			item.options.activeMask = false;
			item.Refresh(forceClear: true);
			OnBagItemAdd(item, 1);
		};
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void OnBagItemAdd(CellSubmitBase item, int changeValue)
	{
		if (!item.canSubmit)
		{
			return;
		}
		int maxSelectNumber = GetMaxSelectNumber(item.itemId);
		if (maxSelectNumber <= 0)
		{
			if (item.options.itemType == EItemType.Pet)
			{
				WorldAdapter.ShowFlyMsg("tips_task_submitpet_enough", isWordsKey: true);
			}
			else
			{
				WorldAdapter.ShowFlyMsg("ui_task_submit_enough", isWordsKey: true);
			}
			return;
		}
		if (item.maxCount <= item.selectCount)
		{
			WorldAdapter.ShowFlyMsg("ui_task_submit_none", isWordsKey: true);
			return;
		}
		int num = math.min(math.min(maxSelectNumber, item.maxCount - item.selectCount), changeValue);
		int count = item.selectCount + num;
		item.SetCount(count, m_needCount);
		bool flag = false;
		if (m_SubmitData.canStack)
		{
			foreach (CellSubmitBase item2 in m_SubmitItemList.GetItems())
			{
				if (item2.itemId == item.itemId)
				{
					item2.SetCount(item2.GetCount() + num, m_needCount);
					flag = true;
				}
			}
		}
		if (!flag)
		{
			CellSubmitOptionsBase cellSubmitOptionsBase = new CellSubmitOptionsBase
			{
				itemType = m_SubmitData.data.itemBigType,
				itemId = item.itemId,
				itemNum = item.maxCount,
				needCount = 0,
				curCount = num,
				clickCallback = OnSubmitItemAddClick,
				clickRemoveCallback = OnSubmitItemRemoveClick,
				itemShowType = m_SubmitData.itemShowType,
				guid = item.guid
			};
			foreach (CellSubmitBase item3 in m_SubmitItemList.GetItems())
			{
				if (item3.itemId == 0)
				{
					item3.ResetData(cellSubmitOptionsBase);
					item3.Refresh(forceClear: true);
					item3.SetCount(num, m_needCount);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				AddSubmitCell(cellSubmitOptionsBase);
			}
		}
		int currentSubmitNumber = GetCurrentSubmitNumber();
		SetConditionDesc(m_SubmitData.conditionDesc, currentSubmitNumber, m_needCount);
		m_CanSubmit = currentSubmitNumber >= m_needCount;
		if (m_SubmitData.showType == ESubmitPageShowType.ChooseItem)
		{
			m_R3Icon.SetActive(currentSubmitNumber > 0);
		}
	}

	private void AddSubmitCell(CellSubmitOptionsBase options)
	{
		m_SubmitItemListData.Add(options);
		m_SubmitItemList.ReloadData();
	}

	private void OnBagItemRemoveClick(LuaTable cellTable)
	{
		HideInfo();
		CellSubmitBase bagItem = GetBagItem(cellTable);
		OnBagItemRemove(bagItem, -1);
	}

	private void OnBagItemRemove(CellSubmitBase item, int changeValue)
	{
		HideInfo();
		m_CanSubmit = false;
		int count = item.GetCount() + changeValue;
		item.SetCount(count, m_needCount);
		CellSubmitBase cellSubmitBase = null;
		int num = 0;
		int num2 = 0;
		foreach (CellSubmitBase item2 in m_SubmitItemList.GetItems())
		{
			if (item2.itemId == item.itemId && item2.guid == item.guid)
			{
				cellSubmitBase = item2;
				item2.SetCount(item2.GetCount() + changeValue, m_needCount);
				num = num2;
				break;
			}
			num2++;
		}
		if (m_SubmitData.needSelect && cellSubmitBase != null && cellSubmitBase.selectCount <= 0)
		{
			CellSubmitOptionsBase cellSubmitOptionsBase = m_SubmitItemList.optionsList.get_Item(num);
			cellSubmitOptionsBase.OnReset();
			cellSubmitOptionsBase.itemType = item.options.itemType;
			cellSubmitOptionsBase.itemShowType = ESubmitItemShowType.WaitAdd;
			m_SubmitItemList.MoveItemToLast(cellSubmitBase.gameObject, num);
		}
		RefreshConditionDesc();
		if (m_SubmitData.showType == ESubmitPageShowType.ChooseItem)
		{
			m_R3Icon.SetActive(GetCurrentSubmitNumber() > 0);
			if (UIPageAreaStateMachine.instance.CurrentState is PageAreaState { areaName: "chooseSubmitArea" })
			{
				UIPageAreaStateMachine.instance.Pop();
			}
		}
	}

	private void OnSubmitItemAddClick(LuaTable submitCell)
	{
		HideInfo();
		CellSubmitBase submitItem = GetSubmitItem(submitCell);
		ShowInfo(submitItem);
		OnSubmitItemRemoveClick(submitCell);
	}

	private void OnSubmitItemRemoveClick(LuaTable submitCell)
	{
		HideInfo();
		if (m_SubmitData.needSelect)
		{
			CellSubmitBase bagItemBySubmitCell = GetBagItemBySubmitCell(submitCell);
			if (bagItemBySubmitCell != null)
			{
				OnBagItemRemove(bagItemBySubmitCell, -1);
			}
		}
	}

	private void OnFastSelectClick()
	{
		HideInfo();
		foreach (CellSubmitBase item in m_BagItemList.GetItems())
		{
			int maxSelectNumber = GetMaxSelectNumber(item.itemId);
			int num = math.min(item.maxCount - item.selectCount, maxSelectNumber);
			if (num > 0)
			{
				OnBagItemAdd(item, num);
			}
		}
	}

	private void OnSubmitClick()
	{
		HideInfo();
		if (!m_CanSubmit)
		{
			if (m_SubmitData.data.itemBigType == EItemType.Pet)
			{
				WorldAdapter.ShowFlyMsg("tips_task_submitpet_notenough", isWordsKey: true);
			}
			else
			{
				WorldAdapter.ShowFlyMsg("ui_task_submit_not", isWordsKey: true);
			}
		}
		else if (HasGreaterQuality())
		{
			PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
			pageCommonTipParams.txtTitle = TDWordsTable.GetValue("ui_task_submit_confirm");
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_task_submit_quality");
			pageCommonTipParams.confirmCallback = ConfirmSubmit;
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
		else if (m_SubmitData.data.itemBigType == EItemType.Pet)
		{
			PageCommonTipParams pageCommonTipParams2 = ClassManager.Get<PageCommonTipParams>();
			pageCommonTipParams2.txtTitle = TDWordsTable.GetValue("ui_task_submit_confirm");
			pageCommonTipParams2.txtContent = TDWordsTable.GetValue("ui_task_submit_pet");
			pageCommonTipParams2.confirmCallback = ConfirmSubmit;
			GameUtil.ShowCommonTip(pageCommonTipParams2);
		}
		else
		{
			ConfirmSubmit();
		}
	}

	private void ConfirmSubmit()
	{
		m_SubmitInfosCache.Clear();
		if (m_SubmitData.needSelect)
		{
			foreach (CellSubmitBase item in m_SubmitItemList.GetItems())
			{
				if (item.itemId != 0 && item.selectCount > 0)
				{
					m_SubmitInfosCache.Add(new GenericItemInfo
					{
						itemBigType = m_SubmitData.data.itemBigType,
						itemId = item.itemId,
						guid = item.guid,
						itemNum = item.selectCount
					});
				}
			}
		}
		ItemHelper.ReqSubmitItem(m_SubmitData.showType, openOptions.taskId, openOptions.nodeId, m_SubmitData.data.indexInNode, m_SubmitInfosCache, null);
		UIManager.Close("pageTaskSubmit");
	}

	private bool HasGreaterQuality()
	{
		foreach (CellSubmitBase item in m_SubmitItemList.GetItems())
		{
			if (item.itemId != 0 && item.selectCount > 0 && item.quality >= m_SubmitData.showTipsQuality)
			{
				return true;
			}
		}
		return false;
	}

	private void OnBgButtonClick()
	{
		HideInfo();
	}

	private void ShowInfo(CellSubmitBase item)
	{
		try
		{
			EItemType itemBigType = m_SubmitData.data.itemBigType;
			switch (itemBigType)
			{
			case EItemType.Currency:
			case EItemType.HomeBuilding:
				break;
			case EItemType.Pet:
				ShowPetInfo(item.guid);
				m_ModuleBagTip.Hide();
				m_ModuleFormationPetProperty.gameObject.SetActive(value: true);
				break;
			default:
				m_ModuleBagTip.SetDataByItemType(itemBigType, item.itemId, item.guid);
				m_ModuleBagTip.SetActive(active: true);
				m_ModuleFormationPetProperty.Hide();
				break;
			}
		}
		catch (Exception ex)
		{
			MJLog.LogError(ex.ToString());
		}
	}

	private void HideInfo()
	{
		m_ModuleFormationPetProperty?.Hide();
		m_ModuleBagTip?.Hide();
	}

	private void ShowPetInfo(ulong guid)
	{
		ModuleFormationPetPropertyOptions moduleFormationPetPropertyOptions = ClassManager.Get<ModuleFormationPetPropertyOptions>();
		moduleFormationPetPropertyOptions.guid = guid;
		moduleFormationPetPropertyOptions.arrowActive = true;
		m_ModuleFormationPetProperty.InitModules(moduleFormationPetPropertyOptions);
		ClassManager.Free(moduleFormationPetPropertyOptions);
	}

	private static void BindButton(LButton button, UnityAction action)
	{
		button.onClick.RemoveListener(action);
		button.onClick.AddListener(action);
	}

	private void AddGamepadListener()
	{
		if (m_PageInputBinding == null || m_PageNavBinding == null || m_SubmitData.showType != ESubmitPageShowType.ChooseItem)
		{
			return;
		}
		m_SquareKeyCallback = (bool isPressed) =>
		{
			GameObject gameObject = EventSystem.current?.currentSelectedGameObject;
			if (!(gameObject == null))
			{
				GameObject gameObject2 = gameObject;
				CellSubmitBase cellSubmitBase = null;
				while (gameObject2 != null)
				{
					cellSubmitBase = m_BagItemList.GetItemByObject(gameObject2);
					if (cellSubmitBase != null)
					{
						break;
					}
					gameObject2 = gameObject2.transform.parent?.gameObject;
				}
				if (cellSubmitBase != null)
				{
					bool flag = false;
					foreach (CellSubmitBase item in m_SubmitItemList.GetItems())
					{
						if (item.itemId == cellSubmitBase.options.itemId && item.guid == cellSubmitBase.options.guid)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						OnBagItemRemove(cellSubmitBase, -1);
					}
				}
			}
		};
		UIPageAreaStateMachine.instance.AddKeyListener(m_PageInputBinding.runtimePageName, "chooseMainArea", EInputKeyType.EGamepadUI_Square, m_SquareKeyCallback);
	}

	private void SetupGamepad()
	{
		if (m_PageInputBinding == null)
		{
			return;
		}
		m_R3KeyCallback = (bool isPressed) =>
		{
			if (m_SubmitItemList.GetItems().Any((CellSubmitBase item) => item.itemId != 0))
			{
				UIPageAreaStateMachine.instance.PushArea(m_PageInputBinding.runtimePageName, m_curSubmitArea);
			}
		};
		UIPageAreaStateMachine.instance.AddKeyListener(m_PageInputBinding.runtimePageName, m_curMainArea, EInputKeyType.EGamepadUI_R3, m_R3KeyCallback);
		Action handler = null;
		handler = () =>
		{
			UIInputActionBinding.BindAreaConfig bindAreaConfig = m_PageInputBinding.FindAreaByName(m_curMainArea);
			if (bindAreaConfig != null)
			{
				CellSubmitBase cellSubmitBase = m_SubmitItemList.GetItems().FirstOrDefault();
				if (cellSubmitBase != null)
				{
					GameObject gameObject = new GameObject("R3Icon", typeof(RectTransform));
					if (m_SubmitItemList.GetItems().Count() >= 4)
					{
						GameObject gameObject2 = ((m_SubmitData.data.itemBigType == EItemType.Pet) ? mono.petSubmitObj : mono.itemSubmitObj);
						float width = gameObject2.GetComponent<RectTransform>().rect.width;
						gameObject.GetComponent<RectTransform>().anchoredPosition = new Vector2((0f - width) * 0.5f, 0f);
						gameObject.transform.SetParent(gameObject2.transform, worldPositionStays: false);
					}
					else
					{
						gameObject.GetComponent<RectTransform>().anchoredPosition = new Vector2(-20f, 0f);
						gameObject.transform.SetParent(cellSubmitBase.gameObject.transform, worldPositionStays: false);
					}
					m_R3Icon = gameObject;
					UIInputActionBinding.InputIconBindConfig item = new UIInputActionBinding.InputIconBindConfig
					{
						iconInputType = EIconInputType.Key,
						inputKeyTypeName = "EGamepadUI_R3",
						anchorType = EAnchorType.Left,
						bindObject = gameObject,
						scale = 1.3f,
						offset = Vector3.zero
					};
					List<UIInputActionBinding.InputIconBindConfig> list = new List<UIInputActionBinding.InputIconBindConfig>();
					if (bindAreaConfig.inputIconBindConfigs != null)
					{
						list.AddRange(bindAreaConfig.inputIconBindConfigs);
					}
					list.Add(item);
					bindAreaConfig.inputIconBindConfigs = list.ToArray();
					if (InputManager.IsEnableGamePad)
					{
						bindAreaConfig.InitIconBindConfigs();
					}
				}
				if (m_SubmitData.showType == ESubmitPageShowType.ChooseItem)
				{
					m_R3Icon.SetActive(value: false);
				}
			}
			m_PageInputBinding.OnInitFinished -= handler;
		};
		m_PageInputBinding.OnInitFinished += handler;
	}

	private void SetGamepadDefaultArea()
	{
		if (m_SubmitData.showType == ESubmitPageShowType.ChooseItem)
		{
			m_curMainArea = "chooseMainArea";
			m_curSubmitArea = "chooseSubmitArea";
		}
		else if (m_SubmitData.data.itemBigType == EItemType.Pet)
		{
			m_curMainArea = "itemArea";
			m_curSubmitArea = "submitArea";
		}
		else
		{
			m_curMainArea = "itemArea";
			m_curSubmitArea = "submitArea";
		}
		if (m_PageInputBinding != null)
		{
			m_PageInputBinding.m_DefaultAreaName = m_curMainArea;
		}
		if (m_PageNavBinding != null)
		{
			m_PageNavBinding.m_DefaultSelectedName = m_curMainArea;
		}
	}

	private LList GetItemBagList(EItemType itemBigType)
	{
		if (itemBigType == EItemType.Pet)
		{
			mono.petBagObj.SetActive(value: true);
			mono.itemBagObj.SetActive(value: false);
			return mono.petBagList;
		}
		mono.petBagObj.SetActive(value: false);
		mono.itemBagObj.SetActive(value: true);
		return mono.itemBagList;
	}

	private LList GetItemSubmitList(EItemType itemBigType)
	{
		if (itemBigType == EItemType.Pet)
		{
			mono.petSubmitObj.SetActive(value: true);
			mono.itemSubmitObj.SetActive(value: false);
			return mono.petSubmitList;
		}
		mono.petSubmitObj.SetActive(value: false);
		mono.itemSubmitObj.SetActive(value: true);
		return mono.itemSubmitList;
	}
}
