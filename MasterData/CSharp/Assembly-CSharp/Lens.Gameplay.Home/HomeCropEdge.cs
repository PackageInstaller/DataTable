using Lens.Framework;
using Lens.Framework.Extension;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeCropEdge : MonoBehaviour
{
	public void SetEdge(GameObject go)
	{
		if (transform.childCount > 0)
		{
			for (int num = transform.childCount - 1; num >= 0; num--)
			{
				if (Application.isEditor)
				{
					Object.DestroyImmediate(transform.GetChild(num).gameObject);
				}
				else
				{
					Object.Destroy(transform.GetChild(num).gameObject);
				}
			}
		}
		AzurAssets.Instantiate(go, isAsync: false, transform).Result.transform.Reset();
	}
}
