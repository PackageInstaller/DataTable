using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Home;

[ExecuteInEditMode]
public class HomeGridChoiceEffect : MonoBehaviour
{
	[SerializeField]
	private List<Transform> edgeXNodes;

	[SerializeField]
	private List<Transform> edgeYNodes;

	[SerializeField]
	private RectTransform targetRect;

	private const float edgeUnitLength = 2f;

	private const float edgeBeginLength = 1.56f;

	private void OnEnable()
	{
		RefreshSize();
	}

	public void RefreshSize()
	{
		Rect rect = targetRect.rect;
		float x = 1.56f + (rect.width - 1f) * 2f;
		foreach (Transform edgeXNode in edgeXNodes)
		{
			edgeXNode.localScale = new Vector3(x, 1f, 1f);
		}
		float x2 = 1.56f + (rect.height - 1f) * 2f;
		foreach (Transform edgeYNode in edgeYNodes)
		{
			edgeYNode.localScale = new Vector3(x2, 1f, 1f);
		}
	}
}
