using System.Collections.Generic;
using UnityEngine;

namespace GameLogic.UI;

public interface ISceneComponent
{
	Transform BindPoint { get; set; }

	Transform Transform { get; set; }

	List<UIWidget> Widgets { get; set; }

	List<int> BaseDepth { get; set; }

	void AwakeComponent(GameObject go)
	{
		if (go == null)
		{
			return;
		}
		Transform = go.transform;
		Widgets = new List<UIWidget>();
		BaseDepth = new List<int>();
		UIWidget[] componentsInChildren = Transform.GetComponentsInChildren<UIWidget>();
		if (componentsInChildren != null)
		{
			UIWidget[] array = componentsInChildren;
			foreach (UIWidget uIWidget in array)
			{
				Widgets.Add(uIWidget);
				BaseDepth.Add(uIWidget.depth);
			}
		}
	}

	void ClearComponent()
	{
		BindPoint = null;
		Transform = null;
		Widgets.Clear();
		Widgets = null;
		BaseDepth.Clear();
		BaseDepth = null;
	}
}
