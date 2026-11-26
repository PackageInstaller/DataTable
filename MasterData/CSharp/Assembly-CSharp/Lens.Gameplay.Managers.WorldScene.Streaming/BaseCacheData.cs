using System.Collections.Generic;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

public class BaseCacheData<T> where T : new()
{
	public int version;

	private static Queue<T> s_cache = new Queue<T>(12);

	public static T Get()
	{
		if (s_cache.Count > 0)
		{
			return s_cache.Dequeue();
		}
		return new T();
	}

	public static void Return(T block)
	{
		s_cache.Enqueue(block);
	}
}
