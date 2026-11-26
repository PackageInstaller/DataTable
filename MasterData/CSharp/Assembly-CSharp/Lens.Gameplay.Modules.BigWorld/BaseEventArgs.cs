using System;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class BaseEventArgs : EventArgs, IClass, IDisposable
{
	public EEntityType entityType { get; set; }

	public int entityId { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void OnReset()
	{
		entityType = EEntityType.None;
		entityId = 0;
	}

	public void Free()
	{
		OnReset();
		ClassManager.Free(this);
	}

	public void Dispose()
	{
		Free();
	}
}
