using System.Collections.Generic;
using Lens.Framework;

namespace Azur.Gameplay.Task;

public class TaskEnemiesGroup : IClass
{
	public List<int> VisibleEnemies = new List<int>();

	public List<int> AllEnemies = new List<int>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		VisibleEnemies.Clear();
		AllEnemies.Clear();
	}
}
