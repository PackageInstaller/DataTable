namespace YIUIBind
{
	public class UIStateBinder : MonoBehaviour
	{
		[Serializable]
		public class SavedState
		{
			public string stateName;

			[SerializeReference]
			public List<BaseComponentRecorder> SetHandlers = new List<BaseComponentRecorder>();
		}

		[SerializeReference]
		public List<SavedState> savedStates = new List<SavedState>();

		[SerializeField]
		internal int currentState;

		public int CurrentState
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1462))
				{
					return WrappersManagerImpl.GetPatch(1462).__Gen_Wrap_88(this);
				}
				return currentState;
			}
		}

		[IDTag(2)]
		public void ApplyState(bool isOn)
		{
			if (WrappersManagerImpl.IsPatched(1463))
			{
				WrappersManagerImpl.GetPatch(1463).__Gen_Wrap_22(this, isOn);
			}
			else
			{
				ApplyState(isOn ? 1 : 0);
			}
		}

		[IDTag(1)]
		public void ApplyState(int index)
		{
			if (WrappersManagerImpl.IsPatched(1464))
			{
				WrappersManagerImpl.GetPatch(1464).__Gen_Wrap_18(this, index);
			}
			else if (index >= 0 && index < savedStates.Count)
			{
				ApplyState(savedStates[index]);
				currentState = index;
			}
		}

		[IDTag(0)]
		private void ApplyState(SavedState state)
		{
			if (WrappersManagerImpl.IsPatched(1465))
			{
				WrappersManagerImpl.GetPatch(1465).__Gen_Wrap_12(this, state);
				return;
			}
			foreach (BaseComponentRecorder setHandler in state.SetHandlers)
			{
				setHandler?.SetValue();
			}
		}
	}
}
