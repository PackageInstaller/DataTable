using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

public class QuadTree<T> where T : IQuadTreeObject
{
	private const int MaxObjectsPerNode = 5;

	private const int MaxLevels = 5;

	private int _level;

	private QuadTree<T>[] _nodes;

	private Rect _bound;

	private List<T> _storeObjects;

	public QuadTree(Rect bounds, int level = 0)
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
				LogGame.LogError($"insert failed. obj.quadTreePos: {objectToInsert.quadTreePos}");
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
			_nodes = new QuadTree<T>[4];
			int level = _level + 1;
			_nodes[0] = new QuadTree<T>(new Rect(x + num, y, num, num2), level);
			_nodes[1] = new QuadTree<T>(new Rect(x, y, num, num2), level);
			_nodes[2] = new QuadTree<T>(new Rect(x, y + num2, num, num2), level);
			_nodes[3] = new QuadTree<T>(new Rect(x + num, y + num2, num, num2), level);
		}
		for (int i = 0; i < _storeObjects.Count; i++)
		{
			T objectToInsert2 = _storeObjects[i];
			int nodeToInsert2 = GetNodeToInsert(objectToInsert2.quadTreePos);
			if (nodeToInsert2 > -1)
			{
				_nodes[nodeToInsert2].Insert(objectToInsert2);
			}
			else
			{
				LogGame.LogError($"insert failed. obj.quadTreePos: {objectToInsert2.quadTreePos}");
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

	public void Update(T objectToUpdate, Vector2 newPosition)
	{
		UpdateInternal(this, objectToUpdate, newPosition);
	}

	protected bool UpdateInternal(QuadTree<T> root, T objectToUpdate, Vector2 newPosition)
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

	public void RetrieveObjects(List<T> returnObjects, Rect area)
	{
		if (!RectOverlap(area, _bound))
		{
			return;
		}
		for (int i = 0; i < _storeObjects.Count; i++)
		{
			if (area.Contains(_storeObjects[i].quadTreePos))
			{
				returnObjects.Add(_storeObjects[i]);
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
			QuadTree<T> quadTree = _nodes[i];
			if (quadTree != null)
			{
				quadTree.Clear();
				_nodes[i] = null;
			}
		}
		_nodes = null;
	}

	public bool ContainsLocation(Vector2 location)
	{
		return _bound.Contains(location);
	}

	private int GetNodeToInsert(Vector2 location)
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

	private bool RectOverlap(Rect A, Rect B)
	{
		bool num = ValueInRange(A.x, B.x, B.x + B.width) || ValueInRange(B.x, A.x, A.x + A.width);
		bool flag = ValueInRange(A.y, B.y, B.y + B.height) || ValueInRange(B.y, A.y, A.y + A.height);
		return num & flag;
	}

	public void DrawDebug()
	{
		Gizmos.DrawLine(new Vector3(_bound.x, 0f, _bound.y), new Vector3(_bound.x, 0f, _bound.y + _bound.height));
		Gizmos.DrawLine(new Vector3(_bound.x, 0f, _bound.y), new Vector3(_bound.x + _bound.width, 0f, _bound.y));
		Gizmos.DrawLine(new Vector3(_bound.x + _bound.width, 0f, _bound.y), new Vector3(_bound.x + _bound.width, 0f, _bound.y + _bound.height));
		Gizmos.DrawLine(new Vector3(_bound.x, 0f, _bound.y + _bound.height), new Vector3(_bound.x + _bound.width, 0f, _bound.y + _bound.height));
		if (_nodes == null)
		{
			return;
		}
		for (int i = 0; i < _nodes.Length; i++)
		{
			if (_nodes[i] != null)
			{
				_nodes[i].DrawDebug();
			}
		}
	}
}
