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

	public IngredientGenerator(Dictionary<int, GameObjectPool> _1, Dictionary<int, GameObjectPool> _1, Dictionary<int, GameObjectPool> _1, GameObjectPool _1)
	{
		m_recipeMatSpinePool = _1;
		m_jammingMatSpinePool = _1;
		m_functionNodePool = _1;
		m_seasoningPool = _1;
	}

	public GameObjectPool.PoolObjHolder FetchIngredientFromCorrespondingPool(int _1)
	{
		if (m_recipeMatSpinePool.ContainsKey(_1))
		{
			return m_recipeMatSpinePool.get_Item(_1).Fetch();
		}
		if (m_jammingMatSpinePool.ContainsKey(_1))
		{
			return m_jammingMatSpinePool.get_Item(_1).Fetch();
		}
		Debug.LogErrorFormat("No item id of {0} recorded in ingredient IdPool Dict.", _1);
		return null;
	}

	public void ReleaseIngredientToCorrespondingPool(int _1, GameObject _1)
	{
		if (m_recipeMatSpinePool.ContainsKey(_1))
		{
			m_recipeMatSpinePool.get_Item(_1).Release(_1);
			return;
		}
		if (m_jammingMatSpinePool.ContainsKey(_1))
		{
			m_jammingMatSpinePool.get_Item(_1).Release(_1);
			return;
		}
		Debug.LogErrorFormat("No item id of {0} recorded in ingredient IdPool Dict.", _1);
	}

	public GameObjectPool.PoolObjHolder FectchSeasoningCorrespondingPool(int _1)
	{
		if (m_seasoningPool.ContainsKey(_1))
		{
			return m_seasoningPool.get_Item(_1).Fetch();
		}
		Debug.LogErrorFormat("No item id of {0} recorded in seasoning IdPool Dict.", _1);
		return null;
	}

	public void ReleaseSeasoningNode(int _1, GameObject _1)
	{
		if (m_seasoningPool.ContainsKey(_1))
		{
			m_seasoningPool.get_Item(_1).Release(_1);
			return;
		}
		Debug.LogErrorFormat("No item id of {0} recorded in seasoning IdPool Dict.", _1);
	}

	public GameObjectPool.PoolObjHolder FetchFuncNode()
	{
		return m_functionNodePool.Fetch();
	}

	public void ReleaseFunctionNode(GameObject _1)
	{
		m_functionNodePool.Release(_1);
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
