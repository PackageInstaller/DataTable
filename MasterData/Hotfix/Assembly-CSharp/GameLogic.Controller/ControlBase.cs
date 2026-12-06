using UnityEngine;

namespace GameLogic.Controller;

public abstract class ControlBase : MonoBehaviour
{
	private void Awake()
	{
		SubscribeSignal();
		BindModel();
	}

	private void OnDestroy()
	{
		UnsubscribeSignal();
		Dispose();
	}

	protected abstract void SubscribeSignal();

	protected abstract void UnsubscribeSignal();

	public abstract void ResetModel();

	protected abstract void BindModel();

	protected abstract void DisposeModel();

	protected virtual void Dispose()
	{
		DisposeModel();
	}
}
