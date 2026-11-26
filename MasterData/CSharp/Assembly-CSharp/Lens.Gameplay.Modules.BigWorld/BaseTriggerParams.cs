using System;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class BaseTriggerParams : IClass, IDisposable
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void OnReset()
	{
	}

	public void Dispose()
	{
		ClassManager.Free(this);
	}
}
