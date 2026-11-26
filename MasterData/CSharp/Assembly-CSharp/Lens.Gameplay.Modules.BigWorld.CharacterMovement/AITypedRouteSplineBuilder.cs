using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.RenderPipeline.Splines;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CharacterMovement;

internal sealed class AITypedRouteSplineBuilder
{
	internal delegate bool ProjectPoint(Vector3 point, out Vector3 grounded, out string reason);

	public const float DefaultSpacing = 0.5f;

	public const float DefaultDeviation = 1f;

	private const int MaxPoints = 512;

	private readonly List<Node> m_controls = new List<Node>(4);

	private readonly List<Vector3> m_dense = new List<Vector3>();

	private readonly List<float> m_lengths = new List<float>();

	public static float ResolveSpacing(float value)
	{
		if (!float.IsFinite(value) || !(value > 0f))
		{
			return 0.5f;
		}
		return Mathf.Clamp(value, 0.1f, 2f);
	}

	public static float ResolveDeviation(float value)
	{
		if (!float.IsFinite(value) || !(value > 0f))
		{
			return 1f;
		}
		return Mathf.Clamp(value, 0.1f, 5f);
	}

	public bool Build(IReadOnlyList<WorldPathWaypoint> route, int index, Vector3 p1, float spacing, float deviation, ProjectPoint project, List<Vector3> result, out string reason)
	{
		result.Clear();
		m_dense.Clear();
		m_lengths.Clear();
		reason = null;
		Vector3 position = route.get_Item(index).Position;
		Vector3 point = p1 * 2f - position;
		Vector3 point2 = position * 2f - p1;
		if (index >= 2 && route.get_Item(index - 1).IncomingSegmentType == EWorldPathSegmentType.NavMesh && route.get_Item(index - 2).IncomingSegmentType == EWorldPathSegmentType.NavMesh && (route.get_Item(index - 2).Position - p1).sqrMagnitude > 0.0001f)
		{
			point = route.get_Item(index - 2).Position;
		}
		if (index + 1 < route.Count && route.get_Item(index + 1).IncomingSegmentType == EWorldPathSegmentType.NavMesh && (route.get_Item(index + 1).Position - position).sqrMagnitude > 0.0001f)
		{
			point2 = route.get_Item(index + 1).Position;
		}
		m_controls.Clear();
		m_controls.Add(new Node
		{
			point = point
		});
		m_controls.Add(new Node
		{
			point = p1
		});
		m_controls.Add(new Node
		{
			point = position
		});
		m_controls.Add(new Node
		{
			point = point2
		});
		Vector3 vector = position - p1;
		float magnitude = vector.magnitude;
		if (!float.IsFinite(magnitude) || magnitude > spacing * 511f)
		{
			reason = "SampleLimit";
			return false;
		}
		int num = Mathf.Max(1, Mathf.CeilToInt(magnitude / 0.025f));
		float num2 = 0f;
		for (int i = 0; i <= num; i++)
		{
			Vector3 point3;
			if (i == num)
			{
				point3 = position;
			}
			else if (i != 0)
			{
				point3 = ((magnitude < 0.0001f) ? Vector3.Lerp(p1, position, (float)i / (float)num) : Spline_CatmullRom_Centripetal.GetPosByFade(m_controls, (1f + (float)i / (float)num) / 3f, close: false));
			}
			else
			{
				point3 = p1;
			}
			if (!project(point3, out var grounded, out reason))
			{
				return false;
			}
			Vector3 vector2 = p1 + vector * ((magnitude > 0.0001f) ? Mathf.Clamp01(Vector3.Dot(grounded - p1, vector) / vector.sqrMagnitude) : 0f);
			if ((grounded - vector2).sqrMagnitude > deviation * deviation)
			{
				reason = "CurveDeviation";
				return false;
			}
			if (m_dense.Count > 0)
			{
				num2 += Vector3.Distance(m_dense.get_Item(m_dense.Count - 1), grounded);
			}
			m_dense.Add(grounded);
			m_lengths.Add(num2);
		}
		if (!float.IsFinite(num2) || Mathf.CeilToInt(num2 / spacing) > 512)
		{
			reason = "SampleLimit";
			return false;
		}
		int j = 1;
		for (float num3 = spacing; num3 < num2; num3 += spacing)
		{
			for (; j < m_lengths.Count - 1 && m_lengths.get_Item(j) < num3; j++)
			{
			}
			float t = Mathf.InverseLerp(m_lengths.get_Item(j - 1), m_lengths.get_Item(j), num3);
			result.Add(Vector3.Lerp(m_dense.get_Item(j - 1), m_dense.get_Item(j), t));
		}
		result.Add(m_dense.get_Item(m_dense.Count - 1));
		if (result.Count > 512)
		{
			result.Clear();
			reason = "SampleLimit";
			return false;
		}
		return true;
	}
}
