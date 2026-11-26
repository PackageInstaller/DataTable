using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeBuildingEffect : MonoBehaviour
{
	[SerializeField]
	private ParticleSystem smoke1;

	[SerializeField]
	private ParticleSystem smoke2;

	[SerializeField]
	private GameObject smokeGo;

	[SerializeField]
	private GameObject upgradeGo;

	private void OnEnable()
	{
		upgradeGo.SetActive(value: false);
		smokeGo.SetActive(value: false);
	}

	public void PlaySmoke(int width, int length)
	{
		ParticleSystem.ShapeModule shape = smoke1.shape;
		shape.scale = new Vector3(width, length, 1f);
		ParticleSystem.ShapeModule shape2 = smoke2.shape;
		shape2.scale = new Vector3(width, length, 1f);
		smokeGo.SetActive(value: false);
		smokeGo.SetActive(value: true);
	}

	public void PlayUpgrade()
	{
		upgradeGo.SetActive(value: false);
		upgradeGo.SetActive(value: true);
	}
}
