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
		m_dcBase = _0024fQB()._0024Bqd();
		m_compBasicBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compGuildBase = _0024fQB()._0024ypD<IGamePlayerCompGuildBase>("Guild");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compMissionBase = _0024fQB()._0024ypD<IGamePlayerCompMissionBase>("Mission");
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compEquipSeparatorBase = _0024fQB()._0024ypD<IGamePlayerCompEquipSeparatorBase>("EquipSeparator");
		m_compBattleBase = _0024fQB()._0024ypD<GamePlayerCompBattleBase>("Battle");
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_compBasicBase.EventOnWeekRefresh += () =>
		{
			_0024ZZD();
		};
		m_compBasicBase.EventOnDailyRefresh += () =>
		{
			m_dcBase._0024DeE(0);
			m_dcBase._0024TDE()?.BetInfo?._0024TJb();
			_0024Jec();
		};
		m_compBasicBase.EventOnPlayerLevelUp += delegate
		{
			if (!m_isFuncOpen)
			{
				m_isFuncOpen = m_compBasicBase._0024RID(GameFunctionType.GameFunctionType_PeakArena);
				if (m_isFuncOpen)
				{
					_0024Jec();
				}
			}
		};
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_PeakArenaProtectStar)
			{
				_0024Jec();
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_PeakArenaProtectStar)
			{
				_0024Jec();
			}
		};
		m_compMissionBase.EventOnMissionCompleted += (ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase, List<BagItem> list) =>
		{
			if (iLBGamePlayerProcessingMissionBase != null)
			{
				ConfigDataMissionInfo configDataMissionInfo = iLBGamePlayerProcessingMissionBase._0024RHe();
				if (configDataMissionInfo != null && configDataMissionInfo.MissionType == MissionType.MissionType_PeakArenaAchieveTask)
				{
					foreach (KeyValuePair<int, ConfigDataPeakArenaAchieveInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaAchieveInfo())
					{
						ConfigDataPeakArenaAchieveInfo value = item.Value;
						if (value.RelatedMissionId == iLBGamePlayerProcessingMissionBase._0024SHe())
						{
							if (value.StartTimeDT != DateTime.MinValue)
							{
								DateTime dateTime = m_compBasicBase._0024NTd();
								if (dateTime < value.StartTimeDT || dateTime > value.EndTimeDT)
								{
									break;
								}
							}
							m_dcBase._0024XeE(value.TagId);
							break;
						}
					}
				}
			}
		};
		m_isFuncOpen = m_compBasicBase._0024RID(GameFunctionType.GameFunctionType_PeakArena);
		m_compBattleBase._0024Ikd(this);
		return true;
	}

	public override void _0024ZVd()
	{
		base._0024ZVd();
		if (m_compOperationalActivityBase != null)
		{
			m_compOperationalActivityBase.EventOnAddNewOperationActivity -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
			{
				if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_PeakArenaProtectStar)
				{
					_0024Jec();
				}
			};
			m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
			{
				if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_PeakArenaProtectStar)
				{
					_0024Jec();
				}
			};
		}
		if (m_compMissionBase != null)
		{
			m_compMissionBase.EventOnMissionCompleted -= (ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase, List<BagItem> list) =>
			{
				if (iLBGamePlayerProcessingMissionBase != null)
				{
					ConfigDataMissionInfo configDataMissionInfo = iLBGamePlayerProcessingMissionBase._0024RHe();
					if (configDataMissionInfo != null && configDataMissionInfo.MissionType == MissionType.MissionType_PeakArenaAchieveTask)
					{
						foreach (KeyValuePair<int, ConfigDataPeakArenaAchieveInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaAchieveInfo())
						{
							ConfigDataPeakArenaAchieveInfo value = item.Value;
							if (value.RelatedMissionId == iLBGamePlayerProcessingMissionBase._0024SHe())
							{
								if (value.StartTimeDT != DateTime.MinValue)
								{
									DateTime dateTime = m_compBasicBase._0024NTd();
									if (dateTime < value.StartTimeDT || dateTime > value.EndTimeDT)
									{
										break;
									}
								}
								m_dcBase._0024XeE(value.TagId);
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

	public int _0024OZD()
	{
		return m_seasonId;
	}

	public PeakArenaPlayerInfo _0024AFD()
	{
		return m_dcBase._0024SDE();
	}

	public PeakArenaSeasonInfo _0024bFD()
	{
		return m_dcBase._0024TDE();
	}

	public override void _0024DUd(uint _1)
	{
		base._0024DUd(_1);
		if (m_seasonId <= 0)
		{
			return;
		}
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dcBase._0024SDE();
		if (peakArenaPlayerInfo != null)
		{
			DateTime dateTime = m_compBasicBase._0024NTd();
			if (peakArenaPlayerInfo.MatchmakingBannedTime != DateTime.MinValue && dateTime >= peakArenaPlayerInfo.MatchmakingBannedTime)
			{
				_0024gec();
			}
			if (peakArenaPlayerInfo.GMTMatchmakingBannedTime != DateTime.MinValue && dateTime >= peakArenaPlayerInfo.GMTMatchmakingBannedTime)
			{
				_0024PZD(DateTime.MinValue);
			}
			if (peakArenaPlayerInfo.MatchmakingPunishCountTime != DateTime.MinValue && dateTime >= peakArenaPlayerInfo.MatchmakingPunishCountTime)
			{
				_0024Gec();
			}
			if (peakArenaPlayerInfo.MatchmakingPunishWatchTime != DateTime.MinValue && dateTime >= peakArenaPlayerInfo.MatchmakingPunishWatchTime)
			{
				_0024hec();
			}
		}
	}

	private void _0024gec()
	{
		DateTime dateTime = m_compBasicBase._0024NTd();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaPunishAggregateTimer);
		DateTime dateTime2 = dateTime.AddMinutes(configDataConfigableConstInt);
		m_dcBase._0024yDE(dateTime2);
		_0024gQB("SetMatchingUnBanned, watchTime:{0}", dateTime2);
	}

	private void _0024Gec()
	{
		m_dcBase._0024YDE();
		_0024FQB("ClearMatchingPunishCount");
	}

	private void _0024hec()
	{
		m_dcBase._0024zDE();
		_0024FQB("ClearMatchingPunishWatch");
	}

	public void _0024BFD(PeakArenaBattleReportInfo _1)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaBattleReportMaxNums);
		byte nextBattleReportIndex = GamePlayerCompArenaBase._0024rlB(m_dcBase.NextBattleReportIndex, configDataConfigableConstInt);
		_1.HandledResult = true;
		if (m_dcBase._0024AeE() == configDataConfigableConstInt)
		{
			m_dcBase._0024BeE(m_dcBase.NextBattleReportIndex, _1);
		}
		else
		{
			m_dcBase._0024ceE(_1);
		}
		m_dcBase.NextBattleReportIndex = nextBattleReportIndex;
	}

	public List<PeakArenaBattleReportInfo> _0024QZD()
	{
		return m_dcBase._0024eeE();
	}

	public int _0024qZD()
	{
		return m_dcBase.NextBattleReportIndex;
	}

	public bool _0024rZD(ulong _1, int _1, out int _1)
	{
		if (m_dcBase._0024aeE(_1) == null)
		{
			_1 = 4511;
			return false;
		}
		if (_1 == 0 && !m_compGuildBase._0024qyD())
		{
			_1 = 6105;
			return false;
		}
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_ArenaShareBattleRecordTimesDaily;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		int num = m_dcBase._0024deE();
		if (configDataConfigableConstInt <= num)
		{
			_1 = 4534;
			return false;
		}
		_1 = 0;
		return true;
	}

	public PeakArenaBattleReportInfo _0024RZD(ulong _1)
	{
		return m_dcBase._0024aeE(_1);
	}

	public void _0024sZD(ulong _1)
	{
		int num = m_dcBase._0024deE();
		m_dcBase._0024DeE(++num);
	}

	public bool _0024SZD(out int _1)
	{
		DateTime dateTime = m_compBasicBase._0024NTd();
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

	public bool _0024cFD()
	{
		DateTime dateTime = m_compBasicBase._0024NTd();
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dcBase._0024SDE();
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

	public TimeSpan _0024pZD()
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dcBase._0024SDE();
		if (peakArenaPlayerInfo != null)
		{
			DateTime dateTime = ((peakArenaPlayerInfo.MatchmakingBannedTime >= peakArenaPlayerInfo.GMTMatchmakingBannedTime) ? peakArenaPlayerInfo.MatchmakingBannedTime : peakArenaPlayerInfo.GMTMatchmakingBannedTime);
			if (dateTime != DateTime.MinValue)
			{
				DateTime value = m_compBasicBase._0024NTd();
				return dateTime.Subtract(value);
			}
		}
		return TimeSpan.Zero;
	}

	public void _0024PZD(DateTime _1)
	{
		m_dcBase._0024ZDE(_1);
		_0024gQB("SetGMTMatchingBannedTime, banTime:{0}", _1);
	}

	public virtual bool _0024tZD(int _1, int _1)
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dcBase._0024SDE();
		PeakArenaSeasonInfo peakArenaSeasonInfo = m_dcBase._0024TDE();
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
		m_dcBase._0024tDE(peakArenaSeasonInfo);
		m_dcBase._0024sDE(peakArenaPlayerInfo);
		PeakArenaInfo peakArenaInfo = _0024Eae(peakArenaSeasonInfo.SeasonId);
		PeakArenaInfo peakArenaInfo2 = new PeakArenaInfo
		{
			SeasonId = peakArenaSeasonInfo.SeasonId,
			Grade = peakArenaPlayerInfo.Grade,
			Score = peakArenaPlayerInfo.Score,
			Wins = (peakArenaInfo?.Wins ?? 0),
			PlayOffRank = (peakArenaInfo?.PlayOffRank ?? 0)
		};
		m_dcBase._0024VDE(peakArenaInfo2);
		return true;
	}

	public void _0024TZD(BattleType _1, List<int> _1, List<int> _1, List<int> _1, List<int> _1)
	{
		if (_1 == null)
		{
			_1 = EnumerableEmptyRefs.EmptyListInts;
		}
		switch (_1)
		{
		case BattleType.BattleType_PeakArenaPlus:
			m_dcBase._0024FeE(_1, _1);
			break;
		case BattleType.BattleType_PeakArenaOldWorld:
			m_dcBase._0024geE(_1);
			break;
		case BattleType.BattleType_PeakArena:
			m_dcBase._0024feE(_1, _1, _1, _1);
			break;
		}
	}

	protected CharInstanceInfo _0024Hec(CharInstanceInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		CharInstanceInfo charInstanceInfo = _1._0024nFb();
		PeakArenaPublicBoxCharacterCustomInfo peakArenaPublicBoxCharacterCustomInfo = m_dcBase._0024KeE(_1.m_charId);
		if (peakArenaPublicBoxCharacterCustomInfo != null)
		{
			charInstanceInfo.m_selectedSkillIds.Clear();
			charInstanceInfo.m_selectedSkillIds.AddRange(peakArenaPublicBoxCharacterCustomInfo.SelectedActiveSkillIds);
			charInstanceInfo.m_selectedPassiveSkillIds.Clear();
			charInstanceInfo.m_selectedPassiveSkillIds.AddRange(peakArenaPublicBoxCharacterCustomInfo.SelectedPassiveSkillIds);
		}
		return charInstanceInfo;
	}

	public bool _0024uZD(int _1)
	{
		return m_dcBase._0024GeE(_1);
	}

	public bool _0024UZD(int _1)
	{
		return m_dcBase._0024heE(_1);
	}

	public bool _0024vZD(int _1)
	{
		return m_dcBase._0024HeE(_1);
	}

	public bool _0024VZD(int _1)
	{
		return m_dcBase._0024ieE(_1);
	}

	public void _0024wZD(out List<int> _1, out List<int> _1, out List<int> _1, out List<int> _1)
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dcBase._0024SDE();
		_1 = new List<int>();
		_1.AddRange(peakArenaPlayerInfo.SelectedSelfBoxCharInfos);
		_1 = new List<int>();
		_1.AddRange(peakArenaPlayerInfo.SelectedPublicBoxCharInfos);
		_1 = new List<int>();
		_1.AddRange(peakArenaPlayerInfo.SelfPreparedCharInfos);
		_1 = new List<int>();
		_1.AddRange(peakArenaPlayerInfo.SelectedReInforceIds);
	}

	public void _0024WZD(out List<int> _1, out List<int> _1)
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dcBase._0024SDE();
		_1 = new List<int>();
		_1.AddRange(peakArenaPlayerInfo.SelectedSelfBoxCharInfosOfPlus);
		_1 = new List<int>();
		_1.AddRange(peakArenaPlayerInfo.SelectedReInforceIdsOfPlus);
	}

	public void _0024xZD(out List<int> _1)
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dcBase._0024SDE();
		_1 = new List<int>();
		_1.AddRange(peakArenaPlayerInfo.SelectedSelfBoxCharInfosOfOldWorld);
	}

	public bool _0024XZD(int _1, bool _1, int _1, out int _1)
	{
		IStaticActor staticActor = _0024YZD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024omd(_1, _1, out _1))
		{
			return false;
		}
		return staticActor._0024pmd(_1, _1, out _1);
	}

	public bool _0024yZD(int _1, bool _1, int _1, out int _1)
	{
		IStaticActor staticActor = _0024YZD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024Mmd(_1, _1, out _1))
		{
			return false;
		}
		return staticActor._0024Nmd(_1, _1, out _1);
	}

	public IStaticActor _0024YZD(int _1)
	{
		if (m_charId2Actors.TryGetValue(_1, out var value))
		{
			return value;
		}
		CharInstanceInfo charInstanceInfo = _0024Iec(_1);
		if (charInstanceInfo == null)
		{
			return null;
		}
		value = StaticActor.Builder._0024PoB(charInstanceInfo, (CharacterInfo characterInfo) =>
		{
			if (characterInfo != null)
			{
				m_dcBase._0024JeE(characterInfo.CharId, characterInfo.SelectedActiveSkillIds, characterInfo.SelectedPassiveSkillIds);
				m_dcBase._0024keE(characterInfo.CharId, characterInfo.SelectedActiveSkillIds, characterInfo.SelectedPassiveSkillIds);
			}
		}, StaticActorSourceFromType.PeakArenaPublicBox);
		if (value != null)
		{
			m_charId2Actors.Add(_1, value);
		}
		return value;
	}

	public bool _0024zZD(int _1, out int _1)
	{
		_1 = 0;
		if (_1 != 22 && _1 != 60 && _1 != 75)
		{
			return true;
		}
		PeakArenaPlayerInfo peakArenaPlayerInfo = _0024AFD();
		EquipSeparatorType equipSeparatorType = EquipSeparatorType.EquipSeparatorType_Unknow;
		if (_1 == 75)
		{
			ConfigDataEquipSeparatorTypeInfo pVPOldWorldConst = ConfigDataEquipSeparatorTypeInfo.PVPOldWorldConst;
			if (pVPOldWorldConst == null)
			{
				_0024HQB("CheckPeakArenaPlayerBox: PVPOldWorldConst is null");
				_1 = 3101;
				return false;
			}
			equipSeparatorType = pVPOldWorldConst.ESType;
			if (!m_compEquipSeparatorBase._0024isD(equipSeparatorType))
			{
				_1 = 14621;
				return false;
			}
		}
		int num = m_seasonId;
		if (num < 0)
		{
			num = PeakArenaHelper._0024CJb(m_compBasicBase._0024NTd());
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
						if (m_compEquipSeparatorBase._0024GsD(equipSeparatorType, supportCharId) != null)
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
		if (!PeakArenaSetupHelper._0024Uwc(enumerable, enumerable2, out _1))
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
				_0024HQB("CheckPeakArenaPlayerBox: ConfigDataPeakArenaOldWorldSeasonInfo is null for seasonId:{0}", num);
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
				if (m_compEquipSeparatorBase._0024GsD(equipSeparatorType, item) == null)
				{
					_1 = 3200;
					return false;
				}
			}
		}
		return true;
	}

	public void _0024ZZD()
	{
		m_dcBase._0024EeE();
	}

	public bool _0024aae(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			_1 = m_compBasicBase._0024ojD();
		}
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _0024UYd(_1);
		if (peakArenaPlayOffMatchupInfo == null)
		{
			return false;
		}
		if (peakArenaPlayOffMatchupInfo.WinnerId._0024FJb())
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
		return text._0024gJb();
	}

	public virtual PeakArenaPlayOffMatchupInfo _0024UYd(string _1)
	{
		return null;
	}

	public void _0024Aae(ulong _1)
	{
		m_liveRoomId = _1;
	}

	public ulong _0024bae()
	{
		return m_liveRoomId;
	}

	public int _0024Bae(int _1)
	{
		if (m_seasonId == _1)
		{
			return _0024AFD()?.Score ?? 0;
		}
		PeakArenaSeasonInfo peakArenaSeasonInfo = _0024bFD();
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

	public int _0024cae(int _1)
	{
		if (m_seasonId == _1)
		{
			return _0024AFD()?.Grade ?? 0;
		}
		PeakArenaSeasonInfo peakArenaSeasonInfo = _0024bFD();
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

	public bool _0024Cae(int _1, out int _1)
	{
		if (m_compBagBase._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeCountPerPurchase);
		int num = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeMaxPurchaseCount) * configDataConfigableConstInt;
		if (m_dcBase._0024TDE().BetInfo.TodayBuyJettonNums + _1 > num)
		{
			_1 = 8961;
			return false;
		}
		if (!PeakArenaHelper._0024MJb(m_compBasicBase._0024NTd()))
		{
			_1 = 8962;
			return false;
		}
		int num2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeItemToGold) * _1;
		if (!m_compBagBase._0024WhD(ItemType.ItemType_Currency, 1, num2))
		{
			_1 = 2007;
			return false;
		}
		_1 = 0;
		return true;
	}

	public virtual bool _0024vYd(int _1, string _1, int _1, out int _1)
	{
		if (_1 <= 0)
		{
			_1 = 8957;
			return false;
		}
		PeakArenaSeasonInfo peakArenaSeasonInfo = _0024bFD();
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
		DateTime dateTime = m_compBasicBase._0024NTd();
		int num2 = PeakArenaHelper._0024lJb(_1);
		if (!PeakArenaHelper._0024mJb(dateTime, num2))
		{
			_1 = 8954;
			return false;
		}
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeItemId);
		if (!m_compBagBase._0024WhD(ItemType.ItemType_Item, configDataConfigableConstInt2, _1))
		{
			_1 = 8960;
			return false;
		}
		_1 = 0;
		return true;
	}

	public virtual void _0024VYd(int _1, int _1, string _1, int _1)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeItemId);
		m_compBagBase._0024MhD(ItemType.ItemType_Item, configDataConfigableConstInt, _1, GameFunctionType.GameFunctionType_PeakArena);
		m_dcBase._0024LeE(_1, _1, _1, _1);
	}

	public int _0024dae(int _1, string _1)
	{
		return _0024bFD().BetInfo._0024vJb(_1, _1);
	}

	public bool _0024Dae(int _1)
	{
		return _0024bFD().BetInfo.JettonRoundMaiList.IndexOf(_1) >= 0;
	}

	public void _0024eae(int _1)
	{
		m_dcBase._0024MeE(_1);
	}

	public PeakArenaInfo _0024Eae(int _1)
	{
		return m_dcBase._0024UDE(_1);
	}

	public IEnumerable<PeakArenaInfo> _0024fae()
	{
		return m_dcBase._0024uDE();
	}

	public bool _0024Fae(int _1, out int _1)
	{
		IEnumerable<PeakArenaInfo> source = m_dcBase._0024uDE();
		if ((_1 < 0 && _1 != -1) || _1 >= source.Count())
		{
			_1 = 8963;
			return false;
		}
		m_dcBase._0024wDE(_1);
		if (_1 == -1)
		{
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.PeakArenaFlagClear, 2));
		}
		else
		{
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.PeakArenaFlagSet, 2));
		}
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.PeakArenaIndexUpdate, _1));
		_1 = 0;
		return true;
	}

	public int _0024gae()
	{
		return m_dcBase._0024WDE();
	}

	public PeakArenaInfo _0024Gae()
	{
		List<PeakArenaInfo> list = m_dcBase._0024uDE().ToList();
		int num = m_dcBase._0024WDE();
		if (num < 0 || num >= list.Count)
		{
			return null;
		}
		return list.get_Item(num);
	}

	public int _0024XxD()
	{
		PeakArenaSeasonInfo peakArenaSeasonInfo = _0024bFD();
		if (peakArenaSeasonInfo == null)
		{
			return 0;
		}
		return peakArenaSeasonInfo.HistoricalScoreInfos.Values.Max() / 100000;
	}

	public int _0024yxD()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaProtectItemId);
		return m_compBagBase._0024jhD<BagItem>(ItemType.ItemType_Item, configDataConfigableConstInt)?.m_count ?? 0;
	}

	public bool _0024YxD(int _1, out int _1)
	{
		_1 = 0;
		if (_1 == 22 || _1 == 60 || _1 == 75)
		{
			if (_0024yxD() < 1)
			{
				_1 = 3002;
				return false;
			}
			if (_0024DXD() <= 0)
			{
				_1 = 8967;
				return false;
			}
			PeakArenaPlayerInfo peakArenaPlayerInfo = _0024AFD();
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

	public bool _0024iec(out int _1)
	{
		if (_0024EXD() == null)
		{
			_1 = 6906;
			return false;
		}
		if (_0024BXD() < 1)
		{
			_1 = 3002;
			return false;
		}
		PeakArenaPlayerInfo peakArenaPlayerInfo = _0024AFD();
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

	public virtual void _0024zxD()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaProtectItemId);
		m_compBagBase._0024MhD(ItemType.ItemType_Item, configDataConfigableConstInt, 1, GameFunctionType.GameFunctionType_PeakArena);
	}

	public void _0024ZxD()
	{
		int num = _0024BXD();
		if (num > 0)
		{
			_0024cXD(num - 1);
		}
	}

	public bool _0024aXD()
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dcBase._0024SDE();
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

	public void _0024AXD(int _1)
	{
		m_dcBase._0024oeE(_1);
	}

	public int _0024bXD()
	{
		return m_dcBase._0024NeE();
	}

	public int _0024BXD()
	{
		return m_dcBase._0024OeE();
	}

	public void _0024cXD(int _1)
	{
		m_dcBase._0024peE(_1);
	}

	public int _0024CXD()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaProtectItemMaxUseCount);
	}

	public int _0024dXD()
	{
		return _0024bFD()?.ProtectItemUseCount ?? 0;
	}

	public int _0024DXD()
	{
		return _0024CXD() - _0024dXD();
	}

	public bool _0024eXD(ulong _1)
	{
		return ((_1 >> 49) & 0x3FFF) != 0;
	}

	public ConfigDataPeakArenaProtectStarActivityInfo _0024EXD()
	{
		if (_0024OZD() <= 0)
		{
			return null;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024UYD(OperationalActivityType.OperationalActivityType_PeakArenaProtectStar, ActivtyOpenLimitFlag.InOperation);
		if (iLBOperationalActivityBase == null)
		{
			return null;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(iLBOperationalActivityBase._0024pIe());
		if (configDataOperationalActivityInfo == null)
		{
			return null;
		}
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dcBase._0024SDE();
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

	protected virtual void _0024fke(CharacterInfo _1)
	{
		if (_1 != null)
		{
			m_dcBase._0024JeE(_1.CharId, _1.SelectedActiveSkillIds, _1.SelectedPassiveSkillIds);
			m_dcBase._0024keE(_1.CharId, _1.SelectedActiveSkillIds, _1.SelectedPassiveSkillIds);
		}
	}

	protected CharInstanceInfo _0024Iec(int _1)
	{
		return _0024AFD().PublicBoxCharInfos.FirstOrDefault((PeakArenaSelectedPublicBoxCharacterInfo peakArenaSelectedPublicBoxCharacterInfo) => peakArenaSelectedPublicBoxCharacterInfo.CharInstance.m_charId == _1)?.CharInstance;
	}

	private void _0024jec()
	{
		m_dcBase._0024DeE(0);
		m_dcBase._0024TDE()?.BetInfo?._0024TJb();
		_0024Jec();
	}

	protected void _0024Jec()
	{
		int num = _0024EXD()?.ProtectCountDaily ?? 0;
		_0024cXD(num);
		_0024gQB("GamePlayerCompPeakArenaBase.UpdateProtectStarActivityCount count: {0}", num);
	}

	protected virtual void _0024uYd()
	{
		_0024ZZD();
	}

	protected void _0024kec(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_PeakArenaProtectStar)
		{
			_0024Jec();
		}
	}

	protected void _0024Kec(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_PeakArenaProtectStar)
		{
			_0024Jec();
		}
	}

	protected void _0024lec(int _1)
	{
		m_compMissionBase._0024Whe(MissionType.MissionType_PeakArenaPlus);
		ConfigDataPeakArenaPlusSeasonInfo configDataPeakArenaPlusSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaPlusSeasonInfo(_1);
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(_1);
		if (configDataPeakArenaSeasonInfo == null || configDataPeakArenaPlusSeasonInfo == null || configDataPeakArenaPlusSeasonInfo.PlusTaskIds.Count == 0 || !configDataPeakArenaSeasonInfo.PlusModeIsOpen)
		{
			return;
		}
		foreach (int plusTaskId in configDataPeakArenaPlusSeasonInfo.PlusTaskIds)
		{
			if (!m_compMissionBase._0024TXD(plusTaskId, out var _, out var _3, _1: false) && _3 != 4601)
			{
				_0024HQB("OnNewSeason:{0} mission:{1} Accept failed, err:{2}", _1, plusTaskId, _3);
			}
		}
		_0024gQB("OnNewSeason:{0} create plus tasks.", _1);
	}

	protected void _0024Lec(int _1)
	{
		m_compMissionBase._0024Whe(MissionType.MissionType_PeakArenaOldWorld);
		if (_0024mec(_1))
		{
			_0024gQB("OnNewSeasonOldWorld:{0} create old world tasks.", _1);
		}
	}

	protected bool _0024mec(int _1)
	{
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(_1);
		ConfigDataPeakArenaOldWorldSeasonInfo configDataPeakArenaOldWorldSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaOldWorldSeasonInfo(_1);
		if (configDataPeakArenaSeasonInfo == null || configDataPeakArenaOldWorldSeasonInfo == null || configDataPeakArenaOldWorldSeasonInfo.OldWorldTaskIds.Count == 0 || !configDataPeakArenaSeasonInfo.OldWorldModeIsOpen)
		{
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>(m_compMissionBase._0024LxD());
		foreach (ILBGamePlayerProcessingMissionBase item in m_compMissionBase._0024lxD(MissionType.MissionType_PeakArenaOldWorld))
		{
			hashSet.Add(item._0024SHe());
		}
		foreach (int oldWorldTaskId in configDataPeakArenaOldWorldSeasonInfo.OldWorldTaskIds)
		{
			if (!hashSet.Contains(oldWorldTaskId) && !m_compMissionBase._0024TXD(oldWorldTaskId, out var _, out var _3, _1: false) && _3 != 4601 && _3 != 4600)
			{
				_0024HQB("TryAcceptOldWorldSeasonTasks:{0} mission:{1} Accept failed, err:{2}", _1, oldWorldTaskId, _3);
			}
		}
		return true;
	}

	protected virtual void _0024Fke(int _1)
	{
		if (!m_isFuncOpen)
		{
			m_isFuncOpen = m_compBasicBase._0024RID(GameFunctionType.GameFunctionType_PeakArena);
			if (m_isFuncOpen)
			{
				_0024Jec();
			}
		}
	}

	public IEnumerable<BattleType> _0024Pkd()
	{
		yield return BattleType.BattleType_PeakArenaLobby;
	}

	private bool _0024gke(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024qkd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gke
		return this._0024gke(_1, out _1);
	}

	private IEnumerable<int> _0024Gke(BattleType _1)
	{
		if (_1 != BattleType.BattleType_PeakArenaLobby)
		{
			yield break;
		}
		foreach (int item in _0024YYd())
		{
			yield return item;
		}
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Qkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Gke
		return this._0024Gke(_1);
	}

	protected virtual List<int> _0024YYd()
	{
		return new List<int>();
	}

	private BattleBase _0024hke(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4CTriditionalStyle(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024rkd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hke
		return this._0024hke(_1, _1);
	}

	private void _0024Hke(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024Rkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Hke
		this._0024Hke(_1);
	}

	private void _0024ike(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024skd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ike
		this._0024ike(_1, out _1);
	}

	private BattleCamp _0024Ike(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Skd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ike
		return this._0024Ike(_1);
	}

	private bool _0024jke(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024tkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jke
		return this._0024jke(_1);
	}

	private bool _0024Jke(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Jke
		return this._0024Jke(_1, _1, out _1);
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024kke(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kke
		this._0024kke(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024Kke(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Kke
		this._0024Kke(_1, ref _1, ref _1, _1);
	}

	private void _0024lke(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lke
		this._0024lke(_1, _1, ref _1, ref _1);
	}

	private void _0024Lke(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Lke
		this._0024Lke(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024mke(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024wkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mke
		return this._0024mke(_1);
	}

	public void _0024Mke()
	{
		PeakArenaSeasonInfo peakArenaSeasonInfo = m_dcBase._0024TDE();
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
		foreach (IStaticActor item in m_compCharacterBase._0024QmD())
		{
			if (num <= 0)
			{
				break;
			}
			list.Add(item._0024MIC());
			num--;
		}
		m_dcBase._0024ReE(list);
	}

	public void _0024nke()
	{
		PeakArenaSeasonInfo peakArenaSeasonInfo = m_dcBase._0024TDE();
		if (peakArenaSeasonInfo != null)
		{
			peakArenaSeasonInfo.RankingMatch.IgnorePlayers.Clear();
			m_dcBase._0024tDE(peakArenaSeasonInfo);
		}
	}

	public void _0024Nke(int _1, int _1)
	{
		m_dcBase._0024YeE(_1, _1);
	}

	public void _0024oke()
	{
		PeakArenaSeasonInfo peakArenaSeasonInfo = m_dcBase._0024TDE();
		if (peakArenaSeasonInfo != null)
		{
			m_dcBase._0024zeE(peakArenaSeasonInfo.SeasonId);
		}
	}

	public virtual bool _0024PCe(PVPLobbyRoomUpdateState _1)
	{
		if (_1 == null)
		{
			return false;
		}
		GSPVPLobbyInfo gSPVPLobbyInfo = m_dcBase._0024NDE();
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
			if (m_compBasicBase._0024ojD() == _1.RemoveUserId)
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
			curRoomInfo._0024Jkb(_1.AddUserInfo, _1: false);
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
				if (m_compBasicBase._0024ojD() == disconnectUserId)
				{
					gSPVPLobbyInfo.CurRoomInfo = null;
					return true;
				}
			}
			curRoomInfo.DisconnectUserIds.Clear();
		}
		return true;
	}

	public bool _0024LCe()
	{
		return m_compOperationalActivityBase._0024uYD(OperationalActivityType.OperationalActivityType_PVPLobby, ActivtyOpenLimitFlag.InOperation).FirstOrDefault() != null;
	}

	public List<ConfigDataPVPLobbyBattleTeamInfo> _0024mCe()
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

	public GSPVPLobbyInfo _0024MCe()
	{
		return m_dcBase._0024NDE();
	}

	public bool _0024nCe(int _1, List<int> _1, List<int> _1, out int _1)
	{
		_1 = 0;
		if (!_0024LCe())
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
		if (!PeakArenaSetupHelper._0024Uwc(_1, _1, out _1))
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
		ConfigDataPVPLobbyBattleTeamInfo configDataPVPLobbyBattleTeamInfo = _0024mCe().Find((ConfigDataPVPLobbyBattleTeamInfo configDataPVPLobbyBattleTeamInfo2) => configDataPVPLobbyBattleTeamInfo2.ID == _1);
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
		GSPVPLobbyInfo gSPVPLobbyInfo = m_dcBase._0024NDE();
		List<int> list = m_compEquipSeparatorBase._0024hsD(ConfigDataPVPLobbySetupInfo.Default.ESType);
		foreach (int item4 in _1)
		{
			if (!list.Contains(item4))
			{
				_1 = 15613;
				return false;
			}
			if (gSPVPLobbyInfo.CurRoomInfo != null && gSPVPLobbyInfo.CurRoomInfo._0024Kkb(item4))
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
				IStaticActor staticActor = m_compCharacterBase._0024qmD(configDataCharacterReInforceInfo2.CharId);
				if (staticActor == null || !staticActor._0024ChC())
				{
					_1 = 1121;
					return false;
				}
				if (!staticActor._0024ehC().Contains(item5))
				{
					_1 = 1122;
					return false;
				}
				CareerType item = staticActor._0024eFC();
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

	protected void _0024Mec(int _1, List<int> _1, List<int> _1)
	{
		m_dcBase._0024oDE(_1, _1, _1);
	}

	public List<CharInstanceInfo> _0024NCe(PVPLobbyBattleModeType _1)
	{
		List<CharInstanceInfo> list = new List<CharInstanceInfo>();
		ConfigDataPVPLobbyBattleModeInfo configDataPVPLobbyBattleModeInfo = ConfigDataLoader.Instance.GetConfigDataPVPLobbyBattleModeInfo((int)_1);
		EquipSeparatorType eSType = ConfigDataPVPLobbySetupInfo.Default.ESType;
		GSPVPLobbyInfo gSPVPLobbyInfo = m_dcBase._0024NDE();
		List<int> list2 = null;
		list2 = ((configDataPVPLobbyBattleModeInfo.BattleTeamId <= 0) ? m_compEquipSeparatorBase._0024hsD(eSType) : gSPVPLobbyInfo._0024Pkb(configDataPVPLobbyBattleModeInfo.BattleTeamId));
		foreach (int item in list2)
		{
			IStaticActor staticActor = m_compEquipSeparatorBase._0024GsD(eSType, item);
			if (staticActor != null)
			{
				list.Add(staticActor._0024MLD());
			}
		}
		return list;
	}

	public List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024oCe(PVPLobbyBattleModeType _1)
	{
		List<PlayerTeamBattleFormationInfo.ReInforceItem> list = new List<PlayerTeamBattleFormationInfo.ReInforceItem>();
		ConfigDataPVPLobbyBattleModeInfo configDataPVPLobbyBattleModeInfo = ConfigDataLoader.Instance.GetConfigDataPVPLobbyBattleModeInfo((int)_1);
		EquipSeparatorType eSType = ConfigDataPVPLobbySetupInfo.Default.ESType;
		GSPVPLobbyInfo gSPVPLobbyInfo = m_dcBase._0024NDE();
		if (configDataPVPLobbyBattleModeInfo.BattleTeamId > 0)
		{
			foreach (int item in gSPVPLobbyInfo._0024qkb(configDataPVPLobbyBattleModeInfo.BattleTeamId))
			{
				ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(item);
				if (configDataCharacterReInforceInfo == null)
				{
					continue;
				}
				IStaticActor staticActor = m_compEquipSeparatorBase._0024GsD(eSType, configDataCharacterReInforceInfo.CharId);
				if (staticActor != null)
				{
					int value = 0;
					if (staticActor._0024EhC().TryGetValue(item, out value) && value > 0)
					{
						list.Add(new PlayerTeamBattleFormationInfo.ReInforceItem
						{
							m_charId = staticActor._0024MIC(),
							m_skinId = staticActor._0024NIC(),
							m_star = staticActor._0024BFC(),
							m_skillId = value
						});
					}
				}
			}
		}
		return list;
	}

	protected bool _0024nec(PVPLobbyRoomInitInfo _1)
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

	public void _0024OCe(PVPLobbyRoomBaseInfo _1)
	{
		m_dcBase._0024NDE().CurRoomInfo = _1;
	}

	public void _0024pCe(PVPLobbyRoomBaseInfo _1)
	{
		m_dcBase._0024NDE().CurRoomInfo = _1;
	}

	public bool _0024qCe(int _1, PVPLobbyRoomInitInfo _1, out PVPLobbyRoomBaseInfo _1, out int _1)
	{
		_1 = 0;
		_1 = null;
		if (!_0024LCe())
		{
			_1 = 15601;
			return false;
		}
		GSPVPLobbyInfo gSPVPLobbyInfo = m_dcBase._0024NDE();
		if (gSPVPLobbyInfo == null || gSPVPLobbyInfo.CurRoomInfo == null || gSPVPLobbyInfo.CurRoomInfo.RoomId != _1)
		{
			_1 = 15605;
			return false;
		}
		_1 = gSPVPLobbyInfo.CurRoomInfo;
		if (!_0024nec(_1))
		{
			_1 = -33;
			return false;
		}
		if (_1.HostUserId != m_compBasicBase._0024ojD())
		{
			_1 = 15615;
			return false;
		}
		if (!_1._0024Lkb())
		{
			_1 = 15616;
			return false;
		}
		return true;
	}

	public bool _0024QCe(int _1, List<int> _1, out PVPLobbyRoomBaseInfo _1, out int _1)
	{
		_1 = 0;
		_1 = null;
		if (!_0024LCe())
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
		GSPVPLobbyInfo gSPVPLobbyInfo = m_dcBase._0024NDE();
		if (gSPVPLobbyInfo == null || gSPVPLobbyInfo.CurRoomInfo == null || gSPVPLobbyInfo.CurRoomInfo.RoomId != _1)
		{
			_1 = 15605;
			return false;
		}
		_1 = gSPVPLobbyInfo.CurRoomInfo;
		if (_1.HostUserId != m_compBasicBase._0024ojD())
		{
			_1 = 15615;
			return false;
		}
		if (!_1._0024Lkb())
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

	public bool _0024rCe(int _1, out PVPLobbyRoomBaseInfo _1, out int _1)
	{
		_1 = 0;
		_1 = null;
		GSPVPLobbyInfo gSPVPLobbyInfo = m_dcBase._0024NDE();
		if (gSPVPLobbyInfo == null || gSPVPLobbyInfo.CurRoomInfo == null || gSPVPLobbyInfo.CurRoomInfo.RoomId != _1)
		{
			_1 = 15605;
			return false;
		}
		_1 = gSPVPLobbyInfo.CurRoomInfo;
		if (!_1.PlayerInfos.ContainsKey(m_compBasicBase._0024ojD()))
		{
			_1 = 15619;
			return false;
		}
		if (!_1._0024Lkb())
		{
			_1 = 15616;
			return false;
		}
		return true;
	}

	public bool _0024RCe(int _1, string _1, out PVPLobbyRoomBaseInfo _1, out int _1)
	{
		_1 = 0;
		_1 = null;
		if (!_0024LCe())
		{
			_1 = 15601;
			return false;
		}
		GSPVPLobbyInfo gSPVPLobbyInfo = m_dcBase._0024NDE();
		if (gSPVPLobbyInfo == null || gSPVPLobbyInfo.CurRoomInfo == null || gSPVPLobbyInfo.CurRoomInfo.RoomId != _1)
		{
			_1 = 15605;
			return false;
		}
		_1 = gSPVPLobbyInfo.CurRoomInfo;
		if (_1.HostUserId != m_compBasicBase._0024ojD())
		{
			_1 = 15615;
			return false;
		}
		if (!_1._0024Lkb())
		{
			_1 = 15616;
			return false;
		}
		if (_1 == m_compBasicBase._0024ojD())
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

	public bool _0024sCe(int _1, bool _1, out PVPLobbyRoomBaseInfo _1, out int _1)
	{
		_1 = 0;
		_1 = null;
		if (!_0024LCe())
		{
			_1 = 15601;
			return false;
		}
		GSPVPLobbyInfo gSPVPLobbyInfo = m_dcBase._0024NDE();
		if (gSPVPLobbyInfo == null || gSPVPLobbyInfo.CurRoomInfo == null || gSPVPLobbyInfo.CurRoomInfo.RoomId != _1)
		{
			_1 = 15605;
			return false;
		}
		_1 = gSPVPLobbyInfo.CurRoomInfo;
		if (!_1.PlayerInfos.ContainsKey(m_compBasicBase._0024ojD()))
		{
			_1 = 15619;
			return false;
		}
		if (!_1._0024Lkb())
		{
			_1 = 15616;
			return false;
		}
		if (_1.HostUserId == m_compBasicBase._0024ojD())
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
			if (!_0024Oke(out _1))
			{
				return false;
			}
		}
		if (_1._0024Nkb(m_compBasicBase._0024ojD()) == _1)
		{
			_1 = -33;
			return false;
		}
		if (_1)
		{
			ConfigDataPVPLobbyBattleModeInfo configDataPVPLobbyBattleModeInfo = ConfigDataLoader.Instance.GetConfigDataPVPLobbyBattleModeInfo((int)_1._0024Okb());
			if (configDataPVPLobbyBattleModeInfo == null)
			{
				_1 = 3101;
				return false;
			}
			if (configDataPVPLobbyBattleModeInfo.BattleTeamId > 0)
			{
				List<int> list = gSPVPLobbyInfo._0024Pkb(configDataPVPLobbyBattleModeInfo.BattleTeamId);
				if (list.Count <= 0)
				{
					_1 = 15603;
					return false;
				}
				foreach (int item in list)
				{
					if (_1._0024Kkb(item))
					{
						_1 = 15614;
						return false;
					}
				}
			}
			else
			{
				EquipSeparatorType eSType = ConfigDataPVPLobbySetupInfo.Default.ESType;
				List<int> list2 = m_compEquipSeparatorBase._0024hsD(eSType);
				int num = 0;
				foreach (int item2 in list2)
				{
					if (!gSPVPLobbyInfo.CurRoomInfo._0024Kkb(item2))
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

	protected virtual bool _0024Oke(out int _1)
	{
		_1 = 0;
		return true;
	}

	public bool _0024SCe(List<int> _1, List<int> _1, out int _1)
	{
		_1 = 0;
		if (!_0024LCe())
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

	public bool _0024UCe(out PVPLobbyRoomBaseInfo _1, out int _1)
	{
		_1 = 0;
		_1 = null;
		if (!_0024LCe())
		{
			_1 = 15601;
			return false;
		}
		GSPVPLobbyInfo gSPVPLobbyInfo = m_dcBase._0024NDE();
		if (gSPVPLobbyInfo == null || gSPVPLobbyInfo.CurRoomInfo == null)
		{
			_1 = 15605;
			return false;
		}
		_1 = gSPVPLobbyInfo.CurRoomInfo;
		return true;
	}

	public void _0024tCe(PVPLobbyBattleReportInfo _1)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaBattleReportMaxNums);
		byte nextPVPLobbyBattleReportIndex = GamePlayerCompArenaBase._0024rlB(m_dcBase.NextPVPLobbyBattleReportIndex, configDataConfigableConstInt);
		if (m_dcBase._0024qDE() == configDataConfigableConstInt)
		{
			m_dcBase._0024QDE(m_dcBase.NextPVPLobbyBattleReportIndex, _1);
		}
		else
		{
			m_dcBase._0024rDE(_1);
		}
		m_dcBase.NextPVPLobbyBattleReportIndex = nextPVPLobbyBattleReportIndex;
	}

	public List<PVPLobbyBattleReportInfo> _0024uCe()
	{
		return m_dcBase._0024PDE();
	}

	public int _0024TCe()
	{
		return m_dcBase.NextPVPLobbyBattleReportIndex;
	}

	protected void _0024Nec(ILBGamePlayerProcessingMissionBase _1, List<BagItem> _1)
	{
		if (_1 == null)
		{
			return;
		}
		ConfigDataMissionInfo configDataMissionInfo = _1._0024RHe();
		if (configDataMissionInfo == null || configDataMissionInfo.MissionType != MissionType.MissionType_PeakArenaAchieveTask)
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataPeakArenaAchieveInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaAchieveInfo())
		{
			ConfigDataPeakArenaAchieveInfo value = item.Value;
			if (value.RelatedMissionId != _1._0024SHe())
			{
				continue;
			}
			if (value.StartTimeDT != DateTime.MinValue)
			{
				DateTime dateTime = m_compBasicBase._0024NTd();
				if (dateTime < value.StartTimeDT || dateTime > value.EndTimeDT)
				{
					break;
				}
			}
			m_dcBase._0024XeE(value.TagId);
			break;
		}
	}

	public void _0024fXD(PeakArenaBattleDataInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		PeakArenaInfo arenaInfo = _1.ArenaInfo;
		if (arenaInfo == null)
		{
			_0024HQB("reportId:{1} ArenaInfo is null seasonId:{0}", _1.SeasonId, _1.ReportId);
			return;
		}
		if (_1.SeasonId <= 0)
		{
			_0024HQB("reportId:{1} seasonId:{0}", _1.SeasonId, _1.ReportId);
			return;
		}
		int seasonId = _1.SeasonId;
		ConfigDataPeakArenaCharStatisticSetupInfo value = ConfigDataLoader.Instance.GetAllConfigDataPeakArenaCharStatisticSetupInfo().First().Value;
		m_dcBase._0024UeE(seasonId, arenaInfo);
		bool flag = false;
		if (_1.OldGrade >= value.EliteStartDan)
		{
			flag = true;
		}
		foreach (Dictionary<PeakArenaBattleCharStatisticType, int> charData in _1.CharDatas)
		{
			int num = charData.get_Item(PeakArenaBattleCharStatisticType.CharId);
			PeakArenaCharCategoryType peakArenaCharCategoryType = (PeakArenaCharCategoryType)charData.get_Item(PeakArenaBattleCharStatisticType.Category);
			m_dcBase._0024seE(seasonId, num, peakArenaCharCategoryType, _1.IsWin, charData, flag);
		}
		m_dcBase._0024SeE(seasonId, _1.OldGrade, _1.MapId, _1.IsWin);
		foreach (Dictionary<PeakArenaBattleCharStatisticType, int> charData2 in _1.CharDatas)
		{
			int num2 = charData2.get_Item(PeakArenaBattleCharStatisticType.CharId);
			PeakArenaCharCategoryType peakArenaCharCategoryType2 = (PeakArenaCharCategoryType)charData2.get_Item(PeakArenaBattleCharStatisticType.Category);
			foreach (int eliteTaskId in value.GetEliteTaskIds(peakArenaCharCategoryType2))
			{
				_0024oec(num2, peakArenaCharCategoryType2, eliteTaskId);
			}
		}
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.PeakArenaDataShow, 1);
		objectGameEvent._0024chb(0, _1);
		m_compEventPipeBase._0024QsD(objectGameEvent);
		_0024gQB("pvp battle data process, reportId={0} isPlayOff:{1}", _1.ReportId, _1.IsPlayOff);
	}

	private void _0024oec(int _1, PeakArenaCharCategoryType _1, int _1)
	{
		PeakArenaCharacterTotalInfo peakArenaCharacterTotalInfo = m_dcBase._0024weE(_1);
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
		int num = peakArenaCharacterTotalInfo._0024Akb(configDataPeakArenaCharEliteTaskInfo.TaskType);
		for (int i = 1; i <= configDataPeakArenaCharEliteTaskInfo.TargetNum.Count; i++)
		{
			if (i > value)
			{
				if (num < configDataPeakArenaCharEliteTaskInfo.TargetNum.get_Item(i - 1))
				{
					break;
				}
				m_dcBase._0024teE(_1, _1, i, configDataPeakArenaCharEliteTaskInfo.GiveElitePoints.get_Item(i - 1));
				_0024gQB("CharEliteTaskReward charId:{0} cType:{1} taskId:{2} rewardIndex:{3} addpoint:{4}", _1, _1, _1, i, configDataPeakArenaCharEliteTaskInfo.GiveElitePoints.get_Item(i - 1));
			}
		}
	}

	public bool _0024FXD(int _1, int _1, out int _1)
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
		PeakArenaCharacterTotalInfo peakArenaCharacterTotalInfo = m_dcBase._0024weE(_1);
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

	protected void _0024Oec(int _1, int _1)
	{
		m_dcBase._0024xeE(_1, _1);
		m_compCharacterBase._0024pnD(_1, _1);
	}

	public bool _0024gXD(List<int> _1, out int _1)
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
		PeakArenaAchieveInfo peakArenaAchieveInfo = m_dcBase._0024WeE();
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

	protected void _0024pec(List<int> _1)
	{
		m_dcBase._0024yeE(_1);
	}

	public IEnumerable<PeakArenaPlayerSeasonInfo> _0024GXD()
	{
		return m_dcBase._0024veE();
	}

	public PeakArenaPlayerSeasonInfo _0024hXD(int _1)
	{
		return m_dcBase._0024ueE(_1);
	}

	public IEnumerable<PeakArenaCharacterTotalInfo> _0024HXD()
	{
		return m_dcBase._0024VeE();
	}

	public PeakArenaCharacterTotalInfo _0024iXD(int _1)
	{
		return m_dcBase._0024weE(_1);
	}

	public PeakArenaAchieveInfo _0024IXD()
	{
		return m_dcBase._0024WeE();
	}

	public int _0024pke(int _1, bool _1)
	{
		int num = 0;
		PeakArenaAchieveInfo peakArenaAchieveInfo = m_dcBase._0024WeE();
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
