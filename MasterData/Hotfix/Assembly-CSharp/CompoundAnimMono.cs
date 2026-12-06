using System;
using System.Collections.Generic;
using Lobby.World.Model;
using UnityEngine;

public class CompoundAnimMono : MonoBehaviour
{
	public bool ShowPathGizmos;

	public bool ShowBoxGizmos;

	[SerializeField]
	public List<CompoundAnimRangeData> CompoundAnimRangeDatas = new List<CompoundAnimRangeData>();

	public List<GameObject> prefabList = new List<GameObject>();

	[NonSerialized]
	public HashSet<uint> EditorVisibleIds;

	private void KKIFLLCKABP(CompoundAnimRangeData DMLAAAJAFLL)
	{
		Matrix4x4 matrix = Gizmos.matrix;
		Gizmos.matrix = Matrix4x4.TRS(DMLAAAJAFLL.centerPoint, Quaternion.Euler(DMLAAAJAFLL.rotate), DMLAAAJAFLL.size);
		Gizmos.color = new Color(0f, 1f, 0f, 0.5f);
		Gizmos.DrawCube(Vector3.zero, Vector3.one);
		Gizmos.color = Color.green;
		Gizmos.DrawWireCube(Vector3.zero, Vector3.one);
		Gizmos.matrix = matrix;
	}

	private List<Vector3> EEDLPIGPIHB(CompoundAnimRangeData PEOMDIHIEGP)
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Read out of bounds.*/;
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnDrawGizmos()
	{
		if (CompoundAnimRangeDatas == null)
		{
			return;
		}
		foreach (CompoundAnimRangeData compoundAnimRangeData in CompoundAnimRangeDatas)
		{
			if (EditorVisibleIds == null || EditorVisibleIds.Contains(compoundAnimRangeData.id))
			{
				if (compoundAnimRangeData.rangeType == CompoundAnimRangeType.Box && ShowBoxGizmos)
				{
					KKIFLLCKABP(compoundAnimRangeData);
				}
				else if (compoundAnimRangeData.rangeType == CompoundAnimRangeType.Path && ShowPathGizmos)
				{
					AOFGMCPCCPP(compoundAnimRangeData);
				}
			}
		}
	}

	private List<Vector3> AOFGMCPCCPP(CompoundAnimRangeData DMLAAAJAFLL, float CLJAGNNBCDP = 0.1f)
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Read out of bounds.*/;
	}
}
