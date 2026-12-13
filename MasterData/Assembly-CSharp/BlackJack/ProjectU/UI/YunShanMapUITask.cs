using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine.SceneManagement;

namespace BlackJack.ProjectU.UI;

public class YunShanMapUITask(string _1) : UITask(typeof(YunShanMapUITask).Name)
{
	private class YunShanMapMessageBase
	{
	}

	private class YunShanMapExpUpMessage : YunShanMapMessageBase
	{
		public int ToLevel;

		public int ToExp;
	}

	private class YunShanMapLevelUpMessage : YunShanMapMessageBase
	{
		public int Level;
	}

	private class YunShanMapNewSkillMessage : YunShanMapMessageBase
	{
		public int CharId;

		public int SkillId;

		public bool IsPassive;
	}

	private class YunShanMapMemberChangeMessage : YunShanMapMessageBase
	{
		public int CharId;

		public bool IsJoin;
	}

	private const string ParamKeyAreaId = "AreaId";

	private const string ParamKeyIsRespawn = "IsRespawn";

	private int m_areaId;

	private ConfigDataYunShanAreaInfo m_areaConfig;

	private bool m_isRespawn;

	private YunShanMapUIController m_mainCtrl;

	private YunShanMapSceneController m_sceneCtrl;

	private UnitySceneLayer m_unitySceneLayer;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "YunShanMapUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XuanYuanJianPrefab_ABS/XuanYuanJianFreeExploreUIPrefab.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = false,
			m_layerName = "YunShanMapSceneLayer",
			m_layerResPath = ""
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "YunShanMapUILayer",
			m_attachPath = "/",
			m_ctrlName = "YunShanMapUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.YunShanMapUIController")
		}
	};

	private bool m_messageQueueIsRunning;

	private Queue<YunShanMapMessageBase> m_messageQueue = new Queue<YunShanMapMessageBase>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static UITaskBase StartUITask(UIIntent _1, int _1, Action _1 = null)
	{
		return StartUITask(_1, _1, _1: false, _1);
	}

	public static UITaskBase StartUITask(UIIntent _1, int _1, bool _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(YunShanMapUITask).Name);
		uIIntentReturnable.SetParam("AreaId", _1);
		uIIntentReturnable.SetParam("IsRespawn", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as YunShanMapUIController;
		m_mainCtrl.SetButtonClickListener("m_backButton", OnClickClose);
		if (m_layerArray.Length > 1)
		{
			m_unitySceneLayer = m_layerArray[1] as UnitySceneLayer;
			m_sceneCtrl = GameObjectUtility.AddControllerToGameObject<YunShanMapSceneController>(m_unitySceneLayer.gameObject);
			m_sceneCtrl.Init(m_unitySceneLayer, m_areaId);
			m_sceneCtrl.EventOnHandleEvent += OnHandleEvent;
			m_sceneCtrl.EventOnResumeAll += OnSceneResumeAll;
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(m_unitySceneLayer.Scene);
		}
		if (m_sceneCtrl != null)
		{
			m_mainCtrl.m_joystick.EventOnDrag += m_sceneCtrl.StartMoveActor;
			m_mainCtrl.m_joystick.EventOnDragEnd += m_sceneCtrl.StopMoveActor;
			m_mainCtrl.SetButtonClickListener("m_progressButton", OnClickGetAreaReward);
			m_mainCtrl.EventOnClickCharacterItem += OnOpenCharacterList;
			m_mainCtrl.EventOnClickShowNextTips += ShowNextMessage;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine)
		{
			WorldMapUtil.HideScene();
			m_sceneCtrl.SpawnHeroActor(m_isRespawn);
			m_mainCtrl.InitState();
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true), _1: true, delegate
			{
				CheckTeamChange();
				m_sceneCtrl.ResumeAll("Init");
			});
		}
		m_mainCtrl.UpdateView(m_areaId);
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			CheckTeamChange();
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitFromIntent(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		return base.OnNewIntent(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
		Singleton<YunShanLocalDataManager>.Instance.FlushSave();
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		m_playerContext.EventOnGameServerDisconnected += OnGameSetverDisconnected;
	}

	protected override void UnregisterPlayerContextEvents()
	{
		base.UnregisterPlayerContextEvents();
		m_playerContext.EventOnGameServerDisconnected -= OnGameSetverDisconnected;
	}

	public void OnGameSetverDisconnected()
	{
		m_sceneCtrl.PauseAll("ServerDisconnected");
	}

	protected override void OnReconnectInitEnd()
	{
		base.OnReconnectInitEnd();
		if (State == TaskState.Running)
		{
			m_sceneCtrl.ResumeAll("ServerDisconnected");
			StartUpdatePipeLine();
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.Tick();
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.Tick(m_sceneCtrl != null && m_sceneCtrl.IsRunning);
		}
		TeamMessageTick();
		Singleton<YunShanLocalDataManager>.Instance.Tick();
	}

	private void InitFromIntent(UIIntent _1)
	{
		if (_1 is UIIntentReturnable uIIntentReturnable)
		{
			m_areaId = uIIntentReturnable.GetStructParam<int>("AreaId");
			m_isRespawn = uIIntentReturnable.GetStructParam<bool>("IsRespawn");
			m_areaConfig = ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(m_areaId);
			m_layerDescArray[1].m_layerResPath = ((m_areaConfig != null) ? m_areaConfig.ScenePath : "Assets/GameProject/RuntimeAssets/Scenes/YunShanSeries/Maps/YunShan_1_ABS/YunShan_1.unity");
			YunShanLocalDataManager.SetEntryId((m_areaConfig != null) ? m_areaConfig.EntryId : 0);
		}
	}

	private void OnSceneResumeAll()
	{
		m_mainCtrl.ResetJoystickState();
	}

	public static void HandleBattleEvent(int _1)
	{
		Singleton<HappeningManager>.Instance.StartBattleHappening(BattleType.BattleType_YunShan, _1);
	}

	private void OnHandleEvent(int _1)
	{
		ConfigDataYunShanEventInfo configDataYunShanEventInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(_1);
		if (configDataYunShanEventInfo != null && configDataYunShanEventInfo.Param > 0)
		{
			if (configDataYunShanEventInfo.TriggerType == YunShanEventTriggerType.YunShanEventTriggerType_Battle)
			{
				HandleBattleEvent(_1);
			}
			else if (configDataYunShanEventInfo.TriggerType == YunShanEventTriggerType.YunShanEventTriggerType_Dialogue)
			{
				DialogUITask.StartDialogUITask(configDataYunShanEventInfo.Param, DialogCallType.Normal, delegate
				{
					m_sceneCtrl.ResumeAll("HandleEvent");
					OnEventFinished(_1);
				});
			}
			else
			{
				if (configDataYunShanEventInfo.TriggerType != YunShanEventTriggerType.YunShanEventTriggerType_Puzzle)
				{
					return;
				}
				YunShanPuzzleUITask.StartUITask(configDataYunShanEventInfo.Param, (bool flag) =>
				{
					m_sceneCtrl.ResumeAll("HandleEvent");
					if (flag)
					{
						OnEventFinished(_1);
					}
				});
			}
		}
		else
		{
			Debug.LogError("[YunShanMapUITask] OnHandleEvent eventId = " + _1 + ", eventInfo == null or Param == 0");
			m_sceneCtrl.ResumeAll("HandleEvent");
		}
	}

	private void OnEventFinished(int _1)
	{
		if (m_areaConfig == null || YunShanUIUtility.CheckEventFinished(m_areaConfig.EntryId, _1))
		{
			return;
		}
		YunShanEventFinishNetTask yunShanEventFinishNetTask = new YunShanEventFinishNetTask(_1);
		yunShanEventFinishNetTask.EventOnStop += (Task task) =>
		{
			YunShanEventFinishNetTask yunShanEventFinishNetTask2 = task as YunShanEventFinishNetTask;
			if (yunShanEventFinishNetTask2.Result != 0)
			{
				TipWindowUITask.ShowTipWindow(yunShanEventFinishNetTask2.Result, TipWindowUITask.TipType.Normal);
			}
			else
			{
				m_sceneCtrl.UpdateAllEvent();
				if (yunShanEventFinishNetTask2.CompletedRewards.Count > 0)
				{
					m_sceneCtrl.PauseAll("GetEventReward");
					ShowRewardUITask.StartUITask(yunShanEventFinishNetTask2.CompletedRewards, _1: false, () =>
					{
						m_sceneCtrl.ResumeAll("GetEventReward");
						OnEventFinishedEnd(_1);
					});
				}
				else
				{
					OnEventFinishedEnd(_1);
				}
			}
		};
		yunShanEventFinishNetTask.Start();
	}

	private void OnEventFinishedEnd(int _1)
	{
		if (!CheckLastEventFinished(_1))
		{
			StartUpdatePipeLine();
			m_mainCtrl.OnEventFinishedEnd();
		}
	}

	private bool CheckLastEventFinished(int _1)
	{
		if (m_areaConfig == null)
		{
			return false;
		}
		if (_1 == m_areaConfig.LastEventId)
		{
			if (m_areaConfig.OutVideoID > 0)
			{
				YunShanBigMapUIUtil.PlayPv(m_areaConfig.OutVideoID, OnHandleReturn);
			}
			else
			{
				OnHandleReturn();
			}
			return true;
		}
		return false;
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		ConfigDataYunShanAreaInfo configDataYunShanAreaInfo = ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(m_areaId);
		AudioPlayUtility.PlayBackGroundMusic((configDataYunShanAreaInfo != null) ? configDataYunShanAreaInfo.BackgroundMusic : string.Empty);
	}

	private void OnHandleReturn()
	{
		Stop();
		ReturnPrevUITask();
		WorldMapUtil.ShowScene();
	}

	private void OnClickClose(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			OnHandleReturn();
		});
	}

	public void OnClickGetAreaReward(UIControllerBase _1)
	{
		if (YunShanUIUtility.CanGetAreaReward(m_areaId))
		{
			m_sceneCtrl.PauseAll("GetAreaReward");
			YunShanUIUtility.GetAreaReward(m_areaId, delegate
			{
				m_sceneCtrl.ResumeAll("GetAreaReward");
				StartUpdatePipeLine();
			});
		}
		else
		{
			m_sceneCtrl.PauseAll("RewardPreview");
			YunShanRewardPreviewUITask.StartUITask(CurrentIntent, m_areaId, () =>
			{
				m_sceneCtrl.ResumeAll("RewardPreview");
			});
		}
	}

	public void OnOpenCharacterList(int _1)
	{
		if (m_areaConfig != null)
		{
			m_sceneCtrl.PauseAll("OpenCharacterList");
			YunShanHeroInfoUITask.StartTask(CurrentIntent, m_areaConfig.EntryId, _1, YunShanHeroInfoUITask.UITab.BasicInfo, () =>
			{
				m_sceneCtrl.ResumeAll("OpenCharacterList");
			});
		}
	}

	private void CheckTeamChange()
	{
		int num = ((m_areaConfig != null) ? m_areaConfig.EntryId : 0);
		YunShanClientData yunShanClientData = GameStaticVar.gamePlayer._0024Tzd(num);
		int teamLevel = yunShanClientData.TeamLevel;
		int teamExp = yunShanClientData.TeamExp;
		List<int> teamMemberList = yunShanClientData.TeamMemberList;
		bool flag = false;
		GameStaticVar.gamePlayer._0024uZD(num, out var , out var _2);
		if (teamLevel !=  || teamExp != _2)
		{
			flag = true;
			if (teamLevel <= 0)
			{
				m_mainCtrl.SetLevelAndExp(, _2);
			}
			else
			{
				m_messageQueue.Enqueue(new YunShanMapExpUpMessage
				{
					ToLevel = ,
					ToExp = _2
				});
				for (int i = teamLevel + 1; i <= ; i++)
				{
					m_messageQueue.Enqueue(new YunShanMapLevelUpMessage
					{
						Level = i
					});
					foreach (YunShanActorInfo item in GameStaticVar.gamePlayer._0024Ozd(num))
					{
						if (!teamMemberList.Contains(item.CharId))
						{
							continue;
						}
						ConfigDataYunShanCharSkillInfo charSkillInfo = ConfigDataYunShanCharSkillInfo.GetCharSkillInfo(item.CharId, i);
						if (charSkillInfo != null && charSkillInfo.Level == i)
						{
							if (charSkillInfo.NewSkill > 0)
							{
								m_messageQueue.Enqueue(new YunShanMapNewSkillMessage
								{
									CharId = item.CharId,
									SkillId = charSkillInfo.NewSkill,
									IsPassive = false
								});
							}
							if (charSkillInfo.NewPassiveSkill > 0)
							{
								m_messageQueue.Enqueue(new YunShanMapNewSkillMessage
								{
									CharId = item.CharId,
									SkillId = charSkillInfo.NewPassiveSkill,
									IsPassive = true
								});
							}
						}
					}
				}
			}
		}
		if (teamMemberList.Count == 0)
		{
			flag = true;
		}
		else
		{
			foreach (int item2 in teamMemberList)
			{
				if (GameStaticVar.gamePlayer._0024ozd(num, item2) == null)
				{
					m_messageQueue.Enqueue(new YunShanMapMemberChangeMessage
					{
						CharId = item2,
						IsJoin = false
					});
					flag = true;
				}
			}
			foreach (YunShanActorInfo item3 in GameStaticVar.gamePlayer._0024Ozd(num))
			{
				int charId = item3.CharId;
				if (!teamMemberList.Contains(charId))
				{
					m_messageQueue.Enqueue(new YunShanMapMemberChangeMessage
					{
						CharId = charId,
						IsJoin = true
					});
					flag = true;
				}
			}
		}
		if (flag)
		{
			yunShanClientData.TeamLevel = ;
			yunShanClientData.TeamExp = _2;
			yunShanClientData.TeamMemberList.Clear();
			foreach (YunShanActorInfo item4 in GameStaticVar.gamePlayer._0024Ozd(num))
			{
				yunShanClientData.TeamMemberList.Add(item4.CharId);
			}
			m_playerContext.SendYunShanUploadClientDataReq(num, yunShanClientData);
		}
		if (m_messageQueue.Count == 0)
		{
			Singleton<EventManager>.Instance._0024RNb(EventID.YunShanEventEnd);
		}
	}

	private void TeamMessageTick()
	{
		if (!m_messageQueueIsRunning && m_messageQueue.Count > 0)
		{
			m_messageQueueIsRunning = true;
			m_sceneCtrl.PauseAll("MessageQueue");
			ShowNextMessage();
		}
	}

	private void ShowNextMessage()
	{
		if (m_messageQueue.Count > 0)
		{
			ShowMessage(m_messageQueue.Dequeue());
			return;
		}
		m_messageQueueIsRunning = false;
		m_sceneCtrl.ResumeAll("MessageQueue");
		m_mainCtrl.HideAllMessageTips();
		Singleton<EventManager>.Instance._0024RNb(EventID.YunShanEventEnd);
	}

	private void ShowMessage(YunShanMapMessageBase _1)
	{
		UIProcess uIProcess = null;
		if (_1 is YunShanMapLevelUpMessage)
		{
			YunShanMapLevelUpMessage yunShanMapLevelUpMessage = _1 as YunShanMapLevelUpMessage;
			uIProcess = m_mainCtrl.CreateLevelUpProcess(yunShanMapLevelUpMessage.Level);
		}
		else if (_1 is YunShanMapNewSkillMessage)
		{
			YunShanMapNewSkillMessage yunShanMapNewSkillMessage = _1 as YunShanMapNewSkillMessage;
			uIProcess = m_mainCtrl.CreateNewSkillProcess(yunShanMapNewSkillMessage.CharId, yunShanMapNewSkillMessage.SkillId, yunShanMapNewSkillMessage.IsPassive);
		}
		else if (_1 is YunShanMapMemberChangeMessage)
		{
			YunShanMapMemberChangeMessage yunShanMapMemberChangeMessage = _1 as YunShanMapMemberChangeMessage;
			uIProcess = m_mainCtrl.CreateTeamChangeProcess(yunShanMapMemberChangeMessage.CharId, yunShanMapMemberChangeMessage.IsJoin);
		}
		else if (_1 is YunShanMapExpUpMessage)
		{
			YunShanMapExpUpMessage yunShanMapExpUpMessage = _1 as YunShanMapExpUpMessage;
			uIProcess = m_mainCtrl.CreateExpUpProcess(yunShanMapExpUpMessage.ToLevel, yunShanMapExpUpMessage.ToExp);
		}
		if (uIProcess != null)
		{
			PlayUIProcess(uIProcess);
		}
		else
		{
			ShowNextMessage();
		}
	}
}
