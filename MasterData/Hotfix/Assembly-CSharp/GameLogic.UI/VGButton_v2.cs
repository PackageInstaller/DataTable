using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class VGButton_v2 : MonoBehaviour
{
	private static readonly Vector3 _OFFSET = new Vector3(0f, -2f, 0f);

	public GameObject uiObj_normal;

	public GameObject uiObj_press;

	public GameObject uiObj_unusable;

	public bool PressOffset = true;

	private bool _hasSet;

	private Color _textOriColor = Color.white;

	private void Awake()
	{
		init();
		UILabel[] componentsInChildren = transform.GetComponentsInChildren<UILabel>(includeInactive: true);
		if (componentsInChildren.Length != 0)
		{
			_textOriColor = componentsInChildren[0].color;
		}
	}

	private void OnEnable()
	{
		init();
	}

	public void SetButtonEnable(bool in_enable, bool in_changeTextColor)
	{
		if (uiObj_normal != null)
		{
			NGUITools.SetActive(uiObj_normal, in_enable);
		}
		if (uiObj_unusable != null)
		{
			NGUITools.SetActive(uiObj_unusable, !in_enable);
		}
		_hasSet = true;
		if (in_changeTextColor)
		{
			UILabel[] componentsInChildren = transform.GetComponentsInChildren<UILabel>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].color = (in_enable ? _textOriColor : GLMisc.Color(152, 152, 152));
			}
		}
	}

	private void OnPress(bool isPressed)
	{
		if (!(uiObj_press != null))
		{
			return;
		}
		if (uiObj_normal != null)
		{
			if (uiObj_normal == uiObj_press)
			{
				if (!NGUITools.GetActive(uiObj_normal))
				{
					NGUITools.SetActive(uiObj_normal, state: true);
				}
			}
			else
			{
				if (NGUITools.GetActive(uiObj_normal) != !isPressed)
				{
					NGUITools.SetActive(uiObj_normal, !isPressed);
				}
				if (NGUITools.GetActive(uiObj_press) != isPressed)
				{
					NGUITools.SetActive(uiObj_press, isPressed);
				}
			}
			if (PressOffset)
			{
				if (isPressed)
				{
					uiObj_press.transform.localPosition = uiObj_normal.transform.localPosition + _OFFSET;
				}
				else
				{
					uiObj_press.transform.localPosition = uiObj_normal.transform.localPosition - ((uiObj_normal == uiObj_press) ? _OFFSET : Vector3.zero);
				}
			}
		}
		else if (NGUITools.GetActive(uiObj_press) != isPressed)
		{
			NGUITools.SetActive(uiObj_press, isPressed);
		}
	}

	private void init()
	{
		if (uiObj_press != null && uiObj_press != uiObj_normal)
		{
			NGUITools.SetActive(uiObj_press, state: false);
		}
		if (uiObj_normal != null && !_hasSet)
		{
			NGUITools.SetActive(uiObj_normal, state: true);
		}
		if (uiObj_unusable != null && !_hasSet)
		{
			NGUITools.SetActive(uiObj_unusable, state: false);
		}
	}
}
