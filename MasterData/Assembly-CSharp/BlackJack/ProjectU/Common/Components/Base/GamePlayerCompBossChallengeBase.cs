using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompBossChallengeBase : GamePlayerCompBase, IGamePlayerCompBossChallengeBase, IGamePlayerComp, IGamePlayerBossChallengeBase, ICustomizedProviderForBattle
{
	private IGamePlayerCompEventPipeBase _0024Jib;

	private IGamePlayerCompBattleBase _0024kib;

	private IBossChallengeDataContainerBase _0024Kib;

	private IGamePlayerCompBasicCtxBase _0024lib;

	private IGamePlayerCompFuncOpenBase _0024Lib;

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
		_0024Jib = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024Lib = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024kib = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		_0024lib = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBagBase = _0024fQB()._0024ypD<GamePlayerCompBagBase>("Bag");
		_0024Kib = _0024fQB()._0024uqd();
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		_0024kib._0024Ikd(this);
		return true;
	}

	public bool _0024TJD(int _1, out int _1)
	{
		if (!_0024Lib._0024bUD(GameFunctionType.GameFunctionType_BossChallengeBattle, out _1))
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
		DateTime dateTime = _0024lib._0024NTd();
		if (dateTime < configDataBossChallengeEntryInfo.StartTime || dateTime >= configDataBossChallengeEntryInfo.EndTime)
		{
			_1 = 9203;
			return false;
		}
		if (m_compBagBase._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024uJD(int _1)
	{
		ConfigDataBossChallengeLevelInfo configDataBossChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeLevelInfo(_1);
		_0024kib._0024JJd(BattleType.BattleType_BossChallenge, _1, configDataBossChallengeLevelInfo.BattleSceneID);
	}

	public virtual void _0024VTd(bool _1, int _1, int _1, BattleResultStatInfo _1)
	{
		_0024kib._0024pJd();
		if (_1)
		{
			_0024Kib._0024vTe(_1);
		}
	}

	protected bool _0024enB(int _1, int _1, int _1, HashSet<int> _1, out int _1, out int _1)
	{
		string text = _0024lib._0024ojD();
		if (_0024Kib._0024wTe(_1, _1, _1, _1))
		{
			_0024gQB("GamePlayerCompBossChallenge::ProcessScore update node info succ,userId:{0},entryId:{1},nodeId:{2},nodeScore:{3},usedCharIds:{4}", text, _1, _1, _1, string.Join(",", _1.Select((int num) => num.ToString()).ToArray()));
		}
		_1 = _0024Kib._0024xTe(_1);
		_1 = _0024Kib._0024XTe(_1);
		if (_1 <= _1)
		{
			return false;
		}
		_0024Kib._0024yTe(_1, _1);
		_0024Jib._0024QsD(new GameEventDefault(GameEventIdDefine.BossChallengeEntryHistoryMaxScore, _1, _0024Kib._0024XTe(_1)));
		return true;
	}

	public void _0024UJD(int _1)
	{
		ConfigDataBossChallengeInfo configDataBossChallengeInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeInfo(_1);
		_0024Kib._0024VTe(configDataBossChallengeInfo.EntryId, _1);
	}

	public HashSet<int> _0024vJD(int _1, int _1)
	{
		return _0024Kib._0024WTe(_1, _1);
	}

	public int _0024VJD(int _1)
	{
		return _0024Kib._0024XTe(_1);
	}

	private IEnumerable<BattleType> _0024wJD()
	{
		return new List<BattleType> { BattleType.BattleType_BossChallenge };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Pkd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wJD
		return this._0024wJD();
	}

	private bool _0024WJD(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024qkd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $WJD
		return this._0024WJD(_1, out _1);
	}

	private IEnumerable<int> _0024xJD(BattleType _1)
	{
		int num = _0024kib._0024IJd(0);
		ConfigDataBossChallengeLevelInfo configDataBossChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeLevelInfo(num);
		if (configDataBossChallengeLevelInfo != null)
		{
			return _0024vJD(configDataBossChallengeLevelInfo.EntryId, configDataBossChallengeLevelInfo.NodeId);
		}
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Qkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xJD
		return this._0024xJD(_1);
	}

	private BattleBase _0024XJD(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024rkd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XJD
		return this._0024XJD(_1, _1);
	}

	private void _0024yJD(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024Rkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yJD
		this._0024yJD(_1);
	}

	private void _0024YJD(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024skd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $YJD
		this._0024YJD(_1, out _1);
	}

	private BattleCamp _0024zJD(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Skd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zJD
		return this._0024zJD(_1);
	}

	private bool _0024ZJD(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024tkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ZJD
		return this._0024ZJD(_1);
	}

	private bool _0024akD(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $akD
		return this._0024akD(_1, _1, out _1);
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024AkD(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $AkD
		this._0024AkD(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024bkD(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bkD
		this._0024bkD(_1, ref _1, ref _1, _1);
	}

	private void _0024BkD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $BkD
		this._0024BkD(_1, _1, ref _1, ref _1);
	}

	private void _0024ckD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ckD
		this._0024ckD(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024CkD(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024wkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $CkD
		return this._0024CkD(_1);
	}
}
