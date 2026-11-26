using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;
using XLua;

[CSPage("PageAccessoryStarUpMaterialBag")]
public class PageAccessoryStarUpMaterialBag : Page
{
	public class selectItem
	{
		public int guid;

		public int itemType;

		public int itemId;

		public int itemShowType;

		public int level;

		public int quality;

		public bool bLock;

		public List<(int itemType, int itemId, int itemNum)> decomposes;
	}

	public enum conditionTypeEnum
	{
		NotStrength = 1,
		Normal
	}

	private const string SCROLL_LIST_ACCESSORY = "scrollList_accessory";

	private const string BTN_CLOSE = "btn_close";

	private const string CUR_ITEM_TIP = "cur_item_tip";

	private const string GO_MODULETIP = "go_moduleTip";

	private const string TXT_TYPETITLE = "txt_typeTitle";

	private const string GO_EMPTY = "go_Empty";

	private const string GO_EQUIPCONTENT = "go_EquipContent";

	private LGridViewBinderModuleWrap<CellSubmitItemCS> m_scrollListAccessory;

	private LButtonBinderWrap<UnityAction> m_btnClose;

	private UIBindingBinderWrap<ModuleItemTip> m_curItemTip;

	private GameObjectBinderWrapBool m_goModuleTip;

	private LTextMeshProUGUIBinderWrap<string> m_txtTypeTitle;

	private GameObjectBinderWrapBool m_goEmpty;

	private GameObjectBinderWrapBool m_EquipContent;

	private const string UI_INPUT_ACTION = "UIInputActionBinding";

	private UIInputActionBinding m_uiInputActionBind;

	private List<selectItem> m_selectData;

	private List<selectItem> m_dataList;

	private List<CellSubmitItemParams> m_cellSubmitItemDataList;

	private LuaTable m_bagTipsParam;

	private int columnNum = (AppConfigManager.IsPcPlatformForUI ? 5 : 4);

	private int minLineNum = (AppConfigManager.IsPcPlatformForUI ? 6 : 10);

	private int m_selectGuid;

	private int m_starUpGuid;

	private int m_limitNum;

	private int m_ConditionType;

	private Action<int> m_onClickHandle;

	private Action<int> m_onRemoveHandle;

	private Action m_onClosePage;

	private bool m_hasInvokedCloseCallback;

	private List<int> m_costList;

	private bool isFliterLock;

	private bool m_isInherit;

	private CellSubmitItemCS m_currentSelectCell;

	private const string BOTTOM_GROUP_NOT_PUT_IN = "NotPutIn";

	private const string BOTTOM_GROUP_PUT_IN = "PutIn";

	public override void BindComponent()
	{
		base.BindComponent();
		m_scrollListAccessory = new LGridViewBinderModuleWrap<CellSubmitItemCS>("scrollList_accessory", bind, this);
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_curItemTip = new UIBindingBinderWrap<ModuleItemTip>("cur_item_tip", bind, this);
		m_goModuleTip = new GameObjectBinderWrapBool("go_moduleTip", bind);
		m_uiInputActionBind = bind.GetComponent<UIInputActionBinding>("UIInputActionBinding");
		m_txtTypeTitle = new LTextMeshProUGUIBinderWrap<string>("txt_typeTitle", bind);
		m_goEmpty = new GameObjectBinderWrapBool("go_Empty", bind);
		m_EquipContent = new GameObjectBinderWrapBool("go_EquipContent", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_scrollListAccessory.Dispose();
	}

	public override void Created()
	{
		m_scrollListAccessory.SetOnAddAction(OnCellSubmitItemRefresh);
		m_btnClose.Add = OnClosePage;
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		m_hasInvokedCloseCallback = false;
		m_costList = new List<int>();
		m_dataList = new List<selectItem>();
		LuaTable luaTable = null;
		if (!(options is LuaUIOptions))
		{
			return;
		}
		luaTable = (options as LuaUIOptions).table;
		m_starUpGuid = luaTable.SafeGet<int>("guid");
		m_limitNum = luaTable.SafeGet<int>("limitNum");
		m_onClickHandle = luaTable.SafeGet<Action<int>>("onClickHandle");
		m_onRemoveHandle = luaTable.SafeGet<Action<int>>("onRemoveHandle");
		m_onClosePage = luaTable.SafeGet<Action>("onClosePage");
		isFliterLock = luaTable.SafeGet<bool>("isFliterLock");
		m_isInherit = luaTable.SafeGet<bool>("isInherit");
		LuaTable luaTable2 = luaTable.SafeGet<LuaTable>("costList");
		LuaTable luaTable3 = luaTable.SafeGet<LuaTable>("bagList");
		if (luaTable2 != null)
		{
			for (int i = 0; i < luaTable2.Length; i++)
			{
				int num = i + 1;
				int item = luaTable2.SafeGet<int>(num);
				m_costList.Add(item);
			}
		}
		if (luaTable3 == null)
		{
			return;
		}
		for (int j = 0; j < luaTable3.Length; j++)
		{
			int num2 = j + 1;
			LuaTable luaTable4 = luaTable3.SafeGet<LuaTable>(num2);
			if (luaTable4 != null)
			{
				selectItem item2 = new selectItem
				{
					guid = luaTable4.SafeGet<int>("guid"),
					itemType = luaTable4.SafeGet<int>("itemType"),
					itemId = luaTable4.SafeGet<int>("itemId"),
					quality = luaTable4.SafeGet<int>("quality"),
					level = luaTable4.SafeGet<int>("level"),
					bLock = luaTable4.SafeGet<bool>("bLock")
				};
				m_dataList.Add(item2);
			}
		}
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_txtTypeTitle.Value = (m_isInherit ? TDWordsTable.GetData("ui_accessory_inherit_text_material_list_title").words.value : TDWordsTable.GetData("ui_accessory_upgrade_text_material_list_title").words.value);
		insertArrayDataList(m_dataList);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "Default", EInputKeyType.EGamepadUI_Square, OnSquareCallBack);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		UIManager.RegisterEvent(EUIStatus.Closed, OnRefreshAccessory);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.AccessoryLockChange, OnAccessoryLockChanged);
	}

	public override void OnClose()
	{
		m_goModuleTip.Value = false;
		InvokeClosePageCallback();
		UIManager.UnregisterEvent(EUIStatus.Closed, OnRefreshAccessory);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.AccessoryLockChange, OnAccessoryLockChanged);
		base.OnClose();
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "Default", EInputKeyType.EGamepadUI_Square, OnSquareCallBack);
	}

	private void OnRefreshAccessory(EUIStatus id, VarList varList)
	{
		if (!(varList.GetString(0) != "pageReward"))
		{
			RefreshAccessoryList();
		}
	}

	private void OnAccessoryLockChanged(EBagEvent events, VarList varList)
	{
		int num = varList.GetInt(0);
		bool flag = varList.GetBool(1);
		if (m_dataList != null)
		{
			foreach (selectItem data in m_dataList)
			{
				if (data != null && data.guid == num)
				{
					data.bLock = flag;
					break;
				}
			}
		}
		if (m_cellSubmitItemDataList != null)
		{
			foreach (CellSubmitItemParams cellSubmitItemData in m_cellSubmitItemDataList)
			{
				if (cellSubmitItemData != null && cellSubmitItemData.guid == num)
				{
					cellSubmitItemData.bLock = flag;
					break;
				}
			}
		}
		CellSubmitItemCS cellSubmitItemCS = null;
		Dictionary<GameObject, CellSubmitItemCS> cells = m_scrollListAccessory.GetCells();
		if (cells != null)
		{
			foreach (CellSubmitItemCS value in cells.Values)
			{
				if (value?.m_data != null && value.m_data.guid == num)
				{
					value.m_data.bLock = flag;
					value.getCellIcon().Value?.setLockState(flag);
					cellSubmitItemCS = value;
					break;
				}
			}
		}
		if (!flag || !isFliterLock)
		{
			return;
		}
		bool item = getIsSelectList(num).isSelected;
		if (item && cellSubmitItemCS != null)
		{
			clearSelectCell(cellSubmitItemCS);
			return;
		}
		if (item)
		{
			clearSelectIdCell(num);
		}
		m_onRemoveHandle?.Invoke(num);
	}

	private void RefreshAccessoryList()
	{
		AccessoryManager.AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory(m_starUpGuid);
		if (accessory == null)
		{
			return;
		}
		List<selectItem> list = new List<selectItem>();
		foreach (AccessoryManager.AccessoryItem value in AzurWorld.AccessoryMgr.getHeroAccessory().Values)
		{
			if (value.guid == accessory.guid || value.wearHero != 0L || value.accessoryId != accessory.accessoryId)
			{
				continue;
			}
			if (m_limitNum > 0)
			{
				if (value.grade != 0)
				{
					continue;
				}
			}
			else if (value.quality == 0 || value.quality <= accessory.quality)
			{
				continue;
			}
			list.Add(new selectItem
			{
				guid = value.guid,
				itemType = 15,
				itemId = value.accessoryId,
				quality = (int)value.quality,
				level = value.level,
				bLock = value.bLock
			});
		}
		list.Sort((selectItem left, selectItem right) =>
		{
			int num;
			if (m_limitNum == 0)
			{
				num = right.quality.CompareTo(left.quality);
				if (num != 0)
				{
					return num;
				}
			}
			num = left.level.CompareTo(right.level);
			if (num != 0)
			{
				return num;
			}
			if (m_limitNum > 0)
			{
				num = left.quality.CompareTo(right.quality);
				if (num != 0)
				{
					return num;
				}
			}
			return left.guid.CompareTo(right.guid);
		});
		m_costList.Clear();
		if (m_selectData != null)
		{
			foreach (selectItem selectDatum in m_selectData)
			{
				m_costList.Add(selectDatum.guid);
			}
		}
		m_dataList = list;
		m_selectData = null;
		insertArrayDataList(m_dataList, isReload: true);
	}

	public void insertArrayDataList(List<selectItem> dataList, bool isReload = false)
	{
		if (dataList == null)
		{
			dataList = new List<selectItem>();
		}
		if (m_selectData == null)
		{
			m_selectData = new List<selectItem>();
		}
		else
		{
			m_selectData.Clear();
		}
		bool flag = dataList.Count > 0;
		m_goEmpty.Value = !flag;
		m_EquipContent.Value = flag;
		int b = Mathf.CeilToInt((float)dataList.Count / (float)columnNum);
		b = Mathf.Max(minLineNum, b);
		List<CellSubmitItemParams> list = new List<CellSubmitItemParams>();
		int count = dataList.Count;
		int num = b * columnNum;
		for (int i = 0; i < num; i++)
		{
			CellSubmitItemParams item;
			if (i < count)
			{
				selectItem selectItem2 = dataList.get_Item(i);
				bool isSelect = false;
				AccessoryManager.AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory(selectItem2.guid);
				if (!accessory.bLock || !isFliterLock)
				{
					foreach (int cost in m_costList)
					{
						if (selectItem2.guid == cost)
						{
							isSelect = true;
							updateSmeltingAccessory(cost);
							break;
						}
					}
				}
				item = new CellSubmitItemParams
				{
					guid = selectItem2.guid,
					itemType = selectItem2.itemType,
					itemId = selectItem2.itemId,
					itemShowType = 2,
					quality = selectItem2.quality,
					isSelect = isSelect,
					bLock = accessory.bLock,
					callback = onClickCallBack,
					selectCallback = OnCellSelect,
					deselectCallback = OnCellDeselect,
					removeCallback = OnClickRemoveSelectCell
				};
			}
			else
			{
				item = new CellSubmitItemParams
				{
					itemShowType = 1
				};
			}
			list.Add(item);
		}
		m_cellSubmitItemDataList = list;
		if (isReload)
		{
			int num2 = 0;
			{
				foreach (KeyValuePair<GameObject, CellSubmitItemCS> cell in m_scrollListAccessory.GetCells())
				{
					CellSubmitItemParams cellSubmitItemParams = m_cellSubmitItemDataList.get_Item(num2);
					if (cellSubmitItemParams.bLock && isFliterLock)
					{
						clearSelectCell(cell.Value);
					}
					cell.Value.refresh(cellSubmitItemParams);
					num2++;
				}
				return;
			}
		}
		m_scrollListAccessory.Count = list.Count;
	}

	private void OnCellSubmitItemRefresh(GameObject go, int index, bool isAnim, CellSubmitItemCS cell)
	{
		if (cell != null && m_cellSubmitItemDataList != null && index >= 0 && index < m_cellSubmitItemDataList.Count)
		{
			CellSubmitItemParams data = m_cellSubmitItemDataList.get_Item(index);
			cell.refresh(data);
		}
	}

	public (bool isSelected, int index) getIsSelectList(int guid)
	{
		if (m_selectData == null)
		{
			return (isSelected: false, index: -1);
		}
		for (int i = 0; i < m_selectData.Count; i++)
		{
			selectItem selectItem2 = m_selectData.get_Item(i);
			if (selectItem2 != null && selectItem2.guid == guid)
			{
				return (isSelected: true, index: i);
			}
		}
		return (isSelected: false, index: -1);
	}

	private void onClickCallBack(CellSubmitItemCS cell)
	{
		if (cell.m_data.activeMask)
		{
			return;
		}
		if (AzurWorld.AccessoryMgr.getAccessory(cell.m_data.guid).wearHero != 0L)
		{
			string data = "notice_accessory_smelt_equiped_forbid";
			AzurWorld.FlymsgManager.ShowNormalMsg(data);
		}
		else if (!getIsSelectList(cell.m_data.guid).isSelected)
		{
			if (m_selectData != null)
			{
				if (m_limitNum == 0)
				{
					if (m_selectData.Count > m_limitNum)
					{
						clearSelectIdCell(m_selectData.get_Item(m_limitNum).guid);
					}
				}
				else if (m_limitNum <= m_selectData.Count)
				{
					string value = TDWordsTable.GetData("notice_accessory_upgrade_material_select_limited").words.value;
					AzurWorld.FlymsgManager.ShowNormalMsg(value);
					return;
				}
			}
			m_goModuleTip.Value = true;
			m_selectGuid = cell.m_data.guid;
			AccessoryManager.AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory(m_selectGuid);
			ModuleItemTipParams moduleItemTipParams = ClassManager.Get<ModuleItemTipParams>();
			moduleItemTipParams.OnReset();
			moduleItemTipParams.itemId = accessory.accessoryId;
			moduleItemTipParams.guid = (ulong)m_selectGuid;
			moduleItemTipParams.itemType = 15;
			moduleItemTipParams.heroGuid = accessory.wearHero;
			moduleItemTipParams.bHideFuncBtn = true;
			m_curItemTip.Value.InitModule(moduleItemTipParams);
			if (!cell.m_data.bLock || !isFliterLock)
			{
				updateSmeltingAccessory(cell.m_data.guid);
				cell.setSelect(select: true, 0, 0);
				m_onClickHandle?.Invoke(cell.m_data.guid);
			}
			else
			{
				string value2 = TDWordsTable.GetData("notice_accessory_upgrade_material_select_locked").words.value;
				AzurWorld.FlymsgManager.ShowNormalMsg(value2);
			}
			m_uiInputActionBind.SetBottomCutsGroupInitName("PutIn", "Default", bDispatchEvent: true);
		}
		else
		{
			OnClickRemoveSelectCell(cell);
		}
	}

	private void clearSelectCell(CellSubmitItemCS cell)
	{
		int selectId = cell.getSelectId();
		clearSelectIdCell(selectId);
		m_onRemoveHandle?.Invoke(cell.m_data.guid);
		m_uiInputActionBind.SetBottomCutsGroupInitName("NotPutIn", "Default", bDispatchEvent: true);
	}

	private void OnClickRemoveSelectCell(CellSubmitItemCS cell)
	{
		m_goModuleTip.Value = false;
		clearSelectCell(cell);
	}

	private void clearSelectIdCell(int guid)
	{
		if (m_costList.Contains(guid))
		{
			m_costList.Remove(guid);
		}
		var (flag, num) = getIsSelectList(guid);
		if (!flag || num < 0)
		{
			return;
		}
		Dictionary<GameObject, CellSubmitItemCS> cells = m_scrollListAccessory.GetCells();
		if (cells == null)
		{
			return;
		}
		foreach (CellSubmitItemCS value in cells.Values)
		{
			if (value.m_data.guid == guid)
			{
				value.setSelect(select: false, 0, 0);
				break;
			}
		}
		if (m_selectData != null && num < m_selectData.Count)
		{
			m_selectData.RemoveAt(num);
		}
	}

	private void updateSmeltingAccessory(int guid)
	{
		List<selectItem> dataList = m_dataList;
		if (dataList == null)
		{
			return;
		}
		foreach (selectItem item2 in dataList)
		{
			if (item2 != null && item2.guid == guid)
			{
				selectItem item = new selectItem
				{
					itemType = item2.itemType,
					itemShowType = 2,
					itemId = item2.itemId,
					quality = item2.quality,
					guid = item2.guid,
					level = item2.level,
					decomposes = item2.decomposes
				};
				m_selectData.Add(item);
				break;
			}
		}
	}

	private void OnClosePage()
	{
		if (m_goModuleTip.Value)
		{
			m_goModuleTip.Value = false;
			return;
		}
		InvokeClosePageCallback();
		UIManager.Close(name);
	}

	private void InvokeClosePageCallback()
	{
		if (!m_hasInvokedCloseCallback)
		{
			m_hasInvokedCloseCallback = true;
			m_onClosePage?.Invoke();
		}
	}

	private void OnCellSelect(CellSubmitItemCS cell)
	{
		m_currentSelectCell = cell;
		m_goModuleTip.Value = false;
		if (cell != null && cell.m_data != null && !cell.m_data.activeMask)
		{
			m_goModuleTip.Value = true;
			AccessoryManager.AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory(cell.m_data.guid);
			ModuleItemTipParams moduleItemTipParams = ClassManager.Get<ModuleItemTipParams>();
			moduleItemTipParams.OnReset();
			moduleItemTipParams.itemId = accessory.accessoryId;
			moduleItemTipParams.guid = (ulong)cell.m_data.guid;
			moduleItemTipParams.itemType = 15;
			moduleItemTipParams.heroGuid = accessory.wearHero;
			moduleItemTipParams.bHideFuncBtn = true;
			m_curItemTip.Value.InitModule(moduleItemTipParams);
		}
	}

	private void OnCellDeselect(CellSubmitItemCS cell)
	{
		if (m_currentSelectCell == cell)
		{
			m_currentSelectCell = null;
		}
	}

	private void OnSquareCallBack(bool isPress)
	{
		if (m_currentSelectCell != null)
		{
			m_currentSelectCell.OnBtnRemove();
		}
	}
}
