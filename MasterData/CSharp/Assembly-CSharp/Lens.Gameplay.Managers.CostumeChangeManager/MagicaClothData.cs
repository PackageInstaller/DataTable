using System;
using Lens.Gameplay.Tools.MagicaCloth;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class MagicaClothData
{
	public int nameHash;

	public BaseCloth component;

	public float defBlendWeight => component.BlendWeight;
}
