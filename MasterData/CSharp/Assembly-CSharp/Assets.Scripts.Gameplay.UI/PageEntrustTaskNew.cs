using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.DungeonEntrust;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using XLua;

namespace Assets.Scripts.Gameplay.UI;

[CSPage("PageEntrustTaskNew")]
public class PageEntrustTaskNew : Azur.Gameplay.UI.Page, ICheckable
{
	public class PageItemInfo
	{
		public bool IsSelect;

		public TDTrainTaskGroup Data;

		public string ItemName;

		public EntrustTaskNewPage1Item Item;
	}

	public class ItemInfo
	{
		public TDTrainTask Data;

		public bool IsSelect;

		public bool IsUp;

		public UIModule Item;
	}

	protected const string IMG_ICON_BIG = "img_iconBig";

	protected const string GB_ROLE_TYPE = "gb_roleType";

	protected const string LIST_HERO = "list_hero";

	protected const string LIST_PAGE = "list_page";

	protected const string BTN_OPEN_DETAIL = "btn_openDetail";

	protected const string GB_DUNGEON_TYPE = "gb_dungeonType";

	protected const string LIST_DUNGEON = "list_dungeon";

	protected const string GB_KIBO_TYPE = "gb_kiboType";

	protected const string LIST_KIBO = "list_kibo";

	protected const string IMG_HERO_BG = "img_heroBg";

	protected const string IMG_LEFT_HERO = "img_leftHero";

	protected const string TXT_HERO = "txt_hero";

	protected GameObjectBinderWrapBool m_gbRoleType;

	protected GameObjectBinderWrapBool m_gbDungeonType;

	protected GameObjectBinderWrapBool m_gbKiboType;

	protected LImageBinderWrap<string> m_imgHeroBg;

	protected LImageBinderWrap<string> m_imgLeftHero;

	protected const string MODULE_MAIN_ENTRUST_COLLECT_STAR_REWARD = "moduleMainEntrustCollectStarReward";

	protected const string ANIM_ROLE_TYPE = "anim_roleType";

	protected UIBinding m_moduleMainEntrustCollectStarReward;

	protected Animation m_animRoleType;

	private LTableView pageList;

	private LGridView m_heroList;

	private LGridView m_dungeonList;

	private LGridView m_kiboList;

	private List<PageItemInfo> pageDatas = new List<PageItemInfo>();

	private List<ItemInfo> roleDatas = new List<ItemInfo>();

	private List<ItemInfo> dungeonDatas = new List<ItemInfo>();

	private List<ItemInfo> kiboDatas = new List<ItemInfo>();

	public const int DungeonMinCount = 6;

	public const string EntrustTaskNewPage1Item = "EntrustTaskNewPage1Item";

	public const string EntrustTaskNewPage2Item = "EntrustTaskNewPage2Item";

	private TableComponent<EntrustTaskNewPage1Item> pageCell;

	private TableComponent<EntrustTaskNewRoleItem> heroCell;

	private TableComponent<EntrustTaskNewDungeonItem> dungeonCell;

	private TableComponent<EntrustTaskNewKiboItem> kiboCell;

	private LButton m_btn_openDetail;

	private PageEntrustTaskNewParam m_param;

	private EntrustTaskNewStore m_store;

	private LImage m_img_iconBig;

	private const string MODULE_COLLECT_STAR = "moduleMainEntrustCollectStarReward";

	private ModuleMainEntrustCollectStarReward m_collectStarReward;

	private TextMeshProUGUI m_txtHero;

	private const string DUNGEON_AREA_NAME = "DungeonArea";

	private const string KIBO_AREA_NAME = "KiboArea";

	private const string DEFAULT_GROUP_NAME = "DefaultGroup";

	private ItemInfo m_preRoleInfo;

	private PageItemInfo m_PageItemInfo;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleMainEntrustCollectStarReward = bind.GetComponent<UIBinding>("moduleMainEntrustCollectStarReward");
		m_animRoleType = bind.GetComponent<Animation>("anim_roleType");
		m_gbRoleType = new GameObjectBinderWrapBool("gb_roleType", bind);
		m_gbDungeonType = new GameObjectBinderWrapBool("gb_dungeonType", bind);
		m_gbKiboType = new GameObjectBinderWrapBool("gb_kiboType", bind);
		m_imgHeroBg = new LImageBinderWrap<string>("img_heroBg", bind);
		m_imgLeftHero = new LImageBinderWrap<string>("img_leftHero", bind);
	}

	public override void Created()
	{
		m_store = StoreManager.GetStore<EntrustTaskNewStore>();
		pageList = bind.Get<RectTransform>("list_page").GetComponent<LTableView>();
		m_heroList = bind.Get<RectTransform>("list_hero").GetComponent<LGridView>();
		m_dungeonList = bind.Get<RectTransform>("list_dungeon").GetComponent<LGridView>();
		m_kiboList = bind.Get<RectTransform>("list_kibo").GetComponent<LGridView>();
		m_collectStarReward = AddModule<ModuleMainEntrustCollectStarReward, GameObject>(this, bind.GetComponent<UIBinding>("moduleMainEntrustCollectStarReward").gameObject);
		m_txtHero = bind.Get<RectTransform>("txt_hero").GetComponent<TextMeshProUGUI>();
		pageCell = AddComponent<TableComponent<EntrustTaskNewPage1Item>>();
		heroCell = AddComponent<TableComponent<EntrustTaskNewRoleItem>>();
		dungeonCell = AddComponent<TableComponent<EntrustTaskNewDungeonItem>>();
		kiboCell = AddComponent<TableComponent<EntrustTaskNewKiboItem>>();
		m_img_iconBig = bind.Get<RectTransform>("img_iconBig").GetComponent<LImage>();
		m_btn_openDetail = bind.Get<RectTransform>("btn_openDetail").GetComponent<LButton>();
		m_btn_openDetail.gameObject.SetActive(value: false);
		m_img_iconBig.gameObject.SetActive(value: false);
		m_btn_openDetail.onClick.AddListener(OnClickOpenDetail);
		m_param = options as PageEntrustTaskNewParam;
		if (m_param == null && options is LuaUIOptions luaUIOptions)
		{
			LuaTable luaTable = luaUIOptions.Get<LuaTable>("jumpParams");
			EntrustTaskNewStore.TrainTaskType result;
			if (luaTable != null)
			{
				result = (EntrustTaskNewStore.TrainTaskType)luaTable.Get<int>(1);
			}
			else
			{
				Enum.TryParse<EntrustTaskNewStore.TrainTaskType>(luaUIOptions.Get<int>("SelectType").ToString(), out result);
			}
			m_param = ClassManager.Get<PageEntrustTaskNewParam>();
			m_param.OnReset();
			m_param.SelectType = result;
		}
		InitPageList();
	}

	public override void OnShow()
	{
		base.OnShow();
	}

	private void InitRoleList()
	{
		m_gbRoleType.Value = true;
		DoItemDataList(roleDatas);
		m_heroList.cellOnUseDelegate = OnAddRoleItem;
		UpdateRoleList();
	}

	private void UpdateRoleList()
	{
		DoSort(roleDatas);
		int selectIndex = GetSelectIndex(roleDatas);
		m_heroList.totalCount = roleDatas.Count;
		if (selectIndex >= 0)
		{
			roleDatas.get_Item(selectIndex).IsSelect = true;
			m_heroList.ReloadData(0, fillViewRect: true, refreshImmediately: true);
			m_heroList.ScrollToCell(selectIndex, 100000f);
		}
	}

	private void OnAddRoleItem(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		heroCell.Spawn(cell.gameObject, id).SetData(roleDatas.get_Item(id), OnClickRoleItem, id);
		cell.gameObject.transform.GetComponent<EntrustTaskNewItemOffset>().SetIndex(id);
	}

	private void OnClickRoleItem(EntrustTaskNewRoleItem item)
	{
		if (m_preRoleInfo != null && m_preRoleInfo == item.Info)
		{
			return;
		}
		if (m_animRoleType != null)
		{
			m_animRoleType.Stop();
		}
		m_animRoleType.Play("anim_PageEntrustTask_Role_open");
		if (!m_store.HasUnlock(item.Info.Data))
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("ui_train_task_hero_unlock"));
			return;
		}
		m_img_iconBig.gameObject.SetActive(value: true);
		m_img_iconBig.LoadSprite(item.Info.Data.heroBigPic[0], isAtlas: false);
		m_imgHeroBg.Value = item.Info.Data.heroBigbg[0];
		m_imgLeftHero.Value = item.Info.Data.heroTittlePic[0];
		m_txtHero.color = LuaUtility.ParseHtmlStringColor("#" + item.Info.Data.heroTittleColor);
		m_btn_openDetail.gameObject.SetActive(value: true);
		if (m_preRoleInfo != null && m_preRoleInfo.Item != null)
		{
			EntrustTaskNewRoleItem obj = m_preRoleInfo.Item as EntrustTaskNewRoleItem;
			m_preRoleInfo.IsSelect = false;
			obj.RefreshSelectionState();
		}
		m_preRoleInfo = item.Info;
		m_preRoleInfo.IsSelect = true;
		item.RefreshSelectionState();
		_RefreshRedDotByGroup(item.Info.Data.groupType);
	}

	private void OnAddKiboItem(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		kiboCell.Spawn(cell.gameObject, id).SetData(kiboDatas.get_Item(id), OnClickKiboItem, id);
		cell.gameObject.transform.GetComponent<EntrustTaskNewItemOffset>().SetIndex(id);
	}

	private void OnClickKiboItem(EntrustTaskNewKiboItem item)
	{
		EntrustTaskNewStore.TrainTaskType taskType = m_store.GetTaskType(m_PageItemInfo.Data);
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.Set("mode", 7);
		luaOptions.Set("levelId", item.Info.Data.dungeonId);
		luaOptions.Set<string, Action>("startBtnClickCall", () =>
		{
			PageDungeonEntrustEntranceParam pageDungeonEntrustEntranceParam = ClassManager.Get<PageDungeonEntrustEntranceParam>();
			pageDungeonEntrustEntranceParam.OnReset();
			pageDungeonEntrustEntranceParam.chekcGuid = true;
			pageDungeonEntrustEntranceParam.SelectType = taskType;
			pageDungeonEntrustEntranceParam.TaskId = (uint)item.Info.Data.taskid;
			pageDungeonEntrustEntranceParam.EntrustType = EDungeonEntrustEntranceType.IntroductoryTraining;
			AzurWorld.UIRestoreMgr.TagUIRestoreData("pageDungeonEntrustEntrance", pageDungeonEntrustEntranceParam);
		});
		_RefreshRedDotByGroup(item.Info.Data.groupType);
		UIManager.Open("pagePetDuelMain", luaOptions);
	}

	private void OnClickOpenDetail()
	{
		OpenDetailView(m_preRoleInfo.Data.taskid);
	}

	private void OpenDetailView(int taskId)
	{
		EntrustTaskNewStore.TrainTaskType taskType = m_store.GetTaskType(m_PageItemInfo.Data);
		PageEntrustTaskNewDetailParam pageEntrustTaskNewDetailParam = ClassManager.Get<PageEntrustTaskNewDetailParam>();
		pageEntrustTaskNewDetailParam.OnReset();
		pageEntrustTaskNewDetailParam.SelectType = taskType;
		pageEntrustTaskNewDetailParam.TaskId = (uint)taskId;
		UIManager.Open("PageEntrustTaskNewDetail", pageEntrustTaskNewDetailParam);
	}

	private void InitDungeonList()
	{
		m_gbDungeonType.Value = true;
		DoItemDataList(dungeonDatas);
		if (dungeonDatas.Count < 6)
		{
			int num = 6 - dungeonDatas.Count;
			for (int i = 0; i < num; i++)
			{
				dungeonDatas.Add(new ItemInfo());
			}
		}
		DoSort(dungeonDatas);
		m_dungeonList.cellOnUseDelegate = OnAddDungeonItem;
		m_dungeonList.totalCount = dungeonDatas.Count;
		int selectIndex = GetSelectIndex(dungeonDatas);
		if (selectIndex >= 0)
		{
			m_dungeonList.ReloadData(0, fillViewRect: true, refreshImmediately: true);
			m_dungeonList.ScrollToCell(selectIndex, 100000f);
		}
	}

	private void OnAddDungeonItem(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		dungeonCell.Spawn(cell.gameObject, id).SetData(dungeonDatas.get_Item(id), OnClickDungeonItem, id);
		cell.gameObject.transform.GetComponent<EntrustTaskNewItemOffset>().SetIndex(id);
	}

	private void OnClickDungeonItem(EntrustTaskNewDungeonItem item)
	{
		if (item.Info.Data != null)
		{
			_RefreshRedDotByGroup(item.Info.Data.groupType);
			OpenDetailView(item.Info.Data.taskid);
		}
	}

	private void DoItemDataList(List<ItemInfo> list)
	{
		if (list.Count != 0)
		{
			return;
		}
		HashSet<int> hashSet = _GetUpTrialHeros();
		foreach (KeyValuePair<int, TDTrainTask> item in TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetInstance())
		{
			TDTrainTask value = item.Value;
			if ((!GameUtil.GetTimelimitById(value.timelimit, out var startTime, out var _) || !(TimeUtility.NowServer < startTime)) && m_store.CanUseTask(value) && value.groupType == m_PageItemInfo.Data.groupId)
			{
				list.Add(new ItemInfo
				{
					Data = value,
					IsUp = hashSet.Contains(value.heroId)
				});
			}
		}
	}

	private void DoSort(List<ItemInfo> list)
	{
		list.Sort((ItemInfo a, ItemInfo b) =>
		{
			if (a.Data != null && b.Data == null)
			{
				return -1;
			}
			if (a.Data == null && b.Data != null)
			{
				return 1;
			}
			if (a.Data != null && b.Data != null)
			{
				if (a.IsUp != b.IsUp)
				{
					if (!a.IsUp)
					{
						return 1;
					}
					return -1;
				}
				bool flag = m_store.HasUnlock(a.Data);
				bool flag2 = m_store.HasUnlock(b.Data);
				if (flag && !flag2)
				{
					return -1;
				}
				if (!flag & flag2)
				{
					return 1;
				}
				if (a.Data.sortId < b.Data.sortId)
				{
					return -1;
				}
				if (a.Data.sortId > b.Data.sortId)
				{
					return 1;
				}
				return a.Data.taskid - b.Data.taskid;
			}
			return 0;
		});
	}

	private int GetSelectIndex(List<ItemInfo> list)
	{
		int result = 0;
		if (m_param != null && m_param.TaskId != 0)
		{
			result = roleDatas.FindIndex((ItemInfo a) => a.Data.taskid == m_param.TaskId);
		}
		else
		{
			for (int num = 0; num < list.Count; num++)
			{
				ItemInfo itemInfo = list.get_Item(num);
				if (itemInfo.Data != null && m_store.IsOpenState(itemInfo.Data))
				{
					return num;
				}
			}
		}
		return result;
	}

	private HashSet<int> _GetUpTrialHeros()
	{
		HashSet<int> hashSet = new HashSet<int>();
		int num = LuaShitManager.L_GameEventStore.DoFunc<int, int>("getIdByType", 110);
		if (num > 0)
		{
			TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(num);
			if (data == null)
			{
				return hashSet;
			}
			TDGameEventsHeroTrial data2 = TDBaseTable<TDGameEventsHeroTrialTable, TDGameEventsHeroTrial, int>.GetData(data.systemId);
			if (data2 == null)
			{
				return hashSet;
			}
			foreach (int item in data2.listId)
			{
				TDGameEventsHeroTrialList data3 = TDBaseTable<TDGameEventsHeroTrialListTable, TDGameEventsHeroTrialList, int>.GetData(item);
				if (!(data3 == null))
				{
					TDTrainTask data4 = TDBaseTable<TDTrainTaskTable, TDTrainTask, int>.GetData(data3.trainTaskId);
					if (!(data4 == null))
					{
						hashSet.Add(data4.heroId);
					}
				}
			}
		}
		return hashSet;
	}

	private void InitKiboList()
	{
		m_gbKiboType.Value = true;
		DoItemDataList(kiboDatas);
		if (kiboDatas.Count < 6)
		{
			int num = 6 - kiboDatas.Count;
			for (int i = 0; i < num; i++)
			{
				kiboDatas.Add(new ItemInfo());
			}
		}
		DoSort(kiboDatas);
		m_kiboList.cellOnUseDelegate = OnAddKiboItem;
		m_kiboList.totalCount = kiboDatas.Count;
		int selectIndex = GetSelectIndex(kiboDatas);
		if (selectIndex >= 0)
		{
			m_kiboList.ReloadData(0, fillViewRect: true, refreshImmediately: true);
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_kiboList.content);
			m_kiboList.ScrollToCell(selectIndex, 100000f);
		}
	}

	private void InitPageList()
	{
		if (pageDatas.Count == 0)
		{
			foreach (KeyValuePair<int, TDTrainTaskGroup> item2 in TDBaseTable<TDTrainTaskGroupTable, TDTrainTaskGroup, int>.GetInstance())
			{
				TDTrainTaskGroup value = item2.Value;
				PageItemInfo item = new PageItemInfo
				{
					Data = value,
					ItemName = "EntrustTaskNewPage1Item"
				};
				if (value.groupId == 2)
				{
					pageDatas.Insert(0, item);
				}
				else
				{
					pageDatas.Add(item);
				}
			}
		}
		List<PageItemInfo> list = new List<PageItemInfo>(pageDatas);
		pageDatas.Clear();
		int num = 0;
		while (list.Count > 0)
		{
			if (num % 2 == 0)
			{
				pageDatas.Add(list.get_Item(0));
				list.RemoveAt(0);
			}
			else
			{
				pageDatas.Add(new PageItemInfo
				{
					ItemName = "EntrustTaskNewPage2Item"
				});
			}
			num++;
		}
		int index = 0;
		if (m_param != null && m_param.SelectType > EntrustTaskNewStore.TrainTaskType.none)
		{
			index = pageDatas.FindIndex((PageItemInfo a) => a.Data != null && a.Data.groupId == (int)m_param.SelectType);
		}
		pageDatas.get_Item(index).IsSelect = true;
		pageList.cellOnUseDelegate = CellOnUseDelegate;
		pageList.getCellReuseIdentifierDelegate = GetPageItem;
		pageList.totalCount = pageDatas.Count;
		pageList.ReloadData(0, fillViewRect: true, refreshImmediately: true);
		pageList.ScrollToCell(index, 10000f);
	}

	private string GetPageItem(int index)
	{
		return pageDatas.get_Item(index).ItemName;
	}

	private void CellOnUseDelegate(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		GameObject go = cell.gameObject;
		PageItemInfo pageItemInfo = pageDatas.get_Item(id);
		if (pageItemInfo.Data != null)
		{
			pageCell.Spawn(go, id).SetData(pageItemInfo, OnPageItemClick);
		}
	}

	private void OnPageItemClick(EntrustTaskNewPage1Item item)
	{
		if (item.IsKiboDuelLocked())
		{
			return;
		}
		foreach (PageItemInfo pageData in pageDatas)
		{
			pageData.IsSelect = false;
		}
		item.Info.IsSelect = true;
		foreach (PageItemInfo pageData2 in pageDatas)
		{
			pageData2.Item?.Refresh();
		}
		SetPageInfo(item.Info);
		SwitchAreaByCurrentPage();
	}

	private void SetPageInfo(PageItemInfo info)
	{
		if (m_PageItemInfo == null || m_PageItemInfo != info)
		{
			m_preRoleInfo = null;
			m_gbRoleType.Value = false;
			m_gbDungeonType.Value = false;
			m_gbKiboType.Value = false;
			m_btn_openDetail.gameObject.SetActive(value: false);
			m_PageItemInfo = info;
			switch (m_store.GetTaskType(m_PageItemInfo.Item.Info.Data))
			{
			case EntrustTaskNewStore.TrainTaskType.hero:
				InitRoleList();
				break;
			case EntrustTaskNewStore.TrainTaskType.dungeon:
				InitDungeonList();
				break;
			case EntrustTaskNewStore.TrainTaskType.kiBoDuel:
				InitKiboList();
				break;
			}
			m_param = null;
			m_collectStarReward?.Init(EDungeonEntrustEntranceType.IntroductoryTraining, info.Data.groupId);
			m_collectStarReward?.TrySetActive(enable: true);
		}
	}

	private void _RefreshRedDotByGroup(int groupId)
	{
		int index = pageDatas.FindIndex((PageItemInfo a) => a.Data.groupId == groupId);
		EntrustTaskNewPage1Item cell = null;
		pageCell.TryGetCell(index, out cell);
		cell?.RefreshNewRedDot();
	}

	private void RegisterInputActionBindKey()
	{
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_R1, OnR1Key);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_L1, OnL1Key);
	}

	private void UnregisterInputActionBindKey()
	{
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_R1, OnR1Key);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_L1, OnL1Key);
	}

	private void OnR1Key(bool isPress)
	{
		int num = pageDatas.FindIndex((PageItemInfo item) => item.IsSelect) + 2;
		if (num < pageDatas.Count)
		{
			pageList.ScrollToCell(num, 10000f);
			PageItemInfo pageItemInfo = pageDatas.get_Item(num);
			if (pageItemInfo.Item != null)
			{
				OnPageItemClick(pageItemInfo.Item);
			}
		}
	}

	private void OnL1Key(bool isPress)
	{
		int num = pageDatas.FindIndex((PageItemInfo item) => item.IsSelect) - 2;
		if (num >= 0)
		{
			pageList.ScrollToCell(num, 10000f);
			PageItemInfo pageItemInfo = pageDatas.get_Item(num);
			if (pageItemInfo.Item != null)
			{
				OnPageItemClick(pageItemInfo.Item);
			}
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		UnregisterInputActionBindKey();
	}

	private void SwitchAreaByCurrentPage()
	{
		string areaName = m_store.GetTaskType(m_PageItemInfo.Data) switch
		{
			EntrustTaskNewStore.TrainTaskType.hero => "Default", 
			EntrustTaskNewStore.TrainTaskType.dungeon => "DungeonArea", 
			EntrustTaskNewStore.TrainTaskType.kiBoDuel => "KiboArea", 
			_ => "Default", 
		};
		UIPageAreaStateMachine.instance.RequireSwitchArea(name, areaName, isReplace: true);
	}

	private int GetSelectIndexInHeroList()
	{
		GameObject gameObject = null;
		foreach (ItemInfo roleData in roleDatas)
		{
			if (roleData.IsSelect && roleData.Item != null)
			{
				gameObject = roleData.Item.gameObject;
				break;
			}
		}
		if (gameObject == null)
		{
			return 0;
		}
		int num = 0;
		foreach (LTableViewCell usingCell in m_heroList.usingCells)
		{
			if (usingCell.gameObject == gameObject)
			{
				return num;
			}
			num++;
		}
		return num;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterInputActionBindKey();
		if (navigationBinding != null && !navigationBinding.enabled)
		{
			UINavigationBinding.NavigationArea navigationArea = navigationBinding.FindAreaByName("Default");
			if (navigationArea != null && navigationArea.bindingConfigs.Length != 0)
			{
				navigationArea.bindingConfigs[0].defaultSelectedIndex = GetSelectIndexInHeroList();
				navigationBinding.enabled = true;
			}
		}
		if ((bool)inputActionBinding)
		{
			inputActionBinding.SetBottomCutsGroupInitName("DefaultGroup", "Default", bDispatchEvent: true);
		}
	}

	public bool Check(UIOptions options)
	{
		return PageDungeonEntrustEntrance.DungeonEntrustCheck(options);
	}
}
