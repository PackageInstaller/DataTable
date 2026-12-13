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

	private IEnumerable<BattleType> _0024kFD()
	{
		return new List<BattleType>
		{
			BattleType.BattleType_AbysslChallenge,
			BattleType.BattleType_AbysslChallengeNewHard
		};
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Pkd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kFD
		return this._0024kFD();
	}

	private bool _0024KFD(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024qkd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KFD
		return this._0024KFD(_1, out _1);
	}

	private IEnumerable<int> _0024lFD(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Qkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lFD
		return this._0024lFD(_1);
	}

	private BattleBase _0024LFD(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024rkd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LFD
		return this._0024LFD(_1, _1);
	}

	private void _0024mFD(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024Rkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mFD
		this._0024mFD(_1);
	}

	private void _0024MFD(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024skd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MFD
		this._0024MFD(_1, out _1);
	}

	private BattleCamp _0024nFD(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Skd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nFD
		return this._0024nFD(_1);
	}

	private bool _0024NFD(BattleType _1)
	{
		if (_1 == BattleType.BattleType_AbysslChallengeNewHard)
		{
			AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024pRe();
			bool flag = _0024OKB();
			if ((abyssChallengeRoundInfo == null) | flag)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	bool ICustomizedProviderForBattle._0024tkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NFD
		return this._0024NFD(_1);
	}

	private bool _0024oFD(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		if (_1 == BattleType.BattleType_AbysslChallengeNewHard)
		{
			_1 = 0;
			if (_0024OKB())
			{
				return true;
			}
			AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024pRe();
			if (abyssChallengeRoundInfo == null)
			{
				_1 = 15104;
				return false;
			}
			foreach (int charId in abyssChallengeRoundInfo.SecondFormationCharIds)
			{
				if (charId > 0)
				{
					IStaticActor staticActor = _0024RKB(charId);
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
					if (!staticActor._0024MLD().Equals(item.m_charIntanceInfo))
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

	bool ICustomizedProviderForBattle._0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oFD
		return this._0024oFD(_1, _1, out _1);
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024OFD(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OFD
		this._0024OFD(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024pFD(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pFD
		this._0024pFD(_1, ref _1, ref _1, _1);
	}

	private void _0024PFD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		if (_1 != BattleType.BattleType_AbysslChallengeNewHard)
		{
			return;
		}
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024pRe();
		if (abyssChallengeRoundInfo == null)
		{
			return;
		}
		ConfigDataAbysslChallengeBattlePosEffectInfo configDataAbysslChallengeBattlePosEffectInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeBattlePosEffectInfo(abyssChallengeRoundInfo._0024bDb().SecondHalfPosEffectId);
		if (configDataAbysslChallengeBattlePosEffectInfo == null || _0024OKB())
		{
			return;
		}
		for (int i = 0; i < abyssChallengeRoundInfo.SecondPosEffects.Count && i < abyssChallengeRoundInfo.SecondFormationCharIds.Count; i++)
		{
			AbyssChallengePosEffectInfo abyssChallengePosEffectInfo = abyssChallengeRoundInfo.SecondPosEffects.get_Item(i);
			int num = abyssChallengeRoundInfo.SecondFormationCharIds.get_Item(i);
			IStaticActor staticActor = _0024RKB(num);
			if (staticActor != null)
			{
				int num2 = 0;
				if (abyssChallengePosEffectInfo.Sign == staticActor._0024cFC())
				{
					num2++;
				}
				if (abyssChallengePosEffectInfo.Career == staticActor._0024eFC())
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

	void ICustomizedProviderForBattle._0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PFD
		this._0024PFD(_1, _1, ref _1, ref _1);
	}

	private void _0024qFD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		switch (_1)
		{
		case BattleType.BattleType_AbysslChallenge:
		{
			int num = m_compBattleBase._0024IJd(0);
			IAbysslChallengeLevelBase abysslChallengeLevelBase = _0024RFD<IAbysslChallengeLevelBase>(num);
			if (abysslChallengeLevelBase != null)
			{
				_0024jKB(abysslChallengeLevelBase._0024ImE(), _1, _1);
			}
			break;
		}
		case BattleType.BattleType_AbysslChallengeNewHard:
		{
			AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024pRe();
			if (abyssChallengeRoundInfo == null)
			{
				break;
			}
			if (_0024OKB())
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
				foreach (int item in _0024ggD())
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

	void ICustomizedProviderForBattle._0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qFD
		this._0024qFD(_1, _1, ref _1, ref _1);
	}

	private void _0024jKB(IEnumerable<int> _1, List<int> _1, List<int> _1)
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

	private IEnumerable<int> _0024QFD(BattleType _1)
	{
		if (_1 == BattleType.BattleType_AbysslChallenge)
		{
			int[] array = m_compBattleBase._0024jJd();
			if (array.Length < 1)
			{
				return EnumerableEmptyRefs.EmptyInts;
			}
			int num = array[0];
			IAbysslChallengeLevelBase abysslChallengeLevelBase = _0024RFD<IAbysslChallengeLevelBase>(num);
			if (abysslChallengeLevelBase == null)
			{
				return EnumerableEmptyRefs.EmptyInts;
			}
			return _0024JKB(abysslChallengeLevelBase._0024ImE());
		}
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024wkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QFD
		return this._0024QFD(_1);
	}

	private IEnumerable<int> _0024JKB(IEnumerable<int> _1)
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

	protected GamePlayerCompAbysslChallengeBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "AbysslChallenge";
	}

	public override void _0024ZVd()
	{
		base._0024ZVd();
		if (m_compBasicCtxBase != null)
		{
			m_compBasicCtxBase.EventOnDailyRefresh -= () =>
			{
				if (m_compFuncOpenBase._0024BUD(GameFunctionType.GameFunctionType_AbysslChallenge))
				{
					int num = ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeInfo().FirstOrDefault().Value.SweepAddNum + m_compResourceBase._0024bZD(MonthCardEffectType.MonthCardEffectType_AbyssChallengeSweepDailyRecoverTimes);
					_0024TFD(num);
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
					_0024TFD(sweepInitialNum);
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
				int num = m_compResourceBase._0024MKe(MonthCardEffectType.MonthCardEffectType_AbyssChallengeSweepDailyRecoverTimes, num2);
				if (num != 0)
				{
					_0024TFD(num, _1: true);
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
		m_dcBase = _0024fQB()._0024Zqd();
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compBattleBase = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		m_compConditionBase = _0024fQB()._0024ypD<IGamePlayerCompConditionBase>("Condition");
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compEquipSeparatorBase = _0024fQB()._0024ypD<IGamePlayerCompEquipSeparatorBase>("EquipSeparator");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		m_compResourceBase = _0024fQB()._0024ypD<IGamePlayerCompResourceBase>("Resource");
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			if (m_compFuncOpenBase._0024BUD(GameFunctionType.GameFunctionType_AbysslChallenge))
			{
				int num = ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeInfo().FirstOrDefault().Value.SweepAddNum + m_compResourceBase._0024bZD(MonthCardEffectType.MonthCardEffectType_AbyssChallengeSweepDailyRecoverTimes);
				_0024TFD(num);
			}
		};
		m_compFuncOpenBase.EventGameFuncOpen += (GameFunctionType gameFunctionType) =>
		{
			if (gameFunctionType == GameFunctionType.GameFunctionType_AbysslChallenge)
			{
				int sweepInitialNum = ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeInfo().FirstOrDefault().Value.SweepInitialNum;
				_0024TFD(sweepInitialNum);
			}
		};
		m_compResourceBase.MonthCardValidEvent += (int num2, bool flag) =>
		{
			if (!flag)
			{
				int num = m_compResourceBase._0024MKe(MonthCardEffectType.MonthCardEffectType_AbyssChallengeSweepDailyRecoverTimes, num2);
				if (num != 0)
				{
					_0024TFD(num, _1: true);
				}
			}
		};
		_0024kKB((AbysslChallengeLevelBase abysslChallengeLevelBase) =>
		{
			abysslChallengeLevelBase._0024Quc(this);
		});
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_compBattleBase._0024Ikd(this);
		return true;
	}

	public override bool _0024Kvd()
	{
		if (!base._0024Kvd())
		{
			return false;
		}
		return true;
	}

	public override void _0024DUd(uint _1)
	{
		base._0024DUd(_1);
		_0024KKB();
	}

	public bool _0024rFD()
	{
		return ConfigDataAbysslChallengeInfo.Default.IsNewHard();
	}

	public T _0024RFD<T>(int _1) where T : IAbysslChallengeLevelBase
	{
		return m_dcBase._0024nRe<T>(_1);
	}

	public IEnumerable<T> _0024sFD<T>() where T : IAbysslChallengeLevelBase
	{
		return m_dcBase._0024NRe<T>();
	}

	public int _0024SFD()
	{
		return ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeInfo().FirstOrDefault().Value.SweepLimitNum + m_compResourceBase._0024bZD(MonthCardEffectType.MonthCardEffectType_AbyssChallengeSweepMaxTimes);
	}

	public int _0024tFD()
	{
		return m_dcBase._0024oRe();
	}

	public void _0024TFD(int _1, bool _1 = false)
	{
		int num = _0024tFD();
		if (_1 > 0)
		{
			int num2 = _0024SFD();
			if (!_1 && _1 + num > num2)
			{
				_0024gQB("AddSweepAvailableCount ExceedLimit, limitCount={0} addValue={1} old={2}", num2, _1, num);
				_1 = num2 - num;
				if (_1 <= 0)
				{
					return;
				}
			}
		}
		int num3 = _1 + num;
		m_dcBase._0024ORe(num3);
		_0024gQB("AddSweepAvailableCount, old={0} addValue={1} new={2} canExceedLimit={3}", num, _1, num3, _1);
	}

	public bool _0024uFD(int _1, int _1, out int _1)
	{
		_1 = 0;
		AbysslChallengeLevelBase abysslChallengeLevelBase = _0024RFD<AbysslChallengeLevelBase>(_1);
		if (abysslChallengeLevelBase == null || _1 < 0)
		{
			_1 = 4002;
			return false;
		}
		abysslChallengeLevelBase._0024suc(_1);
		return true;
	}

	public void _0024UFD()
	{
		_0024kKB((AbysslChallengeLevelBase abysslChallengeLevelBase) =>
		{
			abysslChallengeLevelBase._0024zLE();
		});
	}

	public bool _0024vFD(List<int> _1, out int _1)
	{
		_1 = 0;
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024pRe();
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
		m_dcBase._0024RRe(list);
		return true;
	}

	public bool _0024VFD(int _1, out int _1)
	{
		_1 = 0;
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024pRe();
		if (abyssChallengeRoundInfo == null)
		{
			_1 = 15104;
			return false;
		}
		if (_1 > m_dcBase._0024TRe())
		{
			List<CharSimpleInfo> list = new List<CharSimpleInfo>();
			List<PlayerTeamBattleFormationInfo.ReInforceItem> list2 = new List<PlayerTeamBattleFormationInfo.ReInforceItem>();
			if (abyssChallengeRoundInfo.SecondCompetedInfo != null)
			{
				list.AddRange(abyssChallengeRoundInfo.SecondCompetedInfo.CharSimpleInfos);
				list2.AddRange(abyssChallengeRoundInfo.SecondCompetedInfo.ReInforceSkills);
			}
			m_dcBase._0024uRe(_1, list, list2);
			_0024fgD();
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.AbysslChallengeNewTopDamage, abyssChallengeRoundInfo.Round, _1, abyssChallengeRoundInfo.RankTypeP1);
			m_compEventPipeBase._0024QsD(gameEventDefault);
		}
		int num = _0024FgD(_1);
		m_dcBase._0024vRe(num, _1: false);
		return true;
	}

	public void _0024wFD(AbysslChallengeOpenLevelInfo _1)
	{
		_0024kKB((AbysslChallengeLevelBase abysslChallengeLevelBase) =>
		{
			abysslChallengeLevelBase._0024Suc(_1);
		});
	}

	public bool _0024WFD(int _1, out int _1)
	{
		_1 = 0;
		if (_0024tFD() + _1 > _0024SFD())
		{
			_1 = 12304;
			return false;
		}
		return true;
	}

	public bool _0024xFD(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataAbysslChallengeLevelInfo configDataAbysslChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeLevelInfo(_1);
		if (configDataAbysslChallengeLevelInfo == null)
		{
			_1 = -33;
			return false;
		}
		if (_0024rFD() && configDataAbysslChallengeLevelInfo.ChallengeType == AbysslChallengeType.AbysslChallengeType_Hard)
		{
			_1 = -33;
			return false;
		}
		IAbysslChallengeLevelBase abysslChallengeLevelBase = _0024RFD<IAbysslChallengeLevelBase>(_1);
		if (abysslChallengeLevelBase == null)
		{
			_1 = -33;
			return false;
		}
		if (!abysslChallengeLevelBase._0024JmE())
		{
			_1 = 12300;
			return false;
		}
		if (!m_compConditionBase._0024aPD(configDataAbysslChallengeLevelInfo.Conditions, out _1))
		{
			return false;
		}
		if (configDataAbysslChallengeLevelInfo.Energy > 0 && !m_compBasicCtxBase._0024ZiD(configDataAbysslChallengeLevelInfo.Energy))
		{
			_1 = 2005;
			return false;
		}
		return true;
	}

	public void _0024XFD(int _1)
	{
		IAbysslChallengeLevelBase abysslChallengeLevelBase = _0024RFD<IAbysslChallengeLevelBase>(_1);
		m_compBattleBase._0024JJd(BattleType.BattleType_AbysslChallenge, _1, abysslChallengeLevelBase._0024HmE().BattleSceneId);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_AbysslChallenge, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	public void _0024yFD(int _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		bool flag = _1._0024bEb(m_compBasicCtxBase._0024ojD());
		int num = _1._0024NEb(m_compBasicCtxBase._0024ojD());
		AbysslChallengeLevelBase abysslChallengeLevelBase = _0024RFD<AbysslChallengeLevelBase>(_1);
		ConfigDataAbysslChallengeLevelInfo configDataAbysslChallengeLevelInfo = abysslChallengeLevelBase._0024HmE();
		BattleStatisticsInfo battleStatisticsInfo = _1._0024MEb();
		if (flag)
		{
			if (num > abysslChallengeLevelBase._0024bmE())
			{
				IEnumerable<CharSimpleInfo> enumerable = _1._0024LEb(m_compBasicCtxBase._0024ojD()).Select((int num5, int num6) => m_compCharacterBase._0024qmD(num5)._0024nLD());
				List<PlayerTeamBattleFormationInfo.ReInforceItem> list = m_compBattleBase._0024Hkd(_1);
				abysslChallengeLevelBase._0024LmE(num, enumerable, list);
				_0024gQB("OnAbysslChallengeBattleFinish::SetTopDamage, levelId={0} damage={1}", _1, num);
				int num2 = abysslChallengeLevelBase._0024ZLE();
				if (num2 < num)
				{
					num2 = num;
				}
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.AbysslChallengeTopDamage, _1, num, num2);
				m_compEventPipeBase._0024QsD(gameEventDefault);
			}
			int num3 = num;
			if (abysslChallengeLevelBase._0024ZLE() > num3)
			{
				num3 = abysslChallengeLevelBase._0024ZLE();
			}
			int num4 = abysslChallengeLevelBase._0024GmE(num3);
			if (num4 > abysslChallengeLevelBase._0024FmE())
			{
				abysslChallengeLevelBase._0024Ruc(num4);
			}
			if (configDataAbysslChallengeLevelInfo.PlayerExp > 0)
			{
				m_compBasicCtxBase._0024bjD(configDataAbysslChallengeLevelInfo.PlayerExp, GameFunctionType.GameFunctionType_AbysslChallenge, _1.ToString());
			}
			if (configDataAbysslChallengeLevelInfo.CharExp > 0)
			{
				foreach (int item in _1._0024LEb(m_compBasicCtxBase._0024ojD()))
				{
					m_compCharacterBase._0024smD(item, configDataAbysslChallengeLevelInfo.CharExp, GameFunctionType.GameFunctionType_AbysslChallenge);
				}
			}
			if (configDataAbysslChallengeLevelInfo.Energy > 0)
			{
				m_compBasicCtxBase._0024BjD(-configDataAbysslChallengeLevelInfo.Energy, GameFunctionType.GameFunctionType_AbysslChallenge, _1: true, _1.ToString());
			}
			m_compBattleBase._0024Ckd(BattleType.BattleType_AbysslChallenge, _1, battleStatisticsInfo);
		}
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.AbysslChallengeBattleFinish, _1));
		m_compBattleBase._0024pJd();
		Dictionary<string, object> dictionary = _1._0024dEb();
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
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_AbysslChallenge, _1.m_controlTypes.get_Item(0), flag ? BattleResult.Win : BattleResult.Fail, _1, battleStatisticsInfo, abysslChallengeLevelBase._0024GmE(num), null, text);
	}

	public bool _0024YFD(int _1, int _1, out int _1)
	{
		_1 = 0;
		IAbysslChallengeLevelBase abysslChallengeLevelBase = _0024RFD<IAbysslChallengeLevelBase>(_1);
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
		ConfigDataAbysslChallengeLevelInfo configDataAbysslChallengeLevelInfo = abysslChallengeLevelBase._0024HmE();
		if (_0024rFD() && configDataAbysslChallengeLevelInfo.ChallengeType == AbysslChallengeType.AbysslChallengeType_Hard)
		{
			_1 = -33;
			return false;
		}
		if (!abysslChallengeLevelBase._0024jmE(out _1))
		{
			return false;
		}
		if (configDataAbysslChallengeLevelInfo.SweepEnergy > 0 && !m_compBasicCtxBase._0024ZiD(configDataAbysslChallengeLevelInfo.SweepEnergy * _1))
		{
			_1 = 2005;
			return false;
		}
		return true;
	}

	public void _0024zFD(int _1, int _1)
	{
		IAbysslChallengeLevelBase abysslChallengeLevelBase = _0024RFD<IAbysslChallengeLevelBase>(_1);
		ConfigDataAbysslChallengeLevelInfo configDataAbysslChallengeLevelInfo = abysslChallengeLevelBase._0024HmE();
		if (configDataAbysslChallengeLevelInfo.SweepPlayerExp > 0)
		{
			m_compBasicCtxBase._0024bjD(configDataAbysslChallengeLevelInfo.SweepPlayerExp * _1, GameFunctionType.GameFunctionType_AbysslChallenge, _1.ToString());
		}
		if (configDataAbysslChallengeLevelInfo.SweepEnergy > 0)
		{
			m_compBasicCtxBase._0024BjD(-configDataAbysslChallengeLevelInfo.SweepEnergy * _1, GameFunctionType.GameFunctionType_AbysslChallenge, _1: false, abysslChallengeLevelBase._0024YLE().ToString());
		}
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.AbysslChallengeSweepFinish, _1));
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_AbysslChallenge, BattleControlType.BattleControlType_Raid, BattleResult.Win);
	}

	public DateTime _0024ZFD()
	{
		return m_compBasicCtxBase._0024NTd();
	}

	public string _0024agD()
	{
		return m_compBasicCtxBase._0024ojD();
	}

	private void _0024AgD(string _1, params object[] _1)
	{
		_0024gQB(_1, _1);
	}

	void IAbysslChallengeLevelEnvBase._0024LgD(string _1, params object[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $AgD
		this._0024AgD(_1, _1);
	}

	private void _0024bgD(string _1, params object[] _1)
	{
		_0024hQB(_1, _1);
	}

	void IAbysslChallengeLevelEnvBase._0024mgD(string _1, params object[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bgD
		this._0024bgD(_1, _1);
	}

	protected void _0024kKB<T>(Action<T> _1) where T : IAbysslChallengeLevelBase
	{
		foreach (T item in _0024sFD<T>())
		{
			_1(item);
		}
	}

	protected virtual void _0024BgD()
	{
		if (m_compFuncOpenBase._0024BUD(GameFunctionType.GameFunctionType_AbysslChallenge))
		{
			int num = ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeInfo().FirstOrDefault().Value.SweepAddNum + m_compResourceBase._0024bZD(MonthCardEffectType.MonthCardEffectType_AbyssChallengeSweepDailyRecoverTimes);
			_0024TFD(num);
		}
	}

	protected void _0024KKB()
	{
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024pRe();
		if (abyssChallengeRoundInfo != null)
		{
			DateTime dateTime = m_compBasicCtxBase._0024NTd();
			if (dateTime >= abyssChallengeRoundInfo.NextWeeklyRefreshTime)
			{
				_0024QKB();
				DateTime dateTime2 = UnnaturalTimeCalculator._0024WMb(dateTime, abyssChallengeRoundInfo.StartTime.DayOfWeek, abyssChallengeRoundInfo.StartTime.Hour);
				m_dcBase._0024xRe(dateTime2);
			}
		}
	}

	protected void _0024lKB(GameFunctionType _1)
	{
		if (_1 == GameFunctionType.GameFunctionType_AbysslChallenge)
		{
			int sweepInitialNum = ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeInfo().FirstOrDefault().Value.SweepInitialNum;
			_0024TFD(sweepInitialNum);
		}
	}

	protected void _0024LKB(int _1, bool _1)
	{
		if (!_1)
		{
			int num = m_compResourceBase._0024MKe(MonthCardEffectType.MonthCardEffectType_AbyssChallengeSweepDailyRecoverTimes, _1);
			if (num != 0)
			{
				_0024TFD(num, _1: true);
			}
		}
	}

	public void _0024cgD(AbyssChallengeRoundGlobalInfo _1)
	{
		_0024gQB("[NewHard] - SyncAbysslChallengeCurRoundInfo Round:{0}", _1?.Round ?? 0);
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024pRe();
		if (abyssChallengeRoundInfo != null && _1 != null && abyssChallengeRoundInfo.Round == _1.Round)
		{
			if (abyssChallengeRoundInfo.NextWeeklyRefreshTime == DateTime.MinValue)
			{
				DateTime dateTime = UnnaturalTimeCalculator._0024WMb(m_compBasicCtxBase._0024NTd(), abyssChallengeRoundInfo.StartTime.DayOfWeek, abyssChallengeRoundInfo.StartTime.Hour);
				m_dcBase._0024xRe(dateTime);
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
			m_dcBase._0024PRe(null);
			return;
		}
		AbyssChallengeRoundInfo roundInfo = new AbyssChallengeRoundInfo();
		roundInfo._0024zdb(_1);
		roundInfo.SecondPosEffects.FindAll(delegate
		{
			roundInfo.SecondFormationCharIds.Add(0);
			return false;
		});
		m_dcBase._0024PRe(roundInfo);
		DateTime dateTime2 = UnnaturalTimeCalculator._0024WMb(m_compBasicCtxBase._0024NTd(), roundInfo.StartTime.DayOfWeek, roundInfo.StartTime.Hour);
		m_dcBase._0024xRe(dateTime2);
		int num2 = m_dcBase._0024URe();
		int num3 = num2;
		_0024gQB("[NewHard] - SyncAbysslChallengeCurRoundInfo Enter New Round:{0} oldRound:{1} oldSweepId:{2} newSweepId:{3}", roundInfo.Round, num, num2, num3);
	}

	public AbyssChallengeRoundInfo _0024CgD()
	{
		return m_dcBase._0024pRe();
	}

	protected bool _0024mKB(int _1, out int _1)
	{
		_1 = 0;
		if (ConfigDataAbysslChallengeExtInfo.Default == null)
		{
			_1 = 3101;
			return false;
		}
		if (!_0024rFD())
		{
			_1 = 15101;
			return false;
		}
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024pRe();
		if (abyssChallengeRoundInfo == null || abyssChallengeRoundInfo.Round != _1)
		{
			_1 = -33;
			return false;
		}
		if (abyssChallengeRoundInfo._0024ADb() == null || abyssChallengeRoundInfo._0024bDb() == null)
		{
			_1 = 3101;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		if (dateTime < abyssChallengeRoundInfo.StartTime || dateTime > abyssChallengeRoundInfo.EndTime)
		{
			_1 = 15102;
			return false;
		}
		if (!m_compConditionBase._0024aPD(ConfigDataAbysslChallengeExtInfo.Default.NewHardOpenConds, out _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024dgD(int _1, bool _1, out int _1)
	{
		if (!_0024mKB(_1, out _1))
		{
			return false;
		}
		m_dcBase._0024pRe();
		return true;
	}

	public bool _0024DgD(int _1, int _1, int _1, out int _1)
	{
		if (!_0024mKB(_1, out _1))
		{
			return false;
		}
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024pRe();
		if (_1 < 0 || _1 >= abyssChallengeRoundInfo.SecondFormationCharIds.Count || _1 >= abyssChallengeRoundInfo.SecondPosEffects.Count)
		{
			_1 = -33;
		}
		if (abyssChallengeRoundInfo.SecondFormationCharIds.get_Item(_1) == _1)
		{
			_1 = 3101;
			return false;
		}
		if (_1 > 0 && _0024RKB(_1) == null)
		{
			_1 = 1026;
			return false;
		}
		return true;
	}

	protected void _0024MKB(int _1, int _1)
	{
		m_dcBase._0024tRe(_1, _1);
	}

	public int _0024egD()
	{
		return m_dcBase._0024pRe()?.Round ?? 0;
	}

	public int _0024EgD(bool _1)
	{
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024pRe();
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

	protected void _0024nKB(int _1, bool _1)
	{
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024pRe();
		if (abyssChallengeRoundInfo != null)
		{
			int num = _0024EgD(_1);
			m_compBattleBase._0024JJd(BattleType.BattleType_AbysslChallengeNewHard, _1, num, _1 ? 1 : 0);
			string text = $"{{\"round\":{abyssChallengeRoundInfo.Round}}}";
			m_operateLog.OutputFightOperateLog(num, BattleType.BattleType_AbysslChallengeNewHard, BattleControlType.BattleControlType_Mone, BattleResult.Start, null, null, null, null, text);
		}
	}

	protected int _0024NKB()
	{
		return m_compBattleBase._0024IJd(0);
	}

	protected int _0024oKB()
	{
		return m_compBattleBase._0024IJd(1);
	}

	protected bool _0024OKB()
	{
		return m_compBattleBase._0024IJd(2) == 1;
	}

	protected void _0024pKB(BattleRecord _1, BattleResultStatInfo _1)
	{
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024pRe();
		if (abyssChallengeRoundInfo == null)
		{
			return;
		}
		bool flag = _0024OKB();
		bool flag2 = _1._0024bEb(m_compBasicCtxBase._0024ojD());
		int num = 0;
		if (flag2)
		{
			if (flag)
			{
				IEnumerable<CharSimpleInfo> enumerable = _1._0024LEb(m_compBasicCtxBase._0024ojD()).Select((int num4, int num5) => _0024RKB(num4)._0024nLD());
				m_dcBase._0024SRe(enumerable);
				m_dcBase._0024RRe(_1.m_completedAchievementIds);
				m_dcBase._0024QRe();
			}
			else
			{
				num = _1._0024NEb(m_compBasicCtxBase._0024ojD());
				if (num > m_dcBase._0024TRe())
				{
					IEnumerable<CharSimpleInfo> enumerable2 = _1._0024LEb(m_compBasicCtxBase._0024ojD()).Select((int num4, int num5) => _0024RKB(num4)._0024nLD());
					List<PlayerTeamBattleFormationInfo.ReInforceItem> list = m_compBattleBase._0024Hkd(_1);
					m_dcBase._0024uRe(num, enumerable2, list);
					_0024fgD();
					GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.AbysslChallengeNewTopDamage, abyssChallengeRoundInfo.Round, num, abyssChallengeRoundInfo.RankTypeP1);
					m_compEventPipeBase._0024QsD(gameEventDefault);
				}
				int num2 = _0024FgD(num);
				m_dcBase._0024vRe(num2, _1: false);
			}
			m_compBattleBase._0024Ckd(BattleType.BattleType_AbysslChallengeNewHard, _1, _1._0024MEb());
		}
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.AbysslChallengeNewBattleFinish, abyssChallengeRoundInfo.Round, flag ? 1 : 0));
		int num3 = _0024EgD(flag);
		Dictionary<string, object> dictionary = _1._0024dEb();
		if (dictionary == null)
		{
			dictionary = new Dictionary<string, object>();
		}
		dictionary.Add("damage", num);
		dictionary.Add("round", abyssChallengeRoundInfo.Round);
		string text = JsonConvert.SerializeObject(dictionary);
		m_operateLog.OutputFightOperateLog(num3, BattleType.BattleType_AbysslChallengeNewHard, _1.m_controlTypes.get_Item(0), flag2 ? BattleResult.Win : BattleResult.Fail, _1, _1._0024MEb(), num, null, text);
		m_compBattleBase._0024pJd();
	}

	protected virtual void _0024fgD()
	{
	}

	public int _0024FgD(int _1)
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

	public IEnumerable<int> _0024ggD()
	{
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024pRe();
		if (abyssChallengeRoundInfo == null)
		{
			yield break;
		}
		ConfigDataAbysslChallengeBattlePoolInfo configDataAbysslChallengeBattlePoolInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeBattlePoolInfo(abyssChallengeRoundInfo.FirstBattlePoolId);
		if (configDataAbysslChallengeBattlePoolInfo == null)
		{
			yield break;
		}
		foreach (int aid in m_dcBase._0024sRe())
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

	public bool _0024GgD(int _1, out int _1)
	{
		if (!_0024mKB(_1, out _1))
		{
			return false;
		}
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024pRe();
		ConfigDataAbysslChallengeSweepInfo configDataAbysslChallengeSweepInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeSweepInfo(m_dcBase._0024URe());
		if (configDataAbysslChallengeSweepInfo == null)
		{
			_1 = 15107;
			return false;
		}
		if (_0024hgD(configDataAbysslChallengeSweepInfo, abyssChallengeRoundInfo.StartTime) == null)
		{
			_1 = 15108;
			return false;
		}
		if (abyssChallengeRoundInfo.WeekSweepTimes >= ConfigDataAbysslChallengeExtInfo.Default.NewHardSweepNum)
		{
			_1 = 15106;
			return false;
		}
		if (configDataAbysslChallengeSweepInfo.SweepEnergy > 0 && !m_compBasicCtxBase._0024ZiD(configDataAbysslChallengeSweepInfo.SweepEnergy))
		{
			_1 = 2005;
			return false;
		}
		return true;
	}

	public WeekDropInfo _0024hgD(ConfigDataAbysslChallengeSweepInfo _1, DateTime _1)
	{
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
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

	protected MCardWeekExtDropInfo _0024PKB(ConfigDataAbysslChallengeSweepInfo _1, DateTime _1)
	{
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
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

	protected void _0024qKB(int _1)
	{
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024pRe();
		if (abyssChallengeRoundInfo != null)
		{
			m_dcBase._0024VRe(1);
			ConfigDataAbysslChallengeSweepInfo configDataAbysslChallengeSweepInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeSweepInfo(m_dcBase._0024URe());
			if (configDataAbysslChallengeSweepInfo.SweepExp > 0)
			{
				m_compBasicCtxBase._0024bjD(configDataAbysslChallengeSweepInfo.SweepExp, GameFunctionType.GameFunctionType_AbysslChallengeNewHard, _1.ToString());
			}
			if (configDataAbysslChallengeSweepInfo.SweepEnergy > 0)
			{
				m_compBasicCtxBase._0024BjD(-configDataAbysslChallengeSweepInfo.SweepEnergy, GameFunctionType.GameFunctionType_AbysslChallengeNewHard, _1: false, _1.ToString());
			}
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.AbysslChallengeNewSweepFinish, m_dcBase._0024URe()));
			int num = _0024EgD(_1: false);
			string text = $"{{\"round\":{abyssChallengeRoundInfo.Round}}}";
			m_operateLog.OutputFightOperateLog(num, BattleType.BattleType_AbysslChallengeNewHard, BattleControlType.BattleControlType_Raid, BattleResult.Win, null, null, null, null, text);
		}
	}

	public int _0024HgD()
	{
		return m_dcBase._0024URe();
	}

	protected void _0024QKB()
	{
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024pRe();
		if (abyssChallengeRoundInfo != null)
		{
			int weekSweepTimes = abyssChallengeRoundInfo.WeekSweepTimes;
			m_dcBase._0024wRe();
			_0024gQB("[NewHard] NewHardWeeklySweepReset round:{0} oldTimes:{1} totleTimes:{2}", abyssChallengeRoundInfo.Round, weekSweepTimes, abyssChallengeRoundInfo.TotalSweepTimes);
		}
	}

	public bool _0024igD(int _1, int _1, out int _1)
	{
		if (!_0024mKB(_1, out _1))
		{
			return false;
		}
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024pRe();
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

	protected void _0024rKB(int _1, int _1)
	{
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024pRe();
		if (abyssChallengeRoundInfo != null)
		{
			m_dcBase._0024WRe(_1);
			ConfigDataLoader.Instance.GetConfigDataAbysslChallengeSweepInfo(m_dcBase._0024URe());
			int num = _0024EgD(_1: false);
			string text = $"{{\"round\":{abyssChallengeRoundInfo.Round}}}";
			m_operateLog.OutputFightOperateLog(num, BattleType.BattleType_AbysslChallengeNewHard, BattleControlType.BattleControlType_Raid, BattleResult.Win, null, null, null, null, text);
		}
	}

	protected IStaticActor _0024RKB(int _1)
	{
		return m_compEquipSeparatorBase._0024GsD(ConfigDataAbysslChallengeExtInfo.Default.NewHardES, _1);
	}
}
