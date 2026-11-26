using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class MagicaClothAsset : ScriptableObject
{
	public string partName;

	public BoneClothComponentAsset[] magicaBoneClothDatas;

	public BoneSpringComponentAsset[] magicaBoneSpringDatas;

	public CapsuleColliderComponentAsset[] magicaCapsuleColliderDatas;

	public SphereColliderComponentAsset[] magicaSphereColliderDatas;

	public PlaneColliderComponentAsset[] magicaPlaneColliderDatas;
}
