using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class SpecifyLODCollider : MonoBehaviour
{
	public int colliderLod = -1;

	public void OnValidate()
	{
		if (colliderLod != -1)
		{
			return;
		}
		LODGroup component = GetComponent<LODGroup>();
		if (component != null)
		{
			colliderLod = component.lodCount - 2;
			if (colliderLod < 0)
			{
				colliderLod = 0;
			}
		}
		else
		{
			Debug.LogError("not find lodGroup");
		}
	}
}
