namespace Slate.ActionClips
{
	[Name("过场动画/角色")]
	public class CharacterPlayAnimationClip : ActorActionClip, IResetLength, ICutscenePreload, IPrepareAbleClip, ICutscenePreloadLength
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <InitAnimationClipAsync>d__44 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterPlayAnimationClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterPlayAnimationClip characterPlayAnimationClip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00af;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00af;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((CharacterPlayAnimationClip)(characterPlayAnimationClip)).InitAnimationClip();
								break;
							}
							IL_00af:
							num2 = 3;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <InitAnimator>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public CharacterPlayAnimationClip <>4__this;

			private void MoveNext()
			{
				switch (0)
				{
				}
				CharacterPlayAnimationClip characterPlayAnimationClip = <>4__this;
				try
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						default:
							if ((UnityEngine.Object)(((Slate.ActionClip)(characterPlayAnimationClip)).actor) == (UnityEngine.Object)(null))
							{
								goto end_IL_0027;
							}
							num = 4;
							break;
						case 2:
							characterPlayAnimationClip._animator = ((GameObject)(((Slate.ActionClip)(characterPlayAnimationClip)).actor)).AddComponent<Animator>();
							goto IL_013a;
						case 11:
							num = ((UnityEngine.Object)(characterPlayAnimationClip.cinemaStoryMaster) == (UnityEngine.Object)(null) ? 7 : 9);
							break;
						case 1:
							((Behaviour)(characterPlayAnimationClip._animator)).enabled = (((byte)(1))) != 0;
							goto IL_0067;
						case 5:
							characterPlayAnimationClip.cinemaStoryMaster = ((GameObject)(((Slate.ActionClip)(characterPlayAnimationClip)).actor)).AddComponent<CharacterPerformMaster>();
							goto IL_00b4;
						case 7:
							Log.Error((string)("Can not add component to a generated prefab"));
							goto end_IL_0027;
						case 9:
							((CharacterPerformMaster)(characterPlayAnimationClip.cinemaStoryMaster)).InitMasterAnimSys();
							goto end_IL_0027;
						case 6:
							if ((UnityEngine.Object)(characterPlayAnimationClip._animator) != (UnityEngine.Object)(null))
							{
								num = 1;
								break;
							}
							goto IL_0067;
						case 3:
							characterPlayAnimationClip.cinemaStoryMaster = ((GameObject)(((Slate.ActionClip)(characterPlayAnimationClip)).actor)).GetComponent<CharacterPerformMaster>();
							if ((UnityEngine.Object)(characterPlayAnimationClip.cinemaStoryMaster) == (UnityEngine.Object)(null))
							{
								num = 5;
								break;
							}
							goto IL_00b4;
						case 10:
							if ((UnityEngine.Object)(characterPlayAnimationClip.cinemaStoryMaster) == (UnityEngine.Object)(null))
							{
								num = 3;
								break;
							}
							goto IL_00b4;
						case 4:
							if ((UnityEngine.Object)(characterPlayAnimationClip._animator) == (UnityEngine.Object)(null))
							{
								num = 8;
								break;
							}
							goto IL_013a;
						case 8:
							{
								characterPlayAnimationClip._animator = ((GameObject)(((Slate.ActionClip)(characterPlayAnimationClip)).actor)).GetComponent<Animator>();
								if ((UnityEngine.Object)(characterPlayAnimationClip._animator) == (UnityEngine.Object)(null))
								{
									num = 2;
									break;
								}
								goto IL_013a;
							}
							IL_0067:
							num = 10;
							break;
							IL_013a:
							num = 6;
							break;
							IL_00b4:
							num = 11;
							break;
						}
						continue;
						end_IL_0027:
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception exception = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterPlayAnimationClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CharacterPlayAnimationClip characterPlayAnimationClip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c4;
						default:
							((CharacterPlayAnimationClip)(characterPlayAnimationClip)).ShowTargetObject();
							((CharacterPlayAnimationClip)(characterPlayAnimationClip)).PlayAnimationFirstFrame();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00c4;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00c4:
							num2 = 3;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[HideInInspector]
		[SerializeField]
		public float ExitFade;

		[HideInInspector]
		public Animator _animator;

		[HideInInspector]
		public CharacterPerformMaster cinemaStoryMaster;

		[NonSerialized]
		public AnimationClip animationClip;

		public string animationKey;

		public float EnterBlendInTime = 943836882;

		public BlendType BlendInCurveType = (BlendType)(1);

		public AnimationCurve BlendInCustomCurve;

		public float ResumeBlendInTime = 943836882;

		[SerializeField]
		private bool _willBlendOutNextCutscene;

		private bool _reverse;

		[SerializeField]
		private float _length;

		[SerializeField]
		[HideInInspector]
		private float _animationClipLength = 943836882;

		public float beginTimeOffset;

		[HideInInspector]
		public GameObject targetGameObject => ((Slate.IDirectable)(((Slate.IDirectable)(((Slate.ActionClip)(this)).parent)).parent)).actor;

		public override bool isValid => (byte)(1) != 0;

		public override string info
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((Slate.ActionClip)(this)).info;
					case 2:
						return ((UnityEngine.Object)(animationClip)).name;
					}
					num = ((UnityEngine.Object)(animationClip) ? 2 : 0);
				}
			}
		}

		public override float length
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((CharacterPlayAnimationClip)(this)).GetAnimationClipLength();
					case 2:
						return _length;
					}
					num = ((!(_length > 1913848805)) ? 1 : 2);
				}
			}
			set
			{
				_length = value;
			}
		}

		public float PreloadLength => ((Slate.ActionClip)(this)).length;

		protected virtual bool SimulateAnimationFromTimeLinePointer => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public void SetWillBlendOutNextCutscene(bool value)
		{
			_willBlendOutNextCutscene = value;
		}

		[AsyncStateMachine(typeof(<InitAnimator>d__28))]
		private void InitAnimator()
		{
			<InitAnimator>d__28 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		protected override void OnRootEnabled()
		{
			((Slate.ActionClip)(this)).OnRootEnabled();
			((CharacterPlayAnimationClip)(this)).InitAnimator();
		}

		protected override void OnRootDisabled()
		{
			((Slate.ActionClip)(this)).OnRootDisabled();
		}

		protected override void OnAfterValidate()
		{
			((Slate.ActionClip)(this)).OnAfterValidate();
		}

		[AsyncStateMachine(typeof(<Prepare>d__32))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__32 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CharacterPlayAnimationClip.<Prepare>d__32*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEnter()
		{
			int num = 0;
			ActorAnimEditTrack actorAnimEditTrack = default;
			ActorAnimEditClip actorAnimEditClip = default;
			CinemaPerformConfigMeta cinemaPerformConfigMeta2 = default;
			float num2 = default;
			CinemaPerformConfigMeta cinemaPerformConfigMeta4 = default;
			float transABFullTime = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return;
				default:
					((Slate.ActionClip)(this)).OnEnter();
					((CharacterPlayAnimationClip)(this)).InitAnimationClip();
					StoryDebug.Log((string)(((UnityEngine.Object)(((Slate.ActionClip)(this)).actor)).name + "CharacterPlayAnimationClip OnEnter"), (((byte)(0))) != 0);
					((CharacterPlayAnimationClip)(this)).ShowTargetObject();
					if ((UnityEngine.Object)(cinemaStoryMaster) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 2:
				{
					((CharacterPlayAnimationClip)(this)).PlayAnimationFirstFrame();
					CinemaPerformConfigMeta cinemaPerformConfigMeta = new CinemaPerformConfigMeta();
					cinemaPerformConfigMeta.animationClip = animationClip;
					using (IEnumerator<IDirectable> enumerator = ((Slate.IDirectable)(((Slate.IDirectable)(((Slate.ActionClip)(this)).parent)).parent)).children.GetEnumerator())
					{
						while (true)
						{
							switch (0)
							{
							default:
								if (!enumerator.MoveNext())
								{
									break;
								}
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
										actorAnimEditTrack = enumerator.Current as ActorAnimEditTrack;
										if ((object)actorAnimEditTrack != null)
										{
											goto IL_011b;
										}
										break;
									case 1:
									{
										List<ActionClip>.Enumerator enumerator2 = ((CutsceneTrack)(actorAnimEditTrack)).clips.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0197:
												num = 1;
												while (true)
												{
													switch (num)
													{
													case 1:
														if (!enumerator2.MoveNext())
														{
															goto end_IL_0161;
														}
														num = 2;
														continue;
													default:
														actorAnimEditClip = enumerator2.Current as ActorAnimEditClip;
														if ((object)actorAnimEditClip != null)
														{
															num = 0;
															continue;
														}
														break;
													case 0:
													{
														AnimationClip additiveAnimClip = ((ActorAnimEditClip)(actorAnimEditClip)).GetAdditiveAnimationClip();
														cinemaPerformConfigMeta.additiveAnimClip = additiveAnimClip;
														break;
													}
													}
													goto IL_0197;
													continue;
													end_IL_0161:
													break;
												}
												break;
											}
										}
										finally
										{
											switch (0)
											{
											default:
												((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
										break;
									}
									}
									break;
									IL_011b:
									num = 1;
								}
								continue;
							}
							break;
						}
					}
					num = 2;
					while (true)
					{
						CinemaPerformConfigMeta cinemaPerformConfigMeta3;
						float num3;
						switch (num)
						{
						case 3:
							cinemaPerformConfigMeta3 = cinemaPerformConfigMeta2;
							num3 = EnterBlendInTime;
							break;
						case 0:
							cinemaPerformConfigMeta3 = cinemaPerformConfigMeta2;
							num3 = num2;
							break;
						case 1:
							cinemaPerformConfigMeta4.transABFullTime = transABFullTime;
							cinemaPerformConfigMeta.startCutTime = beginTimeOffset;
							cinemaPerformConfigMeta.endCutTime = ((AnimationClip)(animationClip)).length - -1114971619;
							cinemaPerformConfigMeta.loop = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							((CharacterPerformMaster)(cinemaStoryMaster)).CinemaLevelTransAnim((CinemaPerformConfigMeta)(cinemaPerformConfigMeta));
							_reverse = (byte)(0) != 0;
							return;
						default:
							cinemaPerformConfigMeta.transABBlendType = BlendInCurveType;
							cinemaPerformConfigMeta.transABCustomCurve = BlendInCustomCurve;
							num2 = ((CharacterPlayAnimationClip)(this)).GetAnimationClipLength();
							if (!(num2 > EnterBlendInTime))
							{
								cinemaPerformConfigMeta2 = cinemaPerformConfigMeta;
								num = 0;
							}
							else
							{
								cinemaPerformConfigMeta2 = cinemaPerformConfigMeta;
								num = 3;
							}
							continue;
						}
						transABFullTime = num3;
						cinemaPerformConfigMeta4 = cinemaPerformConfigMeta3;
						num = 1;
					}
				}
				}
			}
		}

		public void PlayAnimationFirstFrame()
		{
			int num = 1;
			float num3 = default;
			float num4 = default;
			while (true)
			{
				float num2;
				switch (num)
				{
				case 6:
					num3 = num4;
					if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					if (num3 <= 1913848805)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((AnimationClip)(animationClip)).SampleAnimation((GameObject)(((GameObject)(((Slate.ActionClip)(this)).actor)).gameObject), (1913848805));
					return;
				case 7:
					if ((UnityEngine.Object)(cinemaStoryMaster) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					return;
				case 5:
					if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
					{
						num = 7;
						continue;
					}
					return;
				case 3:
					((Behaviour)(_animator)).enabled = (((byte)(1))) != 0;
					goto IL_013a;
				case 4:
					num2 = ((!(EnterBlendInTime >= 1913848805)) ? 1913848805 : EnterBlendInTime);
					break;
				default:
					{
						((CharacterPlayAnimationClip)(this)).InitAnimationClip();
						if ((UnityEngine.Object)(_animator) != (UnityEngine.Object)(null))
						{
							num = 3;
							continue;
						}
						goto IL_013a;
					}
					IL_013a:
					num = 5;
					continue;
				}
				num4 = num2;
				num = 6;
			}
		}

		protected override void OnReverseEnter()
		{
			int num = 2;
			ActorAnimEditTrack actorAnimEditTrack = default;
			ActorAnimEditClip actorAnimEditClip = default;
			while (true)
			{
				switch (num)
				{
				default:
					((Slate.ActionClip)(this)).OnReverseEnter();
					((CharacterPlayAnimationClip)(this)).InitAnimationClip();
					((CharacterPlayAnimationClip)(this)).ShowTargetObject();
					if ((UnityEngine.Object)(cinemaStoryMaster) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 1:
					if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 0:
				{
					CinemaPerformConfigMeta cinemaPerformConfigMeta = new CinemaPerformConfigMeta();
					cinemaPerformConfigMeta.animationClip = animationClip;
					using (IEnumerator<IDirectable> enumerator = ((Slate.IDirectable)(((Slate.IDirectable)(((Slate.ActionClip)(this)).parent)).parent)).children.GetEnumerator())
					{
						while (true)
						{
							switch (0)
							{
							default:
								if (!enumerator.MoveNext())
								{
									break;
								}
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
										actorAnimEditTrack = enumerator.Current as ActorAnimEditTrack;
										if ((object)actorAnimEditTrack != null)
										{
											goto IL_00dc;
										}
										break;
									case 1:
									{
										List<ActionClip>.Enumerator enumerator2 = ((CutsceneTrack)(actorAnimEditTrack)).clips.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0143:
												num = 0;
												while (true)
												{
													switch (num)
													{
													case 0:
														if (!enumerator2.MoveNext())
														{
															goto end_IL_0121;
														}
														num = 1;
														continue;
													case 2:
													{
														AnimationClip additiveAnimClip = ((ActorAnimEditClip)(actorAnimEditClip)).GetAdditiveAnimationClip();
														cinemaPerformConfigMeta.additiveAnimClip = additiveAnimClip;
														break;
													}
													default:
														actorAnimEditClip = enumerator2.Current as ActorAnimEditClip;
														if ((object)actorAnimEditClip != null)
														{
															num = 2;
															continue;
														}
														break;
													}
													goto IL_0143;
													continue;
													end_IL_0121:
													break;
												}
												break;
											}
										}
										finally
										{
											switch (0)
											{
											default:
												((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
										break;
									}
									}
									break;
									IL_00dc:
									num = 1;
								}
								continue;
							}
							break;
						}
					}
					switch (0)
					{
					}
					cinemaPerformConfigMeta.transABBlendType = (BlendType)(0);
					cinemaPerformConfigMeta.transABFullTime = 1913848805;
					cinemaPerformConfigMeta.startCutTime = beginTimeOffset;
					cinemaPerformConfigMeta.endCutTime = ((AnimationClip)(animationClip)).length - -1114971619;
					cinemaPerformConfigMeta.loop = (byte)(0) != 0;
					((CharacterPerformMaster)(cinemaStoryMaster)).CinemaLevelTransAnim((CinemaPerformConfigMeta)(cinemaPerformConfigMeta));
					_reverse = (byte)(1) != 0;
					return;
				}
				}
			}
		}

		protected override void OnUpdate(float time)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((Slate.ActionClip)(this)).OnUpdate((time));
					if ((UnityEngine.Object)(cinemaStoryMaster) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((CharacterPerformMaster)(cinemaStoryMaster)).SetCinemaLevelAnimTime((time + beginTimeOffset), (((byte)(1))) != 0, ((_reverse ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}

		protected override void OnExit()
		{
						goto __obf_state_546_default;
			__obf_state_546_3:
				if (!_willBlendOutNextCutscene)
				{
					goto __obf_state_546_2;
				}
				goto IL_0030;
			__obf_state_546_2:
				((CharacterPerformMaster)(cinemaStoryMaster)).Stop();
				goto IL_0030;
			__obf_state_546_default:
				if (((Slate.ActionClip)(this)).isValid)
				{
					goto __obf_state_546_3;
				}
				goto IL_0030;
			__obf_state_546_0:
				{
					((CharacterPlayAnimationClip)(this)).HideTargetObject();
					((Slate.ActionClip)(this)).OnExit();
					return;
				}
			IL_0030:
				goto __obf_state_546_0;


		}

		protected override void OnReverse()
		{
			int num = 5;
			CharacterActorGroup characterActorGroup = default;
			CharacterPerformMaster characterPerformMaster = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((GameObject)(((CharacterPlayAnimationClip)(this)).targetGameObject)).Active((((byte)(0))) != 0);
					goto IL_00af;
				case 3:
					if (((Slate.ActionClip)(this)).parent != null)
					{
						num = 6;
						break;
					}
					goto IL_00a4;
				default:
					if (((Slate.ActionClip)(this)).isValid)
					{
						num = 10;
						break;
					}
					goto case 9;
				case 8:
					if (characterActorGroup.AutoInactiveOnRelease)
					{
						goto IL_00a4;
					}
					goto IL_00af;
				case 10:
					if (!_willBlendOutNextCutscene)
					{
						num = 2;
						break;
					}
					goto case 9;
				case 2:
				{
					CharacterPerformMaster characterPerformMaster2 = cinemaStoryMaster;
					if ((object)characterPerformMaster2 == null)
					{
						characterPerformMaster = characterPerformMaster2;
						num = 9;
					}
					else
					{
						characterPerformMaster = characterPerformMaster2;
						num = 0;
					}
					break;
				}
				case 7:
					if ((UnityEngine.Object)(((CharacterPlayAnimationClip)(this)).targetGameObject) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_00af;
				case 6:
					characterActorGroup = ((Slate.IDirectable)(((Slate.ActionClip)(this)).parent)).parent as CharacterActorGroup;
					if ((object)characterActorGroup != null)
					{
						num = 8;
						break;
					}
					goto IL_00a4;
				case 9:
					num = 7;
					break;
				case 0:
					((CharacterPerformMaster)(characterPerformMaster)).Stop();
					goto case 9;
				case 1:
					{
						((Slate.ActionClip)(this)).OnReverse();
						return;
					}
					IL_00af:
					num = 1;
					break;
					IL_00a4:
					num = 4;
					break;
				}
			}
		}

		public override void OnPause()
		{
			((Slate.ActionClip)(this)).OnPause();
		}

		public override void OnResume()
		{
			ActorAnimEditTrack actorAnimEditTrack = default;
			ActorAnimEditClip actorAnimEditClip = default;
			Cutscene cutscene = default;
			while (true)
			{
				switch (num)
				{
				default:
					((CharacterPlayAnimationClip)(this)).InitAnimationClip();
					if (!(UnityEngine.Object)(animationClip) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0075;
				case 5:
					_ = ResumeBlendInTime;
					goto IL_0051;
				case 1:
					((CharacterPlayAnimationClip)(this)).ShowTargetObject();
					if (ResumeBlendInTime >= 1913848805)
					{
						num = 5;
						break;
					}
					goto IL_0051;
				case 4:
					if (!(UnityEngine.Object)(cinemaStoryMaster) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0075;
				case 2:
					((Slate.ActionClip)(this)).OnResume();
					return;
				case 0:
					{
						CinemaPerformConfigMeta cinemaPerformConfigMeta = new CinemaPerformConfigMeta();
						cinemaPerformConfigMeta.animationClip = animationClip;
						using (IEnumerator<IDirectable> enumerator = ((Slate.IDirectable)(((Slate.IDirectable)(((Slate.ActionClip)(this)).parent)).parent)).children.GetEnumerator())
						{
							while (true)
							{
								switch (0)
								{
								default:
									if (!enumerator.MoveNext())
									{
										break;
									}
									num = 0;
									while (true)
									{
										switch (num)
										{
										default:
											actorAnimEditTrack = enumerator.Current as ActorAnimEditTrack;
											if ((object)actorAnimEditTrack != null)
											{
												goto IL_0124;
											}
											break;
										case 1:
										{
											List<ActionClip>.Enumerator enumerator2 = ((CutsceneTrack)(actorAnimEditTrack)).clips.GetEnumerator();
											try
											{
												while (true)
												{
													IL_017c:
													num = 2;
													while (true)
													{
														switch (num)
														{
														case 2:
															if (enumerator2.MoveNext())
															{
																num = 0;
																continue;
															}
															goto end_IL_015c;
														case 1:
														{
															AnimationClip additiveAnimClip = ((ActorAnimEditClip)(actorAnimEditClip)).GetAdditiveAnimationClip();
															cinemaPerformConfigMeta.additiveAnimClip = additiveAnimClip;
															break;
														}
														default:
															actorAnimEditClip = enumerator2.Current as ActorAnimEditClip;
															if ((object)actorAnimEditClip != null)
															{
																num = 1;
																continue;
															}
															break;
														}
														goto IL_017c;
														continue;
														end_IL_015c:
														break;
													}
													break;
												}
											}
											finally
											{
												switch (0)
												{
												default:
													((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
													break;
												}
											}
											break;
										}
										}
										break;
										IL_0124:
										num = 1;
									}
									continue;
								}
								break;
							}
						}
						num = 0;
												goto __obf_state_547_3;
						__obf_state_547_3:
							if (((CharacterPerformGraph)(cinemaStoryMaster.animSystem)).CinemaLevelGraphIsValid())
							{
								goto __obf_state_547_2;
							}
							goto IL_02f3;
						__obf_state_547_5:
							((CharacterPerformMaster)(cinemaStoryMaster)).Stop();
							goto IL_03f6;
						__obf_state_547_4:
							((CharacterPerformMaster)(cinemaStoryMaster)).SetCinemaLevelAnimTime((((Cutscene)(cutscene)).currentTime - ((Slate.ActionClip)(this)).startTime), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, ((_reverse ? ((byte)1) : ((byte)0))) != 0);
							goto IL_02f3;
						__obf_state_547_2:
							if (((CharacterPlayAnimationClip)(this)).SimulateAnimationFromTimeLinePointer)
							{
								goto __obf_state_547_5;
							}
							goto IL_03f6;
						__obf_state_547_default:
							cinemaPerformConfigMeta.transABBlendType = (BlendType)(0);
							cinemaPerformConfigMeta.transABFullTime = 1913848805;
							cinemaPerformConfigMeta.startCutTime = beginTimeOffset;
							cinemaPerformConfigMeta.endCutTime = ExprUtility.Subtract((((AnimationClip)(animationClip)).length), (-1114971619));
							cinemaPerformConfigMeta.loop = (byte)(0) != 0;
							((CharacterPerformMaster)(cinemaStoryMaster)).CinemaLevelTransAnim((CinemaPerformConfigMeta)(cinemaPerformConfigMeta));
							_reverse = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
							if ((UnityEngine.Object)(cutscene))
							{
								goto __obf_state_547_6;
							}
							goto IL_02f3;
						__obf_state_547_6:
							if ((UnityEngine.Object)(cinemaStoryMaster) != (UnityEngine.Object)(null))
							{
								goto __obf_state_547_3;
							}
							goto IL_02f3;
						__obf_state_547_1:
							{
								((Slate.ActionClip)(this)).OnResume();
								return;
							}
						IL_03f6:
							goto __obf_state_547_4;
						IL_02f3:
							goto __obf_state_547_1;


					}
					IL_0051:
					num = 0;
					break;
					IL_0075:
					num = 2;
					break;
				}
			}
		}

		public void Init()
		{
						goto __obf_state_548_default;
			__obf_state_548_2:
				if (!string.IsNullOrEmpty(animationKey))
				{
					goto __obf_state_548_0;
				}
				goto IL_001e;
			__obf_state_548_0:
				animationClip = null;
				goto IL_001e;
			__obf_state_548_default:
				if ((UnityEngine.Object)(((CharacterPlayAnimationClip)(this)).targetGameObject) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_548_2;
			__obf_state_548_1:
				{
					((CharacterPlayAnimationClip)(this)).InitAnimationClip();
					((CharacterPlayAnimationClip)(this)).InitAnimator();
					return;
				}
			IL_001e:
				goto __obf_state_548_1;


		}

		public void InitAnimationClip()
		{
						goto __obf_state_549_default;
			__obf_state_549_default:
				if ((UnityEngine.Object)(animationClip) == (UnityEngine.Object)(null))
				{
					goto __obf_state_549_1;
				}
				goto IL_001e;
			__obf_state_549_1:
				if (!string.IsNullOrEmpty(animationKey))
				{
					goto __obf_state_549_3;
				}
				goto IL_001e;
			__obf_state_549_3:
				animationClip = DialogueUtil.GetPreloadedAsset<AnimationClip>((string)(animationKey));
				goto IL_001e;
			__obf_state_549_0:
				{
					((CharacterPlayAnimationClip)(this)).CacheAnimationClipLength();
					return;
				}
			IL_001e:
				goto __obf_state_549_0;


		}

		private void CacheAnimationClipLength()
		{
						goto __obf_state_550_default;
			__obf_state_550_default:
				if ((UnityEngine.Object)(animationClip) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_550_2;
			__obf_state_550_2:
				if (Mathf.Approximately((_animationClipLength), (((AnimationClip)(animationClip)).length)))
				{
					return;
				}
				goto __obf_state_550_0;
			__obf_state_550_0:
				_animationClipLength = ((AnimationClip)(animationClip)).length;
				return;


		}

		[AsyncStateMachine(typeof(<InitAnimationClipAsync>d__44))]
		private unsafe ETTask InitAnimationClipAsync()
		{
			<InitAnimationClipAsync>d__44 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CharacterPlayAnimationClip.<InitAnimationClipAsync>d__44*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public virtual void ShowTargetObject()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((CharacterPlayAnimationClip)(this)).targetGameObject) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((GameObject)(((CharacterPlayAnimationClip)(this)).targetGameObject)).Active((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
				num = 0;
			}
		}

		public virtual void HideTargetObject()
		{
			CharacterActorGroup characterActorGroup = default;
						goto __obf_state_551_default;
			__obf_state_551_default:
				if (_willBlendOutNextCutscene)
				{
					return;
				}
				goto __obf_state_551_1;
			__obf_state_551_0:
				((GameObject)(((CharacterPlayAnimationClip)(this)).targetGameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				return;
			__obf_state_551_4:
				if ((UnityEngine.Object)(((CharacterPlayAnimationClip)(this)).targetGameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_551_0;
				}
				return;
			__obf_state_551_1:
				if (((Slate.ActionClip)(this)).parent != null)
				{
					goto __obf_state_551_3;
				}
				goto IL_0084;
			__obf_state_551_3:
				characterActorGroup = ((Slate.IDirectable)(((Slate.ActionClip)(this)).parent)).parent as CharacterActorGroup;
				if ((object)characterActorGroup != null)
				{
					goto __obf_state_551_2;
				}
				goto IL_0084;
			__obf_state_551_2:
				{
					if (!characterActorGroup.AutoInactiveOnRelease)
					{
						return;
					}
					goto IL_0084;
				}
			IL_0084:
				goto __obf_state_551_4;


		}

		public void GetDependencies(List<string> lstRes)
		{
						goto __obf_state_552_default;
			__obf_state_552_1:
				if (!lstRes.Contains(animationKey))
				{
					goto __obf_state_552_2;
				}
				return;
			__obf_state_552_2:
				lstRes.Add(animationKey);
				return;
			__obf_state_552_default:
				if (!string.IsNullOrEmpty(animationKey))
				{
					goto __obf_state_552_1;
				}
				return;


		}

		public float GetAnimationClipLength()
		{
			Cutscene cutscene = default;
						goto __obf_state_553_default;
			__obf_state_553_default:
				((CharacterPlayAnimationClip)(this)).CacheAnimationClipLength();
				if (_animationClipLength < 1913848805)
				{
					return 1913848805;
				}
				goto __obf_state_553_0;
			__obf_state_553_0:
				cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
				if ((UnityEngine.Object)(cutscene))
				{
					goto __obf_state_553_2;
				}
				return 1913848805;
			__obf_state_553_2:
				{
					float num2 = ((Cutscene)(cutscene)).cutsceneDeltaTime;
					float num3 = _animationClipLength - ((Slate.ActionClip)(this)).blendOut;
					return (float)ExprUtility.Subtract(((double)Mathf.Max((0), (Mathf.RoundToInt((num3 / num2)))) * (double)num2), (-1502205032));
				}


		}

		public override AnimationClip GetAnimationClip()
		{
			return animationClip;
		}

		public void ResetClipLength()
		{
			((CharacterPlayAnimationClip)(this)).InitAnimationClip();
			_length = ((CharacterPlayAnimationClip)(this)).GetAnimationClipLength();
		}
	}
}
