using System;

namespace Lens.Gameplay.World;

[Serializable]
public class StaticEffectAnimation
{
	public LAnimation anim;

	public string openAnim;

	public string closeAnim;

	public float openDelayTime;

	public float closeDelayTime;
}
