using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.UI.BlackMask;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("同场景玩家传送", 0)]
[Category("世界/通用")]
[Description("通用带UI同场景传送玩家功能")]
public class TransferPlayer : WorldUpdatableFlowNode
{
	public enum ETransferMode
	{
		[Name("指定位置", 0)]
		Position,
		[Name("传送点id", 0)]
		WorldBirthPointId
	}

	private FlowOutput m_Output;

	private FlowOutput m_OnFinished;

	private ValueInput<Vector3> m_TargetPos;

	private ValueInput<float> m_TargetAngle;

	private ValueInput<int> m_TargetPointId;

	private ValueInput<bool> m_IsKeepPlayable;

	private ValueInput<bool> m_ShowCursor;

	private ValueInput<bool> m_HideLoadingKibo;

	private ValueInput<bool> m_NeedWaitCutWorldEnd;

	private bool m_WaitingTransmitOver;

	private bool m_WaitingCutWorldEnd;

	private bool m_TransferInProgress;

	[Name("传送loading展示类型", 0)]
	[GatherPortsCallback]
	public BBParameter<ETranslateLoadingType> transferShowType = ETranslateLoadingType.UIShow;

	[Name("传送模式", 0)]
	[GatherPortsCallback]
	public ETransferMode transferMode;

	[ShowIf("m_isNewBlack", 1, false)]
	[Name("淡入时间", 0)]
	public BBParameter<float> m_BlackScreenFadeIn;

	[ShowIf("m_isNewBlack", 1, false)]
	[Name("停留时间", 0)]
	public BBParameter<float> m_BlackScreenStay;

	[ShowIf("m_isNewBlack", 1, false)]
	[Name("淡出时间", 0)]
	public BBParameter<float> m_BlackScreenFadeOut;

	[ShowIf("m_isNewBlack", 1, false)]
	[Name("黑屏后等待传送时间", 0)]
	public BBParameter<float> m_BlackScreenWaitBeforeTransfer;

	private bool m_WaitingForBlackScreen;

	private bool m_BlackScreenTransferActive;

	private bool m_BlackScreenTransferStarted;

	private bool m_HasBlackScreenMask;

	private float m_BlackScreenElapsed;

	private float m_BlackScreenWaitTarget;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_Output = AddFlowOutput("Out");
		m_OnFinished = AddFlowOutput("传送结束");
		switch (transferMode)
		{
		case ETransferMode.Position:
			m_TargetPos = AddValueInput<Vector3>("传送目标位置");
			m_TargetAngle = AddValueInput<float>("传送目标角度");
			break;
		case ETransferMode.WorldBirthPointId:
			m_TargetPointId = AddValueInput<int>("目标传送点id");
			break;
		}
		m_IsKeepPlayable = AddValueInput<bool>("是否保留玩法不重置");
		m_ShowCursor = AddValueInput<bool>("是否显示鼠标光标");
		m_HideLoadingKibo = AddValueInput<bool>("是否隐藏奇波Loading");
		m_NeedWaitCutWorldEnd = AddValueInput<bool>("是否需要等待场景Loading结束");
	}

	private void OnFlowInput(Flow flow)
	{
		if (!m_TransferInProgress)
		{
			if (ShouldWaitForCutWorldEnd())
			{
				m_TransferInProgress = true;
				RegisterCutWorldEndOnce();
			}
			else
			{
				StartTransfer();
			}
			m_Output.Call(flow);
		}
	}

	private void StartTransfer()
	{
		switch (transferMode)
		{
		case ETransferMode.Position:
			m_TransferInProgress = true;
			if (transferShowType.value == ETranslateLoadingType.BlackScreenTransfer)
			{
				HandleBlackScreenTransfer();
			}
			else
			{
				AzurWorld.positionMgr.ClientTransferStartFlow(m_TargetPos.value, new Vector3(0f, m_TargetAngle.value, 0f), transferShowType.value, OnClientTransferStartFlowFinished);
			}
			break;
		case ETransferMode.WorldBirthPointId:
			if (m_TargetPointId != null && m_TargetPointId.value != 0 && TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetData(m_TargetPointId.value) != null)
			{
				m_TransferInProgress = true;
				RegisterTransmitOverOnce();
				AzurWorld.proxyCenter.RequestTransfer(AzurWorld.proxyCenter.curWorldId, m_TargetPointId.value, transferShowType.value, isStuck: false, m_IsKeepPlayable?.value ?? false);
			}
			break;
		}
	}

	private bool ShouldWaitForCutWorldEnd()
	{
		if (!GameFlow.inLoading)
		{
			return false;
		}
		EFlowType curRunningFlow = GameFlow.CurRunningFlow;
		if (curRunningFlow == EFlowType.CutWorld || curRunningFlow == EFlowType.ReloadWorld || curRunningFlow == EFlowType.CutWorld_KiboDuel)
		{
			return m_NeedWaitCutWorldEnd.value;
		}
		return false;
	}

	private void RegisterCutWorldEndOnce()
	{
		if (!m_WaitingCutWorldEnd)
		{
			m_WaitingCutWorldEnd = true;
			GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		}
	}

	private void UnregisterCutWorldEndOnce()
	{
		if (m_WaitingCutWorldEnd)
		{
			m_WaitingCutWorldEnd = false;
			GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		}
	}

	private void OnCutWorldEnd(EGameFlowEvent id, VarList args)
	{
		UnregisterCutWorldEndOnce();
		if (m_TransferInProgress)
		{
			if (ShouldWaitForCutWorldEnd())
			{
				RegisterCutWorldEndOnce();
				return;
			}
			m_TransferInProgress = false;
			StartTransfer();
		}
	}

	private void HandleBlackScreenTransfer()
	{
		float num = m_BlackScreenFadeIn?.value ?? 1f;
		float num2 = m_BlackScreenStay?.value ?? 0.5f;
		float fadeOutTime = m_BlackScreenFadeOut?.value ?? 2.5f;
		float b = m_BlackScreenWaitBeforeTransfer?.value ?? 0.5f;
		m_BlackScreenTransferActive = true;
		m_BlackScreenTransferStarted = false;
		m_HasBlackScreenMask = true;
		m_WaitingForBlackScreen = false;
		m_BlackScreenElapsed = 0f;
		m_BlackScreenWaitTarget = Mathf.Max(num2, b);
		bool isSkipFadeIn = num <= 0f;
		bool closeKiboLoading = m_HideLoadingKibo?.value ?? false;
		Action<bool> onFadeIn = OnBlackScreenCovered;
		Action<bool> onClosed = OnBlackScreenClosed;
		ValueInput<bool> showCursor = m_ShowCursor;
		BlackMaskRequest blackMaskRequest = BlackMaskHelper.CreatePlayable(isWhite: false, num, fadeOutTime, num2, blockInput: true, isContinuous: false, isSkipFadeIn, autoClose: false, closeKiboLoading, onFadeIn, onClosed, (showCursor == null || showCursor.value) ? EBlackMaskCursorPolicy.Show : EBlackMaskCursorPolicy.Inherit);
		blackMaskRequest.Source = EBlackMaskSource.BlueprintTransfer;
		BlackMaskManager.Instance.Play(blackMaskRequest);
	}

	private void OnBlackScreenCovered(bool success)
	{
		if (m_BlackScreenTransferActive && !m_BlackScreenTransferStarted)
		{
			if (!success || m_BlackScreenWaitTarget <= 0f)
			{
				StartTransferUnderBlackScreen();
				return;
			}
			m_WaitingForBlackScreen = true;
			m_BlackScreenElapsed = 0f;
			StartUpdateRunning();
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_WaitingForBlackScreen)
		{
			m_BlackScreenElapsed += deltaTime;
			if (!(m_BlackScreenElapsed < m_BlackScreenWaitTarget))
			{
				StartTransferUnderBlackScreen();
			}
		}
	}

	private void StartTransferUnderBlackScreen()
	{
		if (m_BlackScreenTransferActive && !m_BlackScreenTransferStarted)
		{
			m_WaitingForBlackScreen = false;
			m_BlackScreenTransferStarted = true;
			StopUpdateRunning();
			AzurWorld.positionMgr.ClientTransferStartFlow(m_TargetPos.value, new Vector3(0f, m_TargetAngle.value, 0f), ETranslateLoadingType.NearNoBlack, OnClientTransferStartFlowFinished);
		}
	}

	private void OnClientTransferStartFlowFinished()
	{
		bool hasBlackScreenMask = m_HasBlackScreenMask;
		if (m_BlackScreenTransferActive)
		{
			m_BlackScreenTransferActive = false;
			CloseBlackScreenMask("TransferFlow");
		}
		if (!hasBlackScreenMask)
		{
			m_TransferInProgress = false;
		}
		m_OnFinished.Call(default);
	}

	private void OnBlackScreenClosed(bool success)
	{
		m_HasBlackScreenMask = false;
		if (m_BlackScreenTransferActive && !m_BlackScreenTransferStarted)
		{
			StartTransferUnderBlackScreen();
		}
		else
		{
			m_TransferInProgress = false;
		}
	}

	private void CloseBlackScreenMask(string reason)
	{
		if (m_HasBlackScreenMask)
		{
			m_HasBlackScreenMask = false;
			BlackMaskManager.Instance.Close(EBlackMaskSource.BlueprintTransfer, reason);
		}
	}

	private void RegisterTransmitOverOnce()
	{
		if (!m_WaitingTransmitOver)
		{
			m_WaitingTransmitOver = true;
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnTransmitOver, OnTransmitOverOnce);
		}
	}

	private void UnregisterTransmitOverOnce()
	{
		if (m_WaitingTransmitOver)
		{
			m_WaitingTransmitOver = false;
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnTransmitOver, OnTransmitOverOnce);
		}
	}

	private void OnTransmitOverOnce(EWorldEvent id, VarList args)
	{
		UnregisterTransmitOverOnce();
		m_TransferInProgress = false;
		m_OnFinished.Call(default);
	}

	protected override void OnStop()
	{
		UnregisterCutWorldEndOnce();
		UnregisterTransmitOverOnce();
		m_TransferInProgress = false;
		m_BlackScreenTransferActive = false;
		if (m_WaitingForBlackScreen)
		{
			m_WaitingForBlackScreen = false;
			StopUpdateRunning();
		}
		CloseBlackScreenMask("TransferPlayer stopped");
	}
}
