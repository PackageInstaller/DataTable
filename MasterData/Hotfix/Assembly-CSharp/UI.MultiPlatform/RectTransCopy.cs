using System;
using UnityEngine;

namespace UI.MultiPlatform;

[Serializable]
public struct RectTransCopy
{
	public Vector2 anchorMin;

	public Vector2 anchorMax;

	public Vector2 anchoredPosition;

	public Vector2 sizeDelta;

	public Vector2 pivot;

	public Vector2 offsetMin;

	public Vector2 offsetMax;

	public Vector3 localScale;
}
