using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base.PeakArena;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompPeakArenaBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompPeakArenaBase, IGamePlayerComp, IGamePlayerPeakArenaBase, ICustomizedProviderForBattle
{
	protected IPeakArenaDataContainerBase m_dcBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	protected IGamePlayerCompGuildBase m_compGuildBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompEquipSeparatorBase m_compEquipSeparatorBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected int m_seasonId;

	protected DateTime m_lastExpressionTime = DateTime.MinValue;

	protected Dictionary<int, IStaticActor> m_charId2Actors = new Dictionary<int, IStaticActor>();

	public ulong m_liveRoomId;

	protected bool m_isFuncOpen;

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024kPB()._0024Yld();
		m_compBasicBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compGuildBase = _0024kPB()._0024ikD<IGamePlayerCompGuildBase>("Guild");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compMissionBase = _0024kPB()._0024ikD<IGamePlayerCompMissionBase>("Mission");
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compEquipSeparatorBase = _0024kPB()._0024ikD<IGamePlayerCompEquipSeparatorBase>("EquipSeparator");
		m_compBattleBase = _0024kPB()._0024ikD<GamePlayerCompBattleBase>("Battle");
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_compBasicBase.EventOnWeekRefresh += () =>
		{
			_0024iUD();
		};
		m_compBasicBase.EventOnDailyRefresh += () =>
		{
			m_dcBase._0024vxe(0);
			m_dcBase._0024lxe()?.BetInfo?._0024qJb();
			_0024kBc();
		};
		m_compBasicBase.EventOnPlayerLevelUp += delegate
		{
			if (!m_isFuncOpen)
			{
				m_isFuncOpen = m_compBasicBase._0024tDD(GameFunctionType.GameFunctionType_PeakArena);
				if (m_isFuncOpen)
				{
					_0024kBc();
				}
			}
		};
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_PeakArenaProtectStar)
			{
				_0024kBc();
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_PeakArenaProtectStar)
			{
				_0024kBc();
			}
		};
		m_compMissionBase.EventOnMissionCompleted += (ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase, List<BagItem> list) =>
		{
			if (iLBGamePlayerProcessingMissionBase != null)
			{
				ConfigDataMissionInfo configDataMissionInfo = iLBGamePlayerProcessingMissionBase._0024FBe();
				if (configDataMissionInfo != null && configDataMissionInfo.MissionType == MissionType.MissionType_PeakArenaAchieveTask)
				{
					foreach (KeyValuePair<int, ConfigDataPeakArenaAchieveInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaAchieveInfo())
					{
						ConfigDataPeakArenaAchieveInfo value = item.Value;
						if (value.RelatedMissionId == iLBGamePlayerProcessingMissionBase._0024GBe())
						{
							if (value.StartTimeDT != DateTime.MinValue)
							{
								DateTime dateTime = m_compBasicBase._0024Jpd();
								if (dateTime < value.StartTimeDT || dateTime > value.EndTimeDT)
								{
									break;
								}
							}
							m_dcBase._0024pXe(value.TagId);
							break;
						}
					}
				}
			}
		};
		m_isFuncOpen = m_compBasicBase._0024tDD(GameFunctionType.GameFunctionType_PeakArena);
		m_compBattleBase._0024gFd(this);
		return true;
	}

	public override void _0024Vrd()
	{
		base._0024Vrd();
		if (m_compOperationalActivityBase != null)
		{
			m_compOperationalActivityBase.EventOnAddNewOperationActivity -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
			{
				if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_PeakArenaProtectStar)
				{
					_0024kBc();
				}
			};
			m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
			{
				if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_PeakArenaProtectStar)
				{
					_0024kBc();
				}
			};
		}
		if (m_compMissionBase != null)
		{
			m_compMissionBase.EventOnMissionCompleted -= (ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase, List<BagItem> list) =>
			{
				if (iLBGamePlayerProcessingMissionBase != null)
				{
					ConfigDataMissionInfo configDataMissionInfo = iLBGamePlayerProcessingMissionBase._0024FBe();
					if (configDataMissionInfo != null && configDataMissionInfo.MissionType == MissionType.MissionType_PeakArenaAchieveTask)
					{
						foreach (KeyValuePair<int, ConfigDataPeakArenaAchieveInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaAchieveInfo())
						{
							ConfigDataPeakArenaAchieveInfo value = item.Value;
							if (value.RelatedMissionId == iLBGamePlayerProcessingMissionBase._0024GBe())
							{
								if (value.StartTimeDT != DateTime.MinValue)
								{
									DateTime dateTime = m_compBasicBase._0024Jpd();
									if (dateTime < value.StartTimeDT || dateTime > value.EndTimeDT)
									{
										break;
									}
								}
								m_dcBase._0024pXe(value.TagId);
								break;
							}
						}
					}
				}
			};
		}
		m_charId2Actors.Clear();
	}

	public override string GetName()
	{
		return "PeakArena";
	}

	public int _0024xuD()
	{
		return m_seasonId;
	}

	public PeakArenaPlayerInfo _0024cAD()
	{
		return m_dcBase._0024kxe();
	}

	public PeakArenaSeasonInfo _0024CAD()
	{
		return m_dcBase._0024lxe();
	}

	public override void _0024ZPd(uint _1)
	{
		base._0024ZPd(_1);
		if (m_seasonId <= 0)
		{
			return;
		}
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dcBase._0024kxe();
		if (peakArenaPlayerInfo != null)
		{
			DateTime dateTime = m_compBasicBase._0024Jpd();
			if (peakArenaPlayerInfo.MatchmakingBannedTime != DateTime.MinValue && dateTime >= peakArenaPlayerInfo.MatchmakingBannedTime)
			{
				_0024GBc();
			}
			if (peakArenaPlayerInfo.GMTMatchmakingBannedTime != DateTime.MinValue && dateTime >= peakArenaPlayerInfo.GMTMatchmakingBannedTime)
			{
				_0024yuD(DateTime.MinValue);
			}
			if (peakArenaPlayerInfo.MatchmakingPunishCountTime != DateTime.MinValue && dateTime >= peakArenaPlayerInfo.MatchmakingPunishCountTime)
			{
				_0024hBc();
			}
			if (peakArenaPlayerInfo.MatchmakingPunishWatchTime != DateTime.MinValue && dateTime >= peakArenaPlayerInfo.MatchmakingPunishWatchTime)
			{
				_0024HBc();
			}
		}
	}

	private void _0024GBc()
	{
		DateTime dateTime = m_compBasicBase._0024Jpd();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaPunishAggregateTimer);
		DateTime dateTime2 = dateTime.AddMinutes(configDataConfigableConstInt);
		m_dcBase._0024Pxe(dateTime2);
		_0024lPB("SetMatchingUnBanned, watchTime:{0}", dateTime2);
	}

	private void _0024hBc()
	{
		m_dcBase._0024qxe();
		_0024KPB("ClearMatchingPunishCount");
	}

	private void _0024HBc()
	{
		m_dcBase._0024Qxe();
		_0024KPB("ClearMatchingPunishWatch");
	}

	public void _0024dAD(PeakArenaBattleReportInfo _1)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaBattleReportMaxNums);
		byte nextBattleReportIndex = GamePlayerCompArenaBase._0024skB(m_dcBase.NextBattleReportIndex, configDataConfigableConstInt);
		_1.HandledResult = true;
		if (m_dcBase._0024sxe() == configDataConfigableConstInt)
		{
			m_dcBase._0024txe(m_dcBase.NextBattleReportIndex, _1);
		}
		else
		{
			m_dcBase._0024Txe(_1);
		}
		m_dcBase.NextBattleReportIndex = nextBattleReportIndex;
	}

	public List<PeakArenaBattleReportInfo> _0024zuD()
	{
		return m_dcBase._0024Vxe();
	}

	public int _0024YuD()
	{
		return m_dcBase.NextBattleReportIndex;
	}

	public bool _0024ZuD(ulong _1, int _1, out int _1)
	{
		if (m_dcBase._0024Rxe(_1) == null)
		{
			_1 = 4511;
			return false;
		}
		if (_1 == 0 && !m_compGuildBase._0024YSD())
		{
			_1 = 6105;
			return false;
		}
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_ArenaShareBattleRecordTimesDaily;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		int num = m_dcBase._0024Uxe();
		if (configDataConfigableConstInt <= num)
		{
			_1 = 4534;
			return false;
		}
		_1 = 0;
		return true;
	}

	public PeakArenaBattleReportInfo _0024aUD(ulong _1)
	{
		return m_dcBase._0024Rxe(_1);
	}

	public void _0024AUD(ulong _1)
	{
		int num = m_dcBase._0024Uxe();
		m_dcBase._0024vxe(++num);
	}

	public bool _0024bUD(out int _1)
	{
		DateTime dateTime = m_compBasicBase._0024Jpd();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaExpressionIntervalTime);
		if (m_lastExpressionTime.AddMilliseconds(configDataConfigableConstInt) >= dateTime)
		{
			_1 = 3901;
			return false;
		}
		_1 = 0;
		m_lastExpressionTime = dateTime;
		return true;
	}

	public bool _0024DAD()
	{
		DateTime dateTime = m_compBasicBase._0024Jpd();
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dcBase._0024kxe();
		if (peakArenaPlayerInfo != null)
		{
			if (!(dateTime < peakArenaPlayerInfo.MatchmakingBannedTime))
			{
				return dateTime < peakArenaPlayerInfo.GMTMatchmakingBannedTime;
			}
			return true;
		}
		return false;
	}

	public TimeSpan _0024XuD()
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dcBase._0024kxe();
		if (peakArenaPlayerInfo != null)
		{
			DateTime dateTime = ((peakArenaPlayerInfo.MatchmakingBannedTime >= peakArenaPlayerInfo.GMTMatchmakingBannedTime) ? peakArenaPlayerInfo.MatchmakingBannedTime : peakArenaPlayerInfo.GMTMatchmakingBannedTime);
			if (dateTime != DateTime.MinValue)
			{
				DateTime value = m_compBasicBase._0024Jpd();
				return dateTime.Subtract(value);
			}
		}
		return TimeSpan.Zero;
	}

	public void _0024yuD(DateTime _1)
	{
		m_dcBase._0024rxe(_1);
		_0024lPB("SetGMTMatchingBannedTime, banTime:{0}", _1);
	}

	public virtual bool _0024BUD(int _1, int _1)
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dcBase._0024kxe();
		PeakArenaSeasonInfo peakArenaSeasonInfo = m_dcBase._0024lxe();
		if (peakArenaPlayerInfo == null || peakArenaSeasonInfo == null || _1 < 1 || _1 < 0)
		{
			return false;
		}
		peakArenaPlayerInfo.Grade = _1;
		peakArenaPlayerInfo.Score = _1;
		peakArenaPlayerInfo.Star = 0;
		peakArenaSeasonInfo.ReachGradeRewardAcquired.Clear();
		for (int i = 1; i <= _1; i++)
		{
			peakArenaSeasonInfo.ReachGradeRewardAcquired.Add(i);
		}
		m_dcBase._0024Kxe(peakArenaSeasonInfo);
		m_dcBase._0024Jxe(peakArenaPlayerInfo);
		PeakArenaInfo peakArenaInfo = _0024nUD(peakArenaSeasonInfo.SeasonId);
		PeakArenaInfo peakArenaInfo2 = new PeakArenaInfo
		{
			SeasonId = peakArenaSeasonInfo.SeasonId,
			Grade = peakArenaPlayerInfo.Grade,
			Score = peakArenaPlayerInfo.Score,
			Wins = (peakArenaInfo?.Wins ?? 0),
			PlayOffRank = (peakArenaInfo?.PlayOffRank ?? 0)
		};
		m_dcBase._0024nxe(peakArenaInfo2);
		return true;
	}

	public void _0024cUD(BattleType _1, List<int> _1, List<int> _1, List<int> _1, List<int> _1)
	{
		if (_1 == null)
		{
			_1 = EnumerableEmptyRefs.EmptyListInts;
		}
		switch (_1)
		{
		case BattleType.BattleType_PeakArenaPlus:
			m_dcBase._0024xxe(_1, _1);
			break;
		case BattleType.BattleType_PeakArenaOldWorld:
			m_dcBase._0024Xxe(_1);
			break;
		case BattleType.BattleType_PeakArena:
			m_dcBase._0024Wxe(_1, _1, _1, _1);
			break;
		}
	}

	protected CharInstanceInfo _0024iBc(CharInstanceInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		CharInstanceInfo charInstanceInfo = _1._0024LFb();
		PeakArenaPublicBoxCharacterCustomInfo peakArenaPublicBoxCharacterCustomInfo = m_dcBase._0024cXe(_1.m_charId);
		if (peakArenaPublicBoxCharacterCustomInfo != null)
		{
			charInstanceInfo.m_selectedSkillIds.Clear();
			charInstanceInfo.m_selectedSkillIds.AddRange(peakArenaPublicBoxCharacterCustomInfo.SelectedActiveSkillIds);
			charInstanceInfo.m_selectedPassiveSkillIds.Clear();
			charInstanceInfo.m_selectedPassiveSkillIds.AddRange(peakArenaPublicBoxCharacterCustomInfo.SelectedPassiveSkillIds);
		}
		return charInstanceInfo;
	}

	public bool _0024CUD(int _1)
	{
		return m_dcBase._0024yxe(_1);
	}

	public bool _0024dUD(int _1)
	{
		return m_dcBase._0024Yxe(_1);
	}

	public bool _0024DUD(int _1)
	{
		return m_dcBase._0024zxe(_1);
	}

	public bool _0024eUD(int _1)
	{
		return m_dcBase._0024Zxe(_1);
	}

	public void _0024EUD(out List<int> _1, out List<int> _1, out List<int> _1, out List<int> _1)
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dcBase._0024kxe();
		_1 = new List<int>();
		_1.AddRange(peakArenaPlayerInfo.SelectedSelfBoxCharInfos);
		_1 = new List<int>();
		_1.AddRange(peakArenaPlayerInfo.SelectedPublicBoxCharInfos);
		_1 = new List<int>();
		_1.AddRange(peakArenaPlayerInfo.SelfPreparedCharInfos);
		_1 = new List<int>();
		_1.AddRange(peakArenaPlayerInfo.SelectedReInforceIds);
	}

	public void _0024fUD(out List<int> _1, out List<int> _1)
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dcBase._0024kxe();
		_1 = new List<int>();
		_1.AddRange(peakArenaPlayerInfo.SelectedSelfBoxCharInfosOfPlus);
		_1 = new List<int>();
		_1.AddRange(peakArenaPlayerInfo.SelectedReInforceIdsOfPlus);
	}

	public void _0024FUD(out List<int> _1)
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dcBase._0024kxe();
		_1 = new List<int>();
		_1.AddRange(peakArenaPlayerInfo.SelectedSelfBoxCharInfosOfOldWorld);
	}

	public bool _0024gUD(int _1, bool _1, int _1, out int _1)
	{
		IStaticActor staticActor = _0024hUD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024LHd(_1, _1, out _1))
		{
			return false;
		}
		return staticActor._0024MHd(_1, _1, out _1);
	}

	public bool _0024GUD(int _1, bool _1, int _1, out int _1)
	{
		IStaticActor staticActor = _0024hUD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024kHd(_1, _1, out _1))
		{
			return false;
		}
		return staticActor._0024lHd(_1, _1, out _1);
	}

	public IStaticActor _0024hUD(int _1)
	{
		if (m_charId2Actors.TryGetValue(_1, out var value))
		{
			return value;
		}
		CharInstanceInfo charInstanceInfo = _0024jBc(_1);
		if (charInstanceInfo == null)
		{
			return null;
		}
		value = StaticActor.Builder._0024UnB(charInstanceInfo, (CharacterInfo characterInfo) =>
		{
			if (characterInfo != null)
			{
				m_dcBase._0024bXe(characterInfo.CharId, characterInfo.SelectedActiveSkillIds, characterInfo.SelectedPassiveSkillIds);
				m_dcBase._0024BXe(characterInfo.CharId, characterInfo.SelectedActiveSkillIds, characterInfo.SelectedPassiveSkillIds);
			}
		}, StaticActorSourceFromType.PeakArenaPublicBox);
		if (value != null)
		{
			m_charId2Actors.Add(_1, value);
		}
		return value;
	}

	public bool _0024HUD(int _1, out int _1)
	{
		_1 = 0;
		if (_1 != 22 && _1 != 60 && _1 != 75)
		{
			return true;
		}
		PeakArenaPlayerInfo peakArenaPlayerInfo = _0024cAD();
		EquipSeparatorType equipSeparatorType = EquipSeparatorType.EquipSeparatorType_Unknow;
		if (_1 == 75)
		{
			ConfigDataEquipSeparatorTypeInfo pVPOldWorldConst = ConfigDataEquipSeparatorTypeInfo.PVPOldWorldConst;
			if (pVPOldWorldConst == null)
			{
				_0024MPB("CheckPeakArenaPlayerBox: PVPOldWorldConst is null");
				_1 = 3101;
				return false;
			}
			equipSeparatorType = pVPOldWorldConst.ESType;
			if (!m_compEquipSeparatorBase._0024sMD(equipSeparatorType))
			{
				_1 = 14621;
				return false;
			}
		}
		int num = m_seasonId;
		if (num < 0)
		{
			num = PeakArenaHelper._0024zjb(m_compBasicBase._0024Jpd());
		}
		if (_1 == 22 || _1 == 75)
		{
			ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(peakArenaPlayerInfo.Grade);
			if (configDataPeakArenaDanInfo == null)
			{
				_1 = 8902;
				return false;
			}
			if (!configDataPeakArenaDanInfo.IsTeamCheck)
			{
				if (_1 == 75)
				{
					ConfigDataPeakArenaOldWorldSeasonInfo configDataPeakArenaOldWorldSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaOldWorldSeasonInfo(num);
					if (configDataPeakArenaOldWorldSeasonInfo == null)
					{
						_1 = -111;
						return false;
					}
					int num2 = 0;
					foreach (int supportCharId in configDataPeakArenaOldWorldSeasonInfo.SupportCharIds)
					{
						if (m_compEquipSeparatorBase._0024QMD(equipSeparatorType, supportCharId) != null)
						{
							num2++;
						}
					}
					if (num2 < 5)
					{
						_1 = 8989;
						return false;
					}
				}
				return true;
			}
		}
		IEnumerable<int> enumerable = null;
		IEnumerable<int> enumerable2 = null;
		switch (_1)
		{
		case 22:
			enumerable = peakArenaPlayerInfo.SelectedSelfBoxCharInfos.Concat(peakArenaPlayerInfo.SelectedPublicBoxCharInfos).Concat(peakArenaPlayerInfo.SelfPreparedCharInfos);
			enumerable2 = peakArenaPlayerInfo.SelectedReInforceIds;
			break;
		case 60:
			enumerable = peakArenaPlayerInfo.SelectedSelfBoxCharInfosOfPlus;
			enumerable2 = peakArenaPlayerInfo.SelectedReInforceIdsOfPlus;
			break;
		case 75:
			enumerable = peakArenaPlayerInfo.SelectedSelfBoxCharInfosOfOldWorld;
			break;
		}
		if (!PeakArenaSetupHelper._0024YRc(enumerable, enumerable2, out _1))
		{
			return false;
		}
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(num);
		if (_1 == 22)
		{
			int num3 = configDataPeakArenaSeasonInfo?.MaxTeamMember ?? ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaMaxTeamMember);
			if (peakArenaPlayerInfo.SelectedSelfBoxCharInfos.Count + peakArenaPlayerInfo.SelectedPublicBoxCharInfos.Count != num3)
			{
				_1 = 8929;
				return false;
			}
			foreach (int charId in peakArenaPlayerInfo.SelectedPublicBoxCharInfos)
			{
				if (peakArenaPlayerInfo.PublicBoxCharInfos.FirstOrDefault((PeakArenaSelectedPublicBoxCharacterInfo peakArenaSelectedPublicBoxCharacterInfo) => peakArenaSelectedPublicBoxCharacterInfo.CharInstance.m_charId == charId) == null)
				{
					_1 = 8928;
					return false;
				}
			}
			if (peakArenaPlayerInfo.SelectedReInforceIds.Count > 0)
			{
				foreach (int selectedReInforceId in peakArenaPlayerInfo.SelectedReInforceIds)
				{
					ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(selectedReInforceId);
					if (configDataCharacterReInforceInfo == null)
					{
						_1 = 3241;
						return false;
					}
					if (peakArenaPlayerInfo.SelectedSelfBoxCharInfos.Contains(configDataCharacterReInforceInfo.CharId) || peakArenaPlayerInfo.SelectedPublicBoxCharInfos.Contains(configDataCharacterReInforceInfo.CharId))
					{
						_1 = 1120;
						return false;
					}
				}
			}
		}
		if (_1 == 60)
		{
			int num3 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaPlusMaxTeamMember);
			if (configDataPeakArenaSeasonInfo != null)
			{
				num3 = configDataPeakArenaSeasonInfo.PlusMaxTeamMember;
			}
			if (num3 != peakArenaPlayerInfo.SelectedSelfBoxCharInfosOfPlus.Count)
			{
				_1 = 8972;
				return false;
			}
			if (peakArenaPlayerInfo.SelectedReInforceIdsOfPlus.Count > 0)
			{
				foreach (int selectedReInforceIdsOfPlu in peakArenaPlayerInfo.SelectedReInforceIdsOfPlus)
				{
					ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(selectedReInforceIdsOfPlu);
					if (configDataCharacterReInforceInfo2 == null)
					{
						_1 = 3241;
						return false;
					}
					if (peakArenaPlayerInfo.SelectedSelfBoxCharInfosOfPlus.Contains(configDataCharacterReInforceInfo2.CharId))
					{
						_1 = 1120;
						return false;
					}
				}
			}
		}
		if (_1 == 75)
		{
			ConfigDataPeakArenaOldWorldSeasonInfo configDataPeakArenaOldWorldSeasonInfo2 = ConfigDataLoader.Instance.GetConfigDataPeakArenaOldWorldSeasonInfo(num);
			if (configDataPeakArenaOldWorldSeasonInfo2 == null)
			{
				_0024MPB("CheckPeakArenaPlayerBox: ConfigDataPeakArenaOldWorldSeasonInfo is null for seasonId:{0}", num);
				_1 = 3101;
				return false;
			}
			int num3 = configDataPeakArenaSeasonInfo?.MaxTeamMember ?? ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaMaxTeamMember);
			if (num3 != peakArenaPlayerInfo.SelectedSelfBoxCharInfosOfOldWorld.Count)
			{
				_1 = 8986;
				return false;
			}
			foreach (int item in peakArenaPlayerInfo.SelectedSelfBoxCharInfosOfOldWorld)
			{
				if (!configDataPeakArenaOldWorldSeasonInfo2.SupportCharIds.Contains(item))
				{
					_1 = 8987;
					return false;
				}
				if (m_compEquipSeparatorBase._0024QMD(equipSeparatorType, item) == null)
				{
					_1 = 3200;
					return false;
				}
			}
		}
		return true;
	}

	public void _0024iUD()
	{
		m_dcBase._0024wxe();
	}

	public bool _0024IUD(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			_1 = m_compBasicBase._0024PeD();
		}
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _0024Kud(_1);
		if (peakArenaPlayOffMatchupInfo == null)
		{
			return false;
		}
		if (peakArenaPlayOffMatchupInfo.WinnerId._0024cJb())
		{
			return false;
		}
		bool num = peakArenaPlayOffMatchupInfo.PlayerOnLeft != null && peakArenaPlayOffMatchupInfo.PlayerOnLeft.UserId == _1;
		bool flag = peakArenaPlayOffMatchupInfo.PlayerOnRight != null && peakArenaPlayOffMatchupInfo.PlayerOnRight.UserId == _1;
		string text = null;
		if (num)
		{
			text = ((peakArenaPlayOffMatchupInfo.PlayerOnRight != null) ? peakArenaPlayOffMatchupInfo.PlayerOnRight.UserId : null);
		}
		else if (flag)
		{
			text = ((peakArenaPlayOffMatchupInfo.PlayerOnLeft != null) ? peakArenaPlayOffMatchupInfo.PlayerOnLeft.UserId : null);
		}
		return text._0024CJb();
	}

	public virtual PeakArenaPlayOffMatchupInfo _0024Kud(string _1)
	{
		return null;
	}

	public void _0024jUD(ulong _1)
	{
		m_liveRoomId = _1;
	}

	public ulong _0024JUD()
	{
		return m_liveRoomId;
	}

	public int _0024kUD(int _1)
	{
		if (m_seasonId == _1)
		{
			return _0024cAD()?.Score ?? 0;
		}
		PeakArenaSeasonInfo peakArenaSeasonInfo = _0024CAD();
		if (peakArenaSeasonInfo == null)
		{
			return 0;
		}
		if (peakArenaSeasonInfo.HistoricalScoreInfos.TryGetValue(_1, out var value))
		{
			return value % 10000;
		}
		return 0;
	}

	public int _0024KUD(int _1)
	{
		if (m_seasonId == _1)
		{
			return _0024cAD()?.Grade ?? 0;
		}
		PeakArenaSeasonInfo peakArenaSeasonInfo = _0024CAD();
		if (peakArenaSeasonInfo == null)
		{
			return 0;
		}
		if (peakArenaSeasonInfo.HistoricalScoreInfos.TryGetValue(_1, out var value))
		{
			return value / 100000;
		}
		return 0;
	}

	public bool _0024lUD(int _1, out int _1)
	{
		if (m_compBagBase._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeCountPerPurchase);
		int num = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeMaxPurchaseCount) * configDataConfigableConstInt;
		if (m_dcBase._0024lxe().BetInfo.TodayBuyJettonNums + _1 > num)
		{
			_1 = 8961;
			return false;
		}
		if (!PeakArenaHelper._0024jJb(m_compBasicBase._0024Jpd()))
		{
			_1 = 8962;
			return false;
		}
		int num2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeItemToGold) * _1;
		if (!m_compBagBase._0024ycD(ItemType.ItemType_Currency, 1, num2))
		{
			_1 = 2007;
			return false;
		}
		_1 = 0;
		return true;
	}

	public virtual bool _0024lud(int _1, string _1, int _1, out int _1)
	{
		if (_1 <= 0)
		{
			_1 = 8957;
			return false;
		}
		PeakArenaSeasonInfo peakArenaSeasonInfo = _0024CAD();
		if (peakArenaSeasonInfo == null)
		{
			_1 = 8923;
			return false;
		}
		int num = 0;
		PeakArenaBetInfo betInfo = peakArenaSeasonInfo.BetInfo;
		if (m_seasonId == betInfo.SeasonId)
		{
			if (betInfo.Bets.Exists((PeakArenaMatchupBet peakArenaMatchupBet) => peakArenaMatchupBet.MatchupId == _1 && peakArenaMatchupBet.UserId != _1))
			{
				_1 = 8958;
				return false;
			}
			num = betInfo.TodayBetJettonNums;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeMaxCountPerDay);
		if (_1 + num > configDataConfigableConstInt)
		{
			_1 = 8959;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024Jpd();
		int num2 = PeakArenaHelper._0024HJb(_1);
		if (!PeakArenaHelper._0024IJb(dateTime, num2))
		{
			_1 = 8954;
			return false;
		}
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeItemId);
		if (!m_compBagBase._0024ycD(ItemType.ItemType_Item, configDataConfigableConstInt2, _1))
		{
			_1 = 8960;
			return false;
		}
		_1 = 0;
		return true;
	}

	public virtual void _0024Lud(int _1, int _1, string _1, int _1)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeItemId);
		m_compBagBase._0024ocD(ItemType.ItemType_Item, configDataConfigableConstInt, _1, GameFunctionType.GameFunctionType_PeakArena);
		m_dcBase._0024dXe(_1, _1, _1, _1);
	}

	public int _0024LUD(int _1, string _1)
	{
		return _0024CAD().BetInfo._0024RJb(_1, _1);
	}

	public bool _0024mUD(int _1)
	{
		return _0024CAD().BetInfo.JettonRoundMaiList.IndexOf(_1) >= 0;
	}

	public void _0024MUD(int _1)
	{
		m_dcBase._0024eXe(_1);
	}

	public PeakArenaInfo _0024nUD(int _1)
	{
		return m_dcBase._0024mxe(_1);
	}

	public IEnumerable<PeakArenaInfo> _0024NUD()
	{
		return m_dcBase._0024Lxe();
	}

	public bool _0024oUD(int _1, out int _1)
	{
		IEnumerable<PeakArenaInfo> source = m_dcBase._0024Lxe();
		if ((_1 < 0 && _1 != -1) || _1 >= source.Count())
		{
			_1 = 8963;
			return false;
		}
		m_dcBase._0024Nxe(_1);
		if (_1 == -1)
		{
			m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.PeakArenaFlagClear, 2));
		}
		else
		{
			m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.PeakArenaFlagSet, 2));
		}
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.PeakArenaIndexUpdate, _1));
		_1 = 0;
		return true;
	}

	public int _0024OUD()
	{
		return m_dcBase._0024oxe();
	}

	public PeakArenaInfo _0024pUD()
	{
		List<PeakArenaInfo> list = m_dcBase._0024Lxe().ToList();
		int num = m_dcBase._0024oxe();
		if (num < 0 || num >= list.Count)
		{
			return null;
		}
		return list.get_Item(num);
	}

	public int _0024gsD()
	{
		PeakArenaSeasonInfo peakArenaSeasonInfo = _0024CAD();
		if (peakArenaSeasonInfo == null)
		{
			return 0;
		}
		return peakArenaSeasonInfo.HistoricalScoreInfos.Values.Max() / 100000;
	}

	public int _0024GsD()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaProtectItemId);
		return m_compBagBase._0024KcD<BagItem>(ItemType.ItemType_Item, configDataConfigableConstInt)?.m_count ?? 0;
	}

	public bool _0024hsD(int _1, out int _1)
	{
		_1 = 0;
		if (_1 == 22 || _1 == 60 || _1 == 75)
		{
			if (_0024GsD() < 1)
			{
				_1 = 3002;
				return false;
			}
			if (_0024msD() <= 0)
			{
				_1 = 8967;
				return false;
			}
			PeakArenaPlayerInfo peakArenaPlayerInfo = _0024cAD();
			if (peakArenaPlayerInfo != null)
			{
				ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(peakArenaPlayerInfo.Grade);
				if (configDataPeakArenaDanInfo != null && !configDataPeakArenaDanInfo.CanUseProtectItem)
				{
					_1 = 8968;
					return false;
				}
			}
		}
		return true;
	}

	public bool _0024IBc(out int _1)
	{
		if (_0024nsD() == null)
		{
			_1 = 6906;
			return false;
		}
		if (_0024ksD() < 1)
		{
			_1 = 3002;
			return false;
		}
		PeakArenaPlayerInfo peakArenaPlayerInfo = _0024cAD();
		if (peakArenaPlayerInfo != null)
		{
			ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(peakArenaPlayerInfo.Grade);
			if (configDataPeakArenaDanInfo != null && !configDataPeakArenaDanInfo.CanUseProtectItem)
			{
				_1 = 8968;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public virtual void _0024HsD()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaProtectItemId);
		m_compBagBase._0024ocD(ItemType.ItemType_Item, configDataConfigableConstInt, 1, GameFunctionType.GameFunctionType_PeakArena);
	}

	public void _0024isD()
	{
		int num = _0024ksD();
		if (num > 0)
		{
			_0024KsD(num - 1);
		}
	}

	public bool _0024IsD()
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dcBase._0024kxe();
		if (peakArenaPlayerInfo != null)
		{
			ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(peakArenaPlayerInfo.Grade);
			if (configDataPeakArenaDanInfo != null && configDataPeakArenaDanInfo.BaselineStar > 0 && configDataPeakArenaDanInfo.IsDanProtected && peakArenaPlayerInfo.Star <= 0)
			{
				return false;
			}
		}
		return true;
	}

	public void _0024jsD(int _1)
	{
		m_dcBase._0024FXe(_1);
	}

	public int _0024JsD()
	{
		return m_dcBase._0024fXe();
	}

	public int _0024ksD()
	{
		return m_dcBase._0024gXe();
	}

	public void _0024KsD(int _1)
	{
		m_dcBase._0024GXe(_1);
	}

	public int _0024lsD()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaProtectItemMaxUseCount);
	}

	public int _0024LsD()
	{
		return _0024CAD()?.ProtectItemUseCount ?? 0;
	}

	public int _0024msD()
	{
		return _0024lsD() - _0024LsD();
	}

	public bool _0024MsD(ulong _1)
	{
		return ((_1 >> 49) & 0x3FFF) != 0;
	}

	public ConfigDataPeakArenaProtectStarActivityInfo _0024nsD()
	{
		if (_0024xuD() <= 0)
		{
			return null;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024dTD(OperationalActivityType.OperationalActivityType_PeakArenaProtectStar, ActivtyOpenLimitFlag.InOperation);
		if (iLBOperationalActivityBase == null)
		{
			return null;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(iLBOperationalActivityBase._0024dCe());
		if (configDataOperationalActivityInfo == null)
		{
			return null;
		}
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dcBase._0024kxe();
		if (peakArenaPlayerInfo == null)
		{
			return null;
		}
		int grade = peakArenaPlayerInfo.Grade;
		foreach (ActivityParam operationalActivityParm in configDataOperationalActivityInfo.OperationalActivityParms)
		{
			ConfigDataPeakArenaProtectStarActivityInfo configDataPeakArenaProtectStarActivityInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaProtectStarActivityInfo(operationalActivityParm.P1);
			if (configDataPeakArenaProtectStarActivityInfo != null && grade >= configDataPeakArenaProtectStarActivityInfo.MinGrade && grade <= configDataPeakArenaProtectStarActivityInfo.MaxGrade)
			{
				return configDataPeakArenaProtectStarActivityInfo;
			}
		}
		return null;
	}

	protected virtual void _0024tDe(CharacterInfo _1)
	{
		if (_1 != null)
		{
			m_dcBase._0024bXe(_1.CharId, _1.SelectedActiveSkillIds, _1.SelectedPassiveSkillIds);
			m_dcBase._0024BXe(_1.CharId, _1.SelectedActiveSkillIds, _1.SelectedPassiveSkillIds);
		}
	}

	protected CharInstanceInfo _0024jBc(int _1)
	{
		return _0024cAD().PublicBoxCharInfos.FirstOrDefault((PeakArenaSelectedPublicBoxCharacterInfo peakArenaSelectedPublicBoxCharacterInfo) => peakArenaSelectedPublicBoxCharacterInfo.CharInstance.m_charId == _1)?.CharInstance;
	}

	private void _0024JBc()
	{
		m_dcBase._0024vxe(0);
		m_dcBase._0024lxe()?.BetInfo?._0024qJb();
		_0024kBc();
	}

	protected void _0024kBc()
	{
		int num = _0024nsD()?.ProtectCountDaily ?? 0;
		_0024KsD(num);
		_0024lPB("GamePlayerCompPeakArenaBase.UpdateProtectStarActivityCount count: {0}", num);
	}

	protected virtual void _0024kud()
	{
		_0024iUD();
	}

	protected void _0024KBc(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_PeakArenaProtectStar)
		{
			_0024kBc();
		}
	}

	protected void _0024lBc(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_PeakArenaProtectStar)
		{
			_0024kBc();
		}
	}

	protected void _0024LBc(int _1)
	{
		m_compMissionBase._0024Kbe(MissionType.MissionType_PeakArenaPlus);
		ConfigDataPeakArenaPlusSeasonInfo configDataPeakArenaPlusSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaPlusSeasonInfo(_1);
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(_1);
		if (configDataPeakArenaSeasonInfo == null || configDataPeakArenaPlusSeasonInfo == null || configDataPeakArenaPlusSeasonInfo.PlusTaskIds.Count == 0 || !configDataPeakArenaSeasonInfo.PlusModeIsOpen)
		{
			return;
		}
		foreach (int plusTaskId in configDataPeakArenaPlusSeasonInfo.PlusTaskIds)
		{
			if (!m_compMissionBase._0024cSD(plusTaskId, out var _, out var _3, _1: false) && _3 != 4601)
			{
				_0024MPB("OnNewSeason:{0} mission:{1} Accept failed, err:{2}", _1, plusTaskId, _3);
			}
		}
		_0024lPB("OnNewSeason:{0} create plus tasks.", _1);
	}

	protected void _0024mBc(int _1)
	{
		m_compMissionBase._0024Kbe(MissionType.MissionType_PeakArenaOldWorld);
		if (_0024MBc(_1))
		{
			_0024lPB("OnNewSeasonOldWorld:{0} create old world tasks.", _1);
		}
	}

	protected bool _0024MBc(int _1)
	{
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(_1);
		ConfigDataPeakArenaOldWorldSeasonInfo configDataPeakArenaOldWorldSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaOldWorldSeasonInfo(_1);
		if (configDataPeakArenaSeasonInfo == null || configDataPeakArenaOldWorldSeasonInfo == null || configDataPeakArenaOldWorldSeasonInfo.OldWorldTaskIds.Count == 0 || !configDataPeakArenaSeasonInfo.OldWorldModeIsOpen)
		{
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>(m_compMissionBase._0024uRD());
		foreach (ILBGamePlayerProcessingMissionBase item in m_compMissionBase._0024TRD(MissionType.MissionType_PeakArenaOldWorld))
		{
			hashSet.Add(item._0024GBe());
		}
		foreach (int oldWorldTaskId in configDataPeakArenaOldWorldSeasonInfo.OldWorldTaskIds)
		{
			if (!hashSet.Contains(oldWorldTaskId) && !m_compMissionBase._0024cSD(oldWorldTaskId, out var _, out var _3, _1: false) && _3 != 4601 && _3 != 4600)
			{
				_0024MPB("TryAcceptOldWorldSeasonTasks:{0} mission:{1} Accept failed, err:{2}", _1, oldWorldTaskId, _3);
			}
		}
		return true;
	}

	protected virtual void _0024TDe(int _1)
	{
		if (!m_isFuncOpen)
		{
			m_isFuncOpen = m_compBasicBase._0024tDD(GameFunctionType.GameFunctionType_PeakArena);
			if (m_isFuncOpen)
			{
				_0024kBc();
			}
		}
	}

	public IEnumerable<BattleType> _0024nFd()
	{
		yield return BattleType.BattleType_PeakArenaLobby;
	}

	private bool _0024uDe(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024NFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $uDe
		return this._0024uDe(_1, out _1);
	}

	private IEnumerable<int> _0024UDe(BattleType _1)
	{
		if (_1 != BattleType.BattleType_PeakArenaLobby)
		{
			yield break;
		}
		foreach (int item in _0024Oud())
		{
			yield return item;
		}
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024oFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $UDe
		return this._0024UDe(_1);
	}

	protected virtual List<int> _0024Oud()
	{
		return new List<int>();
	}

	private BattleBase _0024vDe(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4CTriditionalStyle(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024OFd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vDe
		return this._0024vDe(_1, _1);
	}

	private void _0024VDe(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024pFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $VDe
		this._0024VDe(_1);
	}

	private void _0024wDe(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024PFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wDe
		this._0024wDe(_1, out _1);
	}

	private BattleCamp _0024WDe(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024qFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $WDe
		return this._0024WDe(_1);
	}

	private bool _0024xDe(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024QFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xDe
		return this._0024xDe(_1);
	}

	private bool _0024XDe(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XDe
		return this._0024XDe(_1, _1, out _1);
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024yDe(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yDe
		this._0024yDe(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024YDe(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $YDe
		this._0024YDe(_1, ref _1, ref _1, _1);
	}

	private void _0024zDe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zDe
		this._0024zDe(_1, _1, ref _1, ref _1);
	}

	private void _0024ZDe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ZDe
		this._0024ZDe(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024aee(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024TFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $aee
		return this._0024aee(_1);
	}

	public void _0024Aee()
	{
		PeakArenaSeasonInfo peakArenaSeasonInfo = m_dcBase._0024lxe();
		if (peakArenaSeasonInfo == null)
		{
			return;
		}
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(peakArenaSeasonInfo.SeasonId);
		if (configDataPeakArenaSeasonInfo == null)
		{
			return;
		}
		List<int> list = new List<int>();
		int num = configDataPeakArenaSeasonInfo.PlusMaxTeamMember;
		foreach (IStaticActor item in m_compCharacterBase._0024AhD())
		{
			if (num <= 0)
			{
				break;
			}
			list.Add(item._0024QeC());
			num--;
		}
		m_dcBase._0024jXe(list);
	}

	public void _0024bee()
	{
		PeakArenaSeasonInfo peakArenaSeasonInfo = m_dcBase._0024lxe();
		if (peakArenaSeasonInfo != null)
		{
			peakArenaSeasonInfo.RankingMatch.IgnorePlayers.Clear();
			m_dcBase._0024Kxe(peakArenaSeasonInfo);
		}
	}

	public void _0024Bee(int _1, int _1)
	{
		m_dcBase._0024qXe(_1, _1);
	}

	public void _0024cee()
	{
		PeakArenaSeasonInfo peakArenaSeasonInfo = m_dcBase._0024lxe();
		if (peakArenaSeasonInfo != null)
		{
			m_dcBase._0024QXe(peakArenaSeasonInfo.SeasonId);
		}
	}

	public virtual bool _0024RxD(PVPLobbyRoomUpdateState _1)
	{
		if (_1 == null)
		{
			return false;
		}
		GSPVPLobbyInfo gSPVPLobbyInfo = m_dcBase._0024fxe();
		PVPLobbyRoomBaseInfo curRoomInfo = gSPVPLobbyInfo.CurRoomInfo;
		if (curRoomInfo == null)
		{
			return false;
		}
		if (curRoomInfo.RoomId != _1.RoomId || curRoomInfo.RoomSession != _1.RoomSession)
		{
			gSPVPLobbyInfo.CurRoomInfo = null;
			return true;
		}
		if (_1.RoomClosed)
		{
			gSPVPLobbyInfo.CurRoomInfo = null;
			return true;
		}
		if (!string.IsNullOrEmpty(_1.RemoveUserId))
		{
			if (m_compBasicBase._0024PeD() == _1.RemoveUserId)
			{
				gSPVPLobbyInfo.CurRoomInfo = null;
				return true;
			}
			curRoomInfo.PlayerState.Remove(_1.RemoveUserId);
			curRoomInfo.PlayerInfos.Remove(_1.RemoveUserId);
		}
		if (_1.InitInfo != null)
		{
			curRoomInfo.InitInfo = _1.InitInfo;
		}
		if (_1.PlayerState != null)
		{
			foreach (KeyValuePair<string, bool> item in _1.PlayerState)
			{
				curRoomInfo.PlayerState.set_Item(item.Key, item.Value);
			}
		}
		if (_1.AddUserInfo != null)
		{
			curRoomInfo._0024gkb(_1.AddUserInfo, _1: false);
		}
		if (_1.DisconnectUserIds != null)
		{
			curRoomInfo.DisconnectUserIds.Clear();
			curRoomInfo.DisconnectUserIds.AddRange(_1.DisconnectUserIds);
		}
		curRoomInfo.RoomState = _1.RoomState;
		curRoomInfo.HostUserId = _1.HostUserId;
		curRoomInfo.GameSessionId = _1.GameSessionId;
		if (curRoomInfo.RoomState != PVPLobbyRoomState.Battle && curRoomInfo.DisconnectUserIds.Count > 0)
		{
			foreach (string disconnectUserId in curRoomInfo.DisconnectUserIds)
			{
				curRoomInfo.PlayerState.Remove(disconnectUserId);
				curRoomInfo.PlayerInfos.Remove(disconnectUserId);
				if (m_compBasicBase._0024PeD() == disconnectUserId)
				{
					gSPVPLobbyInfo.CurRoomInfo = null;
					return true;
				}
			}
			curRoomInfo.DisconnectUserIds.Clear();
		}
		return true;
	}

	public bool _0024NxD()
	{
		return m_compOperationalActivityBase._0024CTD(OperationalActivityType.OperationalActivityType_PVPLobby, ActivtyOpenLimitFlag.InOperation).FirstOrDefault() != null;
	}

	public List<ConfigDataPVPLobbyBattleTeamInfo> _0024oxD()
	{
		List<ConfigDataPVPLobbyBattleTeamInfo> list = new List<ConfigDataPVPLobbyBattleTeamInfo>();
		foreach (PVPLobbyBattleModeType battleMode in ConfigDataPVPLobbySetupInfo.Default.BattleModes)
		{
			ConfigDataPVPLobbyBattleModeInfo configDataPVPLobbyBattleModeInfo = ConfigDataLoader.Instance.GetConfigDataPVPLobbyBattleModeInfo((int)battleMode);
			if (configDataPVPLobbyBattleModeInfo != null && configDataPVPLobbyBattleModeInfo.BattleTeamId > 0)
			{
				ConfigDataPVPLobbyBattleTeamInfo configDataPVPLobbyBattleTeamInfo = ConfigDataLoader.Instance.GetConfigDataPVPLobbyBattleTeamInfo(configDataPVPLobbyBattleModeInfo.BattleTeamId);
				if (configDataPVPLobbyBattleTeamInfo != null)
				{
					list.Add(configDataPVPLobbyBattleTeamInfo);
				}
			}
		}
		return list;
	}

	public GSPVPLobbyInfo _0024OxD()
	{
		return m_dcBase._0024fxe();
	}

	public bool _0024pxD(int _1, List<int> _1, List<int> _1, out int _1)
	{
		_1 = 0;
		if (!_0024NxD())
		{
			_1 = 15601;
			return false;
		}
		if (_1 == null)
		{
			_1 = new List<int>();
		}
		if (_1 == null)
		{
			_1 = -33;
			return false;
		}
		if (!PeakArenaSetupHelper._0024YRc(_1, _1, out _1))
		{
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item2 in _1)
		{
			hashSet.Add(item2);
		}
		if (hashSet.Count != _1.Count)
		{
			_1 = -33;
			return false;
		}
		foreach (int item3 in _1)
		{
			ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(item3);
			if (configDataCharacterReInforceInfo == null)
			{
				_1 = 3241;
				return false;
			}
			if (hashSet.Contains(configDataCharacterReInforceInfo.CharId))
			{
				_1 = 1120;
				return false;
			}
		}
		if (_1.Count > ConfigDataCharacterReInforceInfo.S_FORMATION_NUM_MAX)
		{
			_1 = 1123;
			return false;
		}
		ConfigDataPVPLobbyBattleTeamInfo configDataPVPLobbyBattleTeamInfo = _0024oxD().Find((ConfigDataPVPLobbyBattleTeamInfo configDataPVPLobbyBattleTeamInfo2) => configDataPVPLobbyBattleTeamInfo2.ID == _1);
		if (configDataPVPLobbyBattleTeamInfo == null)
		{
			_1 = 15611;
			return false;
		}
		if (configDataPVPLobbyBattleTeamInfo.MaxTeamMember != _1.Count)
		{
			_1 = 15612;
			return false;
		}
		GSPVPLobbyInfo gSPVPLobbyInfo = m_dcBase._0024fxe();
		List<int> list = m_compEquipSeparatorBase._0024rMD(ConfigDataPVPLobbySetupInfo.Default.ESType);
		foreach (int item4 in _1)
		{
			if (!list.Contains(item4))
			{
				_1 = 15613;
				return false;
			}
			if (gSPVPLobbyInfo.CurRoomInfo != null && gSPVPLobbyInfo.CurRoomInfo._0024hkb(item4))
			{
				_1 = 15614;
				return false;
			}
		}
		if (_1.Count > 0)
		{
			HashSet<CareerType> hashSet2 = new HashSet<CareerType>();
			foreach (int item5 in _1)
			{
				ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(item5);
				IStaticActor staticActor = m_compCharacterBase._0024ahD(configDataCharacterReInforceInfo2.CharId);
				if (staticActor == null || !staticActor._0024hCC())
				{
					_1 = 1121;
					return false;
				}
				if (!staticActor._0024ICC().Contains(item5))
				{
					_1 = 1122;
					return false;
				}
				CareerType item = staticActor._0024ibC();
				if (hashSet2.Contains(item))
				{
					_1 = 1124;
					return false;
				}
				hashSet2.Add(item);
			}
		}
		return true;
	}

	protected void _0024nBc(int _1, List<int> _1, List<int> _1)
	{
		m_dcBase._0024Fxe(_1, _1, _1);
	}

	public List<CharInstanceInfo> _0024PxD(PVPLobbyBattleModeType _1)
	{
		List<CharInstanceInfo> list = new List<CharInstanceInfo>();
		ConfigDataPVPLobbyBattleModeInfo configDataPVPLobbyBattleModeInfo = ConfigDataLoader.Instance.GetConfigDataPVPLobbyBattleModeInfo((int)_1);
		EquipSeparatorType eSType = ConfigDataPVPLobbySetupInfo.Default.ESType;
		GSPVPLobbyInfo gSPVPLobbyInfo = m_dcBase._0024fxe();
		List<int> list2 = null;
		list2 = ((configDataPVPLobbyBattleModeInfo.BattleTeamId <= 0) ? m_compEquipSeparatorBase._0024rMD(eSType) : gSPVPLobbyInfo._0024mkb(configDataPVPLobbyBattleModeInfo.BattleTeamId));
		foreach (int item in list2)
		{
			IStaticActor staticActor = m_compEquipSeparatorBase._0024QMD(eSType, item);
			if (staticActor != null)
			{
				list.Add(staticActor._0024oGD());
			}
		}
		return list;
	}

	public List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024qxD(PVPLobbyBattleModeType _1)
	{
		List<PlayerTeamBattleFormationInfo.ReInforceItem> list = new List<PlayerTeamBattleFormationInfo.ReInforceItem>();
		ConfigDataPVPLobbyBattleModeInfo configDataPVPLobbyBattleModeInfo = ConfigDataLoader.Instance.GetConfigDataPVPLobbyBattleModeInfo((int)_1);
		EquipSeparatorType eSType = ConfigDataPVPLobbySetupInfo.Default.ESType;
		GSPVPLobbyInfo gSPVPLobbyInfo = m_dcBase._0024fxe();
		if (configDataPVPLobbyBattleModeInfo.BattleTeamId > 0)
		{
			foreach (int item in gSPVPLobbyInfo._0024Mkb(configDataPVPLobbyBattleModeInfo.BattleTeamId))
			{
				ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(item);
				if (configDataCharacterReInforceInfo == null)
				{
					continue;
				}
				IStaticActor staticActor = m_compEquipSeparatorBase._0024QMD(eSType, configDataCharacterReInforceInfo.CharId);
				if (staticActor != null)
				{
					int value = 0;
					if (staticActor._0024jCC().TryGetValue(item, out value) && value > 0)
					{
						list.Add(new PlayerTeamBattleFormationInfo.ReInforceItem
						{
							m_charId = staticActor._0024QeC(),
							m_skinId = staticActor._0024ReC(),
							m_star = staticActor._0024FbC(),
							m_skillId = value
						});
					}
				}
			}
		}
		return list;
	}

	protected bool _0024NBc(PVPLobbyRoomInitInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1.RoomName == null || _1.RoomName.Length == 0 || _1.RoomName.Length > ConfigDataPVPLobbySetupInfo.Default.RoomNameMax)
		{
			return false;
		}
		if (_1.RoomPwd == null)
		{
			return false;
		}
		if (_1.RoomPwd.Length > 0)
		{
			if (!_1.RoomPwd.All(char.IsDigit))
			{
				return false;
			}
			if (_1.RoomPwd.Length > ConfigDataPVPLobbySetupInfo.Default.RoomPwdMax)
			{
				return false;
			}
			if (_1.RoomType != PVPLobbyRoomType.Private)
			{
				return false;
			}
		}
		else if (_1.RoomType != PVPLobbyRoomType.Public)
		{
			return false;
		}
		if (_1.DanAtLeast > 0 && ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(_1.DanAtLeast) == null)
		{
			return false;
		}
		if (!ConfigDataPVPLobbySetupInfo.Default.BattleSceneIds.Contains(_1.BattleSceneId))
		{
			return false;
		}
		List<GameInitParamType> list = new List<GameInitParamType>
		{
			GameInitParamType.PVPLobby_RoundNumMax,
			GameInitParamType.PVPLobby_RoundTime,
			GameInitParamType.PVPLobby_BackupTime,
			GameInitParamType.PVPLobby_FormationCharNum,
			GameInitParamType.PVPLobby_BattleMode
		};
		if (_1.GameInitParams == null || _1.GameInitParams.Count != list.Count)
		{
			return false;
		}
		PVPLobbyBattleModeType pVPLobbyBattleModeType = PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPNormal;
		int num = 0;
		foreach (GameInitParamType item in list)
		{
			if (!_1.GameInitParams.ContainsKey(item))
			{
				return false;
			}
			int num2 = _1.GameInitParams.get_Item(item);
			switch (item)
			{
			case GameInitParamType.PVPLobby_RoundNumMax:
				if (!ConfigDataPVPLobbySetupInfo.Default.RoundTotals.Contains(num2))
				{
					return false;
				}
				break;
			case GameInitParamType.PVPLobby_RoundTime:
				if (!ConfigDataPVPLobbySetupInfo.Default.RoundTimes.Contains(num2))
				{
					return false;
				}
				break;
			case GameInitParamType.PVPLobby_BackupTime:
				if (!ConfigDataPVPLobbySetupInfo.Default.BackupTimes.Contains(num2))
				{
					return false;
				}
				break;
			case GameInitParamType.PVPLobby_FormationCharNum:
				num = num2;
				if (!ConfigDataPVPLobbySetupInfo.Default.FormationChars.Contains(num2))
				{
					return false;
				}
				break;
			case GameInitParamType.PVPLobby_BattleMode:
				pVPLobbyBattleModeType = (PVPLobbyBattleModeType)num2;
				if (!ConfigDataPVPLobbySetupInfo.Default.BattleModes.Contains(pVPLobbyBattleModeType))
				{
					return false;
				}
				break;
			}
		}
		ConfigDataPVPLobbyBattleModeInfo configDataPVPLobbyBattleModeInfo = ConfigDataLoader.Instance.GetConfigDataPVPLobbyBattleModeInfo((int)pVPLobbyBattleModeType);
		if (configDataPVPLobbyBattleModeInfo == null)
		{
			return false;
		}
		if (configDataPVPLobbyBattleModeInfo.BattleTeamId > 0 && configDataPVPLobbyBattleModeInfo.FormationCharNum != num)
		{
			return false;
		}
		if (_1.IgnoreCharIds.Count > 0)
		{
			return false;
		}
		return true;
	}

	public void _0024QxD(PVPLobbyRoomBaseInfo _1)
	{
		m_dcBase._0024fxe().CurRoomInfo = _1;
	}

	public void _0024rxD(PVPLobbyRoomBaseInfo _1)
	{
		m_dcBase._0024fxe().CurRoomInfo = _1;
	}

	public bool _0024sxD(int _1, PVPLobbyRoomInitInfo _1, out PVPLobbyRoomBaseInfo _1, out int _1)
	{
		_1 = 0;
		_1 = null;
		if (!_0024NxD())
		{
			_1 = 15601;
			return false;
		}
		GSPVPLobbyInfo gSPVPLobbyInfo = m_dcBase._0024fxe();
		if (gSPVPLobbyInfo == null || gSPVPLobbyInfo.CurRoomInfo == null || gSPVPLobbyInfo.CurRoomInfo.RoomId != _1)
		{
			_1 = 15605;
			return false;
		}
		_1 = gSPVPLobbyInfo.CurRoomInfo;
		if (!_0024NBc(_1))
		{
			_1 = -33;
			return false;
		}
		if (_1.HostUserId != m_compBasicBase._0024PeD())
		{
			_1 = 15615;
			return false;
		}
		if (!_1._0024ikb())
		{
			_1 = 15616;
			return false;
		}
		return true;
	}

	public bool _0024SxD(int _1, List<int> _1, out PVPLobbyRoomBaseInfo _1, out int _1)
	{
		_1 = 0;
		_1 = null;
		if (!_0024NxD())
		{
			_1 = 15601;
			return false;
		}
		if (_1 == null)
		{
			_1 = new List<int>();
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in _1)
		{
			hashSet.Add(item);
		}
		if (hashSet.Count != _1.Count)
		{
			_1 = -33;
			return false;
		}
		GSPVPLobbyInfo gSPVPLobbyInfo = m_dcBase._0024fxe();
		if (gSPVPLobbyInfo == null || gSPVPLobbyInfo.CurRoomInfo == null || gSPVPLobbyInfo.CurRoomInfo.RoomId != _1)
		{
			_1 = 15605;
			return false;
		}
		_1 = gSPVPLobbyInfo.CurRoomInfo;
		if (_1.HostUserId != m_compBasicBase._0024PeD())
		{
			_1 = 15615;
			return false;
		}
		if (!_1._0024ikb())
		{
			_1 = 15616;
			return false;
		}
		if (_1 != null && _1.Count > ConfigDataPVPLobbySetupInfo.Default.IgnoreCharMax)
		{
			_1 = 15617;
			return false;
		}
		foreach (int item2 in _1)
		{
			if (ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(item2) == null)
			{
				_1 = -33;
				return false;
			}
		}
		return true;
	}

	public bool _0024txD(int _1, out PVPLobbyRoomBaseInfo _1, out int _1)
	{
		_1 = 0;
		_1 = null;
		GSPVPLobbyInfo gSPVPLobbyInfo = m_dcBase._0024fxe();
		if (gSPVPLobbyInfo == null || gSPVPLobbyInfo.CurRoomInfo == null || gSPVPLobbyInfo.CurRoomInfo.RoomId != _1)
		{
			_1 = 15605;
			return false;
		}
		_1 = gSPVPLobbyInfo.CurRoomInfo;
		if (!_1.PlayerInfos.ContainsKey(m_compBasicBase._0024PeD()))
		{
			_1 = 15619;
			return false;
		}
		if (!_1._0024ikb())
		{
			_1 = 15616;
			return false;
		}
		return true;
	}

	public bool _0024TxD(int _1, string _1, out PVPLobbyRoomBaseInfo _1, out int _1)
	{
		_1 = 0;
		_1 = null;
		if (!_0024NxD())
		{
			_1 = 15601;
			return false;
		}
		GSPVPLobbyInfo gSPVPLobbyInfo = m_dcBase._0024fxe();
		if (gSPVPLobbyInfo == null || gSPVPLobbyInfo.CurRoomInfo == null || gSPVPLobbyInfo.CurRoomInfo.RoomId != _1)
		{
			_1 = 15605;
			return false;
		}
		_1 = gSPVPLobbyInfo.CurRoomInfo;
		if (_1.HostUserId != m_compBasicBase._0024PeD())
		{
			_1 = 15615;
			return false;
		}
		if (!_1._0024ikb())
		{
			_1 = 15616;
			return false;
		}
		if (_1 == m_compBasicBase._0024PeD())
		{
			_1 = 15620;
			return false;
		}
		if (!_1.PlayerInfos.ContainsKey(_1))
		{
			_1 = 15619;
			return false;
		}
		return true;
	}

	public bool _0024uxD(int _1, bool _1, out PVPLobbyRoomBaseInfo _1, out int _1)
	{
		_1 = 0;
		_1 = null;
		if (!_0024NxD())
		{
			_1 = 15601;
			return false;
		}
		GSPVPLobbyInfo gSPVPLobbyInfo = m_dcBase._0024fxe();
		if (gSPVPLobbyInfo == null || gSPVPLobbyInfo.CurRoomInfo == null || gSPVPLobbyInfo.CurRoomInfo.RoomId != _1)
		{
			_1 = 15605;
			return false;
		}
		_1 = gSPVPLobbyInfo.CurRoomInfo;
		if (!_1.PlayerInfos.ContainsKey(m_compBasicBase._0024PeD()))
		{
			_1 = 15619;
			return false;
		}
		if (!_1._0024ikb())
		{
			_1 = 15616;
			return false;
		}
		if (_1.HostUserId == m_compBasicBase._0024PeD())
		{
			if (!_1)
			{
				_1 = 15623;
				return false;
			}
			if (_1.RoomState != PVPLobbyRoomState.CanBattle)
			{
				_1 = 15621;
				return false;
			}
			if (!_0024Cee(out _1))
			{
				return false;
			}
		}
		if (_1._0024kkb(m_compBasicBase._0024PeD()) == _1)
		{
			_1 = -33;
			return false;
		}
		if (_1)
		{
			ConfigDataPVPLobbyBattleModeInfo configDataPVPLobbyBattleModeInfo = ConfigDataLoader.Instance.GetConfigDataPVPLobbyBattleModeInfo((int)_1._0024lkb());
			if (configDataPVPLobbyBattleModeInfo == null)
			{
				_1 = 3101;
				return false;
			}
			if (configDataPVPLobbyBattleModeInfo.BattleTeamId > 0)
			{
				List<int> list = gSPVPLobbyInfo._0024mkb(configDataPVPLobbyBattleModeInfo.BattleTeamId);
				if (list.Count <= 0)
				{
					_1 = 15603;
					return false;
				}
				foreach (int item in list)
				{
					if (_1._0024hkb(item))
					{
						_1 = 15614;
						return false;
					}
				}
			}
			else
			{
				EquipSeparatorType eSType = ConfigDataPVPLobbySetupInfo.Default.ESType;
				List<int> list2 = m_compEquipSeparatorBase._0024rMD(eSType);
				int num = 0;
				foreach (int item2 in list2)
				{
					if (!gSPVPLobbyInfo.CurRoomInfo._0024hkb(item2))
					{
						num++;
					}
				}
				int value = 0;
				_1.InitInfo.GameInitParams.TryGetValue(GameInitParamType.PVPLobby_FormationCharNum, out value);
				if (num <= 0 || num < value)
				{
					_1 = 15624;
					return false;
				}
			}
		}
		return true;
	}

	protected virtual bool _0024Cee(out int _1)
	{
		_1 = 0;
		return true;
	}

	public bool _0024UxD(List<int> _1, List<int> _1, out int _1)
	{
		_1 = 0;
		if (!_0024NxD())
		{
			_1 = 15601;
			return false;
		}
		if (_1 != null && _1.Count > ConfigDataPVPLobbySetupInfo.Default.QueryRoomNum)
		{
			_1 = -33;
			return false;
		}
		if (_1.Count == 0)
		{
			if (_1 == null || _1.Count == 0)
			{
				_1 = -33;
				return false;
			}
			HashSet<PVPLobbyBattleModeType> hashSet = new HashSet<PVPLobbyBattleModeType>();
			foreach (int item in _1)
			{
				if (!Enum.TryParse<PVPLobbyBattleModeType>(item.ToString(), out var result))
				{
					_1 = -33;
					return false;
				}
				hashSet.Add(result);
			}
			if (hashSet.Count != _1.Count)
			{
				_1 = -33;
				return false;
			}
		}
		return true;
	}

	public bool _0024WxD(out PVPLobbyRoomBaseInfo _1, out int _1)
	{
		_1 = 0;
		_1 = null;
		if (!_0024NxD())
		{
			_1 = 15601;
			return false;
		}
		GSPVPLobbyInfo gSPVPLobbyInfo = m_dcBase._0024fxe();
		if (gSPVPLobbyInfo == null || gSPVPLobbyInfo.CurRoomInfo == null)
		{
			_1 = 15605;
			return false;
		}
		_1 = gSPVPLobbyInfo.CurRoomInfo;
		return true;
	}

	public void _0024vxD(PVPLobbyBattleReportInfo _1)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaBattleReportMaxNums);
		byte nextPVPLobbyBattleReportIndex = GamePlayerCompArenaBase._0024skB(m_dcBase.NextPVPLobbyBattleReportIndex, configDataConfigableConstInt);
		if (m_dcBase._0024Hxe() == configDataConfigableConstInt)
		{
			m_dcBase._0024ixe(m_dcBase.NextPVPLobbyBattleReportIndex, _1);
		}
		else
		{
			m_dcBase._0024Ixe(_1);
		}
		m_dcBase.NextPVPLobbyBattleReportIndex = nextPVPLobbyBattleReportIndex;
	}

	public List<PVPLobbyBattleReportInfo> _0024wxD()
	{
		return m_dcBase._0024hxe();
	}

	public int _0024VxD()
	{
		return m_dcBase.NextPVPLobbyBattleReportIndex;
	}

	protected void _0024oBc(ILBGamePlayerProcessingMissionBase _1, List<BagItem> _1)
	{
		if (_1 == null)
		{
			return;
		}
		ConfigDataMissionInfo configDataMissionInfo = _1._0024FBe();
		if (configDataMissionInfo == null || configDataMissionInfo.MissionType != MissionType.MissionType_PeakArenaAchieveTask)
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataPeakArenaAchieveInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaAchieveInfo())
		{
			ConfigDataPeakArenaAchieveInfo value = item.Value;
			if (value.RelatedMissionId != _1._0024GBe())
			{
				continue;
			}
			if (value.StartTimeDT != DateTime.MinValue)
			{
				DateTime dateTime = m_compBasicBase._0024Jpd();
				if (dateTime < value.StartTimeDT || dateTime > value.EndTimeDT)
				{
					break;
				}
			}
			m_dcBase._0024pXe(value.TagId);
			break;
		}
	}

	public void _0024NsD(PeakArenaBattleDataInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		PeakArenaInfo arenaInfo = _1.ArenaInfo;
		if (arenaInfo == null)
		{
			_0024MPB("reportId:{1} ArenaInfo is null seasonId:{0}", _1.SeasonId, _1.ReportId);
			return;
		}
		if (_1.SeasonId <= 0)
		{
			_0024MPB("reportId:{1} seasonId:{0}", _1.SeasonId, _1.ReportId);
			return;
		}
		int seasonId = _1.SeasonId;
		ConfigDataPeakArenaCharStatisticSetupInfo value = ConfigDataLoader.Instance.GetAllConfigDataPeakArenaCharStatisticSetupInfo().First().Value;
		m_dcBase._0024mXe(seasonId, arenaInfo);
		bool flag = false;
		if (_1.OldGrade >= value.EliteStartDan)
		{
			flag = true;
		}
		foreach (Dictionary<PeakArenaBattleCharStatisticType, int> charData in _1.CharDatas)
		{
			int num = charData.get_Item(PeakArenaBattleCharStatisticType.CharId);
			PeakArenaCharCategoryType peakArenaCharCategoryType = (PeakArenaCharCategoryType)charData.get_Item(PeakArenaBattleCharStatisticType.Category);
			m_dcBase._0024JXe(seasonId, num, peakArenaCharCategoryType, _1.IsWin, charData, flag);
		}
		m_dcBase._0024kXe(seasonId, _1.OldGrade, _1.MapId, _1.IsWin);
		foreach (Dictionary<PeakArenaBattleCharStatisticType, int> charData2 in _1.CharDatas)
		{
			int num2 = charData2.get_Item(PeakArenaBattleCharStatisticType.CharId);
			PeakArenaCharCategoryType peakArenaCharCategoryType2 = (PeakArenaCharCategoryType)charData2.get_Item(PeakArenaBattleCharStatisticType.Category);
			foreach (int eliteTaskId in value.GetEliteTaskIds(peakArenaCharCategoryType2))
			{
				_0024OBc(num2, peakArenaCharCategoryType2, eliteTaskId);
			}
		}
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.PeakArenaDataShow, 1);
		objectGameEvent._0024ZGb(0, _1);
		m_compEventPipeBase._0024AnD(objectGameEvent);
		_0024lPB("pvp battle data process, reportId={0} isPlayOff:{1}", _1.ReportId, _1.IsPlayOff);
	}

	private void _0024OBc(int _1, PeakArenaCharCategoryType _1, int _1)
	{
		PeakArenaCharacterTotalInfo peakArenaCharacterTotalInfo = m_dcBase._0024NXe(_1);
		if (peakArenaCharacterTotalInfo == null)
		{
			return;
		}
		ConfigDataPeakArenaCharEliteTaskInfo configDataPeakArenaCharEliteTaskInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaCharEliteTaskInfo(_1);
		if (configDataPeakArenaCharEliteTaskInfo == null)
		{
			return;
		}
		if (!peakArenaCharacterTotalInfo.EliteTaskRewards.TryGetValue(_1, out var value))
		{
			value = 0;
		}
		if (value >= configDataPeakArenaCharEliteTaskInfo.TargetNum.Count)
		{
			return;
		}
		int num = peakArenaCharacterTotalInfo._0024xJb(configDataPeakArenaCharEliteTaskInfo.TaskType);
		for (int i = 1; i <= configDataPeakArenaCharEliteTaskInfo.TargetNum.Count; i++)
		{
			if (i > value)
			{
				if (num < configDataPeakArenaCharEliteTaskInfo.TargetNum.get_Item(i - 1))
				{
					break;
				}
				m_dcBase._0024KXe(_1, _1, i, configDataPeakArenaCharEliteTaskInfo.GiveElitePoints.get_Item(i - 1));
				_0024lPB("CharEliteTaskReward charId:{0} cType:{1} taskId:{2} rewardIndex:{3} addpoint:{4}", _1, _1, _1, i, configDataPeakArenaCharEliteTaskInfo.GiveElitePoints.get_Item(i - 1));
			}
		}
	}

	public bool _0024osD(int _1, int _1, out int _1)
	{
		_1 = 0;
		ConfigDataPeakArenaCharStatisticSetupInfo value = ConfigDataLoader.Instance.GetAllConfigDataPeakArenaCharStatisticSetupInfo().First().Value;
		if (value == null)
		{
			_1 = -111;
			return false;
		}
		ConfigDataPeakArenaBloodTitleInfo configDataPeakArenaBloodTitleInfo = ConfigDataLoader.Instance.GetPeakArenaBloodTitles(value.HpBloodGroupId).Find((ConfigDataPeakArenaBloodTitleInfo configDataPeakArenaBloodTitleInfo3) => configDataPeakArenaBloodTitleInfo3.ID == _1);
		if (configDataPeakArenaBloodTitleInfo == null)
		{
			_1 = -33;
			return false;
		}
		PeakArenaCharacterTotalInfo peakArenaCharacterTotalInfo = m_dcBase._0024NXe(_1);
		if (peakArenaCharacterTotalInfo == null)
		{
			_1 = 8978;
			return false;
		}
		if (peakArenaCharacterTotalInfo.UnlockBloodTitleId > 0)
		{
			ConfigDataPeakArenaBloodTitleInfo configDataPeakArenaBloodTitleInfo2 = ConfigDataLoader.Instance.GetConfigDataPeakArenaBloodTitleInfo(peakArenaCharacterTotalInfo.UnlockBloodTitleId);
			if (configDataPeakArenaBloodTitleInfo2 == null)
			{
				_1 = -111;
				return false;
			}
			if (configDataPeakArenaBloodTitleInfo.Level <= configDataPeakArenaBloodTitleInfo2.Level)
			{
				_1 = 8980;
				return false;
			}
		}
		if (configDataPeakArenaBloodTitleInfo.NeedElitePoints > peakArenaCharacterTotalInfo.ElitePoints)
		{
			_1 = 8981;
			return false;
		}
		return true;
	}

	protected void _0024pBc(int _1, int _1)
	{
		m_dcBase._0024OXe(_1, _1);
		m_compCharacterBase._0024zHD(_1, _1);
	}

	public bool _0024OsD(List<int> _1, out int _1)
	{
		_1 = 0;
		ConfigDataPeakArenaCharStatisticSetupInfo value = ConfigDataLoader.Instance.GetAllConfigDataPeakArenaCharStatisticSetupInfo().First().Value;
		if (value == null)
		{
			_1 = -111;
			return false;
		}
		if (_1 == null || _1.Count != value.TagSlotNum)
		{
			_1 = -33;
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		int num = 0;
		PeakArenaAchieveInfo peakArenaAchieveInfo = m_dcBase._0024oXe();
		foreach (int item in _1)
		{
			if (item != 0)
			{
				num++;
				if (!peakArenaAchieveInfo.UnlockAchIds.Contains(item))
				{
					_1 = 8982;
					return false;
				}
				hashSet.Add(item);
			}
		}
		if (num != hashSet.Count)
		{
			_1 = -33;
			return false;
		}
		return true;
	}

	protected void _0024PBc(List<int> _1)
	{
		m_dcBase._0024PXe(_1);
	}

	public IEnumerable<PeakArenaPlayerSeasonInfo> _0024psD()
	{
		return m_dcBase._0024MXe();
	}

	public PeakArenaPlayerSeasonInfo _0024PsD(int _1)
	{
		return m_dcBase._0024LXe(_1);
	}

	public IEnumerable<PeakArenaCharacterTotalInfo> _0024qsD()
	{
		return m_dcBase._0024nXe();
	}

	public PeakArenaCharacterTotalInfo _0024QsD(int _1)
	{
		return m_dcBase._0024NXe(_1);
	}

	public PeakArenaAchieveInfo _0024rsD()
	{
		return m_dcBase._0024oXe();
	}

	public int _0024dee(int _1, bool _1)
	{
		int num = 0;
		PeakArenaAchieveInfo peakArenaAchieveInfo = m_dcBase._0024oXe();
		if (peakArenaAchieveInfo == null)
		{
			return num;
		}
		foreach (PeakArenaAchieveGradeDataInfo value in peakArenaAchieveInfo.GradeDatInfos.Values)
		{
			if (value.Grade < _1)
			{
				continue;
			}
			if (_1)
			{
				if (value.WinStreakMax > num)
				{
					num = value.WinStreakMax;
				}
			}
			else if (value.FailStreakMax > num)
			{
				num = value.FailStreakMax;
			}
		}
		return num;
	}
}
