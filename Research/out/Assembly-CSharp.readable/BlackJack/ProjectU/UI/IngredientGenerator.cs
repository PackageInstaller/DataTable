using System.Collections.Generic;
using BlackJack.ProjectU.Other;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class IngredientGenerator
{
	private Dictionary<int, GameObjectPool> m_recipeMatSpinePool;

	private Dictionary<int, GameObjectPool> m_jammingMatSpinePool;

	private Dictionary<int, GameObjectPool> m_seasoningPool;

	private GameObjectPool m_functionNodePool;

	public IngredientGenerator(Dictionary<int, GameObjectPool> p1, Dictionary<int, GameObjectPool> p2, Dictionary<int, GameObjectPool> p3, GameObjectPool p4)
	{
		m_recipeMatSpinePool = p1;
		m_jammingMatSpinePool = p2;
		m_functionNodePool = p4;
		m_seasoningPool = p3;
	}

	public GameObjectPool.PoolObjHolder FetchIngredientFromCorrespondingPool(int p1)
	{
		if (m_recipeMatSpinePool.ContainsKey(p1))
		{
			return m_recipeMatSpinePool.get_Item(p1).Fetch();
		}
		if (m_jammingMatSpinePool.ContainsKey(p1))
		{
			return m_jammingMatSpinePool.get_Item(p1).Fetch();
		}
		Debug.LogErrorFormat("No item id of {0} recorded in ingredient IdPool Dict.", p1);
		return null;
	}

	public void ReleaseIngredientToCorrespondingPool(int p1, GameObject p2)
	{
		if (m_recipeMatSpinePool.ContainsKey(p1))
		{
			m_recipeMatSpinePool.get_Item(p1).Release(p2);
			return;
		}
		if (m_jammingMatSpinePool.ContainsKey(p1))
		{
			m_jammingMatSpinePool.get_Item(p1).Release(p2);
			return;
		}
		Debug.LogErrorFormat("No item id of {0} recorded in ingredient IdPool Dict.", p1);
	}

	public GameObjectPool.PoolObjHolder FectchSeasoningCorrespondingPool(int p1)
	{
		if (m_seasoningPool.ContainsKey(p1))
		{
			return m_seasoningPool.get_Item(p1).Fetch();
		}
		Debug.LogErrorFormat("No item id of {0} recorded in seasoning IdPool Dict.", p1);
		return null;
	}

	public void ReleaseSeasoningNode(int p1, GameObject p2)
	{
		if (m_seasoningPool.ContainsKey(p1))
		{
			m_seasoningPool.get_Item(p1).Release(p2);
			return;
		}
		Debug.LogErrorFormat("No item id of {0} recorded in seasoning IdPool Dict.", p1);
	}

	public GameObjectPool.PoolObjHolder FetchFuncNode()
	{
		return m_functionNodePool.Fetch();
	}

	public void ReleaseFunctionNode(GameObject p1)
	{
		m_functionNodePool.Release(p1);
	}

	public void ReleaseAllObjectPools()
	{
		foreach (KeyValuePair<int, GameObjectPool> item in m_recipeMatSpinePool)
		{
			item.Value.ReleaseAll();
		}
		foreach (KeyValuePair<int, GameObjectPool> item2 in m_jammingMatSpinePool)
		{
			item2.Value.ReleaseAll();
		}
		m_functionNodePool.ReleaseAll();
	}
}
