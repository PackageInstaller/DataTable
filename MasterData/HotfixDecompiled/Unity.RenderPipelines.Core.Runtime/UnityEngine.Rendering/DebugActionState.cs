namespace UnityEngine.Rendering
{
	internal class DebugActionState
	{
		private enum DebugActionKeyType
		{
			Button,
			Axis,
			Key
		}

		private DebugActionKeyType m_Type;

		private InputAction inputAction;

		private bool[] m_TriggerPressedUp;

		private float m_Timer;

		internal bool runningAction { get; private set; }

		internal float actionState { get; private set; }

		private void Trigger(int triggerCount, float state)
		{
			if (WrappersManagerImpl.IsPatched(676))
			{
				WrappersManagerImpl.GetPatch(676).__Gen_Wrap_253(this, triggerCount, state);
				return;
			}
			actionState = state;
			runningAction = true;
			m_Timer = 0f;
			m_TriggerPressedUp = new bool[triggerCount];
			for (int i = 0; i < m_TriggerPressedUp.Length; i++)
			{
				m_TriggerPressedUp[i] = false;
			}
		}

		public void TriggerWithButton(InputAction action, float state)
		{
			if (WrappersManagerImpl.IsPatched(675))
			{
				WrappersManagerImpl.GetPatch(675).__Gen_Wrap_254(this, action, state);
				return;
			}
			inputAction = action;
			Trigger(action.bindings.Count, state);
		}

		private void Reset()
		{
			if (WrappersManagerImpl.IsPatched(681))
			{
				WrappersManagerImpl.GetPatch(681).__Gen_Wrap_12(this);
				return;
			}
			runningAction = false;
			m_Timer = 0f;
			m_TriggerPressedUp = null;
		}

		public void Update(DebugActionDesc desc)
		{
			if (WrappersManagerImpl.IsPatched(680))
			{
				WrappersManagerImpl.GetPatch(680).__Gen_Wrap_7(this, desc);
				return;
			}
			actionState = 0f;
			if (m_TriggerPressedUp == null)
			{
				return;
			}
			m_Timer += Time.deltaTime;
			for (int i = 0; i < m_TriggerPressedUp.Length; i++)
			{
				if (inputAction != null)
				{
					m_TriggerPressedUp[i] |= Mathf.Approximately(inputAction.ReadValue<float>(), 0f);
				}
			}
			bool flag = true;
			bool[] triggerPressedUp = m_TriggerPressedUp;
			foreach (bool flag2 in triggerPressedUp)
			{
				flag &= flag2;
			}
			if (flag || (m_Timer > desc.repeatDelay && desc.repeatMode == DebugActionRepeatMode.Delay))
			{
				Reset();
			}
		}
	}
}
