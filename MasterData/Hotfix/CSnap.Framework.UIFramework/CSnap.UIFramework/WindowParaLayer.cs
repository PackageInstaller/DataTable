using System.Collections.Generic;
using UnityEngine;

namespace CSnap.UIFramework;

public class WindowParaLayer : MonoBehaviour
{
	private List<GameObject> containedScreens = new List<GameObject>();

	public void AddScreen(Transform screenRectTransform)
	{
		screenRectTransform.SetParent(transform, worldPositionStays: false);
		containedScreens.Add(screenRectTransform.gameObject);
	}
}
