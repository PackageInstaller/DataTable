using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CaveRaidProcesserBattle : CaveRaidProcesserNode
{
	private enum EState
	{
		None,
		Move1,
		Summon,
		ShowBattleBtn,
		ShowSelection,
		ShowSelectionResult,
		ShowLevelInfo,
		Angry,
		Dead,
		RunAway,
		Move2,
		Pick
	}

	protected CaveRaidBattleNodeInfo m_nodeInfo;

	private EState m_curState;

	private List<BagItem> m_rewardList = new List<BagItem>();

	private ConfigDataMountainBattleInfo m_battleConfig;

	private Vector3 m_summonPos;

	private int m_selectedIndex = -1;

	public override void SetNodeInfo(CaveRaidNodeInfo _1)
	{
		m_nodeInfo = _1 as CaveRaidBattleNodeInfo;
		m_battleConfig = ConfigDataLoader.Instance.GetConfigDataMountainBattleInfo(m_nodeInfo.info.BattleId);
	}

	protected override void OnStart()
	{
		m_selectedIndex = GameStaticVar.gamePlayer._0024Kyd().NodeSelectIndex;
		SetState(EState.Move1);
	}

	private void SetState(EState _1)
	{
		m_curState = _1;
		switch (_1)
		{
		case EState.Move1:
		{
			float pos = sceneTask.GetPos();
			float num2 = pos + 7f;
			uiTask.AddSliderNode(nodeIndex, pos, num2, 0f, 1f);
			bool flag = nodeIndex == 0;
			ConfigDataMountainModelInfo configDataMountainModelInfo = ConfigDataLoader.Instance.GetConfigDataMountainModelInfo(m_battleConfig.ModelId);
			AddSceneObj(m_battleConfig.ModelId, num2);
			sceneObj.SetActiveSafely(_1: false);
			sceneTask.ActiveGate(m_battleConfig.GateType, num2 + 2f + configDataMountainModelInfo.Offset);
			sceneTask.ActorMove(num2, !flag, () =>
			{
				SetState(EState.Summon);
			}, isSkipping);
			break;
		}
		case EState.Summon:
			uiTask.SetSliderItemState(nodeIndex, CaveRaidSliderItemUIController.EState.Arrived);
			sceneTask.Summon(m_nodeInfo, () =>
			{
				SetState(EState.ShowBattleBtn);
			}, isSkipping, !m_context.needShowBattleReward);
			break;
		case EState.ShowSelection:
			StopSkip();
			uiTask.ShowBattleChoice(m_nodeInfo);
			break;
		case EState.ShowSelectionResult:
			switch ((MountainBattleBeforeChoice)m_selectedIndex)
			{
			case MountainBattleBeforeChoice.Extort:
				if (GameStaticVar.gamePlayer._0024Kyd().BattleIsAngry)
				{
					ShowDialog(m_battleConfig.DialogExtortFail, () =>
					{
						SetState(EState.Angry);
					}, isSkipping);
				}
				else
				{
					ShowDialog(m_battleConfig.DialogExtortSuccess, () =>
					{
						SetState(EState.RunAway);
					}, isSkipping);
				}
				break;
			case MountainBattleBeforeChoice.Free:
				SetState(EState.RunAway);
				break;
			}
			break;
		case EState.ShowBattleBtn:
			if (isSkipping && m_selectedIndex >= 0)
			{
				SetState(EState.ShowSelectionResult);
				break;
			}
			StopSkip();
			if (!isSkipping)
			{
				Transform transform = sceneTask.enemyHudRootTrans;
				if (transform == null)
				{
					transform = sceneObj.transform;
				}
				uiTask.ShowBattleBtn(m_nodeInfo, transform.position);
			}
			else
			{
				SetState(EState.Dead);
			}
			break;
		case EState.ShowLevelInfo:
			uiTask.ShowLevelInfo();
			break;
		case EState.Angry:
			sceneTask.PlayAngry(sceneTask.enemyObj.transform.position, () =>
			{
				StopSkip();
				SetState(EState.ShowBattleBtn);
			}, isSkipping);
			break;
		case EState.RunAway:
			sceneTask.enemyObj.SetActiveSafely(_1: false);
			sceneTask.PlayEscape(sceneTask.enemyObj.transform.position, () =>
			{
				StopSkip();
				sceneObj.SetActiveSafely(_1: true);
				uiTask.SetSliderItemState(nodeIndex, CaveRaidSliderItemUIController.EState.Completed);
				SetState(EState.Move2);
			}, isSkipping);
			break;
		case EState.Dead:
			sceneObj.SetActiveSafely(_1: true);
			if (m_context.collection != null)
			{
				m_rewardList.Clear();
				m_rewardList.AddRange(m_context.collection.normalRewardList);
			}
			StopSkip(_1: true);
			uiTask.SetSliderItemState(nodeIndex, CaveRaidSliderItemUIController.EState.Completed);
			sceneTask.ActorDead(() =>
			{
				SetState(EState.Move2);
			});
			break;
		case EState.Move2:
		{
			float num = sceneTask.GetPos() + 2f;
			sceneTask.ActorMove(num, _1: true, () =>
			{
				SetState(EState.Pick);
			}, isSkipping);
			break;
		}
		case EState.Pick:
			sceneTask.ActorPickDown(() =>
			{
				uiTask.ShowRewards(m_rewardList, () =>
				{
					sceneTask.ClearSceneObj();
					sceneTask.CloseGate(m_battleConfig.GateType);
					sceneTask.ActorPickUp(End);
					AudioPlayUtility.PlaySoundIndependently("UI_SanTuChuan_TreasureChest_Open");
				});
			});
			break;
		}
	}

	protected override void OnContinue(object _1)
	{
		if (m_curState == EState.ShowBattleBtn)
		{
			if (m_selectedIndex < 0 && GameStaticVar.gamePlayer._0024IYD())
			{
				SetState(EState.ShowSelection);
			}
			else
			{
				SetState(EState.ShowLevelInfo);
			}
		}
		else if (m_curState == EState.ShowLevelInfo)
		{
			if (_1 is string && (string)_1 == "Failed")
			{
				SetState(EState.ShowBattleBtn);
			}
		}
		else
		{
			if (m_curState != EState.ShowSelection)
			{
				return;
			}
			if (_1 is string)
			{
				if ((string)_1 == "Failed")
				{
					SetState(EState.ShowBattleBtn);
				}
			}
			else
			{
				MountainBattleBeforeSelectNetTask mountainBattleBeforeSelectNetTask = _1 as MountainBattleBeforeSelectNetTask;
				m_selectedIndex = (int)mountainBattleBeforeSelectNetTask.choice;
				m_rewardList.Clear();
				m_rewardList.AddRange(mountainBattleBeforeSelectNetTask.rewardList);
				SetState(EState.ShowSelectionResult);
			}
		}
	}

	private void ShowDialog(int _1, Action _1, bool _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataDialogueInfo(_1) != null && !_1)
		{
			DialogUITask.StartDialogUITask(_1, DialogCallType.Normal, delegate
			{
				uiTask.ShowMain();
				if (_1 != null)
				{
					_1();
				}
			});
		}
		else
		{
			uiTask.ShowMain();
			if (_1 != null)
			{
				_1();
			}
		}
	}
}
