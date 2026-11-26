using Lens.Gameplay.Tools.MagicaCloth;

namespace MagicaCloth2;

public static class MagicaClothExtension
{
	public static void SetBlendWeight(this IMagicaCloth cloth, float weight)
	{
		if (cloth is BaseCloth baseCloth)
		{
			baseCloth.BlendWeight = weight;
		}
		else if (cloth is MagicaCloth magicaCloth)
		{
			magicaCloth.blendWeightProperty = weight;
		}
	}
}
