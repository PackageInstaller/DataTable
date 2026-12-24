namespace Animancer.FSM
{
	[Serializable]
	[HelpURL("https://kybernetik.com.au/animancer/api/Animancer.FSM/StateMachine_2")]
	public class StateMachine<TKey, TState> : StateMachine<TState>, IKeyedStateMachine<TKey>, IDictionary<TKey, TState>, ICollection<KeyValuePair<TKey, TState>>, IEnumerable<KeyValuePair<TKey, TState>>, IEnumerable where TState : class, IState
	{
		public new class InputBuffer : InputBuffer<StateMachine<TKey, TState>>
		{
			public TKey Key { get; set; }

			public InputBuffer()
			{
			}

			public InputBuffer(StateMachine<TKey, TState> stateMachine)
				: base(stateMachine)
			{
			}

			public bool Buffer(TKey key, float timeOut)
			{
				if (StateMachine.TryGetValue(key, out var state))
				{
					Buffer(key, state, timeOut);
					return true;
				}
				return false;
			}

			public void Buffer(TKey key, TState state, float timeOut)
			{
				Key = key;
				Buffer(state, timeOut);
			}

			protected override bool TryEnterState()
			{
				return StateMachine.TryResetState(Key, State);
			}

			public override void Clear()
			{
				base.Clear();
				Key = default;
			}
		}

		[Serializable]
		public new class WithDefault : StateMachine<TKey, TState>
		{
			[SerializeField]
			private TKey _DefaultKey;

			public readonly Action ForceSetDefaultState;

			public TKey DefaultKey
			{
				get
				{
					return _DefaultKey;
				}
				set
				{
					_DefaultKey = value;
					if (CurrentState == null && value != null)
					{
						ForceSetState(value);
					}
				}
			}

			public WithDefault()
			{
				ForceSetDefaultState = () =>
				{
					ForceSetState(_DefaultKey);
				};
			}

			public WithDefault(TKey defaultKey)
				: this()
			{
				_DefaultKey = defaultKey;
				ForceSetState(defaultKey);
			}

			public override void InitializeAfterDeserialize()
			{
				if (CurrentState != null)
				{
					KeyChange<TKey> keyChange = new KeyChange<TKey>(this, default, _DefaultKey);
					try
					{
						using (new StateChange<TState>(this, null, CurrentState))
						{
							CurrentState.OnEnterState();
							return;
						}
					}
					finally
					{
						((IDisposable)keyChange/*cast due to constrained. prefix*/).Dispose();
					}
				}
				ForceSetState(_DefaultKey);
			}

			public TState TrySetDefaultState()
			{
				return TrySetState(_DefaultKey);
			}

			public TState TryResetDefaultState()
			{
				return TryResetState(_DefaultKey);
			}
		}

		[SerializeField]
		private TKey _CurrentKey;

		public IDictionary<TKey, TState> Dictionary { get; set; }

		public TKey CurrentKey => _CurrentKey;

		public TKey PreviousKey => KeyChange<TKey>.PreviousKey;

		public TKey NextKey => KeyChange<TKey>.NextKey;

		public TState this[TKey key]
		{
			get
			{
				return Dictionary[key];
			}
			set
			{
				Dictionary[key] = value;
			}
		}

		public ICollection<TKey> Keys => Dictionary.Keys;

		public ICollection<TState> Values => Dictionary.Values;

		public int Count => Dictionary.Count;

		bool ICollection<KeyValuePair<TKey, TState>>.IsReadOnly => Dictionary.IsReadOnly;

		public StateMachine()
		{
			Dictionary = new Dictionary<TKey, TState>();
		}

		public StateMachine(IDictionary<TKey, TState> dictionary)
		{
			Dictionary = dictionary;
		}

		public StateMachine(TKey defaultKey, TState defaultState)
		{
			Dictionary = new Dictionary<TKey, TState> { { defaultKey, defaultState } };
			ForceSetState(defaultKey, defaultState);
		}

		public StateMachine(IDictionary<TKey, TState> dictionary, TKey defaultKey, TState defaultState)
		{
			Dictionary = dictionary;
			dictionary.Add(defaultKey, defaultState);
			ForceSetState(defaultKey, defaultState);
		}

		public override void InitializeAfterDeserialize()
		{
			if (CurrentState != null)
			{
				KeyChange<TKey> keyChange = new KeyChange<TKey>(this, default, _CurrentKey);
				try
				{
					using (new StateChange<TState>(this, null, CurrentState))
					{
						CurrentState.OnEnterState();
						return;
					}
				}
				finally
				{
					((IDisposable)keyChange/*cast due to constrained. prefix*/).Dispose();
				}
			}
			if (Dictionary.TryGetValue(_CurrentKey, out var value))
			{
				ForceSetState(_CurrentKey, value);
			}
		}

		public bool TrySetState(TKey key, TState state)
		{
			if (CurrentState == state)
			{
				return true;
			}
			return TryResetState(key, state);
		}

		public TState TrySetState(TKey key)
		{
			if (EqualityComparer<TKey>.Default.Equals(_CurrentKey, key))
			{
				return CurrentState;
			}
			return TryResetState(key);
		}

		object IKeyedStateMachine<TKey>.TrySetState(TKey key)
		{
			return TrySetState(key);
		}

		public bool TryResetState(TKey key, TState state)
		{
			using (new KeyChange<TKey>(this, _CurrentKey, key))
			{
				if (!CanSetState(state))
				{
					return false;
				}
				_CurrentKey = key;
				ForceSetState(state);
				return true;
			}
		}

		public TState TryResetState(TKey key)
		{
			if (Dictionary.TryGetValue(key, out var value) && TryResetState(key, value))
			{
				return value;
			}
			return null;
		}

		object IKeyedStateMachine<TKey>.TryResetState(TKey key)
		{
			return TryResetState(key);
		}

		public void ForceSetState(TKey key, TState state)
		{
			using (new KeyChange<TKey>(this, _CurrentKey, key))
			{
				_CurrentKey = key;
				ForceSetState(state);
			}
		}

		public TState ForceSetState(TKey key)
		{
			Dictionary.TryGetValue(key, out var value);
			ForceSetState(key, value);
			return value;
		}

		object IKeyedStateMachine<TKey>.ForceSetState(TKey key)
		{
			return ForceSetState(key);
		}

		public bool TryGetValue(TKey key, out TState state)
		{
			return Dictionary.TryGetValue(key, out state);
		}

		public void Add(TKey key, TState state)
		{
			Dictionary.Add(key, state);
		}

		public void Add(KeyValuePair<TKey, TState> item)
		{
			Dictionary.Add(item);
		}

		public bool Remove(TKey key)
		{
			return Dictionary.Remove(key);
		}

		public bool Remove(KeyValuePair<TKey, TState> item)
		{
			return Dictionary.Remove(item);
		}

		public void Clear()
		{
			Dictionary.Clear();
		}

		public bool Contains(KeyValuePair<TKey, TState> item)
		{
			return Dictionary.Contains(item);
		}

		public bool ContainsKey(TKey key)
		{
			return Dictionary.ContainsKey(key);
		}

		public IEnumerator<KeyValuePair<TKey, TState>> GetEnumerator()
		{
			return Dictionary.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public void CopyTo(KeyValuePair<TKey, TState>[] array, int arrayIndex)
		{
			Dictionary.CopyTo(array, arrayIndex);
		}

		public TState GetState(TKey key)
		{
			TryGetValue(key, out var state);
			return state;
		}

		public void AddRange(TKey[] keys, TState[] states)
		{
			for (int i = 0; i < keys.Length; i++)
			{
				Dictionary.Add(keys[i], states[i]);
			}
		}

		public void SetFakeKey(TKey key)
		{
			_CurrentKey = key;
		}

		public override string ToString()
		{
			return string.Format("{0} -> {1} -> {2}", GetType().FullName, _CurrentKey, (CurrentState != null) ? CurrentState.ToString() : "null");
		}
	}
}
