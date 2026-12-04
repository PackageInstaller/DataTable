using CSnap.Math;
using CustomGamePlay;
using UnityEngine.AI;

namespace CSnap.Core;

public struct FNavigationLink(float inCurrentTraverseNum, float inMaxTraverseNum, ENavigationLinkTraverseType inTraverseType, OffMeshLinkData linkData) : INavigationSpecialPath, INavigationPath
{
	private float m_MaxTraverseNum = inMaxTraverseNum;

	private OffMeshLinkData m_LinkData = linkData;

	private ENavigationLinkTraverseType m_TraverseType = inTraverseType;

	public float MaxTraverserNum => m_MaxTraverseNum;

	public float CurrentTraverserNum { get; private set; } = inCurrentTraverseNum;

	public float3 Start => m_LinkData.startPos.ToFloat3();

	public float3 End => m_LinkData.endPos.ToFloat3();

	public ENavigationSpecialPathType SpecialPathType => ENavigationSpecialPathType.Link;

	public ENavigationLinkTraverseType LinkTraverseType => m_TraverseType;

	public bool Traverse(INavigationSpecialPathTraverser traverser)
	{
		float currentTraverserNum = CurrentTraverserNum + 1f;
		CurrentTraverserNum = currentTraverserNum;
		return true;
	}

	public bool EndTraverse(INavigationSpecialPathTraverser traverser)
	{
		float currentTraverserNum = CurrentTraverserNum - 1f;
		CurrentTraverserNum = currentTraverserNum;
		return true;
	}
}
