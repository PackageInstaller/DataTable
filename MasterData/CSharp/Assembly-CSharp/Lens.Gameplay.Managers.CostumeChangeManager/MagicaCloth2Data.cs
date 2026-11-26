using System;
using MagicaCloth2;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class MagicaCloth2Data
{
	public int nameHash;

	public MagicaCloth component;

	[NonSerialized]
	public float defBlendWeight;
}
