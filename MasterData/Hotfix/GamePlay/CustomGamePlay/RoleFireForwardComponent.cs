using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class RoleFireForwardComponent : BaseComponent
{
	public float3 LastFireDirection;

	public float3 EndPosition;

	public uint LastFireDirectionFrame;

	public override void OnReset()
	{
		LastFireDirection = float3.zero;
		EndPosition = float3.zero;
		LastFireDirectionFrame = 0u;
	}
}
