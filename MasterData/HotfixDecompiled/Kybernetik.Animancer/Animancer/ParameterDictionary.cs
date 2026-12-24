namespace Animancer
{
	public class ParameterDictionary : IEnumerable<IParameter>, IEnumerable
	{
		private readonly Dictionary<object, IParameter> KeyToParameter = new Dictionary<object, IParameter>();

		public int Count => KeyToParameter.Count;

		public Dictionary<object, IParameter>.KeyCollection Keys => KeyToParameter.Keys;

		public Dictionary<object, IParameter>.ValueCollection Parameters => KeyToParameter.Values;

		public bool TryGet(StringReference key, out IParameter parameter)
		{
			if (key.String.Length != 0)
			{
				return KeyToParameter.TryGetValue(key, out parameter);
			}
			throw new ArgumentException("Must not be null or empty", "key");
		}

		public bool TryGet<T>(StringReference key, out Parameter<T> parameter)
		{
			if (!TryGet(key, out var parameter2))
			{
				parameter = null;
				return false;
			}
			parameter = parameter2 as Parameter<T>;
			if (parameter != null)
			{
				return true;
			}
			throw new InvalidCastException($"The key '{key}' was already used to register a " + parameter2.ValueType.FullName + " parameter so it can't also be used for a " + typeof(T).FullName + " parameter.");
		}

		public Parameter<T> GetOrCreate<T>(StringReference key)
		{
			if (TryGet(key, out Parameter<T> parameter))
			{
				return parameter;
			}
			parameter = new Parameter<T>(key);
			KeyToParameter.Add(key, parameter);
			return parameter;
		}

		public T GetValue<T>(StringReference key)
		{
			if (!TryGet(key, out Parameter<T> parameter))
			{
				return default;
			}
			return parameter.Value;
		}

		public float GetFloat(StringReference key)
		{
			return GetValue<float>(key);
		}

		public void SetValue<T>(StringReference key, T value)
		{
			GetOrCreate<T>(key).Value = value;
		}

		public void AddOnValueChanged<T>(StringReference key, Action<T> onValueChanged, bool invokeImmediately = false)
		{
			Parameter<T> orCreate = GetOrCreate<T>(key);
			orCreate.OnValueChanged += onValueChanged;
			if (invokeImmediately)
			{
				onValueChanged(orCreate.Value);
			}
		}

		public void RemoveOnValueChanged<T>(StringReference key, Action<T> onValueChanged)
		{
			if (TryGet(key, out Parameter<T> parameter))
			{
				parameter.OnValueChanged -= onValueChanged;
			}
		}

		public Dictionary<object, IParameter>.ValueCollection.Enumerator GetEnumerator()
		{
			return KeyToParameter.Values.GetEnumerator();
		}

		IEnumerator<IParameter> IEnumerable<IParameter>.GetEnumerator()
		{
			return KeyToParameter.Values.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return KeyToParameter.Values.GetEnumerator();
		}
	}
}
