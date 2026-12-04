using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public abstract class TController : TObject
{
	protected List<TController> _subCtrls;

	public TController parent { get; private set; }

	public T AddSubController<T>() where T : TController, new()
	{
		T val = new T();
		AddSubController(val);
		return val;
	}

	public void AddSubController(TController controller)
	{
		controller.parent = this;
		_subCtrls = _subCtrls ?? new List<TController>();
		_subCtrls.Add(controller);
	}

	public void RemoveSubController(TController controller)
	{
		_subCtrls?.Remove(controller);
		controller.Dispose();
	}

	public void Update(float deltaTime)
	{
		OnUpdate(deltaTime);
		if (_subCtrls == null)
		{
			return;
		}
		foreach (TController subCtrl in _subCtrls)
		{
			subCtrl.Update(deltaTime);
		}
	}

	public void LateUpdate()
	{
		OnLateUpdate();
		if (_subCtrls == null)
		{
			return;
		}
		foreach (TController subCtrl in _subCtrls)
		{
			subCtrl.LateUpdate();
		}
	}

	public void DispatchInnerEvent(TControllerEvent evt)
	{
		OnControllerEvent(evt);
		if (_subCtrls == null)
		{
			return;
		}
		foreach (TController subCtrl in _subCtrls)
		{
			subCtrl.DispatchInnerEvent(evt);
		}
	}

	protected virtual void OnControllerEvent(TControllerEvent evt)
	{
	}

	protected virtual void OnUpdate(float deltaTime)
	{
	}

	protected virtual void OnLateUpdate()
	{
	}

	public override void Dispose()
	{
		if (_subCtrls != null)
		{
			foreach (TController subCtrl in _subCtrls)
			{
				subCtrl.Dispose();
			}
			_subCtrls = null;
		}
		base.Dispose();
	}
}
