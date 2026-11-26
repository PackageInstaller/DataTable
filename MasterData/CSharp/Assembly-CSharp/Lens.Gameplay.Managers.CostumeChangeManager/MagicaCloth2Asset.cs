using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class MagicaCloth2Asset : ScriptableObject
{
	[Header("部件信息")]
	public string partName;

	[Header("MagicaCloth2组件配置")]
	public MagicaCloth2ComponentAsset[] magicaCloth2ComponentDatas;

	[Header("碰撞器配置 - 分离类型设计")]
	public MagicaCloth2CapsuleColliderAsset[] magicaCapsuleColliderDatas;

	public MagicaCloth2SphereColliderAsset[] magicaSphereColliderDatas;

	public MagicaCloth2PlaneColliderAsset[] magicaPlaneColliderDatas;
}
