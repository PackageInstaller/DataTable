using UnityEngine;

namespace GameLogic.UI;

public struct MaskParams(Rect rect, string path, bool mask, bool circle, TutorialEffect effect, float scaleX, float scaleY, bool search)
{
	public Rect rect = rect;

	public bool mask = mask;

	public bool circle = circle;

	public TutorialEffect effect = effect;

	public float scaleX = scaleX;

	public float scaleY = scaleY;

	public string path = path;

	public bool search = search;
}
