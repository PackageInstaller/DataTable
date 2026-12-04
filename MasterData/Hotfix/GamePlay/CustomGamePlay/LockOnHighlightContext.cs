using System.Collections.Generic;

namespace CustomGamePlay;

public class LockOnHighlightContext : LockOnContext
{
	public List<(uint, long)> EntityVfxIndexList = new List<(uint, long)>();

	protected override void OnReset()
	{
		EntityVfxIndexList.Clear();
	}
}
