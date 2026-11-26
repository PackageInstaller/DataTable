using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeResPoolData
{
	public string ResourcePath;

	public Queue<GameObject> AvailablePool;

	public HashSet<GameObject> InUseSet;

	public int MaxPoolSize = 10;

	public HomeResPoolData(string path)
	{
		ResourcePath = path;
		AvailablePool = new Queue<GameObject>();
		InUseSet = new HashSet<GameObject>();
	}
}
