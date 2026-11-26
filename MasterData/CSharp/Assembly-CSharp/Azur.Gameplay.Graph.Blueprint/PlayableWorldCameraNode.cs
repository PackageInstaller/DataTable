using System;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.Interface;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Color("87CEEB")]
[Name("玩法操纵关卡相机", 0)]
[Category("世界/玩法流程")]
[Description("玩法专用,操纵关卡相机")]
public class PlayableWorldCameraNode : BasePlayableFlowNode
{
	[Name("镜头ID", 0)]
	[HideInInspector]
	public int ConfigId;

	[Name("镜头ID", 0)]
	[ShowIf("m_HideCameraID", 1, false)]
	public BBParameter<int> ConfigIdParameter;

	[Name("进入镜头", 0)]
	public bool changeInto;

	[Name("退出镜头", 0)]
	public bool exit;

	[Name("进入时禁用输入", 0)]
	[ShowIf("m_EditorChangeInto", 1, false)]
	public BBParameter<bool> forbidInput;

	[Name("禁用输入时禁用ui输入", 0)]
	[ShowIf("m_EditorChangeInto", 1, false)]
	public BBParameter<bool> forbidUIInput;

	[Name("禁用输入时清理预输入暂存", 0)]
	[ShowIf("m_EditorChangeInto", 1, false)]
	public BBParameter<bool> resetPreInputCache;

	[Name("重启输入后的输入方式", 0)]
	[ShowIf("m_EditorExit", 1, false)]
	public BBParameter<EInputMapType> m_RecoverMap = EInputMapType.MainInputMap;

	[Name("重启输入后启用用ui输入", 0)]
	[ShowIf("m_EditorExit", 1, false)]
	public BBParameter<bool> recoverUIInput;

	[SerializeField]
	private int m_TargetObjectId;

	[SerializeField]
	private int m_LookAtObjectId;

	private bool m_HasForbidInput;

	[Name("进入过渡时间", 0)]
	[ShowIf("m_EditorChangeInto", 1, false)]
	public BBParameter<float> blendInTime;

	[Name("退出过渡时间", 0)]
	[ShowIf("m_EditorExit", 1, false)]
	public BBParameter<float> blendOutTime;

	[Name("进入后等待时间", 0)]
	[ShowIf("m_EditorIntoAndExit", 1, false)]
	public BBParameter<float> blendOutWaitTime;

	[Name("融合方式", 0)]
	[ShowIf("m_EditorChangeInto", 1, false)]
	public BBParameter<WorldCameraConst.EBlendStyle> blendStyle = WorldCameraConst.EBlendStyle.EaseInOut;

	private FlowOutput m_Out;

	private FlowOutput m_ChangeFinished;

	private bool m_HasChangedInto;

	private bool m_IsWaitingExit;

	private float m_WaitTimer;

	private bool m_HideCameraID
	{
		get
		{
			if (ConfigIdParameter == null)
			{
				return false;
			}
			return ConfigIdParameter.useBlackboard;
		}
	}

	private int m_RealConfigID
	{
		get
		{
			if (ConfigIdParameter != null && ConfigIdParameter.useBlackboard)
			{
				return ConfigIdParameter.value;
			}
			return ConfigId;
		}
		set
		{
			if (ConfigIdParameter != null && ConfigIdParameter.useBlackboard)
			{
				ConfigId = 0;
			}
			else
			{
				ConfigId = value;
			}
		}
	}

	protected override void RegisterPorts()
	{
		m_Out = AddFlowOutput("Out");
		m_ChangeFinished = AddFlowOutput("操纵完成");
		AddFlowInput("In", OnInput);
	}

	protected override void OnStop()
	{
		if (m_HasChangedInto)
		{
			AzurWorld.WorldCameraMgr.ExitCamera();
			m_HasChangedInto = false;
		}
		if (m_HasForbidInput)
		{
			ReopenInput();
		}
		m_IsWaitingExit = false;
		m_WaitTimer = 0f;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!m_IsWaitingExit)
		{
			return;
		}
		if (!m_HasChangedInto)
		{
			m_IsWaitingExit = false;
			m_WaitTimer = 0f;
			return;
		}
		m_WaitTimer -= deltaTime;
		if (m_WaitTimer <= 0f)
		{
			m_WaitTimer = 0f;
			DoExitCamera();
		}
	}

	private void OnInput(Flow f)
	{
		m_WaitTimer = 0f;
		if (changeInto)
		{
			Transform transform = null;
			Transform transform2 = null;
			if (m_TargetObjectId == -1)
			{
				transform = EntityManager.ControllingEntity?.entity?.transform?.GetRawTransform();
			}
			else
			{
				IPlayableObject playableObject = Playable?.FindIPlayableObject(m_TargetObjectId);
				if (playableObject != null)
				{
					WorldInstance worldInstance;
					if (playableObject.TryGetWorldEntity(out var entityHandle) && entityHandle.IsValid())
					{
						transform = entityHandle.entity.transform.GetRawTransform();
					}
					else if (playableObject is PlayableObjectBase playableObject2 && playableObject2.TryGetWorldInstance(out worldInstance))
					{
						transform = worldInstance.transform;
					}
				}
			}
			if (m_LookAtObjectId == -1)
			{
				transform2 = EntityManager.ControllingEntity?.entity?.transform?.GetRawTransform();
			}
			else
			{
				IPlayableObject playableObject3 = Playable?.FindIPlayableObject(m_LookAtObjectId);
				if (playableObject3 != null)
				{
					WorldInstance worldInstance2;
					if (playableObject3.TryGetWorldEntity(out var entityHandle2) && entityHandle2.IsValid())
					{
						transform2 = entityHandle2.entity.transform.GetRawTransform();
					}
					else if (playableObject3 is PlayableObjectBase playableObject4 && playableObject4.TryGetWorldInstance(out worldInstance2))
					{
						transform2 = worldInstance2.transform;
					}
				}
			}
			if (transform == null || transform2 == null)
			{
				m_Out.Call(f);
				m_ChangeFinished.Call(f);
				return;
			}
			CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
			commonArgs.SetValue("LookAt", transform2);
			commonArgs.SetValue("BlendStyle", blendStyle.value);
			ForbidInput();
			AzurWorld.WorldCameraMgr.ChangeToCamera(transform, m_RealConfigID, blendInTime.value, OnBlendIntoComplete, commonArgs);
			commonArgs.Free();
			m_HasChangedInto = true;
		}
		if (exit && !changeInto)
		{
			DoExitCamera();
		}
		m_Out.Call(f);
	}

	private void OnBlendIntoComplete()
	{
		if (exit)
		{
			if ((blendOutWaitTime?.value ?? 0f) <= 0f)
			{
				DoExitCamera();
				return;
			}
			m_IsWaitingExit = true;
			m_WaitTimer = blendOutWaitTime.value;
		}
		else
		{
			OnHandleFinished();
		}
	}

	private void OnBlendOutComplete()
	{
		m_HasChangedInto = false;
		ReopenInput();
		OnHandleFinished();
	}

	private void OnHandleFinished()
	{
		m_ChangeFinished.Call(default);
	}

	private void DoExitCamera()
	{
		m_IsWaitingExit = false;
		AzurWorld.WorldCameraMgr.ExitCamera(blendOutTime.value, OnBlendOutComplete);
	}

	private void ForbidInput()
	{
		BBParameter<bool> bBParameter = forbidInput;
		if (bBParameter != null && bBParameter.value && !m_HasForbidInput)
		{
			BBParameter<bool> bBParameter2 = forbidUIInput;
			if (bBParameter2 != null && bBParameter2.value)
			{
				InputManager.SetUIActionEnabled(v: false);
			}
			InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.WorldCamera);
			BBParameter<bool> bBParameter3 = resetPreInputCache;
			if (bBParameter3 != null && bBParameter3.value)
			{
				AzurWorld.playerMgr.myPlayerData.playerEntity?.entity?.Transmit(ETransmitType.ResetPreInputCache, null);
			}
			m_HasForbidInput = true;
		}
	}

	private void ReopenInput()
	{
		if (graph == null)
		{
			_ = Playable;
			InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.WorldCamera);
			return;
		}
		InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.WorldCamera);
		BBParameter<bool> bBParameter = recoverUIInput;
		if (bBParameter == null || !bBParameter.value)
		{
			bBParameter = forbidUIInput;
			if (bBParameter == null || !bBParameter.value)
			{
				InputManager.SetInputmap(m_RecoverMap.value);
				goto IL_0070;
			}
		}
		InputManager.SetInputmap(m_RecoverMap.value, enableUI: true);
		goto IL_0070;
		IL_0070:
		m_HasForbidInput = false;
	}
}
