using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ElementLimitedScrollRect : ScrollRect
{
	public RectTransform limitElement;

	public float screenHeightPercentage = 0.5f;

	[Header("Elastic Scroll Settings")]
	public float elasticRange = 0.1f;

	public float elasticDuration = 0.25f;

	public AnimationCurve elasticCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	private bool isInitialized;

	private bool isDragging;

	public float maxNormalizedPosition;

	private float targetNormalizedPosition;

	private float elasticTimer;

	private float startNormalizedPosition;

	private bool isElasticScrolling;

	private Vector3[] limitCorners = new Vector3[4];

	private Vector3[] contentCorners = new Vector3[4];

	private Vector3[] viewportCorners = new Vector3[4];

	private float lastVerticalNormalizedPosition;

	public event Action<float> EventOnSetNormalizePosition;

	protected override void Start()
	{
		base.Start();
		InitializeLimit();
	}

	public override void OnBeginDrag(PointerEventData _1)
	{
		base.OnBeginDrag(_1);
		isDragging = true;
		isElasticScrolling = false;
		elasticTimer = 0f;
	}

	public override void OnEndDrag(PointerEventData _1)
	{
		base.OnEndDrag(_1);
		isDragging = false;
		if (verticalNormalizedPosition > maxNormalizedPosition)
		{
			StartElasticScrollBack();
		}
	}

	private void StartElasticScrollBack()
	{
		isElasticScrolling = true;
		elasticTimer = 0f;
		startNormalizedPosition = verticalNormalizedPosition;
		targetNormalizedPosition = maxNormalizedPosition;
	}

	protected override void LateUpdate()
	{
		base.LateUpdate();
		if (!isInitialized || !limitElement)
		{
			OnSetNormalizePosition();
			return;
		}
		if (isDragging)
		{
			float num = maxNormalizedPosition + elasticRange;
			if (verticalNormalizedPosition > num)
			{
				verticalNormalizedPosition = num;
			}
		}
		else if (isElasticScrolling && !isDragging)
		{
			elasticTimer += Time.deltaTime;
			float num2 = elasticTimer / elasticDuration;
			if (num2 >= 1f)
			{
				num2 = 1f;
				isElasticScrolling = false;
			}
			float t = elasticCurve.Evaluate(num2);
			verticalNormalizedPosition = Mathf.Lerp(startNormalizedPosition, targetNormalizedPosition, t);
		}
		else if (!isDragging && verticalNormalizedPosition > maxNormalizedPosition)
		{
			verticalNormalizedPosition = maxNormalizedPosition;
		}
		OnSetNormalizePosition();
		lastVerticalNormalizedPosition = verticalNormalizedPosition;
	}

	protected override void OnRectTransformDimensionsChange()
	{
		base.OnRectTransformDimensionsChange();
		if (isInitialized)
		{
			Canvas.ForceUpdateCanvases();
			UpdateScrollLimit();
		}
	}

	public void SetLimitElement(RectTransform _1, float _1 = 0.5f)
	{
		limitElement = _1;
		screenHeightPercentage = Mathf.Clamp01(_1);
		InitializeLimit();
	}

	private void InitializeLimit()
	{
		if (!(limitElement == null) && (bool)content && (bool)viewport)
		{
			Canvas.ForceUpdateCanvases();
			isInitialized = true;
			UpdateScrollLimit();
		}
	}

	private void UpdateScrollLimit()
	{
		if (!isInitialized || limitElement == null)
		{
			return;
		}
		limitElement.GetWorldCorners(limitCorners);
		content.GetWorldCorners(contentCorners);
		viewport.GetWorldCorners(viewportCorners);
		float num = Mathf.Abs(viewportCorners[0].y - viewportCorners[1].y);
		float num2 = Mathf.Abs(contentCorners[0].y - contentCorners[1].y) - num;
		elasticRange = Mathf.Abs(limitCorners[0].y - limitCorners[1].y) * 2f / num2;
		if (num2 <= 0f)
		{
			maxNormalizedPosition = 1f;
			return;
		}
		float num3 = Mathf.Abs(limitCorners[0].y - contentCorners[0].y) - num / 2f;
		if (num3 <= 0f)
		{
			maxNormalizedPosition = 0f;
		}
		else
		{
			maxNormalizedPosition = num3 / num2;
		}
	}

	public void RefreshScrollLimit()
	{
		UpdateScrollLimit();
	}

	public void Clear()
	{
		isInitialized = false;
		limitElement = null;
		maxNormalizedPosition = 1f;
	}

	private void OnSetNormalizePosition()
	{
		if (EventOnSetNormalizePosition != null)
		{
			EventOnSetNormalizePosition(verticalNormalizedPosition);
		}
	}
}
