namespace Slate.ActionClips
{
	[Name("过场动画/动画状态机/点击交互类")]
	public class InteracableFSM_CharacterActionClip : ActorActionClip
	{
		private Animator _uanimator;

		private CharacterAnimator _characterAnimator;

		public ClipTransition[] FSMStateDatas;

		[SerializeField]
		private StringAsset EventName;

		private bool inited;

		public override float length => 1657413863;

		private unsafe void InitFSMInfo()
		{
			int num = 0;
			List<ClipTransition> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (inited)
					{
						return;
					}
					num = 2;
					break;
				case 2:
					inited = (byte)(1) != 0;
					if (FSMStateDatas.Length <= ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return;
					}
					num = 1;
					break;
				case 1:
				{
					CharacterAnimFSM characterAnimFSM = ((CharacterAnimator)(_characterAnimator)).StateMachine;
					InteractableFSM_CharacterIdleState interactableFSM_CharacterIdleState = new InteractableFSM_CharacterIdleState(FSMStateDatas[0]);
					VGame.Core.Pool.PooledObject<List<ClipTransition>> pooledObject = VGame.Core.Pool.ListPool<ClipTransition>.Get(out *(List<ClipTransition>*)((UIntPtr)(&list)));
					try
					{
						num = 3;
						while (true)
						{
							switch (num)
							{
							case 4:
								if (num2 >= FSMStateDatas.Length)
								{
									goto IL_0150;
								}
								num = 2;
								break;
							case 1:
								num2 = ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_0114;
							default:
								if (FSMStateDatas.Length > (1))
								{
									num = 1;
									break;
								}
								goto IL_0150;
							case 2:
								list.Add(FSMStateDatas[num2]);
								num2 += 1;
								goto IL_0114;
							case 0:
								{
									InteractableFSM_CharacterInteractState interactableFSM_CharacterInteractState = new InteractableFSM_CharacterInteractState(list);
									((StateMachine<EAnimFSMStateKey, CharacterAnimFSMState>)(characterAnimFSM)).Clear();
									((StateMachine<EAnimFSMStateKey, CharacterAnimFSMState>)(characterAnimFSM)).Add((EAnimFSMStateKey)(1), (CharacterAnimFSMState)(interactableFSM_CharacterIdleState));
									((StateMachine<EAnimFSMStateKey, CharacterAnimFSMState>)(characterAnimFSM)).Add((EAnimFSMStateKey)(2), (CharacterAnimFSMState)(interactableFSM_CharacterInteractState));
									((StateMachine<EAnimFSMStateKey, CharacterAnimFSMState>)(characterAnimFSM))[(EAnimFSMStateKey)(1)].EventName = EventName;
									((CharacterAnimFSMState)(((StateMachine<EAnimFSMStateKey, CharacterAnimFSMState>)(characterAnimFSM))[(EAnimFSMStateKey)(1)])).AddNextState((EAnimFSMStateKey)(2));
									((CharacterAnimFSMState)(((StateMachine<EAnimFSMStateKey, CharacterAnimFSMState>)(characterAnimFSM))[(EAnimFSMStateKey)(2)])).AddNextState((EAnimFSMStateKey)(1));
									using IEnumerator<KeyValuePair<EAnimFSMStateKey, CharacterAnimFSMState>> enumerator = characterAnimFSM.GetEnumerator();
									while (true)
									{
										num = 0;
										while (true)
										{
											switch (num)
											{
											case 0:
												if (enumerator.MoveNext())
												{
													num = 1;
													continue;
												}
												return;
											}
											break;
										}
										((CharacterAnimFSMState)(enumerator.Current.Value)).OnInitialized((CharacterAnimator)(_characterAnimator));
									}
								}
								IL_0150:
								num = 0;
								break;
								IL_0114:
								num = 4;
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
		}

		private void OnChangeState(CharacterAnimFSMState previousState, CharacterAnimFSMState newState)
		{
			if (previousState == null || newState == null)
			{
				return;
			}
			Cutscene cutscene = default;
						goto __obf_state_559_default;
			__obf_state_559_default:
				Log.LogInfo((string)("interactableFSM_CharacterActionClip: OnChangeState previous={0} new={1}, this={2}"), (EAnimFSMStateKey)((int)previousState.Key), (EAnimFSMStateKey)((int)newState.Key), (InteracableFSM_CharacterActionClip)(this));
				cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
				if (newState.Key == (EAnimFSMStateKey)2)
				{
					goto __obf_state_559_3;
				}
				goto IL_00cc;
			__obf_state_559_1:
				if (previousState.Key == (EAnimFSMStateKey)2)
				{
					goto __obf_state_559_4;
				}
				return;
			__obf_state_559_2:
				((Cutscene)(cutscene)).Resume();
				return;
			__obf_state_559_3:
				((Cutscene)(cutscene)).Pause();
				goto IL_00cc;
			__obf_state_559_4:
				{
					if (newState.Key == (EAnimFSMStateKey)(1))
					{
						goto __obf_state_559_2;
					}
					return;
				}
			IL_00cc:
				goto __obf_state_559_1;


		}

		protected override void OnRootEnabled()
		{
			((Slate.ActionClip)(this)).OnRootEnabled();
			_uanimator = GameObjectExt.GetOrAddComponent<Animator>((GameObject)(((Slate.ActionClip)(this)).actor));
			_characterAnimator = GameObjectExt.GetOrAddComponent<CharacterAnimator>((GameObject)(((Slate.ActionClip)(this)).actor));
			((AnimancerComponent)(_characterAnimator)).Animator = (Animator)(_uanimator);
			CharacterAnimFSM characterAnimFSM = ((CharacterAnimator)(_characterAnimator)).StateMachine;
			characterAnimFSM.OnChangeState = (Action<CharacterAnimFSMState, CharacterAnimFSMState>)Delegate.Combine(characterAnimFSM.OnChangeState, new Action<CharacterAnimFSMState, CharacterAnimFSMState>(OnChangeState));
			((InteracableFSM_CharacterActionClip)(this)).InitFSMInfo();
		}

		protected override void OnRootDisabled()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(_characterAnimator))
					{
						num = 1;
						break;
					}
					goto IL_012d;
				case 1:
					{
						((StateMachine<EAnimFSMStateKey, CharacterAnimFSMState>)(((CharacterAnimator)(_characterAnimator)).StateMachine)).ForceSetState((EAnimFSMStateKey)(0), (CharacterAnimFSMState)(null));
						using (IEnumerator<KeyValuePair<EAnimFSMStateKey, CharacterAnimFSMState>> enumerator = ((CharacterAnimator)(_characterAnimator)).StateMachine.GetEnumerator())
						{
							while (true)
							{
								IL_0097:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0086;
										}
										num = 1;
										continue;
									}
									enumerator.Current.Deconstruct(out var _, out var value);
									((CharacterAnimFSMState)(value)).OnReset();
									goto IL_0097;
									continue;
									end_IL_0086:
									break;
								}
								break;
							}
						}
						num = 1;
						goto IL_00eb;
					}
					IL_012d:
					num = 0;
					goto IL_00eb;
					IL_00eb:
					switch (num)
					{
					case 0:
						inited = (byte)(0) != 0;
						((Slate.ActionClip)(this)).OnRootDisabled();
						return;
					}
					((CharacterAnimator)(_characterAnimator)).StateMachine.OnChangeState = null;
					((AnimancerComponent)(_characterAnimator)).Stop();
					goto IL_012d;
				}
			}
		}

		protected override void OnEnter()
		{
			((Slate.ActionClip)(this)).OnEnter();
			((GameObject)(((Slate.ActionClip)(this)).actor)).Active((((byte)(1))) != 0);
			((StateMachine<EAnimFSMStateKey, CharacterAnimFSMState>)(((CharacterAnimator)(_characterAnimator)).StateMachine)).ForceSetState((EAnimFSMStateKey)(1));
		}

		protected override void OnUpdate(float time)
		{
			int num = 0;
			CharacterAnimFSMState characterAnimFSMState = default;
			while (true)
			{
				switch (num)
				{
				default:
					characterAnimFSMState = ((StateMachine<CharacterAnimFSMState>)(((CharacterAnimator)(_characterAnimator)).StateMachine)).CurrentState;
					if (characterAnimFSMState != null)
					{
						break;
					}
					return;
				case 1:
					((CharacterAnimFSMState)(characterAnimFSMState)).OnTrackUpdateState((time));
					return;
				}
				num = 1;
			}
		}
	}
}
