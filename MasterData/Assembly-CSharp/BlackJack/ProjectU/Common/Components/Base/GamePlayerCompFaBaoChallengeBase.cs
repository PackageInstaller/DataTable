using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompFaBaoChallengeBase : GamePlayerCompBase, IGamePlayerCompFaBaoChallengeBase, IGamePlayerComp, IGamePlayerFaBaoChallengeBase, IGameEventPipeListener, ICustomizedProviderForBattle, ICustomizedFaBaoProviderForBattle
{
	private IFaBaoChallengeDataContainerBase _0024lib;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IOperateLog m_operateLog;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerConditionBase m_compConditionBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipe;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	private static readonly List<GameEventIdDefine> _0024Lib = new List<GameEventIdDefine>
	{
		GameEventIdDefine.OperationalActivityAdded,
		GameEventIdDefine.OperationalActivityRemoved
	};

	protected GamePlayerCompFaBaoChallengeBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "FaBaoChallenge";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024lib = _0024kPB()._0024Imd();
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBattleBase = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_compConditionBase = _0024kPB()._0024ikD<IGamePlayerCompConditionBase>("Condition");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compMissionBase = _0024kPB()._0024ikD<IGamePlayerCompMissionBase>("Mission");
		m_compEventPipe = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		m_compEventPipe._0024ZMD(this);
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		_0024XRB(_0024xRB());
		m_compBattleBase._0024gFd(this);
		m_compBattleBase._0024iFd(this);
		return true;
	}

	public bool _0024bND(int _1, int _1, out int _1)
	{
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = _0024WRB(_1, _1);
		if (configDataFaBaoChallengeLevelInfo == null)
		{
			_1 = 14730;
			return false;
		}
		int num = _0024lib._0024aRe(_1);
		if (_1 > num + 1)
		{
			_1 = 14731;
			return false;
		}
		if (!_0024zRB(configDataFaBaoChallengeLevelInfo))
		{
			_1 = 14732;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024BND(int _1, int _1)
	{
		m_compBattleBase._0024Hfd(BattleType.BattleType_FaBaoChallenge, _1, _1);
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = _0024WRB(_1, _1);
		m_operateLog.OutputFightOperateLog(configDataFaBaoChallengeLevelInfo.BattleSceneId, BattleType.BattleType_FaBaoChallenge, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	public void _0024cND(int _1, int _1, List<int> _1, List<int> _1)
	{
		FaBaoChallengeDifficultyInfo faBaoChallengeDifficultyInfo = _0024lib._0024Yre(_1);
		bool flag = _1 > faBaoChallengeDifficultyInfo.HighestNumber;
		_0024URB(_1, _1);
		if (_1 != null)
		{
			foreach (int item in _1)
			{
				_0024VRB(item);
			}
		}
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = _0024WRB(_1, _1);
		string text = $"{_1}_{_1}";
		int num = (flag ? configDataFaBaoChallengeLevelInfo.FirstEnergySuccess : configDataFaBaoChallengeLevelInfo.EnergySuccess);
		if (num > 0)
		{
			m_compBasicCtxBase._0024deD(-num, GameFunctionType.GameFunctionType_FaBaoChallenge, _1: true, text);
		}
		int num2 = (flag ? configDataFaBaoChallengeLevelInfo.FirstPlayerExp : configDataFaBaoChallengeLevelInfo.PlayerExp);
		if (num2 > 0)
		{
			m_compBasicCtxBase._0024CeD(num2, GameFunctionType.GameFunctionType_FaBaoChallenge, text);
		}
		int num3 = (flag ? configDataFaBaoChallengeLevelInfo.FirstCharacterExpReward : configDataFaBaoChallengeLevelInfo.CharacterExpReward);
		if (num3 > 0 && _1 != null && _1.Count > 0)
		{
			foreach (int item2 in _1)
			{
				m_compCharacterBase._0024chD(item2, num3, GameFunctionType.GameFunctionType_FaBaoChallenge);
			}
		}
		_0024vRB(_1, _1, _1);
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.FaBaoChallengeBattleFinished));
	}

	public int _0024CND(int _1)
	{
		List<int> list = _0024YRB();
		if (list.Count == 0)
		{
			return 0;
		}
		if (_1 != 0 && !list.Contains(_1))
		{
			return 0;
		}
		int num = 0;
		if (_1 == 0)
		{
			foreach (int item in list)
			{
				num += _0024ZRB(item);
			}
		}
		else
		{
			num = _0024ZRB(_1);
		}
		return num;
	}

	public FaBaoChallengeDifficultyInfo _0024dND(int _1)
	{
		return _0024lib._0024Yre(_1);
	}

	public bool _0024DND(int _1)
	{
		if (!_0024YRB().Contains(_1))
		{
			return false;
		}
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeLevelInfo(_1);
		return _0024lib._0024aRe(configDataFaBaoChallengeLevelInfo.LevelDifficulty) >= configDataFaBaoChallengeLevelInfo.LevelNumber;
	}

	protected void _0024URB(int _1, int _1)
	{
		FaBaoChallengeDifficultyInfo faBaoChallengeDifficultyInfo = _0024lib._0024Yre(_1);
		if (_1 > faBaoChallengeDifficultyInfo.HighestNumber)
		{
			_0024lib._0024ARe(_1, _1);
		}
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = _0024WRB(_1, _1);
		int val = _0024asB();
		val = Math.Max(val, configDataFaBaoChallengeLevelInfo.FaBaoLevel);
		foreach (FaBaoChallengeDifficultyInfo item in _0024lib._0024yre())
		{
			if (item.FaBaoLevel < val)
			{
				_0024lib._0024BRe(item.LevelDifficulty, val);
			}
		}
	}

	protected void _0024vRB(int _1, int _1, List<int> _1)
	{
		int battleSceneId = _0024WRB(_1, _1).BattleSceneId;
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(battleSceneId);
		List<int> list = new List<int>();
		for (int i = 0; i < configDataBattleSceneInfo.BattleAchievementIds.Count; i++)
		{
			if (_1.Contains(configDataBattleSceneInfo.BattleAchievementIds.get_Item(i)))
			{
				list.Add(i);
			}
		}
		foreach (FaBaoChallengeDifficultyInfo item in _0024lib._0024yre())
		{
			if (item.LevelDifficulty >= _1)
			{
				continue;
			}
			_0024URB(item.LevelDifficulty, _1);
			ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = _0024WRB(item.LevelDifficulty, _1);
			configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataFaBaoChallengeLevelInfo.BattleSceneId);
			foreach (int item2 in list)
			{
				if (item2 < configDataBattleSceneInfo.BattleAchievementIds.Count)
				{
					_0024VRB(configDataBattleSceneInfo.BattleAchievementIds.get_Item(item2));
				}
			}
		}
	}

	protected void _0024VRB(int _1)
	{
		if (!m_compBattleBase._0024ufd(_1))
		{
			m_compBattleBase._0024Ufd(_1);
			m_operateLog.OutputAchievementOperateLog(AchievementType.AchievementType_FaBaoChallenge, _1);
		}
	}

	public int _0024wRB()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024eTD(_0024xRB());
		if (iLBOperationalActivityBase == null)
		{
			return 0;
		}
		DateTime dateTime = iLBOperationalActivityBase._0024FCe();
		dateTime = UnnaturalTimeCalculator._0024RMb(dateTime);
		DateTime dateTime2 = UnnaturalTimeCalculator._0024RMb(m_compBasicCtxBase._0024Jpd());
		if (dateTime2 < dateTime)
		{
			return 0;
		}
		return (int)(dateTime2 - dateTime).TotalDays + 1;
	}

	protected ConfigDataFaBaoChallengeLevelInfo _0024WRB(int _1, int _1)
	{
		foreach (int item in _0024YRB())
		{
			ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeLevelInfo(item);
			if (configDataFaBaoChallengeLevelInfo.LevelDifficulty == _1 && configDataFaBaoChallengeLevelInfo.LevelNumber == _1)
			{
				return configDataFaBaoChallengeLevelInfo;
			}
		}
		return null;
	}

	private int _0024xRB()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024FTD(OperationalActivityType.OperationalActivityType_FaBaoChallenge);
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024hCe(m_compBasicCtxBase._0024Jpd()))
		{
			return iLBOperationalActivityBase._0024dCe();
		}
		return 0;
	}

	private void _0024XRB(int _1)
	{
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(_1);
		if (configDataOperationalActivityInfo == null || configDataOperationalActivityInfo.ActivityType != OperationalActivityType.OperationalActivityType_FaBaoChallenge)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in _0024YRB(_1))
		{
			ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeLevelInfo(item);
			hashSet.Add(configDataFaBaoChallengeLevelInfo.LevelDifficulty);
		}
		foreach (int item2 in hashSet)
		{
			if (_0024lib._0024Yre(item2) == null)
			{
				FaBaoChallengeDifficultyInfo faBaoChallengeDifficultyInfo = new FaBaoChallengeDifficultyInfo();
				faBaoChallengeDifficultyInfo.LevelDifficulty = item2;
				faBaoChallengeDifficultyInfo.HighestNumber = 0;
				faBaoChallengeDifficultyInfo.FaBaoLevel = 1;
				_0024lib._0024zre(faBaoChallengeDifficultyInfo);
			}
		}
	}

	private void _0024yRB(int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(_1).ActivityType != OperationalActivityType.OperationalActivityType_FaBaoChallenge)
		{
			return;
		}
		_0024lib._0024Zre();
		ConfigDataFaBaoChallengeActivityInfo configDataFaBaoChallengeActivityInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeActivityInfo(_1);
		if (configDataFaBaoChallengeActivityInfo == null)
		{
			return;
		}
		foreach (int missionId in configDataFaBaoChallengeActivityInfo.MissionIds)
		{
			m_compMissionBase._0024ibe(missionId);
		}
		foreach (int levelId in configDataFaBaoChallengeActivityInfo.LevelIds)
		{
			ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeLevelInfo(levelId);
			m_compBattleBase._0024Vfd(configDataFaBaoChallengeLevelInfo.BattleSceneId, _1: false);
		}
	}

	protected List<int> _0024YRB(int _1 = 0)
	{
		if (_1 == 0)
		{
			_1 = _0024xRB();
		}
		ConfigDataFaBaoChallengeActivityInfo configDataFaBaoChallengeActivityInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeActivityInfo(_1);
		if (configDataFaBaoChallengeActivityInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return configDataFaBaoChallengeActivityInfo.LevelIds;
	}

	protected bool _0024zRB(ConfigDataFaBaoChallengeLevelInfo _1)
	{
		return _0024wRB() > _1.UnlockDay;
	}

	protected int _0024ZRB(int _1)
	{
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeLevelInfo(_1);
		if (configDataFaBaoChallengeLevelInfo == null)
		{
			return 0;
		}
		int num = 0;
		foreach (int battleAchievementId in ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataFaBaoChallengeLevelInfo.BattleSceneId).BattleAchievementIds)
		{
			if (m_compBattleBase._0024ufd(battleAchievementId))
			{
				num++;
			}
		}
		return num;
	}

	protected int _0024asB()
	{
		int num = 0;
		foreach (FaBaoChallengeDifficultyInfo item in _0024lib._0024yre())
		{
			if (num < item.FaBaoLevel)
			{
				num = item.FaBaoLevel;
			}
		}
		return num;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public void OnEvent(GameEvent _1)
	{
		switch (_1.m_eventId)
		{
		case GameEventIdDefine.OperationalActivityStarted:
			_0024XRB(((GameEventDefault)_1).m_p1);
			break;
		case GameEventIdDefine.OperationalActivityRemoved:
			_0024yRB(((GameEventDefault)_1).m_p1);
			break;
		}
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024Lib;
	}

	public IEnumerable<BattleType> _0024nFd()
	{
		yield return BattleType.BattleType_FaBaoChallenge;
	}

	private bool _0024eND(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024NFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eND
		return this._0024eND(_1, out _1);
	}

	private IEnumerable<int> _0024END(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024oFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $END
		return this._0024END(_1);
	}

	private BattleBase _0024fND(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024OFd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fND
		return this._0024fND(_1, _1);
	}

	private void _0024FND(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024pFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FND
		this._0024FND(_1);
	}

	private void _0024gND(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024PFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gND
		this._0024gND(_1, out _1);
	}

	private BattleCamp _0024GND(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024qFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GND
		return this._0024GND(_1);
	}

	private bool _0024hND(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024QFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hND
		return this._0024hND(_1);
	}

	private bool _0024HND(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HND
		return this._0024HND(_1, _1, out _1);
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024iND(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iND
		this._0024iND(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024IND(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IND
		this._0024IND(_1, ref _1, ref _1, _1);
	}

	private void _0024jND(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jND
		this._0024jND(_1, _1, ref _1, ref _1);
	}

	private void _0024JND(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JND
		this._0024JND(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024kND(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024TFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kND
		return this._0024kND(_1);
	}

	private IEnumerable<BattleType> _0024KND()
	{
		yield return BattleType.BattleType_FaBaoChallenge;
	}

	IEnumerable<BattleType> ICustomizedFaBaoProviderForBattle._0024XFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KND
		return this._0024KND();
	}

	private bool _0024lND(BattleType _1)
	{
		if (_1 == BattleType.BattleType_FaBaoChallenge)
		{
			return true;
		}
		return false;
	}

	bool ICustomizedFaBaoProviderForBattle._0024yFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lND
		return this._0024lND(_1);
	}

	private void _0024LND(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		if (_1 != BattleType.BattleType_FaBaoChallenge)
		{
			return;
		}
		PlayerTeamBattleFormationInfo.FaBaoItem faBaoItem = _0024AsB();
		if (faBaoItem != null)
		{
			_1.m_fabaoItems.Add(faBaoItem);
			ConfigDataFaBaoChallengeActivityInfo configDataFaBaoChallengeActivityInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeActivityInfo(_0024xRB());
			if (configDataFaBaoChallengeActivityInfo != null)
			{
				_1.m_fabaoRuleId = configDataFaBaoChallengeActivityInfo.RuleId;
			}
		}
	}

	void ICustomizedFaBaoProviderForBattle._0024YFd(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LND
		this._0024LND(_1, _1);
	}

	private bool _0024mND(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		_1 = 0;
		if (_1 == BattleType.BattleType_FaBaoChallenge)
		{
			if (_1.m_fabaoItems.Count != 1)
			{
				_1 = 14734;
				return false;
			}
			PlayerTeamBattleFormationInfo.FaBaoItem faBaoItem = _1.m_fabaoItems.get_Item(0);
			if (faBaoItem.m_faBaoInstanceInfo == null)
			{
				_1 = 14734;
				return false;
			}
			PlayerTeamBattleFormationInfo.FaBaoItem faBaoItem2 = _0024AsB();
			if (faBaoItem2 == null || !faBaoItem.m_faBaoInstanceInfo.Equals(faBaoItem2.m_faBaoInstanceInfo))
			{
				_1 = 14734;
				return false;
			}
			int num = 0;
			ConfigDataFaBaoChallengeActivityInfo configDataFaBaoChallengeActivityInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeActivityInfo(_0024xRB());
			if (configDataFaBaoChallengeActivityInfo != null)
			{
				num = configDataFaBaoChallengeActivityInfo.RuleId;
			}
			if (num != _1.m_fabaoRuleId)
			{
				_1 = 14734;
				return false;
			}
			if (_1.m_fabaoCarryId != 0)
			{
				_1 = 13037;
				return false;
			}
		}
		return true;
	}

	bool ICustomizedFaBaoProviderForBattle._0024zFd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mND
		return this._0024mND(_1, _1, out _1);
	}

	private PlayerTeamBattleFormationInfo.FaBaoItem _0024AsB()
	{
		int num = m_compBattleBase._0024Gfd(0);
		int num2 = m_compBattleBase._0024Gfd(1);
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = _0024WRB(num, num2);
		if (configDataFaBaoChallengeLevelInfo == null)
		{
			return null;
		}
		FaBaoInstanceInfo faBaoInstanceInfo = new FaBaoInstanceInfo(configDataFaBaoChallengeLevelInfo.FaBaoId);
		int level = _0024lib._0024bRe(num);
		faBaoInstanceInfo.CurLevel = new FaBaoLevelInfo
		{
			Level = level
		};
		return new PlayerTeamBattleFormationInfo.FaBaoItem
		{
			m_faBaoInstanceInfo = faBaoInstanceInfo,
			m_slotId = 1
		};
	}
}
