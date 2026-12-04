using System;
using UnityEngine;
using UnityEngine.UI;

public class UISelectable : MonoBehaviour
{
	public enum UIState
	{
		Normal,
		Pressed
	}

	[Serializable]
	public class UIImageState
	{
		public Image normalImage;

		public Image pressedImage;
	}

	[SerializeField]
	private UIImageState imageState;

	[Range(0f, 1f)]
	[SerializeField]
	private float activeAlpha = 1f;

	[Range(0f, 1f)]
	[SerializeField]
	private float inactiveAlpha;

	private UIState currentState;

	protected virtual void Start()
	{
		UpdateState(currentState);
	}

	private void OnDisable()
	{
		currentState = UIState.Normal;
	}

	private void OnEnable()
	{
		SetState(currentState);
	}

	public void SetState(UIState state)
	{
		if (currentState != state)
		{
			UpdateState(state);
		}
	}

	protected virtual void UpdateState(UIState state)
	{
		if (gameObject.activeInHierarchy)
		{
			currentState = state;
			switch (state)
			{
			case UIState.Normal:
				UpdateImageAlpha(imageState.normalImage, activeAlpha);
				UpdateImageAlpha(imageState.pressedImage, inactiveAlpha);
				break;
			case UIState.Pressed:
				UpdateImageAlpha(imageState.normalImage, inactiveAlpha);
				UpdateImageAlpha(imageState.pressedImage, activeAlpha);
				break;
			}
		}
	}

	private void UpdateImageAlpha(Image image, float alpha)
	{
		if (!(image == null))
		{
			Color color = image.color;
			color.a = alpha;
			image.color = color;
		}
	}
}
