using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.DungeonEntrust;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageMainEntrust")]
public class PageMainEntrust : Page, ICheckable
{
	private const string BTN_PREV_CHAPTER = "btn_prev_chapter";

	private const string BTN_NEXT_CHAPTER = "btn_next_chapter";

	private const string TRAN_CHAPTER_ROOT = "tran_chapter_root";

	private const string LIST_CHAPTER_TAB = "list_chapter_tab";

	private const string MODULE_STAR_REWARD = "module_starReward";

	private LButton m_btnPrevChapter;

	private LButton m_btnNextChapter;

	private RectTransform m_tranChapterRoot;

	private LTableView m_listChapterTab;

	private ModuleMainEntrustCollectStarReward m_collectStarReward;

	private ModuleDoubleRewardTipItem m_doubleRewardTipItem;

	private const string OPEN_AUDIO_KEY = "Play_SFX_System_UI_Commission_Page_Open_L3";

	private const string CHAPTER_MODULE_ASSET_NAME = "UI/Pages/DungeonEntrust/moduleMainEntrustChapter.prefab";

	private PageMainEntrustParam m_param;

	private TableComponent<CellMainEntrustChapterTab> m_chapterTabCells;

	private bool m_hasInit;

	private bool m_isAllTabShow;

	private int m_curTabIndex = -1;

	private int m_defaultChapterId;

	private int m_defaultEntrustId;

	private List<TDDungeonEntrustGroup> m_showGroupList;

	private Dictionary<int, Dictionary<int, int>> m_taskTarget;

	private Dictionary<int, ModuleMainEntrustChapter> m_chapterModuels;

	private Dictionary<int, GameObject> m_chapterGoDict;

	private ModuleMainEntrustChapter m_curChapterModule;

	private const string m_detailPageName = "pageMainEntrustDetail";

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnPrevChapter = bind.GetComponent<LButton>("btn_prev_chapter");
		m_btnNextChapter = bind.GetComponent<LButton>("btn_next_chapter");
		m_tranChapterRoot = bind.GetComponent<RectTransform>("tran_chapter_root");
		m_listChapterTab = bind.GetComponent<LTableView>("list_chapter_tab");
		UIBinding component = bind.GetComponent<UIBinding>("module_starReward");
		if (component != null)
		{
			m_collectStarReward = AddModule<ModuleMainEntrustCollectStarReward, GameObject>(this, component.gameObject);
		}
	}

	public override void Created()
	{
		m_btnPrevChapter?.onClick.AddListener(_OnClickPrevChapter);
		m_btnNextChapter?.onClick.AddListener(_OnClickNextChapter);
		m_chapterTabCells = AddComponent<TableComponent<CellMainEntrustChapterTab>>();
		LTableView listChapterTab = m_listChapterTab;
		listChapterTab.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(listChapterTab.cellOnUseDelegate, new CellOnUseDelegate(_OnTableViewAddCell));
		m_chapterModuels = new Dictionary<int, ModuleMainEntrustChapter>();
		m_chapterGoDict = new Dictionary<int, GameObject>();
		UIManager.RegisterEvent(EUIStatus.Showed, _OnDetailPageOpen);
		UIManager.RegisterEvent(EUIStatus.Closed, _OnDetailPageClose);
		_InitTaskTarget();
		_SetJumpParam();
	}

	public override void OnHide()
	{
		base.OnHide();
		if (m_doubleRewardTipItem != null)
		{
			m_doubleRewardTipItem.SetActive(isActive: false).Forget();
		}
	}

	public override void OnClose()
	{
		m_btnPrevChapter?.onClick.RemoveAllListeners();
		m_btnNextChapter?.onClick.RemoveAllListeners();
		EntrustTaskNewStore store = StoreManager.GetStore<EntrustTaskNewStore>();
		if (!store.GetIsRuneJump())
		{
			store.clearRuneRecord();
		}
		UIManager.UnregisterEvent(EUIStatus.Showed, _OnDetailPageOpen);
		UIManager.UnregisterEvent(EUIStatus.Closed, _OnDetailPageClose);
		LTableView listChapterTab = m_listChapterTab;
		listChapterTab.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(listChapterTab.cellOnUseDelegate, new CellOnUseDelegate(_OnTableViewAddCell));
		m_showGroupList = null;
		m_taskTarget = null;
		ClearAllModules();
		m_curChapterModule = null;
		foreach (GameObject value in m_chapterGoDict.Values)
		{
			PrefabManager.Instance.RecycleByLoader(value);
		}
		m_chapterGoDict = null;
		if (m_param != null)
		{
			ClassManager.Free(m_param);
		}
		if (m_doubleRewardTipItem != null)
		{
			AzurWorld.IntegrateMgr.TopBarModule.UnRegisterCustomModule<ModuleDoubleRewardTipItem>(m_doubleRewardTipItem.gameObject);
		}
		base.OnClose();
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		if (bind != null)
		{
			_SetJumpParam();
			if (m_hasInit)
			{
				m_hasInit = false;
				_RefreshTabList();
			}
		}
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_doubleRewardTipItem = AzurWorld.IntegrateMgr.TopBarModule.RegisterCustomModule<ModuleDoubleRewardTipItem>(ModuleCommonTopBar.ModuleInsertPosition.First);
		_RefreshTabList();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		AudioManager.Play("Play_SFX_System_UI_Commission_Page_Open_L3");
	}

	public override void OnShow()
	{
		base.OnShow();
		ResetActiveState();
		_UpdateDoubleRewardItemShow();
	}

	private void _SetJumpParam()
	{
		bool flag = true;
		if (options is PageMainEntrustParam pageMainEntrustParam)
		{
			m_param = pageMainEntrustParam;
			m_defaultChapterId = pageMainEntrustParam.groupId;
			m_defaultEntrustId = pageMainEntrustParam.dungeonEntrustId;
			flag = !pageMainEntrustParam.forbidOpen;
		}
		else if (options is LuaUIOptions luaUIOptions)
		{
			LuaTable luaTable = luaUIOptions.Get<LuaTable>("jumpParams");
			if (luaTable == null)
			{
				return;
			}
			if (luaTable.ContainsKey(1))
			{
				m_defaultChapterId = luaTable.Get<int>(1);
			}
			if (luaTable.ContainsKey(2))
			{
				m_defaultEntrustId = luaTable.Get<int>(2);
			}
		}
		if (m_defaultEntrustId <= 0 || !flag)
		{
			return;
		}
		int condId = AzurWorld.ConditionMgr.CreateCond(new List<int> { 70001 }, null);
		if (!AzurWorld.ConditionMgr.CheckCond(condId))
		{
			IWorldCond cond = AzurWorld.ConditionMgr.GetCond(condId);
			if (cond != null)
			{
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", cond.ShowMsg(), isChangeSceneClear: true);
			}
			AzurWorld.ConditionMgr.Free(condId);
			return;
		}
		AzurWorld.ConditionMgr.Free(condId);
		TDDungeonEntrust data = TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetData(m_defaultEntrustId);
		if (AzurWorld.ConditionMgr.TryGetConditionDesc(data.taskShow, out var desc))
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", desc);
			return;
		}
		if (AzurWorld.ConditionMgr.TryGetConditionDesc(data.taskUnlock, out var desc2))
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", desc2);
			return;
		}
		PageMainEntrustDetailUIOptions pageMainEntrustDetailUIOptions = ClassManager.Get<PageMainEntrustDetailUIOptions>();
		pageMainEntrustDetailUIOptions.MainEntrustId = m_defaultEntrustId;
		UIManager.Open<PageMainEntrustDetail>(pageMainEntrustDetailUIOptions);
	}

	private void _OnDetailPageOpen(EUIStatus id, VarList args)
	{
		EUIStatus pageStatus = UIManager.GetPageStatus(name);
		if (args != null && args.GetString(0) == "pageMainEntrustDetail" && pageStatus == EUIStatus.Showed)
		{
			m_listChapterTab.SetActive(_active: false);
			m_curChapterModule?.OnDetailPageOpen();
			m_collectStarReward?.TrySetActive(enable: false);
			if (m_doubleRewardTipItem != null)
			{
				m_doubleRewardTipItem.SetHideByOtherPanel(hide: true);
			}
		}
	}

	private void _OnDetailPageClose(EUIStatus id, VarList args)
	{
		EUIStatus pageStatus = UIManager.GetPageStatus(name);
		if (args != null && args.GetString(0) == "pageMainEntrustDetail" && pageStatus == EUIStatus.Showed)
		{
			ResetActiveState();
			_UpdateDoubleRewardItemShow();
		}
	}

	private void ResetActiveState()
	{
		m_listChapterTab.SetActive(_active: true);
		m_curChapterModule?.OnDetailPageClose();
		m_collectStarReward?.TrySetActive(enable: true);
	}

	private void _UpdateDoubleRewardItemShow()
	{
		if (m_doubleRewardTipItem != null)
		{
			if (m_isAllTabShow && m_curTabIndex >= 0)
			{
				TDDungeonEntrustGroup tDDungeonEntrustGroup = m_showGroupList.get_Item(m_curTabIndex);
				m_doubleRewardTipItem.SetHideByDungeonEntrustGroup(tDDungeonEntrustGroup.id);
			}
			EUIStatus pageStatus = UIManager.GetPageStatus("pageMainEntrustDetail");
			m_doubleRewardTipItem.SetHideByOtherPanel(pageStatus == EUIStatus.Showed);
		}
	}

	private void _RefreshTabList()
	{
		if (m_isAllTabShow)
		{
			return;
		}
		if (m_showGroupList == null)
		{
			m_showGroupList = new List<TDDungeonEntrustGroup>();
		}
		int count = m_showGroupList.Count;
		m_showGroupList.Clear();
		if (!m_hasInit && m_defaultChapterId <= 0)
		{
			TDDungeonEntrust data = TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetData(AzurWorld.DungeonEntrustManager.GetLastCompleteDungeonEntrustId());
			if (data != null)
			{
				m_defaultChapterId = data.groupId;
			}
		}
		m_isAllTabShow = true;
		foreach (KeyValuePair<int, TDDungeonEntrustGroup> item in TDBaseTable<TDDungeonEntrustGroupTable, TDDungeonEntrustGroup, int>.GetInstance())
		{
			if (!AzurWorld.ConditionMgr.CheckCond(item.Value.taskShow))
			{
				m_isAllTabShow = false;
				continue;
			}
			m_showGroupList.Add(item.Value);
			if (!m_hasInit && m_defaultChapterId > 0 && item.Key == m_defaultChapterId)
			{
				m_curTabIndex = m_showGroupList.Count - 1;
			}
		}
		m_hasInit = true;
		if (count != m_showGroupList.Count)
		{
			m_listChapterTab.totalCount = m_showGroupList.Count;
			if (m_curTabIndex < 0)
			{
				m_curTabIndex = 0;
			}
			m_listChapterTab.ReloadData(m_curTabIndex);
			_ShowChapterModule(m_curTabIndex, show: true);
			m_defaultChapterId = 0;
			m_defaultEntrustId = 0;
		}
	}

	private void _InitTaskTarget()
	{
		if (m_taskTarget != null)
		{
			return;
		}
		List<int> traceTaskList = AzurWorld.TaskMgr.GetTraceTaskList();
		if (traceTaskList == null || traceTaskList.Count <= 0)
		{
			return;
		}
		int count = traceTaskList.Count;
		for (int i = 0; i < count; i++)
		{
			int taskId = traceTaskList.get_Item(i);
			List<TraceInfoBase> taskTraceInfos = AzurWorld.TaskMgr.GetTaskTraceInfos(taskId);
			if (taskTraceInfos == null || taskTraceInfos.Count <= 0)
			{
				continue;
			}
			int count2 = taskTraceInfos.Count;
			for (int j = 0; j < count2; j++)
			{
				if (taskTraceInfos.get_Item(j) is TraceInfoCondition traceInfoCondition)
				{
					IReadOnlyList<int> conditions = traceInfoCondition.GetConditions();
					if (conditions != null && conditions.Count > 0 && conditions.get_Item(0) == 13044)
					{
						_InsertTaskTarget(taskId, conditions.get_Item(1));
					}
				}
			}
		}
	}

	private void _InsertTaskTarget(int taskId, int dungeonEntrustId)
	{
		if (m_taskTarget == null)
		{
			m_taskTarget = new Dictionary<int, Dictionary<int, int>>();
		}
		TDDungeonEntrust data = TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetData(dungeonEntrustId);
		if (!(data == null))
		{
			if (!m_taskTarget.TryGetValue(data.groupId, out var value))
			{
				value = new Dictionary<int, int>();
				m_taskTarget.Add(data.groupId, value);
			}
			value.set_Item(dungeonEntrustId, taskId);
		}
	}

	private void _ShowChapterModule(int index, bool show)
	{
		TDDungeonEntrustGroup tDDungeonEntrustGroup = m_showGroupList.get_Item(index);
		if (!m_chapterModuels.TryGetValue(index, out var value))
		{
			GameObject gameObject = UIManager.uiLoader.Spawn("UI/Pages/DungeonEntrust/moduleMainEntrustChapter.prefab", m_tranChapterRoot, defaultActive: true, EAssetOperationModule.UI);
			value = AddModuleMulti<ModuleMainEntrustChapter, GameObject>(this, gameObject);
			m_chapterModuels.Add(index, value);
			m_chapterGoDict.Add(index, gameObject);
			value.SetData(tDDungeonEntrustGroup, m_taskTarget?.GetValueOrDefault(tDDungeonEntrustGroup.id), (m_defaultChapterId == tDDungeonEntrustGroup.id) ? m_defaultEntrustId : 0);
		}
		m_chapterGoDict.get_Item(index)?.SetActive(show);
		m_curChapterModule = (show ? value : null);
		if (tDDungeonEntrustGroup != null)
		{
			m_doubleRewardTipItem.SetHideByDungeonEntrustGroup(tDDungeonEntrustGroup.id);
		}
		_RefreshCollectStarItem(index);
	}

	private void _OnTableViewAddCell(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		GameObject go = cell.gameObject;
		CellMainEntrustChapterTab cellMainEntrustChapterTab = m_chapterTabCells.Spawn(go, id);
		if (id >= 0 && id < m_showGroupList.Count)
		{
			cellMainEntrustChapterTab.Refresh(id, m_showGroupList.get_Item(id), _OnSelectTab, id == m_showGroupList.Count - 1);
			cellMainEntrustChapterTab.Select(id == m_curTabIndex);
		}
	}

	private void _OnSelectTab(int index)
	{
		if (index != m_curTabIndex)
		{
			if (m_curTabIndex >= 0)
			{
				m_chapterTabCells.GetCellByIndex(m_curTabIndex)?.Select(select: false);
				_ShowChapterModule(m_curTabIndex, show: false);
			}
			m_curTabIndex = index;
			m_chapterTabCells.GetCellByIndex(m_curTabIndex)?.Select(select: true);
			_ShowChapterModule(m_curTabIndex, show: true);
		}
	}

	private void _OnClickPrevChapter()
	{
		if (m_curTabIndex > 0)
		{
			m_chapterTabCells.GetCellByIndex(m_curTabIndex - 1)?.PerformClick();
		}
	}

	private void _OnClickNextChapter()
	{
		if (m_curTabIndex < m_showGroupList.Count - 1)
		{
			m_chapterTabCells.GetCellByIndex(m_curTabIndex + 1)?.PerformClick();
		}
	}

	private void _RefreshCollectStarItem(int index)
	{
		TDDungeonEntrustGroup value = m_showGroupList.get_Item(index);
		if (value != null)
		{
			m_collectStarReward?.Init(EDungeonEntrustEntranceType.MainEntrust, value.id);
			m_collectStarReward?.TrySetActive(enable: true);
		}
	}

	public bool Check(UIOptions options)
	{
		if (options is PageMainEntrustParam { chekcGuid: not false } && LuaShitManager.GuideManager.DoFunc<bool>("isGuideOnRunning"))
		{
			return false;
		}
		return PageDungeonEntrustEntrance.DungeonEntrustCheck(options);
	}
}
