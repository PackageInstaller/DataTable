using System;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class IFsmArgs : IClass, IDisposable
{
	public int intParam1;

	public MyFloat floatParam1;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void OnReset()
	{
		intParam1 = 0;
		floatParam1 = 0;
	}

	public void Dispose()
	{
		ClassManager.Free(this);
	}
}
