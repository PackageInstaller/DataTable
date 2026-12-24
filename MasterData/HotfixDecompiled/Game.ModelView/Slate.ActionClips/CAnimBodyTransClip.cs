namespace Slate.ActionClips
{
	[Name("肢体动作配置")]
	[Attachable(new System.Type[] { typeof(CAnimBodyTransTrack) })]
	[Category("C类编辑器")]
	public class CAnimBodyTransClip : BaseDialogueActorActionClip<CAnimBodyTransParams>, ICutscenePreload, ICutscenePreloadBlendShape, IPrepareAbleClip, ICutscenePreloadLength
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorBreathAssetsTable, bool> <>9__20_0;

			public static Func<CEditorBreathAssetsTable, bool> <>9__20_2;

			public static Func<CEditorBodyAssetsTable, bool> <>9__20_1;

			internal bool <OnCreate>b__20_0(CEditorBreathAssetsTable x)
			{
				return ((CEditorBreathAssetsTable)(x)).IsReady;
			}

			internal bool <OnCreate>b__20_2(CEditorBreathAssetsTable x)
			{
				return ((CEditorBreathAssetsTable)(x)).ID == 7903;
			}

			internal bool <OnCreate>b__20_1(CEditorBodyAssetsTable x)
			{
				return ((CEditorBodyAssetsTable)(x)).IsReady;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <AutoHandheldObjectLoader>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public CAnimBodyTransClip <>4__this;

			public bool canLoad;

			public int animKey;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CAnimBodyTransClip cAnimBodyTransClip = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 22);
					HandHoldState handHoldState = default;
					HandHoldState handHoldState3 = default;
					HandheldManage handheldManage = default;
					GameObject gameObject = default;
					ETTask awaiter = default;
					List<int> list = default;
					int num3 = default;
					CEditorBodyHandheldMapping cEditorBodyHandheldMapping = default;
					AnimationClip animationClip = default;
					HandHoldState handHoldState4 = default;
					float holdObjectAnimStaticBlendTime = default;
					CEditorHandheldTable cEditorHandheldTable = default;
					while (true)
					{
						HandHoldState handHoldState2;
						float num4;
						switch (num2)
						{
						case 13:
						{
							handHoldState.overwriteRightHand = ((CEditorHandheldTable)(cEditorHandheldTable)).OverwriteRightHand;
							handHoldState.overwriteLeftHand = ((CEditorHandheldTable)(cEditorHandheldTable)).OverwriteLeftHand;
							handHoldState.playingMode = ((BaseDialogueActorActionClip<CAnimBodyTransParams>)(cAnimBodyTransClip)).GetCfg().playingMode;
							handHoldState.startTime = ((BaseDialogueActorActionClip<CAnimBodyTransParams>)(cAnimBodyTransClip)).GetCfg().animStartTime;
							handHoldState.loopStartTime = ((BaseDialogueActorActionClip<CAnimBodyTransParams>)(cAnimBodyTransClip)).GetCfg().startThenLoopMidTime;
							handHoldState.endTime = ((BaseDialogueActorActionClip<CAnimBodyTransParams>)(cAnimBodyTransClip)).GetCfg().animEndTime;
							handHoldState.holdObjectAnimBlendToNext = (byte)(1) != 0;
							handHoldState.holdObjectAnimBlendTime = ((BaseDialogueActorActionClip<CAnimBodyTransParams>)(cAnimBodyTransClip)).GetCfg().blendInDuration;
							handHoldState.holdObjectAnimBlendType = ((BaseDialogueActorActionClip<CAnimBodyTransParams>)(cAnimBodyTransClip)).GetCfg().blendInType;
							handHoldState.holdObjectAnimBlendCurve = ((BaseDialogueActorActionClip<CAnimBodyTransParams>)(cAnimBodyTransClip)).GetCfg().blendInCustomCurve;
							bool flag = ((BaseDialogueActorActionClip<CAnimBodyTransParams>)(cAnimBodyTransClip)).GetCfg().breathAdditiveMode == (BreathAdditiveMode)(0);
							HandHoldState handHoldState5 = handHoldState;
							if (!flag)
							{
								handHoldState3 = handHoldState5;
								num2 = 26;
							}
							else
							{
								handHoldState3 = handHoldState5;
								num2 = 25;
							}
							continue;
						}
						case 9:
							handHoldState.useHoldObjectAnim = (byte)(0) != 0;
							handHoldState.holdObjectAnim = null;
							goto IL_0859;
						case 30:
							((HandheldManage)(handheldManage)).ClearAllBodyRelevanceHandHold();
							goto end_IL_0037;
						case 20:
							if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
							{
								goto IL_0566;
							}
							num2 = 24;
							continue;
						case 14:
							handHoldState.useHandAnim = (UnityEngine.Object)(handHoldState.handAnim) != (UnityEngine.Object)(null);
							if (!string.IsNullOrEmpty(((CEditorHandheldTable)(cEditorHandheldTable)).GameObjectAnimName))
							{
								num2 = 6;
								continue;
							}
							goto IL_0228;
						case 12:
							if (!((CEditorHandheldTable)(cEditorHandheldTable)).OverwriteRightHand)
							{
								num2 = 29;
								continue;
							}
							goto IL_0234;
						case 8:
							handHoldState.useHoldObjectAnim = (byte)(0) != 0;
							handHoldState.holdObjectAnim = null;
							goto IL_0859;
						case 3:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03b7;
						case 29:
							if (((CEditorHandheldTable)(cEditorHandheldTable)).OverwriteLeftHand)
							{
								goto IL_0234;
							}
							goto IL_057e;
						case 21:
							if (list[num3] > 0)
							{
								num2 = 1;
								continue;
							}
							goto IL_01f4;
						case 24:
							handHoldState = new HandHoldState
							{
								useHoldObject = ((byte)(1) != 0),
								objectID = ((CEditorHandheldTable)(cEditorHandheldTable)).GameObjectName,
								holdObject = gameObject
							};
							if (!string.IsNullOrEmpty(((CEditorHandheldTable)(cEditorHandheldTable)).OverwriteAnimName))
							{
								num2 = 23;
								continue;
							}
							goto IL_057e;
						case 7:
							list = new List<int>
							{
								((CEditorBodyHandheldMapping)(cEditorBodyHandheldMapping)).HandheldID1,
								((CEditorBodyHandheldMapping)(cEditorBodyHandheldMapping)).HandheldID2,
								((CEditorBodyHandheldMapping)(cEditorBodyHandheldMapping)).HandheldID3,
								((CEditorBodyHandheldMapping)(cEditorBodyHandheldMapping)).HandheldID4,
								((CEditorBodyHandheldMapping)(cEditorBodyHandheldMapping)).HandheldID5
							};
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_02c1;
						case 17:
							((ETTask)(awaiter)).GetResult();
							handheldManage = ((GameObject)(cAnimBodyTransClip.performer)).GetComponent<HandheldManage>();
							if (!(UnityEngine.Object)(handheldManage) == (UnityEngine.Object)(null))
							{
								num2 = 28;
								continue;
							}
							goto end_IL_0037;
						case 19:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 4:
							if (num3 >= list.Count)
							{
								goto end_IL_0037;
							}
							num2 = 21;
							continue;
						case 25:
							handHoldState2 = handHoldState3;
							num4 = ((BaseDialogueActorActionClip<CAnimBodyTransParams>)(cAnimBodyTransClip)).GetCfg().staticBlendInDuration;
							break;
						case 6:
							if (((CEditorHandheldTable)(cEditorHandheldTable)).GameObjectAnimName.ToLower() == "null")
							{
								goto IL_0228;
							}
							num2 = 2;
							continue;
						case 10:
							num2 = ((canLoad && cEditorBodyHandheldMapping != null) ? 7 : 30);
							continue;
						default:
							awaiter = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 19;
								continue;
							}
							goto IL_03b7;
						case 27:
							handHoldState.useHoldObjectAnim = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							handHoldState.holdObjectAnim = animationClip;
							goto IL_0859;
						case 11:
							handHoldState.handAnim = DialogueUtil.GetPreloadedAsset<AnimationClip>((string)(((CEditorHandheldTable)(cEditorHandheldTable)).OverwriteAnimName));
							goto IL_078a;
						case 0:
							handHoldState4.holdObjectAnimStaticBlendTime = holdObjectAnimStaticBlendTime;
							handHoldState.holdObjectAnimStaticBlendType = ((BaseDialogueActorActionClip<CAnimBodyTransParams>)(cAnimBodyTransClip)).GetCfg().staticBlendInType;
							handHoldState.holdObjectAnimStaticBlendCurve = ((BaseDialogueActorActionClip<CAnimBodyTransParams>)(cAnimBodyTransClip)).GetCfg().staticBlendInCustomCurve;
							handHoldState.refBoneName = ((CEditorHandheldTable)(cEditorHandheldTable)).HangingBoneName;
							handHoldState.positionOffset = new Vector3(((CEditorHandheldTable)(cEditorHandheldTable)).PositionOffsetX, ((CEditorHandheldTable)(cEditorHandheldTable)).PositionOffsetY, ((CEditorHandheldTable)(cEditorHandheldTable)).PositionOffsetZ);
							handHoldState.rotateOffset = new Vector3(((CEditorHandheldTable)(cEditorHandheldTable)).RotateOffsetX, ((CEditorHandheldTable)(cEditorHandheldTable)).RotateOffsetY, ((CEditorHandheldTable)(cEditorHandheldTable)).RotateOffsetZ);
							handHoldState.localscale = new Vector3(((CEditorHandheldTable)(cEditorHandheldTable)).ScaleX, ((CEditorHandheldTable)(cEditorHandheldTable)).ScaleY, ((CEditorHandheldTable)(cEditorHandheldTable)).ScaleZ);
							((HandheldManage)(handheldManage)).BodyRelevanceSetHandHoldState((num3), (HandHoldState)(handHoldState));
							goto IL_01f4;
						case 2:
							animationClip = DialogueUtil.GetPreloadedAsset<AnimationClip>((string)(((CEditorHandheldTable)(cEditorHandheldTable)).GameObjectAnimName));
							num2 = ((!(UnityEngine.Object)(animationClip) == (UnityEngine.Object)(null)) ? 27 : 8);
							continue;
						case 16:
							((HandheldManage)(handheldManage)).BodyRelevanceClearHandHoldState((num3));
							goto IL_01f4;
						case 1:
							cEditorHandheldTable = null;
							gameObject = null;
							cEditorHandheldTable = ((TbCEditorHandheldTable)(((Tables)(CfgManager.tables)).TbCEditorHandheldTable)).GetOrDefault((list[num3]));
							if (cEditorHandheldTable != null)
							{
								num2 = 18;
								continue;
							}
							goto IL_0200;
						case 26:
							handHoldState2 = handHoldState3;
							num4 = 1913848805;
							break;
						case 28:
							cEditorBodyHandheldMapping = null;
							if (canLoad)
							{
								num2 = 15;
								continue;
							}
							goto IL_021c;
						case 15:
							cEditorBodyHandheldMapping = ((TbCEditorBodyHandheldMapping)(((Tables)(CfgManager.tables)).TbCEditorBodyHandheldMapping)).GetOrDefault((animKey));
							goto IL_021c;
						case 31:
							handHoldState.handAnim = null;
							goto IL_078a;
						case 23:
							if (!(((CEditorHandheldTable)(cEditorHandheldTable)).OverwriteAnimName.ToLower() == "null"))
							{
								num2 = 12;
								continue;
							}
							goto IL_057e;
						case 5:
							num3 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_02c1;
						case 18:
							{
								gameObject = DialogueUtil.GetPreloadedAsset<GameObject>((string)(((CEditorHandheldTable)(cEditorHandheldTable)).GameObjectName));
								goto IL_0200;
							}
							IL_057e:
							num2 = 31;
							continue;
							IL_021c:
							num2 = 10;
							continue;
							IL_0200:
							if (cEditorHandheldTable != null)
							{
								num2 = 20;
								continue;
							}
							goto IL_0566;
							IL_03b7:
							num2 = 17;
							continue;
							IL_078a:
							num2 = 14;
							continue;
							IL_0859:
							num2 = 13;
							continue;
							IL_0234:
							num2 = 11;
							continue;
							IL_0228:
							num2 = 9;
							continue;
							IL_0566:
							num2 = 16;
							continue;
							IL_02c1:
							num2 = 4;
							continue;
							IL_01f4:
							num2 = 5;
							continue;
						}
						holdObjectAnimStaticBlendTime = num4;
						handHoldState4 = handHoldState2;
						num2 = 0;
						continue;
						end_IL_0037:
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
		private struct <OnEnterAsync>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CAnimBodyTransClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CAnimBodyTransClip cAnimBodyTransClip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 8 : 1);
					IDirectable directable3 = default;
					ETTask eTTask = default;
					GameObject gameObject = default;
					BodyPerformConfig bodyPerformConfig = default;
					CAnimBodyTransParams cAnimBodyTransParams = default;
					IDirectable directable2 = default;
					object obj2 = default;
					CharacterPerformMaster characterPerformMaster = default;
					ActorAnimEditTrack actorAnimEditTrack = default;
					ActorAnimEditClip actorAnimEditClip = default;
					PerformConfigMeta performConfigMeta2 = default;
					PerformConfigMeta performConfigMeta3 = default;
					int mirror = default;
					int num6 = default;
					Action<int, bool> action3 = default;
					BodyPerformConfig bodyPerformConfig4 = default;
					CharacterPerformMaster characterPerformMaster4 = default;
					CharacterPerformMaster characterPerformMaster2 = default;
					BodyPerformConfig bodyPerformConfig2 = default;
					Action<int, bool> action = default;
					int num3 = default;
					int num4 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 12:
							obj = ((Slate.IDirectable)(directable3)).children;
							goto IL_032e;
						case 15:
						{
							((ETTask)(eTTask)).GetResult();
							cAnimBodyTransClip.performer = ((Slate.ActionClip)(cAnimBodyTransClip)).GetActor();
							GameObject performer = cAnimBodyTransClip.performer;
							if ((object)performer == null)
							{
								gameObject = performer;
								num2 = 13;
							}
							else
							{
								gameObject = performer;
								num2 = 0;
							}
							continue;
						}
						case 5:
							obj = null;
							goto IL_032e;
						case 7:
						{
							bodyPerformConfig = new BodyPerformConfig
							{
								bodyPerformConfig = 
								{
									animationClip = ((CAnimBodyTransParams)(cAnimBodyTransParams)).GetPreloadedClip()
								}
							};
							IDirectable directable = ((Slate.ActionClip)(cAnimBodyTransClip)).parent;
							if (directable == null)
							{
								directable2 = directable;
								num2 = 9;
							}
							else
							{
								directable2 = directable;
								num2 = 16;
							}
							continue;
						}
						case 9:
							obj = null;
							goto IL_032e;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0191;
						case 16:
						{
							IDirectable directable4 = ((Slate.IDirectable)(directable2)).parent;
							if (directable4 == null)
							{
								directable3 = directable4;
								num2 = 5;
							}
							else
							{
								directable3 = directable4;
								num2 = 12;
							}
							continue;
						}
						case 0:
							((GameObject)(gameObject)).Active((((byte)(1))) != 0);
							goto case 13;
						case 11:
							if (obj2 != null)
							{
								num2 = 10;
								continue;
							}
							break;
						case 13:
							num2 = 14;
							continue;
						case 2:
							if ((UnityEngine.Object)(cAnimBodyTransClip.performer) != (UnityEngine.Object)(null))
							{
								num2 = 7;
								continue;
							}
							goto end_IL_0037;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 14:
							cAnimBodyTransParams = ((BaseDialogueActorActionClip<CAnimBodyTransParams>)(cAnimBodyTransClip)).GetCfg();
							if (cAnimBodyTransParams.animClipKey >= 0)
							{
								num2 = 3;
								continue;
							}
							goto end_IL_0037;
						case 3:
							characterPerformMaster = ((GameObject)(cAnimBodyTransClip.performer)).GetComponent<CharacterPerformMaster>();
							FaceClipPreloadUtil.EnsureFaceShapesLoadedSync((ICutscenePreloadBlendShape)(cAnimBodyTransClip));
							if ((UnityEngine.Object)(characterPerformMaster) != (UnityEngine.Object)(null))
							{
								num2 = 2;
								continue;
							}
							goto end_IL_0037;
						default:
							if (cAnimBodyTransClip._entered)
							{
								goto end_IL_0037;
							}
							num2 = 4;
							continue;
						case 4:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0191;
						case 10:
							{
								IEnumerator<IDirectable> enumerator = ((Slate.IDirectable)(((Slate.IDirectable)(((Slate.ActionClip)(cAnimBodyTransClip)).parent)).parent)).children.GetEnumerator();
								try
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
											num2 = 1;
											while (true)
											{
												switch (num2)
												{
												default:
													actorAnimEditTrack = enumerator.Current as ActorAnimEditTrack;
													if ((object)actorAnimEditTrack != null)
													{
														goto IL_037c;
													}
													break;
												case 0:
												{
													List<ActionClip>.Enumerator enumerator2 = ((CutsceneTrack)(actorAnimEditTrack)).clips.GetEnumerator();
													try
													{
														while (true)
														{
															IL_042c:
															num2 = 0;
															while (true)
															{
																switch (num2)
																{
																case 2:
																{
																	AnimationClip additiveAnimClip = ((ActorAnimEditClip)(actorAnimEditClip)).GetAdditiveAnimationClip();
																	bodyPerformConfig.bodyPerformConfig.additiveAnimClip = additiveAnimClip;
																	break;
																}
																default:
																	actorAnimEditClip = enumerator2.Current as ActorAnimEditClip;
																	if ((object)actorAnimEditClip != null)
																	{
																		num2 = 2;
																		continue;
																	}
																	break;
																case 0:
																	if (enumerator2.MoveNext())
																	{
																		num2 = 1;
																		continue;
																	}
																	goto end_IL_03c6;
																}
																goto IL_042c;
																continue;
																end_IL_03c6:
																break;
															}
															break;
														}
													}
													finally
													{
														num2 = 1;
														while (true)
														{
															switch (num2)
															{
															default:
																if (num < 0)
																{
																	goto IL_0477;
																}
																break;
															case 0:
																((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
																break;
															}
															break;
															IL_0477:
															num2 = 0;
														}
													}
													break;
												}
												}
												break;
												IL_037c:
												num2 = 0;
											}
											continue;
										}
										break;
									}
								}
								finally
								{
									switch (0)
									{
									default:
										if (num < 0)
										{
											enumerator?.Dispose();
										}
										break;
									}
								}
								break;
							}
							IL_0191:
							num2 = 15;
							continue;
							IL_032e:
							obj2 = obj;
							num2 = 11;
							continue;
						}
						num2 = 5;
						while (true)
						{
							PerformConfigMeta performConfigMeta;
							int num8;
							CharacterPerformMaster characterPerformMaster3;
							BodyPerformConfig bodyPerformConfig3;
							Action<int, bool> action2;
							int num5;
							int num7;
							switch (num2)
							{
							case 3:
								performConfigMeta = performConfigMeta2;
								num8 = 0;
								goto IL_0734;
							default:
							{
								bodyPerformConfig.bodyPerformConfig.startCutTime = cAnimBodyTransParams.animStartTime;
								bodyPerformConfig.bodyPerformConfig.startThenLoopMidTime = cAnimBodyTransParams.startThenLoopMidTime;
								bodyPerformConfig.bodyPerformConfig.endCutTime = cAnimBodyTransParams.animEndTime;
								bodyPerformConfig.bodyPerformConfig.playingMode = cAnimBodyTransParams.playingMode;
								bodyPerformConfig.bodyPerformConfig.transABBlendType = cAnimBodyTransParams.blendInType;
								bodyPerformConfig.bodyPerformConfig.transABFullTime = cAnimBodyTransParams.blendInDuration;
								bodyPerformConfig.bodyPerformConfig.transABCustomCurve = cAnimBodyTransParams.blendInCustomCurve;
								bodyPerformConfig.bodyPerformConfig.transStaticBlendType = cAnimBodyTransParams.staticBlendInType;
								bodyPerformConfig.bodyPerformConfig.transStaticFullTime = cAnimBodyTransParams.staticBlendInDuration;
								bodyPerformConfig.bodyPerformConfig.transStaticCustomCurve = cAnimBodyTransParams.staticBlendInCustomCurve;
								PerformConfigMeta bodyPerformConfig6 = bodyPerformConfig.bodyPerformConfig;
								if (!cAnimBodyTransParams.isFullCharacterAnim)
								{
									performConfigMeta2 = bodyPerformConfig6;
									num2 = 0;
								}
								else
								{
									performConfigMeta2 = bodyPerformConfig6;
									num2 = 3;
								}
								continue;
							}
							case 4:
							{
								performConfigMeta3.mirror = (byte)mirror != 0;
								bodyPerformConfig.bodyPerformConfig.weight = 1908845755;
								bodyPerformConfig.breathPerformConfig.breathClip = ((CAnimBodyTransParams)(cAnimBodyTransParams)).GetPreloadedBreathClip();
								bodyPerformConfig.breathPerformConfig.breathAvatarMask = cAnimBodyTransParams.breathAvatarMask;
								bodyPerformConfig.breathPerformConfig.breathWeight = cAnimBodyTransParams.breathStrength;
								bodyPerformConfig.breathPerformConfig.breathAdditiveMode = cAnimBodyTransParams.breathAdditiveMode;
								bodyPerformConfig.rootMotion = ((CAnimBodyTransParams)(cAnimBodyTransParams)).BuildRootMotionData();
								((CharacterPerformMaster)(characterPerformMaster)).useBodySwitchBlink = ((cAnimBodyTransParams.useBodySwitchBlink ? ((byte)1) : ((byte)0))) != 0;
								CharacterPerformMaster characterPerformMaster5 = characterPerformMaster;
								BodyPerformConfig bodyPerformConfig5 = bodyPerformConfig;
								Action<int, bool> action4 = cAnimBodyTransClip.AutoHandheldObjectLoader;
								int animClipKey = cAnimBodyTransParams.animClipKey;
								if (!cAnimBodyTransParams.isFullCharacterAnim)
								{
									num6 = animClipKey;
									action3 = action4;
									bodyPerformConfig4 = bodyPerformConfig5;
									characterPerformMaster4 = characterPerformMaster5;
									num2 = 1;
								}
								else
								{
									num6 = animClipKey;
									action3 = action4;
									bodyPerformConfig4 = bodyPerformConfig5;
									characterPerformMaster4 = characterPerformMaster5;
									num2 = 6;
								}
								continue;
							}
							case 1:
								characterPerformMaster3 = characterPerformMaster4;
								bodyPerformConfig3 = bodyPerformConfig4;
								action2 = action3;
								num5 = num6;
								num7 = 3;
								break;
							case 0:
								performConfigMeta = performConfigMeta2;
								num8 = (cAnimBodyTransParams.mirrorAnim ? 1 : 0);
								goto IL_0734;
							case 6:
								characterPerformMaster3 = characterPerformMaster4;
								bodyPerformConfig3 = bodyPerformConfig4;
								action2 = action3;
								num5 = num6;
								num7 = 2;
								break;
							case 2:
								{
									((CharacterPerformMaster)(characterPerformMaster2)).BodyTransAnim((BodyPerformConfig)(bodyPerformConfig2), (Action<int, bool>)(action), (num3), (MasterPlayMode)(num4), ((cAnimBodyTransParams.useBodyRelevantHandheldObject ? ((byte)1) : ((byte)0))) != 0, (((byte)(1))) != 0);
									cAnimBodyTransClip._entered = (byte)(1) != 0;
									goto end_IL_04f5;
								}
								IL_0734:
								mirror = num8;
								performConfigMeta3 = performConfigMeta;
								num2 = 4;
								continue;
							}
							num4 = num7;
							num3 = num5;
							action = action2;
							bodyPerformConfig2 = bodyPerformConfig3;
							characterPerformMaster2 = characterPerformMaster3;
							num2 = 2;
							continue;
							end_IL_04f5:
							break;
						}
						break;
						continue;
						end_IL_0037:
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <Prepare>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CAnimBodyTransClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CAnimBodyTransClip cAnimBodyTransClip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask)(((Slate.ActionClip)(cAnimBodyTransClip)).OnEnterAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0056;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0056;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0056:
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
					<>1__state = -2;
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

		private const int DefaultBreathAnimClipKey = 7903;

		private GameObject performer;

		public bool AllCfgPreload;

		[SerializeField]
		[HideInInspector]
		private float _length = 1657413863;

		private bool _entered;

		public int assetIndex { get; set; }

		public float PreloadLength => 1913848805;

		public override string info
		{
			get
			{
				int num = 1;
				CEditorBodyAssetsTable cEditorBodyAssetsTable = default;
				object obj = default;
				object obj2 = default;
				while (true)
				{
					switch (num)
					{
					case 6:
						if (!string.IsNullOrEmpty(((CEditorBodyAssetsTable)(cEditorBodyAssetsTable)).Detail))
						{
							num = 5;
							continue;
						}
						break;
					case 7:
						obj = ((!((BaseDialogueActorActionClip<CAnimBodyTransParams>)(this)).GetCfg().isFullCharacterAnim) ? "(C) " : "(B) ");
						num = 4;
						continue;
					default:
						num = ((!((BaseDialogueActorActionClip<CAnimBodyTransParams>)(this)).GetCfg().useAddressableID) ? 2 : 3);
						continue;
					case 5:
						obj2 = (((BaseDialogueActorActionClip<CAnimBodyTransParams>)(this)).GetCfg().isFullCharacterAnim ? "(B) " : "(C) ");
						num = 0;
						continue;
					case 0:
						return (string)obj2 + ((CEditorBodyAssetsTable)(cEditorBodyAssetsTable)).Detail;
					case 3:
						if (!string.IsNullOrEmpty(((BaseDialogueActorActionClip<CAnimBodyTransParams>)(this)).GetCfg().addressableID))
						{
							num = 7;
							continue;
						}
						break;
					case 2:
						cEditorBodyAssetsTable = ((TbCEditorBodyAssets)(((Tables)(CfgManager.tables)).TbCEditorBodyAssets)).GetOrDefault((((BaseDialogueActorActionClip<CAnimBodyTransParams>)(this)).GetCfg().animClipKey));
						if (cEditorBodyAssetsTable != null)
						{
							num = 6;
							continue;
						}
						break;
					case 4:
						return (string)obj + ((BaseDialogueActorActionClip<CAnimBodyTransParams>)(this)).GetCfg().addressableID;
					}
					break;
				}
				return "肢体动作配置";
			}
		}

		public override float length
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((BaseDialogueActorActionClip<CAnimBodyTransParams>)(this)).GetCfg().blendInDuration;
					case 1:
						return _length;
					}
					num = ((!(_length > ((BaseDialogueActorActionClip<CAnimBodyTransParams>)(this)).GetCfg().blendInDuration)) ? 0 : 1);
				}
			}
			set
			{
				_length = value;
			}
		}

		public override float blendIn
		{
			get
			{
				return ((BaseDialogueActorActionClip<CAnimBodyTransParams>)(this)).GetCfg().blendInDuration;
			}
			set
			{
			}
		}

		public float MatchAnimLength()
		{
			int num = 1;
			float num2 = default;
			AnimationClip animationClip = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Slate.ActionClip)(this)).length = (Mathf.Min((num2), (((AnimationClip)(animationClip)).length)));
					return ((Slate.ActionClip)(this)).length;
				}
				animationClip = ((CAnimBodyTransParams)(((BaseDialogueActorActionClip<CAnimBodyTransParams>)(this)).GetCfg())).GetPreloadedClip();
				num2 = ExprUtility.Subtract((((BaseDialogueActorActionClip<CAnimBodyTransParams>)(this)).GetCfg().animEndTime), (((BaseDialogueActorActionClip<CAnimBodyTransParams>)(this)).GetCfg().animStartTime));
				if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return 1913848805;
			}
		}

		protected override void OnCreate()
		{
			int num = 10;
			Func<CEditorBodyAssetsTable, bool> func2 = default;
			List<CEditorBodyAssetsTable> list3 = default;
			List<CEditorBreathAssetsTable> list2 = default;
			List<CEditorBreathAssetsTable> list = default;
			List<CEditorBreathAssetsTable> list8 = default;
			Func<CEditorBreathAssetsTable, bool> func6 = default;
			Func<CEditorBreathAssetsTable, bool> func = default;
			CAnimBodyTransParams cAnimBodyTransParams2 = default;
			CEditorBreathAssetsTable cEditorBreathAssetsTable = default;
			CAnimBodyTransParams cAnimBodyTransParams4 = default;
			CAnimBodyTransParams cAnimBodyTransParams5 = default;
			int breathAnimClipKey = default;
			List<CEditorBodyAssetsTable> list5 = default;
			while (true)
			{
				List<CEditorBodyAssetsTable> list4;
				Func<CEditorBodyAssetsTable, bool> func3;
				List<CEditorBreathAssetsTable> list6;
				Func<CEditorBreathAssetsTable, bool> func4;
				CAnimBodyTransParams cAnimBodyTransParams;
				int num2;
				List<CEditorBreathAssetsTable> list7;
				Func<CEditorBreathAssetsTable, bool> func5;
				switch (num)
				{
				case 0:
					list4 = ((TbCEditorBodyAssets)(((Tables)(CfgManager.tables)).TbCEditorBodyAssets)).DataList;
					func3 = <>c.<>9__20_1;
					if (func3 == null)
					{
						func2 = func3;
						list3 = list4;
						num = 4;
						break;
					}
					goto IL_02bf;
				case 1:
					list6 = list2;
					func4 = (<>c.<>9__20_2 = (CEditorBreathAssetsTable x) => ((CEditorBreathAssetsTable)(x)).ID == 7903);
					goto IL_0273;
				case 12:
					list = ((IEnumerable<CEditorBreathAssetsTable>)(((IEnumerable<CEditorBreathAssetsTable>)(list8)).Where((Func<CEditorBreathAssetsTable, bool>)(func6)))).ToList();
					if (list.Count > 0)
					{
						num = 5;
						break;
					}
					goto IL_0047;
				case 5:
					list6 = list;
					func4 = <>c.<>9__20_2;
					if (func4 == null)
					{
						func = func4;
						list2 = list6;
						num = 1;
						break;
					}
					goto IL_0273;
				case 4:
					list4 = list3;
					func3 = (<>c.<>9__20_1 = (CEditorBodyAssetsTable x) => ((CEditorBodyAssetsTable)(x)).IsReady);
					goto IL_02bf;
				case 3:
					cAnimBodyTransParams = cAnimBodyTransParams2;
					num2 = ((CEditorBreathAssetsTable)(cEditorBreathAssetsTable)).ID;
					goto IL_029f;
				case 8:
					list7 = list8;
					func5 = (<>c.<>9__20_0 = (CEditorBreathAssetsTable x) => ((CEditorBreathAssetsTable)(x)).IsReady);
					goto IL_0253;
				default:
					((Slate.ActionClip)(this)).OnCreate();
					cAnimBodyTransParams4 = ((BaseDialogueActorActionClip<CAnimBodyTransParams>)(this)).GetCfg();
					list7 = ((TbCEditorBreathAssets)(((Tables)(CfgManager.tables)).TbCEditorBreathAssets)).DataList;
					func5 = <>c.<>9__20_0;
					if (func5 == null)
					{
						func6 = func5;
						list8 = list7;
						num = 8;
						break;
					}
					goto IL_0253;
				case 2:
					cAnimBodyTransParams5.breathAnimClipKey = breathAnimClipKey;
					goto IL_0047;
				case 6:
					list5 = ((IEnumerable<CEditorBodyAssetsTable>)(((IEnumerable<CEditorBodyAssetsTable>)(list3)).Where((Func<CEditorBodyAssetsTable, bool>)(func2)))).ToList();
					if (list5.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 9;
						break;
					}
					return;
				case 9:
					cAnimBodyTransParams4.animClipKey = ((CEditorBodyAssetsTable)(list5[0])).ID;
					return;
				case 11:
				{
					cEditorBreathAssetsTable = ((IEnumerable<CEditorBreathAssetsTable>)(list2)).FirstOrDefault((Func<CEditorBreathAssetsTable, bool>)(func));
					CAnimBodyTransParams cAnimBodyTransParams3 = cAnimBodyTransParams4;
					if (cEditorBreathAssetsTable == null)
					{
						cAnimBodyTransParams2 = cAnimBodyTransParams3;
						num = 7;
					}
					else
					{
						cAnimBodyTransParams2 = cAnimBodyTransParams3;
						num = 3;
					}
					break;
				}
				case 7:
					{
						cAnimBodyTransParams = cAnimBodyTransParams2;
						num2 = ((CEditorBreathAssetsTable)(list[ExprUtility.Multiply((-1691519837), (0))])).ID;
						goto IL_029f;
					}
					IL_02bf:
					func2 = func3;
					list3 = list4;
					num = 6;
					break;
					IL_0047:
					num = 0;
					break;
					IL_0273:
					func = func4;
					list2 = list6;
					num = 11;
					break;
					IL_0253:
					func6 = func5;
					list8 = list7;
					num = 12;
					break;
					IL_029f:
					breathAnimClipKey = num2;
					cAnimBodyTransParams5 = cAnimBodyTransParams;
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<Prepare>d__21))]
		public unsafe ETTask Prepare()
		{
			<Prepare>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CAnimBodyTransClip.<Prepare>d__21*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEnterAsync>d__22))]
		protected unsafe override ETTask OnEnterAsync()
		{
			<OnEnterAsync>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CAnimBodyTransClip.<OnEnterAsync>d__22*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<AutoHandheldObjectLoader>d__23))]
		private void AutoHandheldObjectLoader(int animKey, bool canLoad)
		{
			<AutoHandheldObjectLoader>d__23 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.animKey = animKey;
			stateMachine.canLoad = canLoad;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		protected override void OnUpdate(float time, float previousTime)
		{
			BoxCollider boxCollider = default;
						goto __obf_state_595_default;
			__obf_state_595_default:
				if ((UnityEngine.Object)(((Slate.ActionClip)(this)).actor) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_595_0;
			__obf_state_595_0:
				boxCollider = ((GameObject)(((Slate.ActionClip)(this)).actor)).GetComponent<BoxCollider>();
				if ((UnityEngine.Object)(boxCollider) != (UnityEngine.Object)(null))
				{
					goto __obf_state_595_2;
				}
				return;
			__obf_state_595_2:
				((Collider)(boxCollider)).enabled = (((byte)(0))) != 0;
				((Collider)(boxCollider)).enabled = (((byte)(1))) != 0;
				return;


		}

		protected override void OnExit()
		{
			_entered = (byte)(0) != 0;
		}

		protected override void OnReverseEnter()
		{
		}

		protected override void OnReverse()
		{
			_entered = (byte)(0) != 0;
		}

		protected override void OnRootDisabled()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((Slate.ActionClip)(this)).OnRootDisabled();
					if (Application.isPlaying)
					{
						break;
					}
					return;
				case 1:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
					return;
				}
				num = 1;
			}
		}

		public void GetDependencies(List<string> lstRes)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (AllCfgPreload)
					{
						break;
					}
					switch (0)
					{
					}
					((CAnimBodyTransClip)(this)).PreloadOneCfg((CAnimBodyTransParams)(((BaseDialogueActorActionClip<CAnimBodyTransParams>)(this)).GetCfg()), (List<string>)(lstRes));
					return;
				case 1:
				{
					((CAnimBodyTransClip)(this)).PreloadOneCfg((CAnimBodyTransParams)(DefaultConfig), (List<string>)(lstRes));
					Dictionary<IPCharacterEnum, CAnimBodyTransParams>.Enumerator enumerator = CharacterConfigs.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00a2:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_005e;
									}
									num = 1;
									continue;
								}
								((CAnimBodyTransClip)(this)).PreloadOneCfg((CAnimBodyTransParams)(enumerator.Current.Value), (List<string>)(lstRes));
								goto IL_00a2;
								continue;
								end_IL_005e:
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
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					switch (0)
					{
					default:
					{
						Dictionary<EBodyType, CAnimBodyTransParams>.Enumerator enumerator2 = BodyTypeConfigs.GetEnumerator();
						try
						{
							while (true)
							{
								IL_011d:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator2.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_010a;
									}
									((CAnimBodyTransClip)(this)).PreloadOneCfg((CAnimBodyTransParams)(enumerator2.Current.Value), (List<string>)(lstRes));
									goto IL_011d;
									continue;
									end_IL_010a:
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
						switch (0)
						{
						default:
						{
							Dictionary<CharacterNature, CAnimBodyTransParams>.Enumerator enumerator3 = CharacterNatureConfigs.GetEnumerator();
							try
							{
								while (true)
								{
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 1:
											if (enumerator3.MoveNext())
											{
												num = 0;
												continue;
											}
											return;
										}
										break;
									}
									((CAnimBodyTransClip)(this)).PreloadOneCfg((CAnimBodyTransParams)(enumerator3.Current.Value), (List<string>)(lstRes));
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
						}
						}
					}
					}
				}
				}
				num = 1;
			}
		}

		public void GetBlendShapeDependencies(out ActorGroup outGroup, List<string> outNames)
		{
			string text = default;
			CAnimBodyTransParams cAnimBodyTransParams = default;
			CEditorBreathAssetsTable cEditorBreathAssetsTable = default;
			CEditorBodyAssetsTable cEditorBodyAssetsTable = default;
						goto __obf_state_596_default;
			__obf_state_596_4:
				FaceClipPreloadUtil.AppendBlendShapesByClipName((string)(text), (List<string>)(outNames));
				goto IL_00dd;
			__obf_state_596_6:
				text = System.IO.Path.GetFileNameWithoutExtension(cAnimBodyTransParams.addressableID);
				goto IL_01ef;
			__obf_state_596_5:
				if (!string.IsNullOrEmpty(cAnimBodyTransParams.addressableID))
				{
					goto __obf_state_596_6;
				}
				goto IL_0040;
			__obf_state_596_11:
				if (!string.IsNullOrEmpty(text))
				{
					goto __obf_state_596_4;
				}
				goto IL_00dd;
			__obf_state_596_default:
				outGroup = FaceClipPreloadUtil.ResolveOwningActorGroup((Transform)(((UnityEngine.Component)(this)).transform));
				cAnimBodyTransParams = ((BaseDialogueActorActionClip<CAnimBodyTransParams>)(this)).GetCfg();
				text = null;
				if (cAnimBodyTransParams.useAddressableID)
				{
					goto __obf_state_596_5;
				}
				goto IL_0040;
			__obf_state_596_9:
				cEditorBreathAssetsTable = ((TbCEditorBreathAssets)(((Tables)(CfgManager.tables)).TbCEditorBreathAssets)).GetOrDefault((cAnimBodyTransParams.breathAnimClipKey));
				if (cEditorBreathAssetsTable != null)
				{
					goto __obf_state_596_1;
				}
				return;
			__obf_state_596_7:
				cEditorBodyAssetsTable = ((TbCEditorBodyAssets)(((Tables)(CfgManager.tables)).TbCEditorBodyAssets)).GetOrDefault((cAnimBodyTransParams.animClipKey));
				if (cEditorBodyAssetsTable != null)
				{
					goto __obf_state_596_2;
				}
				goto IL_01ef;
			__obf_state_596_10:
				FaceClipPreloadUtil.AppendBlendShapesByClipName((string)(((CEditorBreathAssetsTable)(cEditorBreathAssetsTable)).FileName), (List<string>)(outNames));
				return;
			__obf_state_596_0:
				if (!string.IsNullOrEmpty(((CEditorBreathAssetsTable)(cEditorBreathAssetsTable)).FileName))
				{
					goto __obf_state_596_10;
				}
				return;
			__obf_state_596_8:
				text = ((CEditorBodyAssetsTable)(cEditorBodyAssetsTable)).FinalFileName;
				goto IL_01ef;
			__obf_state_596_1:
				if (((CEditorBreathAssetsTable)(cEditorBreathAssetsTable)).IsReady)
				{
					goto __obf_state_596_0;
				}
				return;
			__obf_state_596_2:
				{
					if (((CEditorBodyAssetsTable)(cEditorBodyAssetsTable)).IsReady)
					{
						goto __obf_state_596_8;
					}
					goto IL_01ef;
				}
			IL_00dd:
				goto __obf_state_596_9;
			IL_0040:
				goto __obf_state_596_7;
			IL_01ef:
				goto __obf_state_596_11;


		}

		private void PreloadOneCfg(CAnimBodyTransParams clipCfg, List<string> lstRes)
		{
			if (clipCfg == null)
			{
				return;
			}
			int num = 9;
			string text2 = default;
			CEditorBreathAssetsTable cEditorBreathAssetsTable = default;
			string text = default;
			CEditorBodyHandheldMapping cEditorBodyHandheldMapping = default;
			string text3 = default;
			CEditorBodyAssetsTable cEditorBodyAssetsTable = default;
			while (true)
			{
				switch (num)
				{
				case 19:
					text2 = ((CEditorBreathAssetsTable)(cEditorBreathAssetsTable)).FileName;
					if (!string.IsNullOrEmpty(text2))
					{
						num = 2;
						break;
					}
					goto IL_02e1;
				case 10:
					if (!string.IsNullOrEmpty(clipCfg.addressableID))
					{
						num = 1;
						break;
					}
					goto IL_0354;
				case 13:
					if (((CEditorBreathAssetsTable)(cEditorBreathAssetsTable)).IsReady)
					{
						num = 19;
						break;
					}
					goto IL_02e1;
				case 8:
					text = ((CAnimBodyTransParams)(clipCfg)).ResolveRootMotionAddress();
					if (!string.IsNullOrEmpty(text))
					{
						num = 17;
						break;
					}
					goto IL_01dc;
				case 6:
					lstRes.Add(clipCfg.addressableID);
					goto IL_0354;
				case 0:
					lstRes.Add(text);
					goto IL_01dc;
				case 20:
					lstRes.Add(text2);
					goto IL_02e1;
				case 17:
					if (!lstRes.Contains(text))
					{
						num = 0;
						break;
					}
					goto IL_01dc;
				case 2:
					if (!lstRes.Contains(text2))
					{
						num = 20;
						break;
					}
					goto IL_02e1;
				case 12:
					((CAnimBodyTransClip)(this)).CollectHandheldDependency((((CEditorBodyHandheldMapping)(cEditorBodyHandheldMapping)).HandheldID1), (List<string>)(lstRes));
					((CAnimBodyTransClip)(this)).CollectHandheldDependency((((CEditorBodyHandheldMapping)(cEditorBodyHandheldMapping)).HandheldID2), (List<string>)(lstRes));
					((CAnimBodyTransClip)(this)).CollectHandheldDependency((((CEditorBodyHandheldMapping)(cEditorBodyHandheldMapping)).HandheldID3), (List<string>)(lstRes));
					((CAnimBodyTransClip)(this)).CollectHandheldDependency((((CEditorBodyHandheldMapping)(cEditorBodyHandheldMapping)).HandheldID4), (List<string>)(lstRes));
					((CAnimBodyTransClip)(this)).CollectHandheldDependency((((CEditorBodyHandheldMapping)(cEditorBodyHandheldMapping)).HandheldID5), (List<string>)(lstRes));
					return;
				case 3:
					if (!lstRes.Contains(text3))
					{
						num = 14;
						break;
					}
					goto IL_0354;
				case 15:
					if (((CEditorBodyAssetsTable)(cEditorBodyAssetsTable)).IsReady)
					{
						num = 18;
						break;
					}
					goto IL_0354;
				case 18:
					text3 = ((CEditorBodyAssetsTable)(cEditorBodyAssetsTable)).FinalFileName;
					if (!string.IsNullOrEmpty(text3))
					{
						num = 3;
						break;
					}
					goto IL_0354;
				case 16:
					cEditorBreathAssetsTable = ((TbCEditorBreathAssets)(((Tables)(CfgManager.tables)).TbCEditorBreathAssets)).GetOrDefault((clipCfg.breathAnimClipKey));
					if (cEditorBreathAssetsTable != null)
					{
						num = 13;
						break;
					}
					goto IL_02e1;
				case 14:
					lstRes.Add(text3);
					goto IL_0354;
				case 5:
					if (clipCfg.useBodyRelevantHandheldObject)
					{
						num = 4;
						break;
					}
					return;
				case 11:
					if (clipCfg.useRootMotion)
					{
						num = 8;
						break;
					}
					goto IL_01dc;
				case 7:
					cEditorBodyAssetsTable = ((TbCEditorBodyAssets)(((Tables)(CfgManager.tables)).TbCEditorBodyAssets)).GetOrDefault((clipCfg.animClipKey));
					if (cEditorBodyAssetsTable != null)
					{
						num = 15;
						break;
					}
					goto IL_0354;
				default:
					num = (clipCfg.useAddressableID ? 10 : 7);
					break;
				case 1:
					if (!lstRes.Contains(clipCfg.addressableID))
					{
						num = 6;
						break;
					}
					goto IL_0354;
				case 4:
					{
						cEditorBodyHandheldMapping = ((TbCEditorBodyHandheldMapping)(((Tables)(CfgManager.tables)).TbCEditorBodyHandheldMapping)).GetOrDefault((clipCfg.animClipKey));
						if (cEditorBodyHandheldMapping != null)
						{
							num = 12;
							break;
						}
						return;
					}
					IL_02e1:
					num = 11;
					break;
					IL_0354:
					num = 16;
					break;
					IL_01dc:
					num = 5;
					break;
				}
			}
		}

		private void CollectHandheldDependency(int handheldId, List<string> lstRes)
		{
			CEditorHandheldTable cEditorHandheldTable = default;
						goto __obf_state_597_default;
			__obf_state_597_1:
				if (((CEditorHandheldTable)(cEditorHandheldTable)).OverwriteAnimName.ToLower() != "null")
				{
					goto __obf_state_597_2;
				}
				goto IL_017f;
			__obf_state_597_12:
				if (!lstRes.Contains(((CEditorHandheldTable)(cEditorHandheldTable)).GameObjectName))
				{
					goto __obf_state_597_13;
				}
				goto IL_0075;
			__obf_state_597_8:
				if (((CEditorHandheldTable)(cEditorHandheldTable)).GameObjectAnimName.ToLower() != "null")
				{
					goto __obf_state_597_11;
				}
				return;
			__obf_state_597_15:
				lstRes.Add(((CEditorHandheldTable)(cEditorHandheldTable)).GameObjectAnimName);
				return;
			__obf_state_597_0:
				if (!string.IsNullOrEmpty(((CEditorHandheldTable)(cEditorHandheldTable)).OverwriteAnimName))
				{
					goto __obf_state_597_1;
				}
				goto IL_017f;
			__obf_state_597_9:
				if (!string.IsNullOrEmpty(((CEditorHandheldTable)(cEditorHandheldTable)).GameObjectAnimName))
				{
					goto __obf_state_597_8;
				}
				return;
			__obf_state_597_10:
				lstRes.Add(((CEditorHandheldTable)(cEditorHandheldTable)).OverwriteAnimName);
				goto IL_017f;
			__obf_state_597_6:
				if (((CEditorHandheldTable)(cEditorHandheldTable)).OverwriteLeftHand)
				{
					goto IL_00ef;
				}
				goto IL_017f;
			__obf_state_597_default:
				if (handheldId <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_597_5;
			__obf_state_597_7:
				if (((CEditorHandheldTable)(cEditorHandheldTable)).GameObjectName.ToLower() != "null")
				{
					goto __obf_state_597_12;
				}
				goto IL_0075;
			__obf_state_597_13:
				lstRes.Add(((CEditorHandheldTable)(cEditorHandheldTable)).GameObjectName);
				goto IL_0075;
			__obf_state_597_2:
				if (!((CEditorHandheldTable)(cEditorHandheldTable)).OverwriteRightHand)
				{
					goto __obf_state_597_6;
				}
				goto IL_00ef;
			__obf_state_597_5:
				cEditorHandheldTable = ((TbCEditorHandheldTable)(((Tables)(CfgManager.tables)).TbCEditorHandheldTable)).GetOrDefault((handheldId));
				if (cEditorHandheldTable == null)
				{
					return;
				}
				goto __obf_state_597_3;
			__obf_state_597_11:
				if (!lstRes.Contains(((CEditorHandheldTable)(cEditorHandheldTable)).GameObjectAnimName))
				{
					goto __obf_state_597_15;
				}
				return;
			__obf_state_597_3:
				if (!string.IsNullOrEmpty(((CEditorHandheldTable)(cEditorHandheldTable)).GameObjectName))
				{
					goto __obf_state_597_7;
				}
				goto IL_0075;
			__obf_state_597_4:
				{
					if (!lstRes.Contains(((CEditorHandheldTable)(cEditorHandheldTable)).OverwriteAnimName))
					{
						goto __obf_state_597_10;
					}
					goto IL_017f;
				}
			IL_017f:
				goto __obf_state_597_9;
			IL_0075:
				goto __obf_state_597_0;
			IL_00ef:
				goto __obf_state_597_4;


		}
	}
}
