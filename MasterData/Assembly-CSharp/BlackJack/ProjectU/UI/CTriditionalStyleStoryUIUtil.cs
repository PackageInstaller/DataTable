using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class CTriditionalStyleStoryUIUtil
{
	public static void AdjustUIPosByHud(Camera _1, GameObject _1, Vector3 _1)
	{
		Vector3 position = _1.WorldToViewportPoint(_1);
		Camera componentInParent = _1.GetComponentInParent<Camera>();
		if (!(componentInParent == null))
		{
			Vector3 vector = componentInParent.ViewportToWorldPoint(position);
			if (Vector3.SqrMagnitude(_1.transform.position - vector) > 1E-05f)
			{
				_1.transform.position = vector;
			}
		}
	}
}
