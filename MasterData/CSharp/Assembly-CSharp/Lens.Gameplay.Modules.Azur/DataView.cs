using System;

namespace Lens.Gameplay.Modules.Azur;

public abstract class DataView : IDataView
{
	private Action<DataView> _onDirties;

	public bool enabled => _onDirties != null;

	public bool awaked { get; private set; }

	protected virtual void OnCreate()
	{
	}

	protected virtual void OnDispose()
	{
	}

	protected virtual void OnAwake()
	{
	}

	protected virtual void OnEnable()
	{
	}

	protected virtual void OnDisable()
	{
	}

	public void Dirty()
	{
		_onDirties?.Invoke(this);
	}

	void IDataView.Create()
	{
		OnCreate();
	}

	void IDataView.Adopt(Action<DataView> onDirty)
	{
		bool flag = enabled;
		_onDirties = (Action<DataView>)Delegate.Combine(_onDirties, onDirty);
		if (!awaked)
		{
			awaked = true;
			OnAwake();
		}
		if (!flag)
		{
			OnEnable();
		}
	}

	void IDataView.Abandon(Action<DataView> onDirty)
	{
		bool flag = enabled;
		_onDirties = (Action<DataView>)Delegate.Remove(_onDirties, onDirty);
		if (flag && !enabled)
		{
			OnDisable();
		}
	}

	void IDataView.Dispose()
	{
		if (enabled)
		{
			_onDirties = null;
			OnDisable();
		}
		OnDispose();
	}
}
