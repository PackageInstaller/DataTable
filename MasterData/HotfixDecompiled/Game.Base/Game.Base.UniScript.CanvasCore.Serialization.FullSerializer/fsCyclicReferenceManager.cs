namespace Game.Base.UniScript.CanvasCore.Serialization.FullSerializer
{
	public class fsCyclicReferenceManager
	{
		private class ObjectReferenceEqualityComparator : IEqualityComparer<object>
		{
			public static readonly IEqualityComparer<object> Instance = new ObjectReferenceEqualityComparator();

			bool IEqualityComparer<object>.Equals(object x, object y)
			{
				return x == y;
			}

			int IEqualityComparer<object>.GetHashCode(object obj)
			{
				return RuntimeHelpers.GetHashCode(obj);
			}
		}

		private Dictionary<object, int> _objectIds;

		private int _nextId;

		private Dictionary<int, object> _marked;

		private int _depth;

		public fsCyclicReferenceManager()
		{
			_objectIds = new Dictionary<object, int>(ObjectReferenceEqualityComparator.Instance);
			_marked = new Dictionary<int, object>();
		}

		public void Clear()
		{
			_depth = 0;
			_nextId = 0;
			_objectIds.Clear();
			_marked.Clear();
		}

		public bool Enter()
		{
			_depth = ExprUtility.Add((_depth), (1));
			return _depth == ExprUtility.Xor((-2097817526), (-2097817525));
		}

		public bool Exit()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((_depth >= 0) ? 0 : 4);
					break;
				case 3:
					_nextId = 0;
					_objectIds.Clear();
					_marked.Clear();
					goto IL_00cd;
				default:
					_depth -= ExprUtility.Xor((-2097817526), (-2097817525));
					if (_depth == 0)
					{
						num = 3;
						break;
					}
					goto IL_00cd;
				case 4:
					_depth = 0;
					throw new InvalidOperationException("Internal Error - Mismatched Enter/Exit");
				case 0:
					{
						return _depth == 0;
					}
					IL_00cd:
					num = 2;
					break;
				}
			}
		}

		public object GetReferenceObject(int id)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					object value = null;
					if (!_marked.TryGetValue(id, out value))
					{
						break;
					}
					return value;
				}
				case 0:
					throw new InvalidOperationException(ZString.Concat((string)("Internal Deserialization Error - Object "), (string)("definition has not been encountered for object with id="), (id), (string)("; have you reordered or modified the serialized data? If this is an issue "), (string)("with an unmodified Full Json implementation and unmodified serialization "), (string)("data, please report an issue with an included test case.")));
				}
				num = 0;
			}
		}

		public void AddReferenceWithId(int id, object reference)
		{
			_marked[id] = reference;
		}

		public int GetReferenceId(object item)
		{
			int num = 0;
			int value;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					int nextId = _nextId;
					_nextId = ExprUtility.Add((nextId), (1));
					value = nextId;
					_objectIds[item] = value;
					break;
				}
				default:
					if (!_objectIds.TryGetValue(item, out value))
					{
						goto IL_001e;
					}
					break;
				}
				break;
				IL_001e:
				num = 1;
			}
			return value;
		}

		public bool IsReference(object item)
		{
			return _marked.ContainsKey(((fsCyclicReferenceManager)(this)).GetReferenceId((item)));
		}

		public void MarkSerialized(object item)
		{
			int num = 2;
			int key = default;
			while (true)
			{
				switch (num)
				{
				default:
					key = ((fsCyclicReferenceManager)(this)).GetReferenceId((item));
					num = (_marked.ContainsKey(key) ? 1 : 0);
					break;
				case 1:
					throw new InvalidOperationException(ZString.Concat((string)("Internal Error - "), (item), (string)(" has already been marked as serialized")));
				case 0:
					_marked[key] = item;
					return;
				}
			}
		}
	}
}
