namespace Slate.ActionClips
{
	[Name("(战斗内)播放角色动画")]
	public class CharacterPlayAnimationInBattleClip : ActorActionClip, ICutscenePreload, ICutscenePreloadLength
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <InitAnimator>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public CharacterPlayAnimationInBattleClip <>4__this;

			private void MoveNext()
			{
				switch (0)
				{
				}
				CharacterPlayAnimationInBattleClip characterPlayAnimationInBattleClip = <>4__this;
				try
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 5:
							if ((UnityEngine.Object)(characterPlayAnimationInBattleClip._animator) == (UnityEngine.Object)(null))
							{
								num = 10;
								continue;
							}
							goto IL_01e5;
						case 7:
							((Behaviour)(characterPlayAnimationInBattleClip._animator)).enabled = (((byte)(1))) != 0;
							goto IL_01f0;
						default:
							if ((UnityEngine.Object)(((Slate.ActionClip)(characterPlayAnimationInBattleClip)).actor) == (UnityEngine.Object)(null))
							{
								break;
							}
							num = 5;
							continue;
						case 10:
							characterPlayAnimationInBattleClip._animator = ((GameObject)(((Slate.ActionClip)(characterPlayAnimationInBattleClip)).actor)).GetComponent<Animator>();
							if ((UnityEngine.Object)(characterPlayAnimationInBattleClip._animator) == (UnityEngine.Object)(null))
							{
								num = 2;
								continue;
							}
							goto IL_01e5;
						case 2:
							characterPlayAnimationInBattleClip._animator = ((GameObject)(((Slate.ActionClip)(characterPlayAnimationInBattleClip)).actor)).AddComponent<Animator>();
							goto IL_01e5;
						case 11:
							Log.Error((string)("Can not add component to a generated prefab"));
							break;
						case 8:
							if ((UnityEngine.Object)(characterPlayAnimationInBattleClip.cinemaStoryMaster) == (UnityEngine.Object)(null))
							{
								num = 4;
								continue;
							}
							goto IL_005f;
						case 4:
							characterPlayAnimationInBattleClip.cinemaStoryMaster = ((GameObject)(((Slate.ActionClip)(characterPlayAnimationInBattleClip)).actor)).GetComponent<CharacterPerformMaster>();
							if ((UnityEngine.Object)(characterPlayAnimationInBattleClip.cinemaStoryMaster) == (UnityEngine.Object)(null))
							{
								num = 0;
								continue;
							}
							goto IL_005f;
						case 0:
							characterPlayAnimationInBattleClip.cinemaStoryMaster = ((GameObject)(((Slate.ActionClip)(characterPlayAnimationInBattleClip)).actor)).AddComponent<CharacterPerformMaster>();
							goto IL_005f;
						case 9:
							if ((UnityEngine.Object)(characterPlayAnimationInBattleClip._animator) != (UnityEngine.Object)(null))
							{
								num = 7;
								continue;
							}
							goto IL_01f0;
						case 6:
							num = ((UnityEngine.Object)(characterPlayAnimationInBattleClip.cinemaStoryMaster) == (UnityEngine.Object)(null) ? 11 : 3);
							continue;
						case 3:
							{
								((CharacterPerformMaster)(characterPlayAnimationInBattleClip.cinemaStoryMaster)).InitMasterAnimSys();
								break;
							}
							IL_01e5:
							num = 9;
							continue;
							IL_01f0:
							num = 8;
							continue;
							IL_005f:
							num = 6;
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
					Exception exception = ex;
					<>1__state = -2;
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
		private struct <PlayAnimationFirstFrame>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CharacterPlayAnimationInBattleClip <>4__this;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				CharacterPlayAnimationInBattleClip characterPlayAnimationInBattleClip = <>4__this;
				try
				{
					int num = 5;
					float num2 = default;
					float num3 = default;
					while (true)
					{
						float num4;
						switch (num)
						{
						case 2:
							((AnimationClip)(characterPlayAnimationInBattleClip.animationClip)).SampleAnimation((GameObject)(((GameObject)(((Slate.ActionClip)(characterPlayAnimationInBattleClip)).actor)).gameObject), (1913848805));
							goto end_IL_0027;
						case 6:
							((Behaviour)(characterPlayAnimationInBattleClip._animator)).enabled = (((byte)(1))) != 0;
							goto IL_00cf;
						case 7:
							num2 = num3;
							if ((UnityEngine.Object)(characterPlayAnimationInBattleClip.animationClip) != (UnityEngine.Object)(null))
							{
								num = 0;
								continue;
							}
							goto end_IL_0027;
						default:
							UnityEngine.Debug.Log(("PlayAnimationFirstFrame"));
							if ((UnityEngine.Object)(characterPlayAnimationInBattleClip._animator) != (UnityEngine.Object)(null))
							{
								num = 6;
								continue;
							}
							goto IL_00cf;
						case 4:
							num4 = ((!(characterPlayAnimationInBattleClip.EnterBlendInTime >= 1913848805)) ? 1913848805 : characterPlayAnimationInBattleClip.EnterBlendInTime);
							break;
						case 1:
							if ((UnityEngine.Object)(characterPlayAnimationInBattleClip.animationClip) != (UnityEngine.Object)(null))
							{
								num = 3;
								continue;
							}
							goto end_IL_0027;
						case 3:
							if ((UnityEngine.Object)(characterPlayAnimationInBattleClip.cinemaStoryMaster) != (UnityEngine.Object)(null))
							{
								num = 4;
								continue;
							}
							goto end_IL_0027;
						case 0:
							{
								if (num2 <= 1913848805)
								{
									num = 2;
									continue;
								}
								goto end_IL_0027;
							}
							IL_00cf:
							num = 1;
							continue;
						}
						num3 = num4;
						num = 7;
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

		public int animationClipConfigId;

		[ReadOnly]
		public string animationKey;

		private CAnimationPrefix cAnimationPrefix;

		[NonSerialized]
		public AnimationClip animationClip;

		public float EnterBlendInTime = 943836882;

		public BlendType BlendInCurveType = (BlendType)(1);

		public AnimationCurve BlendInCustomCurve;

		public float ResumeBlendInTime = 943836882;

		[HideInInspector]
		public GameObject targetGameObject;

		[HideInInspector]
		public Animator _animator;

		[HideInInspector]
		public CharacterPerformMaster cinemaStoryMaster;

		[SerializeField]
		private bool _willBlendOutNextCutscene;

		private bool _reverse;

		public float beginTimeOffset;

		[SerializeField]
		private float _length;

		public CAnimationPrefix animPrefixConf
		{
			get
			{
				int num = 1;
				CharacterActorGroup characterActorGroup = default;
				while (true)
				{
					switch (num)
					{
					default:
						characterActorGroup = ((Slate.IDirectable)(((Slate.ActionClip)(this)).parent)).parent as CharacterActorGroup;
						if ((object)characterActorGroup == null)
						{
							return null;
						}
						break;
					case 0:
						return ((TbAnimationPrefix)(((Tables)(CfgManager.tables)).TbAnimationPrefix)).GetOrDefault((characterActorGroup.CharacterID));
					}
					num = 0;
				}
			}
		}

		public override float length
		{
			get
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 1:
						return _length;
					case 5:
						if ((UnityEngine.Object)(animationClip) == (UnityEngine.Object)(null))
						{
							num = 6;
							break;
						}
						goto IL_0056;
					case 6:
						((CharacterPlayAnimationInBattleClip)(this)).InitAnimationClip();
						goto IL_0056;
					default:
						num = ((_length > 1913848805) ? 4 : 5);
						break;
					case 2:
						num = ((!(UnityEngine.Object)(animationClip) == (UnityEngine.Object)(null)) ? 0 : 1);
						break;
					case 4:
						return _length;
					case 0:
						{
							return ((CharacterPlayAnimationInBattleClip)(this)).GetAnimationClipLength();
						}
						IL_0056:
						num = 2;
						break;
					}
				}
			}
			set
			{
				_length = value;
			}
		}

		public float PreloadLength
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!(_length > 1913848805))
						{
							return 1913848805;
						}
						break;
					case 0:
						return _length;
					}
					num = 0;
				}
			}
		}

		public void GetDependencies(List<string> lstRes)
		{
						goto __obf_state_554_default;
			__obf_state_554_0:
				lstRes.Add(animationKey);
				return;
			__obf_state_554_2:
				if (!lstRes.Contains(animationKey))
				{
					goto __obf_state_554_0;
				}
				return;
			__obf_state_554_default:
				if (!string.IsNullOrEmpty(animationKey))
				{
					goto __obf_state_554_2;
				}
				return;


		}

		private CAnimation GetCfg()
		{
			return ((TbAnimation)(((Tables)(CfgManager.tables)).TbAnimation)).GetOrDefault((animationClipConfigId));
		}

		public void OnAnimtionClipConfigIdChanged()
		{
			animationKey = ((CAnimation)(((CharacterPlayAnimationInBattleClip)(this)).GetCfg())).GetAnimFinalKey((CAnimationPrefix)(((CharacterPlayAnimationInBattleClip)(this)).animPrefixConf));
			animationClip = null;
		}

		private IEnumerable AnimationConfig()
		{
			switch (0)
			{
			default:
			{
				List<ValueDropdownItem> list = new List<ValueDropdownItem>();
				List<CAnimation>.Enumerator enumerator = ((TbAnimation)(((Tables)(CfgManager.tables)).TbAnimation)).DataList.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return list;
							}
							break;
						}
						CAnimation current = enumerator.Current;
						string text = ZString.Format((string)("{0}-{1}"), (((CAnimation)(current)).AnimId), (string)(((CAnimation)(current)).AnimName));
						list.Add(new ValueDropdownItem(text, ((CAnimation)(current)).AnimId));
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

		protected override void OnRootEnabled()
		{
						goto __obf_state_555_default;
			__obf_state_555_2:
				targetGameObject = ((GameObject)(((Slate.ActionClip)(this)).actor)).gameObject;
				goto IL_0064;
			__obf_state_555_default:
				((Slate.ActionClip)(this)).OnRootEnabled();
				if ((UnityEngine.Object)(((Slate.ActionClip)(this)).actor) != (UnityEngine.Object)(null))
				{
					goto __obf_state_555_2;
				}
				goto IL_0064;
			__obf_state_555_1:
				{
					((CharacterPlayAnimationInBattleClip)(this)).InitAnimator();
					return;
				}
			IL_0064:
				goto __obf_state_555_1;


		}

		[AsyncStateMachine(typeof(<InitAnimator>d__27))]
		private void InitAnimator()
		{
			<InitAnimator>d__27 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		protected override void OnEnter()
		{
			int num = 2;
			ActorAnimEditTrack actorAnimEditTrack = default;
			ActorAnimEditClip actorAnimEditClip = default;
			CinemaPerformConfigMeta cinemaPerformConfigMeta4 = default;
			float transABFullTime = default;
			CinemaPerformConfigMeta cinemaPerformConfigMeta3 = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				default:
					((Slate.ActionClip)(this)).OnEnter();
					StoryDebug.Log((string)(((UnityEngine.Object)(((Slate.ActionClip)(this)).actor)).name + "CharacterPlayAnimationClip OnEnter"), (((byte)(0))) != 0);
					((CharacterPlayAnimationInBattleClip)(this)).ShowTargetObject();
					if ((UnityEngine.Object)(cinemaStoryMaster) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 1:
				{
					((CharacterPlayAnimationInBattleClip)(this)).PlayAnimationFirstFrame();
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
								num = 1;
								while (true)
								{
									switch (num)
									{
									default:
										actorAnimEditTrack = enumerator.Current as ActorAnimEditTrack;
										if ((object)actorAnimEditTrack != null)
										{
											goto IL_0114;
										}
										break;
									case 0:
									{
										List<ActionClip>.Enumerator enumerator2 = ((CutsceneTrack)(actorAnimEditTrack)).clips.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0199:
												num = 1;
												while (true)
												{
													switch (num)
													{
													case 1:
														if (enumerator2.MoveNext())
														{
															num = 0;
															continue;
														}
														goto end_IL_015a;
													default:
														actorAnimEditClip = enumerator2.Current as ActorAnimEditClip;
														if ((object)actorAnimEditClip != null)
														{
															num = 2;
															continue;
														}
														break;
													case 2:
													{
														AnimationClip additiveAnimClip = ((ActorAnimEditClip)(actorAnimEditClip)).GetAdditiveAnimationClip();
														cinemaPerformConfigMeta.additiveAnimClip = additiveAnimClip;
														break;
													}
													}
													goto IL_0199;
													continue;
													end_IL_015a:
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
									IL_0114:
									num = 0;
								}
								continue;
							}
							break;
						}
					}
					num = 0;
					while (true)
					{
						CinemaPerformConfigMeta cinemaPerformConfigMeta2;
						float num2;
						switch (num)
						{
						case 3:
							cinemaPerformConfigMeta4.transABFullTime = transABFullTime;
							cinemaPerformConfigMeta.startCutTime = beginTimeOffset;
							cinemaPerformConfigMeta.endCutTime = ((AnimationClip)(animationClip)).length - -1114971619;
							cinemaPerformConfigMeta.loop = (byte)(0) != 0;
							((CharacterPerformMaster)(cinemaStoryMaster)).CinemaLevelTransAnim((CinemaPerformConfigMeta)(cinemaPerformConfigMeta));
							_reverse = (byte)(0) != 0;
							return;
						case 1:
							cinemaPerformConfigMeta2 = cinemaPerformConfigMeta3;
							num2 = EnterBlendInTime;
							break;
						default:
							cinemaPerformConfigMeta.transABBlendType = BlendInCurveType;
							cinemaPerformConfigMeta.transABCustomCurve = BlendInCustomCurve;
							num3 = ((CharacterPlayAnimationInBattleClip)(this)).GetAnimationClipLength();
							if (!(num3 > EnterBlendInTime))
							{
								cinemaPerformConfigMeta3 = cinemaPerformConfigMeta;
								num = 2;
							}
							else
							{
								cinemaPerformConfigMeta3 = cinemaPerformConfigMeta;
								num = 1;
							}
							continue;
						case 2:
							cinemaPerformConfigMeta2 = cinemaPerformConfigMeta3;
							num2 = num3;
							break;
						}
						transABFullTime = num2;
						cinemaPerformConfigMeta4 = cinemaPerformConfigMeta2;
						num = 3;
					}
				}
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayAnimationFirstFrame>d__29))]
		public unsafe virtual ETTask PlayAnimationFirstFrame()
		{
			<PlayAnimationFirstFrame>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CharacterPlayAnimationInBattleClip.<PlayAnimationFirstFrame>d__29*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnUpdate(float time)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CharacterPerformMaster)(cinemaStoryMaster)).SetCinemaLevelAnimTime((time + beginTimeOffset), (((byte)(1))) != 0, ((_reverse ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				((Slate.ActionClip)(this)).OnUpdate((time));
				if ((UnityEngine.Object)(cinemaStoryMaster) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void OnExit()
		{
						goto __obf_state_556_default;
			__obf_state_556_default:
				if (((Slate.ActionClip)(this)).isValid)
				{
					goto __obf_state_556_1;
				}
				goto IL_0035;
			__obf_state_556_1:
				if (!_willBlendOutNextCutscene)
				{
					goto __obf_state_556_3;
				}
				goto IL_0035;
			__obf_state_556_3:
				((CharacterPerformMaster)(cinemaStoryMaster)).Stop();
				goto IL_0035;
			__obf_state_556_0:
				{
					((CharacterPlayAnimationInBattleClip)(this)).HideTargetObject();
					((Slate.ActionClip)(this)).OnExit();
					return;
				}
			IL_0035:
				goto __obf_state_556_0;


		}

		public virtual void ShowTargetObject()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((GameObject)(targetGameObject)).Active((((byte)(1))) != 0);
					return;
				}
				if ((UnityEngine.Object)(targetGameObject) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public virtual void HideTargetObject()
		{
			CharacterActorGroup characterActorGroup = default;
						goto __obf_state_557_default;
			__obf_state_557_0:
				if (!characterActorGroup.AutoInactiveOnRelease)
				{
					return;
				}
				goto IL_0098;
			__obf_state_557_default:
				if (_willBlendOutNextCutscene)
				{
					return;
				}
				goto __obf_state_557_5;
			__obf_state_557_4:
				((GameObject)(targetGameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				return;
			__obf_state_557_5:
				if (((Slate.ActionClip)(this)).parent != null)
				{
					goto __obf_state_557_1;
				}
				goto IL_0098;
			__obf_state_557_3:
				if ((UnityEngine.Object)(targetGameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_557_4;
				}
				return;
			__obf_state_557_1:
				{
					characterActorGroup = ((Slate.IDirectable)(((Slate.ActionClip)(this)).parent)).parent as CharacterActorGroup;
					if ((object)characterActorGroup != null)
					{
						goto __obf_state_557_0;
					}
					goto IL_0098;
				}
			IL_0098:
				goto __obf_state_557_3;


		}

		public float GetAnimationClipLength()
		{
			int num = 1;
			Cutscene cutscene = default;
			while (true)
			{
				switch (num)
				{
				default:
					cutscene = ((Slate.ActionClip)(this)).root as Cutscene;
					if (!(UnityEngine.Object)(cutscene))
					{
						return 1913848805;
					}
					break;
				case 0:
				{
					float num2 = ((Cutscene)(cutscene)).cutsceneDeltaTime;
					return (float)Mathf.CeilToInt((Mathf.Round(((((AnimationClip)(animationClip)).length - ((Slate.ActionClip)(this)).blendOut) / num2)) * num2 / num2)) * num2 - 240918158;
				}
				}
				num = 0;
			}
		}

		public void InitAnimationClip()
		{
						goto __obf_state_558_default;
			__obf_state_558_0:
				{
					float num2 = Time.realtimeSinceStartup;
					animationClip = ResManager.Load<AnimationClip>((string)(animationKey));
					Log.Info((string)(ZString.Format((string)("InitAnimationClip [{0}]End. Cost:{1}s"), (string)(animationKey), (Time.realtimeSinceStartup - num2))));
					return;
				}
			__obf_state_558_1:
				if (!string.IsNullOrEmpty(animationKey))
				{
					goto __obf_state_558_0;
				}
				return;
			__obf_state_558_default:
				if ((UnityEngine.Object)(animationClip) == (UnityEngine.Object)(null))
				{
					goto __obf_state_558_1;
				}
				return;


		}
	}
}
