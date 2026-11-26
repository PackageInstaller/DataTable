using Lens.Gameplay.Tools.MagicaCloth;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class BaseClothComponentAsset : ScriptableObject
{
	public string nodeName;

	public int nodeHash;

	public BaseCloth.EMagicClothType magicClothType;
}
