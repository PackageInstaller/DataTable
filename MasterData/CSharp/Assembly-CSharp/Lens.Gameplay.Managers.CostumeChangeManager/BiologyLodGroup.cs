using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[RequireComponent(typeof(BiologyAvatar))]
public class BiologyLodGroup : MonoBehaviour
{
	public BiologyAvatar avatar;

	public Camera camera;

	private void Awake()
	{
		TryGetComponent<BiologyAvatar>(out avatar);
	}

	private void OnDrawGizmos()
	{
	}
}
