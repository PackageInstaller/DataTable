using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SimulationGameDataContainerBase : ISimulationGameDataContainerBase
{
	protected SimulationGameDataSectionBase m_dsBase;

	public virtual void _0024EgD(SimulationGameDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public SimulationGameInfo _0024CIE(int p1)
	{
		m_dsBase.m_gameInfos.TryGetValue(p1, out var value);
		return value;
	}

	public IEnumerable<int> _0024dIE(int p1)
	{
		IEnumerable<int> enumerable = _0024CIE(p1)?.UnlockedActorIds;
		return enumerable ?? Enumerable.Empty<int>();
	}

	public IEnumerable<int> _0024DIE(int p1)
	{
		IEnumerable<int> enumerable = _0024CIE(p1)?.RecuritActorIds;
		return enumerable ?? Enumerable.Empty<int>();
	}

	public IEnumerable<int> _0024eIE(int p1)
	{
		IEnumerable<int> enumerable = _0024CIE(p1)?.UnlockedTuneTitles.Keys;
		return enumerable ?? Enumerable.Empty<int>();
	}

	public IEnumerable<int> _0024EIE(int p1, int p2)
	{
		SimulationGameInfo simulationGameInfo = _0024CIE(p1);
		if (simulationGameInfo == null || !simulationGameInfo.UnlockedTuneTitles.TryGetValue(p2, out var value))
		{
			return Enumerable.Empty<int>();
		}
		return value.JoinActorIds;
	}

	public void _0024fIE(int p1, SimulationGameInfo p2)
	{
		if (p2 != null)
		{
			m_dsBase.m_gameInfos.set_Item(p1, p2);
			m_dsBase._0024wHd();
		}
	}

	public void _0024FIE(int p1, int p2, List<int> p3, bool p4)
	{
		SimulationGameInfo simulationGameInfo = _0024CIE(p1);
		if (simulationGameInfo == null || p3 == null || p3.Count == 0 || !simulationGameInfo.UnlockedTuneTitles.TryGetValue(p2, out var value))
		{
			return;
		}
		foreach (int item in p3)
		{
			if (p4)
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
		m_dsBase._0024wHd();
	}

	public void _0024gIE(int p1, int p2, int p3)
	{
		SimulationGameInfo simulationGameInfo = _0024CIE(p1);
		if (simulationGameInfo != null)
		{
			simulationGameInfo.RecuritActorIds.Add(p2);
			simulationGameInfo.CurInComes -= p3;
			m_dsBase._0024wHd();
		}
	}

	public void _0024GIE(int p1, int p2, int p3, int p4)
	{
		SimulationGameInfo simulationGameInfo = _0024CIE(p1);
		if (simulationGameInfo != null && simulationGameInfo.HallTechs.TryGetValue(p2, out var value))
		{
			value.CurTech = p3;
			value.Conf = ConfigDataLoader.Instance.GetConfigDataSimulationGameHallTechInfo(value.CurTech);
			simulationGameInfo.CurInComes -= p4;
			m_dsBase._0024wHd();
		}
	}

	public void _0024hIE(int p1, int p2, bool p3, int p4)
	{
		SimulationGameInfo simulationGameInfo = _0024CIE(p1);
		if (simulationGameInfo != null && simulationGameInfo.UnlockComments.ContainsKey(p2))
		{
			simulationGameInfo.UnlockComments.set_Item(p2, p3);
			simulationGameInfo.CurInComes += p4;
			m_dsBase._0024wHd();
		}
	}

	public void _0024HIE(int p1, int p2, int p3)
	{
		SimulationGameInfo simulationGameInfo = _0024CIE(p1);
		if (simulationGameInfo != null)
		{
			simulationGameInfo.CurDay++;
			simulationGameInfo.CurFameInfo = p3;
			simulationGameInfo.CurFamePoints += p2;
			m_dsBase._0024wHd();
		}
	}

	public void _0024iIE(int p1, int p2, int p3)
	{
		SimulationGameInfo simulationGameInfo = _0024CIE(p1);
		if (simulationGameInfo != null)
		{
			simulationGameInfo.CurInComes += p2;
			simulationGameInfo.CurInComes += p3;
			m_dsBase._0024wHd();
		}
	}

	public void _0024IIE(int p1, SimulationGameTuneTitleInfo p2)
	{
		SimulationGameInfo simulationGameInfo = _0024CIE(p1);
		if (simulationGameInfo != null && !simulationGameInfo.UnlockedTuneTitles.ContainsKey(p2.TuneTitleId))
		{
			simulationGameInfo.UnlockedTuneTitles.set_Item(p2.TuneTitleId, p2);
			m_dsBase._0024wHd();
		}
	}

	public void _0024jIE(int p1, List<int> p2)
	{
		SimulationGameInfo simulationGameInfo = _0024CIE(p1);
		if (simulationGameInfo == null)
		{
			return;
		}
		bool flag = false;
		foreach (int item in p2)
		{
			if (!simulationGameInfo.UnlockedActorIds.Contains(item))
			{
				simulationGameInfo.UnlockedActorIds.Add(item);
				flag = true;
			}
		}
		if (flag)
		{
			m_dsBase._0024wHd();
		}
	}

	public void _0024JIE(int p1, int p2)
	{
		SimulationGameInfo simulationGameInfo = _0024CIE(p1);
		if (simulationGameInfo != null && !simulationGameInfo.UnlockComments.ContainsKey(p2))
		{
			simulationGameInfo.UnlockComments.set_Item(p2, false);
			m_dsBase._0024wHd();
		}
	}

	public void _0024kIE(int p1, List<int> p2)
	{
		SimulationGameInfo simulationGameInfo = _0024CIE(p1);
		if (simulationGameInfo == null || p2 == null)
		{
			return;
		}
		foreach (int item in p2)
		{
			if (simulationGameInfo.UnlockedTuneTitles.TryGetValue(item, out var value))
			{
				value.PlayCount++;
			}
		}
		m_dsBase._0024wHd();
	}

	public void _0024KIE(int p1, int p2)
	{
		SimulationGameInfo simulationGameInfo = _0024CIE(p1);
		if (simulationGameInfo != null)
		{
			simulationGameInfo.CurInComes += p2;
			m_dsBase._0024wHd();
		}
	}

	public void _0024lIE(int p1, int p2)
	{
		SimulationGameInfo simulationGameInfo = _0024CIE(p1);
		if (simulationGameInfo != null)
		{
			simulationGameInfo.CurFamePoints += p2;
			m_dsBase._0024wHd();
		}
	}

	public void _0024LIE(int p1)
	{
		SimulationGameInfo simulationGameInfo = _0024CIE(p1);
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
		m_dsBase._0024wHd();
	}

	public void _0024mIE()
	{
		m_dsBase.m_gameInfos.Clear();
		m_dsBase._0024wHd();
	}
}
