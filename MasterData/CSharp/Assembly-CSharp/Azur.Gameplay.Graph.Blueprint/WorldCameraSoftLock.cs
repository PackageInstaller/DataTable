using System;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("软锁相机【关卡相机】", 0)]
[Category("世界/通用/相机")]
[Description("软锁相机节点：通过关卡相机软锁锁定注视目标，支持触发延迟与锁定时长自动退出，也可以连线手动停止")]
public class WorldCameraSoftLock : WorldFlowNode
{
	[Name("镜头ID", 0)]
	public BBParameter<int> cameraConfigId;

	[Name("注视目标Transform", 0)]
	[Tooltip("直接指定Transform作为注视目标，优先级高于EntityHandle")]
	public BBParameter<Transform> m_LookAtTransform;

	[Name("注视目标", 0)]
	private ValueInput<EntityHandle> m_LookAt;

	[Name("触发延迟(秒)", 0)]
	public BBParameter<float> triggerDelay = 0f;

	[Name("锁定时长(秒)", 0)]
	[Tooltip("0表示不自动退出，需手动输入【停止软锁】或随节点/蓝图停止")]
	public BBParameter<float> lockTime = 0f;

	[Name("退出融合时间(秒)", 0)]
	public BBParameter<float> exitBlendTime = 1f;

	private FlowOutput m_OnLockStart;

	private FlowOutput m_OnLockEnd;

	private int m_DelayTimerId;

	private int m_ExitTimerId;

	private bool m_IsActive;

	private int m_SessionVersion;

	protected override void RegisterPorts()
	{
		AddFlowInput("开始软锁", OnStartLockInput);
		AddFlowInput("停止软锁", OnStopLockInput);
		m_LookAt = AddValueInput<EntityHandle>("注视目标");
		m_OnLockStart = AddFlowOutput("软锁开始时");
		m_OnLockEnd = AddFlowOutput("软锁结束时");
	}

	private void OnStartLockInput(Flow flow)
	{
		if (ResolveLookAtTransform() == null)
		{
			return;
		}
		int cfgId = cameraConfigId?.value ?? 0;
		if (cfgId == 0)
		{
			return;
		}
		StopTimers();
		int currentSession = ++m_SessionVersion;
		float num = triggerDelay?.value ?? 0f;
		if (num > 0f)
		{
			m_DelayTimerId = AzurWorld.Instance.worldTimer.Once((float _) =>
			{
				m_DelayTimerId = 0;
				if (m_SessionVersion == currentSession)
				{
					ApplySoftLock(flow, cfgId, currentSession);
				}
			}, num);
		}
		else
		{
			ApplySoftLock(flow, cfgId, currentSession);
		}
	}

	private void ApplySoftLock(Flow flow, int cfgId, int currentSession)
	{
		Transform transform = ResolveLookAtTransform();
		if (transform == null)
		{
			return;
		}
		m_IsActive = true;
		AzurWorld.WorldCameraMgr.ChangeToCamera(cfgId, transform);
		m_OnLockStart?.Call(flow);
		float num = lockTime?.value ?? 0f;
		if (!(num > 0f))
		{
			return;
		}
		m_ExitTimerId = AzurWorld.Instance.worldTimer.Once((float _) =>
		{
			m_ExitTimerId = 0;
			if (m_SessionVersion == currentSession)
			{
				ExitSoftLock(flow, exitBlendTime?.value ?? 1f);
			}
		}, num);
	}

	private void OnStopLockInput(Flow flow)
	{
		if (m_IsActive || m_DelayTimerId != 0)
		{
			StopTimers();
			m_SessionVersion++;
			ExitSoftLock(flow, exitBlendTime?.value ?? 1f);
		}
	}

	private void ExitSoftLock(Flow flow, float blendTime)
	{
		if (m_IsActive)
		{
			m_IsActive = false;
			AzurWorld.WorldCameraMgr.ExitCamera(blendTime);
			m_OnLockEnd?.Call(flow);
		}
	}

	private Transform ResolveLookAtTransform()
	{
		if (m_LookAtTransform?.value != null)
		{
			return m_LookAtTransform.GetValue();
		}
		return (m_LookAt?.value?.entity)?.transform?.GetRawTransform();
	}

	private void StopTimers()
	{
		if (m_DelayTimerId != 0)
		{
			AzurWorld.Instance.worldTimer.Stop(m_DelayTimerId);
			m_DelayTimerId = 0;
		}
		if (m_ExitTimerId != 0)
		{
			AzurWorld.Instance.worldTimer.Stop(m_ExitTimerId);
			m_ExitTimerId = 0;
		}
	}

	protected override void OnStop()
	{
		base.OnStop();
		StopTimers();
		m_SessionVersion++;
		if (m_IsActive)
		{
			m_IsActive = false;
			AzurWorld.WorldCameraMgr.ExitCamera(0f);
		}
	}
}
