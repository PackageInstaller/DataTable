using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.ActivityCamp;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.TeamCamp;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TeamReadyUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TeamReadyUILayer",
			m_layerResPath = ConstDefine.m_teamReadyUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TeamReadyUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TeamReadyUIController"),
			m_ctrlName = "TeamReadyUIController"
		}
	};

	private bool m_isLoadingClosed;

	private bool m_needUpdateScene;

	private TeamReadyUIController m_mainCtrl;

	private TeamCampSceneTask m_sceneTask;

	private List<ISectionTeamMember> m_teamMemberList = new List<ISectionTeamMember>();

	private ISectionTeam m_team;

	private bool m_hasReturnIntent;

	private bool m_needReturnCamp;

	private bool m_canHandleReceive;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	private bool isStayAtTeam => GameStaticVar.gamePlayer._0024oyD();

	public static UITaskBase StartTask(UIIntent _1, ISectionTeam _1)
	{
		Action action = () =>
		{
			UIManager.Instance.PauseUITaskByGroup(4);
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(TeamReadyUITask).Name);
			uIIntentReturnable.SetParam("team", _1);
			uIIntentReturnable.SetParam("hasReturnIntent", _1 != null);
			UIManager.Instance.StartUITask(uIIntentReturnable, true);
		};
		return LoadingUITask.StartLoadingUITask(LoadingType.Normal, action);
	}

	public TeamReadyUITask(string _1)
		: base(_1)
	{
		RegisterListener();
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.Team);
		}
		AudioPlayUtility.PlayBackGroundMusic("BGM_WorldMap_2");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.Team);
		}
		AudioPlayUtility.PlayBackGroundMusic("BGM_WorldMap_2");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	protected override void OnPause()
	{
		m_canHandleReceive = false;
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.Team);
		}
		ChatUITask.StopUITask();
		base.OnPause();
	}

	protected override void OnStop()
	{
		m_canHandleReceive = false;
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.Team);
		}
		ChatUITask.StopUITask();
		base.OnStop();
	}

	private void AnalyzeIntent(UIIntentCustom _1)
	{
		m_team = _1.GetClassParam<ISectionTeam>("team");
		m_hasReturnIntent = _1.GetStructParam<bool>("hasReturnIntent");
		m_teamMemberList.Clear();
		m_teamMemberList.AddRange(m_team._0024Bid());
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as TeamReadyUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnReturnBtnClicked = OnReturnBtnClicked;
			m_mainCtrl.actionOnStartBtnClicked = OnStartBtnClicked;
			m_mainCtrl.actionOnChangeSlotIndex = OnChangeSlotIndex;
			m_mainCtrl.funcOnGetSlotIndex = OnGetSlotIndex;
			TeamReadyUIController mainCtrl = m_mainCtrl;
			mainCtrl.actionOnStayInTeamToggleClick = (Action)Delegate.Combine(mainCtrl.actionOnStayInTeamToggleClick, new Action(OnStayInTeamToggleClick));
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnReturnBtnClicked = null;
			m_mainCtrl.actionOnStartBtnClicked = null;
			m_mainCtrl.actionOnChangeSlotIndex = null;
			m_mainCtrl.funcOnGetSlotIndex = null;
			m_mainCtrl.actionOnStayInTeamToggleClick = null;
		}
		UnregisterListener();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 90);
	}

	private void RegisterListener()
	{
		if (PlayerContextBase.GetInstance() is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTeamMemberJoinNtf += OnTeamMemberJoin;
			projectUPlayerContext.EventOnTeamMemberQuitNtf += OnTeamMemberQuit;
			projectUPlayerContext.EventOnTeamMemberPositionChangeNtf += OnTeamMemberPositionChange;
			projectUPlayerContext.EventOnTeamSelfKickOutNtf += OnTeamSelfKickOut;
			projectUPlayerContext.EventOnGameSessionEnterNtf += OnGameSessionEnter;
			projectUPlayerContext.EventOnReceiveChatMsg += OnTeamChannelMessageNtf;
			projectUPlayerContext.EventOnTeamMemberReadyStatusNtf += OnTeamMemberReadyStatusNtf;
		}
		Singleton<EventManager>.Instance._0024qNb(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
	}

	private void UnregisterListener()
	{
		if (PlayerContextBase.GetInstance() is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTeamMemberJoinNtf -= OnTeamMemberJoin;
			projectUPlayerContext.EventOnTeamMemberQuitNtf -= OnTeamMemberQuit;
			projectUPlayerContext.EventOnTeamMemberPositionChangeNtf -= OnTeamMemberPositionChange;
			projectUPlayerContext.EventOnTeamSelfKickOutNtf -= OnTeamSelfKickOut;
			projectUPlayerContext.EventOnGameSessionEnterNtf -= OnGameSessionEnter;
			projectUPlayerContext.EventOnReceiveChatMsg -= OnTeamChannelMessageNtf;
			projectUPlayerContext.EventOnTeamMemberReadyStatusNtf -= OnTeamMemberReadyStatusNtf;
		}
		Singleton<EventManager>.Instance._0024SNb(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
	}

	protected override void UpdateView()
	{
		if (WorldMapUtil.CurrentStateIsCamp)
		{
			if (CampMapTask.Instance != null)
			{
				m_needReturnCamp = true;
				CampMapTask.Instance.Pause();
			}
		}
		else if (WorldMapUtil.CurrentStateIsActivityCamp)
		{
			if (ActivityCampMapTask.Instance != null)
			{
				m_needReturnCamp = true;
				ActivityCampMapTask.Instance.Pause();
			}
		}
		else
		{
			m_needReturnCamp = false;
			WorldMapTask.PauseTask();
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.SetStartBtnInteractable(_1: true);
			m_mainCtrl.ResetCtrl();
			m_isLoadingClosed = false;
			m_sceneTask = TaskManager.Instance.FindTaskByName<TeamCampSceneTask>(typeof(TeamCampSceneTask).Name);
			if (m_sceneTask == null)
			{
				m_sceneTask = new TeamCampSceneTask(typeof(TeamCampSceneTask).Name);
				m_sceneTask.Start();
			}
			else
			{
				m_sceneTask.SetActive(_1: true);
				m_sceneTask.ResetAllSlots();
			}
		}
		m_mainCtrl.UpdateView(m_team);
		m_needUpdateScene = true;
		m_mainCtrl.SetStayInTeamToggle(isStayAtTeam);
	}

	private void OnReconnectPlayerInfoInitEnd()
	{
		if (State == TaskState.Running)
		{
			TeamInfoGetNetTask netTask = new TeamInfoGetNetTask();
			netTask.Start(() =>
			{
				RefreshTeamState(netTask.team);
			});
		}
	}

	private void OnTeamMemberJoin(ISectionTeamMember _1)
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.AddPlayer(_1);
		}
		if (m_sceneTask != null)
		{
			m_sceneTask.AddPlayer(_1);
		}
		m_teamMemberList.Add(_1);
	}

	private void OnTeamMemberQuit(ISectionTeamMember _1)
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.RemovePlayer(_1);
		}
		if (m_sceneTask != null)
		{
			m_sceneTask.RemovePlayer(_1);
		}
		m_teamMemberList.Remove(_1);
	}

	private void OnTeamMemberPositionChange()
	{
		if (PlayerContextBase.GetInstance() is ProjectUPlayerContext projectUPlayerContext)
		{
			m_team = projectUPlayerContext.GamePlayer._0024jCD();
			m_teamMemberList.Clear();
			m_teamMemberList.AddRange(m_team._0024Bid());
			StartUpdatePipeLine();
		}
	}

	private void OnTeamSelfKickOut(TeamKickOutReason _1)
	{
		HandleReturn();
	}

	private void OnGameSessionEnter(ulong _1, int _1)
	{
		if (!m_canHandleReceive)
		{
			return;
		}
		SendGameSessionInitInfoGetReqNetTask sendGameSessionInitInfoGetReqNetTask = new SendGameSessionInitInfoGetReqNetTask(_1);
		sendGameSessionInitInfoGetReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is SendGameSessionInitInfoGetReqNetTask sendGameSessionInitInfoGetReqNetTask2))
			{
				Debug.LogError("SendGameSessionInitInfoGetReqNetTask == null");
			}
			else if (sendGameSessionInitInfoGetReqNetTask2.IsNetworkError)
			{
				Debug.LogError("SendGameSessionInitInfoGetReqNetTask.IsNetworkError");
			}
			else if (sendGameSessionInitInfoGetReqNetTask2.Result == 0)
			{
				Singleton<BattleManager>.Instance.StartBattleByGameSession();
			}
		};
		sendGameSessionInitInfoGetReqNetTask.Start();
	}

	private void OnTeamChannelMessageNtf(ChatChannelType _1, ChatInfo _1)
	{
		if (!(m_mainCtrl == null) && _1 == ChatChannelType.Team)
		{
			m_mainCtrl.HandleTeamChatMessage(_1);
		}
	}

	private void OnTeamMemberReadyStatusNtf(ISectionTeamMember _1)
	{
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.RefreshPlayer(_1);
			if (IsHostLeader())
			{
				m_mainCtrl.SetStartBtnState(TeamReadyUIController.EStartBtnState.Start);
			}
			else if (IsHostReady())
			{
				m_mainCtrl.SetStartBtnState(TeamReadyUIController.EStartBtnState.CancelReady);
			}
			else
			{
				m_mainCtrl.SetStartBtnState(TeamReadyUIController.EStartBtnState.Ready);
			}
		}
	}

	private void OnReturnBtnClicked()
	{
		TeamQuitNetTask netTask = new TeamQuitNetTask();
		netTask.Start(() =>
		{
			if (netTask.Result != 6025)
			{
				HandleReturn();
			}
		});
	}

	private void OnStartBtnClicked()
	{
		if (IsHostLeader())
		{
			if (m_teamMemberList.Count > 1)
			{
				TeamBattleStartNetTask netTask = new TeamBattleStartNetTask();
				m_mainCtrl.SetStartBtnInteractable(_1: false);
				netTask.Start(() =>
				{
					m_mainCtrl.SetStartBtnInteractable(_1: true);
					if (netTask.Result != 0)
					{
						CommonUtility.ShowErroCodesStringInfoAndSpecial(netTask.Result);
					}
					else
					{
						Debug.LogError("TeamBattleStartNetTask");
					}
				});
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SingleCanNotGoFight);
			}
			return;
		}
		if (!IsHostReady())
		{
			TeamGetReadyNetTask netTask2 = new TeamGetReadyNetTask();
			m_mainCtrl.SetStartBtnInteractable(_1: false);
			netTask2.Start(() =>
			{
				m_mainCtrl.SetStartBtnInteractable(_1: true);
				if (netTask2.Result != 0)
				{
					CommonUtility.ShowErroCodesStringInfoAndSpecial(netTask2.Result);
				}
				else
				{
					Debug.LogError("TeamGetReadyNetTask");
				}
			});
			return;
		}
		TeamCancelReadyNetTask netTask3 = new TeamCancelReadyNetTask();
		m_mainCtrl.SetStartBtnInteractable(_1: false);
		netTask3.Start(() =>
		{
			m_mainCtrl.SetStartBtnInteractable(_1: true);
			if (netTask3.Result != 0)
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(netTask3.Result);
			}
			else
			{
				Debug.LogError("TeamCancelReadyNetTask");
			}
		});
	}

	private void OnChangeSlotIndex(int _1, int _1)
	{
		if (_1 < 0 || _1 < 0)
		{
			return;
		}
		List<TeamMemberPositionInfo> list = new List<TeamMemberPositionInfo>();
		foreach (ISectionTeamMember teamMember in m_teamMemberList)
		{
			TeamMemberPositionInfo teamMemberPositionInfo = new TeamMemberPositionInfo();
			if (teamMember.Position == _1)
			{
				teamMemberPositionInfo.UserId = teamMember.UserId;
				teamMemberPositionInfo.Position = _1;
			}
			else if (teamMember.Position == _1)
			{
				teamMemberPositionInfo.UserId = teamMember.UserId;
				teamMemberPositionInfo.Position = _1;
			}
			else
			{
				teamMemberPositionInfo.UserId = teamMember.UserId;
				teamMemberPositionInfo.Position = teamMember.Position;
			}
			list.Add(teamMemberPositionInfo);
		}
		new TeamMemberPositionChangeNetTask(list).Start(() =>
		{
			OnTeamMemberPositionChange();
		});
	}

	private int OnGetSlotIndex(Vector2 _1)
	{
		if (m_sceneTask != null)
		{
			return m_sceneTask.GetSlotIndex(_1);
		}
		return -1;
	}

	private void OnStayInTeamToggleClick()
	{
		new TeamChangeStayFlagNetTask(!isStayAtTeam).Start(() =>
		{
			m_mainCtrl.SetStayInTeamToggle(isStayAtTeam);
		});
	}

	private void HandleReturn()
	{
		Action action = () =>
		{
			TaskManager.Instance.StopTaskWithTaskName(typeof(TeamInviteListUITask).Name);
			Pause();
			if (m_hasReturnIntent)
			{
				ReturnPrevUITask();
			}
			else
			{
				UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(new UIIntentReturnable(new UIIntentReturnable(null, typeof(WorldMapUITask).Name), typeof(UnchartedUITask).Name), typeof(TeamSelectUITask).Name);
				UIManager.Instance.StartUITask(uIIntentReturnable);
			}
			if (CommonUITask.Instance.EnterMapType != EnterMapType.Home)
			{
				if (CommonUITask.Instance.EnterMapType == EnterMapType.World)
				{
					WorldMapTask.StartTask();
				}
				else if (CampMapTask.Instance != null)
				{
					CampMapTask.Instance.mSceneChanged = false;
					CampMapTask.Instance.Resume();
					CampMapTask.Instance.OnReturn();
				}
			}
			TeamCampSceneTask.StopTask();
			LoadingUITask.StopLoadingUITask();
		};
		LoadingUITask.StartLoadingUITask(LoadingType.Normal, action);
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_sceneTask != null && m_sceneTask.isLoadComplete && !m_isLoadingClosed)
		{
			m_isLoadingClosed = true;
			m_sceneTask.ResetAllSlots();
			LoadingUITask.StopLoadingUITask();
		}
		if (m_isLoadingClosed && m_needUpdateScene)
		{
			m_needUpdateScene = false;
			RefreshTeamState(m_team);
			m_canHandleReceive = true;
		}
	}

	private void RefreshTeamState(ISectionTeam _1)
	{
		if (Singleton<BattleManager>.HasInstance)
		{
			return;
		}
		if (GameStaticVar.gamePlayer._0024UJd())
		{
			ulong num = GameStaticVar.gamePlayer._0024TJd();
			SendAndEnterTeamBattle(num);
		}
		else if (!GameStaticVar.gamePlayer._0024nyD() || _1 == null)
		{
			Debug.LogError("TeamReadyUITask:UpdateView 队伍已经解散");
			HandleReturn();
		}
		else if (m_sceneTask != null)
		{
			m_team = _1;
			m_sceneTask.SetTeam(_1);
			if (m_mainCtrl != null)
			{
				m_mainCtrl.UpdateView(_1);
			}
		}
	}

	private void SendAndEnterTeamBattle(ulong _1)
	{
		SendGameSessionInitInfoGetReqNetTask sendGameSessionInitInfoGetReqNetTask = new SendGameSessionInitInfoGetReqNetTask(_1);
		sendGameSessionInitInfoGetReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is SendGameSessionInitInfoGetReqNetTask sendGameSessionInitInfoGetReqNetTask2))
			{
				Debug.LogError("SendGameSessionInitInfoGetReqNetTask == null");
			}
			else if (sendGameSessionInitInfoGetReqNetTask2.IsNetworkError)
			{
				Debug.LogError("SendGameSessionInitInfoGetReqNetTask.IsNetworkError");
			}
			else if (sendGameSessionInitInfoGetReqNetTask2.Result == 0)
			{
				Singleton<BattleManager>.Instance.StartBattleByGameSession(_1: true);
			}
		};
		sendGameSessionInitInfoGetReqNetTask.Start();
	}

	private bool IsHostReady()
	{
		bool result = false;
		IEnumerator<ISectionTeamMember> enumerator = m_team._0024Bid().GetEnumerator();
		while (enumerator.MoveNext())
		{
			ISectionTeamMember current = enumerator.Current;
			if (current != null && current.UserId == GameStaticVar.gamePlayer._0024ojD())
			{
				result = current.IsReady;
				break;
			}
		}
		enumerator.Dispose();
		return result;
	}

	private bool IsHostLeader()
	{
		return m_team._0024Iid(GameStaticVar.gamePlayer._0024ojD());
	}
}
