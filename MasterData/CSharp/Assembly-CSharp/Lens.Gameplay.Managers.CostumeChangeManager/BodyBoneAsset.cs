using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class BodyBoneAsset : ScriptableObject
{
	public string raceType = "";

	public BoneData[] bones = new BoneData[0];
}
