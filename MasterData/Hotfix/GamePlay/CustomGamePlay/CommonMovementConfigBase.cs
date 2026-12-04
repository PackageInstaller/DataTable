using System;

namespace CustomGamePlay;

[Serializable]
public abstract class CommonMovementConfigBase : MovementConfigBase
{
	public override bool isAdditiveMove => false;
}
