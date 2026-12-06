using System;
using UnityEngine;

public abstract class DInputDeviceWrapper : IDisposable
{
	protected DInputDeviceWrapper(int in_index)
	{
	}

	public virtual void Dispose()
	{
	}

	public abstract Vector2 GetAxisDir();

	public abstract void ForceRefreshStatus();

	public abstract void NowStatusInterrput();

	public abstract void UpdateMe();
}
