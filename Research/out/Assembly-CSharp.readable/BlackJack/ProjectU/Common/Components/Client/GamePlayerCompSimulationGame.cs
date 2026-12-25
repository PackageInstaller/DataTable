using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompSimulationGame : GamePlayerCompSimulationGameBase, IGamePlayerCompSimulationGame, IGamePlayerCompSimulationGameBase, IGamePlayerComp, IGamePlayerSimulationGameBase, IGamePlayerSimulationGame
{
	private ISimulationGameDataContainer _0024kfb;

	public GamePlayerCompSimulationGame(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024kfb = _0024NrB()._0024WRd() as ISimulationGameDataContainer;
		return true;
	}

	public void _0024yBD(int p1, SimulationGameOperateInfo p2)
	{
		SimulationGameInfo simulationGameInfo = m_dcBase._0024CIE(p1);
		if (simulationGameInfo == null)
		{
			return;
		}
		m_dcBase._0024HIE(p1, p2.IncFamePoints, (p2.ToFameInfo > 0) ? p2.ToFameInfo : simulationGameInfo.CurFameInfo);
		m_dcBase._0024iIE(p1, p2.InComeFromFame, p2.GiftInComes.Sum());
		if (p2.NewUnlockActorIds.Count > 0)
		{
			m_dcBase._0024jIE(p1, p2.NewUnlockActorIds.ToList());
		}
		foreach (KeyValuePair<int, SimulationGameTuneTitleInfo> newTuneTitle in p2.NewTuneTitles)
		{
			m_dcBase._0024IIE(p1, newTuneTitle.Value);
		}
		foreach (int newUnlockCommentId in p2.NewUnlockCommentIds)
		{
			m_dcBase._0024JIE(p1, newUnlockCommentId);
		}
		if (p2.PlayedTuneTitleIds != null && p2.PlayedTuneTitleIds.Count > 0)
		{
			m_dcBase._0024kIE(p1, p2.PlayedTuneTitleIds.ToList());
		}
		GameEventDefault p3 = new GameEventDefault(GameEventIdDefine.SimulationOperate, p1, p2._0024gmb());
		m_compPipeBase._0024StD(p3);
		_0024bcD(p1, p2.GiftInComes, out var p4);
		p2.GiftHeadsRT = p4;
	}

	public void _0024YBD(int p1, int p2, List<int> p3, bool p4)
	{
		m_dcBase._0024FIE(p1, p2, p3, p4);
	}

	public void _0024zBD(int p1, int p2)
	{
		SimulationGameInfo simulationGameInfo = m_dcBase._0024CIE(p1);
		if (simulationGameInfo != null)
		{
			int recruitCost = simulationGameInfo.Conf.GetRecruitCost(simulationGameInfo.RecuritActorIds.Count + 1);
			m_dcBase._0024gIE(p1, p2, recruitCost);
			GameEventDefault p3 = new GameEventDefault(GameEventIdDefine.SimulationRecuitActor, p1, p2);
			m_compPipeBase._0024StD(p3);
		}
	}

	public void _0024ZBD(int p1, int p2, int p3)
	{
		SimulationGameInfo simulationGameInfo = m_dcBase._0024CIE(p1);
		if (simulationGameInfo != null)
		{
			SimulationGameHallTechInfo simulationGameHallTechInfo = simulationGameInfo.HallTechs.get_Item(p2);
			ConfigDataSimulationGameHallTechInfo nextLevel = ConfigDataSimulationGameHallTechInfo.GetNextLevel(p2, simulationGameHallTechInfo.Level);
			m_dcBase._0024GIE(p1, p2, p3, nextLevel.ConsumeInCome);
		}
	}

	public void _0024acD(int p1, int p2)
	{
		ConfigDataSimulationGameCommentInfo configDataSimulationGameCommentInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameCommentInfo(p2);
		if (configDataSimulationGameCommentInfo != null)
		{
			m_dcBase._0024hIE(p1, p2, p3: true, configDataSimulationGameCommentInfo.RewardInCome);
		}
	}

	public IEnumerable<KeyValuePair<int, bool>> _0024AcD(int p1)
	{
		return m_dcBase._0024CIE(p1)?.UnlockComments;
	}

	public void _0024bcD(int p1, List<int> p2, out Dictionary<int, int> p3)
	{
		p3 = new Dictionary<int, int>();
		SimulationGameInfo simulationGameInfo = _0024nfe(p1);
		if (simulationGameInfo == null || simulationGameInfo.Conf == null || p2 == null)
		{
			return;
		}
		List<int> list = new List<int>(simulationGameInfo.Conf.GiftHeadIds);
		if (list.Count == 0)
		{
			return;
		}
		Random random = m_compBasicBase._0024YJD();
		foreach (int item in p2)
		{
			int index = random.Next(list.Count);
			int key = list.get_Item(index);
			p3.set_Item(key, item);
			list.RemoveAt(index);
			if (list.Count == 0)
			{
				list.AddRange(simulationGameInfo.Conf.GiftHeadIds);
			}
		}
	}
}
