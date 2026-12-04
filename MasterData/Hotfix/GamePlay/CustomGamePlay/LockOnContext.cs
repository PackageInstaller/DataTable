using System.Collections.Generic;
using Entitas;

namespace CustomGamePlay;

public abstract class LockOnContext : IResetable
{
	public List<uint> InRangeList = new List<uint>();

	public List<uint> AddList = new List<uint>();

	public List<uint> RemoveList = new List<uint>();

	public void Reset()
	{
		OnReset();
		InRangeList.Clear();
		AddList.Clear();
		RemoveList.Clear();
	}

	protected abstract void OnReset();
}
