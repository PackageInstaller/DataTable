using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class CTriditionalStyleStoryUIUtil
{
	public static void AdjustUIPosByHud(Camera p1, GameObject p2, Vector3 p3)
	{
		Vector3 position = p1.WorldToViewportPoint(p3);
		Camera componentInParent = p2.GetComponentInParent<Camera>();
		if (!(componentInParent == null))
		{
			Vector3 vector = componentInParent.ViewportToWorldPoint(position);
			if (Vector3.SqrMagnitude(p2.transform.position - vector) > 1E-05f)
			{
				p2.transform.position = vector;
			}
		}
	}
}
