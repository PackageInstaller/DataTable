using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base.PeakArena;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompPeakArenaBase(IGamePlayerCompOwner p1) : GamePlayerCompBase(p1), IGamePlayerCompPeakArenaBase, IGamePlayerComp, IGamePlayerPeakArenaBase, ICustomizedProviderForBattle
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
		m_dcBase = _0024NrB()._0024Drd();
		m_compBasicBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compGuildBase = _0024NrB()._0024aQD<IGamePlayerCompGuildBase>("Guild");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compMissionBase = _0024NrB()._0024aQD<IGamePlayerCompMissionBase>("Mission");
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compEquipSeparatorBase = _0024NrB()._0024aQD<IGamePlayerCompEquipSeparatorBase>("EquipSeparator");
		m_compBattleBase = _0024NrB()._0024aQD<GamePlayerCompBattleBase>("Battle");
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compBasicBase.EventOnWeekRefresh += () =>
		{
			_0024Bbe();
		};
		m_compBasicBase.EventOnDailyRefresh += () =>
		{
			m_dcBase._0024ufE(0);
			m_dcBase._0024kfE()?.BetInfo?._0024Zkb();
			_0024XEc();
		};
		m_compBasicBase.EventOnPlayerLevelUp += (int p1) =>
		{
			if (!m_isFuncOpen)
			{
				m_isFuncOpen = m_compBasicBase._0024TJD(GameFunctionType.GameFunctionType_PeakArena);
				if (m_isFuncOpen)
				{
					_0024XEc();
				}
			}
		};
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_PeakArenaProtectStar)
			{
				_0024XEc();
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_PeakArenaProtectStar)
			{
				_0024XEc();
			}
		};
		m_compMissionBase.EventOnMissionCompleted += (ILBGamePlayerProcessingMissionBase p1, List<BagItem> p2) =>
		{
			if (p1 != null)
			{
				ConfigDataMissionInfo configDataMissionInfo = p1._0024Gje();
				if (configDataMissionInfo != null && configDataMissionInfo.MissionType == MissionType.MissionType_PeakArenaAchieveTask)
				{
					foreach (KeyValuePair<int, ConfigDataPeakArenaAchieveInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaAchieveInfo())
					{
						ConfigDataPeakArenaAchieveInfo value = item.Value;
						if (value.RelatedMissionId == p1._0024Hje())
						{
							if (value.StartTimeDT != DateTime.MinValue)
							{
								DateTime dateTime = m_compBasicBase._0024PUd();
								if (dateTime < value.StartTimeDT || dateTime > value.EndTimeDT)
								{
									break;
								}
							}
							m_dcBase._0024oFE(value.TagId);
							break;
						}
					}
				}
			}
		};
		m_isFuncOpen = m_compBasicBase._0024TJD(GameFunctionType.GameFunctionType_PeakArena);
		m_compBattleBase._0024Kld(this);
		return true;
	}

	public override void _0024Bxd()
	{
		base._0024Bxd();
		if (m_compOperationalActivityBase != null)
		{
			m_compOperationalActivityBase.EventOnAddNewOperationActivity -= (ILBOperationalActivityBase p1) =>
			{
				if (p1._0024fke() == OperationalActivityType.OperationalActivityType_PeakArenaProtectStar)
				{
					_0024XEc();
				}
			};
			m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase p1) =>
			{
				if (p1._0024fke() == OperationalActivityType.OperationalActivityType_PeakArenaProtectStar)
				{
					_0024XEc();
				}
			};
		}
		if (m_compMissionBase != null)
		{
			m_compMissionBase.EventOnMissionCompleted -= (ILBGamePlayerProcessingMissionBase p1, List<BagItem> p2) =>
			{
				if (p1 != null)
				{
					ConfigDataMissionInfo configDataMissionInfo = p1._0024Gje();
					if (configDataMissionInfo != null && configDataMissionInfo.MissionType == MissionType.MissionType_PeakArenaAchieveTask)
					{
						foreach (KeyValuePair<int, ConfigDataPeakArenaAchieveInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaAchieveInfo())
						{
							ConfigDataPeakArenaAchieveInfo value = item.Value;
							if (value.RelatedMissionId == p1._0024Hje())
							{
								if (value.StartTimeDT != DateTime.MinValue)
								{
									DateTime dateTime = m_compBasicBase._0024PUd();
									if (dateTime < value.StartTimeDT || dateTime > value.EndTimeDT)
									{
										break;
									}
								}
								m_dcBase._0024oFE(value.TagId);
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

	public int _0024QAe()
	{
		return m_seasonId;
	}

	public PeakArenaPlayerInfo _0024CGD()
	{
		return m_dcBase._0024jfE();
	}

	public PeakArenaSeasonInfo _0024dGD()
	{
		return m_dcBase._0024kfE();
	}

	public override void _0024FVd(uint p1)
	{
		base._0024FVd(p1);
		if (m_seasonId <= 0)
		{
			return;
		}
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dcBase._0024jfE();
		if (peakArenaPlayerInfo != null)
		{
			DateTime dateTime = m_compBasicBase._0024PUd();
			if (peakArenaPlayerInfo.MatchmakingBannedTime != DateTime.MinValue && dateTime >= peakArenaPlayerInfo.MatchmakingBannedTime)
			{
				_0024uEc();
			}
			if (peakArenaPlayerInfo.GMTMatchmakingBannedTime != DateTime.MinValue && dateTime >= peakArenaPlayerInfo.GMTMatchmakingBannedTime)
			{
				_0024RAe(DateTime.MinValue);
			}
			if (peakArenaPlayerInfo.MatchmakingPunishCountTime != DateTime.MinValue && dateTime >= peakArenaPlayerInfo.MatchmakingPunishCountTime)
			{
				_0024UEc();
			}
			if (peakArenaPlayerInfo.MatchmakingPunishWatchTime != DateTime.MinValue && dateTime >= peakArenaPlayerInfo.MatchmakingPunishWatchTime)
			{
				_0024vEc();
			}
		}
	}

	private void _0024uEc()
	{
		DateTime dateTime = m_compBasicBase._0024PUd();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaPunishAggregateTimer);
		DateTime dateTime2 = dateTime.AddMinutes(configDataConfigableConstInt);
		m_dcBase._0024OfE(dateTime2);
		_0024OrB("SetMatchingUnBanned, watchTime:{0}", dateTime2);
	}

	private void _0024UEc()
	{
		m_dcBase._0024pfE();
		_0024orB("ClearMatchingPunishCount");
	}

	private void _0024vEc()
	{
		m_dcBase._0024PfE();
		_0024orB("ClearMatchingPunishWatch");
	}

	public void _0024DGD(PeakArenaBattleReportInfo p1)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaBattleReportMaxNums);
		byte nextBattleReportIndex = GamePlayerCompArenaBase._0024ZLB(m_dcBase.NextBattleReportIndex, configDataConfigableConstInt);
		p1.HandledResult = true;
		if (m_dcBase._0024rfE() == configDataConfigableConstInt)
		{
			m_dcBase._0024sfE(m_dcBase.NextBattleReportIndex, p1);
		}
		else
		{
			m_dcBase._0024SfE(p1);
		}
		m_dcBase.NextBattleReportIndex = nextBattleReportIndex;
	}

	public List<PeakArenaBattleReportInfo> _0024SAe()
	{
		return m_dcBase._0024UfE();
	}

	public int _0024sAe()
	{
		return m_dcBase.NextBattleReportIndex;
	}

	public bool _0024tAe(ulong p1, int p2, out int p3)
	{
		if (m_dcBase._0024QfE(p1) == null)
		{
			p3 = 4511;
			return false;
		}
		if (p2 == 0 && !m_compGuildBase._0024szD())
		{
			p3 = 6105;
			return false;
		}
		ConfigableConstId p4 = ConfigableConstId.ConfigableConstId_ArenaShareBattleRecordTimesDaily;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p4);
		int num = m_dcBase._0024TfE();
		if (configDataConfigableConstInt <= num)
		{
			p3 = 4534;
			return false;
		}
		p3 = 0;
		return true;
	}

	public PeakArenaBattleReportInfo _0024TAe(ulong p1)
	{
		return m_dcBase._0024QfE(p1);
	}

	public void _0024uAe(ulong p1)
	{
		int num = m_dcBase._0024TfE();
		m_dcBase._0024ufE(++num);
	}

	public bool _0024UAe(out int p1)
	{
		DateTime dateTime = m_compBasicBase._0024PUd();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaExpressionIntervalTime);
		if (m_lastExpressionTime.AddMilliseconds(configDataConfigableConstInt) >= dateTime)
		{
			p1 = 3901;
			return false;
		}
		p1 = 0;
		m_lastExpressionTime = dateTime;
		return true;
	}

	public bool _0024eGD()
	{
		DateTime dateTime = m_compBasicBase._0024PUd();
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dcBase._0024jfE();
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

	public TimeSpan _0024rAe()
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dcBase._0024jfE();
		if (peakArenaPlayerInfo != null)
		{
			DateTime dateTime = ((peakArenaPlayerInfo.MatchmakingBannedTime >= peakArenaPlayerInfo.GMTMatchmakingBannedTime) ? peakArenaPlayerInfo.MatchmakingBannedTime : peakArenaPlayerInfo.GMTMatchmakingBannedTime);
			if (dateTime != DateTime.MinValue)
			{
				DateTime value = m_compBasicBase._0024PUd();
				return dateTime.Subtract(value);
			}
		}
		return TimeSpan.Zero;
	}

	public void _0024RAe(DateTime p1)
	{
		m_dcBase._0024qfE(p1);
		_0024OrB("SetGMTMatchingBannedTime, banTime:{0}", p1);
	}

	public virtual bool _0024vAe(int p1, int p2)
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dcBase._0024jfE();
		PeakArenaSeasonInfo peakArenaSeasonInfo = m_dcBase._0024kfE();
		if (peakArenaPlayerInfo == null || peakArenaSeasonInfo == null || p1 < 1 || p2 < 0)
		{
			return false;
		}
		peakArenaPlayerInfo.Grade = p1;
		peakArenaPlayerInfo.Score = p2;
		peakArenaPlayerInfo.Star = 0;
		peakArenaSeasonInfo.ReachGradeRewardAcquired.Clear();
		for (int i = 1; i <= p1; i++)
		{
			peakArenaSeasonInfo.ReachGradeRewardAcquired.Add(i);
		}
		m_dcBase._0024JfE(peakArenaSeasonInfo);
		m_dcBase._0024IfE(peakArenaPlayerInfo);
		PeakArenaInfo peakArenaInfo = _0024Gbe(peakArenaSeasonInfo.SeasonId);
		PeakArenaInfo p3 = new PeakArenaInfo
		{
			SeasonId = peakArenaSeasonInfo.SeasonId,
			Grade = peakArenaPlayerInfo.Grade,
			Score = peakArenaPlayerInfo.Score,
			Wins = (peakArenaInfo?.Wins ?? 0),
			PlayOffRank = (peakArenaInfo?.PlayOffRank ?? 0)
		};
		m_dcBase._0024mfE(p3);
		return true;
	}

	public void _0024VAe(BattleType p1, List<int> p2, List<int> p3, List<int> p4, List<int> p5)
	{
		if (p5 == null)
		{
			p5 = EnumerableEmptyRefs.EmptyListInts;
		}
		switch (p1)
		{
		case BattleType.BattleType_PeakArenaPlus:
			m_dcBase._0024wfE(p2, p5);
			break;
		case BattleType.BattleType_PeakArenaOldWorld:
			m_dcBase._0024WfE(p2);
			break;
		case BattleType.BattleType_PeakArena:
			m_dcBase._0024VfE(p2, p3, p4, p5);
			break;
		}
	}

	protected CharInstanceInfo _0024VEc(CharInstanceInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		CharInstanceInfo charInstanceInfo = p1._0024tgb();
		PeakArenaPublicBoxCharacterCustomInfo peakArenaPublicBoxCharacterCustomInfo = m_dcBase._0024bFE(p1.m_charId);
		if (peakArenaPublicBoxCharacterCustomInfo != null)
		{
			charInstanceInfo.m_selectedSkillIds.Clear();
			charInstanceInfo.m_selectedSkillIds.AddRange(peakArenaPublicBoxCharacterCustomInfo.SelectedActiveSkillIds);
			charInstanceInfo.m_selectedPassiveSkillIds.Clear();
			charInstanceInfo.m_selectedPassiveSkillIds.AddRange(peakArenaPublicBoxCharacterCustomInfo.SelectedPassiveSkillIds);
		}
		return charInstanceInfo;
	}

	public bool _0024wAe(int p1)
	{
		return m_dcBase._0024xfE(p1);
	}

	public bool _0024WAe(int p1)
	{
		return m_dcBase._0024XfE(p1);
	}

	public bool _0024xAe(int p1)
	{
		return m_dcBase._0024yfE(p1);
	}

	public bool _0024XAe(int p1)
	{
		return m_dcBase._0024YfE(p1);
	}

	public void _0024yAe(out List<int> p1, out List<int> p2, out List<int> p3, out List<int> p4)
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dcBase._0024jfE();
		p1 = new List<int>();
		p1.AddRange(peakArenaPlayerInfo.SelectedSelfBoxCharInfos);
		p2 = new List<int>();
		p2.AddRange(peakArenaPlayerInfo.SelectedPublicBoxCharInfos);
		p3 = new List<int>();
		p3.AddRange(peakArenaPlayerInfo.SelfPreparedCharInfos);
		p4 = new List<int>();
		p4.AddRange(peakArenaPlayerInfo.SelectedReInforceIds);
	}

	public void _0024YAe(out List<int> p1, out List<int> p2)
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dcBase._0024jfE();
		p1 = new List<int>();
		p1.AddRange(peakArenaPlayerInfo.SelectedSelfBoxCharInfosOfPlus);
		p2 = new List<int>();
		p2.AddRange(peakArenaPlayerInfo.SelectedReInforceIdsOfPlus);
	}

	public void _0024zAe(out List<int> p1)
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dcBase._0024jfE();
		p1 = new List<int>();
		p1.AddRange(peakArenaPlayerInfo.SelectedSelfBoxCharInfosOfOldWorld);
	}

	public bool _0024ZAe(int p1, bool p2, int p3, out int p4)
	{
		IStaticActor staticActor = _0024Abe(p1);
		if (staticActor == null)
		{
			p4 = 3200;
			return false;
		}
		if (!staticActor._0024qnd(p2, p3, out p4))
		{
			return false;
		}
		return staticActor._0024rnd(p2, p3, out p4);
	}

	public bool _0024abe(int p1, bool p2, int p3, out int p4)
	{
		IStaticActor staticActor = _0024Abe(p1);
		if (staticActor == null)
		{
			p4 = 3200;
			return false;
		}
		if (!staticActor._0024Ond(p2, p3, out p4))
		{
			return false;
		}
		return staticActor._0024Pnd(p2, p3, out p4);
	}

	public IStaticActor _0024Abe(int p1)
	{
		if (m_charId2Actors.TryGetValue(p1, out var value))
		{
			return value;
		}
		CharInstanceInfo charInstanceInfo = _0024WEc(p1);
		if (charInstanceInfo == null)
		{
			return null;
		}
		value = StaticActor.Builder._0024yOB(charInstanceInfo, (CharacterInfo characterInfo) =>
		{
			if (characterInfo != null)
			{
				m_dcBase._0024aFE(characterInfo.CharId, characterInfo.SelectedActiveSkillIds, characterInfo.SelectedPassiveSkillIds);
				m_dcBase._0024AFE(characterInfo.CharId, characterInfo.SelectedActiveSkillIds, characterInfo.SelectedPassiveSkillIds);
			}
		}, StaticActorSourceFromType.PeakArenaPublicBox);
		if (value != null)
		{
			m_charId2Actors.Add(p1, value);
		}
		return value;
	}

	public bool _0024bbe(int p1, out int p2)
	{
		p2 = 0;
		if (p1 != 22 && p1 != 60 && p1 != 75)
		{
			return true;
		}
		PeakArenaPlayerInfo peakArenaPlayerInfo = _0024CGD();
		EquipSeparatorType p3 = EquipSeparatorType.EquipSeparatorType_Unknow;
		if (p1 == 75)
		{
			ConfigDataEquipSeparatorTypeInfo pVPOldWorldConst = ConfigDataEquipSeparatorTypeInfo.PVPOldWorldConst;
			if (pVPOldWorldConst == null)
			{
				_0024qrB("CheckPeakArenaPlayerBox: PVPOldWorldConst is null");
				p2 = 3101;
				return false;
			}
			p3 = pVPOldWorldConst.ESType;
			if (!m_compEquipSeparatorBase._0024ktD(p3))
			{
				p2 = 14621;
				return false;
			}
		}
		int num = m_seasonId;
		if (num < 0)
		{
			num = PeakArenaHelper._0024Ikb(m_compBasicBase._0024PUd());
		}
		if (p1 == 22 || p1 == 75)
		{
			ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(peakArenaPlayerInfo.Grade);
			if (configDataPeakArenaDanInfo == null)
			{
				p2 = 8902;
				return false;
			}
			if (!configDataPeakArenaDanInfo.IsTeamCheck)
			{
				if (p1 == 75)
				{
					ConfigDataPeakArenaOldWorldSeasonInfo configDataPeakArenaOldWorldSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaOldWorldSeasonInfo(num);
					if (configDataPeakArenaOldWorldSeasonInfo == null)
					{
						p2 = -111;
						return false;
					}
					int num2 = 0;
					foreach (int supportCharId in configDataPeakArenaOldWorldSeasonInfo.SupportCharIds)
					{
						if (m_compEquipSeparatorBase._0024ItD(p3, supportCharId) != null)
						{
							num2++;
						}
					}
					if (num2 < 5)
					{
						p2 = 8989;
						return false;
					}
				}
				return true;
			}
		}
		IEnumerable<int> p4 = null;
		IEnumerable<int> p5 = null;
		switch (p1)
		{
		case 22:
			p4 = peakArenaPlayerInfo.SelectedSelfBoxCharInfos.Concat(peakArenaPlayerInfo.SelectedPublicBoxCharInfos).Concat(peakArenaPlayerInfo.SelfPreparedCharInfos);
			p5 = peakArenaPlayerInfo.SelectedReInforceIds;
			break;
		case 60:
			p4 = peakArenaPlayerInfo.SelectedSelfBoxCharInfosOfPlus;
			p5 = peakArenaPlayerInfo.SelectedReInforceIdsOfPlus;
			break;
		case 75:
			p4 = peakArenaPlayerInfo.SelectedSelfBoxCharInfosOfOldWorld;
			break;
		}
		if (!PeakArenaSetupHelper._0024Pxc(p4, p5, out p2))
		{
			return false;
		}
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(num);
		if (p1 == 22)
		{
			int num3 = configDataPeakArenaSeasonInfo?.MaxTeamMember ?? ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaMaxTeamMember);
			if (peakArenaPlayerInfo.SelectedSelfBoxCharInfos.Count + peakArenaPlayerInfo.SelectedPublicBoxCharInfos.Count != num3)
			{
				p2 = 8929;
				return false;
			}
			foreach (int charId in peakArenaPlayerInfo.SelectedPublicBoxCharInfos)
			{
				if (peakArenaPlayerInfo.PublicBoxCharInfos.FirstOrDefault((PeakArenaSelectedPublicBoxCharacterInfo peakArenaSelectedPublicBoxCharacterInfo) => peakArenaSelectedPublicBoxCharacterInfo.CharInstance.m_charId == charId) == null)
				{
					p2 = 8928;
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
						p2 = 3241;
						return false;
					}
					if (peakArenaPlayerInfo.SelectedSelfBoxCharInfos.Contains(configDataCharacterReInforceInfo.CharId) || peakArenaPlayerInfo.SelectedPublicBoxCharInfos.Contains(configDataCharacterReInforceInfo.CharId))
					{
						p2 = 1120;
						return false;
					}
				}
			}
		}
		if (p1 == 60)
		{
			int num3 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaPlusMaxTeamMember);
			if (configDataPeakArenaSeasonInfo != null)
			{
				num3 = configDataPeakArenaSeasonInfo.PlusMaxTeamMember;
			}
			if (num3 != peakArenaPlayerInfo.SelectedSelfBoxCharInfosOfPlus.Count)
			{
				p2 = 8972;
				return false;
			}
			if (peakArenaPlayerInfo.SelectedReInforceIdsOfPlus.Count > 0)
			{
				foreach (int selectedReInforceIdsOfPlu in peakArenaPlayerInfo.SelectedReInforceIdsOfPlus)
				{
					ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(selectedReInforceIdsOfPlu);
					if (configDataCharacterReInforceInfo2 == null)
					{
						p2 = 3241;
						return false;
					}
					if (peakArenaPlayerInfo.SelectedSelfBoxCharInfosOfPlus.Contains(configDataCharacterReInforceInfo2.CharId))
					{
						p2 = 1120;
						return false;
					}
				}
			}
		}
		if (p1 == 75)
		{
			ConfigDataPeakArenaOldWorldSeasonInfo configDataPeakArenaOldWorldSeasonInfo2 = ConfigDataLoader.Instance.GetConfigDataPeakArenaOldWorldSeasonInfo(num);
			if (configDataPeakArenaOldWorldSeasonInfo2 == null)
			{
				_0024qrB("CheckPeakArenaPlayerBox: ConfigDataPeakArenaOldWorldSeasonInfo is null for seasonId:{0}", num);
				p2 = 3101;
				return false;
			}
			int num3 = configDataPeakArenaSeasonInfo?.MaxTeamMember ?? ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaMaxTeamMember);
			if (num3 != peakArenaPlayerInfo.SelectedSelfBoxCharInfosOfOldWorld.Count)
			{
				p2 = 8986;
				return false;
			}
			foreach (int item in peakArenaPlayerInfo.SelectedSelfBoxCharInfosOfOldWorld)
			{
				if (!configDataPeakArenaOldWorldSeasonInfo2.SupportCharIds.Contains(item))
				{
					p2 = 8987;
					return false;
				}
				if (m_compEquipSeparatorBase._0024ItD(p3, item) == null)
				{
					p2 = 3200;
					return false;
				}
			}
		}
		return true;
	}

	public void _0024Bbe()
	{
		m_dcBase._0024vfE();
	}

	public bool _0024cbe(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			p1 = m_compBasicBase._0024qkD();
		}
		PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo = _0024WZd(p1);
		if (peakArenaPlayOffMatchupInfo == null)
		{
			return false;
		}
		if (peakArenaPlayOffMatchupInfo.WinnerId._0024Lkb())
		{
			return false;
		}
		bool num = peakArenaPlayOffMatchupInfo.PlayerOnLeft != null && peakArenaPlayOffMatchupInfo.PlayerOnLeft.UserId == p1;
		bool flag = peakArenaPlayOffMatchupInfo.PlayerOnRight != null && peakArenaPlayOffMatchupInfo.PlayerOnRight.UserId == p1;
		string p2 = null;
		if (num)
		{
			p2 = ((peakArenaPlayOffMatchupInfo.PlayerOnRight != null) ? peakArenaPlayOffMatchupInfo.PlayerOnRight.UserId : null);
		}
		else if (flag)
		{
			p2 = ((peakArenaPlayOffMatchupInfo.PlayerOnLeft != null) ? peakArenaPlayOffMatchupInfo.PlayerOnLeft.UserId : null);
		}
		return p2._0024mkb();
	}

	public virtual PeakArenaPlayOffMatchupInfo _0024WZd(string p1)
	{
		return null;
	}

	public void _0024Cbe(ulong p1)
	{
		m_liveRoomId = p1;
	}

	public ulong _0024dbe()
	{
		return m_liveRoomId;
	}

	public int _0024Dbe(int p1)
	{
		if (m_seasonId == p1)
		{
			return _0024CGD()?.Score ?? 0;
		}
		PeakArenaSeasonInfo peakArenaSeasonInfo = _0024dGD();
		if (peakArenaSeasonInfo == null)
		{
			return 0;
		}
		if (peakArenaSeasonInfo.HistoricalScoreInfos.TryGetValue(p1, out var value))
		{
			return value % 10000;
		}
		return 0;
	}

	public int _0024ebe(int p1)
	{
		if (m_seasonId == p1)
		{
			return _0024CGD()?.Grade ?? 0;
		}
		PeakArenaSeasonInfo peakArenaSeasonInfo = _0024dGD();
		if (peakArenaSeasonInfo == null)
		{
			return 0;
		}
		if (peakArenaSeasonInfo.HistoricalScoreInfos.TryGetValue(p1, out var value))
		{
			return value / 100000;
		}
		return 0;
	}

	public bool _0024Ebe(int p1, out int p2)
	{
		if (m_compBagBase._0024TiD())
		{
			p2 = 3001;
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeCountPerPurchase);
		int num = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeMaxPurchaseCount) * configDataConfigableConstInt;
		if (m_dcBase._0024kfE().BetInfo.TodayBuyJettonNums + p1 > num)
		{
			p2 = 8961;
			return false;
		}
		if (!PeakArenaHelper._0024Skb(m_compBasicBase._0024PUd()))
		{
			p2 = 8962;
			return false;
		}
		int p3 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeItemToGold) * p1;
		if (!m_compBagBase._0024YiD(ItemType.ItemType_Currency, 1, p3))
		{
			p2 = 2007;
			return false;
		}
		p2 = 0;
		return true;
	}

	public virtual bool _0024xZd(int p1, string p2, int p3, out int p4)
	{
		if (p3 <= 0)
		{
			p4 = 8957;
			return false;
		}
		PeakArenaSeasonInfo peakArenaSeasonInfo = _0024dGD();
		if (peakArenaSeasonInfo == null)
		{
			p4 = 8923;
			return false;
		}
		int num = 0;
		PeakArenaBetInfo betInfo = peakArenaSeasonInfo.BetInfo;
		if (m_seasonId == betInfo.SeasonId)
		{
			if (betInfo.Bets.Exists((PeakArenaMatchupBet peakArenaMatchupBet) => peakArenaMatchupBet.MatchupId == p1 && peakArenaMatchupBet.UserId != p2))
			{
				p4 = 8958;
				return false;
			}
			num = betInfo.TodayBetJettonNums;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeMaxCountPerDay);
		if (p3 + num > configDataConfigableConstInt)
		{
			p4 = 8959;
			return false;
		}
		DateTime p5 = m_compBasicBase._0024PUd();
		int p6 = PeakArenaHelper._0024rkb(p1);
		if (!PeakArenaHelper._0024skb(p5, p6))
		{
			p4 = 8954;
			return false;
		}
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeItemId);
		if (!m_compBagBase._0024YiD(ItemType.ItemType_Item, configDataConfigableConstInt2, p3))
		{
			p4 = 8960;
			return false;
		}
		p4 = 0;
		return true;
	}

	public virtual void _0024XZd(int p1, int p2, string p3, int p4)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaStakeItemId);
		m_compBagBase._0024OiD(ItemType.ItemType_Item, configDataConfigableConstInt, p4, GameFunctionType.GameFunctionType_PeakArena);
		m_dcBase._0024cFE(p1, p2, p3, p4);
	}

	public int _0024fbe(int p1, string p2)
	{
		return _0024dGD().BetInfo._0024bKb(p1, p2);
	}

	public bool _0024Fbe(int p1)
	{
		return _0024dGD().BetInfo.JettonRoundMaiList.IndexOf(p1) >= 0;
	}

	public void _0024gbe(int p1)
	{
		m_dcBase._0024dFE(p1);
	}

	public PeakArenaInfo _0024Gbe(int p1)
	{
		return m_dcBase._0024lfE(p1);
	}

	public IEnumerable<PeakArenaInfo> _0024hbe()
	{
		return m_dcBase._0024KfE();
	}

	public bool _0024Hbe(int p1, out int p2)
	{
		IEnumerable<PeakArenaInfo> source = m_dcBase._0024KfE();
		if ((p1 < 0 && p1 != -1) || p1 >= source.Count())
		{
			p2 = 8963;
			return false;
		}
		m_dcBase._0024MfE(p1);
		if (p1 == -1)
		{
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.PeakArenaFlagClear, 2));
		}
		else
		{
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.PeakArenaFlagSet, 2));
		}
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.PeakArenaIndexUpdate, p1));
		p2 = 0;
		return true;
	}

	public int _0024ibe()
	{
		return m_dcBase._0024nfE();
	}

	public PeakArenaInfo _0024Ibe()
	{
		List<PeakArenaInfo> list = m_dcBase._0024KfE().ToList();
		int num = m_dcBase._0024nfE();
		if (num < 0 || num >= list.Count)
		{
			return null;
		}
		return list.get_Item(num);
	}

	public int _0024ZyD()
	{
		PeakArenaSeasonInfo peakArenaSeasonInfo = _0024dGD();
		if (peakArenaSeasonInfo == null)
		{
			return 0;
		}
		return peakArenaSeasonInfo.HistoricalScoreInfos.Values.Max() / 100000;
	}

	public int _0024aYD()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaProtectItemId);
		return m_compBagBase._0024liD<BagItem>(ItemType.ItemType_Item, configDataConfigableConstInt)?.m_count ?? 0;
	}

	public bool _0024AYD(int p1, out int p2)
	{
		p2 = 0;
		if (p1 == 22 || p1 == 60 || p1 == 75)
		{
			if (_0024aYD() < 1)
			{
				p2 = 3002;
				return false;
			}
			if (_0024FYD() <= 0)
			{
				p2 = 8967;
				return false;
			}
			PeakArenaPlayerInfo peakArenaPlayerInfo = _0024CGD();
			if (peakArenaPlayerInfo != null)
			{
				ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(peakArenaPlayerInfo.Grade);
				if (configDataPeakArenaDanInfo != null && !configDataPeakArenaDanInfo.CanUseProtectItem)
				{
					p2 = 8968;
					return false;
				}
			}
		}
		return true;
	}

	public bool _0024wEc(out int p1)
	{
		if (_0024GYD() == null)
		{
			p1 = 6906;
			return false;
		}
		if (_0024DYD() < 1)
		{
			p1 = 3002;
			return false;
		}
		PeakArenaPlayerInfo peakArenaPlayerInfo = _0024CGD();
		if (peakArenaPlayerInfo != null)
		{
			ConfigDataPeakArenaDanInfo configDataPeakArenaDanInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(peakArenaPlayerInfo.Grade);
			if (configDataPeakArenaDanInfo != null && !configDataPeakArenaDanInfo.CanUseProtectItem)
			{
				p1 = 8968;
				return false;
			}
		}
		p1 = 0;
		return true;
	}

	public virtual void _0024bYD()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaProtectItemId);
		m_compBagBase._0024OiD(ItemType.ItemType_Item, configDataConfigableConstInt, 1, GameFunctionType.GameFunctionType_PeakArena);
	}

	public void _0024BYD()
	{
		int num = _0024DYD();
		if (num > 0)
		{
			_0024eYD(num - 1);
		}
	}

	public bool _0024cYD()
	{
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dcBase._0024jfE();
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

	public void _0024CYD(int p1)
	{
		m_dcBase._0024EFE(p1);
	}

	public int _0024dYD()
	{
		return m_dcBase._0024eFE();
	}

	public int _0024DYD()
	{
		return m_dcBase._0024fFE();
	}

	public void _0024eYD(int p1)
	{
		m_dcBase._0024FFE(p1);
	}

	public int _0024EYD()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaProtectItemMaxUseCount);
	}

	public int _0024fYD()
	{
		return _0024dGD()?.ProtectItemUseCount ?? 0;
	}

	public int _0024FYD()
	{
		return _0024EYD() - _0024fYD();
	}

	public bool _0024gYD(ulong p1)
	{
		return ((p1 >> 49) & 0x3FFF) != 0;
	}

	public ConfigDataPeakArenaProtectStarActivityInfo _0024GYD()
	{
		if (_0024QAe() <= 0)
		{
			return null;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024WZD(OperationalActivityType.OperationalActivityType_PeakArenaProtectStar, ActivtyOpenLimitFlag.InOperation);
		if (iLBOperationalActivityBase == null)
		{
			return null;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(iLBOperationalActivityBase._0024eke());
		if (configDataOperationalActivityInfo == null)
		{
			return null;
		}
		PeakArenaPlayerInfo peakArenaPlayerInfo = m_dcBase._0024jfE();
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

	protected virtual void _0024ule(CharacterInfo p1)
	{
		if (p1 != null)
		{
			m_dcBase._0024aFE(p1.CharId, p1.SelectedActiveSkillIds, p1.SelectedPassiveSkillIds);
			m_dcBase._0024AFE(p1.CharId, p1.SelectedActiveSkillIds, p1.SelectedPassiveSkillIds);
		}
	}

	protected CharInstanceInfo _0024WEc(int p1)
	{
		return _0024CGD().PublicBoxCharInfos.FirstOrDefault((PeakArenaSelectedPublicBoxCharacterInfo peakArenaSelectedPublicBoxCharacterInfo) => peakArenaSelectedPublicBoxCharacterInfo.CharInstance.m_charId == p1)?.CharInstance;
	}

	private void _0024xEc()
	{
		m_dcBase._0024ufE(0);
		m_dcBase._0024kfE()?.BetInfo?._0024Zkb();
		_0024XEc();
	}

	protected void _0024XEc()
	{
		int num = _0024GYD()?.ProtectCountDaily ?? 0;
		_0024eYD(num);
		_0024OrB("GamePlayerCompPeakArenaBase.UpdateProtectStarActivityCount count: {0}", num);
	}

	protected virtual void _0024wZd()
	{
		_0024Bbe();
	}

	protected void _0024yEc(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_PeakArenaProtectStar)
		{
			_0024XEc();
		}
	}

	protected void _0024YEc(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_PeakArenaProtectStar)
		{
			_0024XEc();
		}
	}

	protected void _0024zEc(int p1)
	{
		m_compMissionBase._0024LIe(MissionType.MissionType_PeakArenaPlus);
		ConfigDataPeakArenaPlusSeasonInfo configDataPeakArenaPlusSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaPlusSeasonInfo(p1);
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(p1);
		if (configDataPeakArenaSeasonInfo == null || configDataPeakArenaPlusSeasonInfo == null || configDataPeakArenaPlusSeasonInfo.PlusTaskIds.Count == 0 || !configDataPeakArenaSeasonInfo.PlusModeIsOpen)
		{
			return;
		}
		foreach (int plusTaskId in configDataPeakArenaPlusSeasonInfo.PlusTaskIds)
		{
			if (!m_compMissionBase._0024VYD(plusTaskId, out var _, out var p3, p4: false) && p3 != 4601)
			{
				_0024qrB("OnNewSeason:{0} mission:{1} Accept failed, err:{2}", p1, plusTaskId, p3);
			}
		}
		_0024OrB("OnNewSeason:{0} create plus tasks.", p1);
	}

	protected void _0024ZEc(int p1)
	{
		m_compMissionBase._0024LIe(MissionType.MissionType_PeakArenaOldWorld);
		if (_0024afc(p1))
		{
			_0024OrB("OnNewSeasonOldWorld:{0} create old world tasks.", p1);
		}
	}

	protected bool _0024afc(int p1)
	{
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(p1);
		ConfigDataPeakArenaOldWorldSeasonInfo configDataPeakArenaOldWorldSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaOldWorldSeasonInfo(p1);
		if (configDataPeakArenaSeasonInfo == null || configDataPeakArenaOldWorldSeasonInfo == null || configDataPeakArenaOldWorldSeasonInfo.OldWorldTaskIds.Count == 0 || !configDataPeakArenaSeasonInfo.OldWorldModeIsOpen)
		{
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>(m_compMissionBase._0024NyD());
		foreach (ILBGamePlayerProcessingMissionBase item in m_compMissionBase._0024nyD(MissionType.MissionType_PeakArenaOldWorld))
		{
			hashSet.Add(item._0024Hje());
		}
		foreach (int oldWorldTaskId in configDataPeakArenaOldWorldSeasonInfo.OldWorldTaskIds)
		{
			if (!hashSet.Contains(oldWorldTaskId) && !m_compMissionBase._0024VYD(oldWorldTaskId, out var _, out var p3, p4: false) && p3 != 4601 && p3 != 4600)
			{
				_0024qrB("TryAcceptOldWorldSeasonTasks:{0} mission:{1} Accept failed, err:{2}", p1, oldWorldTaskId, p3);
			}
		}
		return true;
	}

	protected virtual void _0024Ule(int p1)
	{
		if (!m_isFuncOpen)
		{
			m_isFuncOpen = m_compBasicBase._0024TJD(GameFunctionType.GameFunctionType_PeakArena);
			if (m_isFuncOpen)
			{
				_0024XEc();
			}
		}
	}

	public IEnumerable<BattleType> _0024Rld()
	{
		yield return BattleType.BattleType_PeakArenaLobby;
	}

	private bool _0024vle(BattleType p1, out int p2)
	{
		p2 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024sld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vle
		return this._0024vle(p1, out p2);
	}

	private IEnumerable<int> _0024Vle(BattleType p1)
	{
		if (p1 != BattleType.BattleType_PeakArenaLobby)
		{
			yield break;
		}
		foreach (int item in _0024AaD())
		{
			yield return item;
		}
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Sld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Vle
		return this._0024Vle(p1);
	}

	protected virtual List<int> _0024AaD()
	{
		return new List<int>();
	}

	private BattleBase _0024wle(BattleType p1, IPropertiesCalculaterPool p2)
	{
		return new Battle4CTriditionalStyle(p2);
	}

	BattleBase ICustomizedProviderForBattle._0024tld(BattleType p1, IPropertiesCalculaterPool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wle
		return this._0024wle(p1, p2);
	}

	private void _0024Wle(BattleType p1)
	{
	}

	void ICustomizedProviderForBattle._0024Tld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Wle
		this._0024Wle(p1);
	}

	private void _0024xle(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	void ICustomizedProviderForBattle._0024uld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xle
		this._0024xle(p1, out p2);
	}

	private BattleCamp _0024Xle(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Uld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Xle
		return this._0024Xle(p1);
	}

	private bool _0024yle(BattleType p1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024vld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yle
		return this._0024yle(p1);
	}

	private bool _0024Yle(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Yle
		return this._0024Yle(p1, p2, out p3);
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	private void _0024zle(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
	}

	void ICustomizedProviderForBattle._0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zle
		this._0024zle(p1, ref p2, ref p3, ref p4, ref p5);
	}

	private void _0024Zle(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
	}

	void ICustomizedProviderForBattle._0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Zle
		this._0024Zle(p1, ref p2, ref p3, p4);
	}

	private void _0024aLe(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
	}

	void ICustomizedProviderForBattle._0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $aLe
		this._0024aLe(p1, p2, ref p3, ref p4);
	}

	private void _0024ALe(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
	}

	void ICustomizedProviderForBattle._0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ALe
		this._0024ALe(p1, p2, ref p3, ref p4);
	}

	private IEnumerable<int> _0024bLe(BattleType p1)
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024yld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bLe
		return this._0024bLe(p1);
	}

	public void _0024BLe()
	{
		PeakArenaSeasonInfo peakArenaSeasonInfo = m_dcBase._0024kfE();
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
		foreach (IStaticActor item in m_compCharacterBase._0024SnD())
		{
			if (num <= 0)
			{
				break;
			}
			list.Add(item._0024IJC());
			num--;
		}
		m_dcBase._0024iFE(list);
	}

	public void _0024cLe()
	{
		PeakArenaSeasonInfo peakArenaSeasonInfo = m_dcBase._0024kfE();
		if (peakArenaSeasonInfo != null)
		{
			peakArenaSeasonInfo.RankingMatch.IgnorePlayers.Clear();
			m_dcBase._0024JfE(peakArenaSeasonInfo);
		}
	}

	public void _0024CLe(int p1, int p2)
	{
		m_dcBase._0024pFE(p1, p2);
	}

	public void _0024dLe()
	{
		PeakArenaSeasonInfo peakArenaSeasonInfo = m_dcBase._0024kfE();
		if (peakArenaSeasonInfo != null)
		{
			m_dcBase._0024PFE(peakArenaSeasonInfo.SeasonId);
		}
	}

	public virtual bool _0024yDe(PVPLobbyRoomUpdateState p1)
	{
		if (p1 == null)
		{
			return false;
		}
		GSPVPLobbyInfo gSPVPLobbyInfo = m_dcBase._0024efE();
		PVPLobbyRoomBaseInfo curRoomInfo = gSPVPLobbyInfo.CurRoomInfo;
		if (curRoomInfo == null)
		{
			return false;
		}
		if (curRoomInfo.RoomId != p1.RoomId || curRoomInfo.RoomSession != p1.RoomSession)
		{
			gSPVPLobbyInfo.CurRoomInfo = null;
			return true;
		}
		if (p1.RoomClosed)
		{
			gSPVPLobbyInfo.CurRoomInfo = null;
			return true;
		}
		if (!string.IsNullOrEmpty(p1.RemoveUserId))
		{
			if (m_compBasicBase._0024qkD() == p1.RemoveUserId)
			{
				gSPVPLobbyInfo.CurRoomInfo = null;
				return true;
			}
			curRoomInfo.PlayerState.Remove(p1.RemoveUserId);
			curRoomInfo.PlayerInfos.Remove(p1.RemoveUserId);
		}
		if (p1.InitInfo != null)
		{
			curRoomInfo.InitInfo = p1.InitInfo;
		}
		if (p1.PlayerState != null)
		{
			foreach (KeyValuePair<string, bool> item in p1.PlayerState)
			{
				curRoomInfo.PlayerState.set_Item(item.Key, item.Value);
			}
		}
		if (p1.AddUserInfo != null)
		{
			curRoomInfo._0024PKb(p1.AddUserInfo, p2: false);
		}
		if (p1.DisconnectUserIds != null)
		{
			curRoomInfo.DisconnectUserIds.Clear();
			curRoomInfo.DisconnectUserIds.AddRange(p1.DisconnectUserIds);
		}
		curRoomInfo.RoomState = p1.RoomState;
		curRoomInfo.HostUserId = p1.HostUserId;
		curRoomInfo.GameSessionId = p1.GameSessionId;
		if (curRoomInfo.RoomState != PVPLobbyRoomState.Battle && curRoomInfo.DisconnectUserIds.Count > 0)
		{
			foreach (string disconnectUserId in curRoomInfo.DisconnectUserIds)
			{
				curRoomInfo.PlayerState.Remove(disconnectUserId);
				curRoomInfo.PlayerInfos.Remove(disconnectUserId);
				if (m_compBasicBase._0024qkD() == disconnectUserId)
				{
					gSPVPLobbyInfo.CurRoomInfo = null;
					return true;
				}
			}
			curRoomInfo.DisconnectUserIds.Clear();
		}
		return true;
	}

	public bool _0024uDe()
	{
		return m_compOperationalActivityBase._0024wZD(OperationalActivityType.OperationalActivityType_PVPLobby, ActivtyOpenLimitFlag.InOperation).FirstOrDefault() != null;
	}

	public List<ConfigDataPVPLobbyBattleTeamInfo> _0024UDe()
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

	public GSPVPLobbyInfo _0024vDe()
	{
		return m_dcBase._0024efE();
	}

	public bool _0024VDe(int p1, List<int> p2, List<int> p3, out int p4)
	{
		p4 = 0;
		if (!_0024uDe())
		{
			p4 = 15601;
			return false;
		}
		if (p3 == null)
		{
			p3 = new List<int>();
		}
		if (p2 == null)
		{
			p4 = -33;
			return false;
		}
		if (!PeakArenaSetupHelper._0024Pxc(p2, p3, out p4))
		{
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item2 in p2)
		{
			hashSet.Add(item2);
		}
		if (hashSet.Count != p2.Count)
		{
			p4 = -33;
			return false;
		}
		foreach (int item3 in p3)
		{
			ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(item3);
			if (configDataCharacterReInforceInfo == null)
			{
				p4 = 3241;
				return false;
			}
			if (hashSet.Contains(configDataCharacterReInforceInfo.CharId))
			{
				p4 = 1120;
				return false;
			}
		}
		if (p3.Count > ConfigDataCharacterReInforceInfo.S_FORMATION_NUM_MAX)
		{
			p4 = 1123;
			return false;
		}
		ConfigDataPVPLobbyBattleTeamInfo configDataPVPLobbyBattleTeamInfo = _0024UDe().Find((ConfigDataPVPLobbyBattleTeamInfo configDataPVPLobbyBattleTeamInfo2) => configDataPVPLobbyBattleTeamInfo2.ID == p1);
		if (configDataPVPLobbyBattleTeamInfo == null)
		{
			p4 = 15611;
			return false;
		}
		if (configDataPVPLobbyBattleTeamInfo.MaxTeamMember != p2.Count)
		{
			p4 = 15612;
			return false;
		}
		GSPVPLobbyInfo gSPVPLobbyInfo = m_dcBase._0024efE();
		List<int> list = m_compEquipSeparatorBase._0024jtD(ConfigDataPVPLobbySetupInfo.Default.ESType);
		foreach (int item4 in p2)
		{
			if (!list.Contains(item4))
			{
				p4 = 15613;
				return false;
			}
			if (gSPVPLobbyInfo.CurRoomInfo != null && gSPVPLobbyInfo.CurRoomInfo._0024QKb(item4))
			{
				p4 = 15614;
				return false;
			}
		}
		if (p3.Count > 0)
		{
			HashSet<CareerType> hashSet2 = new HashSet<CareerType>();
			foreach (int item5 in p3)
			{
				ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(item5);
				IStaticActor staticActor = m_compCharacterBase._0024snD(configDataCharacterReInforceInfo2.CharId);
				if (staticActor == null || !staticActor._0024YHC())
				{
					p4 = 1121;
					return false;
				}
				if (!staticActor._0024aiC().Contains(item5))
				{
					p4 = 1122;
					return false;
				}
				CareerType item = staticActor._0024ZgC();
				if (hashSet2.Contains(item))
				{
					p4 = 1124;
					return false;
				}
				hashSet2.Add(item);
			}
		}
		return true;
	}

	protected void _0024Afc(int p1, List<int> p2, List<int> p3)
	{
		m_dcBase._0024EfE(p1, p2, p3);
	}

	public List<CharInstanceInfo> _0024wDe(PVPLobbyBattleModeType p1)
	{
		List<CharInstanceInfo> list = new List<CharInstanceInfo>();
		ConfigDataPVPLobbyBattleModeInfo configDataPVPLobbyBattleModeInfo = ConfigDataLoader.Instance.GetConfigDataPVPLobbyBattleModeInfo((int)p1);
		EquipSeparatorType eSType = ConfigDataPVPLobbySetupInfo.Default.ESType;
		GSPVPLobbyInfo gSPVPLobbyInfo = m_dcBase._0024efE();
		List<int> list2 = null;
		list2 = ((configDataPVPLobbyBattleModeInfo.BattleTeamId <= 0) ? m_compEquipSeparatorBase._0024jtD(eSType) : gSPVPLobbyInfo._0024VKb(configDataPVPLobbyBattleModeInfo.BattleTeamId));
		foreach (int item in list2)
		{
			IStaticActor staticActor = m_compEquipSeparatorBase._0024ItD(eSType, item);
			if (staticActor != null)
			{
				list.Add(staticActor._0024OMD());
			}
		}
		return list;
	}

	public List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024WDe(PVPLobbyBattleModeType p1)
	{
		List<PlayerTeamBattleFormationInfo.ReInforceItem> list = new List<PlayerTeamBattleFormationInfo.ReInforceItem>();
		ConfigDataPVPLobbyBattleModeInfo configDataPVPLobbyBattleModeInfo = ConfigDataLoader.Instance.GetConfigDataPVPLobbyBattleModeInfo((int)p1);
		EquipSeparatorType eSType = ConfigDataPVPLobbySetupInfo.Default.ESType;
		GSPVPLobbyInfo gSPVPLobbyInfo = m_dcBase._0024efE();
		if (configDataPVPLobbyBattleModeInfo.BattleTeamId > 0)
		{
			foreach (int item in gSPVPLobbyInfo._0024wKb(configDataPVPLobbyBattleModeInfo.BattleTeamId))
			{
				ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(item);
				if (configDataCharacterReInforceInfo == null)
				{
					continue;
				}
				IStaticActor staticActor = m_compEquipSeparatorBase._0024ItD(eSType, configDataCharacterReInforceInfo.CharId);
				if (staticActor != null)
				{
					int value = 0;
					if (staticActor._0024AiC().TryGetValue(item, out value) && value > 0)
					{
						list.Add(new PlayerTeamBattleFormationInfo.ReInforceItem
						{
							m_charId = staticActor._0024IJC(),
							m_skinId = staticActor._0024JJC(),
							m_star = staticActor._0024xgC(),
							m_skillId = value
						});
					}
				}
			}
		}
		return list;
	}

	protected bool _0024bfc(PVPLobbyRoomInitInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1.RoomName == null || p1.RoomName.Length == 0 || p1.RoomName.Length > ConfigDataPVPLobbySetupInfo.Default.RoomNameMax)
		{
			return false;
		}
		if (p1.RoomPwd == null)
		{
			return false;
		}
		if (p1.RoomPwd.Length > 0)
		{
			if (!p1.RoomPwd.All(char.IsDigit))
			{
				return false;
			}
			if (p1.RoomPwd.Length > ConfigDataPVPLobbySetupInfo.Default.RoomPwdMax)
			{
				return false;
			}
			if (p1.RoomType != PVPLobbyRoomType.Private)
			{
				return false;
			}
		}
		else if (p1.RoomType != PVPLobbyRoomType.Public)
		{
			return false;
		}
		if (p1.DanAtLeast > 0 && ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(p1.DanAtLeast) == null)
		{
			return false;
		}
		if (!ConfigDataPVPLobbySetupInfo.Default.BattleSceneIds.Contains(p1.BattleSceneId))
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
		if (p1.GameInitParams == null || p1.GameInitParams.Count != list.Count)
		{
			return false;
		}
		PVPLobbyBattleModeType pVPLobbyBattleModeType = PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPNormal;
		int num = 0;
		foreach (GameInitParamType item in list)
		{
			if (!p1.GameInitParams.ContainsKey(item))
			{
				return false;
			}
			int num2 = p1.GameInitParams.get_Item(item);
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
		if (p1.IgnoreCharIds.Count > 0)
		{
			return false;
		}
		return true;
	}

	public void _0024xDe(PVPLobbyRoomBaseInfo p1)
	{
		m_dcBase._0024efE().CurRoomInfo = p1;
	}

	public void _0024XDe(PVPLobbyRoomBaseInfo p1)
	{
		m_dcBase._0024efE().CurRoomInfo = p1;
	}

	public bool _0024YDe(int p1, PVPLobbyRoomInitInfo p2, out PVPLobbyRoomBaseInfo p3, out int p4)
	{
		p4 = 0;
		p3 = null;
		if (!_0024uDe())
		{
			p4 = 15601;
			return false;
		}
		GSPVPLobbyInfo gSPVPLobbyInfo = m_dcBase._0024efE();
		if (gSPVPLobbyInfo == null || gSPVPLobbyInfo.CurRoomInfo == null || gSPVPLobbyInfo.CurRoomInfo.RoomId != p1)
		{
			p4 = 15605;
			return false;
		}
		p3 = gSPVPLobbyInfo.CurRoomInfo;
		if (!_0024bfc(p2))
		{
			p4 = -33;
			return false;
		}
		if (p3.HostUserId != m_compBasicBase._0024qkD())
		{
			p4 = 15615;
			return false;
		}
		if (!p3._0024RKb())
		{
			p4 = 15616;
			return false;
		}
		return true;
	}

	public bool _0024zDe(int p1, List<int> p2, out PVPLobbyRoomBaseInfo p3, out int p4)
	{
		p4 = 0;
		p3 = null;
		if (!_0024uDe())
		{
			p4 = 15601;
			return false;
		}
		if (p2 == null)
		{
			p2 = new List<int>();
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in p2)
		{
			hashSet.Add(item);
		}
		if (hashSet.Count != p2.Count)
		{
			p4 = -33;
			return false;
		}
		GSPVPLobbyInfo gSPVPLobbyInfo = m_dcBase._0024efE();
		if (gSPVPLobbyInfo == null || gSPVPLobbyInfo.CurRoomInfo == null || gSPVPLobbyInfo.CurRoomInfo.RoomId != p1)
		{
			p4 = 15605;
			return false;
		}
		p3 = gSPVPLobbyInfo.CurRoomInfo;
		if (p3.HostUserId != m_compBasicBase._0024qkD())
		{
			p4 = 15615;
			return false;
		}
		if (!p3._0024RKb())
		{
			p4 = 15616;
			return false;
		}
		if (p2 != null && p2.Count > ConfigDataPVPLobbySetupInfo.Default.IgnoreCharMax)
		{
			p4 = 15617;
			return false;
		}
		foreach (int item2 in p2)
		{
			if (ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(item2) == null)
			{
				p4 = -33;
				return false;
			}
		}
		return true;
	}

	public bool _0024ZDe(int p1, out PVPLobbyRoomBaseInfo p2, out int p3)
	{
		p3 = 0;
		p2 = null;
		GSPVPLobbyInfo gSPVPLobbyInfo = m_dcBase._0024efE();
		if (gSPVPLobbyInfo == null || gSPVPLobbyInfo.CurRoomInfo == null || gSPVPLobbyInfo.CurRoomInfo.RoomId != p1)
		{
			p3 = 15605;
			return false;
		}
		p2 = gSPVPLobbyInfo.CurRoomInfo;
		if (!p2.PlayerInfos.ContainsKey(m_compBasicBase._0024qkD()))
		{
			p3 = 15619;
			return false;
		}
		if (!p2._0024RKb())
		{
			p3 = 15616;
			return false;
		}
		return true;
	}

	public bool _0024aee(int p1, string p2, out PVPLobbyRoomBaseInfo p3, out int p4)
	{
		p4 = 0;
		p3 = null;
		if (!_0024uDe())
		{
			p4 = 15601;
			return false;
		}
		GSPVPLobbyInfo gSPVPLobbyInfo = m_dcBase._0024efE();
		if (gSPVPLobbyInfo == null || gSPVPLobbyInfo.CurRoomInfo == null || gSPVPLobbyInfo.CurRoomInfo.RoomId != p1)
		{
			p4 = 15605;
			return false;
		}
		p3 = gSPVPLobbyInfo.CurRoomInfo;
		if (p3.HostUserId != m_compBasicBase._0024qkD())
		{
			p4 = 15615;
			return false;
		}
		if (!p3._0024RKb())
		{
			p4 = 15616;
			return false;
		}
		if (p2 == m_compBasicBase._0024qkD())
		{
			p4 = 15620;
			return false;
		}
		if (!p3.PlayerInfos.ContainsKey(p2))
		{
			p4 = 15619;
			return false;
		}
		return true;
	}

	public bool _0024Aee(int p1, bool p2, out PVPLobbyRoomBaseInfo p3, out int p4)
	{
		p4 = 0;
		p3 = null;
		if (!_0024uDe())
		{
			p4 = 15601;
			return false;
		}
		GSPVPLobbyInfo gSPVPLobbyInfo = m_dcBase._0024efE();
		if (gSPVPLobbyInfo == null || gSPVPLobbyInfo.CurRoomInfo == null || gSPVPLobbyInfo.CurRoomInfo.RoomId != p1)
		{
			p4 = 15605;
			return false;
		}
		p3 = gSPVPLobbyInfo.CurRoomInfo;
		if (!p3.PlayerInfos.ContainsKey(m_compBasicBase._0024qkD()))
		{
			p4 = 15619;
			return false;
		}
		if (!p3._0024RKb())
		{
			p4 = 15616;
			return false;
		}
		if (p3.HostUserId == m_compBasicBase._0024qkD())
		{
			if (!p2)
			{
				p4 = 15623;
				return false;
			}
			if (p3.RoomState != PVPLobbyRoomState.CanBattle)
			{
				p4 = 15621;
				return false;
			}
			if (!_0024DLe(out p4))
			{
				return false;
			}
		}
		if (p3._0024TKb(m_compBasicBase._0024qkD()) == p2)
		{
			p4 = -33;
			return false;
		}
		if (p2)
		{
			ConfigDataPVPLobbyBattleModeInfo configDataPVPLobbyBattleModeInfo = ConfigDataLoader.Instance.GetConfigDataPVPLobbyBattleModeInfo((int)p3._0024UKb());
			if (configDataPVPLobbyBattleModeInfo == null)
			{
				p4 = 3101;
				return false;
			}
			if (configDataPVPLobbyBattleModeInfo.BattleTeamId > 0)
			{
				List<int> list = gSPVPLobbyInfo._0024VKb(configDataPVPLobbyBattleModeInfo.BattleTeamId);
				if (list.Count <= 0)
				{
					p4 = 15603;
					return false;
				}
				foreach (int item in list)
				{
					if (p3._0024QKb(item))
					{
						p4 = 15614;
						return false;
					}
				}
			}
			else
			{
				EquipSeparatorType eSType = ConfigDataPVPLobbySetupInfo.Default.ESType;
				List<int> list2 = m_compEquipSeparatorBase._0024jtD(eSType);
				int num = 0;
				foreach (int item2 in list2)
				{
					if (!gSPVPLobbyInfo.CurRoomInfo._0024QKb(item2))
					{
						num++;
					}
				}
				int value = 0;
				p3.InitInfo.GameInitParams.TryGetValue(GameInitParamType.PVPLobby_FormationCharNum, out value);
				if (num <= 0 || num < value)
				{
					p4 = 15624;
					return false;
				}
			}
		}
		return true;
	}

	protected virtual bool _0024DLe(out int p1)
	{
		p1 = 0;
		return true;
	}

	public bool _0024bee(List<int> p1, List<int> p2, out int p3)
	{
		p3 = 0;
		if (!_0024uDe())
		{
			p3 = 15601;
			return false;
		}
		if (p1 != null && p1.Count > ConfigDataPVPLobbySetupInfo.Default.QueryRoomNum)
		{
			p3 = -33;
			return false;
		}
		if (p1.Count == 0)
		{
			if (p2 == null || p2.Count == 0)
			{
				p3 = -33;
				return false;
			}
			HashSet<PVPLobbyBattleModeType> hashSet = new HashSet<PVPLobbyBattleModeType>();
			foreach (int item in p2)
			{
				if (!Enum.TryParse<PVPLobbyBattleModeType>(item.ToString(), out var result))
				{
					p3 = -33;
					return false;
				}
				hashSet.Add(result);
			}
			if (hashSet.Count != p2.Count)
			{
				p3 = -33;
				return false;
			}
		}
		return true;
	}

	public bool _0024dee(out PVPLobbyRoomBaseInfo p1, out int p2)
	{
		p2 = 0;
		p1 = null;
		if (!_0024uDe())
		{
			p2 = 15601;
			return false;
		}
		GSPVPLobbyInfo gSPVPLobbyInfo = m_dcBase._0024efE();
		if (gSPVPLobbyInfo == null || gSPVPLobbyInfo.CurRoomInfo == null)
		{
			p2 = 15605;
			return false;
		}
		p1 = gSPVPLobbyInfo.CurRoomInfo;
		return true;
	}

	public void _0024Bee(PVPLobbyBattleReportInfo p1)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ArenaBattleReportMaxNums);
		byte nextPVPLobbyBattleReportIndex = GamePlayerCompArenaBase._0024ZLB(m_dcBase.NextPVPLobbyBattleReportIndex, configDataConfigableConstInt);
		if (m_dcBase._0024GfE() == configDataConfigableConstInt)
		{
			m_dcBase._0024hfE(m_dcBase.NextPVPLobbyBattleReportIndex, p1);
		}
		else
		{
			m_dcBase._0024HfE(p1);
		}
		m_dcBase.NextPVPLobbyBattleReportIndex = nextPVPLobbyBattleReportIndex;
	}

	public List<PVPLobbyBattleReportInfo> _0024Cee()
	{
		return m_dcBase._0024gfE();
	}

	public int _0024cee()
	{
		return m_dcBase.NextPVPLobbyBattleReportIndex;
	}

	protected void _0024Bfc(ILBGamePlayerProcessingMissionBase p1, List<BagItem> p2)
	{
		if (p1 == null)
		{
			return;
		}
		ConfigDataMissionInfo configDataMissionInfo = p1._0024Gje();
		if (configDataMissionInfo == null || configDataMissionInfo.MissionType != MissionType.MissionType_PeakArenaAchieveTask)
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataPeakArenaAchieveInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaAchieveInfo())
		{
			ConfigDataPeakArenaAchieveInfo value = item.Value;
			if (value.RelatedMissionId != p1._0024Hje())
			{
				continue;
			}
			if (value.StartTimeDT != DateTime.MinValue)
			{
				DateTime dateTime = m_compBasicBase._0024PUd();
				if (dateTime < value.StartTimeDT || dateTime > value.EndTimeDT)
				{
					break;
				}
			}
			m_dcBase._0024oFE(value.TagId);
			break;
		}
	}

	public void _0024hYD(PeakArenaBattleDataInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		PeakArenaInfo arenaInfo = p1.ArenaInfo;
		if (arenaInfo == null)
		{
			_0024qrB("reportId:{1} ArenaInfo is null seasonId:{0}", p1.SeasonId, p1.ReportId);
			return;
		}
		if (p1.SeasonId <= 0)
		{
			_0024qrB("reportId:{1} seasonId:{0}", p1.SeasonId, p1.ReportId);
			return;
		}
		int seasonId = p1.SeasonId;
		ConfigDataPeakArenaCharStatisticSetupInfo value = ConfigDataLoader.Instance.GetAllConfigDataPeakArenaCharStatisticSetupInfo().First().Value;
		m_dcBase._0024lFE(seasonId, arenaInfo);
		bool p2 = false;
		if (p1.OldGrade >= value.EliteStartDan)
		{
			p2 = true;
		}
		foreach (Dictionary<PeakArenaBattleCharStatisticType, int> charData in p1.CharDatas)
		{
			int p3 = charData.get_Item(PeakArenaBattleCharStatisticType.CharId);
			PeakArenaCharCategoryType p4 = (PeakArenaCharCategoryType)charData.get_Item(PeakArenaBattleCharStatisticType.Category);
			m_dcBase._0024IFE(seasonId, p3, p4, p1.IsWin, charData, p2);
		}
		m_dcBase._0024jFE(seasonId, p1.OldGrade, p1.MapId, p1.IsWin);
		foreach (Dictionary<PeakArenaBattleCharStatisticType, int> charData2 in p1.CharDatas)
		{
			int p5 = charData2.get_Item(PeakArenaBattleCharStatisticType.CharId);
			PeakArenaCharCategoryType peakArenaCharCategoryType = (PeakArenaCharCategoryType)charData2.get_Item(PeakArenaBattleCharStatisticType.Category);
			foreach (int eliteTaskId in value.GetEliteTaskIds(peakArenaCharCategoryType))
			{
				_0024cfc(p5, peakArenaCharCategoryType, eliteTaskId);
			}
		}
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.PeakArenaDataShow, 1);
		objectGameEvent._0024iHb(0, p1);
		m_compEventPipeBase._0024StD(objectGameEvent);
		_0024OrB("pvp battle data process, reportId={0} isPlayOff:{1}", p1.ReportId, p1.IsPlayOff);
	}

	private void _0024cfc(int p1, PeakArenaCharCategoryType p2, int p3)
	{
		PeakArenaCharacterTotalInfo peakArenaCharacterTotalInfo = m_dcBase._0024MFE(p1);
		if (peakArenaCharacterTotalInfo == null)
		{
			return;
		}
		ConfigDataPeakArenaCharEliteTaskInfo configDataPeakArenaCharEliteTaskInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaCharEliteTaskInfo(p3);
		if (configDataPeakArenaCharEliteTaskInfo == null)
		{
			return;
		}
		if (!peakArenaCharacterTotalInfo.EliteTaskRewards.TryGetValue(p3, out var value))
		{
			value = 0;
		}
		if (value >= configDataPeakArenaCharEliteTaskInfo.TargetNum.Count)
		{
			return;
		}
		int num = peakArenaCharacterTotalInfo._0024GKb(configDataPeakArenaCharEliteTaskInfo.TaskType);
		for (int i = 1; i <= configDataPeakArenaCharEliteTaskInfo.TargetNum.Count; i++)
		{
			if (i > value)
			{
				if (num < configDataPeakArenaCharEliteTaskInfo.TargetNum.get_Item(i - 1))
				{
					break;
				}
				m_dcBase._0024JFE(p1, p3, i, configDataPeakArenaCharEliteTaskInfo.GiveElitePoints.get_Item(i - 1));
				_0024OrB("CharEliteTaskReward charId:{0} cType:{1} taskId:{2} rewardIndex:{3} addpoint:{4}", p1, p2, p3, i, configDataPeakArenaCharEliteTaskInfo.GiveElitePoints.get_Item(i - 1));
			}
		}
	}

	public bool _0024HYD(int p1, int p2, out int p3)
	{
		p3 = 0;
		ConfigDataPeakArenaCharStatisticSetupInfo value = ConfigDataLoader.Instance.GetAllConfigDataPeakArenaCharStatisticSetupInfo().First().Value;
		if (value == null)
		{
			p3 = -111;
			return false;
		}
		ConfigDataPeakArenaBloodTitleInfo configDataPeakArenaBloodTitleInfo = ConfigDataLoader.Instance.GetPeakArenaBloodTitles(value.HpBloodGroupId).Find((ConfigDataPeakArenaBloodTitleInfo configDataPeakArenaBloodTitleInfo3) => configDataPeakArenaBloodTitleInfo3.ID == p2);
		if (configDataPeakArenaBloodTitleInfo == null)
		{
			p3 = -33;
			return false;
		}
		PeakArenaCharacterTotalInfo peakArenaCharacterTotalInfo = m_dcBase._0024MFE(p1);
		if (peakArenaCharacterTotalInfo == null)
		{
			p3 = 8978;
			return false;
		}
		if (peakArenaCharacterTotalInfo.UnlockBloodTitleId > 0)
		{
			ConfigDataPeakArenaBloodTitleInfo configDataPeakArenaBloodTitleInfo2 = ConfigDataLoader.Instance.GetConfigDataPeakArenaBloodTitleInfo(peakArenaCharacterTotalInfo.UnlockBloodTitleId);
			if (configDataPeakArenaBloodTitleInfo2 == null)
			{
				p3 = -111;
				return false;
			}
			if (configDataPeakArenaBloodTitleInfo.Level <= configDataPeakArenaBloodTitleInfo2.Level)
			{
				p3 = 8980;
				return false;
			}
		}
		if (configDataPeakArenaBloodTitleInfo.NeedElitePoints > peakArenaCharacterTotalInfo.ElitePoints)
		{
			p3 = 8981;
			return false;
		}
		return true;
	}

	protected void _0024Cfc(int p1, int p2)
	{
		m_dcBase._0024NFE(p1, p2);
		m_compCharacterBase._0024roD(p1, p2);
	}

	public bool _0024iYD(List<int> p1, out int p2)
	{
		p2 = 0;
		ConfigDataPeakArenaCharStatisticSetupInfo value = ConfigDataLoader.Instance.GetAllConfigDataPeakArenaCharStatisticSetupInfo().First().Value;
		if (value == null)
		{
			p2 = -111;
			return false;
		}
		if (p1 == null || p1.Count != value.TagSlotNum)
		{
			p2 = -33;
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		int num = 0;
		PeakArenaAchieveInfo peakArenaAchieveInfo = m_dcBase._0024nFE();
		foreach (int item in p1)
		{
			if (item != 0)
			{
				num++;
				if (!peakArenaAchieveInfo.UnlockAchIds.Contains(item))
				{
					p2 = 8982;
					return false;
				}
				hashSet.Add(item);
			}
		}
		if (num != hashSet.Count)
		{
			p2 = -33;
			return false;
		}
		return true;
	}

	protected void _0024dfc(List<int> p1)
	{
		m_dcBase._0024OFE(p1);
	}

	public IEnumerable<PeakArenaPlayerSeasonInfo> _0024IYD()
	{
		return m_dcBase._0024LFE();
	}

	public PeakArenaPlayerSeasonInfo _0024jYD(int p1)
	{
		return m_dcBase._0024KFE(p1);
	}

	public IEnumerable<PeakArenaCharacterTotalInfo> _0024JYD()
	{
		return m_dcBase._0024mFE();
	}

	public PeakArenaCharacterTotalInfo _0024kYD(int p1)
	{
		return m_dcBase._0024MFE(p1);
	}

	public PeakArenaAchieveInfo _0024KYD()
	{
		return m_dcBase._0024nFE();
	}

	public int _0024eLe(int p1, bool p2)
	{
		int num = 0;
		PeakArenaAchieveInfo peakArenaAchieveInfo = m_dcBase._0024nFE();
		if (peakArenaAchieveInfo == null)
		{
			return num;
		}
		foreach (PeakArenaAchieveGradeDataInfo value in peakArenaAchieveInfo.GradeDatInfos.Values)
		{
			if (value.Grade < p1)
			{
				continue;
			}
			if (p2)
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
