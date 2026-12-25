using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class MajorBattleFieldDataContainerBase : IMajorBattleFieldDataContainerBase
{
	protected MajorBattleFieldDataSectionBase m_section;

	public virtual void _0024ldE(MajorBattleFieldDataSectionBase p1)
	{
		m_section = p1;
	}

	public void _0024WCE(int p1, int p2, int p3)
	{
		MajorBattleFieldTeamInfo majorBattleFieldTeamInfo = _0024TTc(p1).Teams.get_Item(p2);
		if (majorBattleFieldTeamInfo.ActionCountUsed != p3)
		{
			majorBattleFieldTeamInfo.ActionCountUsed = p3;
			m_section._0024wHd();
		}
	}

	public MajorBattleFieldEntryInfo _0024VCE(int p1)
	{
		if (!m_section.Entries.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024XCE(int p1)
	{
		MajorBattleFieldEntryInfo majorBattleFieldEntryInfo = _0024VCE(p1);
		if (majorBattleFieldEntryInfo == null)
		{
			m_section.Entries.Add(p1, new MajorBattleFieldEntryInfo
			{
				EntryId = p1
			});
			m_section._0024wHd();
		}
		else if (majorBattleFieldEntryInfo.CurrentRun != null)
		{
			majorBattleFieldEntryInfo.CurrentRun = null;
			m_section._0024wHd();
		}
	}

	public void _0024yCE(int p1, int p2, int p3, int p4, List<int> p5, List<int> p6, Dictionary<int, int> p7, Dictionary<int, int> p8, Dictionary<int, MajorBattleFieldInitialOwner> p9, Dictionary<int, List<int>> p10, Dictionary<int, MajorBattleFieldRouteConnectivityConfig> p11)
	{
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = new MajorBattleFieldRunInfo
		{
			EntryId = p1,
			Difficulty = p2,
			Supply = p3,
			MaxSupply = p4,
			CommanderCharIds = new List<int>(p5),
			DeputyCharIds = new List<int>(p6)
		};
		foreach (int item in p5)
		{
			majorBattleFieldRunInfo.Teams.Add(item, new MajorBattleFieldTeamInfo
			{
				TeamId = item,
				ExtraMoveCost = p7.get_Item(item),
				ExtraDailyActionCount = p8.get_Item(item)
			});
		}
		foreach (KeyValuePair<int, MajorBattleFieldInitialOwner> item2 in p9)
		{
			majorBattleFieldRunInfo.Grids.Add(item2.Key, new MajorBattleFieldGridInfo
			{
				GridId = item2.Key,
				Owner = item2.Value,
				StaticEffectIds = new List<int>(p10.get_Item(item2.Key))
			});
		}
		majorBattleFieldRunInfo.Routes = p11;
		_0024VCE(p1).CurrentRun = majorBattleFieldRunInfo;
		m_section._0024wHd();
	}

	public void _0024YCE(int p1, int p2, int p3, List<int> p4)
	{
		MajorBattleFieldTeamInfo majorBattleFieldTeamInfo = _0024TTc(p1).Teams.get_Item(p2);
		bool flag = false;
		if (!majorBattleFieldTeamInfo.DeputyCharIds.SequenceEqual(p4))
		{
			majorBattleFieldTeamInfo.DeputyCharIds = new List<int>(p4);
			flag = true;
		}
		if (majorBattleFieldTeamInfo.GridId != p3)
		{
			majorBattleFieldTeamInfo.GridId = p3;
			flag = true;
		}
		if (!majorBattleFieldTeamInfo.IsDeployed)
		{
			majorBattleFieldTeamInfo.IsDeployed = true;
			flag = true;
		}
		if (flag)
		{
			m_section._0024wHd();
		}
	}

	public void _0024MpE(int p1, int p2, int p3, int p4)
	{
		MajorBattleFieldTeamInfo majorBattleFieldTeamInfo = _0024TTc(p1).Teams.get_Item(p2);
		if (majorBattleFieldTeamInfo.ExtraMoveCost != p3 || majorBattleFieldTeamInfo.ExtraDailyActionCount != p4)
		{
			majorBattleFieldTeamInfo.ExtraMoveCost = p3;
			majorBattleFieldTeamInfo.ExtraDailyActionCount = p4;
			m_section._0024wHd();
		}
	}

	public void _0024zCE(int p1, int p2)
	{
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = _0024TTc(p1);
		MajorBattleFieldTeamInfo majorBattleFieldTeamInfo = majorBattleFieldRunInfo.Teams.get_Item(p2);
		majorBattleFieldTeamInfo.IsDeployed = false;
		majorBattleFieldTeamInfo.DeputyCharIds.Clear();
		majorBattleFieldTeamInfo.GridId = 0;
		majorBattleFieldTeamInfo.BattleInfo = null;
		majorBattleFieldTeamInfo.ActionCountUsed = 0;
		majorBattleFieldTeamInfo.LastReturnDay = majorBattleFieldRunInfo.Day;
		majorBattleFieldTeamInfo.CharHpRemainPercent.Clear();
		m_section._0024wHd();
	}

	public void _0024npE(int p1, int p2, Dictionary<int, int> p3)
	{
		MajorBattleFieldTeamInfo majorBattleFieldTeamInfo = _0024TTc(p1).Teams.get_Item(p2);
		bool flag = false;
		foreach (KeyValuePair<int, int> item in p3)
		{
			if (!majorBattleFieldTeamInfo.CharHpRemainPercent.TryGetValue(item.Key, out var value) || value != item.Value)
			{
				majorBattleFieldTeamInfo.CharHpRemainPercent.set_Item(item.Key, item.Value);
				flag = true;
			}
		}
		if (flag)
		{
			m_section._0024wHd();
		}
	}

	public void _0024BpE(int p1, int p2, int p3)
	{
		MajorBattleFieldTeamInfo majorBattleFieldTeamInfo = _0024TTc(p1).Teams.get_Item(p2);
		majorBattleFieldTeamInfo.GridId = p3;
		majorBattleFieldTeamInfo.BattleInfo = null;
		m_section._0024wHd();
	}

	public void _0024ZCE(int p1, int p2, int p3)
	{
		MajorBattleFieldTeamInfo majorBattleFieldTeamInfo = _0024TTc(p1).Teams.get_Item(p2);
		int actionCountUsed = checked(majorBattleFieldTeamInfo.ActionCountUsed + 1);
		majorBattleFieldTeamInfo.GridId = p3;
		majorBattleFieldTeamInfo.ActionCountUsed = actionCountUsed;
		majorBattleFieldTeamInfo.BattleInfo = null;
		m_section._0024wHd();
	}

	public void _0024adE(int p1, int p2, int p3)
	{
		MajorBattleFieldTeamInfo majorBattleFieldTeamInfo = _0024TTc(p1).Teams.get_Item(p2);
		checked
		{
			int actionCountUsed = majorBattleFieldTeamInfo.ActionCountUsed + 1;
			int battleWinCount = majorBattleFieldTeamInfo.BattleWinCount + 1;
			majorBattleFieldTeamInfo.GridId = p3;
			majorBattleFieldTeamInfo.ActionCountUsed = actionCountUsed;
			majorBattleFieldTeamInfo.BattleInfo = null;
			majorBattleFieldTeamInfo.BattleWinCount = battleWinCount;
			m_section._0024wHd();
		}
	}

	public void _0024AdE(int p1, int p2)
	{
		MajorBattleFieldTeamInfo majorBattleFieldTeamInfo = _0024TTc(p1).Teams.get_Item(p2);
		if (majorBattleFieldTeamInfo.BattleInfo != null)
		{
			majorBattleFieldTeamInfo.BattleInfo = null;
			m_section._0024wHd();
		}
	}

	public void _0024bdE(int p1, int p2, MajorBattleFieldTeamBattleInfo p3)
	{
		_0024TTc(p1).Teams.get_Item(p2).BattleInfo = p3._0024wJb();
		m_section._0024wHd();
	}

	public bool _0024BdE(int p1)
	{
		bool flag = false;
		foreach (MajorBattleFieldTeamInfo value in _0024TTc(p1).Teams.Values)
		{
			if (value.BattleInfo != null)
			{
				value.BattleInfo = null;
				flag = true;
			}
		}
		if (flag)
		{
			m_section._0024wHd();
		}
		return flag;
	}

	public void _0024cdE(int p1)
	{
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = _0024TTc(p1);
		int day = majorBattleFieldRunInfo.Day + 1;
		majorBattleFieldRunInfo.Day = day;
		foreach (MajorBattleFieldTeamInfo value in majorBattleFieldRunInfo.Teams.Values)
		{
			value.ActionCountUsed = 0;
			value.BattleInfo = null;
		}
		m_section._0024wHd();
	}

	public void _0024CdE(int p1, int p2)
	{
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = _0024TTc(p1);
		if (majorBattleFieldRunInfo.Difficulty != p2)
		{
			majorBattleFieldRunInfo.Difficulty = p2;
			m_section._0024wHd();
		}
	}

	public void _0024ddE(int p1)
	{
		MajorBattleFieldEntryInfo majorBattleFieldEntryInfo = _0024VCE(p1);
		if (majorBattleFieldEntryInfo.CurrentRun != null)
		{
			majorBattleFieldEntryInfo.CurrentRun = null;
			m_section._0024wHd();
		}
	}

	public void _0024DdE(int p1)
	{
		MajorBattleFieldEntryInfo majorBattleFieldEntryInfo = _0024VCE(p1);
		MajorBattleFieldRunInfo currentRun = majorBattleFieldEntryInfo.CurrentRun;
		bool flag = false;
		if (!currentRun.IsFinish)
		{
			currentRun.IsFinish = true;
			flag = true;
		}
		if (!majorBattleFieldEntryInfo.IsCompleted)
		{
			majorBattleFieldEntryInfo.IsCompleted = true;
			flag = true;
		}
		foreach (MajorBattleFieldTeamInfo value in currentRun.Teams.Values)
		{
			if (value.BattleInfo != null)
			{
				value.BattleInfo = null;
				flag = true;
			}
		}
		if (flag)
		{
			m_section._0024wHd();
		}
	}

	public int _0024edE(int p1, int p2)
	{
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = _0024TTc(p1);
		int supply = majorBattleFieldRunInfo.Supply;
		int num = (int)Math.Max(0L, Math.Min(majorBattleFieldRunInfo.MaxSupply, (long)supply + (long)p2));
		if (majorBattleFieldRunInfo.Supply != num)
		{
			majorBattleFieldRunInfo.Supply = num;
			m_section._0024wHd();
		}
		return num - supply;
	}

	public void _0024EdE(int p1, int p2, MajorBattleFieldInitialOwner p3)
	{
		MajorBattleFieldGridInfo majorBattleFieldGridInfo = _0024TTc(p1).Grids.get_Item(p2);
		if (majorBattleFieldGridInfo.Owner != p3)
		{
			majorBattleFieldGridInfo.Owner = p3;
			m_section._0024wHd();
		}
	}

	public void _0024fdE(int p1, int p2, int p3)
	{
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = _0024TTc(p1);
		MajorBattleFieldGridInfo majorBattleFieldGridInfo = majorBattleFieldRunInfo.Grids.get_Item(p3);
		majorBattleFieldRunInfo.Enemies.set_Item(p2, new MajorBattleFieldEnemyInfo
		{
			EnemyId = p2,
			GridId = p3
		});
		majorBattleFieldGridInfo.Owner = MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Enemy;
		m_section._0024wHd();
	}

	public void _0024xCE(int p1, int p2)
	{
		if (_0024TTc(p1).Enemies.Remove(p2))
		{
			m_section._0024wHd();
		}
	}

	public void _0024FdE(int p1, int p2, int p3)
	{
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = _0024TTc(p1);
		MajorBattleFieldEnemyInfo majorBattleFieldEnemyInfo = majorBattleFieldRunInfo.Enemies.get_Item(p2);
		MajorBattleFieldGridInfo majorBattleFieldGridInfo = majorBattleFieldRunInfo.Grids.get_Item(p3);
		bool flag = false;
		if (majorBattleFieldEnemyInfo.GridId != p3)
		{
			majorBattleFieldEnemyInfo.GridId = p3;
			flag = true;
		}
		if (majorBattleFieldGridInfo.Owner != MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Enemy)
		{
			majorBattleFieldGridInfo.Owner = MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Enemy;
			flag = true;
		}
		if (flag)
		{
			m_section._0024wHd();
		}
	}

	public void _0024gdE(int p1, int p2)
	{
		MajorBattleFieldEnemyInfo majorBattleFieldEnemyInfo = _0024TTc(p1).Enemies.get_Item(p2);
		bool flag = false;
		if (!majorBattleFieldEnemyInfo.IsDefeated)
		{
			majorBattleFieldEnemyInfo.IsDefeated = true;
			flag = true;
		}
		if (majorBattleFieldEnemyInfo.GridId != 0)
		{
			majorBattleFieldEnemyInfo.GridId = 0;
			flag = true;
		}
		if (flag)
		{
			m_section._0024wHd();
		}
	}

	public void _0024GdE(int p1, int p2, MajorBattleFieldRouteConnectivityConfig p3)
	{
		Dictionary<int, MajorBattleFieldRouteConnectivityConfig> routes = _0024TTc(p1).Routes;
		if (!routes.ContainsKey(p2))
		{
			routes.Add(p2, p3);
			m_section._0024wHd();
		}
	}

	public void _0024HdE(int p1, int p2, MajorBattleFieldRouteConnectivityConfig p3)
	{
		Dictionary<int, MajorBattleFieldRouteConnectivityConfig> routes = _0024TTc(p1).Routes;
		if (routes.get_Item(p2) != p3)
		{
			routes.set_Item(p2, p3);
			m_section._0024wHd();
		}
	}

	public void _0024hdE(int p1, int p2)
	{
		Dictionary<int, MajorBattleFieldRouteConnectivityConfig> routes = _0024TTc(p1).Routes;
		if (routes.ContainsKey(p2))
		{
			routes.Remove(p2);
			m_section._0024wHd();
		}
	}

	public void _0024idE(int p1, int p2, int p3)
	{
		_0024TTc(p1).Grids.get_Item(p2).StaticEffectIds.Add(p3);
		m_section._0024wHd();
	}

	public void _0024IdE(int p1, int p2, int p3)
	{
		if (_0024TTc(p1).Grids.get_Item(p2).StaticEffectIds.Remove(p3))
		{
			m_section._0024wHd();
		}
	}

	public void _0024jdE(int p1, int p2, List<MajorBattleFieldGridEffectStateInfo> p3, int p4)
	{
		MajorBattleFieldGridInfo majorBattleFieldGridInfo = _0024TTc(p1).Grids.get_Item(p2);
		bool flag = false;
		if (!majorBattleFieldGridInfo.DynamicEffects.Select((MajorBattleFieldGridEffectStateInfo majorBattleFieldGridEffectStateInfo) => Tuple.Create(majorBattleFieldGridEffectStateInfo.SourceGridId, majorBattleFieldGridEffectStateInfo.GridEffectConfId, majorBattleFieldGridEffectStateInfo.ActivationOrder)).SequenceEqual(p3.Select((MajorBattleFieldGridEffectStateInfo majorBattleFieldGridEffectStateInfo) => Tuple.Create(majorBattleFieldGridEffectStateInfo.SourceGridId, majorBattleFieldGridEffectStateInfo.GridEffectConfId, majorBattleFieldGridEffectStateInfo.ActivationOrder))))
		{
			majorBattleFieldGridInfo.DynamicEffects = p3.Select((MajorBattleFieldGridEffectStateInfo majorBattleFieldGridEffectStateInfo) => majorBattleFieldGridEffectStateInfo._0024VJb()).ToList();
			flag = true;
		}
		if (majorBattleFieldGridInfo.BattleSceneOverrideConfId != p4)
		{
			majorBattleFieldGridInfo.BattleSceneOverrideConfId = p4;
			flag = true;
		}
		if (flag)
		{
			m_section._0024wHd();
		}
	}

	public void _0024JdE(int p1, int p2)
	{
		List<int> completedEventIds = _0024TTc(p1).CompletedEventIds;
		if (!completedEventIds.Contains(p2))
		{
			completedEventIds.Add(p2);
			m_section._0024wHd();
		}
	}

	public void _0024wCE(int p1)
	{
		MajorBattleFieldEntryInfo majorBattleFieldEntryInfo = _0024VCE(p1);
		if (majorBattleFieldEntryInfo.AnecdoteRewardStates.Count != 0 || majorBattleFieldEntryInfo.PerformanceRewardStates.Count != 0)
		{
			majorBattleFieldEntryInfo.AnecdoteRewardStates.Clear();
			majorBattleFieldEntryInfo.PerformanceRewardStates.Clear();
			m_section._0024wHd();
		}
	}

	public void _0024kdE(int p1, int p2)
	{
		Dictionary<int, bool> anecdoteRewardStates = _0024VCE(p1).AnecdoteRewardStates;
		if (!(anecdoteRewardStates.TryGetValue(p2, out var value) & value))
		{
			anecdoteRewardStates.set_Item(p2, true);
			m_section._0024wHd();
		}
	}

	public void _0024KdE(int p1, int p2)
	{
		Dictionary<int, bool> performanceRewardStates = _0024VCE(p1).PerformanceRewardStates;
		if (!(performanceRewardStates.TryGetValue(p2, out var value) & value))
		{
			performanceRewardStates.set_Item(p2, true);
			m_section._0024wHd();
		}
	}

	private MajorBattleFieldRunInfo _0024TTc(int p1)
	{
		return m_section.Entries.get_Item(p1).CurrentRun;
	}

	[Conditional("CODEX_AUTOTEST")]
	private void _0024uTc([CallerMemberName] string p1 = null)
	{
	}
}
