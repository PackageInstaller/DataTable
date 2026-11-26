using Unity.Collections;
using UnityEngine;

namespace SamDriver.Decal;

internal struct Vertex(Float3 position_, Float3 normal_)
{
	[ReadOnly]
	public Float3 Position = position_;

	[ReadOnly]
	public Float3 Normal = normal_;

	public static Vertex CreateFromExisting(Vertex a, Vertex b, float tFromAToB)
	{
		tFromAToB = Mathf.Clamp01(tFromAToB);
		Float3 position_ = Float3.Lerp(a.Position, b.Position, tFromAToB);
		Float3 normal_ = Float3.Normalize(Float3.Lerp(a.Normal, b.Normal, tFromAToB));
		return new Vertex(position_, normal_);
	}
}
