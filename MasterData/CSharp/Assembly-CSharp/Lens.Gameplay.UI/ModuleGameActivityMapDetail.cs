using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleGameActivityMapDetail : UIModule
{
	private const string TXT_TITTLE = "txt_tittle";

	private const string TXT_DESC = "txt_desc";

	private const string TXT_TIME = "txt_time";

	private const string GO_MODULE = "go_module";

	private LTextMeshProUGUIBinderWrap<string> m_txtTittle;

	private LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	private LTextMeshProUGUIBinderWrap<string> m_txtTime;

	private GameObjectBinderWrapBool m_goModule;

	private const int ActivityId = 20001;

	private GameEventStore m_gameEventStore;

	private LuaTable m_gameEventLuaStore;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTittle = new LTextMeshProUGUIBinderWrap<string>("txt_tittle", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_goModule = new GameObjectBinderWrapBool("go_module", bind);
	}

	public override void Created()
	{
		m_gameEventStore = StoreManager.GetStore<GameEventStore>();
		m_gameEventLuaStore = LuaShitManager.L_GameEventStore;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RefreshGameEventListener(listen: true);
		RefreshView();
	}

	public override void OnClose()
	{
		RefreshGameEventListener(listen: false);
		base.OnClose();
	}

	private void RefreshGameEventListener(bool listen)
	{
		if (m_gameEventLuaStore != null)
		{
			m_gameEventLuaStore.DoStoreUnListenCallFunc<int>("gameEventEnd", OnGameEventEnd);
			if (listen)
			{
				m_gameEventLuaStore.DoStoreListenCallFunc<int>("gameEventEnd", OnGameEventEnd);
			}
		}
	}

	private void OnGameEventEnd(int activityId)
	{
		if (activityId == 20001)
		{
			RefreshView();
		}
	}

	private void RefreshView()
	{
		bool flag = TryGetActivityData(20001, out var eventCfg, out var eventData) && IsActivityVisible(eventCfg);
		m_goModule.Value = flag;
		if (!flag)
		{
			ClearView();
			return;
		}
		m_txtDesc.Value = GetDescByActivityId(20001);
		m_txtTittle.Value = eventCfg.name.value;
		m_txtTime.Value = ((eventData != null) ? TDWordsTable.GetValue("ui_game_events_end_time") : string.Empty);
	}

	private void ClearView()
	{
		m_txtTittle.Value = string.Empty;
		m_txtDesc.Value = string.Empty;
		m_txtTime.Value = string.Empty;
	}

	private bool TryGetActivityData(int activityId, out TDGameEvents eventCfg, out GameEventData eventData)
	{
		eventCfg = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(activityId);
		eventData = null;
		if (eventCfg.rowOffset == 0 || m_gameEventStore == null)
		{
			return false;
		}
		if (m_gameEventStore.TryGetGameEventData(activityId, out eventData))
		{
			return eventData != null;
		}
		return false;
	}

	private bool IsActivityVisible(TDGameEvents eventCfg)
	{
		if (CheckActivityTime(eventCfg) && CheckActivityUnlock(eventCfg))
		{
			return CheckGuideTaskFinished(eventCfg);
		}
		return false;
	}

	private bool CheckActivityTime(TDGameEvents eventCfg)
	{
		if (eventCfg.timelimit <= 0)
		{
			return false;
		}
		if (!AzurWorld.CommonTimeManager.TryGetStartTime(eventCfg.timelimit, out var startTime) || !AzurWorld.CommonTimeManager.TryGetEndTime(eventCfg.timelimit, out var endTime))
		{
			return false;
		}
		double nowServer = TimeUtility.NowServer;
		if (nowServer >= (double)startTime)
		{
			return nowServer <= (double)endTime;
		}
		return false;
	}

	private bool CheckActivityUnlock(TDGameEvents eventCfg)
	{
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(34))
		{
			return false;
		}
		List<List<int>> listListInt = Singleton<TableMgr>.Instance.GetListListInt(eventCfg.conditionVStr);
		if (!AreConditionsComplete(listListInt) && eventCfg.unlockShow != 1)
		{
			return false;
		}
		return CheckPreShowCondition(eventCfg);
	}

	private bool CheckPreShowCondition(TDGameEvents eventCfg)
	{
		List<List<int>> listListInt = Singleton<TableMgr>.Instance.GetListListInt(eventCfg.preShowConditionVStr);
		return AreConditionsComplete(listListInt);
	}

	private bool CheckGuideTaskFinished(TDGameEvents eventCfg)
	{
		if (eventCfg.guideTaskId > 0)
		{
			return AzurWorld.TaskMgr.IsFinishTask(eventCfg.guideTaskId);
		}
		return true;
	}

	private bool AreConditionsComplete(List<List<int>> conditionGroups)
	{
		if (conditionGroups == null || conditionGroups.Count <= 0)
		{
			return true;
		}
		for (int i = 0; i < conditionGroups.Count; i++)
		{
			List<int> list = conditionGroups.get_Item(i);
			if (list == null || list.Count <= 0)
			{
				continue;
			}
			using LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			for (int j = 0; j < list.Count; j++)
			{
				luaTable[j + 1] = list.get_Item(j);
			}
			if (!LuaShitManager.ConditionManager.DoFunc<LuaTable, bool>("singleIsComplete", luaTable))
			{
				return false;
			}
		}
		return true;
	}

	private string GetDescByActivityId(int activityId)
	{
		foreach (KeyValuePair<int, TDGameEventsKiboDuelMap> item in TDBaseTable<TDGameEventsKiboDuelMapTable, TDGameEventsKiboDuelMap, int>.GetInstance())
		{
			TDGameEventsKiboDuelMap value = item.Value;
			if (value.gameEventId == activityId)
			{
				return value.desc.value;
			}
		}
		return string.Empty;
	}
}
