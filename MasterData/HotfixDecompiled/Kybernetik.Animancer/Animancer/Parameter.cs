namespace Animancer
{
	public class Parameter<T> : IParameter, IComparable<IParameter>
	{
		private Action<T> _OnValueChanged;

		private T _Value;

		public T Value
		{
			get
			{
				return _Value;
			}
			set
			{
				if (!EqualityComparer<T>.Default.Equals(_Value, value))
				{
					_Value = value;
					_OnValueChanged?.Invoke(value);
				}
			}
		}

		object IParameter.Value
		{
			get
			{
				return Value;
			}
			set
			{
				Value = (T)value;
			}
		}

		public Type ValueType => typeof(T);

		public StringReference Key { get; }

		public event Action<T> OnValueChanged
		{
			add
			{
				_OnValueChanged = (Action<T>)Delegate.Combine(_OnValueChanged, value);
			}
			remove
			{
				_OnValueChanged = (Action<T>)Delegate.Remove(_OnValueChanged, value);
			}
		}

		Delegate IParameter.GetOnValueChanged()
		{
			return _OnValueChanged;
		}

		public static implicit operator T(Parameter<T> parameter)
		{
			if (parameter == null)
			{
				return default;
			}
			return parameter.Value;
		}

		public T GetValue(T value)
		{
			return Value;
		}

		public void SetValue(T value)
		{
			Value = value;
		}

		int IComparable<IParameter>.CompareTo(IParameter other)
		{
			return StringComparer.CurrentCulture.Compare(Key, other.Key);
		}

		public Parameter(StringReference key)
		{
			Key = key;
		}

		public Parameter(StringReference key, T value)
		{
			Key = key;
			_Value = value;
		}

		public override string ToString()
		{
			return string.Format("{0}<{1}>({2} : {3})", "Parameter", typeof(T).GetNameCS(), Key, Value);
		}
	}
}
