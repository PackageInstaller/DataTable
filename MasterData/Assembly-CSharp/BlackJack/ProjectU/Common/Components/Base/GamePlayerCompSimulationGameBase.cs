using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompSimulationGameBase : GamePlayerCompBase, IGamePlayerCompSimulationGameBase, IGamePlayerComp, IGamePlayerSimulationGameBase, IGameEventPipeListener
{
	private static List<GameEventIdDefine> _0024APb = new List<GameEventIdDefine> { GameEventIdDefine.UnrealSeaBattleLevelCompelte };

	protected ISimulationGameDataContainerBase m_dcBase;

	protected IGamePlayerCompOperationalActivityBase m_compActivityBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	protected IGamePlayerCompUnrealSeaBase m_compUnrealSeaBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	protected IGamePlayerCompEventPipeBase m_compPipeBase;

	protected GamePlayerCompSimulationGameBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "SimulationGame";
	}

	public override void _0024Bxd()
	{
		base._0024Bxd();
		if (m_compActivityBase == null)
		{
			return;
		}
		m_compActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_SimulationGame)
			{
				ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = p1._0024Fke();
				if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.OperationalActivityParms.Count > 0)
				{
					int p2 = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
					_0024loe(p2);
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
		m_dcBase = _0024NrB()._0024WRd();
		m_compActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBasicBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compUnrealSeaBase = _0024NrB()._0024aQD<IGamePlayerCompUnrealSeaBase>("UnrealSea");
		m_compMissionBase = _0024NrB()._0024aQD<IGamePlayerCompMissionBase>("Mission");
		m_compPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_SimulationGame)
			{
				ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = p1._0024Fke();
				if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.OperationalActivityParms.Count > 0)
				{
					int p2 = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
					_0024loe(p2);
				}
			}
		};
		m_compPipeBase._0024RtD(this);
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(_0024APb);
	}

	public virtual List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024APb;
	}

	public virtual void OnEvent(GameEvent p1)
	{
		if (p1.m_eventId == GameEventIdDefine.UnrealSeaBattleLevelCompelte)
		{
			_0024uIc();
		}
	}

	private void _0024TIc(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_SimulationGame)
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = p1._0024Fke();
			if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.OperationalActivityParms.Count > 0)
			{
				int p2 = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
				_0024loe(p2);
			}
		}
	}

	private void _0024uIc()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compActivityBase._0024WZD(OperationalActivityType.OperationalActivityType_SimulationGame, ActivtyOpenLimitFlag.InOperation);
		if (iLBOperationalActivityBase == null)
		{
			return;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024Fke();
		if (configDataOperationalActivityInfo == null || configDataOperationalActivityInfo.OperationalActivityParms.Count == 0)
		{
			return;
		}
		int p = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
		SimulationGameInfo simulationGameInfo = m_dcBase._0024CIE(p);
		if (simulationGameInfo == null || simulationGameInfo.Conf == null)
		{
			return;
		}
		List<int> list = new List<int>();
		List<SimulationGameTuneTitleInfo> list2 = new List<SimulationGameTuneTitleInfo>();
		List<int> list3 = new List<int>();
		_0024vIc(simulationGameInfo, null, list, list2, list3);
		if (list.Count > 0)
		{
			m_dcBase._0024jIE(p, list);
		}
		foreach (SimulationGameTuneTitleInfo item in list2)
		{
			m_dcBase._0024IIE(simulationGameInfo.EntryId, item);
		}
		foreach (int item2 in list3)
		{
			m_dcBase._0024JIE(simulationGameInfo.EntryId, item2);
		}
	}

	protected void _0024UIc()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compActivityBase._0024WZD(OperationalActivityType.OperationalActivityType_SimulationGame, ActivtyOpenLimitFlag.InOperation);
		if (iLBOperationalActivityBase != null)
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024Fke();
			if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.OperationalActivityParms.Count > 0)
			{
				int p = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
				_0024loe(p);
			}
		}
	}

	protected virtual void _0024loe(int p1)
	{
		if (m_dcBase._0024CIE(p1) != null)
		{
			return;
		}
		ConfigDataSimulationGameEntryInfo configDataSimulationGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameEntryInfo(p1);
		if (configDataSimulationGameEntryInfo == null)
		{
			return;
		}
		SimulationGameInfo simulationGameInfo = new SimulationGameInfo(p1);
		List<ConfigDataSimulationGameFameInfo> fameLevelsOfGroupId = ConfigDataSimulationGameFameInfo.GetFameLevelsOfGroupId(configDataSimulationGameEntryInfo.FameGroupId);
		if (fameLevelsOfGroupId != null && fameLevelsOfGroupId.Count > 0)
		{
			simulationGameInfo.CurFameInfo = fameLevelsOfGroupId.get_Item(0).ID;
		}
		foreach (int actorId in configDataSimulationGameEntryInfo.ActorIds)
		{
			ConfigDataSimulationGameActorInfo configDataSimulationGameActorInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameActorInfo(actorId);
			if (configDataSimulationGameActorInfo != null && _0024Pfe(simulationGameInfo, configDataSimulationGameActorInfo.UnlockConds, null))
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
			if (configDataSimulationGameTuneTitleInfo != null && _0024Pfe(simulationGameInfo, configDataSimulationGameTuneTitleInfo.UnlockConds, null))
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
			if (_0024Pfe(simulationGameInfo, configDataSimulationGameCommentInfo.UnlockConds, null))
			{
				simulationGameInfo.UnlockComments.Add(commentId, value: false);
			}
		}
		m_dcBase._0024fIE(p1, simulationGameInfo);
	}

	public bool _0024Kfe(int p1, out int p2)
	{
		p2 = 0;
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_SimulationGame, out p2))
		{
			return false;
		}
		SimulationGameInfo simulationGameInfo = m_dcBase._0024CIE(p1);
		if (simulationGameInfo == null || simulationGameInfo.Conf == null)
		{
			p2 = 15701;
			return false;
		}
		if (simulationGameInfo._0024fmb())
		{
			p2 = 15717;
			return false;
		}
		return true;
	}

	public bool _0024lfe(int p1, int p2, List<int> p3, bool p4, out int p5)
	{
		p5 = 0;
		if (!_0024Kfe(p1, out p5))
		{
			return false;
		}
		SimulationGameInfo simulationGameInfo = m_dcBase._0024CIE(p1);
		if (!simulationGameInfo.UnlockedTuneTitles.TryGetValue(p2, out var value))
		{
			p5 = 15703;
			return false;
		}
		foreach (int item in p3)
		{
			if (!simulationGameInfo.RecuritActorIds.Contains(item))
			{
				p5 = 15706;
				return false;
			}
		}
		if (!p4)
		{
			foreach (int item2 in p3)
			{
				if (!value.JoinActorIds.Contains(item2))
				{
					p5 = 15718;
					return false;
				}
			}
		}
		List<int> list = new List<int>(value.JoinActorIds);
		foreach (int item3 in p3)
		{
			if (p4)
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
			p5 = 15720;
			return false;
		}
		return true;
	}

	public virtual bool _0024Lfe(int p1, out int p2)
	{
		p2 = 0;
		if (!_0024Kfe(p1, out p2))
		{
			return false;
		}
		SimulationGameInfo simulationGameInfo = m_dcBase._0024CIE(p1);
		if (simulationGameInfo._0024Fmb().Count == 0)
		{
			p2 = 15709;
			return false;
		}
		int recruitCost = simulationGameInfo.Conf.GetRecruitCost(simulationGameInfo.RecuritActorIds.Count + 1);
		if (simulationGameInfo.CurInComes < recruitCost)
		{
			p2 = 15710;
			return false;
		}
		return true;
	}

	public virtual bool _0024mfe(int p1, int p2, out int p3)
	{
		if (!_0024Kfe(p1, out p3))
		{
			return false;
		}
		SimulationGameInfo simulationGameInfo = m_dcBase._0024CIE(p1);
		if (!simulationGameInfo.HallTechs.TryGetValue(p2, out var value) || value.Conf == null)
		{
			p3 = 15711;
			return false;
		}
		ConfigDataSimulationGameHallTechInfo nextLevel = ConfigDataSimulationGameHallTechInfo.GetNextLevel(p2, value.Level);
		if (nextLevel == null)
		{
			p3 = 15712;
			return false;
		}
		if (simulationGameInfo.CurInComes < nextLevel.ConsumeInCome)
		{
			p3 = 15713;
			return false;
		}
		return true;
	}

	public bool _0024Mfe(int p1, int p2, out int p3)
	{
		if (!_0024Kfe(p1, out p3))
		{
			return false;
		}
		SimulationGameInfo simulationGameInfo = m_dcBase._0024CIE(p1);
		if (ConfigDataLoader.Instance.GetConfigDataSimulationGameCommentInfo(p2) == null)
		{
			p3 = 15714;
			return false;
		}
		if (!simulationGameInfo.UnlockComments.ContainsKey(p2))
		{
			p3 = 15715;
			return false;
		}
		if (simulationGameInfo.UnlockComments.get_Item(p2))
		{
			p3 = 15716;
			return false;
		}
		return true;
	}

	public SimulationGameInfo _0024nfe(int p1)
	{
		return m_dcBase._0024CIE(p1);
	}

	public IEnumerable<int> _0024Nfe(int p1)
	{
		return m_dcBase._0024dIE(p1);
	}

	public IEnumerable<int> _0024ofe(int p1)
	{
		return m_dcBase._0024DIE(p1);
	}

	public IEnumerable<int> _0024Ofe(int p1)
	{
		return m_dcBase._0024eIE(p1);
	}

	public IEnumerable<int> _0024pfe(int p1, int p2)
	{
		return m_dcBase._0024EIE(p1, p2);
	}

	public int _0024Loe()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compActivityBase._0024WZD(OperationalActivityType.OperationalActivityType_SimulationGame, ActivtyOpenLimitFlag.InOperation);
		if (iLBOperationalActivityBase != null)
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024Fke();
			if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.OperationalActivityParms.Count > 0)
			{
				return configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
			}
		}
		return 0;
	}

	public int _0024moe(int p1)
	{
		return m_dcBase._0024CIE(p1)?.CurDay ?? 0;
	}

	public int _0024Moe(int p1)
	{
		int p2 = m_dcBase._0024CIE(p1)?.CurFameInfo ?? 0;
		return ConfigDataLoader.Instance.GetConfigDataSimulationGameFameInfo(p2)?.Level ?? 0;
	}

	public int _0024noe(int p1)
	{
		return m_dcBase._0024CIE(p1)?.RecuritActorIds.Count ?? 0;
	}

	public int _0024Noe(int p1)
	{
		SimulationGameInfo simulationGameInfo = m_dcBase._0024CIE(p1);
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

	public void _0024ooe(int p1, int p2)
	{
		m_dcBase._0024KIE(p1, p2);
		if (p2 > 0)
		{
			GameEventDefault p3 = new GameEventDefault(GameEventIdDefine.SimulationOperate, p1, p2);
			m_compPipeBase._0024StD(p3);
		}
	}

	public void _0024Ooe(int p1, int p2)
	{
		m_dcBase._0024lIE(p1, p2);
	}

	public void _0024poe(int p1)
	{
		m_dcBase._0024LIE(p1);
	}

	protected void _0024vIc(SimulationGameInfo p1, List<int> p2, List<int> p3, List<SimulationGameTuneTitleInfo> p4, List<int> p5)
	{
		if (p1 == null || p1.Conf == null)
		{
			return;
		}
		if (p2 == null)
		{
			p2 = new List<int>();
		}
		foreach (int tuneTitleId in p1.Conf.TuneTitleIds)
		{
			if (!p1.UnlockedTuneTitles.ContainsKey(tuneTitleId))
			{
				SimulationGameTuneTitleInfo simulationGameTuneTitleInfo = new SimulationGameTuneTitleInfo(tuneTitleId);
				if (simulationGameTuneTitleInfo != null && simulationGameTuneTitleInfo.Conf != null && _0024Pfe(p1, simulationGameTuneTitleInfo.Conf.UnlockConds, p2))
				{
					p4.Add(simulationGameTuneTitleInfo);
				}
			}
		}
		foreach (int actorId in p1.Conf.ActorIds)
		{
			if (!p1.UnlockedActorIds.Contains(actorId))
			{
				ConfigDataSimulationGameActorInfo configDataSimulationGameActorInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameActorInfo(actorId);
				if (configDataSimulationGameActorInfo != null && _0024Pfe(p1, configDataSimulationGameActorInfo.UnlockConds, p2))
				{
					p3.Add(actorId);
				}
			}
		}
		foreach (int commentId in p1.Conf.CommentIds)
		{
			if (!p1.UnlockComments.ContainsKey(commentId))
			{
				ConfigDataSimulationGameCommentInfo configDataSimulationGameCommentInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameCommentInfo(commentId);
				if (configDataSimulationGameCommentInfo != null && _0024Pfe(p1, configDataSimulationGameCommentInfo.UnlockConds, p2))
				{
					p5.Add(commentId);
				}
			}
		}
	}

	public bool _0024Pfe(SimulationGameInfo p1, List<SGUnLockCond> p2, List<int> p3)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p2 == null || p2.Count == 0)
		{
			return true;
		}
		if (p3 == null)
		{
			p3 = new List<int>();
		}
		foreach (SGUnLockCond item in p2)
		{
			if (!_0024qfe(p1, item, p3))
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024qfe(SimulationGameInfo p1, SGUnLockCond p2, List<int> p3)
	{
		switch (p2.Type)
		{
		case SimulationGameUnlockCondType.SimulationGameUnlockCondType_FameLevel:
		{
			ConfigDataSimulationGameFameInfo configDataSimulationGameFameInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameFameInfo(p1.CurFameInfo);
			if (configDataSimulationGameFameInfo != null)
			{
				return configDataSimulationGameFameInfo.Level >= p2.P1;
			}
			return false;
		}
		case SimulationGameUnlockCondType.SimulationGameUnlockCondType_FamePoints:
			return p1.CurFamePoints >= p2.P1;
		case SimulationGameUnlockCondType.SimulationGameUnlockCondType_UnrealSeaLevelFinish:
			return m_compUnrealSeaBase?._0024qae(p2.P1) ?? false;
		case SimulationGameUnlockCondType.SimulationGameUnlockCondType_TuneTitleShow:
			if (p2.P1 != 0 && !p3.Contains(p2.P1))
			{
				return false;
			}
			if (p2.P2 != 0)
			{
				bool flag = false;
				foreach (int item in p3)
				{
					if (p1.UnlockedTuneTitles.TryGetValue(item, out var value) && value.JoinActorIds.Contains(p2.P2))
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

	public bool _0024Qfe(SimulationGameTuneTitleInfo p1, SimulationGameInfo p2)
	{
		if (p2 == null || p1 == null)
		{
			return false;
		}
		RepeatedField<SGShowCond> showConds = p1.Conf.ShowConds;
		if (showConds == null || showConds.Count == 0)
		{
			return true;
		}
		HashSet<int> joinActorIds = p1.JoinActorIds;
		foreach (SGShowCond item in showConds)
		{
			if (!_0024rfe(joinActorIds.ToList(), item))
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024rfe(List<int> p1, SGShowCond p2)
	{
		return p2.Type switch
		{
			SimulationGameShowType.SimulationGameShowType_ActorNeedNum => p1.Count == p2.P1, 
			SimulationGameShowType.SimulationGameShowType_ActorGenderNum => Enumerable.Count(p1, (int p3) => _0024VIc(p3) == p2.P2) >= p2.P1, 
			SimulationGameShowType.SimulationGameShowType_SpecialActor => p1.Contains(p2.P1), 
			SimulationGameShowType.SimulationGameShowType_ActorTags => Enumerable.Count(p1, (int p3) => _0024wIc(p3).Contains(p2.P1)) >= p2.P2, 
			SimulationGameShowType.SimulationGameShowType_ActorNoTags => !p1.Any((int p3) => _0024wIc(p3).Contains(p2.P1)), 
			_ => false, 
		};
	}

	public int _0024sfe(SimulationGameInfo p1, out List<int> p2)
	{
		p2 = new List<int>();
		ConfigDataSimulationGameFameInfo configDataSimulationGameFameInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameFameInfo(p1.CurFameInfo);
		int num = 0;
		foreach (SimulationGameTuneTitleInfo value in p1.UnlockedTuneTitles.Values)
		{
			if (_0024Qfe(value, p1))
			{
				p2.Add(value.TuneTitleId);
				num += _0024Rfe(value, p1, configDataSimulationGameFameInfo);
			}
		}
		return num;
	}

	public int _0024Rfe(SimulationGameTuneTitleInfo p1, SimulationGameInfo p2, ConfigDataSimulationGameFameInfo p3)
	{
		int famePointsBase = p1.Conf.FamePointsBase;
		int num = 0;
		HashSet<int> joinActorIds = p1.JoinActorIds;
		foreach (SimulationGameHallTechInfo value in p2.HallTechs.Values)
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
				if (_0024wIc(item).Contains(hallTechInfo.P1))
				{
					num += hallTechInfo.P2;
					break;
				}
			}
		}
		return famePointsBase * (100 + num) / 100;
	}

	protected int _0024VIc(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataSimulationGameActorInfo(p1)?.Gender ?? 0;
	}

	protected List<int> _0024wIc(int p1)
	{
		List<int> tags = new List<int>();
		ConfigDataLoader.Instance.GetConfigDataSimulationGameActorInfo(p1)?.Tags.ForEach((SimulationGameActorTagType item) =>
		{
			tags.Add((int)item);
		});
		return tags;
	}
}
