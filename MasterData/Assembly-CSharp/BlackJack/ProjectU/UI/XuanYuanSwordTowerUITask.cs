using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.Comp.Base.ClimbTower;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class XuanYuanSwordTowerUITask(string _1) : UITask(m_sXuanYuanSwordTowerTaskName)
{
	private XuanYuanSwordTowerUIController m_mainCtrl;

	private XuanYuanSwordTower3DController m_3DCtrl;

	private XuanYuanWayPointSelectUIController m_waypointSelectCtrl;

	private XuanYuanSwordTowerClimbTimeline m_climbTimelineCmp;

	private static readonly string m_towerIdkey = "towerkey";

	private static readonly string m_towerFromBattleKey = "towerfrom";

	public static readonly string m_sXuanYuanSwordTowerTaskName = "XuanYuanSwordTowerUITask";

	private readonly LayerDesc[] m_layers = new LayerDesc[3]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "XuanYuanSwordTowerUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XuanYuanSword_ABS/XuanYuanJianUIPrefab.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = false,
			m_layerName = "XuanYuanSwordTower3DLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XuanYuanSword_ABS/XuanYuanJianTower3D.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "XuanYuanSwordTowerTipLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XuanYuanSword_ABS/XuanYuanJianTipPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_ctrlDescs = new UIControllerDesc[3]
	{
		new UIControllerDesc
		{
			m_ctrlName = "XuanYuanSwordTowerUIController",
			m_attachLayerName = "XuanYuanSwordTowerUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XuanYuanSwordTowerUIController")
		},
		new UIControllerDesc
		{
			m_ctrlName = "XuanYuanSwordTower3DController",
			m_attachLayerName = "XuanYuanSwordTower3DLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XuanYuanSwordTower3DController")
		},
		new UIControllerDesc
		{
			m_ctrlName = "XuanYuanWayPointSelectUIController",
			m_attachLayerName = "XuanYuanSwordTowerTipLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XuanYuanWayPointSelectUIController")
		}
	};

	public XuanYuanSwordTowerContext m_contextCmp { get; private set; }

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrlDescs;

	public static void StartTaskFromTeam(int _1, UIIntent _1 = null, Action<bool> _1 = null)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, m_sXuanYuanSwordTowerTaskName);
			uIIntentReturnable.SetParam(m_towerIdkey, _1);
			UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, (bool flag) =>
			{
				if (!flag)
				{
					CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				}
				if (!flag && _1 != null)
				{
					_1(obj: false);
				}
			}, _1: true, _1, () =>
			{
				UIUtility.FindUITaskWithType(typeof(XuanYuanSwordTowerUITask)).ReturnFromRedirectPipLineOnLoadAllResCompleted();
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			});
		});
	}

	public static UITaskBase StartTaskFromBattle(int _1, UIIntent _1 = null, Action<bool> _1 = null)
	{
		if (XuanYuanSwordTowerEvents.IsLastWaypointComplete(_1))
		{
			return UIManager.Instance.StartUITask(_1, _1: true, _1: false, null, _1);
		}
		return StartTask(_1, _1, _1: true, _1);
	}

	public static XuanYuanSwordTowerUITask StartTask(int _1, UIIntent _1 = null, bool _1 = false, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, m_sXuanYuanSwordTowerTaskName);
		uIIntentReturnable.SetParam(m_towerIdkey, _1);
		uIIntentReturnable.SetParam(m_towerFromBattleKey, _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) as XuanYuanSwordTowerUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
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

	public override void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			UIIntentReturnable retIntent = _1 as UIIntentReturnable;
			int structParam = retIntent.GetStructParam<int>(m_towerIdkey);
			IClimbTowerGame climbTowerGame = projectUPlayerContext.GamePlayer._0024OID(structParam);
			if (climbTowerGame == null)
			{
				List<int> selectHeroIds = XuanYuanSwordTowerClimbData.Instance.SelectHeroIds;
				int selectDifficulty = XuanYuanSwordTowerClimbData.Instance.SelectDifficulty;
				List<int> selectRestrictIds = XuanYuanSwordTowerClimbData.Instance.SelectRestrictIds;
				int _2 = 0;
				bool flag = projectUPlayerContext.GamePlayer._0024qID(structParam, selectHeroIds, selectDifficulty, selectRestrictIds, out _2);
				if (!flag)
				{
					CommonUtility.ShowErroCodesStringInfoAndSpecial(_2);
				}
				if (selectHeroIds == null || !flag)
				{
					if (_1 != null)
					{
						_1(obj: false);
					}
					return;
				}
				ClimbTowerStartTowerGameReqNetTask climbTowerStartTowerGameReqNetTask = new ClimbTowerStartTowerGameReqNetTask(structParam, selectHeroIds, selectDifficulty, selectRestrictIds);
				climbTowerStartTowerGameReqNetTask.EventOnStop += (Task task) =>
				{
					ClimbTowerStartTowerGameReqNetTask climbTowerStartTowerGameReqNetTask2 = task as ClimbTowerStartTowerGameReqNetTask;
					if (climbTowerStartTowerGameReqNetTask2.Result != 0)
					{
						CommonUtility.ShowErroCodesStringInfoAndSpecial(climbTowerStartTowerGameReqNetTask2.Result);
						if (_1 != null)
						{
							_1(obj: false);
						}
					}
					else
					{
						retIntent.SetParam("starttower", true);
						if (_1 != null)
						{
							_1(obj: true);
						}
					}
				};
				climbTowerStartTowerGameReqNetTask.Start();
			}
			else if (_1 != null)
			{
				_1(obj: true);
			}
		}
		else if (_1 != null)
		{
			_1(obj: false);
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_contextCmp = m_uiCtrlArray[0].gameObject.AddComponent<XuanYuanSwordTowerContext>();
		m_climbTimelineCmp = m_uiCtrlArray[0].gameObject.AddComponent<XuanYuanSwordTowerClimbTimeline>();
		m_mainCtrl = m_uiCtrlArray[0] as XuanYuanSwordTowerUIController;
		m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
		m_mainCtrl.SetButtonClickListener("m_detailBtn", OnDetailBtnClick);
		m_mainCtrl.SetButtonClickListener("m_cancelBtn", OnCancelBtnClick);
		m_mainCtrl.SetButtonClickListener("m_reviveBtn", OnReviveBtnClick);
		m_mainCtrl.eventOnWaypointClick += OnEventWaypointClick;
		m_3DCtrl = m_uiCtrlArray[1] as XuanYuanSwordTower3DController;
		m_climbTimelineCmp.InitCmps(m_mainCtrl, m_3DCtrl, m_contextCmp);
		m_waypointSelectCtrl = m_uiCtrlArray[2] as XuanYuanWayPointSelectUIController;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		if (m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[1]);
		}
		if (m_layerArray[2].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[2]);
			m_layerArray[2].LayerPrefabRoot.SetActive(value: false);
		}
	}

	protected override void UpdateView()
	{
		UIIntentReturnable uIIntentReturnable = m_currIntent as UIIntentReturnable;
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			m_3DCtrl.StartOrResume();
			XuanYuanSwordTowerClimbData.Instance.StartedNewGame(uIIntentReturnable.GetStructParam<int>(m_towerIdkey));
			if (uIIntentReturnable.GetStructParam<bool>("starttower"))
			{
				uIIntentReturnable.RemoveParam("starttower");
				m_mainCtrl.ShowEnterTowerResource(uIIntentReturnable.GetStructParam<int>(m_towerIdkey));
			}
		}
		UpdateTowerContext(uIIntentReturnable.GetStructParam<int>(m_towerIdkey));
		UpdateWayPointView(_1: true);
		if (uIIntentReturnable.GetStructParam<bool>(m_towerFromBattleKey))
		{
			uIIntentReturnable.RemoveParam(m_towerFromBattleKey);
			if (!XuanYuanSwordTowerEvents.IsInBattleEvent(m_contextCmp.m_towerId))
			{
				CheckAndExecuteEvent();
			}
		}
	}

	public void ReflashTower()
	{
		if (State == TaskState.Running)
		{
			if (XuanYuanSwordTowerEvents.IsLastWaypointComplete(m_contextCmp.m_towerId))
			{
				OnCloseBtnClick(null);
			}
			else
			{
				StartUpdatePipeLine();
			}
		}
	}

	public void CheckAndExecuteEvent(int _1 = 0, int _1 = 0, string _1 = "")
	{
		IClimbTowerGame climbTowerGame = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024OID(m_contextCmp.m_towerId) : null);
		ClimbTowerEventInfo climbTowerEventInfo = climbTowerGame?.GetCurrEventInfo();
		int num = climbTowerEventInfo?.EventId ?? 0;
		int num2 = climbTowerGame?.GetTowerId() ?? m_contextCmp.m_towerId;
		int num3 = climbTowerGame?.GetCurrWayPointId() ?? 0;
		bool flag = climbTowerEventInfo?.IsCompleted ?? true;
		bool flag2 = XuanYuanSwordTowerEvents.IsLastWaypointComplete(m_contextCmp.m_towerId);
		Debug.Log($"事件：towerid={num2},cwayid={m_contextCmp.m_waypointId},swayid={num3},ceventid={m_contextCmp.m_waypointEventId},seventid={num},feventid={_1},eventcomplete={flag},towercomplete={flag2}");
		UpdateTowerContext(m_contextCmp.m_towerId);
		if (flag2)
		{
			OnCloseBtnClick(null);
		}
		else if (flag)
		{
			ShowAreaEffect();
			UpdateWayPointView();
		}
		else
		{
			XuanYuanSwordTowerEvents.ExecuteEvent(num2, num3, num);
		}
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		Pause();
		LoadingUITask.StartLoadingUITask(LoadingType.Normal, () =>
		{
			ReturnPrevUITask();
		});
	}

	private void OnDetailBtnClick(UIControllerBase _1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			Pause();
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(m_currIntent, typeof(XYSTeamDetailUITask).Name);
			uIIntentReturnable.SetParam("IsInTowerClimb", 1);
			XYSTeamDetailUITask.StartUITask(uIIntentReturnable);
		}, FadeStyle.Black, -1f, 0f);
	}

	private void OnCancelBtnClick(UIControllerBase _1)
	{
		MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_XuanYuanTowerResetTower), () =>
		{
			ClimbTowerQuitTowerGameReqNetTask climbTowerQuitTowerGameReqNetTask = new ClimbTowerQuitTowerGameReqNetTask(m_contextCmp.m_towerId);
			climbTowerQuitTowerGameReqNetTask.EventOnStop += (Task task) =>
			{
				ClimbTowerQuitTowerGameReqNetTask climbTowerQuitTowerGameReqNetTask2 = task as ClimbTowerQuitTowerGameReqNetTask;
				if (climbTowerQuitTowerGameReqNetTask2.Result != 0)
				{
					CommonUtility.ShowErroCodesStringInfoAndSpecial(climbTowerQuitTowerGameReqNetTask2.Result);
					ReflashTower();
				}
				else
				{
					OnCloseBtnClick(null);
				}
			};
			climbTowerQuitTowerGameReqNetTask.Start();
		}, null);
	}

	private void OnReviveBtnClick(UIControllerBase _1)
	{
		if (!XuanYuanSwordTowerEvents.CanReviveChar(m_contextCmp.m_towerId))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_XuanYuanTowerReviveNone);
		}
		else
		{
			MessageBox.Show(StringTableId.StringTableId_XuanYuanTowerReviveTip, SendReviveMsg, null);
		}
	}

	private void SendReviveMsg()
	{
		ClimbTowerReviveCharacterReqNetTask climbTowerReviveCharacterReqNetTask = new ClimbTowerReviveCharacterReqNetTask(m_contextCmp.m_towerId);
		climbTowerReviveCharacterReqNetTask.EventOnStop += (Task task) =>
		{
			ClimbTowerReviveCharacterReqNetTask climbTowerReviveCharacterReqNetTask2 = task as ClimbTowerReviveCharacterReqNetTask;
			if (climbTowerReviveCharacterReqNetTask2.Result != 0)
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(climbTowerReviveCharacterReqNetTask2.Result);
				ReflashTower();
			}
			else
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(climbTowerReviveCharacterReqNetTask2.m_charId);
				if (configDataCharacterInfo != null)
				{
					TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_XuanYuanTowerReviveSuccess), ConfigDataUtils._0024kGb(configDataCharacterInfo.NameStrKey)));
				}
				m_mainCtrl.UpdateCurrency(_1: true);
			}
		};
		climbTowerReviveCharacterReqNetTask.Start();
	}

	private void OnEventWaypointClick(ClimbTowerWayPointInitInfo _1, Vector3 _1, Vector2 _1)
	{
		IClimbTowerGame climbTowerGame = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024OID(m_contextCmp.m_towerId) : null);
		bool flag = XuanYuanSwordTowerEvents.IsLastWaypointComplete(m_contextCmp.m_towerId);
		ClimbTowerEventInfo climbTowerEventInfo = climbTowerGame?.GetCurrEventInfo();
		if (flag)
		{
			OnCloseBtnClick(null);
		}
		else if (climbTowerEventInfo != null && !climbTowerEventInfo.IsCompleted && _1.WayPointId == climbTowerGame.GetCurrWayPointId())
		{
			if (XuanYuanSwordTowerEvents.IsInBattleEvent(m_contextCmp.m_towerId))
			{
				ClimbTowerWayPointInitInfo climbTowerWayPointInitInfo = new ClimbTowerWayPointInitInfo();
				climbTowerWayPointInitInfo.WayPointId = climbTowerGame.GetCurrWayPointId();
				climbTowerWayPointInitInfo.InitEventId = climbTowerEventInfo.EventId;
				m_mainCtrl.GetCenterWaypointInfo(out var _2, out var _3);
				m_waypointSelectCtrl.UpdateView(climbTowerWayPointInitInfo, _2, _3, OnWayPointConfirmClick2ExecuteEvent);
				return;
			}
			CommonUIStateEffectProcess commonUIStateEffectProcess = m_mainCtrl.PlayEnterWayPointDisappearState(m_contextCmp.m_waypointId);
			if (commonUIStateEffectProcess != null)
			{
				PlayUIProcess(commonUIStateEffectProcess, _1: true, (UIProcess uIProcess, bool flag2) =>
				{
					EnterWayPointDisappearStateEnd(flag2);
				});
			}
			else
			{
				EnterWayPointDisappearStateEnd(_1: true);
			}
		}
		else
		{
			m_waypointSelectCtrl.UpdateView(_1, _1, _1, OnWayPointConfirmClick);
		}
	}

	private void OnWayPointConfirmClick(UIControllerBase _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			int _2 = 0;
			if (!projectUPlayerContext.GamePlayer._0024sID(m_contextCmp.m_towerId, m_waypointSelectCtrl.WaypointInfo.WayPointId, out _2))
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(_2);
				m_waypointSelectCtrl.OnCloseBtnClick();
				ReflashTower();
			}
			else
			{
				ClimbTowerEnterWayPointReqNetTask climbTowerEnterWayPointReqNetTask = new ClimbTowerEnterWayPointReqNetTask(m_contextCmp.m_towerId, m_waypointSelectCtrl.WaypointInfo.WayPointId);
				climbTowerEnterWayPointReqNetTask.EventOnStop += EnterWayPointReqNetTaskStop;
				climbTowerEnterWayPointReqNetTask.Start();
			}
		}
	}

	private void OnWayPointConfirmClick2ExecuteEvent(UIControllerBase _1)
	{
		CommonUIStateEffectProcess commonUIStateEffectProcess = m_mainCtrl.PlayEnterWayPointDisappearState(m_contextCmp.m_waypointId);
		if (commonUIStateEffectProcess != null)
		{
			PlayUIProcess(commonUIStateEffectProcess, _1: true, (UIProcess uIProcess, bool flag) =>
			{
				EnterWayPointDisappearStateEnd(flag);
			});
		}
		else
		{
			EnterWayPointDisappearStateEnd(_1: true);
		}
	}

	private void EnterWayPointReqNetTaskStop(Task _1)
	{
		ClimbTowerEnterWayPointReqNetTask climbTowerEnterWayPointReqNetTask = _1 as ClimbTowerEnterWayPointReqNetTask;
		m_waypointSelectCtrl.OnCloseBtnClick();
		if (climbTowerEnterWayPointReqNetTask.Result != 0)
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(climbTowerEnterWayPointReqNetTask.Result);
			ReflashTower();
			return;
		}
		UpdateTowerContext(m_contextCmp.m_towerId);
		CommonUIStateEffectProcess commonUIStateEffectProcess = m_mainCtrl.PlayEnterWayPointDisappearState(m_contextCmp.m_waypointId);
		if (commonUIStateEffectProcess != null)
		{
			PlayUIProcess(commonUIStateEffectProcess, _1: true, (UIProcess uIProcess, bool flag) =>
			{
				EnterWayPointDisappearStateEnd(flag);
			});
		}
		else
		{
			EnterWayPointDisappearStateEnd(_1: true);
		}
	}

	private void EnterWayPointDisappearStateEnd(bool _1)
	{
		if (!_1)
		{
			return;
		}
		m_climbTimelineCmp.SelectWayPoint(m_contextCmp.m_waypointId, null);
		CommonUIStateEffectProcess commonUIStateEffectProcess = m_mainCtrl.PlayEnterWayPointBeforeState();
		if (commonUIStateEffectProcess != null)
		{
			PlayUIProcess(commonUIStateEffectProcess, _1: true, (UIProcess uIProcess, bool flag) =>
			{
				OnPlayEnterWayPointBeforeStateEnd(flag);
			});
		}
		else
		{
			OnPlayEnterWayPointBeforeStateEnd(_1: true);
		}
	}

	private void OnPlayEnterWayPointBeforeStateEnd(bool _1)
	{
		if (_1)
		{
			m_mainCtrl.CheckAndTurnBlack();
			HideLayers();
			CheckAndExecuteEvent();
		}
	}

	private void UpdateTowerContext(int _1)
	{
		IClimbTowerGame climbTowerGame = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024OID(_1) : null);
		if (climbTowerGame != null)
		{
			ConfigDataClimbTowerWayPointInfo configDataClimbTowerWayPointInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerWayPointInfo(climbTowerGame.GetCurrWayPointId());
			ClimbTowerEventInfo currEventInfo = climbTowerGame.GetCurrEventInfo();
			m_contextCmp.m_towerId = _1;
			m_contextCmp.m_waypointId = climbTowerGame.GetCurrWayPointId();
			m_contextCmp.m_waypointEventId = currEventInfo?.EventId ?? 0;
			m_contextCmp.m_curArea = configDataClimbTowerWayPointInfo?.Area ?? 1;
			int totalSteps = GetTotalSteps((m_contextCmp.m_waypointId <= 0) ? climbTowerGame.GetTowerConfig().StartPoint.get_Item(0) : m_contextCmp.m_waypointId);
			m_contextCmp.SetupTotalSteps(totalSteps);
			int num = ((configDataClimbTowerWayPointInfo != null) ? ((currEventInfo != null && currEventInfo.IsCompleted) ? configDataClimbTowerWayPointInfo.Plies : (configDataClimbTowerWayPointInfo.Plies - 1)) : 0);
			num = ((num >= 0) ? num : 0);
			m_contextCmp.SetupCurStep(num);
		}
	}

	private void UpdateWayPointView(bool _1 = false)
	{
		IClimbTowerGame climbTowerGame = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024OID(m_contextCmp.m_towerId) : null);
		if (climbTowerGame != null)
		{
			ConfigDataLoader.Instance.GetConfigDataClimbTowerWayPointInfo(climbTowerGame.GetCurrWayPointId());
			climbTowerGame.GetCurrEventInfo();
			m_climbTimelineCmp.InitSteps(m_contextCmp.m_curAreaTotalSteps);
			m_mainCtrl.UpdateWaypointInfo(m_contextCmp.m_towerId);
			m_mainCtrl.UpdateBgStoneColor(m_contextCmp.m_curAreaStep, m_contextCmp.m_curAreaTotalSteps);
			ShowLayers();
			m_mainCtrl.PlayEnterWayPointAfterState(!_1);
			m_climbTimelineCmp.SetCurStep(m_contextCmp.m_curAreaStep, _1);
		}
	}

	private void HideLayers()
	{
		m_3DCtrl.m_3dCamera.enabled = false;
	}

	private void ShowLayers()
	{
		m_3DCtrl.m_3dCamera.enabled = true;
	}

	private void ShowAreaEffect()
	{
		if (m_contextCmp.m_curAreaStep == 1)
		{
			m_climbTimelineCmp.SetCurStep(0, true);
			m_mainCtrl.ShowAreaUIState(m_contextCmp.m_curArea);
		}
	}

	private int GetTotalSteps(int _1)
	{
		ConfigDataClimbTowerWayPointInfo configDataClimbTowerWayPointInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerWayPointInfo(_1);
		if (configDataClimbTowerWayPointInfo == null)
		{
			return 1;
		}
		int area = configDataClimbTowerWayPointInfo.Area;
		int plies = configDataClimbTowerWayPointInfo.Plies;
		Stack<int> stack = new Stack<int>();
		Stack<int> stack2 = new Stack<int>();
		stack2.Push(configDataClimbTowerWayPointInfo.ID);
		while (stack2.Count > 0)
		{
			int num = stack2.Pop();
			stack.Push(num);
			ConfigDataClimbTowerWayPointInfo configDataClimbTowerWayPointInfo2 = ConfigDataLoader.Instance.GetConfigDataClimbTowerWayPointInfo(num);
			if (configDataClimbTowerWayPointInfo2 == null || configDataClimbTowerWayPointInfo2.Area != area)
			{
				continue;
			}
			for (int i = 0; i < configDataClimbTowerWayPointInfo2.LinkedPoints.Count; i++)
			{
				int item = configDataClimbTowerWayPointInfo2.LinkedPoints.get_Item(i);
				if (!stack.Contains(item) && !stack2.Contains(item))
				{
					stack2.Push(item);
				}
			}
			if (configDataClimbTowerWayPointInfo2.Plies > plies)
			{
				plies = configDataClimbTowerWayPointInfo2.Plies;
			}
		}
		return plies;
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_XuanYuanJian_YuWenTuo");
	}
}
