namespace VGame.Mono.Animation
{
	public class CharacterAnimFSMState : IState
	{
		public EAnimFSMStateKey Key;

		protected CharacterAnimator _owner;

		public ClipTransition Transition;

		public StringAsset EventName;

		protected AnimancerState _curAnimancerState;

		protected List<EAnimFSMStateKey> _nextStates = new List<EAnimFSMStateKey>();

		protected bool _loop;

		protected int Priority = 1;

		protected bool _startFromPreviousProgress;

		protected float _previousProgress;

		public CharacterAnimator Owner
		{
			get
			{
				return _owner;
			}
			set
			{
				_owner = value;
			}
		}

		public virtual bool CanInterruptSelf => (byte)(0) != 0;

		public virtual bool CanEnterState => (byte)(1) != 0;

		public virtual bool CanExitState
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((CharacterAnimFSMState)(this)).CanInterruptSelf;
					case 2:
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					num = ((((StateMachine<CharacterAnimFSMState>)(((CharacterAnimator)(_owner)).StateMachine)).NextState == this) ? 1 : 2);
				}
			}
		}

		public CharacterAnimFSMState(EAnimFSMStateKey key)
		{
			Key = key;
		}

		public virtual void OnEnterState()
		{
			int num = 0;
			float num3 = default;
			ref Action reference = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					float num2 = num3;
					Log.LogInfo((string)("AnimFSM OnEnterState({0}) fadeduration={1} "), (EAnimFSMStateKey)((int)Key), (num2));
					_curAnimancerState = ((AnimancerComponent)(_owner)).Play((ITransition)(((CharacterAnimFSMState)(this)).GetClipTransitionToPlay()), (num2), (FadeMode)(2));
					num = (_startFromPreviousProgress ? 3 : 4);
					break;
				}
				case 2:
					reference = OnEnterNextState;
					return;
				default:
					num3 = ((((StateMachine<CharacterAnimFSMState>)(((CharacterAnimator)(_owner)).StateMachine)).PreviousState == null) ? 1913848805 : -1530698754);
					num = 5;
					break;
				case 1:
					if (!_loop)
					{
						num = 6;
						break;
					}
					return;
				case 3:
					Log.LogInfo((string)("AnimFSM Key start from previous progress={0}"), (_previousProgress));
					((AnimancerState)(_curAnimancerState)).MoveTime((_previousProgress), (((byte)(0))) != 0);
					goto IL_0037;
				case 6:
					reference = ref ((AnimancerEvent.Sequence)(((AnimancerState)(_curAnimancerState)).Events((this)))).OnEnd;
					if (reference == null)
					{
						num = 2;
						break;
					}
					return;
				case 4:
					{
						((AnimancerState)(_curAnimancerState)).MoveTime((1913848805), (((byte)(0))) != 0);
						goto IL_0037;
					}
					IL_0037:
					num = 1;
					break;
				}
			}
		}

		protected virtual ClipTransition GetClipTransitionToPlay()
		{
			return Transition;
		}

		protected virtual void OnEnterNextState()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_nextStates.Count == 0)
					{
						return;
					}
					break;
				case 1:
					((StateMachine<EAnimFSMStateKey, CharacterAnimFSMState>)(((CharacterAnimator)(((CharacterAnimFSMState)(this)).Owner)).StateMachine)).TrySetState((EAnimFSMStateKey)((int)_nextStates[0]));
					return;
				}
				num = 1;
			}
		}

		public void AddNextState(EAnimFSMStateKey nextStateKey)
		{
			_nextStates.Add(nextStateKey);
		}

		public void OnTrackUpdateState(float time)
		{
		}

		public virtual void OnExitState()
		{
			_previousProgress = ((AnimancerState)(((AnimancerLayer)(((CharacterAnimator)(_owner)).BaseLayer)).CurrentState)).Time;
			Log.LogInfo((string)("AnimFSM OnExitState({0}) ExitTime:{1}"), (EAnimFSMStateKey)((int)Key), (_previousProgress));
		}

		public virtual void OnInitialized(CharacterAnimator owner)
		{
			_owner = owner;
		}

		public void OnReset()
		{
			_previousProgress = 1913848805;
		}
	}
}
