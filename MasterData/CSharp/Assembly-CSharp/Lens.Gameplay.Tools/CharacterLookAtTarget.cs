using UnityEngine;

namespace Lens.Gameplay.Tools;

public class CharacterLookAtTarget : MonoBehaviour
{
	public Color gizmoColor = Color.yellow;

	private void OnDrawGizmos()
	{
		Gizmos.color = gizmoColor;
		Gizmos.DrawSphere(transform.position, 0.1f);
	}
}
