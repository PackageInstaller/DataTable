using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[PreferBinarySerialization]
public class BakedMotionData : ScriptableObject
{
	public int frameCount;

	public bool isLoop;

	public float[] flattenedData;
}
