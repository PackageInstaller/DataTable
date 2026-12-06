using Framework.Helper;
using Framework.Signal;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public abstract class ButtonBase : MonoBehaviour
{
	public ControlButton button;

	public UIWidget uiWidget_content;

	private bool _isPressed;

	private Rect _area = Rect.zero;

	private bool _enabled = true;

	protected abstract void DoClick(bool isPressed);

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__Enable>(CallBack_Enable);
	}

	private void OnPress(bool isPress)
	{
		if (!MonoSingleton<UIMgr>.Get().IsInCityFade() && _isPressed != isPress && _enabled)
		{
			_isPressed = isPress;
			DoClick(_isPressed);
		}
	}

	public void Init()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__Enable>(CallBack_Enable);
		Camera camera = null;
		if (MonoSingleton<UIMgr>.Valid())
		{
			camera = MonoSingleton<UIMgr>.Get().GetUICamera();
		}
		BoxCollider component = GetComponent<BoxCollider>();
		if (component != null && camera != null)
		{
			Vector3 vector = camera.WorldToScreenPoint(gameObject.transform.position);
			_area.x = vector.x + component.center.x - component.size.x * 0.5f;
			_area.y = vector.y + component.center.y - component.size.y * 0.5f;
			_area.width = component.size.x;
			_area.height = component.size.y;
		}
	}

	public Rect GetBoundary()
	{
		if (GLMisc.GetActive(gameObject))
		{
			return _area;
		}
		return Rect.zero;
	}

	public virtual void Show(bool enabled, bool withAnim)
	{
		if (enabled)
		{
			if (withAnim)
			{
				TweenAlpha.Begin(uiWidget_content.gameObject, 0.5f, 1f);
			}
			else
			{
				uiWidget_content.alpha = 1f;
			}
		}
		else if (withAnim)
		{
			TweenAlpha.Begin(uiWidget_content.gameObject, 0.5f, 0f);
		}
		else
		{
			uiWidget_content.alpha = 0f;
		}
	}

	public void SetKeyPos(HandMode hand, Vector2 offset)
	{
		transform.localPosition = offset;
	}

	private void CallBack_Enable(bool enabled)
	{
		_enabled = enabled;
	}
}
