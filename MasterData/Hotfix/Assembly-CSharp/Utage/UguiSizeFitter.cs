using UnityEngine;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/Lib/UI/UguiSizeFitter")]
[ExecuteInEditMode]
public class UguiSizeFitter : UguiLayoutControllerBase, ILayoutSelfController, ILayoutController
{
	public RectTransform target;

	protected override void Update()
	{
		if (!(target == null) && target.rect.size != CachedRectTransform.rect.size)
		{
			SetDirty();
		}
	}

	public void SetLayoutHorizontal()
	{
		tracker.Clear();
		if (!(target == null))
		{
			tracker.Add(this, CachedRectTransform, DrivenTransformProperties.SizeDelta);
			CachedRectTransform.sizeDelta = target.sizeDelta;
		}
	}

	public void SetLayoutVertical()
	{
	}
}
