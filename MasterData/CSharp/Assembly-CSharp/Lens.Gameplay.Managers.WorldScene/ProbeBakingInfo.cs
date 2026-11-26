using System;

namespace Lens.Gameplay.Managers.WorldScene;

[Serializable]
public class ProbeBakingInfo
{
	public SerializableVector3 center;

	public SerializableVector3 size;

	public float intensity;

	public float blendDistance;

	public bool boxProjection;

	public bool useColorTex;

	public int importance;

	public ProbeBakingInfoExtra extra;
}
