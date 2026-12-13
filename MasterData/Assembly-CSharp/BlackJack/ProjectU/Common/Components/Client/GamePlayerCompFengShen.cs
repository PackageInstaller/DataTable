using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompFengShen : GamePlayerCompFengShenBase, IGamePlayerCompFengShen, IGamePlayerCompFengShenBase, IGamePlayerComp, IGamePlayerFengShenBase, IGamePlayerFengShen, ICustomizedProviderClientForBattle, ICustomizedProviderForBattle
{
	private IFengShenDataContainer _0024ABb;

	private IGamePlayerCompBattle _0024bBb;

	public GamePlayerCompFengShen(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024ABb = _0024kPB()._0024Kmd() as IFengShenDataContainer;
		_0024bBb = _0024kPB()._0024ikD<IGamePlayerCompBattle>("Battle");
		return true;
	}

	public FengShenRoundInfo _0024fRd()
	{
		return _0024ABb._0024NRe();
	}

	public IStaticActor _0024FRd(int _1, int _1, int _1)
	{
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(_1);
		if (configDataFengShenRoundInfo == null)
		{
			return null;
		}
		return StaticActor.Builder._0024unB(_1, _1, configDataFengShenRoundInfo.IsSixSkillPoint, StaticActorSourceFromType.FengShen);
	}

	public int _0024gRd(int _1)
	{
		return _0024ABb._0024dse(_1);
	}

	public void _0024GRd(int _1, int _1)
	{
		_0024csB(_1, _1);
	}

	public void _0024hRd(out FengShenFinalStatisticsInfo _1)
	{
		_1 = _0024mHB(_1: false, _0024ABb._0024NRe());
		_0024CsB();
	}

	public void _0024HRd(int _1)
	{
		_0024dsB(_1);
	}

	public void _0024iRd(int _1, int _1, bool _1)
	{
		_0024DsB(_1, _1, _1);
	}

	public void _0024IRd(int _1, int _1, bool _1)
	{
		_0024esB(_1, _1, _1);
	}

	public void _0024jRd(int _1)
	{
		_0024EsB(_1);
	}

	public void _0024JRd(FengShenTrainingInfo _1, IEnumerable<FengShenMapEventInfo> _1)
	{
		_0024fsB();
		if (_1 != null)
		{
			_0024ABb._0024bse(_1);
		}
		if (_1 != null)
		{
			_0024ABb._0024fse(_1);
		}
	}

	public void _0024kRd(List<int> _1)
	{
		_0024FsB(_1);
	}

	public void _0024KRd(int _1)
	{
		_0024gsB();
		_0024bBb._0024Ifd(_1);
	}

	public void _0024lRd(int _1, bool _1, out FengShenFinalStatisticsInfo _1)
	{
		_1 = null;
		FengShenRoundInfo fengShenRoundInfo = _0024ABb._0024NRe();
		_0024GsB(_1, _1, null);
		if (_0024ABb._0024NRe() == null)
		{
			_1 = _0024mHB(_1, fengShenRoundInfo);
		}
	}

	public void _0024LRd(FengShenTrainingInfo _1)
	{
		_0024ABb._0024bse(_1);
	}

	public Dictionary<FengShenTrainingPropertyType, int> _0024mRd(FengShenTrainingInfo _1, List<int> _1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = _1._0024BHb();
		for (int i = 0; i < _1.Count; i++)
		{
			FengShenTrainingExecInstructionInfo fengShenTrainingExecInstructionInfo = new FengShenTrainingExecInstructionInfo
			{
				Id = _1.get_Item(i),
				Index = i
			};
			_0024SsB(fengShenTrainingInfo, fengShenTrainingExecInstructionInfo);
		}
		return fengShenTrainingInfo.Properties;
	}

	public FengShenTrainingEffectMultipleResultInfo _0024MRd(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1)
	{
		return _0024tsB(_1, _1);
	}

	public void _0024nRd(FengShenTrainingInfo _1)
	{
		_0024ABb._0024bse(_1);
		foreach (FengShenTrainingExecInstructionInfo execInstructionInfo in _1.ExecInstructionInfos)
		{
			int num = (execInstructionInfo.IsTrainingEvent ? 1 : 0);
			m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.FengShenTrainingInstructionExec, execInstructionInfo.Id, num));
		}
	}

	private static FengShenFinalStatisticsInfo _0024mHB(bool _1, FengShenRoundInfo _1)
	{
		FengShenFinalStatisticsInfo fengShenFinalStatisticsInfo = new FengShenFinalStatisticsInfo();
		fengShenFinalStatisticsInfo.IsWin = _1;
		if (_1 == null)
		{
			return fengShenFinalStatisticsInfo;
		}
		fengShenFinalStatisticsInfo.RoundId = _1.Round;
		fengShenFinalStatisticsInfo.ChiefId = _1.ChiefId;
		fengShenFinalStatisticsInfo.TeamLevel = _1.TeamLevel;
		fengShenFinalStatisticsInfo.SelectedAssists.AddRange(_1.SelectedAssists);
		FengShenTrainingInfo trainingInfo = _1.TrainingInfo;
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

	public IEnumerable<PlayerTeamBattleFormationInfo.Item> _0024NRd(int _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024ABb._0024NRe();
		if (fengShenRoundInfo != null)
		{
			IStaticActor staticActor = _0024IsB(fengShenRoundInfo.ChiefId);
			if (staticActor != null)
			{
				PlayerTeamBattleFormationInfo.Item item = new PlayerTeamBattleFormationInfo.Item();
				item.m_charIntanceInfo = staticActor._0024oGD();
				item.m_actionValue = _1++;
				yield return item;
			}
		}
	}

	public bool _0024Mod(BattleType _1, List<int> _1)
	{
		return false;
	}

	public bool _0024nod(BattleType _1)
	{
		return true;
	}

	public void _0024Nod(BattleType _1, bool _1, ref bool _1, List<int> _1)
	{
	}

	public bool _0024ood(BattleType _1, int _1)
	{
		if (_1 == BattleType.BattleType_FengShen)
		{
			FengShenRoundInfo fengShenRoundInfo = _0024ABb._0024NRe();
			if (fengShenRoundInfo != null && fengShenRoundInfo.ChiefId == _1)
			{
				return false;
			}
			return true;
		}
		return true;
	}
}
