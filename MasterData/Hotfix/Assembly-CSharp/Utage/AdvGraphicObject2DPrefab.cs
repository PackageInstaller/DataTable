using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/ADV/Internal/GraphicObject/AdvGraphicObject2DPrefab")]
public class AdvGraphicObject2DPrefab : AdvGraphicObjectPrefabBase
{
	protected SpriteRenderer sprite;

	protected override void ChangeResourceOnDrawSub(AdvGraphicInfo graphic)
	{
		sprite = currentObject.GetComponent<SpriteRenderer>();
	}

	internal override void OnEffectColorsChange(AdvEffectColor color)
	{
		if (!(sprite == null))
		{
			sprite.color = color.MulColor;
		}
	}

	public AdvGraphicObject2DPrefab()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}
}
