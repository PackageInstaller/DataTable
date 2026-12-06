using System;
using UnityEngine;

namespace GameLogic.UI;

public class TweenButton : MonoBehaviour
{
	public enum AnimType
	{
		Scale,
		Offset,
		Black
	}

	public AnimType animType;

	public Transform animTransform;

	private static readonly Vector3 _PRESS_SCALE = new Vector3(1.1f, 1.1f, 1f);

	private static readonly Vector3 _PRESS_OFFSET = new Vector3(3f, -3f, 0f);

	private Action<bool> _doAnim;

	private Vector3 _startPos = Vector3.zero;

	private UIWidget[] _widgetList;

	private Color[] _originalColor;

	private Color[] _tarColor;

	private void Awake()
	{
		_startPos = gameObject.transform.localPosition;
		_doAnim = (bool isPressed) =>
		{
			doScale(isPressed);
		};
		if (animTransform == null)
		{
			animTransform = gameObject.transform;
			_widgetList = GetComponentsInChildren<UIWidget>();
		}
		Init();
	}

	private void OnEnable()
	{
		Init();
	}

	private void OnPress(bool isPressed)
	{
		_doAnim?.Invoke(isPressed);
	}

	public void TweenBlack(bool isPressed)
	{
		float duration = 0.1f;
		for (int i = 0; i < _widgetList.Length; i++)
		{
			Color color = (isPressed ? _tarColor[i] : _originalColor[i]);
			TweenColor.Begin(_widgetList[i].gameObject, duration, color);
		}
	}

	public void SetEnable(bool enable)
	{
	}

	public void Init()
	{
		if (_startPos != Vector3.zero)
		{
			transform.localPosition = _startPos;
		}
		if (animType == AnimType.Scale)
		{
			_doAnim = (bool isPressed) =>
			{
				doScale(isPressed);
			};
		}
		else if (animType == AnimType.Offset)
		{
			_doAnim = (bool isPressed) =>
			{
				doOffset(isPressed);
			};
		}
		else if (animType == AnimType.Black)
		{
			_doAnim = (bool isPressed) =>
			{
				TweenBlack(isPressed);
			};
		}
		if (animTransform != null)
		{
			_widgetList = animTransform.GetComponentsInChildren<UIWidget>();
			_originalColor = new Color[_widgetList.Length];
			_tarColor = new Color[_widgetList.Length];
			for (int num = 0; num < _widgetList.Length; num++)
			{
				_originalColor[num] = _widgetList[num].color;
				_tarColor[num] = _widgetList[num].color;
				_tarColor[num].r -= 0.2f;
				_tarColor[num].g -= 0.2f;
				_tarColor[num].b -= 0.2f;
			}
		}
	}

	private void doScale(bool isPressed)
	{
		if (isPressed)
		{
			animTransform.localScale = _PRESS_SCALE;
		}
		else
		{
			animTransform.localScale = Vector3.one;
		}
	}

	private void doOffset(bool isPressed)
	{
		if (isPressed)
		{
			animTransform.localPosition = _startPos + _PRESS_OFFSET;
		}
		else
		{
			animTransform.localPosition = _startPos;
		}
	}
}
