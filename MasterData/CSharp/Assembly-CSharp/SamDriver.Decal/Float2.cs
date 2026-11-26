using Unity.Collections;

namespace SamDriver.Decal;

internal struct Float2(float x_, float y_)
{
	[ReadOnly]
	public readonly float x = x_;

	[ReadOnly]
	public readonly float y = y_;
}
