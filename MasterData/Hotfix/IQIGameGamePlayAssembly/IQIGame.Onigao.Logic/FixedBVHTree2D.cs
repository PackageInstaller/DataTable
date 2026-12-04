using System.Collections.Generic;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.Logic;

public class FixedBVHTree2D<T> where T : IFixedBVHObject2D
{
	private const int MaxObjectsPerNode = 5;

	private const int MaxLevels = 8;

	private const int InitDepth = 3;

	private uint _queryId;

	private int _level;

	private List<T> _storeObjects;

	public FixedBVHBounds2D bounds { get; private set; }

	public FixedBVHTree2D<T> left { get; private set; }

	public FixedBVHTree2D<T> right { get; private set; }

	public FixedBVHTree2D(FixedBVHBounds2D bounds)
	{
		Init(bounds, 0);
		InitSplit(this, 3);
	}

	public FixedBVHTree2D(FixedBVHBounds2D bounds, int level)
	{
		Init(bounds, level);
	}

	private void Init(FixedBVHBounds2D bounds, int level)
	{
		this.bounds = bounds;
		_level = level;
		_storeObjects = new List<T>();
		_queryId = 0u;
	}

	private void InitSplit(FixedBVHTree2D<T> node, int deepth)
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
		Vector2Logic min = bounds.min;
		Vector2Logic max = bounds.max;
		Vector2Logic vector2Logic = max - min;
		Vector2Logic vector2Logic2 = min + vector2Logic / 2f;
		Vector2Logic max2;
		Vector2Logic min2;
		if (vector2Logic.x > vector2Logic.y)
		{
			max2 = new Vector2Logic(vector2Logic2.x, max.y);
			min2 = new Vector2Logic(vector2Logic2.x, min.y);
		}
		else
		{
			max2 = new Vector2Logic(max.x, vector2Logic2.y);
			min2 = new Vector2Logic(min.x, vector2Logic2.y);
		}
		int level = _level + 1;
		left = new FixedBVHTree2D<T>(new FixedBVHBounds2D(min, max2), level);
		right = new FixedBVHTree2D<T>(new FixedBVHBounds2D(min2, max), level);
	}

	public void Insert(T objectToInsert)
	{
		FixedBVHBounds2D bvhBounds = objectToInsert.bvhBounds;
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
				LogicLog.LogError($"bvh insert failed, bounds out of tree: min={bvhBounds.min} max={bvhBounds.max}");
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
			T objectToInsert2 = _storeObjects.get_Item(i);
			FixedBVHBounds2D bvhBounds2 = objectToInsert2.bvhBounds;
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

	public void Update(T objectToUpdate, FixedBVHBounds2D newBounds)
	{
		if (!objectToUpdate.bvhBounds.IsEqual(newBounds))
		{
			Remove(objectToUpdate);
			objectToUpdate.bvhBounds = newBounds;
			Insert(objectToUpdate);
		}
	}

	public void RetrieveObjects(List<T> results, FixedBVHBounds2D queryBounds)
	{
		_queryId++;
		RetrieveObjectsInternal(results, queryBounds, _queryId);
	}

	private void RetrieveObjectsInternal(List<T> results, FixedBVHBounds2D queryBounds, uint queryId)
	{
		if (!IntersectBounds(queryBounds))
		{
			return;
		}
		if (left == null)
		{
			for (int i = 0; i < _storeObjects.Count; i++)
			{
				T item = _storeObjects.get_Item(i);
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

	private bool IntersectBounds(FixedBVHBounds2D other)
	{
		return bounds.Intersects(other);
	}

	public void Clear()
	{
		left?.Clear();
		left = null;
		right?.Clear();
		right = null;
		_storeObjects?.Clear();
		bounds = default;
		_level = 0;
		_queryId = 0u;
	}
}
