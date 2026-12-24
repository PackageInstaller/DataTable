namespace YIUIBind
{
	[Serializable]
	public class UIDataValue
	{
		private Action m_OnValueChangAction;

		public virtual EUIBindDataType UIBindDataType { get; }

		public virtual Type UIDataValueType { get; }

		internal virtual bool SetValueFrom(UIDataValue dataValue)
		{
			if (WrappersManagerImpl.IsPatched(901))
			{
				return WrappersManagerImpl.GetPatch(901).__Gen_Wrap_226(this, dataValue);
			}
			return false;
		}

		internal void AddValueChangeAction(Action action)
		{
			if (WrappersManagerImpl.IsPatched(892))
			{
				WrappersManagerImpl.GetPatch(892).__Gen_Wrap_12(this, action);
				return;
			}
			m_OnValueChangAction = (Action)Delegate.Remove(m_OnValueChangAction, action);
			m_OnValueChangAction = (Action)Delegate.Combine(m_OnValueChangAction, action);
		}

		internal void RemoveValueChangeAction(Action action)
		{
			if (WrappersManagerImpl.IsPatched(897))
			{
				WrappersManagerImpl.GetPatch(897).__Gen_Wrap_12(this, action);
			}
			else
			{
				m_OnValueChangAction = (Action)Delegate.Remove(m_OnValueChangAction, action);
			}
		}

		internal void InvokeValueChangAction()
		{
			if (WrappersManagerImpl.IsPatched(902))
			{
				WrappersManagerImpl.GetPatch(902).__Gen_Wrap_11(this);
				return;
			}
			try
			{
				m_OnValueChangAction?.Invoke();
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
