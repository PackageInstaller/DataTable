using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiCaptureUITask(string p1) : UITask(p1)
{
	private enum CaptureState
	{
		Starting,
		Running,
		ToolPending,
		CommitPending,
		Result,
		OverTime,
		Leaving
	}

	private const string ParamEntryId = "EntryId";

	private const string ParamMapId = "MapId";

	private const string ParamCatchNodeId = "CatchNodeId";

	private int m_entryId;

	private int m_mapId;

	private int m_catchNodeId;

	private int m_exitMessageBoxId;

	private bool m_leaveRequested;

	private long m_singSessionId;

	private long m_captureTimeSessionId;

	private long m_captureTimeBaseUnixTime;

	private DateTime m_captureTimeBaseUtcTime;

	private long m_captureLastUnixTime;

	private CaptureState m_state;

	private ConfigDataTaiWuXiShuaiEntryInfo m_entryConfig;

	private ConfigDataTaiWuXiShuaiCatchNodeInfo m_nodeConfig;

	private TaiWuXiShuaiEntryInfo m_entryInfo;

	private TaiWuXiShuaiCaptureSessionInfo m_session;

	private TaiWuXiShuaiCaptureSingRuntime m_singRuntime;

	private TaiWuXiShuaiCaptureUIController m_mainCtrl;

	private TaiWuXiShuaiCaptureOverTimeUIController m_overTimeCtrl;

	private UIIntent m_boundIntent;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "TaiWuXiShuaiCaptureLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB72TaiWuPrefab_ABS/OB72ZhuaXiShuaiUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "TaiWuXiShuaiCaptureOverTimeLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB72TaiWuPrefab_ABS/OB72OverTimeUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TaiWuXiShuaiCaptureLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TaiWuXiShuaiCaptureUIController"),
			m_ctrlName = "TaiWuXiShuaiCaptureUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "TaiWuXiShuaiCaptureOverTimeLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TaiWuXiShuaiCaptureOverTimeUIController"),
			m_ctrlName = "TaiWuXiShuaiCaptureOverTimeUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(int p1, int p2, int p3, UIIntent p4)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p4, typeof(TaiWuXiShuaiCaptureUITask).Name);
		uIIntentReturnable.SetParam("EntryId", p1);
		uIIntentReturnable.SetParam("MapId", p2);
		uIIntentReturnable.SetParam("CatchNodeId", p3);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, null, p3: true);
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		if (!(p1 is UIIntentCustom uIIntentCustom))
		{
			p2?.Invoke(obj: false);
			return;
		}
		m_entryId = uIIntentCustom.GetStructParam<int>("EntryId");
		m_mapId = uIIntentCustom.GetStructParam<int>("MapId");
		m_catchNodeId = uIIntentCustom.GetStructParam<int>("CatchNodeId");
		TaiWuXiShuaiCaptureSessionInfo taiWuXiShuaiCaptureSessionInfo = GameStaticVar.gamePlayer._0024Jge(m_entryId);
		if (taiWuXiShuaiCaptureSessionInfo != null && taiWuXiShuaiCaptureSessionInfo.State == TaiWuXiShuaiCaptureSessionState.Running)
		{
			new TaiWuXiShuaiCaptureLeaveNetTask(m_entryId, taiWuXiShuaiCaptureSessionInfo.SessionId).Send((TaiWuXiShuaiCaptureLeaveNetTask taiWuXiShuaiCaptureLeaveNetTask) =>
			{
				SendStartNetTask(p2);
			});
		}
		else
		{
			SendStartNetTask(p2);
		}
	}

	private void SendStartNetTask(Action<bool> p1)
	{
		RefreshSession();
		if (m_session != null)
		{
			p1?.Invoke(obj: true);
			return;
		}
		m_state = CaptureState.Starting;
		new TaiWuXiShuaiCaptureStartNetTask(m_entryId, m_mapId, m_catchNodeId).Send((TaiWuXiShuaiCaptureStartNetTask taiWuXiShuaiCaptureStartNetTask) =>
		{
			if (taiWuXiShuaiCaptureStartNetTask.Result != 0)
			{
				p1?.Invoke(obj: false);
			}
			else
			{
				RefreshSession();
				p1?.Invoke(m_session != null);
			}
		});
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (CurrentIntent is UIIntentCustom uIIntentCustom)
		{
			if (m_boundIntent != uIIntentCustom)
			{
				m_boundIntent = uIIntentCustom;
				m_leaveRequested = false;
				m_exitMessageBoxId = 0;
				m_singSessionId = 0L;
				m_singRuntime = null;
				m_captureTimeBaseUtcTime = default;
			}
			m_entryId = uIIntentCustom.GetStructParam<int>("EntryId");
			m_mapId = uIIntentCustom.GetStructParam<int>("MapId");
			m_catchNodeId = uIIntentCustom.GetStructParam<int>("CatchNodeId");
			m_entryConfig = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(m_entryId);
			m_nodeConfig = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCatchNodeInfo(m_catchNodeId);
			m_entryInfo = GameStaticVar.gamePlayer._0024Ige(m_entryId);
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		foreach (ConfigDataTaiWuXiShuaiToolInfo toolConfig in TaiWuXiShuaiViewDataUtility.GetToolConfigs())
		{
			CollectSprite(m_assets, toolConfig.ToolIcon);
		}
		if (m_session?.GridInfos == null)
		{
			return m_assets;
		}
		foreach (TaiWuXiShuaiCaptureGridInfo gridInfo in m_session.GridInfos)
		{
			if (gridInfo != null)
			{
				ConfigDataTaiWuXiShuaiCatchPointInfo configDataTaiWuXiShuaiCatchPointInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCatchPointInfo(gridInfo.CatchPointId);
				CollectSprite(m_assets, configDataTaiWuXiShuaiCatchPointInfo?.CatchPointIcon);
			}
		}
		return m_assets;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as TaiWuXiShuaiCaptureUIController;
		m_overTimeCtrl = m_uiCtrlArray[1] as TaiWuXiShuaiCaptureOverTimeUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnClose = OnClose;
			m_mainCtrl.ActionOnGridClick = OnGridClick;
			m_mainCtrl.ActionOnToolClick = OnToolClick;
			m_mainCtrl.ActionOnShowDetail = OnShowDetail;
		}
		if (m_overTimeCtrl != null)
		{
			m_overTimeCtrl.ActionOnClose = OnOverTimeClose;
		}
	}

	protected override void UpdateView()
	{
		if (!(m_mainCtrl == null) && m_session != null)
		{
			m_overTimeCtrl?.ResetView();
			EnsureSingRuntime();
			m_state = CaptureState.Running;
			TaiWuXiShuaiUIUtility.RefreshUI3DAudioListener();
			m_mainCtrl.InitializeCapture(m_session, m_entryInfo, m_nodeConfig, m_singRuntime);
			if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
			{
				HandleUIAudio();
				PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
			}
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		TaiWuXiShuaiUIUtility.RefreshUI3DAudioListener();
		if (m_state == CaptureState.Running && m_session != null && !(m_mainCtrl == null))
		{
			long captureUnixTime = GetCaptureUnixTime();
			float num = m_session.EndTime - captureUnixTime;
			float num2 = Math.Max(1, m_session.EndTime - m_session.StartTime);
			float num3 = Mathf.Clamp(captureUnixTime - m_session.StartTime, 0f, num2);
			float p = Mathf.Clamp01(num3 / num2);
			m_mainCtrl.Tick(num, num3, p);
			if (num <= 0f && !m_leaveRequested)
			{
				LeaveCapture(p1: true);
			}
		}
	}

	private long GetCaptureUnixTime()
	{
		long num = GameStaticVar.gamePlayer._0024eDD();
		if (m_captureTimeSessionId != m_session.SessionId || m_captureTimeBaseUtcTime == default(DateTime))
		{
			m_captureTimeSessionId = m_session.SessionId;
			m_captureTimeBaseUnixTime = Math.Max(m_session.StartTime, num);
			m_captureTimeBaseUtcTime = DateTime.UtcNow;
			m_captureLastUnixTime = m_captureTimeBaseUnixTime;
		}
		long val = m_captureTimeBaseUnixTime + (long)(DateTime.UtcNow - m_captureTimeBaseUtcTime).TotalSeconds;
		m_captureLastUnixTime = Math.Max(m_captureLastUnixTime, Math.Max(num, val));
		return m_captureLastUnixTime;
	}

	protected override void ClearAllContextAndRes()
	{
		CloseExitMessageBox();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnClose = null;
			m_mainCtrl.ActionOnGridClick = null;
			m_mainCtrl.ActionOnToolClick = null;
			m_mainCtrl.ActionOnShowDetail = null;
		}
		if (m_overTimeCtrl != null)
		{
			m_overTimeCtrl.ActionOnClose = null;
		}
		base.ClearAllContextAndRes();
	}

	private void OnToolClick(int p1)
	{
		if (m_state != CaptureState.Running || m_session == null)
		{
			return;
		}
		int value = 0;
		m_entryInfo?.ToolInfos?.TryGetValue(p1, out value);
		if (value <= 0)
		{
			TipWindowUITask.ShowTipWindow(16182, TipWindowUITask.TipType.Normal);
			return;
		}
		m_state = CaptureState.ToolPending;
		m_mainCtrl.SetInputEnabled(p1: false);
		new TaiWuXiShuaiCaptureToolUseNetTask(m_entryId, m_session.SessionId, p1).Send((TaiWuXiShuaiCaptureToolUseNetTask taiWuXiShuaiCaptureToolUseNetTask) =>
		{
			if (!(m_mainCtrl == null))
			{
				RefreshSession();
				if (m_session == null)
				{
					m_state = CaptureState.Result;
					m_mainCtrl.ShowWaiting();
				}
				else
				{
					m_state = CaptureState.Running;
					m_mainCtrl.RefreshCaptureSession(m_session);
					m_mainCtrl.SetInputEnabled(p1: true);
				}
			}
		});
	}

	private void OnGridClick(int p1)
	{
		if (m_state != CaptureState.Running || m_session == null || m_session.GridInfos == null || !m_session.GridInfos.Exists((TaiWuXiShuaiCaptureGridInfo taiWuXiShuaiCaptureGridInfo) => taiWuXiShuaiCaptureGridInfo.GridIndex == p1))
		{
			return;
		}
		m_state = CaptureState.CommitPending;
		m_mainCtrl.SetInputEnabled(p1: false);
		new TaiWuXiShuaiCaptureCommitNetTask(m_entryId, m_session.SessionId, p1).Send((TaiWuXiShuaiCaptureCommitNetTask taiWuXiShuaiCaptureCommitNetTask) =>
		{
			if (!(m_mainCtrl == null))
			{
				if (taiWuXiShuaiCaptureCommitNetTask.Result == 0)
				{
					m_state = CaptureState.Result;
					m_mainCtrl.ShowResult(taiWuXiShuaiCaptureCommitNetTask.CommitResult);
					ShowCaptureSuccessEffect(taiWuXiShuaiCaptureCommitNetTask.CommitResult);
					m_session = null;
				}
				else
				{
					RefreshSession();
					if (m_session == null)
					{
						m_state = CaptureState.Result;
						m_mainCtrl.ShowWaiting();
					}
					else
					{
						m_state = CaptureState.Running;
						m_mainCtrl.RefreshCaptureSession(m_session);
						m_mainCtrl.SetInputEnabled(p1: true);
					}
				}
			}
		});
	}

	private void OnClose()
	{
		if (m_state == CaptureState.Starting || m_state == CaptureState.ToolPending || m_state == CaptureState.CommitPending || m_state == CaptureState.Leaving)
		{
			return;
		}
		if (m_session == null || m_state == CaptureState.Result)
		{
			ReturnToPrevious();
			return;
		}
		long captureUnixTime = GetCaptureUnixTime();
		if (m_session.EndTime <= captureUnixTime)
		{
			LeaveCapture(p1: true);
		}
		else if (m_exitMessageBoxId == 0)
		{
			m_exitMessageBoxId = MessageBox.Show(StringTableId.StringTableId_TaiWuXiShuaiMsg33, ConfirmLeaveCapture, CancelLeaveCapture);
		}
	}

	private void ConfirmLeaveCapture()
	{
		m_exitMessageBoxId = 0;
		if (m_state == CaptureState.Running && m_session != null)
		{
			LeaveCapture(p1: false);
		}
	}

	private void CancelLeaveCapture()
	{
		m_exitMessageBoxId = 0;
	}

	private void LeaveCapture(bool p1)
	{
		if (m_session == null || m_leaveRequested)
		{
			return;
		}
		m_leaveRequested = true;
		m_state = (p1 ? CaptureState.OverTime : CaptureState.Leaving);
		m_mainCtrl.StopAllSingPerformance();
		m_mainCtrl.SetInputEnabled(p1: false);
		long sessionId = m_session.SessionId;
		if (p1)
		{
			m_session = null;
			ShowOverTime();
		}
		new TaiWuXiShuaiCaptureLeaveNetTask(m_entryId, sessionId).Send((TaiWuXiShuaiCaptureLeaveNetTask taiWuXiShuaiCaptureLeaveNetTask) =>
		{
			if (p1)
			{
				m_leaveRequested = false;
			}
			else if (!(m_mainCtrl == null))
			{
				m_leaveRequested = false;
				if (taiWuXiShuaiCaptureLeaveNetTask.Result == 0)
				{
					ReturnToPrevious();
				}
				else
				{
					m_state = CaptureState.Running;
					m_mainCtrl.SetInputEnabled(p1: true);
				}
			}
		});
	}

	private void ShowOverTime()
	{
		CloseExitMessageBox();
		if (m_overTimeCtrl == null)
		{
			ReturnToPrevious();
			return;
		}
		if (m_layerArray.Length > 1 && m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[1]);
		}
		m_overTimeCtrl.SetInputEnabled(p1: true);
		PlayUIProcess(m_overTimeCtrl.CreateUIProcess(p1: true));
	}

	private void OnOverTimeClose()
	{
		if (m_state == CaptureState.OverTime)
		{
			m_state = CaptureState.Leaving;
			m_overTimeCtrl.SetInputEnabled(p1: false);
			PlayUIProcess(m_overTimeCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess p1, bool p2) =>
			{
				CompleteReturnToPrevious();
			});
		}
	}

	private void CloseExitMessageBox()
	{
		if (m_exitMessageBoxId != 0)
		{
			MessageBox.Close(m_exitMessageBoxId);
			m_exitMessageBoxId = 0;
		}
	}

	private void ReturnToPrevious()
	{
		m_mainCtrl.StopAllSingPerformance();
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess p1, bool p2) =>
		{
			CompleteReturnToPrevious();
		});
	}

	private void CompleteReturnToPrevious()
	{
		ReturnPrevUITask((bool p1) =>
		{
			if (p1)
			{
				Pause();
			}
		});
	}

	private static void OnShowDetail(TaiWuXiShuaiCricketInfo p1, GameObject p2)
	{
		if (p1 != null)
		{
			TaiWuXiShuaiDescUITask.StartUITask(p1, p2);
		}
	}

	private void ShowCaptureSuccessEffect(TaiWuXiShuaiCaptureCommitResult p1)
	{
		if (p1?.CricketInfo != null)
		{
			TaiWuXiShuaiIdentifyEffectUITask.StartUITask(p1.CricketInfo, CompleteReturnToPrevious, p1.CatchPointId, (bool flag) =>
			{
				m_mainCtrl.SetActiveSafely(p2: false);
			});
		}
	}

	private void RefreshSession()
	{
		m_session = GameStaticVar.gamePlayer._0024Jge(m_entryId);
		if (m_session != null && (m_session.MapId != m_mapId || m_session.CatchNodeId != m_catchNodeId || m_session.State != TaiWuXiShuaiCaptureSessionState.Running))
		{
			m_session = null;
		}
	}

	private void EnsureSingRuntime()
	{
		if (m_session != null && m_singSessionId != m_session.SessionId)
		{
			ConfigDataTaiWuXiShuaiCaptureSingInfo p = ((m_entryConfig == null) ? null : ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCaptureSingInfo(m_entryConfig.CaptureSingConfigId));
			m_singRuntime = new TaiWuXiShuaiCaptureSingRuntime(m_session, p);
			m_singSessionId = m_session.SessionId;
		}
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_TWHJ_WenSheng_LOOP");
	}
}
