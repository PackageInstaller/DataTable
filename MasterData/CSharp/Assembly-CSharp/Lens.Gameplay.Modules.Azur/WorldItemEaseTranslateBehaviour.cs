using System;
using System.Collections.Generic;
using Azur.Gameplay.Units.World;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Animation;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemEaseTranslateBehaviour : WorldItemBehaviourBaseV2WithShadowForceUpdate<WorldItemEaseTranslateConfig>
{
	[SerializeField]
	private List<WorldItemTranslatePathPoint> m_PathPoints = new List<WorldItemTranslatePathPoint>();

	[SerializeField]
	private bool m_IsPlatformMove;

	[SerializeField]
	private Rigidbody m_Rigidbody;

	private float m_NormalizedProgress;

	private Vector3 m_InitialLocalPosition;

	private ulong m_WorldUnitId;

	private readonly List<Vector3> m_RoutePositions = new List<Vector3>();

	private readonly List<float> m_SegmentDistances = new List<float>();

	private readonly List<float> m_CumulativeDistances = new List<float>();

	private float m_TotalRouteDistance;

	private bool m_Loop;

	private bool m_IsFirstPass;

	private WorldItemEaseTranslateConfig m_ActiveConfig;

	private Func<float, float> m_EaseFunc;

	private readonly Dictionary<string, float> m_RecordedProgress = new Dictionary<string, float>();

	public override bool NeedPreTick => m_IsPlatformMove;

	private void OnIsPlatformMoveChanged()
	{
		if (m_IsPlatformMove)
		{
			if (m_Rigidbody == null)
			{
				m_Rigidbody = gameObject.GetOrAddComponent<Rigidbody>();
			}
			m_Rigidbody.isKinematic = true;
			m_Rigidbody.useGravity = false;
		}
		else
		{
			UnityEngine.Object.DestroyImmediate(m_Rigidbody);
			m_Rigidbody = null;
		}
	}

	public override void Init(WorldItemDataAggregate dataAggregate)
	{
		base.Init(dataAggregate);
		m_InitialLocalPosition = transform.localPosition;
		m_WorldUnitId = dataAggregate.WorldUnitId;
	}

	protected override void OnPlay(WorldItemEaseTranslateConfig config)
	{
		RecordProgressIfNeeded();
		m_ActiveConfig = config;
		float value = 0f;
		bool flag = config.needResume && m_RecordedProgress.TryGetValue(config.performanceName, out value);
		if (!TryBuildRoute(config, !flag))
		{
			StopAll();
			return;
		}
		m_IsPlaying = true;
		if (flag && m_Duration > 0f)
		{
			m_PassTime = Mathf.Clamp(value * m_Duration, 0f, m_Duration - 0.001f);
			m_NormalizedProgress = value;
		}
		else
		{
			m_PassTime = 0f;
			m_NormalizedProgress = 0f;
		}
		TryEnableEngineShadowForceUpdate();
	}

	protected override void OnPreTick(float deltaTime)
	{
		if (m_IsPlatformMove)
		{
			TickMovement(deltaTime);
		}
	}

	protected override void OnTick(float deltaTime)
	{
		if (!m_IsPlatformMove)
		{
			TickMovement(deltaTime);
		}
	}

	private void TickMovement(float deltaTime)
	{
		if (m_Duration <= 0f)
		{
			return;
		}
		m_PassTime += deltaTime;
		if (m_PassTime >= m_Duration)
		{
			if (!m_Loop)
			{
				CompleteMovement();
				return;
			}
			float num = m_PassTime - m_Duration;
			if (m_IsFirstPass && !TryBuildRoute(m_ActiveConfig, isFirstPlay: false))
			{
				CompleteMovement();
				return;
			}
			m_PassTime = ((m_Duration > 0f) ? (num % m_Duration) : 0f);
		}
		m_NormalizedProgress = Mathf.Clamp01(m_PassTime / m_Duration);
		float normalizedTime = m_EaseFunc(m_NormalizedProgress);
		ApplyPosition(EvaluatePosition(normalizedTime));
	}

	public override void SetNormalizedTime(string performName, float normalizedTime)
	{
		if (!TryGetPerform(performName, out var perform))
		{
			return;
		}
		m_CurrentPerformName = perform.performanceName;
		if (!Mathf.Approximately(normalizedTime, 0f) && !Mathf.Approximately(normalizedTime, 1f))
		{
			return;
		}
		m_ActiveConfig = perform;
		if (Mathf.Approximately(normalizedTime, 0f))
		{
			if (!TryBuildRoute(perform, isFirstPlay: true))
			{
				m_IsPlaying = false;
				TryDisableEngineShadowForceUpdate();
				return;
			}
			m_IsPlaying = false;
			m_PassTime = 0f;
			m_NormalizedProgress = 0f;
			ApplyPosition(EvaluatePosition(0f));
			TryDisableEngineShadowForceUpdate();
			return;
		}
		bool loop = perform.loop;
		if (!TryBuildRoute(perform, !loop))
		{
			m_IsPlaying = false;
			m_PassTime = m_Duration;
			TryDisableEngineShadowForceUpdate();
		}
		else if (loop)
		{
			m_IsPlaying = true;
			m_PassTime = 0f;
			m_NormalizedProgress = 0f;
			ApplyPosition(EvaluatePosition(0f));
			TryEnableEngineShadowForceUpdate();
		}
		else
		{
			m_PassTime = m_Duration;
			CompleteMovement();
		}
	}

	public override void Pause()
	{
		m_IsPlaying = false;
	}

	public override void Resume()
	{
		if (!string.IsNullOrEmpty(m_CurrentPerformName) && (m_Loop || !(m_Duration > 0f) || !(m_PassTime >= m_Duration)))
		{
			m_IsPlaying = true;
		}
	}

	protected override void OnStop(string performName)
	{
		RecordProgressIfNeeded();
		TryDisableEngineShadowForceUpdate();
	}

	public override void StopAll()
	{
		RecordProgressIfNeeded();
		m_IsPlaying = false;
		m_CurrentPerformName = string.Empty;
		m_PassTime = 0f;
		m_Duration = 0f;
		m_NormalizedProgress = 0f;
		m_TotalRouteDistance = 0f;
		m_ActiveConfig = null;
		m_EaseFunc = null;
		m_RoutePositions.Clear();
		m_SegmentDistances.Clear();
		m_CumulativeDistances.Clear();
		TryDisableEngineShadowForceUpdate();
	}

	private bool TryBuildRoute(WorldItemEaseTranslateConfig config, bool isFirstPlay)
	{
		m_RoutePositions.Clear();
		m_SegmentDistances.Clear();
		m_CumulativeDistances.Clear();
		m_Loop = config.loop;
		m_IsFirstPass = isFirstPlay;
		if (isFirstPlay)
		{
			m_RoutePositions.Add(transform.localPosition);
		}
		int count = m_RoutePositions.Count;
		if (!TryAppendTargetPositions(config))
		{
			return false;
		}
		int num = m_RoutePositions.Count - count;
		if (m_Loop && num == 1)
		{
			m_RoutePositions.Insert(count, m_InitialLocalPosition);
		}
		if (m_Loop && m_RoutePositions.Count >= 2)
		{
			m_RoutePositions.Add(m_RoutePositions.get_Item(isFirstPlay ? 1 : 0));
		}
		if (m_RoutePositions.Count < 2)
		{
			return false;
		}
		m_TotalRouteDistance = 0f;
		for (int i = 0; i < m_RoutePositions.Count - 1; i++)
		{
			float num2 = Vector3.Distance(m_RoutePositions.get_Item(i), m_RoutePositions.get_Item(i + 1));
			m_SegmentDistances.Add(num2);
			m_TotalRouteDistance += num2;
			m_CumulativeDistances.Add(m_TotalRouteDistance);
		}
		if (m_TotalRouteDistance <= 0.0001f)
		{
			transform.localPosition = m_RoutePositions.get_Item(0);
			m_Duration = 0f;
			return false;
		}
		if (config.paramType == WorldItemEaseTranslateParamType.Speed)
		{
			float num3 = Mathf.Max(0.001f, config.speed);
			m_Duration = m_TotalRouteDistance / num3;
			m_EaseFunc = Easing.Function(EaseType.Linear);
		}
		else
		{
			m_Duration = Mathf.Max(0.001f, config.durationMs / 1000f);
			m_EaseFunc = Easing.Function(config.easeType);
		}
		return true;
	}

	private bool TryAppendTargetPositions(WorldItemEaseTranslateConfig config)
	{
		if (config.pointSource == WorldItemEaseTranslatePointSource.ExpandParam)
		{
			WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(m_WorldUnitId);
			if (worldUnit == null)
			{
				return false;
			}
			WorldUnitWorldPointListComponent component = worldUnit.GetComponent<WorldUnitWorldPointListComponent>();
			if (component == null)
			{
				return false;
			}
			List<Vector3> pointList = component.GetPointList(config.worldPointListName);
			if (pointList == null || pointList.Count == 0)
			{
				return false;
			}
			for (int i = 0; i < pointList.Count; i++)
			{
				Vector3 item = ((transform.parent != null) ? transform.parent.InverseTransformPoint(pointList.get_Item(i)) : pointList.get_Item(i));
				m_RoutePositions.Add(item);
			}
			return true;
		}
		if (m_PathPoints == null || m_PathPoints.Count == 0)
		{
			return false;
		}
		if (config.targetPointIndices == null || config.targetPointIndices.Count == 0)
		{
			return false;
		}
		for (int j = 0; j < config.targetPointIndices.Count; j++)
		{
			int index = Mathf.Clamp(config.targetPointIndices.get_Item(j), 0, m_PathPoints.Count - 1);
			m_RoutePositions.Add(m_InitialLocalPosition + (m_PathPoints.get_Item(index)?.localPosition ?? Vector3.zero));
		}
		return true;
	}

	private Vector3 EvaluatePosition(float normalizedTime)
	{
		if (m_RoutePositions.Count == 0)
		{
			return transform.localPosition;
		}
		if (m_RoutePositions.Count == 1 || m_TotalRouteDistance <= 0f)
		{
			return m_RoutePositions.get_Item(0);
		}
		float num = Mathf.Clamp01(normalizedTime) * m_TotalRouteDistance;
		for (int i = 0; i < m_SegmentDistances.Count; i++)
		{
			if (num <= m_CumulativeDistances.get_Item(i) || i == m_SegmentDistances.Count - 1)
			{
				float num2 = ((i > 0) ? m_CumulativeDistances.get_Item(i - 1) : 0f);
				float num3 = m_SegmentDistances.get_Item(i);
				float value = ((num3 > 1E-05f) ? ((num - num2) / num3) : 0f);
				return Vector3.LerpUnclamped(m_RoutePositions.get_Item(i), m_RoutePositions.get_Item(i + 1), Mathf.Clamp01(value));
			}
		}
		return m_RoutePositions.get_Item(m_RoutePositions.Count - 1);
	}

	private void RecordProgressIfNeeded()
	{
		if (m_ActiveConfig != null && m_ActiveConfig.needResume && !string.IsNullOrEmpty(m_ActiveConfig.performanceName) && m_Duration > 0f)
		{
			m_RecordedProgress.set_Item(m_ActiveConfig.performanceName, m_NormalizedProgress);
		}
	}

	private void ApplyPosition(Vector3 localPosition)
	{
		if (m_IsPlatformMove && (bool)m_Rigidbody)
		{
			m_Rigidbody.position = transform.parent.TransformPoint(localPosition);
		}
		transform.localPosition = localPosition;
	}

	private void CompleteMovement()
	{
		m_IsPlaying = false;
		m_NormalizedProgress = 1f;
		if (m_RoutePositions.Count > 0)
		{
			ApplyPosition(m_RoutePositions.get_Item(m_RoutePositions.Count - 1));
		}
		TryDisableEngineShadowForceUpdate();
	}
}
