using System;
using UnityEngine;

namespace Lens.Gameplay.World.Tools;

[Serializable]
public class BattleSlotInfo : BattleSerializable
{
	public int tag = -1;

	public Vector3 position;

	public Vector3 angle;
}
