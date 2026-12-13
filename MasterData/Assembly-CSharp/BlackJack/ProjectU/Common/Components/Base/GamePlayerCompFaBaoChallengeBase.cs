using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompFaBaoChallengeBase : GamePlayerCompBase, IGamePlayerCompFaBaoChallengeBase, IGamePlayerComp, IGamePlayerFaBaoChallengeBase, IGameEventPipeListener, ICustomizedProviderForBattle, ICustomizedFaBaoProviderForBattle
{
	private IFaBaoChallengeDataContainerBase _0024lkb;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IOperateLog m_operateLog;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerConditionBase m_compConditionBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipe;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	private static readonly List<GameEventIdDefine> _0024Lkb = new List<GameEventIdDefine>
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
		_0024lkb = _0024fQB()._0024LQd();
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBattleBase = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		m_compConditionBase = _0024fQB()._0024ypD<IGamePlayerCompConditionBase>("Condition");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compMissionBase = _0024fQB()._0024ypD<IGamePlayerCompMissionBase>("Mission");
		m_compEventPipe = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		m_compEventPipe._0024PsD(this);
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		_0024SSB(_0024sSB());
		m_compBattleBase._0024Ikd(this);
		m_compBattleBase._0024Kkd(this);
		return true;
	}

	public bool _0024rSD(int _1, int _1, out int _1)
	{
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = _0024RSB(_1, _1);
		if (configDataFaBaoChallengeLevelInfo == null)
		{
			_1 = 14730;
			return false;
		}
		int num = _0024lkb._0024uXe(_1);
		if (_1 > num + 1)
		{
			_1 = 14731;
			return false;
		}
		if (!_0024uSB(configDataFaBaoChallengeLevelInfo))
		{
			_1 = 14732;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024RSD(int _1, int _1)
	{
		m_compBattleBase._0024JJd(BattleType.BattleType_FaBaoChallenge, _1, _1);
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = _0024RSB(_1, _1);
		m_operateLog.OutputFightOperateLog(configDataFaBaoChallengeLevelInfo.BattleSceneId, BattleType.BattleType_FaBaoChallenge, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	public void _0024sSD(int _1, int _1, List<int> _1, List<int> _1)
	{
		FaBaoChallengeDifficultyInfo faBaoChallengeDifficultyInfo = _0024lkb._0024SXe(_1);
		bool flag = _1 > faBaoChallengeDifficultyInfo.HighestNumber;
		_0024PSB(_1, _1);
		if (_1 != null)
		{
			foreach (int item in _1)
			{
				_0024QSB(item);
			}
		}
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = _0024RSB(_1, _1);
		string text = $"{_1}_{_1}";
		int num = (flag ? configDataFaBaoChallengeLevelInfo.FirstEnergySuccess : configDataFaBaoChallengeLevelInfo.EnergySuccess);
		if (num > 0)
		{
			m_compBasicCtxBase._0024BjD(-num, GameFunctionType.GameFunctionType_FaBaoChallenge, _1: true, text);
		}
		int num2 = (flag ? configDataFaBaoChallengeLevelInfo.FirstPlayerExp : configDataFaBaoChallengeLevelInfo.PlayerExp);
		if (num2 > 0)
		{
			m_compBasicCtxBase._0024bjD(num2, GameFunctionType.GameFunctionType_FaBaoChallenge, text);
		}
		int num3 = (flag ? configDataFaBaoChallengeLevelInfo.FirstCharacterExpReward : configDataFaBaoChallengeLevelInfo.CharacterExpReward);
		if (num3 > 0 && _1 != null && _1.Count > 0)
		{
			foreach (int item2 in _1)
			{
				m_compCharacterBase._0024smD(item2, num3, GameFunctionType.GameFunctionType_FaBaoChallenge);
			}
		}
		_0024qSB(_1, _1, _1);
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.FaBaoChallengeBattleFinished));
	}

	public int _0024SSD(int _1)
	{
		List<int> list = _0024TSB();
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
				num += _0024USB(item);
			}
		}
		else
		{
			num = _0024USB(_1);
		}
		return num;
	}

	public FaBaoChallengeDifficultyInfo _0024tSD(int _1)
	{
		return _0024lkb._0024SXe(_1);
	}

	public bool _0024TSD(int _1)
	{
		if (!_0024TSB().Contains(_1))
		{
			return false;
		}
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeLevelInfo(_1);
		return _0024lkb._0024uXe(configDataFaBaoChallengeLevelInfo.LevelDifficulty) >= configDataFaBaoChallengeLevelInfo.LevelNumber;
	}

	protected void _0024PSB(int _1, int _1)
	{
		FaBaoChallengeDifficultyInfo faBaoChallengeDifficultyInfo = _0024lkb._0024SXe(_1);
		if (_1 > faBaoChallengeDifficultyInfo.HighestNumber)
		{
			_0024lkb._0024UXe(_1, _1);
		}
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = _0024RSB(_1, _1);
		int val = _0024vSB();
		val = Math.Max(val, configDataFaBaoChallengeLevelInfo.FaBaoLevel);
		foreach (FaBaoChallengeDifficultyInfo item in _0024lkb._0024sXe())
		{
			if (item.FaBaoLevel < val)
			{
				_0024lkb._0024VXe(item.LevelDifficulty, val);
			}
		}
	}

	protected void _0024qSB(int _1, int _1, List<int> _1)
	{
		int battleSceneId = _0024RSB(_1, _1).BattleSceneId;
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(battleSceneId);
		List<int> list = new List<int>();
		for (int i = 0; i < configDataBattleSceneInfo.BattleAchievementIds.Count; i++)
		{
			if (_1.Contains(configDataBattleSceneInfo.BattleAchievementIds.get_Item(i)))
			{
				list.Add(i);
			}
		}
		foreach (FaBaoChallengeDifficultyInfo item in _0024lkb._0024sXe())
		{
			if (item.LevelDifficulty >= _1)
			{
				continue;
			}
			_0024PSB(item.LevelDifficulty, _1);
			ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = _0024RSB(item.LevelDifficulty, _1);
			configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataFaBaoChallengeLevelInfo.BattleSceneId);
			foreach (int item2 in list)
			{
				if (item2 < configDataBattleSceneInfo.BattleAchievementIds.Count)
				{
					_0024QSB(configDataBattleSceneInfo.BattleAchievementIds.get_Item(item2));
				}
			}
		}
	}

	protected void _0024QSB(int _1)
	{
		if (!m_compBattleBase._0024wJd(_1))
		{
			m_compBattleBase._0024WJd(_1);
			m_operateLog.OutputAchievementOperateLog(AchievementType.AchievementType_FaBaoChallenge, _1);
		}
	}

	public int _0024rSB()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024VYD(_0024sSB());
		if (iLBOperationalActivityBase == null)
		{
			return 0;
		}
		DateTime dateTime = iLBOperationalActivityBase._0024RIe();
		dateTime = UnnaturalTimeCalculator._0024vMb(dateTime);
		DateTime dateTime2 = UnnaturalTimeCalculator._0024vMb(m_compBasicCtxBase._0024NTd());
		if (dateTime2 < dateTime)
		{
			return 0;
		}
		return (int)(dateTime2 - dateTime).TotalDays + 1;
	}

	protected ConfigDataFaBaoChallengeLevelInfo _0024RSB(int _1, int _1)
	{
		foreach (int item in _0024TSB())
		{
			ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeLevelInfo(item);
			if (configDataFaBaoChallengeLevelInfo.LevelDifficulty == _1 && configDataFaBaoChallengeLevelInfo.LevelNumber == _1)
			{
				return configDataFaBaoChallengeLevelInfo;
			}
		}
		return null;
	}

	private int _0024sSB()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024xYD(OperationalActivityType.OperationalActivityType_FaBaoChallenge);
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024tIe(m_compBasicCtxBase._0024NTd()))
		{
			return iLBOperationalActivityBase._0024pIe();
		}
		return 0;
	}

	private void _0024SSB(int _1)
	{
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(_1);
		if (configDataOperationalActivityInfo == null || configDataOperationalActivityInfo.ActivityType != OperationalActivityType.OperationalActivityType_FaBaoChallenge)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in _0024TSB(_1))
		{
			ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeLevelInfo(item);
			hashSet.Add(configDataFaBaoChallengeLevelInfo.LevelDifficulty);
		}
		foreach (int item2 in hashSet)
		{
			if (_0024lkb._0024SXe(item2) == null)
			{
				FaBaoChallengeDifficultyInfo faBaoChallengeDifficultyInfo = new FaBaoChallengeDifficultyInfo();
				faBaoChallengeDifficultyInfo.LevelDifficulty = item2;
				faBaoChallengeDifficultyInfo.HighestNumber = 0;
				faBaoChallengeDifficultyInfo.FaBaoLevel = 1;
				_0024lkb._0024tXe(faBaoChallengeDifficultyInfo);
			}
		}
	}

	private void _0024tSB(int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(_1).ActivityType != OperationalActivityType.OperationalActivityType_FaBaoChallenge)
		{
			return;
		}
		_0024lkb._0024TXe();
		ConfigDataFaBaoChallengeActivityInfo configDataFaBaoChallengeActivityInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeActivityInfo(_1);
		if (configDataFaBaoChallengeActivityInfo == null)
		{
			return;
		}
		foreach (int missionId in configDataFaBaoChallengeActivityInfo.MissionIds)
		{
			m_compMissionBase._0024uhe(missionId);
		}
		foreach (int levelId in configDataFaBaoChallengeActivityInfo.LevelIds)
		{
			ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeLevelInfo(levelId);
			m_compBattleBase._0024XJd(configDataFaBaoChallengeLevelInfo.BattleSceneId, _1: false);
		}
	}

	protected List<int> _0024TSB(int _1 = 0)
	{
		if (_1 == 0)
		{
			_1 = _0024sSB();
		}
		ConfigDataFaBaoChallengeActivityInfo configDataFaBaoChallengeActivityInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeActivityInfo(_1);
		if (configDataFaBaoChallengeActivityInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return configDataFaBaoChallengeActivityInfo.LevelIds;
	}

	protected bool _0024uSB(ConfigDataFaBaoChallengeLevelInfo _1)
	{
		return _0024rSB() > _1.UnlockDay;
	}

	protected int _0024USB(int _1)
	{
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeLevelInfo(_1);
		if (configDataFaBaoChallengeLevelInfo == null)
		{
			return 0;
		}
		int num = 0;
		foreach (int battleAchievementId in ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataFaBaoChallengeLevelInfo.BattleSceneId).BattleAchievementIds)
		{
			if (m_compBattleBase._0024wJd(battleAchievementId))
			{
				num++;
			}
		}
		return num;
	}

	protected int _0024vSB()
	{
		int num = 0;
		foreach (FaBaoChallengeDifficultyInfo item in _0024lkb._0024sXe())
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
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
	}

	public void OnEvent(GameEvent _1)
	{
		switch (_1.m_eventId)
		{
		case GameEventIdDefine.OperationalActivityStarted:
			_0024SSB(((GameEventDefault)_1).m_p1);
			break;
		case GameEventIdDefine.OperationalActivityRemoved:
			_0024tSB(((GameEventDefault)_1).m_p1);
			break;
		}
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024Lkb;
	}

	public IEnumerable<BattleType> _0024Pkd()
	{
		yield return BattleType.BattleType_FaBaoChallenge;
	}

	private bool _0024uSD(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024qkd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $uSD
		return this._0024uSD(_1, out _1);
	}

	private IEnumerable<int> _0024USD(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Qkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $USD
		return this._0024USD(_1);
	}

	private BattleBase _0024vSD(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024rkd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vSD
		return this._0024vSD(_1, _1);
	}

	private void _0024VSD(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024Rkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $VSD
		this._0024VSD(_1);
	}

	private void _0024wSD(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024skd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wSD
		this._0024wSD(_1, out _1);
	}

	private BattleCamp _0024WSD(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Skd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $WSD
		return this._0024WSD(_1);
	}

	private bool _0024xSD(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024tkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xSD
		return this._0024xSD(_1);
	}

	private bool _0024XSD(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XSD
		return this._0024XSD(_1, _1, out _1);
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024ySD(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ySD
		this._0024ySD(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024YSD(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $YSD
		this._0024YSD(_1, ref _1, ref _1, _1);
	}

	private void _0024zSD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zSD
		this._0024zSD(_1, _1, ref _1, ref _1);
	}

	private void _0024ZSD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ZSD
		this._0024ZSD(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024atD(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024wkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $atD
		return this._0024atD(_1);
	}

	private IEnumerable<BattleType> _0024AtD()
	{
		yield return BattleType.BattleType_FaBaoChallenge;
	}

	IEnumerable<BattleType> ICustomizedFaBaoProviderForBattle._0024aKd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $AtD
		return this._0024AtD();
	}

	private bool _0024btD(BattleType _1)
	{
		if (_1 == BattleType.BattleType_FaBaoChallenge)
		{
			return true;
		}
		return false;
	}

	bool ICustomizedFaBaoProviderForBattle._0024AKd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $btD
		return this._0024btD(_1);
	}

	private void _0024BtD(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		if (_1 != BattleType.BattleType_FaBaoChallenge)
		{
			return;
		}
		PlayerTeamBattleFormationInfo.FaBaoItem faBaoItem = _0024VSB();
		if (faBaoItem != null)
		{
			_1.m_fabaoItems.Add(faBaoItem);
			ConfigDataFaBaoChallengeActivityInfo configDataFaBaoChallengeActivityInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeActivityInfo(_0024sSB());
			if (configDataFaBaoChallengeActivityInfo != null)
			{
				_1.m_fabaoRuleId = configDataFaBaoChallengeActivityInfo.RuleId;
			}
		}
	}

	void ICustomizedFaBaoProviderForBattle._0024bKd(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $BtD
		this._0024BtD(_1, _1);
	}

	private bool _0024ctD(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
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
			PlayerTeamBattleFormationInfo.FaBaoItem faBaoItem2 = _0024VSB();
			if (faBaoItem2 == null || !faBaoItem.m_faBaoInstanceInfo.Equals(faBaoItem2.m_faBaoInstanceInfo))
			{
				_1 = 14734;
				return false;
			}
			int num = 0;
			ConfigDataFaBaoChallengeActivityInfo configDataFaBaoChallengeActivityInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeActivityInfo(_0024sSB());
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

	bool ICustomizedFaBaoProviderForBattle._0024BKd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ctD
		return this._0024ctD(_1, _1, out _1);
	}

	private PlayerTeamBattleFormationInfo.FaBaoItem _0024VSB()
	{
		int num = m_compBattleBase._0024IJd(0);
		int num2 = m_compBattleBase._0024IJd(1);
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = _0024RSB(num, num2);
		if (configDataFaBaoChallengeLevelInfo == null)
		{
			return null;
		}
		FaBaoInstanceInfo faBaoInstanceInfo = new FaBaoInstanceInfo(configDataFaBaoChallengeLevelInfo.FaBaoId);
		int level = _0024lkb._0024vXe(num);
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
