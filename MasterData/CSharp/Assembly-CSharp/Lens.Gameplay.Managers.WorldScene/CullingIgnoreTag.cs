using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class CullingIgnoreTag : MonoBehaviour
{
	private void OnDrawGizmos()
	{
		Color color = Gizmos.color;
		Gizmos.color = Color.red;
		Gizmos.DrawWireCube(transform.position, transform.lossyScale);
		Gizmos.color = color;
	}
}
