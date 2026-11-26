using System;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class BaseTransmitArgs : ITransmitArgs, IDisposable, IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Free()
	{
		if (objIndex != 0)
		{
			ClassManager.Free(this);
		}
	}

	public virtual void OnReset()
	{
	}

	public void Dispose()
	{
		Free();
	}
}
