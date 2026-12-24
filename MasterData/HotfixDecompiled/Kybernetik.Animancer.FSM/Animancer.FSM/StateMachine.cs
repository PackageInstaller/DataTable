namespace Animancer.FSM
{
	[Serializable]
	[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.FSM/StateMachine_1")]
	public class StateMachine<TState> : IStateMachine where TState : class, IState
	{
		public class InputBuffer : InputBuffer<StateMachine<TState>>
		{
			public InputBuffer()
			{
			}

			public InputBuffer(StateMachine<TState> stateMachine)
				: base(stateMachine)
			{
			}
		}

		public class InputBuffer<TStateMachine> where TStateMachine : StateMachine<TState>
		{
			private TStateMachine _StateMachine;

			private Action _ForceDefaultState;

			public TStateMachine StateMachine
			{
				get
				{
					return _StateMachine;
				}
				set
				{
					if (_StateMachine is WithDefault withDefault)
					{
						withDefault.ForceSetDefaultState = _ForceDefaultState;
					}
					_StateMachine = value;
					TryRegisterForceSetDefaultState();
					Clear();
				}
			}

			public TState State { get; set; }

			public float TimeOut { get; set; }

			public bool IsActive => State != null;

			private void TryRegisterForceSetDefaultState()
			{
				if (_StateMachine is WithDefault withDefault)
				{
					_ForceDefaultState = withDefault.ForceSetDefaultState;
					withDefault.ForceSetDefaultState = TryEnterStateOrForceDefault;
				}
			}

			public InputBuffer()
			{
			}

			public InputBuffer(TStateMachine stateMachine)
			{
				_StateMachine = stateMachine;
				TryRegisterForceSetDefaultState();
			}

			public void Buffer(TState state, float timeOut)
			{
				State = state;
				TimeOut = timeOut;
			}

			protected virtual bool TryEnterState()
			{
				return StateMachine.TryResetState(State);
			}

			public void TryEnterStateOrForceDefault()
			{
				if (!IsActive || !TryEnterState())
				{
					_ForceDefaultState();
				}
			}

			public bool Update()
			{
				return Update(Time.deltaTime);
			}

			public bool Update(float deltaTime)
			{
				if (IsActive)
				{
					if (TryEnterState())
					{
						Clear();
						return true;
					}
					TimeOut -= deltaTime;
					if (TimeOut < 0f)
					{
						Clear();
					}
				}
				return false;
			}

			public virtual void Clear()
			{
				State = null;
				TimeOut = 0f;
			}
		}

		public class StateSelector : SortedList<float, TState>
		{
			public StateSelector()
				: base((IComparer<float>)ReverseComparer<float>.Instance)
			{
			}

			public void Add<TPrioritizable>(TPrioritizable state) where TPrioritizable : TState, IPrioritizable
			{
				Add(state.Priority, (TState)(object)state);
			}
		}

		[Serializable]
		public class WithDefault : StateMachine<TState>
		{
			[SerializeField]
			private TState _DefaultState;

			public Action ForceSetDefaultState;

			public TState DefaultState
			{
				get
				{
					return _DefaultState;
				}
				set
				{
					_DefaultState = value;
					if (_CurrentState == null && value != null)
					{
						ForceSetState(value);
					}
				}
			}

			public WithDefault()
			{
				ForceSetDefaultState = () =>
				{
					ForceSetState(_DefaultState);
				};
			}

			public WithDefault(TState defaultState)
				: this()
			{
				_DefaultState = defaultState;
				ForceSetState(defaultState);
			}

			public override void InitializeAfterDeserialize()
			{
				StateChange<TState> stateChange;
				if (_CurrentState != null)
				{
					stateChange = new StateChange<TState>(this, null, _CurrentState);
					try
					{
						_CurrentState.OnEnterState();
						return;
					}
					finally
					{
						((IDisposable)stateChange/*cast due to constrained. prefix*/).Dispose();
					}
				}
				if (_DefaultState != null)
				{
					stateChange = new StateChange<TState>(this, null, CurrentState);
					try
					{
						_CurrentState = _DefaultState;
						_CurrentState.OnEnterState();
					}
					finally
					{
						((IDisposable)stateChange/*cast due to constrained. prefix*/).Dispose();
					}
				}
			}

			public bool TrySetDefaultState()
			{
				return TrySetState(DefaultState);
			}

			public bool TryResetDefaultState()
			{
				return TryResetState(DefaultState);
			}
		}

		[SerializeField]
		private TState _CurrentState;

		public Action<TState, TState> OnChangeState;

		public TState CurrentState => _CurrentState;

		public TState PreviousState => StateChange<TState>.PreviousState;

		public TState NextState => StateChange<TState>.NextState;

		object IStateMachine.CurrentState => _CurrentState;

		object IStateMachine.PreviousState => PreviousState;

		object IStateMachine.NextState => NextState;

		public StateMachine()
		{
		}

		public StateMachine(TState state)
		{
			StateChange<TState> stateChange = new StateChange<TState>(this, null, state);
			try
			{
				_CurrentState = state;
				state.OnEnterState();
			}
			finally
			{
				((IDisposable)stateChange/*cast due to constrained. prefix*/).Dispose();
			}
		}

		public virtual void InitializeAfterDeserialize()
		{
			if (_CurrentState != null)
			{
				StateChange<TState> stateChange = new StateChange<TState>(this, null, _CurrentState);
				try
				{
					_CurrentState.OnEnterState();
				}
				finally
				{
					((IDisposable)stateChange/*cast due to constrained. prefix*/).Dispose();
				}
			}
		}

		public bool CanSetState(TState state)
		{
			using (new StateChange<TState>(this, _CurrentState, state))
			{
				if (_CurrentState != null && !_CurrentState.CanExitState)
				{
					return false;
				}
				if (state != null && !state.CanEnterState)
				{
					return false;
				}
				return true;
			}
		}

		public TState CanSetState(IList<TState> states)
		{
			int count = states.Count;
			for (int i = 0; i < count; i++)
			{
				TState val = states[i];
				if (CanSetState(val))
				{
					return val;
				}
			}
			return null;
		}

		public bool TrySetState(TState state)
		{
			if (_CurrentState == state)
			{
				return true;
			}
			return TryResetState(state);
		}

		public bool TrySetState(IList<TState> states)
		{
			int count = states.Count;
			for (int i = 0; i < count; i++)
			{
				if (TrySetState(states[i]))
				{
					return true;
				}
			}
			return false;
		}

		public bool TryResetState(TState state)
		{
			if (!CanSetState(state))
			{
				return false;
			}
			ForceSetState(state);
			return true;
		}

		public bool TryResetState(IList<TState> states)
		{
			int count = states.Count;
			for (int i = 0; i < count; i++)
			{
				if (TryResetState(states[i]))
				{
					return true;
				}
			}
			return false;
		}

		public void ForceSetState(TState state)
		{
			using (new StateChange<TState>(this, _CurrentState, state))
			{
				OnChangeState?.Invoke(_CurrentState, state);
				_CurrentState?.OnExitState();
				_CurrentState = state;
				state?.OnEnterState();
			}
		}

		public override string ToString()
		{
			return $"{GetType().Name} -> {_CurrentState}";
		}

		[Conditional("UNITY_ASSERTIONS")]
		public void SetAllowNullStates(bool allow = true)
		{
		}

		object IStateMachine.CanSetState(IList states)
		{
			return CanSetState((List<TState>)states);
		}

		bool IStateMachine.CanSetState(object state)
		{
			return CanSetState((TState)state);
		}

		void IStateMachine.ForceSetState(object state)
		{
			ForceSetState((TState)state);
		}

		bool IStateMachine.TryResetState(IList states)
		{
			return TryResetState((List<TState>)states);
		}

		bool IStateMachine.TryResetState(object state)
		{
			return TryResetState((TState)state);
		}

		bool IStateMachine.TrySetState(IList states)
		{
			return TrySetState((List<TState>)states);
		}

		bool IStateMachine.TrySetState(object state)
		{
			return TrySetState((TState)state);
		}

		void IStateMachine.SetAllowNullStates(bool allow)
		{
		}
	}
}
