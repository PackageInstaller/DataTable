using UnityEngine;

namespace Lens.Gameplay.Story.ResStream;

public struct StoryResStubSnapshot
{
	public Transform container;

	public int siblingIndex;

	public string goName;

	public Vector3 localPosition;

	public Quaternion localRotation;

	public Vector3 localScale;

	public bool isActiveSelf;

	public bool isRect;

	public Vector2 anchorMin;

	public Vector2 anchorMax;

	public Vector2 pivot;

	public Vector2 sizeDelta;

	public Vector3 anchoredPosition3D;

	public static StoryResStubSnapshot Capture(Transform source)
	{
		StoryResStubSnapshot result = new StoryResStubSnapshot
		{
			container = source.parent,
			siblingIndex = source.GetSiblingIndex(),
			goName = source.gameObject.name,
			localPosition = source.localPosition,
			localRotation = source.localRotation,
			localScale = source.localScale,
			isActiveSelf = source.gameObject.activeSelf
		};
		if (source is RectTransform rectTransform)
		{
			result.isRect = true;
			result.anchorMin = rectTransform.anchorMin;
			result.anchorMax = rectTransform.anchorMax;
			result.pivot = rectTransform.pivot;
			result.sizeDelta = rectTransform.sizeDelta;
			result.anchoredPosition3D = rectTransform.anchoredPosition3D;
		}
		return result;
	}
}
