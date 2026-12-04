using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[Singleton]
[DontSerialize]
public class BuffShowControllerSingletonComponent : BaseComponent
{
	public int BuffID;

	public float scale;

	public float2 Offset;

	public bool IsMirror;

	public int UIType;

	public override void OnReset()
	{
	}
}
