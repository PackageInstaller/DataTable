using System;

namespace CustomGamePlay;

[Serializable]
public class CustomOverrideVelocityMovementConfig : CustomMovementConfigData
{
	public CustomVelocityConfig customVelocity;

	public override void Reset()
	{
		base.Reset();
		customVelocity.Reset();
	}
}
