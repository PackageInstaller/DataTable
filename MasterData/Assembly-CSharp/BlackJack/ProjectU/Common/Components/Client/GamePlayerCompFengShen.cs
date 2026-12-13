using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompFengShen : GamePlayerCompFengShenBase, IGamePlayerCompFengShen, IGamePlayerCompFengShenBase, IGamePlayerComp, IGamePlayerFengShenBase, IGamePlayerFengShen, ICustomizedProviderClientForBattle, ICustomizedProviderForBattle
{
	private IFengShenDataContainer _0024wdb;

	private IGamePlayerCompBattle _0024Wdb;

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
		_0024wdb = _0024fQB()._0024NQd() as IFengShenDataContainer;
		_0024Wdb = _0024fQB()._0024ypD<IGamePlayerCompBattle>("Battle");
		return true;
	}

	public FengShenRoundInfo _0024jwd()
	{
		return _0024wdb._0024Hye();
	}

	public IStaticActor _0024Jwd(int _1, int _1, int _1)
	{
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(_1);
		if (configDataFengShenRoundInfo == null)
		{
			return null;
		}
		return StaticActor.Builder._0024poB(_1, _1, configDataFengShenRoundInfo.IsSixSkillPoint, StaticActorSourceFromType.FengShen);
	}

	public int _0024kwd(int _1)
	{
		return _0024wdb._0024xye(_1);
	}

	public void _0024Kwd(int _1, int _1)
	{
		_0024xSB(_1, _1);
	}

	public void _0024lwd(out FengShenFinalStatisticsInfo _1)
	{
		_1 = _0024XiB(_1: false, _0024wdb._0024Hye());
		_0024XSB();
	}

	public void _0024Lwd(int _1)
	{
		_0024ySB(_1);
	}

	public void _0024mwd(int _1, int _1, bool _1)
	{
		_0024YSB(_1, _1, _1);
	}

	public void _0024Mwd(int _1, int _1, bool _1)
	{
		_0024zSB(_1, _1, _1);
	}

	public void _0024nwd(int _1)
	{
		_0024ZSB(_1);
	}

	public void _0024Nwd(FengShenTrainingInfo _1, IEnumerable<FengShenMapEventInfo> _1)
	{
		_0024atB();
		if (_1 != null)
		{
			_0024wdb._0024vye(_1);
		}
		if (_1 != null)
		{
			_0024wdb._0024zye(_1);
		}
	}

	public void _0024owd(List<int> _1)
	{
		_0024AtB(_1);
	}

	public void _0024Owd(int _1)
	{
		_0024btB();
		_0024Wdb._0024KJd(_1);
	}

	public void _0024pwd(int _1, bool _1, out FengShenFinalStatisticsInfo _1)
	{
		_1 = null;
		FengShenRoundInfo fengShenRoundInfo = _0024wdb._0024Hye();
		_0024BtB(_1, _1, null);
		if (_0024wdb._0024Hye() == null)
		{
			_1 = _0024XiB(_1, fengShenRoundInfo);
		}
	}

	public void _0024Pwd(FengShenTrainingInfo _1)
	{
		_0024wdb._0024vye(_1);
	}

	public Dictionary<FengShenTrainingPropertyType, int> _0024qwd(FengShenTrainingInfo _1, List<int> _1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = _1._0024eHb();
		for (int i = 0; i < _1.Count; i++)
		{
			FengShenTrainingExecInstructionInfo fengShenTrainingExecInstructionInfo = new FengShenTrainingExecInstructionInfo
			{
				Id = _1.get_Item(i),
				Index = i
			};
			_0024NtB(fengShenTrainingInfo, fengShenTrainingExecInstructionInfo);
		}
		return fengShenTrainingInfo.Properties;
	}

	public FengShenTrainingEffectMultipleResultInfo _0024Qwd(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1)
	{
		return _0024otB(_1, _1);
	}

	public void _0024rwd(FengShenTrainingInfo _1)
	{
		_0024wdb._0024vye(_1);
		foreach (FengShenTrainingExecInstructionInfo execInstructionInfo in _1.ExecInstructionInfos)
		{
			int num = (execInstructionInfo.IsTrainingEvent ? 1 : 0);
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.FengShenTrainingInstructionExec, execInstructionInfo.Id, num));
		}
	}

	private static FengShenFinalStatisticsInfo _0024XiB(bool _1, FengShenRoundInfo _1)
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

	public IEnumerable<PlayerTeamBattleFormationInfo.Item> _0024Rwd(int _1)
	{
		FengShenRoundInfo fengShenRoundInfo = _0024wdb._0024Hye();
		if (fengShenRoundInfo != null)
		{
			IStaticActor staticActor = _0024DtB(fengShenRoundInfo.ChiefId);
			if (staticActor != null)
			{
				PlayerTeamBattleFormationInfo.Item item = new PlayerTeamBattleFormationInfo.Item();
				item.m_charIntanceInfo = staticActor._0024MLD();
				item.m_actionValue = _1++;
				yield return item;
			}
		}
	}

	public bool _0024QSd(BattleType _1, List<int> _1)
	{
		return false;
	}

	public bool _0024rSd(BattleType _1)
	{
		return true;
	}

	public void _0024RSd(BattleType _1, bool _1, ref bool _1, List<int> _1)
	{
	}

	public bool _0024sSd(BattleType _1, int _1)
	{
		if (_1 == BattleType.BattleType_FengShen)
		{
			FengShenRoundInfo fengShenRoundInfo = _0024wdb._0024Hye();
			if (fengShenRoundInfo != null && fengShenRoundInfo.ChiefId == _1)
			{
				return false;
			}
			return true;
		}
		return true;
	}
}
