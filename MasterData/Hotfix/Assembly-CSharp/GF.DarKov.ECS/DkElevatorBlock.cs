using System.Collections.Generic;
using UnityEngine;

namespace GF.DarKov.ECS;

public class DkElevatorBlock : MonoBehaviour
{
	public JJHIGFGHGMP Shape;

	public Vector3 Size = Vector3.one;

	public Vector3 Center = Vector3.zero;

	[Tooltip("在这些状态下该碰撞体会生效。墙填全部(226,227)，门只填运行态(227)。")]
	public List<uint> ActiveStates = new List<uint>();

	public bool BlockMove = true;

	public bool BlockBullet = true;

	public bool KPFLJOKHAHN(uint DCNCKLOKFJM)
	{
		if (ActiveStates == null)
		{
			return false;
		}
		for (int i = 0; i < ActiveStates.Count; i++)
		{
			if (ActiveStates.get_Item(i) == DCNCKLOKFJM)
			{
				return true;
			}
		}
		return false;
	}
}
