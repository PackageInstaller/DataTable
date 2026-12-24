namespace YIUIFramework
{
	public class BindableProperty<T>
	{
		protected T mValue;

		private Action<T> mOnValueChanged = (T v) =>
		{
		};

		private Action<T> mLastValueChanged = (T v) =>
		{
		};

		public T Value
		{
			get
			{
				return GetValue();
			}
			set
			{
				if ((value != null || mValue != null) && (value == null || !value.Equals(mValue)))
				{
					mValue = value;
					mOnValueChanged?.Invoke(value);
					mLastValueChanged?.Invoke(value);
				}
			}
		}

		public BindableProperty(T defaultValue = default(T))
		{
			mValue = defaultValue;
		}

		public void SetValue(T newValue)
		{
			Value = newValue;
		}

		public void SetValueAndForceNotify(T newValue)
		{
			mValue = newValue;
			mOnValueChanged?.Invoke(newValue);
		}

		public void DispatchValueChangeEvent()
		{
			mOnValueChanged?.Invoke(mValue);
		}

		protected virtual T GetValue()
		{
			return mValue;
		}

		public void SetValueWithoutEvent(T newValue)
		{
			mValue = newValue;
		}

		public void Register(Action<T> onValueChanged)
		{
			mOnValueChanged = (Action<T>)Delegate.Combine(mOnValueChanged, onValueChanged);
		}

		public void RegisterLastInvoke(Action<T> onValueChanged)
		{
			mLastValueChanged = (Action<T>)Delegate.Combine(mLastValueChanged, onValueChanged);
		}

		public void UnRegisterLastInvoke(Action<T> onValueChanged)
		{
			mLastValueChanged = (Action<T>)Delegate.Remove(mLastValueChanged, onValueChanged);
		}

		public void RegisterWithInitValue(Action<T> onValueChanged)
		{
			if (mValue != null)
			{
				onValueChanged(mValue);
			}
			Register(onValueChanged);
		}

		public static implicit operator T(BindableProperty<T> property)
		{
			return property.Value;
		}

		public void UnRegister(Action<T> onValueChanged)
		{
			mOnValueChanged = (Action<T>)Delegate.Remove(mOnValueChanged, onValueChanged);
		}

		public void OnValueChange(T value, T old)
		{
			Value = value;
		}
	}
}
