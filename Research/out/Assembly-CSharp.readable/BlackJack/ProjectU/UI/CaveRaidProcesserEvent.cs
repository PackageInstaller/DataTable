using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CaveRaidProcesserEvent : CaveRaidProcesserNode
{
	private enum EState
	{
		None,
		Move1,
		Select,
		Exit,
		Enter,
		Move2,
		ShowEventBtn,
		Handle,
		HandleDialog,
		HandlePray,
		HandleShop,
		HandleLottery,
		Move3,
		Pick
	}

	private EState m_curState;

	private List<BagItem> m_rewardList = new List<BagItem>();

	private MountainEventInfo m_selctedEventInfo;

	private float m_sceneObjPos;

	protected CaveRaidEventNodeInfo m_nodeInfo;

	private int selectedIndex => (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer._0024Mzd().NodeSelectIndex;

	public override void SetNodeInfo(CaveRaidNodeInfo p1)
	{
		m_nodeInfo = p1 as CaveRaidEventNodeInfo;
	}

	protected override void OnStart()
	{
		SetState(EState.Move1);
	}

	private void SetState(EState p1)
	{
		m_curState = p1;
		switch (p1)
		{
		case EState.Move1:
		{
			float pos = sceneTask.GetPos();
			float num = pos + 7f;
			bool flag = nodeIndex == 0;
			sceneTask.ShowDoor(num);
			uiTask.AddSliderNode(nodeIndex, pos, num, 0f, 0.5f);
			sceneTask.ActorMove(num, !flag, () =>
			{
				SetState(EState.Select);
			}, isSkipping);
			break;
		}
		case EState.Select:
			m_sceneObjPos = sceneTask.GetPos() + 7f;
			if (selectedIndex < 0)
			{
				StopSkip();
				uiTask.ShowSelectEvent(m_nodeInfo);
			}
			else
			{
				SetState(EState.Exit);
			}
			break;
		case EState.Exit:
			m_selctedEventInfo = m_nodeInfo.eventList.GetValueSafely(selectedIndex);
			if (isSkipping)
			{
				sceneTask.ActorExit(null, p2: true);
				SetState(EState.Enter);
				break;
			}
			sceneTask.ActorExit(() =>
			{
				Action p4 = () =>
				{
					SetState(EState.Enter);
					AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_QianNianZhiYou");
				};
				LoadingUITask.StartLoadingUITask(LoadingType.Black, p4);
			});
			break;
		case EState.Enter:
			sceneTask.HideDoor();
			CreateSceneObj();
			if (isSkipping)
			{
				sceneTask.ActorEnter(null, p2: true);
				SetState(EState.Move2);
				break;
			}
			sceneTask.ActorPrepareEnter();
			LoadingUITask.StopLoadingUITask(() =>
			{
				sceneTask.ActorEnter(() =>
				{
					SetState(EState.Move2);
				});
			});
			break;
		case EState.Move2:
		{
			float pos2 = sceneTask.GetPos();
			float num2 = pos2 + 7f;
			uiTask.AddSliderNode(nodeIndex, pos2, num2, 0.5f, 1f);
			sceneTask.ActorMove(num2, p2: true, () =>
			{
				SetState(EState.ShowEventBtn);
			}, isSkipping);
			break;
		}
		case EState.ShowEventBtn:
		{
			uiTask.SetSliderItemState(nodeIndex, CaveRaidSliderItemUIController.EState.Arrived);
			StopSkip();
			Vector3 p3 = Vector3.zero;
			if (sceneObj != null)
			{
				p3 = sceneObj.transform.position + Vector3.up * sceneObjConfig.Height;
			}
			uiTask.ShowEventBtn(p3);
			break;
		}
		case EState.Handle:
			SetStateBySelectedEvent();
			break;
		case EState.HandleDialog:
			uiTask.ShowDialogEvent(m_nodeInfo, m_selctedEventInfo);
			break;
		case EState.HandlePray:
			uiTask.ShowPray(m_selctedEventInfo);
			break;
		case EState.HandleShop:
			uiTask.ShowShop(m_selctedEventInfo);
			break;
		case EState.HandleLottery:
			uiTask.ShowLottery(m_selctedEventInfo);
			break;
		case EState.Move3:
		{
			float p2 = sceneTask.GetPos() + 2f;
			sceneTask.ActorMove(p2, p2: true, () =>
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
					if (sceneObjConfig.DistroyAfterTouch)
					{
						sceneTask.ClearSceneObj();
					}
					Singleton<EventManager>.Instance._0024bOb(EventID.CaveRaid_RefreshItemList);
					sceneTask.ActorPickUp(End);
				});
			});
			break;
		}
	}

	protected override void OnContinue(object p1)
	{
		if (m_curState == EState.Select)
		{
			SetState(EState.Exit);
		}
		else if (m_curState == EState.ShowEventBtn)
		{
			SetState(EState.Handle);
		}
		else if (m_curState == EState.HandleLottery || m_curState == EState.HandlePray || m_curState == EState.HandleShop)
		{
			if (p1 is string)
			{
				string text = (string)p1;
				if (text == "Success")
				{
					uiTask.SetSliderItemState(nodeIndex, CaveRaidSliderItemUIController.EState.Completed);
					End();
				}
				else if (text == "Fail")
				{
					SetState(EState.ShowEventBtn);
				}
			}
			else
			{
				End();
			}
		}
		else
		{
			if (m_curState != EState.HandleDialog)
			{
				return;
			}
			if (p1 is MountainDialogFinishNetTask)
			{
				uiTask.SetSliderItemState(nodeIndex, CaveRaidSliderItemUIController.EState.Completed);
				MountainDialogFinishNetTask mountainDialogFinishNetTask = p1 as MountainDialogFinishNetTask;
				if (mountainDialogFinishNetTask.rewardList.Count > 0)
				{
					ConfigDataMountainDialogEventInfo configDataMountainDialogEventInfo = ConfigDataLoader.Instance.GetConfigDataMountainDialogEventInfo(m_selctedEventInfo.EventId);
					m_rewardList.AddRange(mountainDialogFinishNetTask.rewardList);
					if (m_rewardList.Count > 0)
					{
						if (configDataMountainDialogEventInfo != null)
						{
							int dialogId = configDataMountainDialogEventInfo.Dialogs.get_Item(mountainDialogFinishNetTask.index).DialogId;
							if (ConfigDataLoader.Instance.GetConfigDataDialogueInfo(dialogId) != null)
							{
								DialogUITask.StartDialogUITask(dialogId, DialogCallType.Normal, (int num) =>
								{
									SetState(EState.Move3);
								});
							}
							else
							{
								SetState(EState.Move3);
							}
						}
						else
						{
							SetState(EState.Move3);
						}
					}
					else
					{
						End();
					}
				}
				else
				{
					End();
				}
			}
			else if (p1 is string)
			{
				if ((string)p1 == "Failed")
				{
					SetState(EState.ShowEventBtn);
				}
				else
				{
					End();
				}
			}
			else
			{
				End();
			}
		}
	}

	private void SetStateBySelectedEvent()
	{
		if (m_selctedEventInfo == null)
		{
			End();
			return;
		}
		switch (m_selctedEventInfo.EventType)
		{
		case MountainEventNodeType.MountainEventNodeType_Normal:
		case MountainEventNodeType.MountainEventNodeType_Better:
		case MountainEventNodeType.MountainEventNodeType_Best:
			SetState(EState.HandleDialog);
			break;
		case MountainEventNodeType.MountainEventNodeType_Pray:
			SetState(EState.HandlePray);
			break;
		case MountainEventNodeType.MountainEventNodeType_Shop:
			SetState(EState.HandleShop);
			break;
		case MountainEventNodeType.MountainEventNodeType_Lottery:
			SetState(EState.HandleLottery);
			break;
		}
	}

	private void CreateSceneObj()
	{
		switch (m_selctedEventInfo.EventType)
		{
		case MountainEventNodeType.MountainEventNodeType_Normal:
		case MountainEventNodeType.MountainEventNodeType_Better:
		case MountainEventNodeType.MountainEventNodeType_Best:
		{
			ConfigDataMountainDialogEventInfo configDataMountainDialogEventInfo = ConfigDataLoader.Instance.GetConfigDataMountainDialogEventInfo(m_selctedEventInfo.EventId);
			AddSceneObj(configDataMountainDialogEventInfo.ModelId, m_sceneObjPos);
			break;
		}
		case MountainEventNodeType.MountainEventNodeType_Pray:
		{
			ConfigDataMountainPrayEventInfo configDataMountainPrayEventInfo = ConfigDataLoader.Instance.GetConfigDataMountainPrayEventInfo(m_selctedEventInfo.EventId);
			AddSceneObj(configDataMountainPrayEventInfo.ModelId, m_sceneObjPos);
			break;
		}
		case MountainEventNodeType.MountainEventNodeType_Shop:
		{
			ConfigDataMountainShopEventInfo configDataMountainShopEventInfo = ConfigDataLoader.Instance.GetConfigDataMountainShopEventInfo(m_selctedEventInfo.EventId);
			AddSceneObj(configDataMountainShopEventInfo.ModelId, m_sceneObjPos);
			break;
		}
		case MountainEventNodeType.MountainEventNodeType_Lottery:
		{
			ConfigDataMountainLotteryEventInfo configDataMountainLotteryEventInfo = ConfigDataLoader.Instance.GetConfigDataMountainLotteryEventInfo(m_selctedEventInfo.EventId);
			AddSceneObj(configDataMountainLotteryEventInfo.ModelId, m_sceneObjPos);
			break;
		}
		}
	}
}
