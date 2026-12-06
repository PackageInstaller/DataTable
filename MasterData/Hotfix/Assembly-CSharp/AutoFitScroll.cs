using UnityEngine;

public class AutoFitScroll : MonoBehaviour
{
	private UIScrollView scrollView;

	private UIWidget autoFitWidget;

	private void Update()
	{
		if (scrollView == null)
		{
			scrollView = GetComponent<UIScrollView>();
			if (scrollView == null)
			{
				return;
			}
			scrollView.restrictWithinPanel = true;
			scrollView.dragEffect = UIScrollView.DragEffect.MomentumAndSpring;
			scrollView.disableDragIfFits = false;
		}
		if (scrollView.isDragging)
		{
			if (autoFitWidget == null)
			{
				GameObject gameObject = new GameObject("fullWidget");
				gameObject.layer = base.gameObject.layer;
				autoFitWidget = gameObject.AddComponent<UIWidget>();
				autoFitWidget.transform.parent = transform;
				autoFitWidget.transform.localScale = Vector3.one;
			}
			if (scrollView != null && scrollView.isDragging)
			{
				autoFitWidget.transform.localPosition = new Vector3(scrollView.panel.baseClipRegion.x, scrollView.panel.baseClipRegion.y, 0f);
				autoFitWidget.width = (int)scrollView.panel.baseClipRegion.z;
				autoFitWidget.height = (int)scrollView.panel.baseClipRegion.w;
			}
		}
	}
}
