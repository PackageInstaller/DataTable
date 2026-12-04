using System;
using CustomGamePlay;

namespace CSnap.Client;

public class StateCondition
{
	public Func<bool> Condition { get; set; }

	public MonsterForm Form { get; set; }

	public EFireColliderHardness Hardness { get; set; }
}
