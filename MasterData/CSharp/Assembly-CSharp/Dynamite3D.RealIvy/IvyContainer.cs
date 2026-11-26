using System;
using System.Collections.Generic;
using UnityEngine;

namespace Dynamite3D.RealIvy;

[Serializable]
public class IvyContainer : ScriptableObject
{
	public int lastNumberAssigned;

	public GameObject ivyGO;

	public List<BranchContainer> branches;

	public Vector3 firstVertexVector;

	private IvyContainer()
	{
		branches = new List<BranchContainer>();
		lastNumberAssigned = 0;
	}

	public void Clear()
	{
		lastNumberAssigned = 0;
		branches.Clear();
	}

	public void RemoveBranch(BranchContainer branchToDelete)
	{
		if (branchToDelete.originPointOfThisBranch != null)
		{
			branchToDelete.originPointOfThisBranch.branchContainer.ReleasePoint(branchToDelete.originPointOfThisBranch.index);
		}
		branches.Remove(branchToDelete);
	}

	public BranchContainer GetBranchContainerByBranchNumber(int branchNumber)
	{
		BranchContainer result = null;
		for (int i = 0; i < branches.Count; i++)
		{
			if (branches.get_Item(i).branchNumber == branchNumber)
			{
				result = branches.get_Item(i);
				break;
			}
		}
		return result;
	}

	public BranchPoint[] GetNearestSegmentSSBelowDistance(Vector2 pointSS, float distanceThreshold)
	{
		BranchPoint[] result = null;
		BranchPoint branchPoint = null;
		BranchPoint branchPoint2 = null;
		float num = distanceThreshold;
		for (int i = 0; i < branches.Count; i++)
		{
			for (int j = 1; j < branches.get_Item(i).branchPoints.Count; j++)
			{
				BranchPoint branchPoint3 = branches.get_Item(i).branchPoints.get_Item(j - 1);
				BranchPoint branchPoint4 = branches.get_Item(i).branchPoints.get_Item(j);
				float num2 = RealIvyMathUtils.DistanceBetweenPointAndSegmentSS(pointSS, branchPoint3.pointSS, branchPoint4.pointSS);
				if (num2 <= num)
				{
					num = num2;
					branchPoint = branchPoint3;
					branchPoint2 = branchPoint4;
				}
			}
		}
		if (branchPoint != null && branchPoint2 != null)
		{
			result = new BranchPoint[2] { branchPoint, branchPoint2 };
		}
		return result;
	}

	public BranchPoint[] GetNearestSegmentSS(Vector2 pointSS)
	{
		return GetNearestSegmentSSBelowDistance(pointSS, float.MaxValue);
	}

	public void AddBranch(BranchContainer newBranchContainer)
	{
		newBranchContainer.branchNumber = lastNumberAssigned;
		lastNumberAssigned++;
		branches.Add(newBranchContainer);
	}

	public BranchPoint GetNearestPointAllBranchesSSFrom(Vector2 pointSS)
	{
		BranchPoint result = null;
		float num = float.MaxValue;
		for (int i = 0; i < branches.Count; i++)
		{
			for (int j = 0; j < branches.get_Item(i).branchPoints.Count; j++)
			{
				float sqrMagnitude = (branches.get_Item(i).branchPoints.get_Item(j).pointSS - pointSS).sqrMagnitude;
				if (sqrMagnitude <= num)
				{
					result = branches.get_Item(i).branchPoints.get_Item(j);
					num = sqrMagnitude;
				}
			}
		}
		return result;
	}
}
