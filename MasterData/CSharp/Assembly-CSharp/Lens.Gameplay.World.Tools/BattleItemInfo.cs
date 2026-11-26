using System;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.World.Tools;

[Serializable]
public class BattleItemInfo : BattleSerializable
{
	public ECampType camp = ECampType.Neutrality;

	public int unitGroupId;

	public Vector3 position;

	public Vector3 angle;
}
