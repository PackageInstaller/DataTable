using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapStepActionBattle : WorldMapStepActionBase
{
	public WorldMapStepActionBattle()
	{
		m_setp = HappeningStep.Battle;
	}

	protected override void OnStart()
	{
		StartLevelAttackNetTask();
		End();
	}

	private void StartLevelAttackNetTask()
	{
		BattleType battleType = m_happeningManager.Happening.m_battleType;
		Happening happening = m_happeningManager.Happening;
		switch (battleType)
		{
		case BattleType.BattleType_Rift:
			m_happeningManager.StartRiftAttackNetTask(happening.m_riftSectionInfo, delegate
			{
				Singleton<BattleManager>.Instance.StartBattle(happening.m_battleSceneId);
			});
			break;
		case BattleType.BattleType_WayPointEvent:
		case BattleType.BattleType_WayPointRandomEvent:
			if (happening.m_eventInfo == null || happening.m_eventInfo.m_eventConfInfo == null)
			{
				Debug.LogError("Happening Event Null");
				break;
			}
			m_happeningManager.StartWayPointEventStartNetTask(happening.m_eventInfo.m_wayPointInfo.m_id, happening.m_eventInfo.m_eventConfInfo.ID, 0, delegate
			{
				Singleton<BattleManager>.Instance.StartBattle(happening.m_battleSceneId);
			});
			break;
		case BattleType.BattleType_Level:
		case BattleType.BattleType_Halloween:
		case BattleType.BattleType_YunShanRepeat:
		case BattleType.BattleType_PreviewLevel:
		case BattleType.BattleType_SouShenMonsterRefiner:
		case BattleType.BattleType_SouShenNormal:
		case BattleType.BattleType_SouShenBoss:
		case BattleType.BattleType_RiftReview:
		case BattleType.BattleType_EightDiagram:
		case BattleType.BattleType_CloudGallery:
		case BattleType.BattleType_Crossword:
		case BattleType.BattleType_AbysslChallengeNewHard:
		case BattleType.BattleType_SixXuanXu:
			Singleton<BattleManager>.Instance.StartBattle(happening.m_battleSceneId);
			break;
		case BattleType.BattleType_MoziScenario:
		{
			int battleSceneId5 = happening.m_battleSceneId;
			new MoziRoadStoryBattleStartNetTask(happening.m_levelId).Send((MoziRoadStoryBattleStartNetTask moziRoadStoryBattleStartNetTask) =>
			{
				if (moziRoadStoryBattleStartNetTask.Result == 0)
				{
					Singleton<BattleManager>.Instance.StartBattle(battleSceneId5);
				}
			});
			break;
		}
		case BattleType.BattleType_YunShan:
		{
			int battleSceneId4 = happening.m_battleSceneId;
			YunShanEventStartBattleNetTask yunShanEventStartBattleNetTask = new YunShanEventStartBattleNetTask(happening.m_levelId);
			yunShanEventStartBattleNetTask.EventOnStop += (Task task) =>
			{
				YunShanEventStartBattleNetTask yunShanEventStartBattleNetTask2 = task as YunShanEventStartBattleNetTask;
				if (yunShanEventStartBattleNetTask2.Result == 0)
				{
					Singleton<BattleManager>.Instance.StartBattle(battleSceneId4, false, true);
				}
				else
				{
					TipWindowUITask.ShowTipWindow(yunShanEventStartBattleNetTask2.Result, TipWindowUITask.TipType.Normal);
				}
			};
			yunShanEventStartBattleNetTask.Start();
			break;
		}
		case BattleType.BattleType_FengShen:
		{
			int battleSceneId3 = happening.m_battleSceneId;
			new FengShenStartBattleNetWork().Send((FengShenStartBattleNetWork fengShenStartBattleNetWork) =>
			{
				if (fengShenStartBattleNetWork.Result == 0)
				{
					Singleton<BattleManager>.Instance.StartBattle(battleSceneId3, false, true);
				}
				else
				{
					CommonUtility.ShowErroCodesStringInfoAndSpecial(fengShenStartBattleNetWork.Result);
				}
			});
			break;
		}
		case BattleType.BattleType_BaoQingTian:
		case BattleType.BattleType_CliqueChallengeNormal:
		case BattleType.BattleType_CliqueChallengeChallenge:
			Singleton<BattleManager>.Instance.StartBattle(happening.m_battleSceneId);
			break;
		case BattleType.BattleType_YiJianLu:
			HandleYiJianLu(happening.m_levelId, happening.m_battleSceneId);
			break;
		case BattleType.BattleType_YunShanReview:
		{
			int curActivityEntryId = YunShanBigMapUIUtil.GetCurActivityEntryId();
			m_playerContext.GamePlayer._0024Hfd(battleType, curActivityEntryId);
			Singleton<BattleManager>.Instance.StartBattleLocal(battleType, happening.m_battleSceneId);
			break;
		}
		case BattleType.BattleType_BossChallenge:
		case BattleType.BattleType_GDTribulation:
		{
			bool structParam = GetStructParam<bool>("skipPreCutScene");
			bool structParam2 = GetStructParam<bool>("skipPostCutScene");
			Singleton<BattleManager>.Instance.StartBattle(happening.m_battleSceneId, structParam, _1: true, structParam2);
			break;
		}
		default:
			Debug.LogErrorFormat("未处理该battleType:{0}", battleType);
			break;
		}
	}

	private void HandleYiJianLu(int _1, int _1)
	{
		YiJianLuLevelStartNetTask yiJianLuLevelStartNetTask = new YiJianLuLevelStartNetTask(_1);
		yiJianLuLevelStartNetTask.EventOnStop += (Task task) =>
		{
			if (task is YiJianLuLevelStartNetTask { IsNetworkError: false, Result: var result } yiJianLuLevelStartNetTask2)
			{
				if (result == 0)
				{
					ConfigDataSwordCompetitionPointInfo configDataSwordCompetitionPointInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionPointInfo(yiJianLuLevelStartNetTask2.LevelId);
					if (configDataSwordCompetitionPointInfo != null && configDataSwordCompetitionPointInfo.BattleInfo != null)
					{
						Singleton<BattleManager>.Instance.StartBattle(configDataSwordCompetitionPointInfo.BattleInfo.BattleSceneId, false, true);
					}
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(result);
				}
			}
			else
			{
				Debug.Log("YiJianLuLevelStartNetTask battle NetworkError!");
			}
		};
		yiJianLuLevelStartNetTask.Start();
	}
}
