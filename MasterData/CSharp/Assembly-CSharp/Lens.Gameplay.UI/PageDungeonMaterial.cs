using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.DungeonEntrust;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Utility;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageDungeonMaterial")]
public class PageDungeonMaterial : Page, ICheckable, IEscSystem, IUISystem
{
	protected const string IMG_BG = "img_bg";

	protected const string ON_CLICK_PREV_TAB = "onClickPrevTab";

	protected const string ON_CLICK_NEXT_TAB = "onClickNextTab";

	protected LImageBinderWrap<string> m_imgBg;

	protected LButtonBinderWrap<UnityAction> m_onClickPrevTab;

	protected LButtonBinderWrap<UnityAction> m_onClickNextTab;

	protected const string TRAN_CONTENT = "tran_content";

	protected const string LIST_TAB = "list_tab";

	protected const string LAYOUT_GROUP = "layoutGroup";

	protected const string SCROLLVIEW = "scrollview";

	protected const string TRAN_LIST = "tran_list";

	protected const string SAFE_CONTENT = "safeContent";

	protected const string RECT_CONTENT = "rect_content";

	protected const string RECT_CLOUD = "rect_cloud";

	protected const string ANIM = "anim";

	protected RectTransform m_tranContent;

	protected LList m_listTab;

	protected HorizontalLayoutGroup m_layoutGroup;

	protected LScrollView m_scrollview;

	protected RectTransform m_tranList;

	protected LSafeLayout m_safeContent;

	protected RectTransform m_rectContent;

	protected RectTransform m_rectCloud;

	protected Animation m_anim;

	private static Dictionary<int, int> m_dungeonMaterialIdToTaskId;

	private const string MODULE_CONTENT_ASSET_NAME = "UI/Pages/DungeonMaterial/moduleDungeonMaterialContent.prefab";

	private const int LIST_TAB_MAX_COUNT = 5;

	private const string CHANGE_LEFT_ANIM_NAME = "anim_pageDungeonMaterial_changeL";

	private const string CHANGE_RIGHT_ANIM_NAME = "anim_pageDungeonMaterial_changeR";

	private ModuleDoubleRewardTipItem m_moduleDoubleRewardTipItem;

	private TableComponent<CellDungeonMaterialTab> m_tabTableCom;

	private ModuleDungeonMaterialContent m_currentModule;

	private int m_curTabIndex;

	private string m_playingTabAnimName;

	private List<int> m_showTabList;

	private Dictionary<int, GameObject> m_contentModuleGoDict;

	private Dictionary<int, ModuleDungeonMaterialContent> m_contentModules;

	private bool m_showTagDirty;

	private int m_jumpTagId;

	private int m_jumpTypeId;

	private int m_jumpMaterialId;

	private bool m_hasJumped;

	private const string m_detailPageName = "pageDungeonMaterialDetail";

	private const string m_multipleTeamPageName = "PageMultipleTeam";

	private PageDungeonMaterialParam m_param => options as PageDungeonMaterialParam;

	public override void BindComponent()
	{
		base.BindComponent();
		m_tranContent = bind.GetComponent<RectTransform>("tran_content");
		m_listTab = bind.GetComponent<LList>("list_tab");
		m_layoutGroup = bind.GetComponent<HorizontalLayoutGroup>("layoutGroup");
		m_scrollview = bind.GetComponent<LScrollView>("scrollview");
		m_tranList = bind.GetComponent<RectTransform>("tran_list");
		m_safeContent = bind.GetComponent<LSafeLayout>("safeContent");
		m_rectContent = bind.GetComponent<RectTransform>("rect_content");
		m_rectCloud = bind.GetComponent<RectTransform>("rect_cloud");
		m_anim = bind.GetComponent<Animation>("anim");
		m_imgBg = new LImageBinderWrap<string>("img_bg", bind);
		m_onClickPrevTab = new LButtonBinderWrap<UnityAction>("onClickPrevTab", bind);
		m_onClickNextTab = new LButtonBinderWrap<UnityAction>("onClickNextTab", bind);
	}

	private static void _TryInitStatic()
	{
		if (m_dungeonMaterialIdToTaskId != null)
		{
			return;
		}
		m_dungeonMaterialIdToTaskId = new Dictionary<int, int>();
		List<int> traceTaskList = AzurWorld.TaskMgr.GetTraceTaskList();
		if (traceTaskList == null || traceTaskList.Count <= 0)
		{
			return;
		}
		int count = traceTaskList.Count;
		for (int i = 0; i < count; i++)
		{
			int num = traceTaskList.get_Item(i);
			List<TraceInfoBase> taskTraceInfos = AzurWorld.TaskMgr.GetTaskTraceInfos(num);
			if (taskTraceInfos == null || taskTraceInfos.Count <= 1)
			{
				continue;
			}
			int count2 = taskTraceInfos.Count;
			for (int j = 0; j < count2; j++)
			{
				if (taskTraceInfos.get_Item(j) is TraceInfoCondition traceInfoCondition)
				{
					IReadOnlyList<int> conditions = traceInfoCondition.GetConditions();
					if (conditions != null && conditions.Count > 0 && conditions.get_Item(0) == 13112)
					{
						m_dungeonMaterialIdToTaskId.Add(conditions.get_Item(1), num);
					}
				}
			}
		}
	}

	private static void _ReleaseStatic()
	{
		m_dungeonMaterialIdToTaskId = null;
	}

	public static int GetTaskTargetByDungeonMaterialId(int dungeonMaterialId)
	{
		return m_dungeonMaterialIdToTaskId?.GetValueOrDefault(dungeonMaterialId, 0) ?? 0;
	}

	public bool Check(UIOptions options)
	{
		if (options is PageDungeonMaterialParam { checkGuide: not false } && LuaShitManager.GuideManager.DoFunc<bool>("isGuideOnRunning"))
		{
			return false;
		}
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.Check(1734))
		{
			return PageDungeonEntrustEntrance.DungeonEntrustCheck(options);
		}
		return false;
	}

	public override void Created()
	{
		m_onClickPrevTab.Add = _OnClickPrevTab;
		m_onClickNextTab.Add = _OnClickNextTab;
		m_tabTableCom = AddComponent<TableComponent<CellDungeonMaterialTab>>();
		m_showTabList = new List<int>();
		m_contentModuleGoDict = new Dictionary<int, GameObject>();
		m_contentModules = new Dictionary<int, ModuleDungeonMaterialContent>();
		m_curTabIndex = -1;
		LList listTab = m_listTab;
		listTab.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listTab.onAddHandler, new Action<GameObject, int, bool>(_OnListAddCell));
		LList listTab2 = m_listTab;
		listTab2.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Combine(listTab2.onDeleteHandler, new Action<GameObject, int, bool>(_OnListRemoveCell));
		_TryInitStatic();
		AzurWorld.DungeonEntrustManager.RegisterEvent(EDungeonEntrustEvents.DungeonMaterialTagShow, _OnTagShow);
		UIManager.RegisterEvent(EUIStatus.PreOpen, _OnDetailPageOpen);
		UIManager.RegisterEvent(EUIStatus.Closed, _OnDetailPageClose);
	}

	public override void OnClose()
	{
		m_onClickPrevTab.Remove = _OnClickPrevTab;
		m_onClickNextTab.Remove = _OnClickNextTab;
		UIManager.UnregisterEvent(EUIStatus.PreOpen, _OnDetailPageOpen);
		UIManager.UnregisterEvent(EUIStatus.Closed, _OnDetailPageClose);
		LList listTab = m_listTab;
		listTab.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listTab.onAddHandler, new Action<GameObject, int, bool>(_OnListAddCell));
		LList listTab2 = m_listTab;
		listTab2.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Remove(listTab2.onDeleteHandler, new Action<GameObject, int, bool>(_OnListRemoveCell));
		AzurWorld.DungeonEntrustManager.UnregisterEvent(EDungeonEntrustEvents.DungeonMaterialTagShow, _OnTagShow);
		m_showTabList = null;
		m_currentModule = null;
		m_contentModules = null;
		if (m_contentModuleGoDict != null)
		{
			foreach (GameObject value in m_contentModuleGoDict.Values)
			{
				if (PrefabManager.Instance != null)
				{
					PrefabManager.Instance.RecycleByLoader(value);
				}
			}
			m_contentModuleGoDict = null;
		}
		ClearAllModules();
		_ReleaseStatic();
		if (m_moduleDoubleRewardTipItem != null)
		{
			AzurWorld.IntegrateMgr.TopBarModule.UnRegisterCustomModule<ModuleDoubleRewardTipItem>(m_moduleDoubleRewardTipItem.gameObject);
		}
		base.OnClose();
	}

	public void OnEsc()
	{
		if (m_param == null || !m_param.blockEscDuringMultipleTeamTransition)
		{
			UIManager.Close(name);
		}
	}

	public override bool GamepadEsc()
	{
		if (m_param != null && m_param.blockEscDuringMultipleTeamTransition)
		{
			return true;
		}
		return base.GamepadEsc();
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		_SetJump();
	}

	public override void RefreshPagePanel()
	{
		base.RefreshPagePanel();
		if (bShow)
		{
			_ApplyJump();
		}
	}

	public override void OnPreOpen()
	{
		m_moduleDoubleRewardTipItem = AzurWorld.IntegrateMgr.TopBarModule.RegisterCustomModule<ModuleDoubleRewardTipItem>(ModuleCommonTopBar.ModuleInsertPosition.First);
		_RefreshTabList();
		RefreshSuperScreenVisible();
	}

	public override void OnShow()
	{
		base.OnShow();
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(OnEsc);
		ResetActiveState();
		_ApplyJump();
		_UpdateDoubleRewardItemShow();
		if (m_showTagDirty)
		{
			_RefreshTabList();
			m_showTagDirty = false;
		}
		else if (m_currentModule != null)
		{
			m_moduleDoubleRewardTipItem?.SetHideByMaterialType(m_currentModule.CurrentMaterialType);
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		if (m_moduleDoubleRewardTipItem != null)
		{
			m_moduleDoubleRewardTipItem.SetActive(isActive: false).Forget();
		}
	}

	private void _SetJump()
	{
		m_jumpTagId = 0;
		m_jumpTypeId = 0;
		m_jumpMaterialId = 0;
		if (options is LuaUIOptions luaUIOptions)
		{
			LuaTable luaTable = luaUIOptions.Get<LuaTable>("jumpParams");
			if (luaTable == null)
			{
				return;
			}
			if (luaTable.ContainsKey(1))
			{
				m_jumpTagId = luaTable.Get<int>(1);
			}
			if (luaTable.ContainsKey(2))
			{
				m_jumpTypeId = luaTable.Get<int>(2);
			}
			if (luaTable.ContainsKey(3))
			{
				m_jumpMaterialId = luaTable.Get<int>(3);
			}
			if (m_jumpTagId > 0)
			{
				if (_CanApplyJump())
				{
					m_hasJumped = false;
					return;
				}
				m_jumpTagId = 0;
				m_jumpTypeId = 0;
				m_jumpMaterialId = 0;
			}
		}
		else
		{
			if (m_param == null)
			{
				return;
			}
			m_hasJumped = false;
			_ShowJumpUnlockMsg();
			if (m_param.dungeonMaterialId != 0)
			{
				TDDungeonMaterial data = TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(m_param.dungeonMaterialId);
				if (data == null)
				{
					return;
				}
				if (AzurWorld.DungeonEntrustManager.IsDungeonMaterialDiffUnlock(m_param.dungeonMaterialId))
				{
					TDDungeonMaterialType data2 = TDBaseTable<TDDungeonMaterialTypeTable, TDDungeonMaterialType, int>.GetData(data.type);
					if (!(data2 == null) && AzurWorld.DungeonEntrustManager.IsDungeonMaterialTypeUnlock(data2.id))
					{
						TDDungeonMaterialTag data3 = TDBaseTable<TDDungeonMaterialTagTable, TDDungeonMaterialTag, int>.GetData(data2.tagId);
						if (!(data3 == null) && AzurWorld.DungeonEntrustManager.IsDungeonMaterialTagUnlock(data3.id))
						{
							m_jumpTagId = data2.tagId;
							m_jumpTypeId = data2.id;
							m_jumpMaterialId = m_param.dungeonMaterialId;
						}
					}
					return;
				}
				if (_CheckJumpMaterialType(data.type) && m_param.toMaxUnlockTarget)
				{
					TDDungeonMaterialType data4 = TDBaseTable<TDDungeonMaterialTypeTable, TDDungeonMaterialType, int>.GetData(data.type);
					if (data4 == null || !AzurWorld.DungeonEntrustManager.IsDungeonMaterialTypeUnlock(data4.id))
					{
						return;
					}
					TDDungeonMaterialTag data5 = TDBaseTable<TDDungeonMaterialTagTable, TDDungeonMaterialTag, int>.GetData(data4.tagId);
					if (data5 == null || !AzurWorld.DungeonEntrustManager.IsDungeonMaterialTagUnlock(data5.id))
					{
						return;
					}
					m_jumpMaterialId = 0;
					m_jumpTagId = data4.tagId;
					m_jumpTypeId = data4.id;
					List<TDDungeonMaterial> list = new List<TDDungeonMaterial>();
					foreach (KeyValuePair<int, TDDungeonMaterial> item in TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance())
					{
						TDDungeonMaterial value = item.Value;
						if (value.type == m_jumpTypeId)
						{
							list.Add(value);
						}
					}
					list.Sort((TDDungeonMaterial infoA, TDDungeonMaterial infoB) => infoA.diff.CompareTo(infoB.diff));
					for (int num = list.Count - 1; num >= 0; num--)
					{
						TDDungeonMaterial tDDungeonMaterial = list.get_Item(num);
						if (tDDungeonMaterial.diff < data.diff && AzurWorld.DungeonEntrustManager.IsDungeonMaterialDiffUnlock(tDDungeonMaterial.id))
						{
							m_jumpMaterialId = tDDungeonMaterial.id;
							break;
						}
					}
					return;
				}
			}
			if (m_param.dungeonMaterialTypeId != 0)
			{
				if (_CheckJumpMaterialType(m_param.dungeonMaterialTypeId))
				{
					TDDungeonMaterialType data6 = TDBaseTable<TDDungeonMaterialTypeTable, TDDungeonMaterialType, int>.GetData(m_param.dungeonMaterialTypeId);
					TDDungeonMaterialTag data7 = TDBaseTable<TDDungeonMaterialTagTable, TDDungeonMaterialTag, int>.GetData(data6.tagId);
					if (!(data7 == null) && AzurWorld.DungeonEntrustManager.IsDungeonMaterialTagUnlock(data7.id))
					{
						m_jumpTagId = data6.tagId;
						m_jumpTypeId = m_param.dungeonMaterialTypeId;
						m_jumpMaterialId = 0;
					}
				}
			}
			else if (m_param.dungeonMaterialTagId != 0)
			{
				TDDungeonMaterialTag data8 = TDBaseTable<TDDungeonMaterialTagTable, TDDungeonMaterialTag, int>.GetData(m_param.dungeonMaterialTagId);
				if (!(data8 == null) && AzurWorld.DungeonEntrustManager.IsDungeonMaterialTagUnlock(data8.id))
				{
					m_jumpTagId = m_param.dungeonMaterialTagId;
					m_jumpTypeId = 0;
					m_jumpMaterialId = 0;
				}
			}
		}
	}

	private void _ShowJumpUnlockMsg()
	{
		int dungeonMaterialId = m_param.dungeonMaterialId;
		int num = m_param.dungeonMaterialTypeId;
		int num2 = m_param.dungeonMaterialTagId;
		if (dungeonMaterialId != 0)
		{
			TDDungeonMaterial data = TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(dungeonMaterialId);
			if (data == null)
			{
				return;
			}
			num = data.type;
		}
		if (dungeonMaterialId != 0 || num != 0)
		{
			TDDungeonMaterialType data2 = TDBaseTable<TDDungeonMaterialTypeTable, TDDungeonMaterialType, int>.GetData(num);
			if (data2 == null)
			{
				return;
			}
			num2 = data2.tagId;
		}
		if (num2 != 0 && !(TDBaseTable<TDDungeonMaterialTagTable, TDDungeonMaterialTag, int>.GetData(num2) == null))
		{
			DungeonEntrustManager dungeonEntrustManager = AzurWorld.DungeonEntrustManager;
			if (!dungeonEntrustManager.IsDungeonMaterialTagUnlock(num2))
			{
				dungeonEntrustManager.ShowDungeonMaterialConditionMsg(num2, EDungeonMaterialConditionType.TagUnlock);
			}
			else if (num != 0 && !dungeonEntrustManager.IsDungeonMaterialTypeUnlock(num))
			{
				dungeonEntrustManager.ShowDungeonMaterialConditionMsg(num, EDungeonMaterialConditionType.TypeUnlock);
			}
			else if (dungeonMaterialId != 0 && !dungeonEntrustManager.IsDungeonMaterialDiffUnlock(dungeonMaterialId))
			{
				dungeonEntrustManager.ShowDungeonMaterialConditionMsg(dungeonMaterialId, EDungeonMaterialConditionType.DiffUnlock);
			}
		}
	}

	private bool _CheckJumpMaterialType(int materialTypeId)
	{
		TDDungeonMaterialType data = TDBaseTable<TDDungeonMaterialTypeTable, TDDungeonMaterialType, int>.GetData(materialTypeId);
		if (data == null)
		{
			return false;
		}
		bool flag = AzurWorld.DungeonEntrustManager.IsDungeonMaterialTypeUnlock(data.id);
		if (!flag && AzurWorld.DungeonEntrustManager.IsDungeonMaterialTagUnlock(data.tagId))
		{
			List<int> typeListByTagId = TDDungeonMaterialTypeTable.GetTypeListByTagId(data.tagId);
			for (int i = 0; i < typeListByTagId.Count; i++)
			{
				int num = typeListByTagId.get_Item(i);
				if (AzurWorld.DungeonEntrustManager.IsDungeonMaterialTypeUnlock(num))
				{
					m_param.dungeonMaterialTypeId = num;
					m_jumpTagId = data.tagId;
					m_jumpTypeId = m_param.dungeonMaterialTypeId;
					m_jumpMaterialId = 0;
					break;
				}
			}
		}
		return flag;
	}

	private bool _CanApplyJump()
	{
		if (TDBaseTable<TDDungeonMaterialTagTable, TDDungeonMaterialTag, int>.GetData(m_jumpTagId) == null || !AzurWorld.DungeonEntrustManager.IsDungeonMaterialTagUnlock(m_jumpTagId))
		{
			return false;
		}
		int num = m_jumpTypeId;
		if (m_jumpMaterialId > 0)
		{
			TDDungeonMaterial data = TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(m_jumpMaterialId);
			if (data == null || (num > 0 && data.type != num) || !AzurWorld.DungeonEntrustManager.IsDungeonMaterialDiffUnlock(m_jumpMaterialId))
			{
				return false;
			}
			num = data.type;
		}
		if (num <= 0)
		{
			return true;
		}
		TDDungeonMaterialType data2 = TDBaseTable<TDDungeonMaterialTypeTable, TDDungeonMaterialType, int>.GetData(num);
		if (data2 != null && data2.tagId == m_jumpTagId)
		{
			return AzurWorld.DungeonEntrustManager.IsDungeonMaterialTypeUnlock(num);
		}
		return false;
	}

	private void _ApplyJump()
	{
		if (m_hasJumped || m_jumpTagId <= 0 || m_showTabList == null || m_contentModules == null)
		{
			return;
		}
		if (!_CanApplyJump())
		{
			m_hasJumped = true;
			return;
		}
		int num = m_showTabList.IndexOf(m_jumpTagId);
		if (num < 0)
		{
			return;
		}
		if (num == m_curTabIndex)
		{
			if (m_contentModules.TryGetValue(m_jumpTagId, out var value))
			{
				value.SetData(m_jumpTagId, _OnSelectTypeChange, m_jumpTypeId, m_jumpMaterialId);
				m_currentModule = value;
				m_moduleDoubleRewardTipItem?.SetHideByMaterialType(m_currentModule.CurrentMaterialType);
			}
			else
			{
				_ShowModule(num, show: true);
			}
		}
		else
		{
			_OnTabSelect(num);
		}
		m_hasJumped = true;
	}

	private void _RefreshTabList()
	{
		m_showTabList.Clear();
		foreach (KeyValuePair<int, TDDungeonMaterialTag> item in TDBaseTable<TDDungeonMaterialTagTable, TDDungeonMaterialTag, int>.GetInstance())
		{
			if (!AzurWorld.DungeonEntrustManager.IsDungeonMaterialCondComplete(item.Key, EDungeonMaterialConditionType.TagShow))
			{
				continue;
			}
			if (!m_hasJumped && AzurWorld.DungeonEntrustManager.IsDungeonMaterialCondComplete(item.Key, EDungeonMaterialConditionType.TagUnlock))
			{
				if (item.Key == m_jumpTagId)
				{
					m_curTabIndex = m_showTabList.Count;
				}
				else if (m_curTabIndex < 0)
				{
					m_curTabIndex = m_showTabList.Count;
				}
			}
			m_showTabList.Add(item.Key);
		}
		if (m_curTabIndex >= 0)
		{
			_ShowModule(m_curTabIndex, show: true);
			if (m_showTabList.Count > 5)
			{
				m_scrollview.enabled = true;
				m_tranList.pivot = new Vector2(0f, 0f);
				m_layoutGroup.childAlignment = TextAnchor.MiddleLeft;
			}
			else
			{
				m_scrollview.enabled = false;
				m_tranList.pivot = new Vector2(0.5f, 0f);
				m_layoutGroup.childAlignment = TextAnchor.MiddleCenter;
			}
			m_listTab.totalCount = m_showTabList.Count;
			m_listTab.ReloadData(isReload: true);
			m_hasJumped = true;
		}
	}

	private void _ShowModule(int index, bool show)
	{
		if (index >= m_showTabList.Count)
		{
			MJLog.LogError("访问tab越界，tab数量：{0}，访问下标：{1}", m_showTabList.Count, index);
			return;
		}
		int num = m_showTabList.get_Item(index);
		bool flag = show && !m_hasJumped && num == m_jumpTagId;
		if (!m_contentModuleGoDict.TryGetValue(num, out var value))
		{
			value = UIManager.uiLoader.Spawn("UI/Pages/DungeonMaterial/moduleDungeonMaterialContent.prefab", m_tranContent, defaultActive: true, EAssetOperationModule.UI);
			ModuleDungeonMaterialContent moduleDungeonMaterialContent = AddModuleMulti<ModuleDungeonMaterialContent, GameObject>(this, value);
			if (flag)
			{
				moduleDungeonMaterialContent.SetData(m_showTabList.get_Item(index), _OnSelectTypeChange, m_jumpTypeId, m_jumpMaterialId);
			}
			else
			{
				moduleDungeonMaterialContent.SetData(m_showTabList.get_Item(index), _OnSelectTypeChange);
			}
			m_contentModules.set_Item(num, moduleDungeonMaterialContent);
			m_contentModuleGoDict.set_Item(num, value);
		}
		else
		{
			if (flag)
			{
				m_contentModules.get_Item(num).SetData(num, _OnSelectTypeChange, m_jumpTypeId, m_jumpMaterialId);
			}
			value.SetActive(show);
			UIEntityRegistry.RunBevSystem(m_contentModules.get_Item(num), show ? EUIStatus.Showed : EUIStatus.Hide);
		}
		if (show)
		{
			m_currentModule = m_contentModules.get_Item(num);
			m_moduleDoubleRewardTipItem?.SetHideByMaterialType(m_currentModule.CurrentMaterialType);
			TDDungeonMaterialTag data = TDBaseTable<TDDungeonMaterialTagTable, TDDungeonMaterialTag, int>.GetData(num);
			string[] bg = data.bg;
			if (bg != null && bg.Length > 0)
			{
				m_imgBg.Value = data.bg[0];
			}
		}
	}

	private void _OnClickPrevTab()
	{
		if (m_showTabList == null || m_showTabList.Count <= 1 || m_curTabIndex < 0)
		{
			return;
		}
		int curTabIndex = m_curTabIndex;
		int count = m_showTabList.Count;
		for (int i = 1; i < count; i++)
		{
			int index = (curTabIndex - i + count) % count;
			int id = m_showTabList.get_Item(index);
			if (AzurWorld.DungeonEntrustManager.IsDungeonMaterialCondComplete(id, EDungeonMaterialConditionType.TagUnlock))
			{
				m_tabTableCom.GetCellByIndex(index)?.PerformClick();
				break;
			}
		}
	}

	private void _OnClickNextTab()
	{
		if (m_showTabList == null || m_showTabList.Count <= 1 || m_curTabIndex < 0)
		{
			return;
		}
		int curTabIndex = m_curTabIndex;
		int count = m_showTabList.Count;
		for (int i = 1; i < count; i++)
		{
			int index = (curTabIndex + i) % count;
			int id = m_showTabList.get_Item(index);
			if (AzurWorld.DungeonEntrustManager.IsDungeonMaterialCondComplete(id, EDungeonMaterialConditionType.TagUnlock))
			{
				m_tabTableCom.GetCellByIndex(index)?.PerformClick();
				break;
			}
		}
	}

	private void _OnSelectTypeChange(int typeId)
	{
		m_moduleDoubleRewardTipItem?.SetHideByMaterialType(typeId);
	}

	private void _OnTableAddTabCell(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		if (id >= 0 && id < m_showTabList.Count)
		{
			GameObject go = cell.gameObject;
			CellDungeonMaterialTab cellDungeonMaterialTab = m_tabTableCom.Spawn(go, id);
			cellDungeonMaterialTab.SetData(m_showTabList.get_Item(id), id, _OnTabSelect);
			cellDungeonMaterialTab.Select(id == m_curTabIndex);
		}
	}

	private void _OnListAddCell(GameObject go, int index, bool isAnim)
	{
		if (index >= 0 && index < m_showTabList.Count)
		{
			CellDungeonMaterialTab cellDungeonMaterialTab = m_tabTableCom.Spawn(go, index);
			m_listTab.SetTableComponent(bAdd: true, index, cellDungeonMaterialTab);
			cellDungeonMaterialTab.SetData(m_showTabList.get_Item(index), index, _OnTabSelect);
			cellDungeonMaterialTab.Select(index == m_curTabIndex);
			cellDungeonMaterialTab.SetLastDecoActive(index == m_showTabList.Count - 1);
		}
	}

	private void _OnListRemoveCell(GameObject go, int index, bool arg3)
	{
		m_listTab.SetTableComponent(bAdd: false, index);
	}

	private void _OnTabSelect(int index)
	{
		if (index == m_curTabIndex)
		{
			return;
		}
		if (m_curTabIndex >= 0)
		{
			AnimationState animationState = m_anim.get_Item(m_playingTabAnimName);
			if (animationState != null)
			{
				m_anim.Stop(m_playingTabAnimName);
				animationState.time = 0f;
			}
			m_tabTableCom.GetCellByIndex(m_curTabIndex)?.Select(select: false);
			_ShowModule(m_curTabIndex, show: false);
		}
		m_playingTabAnimName = ((m_curTabIndex > index) ? "anim_pageDungeonMaterial_changeL" : "anim_pageDungeonMaterial_changeR");
		m_anim.Play(m_playingTabAnimName);
		m_curTabIndex = index;
		m_tabTableCom.GetCellByIndex(m_curTabIndex)?.Select(select: true);
		_ShowModule(m_curTabIndex, show: true);
	}

	private void _OnTagShow(EDungeonEntrustEvents type, VarList showTag)
	{
		if (bShow)
		{
			_RefreshTabList();
		}
		else
		{
			m_showTagDirty = true;
		}
	}

	private void _OnDetailPageOpen(EUIStatus id, VarList args)
	{
		EUIStatus pageStatus = UIManager.GetPageStatus(name);
		if (args != null && (args.GetString(0) == "pageDungeonMaterialDetail" || args.GetString(0) == "PageMultipleTeam") && pageStatus == EUIStatus.Showed)
		{
			m_rectContent.SetActive(_active: false);
			m_rectCloud.SetActive(_active: false);
			m_tranContent.SetActive(_active: false);
			if (m_moduleDoubleRewardTipItem != null)
			{
				m_moduleDoubleRewardTipItem.SetHideByOtherPanel(hide: true);
			}
		}
	}

	private void _OnDetailPageClose(EUIStatus id, VarList args)
	{
		EUIStatus pageStatus = UIManager.GetPageStatus(name);
		if (args != null && (args.GetString(0) == "pageDungeonMaterialDetail" || args.GetString(0) == "PageMultipleTeam") && pageStatus == EUIStatus.Showed)
		{
			ResetActiveState();
			_UpdateDoubleRewardItemShow();
		}
	}

	private void ResetActiveState()
	{
		m_rectContent.SetActive(_active: true);
		m_rectCloud.SetActive(_active: true);
		m_tranContent.SetActive(_active: true);
	}

	private void _UpdateDoubleRewardItemShow()
	{
		if (m_moduleDoubleRewardTipItem != null)
		{
			if (m_currentModule != null)
			{
				m_moduleDoubleRewardTipItem.SetHideByMaterialType(m_currentModule.CurrentMaterialType);
			}
			EUIStatus pageStatus = UIManager.GetPageStatus("pageDungeonMaterialDetail");
			EUIStatus pageStatus2 = UIManager.GetPageStatus("PageMultipleTeam");
			m_moduleDoubleRewardTipItem.SetHideByOtherPanel(pageStatus == EUIStatus.Showed || pageStatus2 == EUIStatus.Showed);
		}
	}

	private void RefreshSuperScreenVisible()
	{
		if (ResolutionUtility.CheckSuperWidthScreen())
		{
			m_safeContent.CustomNotchFit = 197f;
		}
	}
}
