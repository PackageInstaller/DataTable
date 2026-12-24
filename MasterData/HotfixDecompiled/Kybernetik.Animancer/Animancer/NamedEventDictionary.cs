namespace Animancer
{
	public class NamedEventDictionary : IDictionary<StringReference, Action>, ICollection<KeyValuePair<StringReference, Action>>, IEnumerable<KeyValuePair<StringReference, Action>>, IEnumerable
	{
		private readonly Dictionary<StringReference, Action> Dictionary = new Dictionary<StringReference, Action>();

		public int Count => Dictionary.Count;

		public Action this[StringReference name]
		{
			get
			{
				return Dictionary[name];
			}
			set
			{
				Dictionary[name] = value;
			}
		}

		public Dictionary<StringReference, Action>.KeyCollection Keys => Dictionary.Keys;

		public Dictionary<StringReference, Action>.ValueCollection Values => Dictionary.Values;

		ICollection<StringReference> IDictionary<StringReference, Action>.Keys => Dictionary.Keys;

		ICollection<Action> IDictionary<StringReference, Action>.Values => Dictionary.Values;

		bool ICollection<KeyValuePair<StringReference, Action>>.IsReadOnly => false;

		public Action Get(StringReference name)
		{
			return Dictionary.Get(name);
		}

		public void Set(StringReference name, Action callback)
		{
			Dictionary[name] = callback;
		}

		public bool ContainsKey(StringReference name)
		{
			return Dictionary.ContainsKey(name);
		}

		public bool TryGetValue(StringReference name, out Action callback)
		{
			return Dictionary.TryGetValue(name, out callback);
		}

		public void AddTo(StringReference name, Action callback)
		{
			if (Dictionary.TryGetValue(name, out var value))
			{
				callback = (Action)Delegate.Combine(value, callback);
			}
			Dictionary[name] = callback;
		}

		public void AddNew(StringReference name, Action callback)
		{
			Dictionary.Add(name, callback);
		}

		void IDictionary<StringReference, Action>.Add(StringReference name, Action callback)
		{
			AddNew(name, callback);
		}

		public Action AddTo<T>(StringReference name, Action<T> callback)
		{
			Action action = AnimancerEvent.Parametize(callback);
			if (Dictionary.TryGetValue(name, out var value))
			{
				action = (Action)Delegate.Combine(value, action);
			}
			Dictionary[name] = action;
			return action;
		}

		public Action AddNew<T>(StringReference name, Action<T> callback)
		{
			Action action = AnimancerEvent.Parametize(callback);
			Dictionary.Add(name, action);
			return action;
		}

		public Action AddTo(StringReference name, Action<string> callback)
		{
			Action action = AnimancerEvent.Parametize(callback);
			if (Dictionary.TryGetValue(name, out var value))
			{
				action = (Action)Delegate.Combine(value, action);
			}
			Dictionary[name] = action;
			return action;
		}

		public Action AddNew(StringReference name, Action<string> callback)
		{
			Action action = AnimancerEvent.Parametize(callback);
			Dictionary.Add(name, action);
			return action;
		}

		[Conditional("UNITY_ASSERTIONS")]
		public static void AssertNotEndEvent(StringReference name)
		{
			if (name == AnimancerEvent.EndEventName)
			{
				throw new ArgumentException("Binding event callbacks to the AnimancerEvent.EndEventName is not supported for performance optimization reasons. See the documentation of NamedEventDictionary.AssertNotEndEvent for more details.", "name");
			}
		}

		public bool Remove(StringReference name)
		{
			return Dictionary.Remove(name);
		}

		public bool Remove(StringReference name, Action callback)
		{
			if (!Dictionary.TryGetValue(name, out var value))
			{
				return false;
			}
			if (value == callback)
			{
				Dictionary.Remove(name);
			}
			else
			{
				Dictionary[name] = (Action)Delegate.Remove(value, callback);
			}
			return true;
		}

		public void Clear()
		{
			Dictionary.Clear();
		}

		public Dictionary<StringReference, Action>.Enumerator GetEnumerator()
		{
			return Dictionary.GetEnumerator();
		}

		IEnumerator<KeyValuePair<StringReference, Action>> IEnumerable<KeyValuePair<StringReference, Action>>.GetEnumerator()
		{
			return Dictionary.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return Dictionary.GetEnumerator();
		}

		void ICollection<KeyValuePair<StringReference, Action>>.Add(KeyValuePair<StringReference, Action> item)
		{
			AddTo(item.Key, item.Value);
		}

		bool ICollection<KeyValuePair<StringReference, Action>>.Contains(KeyValuePair<StringReference, Action> item)
		{
			return ((ICollection<KeyValuePair<StringReference, Action>>)Dictionary).Contains(item);
		}

		void ICollection<KeyValuePair<StringReference, Action>>.CopyTo(KeyValuePair<StringReference, Action>[] array, int arrayIndex)
		{
			((ICollection<KeyValuePair<StringReference, Action>>)Dictionary).CopyTo(array, arrayIndex);
		}

		bool ICollection<KeyValuePair<StringReference, Action>>.Remove(KeyValuePair<StringReference, Action> item)
		{
			return Dictionary.Remove(item.Key);
		}
	}
}
