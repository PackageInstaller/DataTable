using System;
using Azur.Gameplay.Units.World;
using Lens.Framework;

namespace Gameplay.World.Units.World.DestroyShow;

public abstract class ExecuteData : IClass
{
	public int uid;

	public WorldUnit worldUnit;

	public Action<int, bool> finishCallback;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		uid = 0;
		worldUnit = null;
		finishCallback = null;
		Clear();
	}

	protected abstract void Clear();
}
