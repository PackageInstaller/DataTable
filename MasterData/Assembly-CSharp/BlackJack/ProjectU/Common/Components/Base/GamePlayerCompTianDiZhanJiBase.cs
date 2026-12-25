using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompTianDiZhanJiBase : GamePlayerCompBase, IGamePlayerCompTianDiZhanJiBase, IGamePlayerComp, IGamePlayerTianDiZhanJiBase, ICustomizedProviderForBattle
{
	private ITianDiZhanJiDataContainerBase _0024EQb;

	private IGamePlayerCompBattleBase _0024fQb;

	private IGamePlayerCompBasicCtxBase _0024FQb;

	private IGamePlayerCompCharacterBase _0024gQb;

	private IGamePlayerCompFuncOpenBase _0024GQb;

	private IGamePlayerCompUnrealSeaBase _0024hQb;

	private IGamePlayerCompOperationalActivityBase _0024HQb;

	private IGamePlayerCompEventPipeBase _0024iQb;

	private IGamePlayerCompBagBase _0024IQb;

	protected IOperateLog m_operateLog;

	protected GamePlayerCompTianDiZhanJiBase(IGamePlayerCompOwner p1)
		: base(p1)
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
		_0024fQb = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		_0024GQb = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024FQb = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024hQb = _0024NrB()._0024aQD<IGamePlayerCompUnrealSeaBase>("UnrealSea");
		_0024HQb = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024iQb = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024IQb = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		_0024gQb = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		_0024EQb = _0024NrB()._0024DRd();
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		_0024fQb._0024Kld(this);
		return true;
	}

	public TianDiZhanJiEntryInfo _0024yCe(int p1)
	{
		return _0024EQb._0024hlE(p1);
	}

	public TianDiZhanJiChallengeLevelInfo _0024YCe(int p1)
	{
		return _0024EQb._0024HlE(p1);
	}

	public IEnumerable<int> _0024zCe()
	{
		return _0024EQb._0024jlE();
	}

	public bool _0024ZCe(int p1, int p2, IEnumerable<int> p3, out int p4)
	{
		if (!_0024GQb._0024dVD(GameFunctionType.GameFunctionType_TianDiZhanJi, out p4))
		{
			return false;
		}
		ConfigDataTianDiZhanJiChallengeLevelInfo configDataTianDiZhanJiChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(p1);
		if (configDataTianDiZhanJiChallengeLevelInfo == null)
		{
			p4 = 12600;
			return false;
		}
		bool flag = _0024hOc(p1);
		if (flag && !configDataTianDiZhanJiChallengeLevelInfo.IsBattleStartRepeated())
		{
			p4 = 12601;
			return false;
		}
		int p5 = (flag ? configDataTianDiZhanJiChallengeLevelInfo.Energy : configDataTianDiZhanJiChallengeLevelInfo.FirstEnergy);
		if (!_0024FQb._0024BJD(p5))
		{
			p4 = 2005;
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in p3)
		{
			if (!hashSet.Add(item))
			{
				p4 = 12607;
				return false;
			}
			if (!configDataTianDiZhanJiChallengeLevelInfo.AffixIdPool.Contains(item))
			{
				p4 = 12608;
				return false;
			}
		}
		if (!configDataTianDiZhanJiChallengeLevelInfo.BattleScendLevel2BattleSceneId.ContainsKey(p2))
		{
			p4 = 12602;
			return false;
		}
		if (configDataTianDiZhanJiChallengeLevelInfo.UnlockPreID != 0 && !_0024hOc(configDataTianDiZhanJiChallengeLevelInfo.UnlockPreID))
		{
			p4 = 12605;
			return false;
		}
		if (!_0024EOc(configDataTianDiZhanJiChallengeLevelInfo.EntryInfo, out p4))
		{
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p4 = 8946;
			return false;
		}
		if (_0024IQb._0024TiD())
		{
			p4 = 3001;
			return false;
		}
		p4 = 0;
		return true;
	}

	public bool _0024ade(int p1, out int p2)
	{
		if (!_0024GQb._0024dVD(GameFunctionType.GameFunctionType_TianDiZhanJi, out p2))
		{
			return false;
		}
		ConfigDataTianDiZhanJiChallengeLevelInfo configDataTianDiZhanJiChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(p1);
		if (configDataTianDiZhanJiChallengeLevelInfo == null)
		{
			p2 = 12600;
			return false;
		}
		if (!_0024hOc(p1))
		{
			p2 = 12603;
			return false;
		}
		if (!configDataTianDiZhanJiChallengeLevelInfo.IsBattleSweep())
		{
			p2 = 12604;
			return false;
		}
		if (!_0024FQb._0024BJD(configDataTianDiZhanJiChallengeLevelInfo.SweepEnergy))
		{
			p2 = 2005;
			return false;
		}
		if (!_0024EOc(configDataTianDiZhanJiChallengeLevelInfo.EntryInfo, out p2))
		{
			return false;
		}
		if (_0024IQb._0024TiD())
		{
			p2 = 3001;
			return false;
		}
		p2 = 0;
		return true;
	}

	protected int _0024zoc(int p1, int p2, TianDiZhanJiChallengeLevelDetailScoreInfo p3)
	{
		float num = 0f;
		foreach (int item in _0024EQb._0024jlE())
		{
			num += _0024Zoc(item);
		}
		float num2 = _0024aOc(p1, p2);
		return (int)Math.Floor((float)_0024AOc(p3) * (1f + num + num2));
	}

	protected float _0024Zoc(int p1)
	{
		ConfigDataTianDiZhanJiAffixScoreInfo configDataTianDiZhanJiAffixScoreInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiAffixScoreInfo(p1);
		if (configDataTianDiZhanJiAffixScoreInfo == null)
		{
			return 0f;
		}
		return (float)configDataTianDiZhanJiAffixScoreInfo.ScoreMulti / 10000f;
	}

	protected float _0024aOc(int p1, int p2)
	{
		ConfigDataTianDiZhanJiChallengeLevelInfo configDataTianDiZhanJiChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(p1);
		int value = 0;
		if (!configDataTianDiZhanJiChallengeLevelInfo.BattleSceneId2BattleScendLevel.TryGetValue(p2, out value))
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

	protected int _0024AOc(TianDiZhanJiChallengeLevelDetailScoreInfo p1)
	{
		if (p1 == null)
		{
			return 0;
		}
		int num = 0;
		foreach (TianDiZhanJiChallengeLevelCharacterScoreInfo characterScoreInfo in p1.CharacterScoreInfos)
		{
			num += characterScoreInfo.Score;
		}
		num += p1.KillMonsterScore;
		return num + p1.PickUpItemScore;
	}

	protected int _0024bOc(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiPlayerActorReachPositionScoreInfo(p1)?.Score ?? 0;
	}

	protected int _0024BOc(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiActorKillScoreInfo(p1)?.Score ?? 0;
	}

	protected int _0024cOc(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiFacilitieTriggerScoreInfo(p1)?.Score ?? 0;
	}

	protected TianDiZhanJiChallengeLevelDetailScoreInfo _0024COc(IEnumerable<IBattleStatWithCondInfo> p1)
	{
		TianDiZhanJiChallengeLevelDetailScoreInfo tianDiZhanJiChallengeLevelDetailScoreInfo = new TianDiZhanJiChallengeLevelDetailScoreInfo();
		foreach (IBattleStatWithCondInfo item in p1)
		{
			switch (item._0024lid())
			{
			case BattleStatCondType.BattleStatCondType_PlayerActorReachPosition:
			{
				BattleStatWithCondForActorInfo battleStatWithCondForActorInfo = item as BattleStatWithCondForActorInfo;
				tianDiZhanJiChallengeLevelDetailScoreInfo.CharacterScoreInfos.Add(new TianDiZhanJiChallengeLevelCharacterScoreInfo
				{
					CharacterId = battleStatWithCondForActorInfo.m_characterId,
					Turn = battleStatWithCondForActorInfo.m_turn,
					Score = _0024bOc(battleStatWithCondForActorInfo.m_turn)
				});
				break;
			}
			case BattleStatCondType.BattleStatCondType_TeamActorDead:
			{
				BattleStatWithCondForActorInfo battleStatWithCondForActorInfo = item as BattleStatWithCondForActorInfo;
				tianDiZhanJiChallengeLevelDetailScoreInfo.KillMonsterScore += _0024BOc(battleStatWithCondForActorInfo.m_characterId);
				break;
			}
			case BattleStatCondType.BattleStatCondType_FacilitieTrigger:
			{
				BattleStatWithCondForActorInfo battleStatWithCondForActorInfo = item as BattleStatWithCondForActorInfo;
				tianDiZhanJiChallengeLevelDetailScoreInfo.PickUpItemScore += _0024cOc(battleStatWithCondForActorInfo.m_characterId);
				break;
			}
			}
		}
		return tianDiZhanJiChallengeLevelDetailScoreInfo;
	}

	protected void _0024dOc(int p1, int p2, IEnumerable<int> p3)
	{
		ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(p1).BattleScendLevel2BattleSceneId.TryGetValue(p2, out var value);
		_0024fQb._0024LKd(BattleType.BattleType_TianDiZhanJi, p1, value);
		_0024EQb._0024IlE(p3);
		TianDiZhanJiBattleBiCustomInfo tianDiZhanJiBattleBiCustomInfo = new TianDiZhanJiBattleBiCustomInfo();
		tianDiZhanJiBattleBiCustomInfo.degree = p2;
		tianDiZhanJiBattleBiCustomInfo.integral = 0;
		tianDiZhanJiBattleBiCustomInfo.id.AddRange(p3);
		string p4 = JsonConvert.SerializeObject(tianDiZhanJiBattleBiCustomInfo);
		m_operateLog.OutputFightOperateLog(p1, BattleType.BattleType_TianDiZhanJi, BattleControlType.BattleControlType_Mone, BattleResult.Start, null, null, null, null, p4);
	}

	protected void _0024DOc(int p1)
	{
		ConfigDataTianDiZhanJiChallengeLevelInfo configDataTianDiZhanJiChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(p1);
		_0024FQb._0024DkD(-configDataTianDiZhanJiChallengeLevelInfo.SweepEnergy, GameFunctionType.GameFunctionType_TianDiZhanJiSweep, p3: false, p1.ToString());
		_0024FQb._0024dkD(configDataTianDiZhanJiChallengeLevelInfo.SweepPlayerExp, GameFunctionType.GameFunctionType_TianDiZhanJiSweep, p1.ToString());
	}

	protected void _0024eOc(bool p1, int p2, bool p3, BattleResultStatInfo p4)
	{
		if (p1)
		{
			ConfigDataTianDiZhanJiChallengeLevelInfo configDataTianDiZhanJiChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(p2);
			int num = (p3 ? configDataTianDiZhanJiChallengeLevelInfo.Energy : configDataTianDiZhanJiChallengeLevelInfo.FirstEnergy);
			_0024FQb._0024DkD(-num, GameFunctionType.GameFunctionType_TianDiZhanJiBattle, p3: true, p2.ToString());
			int p5 = (p3 ? configDataTianDiZhanJiChallengeLevelInfo.PlayerExp : configDataTianDiZhanJiChallengeLevelInfo.FirstPlayerExp);
			_0024FQb._0024dkD(p5, GameFunctionType.GameFunctionType_TianDiZhanJiBattle, p2.ToString());
			int p6 = (p3 ? configDataTianDiZhanJiChallengeLevelInfo.CharExp : configDataTianDiZhanJiChallengeLevelInfo.FirstCharExp);
			foreach (int item in p4._0024Rfb(_0024FQb._0024qkD()))
			{
				_0024gQb._0024unD(item, p6, GameFunctionType.GameFunctionType_TianDiZhanJiBattle);
			}
		}
		_0024fQb._0024rKd();
		_0024EQb._0024IlE(Enumerable.Empty<int>());
	}

	private bool _0024EOc(ConfigDataTianDiZhanJiEntryInfo p1, out int p2)
	{
		if (p1 == null)
		{
			p2 = 12606;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024HQb._0024XZD(p1.ActivityID);
		if (iLBOperationalActivityBase == null)
		{
			p2 = 6902;
			return false;
		}
		if (!iLBOperationalActivityBase._0024Mke())
		{
			p2 = 6955;
			return false;
		}
		DateTime dateTime = _0024FQb._0024PUd();
		DateTime dateTime2 = iLBOperationalActivityBase._0024Gke().AddDays(p1.DaysSinceFuncOpen);
		if (dateTime < dateTime2)
		{
			p2 = 6915;
			return false;
		}
		if (dateTime > iLBOperationalActivityBase._0024hke())
		{
			p2 = 6916;
			return false;
		}
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(p1.UnrealSeaId);
		if (!_0024hQb._0024Qae(configDataUnrealSeaSetting.EndID))
		{
			p2 = 12609;
			return false;
		}
		p2 = 0;
		return true;
	}

	protected virtual void _0024lQe(int p1, int p2, List<BagItem> p3)
	{
		_0024EQb._0024KlE(p1);
		_0024OrB("GamePlayerCompTianDiZhanJiBase::ReceiveTianDiZhanJiScoreReward id:{0}", p1);
	}

	private int _0024fOc(ConfigDataTianDiZhanJiEntryInfo p1)
	{
		int num = 0;
		foreach (int challengeLevelId in p1.ChallengeLevelIds)
		{
			TianDiZhanJiChallengeLevelInfo tianDiZhanJiChallengeLevelInfo = _0024EQb._0024HlE(challengeLevelId);
			if (tianDiZhanJiChallengeLevelInfo != null)
			{
				num += tianDiZhanJiChallengeLevelInfo.Score;
			}
		}
		return num;
	}

	private void _0024FOc(ConfigDataTianDiZhanJiEntryInfo p1, int p2, List<BagItem> p3)
	{
		foreach (ConfigDataTianDiZhanJiScoreRewardInfo scoreRewardInfo in p1.ScoreRewardInfos)
		{
			if (scoreRewardInfo.Score <= p2 && !_0024EQb._0024klE().Contains(scoreRewardInfo.ID))
			{
				_0024lQe(scoreRewardInfo.ID, scoreRewardInfo.Reward, p3);
			}
		}
	}

	protected int _0024gOc(int p1)
	{
		return _0024EQb._0024hlE(p1)?.HistoryMaxScore ?? 0;
	}

	private void _0024GOc(int p1, List<BagItem> p2)
	{
		ConfigDataTianDiZhanJiChallengeLevelInfo configDataTianDiZhanJiChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(p1);
		int num = _0024fOc(configDataTianDiZhanJiChallengeLevelInfo.EntryInfo);
		int iD = configDataTianDiZhanJiChallengeLevelInfo.EntryInfo.ID;
		TianDiZhanJiEntryInfo tianDiZhanJiEntryInfo = _0024EQb._0024hlE(iD);
		if (tianDiZhanJiEntryInfo == null || num > tianDiZhanJiEntryInfo.HistoryMaxScore)
		{
			_0024OrB("GamePlayerCompTianDiZhanJiBase::TryUpdateEntryHistoryMaxScore entryId:{0} beforeScore:{1} afterScore:{2}", iD, tianDiZhanJiEntryInfo?.HistoryMaxScore ?? 0, num);
			m_operateLog.OutputWebActivityFight(num);
			TianDiZhanJiEntryInfo tianDiZhanJiEntryInfo2 = new TianDiZhanJiEntryInfo();
			tianDiZhanJiEntryInfo2.Id = iD;
			tianDiZhanJiEntryInfo2.HistoryMaxScore = num;
			_0024EQb._0024JlE(tianDiZhanJiEntryInfo2);
			_0024FOc(configDataTianDiZhanJiChallengeLevelInfo.EntryInfo, num, p2);
			_0024iQb._0024StD(new GameEventDefault(GameEventIdDefine.TianDiZhanJiEntryHistoryMaxScore, iD, num));
		}
	}

	protected bool _0024hOc(int p1)
	{
		return _0024EQb._0024HlE(p1) != null;
	}

	protected void _0024HOc(TianDiZhanJiChallengeLevelInfo p1, List<BagItem> p2 = null)
	{
		TianDiZhanJiChallengeLevelInfo tianDiZhanJiChallengeLevelInfo = _0024EQb._0024HlE(p1.Id);
		if (tianDiZhanJiChallengeLevelInfo == null || tianDiZhanJiChallengeLevelInfo.Score < p1.Score)
		{
			string text = JsonConvert.SerializeObject(p1);
			_0024OrB("GamePlayerCompTianDiZhanJiBase::TryUpdateLevelScore beforeScore:{0} afterLevelInfo:{1}", tianDiZhanJiChallengeLevelInfo?.Score ?? 0, text);
			_0024EQb._0024ilE(p1);
			_0024GOc(p1.Id, p2);
		}
	}

	private IEnumerable<BattleType> _0024LQe()
	{
		return new List<BattleType> { BattleType.BattleType_TianDiZhanJi };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Rld()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LQe
		return this._0024LQe();
	}

	private bool _0024mQe(BattleType p1, out int p2)
	{
		p2 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024sld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mQe
		return this._0024mQe(p1, out p2);
	}

	private IEnumerable<int> _0024MQe(BattleType p1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Sld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MQe
		return this._0024MQe(p1);
	}

	private BattleBase _0024nQe(BattleType p1, IPropertiesCalculaterPool p2)
	{
		return new Battle4SinglePlayer(p2);
	}

	BattleBase ICustomizedProviderForBattle._0024tld(BattleType p1, IPropertiesCalculaterPool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nQe
		return this._0024nQe(p1, p2);
	}

	private void _0024NQe(BattleType p1)
	{
	}

	void ICustomizedProviderForBattle._0024Tld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NQe
		this._0024NQe(p1);
	}

	private void _0024oQe(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	void ICustomizedProviderForBattle._0024uld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oQe
		this._0024oQe(p1, out p2);
	}

	private BattleCamp _0024OQe(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Uld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OQe
		return this._0024OQe(p1);
	}

	private bool _0024pQe(BattleType p1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024vld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pQe
		return this._0024pQe(p1);
	}

	private bool _0024PQe(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PQe
		return this._0024PQe(p1, p2, out p3);
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	private void _0024qQe(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
	}

	void ICustomizedProviderForBattle._0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qQe
		this._0024qQe(p1, ref p2, ref p3, ref p4, ref p5);
	}

	private void _0024QQe(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
	}

	void ICustomizedProviderForBattle._0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QQe
		this._0024QQe(p1, ref p2, ref p3, p4);
	}

	private void _0024rQe(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
	}

	void ICustomizedProviderForBattle._0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rQe
		this._0024rQe(p1, p2, ref p3, ref p4);
	}

	private void _0024RQe(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		IEnumerable<int> p5 = _0024zCe();
		_0024iOc(p5, p3, p4);
	}

	void ICustomizedProviderForBattle._0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $RQe
		this._0024RQe(p1, p2, ref p3, ref p4);
	}

	private void _0024iOc(IEnumerable<int> p1, List<int> p2, List<int> p3)
	{
		foreach (int item in p1)
		{
			ConfigDataAffixInfo configDataAffixInfo = ConfigDataLoader.Instance.GetConfigDataAffixInfo(item);
			if (configDataAffixInfo.Type == AffixType.AffixType_Buff)
			{
				switch (configDataAffixInfo.EffectTarget)
				{
				case AffixEffectTarget.AffixEffectTarget_Side:
					p2.AddRange(configDataAffixInfo.ParamList);
					break;
				case AffixEffectTarget.AffixEffectTarget_Enemy:
					p3.AddRange(configDataAffixInfo.ParamList);
					break;
				case AffixEffectTarget.AffixEffectTarget_Both:
					p2.AddRange(configDataAffixInfo.ParamList);
					p3.AddRange(configDataAffixInfo.ParamList);
					break;
				}
			}
		}
	}

	private IEnumerable<int> _0024sQe(BattleType p1)
	{
		return _0024IOc(_0024zCe());
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024yld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sQe
		return this._0024sQe(p1);
	}

	private IEnumerable<int> _0024IOc(IEnumerable<int> p1)
	{
		List<int> p2 = null;
		foreach (int item in p1)
		{
			ConfigDataAffixInfo configDataAffixInfo = ConfigDataLoader.Instance.GetConfigDataAffixInfo(item);
			if (configDataAffixInfo.Type == AffixType.AffixType_EventTrigger)
			{
				LogicTools._0024vhb(ref p2);
				p2.AddRange(configDataAffixInfo.ParamList);
			}
		}
		if (p2 == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return p2;
	}
}
