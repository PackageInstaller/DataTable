using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.World.Tools;

public class NineNode
{
	public int id;

	public Vector3 pos;

	public List<Transform> transList = new List<Transform>();

	public int capacity => transList.Count;

	public NineNode(int id)
	{
		this.id = id;
	}

	public void InsertTrans(Transform trans)
	{
		transList.Add(trans);
	}
}
