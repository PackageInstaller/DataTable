using System.Collections.Generic;

namespace Azur.Gameplay.Task;

public class TaskLockInfo
{
	public int taskId;

	public List<int> param = new List<int>(8);

	public bool pass;

	public void Reset()
	{
		taskId = 0;
		param.Clear();
		pass = false;
	}
}
