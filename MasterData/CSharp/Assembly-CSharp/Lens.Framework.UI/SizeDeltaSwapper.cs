using UnityEngine;

namespace Lens.Framework.UI;

public class SizeDeltaSwapper : MonoBehaviour
{
	private RectTransform parentRectTransform;

	private RectTransform selfRectTransform;

	private void Start()
	{
		Transform parent = transform.parent;
		if (parent != null)
		{
			parentRectTransform = parent.GetComponent<RectTransform>();
		}
		selfRectTransform = GetComponent<RectTransform>();
	}

	public void LateUpdate()
	{
		if (parentRectTransform != null)
		{
			Vector2 vector = new Vector2(parentRectTransform.sizeDelta.y, parentRectTransform.sizeDelta.x);
			if (selfRectTransform.sizeDelta != vector)
			{
				selfRectTransform.sizeDelta = vector;
			}
		}
	}
}
