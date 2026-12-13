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

	private IGamePlayerCompBagBase _0024Tjb;

	private IGamePlayerCompHomeBase _0024ujb;

	private IGamePlayerCompBaoQingTianBase _0024Ujb;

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

	private IGamePlayerCompResourceBase _0024vjb;

	protected IGamePlayerCompULRBoxBase m_compULRBoxBase;

	private IGamePlayerCompTaiWuXiShuaiBase _0024Vjb;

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
		m_compWorldMapBase = _0024fQB()._0024ypD<GamePlayerCompWorldMapBase>("WorldMap");
		m_compRiftBase = _0024fQB()._0024ypD<GamePlayerCompRiftBase>("Rift");
		m_compCampBase = _0024fQB()._0024ypD<GamePlayerCompCampsiteBase>("Campsite");
		m_compMissionBase = _0024fQB()._0024ypD<GamePlayerCompMissionBase>("Mission");
		m_compCharacterBase = _0024fQB()._0024ypD<GamePlayerCompCharacterBase>("Character");
		m_compBasicBase = _0024fQB()._0024ypD<GamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBattleBase = _0024fQB()._0024ypD<GamePlayerCompBattleBase>("Battle");
		m_compCliqueManualBase = _0024fQB()._0024ypD<GamePlayerCompCliqueManualBase>("CliqueManual");
		m_compChasmBase = _0024fQB()._0024ypD<IGamePlayerCompChasmBase>("Chasm");
		m_compUnrealSeaBase = _0024fQB()._0024ypD<IGamePlayerCompUnrealSeaBase>("UnrealSea");
		_0024Tjb = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		_0024ujb = _0024fQB()._0024ypD<IGamePlayerCompHomeBase>("Home");
		_0024Ujb = _0024fQB()._0024ypD<IGamePlayerCompBaoQingTianBase>("BaoQingTian");
		m_compAbysslChallengeBase = _0024fQB()._0024ypD<IGamePlayerCompAbysslChallengeBase>("AbysslChallenge");
		m_compSwordCompetitionBase = _0024fQB()._0024ypD<IGamePlayerCompSwordCompetitionBase>("SwordCompetition");
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compSBSectBase = _0024fQB()._0024ypD<IGamePlayerCompSelfBuildSectBase>("SelfBuildSect");
		m_compSouShenBase = _0024fQB()._0024ypD<IGamePlayerCompSouShenBase>("SouShen");
		m_compJiuruTowerBase = _0024fQB()._0024ypD<IGamePlayerCompJiuruTowerBase>("JiuruTower");
		m_compCliqueChallengeBase = _0024fQB()._0024ypD<IGamePlayerCompCliqueChallengeBase>("CliqueChallenge");
		m_compFaBaoChallengeBase = _0024fQB()._0024ypD<IGamePlayerCompFaBaoChallengeBase>("FaBaoChallenge");
		m_compFaBaoBase = _0024fQB()._0024ypD<IGamePlayerCompFaBaoBase>("FaBao");
		m_compBuddhaBase = _0024fQB()._0024ypD<IGamePlayerCompBuddhaBase>("Buddha");
		m_compGDTribulationBase = _0024fQB()._0024ypD<IGamePlayerCompGDTribulationBase>("GDTribulation");
		_0024vjb = _0024fQB()._0024ypD<IGamePlayerCompResourceBase>("Resource");
		m_compULRBoxBase = _0024fQB()._0024ypD<IGamePlayerCompULRBoxBase>("ULRBox");
		_0024Vjb = _0024fQB()._0024ypD<IGamePlayerCompTaiWuXiShuaiBase>("TaiWuXiShuai");
		return true;
	}

	public bool _0024ZpD(ConditionInfo _1, out int _1)
	{
		_1 = 0;
		if (_1 == null)
		{
			return true;
		}
		switch (_1.CondType)
		{
		case ConditionType.ConditionType_Scenario:
			if (!m_compWorldMapBase._0024dWD(_1.P1, _1.P2))
			{
				_1 = 3108;
			}
			break;
		case ConditionType.ConditionType_Rift:
			if (!m_compRiftBase._0024RWD(_1.P1))
			{
				_1 = 3306;
			}
			break;
		case ConditionType.ConditionType_RiftChapterGotStarCount:
			if (m_compRiftBase._0024QWD(_1.P1) < _1.P2)
			{
				_1 = 3302;
				return false;
			}
			break;
		case ConditionType.ConditionType_CampDialog:
			if (!m_compCampBase._0024ALD(_1.P1))
			{
				_1 = 5402;
			}
			break;
		case ConditionType.ConditionType_Mession:
			if (!m_compMissionBase._0024RxD(_1.P1))
			{
				_1 = 4605;
			}
			break;
		case ConditionType.ConditionType_OwnCharacter:
			if (m_compCharacterBase._0024qmD(_1.P1) == null)
			{
				_1 = 3200;
			}
			break;
		case ConditionType.ConditionType_PlayerLevel:
			if (m_compBasicBase._0024uiD() < _1.P1)
			{
				_1 = 2006;
			}
			break;
		case ConditionType.ConditionType_CharacterLevel:
		{
			IStaticActor staticActor2 = m_compCharacterBase._0024qmD(_1.P1);
			if (staticActor2 == null)
			{
				_1 = 3200;
			}
			else if (staticActor2._0024bFC() < _1.P2)
			{
				_1 = 3212;
			}
			break;
		}
		case ConditionType.ConditionType_Achievement:
			if (!m_compBattleBase._0024wJd(_1.P1))
			{
				_1 = 4403;
			}
			break;
		case ConditionType.ConditionType_TimeDaily:
		{
			double totalSeconds = m_compBasicBase._0024NTd().TimeOfDay.TotalSeconds;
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
			IEnumerable<int> enumerable = m_compWorldMapBase._0024XPe(configDataEventCompleteSequenceInfo.WorldGroupId);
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
			if (!m_compCliqueManualBase._0024MpD(_1.P1))
			{
				_1 = 6500;
			}
			break;
		case ConditionType.ConditionType_EventWithLastSelectIndex:
			if (!m_compWorldMapBase._0024VPe(_1.P1, _1.P2))
			{
				_1 = 3108;
			}
			break;
		case ConditionType.ConditionType_ChasmGlobalEvent:
			if (!m_compChasmBase._0024Xud().Contains(_1.P1))
			{
				_1 = 7804;
			}
			break;
		case ConditionType.ConditionType_UnrealSeaLevelComplete:
			if (!m_compUnrealSeaBase._0024ozD(_1.P1))
			{
				_1 = 7312;
			}
			break;
		case ConditionType.ConditionType_UnrealSeaLineSectionCompleted:
			if (!m_compUnrealSeaBase._0024yzD((UnrealSeaLineSectionType)_1.P1, _1.P2))
			{
				_1 = 7317;
			}
			break;
		case ConditionType.ConditionType_Skin:
			if (!m_compCharacterBase._0024dMD(_1.P1))
			{
				_1 = 3227;
			}
			break;
		case ConditionType.ConditionType_FlowerPoolPreNode:
			_0024ujb._0024Nge(_1.P1, out _1);
			break;
		case ConditionType.ConditionType_BuildingLevel:
			_0024ujb._0024Gge(_1.P1, _1.P2, out _1);
			break;
		case ConditionType.ConditionType_HomeTravelCityLevel:
		{
			TravelHomeBuilding travelHomeBuilding = _0024ujb._0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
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
			if (!_0024Ujb._0024qiD(_1.P1))
			{
				_1 = 11007;
			}
			break;
		case ConditionType.ConditionType_AbysslChallengeDamageStage:
			if (m_compAbysslChallengeBase._0024RFD<IAbysslChallengeLevelBase>(_1.P1)._0024fmE() < _1.P2)
			{
				_1 = 12306;
			}
			break;
		case ConditionType.ConditionType_AbysslChallengeNormalDamage:
			_1 = 12310;
			if (_1.P1 == 0)
			{
				foreach (IAbysslChallengeLevelBase item2 in m_compAbysslChallengeBase._0024sFD<IAbysslChallengeLevelBase>())
				{
					if (item2._0024yLE() == AbysslChallengeType.AbysslChallengeType_Normal && item2._0024cmE() >= _1.P2)
					{
						_1 = 0;
						break;
					}
				}
			}
			else
			{
				IAbysslChallengeLevelBase abysslChallengeLevelBase = m_compAbysslChallengeBase._0024RFD<IAbysslChallengeLevelBase>(_1.P1);
				if (abysslChallengeLevelBase == null || abysslChallengeLevelBase._0024yLE() == AbysslChallengeType.AbysslChallengeType_Hard)
				{
					_1 = 12307;
				}
				else if (abysslChallengeLevelBase._0024cmE() >= _1.P2)
				{
					_1 = 0;
				}
			}
			break;
		case ConditionType.ConditionType_SwordCompetitionPointCompleted:
			if (!m_compSwordCompetitionBase._0024QBe(_1.P1))
			{
				_1 = 12405;
			}
			break;
		case ConditionType.ConditionType_IsUserGuideStepComplete:
			if (m_compBasicBase._0024wID(_1.P1) ^ (_1.P2 == 1))
			{
				_1 = 2021;
			}
			break;
		case ConditionType.ConditionType_SBSectOrganSurgeryGrasp:
			if (m_compSBSectBase._0024Ide(_1.P1) != SBSectOrganSurgeryState.SBSectOrganSurgeryState_Grasp)
			{
				_1 = 13554;
			}
			break;
		case ConditionType.ConditionType_OperationalActivity:
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024VYD(_1.P1);
			if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024tIe(m_compBasicBase._0024NTd()))
			{
				_1 = 6907;
				return false;
			}
			break;
		}
		case ConditionType.ConditionType_SBSectReputationLevel:
			if (m_compSBSectBase._0024vDe() < _1.P1)
			{
				_1 = 13536;
			}
			break;
		case ConditionType.ConditionType_CharacterStar:
		{
			IStaticActor staticActor = m_compCharacterBase._0024qmD(_1.P1);
			if (staticActor == null)
			{
				_1 = 3200;
				return false;
			}
			if (staticActor._0024BFC() <= _1.P2)
			{
				_1 = 3314;
				return false;
			}
			break;
		}
		case ConditionType.ConditionType_SouShenExploreEventCompleted:
			if (!m_compSouShenBase._0024MEe(_1.P1))
			{
				_1 = 13867;
			}
			break;
		case ConditionType.ConditionType_JiuruTownBattleInLevel:
			if (!m_compJiuruTowerBase._0024XGe((JiuruTowerType)_1.P1, _1.P2, _1.P3))
			{
				_1 = 13868;
			}
			break;
		case ConditionType.ConditionType_CliqueChallengeNormalBattleInLevel:
			if (!m_compCliqueChallengeBase._0024apD((CliqueChallengeCliqueType)_1.P1, _1.P2, _1.P3))
			{
				_1 = 13869;
			}
			break;
		case ConditionType.ConditionType_CliqueChallengeNormalLevelFinish:
			if (!m_compCliqueChallengeBase._0024ApD((CliqueChallengeCliqueType)_1.P1, _1.P2))
			{
				_1 = 13870;
			}
			break;
		case ConditionType.ConditionType_CliqueChallengeChallengeLevelFinish:
			if (!m_compCliqueChallengeBase._0024bpD((CliqueChallengeCliqueType)_1.P1, _1.P2))
			{
				_1 = 14931;
			}
			break;
		case ConditionType.ConditionType_FaBaoChallengeLevelComplete:
			if (!m_compFaBaoChallengeBase._0024TSD(_1.P1))
			{
				_1 = 14733;
			}
			break;
		case ConditionType.ConditionType_FaBaoReachLevel:
			if (!m_compFaBaoBase._0024NSD(_1.P1, _1.P2))
			{
				_1 = 13039;
			}
			break;
		case ConditionType.ConditionType_OperationalActivityOpenDays:
		{
			ILBOperationalActivityBase iLBOperationalActivityBase2 = m_compOperationalActivityBase._0024VYD(_1.P1);
			if (iLBOperationalActivityBase2 == null)
			{
				_1 = 6907;
				return false;
			}
			DateTime dateTime = iLBOperationalActivityBase2._0024RIe().AddDays(_1.P2);
			if (m_compBasicBase._0024NTd() < dateTime)
			{
				_1 = 6958;
				return false;
			}
			break;
		}
		case ConditionType.ConditionType_BuddaUnlock:
			if (m_compBuddhaBase._0024TKD(_1.P1) < _1.P2)
			{
				_1 = 8024;
				return false;
			}
			break;
		case ConditionType.ConditionType_GDTribulationTimeUnlock:
		{
			GDTribulationEntryInfo gDTribulationEntryInfo2 = m_compGDTribulationBase._0024mUD(_1.P1);
			if (gDTribulationEntryInfo2 == null)
			{
				return false;
			}
			if (gDTribulationEntryInfo2.StartTime.AddDays(_1.P2 * 7) > m_compBasicBase._0024NTd())
			{
				return false;
			}
			return true;
		}
		case ConditionType.ConditionType_GDTribulationLevelCompleted:
		{
			GDTribulationEntryInfo gDTribulationEntryInfo = m_compGDTribulationBase._0024mUD(_1.P1);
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
			return _0024Tjb._0024eHD(_1.P1) > 0;
		case ConditionType.ConditionType_MonthCardValid:
			return _0024vjb._0024AZD(_1.P1);
		case ConditionType.ConditionType_UnrealSeaAnniseraryActionCompleted:
			return m_compUnrealSeaBase._0024zzD(_1.P1);
		case ConditionType.ConditionType_URLBoxVersionUnlock:
		{
			ULRBoxInfo uLRBoxInfo = m_compULRBoxBase._0024mPe(_1.P1);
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
			return _0024ujb._0024ige(_1.P1);
		case ConditionType.ConditionType_BagHaveItem:
			return _0024Tjb._0024eHD(_1.P1) > 0;
		case ConditionType.ConditionType_TaiWuXiShuaiMasterNodePass:
			if (_0024Vjb == null || !_0024Vjb._0024dfe(_1.P1, _1.P2))
			{
				_1 = 16188;
			}
			break;
		case ConditionType.ConditionType_TaiWuXiShuaiGetHandbook:
			if (_0024Vjb == null || _1.P1 <= 0 || _1.P2 <= 0 || _0024Vjb._0024cfe(_1.P2, 0, 0) < _1.P1)
			{
				_1 = 16191;
			}
			break;
		default:
			return false;
		}
		return _1 == 0;
	}

	public bool _0024aPD(List<ConditionInfo> _1, out int _1)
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
				if (item.CondType != ConditionType.ConditionType_CondOrCombine && _0024ZpD(item, out _1))
				{
					return true;
				}
			}
			return false;
		}
		foreach (ConditionInfo item2 in _1)
		{
			if (!_0024ZpD(item2, out _1))
			{
				return false;
			}
		}
		_1 = 0;
		return true;
	}
}
