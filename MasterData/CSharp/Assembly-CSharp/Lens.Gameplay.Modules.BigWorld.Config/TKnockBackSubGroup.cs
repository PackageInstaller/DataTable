using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TKnockBackSubGroup
{
	public int force;

	public string desc;

	[FormerlySerializedAs("KnockBackOnGround")]
	[SerializeField]
	public TKnockBack currentMoveTypeKnockBack = new TKnockBack();

	[SerializeField]
	public TKnockBack KnockBackOnAir = new TKnockBack();
}
