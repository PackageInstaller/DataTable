using System.Collections;
using UnityEngine;

namespace CSnap.UIFramework;

public abstract class AUIItemView : MonoBehaviour, IUIItemView, ISerializationCallbackReceiver
{
	[SerializeField]
	protected IUIScreenController _window;

	protected Animation _anim;

	[SerializeField]
	private string _animName_fadeIn;

	[SerializeField]
	private string _animName_fadeOut;

	[SerializeField]
	private string _animName_idle;

	protected uint _updateId;

	protected uint _lateUpdateId;

	protected uint _fixedUpdateId;

	private bool _initialized;

	private bool _isClose;

	protected Animation Anim => _anim;

	protected virtual string AnimName_fadeIn
	{
		get
		{
			if (string.IsNullOrEmpty(_animName_fadeIn))
			{
				_animName_fadeIn = $"Ani_{transform.name}_In";
			}
			return _animName_fadeIn;
		}
		set
		{
			_animName_fadeIn = value;
		}
	}

	protected virtual string AnimName_fadeOut
	{
		get
		{
			if (string.IsNullOrEmpty(_animName_fadeOut))
			{
				_animName_fadeOut = $"Ani_{transform.name}_Out";
			}
			return _animName_fadeOut;
		}
		set
		{
			_animName_fadeOut = value;
		}
	}

	protected virtual string AnimName_idle
	{
		get
		{
			if (string.IsNullOrEmpty(_animName_idle))
			{
				_animName_idle = $"Ani_{transform.name}_Idle";
			}
			return _animName_idle;
		}
		set
		{
			_animName_idle = value;
		}
	}

	public IUIScreenController Window => _window;

	private void Awake()
	{
		if (_anim == null)
		{
			_anim = transform.GetComponent<Animation>();
		}
		Init();
	}

	public void Init()
	{
		if (!_initialized)
		{
			RemoveUpdate();
			RemoveLateUpdate();
			RemoveFixedUpdate();
			if (_window == null)
			{
				_window = transform.GetComponentInParent<IUIScreenController>();
			}
			if (_window != null)
			{
				_window.EventOnOpen += Open;
				_window.EventOnClose += Close;
				_window.EventDoClose += DoClose;
				_window.EventOnShow += OnEventShow;
				_window.EventOnHide += OnEventHide;
				OnInit();
				_initialized = true;
			}
		}
	}

	public void Open()
	{
		_isClose = false;
		OnOpen();
		PlayFadeInAnim();
	}

	public bool IsClose()
	{
		return _isClose;
	}

	public void UIUpdate()
	{
		OnUpdate();
	}

	public void UILateUpdate()
	{
		OnLateUpdate();
	}

	public void UIFixedUpdate()
	{
		OnFixedUpdate();
	}

	public void Close()
	{
		RemoveUpdate();
		RemoveLateUpdate();
		RemoveFixedUpdate();
		StopAllCoroutines();
		_isClose = true;
		OnClose();
	}

	public void Clear()
	{
		if (_anim != null)
		{
			_anim.Stop();
		}
		RemoveUpdate();
		RemoveLateUpdate();
		RemoveFixedUpdate();
		StopAllCoroutines();
		if (!_isClose)
		{
			OnClose();
		}
		OnClear();
		if (_window != null)
		{
			_window.EventOnOpen -= Open;
			_window.EventOnClose -= Close;
			_window.EventDoClose -= DoClose;
			_window.EventOnShow -= OnEventShow;
			_window.EventOnHide -= OnEventHide;
			_window = null;
		}
		_initialized = false;
	}

	private void DoClose()
	{
		PlayFadeOutAnim();
	}

	protected void OnDestroy()
	{
		Clear();
	}

	protected void AddUpdate(int tick = 0)
	{
		_updateId = _window.UiFrame.AddUpdate(this, tick);
	}

	protected void AddLateUpdate(int tick = 0)
	{
		_lateUpdateId = _window.UiFrame.AddLateUpdate(this, tick);
	}

	protected void AddFixedUpdate(int tick = 0)
	{
		_fixedUpdateId = _window.UiFrame.AddFixedUpdate(this, tick);
	}

	protected void RemoveUpdate()
	{
		if (_updateId != 0)
		{
			_window.UiFrame.RemoveUpdate(_updateId);
			_updateId = 0u;
		}
	}

	protected void RemoveLateUpdate()
	{
		if (_lateUpdateId != 0)
		{
			_window.UiFrame.RemoveLateUpdate(_lateUpdateId);
			_lateUpdateId = 0u;
		}
	}

	protected void RemoveFixedUpdate()
	{
		if (_fixedUpdateId != 0)
		{
			_window.UiFrame.RemoveFixedUpdate(_fixedUpdateId);
			_fixedUpdateId = 0u;
		}
	}

	public virtual void OnAfterDeserialize()
	{
	}

	public virtual void OnBeforeSerialize()
	{
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnOpen()
	{
	}

	protected virtual void OnShow()
	{
	}

	protected virtual void OnUpdate()
	{
	}

	protected virtual void OnLateUpdate()
	{
	}

	protected virtual void OnFixedUpdate()
	{
	}

	protected virtual void OnHide()
	{
	}

	protected virtual void OnClose()
	{
	}

	protected virtual void OnClear()
	{
	}

	protected void OnEventShow(string screenId)
	{
		OnShow();
	}

	protected void OnEventHide(string screenId)
	{
		OnHide();
	}

	public virtual void PlayFadeInAnim()
	{
		if (!(_anim == null) && gameObject.activeInHierarchy)
		{
			StartCoroutine(DoPlayFadeInAnim());
		}
	}

	private IEnumerator DoPlayFadeInAnim()
	{
		AnimationState state = _anim.get_Item(AnimName_fadeIn);
		if (!(_anim == null))
		{
			while (!_initialized)
			{
				yield return null;
			}
			if (state != null && _anim.Play(AnimName_fadeIn, PlayMode.StopAll))
			{
				state.enabled = true;
				state.time = 0f;
				_anim.Sample();
				state.enabled = false;
				yield return null;
				state.enabled = true;
				yield return new WaitForSeconds(state.length);
			}
			PlayIdleAnim();
		}
	}

	public virtual void PlayIdleAnim()
	{
		if (!(_anim == null) && _anim.get_Item(AnimName_idle) != null)
		{
			_anim.Play(AnimName_idle, PlayMode.StopAll);
		}
	}

	public virtual void PlayFadeOutAnim()
	{
		if (!(_anim == null) && _anim.get_Item(AnimName_fadeOut) != null)
		{
			_anim.Play(AnimName_fadeOut, PlayMode.StopAll);
		}
	}
}
