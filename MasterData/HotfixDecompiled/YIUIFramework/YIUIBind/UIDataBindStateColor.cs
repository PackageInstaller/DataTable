namespace YIUIBind
{
	[RequireComponent(typeof(Graphic))]
	public class UIDataBindStateColor : UIDataBindSelectBase
	{
		[Serializable]
		public class StateColor
		{
			public Color color = Color.white;

			public StateColor(Color defaultColor)
			{
				color = defaultColor;
			}
		}

		[SerializeField]
		private List<StateColor> stateColors = new List<StateColor>();

		private Graphic graphic;

		public int StateCount
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1399))
				{
					return WrappersManagerImpl.GetPatch(1399).__Gen_Wrap_88(this);
				}
				if (stateColors == null)
				{
					return 0;
				}
				return stateColors.Count;
			}
		}

		private void AddNewState()
		{
			if (WrappersManagerImpl.IsPatched(1398))
			{
				WrappersManagerImpl.GetPatch(1398).__Gen_Wrap_11(this);
				return;
			}
			Color defaultColor = Color.white;
			if (graphic == null)
			{
				graphic = GetComponent<Graphic>();
			}
			if (graphic != null)
			{
				defaultColor = graphic.color;
			}
			stateColors.Add(new StateColor(defaultColor));
		}

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(1400))
			{
				WrappersManagerImpl.GetPatch(1400).__Gen_Wrap_11(this);
			}
			else
			{
				graphic = GetComponent<Graphic>();
			}
		}

		[IDTag(1)]
		public void SetState(int state)
		{
			if (WrappersManagerImpl.IsPatched(1401))
			{
				WrappersManagerImpl.GetPatch(1401).__Gen_Wrap_18(this, state);
			}
			else
			{
				SetState(state, log: true);
			}
		}

		[IDTag(0)]
		private void SetState(int state, bool log)
		{
			if (WrappersManagerImpl.IsPatched(1402))
			{
				WrappersManagerImpl.GetPatch(1402).__Gen_Wrap_276(this, state, log);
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
			if (graphic == null)
			{
				graphic = GetComponent<Graphic>();
			}
			graphic.color = stateColors[state].color;
		}

		private bool IsValidState(int state)
		{
			if (WrappersManagerImpl.IsPatched(1403))
			{
				return WrappersManagerImpl.GetPatch(1403).__Gen_Wrap_223(this, state);
			}
			if (stateColors != null && state >= 0)
			{
				return state < stateColors.Count;
			}
			return false;
		}

		protected override void OnValueChanged()
		{
			if (WrappersManagerImpl.IsPatched(1404))
			{
				WrappersManagerImpl.GetPatch(1404).__Gen_Wrap_11(this);
				return;
			}
			int firstValue = GetFirstValue(0);
			SetState(firstValue);
		}

		protected override int Mask()
		{
			if (WrappersManagerImpl.IsPatched(1405))
			{
				return WrappersManagerImpl.GetPatch(1405).__Gen_Wrap_88(this);
			}
			return 4;
		}
	}
}
