using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SimulationGameDataContainerBase : ISimulationGameDataContainerBase
{
	protected SimulationGameDataSectionBase m_dsBase;

	public virtual void _0024faD(SimulationGameDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public SimulationGameInfo _0024DAE(int _1)
	{
		m_dsBase.m_gameInfos.TryGetValue(_1, out var value);
		return value;
	}

	public IEnumerable<int> _0024eAE(int _1)
	{
		IEnumerable<int> enumerable = _0024DAE(_1)?.UnlockedActorIds;
		return enumerable ?? Enumerable.Empty<int>();
	}

	public IEnumerable<int> _0024EAE(int _1)
	{
		IEnumerable<int> enumerable = _0024DAE(_1)?.RecuritActorIds;
		return enumerable ?? Enumerable.Empty<int>();
	}

	public IEnumerable<int> _0024fAE(int _1)
	{
		IEnumerable<int> enumerable = _0024DAE(_1)?.UnlockedTuneTitles.Keys;
		return enumerable ?? Enumerable.Empty<int>();
	}

	public IEnumerable<int> _0024FAE(int _1, int _1)
	{
		SimulationGameInfo simulationGameInfo = _0024DAE(_1);
		if (simulationGameInfo == null || !simulationGameInfo.UnlockedTuneTitles.TryGetValue(_1, out var value))
		{
			return Enumerable.Empty<int>();
		}
		return value.JoinActorIds;
	}

	public void _0024gAE(int _1, SimulationGameInfo _1)
	{
		if (_1 != null)
		{
			m_dsBase.m_gameInfos.set_Item(_1, _1);
			m_dsBase._0024scd();
		}
	}

	public void _0024GAE(int _1, int _1, List<int> _1, bool _1)
	{
		SimulationGameInfo simulationGameInfo = _0024DAE(_1);
		if (simulationGameInfo == null || _1 == null || _1.Count == 0 || !simulationGameInfo.UnlockedTuneTitles.TryGetValue(_1, out var value))
		{
			return;
		}
		foreach (int item in _1)
		{
			if (_1)
			{
				foreach (SimulationGameTuneTitleInfo value2 in simulationGameInfo.UnlockedTuneTitles.Values)
				{
					value2.JoinActorIds.Remove(item);
				}
				value.JoinActorIds.Add(item);
			}
			else
			{
				value.JoinActorIds.Remove(item);
			}
		}
		m_dsBase._0024scd();
	}

	public void _0024hAE(int _1, int _1, int _1)
	{
		SimulationGameInfo simulationGameInfo = _0024DAE(_1);
		if (simulationGameInfo != null)
		{
			simulationGameInfo.RecuritActorIds.Add(_1);
			simulationGameInfo.CurInComes -= _1;
			m_dsBase._0024scd();
		}
	}

	public void _0024HAE(int _1, int _1, int _1, int _1)
	{
		SimulationGameInfo simulationGameInfo = _0024DAE(_1);
		if (simulationGameInfo != null && simulationGameInfo.HallTechs.TryGetValue(_1, out var value))
		{
			value.CurTech = _1;
			value.Conf = ConfigDataLoader.Instance.GetConfigDataSimulationGameHallTechInfo(value.CurTech);
			simulationGameInfo.CurInComes -= _1;
			m_dsBase._0024scd();
		}
	}

	public void _0024iAE(int _1, int _1, bool _1, int _1)
	{
		SimulationGameInfo simulationGameInfo = _0024DAE(_1);
		if (simulationGameInfo != null && simulationGameInfo.UnlockComments.ContainsKey(_1))
		{
			simulationGameInfo.UnlockComments.set_Item(_1, _1);
			simulationGameInfo.CurInComes += _1;
			m_dsBase._0024scd();
		}
	}

	public void _0024IAE(int _1, int _1, int _1)
	{
		SimulationGameInfo simulationGameInfo = _0024DAE(_1);
		if (simulationGameInfo != null)
		{
			simulationGameInfo.CurDay++;
			simulationGameInfo.CurFameInfo = _1;
			simulationGameInfo.CurFamePoints += _1;
			m_dsBase._0024scd();
		}
	}

	public void _0024jAE(int _1, int _1, int _1)
	{
		SimulationGameInfo simulationGameInfo = _0024DAE(_1);
		if (simulationGameInfo != null)
		{
			simulationGameInfo.CurInComes += _1;
			simulationGameInfo.CurInComes += _1;
			m_dsBase._0024scd();
		}
	}

	public void _0024JAE(int _1, SimulationGameTuneTitleInfo _1)
	{
		SimulationGameInfo simulationGameInfo = _0024DAE(_1);
		if (simulationGameInfo != null && !simulationGameInfo.UnlockedTuneTitles.ContainsKey(_1.TuneTitleId))
		{
			simulationGameInfo.UnlockedTuneTitles.set_Item(_1.TuneTitleId, _1);
			m_dsBase._0024scd();
		}
	}

	public void _0024kAE(int _1, List<int> _1)
	{
		SimulationGameInfo simulationGameInfo = _0024DAE(_1);
		if (simulationGameInfo == null)
		{
			return;
		}
		bool flag = false;
		foreach (int item in _1)
		{
			if (!simulationGameInfo.UnlockedActorIds.Contains(item))
			{
				simulationGameInfo.UnlockedActorIds.Add(item);
				flag = true;
			}
		}
		if (flag)
		{
			m_dsBase._0024scd();
		}
	}

	public void _0024KAE(int _1, int _1)
	{
		SimulationGameInfo simulationGameInfo = _0024DAE(_1);
		if (simulationGameInfo != null && !simulationGameInfo.UnlockComments.ContainsKey(_1))
		{
			simulationGameInfo.UnlockComments.set_Item(_1, false);
			m_dsBase._0024scd();
		}
	}

	public void _0024lAE(int _1, List<int> _1)
	{
		SimulationGameInfo simulationGameInfo = _0024DAE(_1);
		if (simulationGameInfo == null || _1 == null)
		{
			return;
		}
		foreach (int item in _1)
		{
			if (simulationGameInfo.UnlockedTuneTitles.TryGetValue(item, out var value))
			{
				value.PlayCount++;
			}
		}
		m_dsBase._0024scd();
	}

	public void _0024LAE(int _1, int _1)
	{
		SimulationGameInfo simulationGameInfo = _0024DAE(_1);
		if (simulationGameInfo != null)
		{
			simulationGameInfo.CurInComes += _1;
			m_dsBase._0024scd();
		}
	}

	public void _0024mAE(int _1, int _1)
	{
		SimulationGameInfo simulationGameInfo = _0024DAE(_1);
		if (simulationGameInfo != null)
		{
			simulationGameInfo.CurFamePoints += _1;
			m_dsBase._0024scd();
		}
	}

	public void _0024MAE(int _1)
	{
		SimulationGameInfo simulationGameInfo = _0024DAE(_1);
		if (simulationGameInfo == null || simulationGameInfo.Conf == null)
		{
			return;
		}
		foreach (int tuneTitleId in simulationGameInfo.Conf.TuneTitleIds)
		{
			ConfigDataSimulationGameTuneTitleInfo configDataSimulationGameTuneTitleInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameTuneTitleInfo(tuneTitleId);
			if (!simulationGameInfo.UnlockedTuneTitles.ContainsKey(configDataSimulationGameTuneTitleInfo.ID))
			{
				simulationGameInfo.UnlockedTuneTitles.set_Item(configDataSimulationGameTuneTitleInfo.ID, new SimulationGameTuneTitleInfo(configDataSimulationGameTuneTitleInfo.ID));
			}
		}
		foreach (int actorId in simulationGameInfo.Conf.ActorIds)
		{
			ConfigDataSimulationGameActorInfo configDataSimulationGameActorInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameActorInfo(actorId);
			simulationGameInfo.UnlockedActorIds.Add(configDataSimulationGameActorInfo.ID);
		}
		foreach (int commentId in simulationGameInfo.Conf.CommentIds)
		{
			ConfigDataSimulationGameCommentInfo configDataSimulationGameCommentInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameCommentInfo(commentId);
			if (!simulationGameInfo.UnlockComments.ContainsKey(configDataSimulationGameCommentInfo.ID))
			{
				simulationGameInfo.UnlockComments.set_Item(configDataSimulationGameCommentInfo.ID, false);
			}
		}
		m_dsBase._0024scd();
	}

	public void _0024nAE()
	{
		m_dsBase.m_gameInfos.Clear();
		m_dsBase._0024scd();
	}
}
