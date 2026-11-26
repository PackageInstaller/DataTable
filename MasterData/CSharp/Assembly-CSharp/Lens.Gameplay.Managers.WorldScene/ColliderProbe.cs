using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class ColliderProbe : MonoBehaviour
{
	public bool isRay = true;

	public float length = 5f;

	public void OnEnable()
	{
		if (isRay)
		{
			WorldSceneManager.AddRayColliderProbe(transform, length);
		}
		else
		{
			WorldSceneManager.AddPointColliderProbe(transform, length);
		}
	}

	public void SetColliderProbe(bool ray)
	{
		if (ray != isRay)
		{
			WorldSceneManager.RemoveColliderProbe(transform);
			if (ray)
			{
				WorldSceneManager.AddRayColliderProbe(transform, length);
			}
			else
			{
				WorldSceneManager.AddPointColliderProbe(transform, length);
			}
			isRay = ray;
		}
	}

	private void OnDisable()
	{
		WorldSceneManager.RemoveColliderProbe(transform);
	}

	private void OnDrawGizmosSelected()
	{
		if (isRay)
		{
			Transform transform = base.transform;
			Vector3 position = transform.position;
			Gizmos.DrawLine(position, position + transform.forward * length);
		}
		else
		{
			Gizmos.DrawWireCube(base.transform.position, new Vector3(length, length, length) * 2f);
		}
	}
}
