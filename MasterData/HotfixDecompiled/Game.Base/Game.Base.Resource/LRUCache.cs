namespace Game.Base.Resource
{
	public class LRUCache<TKey, TValue>
	{
		[CompilerGenerated]
		private sealed class <EnumerateFromHead>d__16 : IEnumerable<TValue>, IEnumerable, IEnumerator<TValue>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private TValue <>2__current;

			private int <>l__initialThreadId;

			public LRUCache<TKey, TValue> <>4__this;

			private LinkedListNode<KeyValuePair<TKey, TValue>> <node>5__2;

			TValue IEnumerator<TValue>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <EnumerateFromHead>d__16(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = <>1__state;
				LRUCache<TKey, TValue> lRUCache = <>4__this;
				if (num != 0)
				{
					if (num != (1))
					{
						return (byte)(0) != 0;
					}
					<>1__state = -1;
					<node>5__2 = <node>5__2.Next;
				}
				else
				{
					<>1__state = -1;
					<node>5__2 = lRUCache._list.First;
				}
				if (<node>5__2 != null)
				{
					<>2__current = <node>5__2.Value.Value;
					<>1__state = 1;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				return (byte)(0) != 0;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<TValue> IEnumerable<TValue>.GetEnumerator()
			{
				<EnumerateFromHead>d__16 result;
				if (<>1__state == ExprUtility.Multiply((-996003215), (1729716958)) && <>l__initialThreadId == Environment.CurrentManagedThreadId)
				{
					<>1__state = 0;
					result = this;
				}
				else
				{
					result = new <EnumerateFromHead>d__16(0)
					{
						<>4__this = <>4__this
					};
				}
				return result;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<TValue>)this).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <EnumerateFromTail>d__14 : IEnumerable<TValue>, IEnumerable, IEnumerator<TValue>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private TValue <>2__current;

			private int <>l__initialThreadId;

			public LRUCache<TKey, TValue> <>4__this;

			private LinkedListNode<KeyValuePair<TKey, TValue>> <node>5__2;

			TValue IEnumerator<TValue>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <EnumerateFromTail>d__14(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = <>1__state;
				LRUCache<TKey, TValue> lRUCache = <>4__this;
				if (num != 0)
				{
					if (num != (1))
					{
						return (byte)(0) != 0;
					}
					<>1__state = -1;
					<node>5__2 = <node>5__2.Previous;
				}
				else
				{
					<>1__state = -1;
					<node>5__2 = lRUCache._list.Last;
				}
				if (<node>5__2 != null)
				{
					<>2__current = <node>5__2.Value.Value;
					<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
					return (byte)(1) != 0;
				}
				return (byte)(0) != 0;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<TValue> IEnumerable<TValue>.GetEnumerator()
			{
				<EnumerateFromTail>d__14 result;
				if (<>1__state == ExprUtility.Multiply((-996003215), (1729716958)) && <>l__initialThreadId == Environment.CurrentManagedThreadId)
				{
					<>1__state = ExprUtility.Multiply((-1691519837), (0));
					result = this;
				}
				else
				{
					result = new <EnumerateFromTail>d__14(ExprUtility.Multiply((-1691519837), (0)))
					{
						<>4__this = <>4__this
					};
				}
				return result;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<TValue>)this).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <EnumerateKVFromTail>d__15 : IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IEnumerator<KeyValuePair<TKey, TValue>>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private KeyValuePair<TKey, TValue> <>2__current;

			private int <>l__initialThreadId;

			public LRUCache<TKey, TValue> <>4__this;

			private LinkedListNode<KeyValuePair<TKey, TValue>> <node>5__2;

			KeyValuePair<TKey, TValue> IEnumerator<KeyValuePair<TKey, TValue>>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <EnumerateKVFromTail>d__15(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = <>1__state;
				LRUCache<TKey, TValue> lRUCache = <>4__this;
				if (num != 0)
				{
					if (num != (1))
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					<>1__state = -1;
					<node>5__2 = <node>5__2.Previous;
				}
				else
				{
					<>1__state = -1;
					<node>5__2 = lRUCache._list.Last;
				}
				if (<node>5__2 != null)
				{
					<>2__current = <node>5__2.Value;
					<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
					return (byte)(1) != 0;
				}
				return (byte)(0) != 0;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
			{
				<EnumerateKVFromTail>d__15 result;
				if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
				{
					<>1__state = ExprUtility.Multiply((-1691519837), (0));
					result = this;
				}
				else
				{
					result = new <EnumerateKVFromTail>d__15(ExprUtility.Multiply((-1691519837), (0)))
					{
						<>4__this = <>4__this
					};
				}
				return result;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<KeyValuePair<TKey, TValue>>)this).GetEnumerator();
			}
		}

		private readonly LinkedList<KeyValuePair<TKey, TValue>> _list;

		private readonly Dictionary<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>> _map;

		public int Count => _list.Count;

		public LRUCache()
		{
			_list = new LinkedList<KeyValuePair<TKey, TValue>>();
			_map = new Dictionary<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>>();
		}

		public LRUCache(int capacity)
		{
			_list = new LinkedList<KeyValuePair<TKey, TValue>>();
			_map = new Dictionary<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>>(capacity);
		}

		public void Add(TKey key, TValue value)
		{
			if (_map.TryGetValue(key, out var value2))
			{
				value2.Value = new KeyValuePair<TKey, TValue>(key, value);
				_list.Remove(value2);
				_list.AddFirst(value2);
			}
			else
			{
				LinkedListNode<KeyValuePair<TKey, TValue>> linkedListNode = new LinkedListNode<KeyValuePair<TKey, TValue>>(new KeyValuePair<TKey, TValue>(key, value));
				_list.AddFirst(linkedListNode);
				_map[key] = linkedListNode;
			}
		}

		public bool Remove(TKey key)
		{
			if (_map.TryGetValue(key, out var value))
			{
				_list.Remove(value);
				_map.Remove(key);
				return (byte)(1) != 0;
			}
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public void Touch(TKey key)
		{
			if (_map.TryGetValue(key, out var value))
			{
				_list.Remove(value);
				_list.AddFirst(value);
			}
		}

		public bool TryGet(TKey key, out TValue value)
		{
			if (_map.TryGetValue(key, out var value2))
			{
				value = value2.Value.Value;
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			}
			value = default;
			return (byte)(0) != 0;
		}

		public bool TryGetAndTouch(TKey key, out TValue value)
		{
			if (_map.TryGetValue(key, out var value2))
			{
				value = value2.Value.Value;
				_list.Remove(value2);
				_list.AddFirst(value2);
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			}
			value = default;
			return (byte)(0) != 0;
		}

		public bool ContainsKey(TKey key)
		{
			return _map.ContainsKey(key);
		}

		public bool PeekLast(out TKey key, out TValue value)
		{
			if (_list.Last != null)
			{
				key = _list.Last.Value.Key;
				value = _list.Last.Value.Value;
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			}
			key = default;
			value = default;
			return (byte)(0) != 0;
		}

		public bool PopLast(out TKey key, out TValue value)
		{
			if (_list.Last != null)
			{
				key = _list.Last.Value.Key;
				value = _list.Last.Value.Value;
				_map.Remove(key);
				_list.RemoveLast();
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			}
			key = default;
			value = default;
			return (byte)(0) != 0;
		}

		[IteratorStateMachine(typeof(LRUCache<, >.<EnumerateFromTail>d__14))]
		public IEnumerable<TValue> EnumerateFromTail()
		{
			return new <EnumerateFromTail>d__14(-2)
			{
				<>4__this = this
			};
		}

		[IteratorStateMachine(typeof(LRUCache<, >.<EnumerateKVFromTail>d__15))]
		public IEnumerable<KeyValuePair<TKey, TValue>> EnumerateKVFromTail()
		{
			return new <EnumerateKVFromTail>d__15(ExprUtility.Multiply((-996003215), (1729716958)))
			{
				<>4__this = this
			};
		}

		[IteratorStateMachine(typeof(LRUCache<, >.<EnumerateFromHead>d__16))]
		public IEnumerable<TValue> EnumerateFromHead()
		{
			return new <EnumerateFromHead>d__16(-2)
			{
				<>4__this = this
			};
		}

		public void Clear()
		{
			_list.Clear();
			_map.Clear();
		}
	}
}
