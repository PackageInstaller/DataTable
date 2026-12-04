using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class SpawnRecordComponent : BaseComponent
{
	public float3 Position;

	public float3 Rotation;

	public override void OnReset()
	{
		Position = float3.zero;
		Rotation = float3.zero;
	}
}
