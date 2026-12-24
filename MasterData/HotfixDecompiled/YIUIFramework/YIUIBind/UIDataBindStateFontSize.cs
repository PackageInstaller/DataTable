namespace YIUIBind
{
	[RequireComponent(typeof(TextMeshProUGUI))]
	public class UIDataBindStateFontSize : UIDataBindSelectBase
	{
		[Serializable]
		public class StateSize
		{
			public float size = 26f;

			public StateSize(float defaultSize)
			{
				size = defaultSize;
			}
		}

		[SerializeField]
		private List<StateSize> states = new List<StateSize>();

		private TextMeshProUGUI txt;

		public int StateCount
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1407))
				{
					return WrappersManagerImpl.GetPatch(1407).__Gen_Wrap_88(this);
				}
				if (states == null)
				{
					return 0;
				}
				return states.Count;
			}
		}

		private void AddNewState()
		{
			if (WrappersManagerImpl.IsPatched(1406))
			{
				WrappersManagerImpl.GetPatch(1406).__Gen_Wrap_11(this);
				return;
			}
			float defaultSize = 0f;
			if (txt == null)
			{
				txt = GetComponent<TextMeshProUGUI>();
			}
			if (txt != null)
			{
				defaultSize = txt.fontSize;
			}
			states.Add(new StateSize(defaultSize));
		}

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(1408))
			{
				WrappersManagerImpl.GetPatch(1408).__Gen_Wrap_11(this);
			}
			else
			{
				txt = GetComponent<TextMeshProUGUI>();
			}
		}

		[IDTag(1)]
		public void SetState(int state)
		{
			if (WrappersManagerImpl.IsPatched(1409))
			{
				WrappersManagerImpl.GetPatch(1409).__Gen_Wrap_18(this, state);
			}
			else
			{
				SetState(state, log: true);
			}
		}

		[IDTag(0)]
		private void SetState(int state, bool log)
		{
			if (WrappersManagerImpl.IsPatched(1410))
			{
				WrappersManagerImpl.GetPatch(1410).__Gen_Wrap_276(this, state, log);
				return;
			}
			if (!IsValidState(state))
			{
				if (log)
				{
					UnityEngine.Debug.LogWarning($"无效的状态索引: {state}，有效范围是 0 到 {StateCount - 1}", this);
				}
				return;
			}
			if (txt == null)
			{
				txt = GetComponent<TextMeshProUGUI>();
			}
			txt.fontSize = states[state].size;
		}

		private bool IsValidState(int state)
		{
			if (WrappersManagerImpl.IsPatched(1411))
			{
				return WrappersManagerImpl.GetPatch(1411).__Gen_Wrap_223(this, state);
			}
			if (states != null && state >= 0)
			{
				return state < states.Count;
			}
			return false;
		}

		protected override void OnValueChanged()
		{
			if (WrappersManagerImpl.IsPatched(1412))
			{
				WrappersManagerImpl.GetPatch(1412).__Gen_Wrap_11(this);
				return;
			}
			int firstValue = GetFirstValue(0);
			SetState(firstValue);
		}

		protected override int Mask()
		{
			if (WrappersManagerImpl.IsPatched(1413))
			{
				return WrappersManagerImpl.GetPatch(1413).__Gen_Wrap_88(this);
			}
			return 4;
		}
	}
}
