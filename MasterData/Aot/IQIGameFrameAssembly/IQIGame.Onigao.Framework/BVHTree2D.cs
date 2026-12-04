using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

public class BVHTree2D<T> where T : IBVHObject2D
{
	private const int MaxObjectsPerNode = 5;

	private const int MaxLevels = 8;

	private const int InitDepth = 3;

	private uint _queryId;

	private int _level;

	private List<T> _storeObjects;

	public BVHBounds2D bounds { get; private set; }

	public BVHTree2D<T> left { get; private set; }

	public BVHTree2D<T> right { get; private set; }

	public BVHTree2D(BVHBounds2D bounds)
	{
		Init(bounds, 0);
		InitSplit(this, 3);
	}

	public BVHTree2D(BVHBounds2D bounds, int level = 0)
	{
		Init(bounds, level);
	}

	private void Init(BVHBounds2D bounds, int level)
	{
		this.bounds = bounds;
		_level = level;
		_storeObjects = new List<T>();
		_queryId = 0u;
	}

	private void InitSplit(BVHTree2D<T> node, int deepth)
	{
		if (deepth > 0)
		{
			node.Split();
			InitSplit(node.left, deepth - 1);
			InitSplit(node.right, deepth - 1);
		}
	}

	private void Split()
	{
		Vector2 min = bounds.min;
		Vector2 max = bounds.max;
		Vector2 vector = max - min;
		Vector2 vector2 = min + vector / 2f;
		Vector2 max2;
		Vector2 min2;
		if (vector.x > vector.y)
		{
			max2 = new Vector2(vector2.x, max.y);
			min2 = new Vector2(vector2.x, min.y);
		}
		else
		{
			max2 = new Vector2(max.x, vector2.y);
			min2 = new Vector2(min.x, vector2.y);
		}
		int level = _level + 1;
		left = new BVHTree2D<T>(new BVHBounds2D(min, max2), level);
		right = new BVHTree2D<T>(new BVHBounds2D(min2, max), level);
	}

	public void Insert(T objectToInsert)
	{
		BVHBounds2D bvhBounds = objectToInsert.bvhBounds;
		if (left != null)
		{
			bool flag = false;
			bool flag2 = false;
			if (left.IntersectBounds(bvhBounds))
			{
				left.Insert(objectToInsert);
				flag = true;
			}
			if (right.IntersectBounds(bvhBounds))
			{
				right.Insert(objectToInsert);
				flag2 = true;
			}
			if (!flag && !flag2)
			{
				Debug.LogError($"bvh insert failed, bounds out of tree: min={bvhBounds.min} max={bvhBounds.max}");
			}
			return;
		}
		_storeObjects.Add(objectToInsert);
		if (_storeObjects.Count <= 5 || _level >= 8)
		{
			return;
		}
		Split();
		for (int i = 0; i < _storeObjects.Count; i++)
		{
			T objectToInsert2 = _storeObjects[i];
			BVHBounds2D bvhBounds2 = objectToInsert2.bvhBounds;
			if (left.IntersectBounds(bvhBounds2))
			{
				left.Insert(objectToInsert2);
			}
			if (right.IntersectBounds(bvhBounds2))
			{
				right.Insert(objectToInsert2);
			}
		}
		_storeObjects.Clear();
	}

	public void Remove(T objectToRemove)
	{
		if (left == null)
		{
			_storeObjects.Remove(objectToRemove);
			return;
		}
		left?.Remove(objectToRemove);
		right?.Remove(objectToRemove);
	}

	public void Update(T objectToUpdate, BVHBounds2D newBounds)
	{
		if (!objectToUpdate.bvhBounds.IsEqual(newBounds))
		{
			Remove(objectToUpdate);
			objectToUpdate.bvhBounds = newBounds;
			Insert(objectToUpdate);
		}
	}

	public void RetrieveObjects(List<T> results, BVHBounds2D queryBounds)
	{
		_queryId++;
		RetrieveObjectsInternal(results, queryBounds, _queryId);
	}

	private void RetrieveObjectsInternal(List<T> results, BVHBounds2D queryBounds, uint queryId)
	{
		if (!IntersectBounds(queryBounds))
		{
			return;
		}
		if (left == null)
		{
			for (int i = 0; i < _storeObjects.Count; i++)
			{
				T item = _storeObjects[i];
				if (item.bvhBounds.Intersects(queryBounds) && item.bvhQueryId != queryId)
				{
					item.bvhQueryId = queryId;
					results.Add(item);
				}
			}
		}
		else
		{
			left?.RetrieveObjectsInternal(results, queryBounds, queryId);
			right?.RetrieveObjectsInternal(results, queryBounds, queryId);
		}
	}

	public void Clear()
	{
		_storeObjects.Clear();
		if (left != null)
		{
			left.Clear();
			left = null;
		}
		if (right != null)
		{
			right.Clear();
			right = null;
		}
		bounds = default;
		_level = 0;
		_queryId = 0u;
	}

	private bool IntersectBounds(BVHBounds2D other)
	{
		return bounds.Intersects(other);
	}
}
