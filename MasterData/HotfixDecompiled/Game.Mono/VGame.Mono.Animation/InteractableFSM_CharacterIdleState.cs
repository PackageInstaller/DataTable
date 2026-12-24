namespace VGame.Mono.Animation
{
	public class InteractableFSM_CharacterIdleState : CharacterAnimFSMState
	{
		public InteractableFSM_CharacterIdleState(ClipTransition clipTransition)
			: base((EAnimFSMStateKey)(1))
		{
			Transition = clipTransition;
			_loop = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			_startFromPreviousProgress = (byte)(1) != 0;
		}

		public override void OnInitialized(CharacterAnimator owner)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((CharacterAnimFSMState)(this)).OnInitialized((CharacterAnimator)(owner));
					if ((StringAsset)(EventName) != (StringAsset)(null))
					{
						break;
					}
					return;
				case 0:
					((NamedEventDictionary)(((AnimancerComponent)(_owner)).Events)).AddTo((StringReference)((StringReference)(StringAsset)(EventName)), (Action<int>)(new Action<int>(OnPlayIntEvent)));
					return;
				}
				num = 0;
			}
		}

		private unsafe void OnPlayIntEvent(int value)
		{
			switch (0)
			{
			default:
			{
				Log.Info((string)($"OnPlayIntEvent{((Transition<ClipState>)(Transition)).Name} value={value}"));
				List<EAnimFSMStateKey>.Enumerator enumerator = _nextStates.GetEnumerator();
				try
				{
					InteractableFSM_CharacterInteractState interactableFSM_CharacterInteractState = default;
					CharacterAnimFSMState characterAnimFSMState = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 1:
								((InteractableFSM_CharacterInteractState)(interactableFSM_CharacterInteractState)).SetInteractClipIndex((value));
								break;
							case 3:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
								continue;
							default:
							{
								EAnimFSMStateKey current = enumerator.Current;
								if (((StateMachine<EAnimFSMStateKey, CharacterAnimFSMState>)(((CharacterAnimator)(_owner)).StateMachine)).TryGetValue((EAnimFSMStateKey)((int)current), out *(CharacterAnimFSMState*)((UIntPtr)(&characterAnimFSMState))))
								{
									num = 0;
									continue;
								}
								break;
							}
							case 0:
								interactableFSM_CharacterInteractState = characterAnimFSMState as InteractableFSM_CharacterInteractState;
								if (interactableFSM_CharacterInteractState != null)
								{
									num = 1;
									continue;
								}
								break;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}
	}
}
