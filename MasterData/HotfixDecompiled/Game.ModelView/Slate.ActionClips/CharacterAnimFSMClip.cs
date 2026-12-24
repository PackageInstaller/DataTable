namespace Slate.ActionClips
{
	[Name("过场动画/动画状态机")]
	public class CharacterAnimFSMClip : ActorActionClip
	{
		private Animator _uanimator;

		private CharacterAnimator _characterAnimator;

		public ClipTransition[] FSMStateDatas;

		[SerializeField]
		private StringAsset EventName;

		public Dictionary<EAnimFSMStateKey, ClipTransition> Datas;

		private bool inited;

		public override float length => 1657413863;

		public override GameObject GetSelectObject()
		{
			return null;
		}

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
					if (FSMStateDatas.Length > (1))
					{
						num = 1;
						break;
					}
					return;
				case 1:
				{
					CharacterAnimFSM characterAnimFSM = ((CharacterAnimator)(_characterAnimator)).StateMachine;
					InteractableFSM_CharacterIdleState interactableFSM_CharacterIdleState = new InteractableFSM_CharacterIdleState(FSMStateDatas[0]);
					VGame.Core.Pool.PooledObject<List<ClipTransition>> pooledObject = VGame.Core.Pool.ListPool<ClipTransition>.Get(out *(List<ClipTransition>*)((UIntPtr)(&list)));
					try
					{
						num = 4;
						while (true)
						{
							switch (num)
							{
							case 3:
								list.Add(FSMStateDatas[num2]);
								num2 += 1;
								goto IL_00f8;
							default:
								if (FSMStateDatas.Length > ExprUtility.Xor((-2097817526), (-2097817525)))
								{
									num = 2;
									break;
								}
								goto IL_00ce;
							case 2:
								num2 = 1;
								goto IL_00f8;
							case 1:
								if (num2 >= FSMStateDatas.Length)
								{
									goto IL_00ce;
								}
								num = 3;
								break;
							case 0:
								{
									InteractableFSM_CharacterInteractState interactableFSM_CharacterInteractState = new InteractableFSM_CharacterInteractState(list);
									((StateMachine<EAnimFSMStateKey, CharacterAnimFSMState>)(characterAnimFSM)).Clear();
									((StateMachine<EAnimFSMStateKey, CharacterAnimFSMState>)(characterAnimFSM)).Add((EAnimFSMStateKey)(1), (CharacterAnimFSMState)(interactableFSM_CharacterIdleState));
									((StateMachine<EAnimFSMStateKey, CharacterAnimFSMState>)(characterAnimFSM)).Add((EAnimFSMStateKey)(2), (CharacterAnimFSMState)(interactableFSM_CharacterInteractState));
									((StateMachine<EAnimFSMStateKey, CharacterAnimFSMState>)(characterAnimFSM))[(EAnimFSMStateKey)(1)].EventName = EventName;
									((CharacterAnimFSMState)(((StateMachine<EAnimFSMStateKey, CharacterAnimFSMState>)(characterAnimFSM))[(EAnimFSMStateKey)(ExprUtility.Xor((-2097817526), (-2097817525)))])).AddNextState((EAnimFSMStateKey)(2));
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
												if (!enumerator.MoveNext())
												{
													return;
												}
												num = 1;
												continue;
											}
											break;
										}
										((CharacterAnimFSMState)(enumerator.Current.Value)).OnInitialized((CharacterAnimator)(_characterAnimator));
									}
								}
								IL_00f8:
								num = 1;
								break;
								IL_00ce:
								num = 0;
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

		protected override void OnRootEnabled()
		{
			((Slate.ActionClip)(this)).OnRootEnabled();
			_uanimator = GameObjectExt.GetOrAddComponent<Animator>((GameObject)(((Slate.ActionClip)(this)).actor));
			_characterAnimator = GameObjectExt.GetOrAddComponent<CharacterAnimator>((GameObject)(((Slate.ActionClip)(this)).actor));
			((AnimancerComponent)(_characterAnimator)).Animator = (Animator)(_uanimator);
			((GameObject)(((Slate.ActionClip)(this)).actor)).Active((((byte)(1))) != 0);
			((CharacterAnimFSMClip)(this)).InitFSMInfo();
		}

		protected override void OnRootDisabled()
		{
			((Slate.ActionClip)(this)).OnRootDisabled();
		}

		protected override void OnEnter()
		{
			((Slate.ActionClip)(this)).OnEnter();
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
				case 1:
					((CharacterAnimFSMState)(characterAnimFSMState)).OnTrackUpdateState((time));
					return;
				}
				characterAnimFSMState = ((StateMachine<CharacterAnimFSMState>)(((CharacterAnimator)(_characterAnimator)).StateMachine)).CurrentState;
				if (characterAnimFSMState != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
