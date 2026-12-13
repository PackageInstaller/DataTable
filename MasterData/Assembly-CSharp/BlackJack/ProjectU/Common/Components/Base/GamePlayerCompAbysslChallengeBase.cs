using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompAbysslChallengeBase : GamePlayerCompBase, IGamePlayerCompAbysslChallengeBase, IGamePlayerComp, IGamePlayerAbysslChallengeBase, IAbysslChallengeLevelEnvBase, ICustomizedProviderForBattle
{
	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IAbysslChallengeDataContainerBase m_dcBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompResourceBase m_compResourceBase;

	protected IGamePlayerCompEquipSeparatorBase m_compEquipSeparatorBase;

	protected IOperateLog m_operateLog;

	private IEnumerable<BattleType> _0024LAD()
	{
		return new List<BattleType>
		{
			BattleType.BattleType_AbysslChallenge,
			BattleType.BattleType_AbysslChallengeNewHard
		};
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024nFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LAD
		return this._0024LAD();
	}

	private bool _0024mAD(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024NFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mAD
		return this._0024mAD(_1, out _1);
	}

	private IEnumerable<int> _0024MAD(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024oFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MAD
		return this._0024MAD(_1);
	}

	private BattleBase _0024nAD(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024OFd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nAD
		return this._0024nAD(_1, _1);
	}

	private void _0024NAD(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024pFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NAD
		this._0024NAD(_1);
	}

	private void _0024oAD(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024PFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oAD
		this._0024oAD(_1, out _1);
	}

	private BattleCamp _0024OAD(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024qFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OAD
		return this._0024OAD(_1);
	}

	private bool _0024pAD(BattleType _1)
	{
		if (_1 == BattleType.BattleType_AbysslChallengeNewHard)
		{
			AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024vle();
			bool flag = _0024PJB();
			if ((abyssChallengeRoundInfo == null) | flag)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	bool ICustomizedProviderForBattle._0024QFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pAD
		return this._0024pAD(_1);
	}

	private bool _0024PAD(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		if (_1 == BattleType.BattleType_AbysslChallengeNewHard)
		{
			_1 = 0;
			if (_0024PJB())
			{
				return true;
			}
			AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024vle();
			if (abyssChallengeRoundInfo == null)
			{
				_1 = 15104;
				return false;
			}
			foreach (int charId in abyssChallengeRoundInfo.SecondFormationCharIds)
			{
				if (charId > 0)
				{
					IStaticActor staticActor = _0024SJB(charId);
					if (staticActor == null)
					{
						_1 = 15105;
						return false;
					}
					int num = _1.FindIndex((PlayerTeamBattleFormationInfo.Item item2) => item2.m_charIntanceInfo.m_charId == charId);
					if (num == -1)
					{
						_1 = 15105;
						return false;
					}
					PlayerTeamBattleFormationInfo.Item item = _1.get_Item(num);
					if (!staticActor._0024oGD().Equals(item.m_charIntanceInfo))
					{
						_1 = 15105;
						return false;
					}
				}
			}
			return true;
		}
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PAD
		return this._0024PAD(_1, _1, out _1);
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024qAD(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qAD
		this._0024qAD(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024QAD(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QAD
		this._0024QAD(_1, ref _1, ref _1, _1);
	}

	private void _0024rAD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		if (_1 != BattleType.BattleType_AbysslChallengeNewHard)
		{
			return;
		}
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024vle();
		if (abyssChallengeRoundInfo == null)
		{
			return;
		}
		ConfigDataAbysslChallengeBattlePosEffectInfo configDataAbysslChallengeBattlePosEffectInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeBattlePosEffectInfo(abyssChallengeRoundInfo._0024Zdb().SecondHalfPosEffectId);
		if (configDataAbysslChallengeBattlePosEffectInfo == null || _0024PJB())
		{
			return;
		}
		for (int i = 0; i < abyssChallengeRoundInfo.SecondPosEffects.Count && i < abyssChallengeRoundInfo.SecondFormationCharIds.Count; i++)
		{
			AbyssChallengePosEffectInfo abyssChallengePosEffectInfo = abyssChallengeRoundInfo.SecondPosEffects.get_Item(i);
			int num = abyssChallengeRoundInfo.SecondFormationCharIds.get_Item(i);
			IStaticActor staticActor = _0024SJB(num);
			if (staticActor != null)
			{
				int num2 = 0;
				if (abyssChallengePosEffectInfo.Sign == staticActor._0024gbC())
				{
					num2++;
				}
				if (abyssChallengePosEffectInfo.Career == staticActor._0024ibC())
				{
					num2++;
				}
				int num3 = 0;
				switch (num2)
				{
				case 1:
					num3 = configDataAbysslChallengeBattlePosEffectInfo.BufId1;
					break;
				case 2:
					num3 = configDataAbysslChallengeBattlePosEffectInfo.BufId2;
					break;
				}
				if (num3 > 0)
				{
					ParticularBufInfo item = new ParticularBufInfo
					{
						BufId = num3,
						BufSrcType = BufSrcType.AbysslChallengeNewHard,
						CharId = num
					};
					_1.Add(item);
				}
			}
		}
	}

	void ICustomizedProviderForBattle._0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rAD
		this._0024rAD(_1, _1, ref _1, ref _1);
	}

	private void _0024RAD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		switch (_1)
		{
		case BattleType.BattleType_AbysslChallenge:
		{
			int num = m_compBattleBase._0024Gfd(0);
			IAbysslChallengeLevelBase abysslChallengeLevelBase = _0024tAD<IAbysslChallengeLevelBase>(num);
			if (abysslChallengeLevelBase != null)
			{
				_0024kJB(abysslChallengeLevelBase._0024sEE(), _1, _1);
			}
			break;
		}
		case BattleType.BattleType_AbysslChallengeNewHard:
		{
			AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024vle();
			if (abyssChallengeRoundInfo == null)
			{
				break;
			}
			if (_0024PJB())
			{
				foreach (int firstRandomEffectId in abyssChallengeRoundInfo.FirstRandomEffectIds)
				{
					if (abyssChallengeRoundInfo.FirstHalfRandomEffects.TryGetValue(firstRandomEffectId, out var value) && value > 0 && !_1.Contains(value))
					{
						_1.Add(value);
					}
				}
				break;
			}
			{
				foreach (int item in _0024HbD())
				{
					if (!_1.Contains(item) && item > 0)
					{
						_1.Add(item);
					}
				}
				break;
			}
		}
		}
	}

	void ICustomizedProviderForBattle._0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $RAD
		this._0024RAD(_1, _1, ref _1, ref _1);
	}

	private void _0024kJB(IEnumerable<int> _1, List<int> _1, List<int> _1)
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

	private IEnumerable<int> _0024sAD(BattleType _1)
	{
		if (_1 == BattleType.BattleType_AbysslChallenge)
		{
			int[] array = m_compBattleBase._0024hfd();
			if (array.Length < 1)
			{
				return EnumerableEmptyRefs.EmptyInts;
			}
			int num = array[0];
			IAbysslChallengeLevelBase abysslChallengeLevelBase = _0024tAD<IAbysslChallengeLevelBase>(num);
			if (abysslChallengeLevelBase == null)
			{
				return EnumerableEmptyRefs.EmptyInts;
			}
			return _0024KJB(abysslChallengeLevelBase._0024sEE());
		}
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024TFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sAD
		return this._0024sAD(_1);
	}

	private IEnumerable<int> _0024KJB(IEnumerable<int> _1)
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

	protected GamePlayerCompAbysslChallengeBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "AbysslChallenge";
	}

	public override void _0024Vrd()
	{
		base._0024Vrd();
		if (m_compBasicCtxBase != null)
		{
			m_compBasicCtxBase.EventOnDailyRefresh -= () =>
			{
				if (m_compFuncOpenBase._0024LpD(GameFunctionType.GameFunctionType_AbysslChallenge))
				{
					int num = ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeInfo().FirstOrDefault().Value.SweepAddNum + m_compResourceBase._0024JuD(MonthCardEffectType.MonthCardEffectType_AbyssChallengeSweepDailyRecoverTimes);
					_0024vAD(num);
				}
			};
		}
		if (m_compFuncOpenBase != null)
		{
			m_compFuncOpenBase.EventGameFuncOpen -= (GameFunctionType gameFunctionType) =>
			{
				if (gameFunctionType == GameFunctionType.GameFunctionType_AbysslChallenge)
				{
					int sweepInitialNum = ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeInfo().FirstOrDefault().Value.SweepInitialNum;
					_0024vAD(sweepInitialNum);
				}
			};
		}
		if (m_compResourceBase == null)
		{
			return;
		}
		m_compResourceBase.MonthCardValidEvent -= (int num2, bool flag) =>
		{
			if (!flag)
			{
				int num = m_compResourceBase._0024AEe(MonthCardEffectType.MonthCardEffectType_AbyssChallengeSweepDailyRecoverTimes, num2);
				if (num != 0)
				{
					_0024vAD(num, _1: true);
				}
			}
		};
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024kPB()._0024WLd();
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compBattleBase = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_compConditionBase = _0024kPB()._0024ikD<IGamePlayerCompConditionBase>("Condition");
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compEquipSeparatorBase = _0024kPB()._0024ikD<IGamePlayerCompEquipSeparatorBase>("EquipSeparator");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		m_compResourceBase = _0024kPB()._0024ikD<IGamePlayerCompResourceBase>("Resource");
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			if (m_compFuncOpenBase._0024LpD(GameFunctionType.GameFunctionType_AbysslChallenge))
			{
				int num = ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeInfo().FirstOrDefault().Value.SweepAddNum + m_compResourceBase._0024JuD(MonthCardEffectType.MonthCardEffectType_AbyssChallengeSweepDailyRecoverTimes);
				_0024vAD(num);
			}
		};
		m_compFuncOpenBase.EventGameFuncOpen += (GameFunctionType gameFunctionType) =>
		{
			if (gameFunctionType == GameFunctionType.GameFunctionType_AbysslChallenge)
			{
				int sweepInitialNum = ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeInfo().FirstOrDefault().Value.SweepInitialNum;
				_0024vAD(sweepInitialNum);
			}
		};
		m_compResourceBase.MonthCardValidEvent += (int num2, bool flag) =>
		{
			if (!flag)
			{
				int num = m_compResourceBase._0024AEe(MonthCardEffectType.MonthCardEffectType_AbyssChallengeSweepDailyRecoverTimes, num2);
				if (num != 0)
				{
					_0024vAD(num, _1: true);
				}
			}
		};
		_0024lJB((AbysslChallengeLevelBase abysslChallengeLevelBase) =>
		{
			abysslChallengeLevelBase._0024VPc(this);
		});
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_compBattleBase._0024gFd(this);
		return true;
	}

	public override bool _0024GQd()
	{
		if (!base._0024GQd())
		{
			return false;
		}
		return true;
	}

	public override void _0024ZPd(uint _1)
	{
		base._0024ZPd(_1);
		_0024LJB();
	}

	public bool _0024SAD()
	{
		return ConfigDataAbysslChallengeInfo.Default.IsNewHard();
	}

	public T _0024tAD<T>(int _1) where T : IAbysslChallengeLevelBase
	{
		return m_dcBase._0024tle<T>(_1);
	}

	public IEnumerable<T> _0024TAD<T>() where T : IAbysslChallengeLevelBase
	{
		return m_dcBase._0024Tle<T>();
	}

	public int _0024uAD()
	{
		return ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeInfo().FirstOrDefault().Value.SweepLimitNum + m_compResourceBase._0024JuD(MonthCardEffectType.MonthCardEffectType_AbyssChallengeSweepMaxTimes);
	}

	public int _0024UAD()
	{
		return m_dcBase._0024ule();
	}

	public void _0024vAD(int _1, bool _1 = false)
	{
		int num = _0024UAD();
		if (_1 > 0)
		{
			int num2 = _0024uAD();
			if (!_1 && _1 + num > num2)
			{
				_0024lPB("AddSweepAvailableCount ExceedLimit, limitCount={0} addValue={1} old={2}", num2, _1, num);
				_1 = num2 - num;
				if (_1 <= 0)
				{
					return;
				}
			}
		}
		int num3 = _1 + num;
		m_dcBase._0024Ule(num3);
		_0024lPB("AddSweepAvailableCount, old={0} addValue={1} new={2} canExceedLimit={3}", num, _1, num3, _1);
	}

	public bool _0024VAD(int _1, int _1, out int _1)
	{
		_1 = 0;
		AbysslChallengeLevelBase abysslChallengeLevelBase = _0024tAD<AbysslChallengeLevelBase>(_1);
		if (abysslChallengeLevelBase == null || _1 < 0)
		{
			_1 = 4002;
			return false;
		}
		abysslChallengeLevelBase._0024xPc(_1);
		return true;
	}

	public void _0024wAD()
	{
		_0024lJB((AbysslChallengeLevelBase abysslChallengeLevelBase) =>
		{
			abysslChallengeLevelBase._0024IEE();
		});
	}

	public bool _0024WAD(List<int> _1, out int _1)
	{
		_1 = 0;
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024vle();
		if (abyssChallengeRoundInfo == null)
		{
			_1 = 15104;
			return false;
		}
		ConfigDataAbysslChallengeBattlePoolInfo configDataAbysslChallengeBattlePoolInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeBattlePoolInfo(abyssChallengeRoundInfo.FirstBattlePoolId);
		if (configDataAbysslChallengeBattlePoolInfo == null)
		{
			_1 = 3101;
			return false;
		}
		List<int> list = new List<int>();
		foreach (int item in _1)
		{
			if (configDataAbysslChallengeBattlePoolInfo.BattleAchIds.Contains(item))
			{
				list.Add(item);
			}
		}
		m_dcBase._0024Xle(list);
		return true;
	}

	public bool _0024xAD(int _1, out int _1)
	{
		_1 = 0;
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024vle();
		if (abyssChallengeRoundInfo == null)
		{
			_1 = 15104;
			return false;
		}
		if (_1 > m_dcBase._0024Zle())
		{
			List<CharSimpleInfo> list = new List<CharSimpleInfo>();
			List<PlayerTeamBattleFormationInfo.ReInforceItem> list2 = new List<PlayerTeamBattleFormationInfo.ReInforceItem>();
			if (abyssChallengeRoundInfo.SecondCompetedInfo != null)
			{
				list.AddRange(abyssChallengeRoundInfo.SecondCompetedInfo.CharSimpleInfos);
				list2.AddRange(abyssChallengeRoundInfo.SecondCompetedInfo.ReInforceSkills);
			}
			m_dcBase._0024aLe(_1, list, list2);
			_0024GbD();
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.AbysslChallengeNewTopDamage, abyssChallengeRoundInfo.Round, _1, abyssChallengeRoundInfo.RankTypeP1);
			m_compEventPipeBase._0024AnD(gameEventDefault);
		}
		int num = _0024hbD(_1);
		m_dcBase._0024bLe(num, _1: false);
		return true;
	}

	public void _0024XAD(AbysslChallengeOpenLevelInfo _1)
	{
		_0024lJB((AbysslChallengeLevelBase abysslChallengeLevelBase) =>
		{
			abysslChallengeLevelBase._0024XPc(_1);
		});
	}

	public bool _0024yAD(int _1, out int _1)
	{
		_1 = 0;
		if (_0024UAD() + _1 > _0024uAD())
		{
			_1 = 12304;
			return false;
		}
		return true;
	}

	public bool _0024YAD(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataAbysslChallengeLevelInfo configDataAbysslChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeLevelInfo(_1);
		if (configDataAbysslChallengeLevelInfo == null)
		{
			_1 = -33;
			return false;
		}
		if (_0024SAD() && configDataAbysslChallengeLevelInfo.ChallengeType == AbysslChallengeType.AbysslChallengeType_Hard)
		{
			_1 = -33;
			return false;
		}
		IAbysslChallengeLevelBase abysslChallengeLevelBase = _0024tAD<IAbysslChallengeLevelBase>(_1);
		if (abysslChallengeLevelBase == null)
		{
			_1 = -33;
			return false;
		}
		if (!abysslChallengeLevelBase._0024tEE())
		{
			_1 = 12300;
			return false;
		}
		if (!m_compConditionBase._0024kkD(configDataAbysslChallengeLevelInfo.Conditions, out _1))
		{
			return false;
		}
		if (configDataAbysslChallengeLevelInfo.Energy > 0 && !m_compBasicCtxBase._0024bDD(configDataAbysslChallengeLevelInfo.Energy))
		{
			_1 = 2005;
			return false;
		}
		return true;
	}

	public void _0024zAD(int _1)
	{
		IAbysslChallengeLevelBase abysslChallengeLevelBase = _0024tAD<IAbysslChallengeLevelBase>(_1);
		m_compBattleBase._0024Hfd(BattleType.BattleType_AbysslChallenge, _1, abysslChallengeLevelBase._0024rEE().BattleSceneId);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_AbysslChallenge, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	public void _0024ZAD(int _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		bool flag = _1._0024Zeb(m_compBasicCtxBase._0024PeD());
		int num = _1._0024mEb(m_compBasicCtxBase._0024PeD());
		AbysslChallengeLevelBase abysslChallengeLevelBase = _0024tAD<AbysslChallengeLevelBase>(_1);
		ConfigDataAbysslChallengeLevelInfo configDataAbysslChallengeLevelInfo = abysslChallengeLevelBase._0024rEE();
		BattleStatisticsInfo battleStatisticsInfo = _1._0024lEb();
		if (flag)
		{
			if (num > abysslChallengeLevelBase._0024KEE())
			{
				IEnumerable<CharSimpleInfo> enumerable = _1._0024kEb(m_compBasicCtxBase._0024PeD()).Select((int num5, int num6) => m_compCharacterBase._0024ahD(num5)._0024OGD());
				List<PlayerTeamBattleFormationInfo.ReInforceItem> list = m_compBattleBase._0024fFd(_1);
				abysslChallengeLevelBase._0024vEE(num, enumerable, list);
				_0024lPB("OnAbysslChallengeBattleFinish::SetTopDamage, levelId={0} damage={1}", _1, num);
				int num2 = abysslChallengeLevelBase._0024jEE();
				if (num2 < num)
				{
					num2 = num;
				}
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.AbysslChallengeTopDamage, _1, num, num2);
				m_compEventPipeBase._0024AnD(gameEventDefault);
			}
			int num3 = num;
			if (abysslChallengeLevelBase._0024jEE() > num3)
			{
				num3 = abysslChallengeLevelBase._0024jEE();
			}
			int num4 = abysslChallengeLevelBase._0024qEE(num3);
			if (num4 > abysslChallengeLevelBase._0024pEE())
			{
				abysslChallengeLevelBase._0024WPc(num4);
			}
			if (configDataAbysslChallengeLevelInfo.PlayerExp > 0)
			{
				m_compBasicCtxBase._0024CeD(configDataAbysslChallengeLevelInfo.PlayerExp, GameFunctionType.GameFunctionType_AbysslChallenge, _1.ToString());
			}
			if (configDataAbysslChallengeLevelInfo.CharExp > 0)
			{
				foreach (int item in _1._0024kEb(m_compBasicCtxBase._0024PeD()))
				{
					m_compCharacterBase._0024chD(item, configDataAbysslChallengeLevelInfo.CharExp, GameFunctionType.GameFunctionType_AbysslChallenge);
				}
			}
			if (configDataAbysslChallengeLevelInfo.Energy > 0)
			{
				m_compBasicCtxBase._0024deD(-configDataAbysslChallengeLevelInfo.Energy, GameFunctionType.GameFunctionType_AbysslChallenge, _1: true, _1.ToString());
			}
			m_compBattleBase._0024aFd(BattleType.BattleType_AbysslChallenge, _1, battleStatisticsInfo);
		}
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.AbysslChallengeBattleFinish, _1));
		m_compBattleBase._0024nfd();
		Dictionary<string, object> dictionary = _1._0024BEb();
		string text;
		if (dictionary == null)
		{
			text = $"{{\"damage\":{num}}}";
		}
		else
		{
			dictionary.Add("damage", num);
			text = JsonConvert.SerializeObject(dictionary);
		}
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_AbysslChallenge, _1.m_controlTypes.get_Item(0), flag ? BattleResult.Win : BattleResult.Fail, _1, battleStatisticsInfo, abysslChallengeLevelBase._0024qEE(num), null, text);
	}

	public bool _0024abD(int _1, int _1, out int _1)
	{
		_1 = 0;
		IAbysslChallengeLevelBase abysslChallengeLevelBase = _0024tAD<IAbysslChallengeLevelBase>(_1);
		if (abysslChallengeLevelBase == null)
		{
			_1 = -33;
			return false;
		}
		if (_1 <= 0)
		{
			_1 = -33;
			return false;
		}
		ConfigDataAbysslChallengeLevelInfo configDataAbysslChallengeLevelInfo = abysslChallengeLevelBase._0024rEE();
		if (_0024SAD() && configDataAbysslChallengeLevelInfo.ChallengeType == AbysslChallengeType.AbysslChallengeType_Hard)
		{
			_1 = -33;
			return false;
		}
		if (!abysslChallengeLevelBase._0024SEE(out _1))
		{
			return false;
		}
		if (configDataAbysslChallengeLevelInfo.SweepEnergy > 0 && !m_compBasicCtxBase._0024bDD(configDataAbysslChallengeLevelInfo.SweepEnergy * _1))
		{
			_1 = 2005;
			return false;
		}
		return true;
	}

	public void _0024AbD(int _1, int _1)
	{
		IAbysslChallengeLevelBase abysslChallengeLevelBase = _0024tAD<IAbysslChallengeLevelBase>(_1);
		ConfigDataAbysslChallengeLevelInfo configDataAbysslChallengeLevelInfo = abysslChallengeLevelBase._0024rEE();
		if (configDataAbysslChallengeLevelInfo.SweepPlayerExp > 0)
		{
			m_compBasicCtxBase._0024CeD(configDataAbysslChallengeLevelInfo.SweepPlayerExp * _1, GameFunctionType.GameFunctionType_AbysslChallenge, _1.ToString());
		}
		if (configDataAbysslChallengeLevelInfo.SweepEnergy > 0)
		{
			m_compBasicCtxBase._0024deD(-configDataAbysslChallengeLevelInfo.SweepEnergy * _1, GameFunctionType.GameFunctionType_AbysslChallenge, _1: false, abysslChallengeLevelBase._0024iEE().ToString());
		}
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.AbysslChallengeSweepFinish, _1));
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_AbysslChallenge, BattleControlType.BattleControlType_Raid, BattleResult.Win);
	}

	public DateTime _0024bbD()
	{
		return m_compBasicCtxBase._0024Jpd();
	}

	public string _0024BbD()
	{
		return m_compBasicCtxBase._0024PeD();
	}

	private void _0024cbD(string _1, params object[] _1)
	{
		_0024lPB(_1, _1);
	}

	void IAbysslChallengeLevelEnvBase._0024nbD(string _1, params object[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cbD
		this._0024cbD(_1, _1);
	}

	private void _0024CbD(string _1, params object[] _1)
	{
		_0024mPB(_1, _1);
	}

	void IAbysslChallengeLevelEnvBase._0024NbD(string _1, params object[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $CbD
		this._0024CbD(_1, _1);
	}

	protected void _0024lJB<T>(Action<T> _1) where T : IAbysslChallengeLevelBase
	{
		foreach (T item in _0024TAD<T>())
		{
			_1(item);
		}
	}

	protected virtual void _0024dbD()
	{
		if (m_compFuncOpenBase._0024LpD(GameFunctionType.GameFunctionType_AbysslChallenge))
		{
			int num = ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeInfo().FirstOrDefault().Value.SweepAddNum + m_compResourceBase._0024JuD(MonthCardEffectType.MonthCardEffectType_AbyssChallengeSweepDailyRecoverTimes);
			_0024vAD(num);
		}
	}

	protected void _0024LJB()
	{
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024vle();
		if (abyssChallengeRoundInfo != null)
		{
			DateTime dateTime = m_compBasicCtxBase._0024Jpd();
			if (dateTime >= abyssChallengeRoundInfo.NextWeeklyRefreshTime)
			{
				_0024RJB();
				DateTime dateTime2 = UnnaturalTimeCalculator._0024tMb(dateTime, abyssChallengeRoundInfo.StartTime.DayOfWeek, abyssChallengeRoundInfo.StartTime.Hour);
				m_dcBase._0024dLe(dateTime2);
			}
		}
	}

	protected void _0024mJB(GameFunctionType _1)
	{
		if (_1 == GameFunctionType.GameFunctionType_AbysslChallenge)
		{
			int sweepInitialNum = ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeInfo().FirstOrDefault().Value.SweepInitialNum;
			_0024vAD(sweepInitialNum);
		}
	}

	protected void _0024MJB(int _1, bool _1)
	{
		if (!_1)
		{
			int num = m_compResourceBase._0024AEe(MonthCardEffectType.MonthCardEffectType_AbyssChallengeSweepDailyRecoverTimes, _1);
			if (num != 0)
			{
				_0024vAD(num, _1: true);
			}
		}
	}

	public void _0024DbD(AbyssChallengeRoundGlobalInfo _1)
	{
		_0024lPB("[NewHard] - SyncAbysslChallengeCurRoundInfo Round:{0}", _1?.Round ?? 0);
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024vle();
		if (abyssChallengeRoundInfo != null && _1 != null && abyssChallengeRoundInfo.Round == _1.Round)
		{
			if (abyssChallengeRoundInfo.NextWeeklyRefreshTime == DateTime.MinValue)
			{
				DateTime dateTime = UnnaturalTimeCalculator._0024tMb(m_compBasicCtxBase._0024Jpd(), abyssChallengeRoundInfo.StartTime.DayOfWeek, abyssChallengeRoundInfo.StartTime.Hour);
				m_dcBase._0024dLe(dateTime);
			}
			return;
		}
		int num = 0;
		if (abyssChallengeRoundInfo != null)
		{
			num = abyssChallengeRoundInfo.Round;
		}
		if (_1 == null)
		{
			m_dcBase._0024Vle(null);
			return;
		}
		AbyssChallengeRoundInfo roundInfo = new AbyssChallengeRoundInfo();
		roundInfo._0024Xdb(_1);
		roundInfo.SecondPosEffects.FindAll(delegate
		{
			roundInfo.SecondFormationCharIds.Add(0);
			return false;
		});
		m_dcBase._0024Vle(roundInfo);
		DateTime dateTime2 = UnnaturalTimeCalculator._0024tMb(m_compBasicCtxBase._0024Jpd(), roundInfo.StartTime.DayOfWeek, roundInfo.StartTime.Hour);
		m_dcBase._0024dLe(dateTime2);
		int num2 = m_dcBase._0024ALe();
		int num3 = num2;
		_0024lPB("[NewHard] - SyncAbysslChallengeCurRoundInfo Enter New Round:{0} oldRound:{1} oldSweepId:{2} newSweepId:{3}", roundInfo.Round, num, num2, num3);
	}

	public AbyssChallengeRoundInfo _0024ebD()
	{
		return m_dcBase._0024vle();
	}

	protected bool _0024nJB(int _1, out int _1)
	{
		_1 = 0;
		if (ConfigDataAbysslChallengeExtInfo.Default == null)
		{
			_1 = 3101;
			return false;
		}
		if (!_0024SAD())
		{
			_1 = 15101;
			return false;
		}
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024vle();
		if (abyssChallengeRoundInfo == null || abyssChallengeRoundInfo.Round != _1)
		{
			_1 = -33;
			return false;
		}
		if (abyssChallengeRoundInfo._0024zdb() == null || abyssChallengeRoundInfo._0024Zdb() == null)
		{
			_1 = 3101;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		if (dateTime < abyssChallengeRoundInfo.StartTime || dateTime > abyssChallengeRoundInfo.EndTime)
		{
			_1 = 15102;
			return false;
		}
		if (!m_compConditionBase._0024kkD(ConfigDataAbysslChallengeExtInfo.Default.NewHardOpenConds, out _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024EbD(int _1, bool _1, out int _1)
	{
		if (!_0024nJB(_1, out _1))
		{
			return false;
		}
		m_dcBase._0024vle();
		return true;
	}

	public bool _0024fbD(int _1, int _1, int _1, out int _1)
	{
		if (!_0024nJB(_1, out _1))
		{
			return false;
		}
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024vle();
		if (_1 < 0 || _1 >= abyssChallengeRoundInfo.SecondFormationCharIds.Count || _1 >= abyssChallengeRoundInfo.SecondPosEffects.Count)
		{
			_1 = -33;
		}
		if (abyssChallengeRoundInfo.SecondFormationCharIds.get_Item(_1) == _1)
		{
			_1 = 3101;
			return false;
		}
		if (_1 > 0 && _0024SJB(_1) == null)
		{
			_1 = 1026;
			return false;
		}
		return true;
	}

	protected void _0024NJB(int _1, int _1)
	{
		m_dcBase._0024zle(_1, _1);
	}

	public int _0024FbD()
	{
		return m_dcBase._0024vle()?.Round ?? 0;
	}

	public int _0024gbD(bool _1)
	{
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024vle();
		if (abyssChallengeRoundInfo == null)
		{
			return 0;
		}
		int result = abyssChallengeRoundInfo.SecondBattleSceneId;
		if (_1)
		{
			result = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeBattlePoolInfo(abyssChallengeRoundInfo.FirstBattlePoolId)?.BattleSceneId ?? 0;
		}
		return result;
	}

	protected void _0024oJB(int _1, bool _1)
	{
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024vle();
		if (abyssChallengeRoundInfo != null)
		{
			int num = _0024gbD(_1);
			m_compBattleBase._0024Hfd(BattleType.BattleType_AbysslChallengeNewHard, _1, num, _1 ? 1 : 0);
			string text = $"{{\"round\":{abyssChallengeRoundInfo.Round}}}";
			m_operateLog.OutputFightOperateLog(num, BattleType.BattleType_AbysslChallengeNewHard, BattleControlType.BattleControlType_Mone, BattleResult.Start, null, null, null, null, text);
		}
	}

	protected int _0024OJB()
	{
		return m_compBattleBase._0024Gfd(0);
	}

	protected int _0024pJB()
	{
		return m_compBattleBase._0024Gfd(1);
	}

	protected bool _0024PJB()
	{
		return m_compBattleBase._0024Gfd(2) == 1;
	}

	protected void _0024qJB(BattleRecord _1, BattleResultStatInfo _1)
	{
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024vle();
		if (abyssChallengeRoundInfo == null)
		{
			return;
		}
		bool flag = _0024PJB();
		bool flag2 = _1._0024Zeb(m_compBasicCtxBase._0024PeD());
		int num = 0;
		if (flag2)
		{
			if (flag)
			{
				IEnumerable<CharSimpleInfo> enumerable = _1._0024kEb(m_compBasicCtxBase._0024PeD()).Select((int num4, int num5) => _0024SJB(num4)._0024OGD());
				m_dcBase._0024Yle(enumerable);
				m_dcBase._0024Xle(_1.m_completedAchievementIds);
				m_dcBase._0024Wle();
			}
			else
			{
				num = _1._0024mEb(m_compBasicCtxBase._0024PeD());
				if (num > m_dcBase._0024Zle())
				{
					IEnumerable<CharSimpleInfo> enumerable2 = _1._0024kEb(m_compBasicCtxBase._0024PeD()).Select((int num4, int num5) => _0024SJB(num4)._0024OGD());
					List<PlayerTeamBattleFormationInfo.ReInforceItem> list = m_compBattleBase._0024fFd(_1);
					m_dcBase._0024aLe(num, enumerable2, list);
					_0024GbD();
					GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.AbysslChallengeNewTopDamage, abyssChallengeRoundInfo.Round, num, abyssChallengeRoundInfo.RankTypeP1);
					m_compEventPipeBase._0024AnD(gameEventDefault);
				}
				int num2 = _0024hbD(num);
				m_dcBase._0024bLe(num2, _1: false);
			}
			m_compBattleBase._0024aFd(BattleType.BattleType_AbysslChallengeNewHard, _1, _1._0024lEb());
		}
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.AbysslChallengeNewBattleFinish, abyssChallengeRoundInfo.Round, flag ? 1 : 0));
		int num3 = _0024gbD(flag);
		Dictionary<string, object> dictionary = _1._0024BEb();
		if (dictionary == null)
		{
			dictionary = new Dictionary<string, object>();
		}
		dictionary.Add("damage", num);
		dictionary.Add("round", abyssChallengeRoundInfo.Round);
		string text = JsonConvert.SerializeObject(dictionary);
		m_operateLog.OutputFightOperateLog(num3, BattleType.BattleType_AbysslChallengeNewHard, _1.m_controlTypes.get_Item(0), flag2 ? BattleResult.Win : BattleResult.Fail, _1, _1._0024lEb(), num, null, text);
		m_compBattleBase._0024nfd();
	}

	protected virtual void _0024GbD()
	{
	}

	public int _0024hbD(int _1)
	{
		List<ConfigDataAbysslChallengeSweepInfo> sweepGroupInfo = ConfigDataAbysslChallengeExtInfo.Default.GetSweepGroupInfo();
		int result = 0;
		for (int i = 0; i < sweepGroupInfo.Count; i++)
		{
			ConfigDataAbysslChallengeSweepInfo configDataAbysslChallengeSweepInfo = sweepGroupInfo.get_Item(i);
			if (_1 < configDataAbysslChallengeSweepInfo.StageDamage)
			{
				break;
			}
			result = configDataAbysslChallengeSweepInfo.ID;
		}
		return result;
	}

	public IEnumerable<int> _0024HbD()
	{
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024vle();
		if (abyssChallengeRoundInfo == null)
		{
			yield break;
		}
		ConfigDataAbysslChallengeBattlePoolInfo configDataAbysslChallengeBattlePoolInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeBattlePoolInfo(abyssChallengeRoundInfo.FirstBattlePoolId);
		if (configDataAbysslChallengeBattlePoolInfo == null)
		{
			yield break;
		}
		foreach (int aid in m_dcBase._0024yle())
		{
			int num = configDataAbysslChallengeBattlePoolInfo.BattleAchIds.FindIndex((int num2) => num2 == aid);
			if (num >= 0 && num < configDataAbysslChallengeBattlePoolInfo.NewHardAchIds.Count)
			{
				int key = configDataAbysslChallengeBattlePoolInfo.NewHardAchIds.get_Item(num);
				if (abyssChallengeRoundInfo.AchievementRandomEffects.TryGetValue(key, out var value))
				{
					yield return value;
				}
			}
		}
	}

	public bool _0024ibD(int _1, out int _1)
	{
		if (!_0024nJB(_1, out _1))
		{
			return false;
		}
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024vle();
		ConfigDataAbysslChallengeSweepInfo configDataAbysslChallengeSweepInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeSweepInfo(m_dcBase._0024ALe());
		if (configDataAbysslChallengeSweepInfo == null)
		{
			_1 = 15107;
			return false;
		}
		if (_0024IbD(configDataAbysslChallengeSweepInfo, abyssChallengeRoundInfo.StartTime) == null)
		{
			_1 = 15108;
			return false;
		}
		if (abyssChallengeRoundInfo.WeekSweepTimes >= ConfigDataAbysslChallengeExtInfo.Default.NewHardSweepNum)
		{
			_1 = 15106;
			return false;
		}
		if (configDataAbysslChallengeSweepInfo.SweepEnergy > 0 && !m_compBasicCtxBase._0024bDD(configDataAbysslChallengeSweepInfo.SweepEnergy))
		{
			_1 = 2005;
			return false;
		}
		return true;
	}

	public WeekDropInfo _0024IbD(ConfigDataAbysslChallengeSweepInfo _1, DateTime _1)
	{
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		foreach (WeekDropInfo weekDropInfo in _1.WeekDropInfos)
		{
			DateTime dateTime2 = _1.AddDays(weekDropInfo.StartWeek * 7);
			if (dateTime < dateTime2)
			{
				return weekDropInfo;
			}
		}
		return null;
	}

	protected MCardWeekExtDropInfo _0024QJB(ConfigDataAbysslChallengeSweepInfo _1, DateTime _1)
	{
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		foreach (MCardWeekExtDropInfo item in _1.MCardWeekExtDropInfo)
		{
			DateTime dateTime2 = _1.AddDays(item.StartWeek * 7);
			if (dateTime < dateTime2)
			{
				return item;
			}
		}
		return null;
	}

	protected void _0024rJB(int _1)
	{
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024vle();
		if (abyssChallengeRoundInfo != null)
		{
			m_dcBase._0024BLe(1);
			ConfigDataAbysslChallengeSweepInfo configDataAbysslChallengeSweepInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeSweepInfo(m_dcBase._0024ALe());
			if (configDataAbysslChallengeSweepInfo.SweepExp > 0)
			{
				m_compBasicCtxBase._0024CeD(configDataAbysslChallengeSweepInfo.SweepExp, GameFunctionType.GameFunctionType_AbysslChallengeNewHard, _1.ToString());
			}
			if (configDataAbysslChallengeSweepInfo.SweepEnergy > 0)
			{
				m_compBasicCtxBase._0024deD(-configDataAbysslChallengeSweepInfo.SweepEnergy, GameFunctionType.GameFunctionType_AbysslChallengeNewHard, _1: false, _1.ToString());
			}
			m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.AbysslChallengeNewSweepFinish, m_dcBase._0024ALe()));
			int num = _0024gbD(_1: false);
			string text = $"{{\"round\":{abyssChallengeRoundInfo.Round}}}";
			m_operateLog.OutputFightOperateLog(num, BattleType.BattleType_AbysslChallengeNewHard, BattleControlType.BattleControlType_Raid, BattleResult.Win, null, null, null, null, text);
		}
	}

	public int _0024jbD()
	{
		return m_dcBase._0024ALe();
	}

	protected void _0024RJB()
	{
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024vle();
		if (abyssChallengeRoundInfo != null)
		{
			int weekSweepTimes = abyssChallengeRoundInfo.WeekSweepTimes;
			m_dcBase._0024cLe();
			_0024lPB("[NewHard] NewHardWeeklySweepReset round:{0} oldTimes:{1} totleTimes:{2}", abyssChallengeRoundInfo.Round, weekSweepTimes, abyssChallengeRoundInfo.TotalSweepTimes);
		}
	}

	public bool _0024JbD(int _1, int _1, out int _1)
	{
		if (!_0024nJB(_1, out _1))
		{
			return false;
		}
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024vle();
		if (ConfigDataAbysslChallengeExtInfo.Default.SweepRewards.FindIndex((SweepRewardInfo sweepRewardInfo) => sweepRewardInfo.Num == _1) == -1)
		{
			_1 = -33;
			return false;
		}
		if (_1 <= abyssChallengeRoundInfo.SweepRewardNum)
		{
			_1 = 15109;
			return false;
		}
		if (abyssChallengeRoundInfo.TotalSweepTimes < _1)
		{
			_1 = 15110;
			return false;
		}
		return true;
	}

	protected void _0024sJB(int _1, int _1)
	{
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024vle();
		if (abyssChallengeRoundInfo != null)
		{
			m_dcBase._0024CLe(_1);
			ConfigDataLoader.Instance.GetConfigDataAbysslChallengeSweepInfo(m_dcBase._0024ALe());
			int num = _0024gbD(_1: false);
			string text = $"{{\"round\":{abyssChallengeRoundInfo.Round}}}";
			m_operateLog.OutputFightOperateLog(num, BattleType.BattleType_AbysslChallengeNewHard, BattleControlType.BattleControlType_Raid, BattleResult.Win, null, null, null, null, text);
		}
	}

	protected IStaticActor _0024SJB(int _1)
	{
		return m_compEquipSeparatorBase._0024QMD(ConfigDataAbysslChallengeExtInfo.Default.NewHardES, _1);
	}
}
