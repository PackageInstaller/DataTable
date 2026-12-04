using System;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

[RequireComponent(typeof(Image))]
public class UIImageSlider : UIComponentBase
{
	public enum FillDirection
	{
		LeftToRight,
		RightToLeft,
		BottomToTop,
		TopToBottom
	}

	[SerializeField]
	private FillDirection fillDirection;

	[SerializeField]
	private float minValue;

	[SerializeField]
	private float maxValue = 1f;

	[SerializeField]
	private RectTransform targetRect;

	[SerializeField]
	private RectTransform frameRect;

	private Image _fillImage;

	private float _currentValue;

	private RectTransform rectTransform;

	private bool _inited;

	public float Value
	{
		get
		{
			return _currentValue;
		}
		set
		{
			float num = Mathf.Clamp(value, minValue, maxValue);
			if (num != _currentValue)
			{
				_currentValue = num;
				if (_inited)
				{
					UpdateFillAmount();
					UpdateTargetRectPosition();
					UpdateFrameRect();
					OnValueChanged?.Invoke(_currentValue);
				}
			}
		}
	}

	public event Action<float> OnValueChanged;

	public override void Init()
	{
		_fillImage = GetComponent<Image>();
		rectTransform = GetComponent<RectTransform>();
		_inited = true;
		SetupImage();
		UpdateFillAmount();
		UpdateTargetRectPosition();
		UpdateFrameRect();
	}

	private void SetupImage()
	{
		_fillImage.type = Image.Type.Filled;
		switch (fillDirection)
		{
		case FillDirection.LeftToRight:
			_fillImage.fillMethod = Image.FillMethod.Horizontal;
			_fillImage.fillOrigin = 0;
			break;
		case FillDirection.RightToLeft:
			_fillImage.fillMethod = Image.FillMethod.Horizontal;
			_fillImage.fillOrigin = 1;
			break;
		case FillDirection.BottomToTop:
			_fillImage.fillMethod = Image.FillMethod.Vertical;
			_fillImage.fillOrigin = 0;
			break;
		case FillDirection.TopToBottom:
			_fillImage.fillMethod = Image.FillMethod.Vertical;
			_fillImage.fillOrigin = 1;
			break;
		}
	}

	private void UpdateValueFromFillAmount()
	{
		float fillAmount = _fillImage.fillAmount;
		_currentValue = minValue + (maxValue - minValue) * fillAmount;
		UpdateTargetRectPosition();
		UpdateFrameRect();
		OnValueChanged?.Invoke(_currentValue);
	}

	private void UpdateFillAmount()
	{
		float fillAmount = (_currentValue - minValue) / (maxValue - minValue);
		_fillImage.fillAmount = fillAmount;
	}

	private void UpdateTargetRectPosition()
	{
		if (!(targetRect == null))
		{
			float num = (_currentValue - minValue) / (maxValue - minValue);
			Vector2 anchoredPosition = targetRect.anchoredPosition;
			switch (fillDirection)
			{
			case FillDirection.LeftToRight:
				anchoredPosition.x = num * rectTransform.rect.width - rectTransform.rect.width / 2f;
				anchoredPosition.y = 0.5f;
				break;
			case FillDirection.RightToLeft:
				anchoredPosition.x = (0f - num) * rectTransform.rect.width + rectTransform.rect.width / 2f;
				anchoredPosition.y = 0.5f;
				break;
			case FillDirection.BottomToTop:
				anchoredPosition.x = 0.5f;
				anchoredPosition.y = num * rectTransform.rect.height - rectTransform.rect.height / 2f;
				break;
			case FillDirection.TopToBottom:
				anchoredPosition.x = 0.5f;
				anchoredPosition.y = (0f - num) * rectTransform.rect.height + rectTransform.rect.height / 2f;
				break;
			}
			targetRect.anchoredPosition = anchoredPosition;
		}
	}

	private void UpdateFrameRect()
	{
		if (!(frameRect == null))
		{
			float num = (_currentValue - minValue) / (maxValue - minValue);
			Vector2 sizeDelta = frameRect.sizeDelta;
			Vector2 anchoredPosition = frameRect.anchoredPosition;
			switch (fillDirection)
			{
			case FillDirection.LeftToRight:
				sizeDelta.x = num * rectTransform.rect.width;
				sizeDelta.y = rectTransform.rect.height;
				anchoredPosition.x = sizeDelta.x / 2f - rectTransform.rect.width / 2f;
				anchoredPosition.y = 0f;
				break;
			case FillDirection.RightToLeft:
				sizeDelta.x = num * rectTransform.rect.width;
				sizeDelta.y = rectTransform.rect.height;
				anchoredPosition.x = rectTransform.rect.width / 2f - sizeDelta.x / 2f;
				anchoredPosition.y = 0f;
				break;
			case FillDirection.BottomToTop:
				sizeDelta.x = rectTransform.rect.width;
				sizeDelta.y = num * rectTransform.rect.height;
				anchoredPosition.x = 0f;
				anchoredPosition.y = sizeDelta.y / 2f - rectTransform.rect.height / 2f;
				break;
			case FillDirection.TopToBottom:
				sizeDelta.x = rectTransform.rect.width;
				sizeDelta.y = num * rectTransform.rect.height;
				anchoredPosition.x = 0f;
				anchoredPosition.y = rectTransform.rect.height / 2f - sizeDelta.y / 2f;
				break;
			}
			frameRect.sizeDelta = sizeDelta;
			frameRect.anchoredPosition = anchoredPosition;
		}
	}
}
