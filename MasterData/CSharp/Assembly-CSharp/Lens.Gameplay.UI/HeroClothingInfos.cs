using UnityEngine;

namespace Lens.Gameplay.UI;

[CreateAssetMenu(menuName = "CreateCustomAsset/角色皮肤界面配置", fileName = "HeroClothingInfos")]
public class HeroClothingInfos : ScriptableObject
{
	public float rotateSpeed = 0.5f;

	public float cameraMoveSpeed = 0.002f;

	public float pinchSpeed = 0.5f;

	public float minDistance = -5f;

	public float maxDistance = 1f;

	public float nearRangeY = 0.3f;

	public float farRangeY = 0.2f;
}
