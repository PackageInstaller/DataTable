using System;
using System.Collections.Generic;

[Serializable]
public sealed class GroundAlignedGridCircleChangeSet
{
	public List<GroundAlignedGridCircleChange> changes = new List<GroundAlignedGridCircleChange>();

	public GroundAlignedGridCircleChangeSet()
	{
	}

	public GroundAlignedGridCircleChangeSet(IEnumerable<GroundAlignedGridCircleChange> FBEPNMGECPC)
	{
		if (FBEPNMGECPC != null)
		{
			changes.AddRange(FBEPNMGECPC);
		}
	}
}
