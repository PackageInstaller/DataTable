using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/Lib/Image Effects/Color Adjustments/RuleFade")]
[ExecuteInEditMode]
public class RuleFade : ImageEffectSingelShaderBase, IImageEffectStrength
{
	public Texture ruleTexture;

	public float vague = 0.2f;

	[Range(0f, 1f)]
	public float strength = 1f;

	public Color color = new Color(0f, 0f, 0f, 0f);

	public float Strength
	{
		get
		{
			return strength;
		}
		set
		{
			strength = value;
		}
	}

	protected override void RenderImage(RenderTexture source, RenderTexture destination)
	{
		Material.SetFloat("_Vague", vague);
		Material.SetTexture("_RuleTex", ruleTexture);
		Material.SetFloat("_Strength", Strength);
		Material.color = color;
		Graphics.Blit(source, destination, Material);
	}

	protected override void RestoreObjectsOnJsonRead()
	{
		base.RestoreObjectsOnJsonRead();
		ruleTexture = null;
	}
}
