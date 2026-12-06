using System;
using UnityEngine;

namespace Darkov.Common;

[Serializable]
public class DarkovDeathPosPlan
{
	public uint id;

	public Vector3[] vertices = new Vector3[4];

	public Vector3 fixPosition;

	public DarkovDeathPosPlan CFNAOEAFCEB()
	{
		return new DarkovDeathPosPlan
		{
			id = id,
			vertices = ((vertices == null) ? null : ((Vector3[])vertices.Clone())),
			fixPosition = fixPosition
		};
	}
}
