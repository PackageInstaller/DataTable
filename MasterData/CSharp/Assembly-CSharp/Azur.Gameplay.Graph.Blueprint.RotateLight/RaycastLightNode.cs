using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint.RotateLight;

[Color("007979")]
[Name("光线遮挡检测", 0)]
[Category("世界/玩法")]
[Description("根据物件的 LineRenderer 和起点 Transform 做射线检测，自动根据障碍物调整光线长度")]
public class RaycastLightNode : BasePlayableFlowNode
{
	private ValueInput<int> m_ObjectId;

	private ValueInput<float> m_MaxDistance;

	private ValueInput<float> m_StartOffset;

	private FlowOutput m_Out;

	private bool m_IsBlocked;

	private Vector3 m_HitPoint;

	private float m_HitDistance;

	private LineRenderer[] m_LightLines;

	private int m_LightLineCount;

	private Transform m_LightStart;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("启用", OnFlowEnable);
		AddFlowInput("停用", OnFlowDisable);
		AddFlowInput("执行一次", OnFlowExecuteOnce);
		m_ObjectId = AddValueInput<int>("物件ID");
		m_MaxDistance = AddValueInput<float>("最大距离");
		m_StartOffset = AddValueInput<float>("射线起点偏移");
		AddValueOutput("是否被遮挡", () => m_IsBlocked);
		AddValueOutput("命中点", () => m_HitPoint);
		AddValueOutput("命中距离", () => m_HitDistance);
		m_Out = AddFlowOutput("Out");
	}

	private void OnFlowEnable(Flow f)
	{
		UpdateRaycast();
		StartUpdateRunning();
		m_Out.Call(f);
	}

	private void OnFlowDisable(Flow f)
	{
		StopUpdateRunning();
		m_Out.Call(f);
	}

	private void OnFlowExecuteOnce(Flow f)
	{
		UpdateRaycast();
		m_Out.Call(f);
	}

	protected override void OnUpdate(float deltaTime)
	{
		UpdateRaycast();
	}

	protected override void OnStop()
	{
		m_LightLines = null;
		m_LightLineCount = 0;
		m_LightStart = null;
	}

	private bool TryGetLightComponents()
	{
		if ((bool)m_LightStart && m_LightLineCount > 0)
		{
			return true;
		}
		PlayableUnit playable = Playable;
		if (playable == null)
		{
			return false;
		}
		if (!playable.TryGetPlayableObject(m_ObjectId.value, out var target))
		{
			MJLog.LogError("光线遮挡检测：找不到物件，objId: {0}", m_ObjectId.value, ELogModule.Playable);
			return false;
		}
		if (!target.TryGetWorldEntity(out var entityHandle))
		{
			return false;
		}
		ItemModelControl itemModelControl = entityHandle.GetEntity<AliveEntity>()?.model as ItemModelControl;
		if (itemModelControl == null)
		{
			return false;
		}
		List<Component> otherComponents = itemModelControl.otherComponents;
		int count = otherComponents.Count;
		int num = 0;
		Transform transform = null;
		for (int i = 0; i < count; i++)
		{
			Component component = otherComponents.get_Item(i);
			if (component is LineRenderer)
			{
				num++;
			}
			else if (transform == null && component is Transform transform2)
			{
				transform = transform2;
			}
		}
		if (num == 0 || transform == null)
		{
			return false;
		}
		m_LightStart = transform;
		if (m_LightLines == null || m_LightLines.Length < num)
		{
			m_LightLines = new LineRenderer[num];
		}
		m_LightLineCount = num;
		int num2 = 0;
		for (int j = 0; j < count; j++)
		{
			if (otherComponents.get_Item(j) is LineRenderer lineRenderer)
			{
				m_LightLines[num2++] = lineRenderer;
				lineRenderer.positionCount = 2;
				lineRenderer.SetPosition(0, m_LightStart.position);
				lineRenderer.SetPosition(1, m_LightStart.position);
			}
		}
		return true;
	}

	private void UpdateRaycast()
	{
		if (!TryGetLightComponents())
		{
			return;
		}
		float num = ((m_MaxDistance.value > 0.01f) ? m_MaxDistance.value : 100f);
		float value = m_StartOffset.value;
		Vector3 forward = m_LightStart.forward;
		Vector3 vector = m_LightStart.position;
		if (Physics.Raycast(vector + forward * value, forward, out var hitInfo, num, -5, QueryTriggerInteraction.Ignore))
		{
			m_IsBlocked = true;
			m_HitPoint = hitInfo.point;
			m_HitDistance = hitInfo.distance;
		}
		else
		{
			m_IsBlocked = false;
			m_HitPoint = vector + forward * num;
			m_HitDistance = num;
		}
		for (int i = 0; i < m_LightLineCount; i++)
		{
			LineRenderer lineRenderer = m_LightLines[i];
			if ((bool)lineRenderer)
			{
				lineRenderer.SetPosition(0, vector);
				lineRenderer.SetPosition(1, m_HitPoint);
			}
		}
	}
}
