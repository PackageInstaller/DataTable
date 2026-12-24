namespace Slate
{
	[UniqueElement]
	[Name("StoryFlow 程序化口型轨道")]
	[Description("程序化口型轨道：按 Clip 区间采样口型烘焙数据，支持重叠交叉与显式淡入淡出；区间外无口型主张。")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("StoryFlow 序列器/程序化层")]
	public sealed class StoryFlowProceduralMouthTrack : StoryFlowTransitionDrivenTrackBase
	{
		private const float DefaultMouthJumpTransitionDuration = 0.3f;

		private readonly List<StoryFlowProceduralMouthClip> _orderedClips = new List<StoryFlowProceduralMouthClip>();

		private readonly List<StoryFlowProceduralMouthClipState> _mouthStates = new List<StoryFlowProceduralMouthClipState>();

		private readonly List<StoryFlowClipIdentity> _currentClipKeys = new List<StoryFlowClipIdentity>();

		private readonly List<StoryFlowClipIdentity> _lastClipKeys = new List<StoryFlowClipIdentity>();

		public override string info => "程序化口型 Clip";

		public override string trackDisplayName => "StoryFlow 程序化口型轨道";

		protected override float defaultJumpTransitionDuration => -1530698754;

		protected override bool earlyOutWhenNoClipCoverage => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		protected override bool releaseOwnerFullyOnExit => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		protected override bool OnInitializeTrack()
		{
			return ((CutsceneTrack)(this)).root != null;
		}

		protected override void OnReleaseTrackOwner(bool fullRelease)
		{
			((StoryFlowSequencerTrackBase)(this)).ReleaseCharacterRuntimeOwnerAndBuffers(((fullRelease ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override void ClearTrackFrameBuffers()
		{
			_orderedClips.Clear();
			_mouthStates.Clear();
			_currentClipKeys.Clear();
		}

		protected override void ClearTrackCrossFrameBaselines()
		{
			_lastClipKeys.Clear();
		}

		protected override void OnEvaluateTrack(float rootTime, float previousTime)
		{
			int num = 7;
			StoryFlowProceduralMouthTrack storyFlowProceduralMouthTrack3 = default;
			StoryFlowTrackEvaluationSignals storyFlowTrackEvaluationSignals4 = default;
			float num8 = default;
			int num9 = default;
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent = default;
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent3 = default;
			StoryFlowTransitionResolution storyFlowTransitionResolution = default;
			StoryFlowProceduralMouthTrack storyFlowProceduralMouthTrack = default;
			StoryFlowTrackEvaluationSignals storyFlowTrackEvaluationSignals2 = default;
			float num2 = default;
			int num3 = default;
			int num4 = default;
			bool flag = default;
			StoryFlowTrackEvaluationSignals storyFlowTrackEvaluationSignals = default;
			while (true)
			{
				StoryFlowProceduralMouthTrack storyFlowProceduralMouthTrack2;
				StoryFlowTrackEvaluationSignals storyFlowTrackEvaluationSignals3;
				float num7;
				int num6;
				int num5;
				StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent2;
				switch (num)
				{
				case 6:
					storyFlowProceduralMouthTrack2 = storyFlowProceduralMouthTrack3;
					storyFlowTrackEvaluationSignals3 = storyFlowTrackEvaluationSignals4;
					num7 = num8;
					num6 = num9;
					num5 = 1;
					goto IL_01df;
				case 0:
					storyFlowCharacterRuntimeComponent2 = ((StoryFlowSequencerTrackBase)(this)).GetExistingCharacterRuntime();
					goto IL_01f5;
				case 2:
					storyFlowCharacterRuntimeComponent2 = ((StoryFlowSequencerTrackBase)(this)).GetOrAddCharacterRuntime();
					goto IL_01f5;
				case 1:
					storyFlowCharacterRuntimeComponent = storyFlowCharacterRuntimeComponent3;
					if ((UnityEngine.Object)(storyFlowCharacterRuntimeComponent) != (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					goto IL_0137;
				case 3:
					storyFlowProceduralMouthTrack2 = storyFlowProceduralMouthTrack3;
					storyFlowTrackEvaluationSignals3 = storyFlowTrackEvaluationSignals4;
					num7 = num8;
					num6 = num9;
					num5 = (((((StoryFlowSequencerTrackBase)(this)).earlyOutWhenNoClipCoverage ? 1 : 0) == 0) ? 1 : 0);
					goto IL_01df;
				case 8:
					storyFlowTransitionResolution = ((StoryFlowTransitionDrivenTrackBase)(storyFlowProceduralMouthTrack)).ResolveTransition((storyFlowTrackEvaluationSignals2), (num2), (((byte)num3)) != 0, (((byte)num4)) != 0);
					num = (flag ? 2 : 0);
					continue;
				case 5:
				{
					StoryFlowProceduralMouthSubmission storyFlowProceduralMouthSubmission = new StoryFlowProceduralMouthSubmission(((StoryFlowSequencerTrackBase)(this)).GetFrameSourceId((0)), rootTime, storyFlowTrackEvaluationSignals.effectivePreviousTime, ((CutsceneTrack)(this)).name, _mouthStates, ((StoryFlowProceduralMouthTrack)(this)).ResolveConfigClaim((rootTime)), storyFlowTransitionResolution.mode, storyFlowTransitionResolution.transitionDuration, ((StoryFlowTransitionDrivenTrackBase)(this)).jumpTransitionCurve);
					((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).SubmitProceduralMouth((storyFlowProceduralMouthSubmission), (this));
					goto IL_0137;
				}
				case 4:
					{
						StoryFlowTimelineStateKeyUtility.CopyClipKeys((IList<StoryFlowClipIdentity>)(_currentClipKeys), (List<StoryFlowClipIdentity>)(_lastClipKeys));
						return;
					}
					IL_01df:
					num4 = num5;
					num3 = num6;
					num2 = num7;
					storyFlowTrackEvaluationSignals2 = storyFlowTrackEvaluationSignals3;
					storyFlowProceduralMouthTrack = storyFlowProceduralMouthTrack2;
					num = 8;
					continue;
					IL_01f5:
					storyFlowCharacterRuntimeComponent3 = storyFlowCharacterRuntimeComponent2;
					num = 1;
					continue;
					IL_0137:
					num = 4;
					continue;
				}
				((StoryFlowProceduralMouthTrack)(this)).CollectMouthStates((rootTime));
				flag = _mouthStates.Count > ExprUtility.Multiply((-1691519837), (0));
				storyFlowTrackEvaluationSignals = ((StoryFlowTransitionDrivenTrackBase)(this)).ResolveTrackEvaluationSignals((rootTime), (previousTime));
				StoryFlowTrackEvaluationSignals storyFlowTrackEvaluationSignals5 = storyFlowTrackEvaluationSignals;
				bool flag2 = ((StoryFlowProceduralMouthTrack)(this)).HasSharedIdentityWithLastFrame();
				if (!flag)
				{
					num9 = (flag2 ? 1 : 0);
					num8 = rootTime;
					storyFlowTrackEvaluationSignals4 = storyFlowTrackEvaluationSignals5;
					storyFlowProceduralMouthTrack3 = this;
					num = 3;
				}
				else
				{
					num9 = (flag2 ? 1 : 0);
					num8 = rootTime;
					storyFlowTrackEvaluationSignals4 = storyFlowTrackEvaluationSignals5;
					storyFlowProceduralMouthTrack3 = this;
					num = 6;
				}
			}
		}

		private unsafe void CollectMouthStates(float rootTime)
		{
			int num = 7;
			StoryFlowProceduralMouthClip storyFlowProceduralMouthClip = default;
			int num2 = default;
			bool flag = default;
			float num3 = default;
			StoryFlowProceduralMouthClipState item = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					storyFlowProceduralMouthClip = _orderedClips[num2];
					if (!(rootTime < ((Slate.ActionClip)(storyFlowProceduralMouthClip)).startTime))
					{
						num = 1;
						break;
					}
					goto IL_0168;
				case 4:
					_currentClipKeys.Add(StoryFlowSlateIdentityUtility.CreateUncoveredRegionClipIdentity((Slate.IDirector)(((CutsceneTrack)(this)).root), (Slate.IDirectable)(this)));
					return;
				case 0:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0099;
				case 8:
				{
					flag = (byte)(1) != 0;
					float num4 = Mathf.Clamp((ExprUtility.Subtract((rootTime), (((Slate.ActionClip)(storyFlowProceduralMouthClip)).startTime))), (1913848805), (((Slate.ActionClip)(storyFlowProceduralMouthClip)).length));
					num3 = ((StoryFlowActorActionClipBase)(storyFlowProceduralMouthClip)).EvaluateFadeWeight((num4));
					if (((StoryFlowProceduralMouthClip)(storyFlowProceduralMouthClip)).TrySampleMouthState((StoryFlowProceduralMouthTrack)(this), (num4), (num3), out *(StoryFlowProceduralMouthClipState*)((UIntPtr)(&item))))
					{
						num = 5;
						break;
					}
					goto IL_0168;
				}
				case 2:
					_mouthStates.Add(item);
					goto IL_0168;
				case 1:
					if (!(rootTime >= ((Slate.ActionClip)(storyFlowProceduralMouthClip)).endTime))
					{
						num = 8;
						break;
					}
					goto IL_0168;
				case 5:
					_currentClipKeys.Add(item.clipKey);
					if (!(num3 <= 1913848805))
					{
						num = 2;
						break;
					}
					goto IL_0168;
				case 6:
					if (num2 >= _orderedClips.Count)
					{
						if (flag)
						{
							return;
						}
						num = 4;
					}
					else
					{
						num = 3;
					}
					break;
				default:
					{
						_mouthStates.Clear();
						_currentClipKeys.Clear();
						((StoryFlowSequencerTrackBase)(this)).CollectBlendedClips<StoryFlowProceduralMouthClip>((List<StoryFlowProceduralMouthClip>)(_orderedClips), (Func<StoryFlowProceduralMouthClip, bool>)(null));
						flag = (byte)(0) != 0;
						num2 = 0;
						goto IL_0099;
					}
					IL_0168:
					num = 0;
					break;
					IL_0099:
					num = 6;
					break;
				}
			}
		}

		private StoryFlowProceduralMouthConfigClaim ResolveConfigClaim(float rootTime)
		{
			int num = 1;
			StoryFlowProceduralMouthConfigClaim result = default;
			CutsceneGroup cutsceneGroup = default;
			CutsceneTrack current = default;
			StoryFlowFaceMouthAnimationParams storyFlowFaceMouthAnimationParams = default;
			StoryFlowFaceMouthAnimationClip storyFlowFaceMouthAnimationClip2 = default;
			StoryFlowFaceMouthAnimationClipRef storyFlowFaceMouthAnimationClipRef = default;
			object obj = default;
			ref StoryFlowProceduralMouthConfigClaim reference = default;
			float num4 = default;
			ref StoryFlowProceduralMouthConfigClaim reference2 = default;
			float closeBlend = default;
			while (true)
			{
				switch (num)
				{
				default:
					result = default;
					cutsceneGroup = ((CutsceneTrack)(this)).parent as CutsceneGroup;
					if ((UnityEngine.Object)(cutsceneGroup) == (UnityEngine.Object)(null))
					{
						return result;
					}
					break;
				case 0:
				{
					StoryFlowFaceMouthAnimationClip storyFlowFaceMouthAnimationClip = null;
					float num2 = 338362722;
					float num3 = 338362722;
					List<CutsceneTrack>.Enumerator enumerator = ((CutsceneGroup)(cutsceneGroup)).tracks.GetEnumerator();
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
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (current is StoryFlowFaceMouthAnimationTrack)
										{
											num = 2;
											continue;
										}
										break;
									case 2:
										if (((CutsceneTrack)(current)).isActive)
										{
											num = 1;
											continue;
										}
										break;
									case 1:
									{
										List<ActionClip>.Enumerator enumerator2 = ((CutsceneTrack)(current)).clips.GetEnumerator();
										try
										{
											while (true)
											{
												IL_02d8:
												num = 8;
												while (true)
												{
													switch (num)
													{
													case 2:
														num2 = ((Slate.ActionClip)(storyFlowFaceMouthAnimationClip)).startTime;
														result.closeFromRowId = result.closeRowId;
														goto IL_037c;
													case 10:
														if (storyFlowFaceMouthAnimationParams.syncLipSyncVowels)
														{
															num = 0;
															continue;
														}
														break;
													case 4:
														if ((UnityEngine.Object)(storyFlowFaceMouthAnimationClip) != (UnityEngine.Object)(null))
														{
															num = 2;
															continue;
														}
														goto IL_037c;
													case 3:
														if (!(UnityEngine.Object)(storyFlowFaceMouthAnimationClip) == (UnityEngine.Object)(null))
														{
															num = 6;
															continue;
														}
														goto IL_0163;
													case 8:
														if (enumerator2.MoveNext())
														{
															num = 12;
															continue;
														}
														goto end_IL_00fd;
													case 17:
														num3 = ((Slate.ActionClip)(storyFlowFaceMouthAnimationClip2)).startTime;
														result.vowelRowId = storyFlowFaceMouthAnimationClipRef.configId;
														break;
													case 0:
														if (((Slate.ActionClip)(storyFlowFaceMouthAnimationClip2)).startTime >= num3)
														{
															num = 17;
															continue;
														}
														break;
													case 15:
														storyFlowFaceMouthAnimationClip = storyFlowFaceMouthAnimationClip2;
														result.closeRowId = storyFlowFaceMouthAnimationClipRef.configId;
														goto IL_0228;
													case 16:
														storyFlowFaceMouthAnimationClipRef = (StoryFlowFaceMouthAnimationClipRef)obj;
														if (storyFlowFaceMouthAnimationClipRef != null)
														{
															num = 13;
															continue;
														}
														break;
													case 5:
														if (((Slate.ActionClip)(storyFlowFaceMouthAnimationClip2)).startTime >= num2)
														{
															num = 9;
															continue;
														}
														goto IL_0228;
													case 7:
														if (storyFlowFaceMouthAnimationClipRef.configId > ExprUtility.Multiply((-1691519837), (0)))
														{
															num = 3;
															continue;
														}
														break;
													case 11:
														if (((Slate.ActionClip)(storyFlowFaceMouthAnimationClip2)).isActive)
														{
															num = 14;
															continue;
														}
														break;
													case 6:
														if (!(((Slate.ActionClip)(storyFlowFaceMouthAnimationClip2)).startTime >= ((Slate.ActionClip)(storyFlowFaceMouthAnimationClip)).startTime))
														{
															num = 5;
															continue;
														}
														goto IL_0163;
													case 9:
														num2 = ((Slate.ActionClip)(storyFlowFaceMouthAnimationClip2)).startTime;
														result.closeFromRowId = storyFlowFaceMouthAnimationClipRef.configId;
														goto IL_0228;
													default:
														storyFlowFaceMouthAnimationClip2 = enumerator2.Current as StoryFlowFaceMouthAnimationClip;
														if ((object)storyFlowFaceMouthAnimationClip2 != null)
														{
															num = 11;
															continue;
														}
														break;
													case 13:
														if (((StoryFlowConfigurableAssetRef<AnimationClip>)(storyFlowFaceMouthAnimationClipRef)).isConfigDriven)
														{
															num = 7;
															continue;
														}
														break;
													case 14:
														if (!(((Slate.ActionClip)(storyFlowFaceMouthAnimationClip2)).startTime > rootTime))
														{
															num = 1;
															continue;
														}
														break;
													case 1:
														{
															storyFlowFaceMouthAnimationParams = ((IStoryFlowPolymorphicActorActionClip<StoryFlowFaceMouthAnimationParams>)(storyFlowFaceMouthAnimationClip2)).GetCfg();
															obj = storyFlowFaceMouthAnimationParams?.animationClipRef;
															num = 16;
															continue;
														}
														IL_0228:
														num = 10;
														continue;
														IL_037c:
														num = 15;
														continue;
														IL_0163:
														num = 4;
														continue;
													}
													goto IL_02d8;
													continue;
													end_IL_00fd:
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
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					num = 1;
					while (true)
					{
						ref StoryFlowProceduralMouthConfigClaim reference3;
						float num5;
						switch (num)
						{
						case 0:
							reference3 = ref reference;
							num5 = Mathf.Clamp01((ExprUtility.Divide((rootTime - ((Slate.ActionClip)(storyFlowFaceMouthAnimationClip)).startTime), (num4))));
							goto IL_0519;
						default:
							if ((UnityEngine.Object)(storyFlowFaceMouthAnimationClip) != (UnityEngine.Object)(null))
							{
								num = 3;
								continue;
							}
							break;
						case 4:
							reference3 = ref reference;
							num5 = 1908845755;
							goto IL_0519;
						case 2:
							reference2.closeBlend = closeBlend;
							break;
						case 3:
							{
								num4 = ((Slate.ActionClip)(storyFlowFaceMouthAnimationClip)).blendIn;
								if (!(num4 > 240918158))
								{
									reference = ref result;
									num = 4;
								}
								else
								{
									reference = ref result;
									num = 0;
								}
								continue;
							}
							IL_0519:
							closeBlend = num5;
							reference2 = ref reference3;
							num = 2;
							continue;
						}
						break;
					}
					return result;
				}
				}
				num = 0;
			}
		}

		private bool HasSharedIdentityWithLastFrame()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				case 1:
					return StoryFlowTimelineStateKeyUtility.HasSharedClipIdentity((IList<StoryFlowClipIdentity>)(_lastClipKeys), (IList<StoryFlowClipIdentity>)(_currentClipKeys));
				}
				num = ((_lastClipKeys.Count != 0) ? 1 : 0);
			}
		}
	}
}
