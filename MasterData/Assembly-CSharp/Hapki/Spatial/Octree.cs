using System.Collections.Generic;
using UnityEngine;

namespace Hapki.Spatial;

public sealed class Octree<T>
{
	public struct Data
	{
		public Bounds bounds;

		public T value;

		public static bool operator ==(Data _1, Data _1)
		{
			return _1.GetHashCode() == _1.GetHashCode();
		}

		public static bool operator !=(Data _1, Data _1)
		{
			return !(_1 == _1);
		}

		public override bool Equals(object _1)
		{
			if (_1 is Data)
			{
				return this == (Data)_1;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return bounds.GetHashCode() ^ value.GetHashCode();
		}
	}

	public struct GizmoColors
	{
		public Color nodeWithDataColor;

		public Color nodeWithoutDataColor;

		public Color nodeDataColor;
	}

	public readonly Bounds _bounds;

	private List<Data> _data;

	private Octree<T>[] _children;

	public static GizmoColors gizmoColors = new GizmoColors
	{
		nodeWithDataColor = new Color(0.2f, 0.8f, 0.2f, 0.2f),
		nodeWithoutDataColor = new Color(0.2f, 0.2f, 0.8f, 0.2f),
		nodeDataColor = new Color(1f, 0.2f, 1f, 0.4f)
	};

	public static Octree<T> Create(Bounds _1)
	{
		return new Octree<T>(_1.center, Vector3.one * MaxComponent(_1.size));
	}

	private static float MaxComponent(Vector3 _1)
	{
		return Mathf.Max(_1.x, Mathf.Max(_1.y, _1.z));
	}

	private static Octree<T>[] Create8(Bounds _1)
	{
		Vector3 extents = _1.extents;
		Vector3 vector = _1.min + extents * 0.5f;
		return new Octree<T>[8]
		{
			new Octree<T>(vector, extents),
			new Octree<T>(vector + new Vector3(extents.x, 0f, 0f), extents),
			new Octree<T>(vector + new Vector3(0f, 0f, extents.z), extents),
			new Octree<T>(vector + new Vector3(extents.x, 0f, extents.z), extents),
			new Octree<T>(vector + new Vector3(0f, extents.y, 0f), extents),
			new Octree<T>(vector + new Vector3(extents.x, extents.y, 0f), extents),
			new Octree<T>(vector + new Vector3(0f, extents.y, extents.z), extents),
			new Octree<T>(vector + extents, extents)
		};
	}

	private Octree(Vector3 _1, Vector3 _1)
	{
		_bounds = new Bounds(_1, _1);
	}

	public bool Add(Data _1, int _1 = 6, int _1 = 50)
	{
		return Add(_1, _1, _1, 0);
	}

	private bool Add(Data _1, int _1, int _1, int _1)
	{
		if (_bounds.Contains(_1.bounds.center))
		{
			if (_1 < _1)
			{
				if (_children == null)
				{
					_children = Create8(_bounds);
				}
				for (int i = 0; i < 8; i++)
				{
					if (_children[i].Add(_1, _1, _1, _1 + 1))
					{
						return true;
					}
				}
			}
			if (_data == null)
			{
				_data = new List<Data>(_1);
			}
			_data.Add(_1);
			return true;
		}
		return false;
	}

	public void Remove(Data _1)
	{
		if (!_bounds.Contains(_1.bounds.center))
		{
			return;
		}
		if (_data != null)
		{
			int i = 0;
			for (int count = _data.Count; i < count; i++)
			{
				if (_data.get_Item(i) == _1)
				{
					_data.set_Item(i, _data.get_Item(count - 1));
					_data.RemoveAt(count - 1);
					return;
				}
			}
		}
		if (_children != null)
		{
			for (int j = 0; j < 8; j++)
			{
				_children[j].Remove(_1);
			}
		}
	}

	public void QueryIntersecting(Bounds _1, List<Data> _1)
	{
		if (!_bounds.Intersects(_1))
		{
			return;
		}
		if (_data != null)
		{
			foreach (Data datum in _data)
			{
				Bounds bounds = datum.bounds;
				if (bounds.Intersects(_1))
				{
					_1.Add(datum);
				}
			}
		}
		if (_children != null)
		{
			for (int i = 0; i < 8; i++)
			{
				_children[i].QueryIntersecting(_1, _1);
			}
		}
	}

	public void RemoveIntersecting(Bounds _1, List<Data> _1)
	{
		if (!_bounds.Intersects(_1))
		{
			return;
		}
		if (_data != null)
		{
			int count = _data.Count;
			for (int num = count - 1; num >= 0; num--)
			{
				Data item = _data.get_Item(num);
				if (item.bounds.Intersects(_1))
				{
					_1.Add(item);
					_data.set_Item(num, _data.get_Item(count - 1));
					_data.RemoveAt(count - 1);
				}
			}
		}
		if (_children != null)
		{
			for (int i = 0; i < 8; i++)
			{
				_children[i].RemoveIntersecting(_1, _1);
			}
		}
	}

	public void DrawGizmos(int _1 = -1)
	{
		DrawGizmos(_1, 0);
	}

	private void DrawGizmos(int _1, int _1)
	{
		if (_1 < 0 || _1 == _1)
		{
			if (_data != null && _data.Count > 0)
			{
				Gizmos.color = gizmoColors.nodeWithDataColor;
			}
			else
			{
				Gizmos.color = gizmoColors.nodeWithoutDataColor;
			}
			Gizmos.DrawWireCube(_bounds.center, _bounds.size);
			if (_data != null)
			{
				Gizmos.color = gizmoColors.nodeDataColor;
				int i = 0;
				for (int count = _data.Count; i < count; i++)
				{
					Gizmos.DrawCube(_data.get_Item(i).bounds.center, _data.get_Item(i).bounds.size);
					Gizmos.DrawWireCube(_data.get_Item(i).bounds.center, _data.get_Item(i).bounds.size);
				}
			}
		}
		if (_children != null)
		{
			for (int j = 0; j < 8; j++)
			{
				_children[j].DrawGizmos(_1, _1 + 1);
			}
		}
	}
}
