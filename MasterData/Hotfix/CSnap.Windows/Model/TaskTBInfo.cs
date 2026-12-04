using System.Collections.Generic;
using cfg.common;

namespace Model;

public class TaskTBInfo
{
	public int taskId;

	public ulong content;

	public Dictionary<int, int> rewards;

	public List<int> targets;

	public int order;

	public bool IfHint;

	public int[][] MRewardShow;

	public ActivityTask table;
}
