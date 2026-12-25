using System.Collections.Generic;
using UnityEngine;

namespace Hapki.Spatial;

public sealed class Octree<T>
{
	public struct Data
	{
		public Bounds bounds;

		public T value;

		public static bool operator ==(Data p1, Data p2)
		{
			return p1.GetHashCode() == p2.GetHashCode();
		}

		public static bool operator !=(Data p1, Data p2)
		{
			return !(p1 == p2);
		}

		public override bool Equals(object p1)
		{
			if (p1 is Data)
			{
				return this == (Data)p1;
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

	public static Octree<T> Create(Bounds p1)
	{
		return new Octree<T>(p1.center, Vector3.one * MaxComponent(p1.size));
	}

	private static float MaxComponent(Vector3 p1)
	{
		return Mathf.Max(p1.x, Mathf.Max(p1.y, p1.z));
	}

	private static Octree<T>[] Create8(Bounds p1)
	{
		Vector3 extents = p1.extents;
		Vector3 vector = p1.min + extents * 0.5f;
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

	private Octree(Vector3 p1, Vector3 p2)
	{
		_bounds = new Bounds(p1, p2);
	}

	public bool Add(Data p1, int p2 = 6, int p3 = 50)
	{
		return Add(p1, p2, p3, 0);
	}

	private bool Add(Data p1, int p2, int p3, int p4)
	{
		if (_bounds.Contains(p1.bounds.center))
		{
			if (p4 < p2)
			{
				if (_children == null)
				{
					_children = Create8(_bounds);
				}
				for (int i = 0; i < 8; i++)
				{
					if (_children[i].Add(p1, p2, p3, p4 + 1))
					{
						return true;
					}
				}
			}
			if (_data == null)
			{
				_data = new List<Data>(p3);
			}
			_data.Add(p1);
			return true;
		}
		return false;
	}

	public void Remove(Data p1)
	{
		if (!_bounds.Contains(p1.bounds.center))
		{
			return;
		}
		if (_data != null)
		{
			int i = 0;
			for (int count = _data.Count; i < count; i++)
			{
				if (_data.get_Item(i) == p1)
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
				_children[j].Remove(p1);
			}
		}
	}

	public void QueryIntersecting(Bounds p1, List<Data> p2)
	{
		if (!_bounds.Intersects(p1))
		{
			return;
		}
		if (_data != null)
		{
			foreach (Data datum in _data)
			{
				Bounds bounds = datum.bounds;
				if (bounds.Intersects(p1))
				{
					p2.Add(datum);
				}
			}
		}
		if (_children != null)
		{
			for (int i = 0; i < 8; i++)
			{
				_children[i].QueryIntersecting(p1, p2);
			}
		}
	}

	public void RemoveIntersecting(Bounds p1, List<Data> p2)
	{
		if (!_bounds.Intersects(p1))
		{
			return;
		}
		if (_data != null)
		{
			int count = _data.Count;
			for (int num = count - 1; num >= 0; num--)
			{
				Data item = _data.get_Item(num);
				if (item.bounds.Intersects(p1))
				{
					p2.Add(item);
					_data.set_Item(num, _data.get_Item(count - 1));
					_data.RemoveAt(count - 1);
				}
			}
		}
		if (_children != null)
		{
			for (int i = 0; i < 8; i++)
			{
				_children[i].RemoveIntersecting(p1, p2);
			}
		}
	}

	public void DrawGizmos(int p1 = -1)
	{
		DrawGizmos(p1, 0);
	}

	private void DrawGizmos(int p1, int p2)
	{
		if (p1 < 0 || p1 == p2)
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
				_children[j].DrawGizmos(p1, p2 + 1);
			}
		}
	}
}
