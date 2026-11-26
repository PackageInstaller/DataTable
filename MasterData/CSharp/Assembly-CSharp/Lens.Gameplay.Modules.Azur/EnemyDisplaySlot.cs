using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public struct EnemyDisplaySlot
{
	public Vector3 pos;

	public Quaternion rot;

	public bool IsNearEqual(Vector3 comparePos, Quaternion compareRot)
	{
		if (comparePos == pos)
		{
			return compareRot == rot;
		}
		return false;
	}

	public void Reset()
	{
		pos = Vector3.zero;
		rot = Quaternion.identity;
	}
}
