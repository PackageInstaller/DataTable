using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompTianDiZhanJiBase : GamePlayerCompBase, IGamePlayerCompTianDiZhanJiBase, IGamePlayerComp, IGamePlayerTianDiZhanJiBase, ICustomizedProviderForBattle
{
	private ITianDiZhanJiDataContainerBase _0024hqb;

	private IGamePlayerCompBattleBase _0024Hqb;

	private IGamePlayerCompBasicCtxBase _0024iqb;

	private IGamePlayerCompCharacterBase _0024Iqb;

	private IGamePlayerCompFuncOpenBase _0024jqb;

	private IGamePlayerCompUnrealSeaBase _0024Jqb;

	private IGamePlayerCompOperationalActivityBase _0024kqb;

	private IGamePlayerCompEventPipeBase _0024Kqb;

	private IGamePlayerCompBagBase _0024lqb;

	protected IOperateLog m_operateLog;

	protected GamePlayerCompTianDiZhanJiBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "TianDiZhanJi";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Hqb = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		_0024jqb = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024iqb = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024Jqb = _0024fQB()._0024ypD<IGamePlayerCompUnrealSeaBase>("UnrealSea");
		_0024kqb = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024Kqb = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024lqb = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		_0024Iqb = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		_0024hqb = _0024fQB()._0024BQd();
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		_0024Hqb._0024Ikd(this);
		return true;
	}

	public TianDiZhanJiEntryInfo _0024wBe(int _1)
	{
		return _0024hqb._0024QJE(_1);
	}

	public TianDiZhanJiChallengeLevelInfo _0024WBe(int _1)
	{
		return _0024hqb._0024rJE(_1);
	}

	public IEnumerable<int> _0024xBe()
	{
		return _0024hqb._0024SJE();
	}

	public bool _0024XBe(int _1, int _1, IEnumerable<int> _1, out int _1)
	{
		if (!_0024jqb._0024bUD(GameFunctionType.GameFunctionType_TianDiZhanJi, out _1))
		{
			return false;
		}
		ConfigDataTianDiZhanJiChallengeLevelInfo configDataTianDiZhanJiChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(_1);
		if (configDataTianDiZhanJiChallengeLevelInfo == null)
		{
			_1 = 12600;
			return false;
		}
		bool flag = _0024tNc(_1);
		if (flag && !configDataTianDiZhanJiChallengeLevelInfo.IsBattleStartRepeated())
		{
			_1 = 12601;
			return false;
		}
		int num = (flag ? configDataTianDiZhanJiChallengeLevelInfo.Energy : configDataTianDiZhanJiChallengeLevelInfo.FirstEnergy);
		if (!_0024iqb._0024ZiD(num))
		{
			_1 = 2005;
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in _1)
		{
			if (!hashSet.Add(item))
			{
				_1 = 12607;
				return false;
			}
			if (!configDataTianDiZhanJiChallengeLevelInfo.AffixIdPool.Contains(item))
			{
				_1 = 12608;
				return false;
			}
		}
		if (!configDataTianDiZhanJiChallengeLevelInfo.BattleScendLevel2BattleSceneId.ContainsKey(_1))
		{
			_1 = 12602;
			return false;
		}
		if (configDataTianDiZhanJiChallengeLevelInfo.UnlockPreID != 0 && !_0024tNc(configDataTianDiZhanJiChallengeLevelInfo.UnlockPreID))
		{
			_1 = 12605;
			return false;
		}
		if (!_0024QNc(configDataTianDiZhanJiChallengeLevelInfo.EntryInfo, out _1))
		{
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		if (_0024lqb._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024yBe(int _1, out int _1)
	{
		if (!_0024jqb._0024bUD(GameFunctionType.GameFunctionType_TianDiZhanJi, out _1))
		{
			return false;
		}
		ConfigDataTianDiZhanJiChallengeLevelInfo configDataTianDiZhanJiChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(_1);
		if (configDataTianDiZhanJiChallengeLevelInfo == null)
		{
			_1 = 12600;
			return false;
		}
		if (!_0024tNc(_1))
		{
			_1 = 12603;
			return false;
		}
		if (!configDataTianDiZhanJiChallengeLevelInfo.IsBattleSweep())
		{
			_1 = 12604;
			return false;
		}
		if (!_0024iqb._0024ZiD(configDataTianDiZhanJiChallengeLevelInfo.SweepEnergy))
		{
			_1 = 2005;
			return false;
		}
		if (!_0024QNc(configDataTianDiZhanJiChallengeLevelInfo.EntryInfo, out _1))
		{
			return false;
		}
		if (_0024lqb._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected int _0024lNc(int _1, int _1, TianDiZhanJiChallengeLevelDetailScoreInfo _1)
	{
		float num = 0f;
		foreach (int item in _0024hqb._0024SJE())
		{
			num += _0024LNc(item);
		}
		float num2 = _0024mNc(_1, _1);
		return (int)Math.Floor((float)_0024MNc(_1) * (1f + num + num2));
	}

	protected float _0024LNc(int _1)
	{
		ConfigDataTianDiZhanJiAffixScoreInfo configDataTianDiZhanJiAffixScoreInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiAffixScoreInfo(_1);
		if (configDataTianDiZhanJiAffixScoreInfo == null)
		{
			return 0f;
		}
		return (float)configDataTianDiZhanJiAffixScoreInfo.ScoreMulti / 10000f;
	}

	protected float _0024mNc(int _1, int _1)
	{
		ConfigDataTianDiZhanJiChallengeLevelInfo configDataTianDiZhanJiChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(_1);
		int value = 0;
		if (!configDataTianDiZhanJiChallengeLevelInfo.BattleSceneId2BattleScendLevel.TryGetValue(_1, out value))
		{
			return 0f;
		}
		ConfigDataTianDiZhanJiLevelScoreInfo configDataTianDiZhanJiLevelScoreInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiLevelScoreInfo(value);
		if (configDataTianDiZhanJiLevelScoreInfo == null)
		{
			return 0f;
		}
		return (float)configDataTianDiZhanJiLevelScoreInfo.ScoreMulti / 10000f;
	}

	protected int _0024MNc(TianDiZhanJiChallengeLevelDetailScoreInfo _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		int num = 0;
		foreach (TianDiZhanJiChallengeLevelCharacterScoreInfo characterScoreInfo in _1.CharacterScoreInfos)
		{
			num += characterScoreInfo.Score;
		}
		num += _1.KillMonsterScore;
		return num + _1.PickUpItemScore;
	}

	protected int _0024nNc(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiPlayerActorReachPositionScoreInfo(_1)?.Score ?? 0;
	}

	protected int _0024NNc(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiActorKillScoreInfo(_1)?.Score ?? 0;
	}

	protected int _0024oNc(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiFacilitieTriggerScoreInfo(_1)?.Score ?? 0;
	}

	protected TianDiZhanJiChallengeLevelDetailScoreInfo _0024ONc(IEnumerable<IBattleStatWithCondInfo> _1)
	{
		TianDiZhanJiChallengeLevelDetailScoreInfo tianDiZhanJiChallengeLevelDetailScoreInfo = new TianDiZhanJiChallengeLevelDetailScoreInfo();
		foreach (IBattleStatWithCondInfo item in _1)
		{
			switch (item._0024jhd())
			{
			case BattleStatCondType.BattleStatCondType_PlayerActorReachPosition:
			{
				BattleStatWithCondForActorInfo battleStatWithCondForActorInfo = item as BattleStatWithCondForActorInfo;
				tianDiZhanJiChallengeLevelDetailScoreInfo.CharacterScoreInfos.Add(new TianDiZhanJiChallengeLevelCharacterScoreInfo
				{
					CharacterId = battleStatWithCondForActorInfo.m_characterId,
					Turn = battleStatWithCondForActorInfo.m_turn,
					Score = _0024nNc(battleStatWithCondForActorInfo.m_turn)
				});
				break;
			}
			case BattleStatCondType.BattleStatCondType_TeamActorDead:
			{
				BattleStatWithCondForActorInfo battleStatWithCondForActorInfo = item as BattleStatWithCondForActorInfo;
				tianDiZhanJiChallengeLevelDetailScoreInfo.KillMonsterScore += _0024NNc(battleStatWithCondForActorInfo.m_characterId);
				break;
			}
			case BattleStatCondType.BattleStatCondType_FacilitieTrigger:
			{
				BattleStatWithCondForActorInfo battleStatWithCondForActorInfo = item as BattleStatWithCondForActorInfo;
				tianDiZhanJiChallengeLevelDetailScoreInfo.PickUpItemScore += _0024oNc(battleStatWithCondForActorInfo.m_characterId);
				break;
			}
			}
		}
		return tianDiZhanJiChallengeLevelDetailScoreInfo;
	}

	protected void _0024pNc(int _1, int _1, IEnumerable<int> _1)
	{
		ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(_1).BattleScendLevel2BattleSceneId.TryGetValue(_1, out var value);
		_0024Hqb._0024JJd(BattleType.BattleType_TianDiZhanJi, _1, value);
		_0024hqb._0024sJE(_1);
		TianDiZhanJiBattleBiCustomInfo tianDiZhanJiBattleBiCustomInfo = new TianDiZhanJiBattleBiCustomInfo();
		tianDiZhanJiBattleBiCustomInfo.degree = _1;
		tianDiZhanJiBattleBiCustomInfo.integral = 0;
		tianDiZhanJiBattleBiCustomInfo.id.AddRange(_1);
		string text = JsonConvert.SerializeObject(tianDiZhanJiBattleBiCustomInfo);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_TianDiZhanJi, BattleControlType.BattleControlType_Mone, BattleResult.Start, null, null, null, null, text);
	}

	protected void _0024PNc(int _1)
	{
		ConfigDataTianDiZhanJiChallengeLevelInfo configDataTianDiZhanJiChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(_1);
		_0024iqb._0024BjD(-configDataTianDiZhanJiChallengeLevelInfo.SweepEnergy, GameFunctionType.GameFunctionType_TianDiZhanJiSweep, _1: false, _1.ToString());
		_0024iqb._0024bjD(configDataTianDiZhanJiChallengeLevelInfo.SweepPlayerExp, GameFunctionType.GameFunctionType_TianDiZhanJiSweep, _1.ToString());
	}

	protected void _0024qNc(bool _1, int _1, bool _1, BattleResultStatInfo _1)
	{
		if (_1)
		{
			ConfigDataTianDiZhanJiChallengeLevelInfo configDataTianDiZhanJiChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(_1);
			int num = (_1 ? configDataTianDiZhanJiChallengeLevelInfo.Energy : configDataTianDiZhanJiChallengeLevelInfo.FirstEnergy);
			_0024iqb._0024BjD(-num, GameFunctionType.GameFunctionType_TianDiZhanJiBattle, _1: true, _1.ToString());
			int num2 = (_1 ? configDataTianDiZhanJiChallengeLevelInfo.PlayerExp : configDataTianDiZhanJiChallengeLevelInfo.FirstPlayerExp);
			_0024iqb._0024bjD(num2, GameFunctionType.GameFunctionType_TianDiZhanJiBattle, _1.ToString());
			int num3 = (_1 ? configDataTianDiZhanJiChallengeLevelInfo.CharExp : configDataTianDiZhanJiChallengeLevelInfo.FirstCharExp);
			foreach (int item in _1._0024LEb(_0024iqb._0024ojD()))
			{
				_0024Iqb._0024smD(item, num3, GameFunctionType.GameFunctionType_TianDiZhanJiBattle);
			}
		}
		_0024Hqb._0024pJd();
		_0024hqb._0024sJE(Enumerable.Empty<int>());
	}

	private bool _0024QNc(ConfigDataTianDiZhanJiEntryInfo _1, out int _1)
	{
		if (_1 == null)
		{
			_1 = 12606;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024kqb._0024VYD(_1.ActivityID);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 6902;
			return false;
		}
		if (!iLBOperationalActivityBase._0024XIe())
		{
			_1 = 6955;
			return false;
		}
		DateTime dateTime = _0024iqb._0024NTd();
		DateTime dateTime2 = iLBOperationalActivityBase._0024RIe().AddDays(_1.DaysSinceFuncOpen);
		if (dateTime < dateTime2)
		{
			_1 = 6915;
			return false;
		}
		if (dateTime > iLBOperationalActivityBase._0024sIe())
		{
			_1 = 6916;
			return false;
		}
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(_1.UnrealSeaId);
		if (!_0024Jqb._0024OzD(configDataUnrealSeaSetting.EndID))
		{
			_1 = 12609;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected virtual void _0024wpe(int _1, int _1, List<BagItem> _1)
	{
		_0024hqb._0024uJE(_1);
		_0024gQB("GamePlayerCompTianDiZhanJiBase::ReceiveTianDiZhanJiScoreReward id:{0}", _1);
	}

	private int _0024rNc(ConfigDataTianDiZhanJiEntryInfo _1)
	{
		int num = 0;
		foreach (int challengeLevelId in _1.ChallengeLevelIds)
		{
			TianDiZhanJiChallengeLevelInfo tianDiZhanJiChallengeLevelInfo = _0024hqb._0024rJE(challengeLevelId);
			if (tianDiZhanJiChallengeLevelInfo != null)
			{
				num += tianDiZhanJiChallengeLevelInfo.Score;
			}
		}
		return num;
	}

	private void _0024RNc(ConfigDataTianDiZhanJiEntryInfo _1, int _1, List<BagItem> _1)
	{
		foreach (ConfigDataTianDiZhanJiScoreRewardInfo scoreRewardInfo in _1.ScoreRewardInfos)
		{
			if (scoreRewardInfo.Score <= _1 && !_0024hqb._0024TJE().Contains(scoreRewardInfo.ID))
			{
				_0024wpe(scoreRewardInfo.ID, scoreRewardInfo.Reward, _1);
			}
		}
	}

	protected int _0024sNc(int _1)
	{
		return _0024hqb._0024QJE(_1)?.HistoryMaxScore ?? 0;
	}

	private void _0024SNc(int _1, List<BagItem> _1)
	{
		ConfigDataTianDiZhanJiChallengeLevelInfo configDataTianDiZhanJiChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(_1);
		int num = _0024rNc(configDataTianDiZhanJiChallengeLevelInfo.EntryInfo);
		int iD = configDataTianDiZhanJiChallengeLevelInfo.EntryInfo.ID;
		TianDiZhanJiEntryInfo tianDiZhanJiEntryInfo = _0024hqb._0024QJE(iD);
		if (tianDiZhanJiEntryInfo == null || num > tianDiZhanJiEntryInfo.HistoryMaxScore)
		{
			_0024gQB("GamePlayerCompTianDiZhanJiBase::TryUpdateEntryHistoryMaxScore entryId:{0} beforeScore:{1} afterScore:{2}", iD, tianDiZhanJiEntryInfo?.HistoryMaxScore ?? 0, num);
			m_operateLog.OutputWebActivityFight(num);
			TianDiZhanJiEntryInfo tianDiZhanJiEntryInfo2 = new TianDiZhanJiEntryInfo();
			tianDiZhanJiEntryInfo2.Id = iD;
			tianDiZhanJiEntryInfo2.HistoryMaxScore = num;
			_0024hqb._0024tJE(tianDiZhanJiEntryInfo2);
			_0024RNc(configDataTianDiZhanJiChallengeLevelInfo.EntryInfo, num, _1);
			_0024Kqb._0024QsD(new GameEventDefault(GameEventIdDefine.TianDiZhanJiEntryHistoryMaxScore, iD, num));
		}
	}

	protected bool _0024tNc(int _1)
	{
		return _0024hqb._0024rJE(_1) != null;
	}

	protected void _0024TNc(TianDiZhanJiChallengeLevelInfo _1, List<BagItem> _1 = null)
	{
		TianDiZhanJiChallengeLevelInfo tianDiZhanJiChallengeLevelInfo = _0024hqb._0024rJE(_1.Id);
		if (tianDiZhanJiChallengeLevelInfo == null || tianDiZhanJiChallengeLevelInfo.Score < _1.Score)
		{
			string text = JsonConvert.SerializeObject(_1);
			_0024gQB("GamePlayerCompTianDiZhanJiBase::TryUpdateLevelScore beforeScore:{0} afterLevelInfo:{1}", tianDiZhanJiChallengeLevelInfo?.Score ?? 0, text);
			_0024hqb._0024RJE(_1);
			_0024SNc(_1.Id, _1);
		}
	}

	private IEnumerable<BattleType> _0024Wpe()
	{
		return new List<BattleType> { BattleType.BattleType_TianDiZhanJi };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Pkd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Wpe
		return this._0024Wpe();
	}

	private bool _0024xpe(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024qkd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xpe
		return this._0024xpe(_1, out _1);
	}

	private IEnumerable<int> _0024Xpe(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Qkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Xpe
		return this._0024Xpe(_1);
	}

	private BattleBase _0024ype(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024rkd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ype
		return this._0024ype(_1, _1);
	}

	private void _0024Ype(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024Rkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ype
		this._0024Ype(_1);
	}

	private void _0024zpe(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024skd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zpe
		this._0024zpe(_1, out _1);
	}

	private BattleCamp _0024Zpe(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Skd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Zpe
		return this._0024Zpe(_1);
	}

	private bool _0024aPe(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024tkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $aPe
		return this._0024aPe(_1);
	}

	private bool _0024APe(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $APe
		return this._0024APe(_1, _1, out _1);
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024bPe(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bPe
		this._0024bPe(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024BPe(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $BPe
		this._0024BPe(_1, ref _1, ref _1, _1);
	}

	private void _0024cPe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cPe
		this._0024cPe(_1, _1, ref _1, ref _1);
	}

	private void _0024CPe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		IEnumerable<int> enumerable = _0024xBe();
		_0024uNc(enumerable, _1, _1);
	}

	void ICustomizedProviderForBattle._0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $CPe
		this._0024CPe(_1, _1, ref _1, ref _1);
	}

	private void _0024uNc(IEnumerable<int> _1, List<int> _1, List<int> _1)
	{
		foreach (int item in _1)
		{
			ConfigDataAffixInfo configDataAffixInfo = ConfigDataLoader.Instance.GetConfigDataAffixInfo(item);
			if (configDataAffixInfo.Type == AffixType.AffixType_Buff)
			{
				switch (configDataAffixInfo.EffectTarget)
				{
				case AffixEffectTarget.AffixEffectTarget_Side:
					_1.AddRange(configDataAffixInfo.ParamList);
					break;
				case AffixEffectTarget.AffixEffectTarget_Enemy:
					_1.AddRange(configDataAffixInfo.ParamList);
					break;
				case AffixEffectTarget.AffixEffectTarget_Both:
					_1.AddRange(configDataAffixInfo.ParamList);
					_1.AddRange(configDataAffixInfo.ParamList);
					break;
				}
			}
		}
	}

	private IEnumerable<int> _0024dPe(BattleType _1)
	{
		return _0024UNc(_0024xBe());
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024wkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dPe
		return this._0024dPe(_1);
	}

	private IEnumerable<int> _0024UNc(IEnumerable<int> _1)
	{
		List<int> _2 = null;
		foreach (int item in _1)
		{
			ConfigDataAffixInfo configDataAffixInfo = ConfigDataLoader.Instance.GetConfigDataAffixInfo(item);
			if (configDataAffixInfo.Type == AffixType.AffixType_EventTrigger)
			{
				LogicTools._0024pGb(ref _2);
				_2.AddRange(configDataAffixInfo.ParamList);
			}
		}
		if (_2 == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return _2;
	}
}
