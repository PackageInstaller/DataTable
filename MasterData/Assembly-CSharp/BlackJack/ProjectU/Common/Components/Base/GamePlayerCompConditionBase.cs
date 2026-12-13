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

	private IGamePlayerCompBagBase _0024Thb;

	private IGamePlayerCompHomeBase _0024uhb;

	private IGamePlayerCompBaoQingTianBase _0024Uhb;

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

	private IGamePlayerCompResourceBase _0024vhb;

	protected IGamePlayerCompULRBoxBase m_compULRBoxBase;

	private IGamePlayerCompTaiWuXiShuaiBase _0024Vhb;

	public GamePlayerCompConditionBase(IGamePlayerCompOwner _1)
		: base(_1)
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
		m_compWorldMapBase = _0024kPB()._0024ikD<GamePlayerCompWorldMapBase>("WorldMap");
		m_compRiftBase = _0024kPB()._0024ikD<GamePlayerCompRiftBase>("Rift");
		m_compCampBase = _0024kPB()._0024ikD<GamePlayerCompCampsiteBase>("Campsite");
		m_compMissionBase = _0024kPB()._0024ikD<GamePlayerCompMissionBase>("Mission");
		m_compCharacterBase = _0024kPB()._0024ikD<GamePlayerCompCharacterBase>("Character");
		m_compBasicBase = _0024kPB()._0024ikD<GamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBattleBase = _0024kPB()._0024ikD<GamePlayerCompBattleBase>("Battle");
		m_compCliqueManualBase = _0024kPB()._0024ikD<GamePlayerCompCliqueManualBase>("CliqueManual");
		m_compChasmBase = _0024kPB()._0024ikD<IGamePlayerCompChasmBase>("Chasm");
		m_compUnrealSeaBase = _0024kPB()._0024ikD<IGamePlayerCompUnrealSeaBase>("UnrealSea");
		_0024Thb = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		_0024uhb = _0024kPB()._0024ikD<IGamePlayerCompHomeBase>("Home");
		_0024Uhb = _0024kPB()._0024ikD<IGamePlayerCompBaoQingTianBase>("BaoQingTian");
		m_compAbysslChallengeBase = _0024kPB()._0024ikD<IGamePlayerCompAbysslChallengeBase>("AbysslChallenge");
		m_compSwordCompetitionBase = _0024kPB()._0024ikD<IGamePlayerCompSwordCompetitionBase>("SwordCompetition");
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compSBSectBase = _0024kPB()._0024ikD<IGamePlayerCompSelfBuildSectBase>("SelfBuildSect");
		m_compSouShenBase = _0024kPB()._0024ikD<IGamePlayerCompSouShenBase>("SouShen");
		m_compJiuruTowerBase = _0024kPB()._0024ikD<IGamePlayerCompJiuruTowerBase>("JiuruTower");
		m_compCliqueChallengeBase = _0024kPB()._0024ikD<IGamePlayerCompCliqueChallengeBase>("CliqueChallenge");
		m_compFaBaoChallengeBase = _0024kPB()._0024ikD<IGamePlayerCompFaBaoChallengeBase>("FaBaoChallenge");
		m_compFaBaoBase = _0024kPB()._0024ikD<IGamePlayerCompFaBaoBase>("FaBao");
		m_compBuddhaBase = _0024kPB()._0024ikD<IGamePlayerCompBuddhaBase>("Buddha");
		m_compGDTribulationBase = _0024kPB()._0024ikD<IGamePlayerCompGDTribulationBase>("GDTribulation");
		_0024vhb = _0024kPB()._0024ikD<IGamePlayerCompResourceBase>("Resource");
		m_compULRBoxBase = _0024kPB()._0024ikD<IGamePlayerCompULRBoxBase>("ULRBox");
		_0024Vhb = _0024kPB()._0024ikD<IGamePlayerCompTaiWuXiShuaiBase>("TaiWuXiShuai");
		return true;
	}

	public bool _0024JkD(ConditionInfo _1, out int _1)
	{
		_1 = 0;
		if (_1 == null)
		{
			return true;
		}
		switch (_1.CondType)
		{
		case ConditionType.ConditionType_Scenario:
			if (!m_compWorldMapBase._0024LrD(_1.P1, _1.P2))
			{
				_1 = 3108;
			}
			break;
		case ConditionType.ConditionType_Rift:
			if (!m_compRiftBase._0024aRD(_1.P1))
			{
				_1 = 3306;
			}
			break;
		case ConditionType.ConditionType_RiftChapterGotStarCount:
			if (m_compRiftBase._0024zrD(_1.P1) < _1.P2)
			{
				_1 = 3302;
				return false;
			}
			break;
		case ConditionType.ConditionType_CampDialog:
			if (!m_compCampBase._0024cGD(_1.P1))
			{
				_1 = 5402;
			}
			break;
		case ConditionType.ConditionType_Mession:
			if (!m_compMissionBase._0024asD(_1.P1))
			{
				_1 = 4605;
			}
			break;
		case ConditionType.ConditionType_OwnCharacter:
			if (m_compCharacterBase._0024ahD(_1.P1) == null)
			{
				_1 = 3200;
			}
			break;
		case ConditionType.ConditionType_PlayerLevel:
			if (m_compBasicBase._0024VdD() < _1.P1)
			{
				_1 = 2006;
			}
			break;
		case ConditionType.ConditionType_CharacterLevel:
		{
			IStaticActor staticActor2 = m_compCharacterBase._0024ahD(_1.P1);
			if (staticActor2 == null)
			{
				_1 = 3200;
			}
			else if (staticActor2._0024fbC() < _1.P2)
			{
				_1 = 3212;
			}
			break;
		}
		case ConditionType.ConditionType_Achievement:
			if (!m_compBattleBase._0024ufd(_1.P1))
			{
				_1 = 4403;
			}
			break;
		case ConditionType.ConditionType_TimeDaily:
		{
			double totalSeconds = m_compBasicBase._0024Jpd().TimeOfDay.TotalSeconds;
			switch (_1.P2)
			{
			case 0:
				if (totalSeconds < (double)_1.P1)
				{
					_1 = 2014;
				}
				break;
			case 1:
				if (totalSeconds > (double)_1.P1)
				{
					_1 = 2015;
				}
				break;
			}
			break;
		}
		case ConditionType.ConditionType_EventCompleteSequence:
		{
			ConfigDataEventCompleteSequenceInfo configDataEventCompleteSequenceInfo = ConfigDataLoader.Instance.GetConfigDataEventCompleteSequenceInfo(_1.P1);
			IEnumerable<int> enumerable = m_compWorldMapBase._0024DJe(configDataEventCompleteSequenceInfo.WorldGroupId);
			if (configDataEventCompleteSequenceInfo.Sequence.Count > enumerable.Count())
			{
				_1 = 3912;
				break;
			}
			int num = -1;
			foreach (int item in enumerable)
			{
				num++;
				if (configDataEventCompleteSequenceInfo.Sequence.get_Item(num) != item)
				{
					_1 = 3912;
					break;
				}
			}
			break;
		}
		case ConditionType.ConditionType_CliqueMission:
			if (!m_compCliqueManualBase._0024WJD(_1.P1))
			{
				_1 = 6500;
			}
			break;
		case ConditionType.ConditionType_EventWithLastSelectIndex:
			if (!m_compWorldMapBase._0024BJe(_1.P1, _1.P2))
			{
				_1 = 3108;
			}
			break;
		case ConditionType.ConditionType_ChasmGlobalEvent:
			if (!m_compChasmBase._0024TPd().Contains(_1.P1))
			{
				_1 = 7804;
			}
			break;
		case ConditionType.ConditionType_UnrealSeaLevelComplete:
			if (!m_compUnrealSeaBase._0024WTD(_1.P1))
			{
				_1 = 7312;
			}
			break;
		case ConditionType.ConditionType_UnrealSeaLineSectionCompleted:
			if (!m_compUnrealSeaBase._0024GuD((UnrealSeaLineSectionType)_1.P1, _1.P2))
			{
				_1 = 7317;
			}
			break;
		case ConditionType.ConditionType_Skin:
			if (!m_compCharacterBase._0024nhD(_1.P1))
			{
				_1 = 3227;
			}
			break;
		case ConditionType.ConditionType_FlowerPoolPreNode:
			_0024uhb._0024Qae(_1.P1, out _1);
			break;
		case ConditionType.ConditionType_BuildingLevel:
			_0024uhb._0024Jae(_1.P1, _1.P2, out _1);
			break;
		case ConditionType.ConditionType_HomeTravelCityLevel:
		{
			TravelHomeBuilding travelHomeBuilding = _0024uhb._0024HVD<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
			if (travelHomeBuilding != null)
			{
				HomeTravelCityInfo cityInfo = travelHomeBuilding.GetCityInfo(_1.P1);
				if (cityInfo != null && cityInfo.Level >= _1.P2)
				{
					return true;
				}
			}
			_1 = 10850;
			break;
		}
		case ConditionType.ConditionType_BaoQingTianCaseCompleted:
			if (!_0024Uhb._0024RdD(_1.P1))
			{
				_1 = 11007;
			}
			break;
		case ConditionType.ConditionType_AbysslChallengeDamageStage:
			if (m_compAbysslChallengeBase._0024tAD<IAbysslChallengeLevelBase>(_1.P1)._0024OEE() < _1.P2)
			{
				_1 = 12306;
			}
			break;
		case ConditionType.ConditionType_AbysslChallengeNormalDamage:
			_1 = 12310;
			if (_1.P1 == 0)
			{
				foreach (IAbysslChallengeLevelBase item2 in m_compAbysslChallengeBase._0024TAD<IAbysslChallengeLevelBase>())
				{
					if (item2._0024HEE() == AbysslChallengeType.AbysslChallengeType_Normal && item2._0024LEE() >= _1.P2)
					{
						_1 = 0;
						break;
					}
				}
			}
			else
			{
				IAbysslChallengeLevelBase abysslChallengeLevelBase = m_compAbysslChallengeBase._0024tAD<IAbysslChallengeLevelBase>(_1.P1);
				if (abysslChallengeLevelBase == null || abysslChallengeLevelBase._0024HEE() == AbysslChallengeType.AbysslChallengeType_Hard)
				{
					_1 = 12307;
				}
				else if (abysslChallengeLevelBase._0024LEE() >= _1.P2)
				{
					_1 = 0;
				}
			}
			break;
		case ConditionType.ConditionType_SwordCompetitionPointCompleted:
			if (!m_compSwordCompetitionBase._0024zwD(_1.P1))
			{
				_1 = 12405;
			}
			break;
		case ConditionType.ConditionType_IsUserGuideStepComplete:
			if (m_compBasicBase._0024XDD(_1.P1) ^ (_1.P2 == 1))
			{
				_1 = 2021;
			}
			break;
		case ConditionType.ConditionType_SBSectOrganSurgeryGrasp:
			if (m_compSBSectBase._0024KXD(_1.P1) != SBSectOrganSurgeryState.SBSectOrganSurgeryState_Grasp)
			{
				_1 = 13554;
			}
			break;
		case ConditionType.ConditionType_OperationalActivity:
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024eTD(_1.P1);
			if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024hCe(m_compBasicBase._0024Jpd()))
			{
				_1 = 6907;
				return false;
			}
			break;
		}
		case ConditionType.ConditionType_SBSectReputationLevel:
			if (m_compSBSectBase._0024xyD() < _1.P1)
			{
				_1 = 13536;
			}
			break;
		case ConditionType.ConditionType_CharacterStar:
		{
			IStaticActor staticActor = m_compCharacterBase._0024ahD(_1.P1);
			if (staticActor == null)
			{
				_1 = 3200;
				return false;
			}
			if (staticActor._0024FbC() <= _1.P2)
			{
				_1 = 3314;
				return false;
			}
			break;
		}
		case ConditionType.ConditionType_SouShenExploreEventCompleted:
			if (!m_compSouShenBase._0024OzD(_1.P1))
			{
				_1 = 13867;
			}
			break;
		case ConditionType.ConditionType_JiuruTownBattleInLevel:
			if (!m_compJiuruTowerBase._0024abe((JiuruTowerType)_1.P1, _1.P2, _1.P3))
			{
				_1 = 13868;
			}
			break;
		case ConditionType.ConditionType_CliqueChallengeNormalBattleInLevel:
			if (!m_compCliqueChallengeBase._0024kJD((CliqueChallengeCliqueType)_1.P1, _1.P2, _1.P3))
			{
				_1 = 13869;
			}
			break;
		case ConditionType.ConditionType_CliqueChallengeNormalLevelFinish:
			if (!m_compCliqueChallengeBase._0024KJD((CliqueChallengeCliqueType)_1.P1, _1.P2))
			{
				_1 = 13870;
			}
			break;
		case ConditionType.ConditionType_CliqueChallengeChallengeLevelFinish:
			if (!m_compCliqueChallengeBase._0024lJD((CliqueChallengeCliqueType)_1.P1, _1.P2))
			{
				_1 = 14931;
			}
			break;
		case ConditionType.ConditionType_FaBaoChallengeLevelComplete:
			if (!m_compFaBaoChallengeBase._0024DND(_1.P1))
			{
				_1 = 14733;
			}
			break;
		case ConditionType.ConditionType_FaBaoReachLevel:
			if (!m_compFaBaoBase._0024XnD(_1.P1, _1.P2))
			{
				_1 = 13039;
			}
			break;
		case ConditionType.ConditionType_OperationalActivityOpenDays:
		{
			ILBOperationalActivityBase iLBOperationalActivityBase2 = m_compOperationalActivityBase._0024eTD(_1.P1);
			if (iLBOperationalActivityBase2 == null)
			{
				_1 = 6907;
				return false;
			}
			DateTime dateTime = iLBOperationalActivityBase2._0024FCe().AddDays(_1.P2);
			if (m_compBasicBase._0024Jpd() < dateTime)
			{
				_1 = 6958;
				return false;
			}
			break;
		}
		case ConditionType.ConditionType_BuddaUnlock:
			if (m_compBuddhaBase._0024vFD(_1.P1) < _1.P2)
			{
				_1 = 8024;
				return false;
			}
			break;
		case ConditionType.ConditionType_GDTribulationTimeUnlock:
		{
			GDTribulationEntryInfo gDTribulationEntryInfo2 = m_compGDTribulationBase._0024wpD(_1.P1);
			if (gDTribulationEntryInfo2 == null)
			{
				return false;
			}
			if (gDTribulationEntryInfo2.StartTime.AddDays(_1.P2 * 7) > m_compBasicBase._0024Jpd())
			{
				return false;
			}
			return true;
		}
		case ConditionType.ConditionType_GDTribulationLevelCompleted:
		{
			GDTribulationEntryInfo gDTribulationEntryInfo = m_compGDTribulationBase._0024wpD(_1.P1);
			if (gDTribulationEntryInfo == null || gDTribulationEntryInfo.LevelInfos == null)
			{
				return false;
			}
			if (!gDTribulationEntryInfo.LevelInfos.TryGetValue(_1.P2, out var value) || value == null)
			{
				return false;
			}
			return value.FirstPass;
		}
		case ConditionType.ConditionType_AddNewItem:
			return _0024Thb._0024FCD(_1.P1) > 0;
		case ConditionType.ConditionType_MonthCardValid:
			return _0024vhb._0024juD(_1.P1);
		case ConditionType.ConditionType_UnrealSeaAnniseraryActionCompleted:
			return m_compUnrealSeaBase._0024HuD(_1.P1);
		case ConditionType.ConditionType_URLBoxVersionUnlock:
		{
			ULRBoxInfo uLRBoxInfo = m_compULRBoxBase._0024sje(_1.P1);
			if (uLRBoxInfo != null)
			{
				if (_1.P2 == 1 && uLRBoxInfo.ULRVersion)
				{
					return true;
				}
				if (_1.P2 == 0)
				{
					return true;
				}
			}
			return false;
		}
		case ConditionType.ConditionType_HomeBGMUnlock:
			return _0024uhb._0024lae(_1.P1);
		case ConditionType.ConditionType_BagHaveItem:
			return _0024Thb._0024FCD(_1.P1) > 0;
		case ConditionType.ConditionType_TaiWuXiShuaiMasterNodePass:
			if (_0024Vhb == null || !_0024Vhb._0024fZD(_1.P1, _1.P2))
			{
				_1 = 16188;
			}
			break;
		case ConditionType.ConditionType_TaiWuXiShuaiGetHandbook:
			if (_0024Vhb == null || _1.P1 <= 0 || _1.P2 <= 0 || _0024Vhb._0024eZD(_1.P2, 0, 0) < _1.P1)
			{
				_1 = 16191;
			}
			break;
		default:
			return false;
		}
		return _1 == 0;
	}

	public bool _0024kkD(List<ConditionInfo> _1, out int _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			_1 = 0;
			return true;
		}
		if (_1.Exists((ConditionInfo conditionInfo) => conditionInfo.CondType == ConditionType.ConditionType_CondOrCombine))
		{
			_1 = 0;
			foreach (ConditionInfo item in _1)
			{
				if (item.CondType != ConditionType.ConditionType_CondOrCombine && _0024JkD(item, out _1))
				{
					return true;
				}
			}
			return false;
		}
		foreach (ConditionInfo item2 in _1)
		{
			if (!_0024JkD(item2, out _1))
			{
				return false;
			}
		}
		_1 = 0;
		return true;
	}
}
