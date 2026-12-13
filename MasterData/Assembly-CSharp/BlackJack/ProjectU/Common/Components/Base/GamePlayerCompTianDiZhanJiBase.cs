using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompTianDiZhanJiBase : GamePlayerCompBase, IGamePlayerCompTianDiZhanJiBase, IGamePlayerComp, IGamePlayerTianDiZhanJiBase, ICustomizedProviderForBattle
{
	private ITianDiZhanJiDataContainerBase _0024GNb;

	private IGamePlayerCompBattleBase _0024hNb;

	private IGamePlayerCompBasicCtxBase _0024HNb;

	private IGamePlayerCompCharacterBase _0024iNb;

	private IGamePlayerCompFuncOpenBase _0024INb;

	private IGamePlayerCompUnrealSeaBase _0024jNb;

	private IGamePlayerCompOperationalActivityBase _0024JNb;

	private IGamePlayerCompEventPipeBase _0024kNb;

	private IGamePlayerCompBagBase _0024KNb;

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
		_0024hNb = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		_0024INb = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024HNb = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024jNb = _0024kPB()._0024ikD<IGamePlayerCompUnrealSeaBase>("UnrealSea");
		_0024JNb = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024kNb = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024KNb = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		_0024iNb = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		_0024GNb = _0024kPB()._0024YLd();
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		_0024hNb._0024gFd(this);
		return true;
	}

	public TianDiZhanJiEntryInfo _0024EWD(int _1)
	{
		return _0024GNb._0024idE(_1);
	}

	public TianDiZhanJiChallengeLevelInfo _0024fWD(int _1)
	{
		return _0024GNb._0024IdE(_1);
	}

	public IEnumerable<int> _0024FWD()
	{
		return _0024GNb._0024kdE();
	}

	public bool _0024gWD(int _1, int _1, IEnumerable<int> _1, out int _1)
	{
		if (!_0024INb._0024lpD(GameFunctionType.GameFunctionType_TianDiZhanJi, out _1))
		{
			return false;
		}
		ConfigDataTianDiZhanJiChallengeLevelInfo configDataTianDiZhanJiChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(_1);
		if (configDataTianDiZhanJiChallengeLevelInfo == null)
		{
			_1 = 12600;
			return false;
		}
		bool flag = _0024Tlc(_1);
		if (flag && !configDataTianDiZhanJiChallengeLevelInfo.IsBattleStartRepeated())
		{
			_1 = 12601;
			return false;
		}
		int num = (flag ? configDataTianDiZhanJiChallengeLevelInfo.Energy : configDataTianDiZhanJiChallengeLevelInfo.FirstEnergy);
		if (!_0024HNb._0024bDD(num))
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
		if (configDataTianDiZhanJiChallengeLevelInfo.UnlockPreID != 0 && !_0024Tlc(configDataTianDiZhanJiChallengeLevelInfo.UnlockPreID))
		{
			_1 = 12605;
			return false;
		}
		if (!_0024rlc(configDataTianDiZhanJiChallengeLevelInfo.EntryInfo, out _1))
		{
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		if (_0024KNb._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024GWD(int _1, out int _1)
	{
		if (!_0024INb._0024lpD(GameFunctionType.GameFunctionType_TianDiZhanJi, out _1))
		{
			return false;
		}
		ConfigDataTianDiZhanJiChallengeLevelInfo configDataTianDiZhanJiChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(_1);
		if (configDataTianDiZhanJiChallengeLevelInfo == null)
		{
			_1 = 12600;
			return false;
		}
		if (!_0024Tlc(_1))
		{
			_1 = 12603;
			return false;
		}
		if (!configDataTianDiZhanJiChallengeLevelInfo.IsBattleSweep())
		{
			_1 = 12604;
			return false;
		}
		if (!_0024HNb._0024bDD(configDataTianDiZhanJiChallengeLevelInfo.SweepEnergy))
		{
			_1 = 2005;
			return false;
		}
		if (!_0024rlc(configDataTianDiZhanJiChallengeLevelInfo.EntryInfo, out _1))
		{
			return false;
		}
		if (_0024KNb._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected int _0024Llc(int _1, int _1, TianDiZhanJiChallengeLevelDetailScoreInfo _1)
	{
		float num = 0f;
		foreach (int item in _0024GNb._0024kdE())
		{
			num += _0024mlc(item);
		}
		float num2 = _0024Mlc(_1, _1);
		return (int)Math.Floor((float)_0024nlc(_1) * (1f + num + num2));
	}

	protected float _0024mlc(int _1)
	{
		ConfigDataTianDiZhanJiAffixScoreInfo configDataTianDiZhanJiAffixScoreInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiAffixScoreInfo(_1);
		if (configDataTianDiZhanJiAffixScoreInfo == null)
		{
			return 0f;
		}
		return (float)configDataTianDiZhanJiAffixScoreInfo.ScoreMulti / 10000f;
	}

	protected float _0024Mlc(int _1, int _1)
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

	protected int _0024nlc(TianDiZhanJiChallengeLevelDetailScoreInfo _1)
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

	protected int _0024Nlc(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiPlayerActorReachPositionScoreInfo(_1)?.Score ?? 0;
	}

	protected int _0024olc(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiActorKillScoreInfo(_1)?.Score ?? 0;
	}

	protected int _0024Olc(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiFacilitieTriggerScoreInfo(_1)?.Score ?? 0;
	}

	protected TianDiZhanJiChallengeLevelDetailScoreInfo _0024plc(IEnumerable<IBattleStatWithCondInfo> _1)
	{
		TianDiZhanJiChallengeLevelDetailScoreInfo tianDiZhanJiChallengeLevelDetailScoreInfo = new TianDiZhanJiChallengeLevelDetailScoreInfo();
		foreach (IBattleStatWithCondInfo item in _1)
		{
			switch (item._0024hCd())
			{
			case BattleStatCondType.BattleStatCondType_PlayerActorReachPosition:
			{
				BattleStatWithCondForActorInfo battleStatWithCondForActorInfo = item as BattleStatWithCondForActorInfo;
				tianDiZhanJiChallengeLevelDetailScoreInfo.CharacterScoreInfos.Add(new TianDiZhanJiChallengeLevelCharacterScoreInfo
				{
					CharacterId = battleStatWithCondForActorInfo.m_characterId,
					Turn = battleStatWithCondForActorInfo.m_turn,
					Score = _0024Nlc(battleStatWithCondForActorInfo.m_turn)
				});
				break;
			}
			case BattleStatCondType.BattleStatCondType_TeamActorDead:
			{
				BattleStatWithCondForActorInfo battleStatWithCondForActorInfo = item as BattleStatWithCondForActorInfo;
				tianDiZhanJiChallengeLevelDetailScoreInfo.KillMonsterScore += _0024olc(battleStatWithCondForActorInfo.m_characterId);
				break;
			}
			case BattleStatCondType.BattleStatCondType_FacilitieTrigger:
			{
				BattleStatWithCondForActorInfo battleStatWithCondForActorInfo = item as BattleStatWithCondForActorInfo;
				tianDiZhanJiChallengeLevelDetailScoreInfo.PickUpItemScore += _0024Olc(battleStatWithCondForActorInfo.m_characterId);
				break;
			}
			}
		}
		return tianDiZhanJiChallengeLevelDetailScoreInfo;
	}

	protected void _0024Plc(int _1, int _1, IEnumerable<int> _1)
	{
		ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(_1).BattleScendLevel2BattleSceneId.TryGetValue(_1, out var value);
		_0024hNb._0024Hfd(BattleType.BattleType_TianDiZhanJi, _1, value);
		_0024GNb._0024JdE(_1);
		TianDiZhanJiBattleBiCustomInfo tianDiZhanJiBattleBiCustomInfo = new TianDiZhanJiBattleBiCustomInfo();
		tianDiZhanJiBattleBiCustomInfo.degree = _1;
		tianDiZhanJiBattleBiCustomInfo.integral = 0;
		tianDiZhanJiBattleBiCustomInfo.id.AddRange(_1);
		string text = JsonConvert.SerializeObject(tianDiZhanJiBattleBiCustomInfo);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_TianDiZhanJi, BattleControlType.BattleControlType_Mone, BattleResult.Start, null, null, null, null, text);
	}

	protected void _0024qlc(int _1)
	{
		ConfigDataTianDiZhanJiChallengeLevelInfo configDataTianDiZhanJiChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(_1);
		_0024HNb._0024deD(-configDataTianDiZhanJiChallengeLevelInfo.SweepEnergy, GameFunctionType.GameFunctionType_TianDiZhanJiSweep, _1: false, _1.ToString());
		_0024HNb._0024CeD(configDataTianDiZhanJiChallengeLevelInfo.SweepPlayerExp, GameFunctionType.GameFunctionType_TianDiZhanJiSweep, _1.ToString());
	}

	protected void _0024Qlc(bool _1, int _1, bool _1, BattleResultStatInfo _1)
	{
		if (_1)
		{
			ConfigDataTianDiZhanJiChallengeLevelInfo configDataTianDiZhanJiChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(_1);
			int num = (_1 ? configDataTianDiZhanJiChallengeLevelInfo.Energy : configDataTianDiZhanJiChallengeLevelInfo.FirstEnergy);
			_0024HNb._0024deD(-num, GameFunctionType.GameFunctionType_TianDiZhanJiBattle, _1: true, _1.ToString());
			int num2 = (_1 ? configDataTianDiZhanJiChallengeLevelInfo.PlayerExp : configDataTianDiZhanJiChallengeLevelInfo.FirstPlayerExp);
			_0024HNb._0024CeD(num2, GameFunctionType.GameFunctionType_TianDiZhanJiBattle, _1.ToString());
			int num3 = (_1 ? configDataTianDiZhanJiChallengeLevelInfo.CharExp : configDataTianDiZhanJiChallengeLevelInfo.FirstCharExp);
			foreach (int item in _1._0024kEb(_0024HNb._0024PeD()))
			{
				_0024iNb._0024chD(item, num3, GameFunctionType.GameFunctionType_TianDiZhanJiBattle);
			}
		}
		_0024hNb._0024nfd();
		_0024GNb._0024JdE(Enumerable.Empty<int>());
	}

	private bool _0024rlc(ConfigDataTianDiZhanJiEntryInfo _1, out int _1)
	{
		if (_1 == null)
		{
			_1 = 12606;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024JNb._0024eTD(_1.ActivityID);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 6902;
			return false;
		}
		if (!iLBOperationalActivityBase._0024LCe())
		{
			_1 = 6955;
			return false;
		}
		DateTime dateTime = _0024HNb._0024Jpd();
		DateTime dateTime2 = iLBOperationalActivityBase._0024FCe().AddDays(_1.DaysSinceFuncOpen);
		if (dateTime < dateTime2)
		{
			_1 = 6915;
			return false;
		}
		if (dateTime > iLBOperationalActivityBase._0024gCe())
		{
			_1 = 6916;
			return false;
		}
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(_1.UnrealSeaId);
		if (!_0024jNb._0024xTD(configDataUnrealSeaSetting.EndID))
		{
			_1 = 12609;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected virtual void _0024kje(int _1, int _1, List<BagItem> _1)
	{
		_0024GNb._0024LdE(_1);
		_0024lPB("GamePlayerCompTianDiZhanJiBase::ReceiveTianDiZhanJiScoreReward id:{0}", _1);
	}

	private int _0024Rlc(ConfigDataTianDiZhanJiEntryInfo _1)
	{
		int num = 0;
		foreach (int challengeLevelId in _1.ChallengeLevelIds)
		{
			TianDiZhanJiChallengeLevelInfo tianDiZhanJiChallengeLevelInfo = _0024GNb._0024IdE(challengeLevelId);
			if (tianDiZhanJiChallengeLevelInfo != null)
			{
				num += tianDiZhanJiChallengeLevelInfo.Score;
			}
		}
		return num;
	}

	private void _0024slc(ConfigDataTianDiZhanJiEntryInfo _1, int _1, List<BagItem> _1)
	{
		foreach (ConfigDataTianDiZhanJiScoreRewardInfo scoreRewardInfo in _1.ScoreRewardInfos)
		{
			if (scoreRewardInfo.Score <= _1 && !_0024GNb._0024ldE().Contains(scoreRewardInfo.ID))
			{
				_0024kje(scoreRewardInfo.ID, scoreRewardInfo.Reward, _1);
			}
		}
	}

	protected int _0024Slc(int _1)
	{
		return _0024GNb._0024idE(_1)?.HistoryMaxScore ?? 0;
	}

	private void _0024tlc(int _1, List<BagItem> _1)
	{
		ConfigDataTianDiZhanJiChallengeLevelInfo configDataTianDiZhanJiChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(_1);
		int num = _0024Rlc(configDataTianDiZhanJiChallengeLevelInfo.EntryInfo);
		int iD = configDataTianDiZhanJiChallengeLevelInfo.EntryInfo.ID;
		TianDiZhanJiEntryInfo tianDiZhanJiEntryInfo = _0024GNb._0024idE(iD);
		if (tianDiZhanJiEntryInfo == null || num > tianDiZhanJiEntryInfo.HistoryMaxScore)
		{
			_0024lPB("GamePlayerCompTianDiZhanJiBase::TryUpdateEntryHistoryMaxScore entryId:{0} beforeScore:{1} afterScore:{2}", iD, tianDiZhanJiEntryInfo?.HistoryMaxScore ?? 0, num);
			m_operateLog.OutputWebActivityFight(num);
			TianDiZhanJiEntryInfo tianDiZhanJiEntryInfo2 = new TianDiZhanJiEntryInfo();
			tianDiZhanJiEntryInfo2.Id = iD;
			tianDiZhanJiEntryInfo2.HistoryMaxScore = num;
			_0024GNb._0024KdE(tianDiZhanJiEntryInfo2);
			_0024slc(configDataTianDiZhanJiChallengeLevelInfo.EntryInfo, num, _1);
			_0024kNb._0024AnD(new GameEventDefault(GameEventIdDefine.TianDiZhanJiEntryHistoryMaxScore, iD, num));
		}
	}

	protected bool _0024Tlc(int _1)
	{
		return _0024GNb._0024IdE(_1) != null;
	}

	protected void _0024ulc(TianDiZhanJiChallengeLevelInfo _1, List<BagItem> _1 = null)
	{
		TianDiZhanJiChallengeLevelInfo tianDiZhanJiChallengeLevelInfo = _0024GNb._0024IdE(_1.Id);
		if (tianDiZhanJiChallengeLevelInfo == null || tianDiZhanJiChallengeLevelInfo.Score < _1.Score)
		{
			string text = JsonConvert.SerializeObject(_1);
			_0024lPB("GamePlayerCompTianDiZhanJiBase::TryUpdateLevelScore beforeScore:{0} afterLevelInfo:{1}", tianDiZhanJiChallengeLevelInfo?.Score ?? 0, text);
			_0024GNb._0024jdE(_1);
			_0024tlc(_1.Id, _1);
		}
	}

	private IEnumerable<BattleType> _0024Kje()
	{
		return new List<BattleType> { BattleType.BattleType_TianDiZhanJi };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024nFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Kje
		return this._0024Kje();
	}

	private bool _0024lje(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024NFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lje
		return this._0024lje(_1, out _1);
	}

	private IEnumerable<int> _0024Lje(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024oFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Lje
		return this._0024Lje(_1);
	}

	private BattleBase _0024mje(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024OFd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mje
		return this._0024mje(_1, _1);
	}

	private void _0024Mje(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024pFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Mje
		this._0024Mje(_1);
	}

	private void _0024nje(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024PFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nje
		this._0024nje(_1, out _1);
	}

	private BattleCamp _0024Nje(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024qFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Nje
		return this._0024Nje(_1);
	}

	private bool _0024oje(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024QFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oje
		return this._0024oje(_1);
	}

	private bool _0024Oje(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Oje
		return this._0024Oje(_1, _1, out _1);
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024pje(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pje
		this._0024pje(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024Pje(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Pje
		this._0024Pje(_1, ref _1, ref _1, _1);
	}

	private void _0024qje(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qje
		this._0024qje(_1, _1, ref _1, ref _1);
	}

	private void _0024Qje(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		IEnumerable<int> enumerable = _0024FWD();
		_0024Ulc(enumerable, _1, _1);
	}

	void ICustomizedProviderForBattle._0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Qje
		this._0024Qje(_1, _1, ref _1, ref _1);
	}

	private void _0024Ulc(IEnumerable<int> _1, List<int> _1, List<int> _1)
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

	private IEnumerable<int> _0024rje(BattleType _1)
	{
		return _0024vlc(_0024FWD());
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024TFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rje
		return this._0024rje(_1);
	}

	private IEnumerable<int> _0024vlc(IEnumerable<int> _1)
	{
		List<int> _2 = null;
		foreach (int item in _1)
		{
			ConfigDataAffixInfo configDataAffixInfo = ConfigDataLoader.Instance.GetConfigDataAffixInfo(item);
			if (configDataAffixInfo.Type == AffixType.AffixType_EventTrigger)
			{
				LogicTools._0024MGb(ref _2);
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
