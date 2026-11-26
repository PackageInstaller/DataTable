using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GeometricPathFramework;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class CommonGeometricPathMoveBehavior : GeometricPathMoveBehavior
{
	private int m_IndexOffset;

	public int CurrentPathProgressIndex => m_SegIndex - m_IndexOffset;

	public void SetupPath(List<BasePathSegment> pathSegments, Vector3 initPosition, Vector3 initForward, int startIndex = 0)
	{
		if (pathSegments == null)
		{
			return;
		}
		if (pathSegments.Count < startIndex)
		{
			m_SegIndex = pathSegments.Count;
			return;
		}
		m_IndexOffset = -startIndex + 2;
		List<BasePathSegment> list = AzurCollectionPool<List<BasePathSegment>, BasePathSegment>.Get();
		float startCoverage = 0f;
		BasePathSegment item = GeometricPath.DoubleCircularSegmentCreationHelper(m_entity.entity.transform.position, m_entity.entity.transform.forward, initPosition, initForward, ref startCoverage);
		Vector3 endPosition;
		Vector3 endForward;
		if (pathSegments.Count == startIndex)
		{
			endPosition = pathSegments.get_Item(pathSegments.Count - 1).endPosition;
			endForward = pathSegments.get_Item(pathSegments.Count - 1).endForward;
		}
		else
		{
			endPosition = pathSegments.get_Item(startIndex).startPosition;
			endForward = pathSegments.get_Item(startIndex).startForward;
		}
		BasePathSegment item2 = GeometricPath.DoubleCircularSegmentCreationHelper(initPosition, initForward, endPosition, endForward, ref startCoverage);
		list.Add(item);
		list.Add(item2);
		list.AddRange(pathSegments.GetRange(startIndex, pathSegments.Count - startIndex));
		m_Path = ClassManager.Get<GeometricPath>();
		m_Path.Initialize(list, needUpdateSegmentCoverages: true);
		AzurCollectionPool<List<BasePathSegment>, BasePathSegment>.Release(list);
	}
}
