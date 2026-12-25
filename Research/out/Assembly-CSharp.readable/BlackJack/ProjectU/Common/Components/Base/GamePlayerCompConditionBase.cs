using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompConditionBase : GamePlayerCompBase, IGamePlayerCompConditionBase, IGamePlayerComp, IGamePlayerConditionBase
{
	protected IGamePlayerCompWorldMapBase m_compWorldMapBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	protected IGamePlayerCompRiftBase m_compRiftBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompCampsiteBase m_compCampBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompCliqueManualBase m_compCliqueManualBase;

	protected IGamePlayerCompChasmBase m_compChasmBase;

	protected IGamePlayerCompUnrealSeaBase m_compUnrealSeaBase;

	private IGamePlayerCompBagBase _0024rJb;

	private IGamePlayerCompHomeBase _0024RJb;

	private IGamePlayerCompBaoQingTianBase _0024sJb;

	protected IGamePlayerCompAbysslChallengeBase m_compAbysslChallengeBase;

	protected IGamePlayerCompSwordCompetitionBase m_compSwordCompetitionBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompSelfBuildSectBase m_compSBSectBase;

	protected IGamePlayerCompSouShenBase m_compSouShenBase;

	protected IGamePlayerCompJiuruTowerBase m_compJiuruTowerBase;

	protected IGamePlayerCompCliqueChallengeBase m_compCliqueChallengeBase;

	protected IGamePlayerCompFaBaoChallengeBase m_compFaBaoChallengeBase;

	protected IGamePlayerCompFaBaoBase m_compFaBaoBase;

	protected IGamePlayerCompBuddhaBase m_compBuddhaBase;

	protected IGamePlayerCompGDTribulationBase m_compGDTribulationBase;

	private IGamePlayerCompResourceBase _0024SJb;

	protected IGamePlayerCompULRBoxBase m_compULRBoxBase;

	private IGamePlayerCompTaiWuXiShuaiBase _0024tJb;

	public GamePlayerCompConditionBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "Condition";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compWorldMapBase = _0024NrB()._0024aQD<GamePlayerCompWorldMapBase>("WorldMap");
		m_compRiftBase = _0024NrB()._0024aQD<GamePlayerCompRiftBase>("Rift");
		m_compCampBase = _0024NrB()._0024aQD<GamePlayerCompCampsiteBase>("Campsite");
		m_compMissionBase = _0024NrB()._0024aQD<GamePlayerCompMissionBase>("Mission");
		m_compCharacterBase = _0024NrB()._0024aQD<GamePlayerCompCharacterBase>("Character");
		m_compBasicBase = _0024NrB()._0024aQD<GamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBattleBase = _0024NrB()._0024aQD<GamePlayerCompBattleBase>("Battle");
		m_compCliqueManualBase = _0024NrB()._0024aQD<GamePlayerCompCliqueManualBase>("CliqueManual");
		m_compChasmBase = _0024NrB()._0024aQD<IGamePlayerCompChasmBase>("Chasm");
		m_compUnrealSeaBase = _0024NrB()._0024aQD<IGamePlayerCompUnrealSeaBase>("UnrealSea");
		_0024rJb = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		_0024RJb = _0024NrB()._0024aQD<IGamePlayerCompHomeBase>("Home");
		_0024sJb = _0024NrB()._0024aQD<IGamePlayerCompBaoQingTianBase>("BaoQingTian");
		m_compAbysslChallengeBase = _0024NrB()._0024aQD<IGamePlayerCompAbysslChallengeBase>("AbysslChallenge");
		m_compSwordCompetitionBase = _0024NrB()._0024aQD<IGamePlayerCompSwordCompetitionBase>("SwordCompetition");
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compSBSectBase = _0024NrB()._0024aQD<IGamePlayerCompSelfBuildSectBase>("SelfBuildSect");
		m_compSouShenBase = _0024NrB()._0024aQD<IGamePlayerCompSouShenBase>("SouShen");
		m_compJiuruTowerBase = _0024NrB()._0024aQD<IGamePlayerCompJiuruTowerBase>("JiuruTower");
		m_compCliqueChallengeBase = _0024NrB()._0024aQD<IGamePlayerCompCliqueChallengeBase>("CliqueChallenge");
		m_compFaBaoChallengeBase = _0024NrB()._0024aQD<IGamePlayerCompFaBaoChallengeBase>("FaBaoChallenge");
		m_compFaBaoBase = _0024NrB()._0024aQD<IGamePlayerCompFaBaoBase>("FaBao");
		m_compBuddhaBase = _0024NrB()._0024aQD<IGamePlayerCompBuddhaBase>("Buddha");
		m_compGDTribulationBase = _0024NrB()._0024aQD<IGamePlayerCompGDTribulationBase>("GDTribulation");
		_0024SJb = _0024NrB()._0024aQD<IGamePlayerCompResourceBase>("Resource");
		m_compULRBoxBase = _0024NrB()._0024aQD<IGamePlayerCompULRBoxBase>("ULRBox");
		_0024tJb = _0024NrB()._0024aQD<IGamePlayerCompTaiWuXiShuaiBase>("TaiWuXiShuai");
		return true;
	}

	public bool _0024BQD(ConditionInfo p1, out int p2)
	{
		p2 = 0;
		if (p1 == null)
		{
			return true;
		}
		switch (p1.CondType)
		{
		case ConditionType.ConditionType_Scenario:
			if (!m_compWorldMapBase._0024fXD(p1.P1, p1.P2))
			{
				p2 = 3108;
			}
			break;
		case ConditionType.ConditionType_Rift:
			if (!m_compRiftBase._0024TXD(p1.P1))
			{
				p2 = 3306;
			}
			break;
		case ConditionType.ConditionType_RiftChapterGotStarCount:
			if (m_compRiftBase._0024SXD(p1.P1) < p1.P2)
			{
				p2 = 3302;
				return false;
			}
			break;
		case ConditionType.ConditionType_CampDialog:
			if (!m_compCampBase._0024CMD(p1.P1))
			{
				p2 = 5402;
			}
			break;
		case ConditionType.ConditionType_Mession:
			if (!m_compMissionBase._0024TyD(p1.P1))
			{
				p2 = 4605;
			}
			break;
		case ConditionType.ConditionType_OwnCharacter:
			if (m_compCharacterBase._0024snD(p1.P1) == null)
			{
				p2 = 3200;
			}
			break;
		case ConditionType.ConditionType_PlayerLevel:
			if (m_compBasicBase._0024wjD() < p1.P1)
			{
				p2 = 2006;
			}
			break;
		case ConditionType.ConditionType_CharacterLevel:
		{
			IStaticActor staticActor2 = m_compCharacterBase._0024snD(p1.P1);
			if (staticActor2 == null)
			{
				p2 = 3200;
			}
			else if (staticActor2._0024WgC() < p1.P2)
			{
				p2 = 3212;
			}
			break;
		}
		case ConditionType.ConditionType_Achievement:
			if (!m_compBattleBase._0024yKd(p1.P1))
			{
				p2 = 4403;
			}
			break;
		case ConditionType.ConditionType_TimeDaily:
		{
			double totalSeconds = m_compBasicBase._0024PUd().TimeOfDay.TotalSeconds;
			switch (p1.P2)
			{
			case 0:
				if (totalSeconds < (double)p1.P1)
				{
					p2 = 2014;
				}
				break;
			case 1:
				if (totalSeconds > (double)p1.P1)
				{
					p2 = 2015;
				}
				break;
			}
			break;
		}
		case ConditionType.ConditionType_EventCompleteSequence:
		{
			ConfigDataEventCompleteSequenceInfo configDataEventCompleteSequenceInfo = ConfigDataLoader.Instance.GetConfigDataEventCompleteSequenceInfo(p1.P1);
			IEnumerable<int> enumerable = m_compWorldMapBase._0024Mre(configDataEventCompleteSequenceInfo.WorldGroupId);
			if (configDataEventCompleteSequenceInfo.Sequence.Count > enumerable.Count())
			{
				p2 = 3912;
				break;
			}
			int num = -1;
			foreach (int item in enumerable)
			{
				num++;
				if (configDataEventCompleteSequenceInfo.Sequence.get_Item(num) != item)
				{
					p2 = 3912;
					break;
				}
			}
			break;
		}
		case ConditionType.ConditionType_CliqueMission:
			if (!m_compCliqueManualBase._0024OqD(p1.P1))
			{
				p2 = 6500;
			}
			break;
		case ConditionType.ConditionType_EventWithLastSelectIndex:
			if (!m_compWorldMapBase._0024Kre(p1.P1, p1.P2))
			{
				p2 = 3108;
			}
			break;
		case ConditionType.ConditionType_ChasmGlobalEvent:
			if (!m_compChasmBase._0024Zvd().Contains(p1.P1))
			{
				p2 = 7804;
			}
			break;
		case ConditionType.ConditionType_UnrealSeaLevelComplete:
			if (!m_compUnrealSeaBase._0024qae(p1.P1))
			{
				p2 = 7312;
			}
			break;
		case ConditionType.ConditionType_UnrealSeaLineSectionCompleted:
			if (!m_compUnrealSeaBase._0024aAe((UnrealSeaLineSectionType)p1.P1, p1.P2))
			{
				p2 = 7317;
			}
			break;
		case ConditionType.ConditionType_Skin:
			if (!m_compCharacterBase._0024fND(p1.P1))
			{
				p2 = 3227;
			}
			break;
		case ConditionType.ConditionType_FlowerPoolPreNode:
			_0024RJb._0024yhe(p1.P1, out p2);
			break;
		case ConditionType.ConditionType_BuildingLevel:
			_0024RJb._0024rhe(p1.P1, p1.P2, out p2);
			break;
		case ConditionType.ConditionType_HomeTravelCityLevel:
		{
			TravelHomeBuilding travelHomeBuilding = _0024RJb._0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
			if (travelHomeBuilding != null)
			{
				HomeTravelCityInfo cityInfo = travelHomeBuilding.GetCityInfo(p1.P1);
				if (cityInfo != null && cityInfo.Level >= p1.P2)
				{
					return true;
				}
			}
			p2 = 10850;
			break;
		}
		case ConditionType.ConditionType_BaoQingTianCaseCompleted:
			if (!_0024sJb._0024sjD(p1.P1))
			{
				p2 = 11007;
			}
			break;
		case ConditionType.ConditionType_AbysslChallengeDamageStage:
			if (m_compAbysslChallengeBase._0024TGD<IAbysslChallengeLevelBase>(p1.P1)._0024WnE() < p1.P2)
			{
				p2 = 12306;
			}
			break;
		case ConditionType.ConditionType_AbysslChallengeNormalDamage:
			p2 = 12310;
			if (p1.P1 == 0)
			{
				foreach (IAbysslChallengeLevelBase item2 in m_compAbysslChallengeBase._0024uGD<IAbysslChallengeLevelBase>())
				{
					if (item2._0024PnE() == AbysslChallengeType.AbysslChallengeType_Normal && item2._0024TnE() >= p1.P2)
					{
						p2 = 0;
						break;
					}
				}
			}
			else
			{
				IAbysslChallengeLevelBase abysslChallengeLevelBase = m_compAbysslChallengeBase._0024TGD<IAbysslChallengeLevelBase>(p1.P1);
				if (abysslChallengeLevelBase == null || abysslChallengeLevelBase._0024PnE() == AbysslChallengeType.AbysslChallengeType_Hard)
				{
					p2 = 12307;
				}
				else if (abysslChallengeLevelBase._0024TnE() >= p1.P2)
				{
					p2 = 0;
				}
			}
			break;
		case ConditionType.ConditionType_SwordCompetitionPointCompleted:
			if (!m_compSwordCompetitionBase._0024SCe(p1.P1))
			{
				p2 = 12405;
			}
			break;
		case ConditionType.ConditionType_IsUserGuideStepComplete:
			if (m_compBasicBase._0024yJD(p1.P1) ^ (p1.P2 == 1))
			{
				p2 = 2021;
			}
			break;
		case ConditionType.ConditionType_SBSectOrganSurgeryGrasp:
			if (m_compSBSectBase._0024ree(p1.P1) != SBSectOrganSurgeryState.SBSectOrganSurgeryState_Grasp)
			{
				p2 = 13554;
			}
			break;
		case ConditionType.ConditionType_OperationalActivity:
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024XZD(p1.P1);
			if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024ike(m_compBasicBase._0024PUd()))
			{
				p2 = 6907;
				return false;
			}
			break;
		}
		case ConditionType.ConditionType_SBSectReputationLevel:
			if (m_compSBSectBase._0024Dfe() < p1.P1)
			{
				p2 = 13536;
			}
			break;
		case ConditionType.ConditionType_CharacterStar:
		{
			IStaticActor staticActor = m_compCharacterBase._0024snD(p1.P1);
			if (staticActor == null)
			{
				p2 = 3200;
				return false;
			}
			if (staticActor._0024xgC() <= p1.P2)
			{
				p2 = 3314;
				return false;
			}
			break;
		}
		case ConditionType.ConditionType_SouShenExploreEventCompleted:
			if (!m_compSouShenBase._0024vFe(p1.P1))
			{
				p2 = 13867;
			}
			break;
		case ConditionType.ConditionType_JiuruTownBattleInLevel:
			if (!m_compJiuruTowerBase._0024iie((JiuruTowerType)p1.P1, p1.P2, p1.P3))
			{
				p2 = 13868;
			}
			break;
		case ConditionType.ConditionType_CliqueChallengeNormalBattleInLevel:
			if (!m_compCliqueChallengeBase._0024cqD((CliqueChallengeCliqueType)p1.P1, p1.P2, p1.P3))
			{
				p2 = 13869;
			}
			break;
		case ConditionType.ConditionType_CliqueChallengeNormalLevelFinish:
			if (!m_compCliqueChallengeBase._0024CqD((CliqueChallengeCliqueType)p1.P1, p1.P2))
			{
				p2 = 13870;
			}
			break;
		case ConditionType.ConditionType_CliqueChallengeChallengeLevelFinish:
			if (!m_compCliqueChallengeBase._0024dqD((CliqueChallengeCliqueType)p1.P1, p1.P2))
			{
				p2 = 14931;
			}
			break;
		case ConditionType.ConditionType_FaBaoChallengeLevelComplete:
			if (!m_compFaBaoChallengeBase._0024VTD(p1.P1))
			{
				p2 = 14733;
			}
			break;
		case ConditionType.ConditionType_FaBaoReachLevel:
			if (!m_compFaBaoBase._0024PTD(p1.P1, p1.P2))
			{
				p2 = 13039;
			}
			break;
		case ConditionType.ConditionType_OperationalActivityOpenDays:
		{
			ILBOperationalActivityBase iLBOperationalActivityBase2 = m_compOperationalActivityBase._0024XZD(p1.P1);
			if (iLBOperationalActivityBase2 == null)
			{
				p2 = 6907;
				return false;
			}
			DateTime dateTime = iLBOperationalActivityBase2._0024Gke().AddDays(p1.P2);
			if (m_compBasicBase._0024PUd() < dateTime)
			{
				p2 = 6958;
				return false;
			}
			break;
		}
		case ConditionType.ConditionType_BuddaUnlock:
			if (m_compBuddhaBase._0024VLD(p1.P1) < p1.P2)
			{
				p2 = 8024;
				return false;
			}
			break;
		case ConditionType.ConditionType_GDTribulationTimeUnlock:
		{
			GDTribulationEntryInfo gDTribulationEntryInfo2 = m_compGDTribulationBase._0024oVD(p1.P1);
			if (gDTribulationEntryInfo2 == null)
			{
				return false;
			}
			if (gDTribulationEntryInfo2.StartTime.AddDays(p1.P2 * 7) > m_compBasicBase._0024PUd())
			{
				return false;
			}
			return true;
		}
		case ConditionType.ConditionType_GDTribulationLevelCompleted:
		{
			GDTribulationEntryInfo gDTribulationEntryInfo = m_compGDTribulationBase._0024oVD(p1.P1);
			if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.LevelInfos == null)
			{
				return false;
			}
			if (!gDTribulationEntryInfo.LevelInfos.TryGetValue(p1.P2, out var value) || value == null)
			{
				return false;
			}
			return value.FirstPass;
		}
		case ConditionType.ConditionType_AddNewItem:
			return _0024rJb._0024gID(p1.P1) > 0;
		case ConditionType.ConditionType_MonthCardValid:
			return _0024SJb._0024CAe(p1.P1);
		case ConditionType.ConditionType_UnrealSeaAnniseraryActionCompleted:
			return m_compUnrealSeaBase._0024bAe(p1.P1);
		case ConditionType.ConditionType_URLBoxVersionUnlock:
		{
			ULRBoxInfo uLRBoxInfo = m_compULRBoxBase._0024bre(p1.P1);
			if (uLRBoxInfo != null)
			{
				if (p1.P2 == 1 && uLRBoxInfo.ULRVersion)
				{
					return true;
				}
				if (p1.P2 == 0)
				{
					return true;
				}
			}
			return false;
		}
		case ConditionType.ConditionType_HomeBGMUnlock:
			return _0024RJb._0024She(p1.P1);
		case ConditionType.ConditionType_BagHaveItem:
			return _0024rJb._0024gID(p1.P1) > 0;
		case ConditionType.ConditionType_TaiWuXiShuaiMasterNodePass:
			if (_0024tJb == null || !_0024tJb._0024Lge(p1.P1, p1.P2))
			{
				p2 = 16188;
			}
			break;
		case ConditionType.ConditionType_TaiWuXiShuaiGetHandbook:
			if (_0024tJb == null || p1.P1 <= 0 || p1.P2 <= 0 || _0024tJb._0024Kge(p1.P2, 0, 0) < p1.P1)
			{
				p2 = 16191;
			}
			break;
		default:
			return false;
		}
		return p2 == 0;
	}

	public bool _0024cQD(List<ConditionInfo> p1, out int p2)
	{
		if (p1 == null || p1.Count == 0)
		{
			p2 = 0;
			return true;
		}
		if (p1.Exists((ConditionInfo conditionInfo) => conditionInfo.CondType == ConditionType.ConditionType_CondOrCombine))
		{
			p2 = 0;
			foreach (ConditionInfo item in p1)
			{
				if (item.CondType != ConditionType.ConditionType_CondOrCombine && _0024BQD(item, out p2))
				{
					return true;
				}
			}
			return false;
		}
		foreach (ConditionInfo item2 in p1)
		{
			if (!_0024BQD(item2, out p2))
			{
				return false;
			}
		}
		p2 = 0;
		return true;
	}
}
