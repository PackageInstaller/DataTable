using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class SpotLightTrigger : MonoBehaviour
{
	public SpotLightTag spotLightTag;

	private void OnTriggerEnter(Collider other)
	{
		spotLightTag?.OnTriggerEnter(other);
	}

	private void OnTriggerExit(Collider other)
	{
		spotLightTag?.OnTriggerExit(other);
	}
}
