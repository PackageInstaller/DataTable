using System;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.World.Tools;

[Serializable]
public class BattleEnemyInfo : BattleSerializable
{
	public ECampType camp = ECampType.Monster;

	public int groupId;

	public bool isBlueActive;

	public int unitGroupId;

	public Vector3 position;

	public Vector3 angle;
}
