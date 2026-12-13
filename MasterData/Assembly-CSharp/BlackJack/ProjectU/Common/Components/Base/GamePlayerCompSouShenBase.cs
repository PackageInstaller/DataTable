using System;
using System.Collections.Generic;
using System.Text;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompSouShenBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompSouShenBase, IGamePlayerComp, IGamePlayerSouShenBase, IGameEventPipeListener, ICustomizedProviderForBattle, ISouShenProviderForBattle
{
	private DateTime _0024Ipb = DateTime.MinValue;

	private ISouShenDataContainerBase _0024jpb;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompEventPipeBase m_compPipeBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerMailBase m_compMailBase;

	protected IOperateLog m_operateLog;

	private readonly List<int> _0024Jpb = new List<int>();

	private Dictionary<int, SouShenGuildHallMonsterRefinerInfo> _0024kpb = new Dictionary<int, SouShenGuildHallMonsterRefinerInfo>();

	protected Dictionary<int, SouShenMissionNPCInfo> m_unlockGuildHallMissionNPCs = new Dictionary<int, SouShenMissionNPCInfo>();

	protected Dictionary<int, SouShenBossChallengeInfo> m_unlockBossChanges = new Dictionary<int, SouShenBossChallengeInfo>();

	public override string GetName()
	{
		return "SouShen";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024jpb = _0024fQB()._0024HQd();
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBattleBase = _0024fQB()._0024ypD<GamePlayerCompBattleBase>("Battle");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compConditionBase = _0024fQB()._0024ypD<IGamePlayerCompConditionBase>("Condition");
		m_compMissionBase = _0024fQB()._0024ypD<IGamePlayerCompMissionBase>("Mission");
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compMailBase = _0024fQB()._0024ypD<IGamePlayerCompMailBase>("Mail");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		m_compPipeBase._0024PsD(this);
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
		};
		m_compBagBase._0024BHD((BagItem bagItem) =>
		{
			if (bagItem != null && bagItem.ItemConfig.FunParams.Count == 1)
			{
				int num = bagItem.ItemConfig.FunParams.get_Item(0);
				ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(num);
				if (configDataSouShenCardInfo == null || !configDataSouShenCardInfo.IsOriginalCard())
				{
					_0024HQB("[SouShen] OnOriginalCardAdd cardId:{0} not exist, or cardType == SouShenCardType_Character", num);
				}
				else
				{
					_0024jpb._0024tHE(num, configDataSouShenCardInfo.CardType, bagItem.m_count);
					_0024gQB("[SouShen] OnOriginalCardAdd cardId:{0} cardType:{1} num:{2}", num, configDataSouShenCardInfo.CardType, bagItem.m_count);
					_0024cIc(num, bagItem.m_count, 3);
				}
			}
		}, ItemType.ItemType_SouShenOriginalCard, 0);
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_compBattleBase._0024Ikd(this);
		m_compBattleBase._0024Jkd(this);
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024QIe().ActivityType == OperationalActivityType.OperationalActivityType_SouShenActiveTask)
			{
				_0024Yne();
			}
		};
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024QIe().ActivityType == OperationalActivityType.OperationalActivityType_SouShenActiveTask)
			{
				_0024YIc(m_compBasicCtxBase._0024NTd());
			}
		};
		return true;
	}

	public override bool _0024Kvd()
	{
		if (!base._0024Kvd())
		{
			return false;
		}
		_0024rIc();
		_0024sIc();
		_0024tIc();
		return true;
	}

	public override void _0024ZVd()
	{
		base._0024ZVd();
		if (m_compBasicCtxBase != null)
		{
			m_compBasicCtxBase.EventOnDailyRefresh -= () =>
			{
			};
		}
		if (m_compBagBase != null)
		{
			m_compBagBase._0024cHD((BagItem bagItem) =>
			{
				if (bagItem != null && bagItem.ItemConfig.FunParams.Count == 1)
				{
					int num = bagItem.ItemConfig.FunParams.get_Item(0);
					ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(num);
					if (configDataSouShenCardInfo == null || !configDataSouShenCardInfo.IsOriginalCard())
					{
						_0024HQB("[SouShen] OnOriginalCardAdd cardId:{0} not exist, or cardType == SouShenCardType_Character", num);
					}
					else
					{
						_0024jpb._0024tHE(num, configDataSouShenCardInfo.CardType, bagItem.m_count);
						_0024gQB("[SouShen] OnOriginalCardAdd cardId:{0} cardType:{1} num:{2}", num, configDataSouShenCardInfo.CardType, bagItem.m_count);
						_0024cIc(num, bagItem.m_count, 3);
					}
				}
			}, ItemType.ItemType_SouShenOriginalCard, 0);
		}
		if (m_compOperationalActivityBase == null)
		{
			return;
		}
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024QIe().ActivityType == OperationalActivityType.OperationalActivityType_SouShenActiveTask)
			{
				_0024Yne();
			}
		};
		m_compOperationalActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024QIe().ActivityType == OperationalActivityType.OperationalActivityType_SouShenActiveTask)
			{
				_0024YIc(m_compBasicCtxBase._0024NTd());
			}
		};
	}

	public override void _0024DUd(uint _1)
	{
		base._0024DUd(_1);
		_0024Tic();
	}

	private void _0024Tic()
	{
		if (_0024Ipb == DateTime.MinValue)
		{
			_0024Ipb = _0024uic(_0024Ipb);
			_0024cbD();
		}
		if (m_compBasicCtxBase._0024NTd() >= _0024Ipb)
		{
			_0024cbD();
			_0024Ipb = _0024uic(_0024Ipb);
		}
	}

	private DateTime _0024uic(DateTime _1)
	{
		if (_1 == DateTime.MinValue)
		{
			return UnnaturalTimeCalculator._0024WMb(m_compBasicCtxBase._0024NTd(), ConfigDataSouShenPVPConstInfo.ConstValue.WeekRewardDay, ConfigDataSouShenPVPConstInfo.ConstValue.WeekRewardHour);
		}
		return _1.AddDays(7.0);
	}

	protected virtual void _0024cbD()
	{
	}

	public bool _0024iEe(SouShenAchieveType _1, out int _1)
	{
		_1 = 0;
		if (_0024jEe(_1))
		{
			_1 = 13856;
			return false;
		}
		ConfigDataSouShenAchieveTypeRewardInfo configDataSouShenAchieveTypeRewardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenAchieveTypeRewardInfo((int)_1);
		if (configDataSouShenAchieveTypeRewardInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (_0024IEe(_1) < configDataSouShenAchieveTypeRewardInfo.NeedPoint)
		{
			_1 = 13855;
			return false;
		}
		return true;
	}

	public int _0024IEe(SouShenAchieveType _1)
	{
		return _0024jpb._0024AiE(_1);
	}

	public bool _0024jEe(SouShenAchieveType _1)
	{
		return _0024jpb._0024ZHE(_1);
	}

	public bool _0024JEe(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataSouShenStoreSweepInfo configDataSouShenStoreSweepInfo = ConfigDataLoader.Instance.GetConfigDataSouShenStoreSweepInfo(_1);
		if (configDataSouShenStoreSweepInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (configDataSouShenStoreSweepInfo.ActivityID != 0 && m_compOperationalActivityBase._0024wYD(configDataSouShenStoreSweepInfo.ActivityID, ActivtyOpenLimitFlag.InOperation) == null)
		{
			_1 = 5010;
			return false;
		}
		if (configDataSouShenStoreSweepInfo.UnlockMainProgress != 0 && !_0024MEe(configDataSouShenStoreSweepInfo.UnlockMainProgress))
		{
			_1 = 13867;
			return false;
		}
		if (configDataSouShenStoreSweepInfo.UseEnergy > 0 && !m_compBasicCtxBase._0024ZiD(configDataSouShenStoreSweepInfo.UseEnergy))
		{
			_1 = 2005;
			return false;
		}
		return true;
	}

	protected void _0024Uic(SouShenAchieveType _1)
	{
		_0024jpb._0024zHE(_1);
	}

	protected void _0024vic(int _1)
	{
		ConfigDataSouShenStoreSweepInfo configDataSouShenStoreSweepInfo = ConfigDataLoader.Instance.GetConfigDataSouShenStoreSweepInfo(_1);
		if (configDataSouShenStoreSweepInfo.PlayerExp > 0)
		{
			m_compBasicCtxBase._0024bjD(configDataSouShenStoreSweepInfo.PlayerExp, GameFunctionType.GameFunctionType_SouShen, _1.ToString());
		}
		if (configDataSouShenStoreSweepInfo.UseEnergy > 0)
		{
			m_compBasicCtxBase._0024BjD(-configDataSouShenStoreSweepInfo.UseEnergy, GameFunctionType.GameFunctionType_SouShen, _1: false, _1.ToString());
		}
	}

	protected void _0024Vic(int _1)
	{
		foreach (KeyValuePair<int, ConfigDataSouShenAchieveInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenAchieveInfo())
		{
			if (item.Value.RelateMission == _1)
			{
				ConfigDataSouShenAchieveRarityTypeInfo rarityConfCache = item.Value.RarityConfCache;
				if (rarityConfCache != null)
				{
					_0024jpb._0024aiE(item.Value.AchieveType, _0024jpb._0024AiE(item.Value.AchieveType) + rarityConfCache.AchievePoint);
				}
			}
		}
	}

	public void _0024LEe(SouShenCardGroupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		int num = _1._0024QLb();
		if (num > 0)
		{
			ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(num);
			if (configDataSouShenMonsterRefinerInfo != null)
			{
				IStaticActor staticActor = m_compCharacterBase._0024qmD(configDataSouShenMonsterRefinerInfo.CharacterId);
				if (staticActor != null)
				{
					_1.MonsterRefinerSkinId = staticActor._0024NIC();
				}
			}
		}
		foreach (KeyValuePair<int, SouShenCardGroupCharacterInfo> characterCard in _1.CharacterCards)
		{
			int key = characterCard.Key;
			ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(key);
			if (configDataSouShenCharacterCardInfo != null)
			{
				IStaticActor staticActor2 = m_compCharacterBase._0024qmD(configDataSouShenCharacterCardInfo.CharacterId);
				if (staticActor2 != null)
				{
					characterCard.Value.SkinId = staticActor2._0024NIC();
				}
			}
		}
	}

	protected SouShenCardGroupInfo _0024wic()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024jpb._0024lHE();
		if (souShenGuildHallInfo == null)
		{
			return null;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = _0024jpb._0024nHE(souShenGuildHallInfo.BattleSelectCardGroupId);
		if (souShenCardGroupInfo == null || !souShenCardGroupInfo._0024iLb())
		{
			return null;
		}
		return souShenCardGroupInfo._0024hLb();
	}

	public bool _0024GEe(bool _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024see(out _1))
		{
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		int _2 = 0;
		if (!_0024Wic(_1, _1, _1, _1: true, out var _, out _2, out _1))
		{
			return false;
		}
		return true;
	}

	private bool _0024Wic(bool _1, int _1, int _1, bool _1, out BattleType _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = BattleType.BattleType_None;
		_1 = 0;
		if (_1)
		{
			SouShenGuildHallInfo souShenGuildHallInfo = _0024jpb._0024lHE();
			if (souShenGuildHallInfo == null)
			{
				_1 = 13801;
				return false;
			}
			switch (_1)
			{
			case 1:
			{
				_1 = BattleType.BattleType_SouShenBoss;
				SouShenBossChallengeInfo souShenBossChallengeInfo = souShenGuildHallInfo._0024wLb(_1);
				if (souShenBossChallengeInfo == null)
				{
					_1 = 13838;
					return false;
				}
				if (!souShenBossChallengeInfo.Unlocked)
				{
					_1 = 13839;
					return false;
				}
				_1 = souShenBossChallengeInfo.BossChallengeInfoConf.BattleSceneId;
				break;
			}
			case 2:
				_1 = BattleType.BattleType_SouShenMonsterRefiner;
				if (!_0024See(out _1))
				{
					return false;
				}
				if (_1)
				{
					SouShenGuildHallMonsterRefinerInfo value = null;
					if (!souShenGuildHallInfo.OnlinedMonsterRefiners.TryGetValue(_1, out value))
					{
						_1 = 13840;
						return false;
					}
					_1 = value.GuildHallMonsterRefinerConf.BattleSceneId;
				}
				else
				{
					SouShenGuildHallMonsterRefinerInfo souShenGuildHallMonsterRefinerInfo = souShenGuildHallInfo._0024ULb(_1);
					if (souShenGuildHallMonsterRefinerInfo == null)
					{
						_1 = 13835;
						return false;
					}
					_1 = souShenGuildHallMonsterRefinerInfo.GuildHallMonsterRefinerConf.BattleSceneId;
				}
				break;
			default:
				_1 = -33;
				return false;
			}
		}
		else if (!_0024FIc(_1, out _1, out _1, out _1))
		{
			return false;
		}
		return true;
	}

	protected void _0024xic(bool _1, int _1, int _1)
	{
		BattleType _2 = BattleType.BattleType_None;
		int _3 = 0;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int _4 = 0;
		int _5 = 0;
		if (_1)
		{
			num = 1;
			SouShenGuildHallInfo souShenGuildHallInfo = _0024jpb._0024lHE();
			if (souShenGuildHallInfo == null)
			{
				return;
			}
			switch (_1)
			{
			case 1:
			{
				_2 = BattleType.BattleType_SouShenBoss;
				SouShenBossChallengeInfo souShenBossChallengeInfo = souShenGuildHallInfo._0024wLb(_1);
				_3 = souShenBossChallengeInfo.BossChallengeInfoConf.BattleSceneId;
				num2 = _1;
				num3 = souShenBossChallengeInfo.Id;
				break;
			}
			case 2:
			{
				_2 = BattleType.BattleType_SouShenMonsterRefiner;
				SouShenGuildHallMonsterRefinerInfo value = null;
				souShenGuildHallInfo.OnlinedMonsterRefiners.TryGetValue(_1, out value);
				_3 = value.GuildHallMonsterRefinerConf.BattleSceneId;
				num2 = _1;
				num3 = value.ID;
				_4 = value.ID;
				m_operateLog.OutputSouShenLuanKong(souShenGuildHallInfo.DLCTime.DayPeriod, value.ID, 1, null, null, null, 0, 0);
				break;
			}
			}
		}
		else
		{
			num = 2;
			num2 = _1;
			_0024NEe(_1, out _2, out _3, out _4, out _5);
			m_operateLog.OutputSouShenDitu(_1, SouShenDituStatus.StartBattle);
		}
		m_operateLog.OutputSouShenDiTuFight(1, _2, _1 ? 1 : 2, (_5 > 0) ? 1 : 2, 0, null, null);
		m_compBattleBase._0024JJd(_2, _3, num, num2, num3, _4, _5);
	}

	protected int _0024Xic()
	{
		return m_compBattleBase._0024IJd(0);
	}

	protected bool _0024yic()
	{
		return m_compBattleBase._0024IJd(1) == 1;
	}

	protected int _0024Yic()
	{
		return m_compBattleBase._0024IJd(2);
	}

	protected int _0024zic()
	{
		return m_compBattleBase._0024IJd(3);
	}

	protected int _0024Zic()
	{
		return m_compBattleBase._0024IJd(4);
	}

	public int _0024mEe()
	{
		return m_compBattleBase._0024IJd(5);
	}

	public bool _0024hEe(BattleRecord _1, out int _1)
	{
		_1 = 0;
		if (!_0024see(out _1))
		{
			return false;
		}
		if (_1 == null)
		{
			_1 = -33;
			return false;
		}
		int num = _0024Xic();
		bool flag = _0024yic();
		int num2 = _0024Yic();
		int num3 = _0024zic();
		int _2 = 0;
		if (!_0024Wic(flag, num2, num3, _1: false, out var _3, out _2, out _1))
		{
			return false;
		}
		if (num != _1.m_battleSceneId || num != _2)
		{
			_1 = 1042;
			return false;
		}
		BattleType battleType = m_compBattleBase._0024iJd();
		if (_3 != battleType)
		{
			_1 = 1041;
			return false;
		}
		return true;
	}

	public void _0024HEe(int _1)
	{
		if (_1 == 0)
		{
			_0024Jpb.Clear();
		}
		else if (ConfigDataLoader.Instance.GetConfigDataSouShenCardCustomBuf(_1) != null && !_0024Jpb.Contains(_1))
		{
			_0024Jpb.Add(_1);
		}
	}

	protected void _0024aIc(SouShenBattleResultInfo _1)
	{
		if (_1.Param1 == 1)
		{
			_0024jpb._0024yHE(_1.Param2, _1.BattleDamage);
			_0024gQB("[SouShen] GuildHallBattleFinishBase bossId:{0} ", _1.Param2);
		}
		else
		{
			if (_1.Param1 != 2)
			{
				return;
			}
			List<int> list = new List<int>();
			if (_1.RollCardIds != null && _1.RollCardIds.Count > 0)
			{
				list.AddRange(_1.RollCardIds);
			}
			DateTime dateTime = m_compBasicCtxBase._0024NTd().AddHours(ConfigDataSouShenConstInfo.ConstValue.MonsterRefinerLeaveRestore);
			_0024jpb._0024wHE(_1.Param2, dateTime, list);
			if (_1.RollCardIds != null)
			{
				foreach (int rollCardId in _1.RollCardIds)
				{
					ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(rollCardId);
					if (configDataSouShenCardInfo != null && configDataSouShenCardInfo.IsOriginalCard())
					{
						_0024jpb._0024tHE(rollCardId, configDataSouShenCardInfo.CardType, 1);
						_0024gQB("[SouShen] GuildHallBattleFinishBase Get one Card:{0} type:{1} from MonsterRefiner：{2}", rollCardId, configDataSouShenCardInfo.CardType, _1.Param2);
						_0024cIc(rollCardId, 1, 1);
						m_operateLog.OutputSouShenHunFu(1, 3, 2, rollCardId, 1);
					}
				}
			}
			_0024gQB("[SouShen] GuildHallBattleFinishBase refinerId:{0} restoreTime:{1} rolledCardIds:{2}", _1.Param2, dateTime, list.Count);
		}
	}

	protected void _0024AIc(BattleResultStatInfo _1, BattleRecord _1, List<int> _1)
	{
		BattleType battleType = m_compBattleBase._0024iJd();
		m_compBattleBase._0024Ckd(battleType, _1, _1._0024MEb());
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.SouShenBattleFinish, 5);
		objectGameEvent._0024chb(0, battleType);
		objectGameEvent._0024chb(1, _1);
		objectGameEvent._0024chb(2, _0024yic() ? 1 : 0);
		objectGameEvent._0024chb(3, _0024Yic());
		objectGameEvent._0024chb(4, _0024zic());
		m_compPipeBase._0024QsD(objectGameEvent);
		if (_1 == null)
		{
			return;
		}
		foreach (int item in _1)
		{
			m_compBattleBase._0024WJd(item);
		}
	}

	public IEnumerable<BattleType> _0024Pkd()
	{
		yield return BattleType.BattleType_SouShenMonsterRefiner;
		yield return BattleType.BattleType_SouShenBoss;
		yield return BattleType.BattleType_SouShenNormal;
	}

	private bool _0024Jne(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024qkd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Jne
		return this._0024Jne(_1, out _1);
	}

	private IEnumerable<int> _0024kne(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Qkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kne
		return this._0024kne(_1);
	}

	private BattleBase _0024Kne(BattleType _1, IPropertiesCalculaterPool _1)
	{
		if (_1 == BattleType.BattleType_SouShenBoss || _1 == BattleType.BattleType_SouShenMonsterRefiner)
		{
			return new Battle4SouShenCard(_1);
		}
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024rkd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Kne
		return this._0024Kne(_1, _1);
	}

	private void _0024lne(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024Rkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lne
		this._0024lne(_1);
	}

	private void _0024Lne(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024skd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Lne
		this._0024Lne(_1, out _1);
	}

	private BattleCamp _0024mne(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Skd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mne
		return this._0024mne(_1);
	}

	private bool _0024Mne(BattleType _1)
	{
		if (_1 == BattleType.BattleType_SouShenNormal)
		{
			return false;
		}
		return true;
	}

	bool ICustomizedProviderForBattle._0024tkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Mne
		return this._0024Mne(_1);
	}

	private bool _0024nne(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		_1 = 0;
		switch (_1)
		{
		case BattleType.BattleType_SouShenMonsterRefiner:
			if (_1 != null && _1.Count > 0)
			{
				_1 = 13844;
				return false;
			}
			break;
		case BattleType.BattleType_SouShenBoss:
			if (_1 != null && _1.Count > 0)
			{
				_1 = 13844;
				return false;
			}
			break;
		}
		return true;
	}

	bool ICustomizedProviderForBattle._0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nne
		return this._0024nne(_1, _1, out _1);
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024Nne(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Nne
		this._0024Nne(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024one(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		foreach (int item2 in _0024Jpb)
		{
			PlayerEnvironmentInfo.BuffInfo item = new PlayerEnvironmentInfo.BuffInfo
			{
				SrcType = BufSrcType.SouShenCardCustomBuf,
				BuffId = item2
			};
			_1.EnvBuffs.Add(item);
		}
	}

	void ICustomizedProviderForBattle._0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $one
		this._0024one(_1, ref _1, ref _1, _1);
	}

	private void _0024One(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $One
		this._0024One(_1, _1, ref _1, ref _1);
	}

	private void _0024pne(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pne
		this._0024pne(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024Pne(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024wkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Pne
		return this._0024Pne(_1);
	}

	private IEnumerable<BattleType> _0024qne()
	{
		yield return BattleType.BattleType_SouShenMonsterRefiner;
		yield return BattleType.BattleType_SouShenBoss;
	}

	IEnumerable<BattleType> ISouShenProviderForBattle._0024Wkd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qne
		return this._0024qne();
	}

	private bool _0024Qne(BattleType _1)
	{
		return true;
	}

	bool ISouShenProviderForBattle._0024xkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Qne
		return this._0024Qne(_1);
	}

	private void _0024rne(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		SouShenCardGroupInfo souShenCardGroupInfo = null;
		int num = _0024mEe();
		souShenCardGroupInfo = ((num <= 0) ? _0024wic() : SouShenCardGroupInfo._0024FLb(num));
		if (souShenCardGroupInfo != null)
		{
			_0024LEe(souShenCardGroupInfo);
		}
		_1.m_cardGroupInfo = souShenCardGroupInfo;
		_1.m_souShenNPCMonsterRefinerId = _0024mEe();
	}

	void ISouShenProviderForBattle._0024Xkd(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rne
		this._0024rne(_1, _1);
	}

	private bool _0024Rne(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		_1 = 0;
		if (_1 == null)
		{
			_1 = 1087;
			return false;
		}
		if (_1.m_souShenNPCMonsterRefinerId != _0024mEe())
		{
			_1 = 13846;
			return false;
		}
		SouShenCardGroupInfo cardGroupInfo = _1.m_cardGroupInfo;
		int souShenNPCMonsterRefinerId = _1.m_souShenNPCMonsterRefinerId;
		if (cardGroupInfo == null && souShenNPCMonsterRefinerId <= 0)
		{
			_1 = 13846;
			return false;
		}
		if (souShenNPCMonsterRefinerId > 0)
		{
			SouShenCardGroupInfo souShenCardGroupInfo = SouShenCardGroupInfo._0024FLb(souShenNPCMonsterRefinerId);
			_0024LEe(souShenCardGroupInfo);
			if (souShenCardGroupInfo == null || !souShenCardGroupInfo._0024oLb(cardGroupInfo))
			{
				_1 = 13841;
				return false;
			}
		}
		else
		{
			SouShenCardGroupInfo souShenCardGroupInfo2 = _0024aEe(cardGroupInfo.GroupId);
			if (souShenCardGroupInfo2 == null || !souShenCardGroupInfo2._0024iLb())
			{
				_1 = 13841;
				return false;
			}
			SouShenCardGroupInfo souShenCardGroupInfo3 = souShenCardGroupInfo2._0024hLb();
			_0024LEe(souShenCardGroupInfo3);
			if (!souShenCardGroupInfo3._0024oLb(cardGroupInfo))
			{
				_1 = 13841;
				return false;
			}
		}
		return true;
	}

	bool ISouShenProviderForBattle._0024ykd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Rne
		return this._0024Rne(_1, _1, out _1);
	}

	private bool _0024sne(BattleType _1)
	{
		return _1 == BattleType.BattleType_SouShenMonsterRefiner;
	}

	bool ISouShenProviderForBattle._0024Ykd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sne
		return this._0024sne(_1);
	}

	private void _0024Sne(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		if (_1 == BattleType.BattleType_SouShenMonsterRefiner)
		{
			_1.m_souShenNPCMonsterRefinerId = _0024Zic();
			if (m_compBattleBase._0024IJd(3) == 3)
			{
				SouShenCardGroupInfo souShenCardGroupInfo = _0024jpb._0024nHE(_1.m_souShenNPCMonsterRefinerId);
				_1.m_cardGroupInfo = souShenCardGroupInfo._0024hLb();
			}
			else
			{
				_1.m_cardGroupInfo = SouShenCardGroupInfo._0024FLb(_1.m_souShenNPCMonsterRefinerId);
			}
		}
	}

	void ISouShenProviderForBattle._0024zkd(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Sne
		this._0024Sne(_1, _1);
	}

	private bool _0024tne(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		_1 = 0;
		if (_1 == BattleType.BattleType_SouShenBoss)
		{
			if (_1 != null)
			{
				_1 = 1087;
				return false;
			}
			return true;
		}
		if (_1 == null)
		{
			_1 = 1087;
			return false;
		}
		int num = _0024Zic();
		if (_1.m_souShenNPCMonsterRefinerId != num || num <= 0)
		{
			_1 = 13842;
			return false;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = SouShenCardGroupInfo._0024FLb(num);
		if (_1.m_cardGroupInfo == null || souShenCardGroupInfo == null || !_1.m_cardGroupInfo._0024oLb(souShenCardGroupInfo))
		{
			_1 = 13842;
			return false;
		}
		return true;
	}

	bool ISouShenProviderForBattle._0024Zkd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $tne
		return this._0024tne(_1, _1, out _1);
	}

	private void _0024bIc(BagItem _1)
	{
		if (_1 != null && _1.ItemConfig.FunParams.Count == 1)
		{
			int num = _1.ItemConfig.FunParams.get_Item(0);
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(num);
			if (configDataSouShenCardInfo == null || !configDataSouShenCardInfo.IsOriginalCard())
			{
				_0024HQB("[SouShen] OnOriginalCardAdd cardId:{0} not exist, or cardType == SouShenCardType_Character", num);
				return;
			}
			_0024jpb._0024tHE(num, configDataSouShenCardInfo.CardType, _1.m_count);
			_0024gQB("[SouShen] OnOriginalCardAdd cardId:{0} cardType:{1} num:{2}", num, configDataSouShenCardInfo.CardType, _1.m_count);
			_0024cIc(num, _1.m_count, 3);
		}
	}

	private void _0024BIc(int _1)
	{
		_0024gQB("[SouShen] OnEvent - OnExploreEventComplete eventId:{0}", _1);
		_0024RIc(_1);
		_0024SIc(_1);
		_0024TIc(_1);
	}

	protected void _0024cIc(int _1, int _1, int _1)
	{
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SouShenGetOriginalCard, _1, _1, _1);
		m_compPipeBase._0024QsD(gameEventDefault);
	}

	protected void _0024CIc(int _1)
	{
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SouShenCardGroupSave, _1);
		m_compPipeBase._0024QsD(gameEventDefault);
		SouShenCardGroupInfo souShenCardGroupInfo = _0024jpb._0024nHE(_1);
		if (souShenCardGroupInfo != null)
		{
			m_operateLog.OutputSouShenFuZu(1, souShenCardGroupInfo);
		}
	}

	protected void _0024dIc(int _1, int _1, bool _1)
	{
		if (!ConfigDataLoader.Instance.IsInnerForceArcaneSkill(_1))
		{
			return;
		}
		int innerForceArcaneSkillPreSkill = ConfigDataLoader.Instance.GetInnerForceArcaneSkillPreSkill(_1);
		if (!ConfigDataLoader.Instance.IsInnerForceArcaneSkill(innerForceArcaneSkillPreSkill))
		{
			return;
		}
		ConfigDataSouShenCharacterCardInfo characterCardByCharId = ConfigDataSouShenCharacterCardInfo.GetCharacterCardByCharId(_1);
		if (characterCardByCharId == null)
		{
			return;
		}
		foreach (SouShenCardGroupInfo item in _0024jpb._0024LHE())
		{
			SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = item._0024kLb(characterCardByCharId.ID);
			if (souShenCardGroupCharacterInfo != null && souShenCardGroupCharacterInfo._0024ELb(innerForceArcaneSkillPreSkill))
			{
				_0024jpb._0024RHE(item.GroupId, souShenCardGroupCharacterInfo.Id, innerForceArcaneSkillPreSkill, _1);
				_0024CIc(item.GroupId);
			}
		}
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
	}

	public virtual List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine>
		{
			GameEventIdDefine.CompleteMission,
			GameEventIdDefine.SouShenExploreEventComplete,
			GameEventIdDefine.CharacterLearnSkill
		};
	}

	public virtual void OnEvent(GameEvent _1)
	{
		switch (_1.m_eventId)
		{
		case GameEventIdDefine.CompleteMission:
		{
			GameEventDefault gameEventDefault2 = _1 as GameEventDefault;
			_0024Vic(gameEventDefault2.m_p1);
			break;
		}
		case GameEventIdDefine.SouShenExploreEventComplete:
			if (_1 is GameEventDefault gameEventDefault3)
			{
				if (ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(gameEventDefault3.m_p1) != null)
				{
					_0024BIc(gameEventDefault3.m_p1);
					break;
				}
				_0024HQB("[SouShen] OnEvent - SouShenExploreEventComplete p1:{0} not defined", gameEventDefault3.m_p1);
			}
			break;
		case GameEventIdDefine.CharacterLearnSkill:
			if (_1 is GameEventDefault gameEventDefault)
			{
				_0024dIc(gameEventDefault.m_p1, gameEventDefault.m_p2, gameEventDefault.m_p3 == 1);
			}
			break;
		}
	}

	public bool _0024MEe(int _1)
	{
		return _0024jpb._0024BiE(_1);
	}

	public bool _0024nEe(int _1, out int _1)
	{
		if (!_0024fIc(_1, out _1))
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(_1).IsBattleEvent())
		{
			_1 = 13864;
			return false;
		}
		return true;
	}

	public bool _0024NEe(int _1, out BattleType _1, out int _1, out int _1, out int _1)
	{
		_1 = BattleType.BattleType_None;
		_1 = 0;
		_1 = 0;
		_1 = 0;
		ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(_1);
		if (configDataSouShenExploreEventInfo == null || !configDataSouShenExploreEventInfo.IsBattleEvent())
		{
			return false;
		}
		bool flag = _0024Uee()._0024cLb();
		switch (configDataSouShenExploreEventInfo.TriggerType)
		{
		case SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_BattleNormal:
			_1 = BattleType.BattleType_SouShenNormal;
			_1 = (flag ? configDataSouShenExploreEventInfo.Param2 : configDataSouShenExploreEventInfo.Param1);
			break;
		case SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_BattleMonsterRefiner:
			_1 = BattleType.BattleType_SouShenMonsterRefiner;
			_1 = (flag ? configDataSouShenExploreEventInfo.Param2 : configDataSouShenExploreEventInfo.Param1);
			_1 = configDataSouShenExploreEventInfo.Param3;
			_1 = configDataSouShenExploreEventInfo.Param4;
			break;
		case SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_BattleBoss:
			_1 = BattleType.BattleType_SouShenBoss;
			_1 = (flag ? configDataSouShenExploreEventInfo.Param2 : configDataSouShenExploreEventInfo.Param1);
			_1 = configDataSouShenExploreEventInfo.Param3;
			break;
		}
		return true;
	}

	protected bool _0024DIc(int _1)
	{
		ConfigDataSouShenExploreAreaInfo configDataSouShenExploreAreaInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreAreaInfo(_1);
		if (configDataSouShenExploreAreaInfo == null)
		{
			return false;
		}
		if (configDataSouShenExploreAreaInfo.UnlockEventId != 0 && !_0024jpb._0024BiE(configDataSouShenExploreAreaInfo.UnlockEventId))
		{
			return false;
		}
		return true;
	}

	protected bool _0024eIc(int _1, out int _1)
	{
		ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(_1);
		if (configDataSouShenExploreEventInfo == null)
		{
			_1 = 13860;
			return false;
		}
		if (!_0024DIc(configDataSouShenExploreEventInfo.Area))
		{
			_1 = 13861;
			return false;
		}
		foreach (SouShenExploreEventUnlockCondition unlockCondition in configDataSouShenExploreEventInfo.UnlockConditions)
		{
			if (!_0024EIc(_1, unlockCondition))
			{
				_1 = 13862;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	protected bool _0024EIc(int _1, SouShenExploreEventUnlockCondition _1)
	{
		switch (_1.Type)
		{
		case SouShenExploreEventUnlockType.SouShenExploreEventUnlockType_PreEvent:
			return _0024jpb._0024BiE(_1.P1);
		case SouShenExploreEventUnlockType.SouShenExploreEventUnlockType_HaveCard:
			return _0024vIc(_1.P1);
		case SouShenExploreEventUnlockType.SouShenExploreEventUnlockType_CompleteMission:
			return m_compMissionBase._0024rxD(_1.P1);
		case SouShenExploreEventUnlockType.SouShenExploreEventUnlockType_FixedTime:
		{
			if (!_0024jpb._0024diE(_1, out var _2))
			{
				return false;
			}
			return _2.AddMinutes(_1.P1) <= m_compBasicCtxBase._0024NTd();
		}
		case SouShenExploreEventUnlockType.SouShenExploreEventUnlockType_DayPeriod:
		{
			SouShenTimeInfo souShenTimeInfo = _0024Uee();
			return (_1.P1 & (1 << (int)(souShenTimeInfo.DayPeriod - 1))) != 0;
		}
		default:
			return false;
		}
	}

	private bool _0024fIc(int _1, out int _1)
	{
		if (!_0024see(out _1))
		{
			return false;
		}
		if (!_0024eIc(_1, out _1))
		{
			return false;
		}
		if (_0024MEe(_1))
		{
			_1 = 13863;
			return false;
		}
		return true;
	}

	private bool _0024FIc(int _1, out int _1, out BattleType _1, out int _1)
	{
		if (!_0024fIc(_1, out _1))
		{
			_1 = BattleType.BattleType_None;
			_1 = 0;
			return false;
		}
		if (!_0024NEe(_1, out _1, out _1, out int _2, out _2))
		{
			_1 = 13865;
			return false;
		}
		if (_1 <= 0)
		{
			_1 = 13866;
			return false;
		}
		return true;
	}

	protected void _0024gIc(int _1)
	{
		ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(_1);
		SouShenDayPeriod dayPeriod = _0024Uee().DayPeriod;
		_0024jpb._0024biE(_1);
		if (configDataSouShenExploreEventInfo.CostDayPeriods > 0)
		{
			_0024LIc(configDataSouShenExploreEventInfo.CostDayPeriods);
		}
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		_0024jpb._0024CiE(configDataSouShenExploreEventInfo.ActiveFixedTimeEvents, dateTime);
		m_compPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.SouShenExploreEventComplete, _1, (int)dayPeriod));
	}

	public bool _0024Tne(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024See(out _1))
		{
			return false;
		}
		SouShenGuildHallInfo souShenGuildHallInfo = _0024jpb._0024lHE();
		if (souShenGuildHallInfo == null)
		{
			_1 = 13802;
			return false;
		}
		if (souShenGuildHallInfo._0024ULb(_1) != null)
		{
			_1 = 13834;
			return false;
		}
		if (!_0024kpb.TryGetValue(_1, out var value))
		{
			_1 = 13835;
			return false;
		}
		_0024kpb.Remove(_1);
		_0024jpb._0024UHE(value);
		return true;
	}

	public bool _0024une(int _1, bool _1, out int _1)
	{
		_1 = 0;
		if (!_0024See(out _1))
		{
			return false;
		}
		SouShenGuildHallInfo souShenGuildHallInfo = _0024jpb._0024lHE();
		if (souShenGuildHallInfo == null)
		{
			_1 = 13802;
			return false;
		}
		if (souShenGuildHallInfo._0024ULb(_1) == null)
		{
			_1 = 13835;
			return false;
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, SouShenGuildHallMonsterRefinerInfo> onlinedMonsterRefiner in souShenGuildHallInfo.OnlinedMonsterRefiners)
		{
			list.Add(onlinedMonsterRefiner.Key);
		}
		if (_1)
		{
			if (!list.Contains(_1))
			{
				list.Add(_1);
			}
		}
		else if (list.Contains(_1))
		{
			list.Remove(_1);
		}
		_0024jpb._0024VHE(list);
		return true;
	}

	public bool _0024Une(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024See(out _1))
		{
			return false;
		}
		SouShenGuildHallInfo souShenGuildHallInfo = _0024jpb._0024lHE();
		if (souShenGuildHallInfo == null)
		{
			_1 = 13802;
			return false;
		}
		if (souShenGuildHallInfo._0024wLb(_1) != null)
		{
			return true;
		}
		if (!m_unlockBossChanges.TryGetValue(_1, out var value))
		{
			_1 = 13838;
			return false;
		}
		m_unlockBossChanges.Remove(_1);
		_0024jpb._0024XHE(value);
		return true;
	}

	public bool _0024vne(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024See(out _1))
		{
			return false;
		}
		SouShenGuildHallInfo souShenGuildHallInfo = _0024jpb._0024lHE();
		if (souShenGuildHallInfo == null)
		{
			_1 = 13802;
			return false;
		}
		if (souShenGuildHallInfo._0024VLb(_1) != null)
		{
			return true;
		}
		if (!m_unlockGuildHallMissionNPCs.TryGetValue(_1, out var value))
		{
			_1 = 13843;
			return false;
		}
		m_unlockGuildHallMissionNPCs.Remove(_1);
		_0024jpb._0024WHE(value);
		return true;
	}

	public bool _0024Vne(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024See(out _1))
		{
			return false;
		}
		if (_0024jpb._0024lHE() == null)
		{
			_1 = 13802;
			return false;
		}
		if (_1 == 0)
		{
			foreach (KeyValuePair<int, ConfigDataSouShenCardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenCardInfo())
			{
				ConfigDataSouShenCardInfo value = item.Value;
				if (value.IsOriginalCard() && !value.IsDisabled && !value.IsNPCOnly && _1 > 0)
				{
					_0024jpb._0024tHE(value.ID, value.CardType, _1);
				}
			}
		}
		else
		{
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
			if (configDataSouShenCardInfo == null || !configDataSouShenCardInfo.IsOriginalCard() || configDataSouShenCardInfo.IsDisabled || configDataSouShenCardInfo.IsNPCOnly)
			{
				_1 = 13811;
				return false;
			}
			if (_1 > 0)
			{
				_0024jpb._0024tHE(configDataSouShenCardInfo.ID, configDataSouShenCardInfo.CardType, _1);
			}
			else if (_1 < 0)
			{
				_1 *= -1;
				_0024jpb._0024THE(configDataSouShenCardInfo.ID, configDataSouShenCardInfo.CardType, _1);
				int num = _0024jpb._0024SHE(configDataSouShenCardInfo.ID, configDataSouShenCardInfo.CardType);
				foreach (SouShenCardGroupInfo value2 in _0024jpb._0024lHE().CardGroups.Values)
				{
					if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Monster)
					{
						int num2 = value2._0024jLb(configDataSouShenCardInfo.ID);
						for (int i = num; i < num2; i++)
						{
							_0024jpb._0024QHE(_1: false, value2.GroupId, configDataSouShenCardInfo.ID, _1: false);
						}
					}
					else if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Spell)
					{
						int num3 = value2._0024JLb(configDataSouShenCardInfo.ID);
						for (int j = num; j < num3; j++)
						{
							_0024jpb._0024QHE(_1: false, value2.GroupId, configDataSouShenCardInfo.ID, _1: false);
						}
					}
				}
			}
		}
		return true;
	}

	public bool _0024wne(int _1, out int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(_1) == null)
		{
			_1 = 3101;
			return false;
		}
		if (_0024MEe(_1))
		{
			_1 = 13863;
			return false;
		}
		_0024gIc(_1);
		_1 = 0;
		return true;
	}

	public void _0024Wne()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024jpb._0024lHE();
		if (souShenGuildHallInfo == null)
		{
			return;
		}
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SouShenGuildHallMonsterRefinerInfo value in souShenGuildHallInfo.WaitOnlinedMonsterRefiners.Values)
		{
			int num = value._0024sLb(dateTime);
			int count = value._0024SLb().Count;
			stringBuilder.AppendFormat("id:{0}-weight:{1}-cards:{2} ,", value.ID, num, count);
		}
		_0024gQB("[SouShen] guild hall WaitOnlinedMonsterRefiners:{0}", stringBuilder.ToString());
	}

	public bool _0024xne(int _1, out int _1)
	{
		ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(_1);
		if (configDataSouShenExploreEventInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (!_0024MEe(_1))
		{
			_1 = 13867;
			return false;
		}
		_0024jpb._0024ciE(_1);
		foreach (int activeFixedTimeEvent in configDataSouShenExploreEventInfo.ActiveFixedTimeEvents)
		{
			_0024jpb._0024DiE(activeFixedTimeEvent);
		}
		_1 = 0;
		return true;
	}

	public bool _0024Xne(int _1, out int _1)
	{
		_1 = 0;
		SouShenCardGroupInfo souShenCardGroupInfo = _0024jpb._0024nHE(_1);
		if (souShenCardGroupInfo == null)
		{
			_1 = 13810;
			return false;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("id:{0} monsterRefinerId:{1}", _1, souShenCardGroupInfo._0024QLb());
		stringBuilder.AppendLine();
		stringBuilder.AppendFormat("charactercard:");
		stringBuilder.AppendLine();
		foreach (SouShenCardGroupCharacterInfo value in souShenCardGroupInfo.CharacterCards.Values)
		{
			int num = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(value.Id).InitCost + value._0024DLb() * 100 / ConfigDataSouShenConstInfo.ConstValue.SkillPoint2Cost;
			num /= 100;
			stringBuilder.AppendFormat(" id:{0} cost:{1} [", value.Id, num);
			foreach (int activeSkillId in value.ActiveSkillIds)
			{
				stringBuilder.AppendFormat("{0} ", activeSkillId);
			}
			foreach (int passiveSkillId in value.PassiveSkillIds)
			{
				stringBuilder.AppendFormat("{0} ", passiveSkillId);
			}
			stringBuilder.AppendFormat("]");
		}
		stringBuilder.AppendLine();
		stringBuilder.AppendFormat("monstercards:");
		stringBuilder.AppendLine();
		foreach (KeyValuePair<int, int> monsterCardId in souShenCardGroupInfo.MonsterCardIds)
		{
			int num2 = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(monsterCardId.Key).InitCost / 100;
			stringBuilder.AppendFormat(" id:{0} num:{1} cost:{2}", monsterCardId.Key, monsterCardId.Value, num2);
		}
		stringBuilder.AppendLine();
		stringBuilder.AppendFormat("spellcards:");
		stringBuilder.AppendLine();
		foreach (KeyValuePair<int, int> spellCardId in souShenCardGroupInfo.SpellCardIds)
		{
			int num3 = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(spellCardId.Key).InitCost / 100;
			stringBuilder.AppendFormat(" id:{0} num:{1} cost:{2}", spellCardId.Key, spellCardId.Value, num3);
		}
		DebugUtility._0024qdb("[SouShen] CardGroup {0}", stringBuilder.ToString());
		return true;
	}

	public bool _0024see(out int _1)
	{
		_1 = 0;
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_SouShen, out _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024See(out int _1)
	{
		_1 = 0;
		if (!_0024see(out _1))
		{
			return false;
		}
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_SouShenGuildHall, out _1))
		{
			_1 = 13802;
			return false;
		}
		return true;
	}

	public bool _0024tee(out int _1)
	{
		_1 = 0;
		if (!_0024see(out _1))
		{
			return false;
		}
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_SouShenRest, out _1))
		{
			_1 = 13803;
			return false;
		}
		return true;
	}

	public bool _0024Tee(out int _1)
	{
		_1 = 0;
		if (!_0024see(out _1))
		{
			return false;
		}
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_SouShenRoll, out _1))
		{
			_1 = 13805;
			return false;
		}
		return true;
	}

	public bool _0024uee(out int _1)
	{
		_1 = 0;
		if (!_0024see(out _1))
		{
			return false;
		}
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_SouShenCardGroup, out _1))
		{
			_1 = 13804;
			return false;
		}
		return true;
	}

	public SouShenTimeInfo _0024Uee()
	{
		return _0024jpb._0024lHE()?.DLCTime;
	}

	public SouShenGuildHallInfo _0024vee()
	{
		if (!_0024See(out var _))
		{
			return null;
		}
		return _0024jpb._0024lHE();
	}

	public SouShenGuildHallMonsterRefinerInfo _0024Vee(int _1)
	{
		return _0024jpb._0024lHE()?._0024ULb(_1);
	}

	public IEnumerable<SouShenGuildHallMonsterRefinerInfo> _0024wee()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024jpb._0024lHE();
		if (souShenGuildHallInfo == null)
		{
			yield break;
		}
		foreach (SouShenGuildHallMonsterRefinerInfo item in souShenGuildHallInfo._0024vLb())
		{
			yield return item;
		}
	}

	public bool _0024Wee(out int _1)
	{
		_1 = 0;
		if (!_0024uee(out _1))
		{
			return false;
		}
		if (_0024jpb._0024MHE(ConfigDataSouShenConstInfo.ConstValue.CardGroupNumMax) <= 0)
		{
			_1 = 13809;
			return false;
		}
		return true;
	}

	protected SouShenCardGroupInfo _0024GIc(int _1)
	{
		_0024gQB("[SouShen] CardGroupNewBase new CardGroup:{0}", _1);
		SouShenCardGroupInfo result = _0024jpb._0024pHE(_1);
		_0024CIc(_1);
		return result;
	}

	public bool _0024xee(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024uee(out _1))
		{
			return false;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = _0024jpb._0024nHE(_1);
		if (souShenCardGroupInfo == null)
		{
			_1 = 13810;
			return false;
		}
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		if (_0024UIc(_1))
		{
			_1 = 13811;
			return false;
		}
		if (configDataSouShenCardInfo.CardType != SouShenCardType.SouShenCardType_Character)
		{
			_1 = 13811;
			return false;
		}
		if (!_0024iIc(souShenCardGroupInfo, _1, out _1))
		{
			return false;
		}
		return true;
	}

	protected void _0024hIc(int _1, int _1, List<int> _1, List<int> _1)
	{
		_0024gQB("[SouShen] CardGroupAddCharBase CardGroup:{0} cardId:{1}", _1, _1);
		_0024jpb._0024QHE(_1: true, _1, _1, _1: false);
		if (_1 != null)
		{
			foreach (int item in _1)
			{
				if (_0024Zee(_1, _1, item, _1: true, _1: true, out var _))
				{
					_0024lIc(_1, _1, item, true, true, false);
				}
			}
		}
		if (_1 != null)
		{
			foreach (int item2 in _1)
			{
				if (_0024Zee(_1, _1, item2, _1: false, _1: true, out var _))
				{
					_0024lIc(_1, _1, item2, false, true, false);
				}
			}
		}
		_0024CIc(_1);
	}

	public bool _0024Xee(bool _1, int _1, int _1, bool _1, out int _1)
	{
		_1 = 0;
		if (!_0024uee(out _1))
		{
			return false;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = _0024jpb._0024nHE(_1);
		if (souShenCardGroupInfo == null)
		{
			_1 = 13810;
			return false;
		}
		if (_1)
		{
			if (_1)
			{
				if (!_0024HIc(souShenCardGroupInfo, _1, out _1))
				{
					return false;
				}
			}
			else
			{
				ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
				if (_0024UIc(_1))
				{
					_1 = 13811;
					return false;
				}
				if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character)
				{
					if (!_0024iIc(souShenCardGroupInfo, _1, out _1))
					{
						return false;
					}
				}
				else if (!_0024IIc(souShenCardGroupInfo, _1, configDataSouShenCardInfo.CardType, out _1))
				{
					return false;
				}
				if (souShenCardGroupInfo._0024ILb() >= ConfigDataSouShenConstInfo.ConstValue.CardGroupCardNum)
				{
					_1 = 13818;
					return false;
				}
			}
		}
		else if (_1)
		{
			if (souShenCardGroupInfo.MonsterRefinerId != _1)
			{
				_1 = 13815;
				return false;
			}
		}
		else
		{
			ConfigDataSouShenCardInfo configDataSouShenCardInfo2 = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
			if (configDataSouShenCardInfo2 == null)
			{
				_1 = 13811;
				return false;
			}
			if (configDataSouShenCardInfo2.CardType == SouShenCardType.SouShenCardType_Character)
			{
				if (!souShenCardGroupInfo.CharacterCards.ContainsKey(_1))
				{
					_1 = 13815;
					return false;
				}
			}
			else if (configDataSouShenCardInfo2.CardType == SouShenCardType.SouShenCardType_Monster)
			{
				if (souShenCardGroupInfo._0024jLb(_1) <= 0)
				{
					_1 = 13815;
					return false;
				}
			}
			else
			{
				if (configDataSouShenCardInfo2.CardType != SouShenCardType.SouShenCardType_Spell)
				{
					_1 = 13811;
					return false;
				}
				if (souShenCardGroupInfo._0024JLb(_1) <= 0)
				{
					_1 = 13815;
					return false;
				}
			}
		}
		return true;
	}

	protected bool _0024HIc(SouShenCardGroupInfo _1, int _1, out int _1)
	{
		_1 = 0;
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(_1);
		if (configDataSouShenMonsterRefinerInfo == null || configDataSouShenMonsterRefinerInfo.CharacterId <= 0)
		{
			_1 = 13847;
			return false;
		}
		if (m_compCharacterBase._0024qmD(configDataSouShenMonsterRefinerInfo.CharacterId) == null)
		{
			_1 = 13848;
			return false;
		}
		if (_1.MonsterRefinerId == _1)
		{
			_1 = 13849;
			return false;
		}
		if (_1._0024kLb(configDataSouShenMonsterRefinerInfo.CharacterId) != null)
		{
			_1 = 13817;
			return false;
		}
		return true;
	}

	protected bool _0024iIc(SouShenCardGroupInfo _1, int _1, out int _1)
	{
		_1 = 0;
		ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(_1);
		if (configDataSouShenCharacterCardInfo == null)
		{
			_1 = 13811;
			return false;
		}
		if (m_compCharacterBase._0024qmD(configDataSouShenCharacterCardInfo.CharacterId) == null)
		{
			_1 = 13812;
			return false;
		}
		ConfigDataSouShenMonsterRefinerInfo charRefinerByCharId = ConfigDataSouShenMonsterRefinerInfo.GetCharRefinerByCharId(configDataSouShenCharacterCardInfo.CharacterId);
		if (charRefinerByCharId != null && _1.MonsterRefinerId == charRefinerByCharId.ID)
		{
			_1 = 13816;
			return false;
		}
		if (_1._0024kLb(_1) != null)
		{
			_1 = 13814;
			return false;
		}
		if (_1.CharacterCards.Count == ConfigDataSouShenConstInfo.ConstValue.CardGroupCharacterCardNum)
		{
			_1 = 13832;
			return false;
		}
		return true;
	}

	protected bool _0024IIc(SouShenCardGroupInfo _1, int _1, SouShenCardType _1, out int _1)
	{
		_1 = 0;
		int num = _0024jpb._0024SHE(_1, _1);
		if (num <= 0)
		{
			_1 = 13812;
			return false;
		}
		int num2 = 0;
		switch (_1)
		{
		case SouShenCardType.SouShenCardType_Monster:
			num2 = _1._0024jLb(_1);
			break;
		case SouShenCardType.SouShenCardType_Spell:
			num2 = _1._0024JLb(_1);
			break;
		}
		num2++;
		if (num2 > ConfigDataSouShenConstInfo.ConstValue.OriginalCardNumMax)
		{
			_1 = 13818;
			return false;
		}
		if (num < num2)
		{
			_1 = 13819;
			return false;
		}
		int num3 = ConfigDataSouShenConstInfo.ConstValue.CardGroupCardNum - _1.CharacterCards.Count;
		int num4 = 0;
		foreach (int value in _1.MonsterCardIds.Values)
		{
			num4 += value;
		}
		foreach (int value2 in _1.SpellCardIds.Values)
		{
			num4 += value2;
		}
		num4++;
		if (num4 > num3)
		{
			_1 = 13831;
			return false;
		}
		return true;
	}

	protected void _0024jIc(bool _1, int _1, int _1, bool _1)
	{
		_0024gQB("[SouShen] CardGroupSaveBase CardGroup:{0} Add:{1} cardId:{2} bMonsterRefiner:{3}", _1, _1, _1, _1);
		_0024jpb._0024QHE(_1, _1, _1, _1);
		_0024CIc(_1);
	}

	public bool _0024yee(int _1, string _1, out int _1)
	{
		_1 = 0;
		if (!_0024uee(out _1))
		{
			return false;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = _0024jpb._0024nHE(_1);
		if (souShenCardGroupInfo == null)
		{
			_1 = 13810;
			return false;
		}
		if (souShenCardGroupInfo.GroupName == _1)
		{
			_1 = 13820;
			return false;
		}
		return true;
	}

	protected void _0024JIc(int _1, string _1)
	{
		_0024gQB("[SouShen] CardGroupRenameBase CardGroup:{0} name:{1}", _1, _1);
		_0024jpb._0024qHE(_1, _1);
	}

	public bool _0024Yee(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024uee(out _1))
		{
			return false;
		}
		if (_0024jpb._0024nHE(_1) == null)
		{
			_1 = 13810;
			return false;
		}
		return true;
	}

	protected virtual void _0024VbD(int _1)
	{
		_0024gQB("[SouShen] CardGroupDeleteBase delete CardGroup:{0}", _1);
		SouShenCardGroupInfo souShenCardGroupInfo = _0024jpb._0024nHE(_1);
		if (souShenCardGroupInfo != null)
		{
			m_operateLog.OutputSouShenFuZu(-1, souShenCardGroupInfo);
		}
		_0024jpb._0024PHE(_1);
		List<int> list = _0024jpb._0024OHE();
		if (list.Count > 0)
		{
			_0024jpb._0024oHE(list);
		}
		_0024CIc(_1);
	}

	public bool _0024zee(List<int> _1, out int _1)
	{
		_1 = 0;
		if (!_0024uee(out _1))
		{
			return false;
		}
		if (!_0024jpb._0024NHE(_1))
		{
			_1 = 13821;
			return false;
		}
		return true;
	}

	public bool _0024Zee(int _1, int _1, int _1, bool _1, bool _1, out int _1)
	{
		_1 = 0;
		if (!_0024uee(out _1))
		{
			return false;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = _0024jpb._0024nHE(_1);
		if (souShenCardGroupInfo == null)
		{
			_1 = 13815;
			return false;
		}
		SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = souShenCardGroupInfo._0024kLb(_1);
		if (souShenCardGroupCharacterInfo == null)
		{
			_1 = 13815;
			return false;
		}
		if (!_0024kIc(souShenCardGroupCharacterInfo, _1, _1, _1, out _1))
		{
			return false;
		}
		return true;
	}

	protected bool _0024kIc(SouShenCardGroupCharacterInfo _1, int _1, bool _1, bool _1, out int _1)
	{
		_1 = 0;
		if (_1)
		{
			ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(_1.Id);
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1.Id);
			if (configDataSouShenCharacterCardInfo == null || configDataSouShenCardInfo == null)
			{
				_1 = 13811;
				return false;
			}
			IStaticActor staticActor = m_compCharacterBase._0024qmD(configDataSouShenCharacterCardInfo.CharacterId);
			if (staticActor == null)
			{
				_1 = 13811;
				return false;
			}
			List<int> list = new List<int>();
			list.AddRange(staticActor._0024QhC());
			List<int> list2 = new List<int>();
			foreach (int item in staticActor._0024MhC())
			{
				if (!list.Contains(item))
				{
					list2.Add(item);
				}
			}
			if (_1)
			{
				if (!list2.Contains(_1))
				{
					_1 = 13822;
					return false;
				}
				if (_0024KIc(configDataSouShenCharacterCardInfo.CharacterId, _1, _1.ActiveSkillIds, out _1))
				{
					return false;
				}
			}
			else
			{
				if (!list.Contains(_1))
				{
					_1 = 13822;
					return false;
				}
				if (_0024KIc(configDataSouShenCharacterCardInfo.CharacterId, _1, _1.PassiveSkillIds, out _1))
				{
					return false;
				}
			}
			int num = _1.ActiveSkillIds.Count + _1.PassiveSkillIds.Count;
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CanEquipSkillCountMax);
			if (num >= configDataConfigableConstInt)
			{
				_1 = 13823;
				return false;
			}
			if ((configDataSouShenCardInfo.InitCost + (_1._0024DLb() + _1._0024eLb(_1, _1)) * 100 / ConfigDataSouShenConstInfo.ConstValue.SkillPoint2Cost) / 100 > ConfigDataSouShenConstInfo.ConstValue.CardGroupCostMax)
			{
				_1 = 13823;
				return false;
			}
		}
		else
		{
			List<int> list3 = ((!_1) ? _1.PassiveSkillIds : _1.ActiveSkillIds);
			if (!list3.Contains(_1))
			{
				_1 = 13824;
				return false;
			}
		}
		return true;
	}

	private bool _0024KIc(int _1, int _1, List<int> _1, out int _1)
	{
		_1 = 0;
		if (_1.Count == 0)
		{
			return false;
		}
		_1 = 0;
		ConfigDataInnerForceArcaneSkillInfo innerForceArcaneSkillConf = ConfigDataLoader.Instance.GetInnerForceArcaneSkillConf(_1, _1);
		if (innerForceArcaneSkillConf == null)
		{
			return false;
		}
		if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(_1))
		{
			if (_1.Contains(innerForceArcaneSkillConf.OriginalSkillId))
			{
				_1 = 11114;
				return true;
			}
		}
		else if (_1.Contains(innerForceArcaneSkillConf.Skill1) || _1.Contains(innerForceArcaneSkillConf.Skill2))
		{
			_1 = 11116;
			return true;
		}
		return false;
	}

	protected void _0024lIc(int _1, int _1, int _1, bool _1, bool _1, bool _1 = true)
	{
		_0024gQB("[SouShen] CardGroupEquipSkillBase CardGroup:{0} charCard:{1} equip:{2} skillId:{3} active:{4}", _1, _1, _1, _1, _1);
		_0024jpb._0024rHE(_1, _1, _1, _1, _1);
		if (_1)
		{
			_0024CIc(_1);
		}
	}

	public SouShenCardGroupInfo _0024aEe(int _1)
	{
		return _0024jpb._0024nHE(_1);
	}

	public IEnumerable<SouShenCardGroupInfo> _0024AEe()
	{
		return _0024jpb._0024LHE();
	}

	public int _0024bEe(SouShenDayPeriod _1)
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024jpb._0024lHE();
		if (souShenGuildHallInfo == null || souShenGuildHallInfo.DLCTime == null)
		{
			return 0;
		}
		SouShenTimeInfo dLCTime = souShenGuildHallInfo.DLCTime;
		if (dLCTime.DayPeriod == _1)
		{
			return 0;
		}
		int num = 0;
		if (_1 > dLCTime.DayPeriod)
		{
			for (SouShenDayPeriod souShenDayPeriod = dLCTime.DayPeriod + 1; souShenDayPeriod <= _1; souShenDayPeriod++)
			{
				num++;
			}
		}
		else
		{
			for (SouShenDayPeriod souShenDayPeriod2 = dLCTime.DayPeriod + 1; souShenDayPeriod2 <= SouShenDayPeriod.SouShenDayPeriod_MidNight; souShenDayPeriod2++)
			{
				num++;
			}
			for (SouShenDayPeriod souShenDayPeriod3 = SouShenDayPeriod.SouShenDayPeriod_Morning; souShenDayPeriod3 <= _1; souShenDayPeriod3++)
			{
				num++;
			}
		}
		return num;
	}

	public bool _0024BEe(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024tee(out _1))
		{
			return false;
		}
		int num = 4;
		if (_1 <= 0 || _1 >= num)
		{
			_1 = -33;
			return false;
		}
		return true;
	}

	protected void _0024LIc(int _1)
	{
		_0024jpb._0024uHE(_1);
		SouShenTimeInfo souShenTimeInfo = _0024Uee();
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SouShenDayPeriodChange, souShenTimeInfo.Day, (int)souShenTimeInfo.DayPeriod);
		m_compPipeBase._0024QsD(gameEventDefault);
		_0024gQB("[SouShen] GuildHallDLCTimeChange goto DayPeriod:{0}", souShenTimeInfo.DayPeriod);
	}

	public int _0024cEe()
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(ConfigDataSouShenConstInfo.ConstValue.YaoChenItemId);
		if (configDataItemInfo == null)
		{
			return 0;
		}
		BagItem bagItem = m_compBagBase._0024jhD<BagItem>(configDataItemInfo.ItemType, configDataItemInfo.ID);
		if (bagItem == null)
		{
			return 0;
		}
		int num = bagItem.m_count / ConfigDataSouShenConstInfo.ConstValue.RollOnceNeedYaoChen;
		if (num > ConfigDataSouShenConstInfo.ConstValue.RollOnceCardMax)
		{
			num = ConfigDataSouShenConstInfo.ConstValue.RollOnceCardMax;
		}
		return num;
	}

	public bool _0024CEe(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024Tee(out _1))
		{
			return false;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(ConfigDataSouShenConstInfo.ConstValue.YaoChenItemId);
		if (configDataItemInfo == null)
		{
			_1 = 3005;
			return false;
		}
		BagItem bagItem = m_compBagBase._0024jhD<BagItem>(configDataItemInfo.ItemType, configDataItemInfo.ID);
		if (bagItem == null)
		{
			_1 = 13826;
			return false;
		}
		int num = _0024cEe();
		if (_1 < 1 || _1 > num)
		{
			_1 = 13825;
			return false;
		}
		int num2 = ConfigDataSouShenConstInfo.ConstValue.RollOnceNeedYaoChen * _1;
		if (bagItem == null || bagItem.m_count < num2)
		{
			_1 = 13826;
			return false;
		}
		return true;
	}

	protected void _0024mIc(List<int> _1)
	{
		foreach (int item in _1)
		{
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(item);
			if (!_0024UIc(item) && configDataSouShenCardInfo.CardType != SouShenCardType.SouShenCardType_Character)
			{
				_0024jpb._0024tHE(item, configDataSouShenCardInfo.CardType, 1);
				_0024cIc(item, 1, 2);
				_0024gQB("[SouShen] CardCompose id:{0} cardType:{1}", item, configDataSouShenCardInfo.CardType);
			}
		}
	}

	public bool _0024dEe(List<int> _1, out int _1)
	{
		_1 = 0;
		if (!_0024Tee(out _1))
		{
			return false;
		}
		if (_1.Count == 0)
		{
			_1 = -33;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataItemInfo(ConfigDataSouShenConstInfo.ConstValue.YaoChenItemId) == null)
		{
			_1 = 3005;
			return false;
		}
		foreach (int item in _1)
		{
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(item);
			if (_0024UIc(item) || configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character)
			{
				_1 = 13811;
				return false;
			}
			if (_0024jpb._0024SHE(item, configDataSouShenCardInfo.CardType) <= ConfigDataSouShenConstInfo.ConstValue.OriginalCardNumMax)
			{
				_1 = 13827;
				return false;
			}
		}
		return true;
	}

	protected void _0024MIc(List<int> _1, out int _1)
	{
		_1 = 0;
		foreach (int item in _1)
		{
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(item);
			if (configDataSouShenCardInfo == null || configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character)
			{
				continue;
			}
			int num = _0024jpb._0024SHE(item, configDataSouShenCardInfo.CardType) - ConfigDataSouShenConstInfo.ConstValue.OriginalCardNumMax;
			if (num > 0)
			{
				_0024jpb._0024THE(item, configDataSouShenCardInfo.CardType, num);
				m_operateLog.OutputSouShenHunFu(2, 2, 2, item, num);
				if (configDataSouShenCardInfo.Rarity == Rarity.Rarity_SSR)
				{
					_1 += num * ConfigDataSouShenConstInfo.ConstValue.CardDecomposeSSR;
				}
				else if (configDataSouShenCardInfo.Rarity == Rarity.Rarity_SR)
				{
					_1 += num * ConfigDataSouShenConstInfo.ConstValue.CardDecomposeSR;
				}
				else if (configDataSouShenCardInfo.Rarity == Rarity.Rarity_R)
				{
					_1 += num * ConfigDataSouShenConstInfo.ConstValue.CardDecomposeR;
				}
				_0024gQB("[SouShen] CardDeCompose id:{0} cardType:{1} num:{2}", item, configDataSouShenCardInfo.CardType, num);
			}
		}
	}

	public bool _0024DEe(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024uee(out _1))
		{
			return false;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = _0024jpb._0024nHE(_1);
		if (souShenCardGroupInfo == null)
		{
			_1 = 13810;
			return false;
		}
		if (!souShenCardGroupInfo._0024iLb())
		{
			_1 = 13830;
			return false;
		}
		return true;
	}

	public bool _0024eEe(SouShenCardGroupExportInfo _1, out SouShenCardGroupExportInfo _1, out bool _1)
	{
		_1 = null;
		_1 = false;
		SouShenCardGroupInfo souShenCardGroupInfo = new SouShenCardGroupInfo
		{
			GroupId = -1
		};
		if (_1.MonsterRefinerId > 0 && _0024HIc(souShenCardGroupInfo, _1.MonsterRefinerId, out var _2))
		{
			souShenCardGroupInfo.MonsterRefinerId = _1.MonsterRefinerId;
		}
		foreach (SouShenCardGroupCharacterInfo value3 in _1.CharacterCards.Values)
		{
			ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(value3.Id);
			if (configDataSouShenCharacterCardInfo == null || m_compCharacterBase._0024qmD(configDataSouShenCharacterCardInfo.CharacterId) == null || !_0024iIc(souShenCardGroupInfo, value3.Id, out _2))
			{
				continue;
			}
			SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = souShenCardGroupInfo._0024KLb(value3.Id);
			foreach (int activeSkillId in value3.ActiveSkillIds)
			{
				if (_0024kIc(souShenCardGroupCharacterInfo, activeSkillId, _1: true, _1: true, out _2))
				{
					souShenCardGroupInfo._0024NLb(value3.Id, activeSkillId, true, true);
				}
			}
			foreach (int passiveSkillId in value3.PassiveSkillIds)
			{
				if (_0024kIc(souShenCardGroupCharacterInfo, passiveSkillId, _1: false, _1: true, out _2))
				{
					souShenCardGroupInfo._0024NLb(value3.Id, passiveSkillId, false, true);
				}
			}
		}
		foreach (KeyValuePair<int, int> monsterCardId in _1.MonsterCardIds)
		{
			int key = monsterCardId.Key;
			int value = monsterCardId.Value;
			for (int i = 1; i <= value; i++)
			{
				if (_0024IIc(souShenCardGroupInfo, key, SouShenCardType.SouShenCardType_Monster, out _2))
				{
					souShenCardGroupInfo._0024LLb(key);
				}
			}
		}
		foreach (KeyValuePair<int, int> spellCardId in _1.SpellCardIds)
		{
			int key2 = spellCardId.Key;
			int value2 = spellCardId.Value;
			for (int j = 1; j <= value2; j++)
			{
				if (_0024IIc(souShenCardGroupInfo, key2, SouShenCardType.SouShenCardType_Spell, out _2))
				{
					souShenCardGroupInfo._0024MLb(key2);
				}
			}
		}
		_1 = souShenCardGroupInfo._0024GLb();
		_1 = !_1._0024yLb(_1);
		return true;
	}

	public bool _0024EEe(int _1, SouShenCardGroupExportInfo _1, out int _1)
	{
		_1 = 0;
		if (!_0024uee(out _1))
		{
			return false;
		}
		if (_0024jpb._0024nHE(_1) == null)
		{
			_1 = 13810;
			return false;
		}
		if (_1 == null || !_1._0024XLb())
		{
			_1 = 13833;
			return false;
		}
		bool _2 = false;
		_0024eEe(_1, out var _, out _2);
		if (_2)
		{
			_1 = -33;
			return false;
		}
		return true;
	}

	protected void _0024nIc(int _1, SouShenCardGroupExportInfo _1)
	{
		_0024jpb._0024sHE(_1, _1);
		_0024CIc(_1);
	}

	public bool _0024fEe(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024See(out _1))
		{
			return false;
		}
		SouShenGuildHallInfo souShenGuildHallInfo = _0024jpb._0024lHE();
		if (souShenGuildHallInfo == null)
		{
			_1 = 13802;
			return false;
		}
		SouShenMissionNPCInfo souShenMissionNPCInfo = souShenGuildHallInfo._0024VLb(_1);
		if (souShenMissionNPCInfo == null || !souShenMissionNPCInfo.UnLocked)
		{
			_1 = 13836;
			return false;
		}
		if (souShenMissionNPCInfo.Completed)
		{
			_1 = 13837;
			return false;
		}
		return true;
	}

	protected void _0024NIc(int _1)
	{
		_0024gQB("[SouShen] MissionNPCCompletedBase missionNPC:{0}", _1);
		_0024jpb._0024xHE(_1);
	}

	public SouShenFengYaoLuInfo _0024FEe(int _1)
	{
		ConfigDataSouShenFengYaoLuInfo configDataSouShenFengYaoLuInfo = ConfigDataLoader.Instance.GetConfigDataSouShenFengYaoLuInfo(_1);
		if (configDataSouShenFengYaoLuInfo == null)
		{
			return null;
		}
		SouShenFengYaoLuInfo souShenFengYaoLuInfo = new SouShenFengYaoLuInfo(configDataSouShenFengYaoLuInfo);
		souShenFengYaoLuInfo.UnlockInGallery = _0024oIc(souShenFengYaoLuInfo.FengYaoLuConf.UnlockInGallery);
		souShenFengYaoLuInfo.UnlockHeadImg = _0024oIc(souShenFengYaoLuInfo.FengYaoLuConf.UnlockHeadImg);
		souShenFengYaoLuInfo.UnlockName = _0024oIc(souShenFengYaoLuInfo.FengYaoLuConf.UnlockName);
		souShenFengYaoLuInfo.UnlockAppearPlace = _0024oIc(souShenFengYaoLuInfo.FengYaoLuConf.UnlockAppearPlace);
		souShenFengYaoLuInfo.UnlockAppearTime = _0024oIc(souShenFengYaoLuInfo.FengYaoLuConf.UnlockAppearTime);
		return souShenFengYaoLuInfo;
	}

	private bool _0024oIc(List<int> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return true;
		}
		foreach (int item in _1)
		{
			if (!_0024MEe(item))
			{
				return false;
			}
		}
		return true;
	}

	public IEnumerable<SouShenFengYaoLuInfo> _0024gEe()
	{
		foreach (KeyValuePair<int, ConfigDataSouShenFengYaoLuInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenFengYaoLuInfo())
		{
			SouShenFengYaoLuInfo souShenFengYaoLuInfo = _0024FEe(item.Key);
			if (souShenFengYaoLuInfo != null)
			{
				yield return souShenFengYaoLuInfo;
			}
		}
	}

	public bool _0024kEe(out int _1)
	{
		_1 = 0;
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_SouShenPVPFast, out _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024KEe(out int _1)
	{
		_1 = 0;
		if (!_0024kEe(out _1))
		{
			return false;
		}
		SouShenGuildHallInfo souShenGuildHallInfo = _0024jpb._0024lHE();
		if (souShenGuildHallInfo == null || souShenGuildHallInfo.PVPInfo == null)
		{
			_1 = 13904;
			return false;
		}
		if (souShenGuildHallInfo.PVPInfo.WeekFirstWinState != 1)
		{
			_1 = 13904;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		if (_0024QIc(souShenGuildHallInfo.PVPInfo.WeekFirstWinDate, dateTime))
		{
			_1 = 13904;
			return false;
		}
		return true;
	}

	protected void _0024OIc()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024jpb._0024lHE();
		if (souShenGuildHallInfo != null && souShenGuildHallInfo.PVPInfo != null)
		{
			_0024gQB("[SouShen] PVPWeekFirstWinReward status:{0} winDate:{1}", souShenGuildHallInfo.PVPInfo.WeekFirstWinState, souShenGuildHallInfo.PVPInfo.WeekFirstWinDate);
			_0024jpb._0024eiE(0, null);
		}
	}

	protected void _0024pIc()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024jpb._0024lHE();
		if (souShenGuildHallInfo != null && souShenGuildHallInfo.PVPInfo != null)
		{
			DateTime dateTime = m_compBasicCtxBase._0024NTd();
			if (_0024QIc(souShenGuildHallInfo.PVPInfo.WeekFirstWinDate, dateTime))
			{
				_0024jpb._0024eiE(1, dateTime);
			}
			_0024gQB("[SouShen] PVPWeekRewardSetBase status:{0} winDate:{1}", souShenGuildHallInfo.PVPInfo.WeekFirstWinState, souShenGuildHallInfo.PVPInfo.WeekFirstWinDate);
		}
	}

	protected bool _0024PIc()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024jpb._0024lHE();
		if (souShenGuildHallInfo == null || souShenGuildHallInfo.PVPInfo == null)
		{
			return false;
		}
		bool result = false;
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		if (_0024QIc(souShenGuildHallInfo.PVPInfo.WeekFirstWinDate, dateTime) && souShenGuildHallInfo.PVPInfo.WeekFirstWinState == 1)
		{
			result = true;
			_0024jpb._0024eiE(-1, null);
		}
		return result;
	}

	protected void _0024qIc(SouShenPVPBattleReportInfo _1)
	{
		_0024jpb._0024EiE(_1, ConfigDataSouShenPVPConstInfo.ConstValue.reportSaveMax);
	}

	protected bool _0024QIc(DateTime _1, DateTime _1)
	{
		return UnnaturalTimeCalculator._0024WMb(_1, ConfigDataSouShenPVPConstInfo.ConstValue.WeekRewardDay, ConfigDataSouShenPVPConstInfo.ConstValue.WeekRewardHour) != UnnaturalTimeCalculator._0024WMb(_1, ConfigDataSouShenPVPConstInfo.ConstValue.WeekRewardDay, ConfigDataSouShenPVPConstInfo.ConstValue.WeekRewardHour);
	}

	public bool _0024lEe(ulong _1, out int _1)
	{
		_1 = 0;
		if (!_0024kEe(out _1))
		{
			return false;
		}
		if (_0024jpb._0024fiE(_1) == null)
		{
			_1 = 13908;
			return false;
		}
		return true;
	}

	private void _0024rIc()
	{
		_0024kpb.Clear();
		SouShenGuildHallInfo souShenGuildHallInfo = _0024jpb._0024lHE();
		foreach (KeyValuePair<int, ConfigDataSouShenGuildHallMonsterRefinerInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenGuildHallMonsterRefinerInfo())
		{
			ConfigDataSouShenGuildHallMonsterRefinerInfo value = item.Value;
			if (souShenGuildHallInfo != null && souShenGuildHallInfo._0024ULb(value.ID) == null)
			{
				SouShenGuildHallMonsterRefinerInfo souShenGuildHallMonsterRefinerInfo = new SouShenGuildHallMonsterRefinerInfo(value.ID);
				_0024kpb.set_Item(souShenGuildHallMonsterRefinerInfo.ID, souShenGuildHallMonsterRefinerInfo);
			}
		}
	}

	private void _0024RIc(int _1)
	{
		List<SouShenGuildHallMonsterRefinerInfo> list = new List<SouShenGuildHallMonsterRefinerInfo>();
		foreach (SouShenGuildHallMonsterRefinerInfo value in _0024kpb.Values)
		{
			if (value._0024RLb(_1) && _0024uIc(value.UnlockConditions))
			{
				list.Add(value);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		foreach (SouShenGuildHallMonsterRefinerInfo item in list)
		{
			_0024kpb.Remove(item.ID);
			_0024jpb._0024UHE(item);
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SouShenGuildHallMonsterRefinerUnlock, item.ID);
			m_compPipeBase._0024QsD(gameEventDefault);
			_0024gQB("[SouShen] GuildHallMonsterRefinerUnlockCheck monsterRefiner:{0} unlocked", item.ID);
		}
	}

	private void _0024sIc()
	{
		m_unlockGuildHallMissionNPCs.Clear();
		SouShenGuildHallInfo souShenGuildHallInfo = _0024jpb._0024lHE();
		foreach (KeyValuePair<int, ConfigDataSouShenMissionRefinerInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenMissionRefinerInfo())
		{
			ConfigDataSouShenMissionRefinerInfo value = item.Value;
			if (souShenGuildHallInfo != null && souShenGuildHallInfo._0024VLb(value.ID) == null)
			{
				SouShenMissionNPCInfo souShenMissionNPCInfo = new SouShenMissionNPCInfo(value.ID);
				m_unlockGuildHallMissionNPCs.set_Item(souShenMissionNPCInfo.ID, souShenMissionNPCInfo);
			}
		}
	}

	private void _0024SIc(int _1)
	{
		List<SouShenMissionNPCInfo> list = new List<SouShenMissionNPCInfo>();
		foreach (SouShenMissionNPCInfo value in m_unlockGuildHallMissionNPCs.Values)
		{
			if (value._0024uLb(_1) && _0024uIc(value.UnlockConditions))
			{
				list.Add(value);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		foreach (SouShenMissionNPCInfo item in list)
		{
			m_unlockGuildHallMissionNPCs.Remove(item.ID);
			_0024jpb._0024WHE(item);
			_0024gQB("[SouShen] GuildHallMissionNPCUnlockCheck MissionNPC:{0} unlocked", item.ID);
		}
	}

	private void _0024tIc()
	{
		m_unlockBossChanges.Clear();
		SouShenGuildHallInfo souShenGuildHallInfo = _0024jpb._0024lHE();
		foreach (KeyValuePair<int, ConfigDataSouShenBossChallengeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenBossChallengeInfo())
		{
			ConfigDataSouShenBossChallengeInfo value = item.Value;
			if (souShenGuildHallInfo != null && souShenGuildHallInfo._0024wLb(value.ID) == null)
			{
				SouShenBossChallengeInfo souShenBossChallengeInfo = new SouShenBossChallengeInfo(value.ID);
				m_unlockBossChanges.set_Item(souShenBossChallengeInfo.Id, souShenBossChallengeInfo);
			}
		}
	}

	private void _0024TIc(int _1)
	{
		List<SouShenBossChallengeInfo> list = new List<SouShenBossChallengeInfo>();
		foreach (SouShenBossChallengeInfo value in m_unlockBossChanges.Values)
		{
			if (value._0024TLb(_1) && _0024uIc(value.UnlockConds))
			{
				list.Add(value);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		foreach (SouShenBossChallengeInfo item in list)
		{
			m_unlockBossChanges.Remove(item.Id);
			_0024jpb._0024XHE(item);
			_0024gQB("[SouShen] GuildHallBossChallengeUnlockCheck BossChallenge:{0} unlocked", item.Id);
		}
	}

	protected bool _0024uIc(List<int> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return true;
		}
		foreach (int item in _1)
		{
			if (!_0024MEe(item))
			{
				return false;
			}
		}
		return true;
	}

	protected virtual void _0024yne()
	{
	}

	protected bool _0024UIc(int _1)
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		if (configDataSouShenCardInfo == null || !configDataSouShenCardInfo.IsSupportSouShen || configDataSouShenCardInfo.IsDisabled || configDataSouShenCardInfo.IsNPCOnly)
		{
			return true;
		}
		return false;
	}

	protected bool _0024vIc(int _1)
	{
		if (_0024UIc(_1))
		{
			return false;
		}
		switch (ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1).CardType)
		{
		case SouShenCardType.SouShenCardType_Character:
		{
			ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(_1);
			if (configDataSouShenCharacterCardInfo == null)
			{
				return false;
			}
			return m_compCharacterBase._0024qmD(configDataSouShenCharacterCardInfo.CharacterId) != null;
		}
		case SouShenCardType.SouShenCardType_Monster:
			return _0024jpb._0024SHE(_1, SouShenCardType.SouShenCardType_Monster) > 0;
		case SouShenCardType.SouShenCardType_Spell:
			return _0024jpb._0024SHE(_1, SouShenCardType.SouShenCardType_Spell) > 0;
		default:
			return false;
		}
	}

	public bool _0024oEe(int _1, int _1, out int _1)
	{
		_1 = 0;
		ConfigDataSouShenSelectCardPoolInfo configDataSouShenSelectCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSelectCardPoolInfo(_1);
		if (configDataSouShenSelectCardPoolInfo == null)
		{
			_1 = 13878;
			return false;
		}
		if (configDataSouShenSelectCardPoolInfo.PoolType == SouShenSelectCardPoolType.SouShenSelectCardPoolType_Activity && !_0024ZIc(_1))
		{
			_1 = 13878;
			return false;
		}
		if (!ConfigDataSouShenConstInfo.ConstValue.CardSelectTimesLimit.Contains(_1))
		{
			_1 = 13879;
			return false;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataSouShenSelectCardPoolInfo.Ticket);
		if (configDataItemInfo == null)
		{
			_1 = 13880;
			return false;
		}
		BagItem bagItem = m_compBagBase._0024jhD<BagItem>(configDataItemInfo.ItemType, configDataItemInfo.ID);
		if (bagItem == null)
		{
			_1 = 13880;
			return false;
		}
		if (configDataSouShenSelectCardPoolInfo.TicketNum * _1 > bagItem.m_count)
		{
			_1 = 13880;
			return false;
		}
		return true;
	}

	public bool _0024OEe(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		if (configDataSouShenCardInfo == null || configDataSouShenCardInfo.IsDisabled)
		{
			_1 = 13811;
			return false;
		}
		if (!configDataSouShenCardInfo.CanComposed)
		{
			_1 = 13881;
			return false;
		}
		if (_0024jpb._0024SHE(_1, configDataSouShenCardInfo.CardType) >= ConfigDataSouShenConstInfo.ConstValue.OriginalCardNumMax)
		{
			_1 = 13813;
			return false;
		}
		return true;
	}

	public bool _0024pEe(int _1, out int _1)
	{
		if (!_0024OEe(_1, out _1))
		{
			return false;
		}
		foreach (ComposeItemInfo item in ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1).ComposeNeedItemNum)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.ItemId);
			if (configDataItemInfo == null)
			{
				_1 = 13882;
				return false;
			}
			BagItem bagItem = m_compBagBase._0024jhD<BagItem>(configDataItemInfo.ItemType, configDataItemInfo.ID);
			if (bagItem == null || bagItem.m_count < item.Num)
			{
				_1 = 13882;
				return false;
			}
		}
		return true;
	}

	protected void _0024VIc(int _1)
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		if (configDataSouShenCardInfo == null)
		{
			return;
		}
		foreach (ComposeItemInfo item in configDataSouShenCardInfo.ComposeNeedItemNum)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.ItemId);
			if (configDataItemInfo != null && item.Num > 0)
			{
				string text = $"soushen composecardnew:{item.Num}";
				m_compBagBase._0024MhD(configDataItemInfo.ItemType, configDataItemInfo.ID, item.Num, GameFunctionType.GameFunctionType_SouShenComposeCard, text);
			}
		}
		_0024jpb._0024tHE(_1, configDataSouShenCardInfo.CardType, 1);
		_0024cIc(_1, 1, 5);
	}

	public bool _0024PEe(out int _1)
	{
		_1 = 0;
		SouShenActiveTaskInfo souShenActiveTaskInfo = _0024jpb._0024HiE();
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024xYD(OperationalActivityType.OperationalActivityType_SouShenActiveTask);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024tIe(m_compBasicCtxBase._0024NTd()))
		{
			_1 = 13883;
			return false;
		}
		int num = _0024wIc();
		if (_0024WIc(num, souShenActiveTaskInfo.ActiveNumWhenGetReward).Count == 0)
		{
			_1 = 13883;
			return false;
		}
		return true;
	}

	protected int _0024wIc()
	{
		int result = 0;
		ConfigDataItemInfo activeTaskItemConf = ConfigDataSouShenConstInfo.ConstValue.ActiveTaskItemConf;
		BagItem bagItem = m_compBagBase._0024jhD<BagItem>(activeTaskItemConf.ItemType, activeTaskItemConf.ID);
		if (bagItem != null)
		{
			result = bagItem.m_count;
		}
		return result;
	}

	protected List<ConfigDataSouShenActiveTaskRewardInfo> _0024WIc(int _1, int _1)
	{
		_1 = Math.Min(_1, ConfigDataSouShenConstInfo.ConstValue.ActiveTaskMax);
		_1 = Math.Min(_1, ConfigDataSouShenConstInfo.ConstValue.ActiveTaskMax);
		List<ConfigDataSouShenActiveTaskRewardInfo> list = new List<ConfigDataSouShenActiveTaskRewardInfo>();
		foreach (KeyValuePair<int, ConfigDataSouShenActiveTaskRewardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenActiveTaskRewardInfo())
		{
			ConfigDataSouShenActiveTaskRewardInfo value = item.Value;
			if (_1 < value.ActiveNum && _1 >= value.ActiveNum)
			{
				list.Add(value);
			}
		}
		return list;
	}

	protected List<ItemInfo> _0024xIc(List<ConfigDataSouShenActiveTaskRewardInfo> _1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		foreach (ConfigDataSouShenActiveTaskRewardInfo item2 in _1)
		{
			foreach (ActiveRewardInfo reward in item2.Rewards)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(reward.ItemId);
				if (configDataItemInfo == null || reward.Num == 0)
				{
					_0024HQB("[SouShen] SouShenActiveTaskRewardGet ID:{0} itemId:{1} config error", item2.ID, reward.ItemId);
				}
				else
				{
					ItemInfo item = new ItemInfo
					{
						ItemId = configDataItemInfo.ID,
						ItemType = configDataItemInfo.ItemType,
						Count = reward.Num
					};
					list.Add(item);
				}
			}
		}
		return list;
	}

	protected void _0024XIc(ILBOperationalActivityBase _1)
	{
		if (_1._0024QIe().ActivityType == OperationalActivityType.OperationalActivityType_SouShenActiveTask)
		{
			_0024Yne();
		}
	}

	protected void _0024yIc(ILBOperationalActivityBase _1)
	{
		if (_1._0024QIe().ActivityType == OperationalActivityType.OperationalActivityType_SouShenActiveTask)
		{
			_0024YIc(m_compBasicCtxBase._0024NTd());
		}
	}

	protected void _0024YIc(DateTime _1)
	{
		if (_0024jpb._0024HiE()._0024Fmb())
		{
			_0024Yne();
		}
		foreach (int activeTask in ConfigDataSouShenConstInfo.ConstValue.ActiveTaskList)
		{
			if (!m_compMissionBase._0024TXD(activeTask, out var _, out var _3, _1: false) && _3 != 4601)
			{
				_0024HQB("[SouShen][ActiveTask] - ActiveTaskStart mission:{0} Accept failed, err:{1}", activeTask, _3);
			}
		}
		_0024jpb._0024IiE(_1);
		_0024gQB("[SouShen][ActiveTask] ActiveTaskStart:{0}", _1);
	}

	protected virtual void _0024Yne()
	{
		_0024zIc();
	}

	protected void _0024zIc()
	{
		SouShenActiveTaskInfo souShenActiveTaskInfo = _0024jpb._0024HiE();
		_0024gQB("[SouShen][ActiveTask] ResetActiveTask:{0}", souShenActiveTaskInfo.GetActiveTaskTime);
		m_compMissionBase._0024Whe(MissionType.MissionType_SouShenActiveTask);
		int num = _0024wIc();
		if (num > 0)
		{
			ConfigDataItemInfo activeTaskItemConf = ConfigDataSouShenConstInfo.ConstValue.ActiveTaskItemConf;
			m_compBagBase._0024MhD(activeTaskItemConf.ItemType, activeTaskItemConf.ID, num, GameFunctionType.GameFunctionType_SouShenActiveTask);
		}
		_0024jpb._0024iiE();
	}

	protected bool _0024ZIc(int _1)
	{
		bool result = false;
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		foreach (ILBOperationalActivityBase item in m_compOperationalActivityBase._0024TYD(OperationalActivityType.OperationalActivityType_SouShenSelectCard))
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = item._0024QIe();
			if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.OperationalActivityParms.Count != 0 && dateTime >= item._0024RIe() && dateTime <= item._0024sIe() && configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1 == _1)
			{
				result = true;
				break;
			}
		}
		return result;
	}
}
