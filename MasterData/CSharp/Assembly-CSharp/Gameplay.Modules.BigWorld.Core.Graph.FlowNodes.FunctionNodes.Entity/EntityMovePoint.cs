using System;
using System.Collections.Generic;
using Azur.Gameplay.Graph.Blueprint;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Gameplay.Modules.BigWorld.Core.Graph.FlowNodes.FunctionNodes.Entity;

[Name("获取随机可移动点位", 0)]
[Category("世界/通用/entity")]
[Description("获取目标点一定范围内的随机可移动点位")]
[ContextDefinedOutputs(new Type[] { typeof(List<Vector3>) })]
public class EntityMovePoint : WorldFlowNode
{
	[SerializeField]
	private ValueInput<Vector3> m_InputPoint;

	[SerializeField]
	private ValueInput<int> m_PointCount;

	[SerializeField]
	private ValueInput<float> m_MinDistance;

	[SerializeField]
	private ValueInput<float> m_MaxDistance;

	[SerializeField]
	private ValueInput<float> m_RandomAngle;

	private List<Vector3> m_OutputPoints = new List<Vector3>();

	private FlowOutput m_Output;

	private Vector3 m_InputPointPos;

	protected override void RegisterPorts()
	{
		AddFlowInput("", OnInput);
		m_Output = AddFlowOutput("");
		m_InputPoint = AddValueInput<Vector3>("InputPoint");
		m_PointCount = AddValueInput<int>("PointCount");
		m_MinDistance = AddValueInput<float>("MinDistance");
		m_MaxDistance = AddValueInput<float>("MaxDistance");
		m_RandomAngle = AddValueInput<float>("RandomAngle");
		AddValueOutput("SinglePoint", GetSinglePoint);
		AddValueOutput("PointList", GetRandomPoints);
	}

	private Vector3 GetSinglePoint()
	{
		return GetRandomPoints().SafeGetDataSlient(0);
	}

	private void OnInput(Flow f)
	{
		if (m_Output != null)
		{
			m_Output.Call(f);
		}
	}

	private List<Vector3> GetRandomPoints()
	{
		if (m_OutputPoints.Count > 0 && m_OutputPoints.Count == m_PointCount.value && Vector3.Distance(m_InputPointPos, m_InputPoint.value) < 0.1f)
		{
			return m_OutputPoints;
		}
		m_InputPointPos = m_InputPoint.value;
		m_OutputPoints.Clear();
		if (m_RandomAngle.value > 0f)
		{
			int num = m_PointCount.value;
			if (num <= 0)
			{
				num = 1;
			}
			float num2 = 0f;
			float num3 = 360f / (float)num;
			for (int i = 0; i < m_PointCount.value; i++)
			{
				float num4 = UnityEngine.Random.Range(m_MinDistance.value, m_MaxDistance.value);
				if (i == 0)
				{
					num2 = UnityEngine.Random.Range(0, 360);
					Vector3 vector = Quaternion.Euler(0f, num2, 0f) * (Vector3.forward * num4);
					NavMeshManager.SamplePosition(m_InputPoint.value + vector, out var nearest);
					m_OutputPoints.Add(nearest);
				}
				else
				{
					num2 += UnityEngine.Random.Range(num3 - m_RandomAngle.value, num3 + m_RandomAngle.value);
					Vector3 vector2 = Quaternion.Euler(0f, num2, 0f) * (Vector3.forward * num4);
					NavMeshManager.SamplePosition(m_InputPoint.value + vector2, out var nearest2);
					m_OutputPoints.Add(nearest2);
				}
			}
		}
		else
		{
			for (int j = 0; j < m_PointCount.value; j++)
			{
				NavMeshManager.SamplePosition(m_InputPoint.value + GetRandomPointOnCircle(m_MinDistance.value, m_MaxDistance.value), out var nearest3);
				m_OutputPoints.Add(nearest3);
			}
		}
		return m_OutputPoints;
	}

	private Vector3 GetRandomPointOnCircle(float minDistance, float maxDistance)
	{
		float num = UnityEngine.Random.Range(minDistance, maxDistance);
		int num2 = UnityEngine.Random.Range(0, 360);
		return Quaternion.Euler(0f, num2, 0f) * (Vector3.forward * num);
	}
}
