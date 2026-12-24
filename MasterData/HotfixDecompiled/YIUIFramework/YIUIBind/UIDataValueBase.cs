namespace YIUIBind
{
	[Serializable]
	public class UIDataValueBase<T> : UIDataValue, IUIDataValue<T>
	{
		[Delayed]
		[SerializeField]
		private T m_Value;

		private Action<T, T> m_OnValueChangeAction;

		public void AddValueChangeAction(Action<T, T> action)
		{
			m_OnValueChangeAction = (Action<T, T>)Delegate.Remove(m_OnValueChangeAction, action);
			m_OnValueChangeAction = (Action<T, T>)Delegate.Combine(m_OnValueChangeAction, action);
		}

		public void RemoveValueChangeAction(Action<T, T> action)
		{
			m_OnValueChangeAction = (Action<T, T>)Delegate.Remove(m_OnValueChangeAction, action);
		}

		public void InvokeValueChangAction(T newValue, T oldValue)
		{
			try
			{
				m_OnValueChangeAction?.Invoke(newValue, oldValue);
			}
			catch (Exception)
			{
				throw;
			}
		}

		public T GetValue()
		{
			return m_Value;
		}

		internal sealed override bool SetValueFrom(UIDataValue dataValue)
		{
			return SetValueFrom(dataValue, force: true);
		}

		public bool SetValueFrom(UIDataValue dataValue, bool force, bool notify = true)
		{
			if (dataValue == null)
			{
				YIUIFramework.Logger.LogError($"{typeof(T)} 失败，Value为空");
				return false;
			}
			if (!(dataValue is UIDataValueBase<T>))
			{
				YIUIFramework.Logger.LogError($"失败，类型不一致 当前类型 {typeof(T)} 传入类型 {dataValue.UIDataValueType}");
				return false;
			}
			return SetValue(dataValue.GetValue<T>(), force, notify);
		}

		public bool SetValue(T value, bool force = false, bool notify = true)
		{
			if (!force && EqualsValue(value))
			{
				return false;
			}
			T value2 = m_Value;
			SetValueFrom(value);
			InvokeValueChangAction();
			if (notify)
			{
				InvokeValueChangAction(value, value2);
			}
			return true;
		}

		protected virtual void SetValueFrom(T value)
		{
			m_Value = value;
		}

		protected virtual bool EqualsValue(T value)
		{
			return false;
		}
	}
}
