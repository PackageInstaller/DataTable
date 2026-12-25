using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class GameObjectInventory : Inventory<GameObject>
{
	public T GetComponent<T>(int p1) where T : Component
	{
		GameObject gameObject = Get(p1);
		if (gameObject == null)
		{
			return null;
		}
		return gameObject.GetComponent<T>();
	}

	public T AddComponent<T>(int p1) where T : Component
	{
		GameObject gameObject = Get(p1);
		if (gameObject == null)
		{
			return null;
		}
		T val = gameObject.AddComponent<T>();
		if (val == null)
		{
			UnityEngine.Debug.LogError(typeof(T).ToString());
		}
		return val;
	}
}
