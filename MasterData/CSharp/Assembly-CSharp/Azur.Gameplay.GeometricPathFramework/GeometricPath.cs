using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Framework;
using UnityEngine;

namespace Azur.Gameplay.GeometricPathFramework;

public class GeometricPath : IClass
{
	private List<BasePathSegment> m_Segments;

	private float m_PathLength;

	private const float PARALLEL_ANGLE_THRESHOLD = 1f;

	private const float LENGTH_SQR_DIFF_THRESHOLD = 0.0001f;

	private const float HEIGHT_DIFF_THRESHOLD = 0.001f;

	private const float MIN_PATH_LENGTH_FOR_DIR_SQR = 0.01f;

	public List<BasePathSegment> segments => m_Segments;

	public float pathLength => m_PathLength;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		m_Segments.Clear();
		m_PathLength = 0f;
	}

	public void Initialize(List<Vector3> positions, List<Vector3> forwardDirs, List<PathSegmentType> segmentTypes, PathSegmentType defaultSegmentType = PathSegmentType.StandardLinear)
	{
		int num = positions.Count - 1;
		int count = forwardDirs.Count;
		int count2 = segmentTypes.Count;
		m_Segments = new List<BasePathSegment>(num);
		m_PathLength = 0f;
		if (num > 0 && count >= 0)
		{
			Vector3 startPosition = positions.get_Item(0);
			Vector3 vector = forwardDirs.get_Item(0);
			for (int i = 1; i <= num; i++)
			{
				Vector3 vector2 = positions.get_Item(i);
				Vector3 vector3 = ((i < count) ? forwardDirs.get_Item(i) : (vector2 - vector).normalized);
				PathSegmentType segmentType = ((i < count2) ? segmentTypes.get_Item(i) : defaultSegmentType);
				m_Segments.Add(CreateBasicSegment(startPosition, vector, vector2, vector3, segmentType, ref m_PathLength));
				startPosition = vector2;
				vector = vector3;
			}
		}
	}

	public void Initialize(List<BasePathSegment> segments, bool needUpdateSegmentCoverages = false)
	{
		int count = segments.Count;
		m_Segments = new List<BasePathSegment>(count);
		m_PathLength = 0f;
		for (int i = 0; i < count; i++)
		{
			BasePathSegment basePathSegment = segments.get_Item(i);
			m_Segments.Add(basePathSegment);
			m_PathLength += basePathSegment.length;
		}
		if (needUpdateSegmentCoverages)
		{
			UpdateSegmentCoverages(0f);
		}
	}

	public void Initialize(BasePathSegment segment, bool needUpdateSegmentCoverages = false)
	{
		m_Segments = new List<BasePathSegment> { segment };
		m_PathLength = segment.length;
		if (needUpdateSegmentCoverages)
		{
			UpdateSegmentCoverages(0f);
		}
	}

	public static BasePathSegment CreateBasicSegment(Vector3 startPosition, Vector3 startForward, Vector3 endPosition, Vector3 endForward, PathSegmentType segmentType, ref float startCoverage)
	{
		switch (segmentType)
		{
		case PathSegmentType.StandardLinear:
			return StandardLinearSegmentCreationHelper(startPosition, startForward, endPosition, endForward, ref startCoverage);
		case PathSegmentType.Linear:
			return LinearSegmentCreationHelper(startPosition, startForward, endPosition, endForward, ref startCoverage);
		case PathSegmentType.StandardCircular:
			return StandardCircularSegmentCreationHelper(startPosition, startForward, endPosition, endForward, ref startCoverage);
		case PathSegmentType.Circular:
			return CircularSegmentCreationHelper(startPosition, startForward, endPosition, endForward, ref startCoverage);
		case PathSegmentType.DoubleCircular:
			return DoubleCircularSegmentCreationHelper(startPosition, startForward, endPosition, endForward, ref startCoverage);
		default:
		{
			LinearPathSegment linearPathSegment = new LinearPathSegment(startPosition, startForward, endPosition, endForward, startCoverage);
			linearPathSegment.Setup();
			startCoverage = linearPathSegment.endPathCoverage;
			return linearPathSegment;
		}
		}
	}

	public static BasePathSegment StandardLinearSegmentCreationHelper(Vector3 startPosition, Vector3 startForward, Vector3 endPosition, Vector3 endForward, ref float startCoverage)
	{
		StandardLinearPathSegment standardLinearPathSegment = new StandardLinearPathSegment(startPosition, startForward, endPosition, endForward, startCoverage);
		standardLinearPathSegment.Setup();
		startCoverage = standardLinearPathSegment.endPathCoverage;
		return standardLinearPathSegment;
	}

	public static BasePathSegment LinearSegmentCreationHelper(Vector3 startPosition, Vector3 startForward, Vector3 endPosition, Vector3 endForward, ref float startCoverage)
	{
		if (Vector3.Angle(startForward, endForward) < 1f)
		{
			return StandardLinearSegmentCreationHelper(startPosition, startForward, endPosition, endForward, ref startCoverage);
		}
		LinearPathSegment linearPathSegment = new LinearPathSegment(startPosition, startForward, endPosition, endForward, startCoverage);
		linearPathSegment.Setup();
		startCoverage = linearPathSegment.endPathCoverage;
		return linearPathSegment;
	}

	public static BasePathSegment StandardCircularSegmentCreationHelper(Vector3 startPosition, Vector3 startForward, Vector3 endPosition, Vector3 endForward, ref float startCoverage)
	{
		Vector3 to = endPosition - startPosition;
		if (Vector3.Angle(endForward, to) < 1f)
		{
			return LinearSegmentCreationHelper(startPosition, startForward, endPosition, endForward, ref startCoverage);
		}
		StandardCircularPathSegment standardCircularPathSegment = new StandardCircularPathSegment(startPosition, startForward, endPosition, endForward, startCoverage);
		standardCircularPathSegment.Setup();
		startCoverage = standardCircularPathSegment.endPathCoverage;
		return standardCircularPathSegment;
	}

	public static BasePathSegment CircularSegmentCreationHelper(Vector3 startPosition, Vector3 startForward, Vector3 endPosition, Vector3 endForward, ref float startCoverage)
	{
		Vector3 to = endPosition - startPosition;
		if (Vector3.Angle(startForward + endForward, to) < 1f)
		{
			return StandardCircularSegmentCreationHelper(startPosition, startForward, endPosition, endForward, ref startCoverage);
		}
		CircularPathSegment circularPathSegment = new CircularPathSegment(startPosition, startForward, endPosition, endForward, startCoverage);
		circularPathSegment.Setup();
		startCoverage = circularPathSegment.endPathCoverage;
		return circularPathSegment;
	}

	public static BasePathSegment DoubleCircularSegmentCreationHelper(Vector3 startPosition, Vector3 startForward, Vector3 endPosition, Vector3 endForward, ref float startCoverage)
	{
		Vector3 to = endPosition - startPosition;
		if (Vector3.Angle(startForward + endForward, to) < 1f)
		{
			return StandardCircularSegmentCreationHelper(startPosition, startForward, endPosition, endForward, ref startCoverage);
		}
		DoubleCircularPathSegment doubleCircularPathSegment = new DoubleCircularPathSegment(startPosition, startForward, endPosition, endForward, startCoverage);
		doubleCircularPathSegment.Setup();
		startCoverage = doubleCircularPathSegment.endPathCoverage;
		return doubleCircularPathSegment;
	}

	public static BasePathSegment StandardFullCirclePathSegmentCreationHelper(Vector3 startPosition, Vector3 startForward, Vector3 center, float radius, ref float startCoverage)
	{
		StandardFullCirclePathSegment standardFullCirclePathSegment = new StandardFullCirclePathSegment(startPosition, startForward, center, radius, startCoverage);
		standardFullCirclePathSegment.Setup();
		startCoverage = standardFullCirclePathSegment.endPathCoverage;
		return standardFullCirclePathSegment;
	}

	public static BasePathSegment FullCircleSegmentCreationHelper(Vector3 startPosition, Vector3 startForward, Vector3 center, float radius, Vector3 circleUp, ref float startCoverage)
	{
		if (Mathf.Abs((center - startPosition).sqrMagnitude - radius * radius) < 0.0001f && Mathf.Abs(Vector3.Dot(startPosition - center, circleUp)) < 0.001f)
		{
			return StandardFullCirclePathSegmentCreationHelper(startPosition, startForward, center, radius, ref startCoverage);
		}
		FullCirclePathSegment fullCirclePathSegment = new FullCirclePathSegment(startPosition, startForward, center, radius, circleUp, startCoverage);
		fullCirclePathSegment.Setup();
		startCoverage = fullCirclePathSegment.endPathCoverage;
		return fullCirclePathSegment;
	}

	public static void SmoothPathSegmentsGenerationHelper(List<Vector3> path, Vector3 initForward, Vector3 finalForward, float jointRadius, List<BasePathSegment> outSegments, Vector3 queryPosition, int queryOrigNextIndex, out int queryResultNextIndex)
	{
		outSegments.Clear();
		queryResultNextIndex = 0;
		if (path != null && path.Count > 1)
		{
			int num = Mathf.Clamp(queryOrigNextIndex, 1, path.Count - 1);
			Vector3 startPosition = path.get_Item(0);
			Vector3 prevPosition = path.get_Item(0);
			Vector3 prevForward = initForward;
			float startCoverage = 0f;
			for (int i = 1; i < path.Count; i++)
			{
				bool isQuerySegment = num == i;
				SmoothPathStepHelper(startPosition, path.get_Item(i), jointRadius, ref prevPosition, ref prevForward, ref startCoverage, outSegments, isQuerySegment, queryPosition, ref queryResultNextIndex);
				startPosition = path.get_Item(i);
			}
			BasePathSegment item = DoubleCircularSegmentCreationHelper(prevPosition, prevForward, path.get_Item(path.Count - 1), finalForward, ref startCoverage);
			outSegments.Add(item);
		}
	}

	public static void SmoothPathStepHelper(Vector3 startPosition, Vector3 targetPosition, float jointRadius, ref Vector3 prevPosition, ref Vector3 prevForward, ref float startCoverage, List<BasePathSegment> cumSegments, bool isQuerySegment, Vector3 queryPosition, ref int queryResultNextIndex)
	{
		Vector3 vector = targetPosition - startPosition;
		float sqrMagnitude = vector.sqrMagnitude;
		Vector3 vector2;
		Vector3 vector4;
		if (sqrMagnitude > 4f * jointRadius * jointRadius)
		{
			vector2 = vector.normalized;
			Vector3 vector3 = startPosition + jointRadius * vector2;
			BasePathSegment item = DoubleCircularSegmentCreationHelper(prevPosition, prevForward, vector3, vector2, ref startCoverage);
			vector4 = startPosition + (Mathf.Sqrt(sqrMagnitude) - jointRadius) * vector2;
			BasePathSegment item2 = StandardLinearSegmentCreationHelper(vector3, vector2, vector4, vector2, ref startCoverage);
			cumSegments.Add(item);
			cumSegments.Add(item2);
			if (isQuerySegment)
			{
				if ((queryPosition - startPosition).sqrMagnitude < jointRadius * jointRadius)
				{
					queryResultNextIndex = cumSegments.Count - 1;
				}
				else if ((queryPosition - targetPosition).sqrMagnitude < jointRadius * jointRadius)
				{
					queryResultNextIndex = cumSegments.Count + 1;
				}
				else
				{
					queryResultNextIndex = cumSegments.Count;
				}
			}
		}
		else if (sqrMagnitude >= 0.01f)
		{
			vector4 = startPosition + vector * 0.5f;
			vector2 = vector.normalized;
			BasePathSegment item3 = DoubleCircularSegmentCreationHelper(prevPosition, prevForward, vector4, vector2, ref startCoverage);
			cumSegments.Add(item3);
			if (isQuerySegment)
			{
				if ((queryPosition - startPosition).sqrMagnitude < (queryPosition - targetPosition).sqrMagnitude)
				{
					queryResultNextIndex = cumSegments.Count;
				}
				else
				{
					queryResultNextIndex = cumSegments.Count + 1;
				}
			}
		}
		else
		{
			vector4 = targetPosition;
			vector2 = prevForward;
			BasePathSegment item4 = StandardLinearSegmentCreationHelper(prevPosition, prevForward, vector4, vector2, ref startCoverage);
			cumSegments.Add(item4);
			if (isQuerySegment)
			{
				queryResultNextIndex = cumSegments.Count;
			}
		}
		prevPosition = vector4;
		prevForward = vector2;
	}

	public static Vector3 DetermineRawPathDirectionAtStepIndex(List<Vector3> path, int stepIndex, Vector3 defaultDirection)
	{
		List<Vector3> list = AzurCollectionPool<List<Vector3>, Vector3>.Get();
		DetermineRawPathDirections(path, Vector3.forward, list);
		int index = Mathf.Clamp(stepIndex, 0, list.Count - 1);
		Vector3 result = list.get_Item(index);
		AzurCollectionPool<List<Vector3>, Vector3>.Release(list);
		return result;
	}

	public static void DetermineRawPathDirections(List<Vector3> path, Vector3 defaultDirection, List<Vector3> outForwardDirs)
	{
		outForwardDirs.Clear();
		if (path == null || path.Count <= 1)
		{
			return;
		}
		Vector3 direction = defaultDirection;
		int num = -1;
		for (int i = 0; i < path.Count - 1; i++)
		{
			Vector3 vector = path.get_Item(i + 1) - path.get_Item(i);
			if (vector.sqrMagnitude >= 0.01f)
			{
				Vector3 normalized = vector.normalized;
				FillDirectionHelper(normalized, i - num, outForwardDirs);
				direction = normalized;
				num = i;
			}
		}
		FillDirectionHelper(direction, path.Count - 2 - num, outForwardDirs);
	}

	private static void FillDirectionHelper(Vector3 direction, int fillCount, List<Vector3> outForwardDirs)
	{
		for (int i = 0; i < fillCount; i++)
		{
			outForwardDirs.Add(direction);
		}
	}

	public void Advance(ref int segIndex, float newPathCoverage, Action<BasePathSegment, float> updator)
	{
		BasePathSegment basePathSegment = m_Segments.get_Item(segIndex);
		float startPathCoverage = basePathSegment.startPathCoverage;
		if (newPathCoverage <= startPathCoverage)
		{
			updator?.Invoke(basePathSegment, startPathCoverage);
			return;
		}
		while (true)
		{
			if (newPathCoverage <= basePathSegment.endPathCoverage)
			{
				updator?.Invoke(basePathSegment, newPathCoverage);
				return;
			}
			segIndex++;
			if (segIndex >= m_Segments.Count)
			{
				break;
			}
			basePathSegment = m_Segments.get_Item(segIndex);
		}
		segIndex = m_Segments.Count - 1;
		basePathSegment = m_Segments.get_Item(segIndex);
		updator?.Invoke(basePathSegment, basePathSegment.endPathCoverage);
	}

	public void UpdateSegmentCoverages(float startCoverage)
	{
		float startCoverage2 = startCoverage;
		for (int i = 0; i < m_Segments.Count; i++)
		{
			m_Segments.get_Item(i).UpdateSegmentCoverage(ref startCoverage2);
		}
	}
}
