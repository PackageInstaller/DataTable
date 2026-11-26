using System;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryWeaponDissolveBehaviour : PlayableBehaviour
{
	public float textureDissolveValue;

	public float uvDissolveValue;

	public float diffuseColorAlpha;

	public float emissionIntensity;

	public float weaponEnable;

	public float playParticle;
}
