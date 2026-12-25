using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompFengShen : GamePlayerCompFengShenBase, IGamePlayerCompFengShen, IGamePlayerCompFengShenBase, IGamePlayerComp, IGamePlayerFengShenBase, IGamePlayerFengShen, ICustomizedProviderClientForBattle, ICustomizedProviderForBattle
{
	private IFengShenDataContainer _0024TDb;

	private IGamePlayerCompBattle _0024uDb;

	public GamePlayerCompFengShen(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024TDb = _0024NrB()._0024PRd() as IFengShenDataContainer;
		_0024uDb = _0024NrB()._0024aQD<IGamePlayerCompBattle>("Battle");
		return true;
	}

	public FengShenRoundInfo _0024lxd()
	{
		return _0024TDb._0024Wze();
	}

	public IStaticActor _0024Lxd(int p1, int p2, int p3)
	{
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(p2);
		if (configDataFengShenRoundInfo == null)
		{
			return null;
		}
		return StaticActor.Builder._0024XOB(p1, p3, configDataFengShenRoundInfo.IsSixSkillPoint, StaticActorSourceFromType.FengShen);
	}

	public int _0024mxd(int p1)
	{
		return _0024TDb._0024mZe(p1);
	}

	public void _0024Mxd(int p1, int p2)
	{
		_0024FTB(p1, p2);
	}

	public void _0024nxd(out FengShenFinalStatisticsInfo p1)
	{
		p1 = _0024gjB(p1: false, _0024TDb._0024Wze());
		_0024gTB();
	}

	public void _0024Nxd(int p1)
	{
		_0024GTB(p1);
	}

	public void _0024oxd(int p1, int p2, bool p3)
	{
		_0024hTB(p1, p2, p3);
	}

	public void _0024Oxd(int p1, int p2, bool p3)
	{
		_0024HTB(p1, p2, p3);
	}

	public void _0024pxd(int p1)
	{
		_0024iTB(p1);
	}

	public void _0024Pxd(FengShenTrainingInfo p1, IEnumerable<FengShenMapEventInfo> p2)
	{
		_0024ITB();
		if (p1 != null)
		{
			_0024TDb._0024kZe(p1);
		}
		if (p2 != null)
		{
			_0024TDb._0024oZe(p2);
		}
	}

	public void _0024qxd(List<int> p1)
	{
		_0024jTB(p1);
	}

	public void _0024Qxd(int p1)
	{
		_0024JTB();
		_0024uDb._0024MKd(p1);
	}

	public void _0024rxd(int p1, bool p2, out FengShenFinalStatisticsInfo p3)
	{
		p3 = null;
		FengShenRoundInfo p4 = _0024TDb._0024Wze();
		_0024kTB(p1, p2, null);
		if (_0024TDb._0024Wze() == null)
		{
			p3 = _0024gjB(p2, p4);
		}
	}

	public void _0024Rxd(FengShenTrainingInfo p1)
	{
		_0024TDb._0024kZe(p1);
	}

	public Dictionary<FengShenTrainingPropertyType, int> _0024sxd(FengShenTrainingInfo p1, List<int> p2)
	{
		FengShenTrainingInfo fengShenTrainingInfo = p1._0024kib();
		for (int i = 0; i < p2.Count; i++)
		{
			FengShenTrainingExecInstructionInfo p3 = new FengShenTrainingExecInstructionInfo
			{
				Id = p2.get_Item(i),
				Index = i
			};
			_0024wTB(fengShenTrainingInfo, p3);
		}
		return fengShenTrainingInfo.Properties;
	}

	public FengShenTrainingEffectMultipleResultInfo _0024Sxd(FengShenTrainingInfo p1, FengShenTrainingExecInstructionInfo p2)
	{
		return _0024WTB(p1, p2);
	}

	public void _0024txd(FengShenTrainingInfo p1)
	{
		_0024TDb._0024kZe(p1);
		foreach (FengShenTrainingExecInstructionInfo execInstructionInfo in p1.ExecInstructionInfos)
		{
			int p2 = (execInstructionInfo.IsTrainingEvent ? 1 : 0);
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.FengShenTrainingInstructionExec, execInstructionInfo.Id, p2));
		}
	}

	private static FengShenFinalStatisticsInfo _0024gjB(bool p1, FengShenRoundInfo p2)
	{
		FengShenFinalStatisticsInfo fengShenFinalStatisticsInfo = new FengShenFinalStatisticsInfo();
		fengShenFinalStatisticsInfo.IsWin = p1;
		if (p2 == null)
		{
			return fengShenFinalStatisticsInfo;
		}
		fengShenFinalStatisticsInfo.RoundId = p2.Round;
		fengShenFinalStatisticsInfo.ChiefId = p2.ChiefId;
		fengShenFinalStatisticsInfo.TeamLevel = p2.TeamLevel;
		fengShenFinalStatisticsInfo.SelectedAssists.AddRange(p2.SelectedAssists);
		FengShenTrainingInfo trainingInfo = p2.TrainingInfo;
		if (trainingInfo == null)
		{
			return fengShenFinalStatisticsInfo;
		}
		for (FengShenTrainingPropertyType fengShenTrainingPropertyType = FengShenTrainingPropertyType.FengShenTrainingPropertyType_Command; fengShenTrainingPropertyType < FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale; fengShenTrainingPropertyType++)
		{
			trainingInfo.Properties.TryGetValue(fengShenTrainingPropertyType, out var value);
			fengShenFinalStatisticsInfo.TrainingProperties.Add(fengShenTrainingPropertyType, value);
		}
		return fengShenFinalStatisticsInfo;
	}

	public IEnumerable<PlayerTeamBattleFormationInfo.Item> _0024Txd(int p1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024TDb._0024Wze();
		if (fengShenRoundInfo != null)
		{
			IStaticActor staticActor = _0024mTB(fengShenRoundInfo.ChiefId);
			if (staticActor != null)
			{
				PlayerTeamBattleFormationInfo.Item item = new PlayerTeamBattleFormationInfo.Item();
				item.m_charIntanceInfo = staticActor._0024OMD();
				item.m_actionValue = p1++;
				yield return item;
			}
		}
	}

	public bool _0024STd(BattleType p1, List<int> p2)
	{
		return false;
	}

	public bool _0024tTd(BattleType p1)
	{
		return true;
	}

	public void _0024TTd(BattleType p1, bool p2, ref bool p3, List<int> p4)
	{
	}

	public bool _0024uTd(BattleType p1, int p2)
	{
		if (p1 == BattleType.BattleType_FengShen)
		{
			FengShenRoundInfo fengShenRoundInfo = _0024TDb._0024Wze();
			if (fengShenRoundInfo != null && fengShenRoundInfo.ChiefId == p2)
			{
				return false;
			}
			return true;
		}
		return true;
	}
}
