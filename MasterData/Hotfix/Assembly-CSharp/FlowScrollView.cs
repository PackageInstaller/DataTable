using UnityEngine;

public class FlowScrollView : MonoBehaviour
{
	private static readonly float SWEEP_INTERVAL = 0.2f;

	public UIScrollView scrollView;

	public EventDelegate sweepLeftAction;

	public EventDelegate sweepRightAction;

	public EventDelegate dragFinishAction;

	public EventDelegate updateItemAction;

	private float dragStartTime;

	private Vector3 _startVec;

	private bool isInited;

	private void Start()
	{
		if (!(scrollView == null))
		{
			scrollView.onDragStarted = DragStarted;
			scrollView.onDragFinished = DragFinished;
			isInited = true;
		}
	}

	private void Update()
	{
		if (isInited)
		{
			UpdateItems();
		}
	}

	private void UpdateItems()
	{
		updateItemAction?.Execute();
	}

	private void DragStarted()
	{
		if (!(scrollView == null))
		{
			dragStartTime = Time.realtimeSinceStartup;
			_startVec = scrollView.transform.localPosition;
		}
	}

	private void DragFinished()
	{
		if (scrollView == null)
		{
			return;
		}
		if (Time.realtimeSinceStartup - dragStartTime < SWEEP_INTERVAL)
		{
			Vector3 localPosition = scrollView.transform.localPosition;
			if (scrollView.movement == UIScrollView.Movement.Vertical)
			{
				if (localPosition.y - _startVec.y > 0f)
				{
					sweepLeftAction?.Execute();
				}
				else
				{
					sweepRightAction?.Execute();
				}
			}
			else if (scrollView.movement == UIScrollView.Movement.Horizontal)
			{
				if (localPosition.x - _startVec.x > 0f)
				{
					sweepLeftAction?.Execute();
				}
				else
				{
					sweepRightAction?.Execute();
				}
			}
		}
		else
		{
			dragFinishAction?.Execute();
		}
	}
}
