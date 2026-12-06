using System;
using UnityEngine;
using UnityEngine.EventSystems;

[DisallowMultipleComponent]
public class CanvasGroupProxy : UIBehaviour
{
	public Action<bool> OnEnableChanged;

	public Action<bool> OnInteractableChanged;

	protected override void OnEnable()
	{
		OnEnableChanged?.Invoke(obj: true);
	}

	protected override void OnDisable()
	{
		OnEnableChanged?.Invoke(obj: false);
	}
}
