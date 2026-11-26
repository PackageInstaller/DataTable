using System;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("切相机【关卡相机】", 0)]
[Category("世界/通用/相机")]
[Description("切相机【关卡相机】")]
public class WorldCameraChangeCamera : WorldFlowNode
{
	[ShowIf("m_NewConfigIdEditor", 0, false)]
	[Tooltip("旧数据,仅做兼容保留,请使用新的可绑定到黑板的镜头ID数据")]
	[Name("镜头ID(旧数据,仅做兼容保留)", 0)]
	[Obsolete]
	public int ConfigId;

	[Name("镜头ID", 0)]
	public BBParameter<int> cameraConfigId;

	[Name("挂接目标Transform", 0)]
	[Tooltip("直接指定Transform作为挂接目标，优先级高于EntityHandle")]
	public BBParameter<Transform> m_TargetTransform;

	[Name("挂接目标", 0)]
	private ValueInput<EntityHandle> m_Target;

	[Name("注视目标Transform", 0)]
	[Tooltip("直接指定Transform作为注视目标，优先级高于EntityHandle")]
	public BBParameter<Transform> m_LookAtTransform;

	[Name("注视目标", 0)]
	private ValueInput<EntityHandle> m_LookAt;

	[Name("融合时间", 0)]
	public BBParameter<float> blendTime = 3f;

	[Name("融合方式", 0)]
	public BBParameter<WorldCameraConst.EBlendStyle> blendStyle = WorldCameraConst.EBlendStyle.EaseInOut;

	public ValueInput<bool> m_MoveListenerToCamera;

	private FlowOutput m_Out;

	private bool hasRun;

	[Name("奇波解谜相机生命周期", 0)]
	public bool puzzleCamera;

	protected override void RegisterPorts()
	{
		m_Out = AddFlowOutput("切镜完成");
		AddFlowInput("In", OnInput);
		m_Target = AddValueInput<EntityHandle>("挂接目标");
		m_LookAt = AddValueInput<EntityHandle>("注视目标");
		m_MoveListenerToCamera = AddValueInput<bool>("声音接受源移到关卡相机");
	}

	private void OnInput(Flow f)
	{
		if (!TryResolveTargetTransform(out var targetTrans))
		{
			m_Out.Call(f);
			return;
		}
		Transform value = ResolveLookAtTransform();
		CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("LookAt", value);
		commonArgs.SetValue("BlendStyle", blendStyle.value);
		AzurWorld.WorldCameraMgr.ChangeToCamera(targetTrans, GetConfigId(), blendTime.value, () =>
		{
			OnBlendComplete(f);
		}, commonArgs);
		commonArgs.Free();
		hasRun = true;
	}

	private bool TryResolveTargetTransform(out Transform targetTrans)
	{
		if (m_TargetTransform != null)
		{
			targetTrans = m_TargetTransform.GetValue();
			if (targetTrans != null)
			{
				return true;
			}
		}
		Entity entity = m_Target.value?.entity;
		if (entity == null)
		{
			targetTrans = null;
			return false;
		}
		targetTrans = entity.transform.GetRawTransform();
		return true;
	}

	private Transform ResolveLookAtTransform()
	{
		if (m_LookAtTransform?.value != null)
		{
			return m_LookAtTransform.GetValue();
		}
		return m_LookAt.value?.entity?.transform.GetRawTransform();
	}

	private int GetConfigId()
	{
		if (cameraConfigId == null || cameraConfigId.value == 0)
		{
			return ConfigId;
		}
		return cameraConfigId.value;
	}

	private void OnBlendComplete(Flow f)
	{
		if (m_MoveListenerToCamera.value)
		{
			EntityManager.MainPlayer.GetEntity<PlayerEntity>()?.Transmit(ETransmitType.ReSetDefaultListenerTransformation, null);
		}
		m_Out.Call(f);
	}

	protected override void OnStop()
	{
		if (hasRun)
		{
			int configId = GetConfigId();
			if (puzzleCamera)
			{
				AzurWorld.WorldCameraMgr.ExitPuzzleCamera(-1f, null, configId);
			}
			else
			{
				AzurWorld.WorldCameraMgr.ExitCamera(-1f, null, WorldCameraConst.EBlendStyle.EaseInOut, configId);
			}
			hasRun = false;
		}
	}
}
