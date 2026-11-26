using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Framework;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.DungeonEntrust;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.UI;

public class MultiLimitEntrust
{
	private string m_timerName = "MultiLimitEntrustTimer";

	private Dictionary<int, MultiLimitEntrustData> m_MultiDic = new Dictionary<int, MultiLimitEntrustData>();

	private Timer m_Timer = new Timer();

	private List<int> m_TimerList = new List<int>();

	private List<int> m_RemoveList = new List<int>();

	private List<List<int>> m_tmpMultiList = new List<List<int>>();

	public List<int> GetLimitedMultiLimitEntrust()
	{
		return m_TimerList;
	}

	public void Add(int id, int status, ulong startTime, ulong endTime, int star, int score, int sceneId, uint enableEndTime)
	{
		MultiLimitEntrustData value = new MultiLimitEntrustData(id, status, startTime, endTime, star, score, sceneId, enableEndTime);
		m_MultiDic.set_Item(id, value);
		if (value.EnableEndTime != 0 && (double)value.EnableEndTime > TimeUtility.NowServer)
		{
			if (!m_TimerList.Contains(id))
			{
				m_TimerList.Add(id);
				if (m_TimerList.Count == 1)
				{
					StoreManager.GetStore<MultiTeamStore>().m_MultiTeamTimer.StartTimer(m_timerName, 1, OnTimer);
					StoreManager.GetStore<MultiTeamStore>().m_MultiTeamTimer.AddSelfRemoveTimer(m_timerName);
				}
			}
			string str = $"MultiSurpriseNotice_{id}_{value.EnableEndTime}";
			if (GameUtil.GetLocalIntVal(str) == 0)
			{
				GameUtil.SetLocalValue(str, 1);
				CastEvent(isAdd: true, id);
			}
		}
		else if (m_TimerList.Contains(id))
		{
			m_TimerList.Remove(id);
			CastEvent(isAdd: false, id);
		}
	}

	public void TryGetEntrustEndTime(int id, out uint endTime)
	{
		if (m_MultiDic.TryGetValue(id, out var value))
		{
			endTime = value.EnableEndTime;
			_ = value.EnableEndTime;
			_ = 0;
		}
		else
		{
			endTime = 0u;
		}
	}

	public void OpenSurpriseUI(int id, uint enableEndTime)
	{
		if (AzurWorld.StoryMgr.IsPlaying)
		{
			return;
		}
		SurpriseTipData surpriseTipData = ClassManager.Get<SurpriseTipData>();
		int level_id = LuaShitManager.L_MultiDungeonStore.DoFunc<int, int>("getLevelIdByDungeonId", id);
		surpriseTipData.OnClose = () =>
		{
			if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.Dungeon)
			{
				WorldAdapter.ShowFlyMsg(TDWordsTable.Get("ui_notice_leftinsert_multidungeon_tips"));
			}
			else
			{
				Page page = UIManager.GetPage("pageAbbysMain");
				if (page != null && page.isShowed)
				{
					if (UIManager.GetPage("pageDungeonEntrustEntrance") != null)
					{
						UIManager.Close("pageAbbysMain", null, () =>
						{
							LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
							luaOptions.table.Set("entrustType", 6);
							UIManager.Open("pageEntrustChallenge", luaOptions);
						});
						return;
					}
					UIManager.Close("pageAbbysMain");
				}
				if (UIManager.GetPage("pageEntrustChallenge") == null && UIManager.GetPage("pageDungeonEntrustEntrance") == null)
				{
					PageDungeonEntrustEntranceParam pageDungeonEntrustEntranceParam = ClassManager.Get<PageDungeonEntrustEntranceParam>();
					pageDungeonEntrustEntranceParam.OnReset();
					pageDungeonEntrustEntranceParam.EntrustType = EDungeonEntrustEntranceType.CrisisCrusade;
					PageCrisesConfrontationDetailUIOptions pageCrisesConfrontationDetailUIOptions = ClassManager.Get<PageCrisesConfrontationDetailUIOptions>();
					pageCrisesConfrontationDetailUIOptions.OnReset();
					pageCrisesConfrontationDetailUIOptions.ConfigId = level_id;
					pageDungeonEntrustEntranceParam.jumpOptions = pageCrisesConfrontationDetailUIOptions;
					UIManager.Open<PageDungeonEntrustEntrance>(pageDungeonEntrustEntranceParam);
				}
			}
		};
		surpriseTipData.Content = TDBaseTable<TDDungeonCrisiscrusadeTable, TDDungeonCrisiscrusade, int>.GetData(level_id).name.value;
		surpriseTipData.LeftTime = enableEndTime;
		TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(id);
		if (data.enemy.Count > 0)
		{
			TDEnemy data2 = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(data.enemy.get_Item(0).get_Item(0));
			if (data2 != null)
			{
				surpriseTipData.BossImg = data2.avatarTexture[0];
			}
		}
		AzurWorld.FlymsgManager.Enqueue("PageMultiSurprise", surpriseTipData);
	}

	public void Remove(int id)
	{
		m_MultiDic.Remove(id);
	}

	public void ClearData()
	{
		m_MultiDic.Clear();
		m_TimerList.Clear();
		m_RemoveList.Clear();
	}

	private void OnTimer(float dt)
	{
		foreach (int timer in m_TimerList)
		{
			if (m_MultiDic.TryGetValue(timer, out var value) && (double)value.EnableEndTime <= TimeUtility.NowServer)
			{
				CastEvent(isAdd: false, timer);
				m_RemoveList.Add(timer);
			}
		}
		foreach (int remove in m_RemoveList)
		{
			m_TimerList.Remove(remove);
		}
		m_RemoveList.Clear();
		if (m_TimerList.Count == 0)
		{
			StoreManager.GetStore<MultiTeamStore>().m_MultiTeamTimer.ClearTimer(m_timerName);
		}
	}

	private void CastEvent(bool isAdd, int id)
	{
		VarList varList = VarList.Get();
		varList.AddBool(isAdd);
		varList.AddInt(id);
		EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiLimitChange, varList);
	}
}
