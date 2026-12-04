using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.EventSystems;

namespace CSnap.Client;

public class UIComponentBase : UIBehaviour, IUIComponent, ISerializationCallbackReceiver
{
	[SerializeField]
	protected IUIScreenController _window;

	private uint _updateId;

	private uint _lateUpdateId;

	private uint _fixedUpdateId;

	public IUIScreenController Window => _window;

	public virtual void OnAfterDeserialize()
	{
	}

	public virtual void OnBeforeSerialize()
	{
	}

	protected override void Awake()
	{
		if (_window == null)
		{
			_window = transform.GetComponentInParent<IUIScreenController>();
		}
		if (_window != null)
		{
			_window.EventOnOpen += Open;
			_window.EventOnClose += Close;
			_window.EventDoClose += DoClose;
		}
		Init();
	}

	protected override void OnDestroy()
	{
		RemoveUpdate();
		RemoveLateUpdate();
		RemoveFixedUpdate();
		base.OnDestroy();
		if (_window != null)
		{
			_window.EventOnOpen -= Open;
			_window.EventOnClose -= Close;
			_window.EventDoClose -= DoClose;
		}
	}

	public virtual void Init()
	{
	}

	public void Open()
	{
		OnOpen();
	}

	public void Close()
	{
		RemoveUpdate();
		RemoveLateUpdate();
		RemoveFixedUpdate();
		OnClose();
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

	public virtual void OnOpen()
	{
	}

	public virtual void OnClose()
	{
	}

	public virtual void DoClose()
	{
	}

	public virtual void Refresh()
	{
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
			_window.UiFrame.RemoveUIComponentUpdate(_updateId);
			_updateId = 0u;
		}
	}

	protected void RemoveLateUpdate()
	{
		if (_lateUpdateId != 0)
		{
			_window.UiFrame.RemoveUIComponentLateUpdate(_lateUpdateId);
			_lateUpdateId = 0u;
		}
	}

	protected void RemoveFixedUpdate()
	{
		if (_fixedUpdateId != 0)
		{
			_window.UiFrame.RemoveUIComponentFixedUpdate(_fixedUpdateId);
			_fixedUpdateId = 0u;
		}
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
}
