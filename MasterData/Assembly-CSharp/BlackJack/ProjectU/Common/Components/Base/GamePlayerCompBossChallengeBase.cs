using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompBossChallengeBase : GamePlayerCompBase, IGamePlayerCompBossChallengeBase, IGamePlayerComp, IGamePlayerBossChallengeBase, ICustomizedProviderForBattle
{
	private IGamePlayerCompEventPipeBase _0024kgb;

	private IGamePlayerCompBattleBase _0024Kgb;

	private IBossChallengeDataContainerBase _0024lgb;

	private IGamePlayerCompBasicCtxBase _0024Lgb;

	private IGamePlayerCompFuncOpenBase _0024mgb;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected GamePlayerCompBossChallengeBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "BossChallenge";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024kgb = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024mgb = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024Kgb = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		_0024Lgb = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBagBase = _0024kPB()._0024ikD<GamePlayerCompBagBase>("Bag");
		_0024lgb = _0024kPB()._0024rLd();
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		_0024Kgb._0024gFd(this);
		return true;
	}

	public bool _0024vED(int _1, out int _1)
	{
		if (!_0024mgb._0024lpD(GameFunctionType.GameFunctionType_BossChallengeBattle, out _1))
		{
			return false;
		}
		ConfigDataBossChallengeLevelInfo configDataBossChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeLevelInfo(_1);
		if (configDataBossChallengeLevelInfo == null)
		{
			_1 = 9201;
			return false;
		}
		ConfigDataBossChallengeEntryInfo configDataBossChallengeEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeEntryInfo(configDataBossChallengeLevelInfo.EntryId);
		if (configDataBossChallengeEntryInfo == null)
		{
			_1 = 9202;
			return false;
		}
		DateTime dateTime = _0024Lgb._0024Jpd();
		if (dateTime < configDataBossChallengeEntryInfo.StartTime || dateTime >= configDataBossChallengeEntryInfo.EndTime)
		{
			_1 = 9203;
			return false;
		}
		if (m_compBagBase._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024VED(int _1)
	{
		ConfigDataBossChallengeLevelInfo configDataBossChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeLevelInfo(_1);
		_0024Kgb._0024Hfd(BattleType.BattleType_BossChallenge, _1, configDataBossChallengeLevelInfo.BattleSceneID);
	}

	public virtual void _0024Rpd(bool _1, int _1, int _1, BattleResultStatInfo _1)
	{
		_0024Kgb._0024nfd();
		if (_1)
		{
			_0024lgb._0024bNe(_1);
		}
	}

	protected bool _0024fmB(int _1, int _1, int _1, HashSet<int> _1, out int _1, out int _1)
	{
		string text = _0024Lgb._0024PeD();
		if (_0024lgb._0024cNe(_1, _1, _1, _1))
		{
			_0024lPB("GamePlayerCompBossChallenge::ProcessScore update node info succ,userId:{0},entryId:{1},nodeId:{2},nodeScore:{3},usedCharIds:{4}", text, _1, _1, _1, string.Join(",", _1.Select((int num) => num.ToString()).ToArray()));
		}
		_1 = _0024lgb._0024dNe(_1);
		_1 = _0024lgb._0024DNe(_1);
		if (_1 <= _1)
		{
			return false;
		}
		_0024lgb._0024eNe(_1, _1);
		_0024kgb._0024AnD(new GameEventDefault(GameEventIdDefine.BossChallengeEntryHistoryMaxScore, _1, _0024lgb._0024DNe(_1)));
		return true;
	}

	public void _0024wED(int _1)
	{
		ConfigDataBossChallengeInfo configDataBossChallengeInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeInfo(_1);
		_0024lgb._0024BNe(configDataBossChallengeInfo.EntryId, _1);
	}

	public HashSet<int> _0024WED(int _1, int _1)
	{
		return _0024lgb._0024CNe(_1, _1);
	}

	public int _0024xED(int _1)
	{
		return _0024lgb._0024DNe(_1);
	}

	private IEnumerable<BattleType> _0024XED()
	{
		return new List<BattleType> { BattleType.BattleType_BossChallenge };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024nFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XED
		return this._0024XED();
	}

	private bool _0024yED(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024NFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yED
		return this._0024yED(_1, out _1);
	}

	private IEnumerable<int> _0024YED(BattleType _1)
	{
		int num = _0024Kgb._0024Gfd(0);
		ConfigDataBossChallengeLevelInfo configDataBossChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeLevelInfo(num);
		if (configDataBossChallengeLevelInfo != null)
		{
			return _0024WED(configDataBossChallengeLevelInfo.EntryId, configDataBossChallengeLevelInfo.NodeId);
		}
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024oFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $YED
		return this._0024YED(_1);
	}

	private BattleBase _0024zED(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024OFd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zED
		return this._0024zED(_1, _1);
	}

	private void _0024ZED(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024pFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ZED
		this._0024ZED(_1);
	}

	private void _0024afD(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024PFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $afD
		this._0024afD(_1, out _1);
	}

	private BattleCamp _0024AfD(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024qFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $AfD
		return this._0024AfD(_1);
	}

	private bool _0024bfD(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024QFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bfD
		return this._0024bfD(_1);
	}

	private bool _0024BfD(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $BfD
		return this._0024BfD(_1, _1, out _1);
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024cfD(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cfD
		this._0024cfD(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024CfD(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $CfD
		this._0024CfD(_1, ref _1, ref _1, _1);
	}

	private void _0024dfD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dfD
		this._0024dfD(_1, _1, ref _1, ref _1);
	}

	private void _0024DfD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DfD
		this._0024DfD(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024efD(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024TFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $efD
		return this._0024efD(_1);
	}
}
