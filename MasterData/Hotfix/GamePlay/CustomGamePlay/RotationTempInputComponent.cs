using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class RotationTempInputComponent : BaseComponent
{
	public float2 AutoRotationTotalInput = 0;

	public float2 AutoRotationInput = 0;

	public override void OnReset()
	{
		AutoRotationTotalInput = 0;
	}
}
