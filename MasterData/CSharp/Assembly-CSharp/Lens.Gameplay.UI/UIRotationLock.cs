using UnityEngine;

namespace Lens.Gameplay.UI;

public class UIRotationLock : MonoBehaviour
{
	[SerializeField]
	private float m_rotation;

	private void LateUpdate()
	{
		transform.rotation = Quaternion.Euler(0f, 0f, m_rotation);
	}
}
