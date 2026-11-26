using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.World.Tools;

public class BlockNode
{
	public int blockID;

	public Bounds bound;

	public List<Transform> transList = new List<Transform>();

	public int capacity => transList.Count;

	public void InsertTrans(Transform trans)
	{
		transList.Add(trans);
	}
}
