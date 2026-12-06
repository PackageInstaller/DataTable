using System;
using UnityEngine;

namespace GameLogic.UI;

public class VGButton : MonoBehaviour
{
	public enum AnimType
	{
		Scale,
		Offset,
		Switch
	}

	public AnimType animType;

	public bool showDisable;

	public UI2DSprite uiSprite_Icon;

	public Sprite sprite_enable;

	public Sprite sprite_press;

	public Sprite sprite_disable;

	private static readonly Vector3 _PRESS_SCALE = new Vector3(1.1f, 1.1f, 1f);

	private static readonly Vector3 _PRESS_OFFSET = new Vector3(3f, -3f, 0f);

	private Action<bool> _doAnim;

	private Vector3 _startPos = Vector3.zero;

	private bool _enable = true;

	private void Awake()
	{
		_startPos = gameObject.transform.localPosition;
		_doAnim = (bool isPressed) =>
		{
			doScale(isPressed);
		};
		Init();
	}

	private void OnEnable()
	{
		Init();
	}

	private void OnPress(bool isPressed)
	{
		if (_enable)
		{
			_doAnim?.Invoke(isPressed);
		}
	}

	public void SetEnable(bool enable)
	{
		if (uiSprite_Icon == null || _enable == enable)
		{
			return;
		}
		_enable = enable;
		if (_enable)
		{
			if (showDisable && sprite_disable != null)
			{
				uiSprite_Icon.sprite2D = sprite_enable;
			}
			else
			{
				uiSprite_Icon.shader = Shader.Find("Unlit/Transparent Colored");
			}
		}
		else if (showDisable && sprite_disable != null)
		{
			uiSprite_Icon.sprite2D = sprite_disable;
		}
		else
		{
			uiSprite_Icon.shader = Shader.Find("Unlit/Transparent Grayed");
		}
	}

	public void Init()
	{
		transform.localScale = Vector3.one;
		transform.localPosition = _startPos;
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
		else if (animType == AnimType.Switch)
		{
			_doAnim = (bool isPressed) =>
			{
				doSwitch(isPressed);
			};
			if (uiSprite_Icon != null)
			{
				uiSprite_Icon.sprite2D = sprite_enable;
			}
		}
	}

	private void doScale(bool isPressed)
	{
		if (isPressed)
		{
			transform.localScale = _PRESS_SCALE;
		}
		else
		{
			transform.localScale = Vector3.one;
		}
	}

	private void doOffset(bool isPressed)
	{
		if (isPressed)
		{
			transform.localPosition = _startPos + _PRESS_OFFSET;
		}
		else
		{
			transform.localPosition = _startPos;
		}
	}

	private void doSwitch(bool isPressed)
	{
		if (isPressed)
		{
			if (uiSprite_Icon != null)
			{
				uiSprite_Icon.sprite2D = sprite_press;
			}
		}
		else if (uiSprite_Icon != null)
		{
			uiSprite_Icon.sprite2D = sprite_enable;
		}
	}
}
