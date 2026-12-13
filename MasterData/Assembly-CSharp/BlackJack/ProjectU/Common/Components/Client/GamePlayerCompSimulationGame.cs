using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompSimulationGame : GamePlayerCompSimulationGameBase, IGamePlayerCompSimulationGame, IGamePlayerCompSimulationGameBase, IGamePlayerComp, IGamePlayerSimulationGameBase, IGamePlayerSimulationGame
{
	private ISimulationGameDataContainer _0024qCb;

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
		_0024qCb = _0024kPB()._0024Rmd() as ISimulationGameDataContainer;
		return true;
	}

	public void _0024mwd(int _1, SimulationGameOperateInfo _1)
	{
		SimulationGameInfo simulationGameInfo = m_dcBase._0024DAE(_1);
		if (simulationGameInfo == null)
		{
			return;
		}
		m_dcBase._0024IAE(_1, _1.IncFamePoints, (_1.ToFameInfo > 0) ? _1.ToFameInfo : simulationGameInfo.CurFameInfo);
		m_dcBase._0024jAE(_1, _1.InComeFromFame, _1.GiftInComes.Sum());
		if (_1.NewUnlockActorIds.Count > 0)
		{
			m_dcBase._0024kAE(_1, _1.NewUnlockActorIds.ToList());
		}
		foreach (KeyValuePair<int, SimulationGameTuneTitleInfo> newTuneTitle in _1.NewTuneTitles)
		{
			m_dcBase._0024JAE(_1, newTuneTitle.Value);
		}
		foreach (int newUnlockCommentId in _1.NewUnlockCommentIds)
		{
			m_dcBase._0024KAE(_1, newUnlockCommentId);
		}
		if (_1.PlayedTuneTitleIds != null && _1.PlayedTuneTitleIds.Count > 0)
		{
			m_dcBase._0024lAE(_1, _1.PlayedTuneTitleIds.ToList());
		}
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SimulationOperate, _1, _1._0024Wlb());
		m_compPipeBase._0024AnD(gameEventDefault);
		_0024pwd(_1, _1.GiftInComes, out var _2);
		_1.GiftHeadsRT = _2;
	}

	public void _0024Mwd(int _1, int _1, List<int> _1, bool _1)
	{
		m_dcBase._0024GAE(_1, _1, _1, _1);
	}

	public void _0024nwd(int _1, int _1)
	{
		SimulationGameInfo simulationGameInfo = m_dcBase._0024DAE(_1);
		if (simulationGameInfo != null)
		{
			int recruitCost = simulationGameInfo.Conf.GetRecruitCost(simulationGameInfo.RecuritActorIds.Count + 1);
			m_dcBase._0024hAE(_1, _1, recruitCost);
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SimulationRecuitActor, _1, _1);
			m_compPipeBase._0024AnD(gameEventDefault);
		}
	}

	public void _0024Nwd(int _1, int _1, int _1)
	{
		SimulationGameInfo simulationGameInfo = m_dcBase._0024DAE(_1);
		if (simulationGameInfo != null)
		{
			SimulationGameHallTechInfo simulationGameHallTechInfo = simulationGameInfo.HallTechs.get_Item(_1);
			ConfigDataSimulationGameHallTechInfo nextLevel = ConfigDataSimulationGameHallTechInfo.GetNextLevel(_1, simulationGameHallTechInfo.Level);
			m_dcBase._0024HAE(_1, _1, _1, nextLevel.ConsumeInCome);
		}
	}

	public void _0024owd(int _1, int _1)
	{
		ConfigDataSimulationGameCommentInfo configDataSimulationGameCommentInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameCommentInfo(_1);
		if (configDataSimulationGameCommentInfo != null)
		{
			m_dcBase._0024iAE(_1, _1, _1: true, configDataSimulationGameCommentInfo.RewardInCome);
		}
	}

	public IEnumerable<KeyValuePair<int, bool>> _0024Owd(int _1)
	{
		return m_dcBase._0024DAE(_1)?.UnlockComments;
	}

	public void _0024pwd(int _1, List<int> _1, out Dictionary<int, int> _1)
	{
		_1 = new Dictionary<int, int>();
		SimulationGameInfo simulationGameInfo = _0024GYD(_1);
		if (simulationGameInfo == null || simulationGameInfo.Conf == null || _1 == null)
		{
			return;
		}
		List<int> list = new List<int>(simulationGameInfo.Conf.GiftHeadIds);
		if (list.Count == 0)
		{
			return;
		}
		Random random = m_compBasicBase._0024yDD();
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
