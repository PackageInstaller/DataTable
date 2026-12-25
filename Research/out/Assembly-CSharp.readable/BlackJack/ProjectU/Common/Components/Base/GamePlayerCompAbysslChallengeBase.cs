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

	private IEnumerable<BattleType> _0024mGD()
	{
		return new List<BattleType>
		{
			BattleType.BattleType_AbysslChallenge,
			BattleType.BattleType_AbysslChallengeNewHard
		};
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Rld()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mGD
		return this._0024mGD();
	}

	private bool _0024MGD(BattleType p1, out int p2)
	{
		p2 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024sld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MGD
		return this._0024MGD(p1, out p2);
	}

	private IEnumerable<int> _0024nGD(BattleType p1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Sld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nGD
		return this._0024nGD(p1);
	}

	private BattleBase _0024NGD(BattleType p1, IPropertiesCalculaterPool p2)
	{
		return new Battle4SinglePlayer(p2);
	}

	BattleBase ICustomizedProviderForBattle._0024tld(BattleType p1, IPropertiesCalculaterPool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NGD
		return this._0024NGD(p1, p2);
	}

	private void _0024oGD(BattleType p1)
	{
	}

	void ICustomizedProviderForBattle._0024Tld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oGD
		this._0024oGD(p1);
	}

	private void _0024OGD(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	void ICustomizedProviderForBattle._0024uld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OGD
		this._0024OGD(p1, out p2);
	}

	private BattleCamp _0024pGD(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Uld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pGD
		return this._0024pGD(p1);
	}

	private bool _0024PGD(BattleType p1)
	{
		if (p1 == BattleType.BattleType_AbysslChallengeNewHard)
		{
			AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024ete();
			bool flag = _0024xlB();
			if ((abyssChallengeRoundInfo == null) | flag)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	bool ICustomizedProviderForBattle._0024vld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PGD
		return this._0024PGD(p1);
	}

	private bool _0024qGD(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		if (p1 == BattleType.BattleType_AbysslChallengeNewHard)
		{
			p3 = 0;
			if (_0024xlB())
			{
				return true;
			}
			AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024ete();
			if (abyssChallengeRoundInfo == null)
			{
				p3 = 15104;
				return false;
			}
			foreach (int charId in abyssChallengeRoundInfo.SecondFormationCharIds)
			{
				if (charId > 0)
				{
					IStaticActor staticActor = _0024aLB(charId);
					if (staticActor == null)
					{
						p3 = 15105;
						return false;
					}
					int num = p2.FindIndex((PlayerTeamBattleFormationInfo.Item item2) => item2.m_charIntanceInfo.m_charId == charId);
					if (num == -1)
					{
						p3 = 15105;
						return false;
					}
					PlayerTeamBattleFormationInfo.Item item = p2.get_Item(num);
					if (!staticActor._0024OMD().Equals(item.m_charIntanceInfo))
					{
						p3 = 15105;
						return false;
					}
				}
			}
			return true;
		}
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qGD
		return this._0024qGD(p1, p2, out p3);
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	private void _0024QGD(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
	}

	void ICustomizedProviderForBattle._0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QGD
		this._0024QGD(p1, ref p2, ref p3, ref p4, ref p5);
	}

	private void _0024rGD(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
	}

	void ICustomizedProviderForBattle._0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rGD
		this._0024rGD(p1, ref p2, ref p3, p4);
	}

	private void _0024RGD(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		if (p1 != BattleType.BattleType_AbysslChallengeNewHard)
		{
			return;
		}
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024ete();
		if (abyssChallengeRoundInfo == null)
		{
			return;
		}
		ConfigDataAbysslChallengeBattlePosEffectInfo configDataAbysslChallengeBattlePosEffectInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeBattlePosEffectInfo(abyssChallengeRoundInfo._0024Geb().SecondHalfPosEffectId);
		if (configDataAbysslChallengeBattlePosEffectInfo == null || _0024xlB())
		{
			return;
		}
		for (int i = 0; i < abyssChallengeRoundInfo.SecondPosEffects.Count && i < abyssChallengeRoundInfo.SecondFormationCharIds.Count; i++)
		{
			AbyssChallengePosEffectInfo abyssChallengePosEffectInfo = abyssChallengeRoundInfo.SecondPosEffects.get_Item(i);
			int num = abyssChallengeRoundInfo.SecondFormationCharIds.get_Item(i);
			IStaticActor staticActor = _0024aLB(num);
			if (staticActor != null)
			{
				int num2 = 0;
				if (abyssChallengePosEffectInfo.Sign == staticActor._0024XgC())
				{
					num2++;
				}
				if (abyssChallengePosEffectInfo.Career == staticActor._0024ZgC())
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
					p3.Add(item);
				}
			}
		}
	}

	void ICustomizedProviderForBattle._0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $RGD
		this._0024RGD(p1, p2, ref p3, ref p4);
	}

	private void _0024sGD(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		switch (p1)
		{
		case BattleType.BattleType_AbysslChallenge:
		{
			int p5 = m_compBattleBase._0024KKd(0);
			IAbysslChallengeLevelBase abysslChallengeLevelBase = _0024TGD<IAbysslChallengeLevelBase>(p5);
			if (abysslChallengeLevelBase != null)
			{
				_0024RlB(abysslChallengeLevelBase._0024aNE(), p3, p4);
			}
			break;
		}
		case BattleType.BattleType_AbysslChallengeNewHard:
		{
			AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024ete();
			if (abyssChallengeRoundInfo == null)
			{
				break;
			}
			if (_0024xlB())
			{
				foreach (int firstRandomEffectId in abyssChallengeRoundInfo.FirstRandomEffectIds)
				{
					if (abyssChallengeRoundInfo.FirstHalfRandomEffects.TryGetValue(firstRandomEffectId, out var value) && value > 0 && !p3.Contains(value))
					{
						p3.Add(value);
					}
				}
				break;
			}
			{
				foreach (int item in _0024ihD())
				{
					if (!p3.Contains(item) && item > 0)
					{
						p3.Add(item);
					}
				}
				break;
			}
		}
		}
	}

	void ICustomizedProviderForBattle._0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sGD
		this._0024sGD(p1, p2, ref p3, ref p4);
	}

	private void _0024RlB(IEnumerable<int> p1, List<int> p2, List<int> p3)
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

	private IEnumerable<int> _0024SGD(BattleType p1)
	{
		if (p1 == BattleType.BattleType_AbysslChallenge)
		{
			int[] array = m_compBattleBase._0024lKd();
			if (array.Length < 1)
			{
				return EnumerableEmptyRefs.EmptyInts;
			}
			int p2 = array[0];
			IAbysslChallengeLevelBase abysslChallengeLevelBase = _0024TGD<IAbysslChallengeLevelBase>(p2);
			if (abysslChallengeLevelBase == null)
			{
				return EnumerableEmptyRefs.EmptyInts;
			}
			return _0024slB(abysslChallengeLevelBase._0024aNE());
		}
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024yld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $SGD
		return this._0024SGD(p1);
	}

	private IEnumerable<int> _0024slB(IEnumerable<int> p1)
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

	protected GamePlayerCompAbysslChallengeBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "AbysslChallenge";
	}

	public override void _0024Bxd()
	{
		base._0024Bxd();
		if (m_compBasicCtxBase != null)
		{
			m_compBasicCtxBase.EventOnDailyRefresh -= () =>
			{
				if (m_compFuncOpenBase._0024DVD(GameFunctionType.GameFunctionType_AbysslChallenge))
				{
					int p = ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeInfo().FirstOrDefault().Value.SweepAddNum + m_compResourceBase._0024dAe(MonthCardEffectType.MonthCardEffectType_AbyssChallengeSweepDailyRecoverTimes);
					_0024VGD(p);
				}
			};
		}
		if (m_compFuncOpenBase != null)
		{
			m_compFuncOpenBase.EventGameFuncOpen -= (GameFunctionType p1) =>
			{
				if (p1 == GameFunctionType.GameFunctionType_AbysslChallenge)
				{
					int sweepInitialNum = ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeInfo().FirstOrDefault().Value.SweepInitialNum;
					_0024VGD(sweepInitialNum);
				}
			};
		}
		if (m_compResourceBase == null)
		{
			return;
		}
		m_compResourceBase.MonthCardValidEvent -= (int p1, bool p2) =>
		{
			if (!p2)
			{
				int num = m_compResourceBase._0024Bme(MonthCardEffectType.MonthCardEffectType_AbyssChallengeSweepDailyRecoverTimes, p1);
				if (num != 0)
				{
					_0024VGD(num, p2: true);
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
		m_dcBase = _0024NrB()._0024BRd();
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compConditionBase = _0024NrB()._0024aQD<IGamePlayerCompConditionBase>("Condition");
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compEquipSeparatorBase = _0024NrB()._0024aQD<IGamePlayerCompEquipSeparatorBase>("EquipSeparator");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		m_compResourceBase = _0024NrB()._0024aQD<IGamePlayerCompResourceBase>("Resource");
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			if (m_compFuncOpenBase._0024DVD(GameFunctionType.GameFunctionType_AbysslChallenge))
			{
				int p = ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeInfo().FirstOrDefault().Value.SweepAddNum + m_compResourceBase._0024dAe(MonthCardEffectType.MonthCardEffectType_AbyssChallengeSweepDailyRecoverTimes);
				_0024VGD(p);
			}
		};
		m_compFuncOpenBase.EventGameFuncOpen += (GameFunctionType p1) =>
		{
			if (p1 == GameFunctionType.GameFunctionType_AbysslChallenge)
			{
				int sweepInitialNum = ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeInfo().FirstOrDefault().Value.SweepInitialNum;
				_0024VGD(sweepInitialNum);
			}
		};
		m_compResourceBase.MonthCardValidEvent += (int p1, bool p2) =>
		{
			if (!p2)
			{
				int num = m_compResourceBase._0024Bme(MonthCardEffectType.MonthCardEffectType_AbyssChallengeSweepDailyRecoverTimes, p1);
				if (num != 0)
				{
					_0024VGD(num, p2: true);
				}
			}
		};
		_0024SlB((AbysslChallengeLevelBase p1) =>
		{
			p1._0024Lvc(this);
		});
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compBattleBase._0024Kld(this);
		return true;
	}

	public override bool _0024Mwd()
	{
		if (!base._0024Mwd())
		{
			return false;
		}
		return true;
	}

	public override void _0024FVd(uint p1)
	{
		base._0024FVd(p1);
		_0024tlB();
	}

	public bool _0024tGD()
	{
		return ConfigDataAbysslChallengeInfo.Default.IsNewHard();
	}

	public T _0024TGD<T>(int p1) where T : IAbysslChallengeLevelBase
	{
		return m_dcBase._0024cte<T>(p1);
	}

	public IEnumerable<T> _0024uGD<T>() where T : IAbysslChallengeLevelBase
	{
		return m_dcBase._0024Cte<T>();
	}

	public int _0024UGD()
	{
		return ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeInfo().FirstOrDefault().Value.SweepLimitNum + m_compResourceBase._0024dAe(MonthCardEffectType.MonthCardEffectType_AbyssChallengeSweepMaxTimes);
	}

	public int _0024vGD()
	{
		return m_dcBase._0024dte();
	}

	public void _0024VGD(int p1, bool p2 = false)
	{
		int num = _0024vGD();
		if (p1 > 0)
		{
			int num2 = _0024UGD();
			if (!p2 && p1 + num > num2)
			{
				_0024OrB("AddSweepAvailableCount ExceedLimit, limitCount={0} addValue={1} old={2}", num2, p1, num);
				p1 = num2 - num;
				if (p1 <= 0)
				{
					return;
				}
			}
		}
		int num3 = p1 + num;
		m_dcBase._0024Dte(num3);
		_0024OrB("AddSweepAvailableCount, old={0} addValue={1} new={2} canExceedLimit={3}", num, p1, num3, p2);
	}

	public bool _0024wGD(int p1, int p2, out int p3)
	{
		p3 = 0;
		AbysslChallengeLevelBase abysslChallengeLevelBase = _0024TGD<AbysslChallengeLevelBase>(p1);
		if (abysslChallengeLevelBase == null || p2 < 0)
		{
			p3 = 4002;
			return false;
		}
		abysslChallengeLevelBase._0024nvc(p2);
		return true;
	}

	public void _0024WGD()
	{
		_0024SlB((AbysslChallengeLevelBase p1) =>
		{
			p1._0024QnE();
		});
	}

	public bool _0024xGD(List<int> p1, out int p2)
	{
		p2 = 0;
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024ete();
		if (abyssChallengeRoundInfo == null)
		{
			p2 = 15104;
			return false;
		}
		ConfigDataAbysslChallengeBattlePoolInfo configDataAbysslChallengeBattlePoolInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeBattlePoolInfo(abyssChallengeRoundInfo.FirstBattlePoolId);
		if (configDataAbysslChallengeBattlePoolInfo == null)
		{
			p2 = 3101;
			return false;
		}
		List<int> list = new List<int>();
		foreach (int item in p1)
		{
			if (configDataAbysslChallengeBattlePoolInfo.BattleAchIds.Contains(item))
			{
				list.Add(item);
			}
		}
		m_dcBase._0024Gte(list);
		return true;
	}

	public bool _0024XGD(int p1, out int p2)
	{
		p2 = 0;
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024ete();
		if (abyssChallengeRoundInfo == null)
		{
			p2 = 15104;
			return false;
		}
		if (p1 > m_dcBase._0024Ite())
		{
			List<CharSimpleInfo> list = new List<CharSimpleInfo>();
			List<PlayerTeamBattleFormationInfo.ReInforceItem> list2 = new List<PlayerTeamBattleFormationInfo.ReInforceItem>();
			if (abyssChallengeRoundInfo.SecondCompetedInfo != null)
			{
				list.AddRange(abyssChallengeRoundInfo.SecondCompetedInfo.CharSimpleInfos);
				list2.AddRange(abyssChallengeRoundInfo.SecondCompetedInfo.ReInforceSkills);
			}
			m_dcBase._0024jte(p1, list, list2);
			_0024hhD();
			GameEventDefault p3 = new GameEventDefault(GameEventIdDefine.AbysslChallengeNewTopDamage, abyssChallengeRoundInfo.Round, p1, abyssChallengeRoundInfo.RankTypeP1);
			m_compEventPipeBase._0024StD(p3);
		}
		int p4 = _0024HhD(p1);
		m_dcBase._0024kte(p4, p2: false);
		return true;
	}

	public void _0024yGD(AbysslChallengeOpenLevelInfo p1)
	{
		_0024SlB((AbysslChallengeLevelBase abysslChallengeLevelBase) =>
		{
			abysslChallengeLevelBase._0024Nvc(p1);
		});
	}

	public bool _0024YGD(int p1, out int p2)
	{
		p2 = 0;
		if (_0024vGD() + p1 > _0024UGD())
		{
			p2 = 12304;
			return false;
		}
		return true;
	}

	public bool _0024zGD(int p1, out int p2)
	{
		p2 = 0;
		ConfigDataAbysslChallengeLevelInfo configDataAbysslChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeLevelInfo(p1);
		if (configDataAbysslChallengeLevelInfo == null)
		{
			p2 = -33;
			return false;
		}
		if (_0024tGD() && configDataAbysslChallengeLevelInfo.ChallengeType == AbysslChallengeType.AbysslChallengeType_Hard)
		{
			p2 = -33;
			return false;
		}
		IAbysslChallengeLevelBase abysslChallengeLevelBase = _0024TGD<IAbysslChallengeLevelBase>(p1);
		if (abysslChallengeLevelBase == null)
		{
			p2 = -33;
			return false;
		}
		if (!abysslChallengeLevelBase._0024bNE())
		{
			p2 = 12300;
			return false;
		}
		if (!m_compConditionBase._0024cQD(configDataAbysslChallengeLevelInfo.Conditions, out p2))
		{
			return false;
		}
		if (configDataAbysslChallengeLevelInfo.Energy > 0 && !m_compBasicCtxBase._0024BJD(configDataAbysslChallengeLevelInfo.Energy))
		{
			p2 = 2005;
			return false;
		}
		return true;
	}

	public void _0024ZGD(int p1)
	{
		IAbysslChallengeLevelBase abysslChallengeLevelBase = _0024TGD<IAbysslChallengeLevelBase>(p1);
		m_compBattleBase._0024LKd(BattleType.BattleType_AbysslChallenge, p1, abysslChallengeLevelBase._0024znE().BattleSceneId);
		m_operateLog.OutputFightOperateLog(p1, BattleType.BattleType_AbysslChallenge, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	public void _0024ahD(int p1, BattleRecord p2, BattleResultStatInfo p3)
	{
		bool flag = p2._0024hfb(m_compBasicCtxBase._0024qkD());
		int num = p3._0024Tfb(m_compBasicCtxBase._0024qkD());
		AbysslChallengeLevelBase abysslChallengeLevelBase = _0024TGD<AbysslChallengeLevelBase>(p1);
		ConfigDataAbysslChallengeLevelInfo configDataAbysslChallengeLevelInfo = abysslChallengeLevelBase._0024znE();
		BattleStatisticsInfo battleStatisticsInfo = p3._0024Sfb();
		if (flag)
		{
			if (num > abysslChallengeLevelBase._0024SnE())
			{
				IEnumerable<CharSimpleInfo> p4 = p3._0024Rfb(m_compBasicCtxBase._0024qkD()).Select((int p8, int num5) => m_compCharacterBase._0024snD(p8)._0024pMD());
				List<PlayerTeamBattleFormationInfo.ReInforceItem> p5 = m_compBattleBase._0024Jld(p2);
				abysslChallengeLevelBase._0024dNE(num, p4, p5);
				_0024OrB("OnAbysslChallengeBattleFinish::SetTopDamage, levelId={0} damage={1}", p1, num);
				int num2 = abysslChallengeLevelBase._0024rnE();
				if (num2 < num)
				{
					num2 = num;
				}
				GameEventDefault p6 = new GameEventDefault(GameEventIdDefine.AbysslChallengeTopDamage, p1, num, num2);
				m_compEventPipeBase._0024StD(p6);
			}
			int num3 = num;
			if (abysslChallengeLevelBase._0024rnE() > num3)
			{
				num3 = abysslChallengeLevelBase._0024rnE();
			}
			int num4 = abysslChallengeLevelBase._0024ynE(num3);
			if (num4 > abysslChallengeLevelBase._0024xnE())
			{
				abysslChallengeLevelBase._0024Mvc(num4);
			}
			if (configDataAbysslChallengeLevelInfo.PlayerExp > 0)
			{
				m_compBasicCtxBase._0024dkD(configDataAbysslChallengeLevelInfo.PlayerExp, GameFunctionType.GameFunctionType_AbysslChallenge, p1.ToString());
			}
			if (configDataAbysslChallengeLevelInfo.CharExp > 0)
			{
				foreach (int item in p3._0024Rfb(m_compBasicCtxBase._0024qkD()))
				{
					m_compCharacterBase._0024unD(item, configDataAbysslChallengeLevelInfo.CharExp, GameFunctionType.GameFunctionType_AbysslChallenge);
				}
			}
			if (configDataAbysslChallengeLevelInfo.Energy > 0)
			{
				m_compBasicCtxBase._0024DkD(-configDataAbysslChallengeLevelInfo.Energy, GameFunctionType.GameFunctionType_AbysslChallenge, p3: true, p1.ToString());
			}
			m_compBattleBase._0024Eld(BattleType.BattleType_AbysslChallenge, p2, battleStatisticsInfo);
		}
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.AbysslChallengeBattleFinish, p1));
		m_compBattleBase._0024rKd();
		Dictionary<string, object> dictionary = p2._0024jfb();
		string p7;
		if (dictionary == null)
		{
			p7 = $"{{\"damage\":{num}}}";
		}
		else
		{
			dictionary.Add("damage", num);
			p7 = JsonConvert.SerializeObject(dictionary);
		}
		m_operateLog.OutputFightOperateLog(p1, BattleType.BattleType_AbysslChallenge, p2.m_controlTypes.get_Item(0), flag ? BattleResult.Win : BattleResult.Fail, p2, battleStatisticsInfo, abysslChallengeLevelBase._0024ynE(num), null, p7);
	}

	public bool _0024AhD(int p1, int p2, out int p3)
	{
		p3 = 0;
		IAbysslChallengeLevelBase abysslChallengeLevelBase = _0024TGD<IAbysslChallengeLevelBase>(p1);
		if (abysslChallengeLevelBase == null)
		{
			p3 = -33;
			return false;
		}
		if (p2 <= 0)
		{
			p3 = -33;
			return false;
		}
		ConfigDataAbysslChallengeLevelInfo configDataAbysslChallengeLevelInfo = abysslChallengeLevelBase._0024znE();
		if (_0024tGD() && configDataAbysslChallengeLevelInfo.ChallengeType == AbysslChallengeType.AbysslChallengeType_Hard)
		{
			p3 = -33;
			return false;
		}
		if (!abysslChallengeLevelBase._0024ANE(out p3))
		{
			return false;
		}
		if (configDataAbysslChallengeLevelInfo.SweepEnergy > 0 && !m_compBasicCtxBase._0024BJD(configDataAbysslChallengeLevelInfo.SweepEnergy * p2))
		{
			p3 = 2005;
			return false;
		}
		return true;
	}

	public void _0024bhD(int p1, int p2)
	{
		IAbysslChallengeLevelBase abysslChallengeLevelBase = _0024TGD<IAbysslChallengeLevelBase>(p1);
		ConfigDataAbysslChallengeLevelInfo configDataAbysslChallengeLevelInfo = abysslChallengeLevelBase._0024znE();
		if (configDataAbysslChallengeLevelInfo.SweepPlayerExp > 0)
		{
			m_compBasicCtxBase._0024dkD(configDataAbysslChallengeLevelInfo.SweepPlayerExp * p2, GameFunctionType.GameFunctionType_AbysslChallenge, p1.ToString());
		}
		if (configDataAbysslChallengeLevelInfo.SweepEnergy > 0)
		{
			m_compBasicCtxBase._0024DkD(-configDataAbysslChallengeLevelInfo.SweepEnergy * p2, GameFunctionType.GameFunctionType_AbysslChallenge, p3: false, abysslChallengeLevelBase._0024qnE().ToString());
		}
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.AbysslChallengeSweepFinish, p1));
		m_operateLog.OutputFightOperateLog(p1, BattleType.BattleType_AbysslChallenge, BattleControlType.BattleControlType_Raid, BattleResult.Win);
	}

	public DateTime _0024BhD()
	{
		return m_compBasicCtxBase._0024PUd();
	}

	public string _0024chD()
	{
		return m_compBasicCtxBase._0024qkD();
	}

	private void _0024ChD(string p1, params object[] p2)
	{
		_0024OrB(p1, p2);
	}

	void IAbysslChallengeLevelEnvBase._0024NhD(string p1, params object[] p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ChD
		this._0024ChD(p1, p2);
	}

	private void _0024dhD(string p1, params object[] p2)
	{
		_0024PrB(p1, p2);
	}

	void IAbysslChallengeLevelEnvBase._0024ohD(string p1, params object[] p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dhD
		this._0024dhD(p1, p2);
	}

	protected void _0024SlB<T>(Action<T> p1) where T : IAbysslChallengeLevelBase
	{
		foreach (T item in _0024uGD<T>())
		{
			p1(item);
		}
	}

	protected virtual void _0024DhD()
	{
		if (m_compFuncOpenBase._0024DVD(GameFunctionType.GameFunctionType_AbysslChallenge))
		{
			int p = ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeInfo().FirstOrDefault().Value.SweepAddNum + m_compResourceBase._0024dAe(MonthCardEffectType.MonthCardEffectType_AbyssChallengeSweepDailyRecoverTimes);
			_0024VGD(p);
		}
	}

	protected void _0024tlB()
	{
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024ete();
		if (abyssChallengeRoundInfo != null)
		{
			DateTime dateTime = m_compBasicCtxBase._0024PUd();
			if (dateTime >= abyssChallengeRoundInfo.NextWeeklyRefreshTime)
			{
				_0024zlB();
				DateTime p = UnnaturalTimeCalculator._0024CNb(dateTime, abyssChallengeRoundInfo.StartTime.DayOfWeek, abyssChallengeRoundInfo.StartTime.Hour);
				m_dcBase._0024mte(p);
			}
		}
	}

	protected void _0024TlB(GameFunctionType p1)
	{
		if (p1 == GameFunctionType.GameFunctionType_AbysslChallenge)
		{
			int sweepInitialNum = ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeInfo().FirstOrDefault().Value.SweepInitialNum;
			_0024VGD(sweepInitialNum);
		}
	}

	protected void _0024ulB(int p1, bool p2)
	{
		if (!p2)
		{
			int num = m_compResourceBase._0024Bme(MonthCardEffectType.MonthCardEffectType_AbyssChallengeSweepDailyRecoverTimes, p1);
			if (num != 0)
			{
				_0024VGD(num, p2: true);
			}
		}
	}

	public void _0024ehD(AbyssChallengeRoundGlobalInfo p1)
	{
		_0024OrB("[NewHard] - SyncAbysslChallengeCurRoundInfo Round:{0}", p1?.Round ?? 0);
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024ete();
		if (abyssChallengeRoundInfo != null && p1 != null && abyssChallengeRoundInfo.Round == p1.Round)
		{
			if (abyssChallengeRoundInfo.NextWeeklyRefreshTime == DateTime.MinValue)
			{
				DateTime p2 = UnnaturalTimeCalculator._0024CNb(m_compBasicCtxBase._0024PUd(), abyssChallengeRoundInfo.StartTime.DayOfWeek, abyssChallengeRoundInfo.StartTime.Hour);
				m_dcBase._0024mte(p2);
			}
			return;
		}
		int num = 0;
		if (abyssChallengeRoundInfo != null)
		{
			num = abyssChallengeRoundInfo.Round;
		}
		if (p1 == null)
		{
			m_dcBase._0024Ete(null);
			return;
		}
		AbyssChallengeRoundInfo roundInfo = new AbyssChallengeRoundInfo();
		roundInfo._0024Eeb(p1);
		roundInfo.SecondPosEffects.FindAll((AbyssChallengePosEffectInfo abyssChallengePosEffectInfo) =>
		{
			roundInfo.SecondFormationCharIds.Add(0);
			return false;
		});
		m_dcBase._0024Ete(roundInfo);
		DateTime p3 = UnnaturalTimeCalculator._0024CNb(m_compBasicCtxBase._0024PUd(), roundInfo.StartTime.DayOfWeek, roundInfo.StartTime.Hour);
		m_dcBase._0024mte(p3);
		int num2 = m_dcBase._0024Jte();
		int num3 = num2;
		_0024OrB("[NewHard] - SyncAbysslChallengeCurRoundInfo Enter New Round:{0} oldRound:{1} oldSweepId:{2} newSweepId:{3}", roundInfo.Round, num, num2, num3);
	}

	public AbyssChallengeRoundInfo _0024EhD()
	{
		return m_dcBase._0024ete();
	}

	protected bool _0024UlB(int p1, out int p2)
	{
		p2 = 0;
		if (ConfigDataAbysslChallengeExtInfo.Default == null)
		{
			p2 = 3101;
			return false;
		}
		if (!_0024tGD())
		{
			p2 = 15101;
			return false;
		}
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024ete();
		if (abyssChallengeRoundInfo == null || abyssChallengeRoundInfo.Round != p1)
		{
			p2 = -33;
			return false;
		}
		if (abyssChallengeRoundInfo._0024geb() == null || abyssChallengeRoundInfo._0024Geb() == null)
		{
			p2 = 3101;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		if (dateTime < abyssChallengeRoundInfo.StartTime || dateTime > abyssChallengeRoundInfo.EndTime)
		{
			p2 = 15102;
			return false;
		}
		if (!m_compConditionBase._0024cQD(ConfigDataAbysslChallengeExtInfo.Default.NewHardOpenConds, out p2))
		{
			return false;
		}
		return true;
	}

	public bool _0024fhD(int p1, bool p2, out int p3)
	{
		if (!_0024UlB(p1, out p3))
		{
			return false;
		}
		m_dcBase._0024ete();
		return true;
	}

	public bool _0024FhD(int p1, int p2, int p3, out int p4)
	{
		if (!_0024UlB(p1, out p4))
		{
			return false;
		}
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024ete();
		if (p2 < 0 || p2 >= abyssChallengeRoundInfo.SecondFormationCharIds.Count || p2 >= abyssChallengeRoundInfo.SecondPosEffects.Count)
		{
			p4 = -33;
		}
		if (abyssChallengeRoundInfo.SecondFormationCharIds.get_Item(p2) == p3)
		{
			p4 = 3101;
			return false;
		}
		if (p3 > 0 && _0024aLB(p3) == null)
		{
			p4 = 1026;
			return false;
		}
		return true;
	}

	protected void _0024vlB(int p1, int p2)
	{
		m_dcBase._0024ite(p1, p2);
	}

	public int _0024ghD()
	{
		return m_dcBase._0024ete()?.Round ?? 0;
	}

	public int _0024GhD(bool p1)
	{
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024ete();
		if (abyssChallengeRoundInfo == null)
		{
			return 0;
		}
		int result = abyssChallengeRoundInfo.SecondBattleSceneId;
		if (p1)
		{
			result = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeBattlePoolInfo(abyssChallengeRoundInfo.FirstBattlePoolId)?.BattleSceneId ?? 0;
		}
		return result;
	}

	protected void _0024VlB(int p1, bool p2)
	{
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024ete();
		if (abyssChallengeRoundInfo != null)
		{
			int num = _0024GhD(p2);
			m_compBattleBase._0024LKd(BattleType.BattleType_AbysslChallengeNewHard, p1, num, p2 ? 1 : 0);
			string p3 = $"{{\"round\":{abyssChallengeRoundInfo.Round}}}";
			m_operateLog.OutputFightOperateLog(num, BattleType.BattleType_AbysslChallengeNewHard, BattleControlType.BattleControlType_Mone, BattleResult.Start, null, null, null, null, p3);
		}
	}

	protected int _0024wlB()
	{
		return m_compBattleBase._0024KKd(0);
	}

	protected int _0024WlB()
	{
		return m_compBattleBase._0024KKd(1);
	}

	protected bool _0024xlB()
	{
		return m_compBattleBase._0024KKd(2) == 1;
	}

	protected void _0024XlB(BattleRecord p1, BattleResultStatInfo p2)
	{
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024ete();
		if (abyssChallengeRoundInfo == null)
		{
			return;
		}
		bool flag = _0024xlB();
		bool flag2 = p1._0024hfb(m_compBasicCtxBase._0024qkD());
		int num = 0;
		if (flag2)
		{
			if (flag)
			{
				IEnumerable<CharSimpleInfo> p3 = p2._0024Rfb(m_compBasicCtxBase._0024qkD()).Select((int p10, int num2) => _0024aLB(p10)._0024pMD());
				m_dcBase._0024Hte(p3);
				m_dcBase._0024Gte(p2.m_completedAchievementIds);
				m_dcBase._0024Fte();
			}
			else
			{
				num = p2._0024Tfb(m_compBasicCtxBase._0024qkD());
				if (num > m_dcBase._0024Ite())
				{
					IEnumerable<CharSimpleInfo> p4 = p2._0024Rfb(m_compBasicCtxBase._0024qkD()).Select((int p10, int num2) => _0024aLB(p10)._0024pMD());
					List<PlayerTeamBattleFormationInfo.ReInforceItem> p5 = m_compBattleBase._0024Jld(p1);
					m_dcBase._0024jte(num, p4, p5);
					_0024hhD();
					GameEventDefault p6 = new GameEventDefault(GameEventIdDefine.AbysslChallengeNewTopDamage, abyssChallengeRoundInfo.Round, num, abyssChallengeRoundInfo.RankTypeP1);
					m_compEventPipeBase._0024StD(p6);
				}
				int p7 = _0024HhD(num);
				m_dcBase._0024kte(p7, p2: false);
			}
			m_compBattleBase._0024Eld(BattleType.BattleType_AbysslChallengeNewHard, p1, p2._0024Sfb());
		}
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.AbysslChallengeNewBattleFinish, abyssChallengeRoundInfo.Round, flag ? 1 : 0));
		int p8 = _0024GhD(flag);
		Dictionary<string, object> dictionary = p1._0024jfb();
		if (dictionary == null)
		{
			dictionary = new Dictionary<string, object>();
		}
		dictionary.Add("damage", num);
		dictionary.Add("round", abyssChallengeRoundInfo.Round);
		string p9 = JsonConvert.SerializeObject(dictionary);
		m_operateLog.OutputFightOperateLog(p8, BattleType.BattleType_AbysslChallengeNewHard, p1.m_controlTypes.get_Item(0), flag2 ? BattleResult.Win : BattleResult.Fail, p1, p2._0024Sfb(), num, null, p9);
		m_compBattleBase._0024rKd();
	}

	protected virtual void _0024hhD()
	{
	}

	public int _0024HhD(int p1)
	{
		List<ConfigDataAbysslChallengeSweepInfo> sweepGroupInfo = ConfigDataAbysslChallengeExtInfo.Default.GetSweepGroupInfo();
		int result = 0;
		for (int i = 0; i < sweepGroupInfo.Count; i++)
		{
			ConfigDataAbysslChallengeSweepInfo configDataAbysslChallengeSweepInfo = sweepGroupInfo.get_Item(i);
			if (p1 < configDataAbysslChallengeSweepInfo.StageDamage)
			{
				break;
			}
			result = configDataAbysslChallengeSweepInfo.ID;
		}
		return result;
	}

	public IEnumerable<int> _0024ihD()
	{
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024ete();
		if (abyssChallengeRoundInfo == null)
		{
			yield break;
		}
		ConfigDataAbysslChallengeBattlePoolInfo configDataAbysslChallengeBattlePoolInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeBattlePoolInfo(abyssChallengeRoundInfo.FirstBattlePoolId);
		if (configDataAbysslChallengeBattlePoolInfo == null)
		{
			yield break;
		}
		foreach (int aid in m_dcBase._0024hte())
		{
			int num = configDataAbysslChallengeBattlePoolInfo.BattleAchIds.FindIndex((int p1) => p1 == aid);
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

	public bool _0024IhD(int p1, out int p2)
	{
		if (!_0024UlB(p1, out p2))
		{
			return false;
		}
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024ete();
		ConfigDataAbysslChallengeSweepInfo configDataAbysslChallengeSweepInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeSweepInfo(m_dcBase._0024Jte());
		if (configDataAbysslChallengeSweepInfo == null)
		{
			p2 = 15107;
			return false;
		}
		if (_0024jhD(configDataAbysslChallengeSweepInfo, abyssChallengeRoundInfo.StartTime) == null)
		{
			p2 = 15108;
			return false;
		}
		if (abyssChallengeRoundInfo.WeekSweepTimes >= ConfigDataAbysslChallengeExtInfo.Default.NewHardSweepNum)
		{
			p2 = 15106;
			return false;
		}
		if (configDataAbysslChallengeSweepInfo.SweepEnergy > 0 && !m_compBasicCtxBase._0024BJD(configDataAbysslChallengeSweepInfo.SweepEnergy))
		{
			p2 = 2005;
			return false;
		}
		return true;
	}

	public WeekDropInfo _0024jhD(ConfigDataAbysslChallengeSweepInfo p1, DateTime p2)
	{
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		foreach (WeekDropInfo weekDropInfo in p1.WeekDropInfos)
		{
			DateTime dateTime2 = p2.AddDays(weekDropInfo.StartWeek * 7);
			if (dateTime < dateTime2)
			{
				return weekDropInfo;
			}
		}
		return null;
	}

	protected MCardWeekExtDropInfo _0024ylB(ConfigDataAbysslChallengeSweepInfo p1, DateTime p2)
	{
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		foreach (MCardWeekExtDropInfo item in p1.MCardWeekExtDropInfo)
		{
			DateTime dateTime2 = p2.AddDays(item.StartWeek * 7);
			if (dateTime < dateTime2)
			{
				return item;
			}
		}
		return null;
	}

	protected void _0024YlB(int p1)
	{
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024ete();
		if (abyssChallengeRoundInfo != null)
		{
			m_dcBase._0024Kte(1);
			ConfigDataAbysslChallengeSweepInfo configDataAbysslChallengeSweepInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeSweepInfo(m_dcBase._0024Jte());
			if (configDataAbysslChallengeSweepInfo.SweepExp > 0)
			{
				m_compBasicCtxBase._0024dkD(configDataAbysslChallengeSweepInfo.SweepExp, GameFunctionType.GameFunctionType_AbysslChallengeNewHard, p1.ToString());
			}
			if (configDataAbysslChallengeSweepInfo.SweepEnergy > 0)
			{
				m_compBasicCtxBase._0024DkD(-configDataAbysslChallengeSweepInfo.SweepEnergy, GameFunctionType.GameFunctionType_AbysslChallengeNewHard, p3: false, p1.ToString());
			}
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.AbysslChallengeNewSweepFinish, m_dcBase._0024Jte()));
			int p2 = _0024GhD(p1: false);
			string p3 = $"{{\"round\":{abyssChallengeRoundInfo.Round}}}";
			m_operateLog.OutputFightOperateLog(p2, BattleType.BattleType_AbysslChallengeNewHard, BattleControlType.BattleControlType_Raid, BattleResult.Win, null, null, null, null, p3);
		}
	}

	public int _0024JhD()
	{
		return m_dcBase._0024Jte();
	}

	protected void _0024zlB()
	{
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024ete();
		if (abyssChallengeRoundInfo != null)
		{
			int weekSweepTimes = abyssChallengeRoundInfo.WeekSweepTimes;
			m_dcBase._0024lte();
			_0024OrB("[NewHard] NewHardWeeklySweepReset round:{0} oldTimes:{1} totleTimes:{2}", abyssChallengeRoundInfo.Round, weekSweepTimes, abyssChallengeRoundInfo.TotalSweepTimes);
		}
	}

	public bool _0024khD(int p1, int p2, out int p3)
	{
		if (!_0024UlB(p1, out p3))
		{
			return false;
		}
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024ete();
		if (ConfigDataAbysslChallengeExtInfo.Default.SweepRewards.FindIndex((SweepRewardInfo sweepRewardInfo) => sweepRewardInfo.Num == p2) == -1)
		{
			p3 = -33;
			return false;
		}
		if (p2 <= abyssChallengeRoundInfo.SweepRewardNum)
		{
			p3 = 15109;
			return false;
		}
		if (abyssChallengeRoundInfo.TotalSweepTimes < p2)
		{
			p3 = 15110;
			return false;
		}
		return true;
	}

	protected void _0024ZlB(int p1, int p2)
	{
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024ete();
		if (abyssChallengeRoundInfo != null)
		{
			m_dcBase._0024Lte(p2);
			ConfigDataLoader.Instance.GetConfigDataAbysslChallengeSweepInfo(m_dcBase._0024Jte());
			int p3 = _0024GhD(p1: false);
			string p4 = $"{{\"round\":{abyssChallengeRoundInfo.Round}}}";
			m_operateLog.OutputFightOperateLog(p3, BattleType.BattleType_AbysslChallengeNewHard, BattleControlType.BattleControlType_Raid, BattleResult.Win, null, null, null, null, p4);
		}
	}

	protected IStaticActor _0024aLB(int p1)
	{
		return m_compEquipSeparatorBase._0024ItD(ConfigDataAbysslChallengeExtInfo.Default.NewHardES, p1);
	}
}
