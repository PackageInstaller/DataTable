using System;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("切相机【关卡相机Alt】", 0)]
[Category("世界/通用/相机")]
[Description("切相机【关卡相机Alt】,仅使用Pos和Rot")]
public class WorldCameraChangeCameraAlt : WorldFlowNode
{
	[Name("相机位置参照", 0)]
	private ValueInput<Transform> m_CameraPosRef;

	[Name("相机LookAt参照", 0)]
	private ValueInput<Transform> m_CameraLookAtRef;

	[Name("FOV", 0)]
	private ValueInput<float> m_FOV;

	[Name("融合时间", 0)]
	private ValueInput<float> m_BlendTime;

	private FlowOutput m_Out;

	private bool m_HasRun;

	private Action m_OnBlendComplete;

	protected override void RegisterPorts()
	{
		m_Out = AddFlowOutput("切镜完成");
		AddFlowInput("In", OnStart);
		m_CameraPosRef = AddValueInput<Transform>("相机位置参照");
		m_CameraLookAtRef = AddValueInput<Transform>("相机LookAt参照");
		m_FOV = AddValueInput<float>("FOV");
		m_BlendTime = AddValueInput<float>("融合时间");
	}

	protected override void OnStop()
	{
		AzurWorld.WorldCameraMgr.ExitCamera(m_BlendTime.value);
	}

	private void OnStart(Flow flow)
	{
		m_HasRun = false;
		Transform value = m_CameraPosRef.value;
		Transform value2 = m_CameraLookAtRef.value;
		if (value == null || value2 == null)
		{
			m_Out.Call(flow);
			return;
		}
		m_OnBlendComplete = OnBlendComplete;
		Quaternion dstRotation = Quaternion.LookRotation(value2.position - value.position, Vector3.up);
		m_HasRun = true;
		AzurWorld.WorldCameraMgr.ChangeToCamera(value2, value.position, dstRotation, m_BlendTime.value, m_FOV.value, m_OnBlendComplete);
	}

	private void OnBlendComplete()
	{
		m_Out.Call(default);
	}
}
