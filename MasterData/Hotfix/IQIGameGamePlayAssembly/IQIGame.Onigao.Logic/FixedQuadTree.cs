using System.Collections.Generic;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.Logic;

public class FixedQuadTree<T> where T : IFixedQuadTreeObject
{
	private const int MaxObjectsPerNode = 5;

	private const int MaxLevels = 5;

	private int _level;

	private FixedQuadTree<T>[] _nodes;

	private RectLogic _bound;

	private List<T> _storeObjects;

	public FixedQuadTree(RectLogic bounds, int level = 0)
	{
		_level = level;
		_bound = bounds;
		_storeObjects = new List<T>();
	}

	public void Insert(T objectToInsert)
	{
		if (_nodes != null)
		{
			int nodeToInsert = GetNodeToInsert(objectToInsert.quadTreePos);
			if (nodeToInsert > -1)
			{
				_nodes[nodeToInsert].Insert(objectToInsert);
			}
			else
			{
				LogicLog.LogError($"insert failed. obj.quadTreePos: {objectToInsert.quadTreePos}");
			}
			return;
		}
		_storeObjects.Add(objectToInsert);
		if (_storeObjects.Count <= 5 || _level >= 5)
		{
			return;
		}
		if (_nodes == null)
		{
			float num = _bound.width / 2f;
			float num2 = _bound.height / 2f;
			float x = _bound.x;
			float y = _bound.y;
			_nodes = new FixedQuadTree<T>[4];
			int level = _level + 1;
			_nodes[0] = new FixedQuadTree<T>(new RectLogic(x + num, y, num, num2), level);
			_nodes[1] = new FixedQuadTree<T>(new RectLogic(x, y, num, num2), level);
			_nodes[2] = new FixedQuadTree<T>(new RectLogic(x, y + num2, num, num2), level);
			_nodes[3] = new FixedQuadTree<T>(new RectLogic(x + num, y + num2, num, num2), level);
		}
		for (int i = 0; i < _storeObjects.Count; i++)
		{
			T objectToInsert2 = _storeObjects.get_Item(i);
			int nodeToInsert2 = GetNodeToInsert(objectToInsert2.quadTreePos);
			if (nodeToInsert2 > -1)
			{
				_nodes[nodeToInsert2].Insert(objectToInsert2);
			}
			else
			{
				LogicLog.LogError($"insert failed. obj.quadTreePos: {objectToInsert.quadTreePos}");
			}
		}
		_storeObjects.Clear();
	}

	public void Remove(T objectToRemove)
	{
		if (!ContainsLocation(objectToRemove.quadTreePos))
		{
			return;
		}
		_storeObjects.Remove(objectToRemove);
		if (_nodes != null)
		{
			for (int i = 0; i < 4; i++)
			{
				_nodes[i].Remove(objectToRemove);
			}
		}
	}

	public void Update(T objectToUpdate, Vector2Logic newPosition)
	{
		UpdateInternal(this, objectToUpdate, newPosition);
	}

	protected bool UpdateInternal(FixedQuadTree<T> root, T objectToUpdate, Vector2Logic newPosition)
	{
		if (ContainsLocation(objectToUpdate.quadTreePos))
		{
			int num = _storeObjects.IndexOf(objectToUpdate);
			if (num >= 0)
			{
				if (!ContainsLocation(newPosition))
				{
					_storeObjects.RemoveAt(num);
					objectToUpdate.quadTreePos = newPosition;
					root.Insert(objectToUpdate);
				}
				else
				{
					objectToUpdate.quadTreePos = newPosition;
				}
				return true;
			}
			if (_nodes != null)
			{
				for (int i = 0; i < 4; i++)
				{
					if (_nodes[i].UpdateInternal(root, objectToUpdate, newPosition))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public void RetrieveObjects(List<T> returnObjects, RectLogic area)
	{
		if (!RectOverlap(area, _bound))
		{
			return;
		}
		for (int i = 0; i < _storeObjects.Count; i++)
		{
			if (area.Contains(_storeObjects.get_Item(i).quadTreePos))
			{
				returnObjects.Add(_storeObjects.get_Item(i));
			}
		}
		if (_nodes != null)
		{
			for (int j = 0; j < 4; j++)
			{
				_nodes[j].RetrieveObjects(returnObjects, area);
			}
		}
	}

	public void Clear()
	{
		_storeObjects.Clear();
		if (_nodes == null)
		{
			return;
		}
		for (int i = 0; i < _nodes.Length; i++)
		{
			FixedQuadTree<T> fixedQuadTree = _nodes[i];
			if (fixedQuadTree != null)
			{
				fixedQuadTree.Clear();
				_nodes[i] = null;
			}
		}
	}

	public bool ContainsLocation(Vector2Logic location)
	{
		return _bound.Contains(location);
	}

	private int GetNodeToInsert(Vector2Logic location)
	{
		for (int i = 0; i < 4; i++)
		{
			if (_nodes[i].ContainsLocation(location))
			{
				return i;
			}
		}
		return -1;
	}

	private bool ValueInRange(float value, float min, float max)
	{
		if (value >= min)
		{
			return value <= max;
		}
		return false;
	}

	private bool RectOverlap(RectLogic A, RectLogic B)
	{
		bool num = ValueInRange(A.x, B.x, B.x + B.width) || ValueInRange(B.x, A.x, A.x + A.width);
		bool flag = ValueInRange(A.y, B.y, B.y + B.height) || ValueInRange(B.y, A.y, A.y + A.height);
		return num & flag;
	}
}
