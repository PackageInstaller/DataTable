using System;
using System.Collections.Generic;
using System.Text;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompSouShenBase(IGamePlayerCompOwner p1) : GamePlayerCompBase(p1), IGamePlayerCompSouShenBase, IGamePlayerComp, IGamePlayerSouShenBase, IGameEventPipeListener, ICustomizedProviderForBattle, ISouShenProviderForBattle
{
	private DateTime _0024gPb = DateTime.MinValue;

	private ISouShenDataContainerBase _0024GPb;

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

	private readonly List<int> _0024hPb = new List<int>();

	private Dictionary<int, SouShenGuildHallMonsterRefinerInfo> _0024HPb = new Dictionary<int, SouShenGuildHallMonsterRefinerInfo>();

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
		_0024GPb = _0024NrB()._0024JRd();
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBattleBase = _0024NrB()._0024aQD<GamePlayerCompBattleBase>("Battle");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compConditionBase = _0024NrB()._0024aQD<IGamePlayerCompConditionBase>("Condition");
		m_compMissionBase = _0024NrB()._0024aQD<IGamePlayerCompMissionBase>("Mission");
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compMailBase = _0024NrB()._0024aQD<IGamePlayerCompMailBase>("Mail");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		m_compPipeBase._0024RtD(this);
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
		};
		m_compBagBase._0024DID((BagItem p1) =>
		{
			if (p1 != null && p1.ItemConfig.FunParams.Count == 1)
			{
				int num = p1.ItemConfig.FunParams.get_Item(0);
				ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(num);
				if (configDataSouShenCardInfo == null || !configDataSouShenCardInfo.IsOriginalCard())
				{
					_0024qrB("[SouShen] OnOriginalCardAdd cardId:{0} not exist, or cardType == SouShenCardType_Character", num);
				}
				else
				{
					_0024GPb._0024JjE(num, configDataSouShenCardInfo.CardType, p1.m_count);
					_0024OrB("[SouShen] OnOriginalCardAdd cardId:{0} cardType:{1} num:{2}", num, configDataSouShenCardInfo.CardType, p1.m_count);
					_0024qjc(num, p1.m_count, 3);
				}
			}
		}, ItemType.ItemType_SouShenOriginalCard, 0);
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compBattleBase._0024Kld(this);
		m_compBattleBase._0024Lld(this);
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024Fke().ActivityType == OperationalActivityType.OperationalActivityType_SouShenActiveTask)
			{
				_0024NOe();
			}
		};
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024Fke().ActivityType == OperationalActivityType.OperationalActivityType_SouShenActiveTask)
			{
				_0024MJc(m_compBasicCtxBase._0024PUd());
			}
		};
		return true;
	}

	public override bool _0024Mwd()
	{
		if (!base._0024Mwd())
		{
			return false;
		}
		_0024fJc();
		_0024gJc();
		_0024hJc();
		return true;
	}

	public override void _0024Bxd()
	{
		base._0024Bxd();
		if (m_compBasicCtxBase != null)
		{
			m_compBasicCtxBase.EventOnDailyRefresh -= () =>
			{
			};
		}
		if (m_compBagBase != null)
		{
			m_compBagBase._0024eID((BagItem p1) =>
			{
				if (p1 != null && p1.ItemConfig.FunParams.Count == 1)
				{
					int num = p1.ItemConfig.FunParams.get_Item(0);
					ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(num);
					if (configDataSouShenCardInfo == null || !configDataSouShenCardInfo.IsOriginalCard())
					{
						_0024qrB("[SouShen] OnOriginalCardAdd cardId:{0} not exist, or cardType == SouShenCardType_Character", num);
					}
					else
					{
						_0024GPb._0024JjE(num, configDataSouShenCardInfo.CardType, p1.m_count);
						_0024OrB("[SouShen] OnOriginalCardAdd cardId:{0} cardType:{1} num:{2}", num, configDataSouShenCardInfo.CardType, p1.m_count);
						_0024qjc(num, p1.m_count, 3);
					}
				}
			}, ItemType.ItemType_SouShenOriginalCard, 0);
		}
		if (m_compOperationalActivityBase == null)
		{
			return;
		}
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024Fke().ActivityType == OperationalActivityType.OperationalActivityType_SouShenActiveTask)
			{
				_0024NOe();
			}
		};
		m_compOperationalActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024Fke().ActivityType == OperationalActivityType.OperationalActivityType_SouShenActiveTask)
			{
				_0024MJc(m_compBasicCtxBase._0024PUd());
			}
		};
	}

	public override void _0024FVd(uint p1)
	{
		base._0024FVd(p1);
		_0024Hjc();
	}

	private void _0024Hjc()
	{
		if (_0024gPb == DateTime.MinValue)
		{
			_0024gPb = _0024ijc(_0024gPb);
			_0024ecD();
		}
		if (m_compBasicCtxBase._0024PUd() >= _0024gPb)
		{
			_0024ecD();
			_0024gPb = _0024ijc(_0024gPb);
		}
	}

	private DateTime _0024ijc(DateTime p1)
	{
		if (p1 == DateTime.MinValue)
		{
			return UnnaturalTimeCalculator._0024CNb(m_compBasicCtxBase._0024PUd(), ConfigDataSouShenPVPConstInfo.ConstValue.WeekRewardDay, ConfigDataSouShenPVPConstInfo.ConstValue.WeekRewardHour);
		}
		return p1.AddDays(7.0);
	}

	protected virtual void _0024ecD()
	{
	}

	public bool _0024QFe(SouShenAchieveType p1, out int p2)
	{
		p2 = 0;
		if (_0024RFe(p1))
		{
			p2 = 13856;
			return false;
		}
		ConfigDataSouShenAchieveTypeRewardInfo configDataSouShenAchieveTypeRewardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenAchieveTypeRewardInfo((int)p1);
		if (configDataSouShenAchieveTypeRewardInfo == null)
		{
			p2 = -111;
			return false;
		}
		if (_0024rFe(p1) < configDataSouShenAchieveTypeRewardInfo.NeedPoint)
		{
			p2 = 13855;
			return false;
		}
		return true;
	}

	public int _0024rFe(SouShenAchieveType p1)
	{
		return _0024GPb._0024rjE(p1);
	}

	public bool _0024RFe(SouShenAchieveType p1)
	{
		return _0024GPb._0024qjE(p1);
	}

	public bool _0024sFe(int p1, out int p2)
	{
		p2 = 0;
		ConfigDataSouShenStoreSweepInfo configDataSouShenStoreSweepInfo = ConfigDataLoader.Instance.GetConfigDataSouShenStoreSweepInfo(p1);
		if (configDataSouShenStoreSweepInfo == null)
		{
			p2 = -111;
			return false;
		}
		if (configDataSouShenStoreSweepInfo.ActivityID != 0 && m_compOperationalActivityBase._0024yZD(configDataSouShenStoreSweepInfo.ActivityID, ActivtyOpenLimitFlag.InOperation) == null)
		{
			p2 = 5010;
			return false;
		}
		if (configDataSouShenStoreSweepInfo.UnlockMainProgress != 0 && !_0024vFe(configDataSouShenStoreSweepInfo.UnlockMainProgress))
		{
			p2 = 13867;
			return false;
		}
		if (configDataSouShenStoreSweepInfo.UseEnergy > 0 && !m_compBasicCtxBase._0024BJD(configDataSouShenStoreSweepInfo.UseEnergy))
		{
			p2 = 2005;
			return false;
		}
		return true;
	}

	protected void _0024Ijc(SouShenAchieveType p1)
	{
		_0024GPb._0024PjE(p1);
	}

	protected void _0024jjc(int p1)
	{
		ConfigDataSouShenStoreSweepInfo configDataSouShenStoreSweepInfo = ConfigDataLoader.Instance.GetConfigDataSouShenStoreSweepInfo(p1);
		if (configDataSouShenStoreSweepInfo.PlayerExp > 0)
		{
			m_compBasicCtxBase._0024dkD(configDataSouShenStoreSweepInfo.PlayerExp, GameFunctionType.GameFunctionType_SouShen, p1.ToString());
		}
		if (configDataSouShenStoreSweepInfo.UseEnergy > 0)
		{
			m_compBasicCtxBase._0024DkD(-configDataSouShenStoreSweepInfo.UseEnergy, GameFunctionType.GameFunctionType_SouShen, p3: false, p1.ToString());
		}
	}

	protected void _0024Jjc(int p1)
	{
		foreach (KeyValuePair<int, ConfigDataSouShenAchieveInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenAchieveInfo())
		{
			if (item.Value.RelateMission == p1)
			{
				ConfigDataSouShenAchieveRarityTypeInfo rarityConfCache = item.Value.RarityConfCache;
				if (rarityConfCache != null)
				{
					_0024GPb._0024QjE(item.Value.AchieveType, _0024GPb._0024rjE(item.Value.AchieveType) + rarityConfCache.AchievePoint);
				}
			}
		}
	}

	public void _0024uFe(SouShenCardGroupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		int num = p1._0024Wmb();
		if (num > 0)
		{
			ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(num);
			if (configDataSouShenMonsterRefinerInfo != null)
			{
				IStaticActor staticActor = m_compCharacterBase._0024snD(configDataSouShenMonsterRefinerInfo.CharacterId);
				if (staticActor != null)
				{
					p1.MonsterRefinerSkinId = staticActor._0024JJC();
				}
			}
		}
		foreach (KeyValuePair<int, SouShenCardGroupCharacterInfo> characterCard in p1.CharacterCards)
		{
			int key = characterCard.Key;
			ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(key);
			if (configDataSouShenCharacterCardInfo != null)
			{
				IStaticActor staticActor2 = m_compCharacterBase._0024snD(configDataSouShenCharacterCardInfo.CharacterId);
				if (staticActor2 != null)
				{
					characterCard.Value.SkinId = staticActor2._0024JJC();
				}
			}
		}
	}

	protected SouShenCardGroupInfo _0024kjc()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024GPb._0024BjE();
		if (souShenGuildHallInfo == null)
		{
			return null;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = _0024GPb._0024DjE(souShenGuildHallInfo.BattleSelectCardGroupId);
		if (souShenCardGroupInfo == null || !souShenCardGroupInfo._0024omb())
		{
			return null;
		}
		return souShenCardGroupInfo._0024nmb();
	}

	public bool _0024pFe(bool p1, int p2, int p3, out int p4)
	{
		p4 = 0;
		if (!_0024AFe(out p4))
		{
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p4 = 8946;
			return false;
		}
		int p5 = 0;
		if (!_0024Kjc(p1, p2, p3, p4: true, out var _, out p5, out p4))
		{
			return false;
		}
		return true;
	}

	private bool _0024Kjc(bool p1, int p2, int p3, bool p4, out BattleType p5, out int p6, out int p7)
	{
		p7 = 0;
		p5 = BattleType.BattleType_None;
		p6 = 0;
		if (p1)
		{
			SouShenGuildHallInfo souShenGuildHallInfo = _0024GPb._0024BjE();
			if (souShenGuildHallInfo == null)
			{
				p7 = 13801;
				return false;
			}
			switch (p2)
			{
			case 1:
			{
				p5 = BattleType.BattleType_SouShenBoss;
				SouShenBossChallengeInfo souShenBossChallengeInfo = souShenGuildHallInfo._0024cMb(p3);
				if (souShenBossChallengeInfo == null)
				{
					p7 = 13838;
					return false;
				}
				if (!souShenBossChallengeInfo.Unlocked)
				{
					p7 = 13839;
					return false;
				}
				p6 = souShenBossChallengeInfo.BossChallengeInfoConf.BattleSceneId;
				break;
			}
			case 2:
				p5 = BattleType.BattleType_SouShenMonsterRefiner;
				if (!_0024bFe(out p7))
				{
					return false;
				}
				if (p4)
				{
					SouShenGuildHallMonsterRefinerInfo value = null;
					if (!souShenGuildHallInfo.OnlinedMonsterRefiners.TryGetValue(p3, out value))
					{
						p7 = 13840;
						return false;
					}
					p6 = value.GuildHallMonsterRefinerConf.BattleSceneId;
				}
				else
				{
					SouShenGuildHallMonsterRefinerInfo souShenGuildHallMonsterRefinerInfo = souShenGuildHallInfo._0024AMb(p3);
					if (souShenGuildHallMonsterRefinerInfo == null)
					{
						p7 = 13835;
						return false;
					}
					p6 = souShenGuildHallMonsterRefinerInfo.GuildHallMonsterRefinerConf.BattleSceneId;
				}
				break;
			default:
				p7 = -33;
				return false;
			}
		}
		else if (!_0024Tjc(p2, out p7, out p5, out p6))
		{
			return false;
		}
		return true;
	}

	protected void _0024ljc(bool p1, int p2, int p3)
	{
		BattleType p4 = BattleType.BattleType_None;
		int p5 = 0;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int p6 = 0;
		int p7 = 0;
		if (p1)
		{
			num = 1;
			SouShenGuildHallInfo souShenGuildHallInfo = _0024GPb._0024BjE();
			if (souShenGuildHallInfo == null)
			{
				return;
			}
			switch (p2)
			{
			case 1:
			{
				p4 = BattleType.BattleType_SouShenBoss;
				SouShenBossChallengeInfo souShenBossChallengeInfo = souShenGuildHallInfo._0024cMb(p3);
				p5 = souShenBossChallengeInfo.BossChallengeInfoConf.BattleSceneId;
				num2 = p2;
				num3 = souShenBossChallengeInfo.Id;
				break;
			}
			case 2:
			{
				p4 = BattleType.BattleType_SouShenMonsterRefiner;
				SouShenGuildHallMonsterRefinerInfo value = null;
				souShenGuildHallInfo.OnlinedMonsterRefiners.TryGetValue(p3, out value);
				p5 = value.GuildHallMonsterRefinerConf.BattleSceneId;
				num2 = p2;
				num3 = value.ID;
				p6 = value.ID;
				m_operateLog.OutputSouShenLuanKong(souShenGuildHallInfo.DLCTime.DayPeriod, value.ID, 1, null, null, null, 0, 0);
				break;
			}
			}
		}
		else
		{
			num = 2;
			num2 = p2;
			_0024wFe(p2, out p4, out p5, out p6, out p7);
			m_operateLog.OutputSouShenDitu(p2, SouShenDituStatus.StartBattle);
		}
		m_operateLog.OutputSouShenDiTuFight(1, p4, p1 ? 1 : 2, (p7 > 0) ? 1 : 2, 0, null, null);
		m_compBattleBase._0024LKd(p4, p5, num, num2, num3, p6, p7);
	}

	protected int _0024Ljc()
	{
		return m_compBattleBase._0024KKd(0);
	}

	protected bool _0024mjc()
	{
		return m_compBattleBase._0024KKd(1) == 1;
	}

	protected int _0024Mjc()
	{
		return m_compBattleBase._0024KKd(2);
	}

	protected int _0024njc()
	{
		return m_compBattleBase._0024KKd(3);
	}

	protected int _0024Njc()
	{
		return m_compBattleBase._0024KKd(4);
	}

	public int _0024UFe()
	{
		return m_compBattleBase._0024KKd(5);
	}

	public bool _0024PFe(BattleRecord p1, out int p2)
	{
		p2 = 0;
		if (!_0024AFe(out p2))
		{
			return false;
		}
		if (p1 == null)
		{
			p2 = -33;
			return false;
		}
		int num = _0024Ljc();
		bool p3 = _0024mjc();
		int p4 = _0024Mjc();
		int p5 = _0024njc();
		int p6 = 0;
		if (!_0024Kjc(p3, p4, p5, p4: false, out var p7, out p6, out p2))
		{
			return false;
		}
		if (num != p1.m_battleSceneId || num != p6)
		{
			p2 = 1042;
			return false;
		}
		BattleType battleType = m_compBattleBase._0024kKd();
		if (p7 != battleType)
		{
			p2 = 1041;
			return false;
		}
		return true;
	}

	public void _0024qFe(int p1)
	{
		if (p1 == 0)
		{
			_0024hPb.Clear();
		}
		else if (ConfigDataLoader.Instance.GetConfigDataSouShenCardCustomBuf(p1) != null && !_0024hPb.Contains(p1))
		{
			_0024hPb.Add(p1);
		}
	}

	protected void _0024ojc(SouShenBattleResultInfo p1)
	{
		if (p1.Param1 == 1)
		{
			_0024GPb._0024OjE(p1.Param2, p1.BattleDamage);
			_0024OrB("[SouShen] GuildHallBattleFinishBase bossId:{0} ", p1.Param2);
		}
		else
		{
			if (p1.Param1 != 2)
			{
				return;
			}
			List<int> list = new List<int>();
			if (p1.RollCardIds != null && p1.RollCardIds.Count > 0)
			{
				list.AddRange(p1.RollCardIds);
			}
			DateTime dateTime = m_compBasicCtxBase._0024PUd().AddHours(ConfigDataSouShenConstInfo.ConstValue.MonsterRefinerLeaveRestore);
			_0024GPb._0024MjE(p1.Param2, dateTime, list);
			if (p1.RollCardIds != null)
			{
				foreach (int rollCardId in p1.RollCardIds)
				{
					ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(rollCardId);
					if (configDataSouShenCardInfo != null && configDataSouShenCardInfo.IsOriginalCard())
					{
						_0024GPb._0024JjE(rollCardId, configDataSouShenCardInfo.CardType, 1);
						_0024OrB("[SouShen] GuildHallBattleFinishBase Get one Card:{0} type:{1} from MonsterRefiner：{2}", rollCardId, configDataSouShenCardInfo.CardType, p1.Param2);
						_0024qjc(rollCardId, 1, 1);
						m_operateLog.OutputSouShenHunFu(1, 3, 2, rollCardId, 1);
					}
				}
			}
			_0024OrB("[SouShen] GuildHallBattleFinishBase refinerId:{0} restoreTime:{1} rolledCardIds:{2}", p1.Param2, dateTime, list.Count);
		}
	}

	protected void _0024Ojc(BattleResultStatInfo p1, BattleRecord p2, List<int> p3)
	{
		BattleType battleType = m_compBattleBase._0024kKd();
		m_compBattleBase._0024Eld(battleType, p2, p1._0024Sfb());
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.SouShenBattleFinish, 5);
		objectGameEvent._0024iHb(0, battleType);
		objectGameEvent._0024iHb(1, p1);
		objectGameEvent._0024iHb(2, _0024mjc() ? 1 : 0);
		objectGameEvent._0024iHb(3, _0024Mjc());
		objectGameEvent._0024iHb(4, _0024njc());
		m_compPipeBase._0024StD(objectGameEvent);
		if (p3 == null)
		{
			return;
		}
		foreach (int item in p3)
		{
			m_compBattleBase._0024YKd(item);
		}
	}

	public IEnumerable<BattleType> _0024Rld()
	{
		yield return BattleType.BattleType_SouShenMonsterRefiner;
		yield return BattleType.BattleType_SouShenBoss;
		yield return BattleType.BattleType_SouShenNormal;
	}

	private bool _0024Yoe(BattleType p1, out int p2)
	{
		p2 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024sld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Yoe
		return this._0024Yoe(p1, out p2);
	}

	private IEnumerable<int> _0024zoe(BattleType p1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Sld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zoe
		return this._0024zoe(p1);
	}

	private BattleBase _0024Zoe(BattleType p1, IPropertiesCalculaterPool p2)
	{
		if (p1 == BattleType.BattleType_SouShenBoss || p1 == BattleType.BattleType_SouShenMonsterRefiner)
		{
			return new Battle4SouShenCard(p1);
		}
		return new Battle4SinglePlayer(p2);
	}

	BattleBase ICustomizedProviderForBattle._0024tld(BattleType p1, IPropertiesCalculaterPool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Zoe
		return this._0024Zoe(p1, p2);
	}

	private void _0024aOe(BattleType p1)
	{
	}

	void ICustomizedProviderForBattle._0024Tld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $aOe
		this._0024aOe(p1);
	}

	private void _0024AOe(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	void ICustomizedProviderForBattle._0024uld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $AOe
		this._0024AOe(p1, out p2);
	}

	private BattleCamp _0024bOe(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Uld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bOe
		return this._0024bOe(p1);
	}

	private bool _0024BOe(BattleType p1)
	{
		if (p1 == BattleType.BattleType_SouShenNormal)
		{
			return false;
		}
		return true;
	}

	bool ICustomizedProviderForBattle._0024vld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $BOe
		return this._0024BOe(p1);
	}

	private bool _0024cOe(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		p3 = 0;
		switch (p1)
		{
		case BattleType.BattleType_SouShenMonsterRefiner:
			if (p2 != null && p2.Count > 0)
			{
				p3 = 13844;
				return false;
			}
			break;
		case BattleType.BattleType_SouShenBoss:
			if (p2 != null && p2.Count > 0)
			{
				p3 = 13844;
				return false;
			}
			break;
		}
		return true;
	}

	bool ICustomizedProviderForBattle._0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cOe
		return this._0024cOe(p1, p2, out p3);
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	private void _0024COe(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
	}

	void ICustomizedProviderForBattle._0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $COe
		this._0024COe(p1, ref p2, ref p3, ref p4, ref p5);
	}

	private void _0024dOe(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		foreach (int item2 in _0024hPb)
		{
			PlayerEnvironmentInfo.BuffInfo item = new PlayerEnvironmentInfo.BuffInfo
			{
				SrcType = BufSrcType.SouShenCardCustomBuf,
				BuffId = item2
			};
			p2.EnvBuffs.Add(item);
		}
	}

	void ICustomizedProviderForBattle._0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dOe
		this._0024dOe(p1, ref p2, ref p3, p4);
	}

	private void _0024DOe(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
	}

	void ICustomizedProviderForBattle._0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DOe
		this._0024DOe(p1, p2, ref p3, ref p4);
	}

	private void _0024eOe(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
	}

	void ICustomizedProviderForBattle._0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eOe
		this._0024eOe(p1, p2, ref p3, ref p4);
	}

	private IEnumerable<int> _0024EOe(BattleType p1)
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024yld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $EOe
		return this._0024EOe(p1);
	}

	private IEnumerable<BattleType> _0024fOe()
	{
		yield return BattleType.BattleType_SouShenMonsterRefiner;
		yield return BattleType.BattleType_SouShenBoss;
	}

	IEnumerable<BattleType> ISouShenProviderForBattle._0024Yld()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fOe
		return this._0024fOe();
	}

	private bool _0024FOe(BattleType p1)
	{
		return true;
	}

	bool ISouShenProviderForBattle._0024zld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FOe
		return this._0024FOe(p1);
	}

	private void _0024gOe(BattleType p1, PlayerTeamBattleFormationInfo p2)
	{
		SouShenCardGroupInfo souShenCardGroupInfo = null;
		int num = _0024UFe();
		souShenCardGroupInfo = ((num <= 0) ? _0024kjc() : SouShenCardGroupInfo._0024Lmb(num));
		if (souShenCardGroupInfo != null)
		{
			_0024uFe(souShenCardGroupInfo);
		}
		p2.m_cardGroupInfo = souShenCardGroupInfo;
		p2.m_souShenNPCMonsterRefinerId = _0024UFe();
	}

	void ISouShenProviderForBattle._0024Zld(BattleType p1, PlayerTeamBattleFormationInfo p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gOe
		this._0024gOe(p1, p2);
	}

	private bool _0024GOe(BattleType p1, PlayerTeamBattleFormationInfo p2, out int p3)
	{
		p3 = 0;
		if (p2 == null)
		{
			p3 = 1087;
			return false;
		}
		if (p2.m_souShenNPCMonsterRefinerId != _0024UFe())
		{
			p3 = 13846;
			return false;
		}
		SouShenCardGroupInfo cardGroupInfo = p2.m_cardGroupInfo;
		int souShenNPCMonsterRefinerId = p2.m_souShenNPCMonsterRefinerId;
		if (cardGroupInfo == null && souShenNPCMonsterRefinerId <= 0)
		{
			p3 = 13846;
			return false;
		}
		if (souShenNPCMonsterRefinerId > 0)
		{
			SouShenCardGroupInfo souShenCardGroupInfo = SouShenCardGroupInfo._0024Lmb(souShenNPCMonsterRefinerId);
			_0024uFe(souShenCardGroupInfo);
			if (souShenCardGroupInfo == null || !souShenCardGroupInfo._0024umb(cardGroupInfo))
			{
				p3 = 13841;
				return false;
			}
		}
		else
		{
			SouShenCardGroupInfo souShenCardGroupInfo2 = _0024IFe(cardGroupInfo.GroupId);
			if (souShenCardGroupInfo2 == null || !souShenCardGroupInfo2._0024omb())
			{
				p3 = 13841;
				return false;
			}
			SouShenCardGroupInfo souShenCardGroupInfo3 = souShenCardGroupInfo2._0024nmb();
			_0024uFe(souShenCardGroupInfo3);
			if (!souShenCardGroupInfo3._0024umb(cardGroupInfo))
			{
				p3 = 13841;
				return false;
			}
		}
		return true;
	}

	bool ISouShenProviderForBattle._0024aLd(BattleType p1, PlayerTeamBattleFormationInfo p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GOe
		return this._0024GOe(p1, p2, out p3);
	}

	private bool _0024hOe(BattleType p1)
	{
		return p1 == BattleType.BattleType_SouShenMonsterRefiner;
	}

	bool ISouShenProviderForBattle._0024ALd(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hOe
		return this._0024hOe(p1);
	}

	private void _0024HOe(BattleType p1, PlayerTeamBattleFormationInfo p2)
	{
		if (p1 == BattleType.BattleType_SouShenMonsterRefiner)
		{
			p2.m_souShenNPCMonsterRefinerId = _0024Njc();
			if (m_compBattleBase._0024KKd(3) == 3)
			{
				SouShenCardGroupInfo souShenCardGroupInfo = _0024GPb._0024DjE(p2.m_souShenNPCMonsterRefinerId);
				p2.m_cardGroupInfo = souShenCardGroupInfo._0024nmb();
			}
			else
			{
				p2.m_cardGroupInfo = SouShenCardGroupInfo._0024Lmb(p2.m_souShenNPCMonsterRefinerId);
			}
		}
	}

	void ISouShenProviderForBattle._0024bLd(BattleType p1, PlayerTeamBattleFormationInfo p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HOe
		this._0024HOe(p1, p2);
	}

	private bool _0024iOe(BattleType p1, PlayerTeamBattleFormationInfo p2, out int p3)
	{
		p3 = 0;
		if (p1 == BattleType.BattleType_SouShenBoss)
		{
			if (p2 != null)
			{
				p3 = 1087;
				return false;
			}
			return true;
		}
		if (p2 == null)
		{
			p3 = 1087;
			return false;
		}
		int num = _0024Njc();
		if (p2.m_souShenNPCMonsterRefinerId != num || num <= 0)
		{
			p3 = 13842;
			return false;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = SouShenCardGroupInfo._0024Lmb(num);
		if (p2.m_cardGroupInfo == null || souShenCardGroupInfo == null || !p2.m_cardGroupInfo._0024umb(souShenCardGroupInfo))
		{
			p3 = 13842;
			return false;
		}
		return true;
	}

	bool ISouShenProviderForBattle._0024BLd(BattleType p1, PlayerTeamBattleFormationInfo p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iOe
		return this._0024iOe(p1, p2, out p3);
	}

	private void _0024pjc(BagItem p1)
	{
		if (p1 != null && p1.ItemConfig.FunParams.Count == 1)
		{
			int num = p1.ItemConfig.FunParams.get_Item(0);
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(num);
			if (configDataSouShenCardInfo == null || !configDataSouShenCardInfo.IsOriginalCard())
			{
				_0024qrB("[SouShen] OnOriginalCardAdd cardId:{0} not exist, or cardType == SouShenCardType_Character", num);
				return;
			}
			_0024GPb._0024JjE(num, configDataSouShenCardInfo.CardType, p1.m_count);
			_0024OrB("[SouShen] OnOriginalCardAdd cardId:{0} cardType:{1} num:{2}", num, configDataSouShenCardInfo.CardType, p1.m_count);
			_0024qjc(num, p1.m_count, 3);
		}
	}

	private void _0024Pjc(int p1)
	{
		_0024OrB("[SouShen] OnEvent - OnExploreEventComplete eventId:{0}", p1);
		_0024FJc(p1);
		_0024GJc(p1);
		_0024HJc(p1);
	}

	protected void _0024qjc(int p1, int p2, int p3)
	{
		GameEventDefault p4 = new GameEventDefault(GameEventIdDefine.SouShenGetOriginalCard, p1, p2, p3);
		m_compPipeBase._0024StD(p4);
	}

	protected void _0024Qjc(int p1)
	{
		GameEventDefault p2 = new GameEventDefault(GameEventIdDefine.SouShenCardGroupSave, p1);
		m_compPipeBase._0024StD(p2);
		SouShenCardGroupInfo souShenCardGroupInfo = _0024GPb._0024DjE(p1);
		if (souShenCardGroupInfo != null)
		{
			m_operateLog.OutputSouShenFuZu(1, souShenCardGroupInfo);
		}
	}

	protected void _0024rjc(int p1, int p2, bool p3)
	{
		if (!ConfigDataLoader.Instance.IsInnerForceArcaneSkill(p2))
		{
			return;
		}
		int innerForceArcaneSkillPreSkill = ConfigDataLoader.Instance.GetInnerForceArcaneSkillPreSkill(p2);
		if (!ConfigDataLoader.Instance.IsInnerForceArcaneSkill(innerForceArcaneSkillPreSkill))
		{
			return;
		}
		ConfigDataSouShenCharacterCardInfo characterCardByCharId = ConfigDataSouShenCharacterCardInfo.GetCharacterCardByCharId(p1);
		if (characterCardByCharId == null)
		{
			return;
		}
		foreach (SouShenCardGroupInfo item in _0024GPb._0024cjE())
		{
			SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = item._0024qmb(characterCardByCharId.ID);
			if (souShenCardGroupCharacterInfo != null && souShenCardGroupCharacterInfo._0024Kmb(innerForceArcaneSkillPreSkill))
			{
				_0024GPb._0024ijE(item.GroupId, souShenCardGroupCharacterInfo.Id, innerForceArcaneSkillPreSkill, p2);
				_0024Qjc(item.GroupId);
			}
		}
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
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

	public virtual void OnEvent(GameEvent p1)
	{
		switch (p1.m_eventId)
		{
		case GameEventIdDefine.CompleteMission:
		{
			GameEventDefault gameEventDefault2 = p1 as GameEventDefault;
			_0024Jjc(gameEventDefault2.m_p1);
			break;
		}
		case GameEventIdDefine.SouShenExploreEventComplete:
			if (p1 is GameEventDefault gameEventDefault3)
			{
				if (ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(gameEventDefault3.m_p1) != null)
				{
					_0024Pjc(gameEventDefault3.m_p1);
					break;
				}
				_0024qrB("[SouShen] OnEvent - SouShenExploreEventComplete p1:{0} not defined", gameEventDefault3.m_p1);
			}
			break;
		case GameEventIdDefine.CharacterLearnSkill:
			if (p1 is GameEventDefault gameEventDefault)
			{
				_0024rjc(gameEventDefault.m_p1, gameEventDefault.m_p2, gameEventDefault.m_p3 == 1);
			}
			break;
		}
	}

	public bool _0024vFe(int p1)
	{
		return _0024GPb._0024sjE(p1);
	}

	public bool _0024VFe(int p1, out int p2)
	{
		if (!_0024tjc(p1, out p2))
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(p1).IsBattleEvent())
		{
			p2 = 13864;
			return false;
		}
		return true;
	}

	public bool _0024wFe(int p1, out BattleType p2, out int p3, out int p4, out int p5)
	{
		p2 = BattleType.BattleType_None;
		p3 = 0;
		p4 = 0;
		p5 = 0;
		ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(p1);
		if (configDataSouShenExploreEventInfo == null || !configDataSouShenExploreEventInfo.IsBattleEvent())
		{
			return false;
		}
		bool flag = _0024dFe()._0024imb();
		switch (configDataSouShenExploreEventInfo.TriggerType)
		{
		case SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_BattleNormal:
			p2 = BattleType.BattleType_SouShenNormal;
			p3 = (flag ? configDataSouShenExploreEventInfo.Param2 : configDataSouShenExploreEventInfo.Param1);
			break;
		case SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_BattleMonsterRefiner:
			p2 = BattleType.BattleType_SouShenMonsterRefiner;
			p3 = (flag ? configDataSouShenExploreEventInfo.Param2 : configDataSouShenExploreEventInfo.Param1);
			p4 = configDataSouShenExploreEventInfo.Param3;
			p5 = configDataSouShenExploreEventInfo.Param4;
			break;
		case SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_BattleBoss:
			p2 = BattleType.BattleType_SouShenBoss;
			p3 = (flag ? configDataSouShenExploreEventInfo.Param2 : configDataSouShenExploreEventInfo.Param1);
			p5 = configDataSouShenExploreEventInfo.Param3;
			break;
		}
		return true;
	}

	protected bool _0024Rjc(int p1)
	{
		ConfigDataSouShenExploreAreaInfo configDataSouShenExploreAreaInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreAreaInfo(p1);
		if (configDataSouShenExploreAreaInfo == null)
		{
			return false;
		}
		if (configDataSouShenExploreAreaInfo.UnlockEventId != 0 && !_0024GPb._0024sjE(configDataSouShenExploreAreaInfo.UnlockEventId))
		{
			return false;
		}
		return true;
	}

	protected bool _0024sjc(int p1, out int p2)
	{
		ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(p1);
		if (configDataSouShenExploreEventInfo == null)
		{
			p2 = 13860;
			return false;
		}
		if (!_0024Rjc(configDataSouShenExploreEventInfo.Area))
		{
			p2 = 13861;
			return false;
		}
		foreach (SouShenExploreEventUnlockCondition unlockCondition in configDataSouShenExploreEventInfo.UnlockConditions)
		{
			if (!_0024Sjc(p1, unlockCondition))
			{
				p2 = 13862;
				return false;
			}
		}
		p2 = 0;
		return true;
	}

	protected bool _0024Sjc(int p1, SouShenExploreEventUnlockCondition p2)
	{
		switch (p2.Type)
		{
		case SouShenExploreEventUnlockType.SouShenExploreEventUnlockType_PreEvent:
			return _0024GPb._0024sjE(p2.P1);
		case SouShenExploreEventUnlockType.SouShenExploreEventUnlockType_HaveCard:
			return _0024jJc(p2.P1);
		case SouShenExploreEventUnlockType.SouShenExploreEventUnlockType_CompleteMission:
			return m_compMissionBase._0024tyD(p2.P1);
		case SouShenExploreEventUnlockType.SouShenExploreEventUnlockType_FixedTime:
		{
			if (!_0024GPb._0024TjE(p1, out var p3))
			{
				return false;
			}
			return p3.AddMinutes(p2.P1) <= m_compBasicCtxBase._0024PUd();
		}
		case SouShenExploreEventUnlockType.SouShenExploreEventUnlockType_DayPeriod:
		{
			SouShenTimeInfo souShenTimeInfo = _0024dFe();
			return (p2.P1 & (1 << (int)(souShenTimeInfo.DayPeriod - 1))) != 0;
		}
		default:
			return false;
		}
	}

	private bool _0024tjc(int p1, out int p2)
	{
		if (!_0024AFe(out p2))
		{
			return false;
		}
		if (!_0024sjc(p1, out p2))
		{
			return false;
		}
		if (_0024vFe(p1))
		{
			p2 = 13863;
			return false;
		}
		return true;
	}

	private bool _0024Tjc(int p1, out int p2, out BattleType p3, out int p4)
	{
		if (!_0024tjc(p1, out p2))
		{
			p3 = BattleType.BattleType_None;
			p4 = 0;
			return false;
		}
		if (!_0024wFe(p1, out p3, out p4, out int p5, out p5))
		{
			p2 = 13865;
			return false;
		}
		if (p4 <= 0)
		{
			p2 = 13866;
			return false;
		}
		return true;
	}

	protected void _0024ujc(int p1)
	{
		ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(p1);
		SouShenDayPeriod dayPeriod = _0024dFe().DayPeriod;
		_0024GPb._0024RjE(p1);
		if (configDataSouShenExploreEventInfo.CostDayPeriods > 0)
		{
			_0024Zjc(configDataSouShenExploreEventInfo.CostDayPeriods);
		}
		DateTime p2 = m_compBasicCtxBase._0024PUd();
		_0024GPb._0024tjE(configDataSouShenExploreEventInfo.ActiveFixedTimeEvents, p2);
		m_compPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.SouShenExploreEventComplete, p1, (int)dayPeriod));
	}

	public bool _0024IOe(int p1, out int p2)
	{
		p2 = 0;
		if (!_0024bFe(out p2))
		{
			return false;
		}
		SouShenGuildHallInfo souShenGuildHallInfo = _0024GPb._0024BjE();
		if (souShenGuildHallInfo == null)
		{
			p2 = 13802;
			return false;
		}
		if (souShenGuildHallInfo._0024AMb(p1) != null)
		{
			p2 = 13834;
			return false;
		}
		if (!_0024HPb.TryGetValue(p1, out var value))
		{
			p2 = 13835;
			return false;
		}
		_0024HPb.Remove(p1);
		_0024GPb._0024ljE(value);
		return true;
	}

	public bool _0024jOe(int p1, bool p2, out int p3)
	{
		p3 = 0;
		if (!_0024bFe(out p3))
		{
			return false;
		}
		SouShenGuildHallInfo souShenGuildHallInfo = _0024GPb._0024BjE();
		if (souShenGuildHallInfo == null)
		{
			p3 = 13802;
			return false;
		}
		if (souShenGuildHallInfo._0024AMb(p1) == null)
		{
			p3 = 13835;
			return false;
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, SouShenGuildHallMonsterRefinerInfo> onlinedMonsterRefiner in souShenGuildHallInfo.OnlinedMonsterRefiners)
		{
			list.Add(onlinedMonsterRefiner.Key);
		}
		if (p2)
		{
			if (!list.Contains(p1))
			{
				list.Add(p1);
			}
		}
		else if (list.Contains(p1))
		{
			list.Remove(p1);
		}
		_0024GPb._0024mjE(list);
		return true;
	}

	public bool _0024JOe(int p1, out int p2)
	{
		p2 = 0;
		if (!_0024bFe(out p2))
		{
			return false;
		}
		SouShenGuildHallInfo souShenGuildHallInfo = _0024GPb._0024BjE();
		if (souShenGuildHallInfo == null)
		{
			p2 = 13802;
			return false;
		}
		if (souShenGuildHallInfo._0024cMb(p1) != null)
		{
			return true;
		}
		if (!m_unlockBossChanges.TryGetValue(p1, out var value))
		{
			p2 = 13838;
			return false;
		}
		m_unlockBossChanges.Remove(p1);
		_0024GPb._0024ojE(value);
		return true;
	}

	public bool _0024kOe(int p1, out int p2)
	{
		p2 = 0;
		if (!_0024bFe(out p2))
		{
			return false;
		}
		SouShenGuildHallInfo souShenGuildHallInfo = _0024GPb._0024BjE();
		if (souShenGuildHallInfo == null)
		{
			p2 = 13802;
			return false;
		}
		if (souShenGuildHallInfo._0024BMb(p1) != null)
		{
			return true;
		}
		if (!m_unlockGuildHallMissionNPCs.TryGetValue(p1, out var value))
		{
			p2 = 13843;
			return false;
		}
		m_unlockGuildHallMissionNPCs.Remove(p1);
		_0024GPb._0024njE(value);
		return true;
	}

	public bool _0024KOe(int p1, int p2, out int p3)
	{
		p3 = 0;
		if (!_0024bFe(out p3))
		{
			return false;
		}
		if (_0024GPb._0024BjE() == null)
		{
			p3 = 13802;
			return false;
		}
		if (p1 == 0)
		{
			foreach (KeyValuePair<int, ConfigDataSouShenCardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenCardInfo())
			{
				ConfigDataSouShenCardInfo value = item.Value;
				if (value.IsOriginalCard() && !value.IsDisabled && !value.IsNPCOnly && p2 > 0)
				{
					_0024GPb._0024JjE(value.ID, value.CardType, p2);
				}
			}
		}
		else
		{
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1);
			if (configDataSouShenCardInfo == null || !configDataSouShenCardInfo.IsOriginalCard() || configDataSouShenCardInfo.IsDisabled || configDataSouShenCardInfo.IsNPCOnly)
			{
				p3 = 13811;
				return false;
			}
			if (p2 > 0)
			{
				_0024GPb._0024JjE(configDataSouShenCardInfo.ID, configDataSouShenCardInfo.CardType, p2);
			}
			else if (p2 < 0)
			{
				p2 *= -1;
				_0024GPb._0024kjE(configDataSouShenCardInfo.ID, configDataSouShenCardInfo.CardType, p2);
				int num = _0024GPb._0024jjE(configDataSouShenCardInfo.ID, configDataSouShenCardInfo.CardType);
				foreach (SouShenCardGroupInfo value2 in _0024GPb._0024BjE().CardGroups.Values)
				{
					if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Monster)
					{
						int num2 = value2._0024pmb(configDataSouShenCardInfo.ID);
						for (int i = num; i < num2; i++)
						{
							_0024GPb._0024hjE(p1: false, value2.GroupId, configDataSouShenCardInfo.ID, p4: false);
						}
					}
					else if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Spell)
					{
						int num3 = value2._0024Pmb(configDataSouShenCardInfo.ID);
						for (int j = num; j < num3; j++)
						{
							_0024GPb._0024hjE(p1: false, value2.GroupId, configDataSouShenCardInfo.ID, p4: false);
						}
					}
				}
			}
		}
		return true;
	}

	public bool _0024lOe(int p1, out int p2)
	{
		if (ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(p1) == null)
		{
			p2 = 3101;
			return false;
		}
		if (_0024vFe(p1))
		{
			p2 = 13863;
			return false;
		}
		_0024ujc(p1);
		p2 = 0;
		return true;
	}

	public void _0024LOe()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024GPb._0024BjE();
		if (souShenGuildHallInfo == null)
		{
			return;
		}
		DateTime p = m_compBasicCtxBase._0024PUd();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SouShenGuildHallMonsterRefinerInfo value in souShenGuildHallInfo.WaitOnlinedMonsterRefiners.Values)
		{
			int num = value._0024ymb(p);
			int count = value._0024Ymb().Count;
			stringBuilder.AppendFormat("id:{0}-weight:{1}-cards:{2} ,", value.ID, num, count);
		}
		_0024OrB("[SouShen] guild hall WaitOnlinedMonsterRefiners:{0}", stringBuilder.ToString());
	}

	public bool _0024mOe(int p1, out int p2)
	{
		ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(p1);
		if (configDataSouShenExploreEventInfo == null)
		{
			p2 = 3101;
			return false;
		}
		if (!_0024vFe(p1))
		{
			p2 = 13867;
			return false;
		}
		_0024GPb._0024SjE(p1);
		foreach (int activeFixedTimeEvent in configDataSouShenExploreEventInfo.ActiveFixedTimeEvents)
		{
			_0024GPb._0024ujE(activeFixedTimeEvent);
		}
		p2 = 0;
		return true;
	}

	public bool _0024MOe(int p1, out int p2)
	{
		p2 = 0;
		SouShenCardGroupInfo souShenCardGroupInfo = _0024GPb._0024DjE(p1);
		if (souShenCardGroupInfo == null)
		{
			p2 = 13810;
			return false;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("id:{0} monsterRefinerId:{1}", p1, souShenCardGroupInfo._0024Wmb());
		stringBuilder.AppendLine();
		stringBuilder.AppendFormat("charactercard:");
		stringBuilder.AppendLine();
		foreach (SouShenCardGroupCharacterInfo value in souShenCardGroupInfo.CharacterCards.Values)
		{
			int num = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(value.Id).InitCost + value._0024Jmb() * 100 / ConfigDataSouShenConstInfo.ConstValue.SkillPoint2Cost;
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
		DebugUtility._0024VDb("[SouShen] CardGroup {0}", stringBuilder.ToString());
		return true;
	}

	public bool _0024AFe(out int p1)
	{
		p1 = 0;
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_SouShen, out p1))
		{
			return false;
		}
		return true;
	}

	public bool _0024bFe(out int p1)
	{
		p1 = 0;
		if (!_0024AFe(out p1))
		{
			return false;
		}
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_SouShenGuildHall, out p1))
		{
			p1 = 13802;
			return false;
		}
		return true;
	}

	public bool _0024BFe(out int p1)
	{
		p1 = 0;
		if (!_0024AFe(out p1))
		{
			return false;
		}
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_SouShenRest, out p1))
		{
			p1 = 13803;
			return false;
		}
		return true;
	}

	public bool _0024cFe(out int p1)
	{
		p1 = 0;
		if (!_0024AFe(out p1))
		{
			return false;
		}
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_SouShenRoll, out p1))
		{
			p1 = 13805;
			return false;
		}
		return true;
	}

	public bool _0024CFe(out int p1)
	{
		p1 = 0;
		if (!_0024AFe(out p1))
		{
			return false;
		}
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_SouShenCardGroup, out p1))
		{
			p1 = 13804;
			return false;
		}
		return true;
	}

	public SouShenTimeInfo _0024dFe()
	{
		return _0024GPb._0024BjE()?.DLCTime;
	}

	public SouShenGuildHallInfo _0024DFe()
	{
		if (!_0024bFe(out var _))
		{
			return null;
		}
		return _0024GPb._0024BjE();
	}

	public SouShenGuildHallMonsterRefinerInfo _0024eFe(int p1)
	{
		return _0024GPb._0024BjE()?._0024AMb(p1);
	}

	public IEnumerable<SouShenGuildHallMonsterRefinerInfo> _0024EFe()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024GPb._0024BjE();
		if (souShenGuildHallInfo == null)
		{
			yield break;
		}
		foreach (SouShenGuildHallMonsterRefinerInfo item in souShenGuildHallInfo._0024bMb())
		{
			yield return item;
		}
	}

	public bool _0024fFe(out int p1)
	{
		p1 = 0;
		if (!_0024CFe(out p1))
		{
			return false;
		}
		if (_0024GPb._0024djE(ConfigDataSouShenConstInfo.ConstValue.CardGroupNumMax) <= 0)
		{
			p1 = 13809;
			return false;
		}
		return true;
	}

	protected SouShenCardGroupInfo _0024Ujc(int p1)
	{
		_0024OrB("[SouShen] CardGroupNewBase new CardGroup:{0}", p1);
		SouShenCardGroupInfo result = _0024GPb._0024FjE(p1);
		_0024Qjc(p1);
		return result;
	}

	public bool _0024FFe(int p1, int p2, out int p3)
	{
		p3 = 0;
		if (!_0024CFe(out p3))
		{
			return false;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = _0024GPb._0024DjE(p1);
		if (souShenCardGroupInfo == null)
		{
			p3 = 13810;
			return false;
		}
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p2);
		if (_0024IJc(p2))
		{
			p3 = 13811;
			return false;
		}
		if (configDataSouShenCardInfo.CardType != SouShenCardType.SouShenCardType_Character)
		{
			p3 = 13811;
			return false;
		}
		if (!_0024wjc(souShenCardGroupInfo, p2, out p3))
		{
			return false;
		}
		return true;
	}

	protected void _0024vjc(int p1, int p2, List<int> p3, List<int> p4)
	{
		_0024OrB("[SouShen] CardGroupAddCharBase CardGroup:{0} cardId:{1}", p1, p2);
		_0024GPb._0024hjE(p1: true, p1, p2, p4: false);
		if (p3 != null)
		{
			foreach (int item in p3)
			{
				if (_0024iFe(p1, p2, item, p4: true, p5: true, out var _))
				{
					_0024zjc(p1, p2, item, p4: true, p5: true, p6: false);
				}
			}
		}
		if (p4 != null)
		{
			foreach (int item2 in p4)
			{
				if (_0024iFe(p1, p2, item2, p4: false, p5: true, out var _))
				{
					_0024zjc(p1, p2, item2, p4: false, p5: true, p6: false);
				}
			}
		}
		_0024Qjc(p1);
	}

	public bool _0024gFe(bool p1, int p2, int p3, bool p4, out int p5)
	{
		p5 = 0;
		if (!_0024CFe(out p5))
		{
			return false;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = _0024GPb._0024DjE(p2);
		if (souShenCardGroupInfo == null)
		{
			p5 = 13810;
			return false;
		}
		if (p1)
		{
			if (p4)
			{
				if (!_0024Vjc(souShenCardGroupInfo, p3, out p5))
				{
					return false;
				}
			}
			else
			{
				ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p3);
				if (_0024IJc(p3))
				{
					p5 = 13811;
					return false;
				}
				if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character)
				{
					if (!_0024wjc(souShenCardGroupInfo, p3, out p5))
					{
						return false;
					}
				}
				else if (!_0024Wjc(souShenCardGroupInfo, p3, configDataSouShenCardInfo.CardType, out p5))
				{
					return false;
				}
				if (souShenCardGroupInfo._0024Omb() >= ConfigDataSouShenConstInfo.ConstValue.CardGroupCardNum)
				{
					p5 = 13818;
					return false;
				}
			}
		}
		else if (p4)
		{
			if (souShenCardGroupInfo.MonsterRefinerId != p3)
			{
				p5 = 13815;
				return false;
			}
		}
		else
		{
			ConfigDataSouShenCardInfo configDataSouShenCardInfo2 = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p3);
			if (configDataSouShenCardInfo2 == null)
			{
				p5 = 13811;
				return false;
			}
			if (configDataSouShenCardInfo2.CardType == SouShenCardType.SouShenCardType_Character)
			{
				if (!souShenCardGroupInfo.CharacterCards.ContainsKey(p3))
				{
					p5 = 13815;
					return false;
				}
			}
			else if (configDataSouShenCardInfo2.CardType == SouShenCardType.SouShenCardType_Monster)
			{
				if (souShenCardGroupInfo._0024pmb(p3) <= 0)
				{
					p5 = 13815;
					return false;
				}
			}
			else
			{
				if (configDataSouShenCardInfo2.CardType != SouShenCardType.SouShenCardType_Spell)
				{
					p5 = 13811;
					return false;
				}
				if (souShenCardGroupInfo._0024Pmb(p3) <= 0)
				{
					p5 = 13815;
					return false;
				}
			}
		}
		return true;
	}

	protected bool _0024Vjc(SouShenCardGroupInfo p1, int p2, out int p3)
	{
		p3 = 0;
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(p2);
		if (configDataSouShenMonsterRefinerInfo == null || configDataSouShenMonsterRefinerInfo.CharacterId <= 0)
		{
			p3 = 13847;
			return false;
		}
		if (m_compCharacterBase._0024snD(configDataSouShenMonsterRefinerInfo.CharacterId) == null)
		{
			p3 = 13848;
			return false;
		}
		if (p1.MonsterRefinerId == p2)
		{
			p3 = 13849;
			return false;
		}
		if (p1._0024qmb(configDataSouShenMonsterRefinerInfo.CharacterId) != null)
		{
			p3 = 13817;
			return false;
		}
		return true;
	}

	protected bool _0024wjc(SouShenCardGroupInfo p1, int p2, out int p3)
	{
		p3 = 0;
		ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(p2);
		if (configDataSouShenCharacterCardInfo == null)
		{
			p3 = 13811;
			return false;
		}
		if (m_compCharacterBase._0024snD(configDataSouShenCharacterCardInfo.CharacterId) == null)
		{
			p3 = 13812;
			return false;
		}
		ConfigDataSouShenMonsterRefinerInfo charRefinerByCharId = ConfigDataSouShenMonsterRefinerInfo.GetCharRefinerByCharId(configDataSouShenCharacterCardInfo.CharacterId);
		if (charRefinerByCharId != null && p1.MonsterRefinerId == charRefinerByCharId.ID)
		{
			p3 = 13816;
			return false;
		}
		if (p1._0024qmb(p2) != null)
		{
			p3 = 13814;
			return false;
		}
		if (p1.CharacterCards.Count == ConfigDataSouShenConstInfo.ConstValue.CardGroupCharacterCardNum)
		{
			p3 = 13832;
			return false;
		}
		return true;
	}

	protected bool _0024Wjc(SouShenCardGroupInfo p1, int p2, SouShenCardType p3, out int p4)
	{
		p4 = 0;
		int num = _0024GPb._0024jjE(p2, p3);
		if (num <= 0)
		{
			p4 = 13812;
			return false;
		}
		int num2 = 0;
		switch (p3)
		{
		case SouShenCardType.SouShenCardType_Monster:
			num2 = p1._0024pmb(p2);
			break;
		case SouShenCardType.SouShenCardType_Spell:
			num2 = p1._0024Pmb(p2);
			break;
		}
		num2++;
		if (num2 > ConfigDataSouShenConstInfo.ConstValue.OriginalCardNumMax)
		{
			p4 = 13818;
			return false;
		}
		if (num < num2)
		{
			p4 = 13819;
			return false;
		}
		int num3 = ConfigDataSouShenConstInfo.ConstValue.CardGroupCardNum - p1.CharacterCards.Count;
		int num4 = 0;
		foreach (int value in p1.MonsterCardIds.Values)
		{
			num4 += value;
		}
		foreach (int value2 in p1.SpellCardIds.Values)
		{
			num4 += value2;
		}
		num4++;
		if (num4 > num3)
		{
			p4 = 13831;
			return false;
		}
		return true;
	}

	protected void _0024xjc(bool p1, int p2, int p3, bool p4)
	{
		_0024OrB("[SouShen] CardGroupSaveBase CardGroup:{0} Add:{1} cardId:{2} bMonsterRefiner:{3}", p2, p1, p3, p4);
		_0024GPb._0024hjE(p1, p2, p3, p4);
		_0024Qjc(p2);
	}

	public bool _0024GFe(int p1, string p2, out int p3)
	{
		p3 = 0;
		if (!_0024CFe(out p3))
		{
			return false;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = _0024GPb._0024DjE(p1);
		if (souShenCardGroupInfo == null)
		{
			p3 = 13810;
			return false;
		}
		if (souShenCardGroupInfo.GroupName == p2)
		{
			p3 = 13820;
			return false;
		}
		return true;
	}

	protected void _0024Xjc(int p1, string p2)
	{
		_0024OrB("[SouShen] CardGroupRenameBase CardGroup:{0} name:{1}", p1, p2);
		_0024GPb._0024GjE(p1, p2);
	}

	public bool _0024hFe(int p1, out int p2)
	{
		p2 = 0;
		if (!_0024CFe(out p2))
		{
			return false;
		}
		if (_0024GPb._0024DjE(p1) == null)
		{
			p2 = 13810;
			return false;
		}
		return true;
	}

	protected virtual void _0024XcD(int p1)
	{
		_0024OrB("[SouShen] CardGroupDeleteBase delete CardGroup:{0}", p1);
		SouShenCardGroupInfo souShenCardGroupInfo = _0024GPb._0024DjE(p1);
		if (souShenCardGroupInfo != null)
		{
			m_operateLog.OutputSouShenFuZu(-1, souShenCardGroupInfo);
		}
		_0024GPb._0024gjE(p1);
		List<int> list = _0024GPb._0024fjE();
		if (list.Count > 0)
		{
			_0024GPb._0024EjE(list);
		}
		_0024Qjc(p1);
	}

	public bool _0024HFe(List<int> p1, out int p2)
	{
		p2 = 0;
		if (!_0024CFe(out p2))
		{
			return false;
		}
		if (!_0024GPb._0024ejE(p1))
		{
			p2 = 13821;
			return false;
		}
		return true;
	}

	public bool _0024iFe(int p1, int p2, int p3, bool p4, bool p5, out int p6)
	{
		p6 = 0;
		if (!_0024CFe(out p6))
		{
			return false;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = _0024GPb._0024DjE(p1);
		if (souShenCardGroupInfo == null)
		{
			p6 = 13815;
			return false;
		}
		SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = souShenCardGroupInfo._0024qmb(p2);
		if (souShenCardGroupCharacterInfo == null)
		{
			p6 = 13815;
			return false;
		}
		if (!_0024yjc(souShenCardGroupCharacterInfo, p3, p4, p5, out p6))
		{
			return false;
		}
		return true;
	}

	protected bool _0024yjc(SouShenCardGroupCharacterInfo p1, int p2, bool p3, bool p4, out int p5)
	{
		p5 = 0;
		if (p4)
		{
			ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(p1.Id);
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1.Id);
			if (configDataSouShenCharacterCardInfo == null || configDataSouShenCardInfo == null)
			{
				p5 = 13811;
				return false;
			}
			IStaticActor staticActor = m_compCharacterBase._0024snD(configDataSouShenCharacterCardInfo.CharacterId);
			if (staticActor == null)
			{
				p5 = 13811;
				return false;
			}
			List<int> list = new List<int>();
			list.AddRange(staticActor._0024MiC());
			List<int> list2 = new List<int>();
			foreach (int item in staticActor._0024IiC())
			{
				if (!list.Contains(item))
				{
					list2.Add(item);
				}
			}
			if (p3)
			{
				if (!list2.Contains(p2))
				{
					p5 = 13822;
					return false;
				}
				if (_0024Yjc(configDataSouShenCharacterCardInfo.CharacterId, p2, p1.ActiveSkillIds, out p5))
				{
					return false;
				}
			}
			else
			{
				if (!list.Contains(p2))
				{
					p5 = 13822;
					return false;
				}
				if (_0024Yjc(configDataSouShenCharacterCardInfo.CharacterId, p2, p1.PassiveSkillIds, out p5))
				{
					return false;
				}
			}
			int num = p1.ActiveSkillIds.Count + p1.PassiveSkillIds.Count;
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CanEquipSkillCountMax);
			if (num >= configDataConfigableConstInt)
			{
				p5 = 13823;
				return false;
			}
			if ((configDataSouShenCardInfo.InitCost + (p1._0024Jmb() + p1._0024kmb(p2, p3)) * 100 / ConfigDataSouShenConstInfo.ConstValue.SkillPoint2Cost) / 100 > ConfigDataSouShenConstInfo.ConstValue.CardGroupCostMax)
			{
				p5 = 13823;
				return false;
			}
		}
		else
		{
			List<int> list3 = ((!p3) ? p1.PassiveSkillIds : p1.ActiveSkillIds);
			if (!list3.Contains(p2))
			{
				p5 = 13824;
				return false;
			}
		}
		return true;
	}

	private bool _0024Yjc(int p1, int p2, List<int> p3, out int p4)
	{
		p4 = 0;
		if (p3.Count == 0)
		{
			return false;
		}
		p4 = 0;
		ConfigDataInnerForceArcaneSkillInfo innerForceArcaneSkillConf = ConfigDataLoader.Instance.GetInnerForceArcaneSkillConf(p1, p2);
		if (innerForceArcaneSkillConf == null)
		{
			return false;
		}
		if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(p2))
		{
			if (p3.Contains(innerForceArcaneSkillConf.OriginalSkillId))
			{
				p4 = 11114;
				return true;
			}
		}
		else if (p3.Contains(innerForceArcaneSkillConf.Skill1) || p3.Contains(innerForceArcaneSkillConf.Skill2))
		{
			p4 = 11116;
			return true;
		}
		return false;
	}

	protected void _0024zjc(int p1, int p2, int p3, bool p4, bool p5, bool p6 = true)
	{
		_0024OrB("[SouShen] CardGroupEquipSkillBase CardGroup:{0} charCard:{1} equip:{2} skillId:{3} active:{4}", p1, p2, p5, p3, p4);
		_0024GPb._0024HjE(p1, p2, p3, p4, p5);
		if (p6)
		{
			_0024Qjc(p1);
		}
	}

	public SouShenCardGroupInfo _0024IFe(int p1)
	{
		return _0024GPb._0024DjE(p1);
	}

	public IEnumerable<SouShenCardGroupInfo> _0024jFe()
	{
		return _0024GPb._0024cjE();
	}

	public int _0024JFe(SouShenDayPeriod p1)
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024GPb._0024BjE();
		if (souShenGuildHallInfo == null || souShenGuildHallInfo.DLCTime == null)
		{
			return 0;
		}
		SouShenTimeInfo dLCTime = souShenGuildHallInfo.DLCTime;
		if (dLCTime.DayPeriod == p1)
		{
			return 0;
		}
		int num = 0;
		if (p1 > dLCTime.DayPeriod)
		{
			for (SouShenDayPeriod souShenDayPeriod = dLCTime.DayPeriod + 1; souShenDayPeriod <= p1; souShenDayPeriod++)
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
			for (SouShenDayPeriod souShenDayPeriod3 = SouShenDayPeriod.SouShenDayPeriod_Morning; souShenDayPeriod3 <= p1; souShenDayPeriod3++)
			{
				num++;
			}
		}
		return num;
	}

	public bool _0024kFe(int p1, out int p2)
	{
		p2 = 0;
		if (!_0024BFe(out p2))
		{
			return false;
		}
		int num = 4;
		if (p1 <= 0 || p1 >= num)
		{
			p2 = -33;
			return false;
		}
		return true;
	}

	protected void _0024Zjc(int p1)
	{
		_0024GPb._0024KjE(p1);
		SouShenTimeInfo souShenTimeInfo = _0024dFe();
		GameEventDefault p2 = new GameEventDefault(GameEventIdDefine.SouShenDayPeriodChange, souShenTimeInfo.Day, (int)souShenTimeInfo.DayPeriod);
		m_compPipeBase._0024StD(p2);
		_0024OrB("[SouShen] GuildHallDLCTimeChange goto DayPeriod:{0}", souShenTimeInfo.DayPeriod);
	}

	public int _0024KFe()
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(ConfigDataSouShenConstInfo.ConstValue.YaoChenItemId);
		if (configDataItemInfo == null)
		{
			return 0;
		}
		BagItem bagItem = m_compBagBase._0024liD<BagItem>(configDataItemInfo.ItemType, configDataItemInfo.ID);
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

	public bool _0024lFe(int p1, out int p2)
	{
		p2 = 0;
		if (!_0024cFe(out p2))
		{
			return false;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(ConfigDataSouShenConstInfo.ConstValue.YaoChenItemId);
		if (configDataItemInfo == null)
		{
			p2 = 3005;
			return false;
		}
		BagItem bagItem = m_compBagBase._0024liD<BagItem>(configDataItemInfo.ItemType, configDataItemInfo.ID);
		if (bagItem == null)
		{
			p2 = 13826;
			return false;
		}
		int num = _0024KFe();
		if (p1 < 1 || p1 > num)
		{
			p2 = 13825;
			return false;
		}
		int num2 = ConfigDataSouShenConstInfo.ConstValue.RollOnceNeedYaoChen * p1;
		if (bagItem == null || bagItem.m_count < num2)
		{
			p2 = 13826;
			return false;
		}
		return true;
	}

	protected void _0024aJc(List<int> p1)
	{
		foreach (int item in p1)
		{
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(item);
			if (!_0024IJc(item) && configDataSouShenCardInfo.CardType != SouShenCardType.SouShenCardType_Character)
			{
				_0024GPb._0024JjE(item, configDataSouShenCardInfo.CardType, 1);
				_0024qjc(item, 1, 2);
				_0024OrB("[SouShen] CardCompose id:{0} cardType:{1}", item, configDataSouShenCardInfo.CardType);
			}
		}
	}

	public bool _0024LFe(List<int> p1, out int p2)
	{
		p2 = 0;
		if (!_0024cFe(out p2))
		{
			return false;
		}
		if (p1.Count == 0)
		{
			p2 = -33;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataItemInfo(ConfigDataSouShenConstInfo.ConstValue.YaoChenItemId) == null)
		{
			p2 = 3005;
			return false;
		}
		foreach (int item in p1)
		{
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(item);
			if (_0024IJc(item) || configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character)
			{
				p2 = 13811;
				return false;
			}
			if (_0024GPb._0024jjE(item, configDataSouShenCardInfo.CardType) <= ConfigDataSouShenConstInfo.ConstValue.OriginalCardNumMax)
			{
				p2 = 13827;
				return false;
			}
		}
		return true;
	}

	protected void _0024AJc(List<int> p1, out int p2)
	{
		p2 = 0;
		foreach (int item in p1)
		{
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(item);
			if (configDataSouShenCardInfo == null || configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character)
			{
				continue;
			}
			int num = _0024GPb._0024jjE(item, configDataSouShenCardInfo.CardType) - ConfigDataSouShenConstInfo.ConstValue.OriginalCardNumMax;
			if (num > 0)
			{
				_0024GPb._0024kjE(item, configDataSouShenCardInfo.CardType, num);
				m_operateLog.OutputSouShenHunFu(2, 2, 2, item, num);
				if (configDataSouShenCardInfo.Rarity == Rarity.Rarity_SSR)
				{
					p2 += num * ConfigDataSouShenConstInfo.ConstValue.CardDecomposeSSR;
				}
				else if (configDataSouShenCardInfo.Rarity == Rarity.Rarity_SR)
				{
					p2 += num * ConfigDataSouShenConstInfo.ConstValue.CardDecomposeSR;
				}
				else if (configDataSouShenCardInfo.Rarity == Rarity.Rarity_R)
				{
					p2 += num * ConfigDataSouShenConstInfo.ConstValue.CardDecomposeR;
				}
				_0024OrB("[SouShen] CardDeCompose id:{0} cardType:{1} num:{2}", item, configDataSouShenCardInfo.CardType, num);
			}
		}
	}

	public bool _0024mFe(int p1, out int p2)
	{
		p2 = 0;
		if (!_0024CFe(out p2))
		{
			return false;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = _0024GPb._0024DjE(p1);
		if (souShenCardGroupInfo == null)
		{
			p2 = 13810;
			return false;
		}
		if (!souShenCardGroupInfo._0024omb())
		{
			p2 = 13830;
			return false;
		}
		return true;
	}

	public bool _0024MFe(SouShenCardGroupExportInfo p1, out SouShenCardGroupExportInfo p2, out bool p3)
	{
		p2 = null;
		p3 = false;
		SouShenCardGroupInfo souShenCardGroupInfo = new SouShenCardGroupInfo
		{
			GroupId = -1
		};
		if (p1.MonsterRefinerId > 0 && _0024Vjc(souShenCardGroupInfo, p1.MonsterRefinerId, out var p4))
		{
			souShenCardGroupInfo.MonsterRefinerId = p1.MonsterRefinerId;
		}
		foreach (SouShenCardGroupCharacterInfo value3 in p1.CharacterCards.Values)
		{
			ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(value3.Id);
			if (configDataSouShenCharacterCardInfo == null || m_compCharacterBase._0024snD(configDataSouShenCharacterCardInfo.CharacterId) == null || !_0024wjc(souShenCardGroupInfo, value3.Id, out p4))
			{
				continue;
			}
			SouShenCardGroupCharacterInfo p5 = souShenCardGroupInfo._0024Qmb(value3.Id);
			foreach (int activeSkillId in value3.ActiveSkillIds)
			{
				if (_0024yjc(p5, activeSkillId, p3: true, p4: true, out p4))
				{
					souShenCardGroupInfo._0024Tmb(value3.Id, activeSkillId, p3: true, p4: true);
				}
			}
			foreach (int passiveSkillId in value3.PassiveSkillIds)
			{
				if (_0024yjc(p5, passiveSkillId, p3: false, p4: true, out p4))
				{
					souShenCardGroupInfo._0024Tmb(value3.Id, passiveSkillId, p3: false, p4: true);
				}
			}
		}
		foreach (KeyValuePair<int, int> monsterCardId in p1.MonsterCardIds)
		{
			int key = monsterCardId.Key;
			int value = monsterCardId.Value;
			for (int i = 1; i <= value; i++)
			{
				if (_0024Wjc(souShenCardGroupInfo, key, SouShenCardType.SouShenCardType_Monster, out p4))
				{
					souShenCardGroupInfo._0024Rmb(key);
				}
			}
		}
		foreach (KeyValuePair<int, int> spellCardId in p1.SpellCardIds)
		{
			int key2 = spellCardId.Key;
			int value2 = spellCardId.Value;
			for (int j = 1; j <= value2; j++)
			{
				if (_0024Wjc(souShenCardGroupInfo, key2, SouShenCardType.SouShenCardType_Spell, out p4))
				{
					souShenCardGroupInfo._0024Smb(key2);
				}
			}
		}
		p2 = souShenCardGroupInfo._0024Mmb();
		p3 = !p2._0024eMb(p1);
		return true;
	}

	public bool _0024nFe(int p1, SouShenCardGroupExportInfo p2, out int p3)
	{
		p3 = 0;
		if (!_0024CFe(out p3))
		{
			return false;
		}
		if (_0024GPb._0024DjE(p1) == null)
		{
			p3 = 13810;
			return false;
		}
		if (p2 == null || !p2._0024DMb())
		{
			p3 = 13833;
			return false;
		}
		bool p4 = false;
		_0024MFe(p2, out var _, out p4);
		if (p4)
		{
			p3 = -33;
			return false;
		}
		return true;
	}

	protected void _0024bJc(int p1, SouShenCardGroupExportInfo p2)
	{
		_0024GPb._0024IjE(p1, p2);
		_0024Qjc(p1);
	}

	public bool _0024NFe(int p1, out int p2)
	{
		p2 = 0;
		if (!_0024bFe(out p2))
		{
			return false;
		}
		SouShenGuildHallInfo souShenGuildHallInfo = _0024GPb._0024BjE();
		if (souShenGuildHallInfo == null)
		{
			p2 = 13802;
			return false;
		}
		SouShenMissionNPCInfo souShenMissionNPCInfo = souShenGuildHallInfo._0024BMb(p1);
		if (souShenMissionNPCInfo == null || !souShenMissionNPCInfo.UnLocked)
		{
			p2 = 13836;
			return false;
		}
		if (souShenMissionNPCInfo.Completed)
		{
			p2 = 13837;
			return false;
		}
		return true;
	}

	protected void _0024BJc(int p1)
	{
		_0024OrB("[SouShen] MissionNPCCompletedBase missionNPC:{0}", p1);
		_0024GPb._0024NjE(p1);
	}

	public SouShenFengYaoLuInfo _0024oFe(int p1)
	{
		ConfigDataSouShenFengYaoLuInfo configDataSouShenFengYaoLuInfo = ConfigDataLoader.Instance.GetConfigDataSouShenFengYaoLuInfo(p1);
		if (configDataSouShenFengYaoLuInfo == null)
		{
			return null;
		}
		SouShenFengYaoLuInfo souShenFengYaoLuInfo = new SouShenFengYaoLuInfo(configDataSouShenFengYaoLuInfo);
		souShenFengYaoLuInfo.UnlockInGallery = _0024cJc(souShenFengYaoLuInfo.FengYaoLuConf.UnlockInGallery);
		souShenFengYaoLuInfo.UnlockHeadImg = _0024cJc(souShenFengYaoLuInfo.FengYaoLuConf.UnlockHeadImg);
		souShenFengYaoLuInfo.UnlockName = _0024cJc(souShenFengYaoLuInfo.FengYaoLuConf.UnlockName);
		souShenFengYaoLuInfo.UnlockAppearPlace = _0024cJc(souShenFengYaoLuInfo.FengYaoLuConf.UnlockAppearPlace);
		souShenFengYaoLuInfo.UnlockAppearTime = _0024cJc(souShenFengYaoLuInfo.FengYaoLuConf.UnlockAppearTime);
		return souShenFengYaoLuInfo;
	}

	private bool _0024cJc(List<int> p1)
	{
		if (p1 == null || p1.Count == 0)
		{
			return true;
		}
		foreach (int item in p1)
		{
			if (!_0024vFe(item))
			{
				return false;
			}
		}
		return true;
	}

	public IEnumerable<SouShenFengYaoLuInfo> _0024OFe()
	{
		foreach (KeyValuePair<int, ConfigDataSouShenFengYaoLuInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenFengYaoLuInfo())
		{
			SouShenFengYaoLuInfo souShenFengYaoLuInfo = _0024oFe(item.Key);
			if (souShenFengYaoLuInfo != null)
			{
				yield return souShenFengYaoLuInfo;
			}
		}
	}

	public bool _0024SFe(out int p1)
	{
		p1 = 0;
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_SouShenPVPFast, out p1))
		{
			return false;
		}
		return true;
	}

	public bool _0024tFe(out int p1)
	{
		p1 = 0;
		if (!_0024SFe(out p1))
		{
			return false;
		}
		SouShenGuildHallInfo souShenGuildHallInfo = _0024GPb._0024BjE();
		if (souShenGuildHallInfo == null || souShenGuildHallInfo.PVPInfo == null)
		{
			p1 = 13904;
			return false;
		}
		if (souShenGuildHallInfo.PVPInfo.WeekFirstWinState != 1)
		{
			p1 = 13904;
			return false;
		}
		DateTime p2 = m_compBasicCtxBase._0024PUd();
		if (_0024EJc(souShenGuildHallInfo.PVPInfo.WeekFirstWinDate, p2))
		{
			p1 = 13904;
			return false;
		}
		return true;
	}

	protected void _0024CJc()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024GPb._0024BjE();
		if (souShenGuildHallInfo != null && souShenGuildHallInfo.PVPInfo != null)
		{
			_0024OrB("[SouShen] PVPWeekFirstWinReward status:{0} winDate:{1}", souShenGuildHallInfo.PVPInfo.WeekFirstWinState, souShenGuildHallInfo.PVPInfo.WeekFirstWinDate);
			_0024GPb._0024UjE(0, null);
		}
	}

	protected void _0024dJc()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024GPb._0024BjE();
		if (souShenGuildHallInfo != null && souShenGuildHallInfo.PVPInfo != null)
		{
			DateTime dateTime = m_compBasicCtxBase._0024PUd();
			if (_0024EJc(souShenGuildHallInfo.PVPInfo.WeekFirstWinDate, dateTime))
			{
				_0024GPb._0024UjE(1, dateTime);
			}
			_0024OrB("[SouShen] PVPWeekRewardSetBase status:{0} winDate:{1}", souShenGuildHallInfo.PVPInfo.WeekFirstWinState, souShenGuildHallInfo.PVPInfo.WeekFirstWinDate);
		}
	}

	protected bool _0024DJc()
	{
		SouShenGuildHallInfo souShenGuildHallInfo = _0024GPb._0024BjE();
		if (souShenGuildHallInfo == null || souShenGuildHallInfo.PVPInfo == null)
		{
			return false;
		}
		bool result = false;
		DateTime p = m_compBasicCtxBase._0024PUd();
		if (_0024EJc(souShenGuildHallInfo.PVPInfo.WeekFirstWinDate, p) && souShenGuildHallInfo.PVPInfo.WeekFirstWinState == 1)
		{
			result = true;
			_0024GPb._0024UjE(-1, null);
		}
		return result;
	}

	protected void _0024eJc(SouShenPVPBattleReportInfo p1)
	{
		_0024GPb._0024vjE(p1, ConfigDataSouShenPVPConstInfo.ConstValue.reportSaveMax);
	}

	protected bool _0024EJc(DateTime p1, DateTime p2)
	{
		return UnnaturalTimeCalculator._0024CNb(p1, ConfigDataSouShenPVPConstInfo.ConstValue.WeekRewardDay, ConfigDataSouShenPVPConstInfo.ConstValue.WeekRewardHour) != UnnaturalTimeCalculator._0024CNb(p2, ConfigDataSouShenPVPConstInfo.ConstValue.WeekRewardDay, ConfigDataSouShenPVPConstInfo.ConstValue.WeekRewardHour);
	}

	public bool _0024TFe(ulong p1, out int p2)
	{
		p2 = 0;
		if (!_0024SFe(out p2))
		{
			return false;
		}
		if (_0024GPb._0024VjE(p1) == null)
		{
			p2 = 13908;
			return false;
		}
		return true;
	}

	private void _0024fJc()
	{
		_0024HPb.Clear();
		SouShenGuildHallInfo souShenGuildHallInfo = _0024GPb._0024BjE();
		foreach (KeyValuePair<int, ConfigDataSouShenGuildHallMonsterRefinerInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenGuildHallMonsterRefinerInfo())
		{
			ConfigDataSouShenGuildHallMonsterRefinerInfo value = item.Value;
			if (souShenGuildHallInfo != null && souShenGuildHallInfo._0024AMb(value.ID) == null)
			{
				SouShenGuildHallMonsterRefinerInfo souShenGuildHallMonsterRefinerInfo = new SouShenGuildHallMonsterRefinerInfo(value.ID);
				_0024HPb.set_Item(souShenGuildHallMonsterRefinerInfo.ID, souShenGuildHallMonsterRefinerInfo);
			}
		}
	}

	private void _0024FJc(int p1)
	{
		List<SouShenGuildHallMonsterRefinerInfo> list = new List<SouShenGuildHallMonsterRefinerInfo>();
		foreach (SouShenGuildHallMonsterRefinerInfo value in _0024HPb.Values)
		{
			if (value._0024Xmb(p1) && _0024iJc(value.UnlockConditions))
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
			_0024HPb.Remove(item.ID);
			_0024GPb._0024ljE(item);
			GameEventDefault p2 = new GameEventDefault(GameEventIdDefine.SouShenGuildHallMonsterRefinerUnlock, item.ID);
			m_compPipeBase._0024StD(p2);
			_0024OrB("[SouShen] GuildHallMonsterRefinerUnlockCheck monsterRefiner:{0} unlocked", item.ID);
		}
	}

	private void _0024gJc()
	{
		m_unlockGuildHallMissionNPCs.Clear();
		SouShenGuildHallInfo souShenGuildHallInfo = _0024GPb._0024BjE();
		foreach (KeyValuePair<int, ConfigDataSouShenMissionRefinerInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenMissionRefinerInfo())
		{
			ConfigDataSouShenMissionRefinerInfo value = item.Value;
			if (souShenGuildHallInfo != null && souShenGuildHallInfo._0024BMb(value.ID) == null)
			{
				SouShenMissionNPCInfo souShenMissionNPCInfo = new SouShenMissionNPCInfo(value.ID);
				m_unlockGuildHallMissionNPCs.set_Item(souShenMissionNPCInfo.ID, souShenMissionNPCInfo);
			}
		}
	}

	private void _0024GJc(int p1)
	{
		List<SouShenMissionNPCInfo> list = new List<SouShenMissionNPCInfo>();
		foreach (SouShenMissionNPCInfo value in m_unlockGuildHallMissionNPCs.Values)
		{
			if (value._0024aMb(p1) && _0024iJc(value.UnlockConditions))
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
			_0024GPb._0024njE(item);
			_0024OrB("[SouShen] GuildHallMissionNPCUnlockCheck MissionNPC:{0} unlocked", item.ID);
		}
	}

	private void _0024hJc()
	{
		m_unlockBossChanges.Clear();
		SouShenGuildHallInfo souShenGuildHallInfo = _0024GPb._0024BjE();
		foreach (KeyValuePair<int, ConfigDataSouShenBossChallengeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenBossChallengeInfo())
		{
			ConfigDataSouShenBossChallengeInfo value = item.Value;
			if (souShenGuildHallInfo != null && souShenGuildHallInfo._0024cMb(value.ID) == null)
			{
				SouShenBossChallengeInfo souShenBossChallengeInfo = new SouShenBossChallengeInfo(value.ID);
				m_unlockBossChanges.set_Item(souShenBossChallengeInfo.Id, souShenBossChallengeInfo);
			}
		}
	}

	private void _0024HJc(int p1)
	{
		List<SouShenBossChallengeInfo> list = new List<SouShenBossChallengeInfo>();
		foreach (SouShenBossChallengeInfo value in m_unlockBossChanges.Values)
		{
			if (value._0024Zmb(p1) && _0024iJc(value.UnlockConds))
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
			_0024GPb._0024ojE(item);
			_0024OrB("[SouShen] GuildHallBossChallengeUnlockCheck BossChallenge:{0} unlocked", item.Id);
		}
	}

	protected bool _0024iJc(List<int> p1)
	{
		if (p1 == null || p1.Count == 0)
		{
			return true;
		}
		foreach (int item in p1)
		{
			if (!_0024vFe(item))
			{
				return false;
			}
		}
		return true;
	}

	protected virtual void _0024nOe()
	{
	}

	protected bool _0024IJc(int p1)
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1);
		if (configDataSouShenCardInfo == null || !configDataSouShenCardInfo.IsSupportSouShen || configDataSouShenCardInfo.IsDisabled || configDataSouShenCardInfo.IsNPCOnly)
		{
			return true;
		}
		return false;
	}

	protected bool _0024jJc(int p1)
	{
		if (_0024IJc(p1))
		{
			return false;
		}
		switch (ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1).CardType)
		{
		case SouShenCardType.SouShenCardType_Character:
		{
			ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(p1);
			if (configDataSouShenCharacterCardInfo == null)
			{
				return false;
			}
			return m_compCharacterBase._0024snD(configDataSouShenCharacterCardInfo.CharacterId) != null;
		}
		case SouShenCardType.SouShenCardType_Monster:
			return _0024GPb._0024jjE(p1, SouShenCardType.SouShenCardType_Monster) > 0;
		case SouShenCardType.SouShenCardType_Spell:
			return _0024GPb._0024jjE(p1, SouShenCardType.SouShenCardType_Spell) > 0;
		default:
			return false;
		}
	}

	public bool _0024WFe(int p1, int p2, out int p3)
	{
		p3 = 0;
		ConfigDataSouShenSelectCardPoolInfo configDataSouShenSelectCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSelectCardPoolInfo(p1);
		if (configDataSouShenSelectCardPoolInfo == null)
		{
			p3 = 13878;
			return false;
		}
		if (configDataSouShenSelectCardPoolInfo.PoolType == SouShenSelectCardPoolType.SouShenSelectCardPoolType_Activity && !_0024NJc(p1))
		{
			p3 = 13878;
			return false;
		}
		if (!ConfigDataSouShenConstInfo.ConstValue.CardSelectTimesLimit.Contains(p2))
		{
			p3 = 13879;
			return false;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataSouShenSelectCardPoolInfo.Ticket);
		if (configDataItemInfo == null)
		{
			p3 = 13880;
			return false;
		}
		BagItem bagItem = m_compBagBase._0024liD<BagItem>(configDataItemInfo.ItemType, configDataItemInfo.ID);
		if (bagItem == null)
		{
			p3 = 13880;
			return false;
		}
		if (configDataSouShenSelectCardPoolInfo.TicketNum * p2 > bagItem.m_count)
		{
			p3 = 13880;
			return false;
		}
		return true;
	}

	public bool _0024xFe(int p1, out int p2)
	{
		p2 = 0;
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1);
		if (configDataSouShenCardInfo == null || configDataSouShenCardInfo.IsDisabled)
		{
			p2 = 13811;
			return false;
		}
		if (!configDataSouShenCardInfo.CanComposed)
		{
			p2 = 13881;
			return false;
		}
		if (_0024GPb._0024jjE(p1, configDataSouShenCardInfo.CardType) >= ConfigDataSouShenConstInfo.ConstValue.OriginalCardNumMax)
		{
			p2 = 13813;
			return false;
		}
		return true;
	}

	public bool _0024XFe(int p1, out int p2)
	{
		if (!_0024xFe(p1, out p2))
		{
			return false;
		}
		foreach (ComposeItemInfo item in ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1).ComposeNeedItemNum)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.ItemId);
			if (configDataItemInfo == null)
			{
				p2 = 13882;
				return false;
			}
			BagItem bagItem = m_compBagBase._0024liD<BagItem>(configDataItemInfo.ItemType, configDataItemInfo.ID);
			if (bagItem == null || bagItem.m_count < item.Num)
			{
				p2 = 13882;
				return false;
			}
		}
		return true;
	}

	protected void _0024JJc(int p1)
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1);
		if (configDataSouShenCardInfo == null)
		{
			return;
		}
		foreach (ComposeItemInfo item in configDataSouShenCardInfo.ComposeNeedItemNum)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.ItemId);
			if (configDataItemInfo != null && item.Num > 0)
			{
				string p2 = $"soushen composecardnew:{item.Num}";
				m_compBagBase._0024OiD(configDataItemInfo.ItemType, configDataItemInfo.ID, item.Num, GameFunctionType.GameFunctionType_SouShenComposeCard, p2);
			}
		}
		_0024GPb._0024JjE(p1, configDataSouShenCardInfo.CardType, 1);
		_0024qjc(p1, 1, 5);
	}

	public bool _0024yFe(out int p1)
	{
		p1 = 0;
		SouShenActiveTaskInfo souShenActiveTaskInfo = _0024GPb._0024yjE();
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024zZD(OperationalActivityType.OperationalActivityType_SouShenActiveTask);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024ike(m_compBasicCtxBase._0024PUd()))
		{
			p1 = 13883;
			return false;
		}
		int p2 = _0024kJc();
		if (_0024KJc(p2, souShenActiveTaskInfo.ActiveNumWhenGetReward).Count == 0)
		{
			p1 = 13883;
			return false;
		}
		return true;
	}

	protected int _0024kJc()
	{
		int result = 0;
		ConfigDataItemInfo activeTaskItemConf = ConfigDataSouShenConstInfo.ConstValue.ActiveTaskItemConf;
		BagItem bagItem = m_compBagBase._0024liD<BagItem>(activeTaskItemConf.ItemType, activeTaskItemConf.ID);
		if (bagItem != null)
		{
			result = bagItem.m_count;
		}
		return result;
	}

	protected List<ConfigDataSouShenActiveTaskRewardInfo> _0024KJc(int p1, int p2)
	{
		p1 = Math.Min(p1, ConfigDataSouShenConstInfo.ConstValue.ActiveTaskMax);
		p2 = Math.Min(p2, ConfigDataSouShenConstInfo.ConstValue.ActiveTaskMax);
		List<ConfigDataSouShenActiveTaskRewardInfo> list = new List<ConfigDataSouShenActiveTaskRewardInfo>();
		foreach (KeyValuePair<int, ConfigDataSouShenActiveTaskRewardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSouShenActiveTaskRewardInfo())
		{
			ConfigDataSouShenActiveTaskRewardInfo value = item.Value;
			if (p2 < value.ActiveNum && p1 >= value.ActiveNum)
			{
				list.Add(value);
			}
		}
		return list;
	}

	protected List<ItemInfo> _0024lJc(List<ConfigDataSouShenActiveTaskRewardInfo> p1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		foreach (ConfigDataSouShenActiveTaskRewardInfo item2 in p1)
		{
			foreach (ActiveRewardInfo reward in item2.Rewards)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(reward.ItemId);
				if (configDataItemInfo == null || reward.Num == 0)
				{
					_0024qrB("[SouShen] SouShenActiveTaskRewardGet ID:{0} itemId:{1} config error", item2.ID, reward.ItemId);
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

	protected void _0024LJc(ILBOperationalActivityBase p1)
	{
		if (p1._0024Fke().ActivityType == OperationalActivityType.OperationalActivityType_SouShenActiveTask)
		{
			_0024NOe();
		}
	}

	protected void _0024mJc(ILBOperationalActivityBase p1)
	{
		if (p1._0024Fke().ActivityType == OperationalActivityType.OperationalActivityType_SouShenActiveTask)
		{
			_0024MJc(m_compBasicCtxBase._0024PUd());
		}
	}

	protected void _0024MJc(DateTime p1)
	{
		if (_0024GPb._0024yjE()._0024LMb())
		{
			_0024NOe();
		}
		foreach (int activeTask in ConfigDataSouShenConstInfo.ConstValue.ActiveTaskList)
		{
			if (!m_compMissionBase._0024VYD(activeTask, out var _, out var p3, p4: false) && p3 != 4601)
			{
				_0024qrB("[SouShen][ActiveTask] - ActiveTaskStart mission:{0} Accept failed, err:{1}", activeTask, p3);
			}
		}
		_0024GPb._0024zjE(p1);
		_0024OrB("[SouShen][ActiveTask] ActiveTaskStart:{0}", p1);
	}

	protected virtual void _0024NOe()
	{
		_0024nJc();
	}

	protected void _0024nJc()
	{
		SouShenActiveTaskInfo souShenActiveTaskInfo = _0024GPb._0024yjE();
		_0024OrB("[SouShen][ActiveTask] ResetActiveTask:{0}", souShenActiveTaskInfo.GetActiveTaskTime);
		m_compMissionBase._0024LIe(MissionType.MissionType_SouShenActiveTask);
		int num = _0024kJc();
		if (num > 0)
		{
			ConfigDataItemInfo activeTaskItemConf = ConfigDataSouShenConstInfo.ConstValue.ActiveTaskItemConf;
			m_compBagBase._0024OiD(activeTaskItemConf.ItemType, activeTaskItemConf.ID, num, GameFunctionType.GameFunctionType_SouShenActiveTask);
		}
		_0024GPb._0024YjE();
	}

	protected bool _0024NJc(int p1)
	{
		bool result = false;
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		foreach (ILBOperationalActivityBase item in m_compOperationalActivityBase._0024VZD(OperationalActivityType.OperationalActivityType_SouShenSelectCard))
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = item._0024Fke();
			if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.OperationalActivityParms.Count != 0 && dateTime >= item._0024Gke() && dateTime <= item._0024hke() && configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1 == p1)
			{
				result = true;
				break;
			}
		}
		return result;
	}
}
