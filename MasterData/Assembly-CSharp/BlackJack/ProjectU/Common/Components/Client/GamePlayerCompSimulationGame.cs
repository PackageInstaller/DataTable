using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompSimulationGame : GamePlayerCompSimulationGameBase, IGamePlayerCompSimulationGame, IGamePlayerCompSimulationGameBase, IGamePlayerComp, IGamePlayerSimulationGameBase, IGamePlayerSimulationGame
{
	private ISimulationGameDataContainer _0024MEb;

	public GamePlayerCompSimulationGame(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024MEb = _0024fQB()._0024UQd() as ISimulationGameDataContainer;
		return true;
	}

	public void _0024wAD(int _1, SimulationGameOperateInfo _1)
	{
		SimulationGameInfo simulationGameInfo = m_dcBase._0024mhE(_1);
		if (simulationGameInfo == null)
		{
			return;
		}
		m_dcBase._0024rhE(_1, _1.IncFamePoints, (_1.ToFameInfo > 0) ? _1.ToFameInfo : simulationGameInfo.CurFameInfo);
		m_dcBase._0024RhE(_1, _1.InComeFromFame, _1.GiftInComes.Sum());
		if (_1.NewUnlockActorIds.Count > 0)
		{
			m_dcBase._0024ShE(_1, _1.NewUnlockActorIds.ToList());
		}
		foreach (KeyValuePair<int, SimulationGameTuneTitleInfo> newTuneTitle in _1.NewTuneTitles)
		{
			m_dcBase._0024shE(_1, newTuneTitle.Value);
		}
		foreach (int newUnlockCommentId in _1.NewUnlockCommentIds)
		{
			m_dcBase._0024thE(_1, newUnlockCommentId);
		}
		if (_1.PlayedTuneTitleIds != null && _1.PlayedTuneTitleIds.Count > 0)
		{
			m_dcBase._0024ThE(_1, _1.PlayedTuneTitleIds.ToList());
		}
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SimulationOperate, _1, _1._0024aLb());
		m_compPipeBase._0024QsD(gameEventDefault);
		_0024zAD(_1, _1.GiftInComes, out var _2);
		_1.GiftHeadsRT = _2;
	}

	public void _0024WAD(int _1, int _1, List<int> _1, bool _1)
	{
		m_dcBase._0024phE(_1, _1, _1, _1);
	}

	public void _0024xAD(int _1, int _1)
	{
		SimulationGameInfo simulationGameInfo = m_dcBase._0024mhE(_1);
		if (simulationGameInfo != null)
		{
			int recruitCost = simulationGameInfo.Conf.GetRecruitCost(simulationGameInfo.RecuritActorIds.Count + 1);
			m_dcBase._0024PhE(_1, _1, recruitCost);
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SimulationRecuitActor, _1, _1);
			m_compPipeBase._0024QsD(gameEventDefault);
		}
	}

	public void _0024XAD(int _1, int _1, int _1)
	{
		SimulationGameInfo simulationGameInfo = m_dcBase._0024mhE(_1);
		if (simulationGameInfo != null)
		{
			SimulationGameHallTechInfo simulationGameHallTechInfo = simulationGameInfo.HallTechs.get_Item(_1);
			ConfigDataSimulationGameHallTechInfo nextLevel = ConfigDataSimulationGameHallTechInfo.GetNextLevel(_1, simulationGameHallTechInfo.Level);
			m_dcBase._0024qhE(_1, _1, _1, nextLevel.ConsumeInCome);
		}
	}

	public void _0024yAD(int _1, int _1)
	{
		ConfigDataSimulationGameCommentInfo configDataSimulationGameCommentInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameCommentInfo(_1);
		if (configDataSimulationGameCommentInfo != null)
		{
			m_dcBase._0024QhE(_1, _1, _1: true, configDataSimulationGameCommentInfo.RewardInCome);
		}
	}

	public IEnumerable<KeyValuePair<int, bool>> _0024YAD(int _1)
	{
		return m_dcBase._0024mhE(_1)?.UnlockComments;
	}

	public void _0024zAD(int _1, List<int> _1, out Dictionary<int, int> _1)
	{
		_1 = new Dictionary<int, int>();
		SimulationGameInfo simulationGameInfo = _0024Eee(_1);
		if (simulationGameInfo == null || simulationGameInfo.Conf == null || _1 == null)
		{
			return;
		}
		List<int> list = new List<int>(simulationGameInfo.Conf.GiftHeadIds);
		if (list.Count == 0)
		{
			return;
		}
		Random random = m_compBasicBase._0024WID();
		foreach (int item in _1)
		{
			int index = random.Next(list.Count);
			int key = list.get_Item(index);
			_1.set_Item(key, item);
			list.RemoveAt(index);
			if (list.Count == 0)
			{
				list.AddRange(simulationGameInfo.Conf.GiftHeadIds);
			}
		}
	}
}
