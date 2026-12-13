using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompSimulationGameBase : GamePlayerCompBase, IGamePlayerCompSimulationGameBase, IGamePlayerComp, IGamePlayerSimulationGameBase, IGameEventPipeListener
{
	private static List<GameEventIdDefine> _0024dpb = new List<GameEventIdDefine> { GameEventIdDefine.UnrealSeaBattleLevelCompelte };

	protected ISimulationGameDataContainerBase m_dcBase;

	protected IGamePlayerCompOperationalActivityBase m_compActivityBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	protected IGamePlayerCompUnrealSeaBase m_compUnrealSeaBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	protected IGamePlayerCompEventPipeBase m_compPipeBase;

	protected GamePlayerCompSimulationGameBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "SimulationGame";
	}

	public override void _0024ZVd()
	{
		base._0024ZVd();
		if (m_compActivityBase == null)
		{
			return;
		}
		m_compActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_SimulationGame)
			{
				ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024QIe();
				if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.OperationalActivityParms.Count > 0)
				{
					int p = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
					_0024wMe(p);
				}
			}
		};
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024fQB()._0024UQd();
		m_compActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBasicBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compUnrealSeaBase = _0024fQB()._0024ypD<IGamePlayerCompUnrealSeaBase>("UnrealSea");
		m_compMissionBase = _0024fQB()._0024ypD<IGamePlayerCompMissionBase>("Mission");
		m_compPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_SimulationGame)
			{
				ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024QIe();
				if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.OperationalActivityParms.Count > 0)
				{
					int p = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
					_0024wMe(p);
				}
			}
		};
		m_compPipeBase._0024PsD(this);
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(_0024dpb);
	}

	public virtual List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024dpb;
	}

	public virtual void OnEvent(GameEvent _1)
	{
		if (_1.m_eventId == GameEventIdDefine.UnrealSeaBattleLevelCompelte)
		{
			_0024gic();
		}
	}

	private void _0024Fic(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_SimulationGame)
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = _1._0024QIe();
			if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.OperationalActivityParms.Count > 0)
			{
				int p = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
				_0024wMe(p);
			}
		}
	}

	private void _0024gic()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compActivityBase._0024UYD(OperationalActivityType.OperationalActivityType_SimulationGame, ActivtyOpenLimitFlag.InOperation);
		if (iLBOperationalActivityBase == null)
		{
			return;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024QIe();
		if (configDataOperationalActivityInfo == null || configDataOperationalActivityInfo.OperationalActivityParms.Count == 0)
		{
			return;
		}
		int p = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
		SimulationGameInfo simulationGameInfo = m_dcBase._0024mhE(p);
		if (simulationGameInfo == null || simulationGameInfo.Conf == null)
		{
			return;
		}
		List<int> list = new List<int>();
		List<SimulationGameTuneTitleInfo> list2 = new List<SimulationGameTuneTitleInfo>();
		List<int> list3 = new List<int>();
		_0024hic(simulationGameInfo, null, list, list2, list3);
		if (list.Count > 0)
		{
			m_dcBase._0024ShE(p, list);
		}
		foreach (SimulationGameTuneTitleInfo item in list2)
		{
			m_dcBase._0024shE(simulationGameInfo.EntryId, item);
		}
		foreach (int item2 in list3)
		{
			m_dcBase._0024thE(simulationGameInfo.EntryId, item2);
		}
	}

	protected void _0024Gic()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compActivityBase._0024UYD(OperationalActivityType.OperationalActivityType_SimulationGame, ActivtyOpenLimitFlag.InOperation);
		if (iLBOperationalActivityBase != null)
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024QIe();
			if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.OperationalActivityParms.Count > 0)
			{
				int p = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
				_0024wMe(p);
			}
		}
	}

	protected virtual void _0024wMe(int _1)
	{
		if (m_dcBase._0024mhE(_1) != null)
		{
			return;
		}
		ConfigDataSimulationGameEntryInfo configDataSimulationGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameEntryInfo(_1);
		if (configDataSimulationGameEntryInfo == null)
		{
			return;
		}
		SimulationGameInfo simulationGameInfo = new SimulationGameInfo(_1);
		List<ConfigDataSimulationGameFameInfo> fameLevelsOfGroupId = ConfigDataSimulationGameFameInfo.GetFameLevelsOfGroupId(configDataSimulationGameEntryInfo.FameGroupId);
		if (fameLevelsOfGroupId != null && fameLevelsOfGroupId.Count > 0)
		{
			simulationGameInfo.CurFameInfo = fameLevelsOfGroupId.get_Item(0).ID;
		}
		foreach (int actorId in configDataSimulationGameEntryInfo.ActorIds)
		{
			ConfigDataSimulationGameActorInfo configDataSimulationGameActorInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameActorInfo(actorId);
			if (configDataSimulationGameActorInfo != null && _0024hee(simulationGameInfo, configDataSimulationGameActorInfo.UnlockConds, null))
			{
				simulationGameInfo.UnlockedActorIds.Add(actorId);
				if (configDataSimulationGameActorInfo.Begin)
				{
					simulationGameInfo.RecuritActorIds.Add(actorId);
				}
			}
		}
		foreach (int tuneTitleId in configDataSimulationGameEntryInfo.TuneTitleIds)
		{
			ConfigDataSimulationGameTuneTitleInfo configDataSimulationGameTuneTitleInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameTuneTitleInfo(tuneTitleId);
			if (configDataSimulationGameTuneTitleInfo != null && _0024hee(simulationGameInfo, configDataSimulationGameTuneTitleInfo.UnlockConds, null))
			{
				SimulationGameTuneTitleInfo value = new SimulationGameTuneTitleInfo(tuneTitleId);
				simulationGameInfo.UnlockedTuneTitles.Add(tuneTitleId, value);
			}
		}
		foreach (int hallTechId in configDataSimulationGameEntryInfo.HallTechIds)
		{
			SimulationGameHallTechInfo value2 = new SimulationGameHallTechInfo(ConfigDataSimulationGameHallTechInfo.GetLevel0OfTech(hallTechId));
			simulationGameInfo.HallTechs.Add(hallTechId, value2);
		}
		foreach (int commentId in configDataSimulationGameEntryInfo.CommentIds)
		{
			ConfigDataSimulationGameCommentInfo configDataSimulationGameCommentInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameCommentInfo(commentId);
			if (_0024hee(simulationGameInfo, configDataSimulationGameCommentInfo.UnlockConds, null))
			{
				simulationGameInfo.UnlockComments.Add(commentId, value: false);
			}
		}
		m_dcBase._0024OhE(_1, simulationGameInfo);
	}

	public bool _0024cee(int _1, out int _1)
	{
		_1 = 0;
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_SimulationGame, out _1))
		{
			return false;
		}
		SimulationGameInfo simulationGameInfo = m_dcBase._0024mhE(_1);
		if (simulationGameInfo == null || simulationGameInfo.Conf == null)
		{
			_1 = 15701;
			return false;
		}
		if (simulationGameInfo._0024zlb())
		{
			_1 = 15717;
			return false;
		}
		return true;
	}

	public bool _0024Cee(int _1, int _1, List<int> _1, bool _1, out int _1)
	{
		_1 = 0;
		if (!_0024cee(_1, out _1))
		{
			return false;
		}
		SimulationGameInfo simulationGameInfo = m_dcBase._0024mhE(_1);
		if (!simulationGameInfo.UnlockedTuneTitles.TryGetValue(_1, out var value))
		{
			_1 = 15703;
			return false;
		}
		foreach (int item in _1)
		{
			if (!simulationGameInfo.RecuritActorIds.Contains(item))
			{
				_1 = 15706;
				return false;
			}
		}
		if (!_1)
		{
			foreach (int item2 in _1)
			{
				if (!value.JoinActorIds.Contains(item2))
				{
					_1 = 15718;
					return false;
				}
			}
		}
		List<int> list = new List<int>(value.JoinActorIds);
		foreach (int item3 in _1)
		{
			if (_1)
			{
				list.Add(item3);
			}
			else
			{
				list.Remove(item3);
			}
		}
		if (list.Count > value.Conf.SlotCount())
		{
			_1 = 15720;
			return false;
		}
		return true;
	}

	public virtual bool _0024dee(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024cee(_1, out _1))
		{
			return false;
		}
		SimulationGameInfo simulationGameInfo = m_dcBase._0024mhE(_1);
		if (simulationGameInfo._0024Zlb().Count == 0)
		{
			_1 = 15709;
			return false;
		}
		int recruitCost = simulationGameInfo.Conf.GetRecruitCost(simulationGameInfo.RecuritActorIds.Count + 1);
		if (simulationGameInfo.CurInComes < recruitCost)
		{
			_1 = 15710;
			return false;
		}
		return true;
	}

	public virtual bool _0024Dee(int _1, int _1, out int _1)
	{
		if (!_0024cee(_1, out _1))
		{
			return false;
		}
		SimulationGameInfo simulationGameInfo = m_dcBase._0024mhE(_1);
		if (!simulationGameInfo.HallTechs.TryGetValue(_1, out var value) || value.Conf == null)
		{
			_1 = 15711;
			return false;
		}
		ConfigDataSimulationGameHallTechInfo nextLevel = ConfigDataSimulationGameHallTechInfo.GetNextLevel(_1, value.Level);
		if (nextLevel == null)
		{
			_1 = 15712;
			return false;
		}
		if (simulationGameInfo.CurInComes < nextLevel.ConsumeInCome)
		{
			_1 = 15713;
			return false;
		}
		return true;
	}

	public bool _0024eee(int _1, int _1, out int _1)
	{
		if (!_0024cee(_1, out _1))
		{
			return false;
		}
		SimulationGameInfo simulationGameInfo = m_dcBase._0024mhE(_1);
		if (ConfigDataLoader.Instance.GetConfigDataSimulationGameCommentInfo(_1) == null)
		{
			_1 = 15714;
			return false;
		}
		if (!simulationGameInfo.UnlockComments.ContainsKey(_1))
		{
			_1 = 15715;
			return false;
		}
		if (simulationGameInfo.UnlockComments.get_Item(_1))
		{
			_1 = 15716;
			return false;
		}
		return true;
	}

	public SimulationGameInfo _0024Eee(int _1)
	{
		return m_dcBase._0024mhE(_1);
	}

	public IEnumerable<int> _0024fee(int _1)
	{
		return m_dcBase._0024MhE(_1);
	}

	public IEnumerable<int> _0024Fee(int _1)
	{
		return m_dcBase._0024nhE(_1);
	}

	public IEnumerable<int> _0024gee(int _1)
	{
		return m_dcBase._0024NhE(_1);
	}

	public IEnumerable<int> _0024Gee(int _1, int _1)
	{
		return m_dcBase._0024ohE(_1, _1);
	}

	public int _0024WMe()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compActivityBase._0024UYD(OperationalActivityType.OperationalActivityType_SimulationGame, ActivtyOpenLimitFlag.InOperation);
		if (iLBOperationalActivityBase != null)
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024QIe();
			if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.OperationalActivityParms.Count > 0)
			{
				return configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
			}
		}
		return 0;
	}

	public int _0024xMe(int _1)
	{
		return m_dcBase._0024mhE(_1)?.CurDay ?? 0;
	}

	public int _0024XMe(int _1)
	{
		int num = m_dcBase._0024mhE(_1)?.CurFameInfo ?? 0;
		return ConfigDataLoader.Instance.GetConfigDataSimulationGameFameInfo(num)?.Level ?? 0;
	}

	public int _0024yMe(int _1)
	{
		return m_dcBase._0024mhE(_1)?.RecuritActorIds.Count ?? 0;
	}

	public int _0024YMe(int _1)
	{
		SimulationGameInfo simulationGameInfo = m_dcBase._0024mhE(_1);
		if (simulationGameInfo == null)
		{
			return 0;
		}
		int num = 0;
		foreach (SimulationGameTuneTitleInfo value in simulationGameInfo.UnlockedTuneTitles.Values)
		{
			if (value.PlayCount > 0)
			{
				num++;
			}
		}
		return num;
	}

	public void _0024zMe(int _1, int _1)
	{
		m_dcBase._0024uhE(_1, _1);
		if (_1 > 0)
		{
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SimulationOperate, _1, _1);
			m_compPipeBase._0024QsD(gameEventDefault);
		}
	}

	public void _0024ZMe(int _1, int _1)
	{
		m_dcBase._0024UhE(_1, _1);
	}

	public void _0024ane(int _1)
	{
		m_dcBase._0024vhE(_1);
	}

	protected void _0024hic(SimulationGameInfo _1, List<int> _1, List<int> _1, List<SimulationGameTuneTitleInfo> _1, List<int> _1)
	{
		if (_1 == null || _1.Conf == null)
		{
			return;
		}
		if (_1 == null)
		{
			_1 = new List<int>();
		}
		foreach (int tuneTitleId in _1.Conf.TuneTitleIds)
		{
			if (!_1.UnlockedTuneTitles.ContainsKey(tuneTitleId))
			{
				SimulationGameTuneTitleInfo simulationGameTuneTitleInfo = new SimulationGameTuneTitleInfo(tuneTitleId);
				if (simulationGameTuneTitleInfo != null && simulationGameTuneTitleInfo.Conf != null && _0024hee(_1, simulationGameTuneTitleInfo.Conf.UnlockConds, _1))
				{
					_1.Add(simulationGameTuneTitleInfo);
				}
			}
		}
		foreach (int actorId in _1.Conf.ActorIds)
		{
			if (!_1.UnlockedActorIds.Contains(actorId))
			{
				ConfigDataSimulationGameActorInfo configDataSimulationGameActorInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameActorInfo(actorId);
				if (configDataSimulationGameActorInfo != null && _0024hee(_1, configDataSimulationGameActorInfo.UnlockConds, _1))
				{
					_1.Add(actorId);
				}
			}
		}
		foreach (int commentId in _1.Conf.CommentIds)
		{
			if (!_1.UnlockComments.ContainsKey(commentId))
			{
				ConfigDataSimulationGameCommentInfo configDataSimulationGameCommentInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameCommentInfo(commentId);
				if (configDataSimulationGameCommentInfo != null && _0024hee(_1, configDataSimulationGameCommentInfo.UnlockConds, _1))
				{
					_1.Add(commentId);
				}
			}
		}
	}

	public bool _0024hee(SimulationGameInfo _1, List<SGUnLockCond> _1, List<int> _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == null || _1.Count == 0)
		{
			return true;
		}
		if (_1 == null)
		{
			_1 = new List<int>();
		}
		foreach (SGUnLockCond item in _1)
		{
			if (!_0024Hee(_1, item, _1))
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024Hee(SimulationGameInfo _1, SGUnLockCond _1, List<int> _1)
	{
		switch (_1.Type)
		{
		case SimulationGameUnlockCondType.SimulationGameUnlockCondType_FameLevel:
		{
			ConfigDataSimulationGameFameInfo configDataSimulationGameFameInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameFameInfo(_1.CurFameInfo);
			if (configDataSimulationGameFameInfo != null)
			{
				return configDataSimulationGameFameInfo.Level >= _1.P1;
			}
			return false;
		}
		case SimulationGameUnlockCondType.SimulationGameUnlockCondType_FamePoints:
			return _1.CurFamePoints >= _1.P1;
		case SimulationGameUnlockCondType.SimulationGameUnlockCondType_UnrealSeaLevelFinish:
			return m_compUnrealSeaBase?._0024ozD(_1.P1) ?? false;
		case SimulationGameUnlockCondType.SimulationGameUnlockCondType_TuneTitleShow:
			if (_1.P1 != 0 && !_1.Contains(_1.P1))
			{
				return false;
			}
			if (_1.P2 != 0)
			{
				bool flag = false;
				foreach (int item in _1)
				{
					if (_1.UnlockedTuneTitles.TryGetValue(item, out var value) && value.JoinActorIds.Contains(_1.P2))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return false;
				}
			}
			return true;
		default:
			return false;
		}
	}

	public bool _0024iee(SimulationGameTuneTitleInfo _1, SimulationGameInfo _1)
	{
		if (_1 == null || _1 == null)
		{
			return false;
		}
		RepeatedField<SGShowCond> showConds = _1.Conf.ShowConds;
		if (showConds == null || showConds.Count == 0)
		{
			return true;
		}
		HashSet<int> joinActorIds = _1.JoinActorIds;
		foreach (SGShowCond item in showConds)
		{
			if (!_0024Iee(joinActorIds.ToList(), item))
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024Iee(List<int> _1, SGShowCond _1)
	{
		return _1.Type switch
		{
			SimulationGameShowType.SimulationGameShowType_ActorNeedNum => _1.Count == _1.P1, 
			SimulationGameShowType.SimulationGameShowType_ActorGenderNum => Enumerable.Count(_1, (int num) => _0024Hic(num) == _1.P2) >= _1.P1, 
			SimulationGameShowType.SimulationGameShowType_SpecialActor => _1.Contains(_1.P1), 
			SimulationGameShowType.SimulationGameShowType_ActorTags => Enumerable.Count(_1, (int num) => _0024iic(num).Contains(_1.P1)) >= _1.P2, 
			SimulationGameShowType.SimulationGameShowType_ActorNoTags => !_1.Any((int num) => _0024iic(num).Contains(_1.P1)), 
			_ => false, 
		};
	}

	public int _0024Jee(SimulationGameInfo _1, out List<int> _1)
	{
		_1 = new List<int>();
		ConfigDataSimulationGameFameInfo configDataSimulationGameFameInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameFameInfo(_1.CurFameInfo);
		int num = 0;
		foreach (SimulationGameTuneTitleInfo value in _1.UnlockedTuneTitles.Values)
		{
			if (_0024iee(value, _1))
			{
				_1.Add(value.TuneTitleId);
				num += _0024jee(value, _1, configDataSimulationGameFameInfo);
			}
		}
		return num;
	}

	public int _0024jee(SimulationGameTuneTitleInfo _1, SimulationGameInfo _1, ConfigDataSimulationGameFameInfo _1)
	{
		int famePointsBase = _1.Conf.FamePointsBase;
		int num = 0;
		HashSet<int> joinActorIds = _1.JoinActorIds;
		foreach (SimulationGameHallTechInfo value in _1.HallTechs.Values)
		{
			HallTechInfo hallTechInfo = value.Conf.EffectInfos?.FirstOrDefault((HallTechInfo hallTechInfo2) => hallTechInfo2.EffectId == SimulationGameTechEffectType.SimulationGameTechEffectType_FameActorTagRate);
			if (hallTechInfo == null)
			{
				continue;
			}
			if (hallTechInfo.P1 <= 0)
			{
				if (joinActorIds.Count > 0)
				{
					num += hallTechInfo.P2;
				}
				continue;
			}
			foreach (int item in joinActorIds)
			{
				if (_0024iic(item).Contains(hallTechInfo.P1))
				{
					num += hallTechInfo.P2;
					break;
				}
			}
		}
		return famePointsBase * (100 + num) / 100;
	}

	protected int _0024Hic(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataSimulationGameActorInfo(_1)?.Gender ?? 0;
	}

	protected List<int> _0024iic(int _1)
	{
		List<int> tags = new List<int>();
		ConfigDataLoader.Instance.GetConfigDataSimulationGameActorInfo(_1)?.Tags.ForEach((SimulationGameActorTagType item) =>
		{
			tags.Add((int)item);
		});
		return tags;
	}
}
