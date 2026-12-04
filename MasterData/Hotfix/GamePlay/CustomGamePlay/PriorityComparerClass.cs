using System.Collections.Generic;

namespace CustomGamePlay;

internal class PriorityComparerClass : IComparer<CommandHandle>
{
	public int Compare(CommandHandle x, CommandHandle y)
	{
		return -1 * x.Priority.CompareTo(y.Priority);
	}
}
