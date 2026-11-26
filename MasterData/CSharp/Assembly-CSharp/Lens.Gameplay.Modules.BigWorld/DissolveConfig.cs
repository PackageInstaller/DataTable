using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[CreateAssetMenu(menuName = "CreateCustomAsset/DissolveConfig")]
public class DissolveConfig : ScriptableObject
{
	public Texture dissolveTex;

	[ColorUsage(true, true)]
	public Color dissolveColor;

	public float texDissolveRange;

	public float texDissolveValue;

	public float uvDissolveRange;

	public float uvDissolveValue;

	public float uvDissolveNoiseIntensity;
}
