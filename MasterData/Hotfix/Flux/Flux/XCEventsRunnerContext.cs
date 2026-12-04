using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.Math;
using Entitas;
using UnityEngine;

namespace Flux;

public class XCEventsRunnerContext : IResetable
{
	public Vector3 TargetPoint = AIUtility.InvalidLocation.ToVector3();

	public uint TargetEntityId;

	public List<PointWrapper> PointDistributionResults = new List<PointWrapper>();

	private int PointDistributionItr;

	private Dictionary<int, List<PointWrapper>> PointDistributionData = new Dictionary<int, List<PointWrapper>>();

	public bool GetPointDistributionPoint(out PointWrapper pointWrapper)
	{
		if (PointDistributionResults.Count <= 0)
		{
			pointWrapper = default;
			return false;
		}
		pointWrapper = PointDistributionResults.get_Item(PointDistributionItr % PointDistributionResults.Count);
		PointDistributionItr++;
		return true;
	}

	public void Reset()
	{
		TargetPoint = AIUtility.InvalidLocation.ToVector3();
		TargetEntityId = 0u;
		PointDistributionItr = 0;
		PointDistributionResults.Clear();
		foreach (KeyValuePair<int, List<PointWrapper>> pointDistributionDatum in PointDistributionData)
		{
			CollectionPool<List<PointWrapper>, PointWrapper>.Release(pointDistributionDatum.Value);
		}
		PointDistributionData.Clear();
	}

	public void AddPointList(int id, List<PointWrapper> points)
	{
		if (points != null && points.Count > 0)
		{
			if (PointDistributionData.ContainsKey(id))
			{
				CollectionPool<List<PointWrapper>, PointWrapper>.Release(PointDistributionData.get_Item(id));
				PointDistributionData.set_Item(id, points);
			}
			else
			{
				PointDistributionData.Add(id, points);
			}
		}
	}

	public bool TryGetPointList(int id, out List<PointWrapper> list)
	{
		return PointDistributionData.TryGetValue(id, out list);
	}
}
