using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using UnityEngine;

namespace GameLogic.UI;

public abstract class UIComponentBase : MonoBehaviour
{
	public static readonly float LONG_PRESS_THRESHOLD = 1f;

	public static readonly float LONG_PRESS_RATE_CHANGE = 0.05f;

	public static readonly float LONG_PRESS_RATE_START = 0.4f;

	public static readonly float LONG_PRESS_RATE_LIMIT = 0.05f;

	private string _prefabName = string.Empty;

	private float _pressTime;

	protected bool once;

	private float _tick;

	private float _rate = LONG_PRESS_RATE_START;

	public string PrefabName => _prefabName;

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__TouchEnd>(DisableTouchState);
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__TouchEnd>(DisableTouchState);
	}

	public virtual void Update()
	{
		if (_pressTime != 0f && Time.realtimeSinceStartup - _pressTime >= LONG_PRESS_THRESHOLD)
		{
			if (Time.realtimeSinceStartup - _tick >= _rate)
			{
				DoLongPress();
				if (once)
				{
					_tick = 0f;
					_rate = LONG_PRESS_RATE_START;
					_pressTime = 0f;
				}
				else
				{
					_tick = Time.realtimeSinceStartup;
					_rate -= LONG_PRESS_RATE_CHANGE;
					_rate = Mathf.Max(_rate, LONG_PRESS_RATE_LIMIT);
				}
			}
		}
		else
		{
			_tick = 0f;
			_rate = LONG_PRESS_RATE_START;
		}
	}

	public abstract void Reset();

	public virtual void DoClick()
	{
	}

	public virtual void DoLongPress()
	{
	}

	public virtual void DoDrag(Vector2 delta)
	{
	}

	public virtual void DoPress()
	{
	}

	public virtual void DoRelease()
	{
	}

	private void OnPress(bool isPressed)
	{
		if (isPressed)
		{
			_pressTime = Time.realtimeSinceStartup;
			DoPress();
			return;
		}
		if (_pressTime != 0f && Time.realtimeSinceStartup - _pressTime < LONG_PRESS_THRESHOLD)
		{
			Singleton<EventManager>.Get().TryExecuteClickAction(DoClick);
		}
		DoRelease();
		_pressTime = 0f;
	}

	private void OnDrag(Vector2 delta)
	{
		if (Mathf.Abs(delta.x) > 5f || Mathf.Abs(delta.y) > 5f)
		{
			DoDrag(delta);
			_pressTime = 0f;
		}
	}

	private void DisableTouchState(Touch touch)
	{
		_pressTime = 0f;
	}

	public void DoClear()
	{
		UI2DSprite[] componentsInChildren = gameObject.GetComponentsInChildren<UI2DSprite>(includeInactive: true);
		foreach (UI2DSprite uI2DSprite in componentsInChildren)
		{
			if (uI2DSprite.sprite2D != null && uI2DSprite.sprite2D.packed && uI2DSprite.sprite2D.texture != null && WrapperAtlas.IsSpriteManualLoad(uI2DSprite.sprite2D.texture.name, uI2DSprite.sprite2D.name))
			{
				uI2DSprite.sprite2D = null;
			}
		}
	}

	public void SetPrefabName(string in_name)
	{
		_prefabName = in_name;
	}
}
