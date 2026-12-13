using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class TestRayCast : MonoBehaviour
{
	private void Update()
	{
		DetectRayCast();
	}

	private void DetectRayCast()
	{
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.position = Input.mousePosition;
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(pointerEventData, list);
		Debug.Log($"Number of raycast triggered: {list.Count}");
		foreach (RaycastResult item in list)
		{
			Debug.Log(item.gameObject.name);
		}
	}
}
