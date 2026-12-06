using GameLogic.Helper;
using UnityEngine;

public class DEffect_Button : MonoBehaviour
{
	private static readonly float DARK_DEPTH = 0.2f;

	private static readonly string PRESS_EFFECT = "UICommon_Press";

	private static readonly string RELEASE_EFFECT = "UICommon_Release";

	public Transform animTransform;

	public GameObject uiObj_active;

	public GameObject uiObj_inactive;

	public bool useAnim;

	private Animation _anim;

	private UIWidget[] _widgetList;

	private Color[] _originalColor;

	private bool _isButtonDark;

	private void Awake()
	{
		Init();
	}

	private void OnPress(bool isPressed)
	{
		if (uiObj_active != null || uiObj_inactive != null)
		{
			if (uiObj_active != null)
			{
				GLMisc.SetActive(uiObj_active, isPressed);
			}
			if (uiObj_inactive != null)
			{
				GLMisc.SetActive(uiObj_inactive, !isPressed);
			}
		}
		if (!useAnim)
		{
			return;
		}
		if (isPressed)
		{
			if (_anim != null)
			{
				_anim.Play(PRESS_EFFECT, PlayMode.StopAll);
			}
		}
		else if (_anim != null)
		{
			_anim.Play(RELEASE_EFFECT, PlayMode.StopAll);
		}
	}

	public void Active(bool enabled)
	{
		if (uiObj_active != null)
		{
			GLMisc.SetActive(uiObj_active, enabled);
		}
		if (uiObj_inactive != null)
		{
			GLMisc.SetActive(uiObj_inactive, !enabled);
		}
	}

	private void Init()
	{
		_anim = gameObject.SafeAddComponent<Animation>();
		_anim.AddClip(GLMisc.LoadUIAnimation(PRESS_EFFECT), PRESS_EFFECT);
		_anim.AddClip(GLMisc.LoadUIAnimation(RELEASE_EFFECT), RELEASE_EFFECT);
		if (uiObj_active != null)
		{
			GLMisc.SetActive(uiObj_active, in_enable: false);
		}
		if (uiObj_inactive != null)
		{
			GLMisc.SetActive(uiObj_inactive, in_enable: true);
		}
		if (animTransform == null)
		{
			animTransform = gameObject.transform;
			_widgetList = GetComponentsInChildren<UIWidget>();
		}
		_widgetList = animTransform.GetComponentsInChildren<UIWidget>();
		_originalColor = new Color[_widgetList.Length];
	}

	private void SetButtonDark()
	{
		if (_isButtonDark)
		{
			SetButtonLight();
		}
		for (int i = 0; i < _widgetList.Length; i++)
		{
			Color color = _widgetList[i].color;
			_originalColor[i] = color;
			color.r -= DARK_DEPTH;
			color.g -= DARK_DEPTH;
			color.b -= DARK_DEPTH;
			_widgetList[i].color = color;
		}
		_isButtonDark = true;
	}

	private void SetButtonLight()
	{
		for (int i = 0; i < _widgetList.Length; i++)
		{
			_widgetList[i].color = _originalColor[i];
		}
		_isButtonDark = false;
	}
}
