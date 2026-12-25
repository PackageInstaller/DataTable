using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompFaBaoChallengeBase : GamePlayerCompBase, IGamePlayerCompFaBaoChallengeBase, IGamePlayerComp, IGamePlayerFaBaoChallengeBase, IGameEventPipeListener, ICustomizedProviderForBattle, ICustomizedFaBaoProviderForBattle
{
	private IFaBaoChallengeDataContainerBase _0024IKb;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IOperateLog m_operateLog;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerConditionBase m_compConditionBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipe;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	private static readonly List<GameEventIdDefine> _0024jKb = new List<GameEventIdDefine>
	{
		GameEventIdDefine.OperationalActivityAdded,
		GameEventIdDefine.OperationalActivityRemoved
	};

	protected GamePlayerCompFaBaoChallengeBase(IGamePlayerCompOwner p1)
		: base(p1)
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
		_0024IKb = _0024NrB()._0024NRd();
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compConditionBase = _0024NrB()._0024aQD<IGamePlayerCompConditionBase>("Condition");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compMissionBase = _0024NrB()._0024aQD<IGamePlayerCompMissionBase>("Mission");
		m_compEventPipe = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		m_compEventPipe._0024RtD(this);
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		_0024bTB(_0024ATB());
		m_compBattleBase._0024Kld(this);
		m_compBattleBase._0024Mld(this);
		return true;
	}

	public bool _0024tTD(int p1, int p2, out int p3)
	{
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = _0024aTB(p1, p2);
		if (configDataFaBaoChallengeLevelInfo == null)
		{
			p3 = 14730;
			return false;
		}
		int num = _0024IKb._0024jze(p1);
		if (p2 > num + 1)
		{
			p3 = 14731;
			return false;
		}
		if (!_0024CTB(configDataFaBaoChallengeLevelInfo))
		{
			p3 = 14732;
			return false;
		}
		p3 = 0;
		return true;
	}

	public void _0024TTD(int p1, int p2)
	{
		m_compBattleBase._0024LKd(BattleType.BattleType_FaBaoChallenge, p1, p2);
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = _0024aTB(p1, p2);
		m_operateLog.OutputFightOperateLog(configDataFaBaoChallengeLevelInfo.BattleSceneId, BattleType.BattleType_FaBaoChallenge, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	public void _0024uTD(int p1, int p2, List<int> p3, List<int> p4)
	{
		FaBaoChallengeDifficultyInfo faBaoChallengeDifficultyInfo = _0024IKb._0024Hze(p1);
		bool flag = p2 > faBaoChallengeDifficultyInfo.HighestNumber;
		_0024ytB(p1, p2);
		if (p3 != null)
		{
			foreach (int item in p3)
			{
				_0024ztB(item);
			}
		}
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = _0024aTB(p1, p2);
		string text = $"{p1}_{p2}";
		int num = (flag ? configDataFaBaoChallengeLevelInfo.FirstEnergySuccess : configDataFaBaoChallengeLevelInfo.EnergySuccess);
		if (num > 0)
		{
			m_compBasicCtxBase._0024DkD(-num, GameFunctionType.GameFunctionType_FaBaoChallenge, p3: true, text);
		}
		int num2 = (flag ? configDataFaBaoChallengeLevelInfo.FirstPlayerExp : configDataFaBaoChallengeLevelInfo.PlayerExp);
		if (num2 > 0)
		{
			m_compBasicCtxBase._0024dkD(num2, GameFunctionType.GameFunctionType_FaBaoChallenge, text);
		}
		int num3 = (flag ? configDataFaBaoChallengeLevelInfo.FirstCharacterExpReward : configDataFaBaoChallengeLevelInfo.CharacterExpReward);
		if (num3 > 0 && p4 != null && p4.Count > 0)
		{
			foreach (int item2 in p4)
			{
				m_compCharacterBase._0024unD(item2, num3, GameFunctionType.GameFunctionType_FaBaoChallenge);
			}
		}
		_0024YtB(p1, p2, p3);
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.FaBaoChallengeBattleFinished));
	}

	public int _0024UTD(int p1)
	{
		List<int> list = _0024cTB();
		if (list.Count == 0)
		{
			return 0;
		}
		if (p1 != 0 && !list.Contains(p1))
		{
			return 0;
		}
		int num = 0;
		if (p1 == 0)
		{
			foreach (int item in list)
			{
				num += _0024dTB(item);
			}
		}
		else
		{
			num = _0024dTB(p1);
		}
		return num;
	}

	public FaBaoChallengeDifficultyInfo _0024vTD(int p1)
	{
		return _0024IKb._0024Hze(p1);
	}

	public bool _0024VTD(int p1)
	{
		if (!_0024cTB().Contains(p1))
		{
			return false;
		}
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeLevelInfo(p1);
		return _0024IKb._0024jze(configDataFaBaoChallengeLevelInfo.LevelDifficulty) >= configDataFaBaoChallengeLevelInfo.LevelNumber;
	}

	protected void _0024ytB(int p1, int p2)
	{
		FaBaoChallengeDifficultyInfo faBaoChallengeDifficultyInfo = _0024IKb._0024Hze(p1);
		if (p2 > faBaoChallengeDifficultyInfo.HighestNumber)
		{
			_0024IKb._0024Jze(p1, p2);
		}
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = _0024aTB(p1, p2);
		int val = _0024DTB();
		val = Math.Max(val, configDataFaBaoChallengeLevelInfo.FaBaoLevel);
		foreach (FaBaoChallengeDifficultyInfo item in _0024IKb._0024hze())
		{
			if (item.FaBaoLevel < val)
			{
				_0024IKb._0024Kze(item.LevelDifficulty, val);
			}
		}
	}

	protected void _0024YtB(int p1, int p2, List<int> p3)
	{
		int battleSceneId = _0024aTB(p1, p2).BattleSceneId;
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(battleSceneId);
		List<int> list = new List<int>();
		for (int i = 0; i < configDataBattleSceneInfo.BattleAchievementIds.Count; i++)
		{
			if (p3.Contains(configDataBattleSceneInfo.BattleAchievementIds.get_Item(i)))
			{
				list.Add(i);
			}
		}
		foreach (FaBaoChallengeDifficultyInfo item in _0024IKb._0024hze())
		{
			if (item.LevelDifficulty >= p1)
			{
				continue;
			}
			_0024ytB(item.LevelDifficulty, p2);
			ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = _0024aTB(item.LevelDifficulty, p2);
			configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataFaBaoChallengeLevelInfo.BattleSceneId);
			foreach (int item2 in list)
			{
				if (item2 < configDataBattleSceneInfo.BattleAchievementIds.Count)
				{
					_0024ztB(configDataBattleSceneInfo.BattleAchievementIds.get_Item(item2));
				}
			}
		}
	}

	protected void _0024ztB(int p1)
	{
		if (!m_compBattleBase._0024yKd(p1))
		{
			m_compBattleBase._0024YKd(p1);
			m_operateLog.OutputAchievementOperateLog(AchievementType.AchievementType_FaBaoChallenge, p1);
		}
	}

	public int _0024ZtB()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024XZD(_0024ATB());
		if (iLBOperationalActivityBase == null)
		{
			return 0;
		}
		DateTime p = iLBOperationalActivityBase._0024Gke();
		p = UnnaturalTimeCalculator._0024bNb(p);
		DateTime dateTime = UnnaturalTimeCalculator._0024bNb(m_compBasicCtxBase._0024PUd());
		if (dateTime < p)
		{
			return 0;
		}
		return (int)(dateTime - p).TotalDays + 1;
	}

	protected ConfigDataFaBaoChallengeLevelInfo _0024aTB(int p1, int p2)
	{
		foreach (int item in _0024cTB())
		{
			ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeLevelInfo(item);
			if (configDataFaBaoChallengeLevelInfo.LevelDifficulty == p1 && configDataFaBaoChallengeLevelInfo.LevelNumber == p2)
			{
				return configDataFaBaoChallengeLevelInfo;
			}
		}
		return null;
	}

	private int _0024ATB()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024zZD(OperationalActivityType.OperationalActivityType_FaBaoChallenge);
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024ike(m_compBasicCtxBase._0024PUd()))
		{
			return iLBOperationalActivityBase._0024eke();
		}
		return 0;
	}

	private void _0024bTB(int p1)
	{
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(p1);
		if (configDataOperationalActivityInfo == null || configDataOperationalActivityInfo.ActivityType != OperationalActivityType.OperationalActivityType_FaBaoChallenge)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in _0024cTB(p1))
		{
			ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeLevelInfo(item);
			hashSet.Add(configDataFaBaoChallengeLevelInfo.LevelDifficulty);
		}
		foreach (int item2 in hashSet)
		{
			if (_0024IKb._0024Hze(item2) == null)
			{
				FaBaoChallengeDifficultyInfo faBaoChallengeDifficultyInfo = new FaBaoChallengeDifficultyInfo();
				faBaoChallengeDifficultyInfo.LevelDifficulty = item2;
				faBaoChallengeDifficultyInfo.HighestNumber = 0;
				faBaoChallengeDifficultyInfo.FaBaoLevel = 1;
				_0024IKb._0024ize(faBaoChallengeDifficultyInfo);
			}
		}
	}

	private void _0024BTB(int p1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(p1).ActivityType != OperationalActivityType.OperationalActivityType_FaBaoChallenge)
		{
			return;
		}
		_0024IKb._0024Ize();
		ConfigDataFaBaoChallengeActivityInfo configDataFaBaoChallengeActivityInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeActivityInfo(p1);
		if (configDataFaBaoChallengeActivityInfo == null)
		{
			return;
		}
		foreach (int missionId in configDataFaBaoChallengeActivityInfo.MissionIds)
		{
			m_compMissionBase._0024jIe(missionId);
		}
		foreach (int levelId in configDataFaBaoChallengeActivityInfo.LevelIds)
		{
			ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeLevelInfo(levelId);
			m_compBattleBase._0024ZKd(configDataFaBaoChallengeLevelInfo.BattleSceneId, p2: false);
		}
	}

	protected List<int> _0024cTB(int p1 = 0)
	{
		if (p1 == 0)
		{
			p1 = _0024ATB();
		}
		ConfigDataFaBaoChallengeActivityInfo configDataFaBaoChallengeActivityInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeActivityInfo(p1);
		if (configDataFaBaoChallengeActivityInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return configDataFaBaoChallengeActivityInfo.LevelIds;
	}

	protected bool _0024CTB(ConfigDataFaBaoChallengeLevelInfo p1)
	{
		return _0024ZtB() > p1.UnlockDay;
	}

	protected int _0024dTB(int p1)
	{
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeLevelInfo(p1);
		if (configDataFaBaoChallengeLevelInfo == null)
		{
			return 0;
		}
		int num = 0;
		foreach (int battleAchievementId in ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataFaBaoChallengeLevelInfo.BattleSceneId).BattleAchievementIds)
		{
			if (m_compBattleBase._0024yKd(battleAchievementId))
			{
				num++;
			}
		}
		return num;
	}

	protected int _0024DTB()
	{
		int num = 0;
		foreach (FaBaoChallengeDifficultyInfo item in _0024IKb._0024hze())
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
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public void OnEvent(GameEvent p1)
	{
		switch (p1.m_eventId)
		{
		case GameEventIdDefine.OperationalActivityStarted:
			_0024bTB(((GameEventDefault)p1).m_p1);
			break;
		case GameEventIdDefine.OperationalActivityRemoved:
			_0024BTB(((GameEventDefault)p1).m_p1);
			break;
		}
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024jKb;
	}

	public IEnumerable<BattleType> _0024Rld()
	{
		yield return BattleType.BattleType_FaBaoChallenge;
	}

	private bool _0024wTD(BattleType p1, out int p2)
	{
		p2 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024sld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wTD
		return this._0024wTD(p1, out p2);
	}

	private IEnumerable<int> _0024WTD(BattleType p1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Sld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $WTD
		return this._0024WTD(p1);
	}

	private BattleBase _0024xTD(BattleType p1, IPropertiesCalculaterPool p2)
	{
		return new Battle4SinglePlayer(p2);
	}

	BattleBase ICustomizedProviderForBattle._0024tld(BattleType p1, IPropertiesCalculaterPool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xTD
		return this._0024xTD(p1, p2);
	}

	private void _0024XTD(BattleType p1)
	{
	}

	void ICustomizedProviderForBattle._0024Tld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XTD
		this._0024XTD(p1);
	}

	private void _0024yTD(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	void ICustomizedProviderForBattle._0024uld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yTD
		this._0024yTD(p1, out p2);
	}

	private BattleCamp _0024YTD(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Uld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $YTD
		return this._0024YTD(p1);
	}

	private bool _0024zTD(BattleType p1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024vld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zTD
		return this._0024zTD(p1);
	}

	private bool _0024ZTD(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ZTD
		return this._0024ZTD(p1, p2, out p3);
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	private void _0024auD(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
	}

	void ICustomizedProviderForBattle._0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $auD
		this._0024auD(p1, ref p2, ref p3, ref p4, ref p5);
	}

	private void _0024AuD(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
	}

	void ICustomizedProviderForBattle._0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $AuD
		this._0024AuD(p1, ref p2, ref p3, p4);
	}

	private void _0024buD(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
	}

	void ICustomizedProviderForBattle._0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $buD
		this._0024buD(p1, p2, ref p3, ref p4);
	}

	private void _0024BuD(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
	}

	void ICustomizedProviderForBattle._0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $BuD
		this._0024BuD(p1, p2, ref p3, ref p4);
	}

	private IEnumerable<int> _0024cuD(BattleType p1)
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024yld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cuD
		return this._0024cuD(p1);
	}

	private IEnumerable<BattleType> _0024CuD()
	{
		yield return BattleType.BattleType_FaBaoChallenge;
	}

	IEnumerable<BattleType> ICustomizedFaBaoProviderForBattle._0024cLd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $CuD
		return this._0024CuD();
	}

	private bool _0024duD(BattleType p1)
	{
		if (p1 == BattleType.BattleType_FaBaoChallenge)
		{
			return true;
		}
		return false;
	}

	bool ICustomizedFaBaoProviderForBattle._0024CLd(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $duD
		return this._0024duD(p1);
	}

	private void _0024DuD(BattleType p1, PlayerTeamBattleFormationInfo p2)
	{
		if (p1 != BattleType.BattleType_FaBaoChallenge)
		{
			return;
		}
		PlayerTeamBattleFormationInfo.FaBaoItem faBaoItem = _0024eTB();
		if (faBaoItem != null)
		{
			p2.m_fabaoItems.Add(faBaoItem);
			ConfigDataFaBaoChallengeActivityInfo configDataFaBaoChallengeActivityInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeActivityInfo(_0024ATB());
			if (configDataFaBaoChallengeActivityInfo != null)
			{
				p2.m_fabaoRuleId = configDataFaBaoChallengeActivityInfo.RuleId;
			}
		}
	}

	void ICustomizedFaBaoProviderForBattle._0024dLd(BattleType p1, PlayerTeamBattleFormationInfo p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DuD
		this._0024DuD(p1, p2);
	}

	private bool _0024euD(BattleType p1, PlayerTeamBattleFormationInfo p2, out int p3)
	{
		p3 = 0;
		if (p1 == BattleType.BattleType_FaBaoChallenge)
		{
			if (p2.m_fabaoItems.Count != 1)
			{
				p3 = 14734;
				return false;
			}
			PlayerTeamBattleFormationInfo.FaBaoItem faBaoItem = p2.m_fabaoItems.get_Item(0);
			if (faBaoItem.m_faBaoInstanceInfo == null)
			{
				p3 = 14734;
				return false;
			}
			PlayerTeamBattleFormationInfo.FaBaoItem faBaoItem2 = _0024eTB();
			if (faBaoItem2 == null || !faBaoItem.m_faBaoInstanceInfo.Equals(faBaoItem2.m_faBaoInstanceInfo))
			{
				p3 = 14734;
				return false;
			}
			int num = 0;
			ConfigDataFaBaoChallengeActivityInfo configDataFaBaoChallengeActivityInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeActivityInfo(_0024ATB());
			if (configDataFaBaoChallengeActivityInfo != null)
			{
				num = configDataFaBaoChallengeActivityInfo.RuleId;
			}
			if (num != p2.m_fabaoRuleId)
			{
				p3 = 14734;
				return false;
			}
			if (p2.m_fabaoCarryId != 0)
			{
				p3 = 13037;
				return false;
			}
		}
		return true;
	}

	bool ICustomizedFaBaoProviderForBattle._0024DLd(BattleType p1, PlayerTeamBattleFormationInfo p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $euD
		return this._0024euD(p1, p2, out p3);
	}

	private PlayerTeamBattleFormationInfo.FaBaoItem _0024eTB()
	{
		int p = m_compBattleBase._0024KKd(0);
		int p2 = m_compBattleBase._0024KKd(1);
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = _0024aTB(p, p2);
		if (configDataFaBaoChallengeLevelInfo == null)
		{
			return null;
		}
		FaBaoInstanceInfo faBaoInstanceInfo = new FaBaoInstanceInfo(configDataFaBaoChallengeLevelInfo.FaBaoId);
		int level = _0024IKb._0024kze(p);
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
