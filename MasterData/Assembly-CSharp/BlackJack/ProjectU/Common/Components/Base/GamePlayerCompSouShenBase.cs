using System;
using System.Collections.Generic;
using System.Text;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompSouShenBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompSouShenBase, IGamePlayerComp, IGamePlayerSouShenBase, IGameEventPipeListener, ICustomizedProviderForBattle, ISouShenProviderForBattle
{
	private DateTime _0024iMb = DateTime.MinValue;

	private ISouShenDataContainerBase _0024IMb;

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

	private readonly List<int> _0024jMb = new List<int>();

	private Dictionary<int, SouShenGuildHallMonsterRefinerInfo> _0024JMb = new Dictionary<int, SouShenGuildHallMonsterRefinerInfo>();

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
		_0024IMb = _0024kPB()._0024Emd();
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBattleBase = _0024kPB()._0024ikD<GamePlayerCompBattleBase>("Battle");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compConditionBase = _0024kPB()._0024ikD<IGamePlayerCompConditionBase>("Condition");
		m_compMissionBase = _0024kPB()._0024ikD<IGamePlayerCompMissionBase>("Mission");
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compMailBase = _0024kPB()._0024ikD<IGamePlayerCompMailBase>("Mail");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		m_compPipeBase._0024ZMD(this);
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
		};
		m_compBagBase._0024dCD((BagItem bagItem) =>
		{
			if (bagItem != null && bagItem.ItemConfig.FunParams.Count == 1)
			{
				int num = bagItem.ItemConfig.FunParams.get_Item(0);
				ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(num);
				if (configDataSouShenCardInfo == null || !configDataSouShenCardInfo.IsOriginalCard())
				{
					_0024MPB("[SouShen] OnOriginalCardAdd cardId:{0} not exist, or cardType == SouShenCardType_Character", num);
				}
				else
				{
					_0024IMb._0024KbE(num, configDataSouShenCardInfo.CardType, bagItem.m_count);
					_0024lPB("[SouShen] OnOriginalCardAdd cardId:{0} cardType:{1} num:{2}", num, configDataSouShenCardInfo.CardType, bagItem.m_count);
					_0024Cgc(num, bagItem.m_count, 3);
				}
			}
		}, ItemType.ItemType_SouShenOriginalCard, 0);
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_compBattleBase._0024gFd(this);
		m_compBattleBase._0024hFd(this);
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024ECe().ActivityType == OperationalActivityType.OperationalActivityType_SouShenActiveTask)
			{
				_0024Mhe();
			}
		};
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024ECe().ActivityType == OperationalActivityType.OperationalActivityType_SouShenActiveTask)
			{
				_0024zgc(m_compBasicCtxBase._0024Jpd());
			}
		};
		return true;
	}

	public override bool _0024GQd()
	{
		if (!base._0024GQd())
		{
			return false;
		}
		_0024Rgc();
		_0024Sgc();
		_0024Tgc();
		return true;
	}

	public override void _0024Vrd()
	{
		base._0024Vrd();
		if (m_compBasicCtxBase != null)
		{
			m_compBasicCtxBase.EventOnDailyRefresh -= () =>
			{
			};
		}
		if (m_compBagBase != null)
		{
			m_compBagBase._0024DCD((BagItem bagItem) =>
			{
				if (bagItem != null && bagItem.ItemConfig.FunParams.Count == 1)
				{
					int num = bagItem.ItemConfig.FunParams.get_Item(0);
					ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(num);
					if (configDataSouShenCardInfo == null || !configDataSouShenCardInfo.IsOriginalCard())
					{
						_0024MPB("[SouShen] OnOriginalCardAdd cardId:{0} not exist, or cardType == SouShenCardType_Character", num);
					}
					else
					{
						_0024IMb._0024KbE(num, configDataSouShenCardInfo.CardType, bagItem.m_count);
						_0024lPB("[SouShen] OnOriginalCardAdd cardId:{0} cardType:{1} num:{2}", num, configDataSouShenCardInfo.CardType, bagItem.m_count);
						_0024Cgc(num, bagItem.m_count, 3);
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
			if (iLBOperationalActivityBase._0024ECe().ActivityType == OperationalActivityType.OperationalActivityType_SouShenActiveTask)
			{
				_0024Mhe();
			}
		};
		m_compOperationalActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024ECe().ActivityType == OperationalActivityType.OperationalActivityType_SouShenActiveTask)
			{
				_0024zgc(m_compBasicCtxBase._0024Jpd());
			}
		};
	}

	public override void _0024ZPd(uint _1)
	{
		base._0024ZPd(_1);
		_0024uFc();
	}

	private void _0024uFc()
	{
		if (_0024iMb == DateTime.MinValue)
		{
			_0024iMb = _0024UFc(_0024iMb);
			_0024swd();
		}
		if (m_compBasicCtxBase._0024Jpd() >= _0024iMb)
		{
			_0024swd();
			_0024iMb = _0024UFc(_0024iMb);
		}
	}

	private DateTime _0024UFc(DateTime _1)
	{
		if (_1 == DateTime.MinValue)
		{
			return UnnaturalTimeCalculator._0024tMb(m_compBasicCtxBase._0024Jpd(), ConfigDataSouShenPVPConstInfo.ConstValue.WeekRewardDay, ConfigDataSouShenPVPConstInfo.ConstValue.WeekRewardHour);
		}
		return _1.AddDays(7.0);
	}

	protected virtual void _0024swd()
	{
	}

	public bool _0024kzD(SouShenAchieveType _1, out int _1)
	{
		_1 = 0;
		if (_0024lzD(_1))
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
		if (_0024KzD(_1) < configDataSouShenAchieveTypeRewardInfo.NeedPoint)
		{
			_1 = 13855;
			return false;
		}
		return true;
	}

	public int _0024KzD(SouShenAchieveType _1)
	{
		return _0024IMb._0024sbE(_1);
	}

	public bool _0024lzD(SouShenAchieveType _1)
	{
		return _0024IMb._0024rbE(_1);
	}

	public bool _0024LzD(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataSouShenStoreSweepInfo configDataSouShenStoreSweepInfo = ConfigDataLoader.Instance.GetConfigDataSouShenStoreSweepInfo(_1);
		if (configDataSouShenStoreSweepInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (configDataSouShenStoreSweepInfo.ActivityID != 0 && m_compOperationalActivityBase._0024ETD(configDataSouShenStoreSweepInfo.ActivityID, ActivtyOpenLimitFlag.InOperation) == null)
		{
			_1 = 5010;
			return false;
		}
		if (configDataSouShenStoreSweepInfo.UnlockMainProgress != 0 && !_0024OzD(configDataSouShenStoreSweepInfo.UnlockMainProgress))
		{
			_1 = 13867;
			return false;
		}
		if (configDataSouShenStoreSweepInfo.UseEnergy > 0 && !m_compBasicCtxBase._0024bDD(configDataSouShenStoreSweepInfo.UseEnergy))
		{
			_1 = 2005;
			return false;
		}
		return true;
	}

	protected void _0024vFc(SouShenAchieveType _1)
	{
		_0024IMb._0024QbE(_1);
	}

	protected void _0024VFc(int _1)
	{
		ConfigDataSouShenStoreSweepInfo configDataSouShenStoreSweepInfo = ConfigDataLoader.Instance.GetConfigDataSouShenStoreSweepInfo(_1);
		if (configDataSouShenStoreSweepInfo.PlayerExp > 0)
		{
			m_compBasicCtxBase._0024CeD(configDataSouShenStoreSweepInfo.PlayerExp, GameFunctionType.GameFunctionType_SouShen, _1.ToString());
		}
		if (configDataSouShenStoreSweepInfo.UseEnergy > 0)
		{
			m_compBasicCtxBase._0024deD(-configDataSouShenStoreSweepInfo.UseEnergy, GameFunctionType.GameFunctionType_SouShen, _1: false, _1.ToString());
		}
	}

	protected void _0024wFc(int _1)
	{
		foreach (KeyValuePair<int, ConfigDataSouShenAchieveInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenAchieveInfo())
		{
			if (item.Value.RelateMission == _1)
			{
				ConfigDataSouShenAchieveRarityTypeInfo rarityConfCache = item.Value.RarityConfCache;
				if (rarityConfCache != null)
				{
					_0024IMb._0024RbE(item.Value.AchieveType, _0024IMb._0024sbE(item.Value.AchieveType) + rarityConfCache.AchievePoint);
				}
			}
		}
	}

	public void _0024NzD(SouShenCardGroupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		int num = _1._0024nLb();
		if (num > 0)
		{
			ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(num);
			if (configDataSouShenMonsterRefinerInfo != null)
			{
				IStaticActor staticActor = m_compCharacterBase._0024ahD(configDataSouShenMonsterRefinerInfo.CharacterId);
				if (staticActor != null)
				{
					_1.MonsterRefinerSkinId = staticActor._0024ReC();
				}
			}
		}
		foreach (KeyValuePair<int, SouShenCardGroupCharacterInfo> characterCard in _1.CharacterCards)
		{
			int key = characterCard.Key;
			ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(key);
			if (configDataSouShenCharacterCardInfo != null)
			{
				IStaticActor staticActor2 = m_compCharacterBase._0024ahD(configDataSouShenCharacterCardInfo.CharacterId);
				if (staticActor2 != null)
				{
					characterCard.Value.SkinId = staticActor2._0024ReC();
				}
			}
		}
	}

	protected SouShenCardGroupInfo _0024WFc()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024IMb._0024CbE();
		if (souShenGuildHallInfo == null)
		{
			return null;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = _0024IMb._0024EbE(souShenGuildHallInfo.BattleSelectCardGroupId);
		if (souShenCardGroupInfo == null || !souShenCardGroupInfo._0024ELb())
		{
			return null;
		}
		return souShenCardGroupInfo._0024DLb();
	}

	public bool _0024IzD(bool _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024uYD(out _1))
		{
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		int _2 = 0;
		if (!_0024xFc(_1, _1, _1, _1: true, out var _, out _2, out _1))
		{
			return false;
		}
		return true;
	}

	private bool _0024xFc(bool _1, int _1, int _1, bool _1, out BattleType _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = BattleType.BattleType_None;
		_1 = 0;
		if (_1)
		{
			SouShenGuildHallInfo souShenGuildHallInfo = _0024IMb._0024CbE();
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
				SouShenBossChallengeInfo souShenBossChallengeInfo = souShenGuildHallInfo._0024SLb(_1);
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
				if (!_0024UYD(out _1))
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
					SouShenGuildHallMonsterRefinerInfo souShenGuildHallMonsterRefinerInfo = souShenGuildHallInfo._0024rLb(_1);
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
		else if (!_0024ggc(_1, out _1, out _1, out _1))
		{
			return false;
		}
		return true;
	}

	protected void _0024XFc(bool _1, int _1, int _1)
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
			SouShenGuildHallInfo souShenGuildHallInfo = _0024IMb._0024CbE();
			if (souShenGuildHallInfo == null)
			{
				return;
			}
			switch (_1)
			{
			case 1:
			{
				_2 = BattleType.BattleType_SouShenBoss;
				SouShenBossChallengeInfo souShenBossChallengeInfo = souShenGuildHallInfo._0024SLb(_1);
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
			_0024PzD(_1, out _2, out _3, out _4, out _5);
			m_operateLog.OutputSouShenDitu(_1, SouShenDituStatus.StartBattle);
		}
		m_operateLog.OutputSouShenDiTuFight(1, _2, _1 ? 1 : 2, (_5 > 0) ? 1 : 2, 0, null, null);
		m_compBattleBase._0024Hfd(_2, _3, num, num2, num3, _4, _5);
	}

	protected int _0024yFc()
	{
		return m_compBattleBase._0024Gfd(0);
	}

	protected bool _0024YFc()
	{
		return m_compBattleBase._0024Gfd(1) == 1;
	}

	protected int _0024zFc()
	{
		return m_compBattleBase._0024Gfd(2);
	}

	protected int _0024ZFc()
	{
		return m_compBattleBase._0024Gfd(3);
	}

	protected int _0024agc()
	{
		return m_compBattleBase._0024Gfd(4);
	}

	public int _0024ozD()
	{
		return m_compBattleBase._0024Gfd(5);
	}

	public bool _0024jzD(BattleRecord _1, out int _1)
	{
		_1 = 0;
		if (!_0024uYD(out _1))
		{
			return false;
		}
		if (_1 == null)
		{
			_1 = -33;
			return false;
		}
		int num = _0024yFc();
		bool flag = _0024YFc();
		int num2 = _0024zFc();
		int num3 = _0024ZFc();
		int _2 = 0;
		if (!_0024xFc(flag, num2, num3, _1: false, out var _3, out _2, out _1))
		{
			return false;
		}
		if (num != _1.m_battleSceneId || num != _2)
		{
			_1 = 1042;
			return false;
		}
		BattleType battleType = m_compBattleBase._0024gfd();
		if (_3 != battleType)
		{
			_1 = 1041;
			return false;
		}
		return true;
	}

	public void _0024JzD(int _1)
	{
		if (_1 == 0)
		{
			_0024jMb.Clear();
		}
		else if (ConfigDataLoader.Instance.GetConfigDataSouShenCardCustomBuf(_1) != null && !_0024jMb.Contains(_1))
		{
			_0024jMb.Add(_1);
		}
	}

	protected void _0024Agc(SouShenBattleResultInfo _1)
	{
		if (_1.Param1 == 1)
		{
			_0024IMb._0024PbE(_1.Param2, _1.BattleDamage);
			_0024lPB("[SouShen] GuildHallBattleFinishBase bossId:{0} ", _1.Param2);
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
			DateTime dateTime = m_compBasicCtxBase._0024Jpd().AddHours(ConfigDataSouShenConstInfo.ConstValue.MonsterRefinerLeaveRestore);
			_0024IMb._0024NbE(_1.Param2, dateTime, list);
			if (_1.RollCardIds != null)
			{
				foreach (int rollCardId in _1.RollCardIds)
				{
					ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(rollCardId);
					if (configDataSouShenCardInfo != null && configDataSouShenCardInfo.IsOriginalCard())
					{
						_0024IMb._0024KbE(rollCardId, configDataSouShenCardInfo.CardType, 1);
						_0024lPB("[SouShen] GuildHallBattleFinishBase Get one Card:{0} type:{1} from MonsterRefiner：{2}", rollCardId, configDataSouShenCardInfo.CardType, _1.Param2);
						_0024Cgc(rollCardId, 1, 1);
						m_operateLog.OutputSouShenHunFu(1, 3, 2, rollCardId, 1);
					}
				}
			}
			_0024lPB("[SouShen] GuildHallBattleFinishBase refinerId:{0} restoreTime:{1} rolledCardIds:{2}", _1.Param2, dateTime, list.Count);
		}
	}

	protected void _0024bgc(BattleResultStatInfo _1, BattleRecord _1, List<int> _1)
	{
		BattleType battleType = m_compBattleBase._0024gfd();
		m_compBattleBase._0024aFd(battleType, _1, _1._0024lEb());
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.SouShenBattleFinish, 5);
		objectGameEvent._0024ZGb(0, battleType);
		objectGameEvent._0024ZGb(1, _1);
		objectGameEvent._0024ZGb(2, _0024YFc() ? 1 : 0);
		objectGameEvent._0024ZGb(3, _0024zFc());
		objectGameEvent._0024ZGb(4, _0024ZFc());
		m_compPipeBase._0024AnD(objectGameEvent);
		if (_1 == null)
		{
			return;
		}
		foreach (int item in _1)
		{
			m_compBattleBase._0024Ufd(item);
		}
	}

	public IEnumerable<BattleType> _0024nFd()
	{
		yield return BattleType.BattleType_SouShenMonsterRefiner;
		yield return BattleType.BattleType_SouShenBoss;
		yield return BattleType.BattleType_SouShenNormal;
	}

	private bool _0024XGe(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024NFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XGe
		return this._0024XGe(_1, out _1);
	}

	private IEnumerable<int> _0024yGe(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024oFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yGe
		return this._0024yGe(_1);
	}

	private BattleBase _0024YGe(BattleType _1, IPropertiesCalculaterPool _1)
	{
		if (_1 == BattleType.BattleType_SouShenBoss || _1 == BattleType.BattleType_SouShenMonsterRefiner)
		{
			return new Battle4SouShenCard(_1);
		}
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024OFd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $YGe
		return this._0024YGe(_1, _1);
	}

	private void _0024zGe(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024pFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zGe
		this._0024zGe(_1);
	}

	private void _0024ZGe(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024PFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ZGe
		this._0024ZGe(_1, out _1);
	}

	private BattleCamp _0024ahe(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024qFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ahe
		return this._0024ahe(_1);
	}

	private bool _0024Ahe(BattleType _1)
	{
		if (_1 == BattleType.BattleType_SouShenNormal)
		{
			return false;
		}
		return true;
	}

	bool ICustomizedProviderForBattle._0024QFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ahe
		return this._0024Ahe(_1);
	}

	private bool _0024bhe(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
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

	bool ICustomizedProviderForBattle._0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bhe
		return this._0024bhe(_1, _1, out _1);
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024Bhe(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Bhe
		this._0024Bhe(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024che(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		foreach (int item2 in _0024jMb)
		{
			PlayerEnvironmentInfo.BuffInfo item = new PlayerEnvironmentInfo.BuffInfo
			{
				SrcType = BufSrcType.SouShenCardCustomBuf,
				BuffId = item2
			};
			_1.EnvBuffs.Add(item);
		}
	}

	void ICustomizedProviderForBattle._0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $che
		this._0024che(_1, ref _1, ref _1, _1);
	}

	private void _0024Che(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Che
		this._0024Che(_1, _1, ref _1, ref _1);
	}

	private void _0024dhe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dhe
		this._0024dhe(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024Dhe(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024TFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Dhe
		return this._0024Dhe(_1);
	}

	private IEnumerable<BattleType> _0024ehe()
	{
		yield return BattleType.BattleType_SouShenMonsterRefiner;
		yield return BattleType.BattleType_SouShenBoss;
	}

	IEnumerable<BattleType> ISouShenProviderForBattle._0024uFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ehe
		return this._0024ehe();
	}

	private bool _0024Ehe(BattleType _1)
	{
		return true;
	}

	bool ISouShenProviderForBattle._0024UFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ehe
		return this._0024Ehe(_1);
	}

	private void _0024fhe(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		SouShenCardGroupInfo souShenCardGroupInfo = null;
		int num = _0024ozD();
		souShenCardGroupInfo = ((num <= 0) ? _0024WFc() : SouShenCardGroupInfo._0024cLb(num));
		if (souShenCardGroupInfo != null)
		{
			_0024NzD(souShenCardGroupInfo);
		}
		_1.m_cardGroupInfo = souShenCardGroupInfo;
		_1.m_souShenNPCMonsterRefinerId = _0024ozD();
	}

	void ISouShenProviderForBattle._0024vFd(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fhe
		this._0024fhe(_1, _1);
	}

	private bool _0024Fhe(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		_1 = 0;
		if (_1 == null)
		{
			_1 = 1087;
			return false;
		}
		if (_1.m_souShenNPCMonsterRefinerId != _0024ozD())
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
			SouShenCardGroupInfo souShenCardGroupInfo = SouShenCardGroupInfo._0024cLb(souShenNPCMonsterRefinerId);
			_0024NzD(souShenCardGroupInfo);
			if (souShenCardGroupInfo == null || !souShenCardGroupInfo._0024KLb(cardGroupInfo))
			{
				_1 = 13841;
				return false;
			}
		}
		else
		{
			SouShenCardGroupInfo souShenCardGroupInfo2 = _0024czD(cardGroupInfo.GroupId);
			if (souShenCardGroupInfo2 == null || !souShenCardGroupInfo2._0024ELb())
			{
				_1 = 13841;
				return false;
			}
			SouShenCardGroupInfo souShenCardGroupInfo3 = souShenCardGroupInfo2._0024DLb();
			_0024NzD(souShenCardGroupInfo3);
			if (!souShenCardGroupInfo3._0024KLb(cardGroupInfo))
			{
				_1 = 13841;
				return false;
			}
		}
		return true;
	}

	bool ISouShenProviderForBattle._0024VFd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Fhe
		return this._0024Fhe(_1, _1, out _1);
	}

	private bool _0024ghe(BattleType _1)
	{
		return _1 == BattleType.BattleType_SouShenMonsterRefiner;
	}

	bool ISouShenProviderForBattle._0024wFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ghe
		return this._0024ghe(_1);
	}

	private void _0024Ghe(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		if (_1 == BattleType.BattleType_SouShenMonsterRefiner)
		{
			_1.m_souShenNPCMonsterRefinerId = _0024agc();
			if (m_compBattleBase._0024Gfd(3) == 3)
			{
				SouShenCardGroupInfo souShenCardGroupInfo = _0024IMb._0024EbE(_1.m_souShenNPCMonsterRefinerId);
				_1.m_cardGroupInfo = souShenCardGroupInfo._0024DLb();
			}
			else
			{
				_1.m_cardGroupInfo = SouShenCardGroupInfo._0024cLb(_1.m_souShenNPCMonsterRefinerId);
			}
		}
	}

	void ISouShenProviderForBattle._0024WFd(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ghe
		this._0024Ghe(_1, _1);
	}

	private bool _0024hhe(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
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
		int num = _0024agc();
		if (_1.m_souShenNPCMonsterRefinerId != num || num <= 0)
		{
			_1 = 13842;
			return false;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = SouShenCardGroupInfo._0024cLb(num);
		if (_1.m_cardGroupInfo == null || souShenCardGroupInfo == null || !_1.m_cardGroupInfo._0024KLb(souShenCardGroupInfo))
		{
			_1 = 13842;
			return false;
		}
		return true;
	}

	bool ISouShenProviderForBattle._0024xFd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hhe
		return this._0024hhe(_1, _1, out _1);
	}

	private void _0024Bgc(BagItem _1)
	{
		if (_1 != null && _1.ItemConfig.FunParams.Count == 1)
		{
			int num = _1.ItemConfig.FunParams.get_Item(0);
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(num);
			if (configDataSouShenCardInfo == null || !configDataSouShenCardInfo.IsOriginalCard())
			{
				_0024MPB("[SouShen] OnOriginalCardAdd cardId:{0} not exist, or cardType == SouShenCardType_Character", num);
				return;
			}
			_0024IMb._0024KbE(num, configDataSouShenCardInfo.CardType, _1.m_count);
			_0024lPB("[SouShen] OnOriginalCardAdd cardId:{0} cardType:{1} num:{2}", num, configDataSouShenCardInfo.CardType, _1.m_count);
			_0024Cgc(num, _1.m_count, 3);
		}
	}

	private void _0024cgc(int _1)
	{
		_0024lPB("[SouShen] OnEvent - OnExploreEventComplete eventId:{0}", _1);
		_0024sgc(_1);
		_0024tgc(_1);
		_0024ugc(_1);
	}

	protected void _0024Cgc(int _1, int _1, int _1)
	{
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SouShenGetOriginalCard, _1, _1, _1);
		m_compPipeBase._0024AnD(gameEventDefault);
	}

	protected void _0024dgc(int _1)
	{
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SouShenCardGroupSave, _1);
		m_compPipeBase._0024AnD(gameEventDefault);
		SouShenCardGroupInfo souShenCardGroupInfo = _0024IMb._0024EbE(_1);
		if (souShenCardGroupInfo != null)
		{
			m_operateLog.OutputSouShenFuZu(1, souShenCardGroupInfo);
		}
	}

	protected void _0024Dgc(int _1, int _1, bool _1)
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
		foreach (SouShenCardGroupInfo item in _0024IMb._0024dbE())
		{
			SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = item._0024GLb(characterCardByCharId.ID);
			if (souShenCardGroupCharacterInfo != null && souShenCardGroupCharacterInfo._0024bLb(innerForceArcaneSkillPreSkill))
			{
				_0024IMb._0024jbE(item.GroupId, souShenCardGroupCharacterInfo.Id, innerForceArcaneSkillPreSkill, _1);
				_0024dgc(item.GroupId);
			}
		}
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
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
			_0024wFc(gameEventDefault2.m_p1);
			break;
		}
		case GameEventIdDefine.SouShenExploreEventComplete:
			if (_1 is GameEventDefault gameEventDefault3)
			{
				if (ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(gameEventDefault3.m_p1) != null)
				{
					_0024cgc(gameEventDefault3.m_p1);
					break;
				}
				_0024MPB("[SouShen] OnEvent - SouShenExploreEventComplete p1:{0} not defined", gameEventDefault3.m_p1);
			}
			break;
		case GameEventIdDefine.CharacterLearnSkill:
			if (_1 is GameEventDefault gameEventDefault)
			{
				_0024Dgc(gameEventDefault.m_p1, gameEventDefault.m_p2, gameEventDefault.m_p3 == 1);
			}
			break;
		}
	}

	public bool _0024OzD(int _1)
	{
		return _0024IMb._0024tbE(_1);
	}

	public bool _0024pzD(int _1, out int _1)
	{
		if (!_0024Fgc(_1, out _1))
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

	public bool _0024PzD(int _1, out BattleType _1, out int _1, out int _1, out int _1)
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
		bool flag = _0024WYD()._0024Ylb();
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

	protected bool _0024egc(int _1)
	{
		ConfigDataSouShenExploreAreaInfo configDataSouShenExploreAreaInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreAreaInfo(_1);
		if (configDataSouShenExploreAreaInfo == null)
		{
			return false;
		}
		if (configDataSouShenExploreAreaInfo.UnlockEventId != 0 && !_0024IMb._0024tbE(configDataSouShenExploreAreaInfo.UnlockEventId))
		{
			return false;
		}
		return true;
	}

	protected bool _0024Egc(int _1, out int _1)
	{
		ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(_1);
		if (configDataSouShenExploreEventInfo == null)
		{
			_1 = 13860;
			return false;
		}
		if (!_0024egc(configDataSouShenExploreEventInfo.Area))
		{
			_1 = 13861;
			return false;
		}
		foreach (SouShenExploreEventUnlockCondition unlockCondition in configDataSouShenExploreEventInfo.UnlockConditions)
		{
			if (!_0024fgc(_1, unlockCondition))
			{
				_1 = 13862;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	protected bool _0024fgc(int _1, SouShenExploreEventUnlockCondition _1)
	{
		switch (_1.Type)
		{
		case SouShenExploreEventUnlockType.SouShenExploreEventUnlockType_PreEvent:
			return _0024IMb._0024tbE(_1.P1);
		case SouShenExploreEventUnlockType.SouShenExploreEventUnlockType_HaveCard:
			return _0024Vgc(_1.P1);
		case SouShenExploreEventUnlockType.SouShenExploreEventUnlockType_CompleteMission:
			return m_compMissionBase._0024ZRD(_1.P1);
		case SouShenExploreEventUnlockType.SouShenExploreEventUnlockType_FixedTime:
		{
			if (!_0024IMb._0024UbE(_1, out var _2))
			{
				return false;
			}
			return _2.AddMinutes(_1.P1) <= m_compBasicCtxBase._0024Jpd();
		}
		case SouShenExploreEventUnlockType.SouShenExploreEventUnlockType_DayPeriod:
		{
			SouShenTimeInfo souShenTimeInfo = _0024WYD();
			return (_1.P1 & (1 << (int)(souShenTimeInfo.DayPeriod - 1))) != 0;
		}
		default:
			return false;
		}
	}

	private bool _0024Fgc(int _1, out int _1)
	{
		if (!_0024uYD(out _1))
		{
			return false;
		}
		if (!_0024Egc(_1, out _1))
		{
			return false;
		}
		if (_0024OzD(_1))
		{
			_1 = 13863;
			return false;
		}
		return true;
	}

	private bool _0024ggc(int _1, out int _1, out BattleType _1, out int _1)
	{
		if (!_0024Fgc(_1, out _1))
		{
			_1 = BattleType.BattleType_None;
			_1 = 0;
			return false;
		}
		if (!_0024PzD(_1, out _1, out _1, out int _2, out _2))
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

	protected void _0024Ggc(int _1)
	{
		ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(_1);
		SouShenDayPeriod dayPeriod = _0024WYD().DayPeriod;
		_0024IMb._0024SbE(_1);
		if (configDataSouShenExploreEventInfo.CostDayPeriods > 0)
		{
			_0024mgc(configDataSouShenExploreEventInfo.CostDayPeriods);
		}
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		_0024IMb._0024ubE(configDataSouShenExploreEventInfo.ActiveFixedTimeEvents, dateTime);
		m_compPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.SouShenExploreEventComplete, _1, (int)dayPeriod));
	}

	public bool _0024Hhe(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024UYD(out _1))
		{
			return false;
		}
		SouShenGuildHallInfo souShenGuildHallInfo = _0024IMb._0024CbE();
		if (souShenGuildHallInfo == null)
		{
			_1 = 13802;
			return false;
		}
		if (souShenGuildHallInfo._0024rLb(_1) != null)
		{
			_1 = 13834;
			return false;
		}
		if (!_0024JMb.TryGetValue(_1, out var value))
		{
			_1 = 13835;
			return false;
		}
		_0024JMb.Remove(_1);
		_0024IMb._0024mbE(value);
		return true;
	}

	public bool _0024ihe(int _1, bool _1, out int _1)
	{
		_1 = 0;
		if (!_0024UYD(out _1))
		{
			return false;
		}
		SouShenGuildHallInfo souShenGuildHallInfo = _0024IMb._0024CbE();
		if (souShenGuildHallInfo == null)
		{
			_1 = 13802;
			return false;
		}
		if (souShenGuildHallInfo._0024rLb(_1) == null)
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
		_0024IMb._0024nbE(list);
		return true;
	}

	public bool _0024Ihe(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024UYD(out _1))
		{
			return false;
		}
		SouShenGuildHallInfo souShenGuildHallInfo = _0024IMb._0024CbE();
		if (souShenGuildHallInfo == null)
		{
			_1 = 13802;
			return false;
		}
		if (souShenGuildHallInfo._0024SLb(_1) != null)
		{
			return true;
		}
		if (!m_unlockBossChanges.TryGetValue(_1, out var value))
		{
			_1 = 13838;
			return false;
		}
		m_unlockBossChanges.Remove(_1);
		_0024IMb._0024pbE(value);
		return true;
	}

	public bool _0024jhe(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024UYD(out _1))
		{
			return false;
		}
		SouShenGuildHallInfo souShenGuildHallInfo = _0024IMb._0024CbE();
		if (souShenGuildHallInfo == null)
		{
			_1 = 13802;
			return false;
		}
		if (souShenGuildHallInfo._0024sLb(_1) != null)
		{
			return true;
		}
		if (!m_unlockGuildHallMissionNPCs.TryGetValue(_1, out var value))
		{
			_1 = 13843;
			return false;
		}
		m_unlockGuildHallMissionNPCs.Remove(_1);
		_0024IMb._0024obE(value);
		return true;
	}

	public bool _0024Jhe(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024UYD(out _1))
		{
			return false;
		}
		if (_0024IMb._0024CbE() == null)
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
					_0024IMb._0024KbE(value.ID, value.CardType, _1);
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
				_0024IMb._0024KbE(configDataSouShenCardInfo.ID, configDataSouShenCardInfo.CardType, _1);
			}
			else if (_1 < 0)
			{
				_1 *= -1;
				_0024IMb._0024lbE(configDataSouShenCardInfo.ID, configDataSouShenCardInfo.CardType, _1);
				int num = _0024IMb._0024kbE(configDataSouShenCardInfo.ID, configDataSouShenCardInfo.CardType);
				foreach (SouShenCardGroupInfo value2 in _0024IMb._0024CbE().CardGroups.Values)
				{
					if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Monster)
					{
						int num2 = value2._0024FLb(configDataSouShenCardInfo.ID);
						for (int i = num; i < num2; i++)
						{
							_0024IMb._0024ibE(_1: false, value2.GroupId, configDataSouShenCardInfo.ID, _1: false);
						}
					}
					else if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Spell)
					{
						int num3 = value2._0024gLb(configDataSouShenCardInfo.ID);
						for (int j = num; j < num3; j++)
						{
							_0024IMb._0024ibE(_1: false, value2.GroupId, configDataSouShenCardInfo.ID, _1: false);
						}
					}
				}
			}
		}
		return true;
	}

	public bool _0024khe(int _1, out int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(_1) == null)
		{
			_1 = 3101;
			return false;
		}
		if (_0024OzD(_1))
		{
			_1 = 13863;
			return false;
		}
		_0024Ggc(_1);
		_1 = 0;
		return true;
	}

	public void _0024Khe()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024IMb._0024CbE();
		if (souShenGuildHallInfo == null)
		{
			return;
		}
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SouShenGuildHallMonsterRefinerInfo value in souShenGuildHallInfo.WaitOnlinedMonsterRefiners.Values)
		{
			int num = value._0024OLb(dateTime);
			int count = value._0024pLb().Count;
			stringBuilder.AppendFormat("id:{0}-weight:{1}-cards:{2} ,", value.ID, num, count);
		}
		_0024lPB("[SouShen] guild hall WaitOnlinedMonsterRefiners:{0}", stringBuilder.ToString());
	}

	public bool _0024lhe(int _1, out int _1)
	{
		ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(_1);
		if (configDataSouShenExploreEventInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (!_0024OzD(_1))
		{
			_1 = 13867;
			return false;
		}
		_0024IMb._0024TbE(_1);
		foreach (int activeFixedTimeEvent in configDataSouShenExploreEventInfo.ActiveFixedTimeEvents)
		{
			_0024IMb._0024vbE(activeFixedTimeEvent);
		}
		_1 = 0;
		return true;
	}

	public bool _0024Lhe(int _1, out int _1)
	{
		_1 = 0;
		SouShenCardGroupInfo souShenCardGroupInfo = _0024IMb._0024EbE(_1);
		if (souShenCardGroupInfo == null)
		{
			_1 = 13810;
			return false;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("id:{0} monsterRefinerId:{1}", _1, souShenCardGroupInfo._0024nLb());
		stringBuilder.AppendLine();
		stringBuilder.AppendFormat("charactercard:");
		stringBuilder.AppendLine();
		foreach (SouShenCardGroupCharacterInfo value in souShenCardGroupInfo.CharacterCards.Values)
		{
			int num = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(value.Id).InitCost + value._0024aLb() * 100 / ConfigDataSouShenConstInfo.ConstValue.SkillPoint2Cost;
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
		DebugUtility._0024Odb("[SouShen] CardGroup {0}", stringBuilder.ToString());
		return true;
	}

	public bool _0024uYD(out int _1)
	{
		_1 = 0;
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_SouShen, out _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024UYD(out int _1)
	{
		_1 = 0;
		if (!_0024uYD(out _1))
		{
			return false;
		}
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_SouShenGuildHall, out _1))
		{
			_1 = 13802;
			return false;
		}
		return true;
	}

	public bool _0024vYD(out int _1)
	{
		_1 = 0;
		if (!_0024uYD(out _1))
		{
			return false;
		}
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_SouShenRest, out _1))
		{
			_1 = 13803;
			return false;
		}
		return true;
	}

	public bool _0024VYD(out int _1)
	{
		_1 = 0;
		if (!_0024uYD(out _1))
		{
			return false;
		}
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_SouShenRoll, out _1))
		{
			_1 = 13805;
			return false;
		}
		return true;
	}

	public bool _0024wYD(out int _1)
	{
		_1 = 0;
		if (!_0024uYD(out _1))
		{
			return false;
		}
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_SouShenCardGroup, out _1))
		{
			_1 = 13804;
			return false;
		}
		return true;
	}

	public SouShenTimeInfo _0024WYD()
	{
		return _0024IMb._0024CbE()?.DLCTime;
	}

	public SouShenGuildHallInfo _0024xYD()
	{
		if (!_0024UYD(out var _))
		{
			return null;
		}
		return _0024IMb._0024CbE();
	}

	public SouShenGuildHallMonsterRefinerInfo _0024XYD(int _1)
	{
		return _0024IMb._0024CbE()?._0024rLb(_1);
	}

	public IEnumerable<SouShenGuildHallMonsterRefinerInfo> _0024yYD()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024IMb._0024CbE();
		if (souShenGuildHallInfo == null)
		{
			yield break;
		}
		foreach (SouShenGuildHallMonsterRefinerInfo item in souShenGuildHallInfo._0024RLb())
		{
			yield return item;
		}
	}

	public bool _0024YYD(out int _1)
	{
		_1 = 0;
		if (!_0024wYD(out _1))
		{
			return false;
		}
		if (_0024IMb._0024ebE(ConfigDataSouShenConstInfo.ConstValue.CardGroupNumMax) <= 0)
		{
			_1 = 13809;
			return false;
		}
		return true;
	}

	protected SouShenCardGroupInfo _0024hgc(int _1)
	{
		_0024lPB("[SouShen] CardGroupNewBase new CardGroup:{0}", _1);
		SouShenCardGroupInfo result = _0024IMb._0024GbE(_1);
		_0024dgc(_1);
		return result;
	}

	public bool _0024zYD(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024wYD(out _1))
		{
			return false;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = _0024IMb._0024EbE(_1);
		if (souShenCardGroupInfo == null)
		{
			_1 = 13810;
			return false;
		}
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		if (_0024vgc(_1))
		{
			_1 = 13811;
			return false;
		}
		if (configDataSouShenCardInfo.CardType != SouShenCardType.SouShenCardType_Character)
		{
			_1 = 13811;
			return false;
		}
		if (!_0024Igc(souShenCardGroupInfo, _1, out _1))
		{
			return false;
		}
		return true;
	}

	protected void _0024Hgc(int _1, int _1, List<int> _1, List<int> _1)
	{
		_0024lPB("[SouShen] CardGroupAddCharBase CardGroup:{0} cardId:{1}", _1, _1);
		_0024IMb._0024ibE(_1: true, _1, _1, _1: false);
		if (_1 != null)
		{
			foreach (int item in _1)
			{
				if (_0024BzD(_1, _1, item, _1: true, _1: true, out var _))
				{
					_0024Lgc(_1, _1, item, true, true, false);
				}
			}
		}
		if (_1 != null)
		{
			foreach (int item2 in _1)
			{
				if (_0024BzD(_1, _1, item2, _1: false, _1: true, out var _))
				{
					_0024Lgc(_1, _1, item2, false, true, false);
				}
			}
		}
		_0024dgc(_1);
	}

	public bool _0024ZYD(bool _1, int _1, int _1, bool _1, out int _1)
	{
		_1 = 0;
		if (!_0024wYD(out _1))
		{
			return false;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = _0024IMb._0024EbE(_1);
		if (souShenCardGroupInfo == null)
		{
			_1 = 13810;
			return false;
		}
		if (_1)
		{
			if (_1)
			{
				if (!_0024igc(souShenCardGroupInfo, _1, out _1))
				{
					return false;
				}
			}
			else
			{
				ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
				if (_0024vgc(_1))
				{
					_1 = 13811;
					return false;
				}
				if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character)
				{
					if (!_0024Igc(souShenCardGroupInfo, _1, out _1))
					{
						return false;
					}
				}
				else if (!_0024jgc(souShenCardGroupInfo, _1, configDataSouShenCardInfo.CardType, out _1))
				{
					return false;
				}
				if (souShenCardGroupInfo._0024fLb() >= ConfigDataSouShenConstInfo.ConstValue.CardGroupCardNum)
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
				if (souShenCardGroupInfo._0024FLb(_1) <= 0)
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
				if (souShenCardGroupInfo._0024gLb(_1) <= 0)
				{
					_1 = 13815;
					return false;
				}
			}
		}
		return true;
	}

	protected bool _0024igc(SouShenCardGroupInfo _1, int _1, out int _1)
	{
		_1 = 0;
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(_1);
		if (configDataSouShenMonsterRefinerInfo == null || configDataSouShenMonsterRefinerInfo.CharacterId <= 0)
		{
			_1 = 13847;
			return false;
		}
		if (m_compCharacterBase._0024ahD(configDataSouShenMonsterRefinerInfo.CharacterId) == null)
		{
			_1 = 13848;
			return false;
		}
		if (_1.MonsterRefinerId == _1)
		{
			_1 = 13849;
			return false;
		}
		if (_1._0024GLb(configDataSouShenMonsterRefinerInfo.CharacterId) != null)
		{
			_1 = 13817;
			return false;
		}
		return true;
	}

	protected bool _0024Igc(SouShenCardGroupInfo _1, int _1, out int _1)
	{
		_1 = 0;
		ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(_1);
		if (configDataSouShenCharacterCardInfo == null)
		{
			_1 = 13811;
			return false;
		}
		if (m_compCharacterBase._0024ahD(configDataSouShenCharacterCardInfo.CharacterId) == null)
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
		if (_1._0024GLb(_1) != null)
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

	protected bool _0024jgc(SouShenCardGroupInfo _1, int _1, SouShenCardType _1, out int _1)
	{
		_1 = 0;
		int num = _0024IMb._0024kbE(_1, _1);
		if (num <= 0)
		{
			_1 = 13812;
			return false;
		}
		int num2 = 0;
		switch (_1)
		{
		case SouShenCardType.SouShenCardType_Monster:
			num2 = _1._0024FLb(_1);
			break;
		case SouShenCardType.SouShenCardType_Spell:
			num2 = _1._0024gLb(_1);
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

	protected void _0024Jgc(bool _1, int _1, int _1, bool _1)
	{
		_0024lPB("[SouShen] CardGroupSaveBase CardGroup:{0} Add:{1} cardId:{2} bMonsterRefiner:{3}", _1, _1, _1, _1);
		_0024IMb._0024ibE(_1, _1, _1, _1);
		_0024dgc(_1);
	}

	public bool _0024azD(int _1, string _1, out int _1)
	{
		_1 = 0;
		if (!_0024wYD(out _1))
		{
			return false;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = _0024IMb._0024EbE(_1);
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

	protected void _0024kgc(int _1, string _1)
	{
		_0024lPB("[SouShen] CardGroupRenameBase CardGroup:{0} name:{1}", _1, _1);
		_0024IMb._0024HbE(_1, _1);
	}

	public bool _0024AzD(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024wYD(out _1))
		{
			return false;
		}
		if (_0024IMb._0024EbE(_1) == null)
		{
			_1 = 13810;
			return false;
		}
		return true;
	}

	protected virtual void _0024LWd(int _1)
	{
		_0024lPB("[SouShen] CardGroupDeleteBase delete CardGroup:{0}", _1);
		SouShenCardGroupInfo souShenCardGroupInfo = _0024IMb._0024EbE(_1);
		if (souShenCardGroupInfo != null)
		{
			m_operateLog.OutputSouShenFuZu(-1, souShenCardGroupInfo);
		}
		_0024IMb._0024hbE(_1);
		List<int> list = _0024IMb._0024gbE();
		if (list.Count > 0)
		{
			_0024IMb._0024FbE(list);
		}
		_0024dgc(_1);
	}

	public bool _0024bzD(List<int> _1, out int _1)
	{
		_1 = 0;
		if (!_0024wYD(out _1))
		{
			return false;
		}
		if (!_0024IMb._0024fbE(_1))
		{
			_1 = 13821;
			return false;
		}
		return true;
	}

	public bool _0024BzD(int _1, int _1, int _1, bool _1, bool _1, out int _1)
	{
		_1 = 0;
		if (!_0024wYD(out _1))
		{
			return false;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = _0024IMb._0024EbE(_1);
		if (souShenCardGroupInfo == null)
		{
			_1 = 13815;
			return false;
		}
		SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = souShenCardGroupInfo._0024GLb(_1);
		if (souShenCardGroupCharacterInfo == null)
		{
			_1 = 13815;
			return false;
		}
		if (!_0024Kgc(souShenCardGroupCharacterInfo, _1, _1, _1, out _1))
		{
			return false;
		}
		return true;
	}

	protected bool _0024Kgc(SouShenCardGroupCharacterInfo _1, int _1, bool _1, bool _1, out int _1)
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
			IStaticActor staticActor = m_compCharacterBase._0024ahD(configDataSouShenCharacterCardInfo.CharacterId);
			if (staticActor == null)
			{
				_1 = 13811;
				return false;
			}
			List<int> list = new List<int>();
			list.AddRange(staticActor._0024vCC());
			List<int> list2 = new List<int>();
			foreach (int item in staticActor._0024rCC())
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
				if (_0024lgc(configDataSouShenCharacterCardInfo.CharacterId, _1, _1.ActiveSkillIds, out _1))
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
				if (_0024lgc(configDataSouShenCharacterCardInfo.CharacterId, _1, _1.PassiveSkillIds, out _1))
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
			if ((configDataSouShenCardInfo.InitCost + (_1._0024aLb() + _1._0024ALb(_1, _1)) * 100 / ConfigDataSouShenConstInfo.ConstValue.SkillPoint2Cost) / 100 > ConfigDataSouShenConstInfo.ConstValue.CardGroupCostMax)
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

	private bool _0024lgc(int _1, int _1, List<int> _1, out int _1)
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

	protected void _0024Lgc(int _1, int _1, int _1, bool _1, bool _1, bool _1 = true)
	{
		_0024lPB("[SouShen] CardGroupEquipSkillBase CardGroup:{0} charCard:{1} equip:{2} skillId:{3} active:{4}", _1, _1, _1, _1, _1);
		_0024IMb._0024IbE(_1, _1, _1, _1, _1);
		if (_1)
		{
			_0024dgc(_1);
		}
	}

	public SouShenCardGroupInfo _0024czD(int _1)
	{
		return _0024IMb._0024EbE(_1);
	}

	public IEnumerable<SouShenCardGroupInfo> _0024CzD()
	{
		return _0024IMb._0024dbE();
	}

	public int _0024dzD(SouShenDayPeriod _1)
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024IMb._0024CbE();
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

	public bool _0024DzD(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024vYD(out _1))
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

	protected void _0024mgc(int _1)
	{
		_0024IMb._0024LbE(_1);
		SouShenTimeInfo souShenTimeInfo = _0024WYD();
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SouShenDayPeriodChange, souShenTimeInfo.Day, (int)souShenTimeInfo.DayPeriod);
		m_compPipeBase._0024AnD(gameEventDefault);
		_0024lPB("[SouShen] GuildHallDLCTimeChange goto DayPeriod:{0}", souShenTimeInfo.DayPeriod);
	}

	public int _0024ezD()
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(ConfigDataSouShenConstInfo.ConstValue.YaoChenItemId);
		if (configDataItemInfo == null)
		{
			return 0;
		}
		BagItem bagItem = m_compBagBase._0024KcD<BagItem>(configDataItemInfo.ItemType, configDataItemInfo.ID);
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

	public bool _0024EzD(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024VYD(out _1))
		{
			return false;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(ConfigDataSouShenConstInfo.ConstValue.YaoChenItemId);
		if (configDataItemInfo == null)
		{
			_1 = 3005;
			return false;
		}
		BagItem bagItem = m_compBagBase._0024KcD<BagItem>(configDataItemInfo.ItemType, configDataItemInfo.ID);
		if (bagItem == null)
		{
			_1 = 13826;
			return false;
		}
		int num = _0024ezD();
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

	protected void _0024Mgc(List<int> _1)
	{
		foreach (int item in _1)
		{
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(item);
			if (!_0024vgc(item) && configDataSouShenCardInfo.CardType != SouShenCardType.SouShenCardType_Character)
			{
				_0024IMb._0024KbE(item, configDataSouShenCardInfo.CardType, 1);
				_0024Cgc(item, 1, 2);
				_0024lPB("[SouShen] CardCompose id:{0} cardType:{1}", item, configDataSouShenCardInfo.CardType);
			}
		}
	}

	public bool _0024fzD(List<int> _1, out int _1)
	{
		_1 = 0;
		if (!_0024VYD(out _1))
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
			if (_0024vgc(item) || configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character)
			{
				_1 = 13811;
				return false;
			}
			if (_0024IMb._0024kbE(item, configDataSouShenCardInfo.CardType) <= ConfigDataSouShenConstInfo.ConstValue.OriginalCardNumMax)
			{
				_1 = 13827;
				return false;
			}
		}
		return true;
	}

	protected void _0024ngc(List<int> _1, out int _1)
	{
		_1 = 0;
		foreach (int item in _1)
		{
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(item);
			if (configDataSouShenCardInfo == null || configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character)
			{
				continue;
			}
			int num = _0024IMb._0024kbE(item, configDataSouShenCardInfo.CardType) - ConfigDataSouShenConstInfo.ConstValue.OriginalCardNumMax;
			if (num > 0)
			{
				_0024IMb._0024lbE(item, configDataSouShenCardInfo.CardType, num);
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
				_0024lPB("[SouShen] CardDeCompose id:{0} cardType:{1} num:{2}", item, configDataSouShenCardInfo.CardType, num);
			}
		}
	}

	public bool _0024FzD(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024wYD(out _1))
		{
			return false;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = _0024IMb._0024EbE(_1);
		if (souShenCardGroupInfo == null)
		{
			_1 = 13810;
			return false;
		}
		if (!souShenCardGroupInfo._0024ELb())
		{
			_1 = 13830;
			return false;
		}
		return true;
	}

	public bool _0024gzD(SouShenCardGroupExportInfo _1, out SouShenCardGroupExportInfo _1, out bool _1)
	{
		_1 = null;
		_1 = false;
		SouShenCardGroupInfo souShenCardGroupInfo = new SouShenCardGroupInfo
		{
			GroupId = -1
		};
		if (_1.MonsterRefinerId > 0 && _0024igc(souShenCardGroupInfo, _1.MonsterRefinerId, out var _2))
		{
			souShenCardGroupInfo.MonsterRefinerId = _1.MonsterRefinerId;
		}
		foreach (SouShenCardGroupCharacterInfo value3 in _1.CharacterCards.Values)
		{
			ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(value3.Id);
			if (configDataSouShenCharacterCardInfo == null || m_compCharacterBase._0024ahD(configDataSouShenCharacterCardInfo.CharacterId) == null || !_0024Igc(souShenCardGroupInfo, value3.Id, out _2))
			{
				continue;
			}
			SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = souShenCardGroupInfo._0024hLb(value3.Id);
			foreach (int activeSkillId in value3.ActiveSkillIds)
			{
				if (_0024Kgc(souShenCardGroupCharacterInfo, activeSkillId, _1: true, _1: true, out _2))
				{
					souShenCardGroupInfo._0024kLb(value3.Id, activeSkillId, true, true);
				}
			}
			foreach (int passiveSkillId in value3.PassiveSkillIds)
			{
				if (_0024Kgc(souShenCardGroupCharacterInfo, passiveSkillId, _1: false, _1: true, out _2))
				{
					souShenCardGroupInfo._0024kLb(value3.Id, passiveSkillId, false, true);
				}
			}
		}
		foreach (KeyValuePair<int, int> monsterCardId in _1.MonsterCardIds)
		{
			int key = monsterCardId.Key;
			int value = monsterCardId.Value;
			for (int i = 1; i <= value; i++)
			{
				if (_0024jgc(souShenCardGroupInfo, key, SouShenCardType.SouShenCardType_Monster, out _2))
				{
					souShenCardGroupInfo._0024iLb(key);
				}
			}
		}
		foreach (KeyValuePair<int, int> spellCardId in _1.SpellCardIds)
		{
			int key2 = spellCardId.Key;
			int value2 = spellCardId.Value;
			for (int j = 1; j <= value2; j++)
			{
				if (_0024jgc(souShenCardGroupInfo, key2, SouShenCardType.SouShenCardType_Spell, out _2))
				{
					souShenCardGroupInfo._0024jLb(key2);
				}
			}
		}
		_1 = souShenCardGroupInfo._0024dLb();
		_1 = !_1._0024ULb(_1);
		return true;
	}

	public bool _0024GzD(int _1, SouShenCardGroupExportInfo _1, out int _1)
	{
		_1 = 0;
		if (!_0024wYD(out _1))
		{
			return false;
		}
		if (_0024IMb._0024EbE(_1) == null)
		{
			_1 = 13810;
			return false;
		}
		if (_1 == null || !_1._0024uLb())
		{
			_1 = 13833;
			return false;
		}
		bool _2 = false;
		_0024gzD(_1, out var _, out _2);
		if (_2)
		{
			_1 = -33;
			return false;
		}
		return true;
	}

	protected void _0024Ngc(int _1, SouShenCardGroupExportInfo _1)
	{
		_0024IMb._0024JbE(_1, _1);
		_0024dgc(_1);
	}

	public bool _0024hzD(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024UYD(out _1))
		{
			return false;
		}
		SouShenGuildHallInfo souShenGuildHallInfo = _0024IMb._0024CbE();
		if (souShenGuildHallInfo == null)
		{
			_1 = 13802;
			return false;
		}
		SouShenMissionNPCInfo souShenMissionNPCInfo = souShenGuildHallInfo._0024sLb(_1);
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

	protected void _0024ogc(int _1)
	{
		_0024lPB("[SouShen] MissionNPCCompletedBase missionNPC:{0}", _1);
		_0024IMb._0024ObE(_1);
	}

	public SouShenFengYaoLuInfo _0024HzD(int _1)
	{
		ConfigDataSouShenFengYaoLuInfo configDataSouShenFengYaoLuInfo = ConfigDataLoader.Instance.GetConfigDataSouShenFengYaoLuInfo(_1);
		if (configDataSouShenFengYaoLuInfo == null)
		{
			return null;
		}
		SouShenFengYaoLuInfo souShenFengYaoLuInfo = new SouShenFengYaoLuInfo(configDataSouShenFengYaoLuInfo);
		souShenFengYaoLuInfo.UnlockInGallery = _0024Ogc(souShenFengYaoLuInfo.FengYaoLuConf.UnlockInGallery);
		souShenFengYaoLuInfo.UnlockHeadImg = _0024Ogc(souShenFengYaoLuInfo.FengYaoLuConf.UnlockHeadImg);
		souShenFengYaoLuInfo.UnlockName = _0024Ogc(souShenFengYaoLuInfo.FengYaoLuConf.UnlockName);
		souShenFengYaoLuInfo.UnlockAppearPlace = _0024Ogc(souShenFengYaoLuInfo.FengYaoLuConf.UnlockAppearPlace);
		souShenFengYaoLuInfo.UnlockAppearTime = _0024Ogc(souShenFengYaoLuInfo.FengYaoLuConf.UnlockAppearTime);
		return souShenFengYaoLuInfo;
	}

	private bool _0024Ogc(List<int> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return true;
		}
		foreach (int item in _1)
		{
			if (!_0024OzD(item))
			{
				return false;
			}
		}
		return true;
	}

	public IEnumerable<SouShenFengYaoLuInfo> _0024izD()
	{
		foreach (KeyValuePair<int, ConfigDataSouShenFengYaoLuInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenFengYaoLuInfo())
		{
			SouShenFengYaoLuInfo souShenFengYaoLuInfo = _0024HzD(item.Key);
			if (souShenFengYaoLuInfo != null)
			{
				yield return souShenFengYaoLuInfo;
			}
		}
	}

	public bool _0024mzD(out int _1)
	{
		_1 = 0;
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_SouShenPVPFast, out _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024MzD(out int _1)
	{
		_1 = 0;
		if (!_0024mzD(out _1))
		{
			return false;
		}
		SouShenGuildHallInfo souShenGuildHallInfo = _0024IMb._0024CbE();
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
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		if (_0024rgc(souShenGuildHallInfo.PVPInfo.WeekFirstWinDate, dateTime))
		{
			_1 = 13904;
			return false;
		}
		return true;
	}

	protected void _0024pgc()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024IMb._0024CbE();
		if (souShenGuildHallInfo != null && souShenGuildHallInfo.PVPInfo != null)
		{
			_0024lPB("[SouShen] PVPWeekFirstWinReward status:{0} winDate:{1}", souShenGuildHallInfo.PVPInfo.WeekFirstWinState, souShenGuildHallInfo.PVPInfo.WeekFirstWinDate);
			_0024IMb._0024VbE(0, null);
		}
	}

	protected void _0024Pgc()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024IMb._0024CbE();
		if (souShenGuildHallInfo != null && souShenGuildHallInfo.PVPInfo != null)
		{
			DateTime dateTime = m_compBasicCtxBase._0024Jpd();
			if (_0024rgc(souShenGuildHallInfo.PVPInfo.WeekFirstWinDate, dateTime))
			{
				_0024IMb._0024VbE(1, dateTime);
			}
			_0024lPB("[SouShen] PVPWeekRewardSetBase status:{0} winDate:{1}", souShenGuildHallInfo.PVPInfo.WeekFirstWinState, souShenGuildHallInfo.PVPInfo.WeekFirstWinDate);
		}
	}

	protected bool _0024qgc()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024IMb._0024CbE();
		if (souShenGuildHallInfo == null || souShenGuildHallInfo.PVPInfo == null)
		{
			return false;
		}
		bool result = false;
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		if (_0024rgc(souShenGuildHallInfo.PVPInfo.WeekFirstWinDate, dateTime) && souShenGuildHallInfo.PVPInfo.WeekFirstWinState == 1)
		{
			result = true;
			_0024IMb._0024VbE(-1, null);
		}
		return result;
	}

	protected void _0024Qgc(SouShenPVPBattleReportInfo _1)
	{
		_0024IMb._0024wbE(_1, ConfigDataSouShenPVPConstInfo.ConstValue.reportSaveMax);
	}

	protected bool _0024rgc(DateTime _1, DateTime _1)
	{
		return UnnaturalTimeCalculator._0024tMb(_1, ConfigDataSouShenPVPConstInfo.ConstValue.WeekRewardDay, ConfigDataSouShenPVPConstInfo.ConstValue.WeekRewardHour) != UnnaturalTimeCalculator._0024tMb(_1, ConfigDataSouShenPVPConstInfo.ConstValue.WeekRewardDay, ConfigDataSouShenPVPConstInfo.ConstValue.WeekRewardHour);
	}

	public bool _0024nzD(ulong _1, out int _1)
	{
		_1 = 0;
		if (!_0024mzD(out _1))
		{
			return false;
		}
		if (_0024IMb._0024WbE(_1) == null)
		{
			_1 = 13908;
			return false;
		}
		return true;
	}

	private void _0024Rgc()
	{
		_0024JMb.Clear();
		SouShenGuildHallInfo souShenGuildHallInfo = _0024IMb._0024CbE();
		foreach (KeyValuePair<int, ConfigDataSouShenGuildHallMonsterRefinerInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenGuildHallMonsterRefinerInfo())
		{
			ConfigDataSouShenGuildHallMonsterRefinerInfo value = item.Value;
			if (souShenGuildHallInfo != null && souShenGuildHallInfo._0024rLb(value.ID) == null)
			{
				SouShenGuildHallMonsterRefinerInfo souShenGuildHallMonsterRefinerInfo = new SouShenGuildHallMonsterRefinerInfo(value.ID);
				_0024JMb.set_Item(souShenGuildHallMonsterRefinerInfo.ID, souShenGuildHallMonsterRefinerInfo);
			}
		}
	}

	private void _0024sgc(int _1)
	{
		List<SouShenGuildHallMonsterRefinerInfo> list = new List<SouShenGuildHallMonsterRefinerInfo>();
		foreach (SouShenGuildHallMonsterRefinerInfo value in _0024JMb.Values)
		{
			if (value._0024oLb(_1) && _0024Ugc(value.UnlockConditions))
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
			_0024JMb.Remove(item.ID);
			_0024IMb._0024mbE(item);
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SouShenGuildHallMonsterRefinerUnlock, item.ID);
			m_compPipeBase._0024AnD(gameEventDefault);
			_0024lPB("[SouShen] GuildHallMonsterRefinerUnlockCheck monsterRefiner:{0} unlocked", item.ID);
		}
	}

	private void _0024Sgc()
	{
		m_unlockGuildHallMissionNPCs.Clear();
		SouShenGuildHallInfo souShenGuildHallInfo = _0024IMb._0024CbE();
		foreach (KeyValuePair<int, ConfigDataSouShenMissionRefinerInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenMissionRefinerInfo())
		{
			ConfigDataSouShenMissionRefinerInfo value = item.Value;
			if (souShenGuildHallInfo != null && souShenGuildHallInfo._0024sLb(value.ID) == null)
			{
				SouShenMissionNPCInfo souShenMissionNPCInfo = new SouShenMissionNPCInfo(value.ID);
				m_unlockGuildHallMissionNPCs.set_Item(souShenMissionNPCInfo.ID, souShenMissionNPCInfo);
			}
		}
	}

	private void _0024tgc(int _1)
	{
		List<SouShenMissionNPCInfo> list = new List<SouShenMissionNPCInfo>();
		foreach (SouShenMissionNPCInfo value in m_unlockGuildHallMissionNPCs.Values)
		{
			if (value._0024QLb(_1) && _0024Ugc(value.UnlockConditions))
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
			_0024IMb._0024obE(item);
			_0024lPB("[SouShen] GuildHallMissionNPCUnlockCheck MissionNPC:{0} unlocked", item.ID);
		}
	}

	private void _0024Tgc()
	{
		m_unlockBossChanges.Clear();
		SouShenGuildHallInfo souShenGuildHallInfo = _0024IMb._0024CbE();
		foreach (KeyValuePair<int, ConfigDataSouShenBossChallengeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenBossChallengeInfo())
		{
			ConfigDataSouShenBossChallengeInfo value = item.Value;
			if (souShenGuildHallInfo != null && souShenGuildHallInfo._0024SLb(value.ID) == null)
			{
				SouShenBossChallengeInfo souShenBossChallengeInfo = new SouShenBossChallengeInfo(value.ID);
				m_unlockBossChanges.set_Item(souShenBossChallengeInfo.Id, souShenBossChallengeInfo);
			}
		}
	}

	private void _0024ugc(int _1)
	{
		List<SouShenBossChallengeInfo> list = new List<SouShenBossChallengeInfo>();
		foreach (SouShenBossChallengeInfo value in m_unlockBossChanges.Values)
		{
			if (value._0024qLb(_1) && _0024Ugc(value.UnlockConds))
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
			_0024IMb._0024pbE(item);
			_0024lPB("[SouShen] GuildHallBossChallengeUnlockCheck BossChallenge:{0} unlocked", item.Id);
		}
	}

	protected bool _0024Ugc(List<int> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return true;
		}
		foreach (int item in _1)
		{
			if (!_0024OzD(item))
			{
				return false;
			}
		}
		return true;
	}

	protected virtual void _0024mhe()
	{
	}

	protected bool _0024vgc(int _1)
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		if (configDataSouShenCardInfo == null || !configDataSouShenCardInfo.IsSupportSouShen || configDataSouShenCardInfo.IsDisabled || configDataSouShenCardInfo.IsNPCOnly)
		{
			return true;
		}
		return false;
	}

	protected bool _0024Vgc(int _1)
	{
		if (_0024vgc(_1))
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
			return m_compCharacterBase._0024ahD(configDataSouShenCharacterCardInfo.CharacterId) != null;
		}
		case SouShenCardType.SouShenCardType_Monster:
			return _0024IMb._0024kbE(_1, SouShenCardType.SouShenCardType_Monster) > 0;
		case SouShenCardType.SouShenCardType_Spell:
			return _0024IMb._0024kbE(_1, SouShenCardType.SouShenCardType_Spell) > 0;
		default:
			return false;
		}
	}

	public bool _0024qzD(int _1, int _1, out int _1)
	{
		_1 = 0;
		ConfigDataSouShenSelectCardPoolInfo configDataSouShenSelectCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSelectCardPoolInfo(_1);
		if (configDataSouShenSelectCardPoolInfo == null)
		{
			_1 = 13878;
			return false;
		}
		if (configDataSouShenSelectCardPoolInfo.PoolType == SouShenSelectCardPoolType.SouShenSelectCardPoolType_Activity && !_0024aGc(_1))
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
		BagItem bagItem = m_compBagBase._0024KcD<BagItem>(configDataItemInfo.ItemType, configDataItemInfo.ID);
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

	public bool _0024QzD(int _1, out int _1)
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
		if (_0024IMb._0024kbE(_1, configDataSouShenCardInfo.CardType) >= ConfigDataSouShenConstInfo.ConstValue.OriginalCardNumMax)
		{
			_1 = 13813;
			return false;
		}
		return true;
	}

	public bool _0024rzD(int _1, out int _1)
	{
		if (!_0024QzD(_1, out _1))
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
			BagItem bagItem = m_compBagBase._0024KcD<BagItem>(configDataItemInfo.ItemType, configDataItemInfo.ID);
			if (bagItem == null || bagItem.m_count < item.Num)
			{
				_1 = 13882;
				return false;
			}
		}
		return true;
	}

	protected void _0024wgc(int _1)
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
				m_compBagBase._0024ocD(configDataItemInfo.ItemType, configDataItemInfo.ID, item.Num, GameFunctionType.GameFunctionType_SouShenComposeCard, text);
			}
		}
		_0024IMb._0024KbE(_1, configDataSouShenCardInfo.CardType, 1);
		_0024Cgc(_1, 1, 5);
	}

	public bool _0024RzD(out int _1)
	{
		_1 = 0;
		SouShenActiveTaskInfo souShenActiveTaskInfo = _0024IMb._0024zbE();
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024FTD(OperationalActivityType.OperationalActivityType_SouShenActiveTask);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024hCe(m_compBasicCtxBase._0024Jpd()))
		{
			_1 = 13883;
			return false;
		}
		int num = _0024Wgc();
		if (_0024xgc(num, souShenActiveTaskInfo.ActiveNumWhenGetReward).Count == 0)
		{
			_1 = 13883;
			return false;
		}
		return true;
	}

	protected int _0024Wgc()
	{
		int result = 0;
		ConfigDataItemInfo activeTaskItemConf = ConfigDataSouShenConstInfo.ConstValue.ActiveTaskItemConf;
		BagItem bagItem = m_compBagBase._0024KcD<BagItem>(activeTaskItemConf.ItemType, activeTaskItemConf.ID);
		if (bagItem != null)
		{
			result = bagItem.m_count;
		}
		return result;
	}

	protected List<ConfigDataSouShenActiveTaskRewardInfo> _0024xgc(int _1, int _1)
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

	protected List<ItemInfo> _0024Xgc(List<ConfigDataSouShenActiveTaskRewardInfo> _1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		foreach (ConfigDataSouShenActiveTaskRewardInfo item2 in _1)
		{
			foreach (ActiveRewardInfo reward in item2.Rewards)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(reward.ItemId);
				if (configDataItemInfo == null || reward.Num == 0)
				{
					_0024MPB("[SouShen] SouShenActiveTaskRewardGet ID:{0} itemId:{1} config error", item2.ID, reward.ItemId);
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

	protected void _0024ygc(ILBOperationalActivityBase _1)
	{
		if (_1._0024ECe().ActivityType == OperationalActivityType.OperationalActivityType_SouShenActiveTask)
		{
			_0024Mhe();
		}
	}

	protected void _0024Ygc(ILBOperationalActivityBase _1)
	{
		if (_1._0024ECe().ActivityType == OperationalActivityType.OperationalActivityType_SouShenActiveTask)
		{
			_0024zgc(m_compBasicCtxBase._0024Jpd());
		}
	}

	protected void _0024zgc(DateTime _1)
	{
		if (_0024IMb._0024zbE()._0024cmb())
		{
			_0024Mhe();
		}
		foreach (int activeTask in ConfigDataSouShenConstInfo.ConstValue.ActiveTaskList)
		{
			if (!m_compMissionBase._0024cSD(activeTask, out var _, out var _3, _1: false) && _3 != 4601)
			{
				_0024MPB("[SouShen][ActiveTask] - ActiveTaskStart mission:{0} Accept failed, err:{1}", activeTask, _3);
			}
		}
		_0024IMb._0024aBE(_1);
		_0024lPB("[SouShen][ActiveTask] ActiveTaskStart:{0}", _1);
	}

	protected virtual void _0024Mhe()
	{
		_0024Zgc();
	}

	protected void _0024Zgc()
	{
		SouShenActiveTaskInfo souShenActiveTaskInfo = _0024IMb._0024zbE();
		_0024lPB("[SouShen][ActiveTask] ResetActiveTask:{0}", souShenActiveTaskInfo.GetActiveTaskTime);
		m_compMissionBase._0024Kbe(MissionType.MissionType_SouShenActiveTask);
		int num = _0024Wgc();
		if (num > 0)
		{
			ConfigDataItemInfo activeTaskItemConf = ConfigDataSouShenConstInfo.ConstValue.ActiveTaskItemConf;
			m_compBagBase._0024ocD(activeTaskItemConf.ItemType, activeTaskItemConf.ID, num, GameFunctionType.GameFunctionType_SouShenActiveTask);
		}
		_0024IMb._0024ZbE();
	}

	protected bool _0024aGc(int _1)
	{
		bool result = false;
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		foreach (ILBOperationalActivityBase item in m_compOperationalActivityBase._0024cTD(OperationalActivityType.OperationalActivityType_SouShenSelectCard))
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = item._0024ECe();
			if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.OperationalActivityParms.Count != 0 && dateTime >= item._0024FCe() && dateTime <= item._0024gCe() && configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1 == _1)
			{
				result = true;
				break;
			}
		}
		return result;
	}
}
