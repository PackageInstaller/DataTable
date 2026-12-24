namespace StoryFlowSequencer
{
	internal sealed class StoryFlowAnimationFrameResolver
	{
		internal readonly struct RealtimeLoopPhaseState(float referenceTime, float referenceSourceTime)
		{
			public readonly float referenceTime = referenceTime;

			public readonly float referenceSourceTime = referenceSourceTime;
		}

		private readonly Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationContext.StoredAnimationSubmission> _resolvedSubmissionsByLayer = new Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationContext.StoredAnimationSubmission>();

		private readonly Dictionary<StoryFlowAnimationLayerType, List<StoryFlowAnimationClipState>> _resolvedPoseStatesByLayer = new Dictionary<StoryFlowAnimationLayerType, List<StoryFlowAnimationClipState>>();

		private readonly Dictionary<StoryFlowRealtimeLoopContinuityKey, RealtimeLoopPhaseState> _realtimeLoopPhaseStates = new Dictionary<StoryFlowRealtimeLoopContinuityKey, RealtimeLoopPhaseState>();

		private readonly List<StoryFlowResolvedAnimationLayerFrame> _resolvedAnimationFrames = new List<StoryFlowResolvedAnimationLayerFrame>();

		private readonly List<StoryFlowAnimationLayerType> _descriptorResolvedLayerTypes = new List<StoryFlowAnimationLayerType>();

		private float _bodyFaceOverrideWeight;

		private float _proceduralMouthOverrideWeight;

		public IList<StoryFlowResolvedAnimationLayerFrame> resolvedFrames => _resolvedAnimationFrames;

		public int resolvedLayerCount => _resolvedAnimationFrames.Count;

		public unsafe IList<StoryFlowResolvedAnimationLayerFrame> Resolve(Dictionary<object, StoryFlowAnimationContext.StoredAnimationSubmission>.ValueCollection storedSubmissions)
		{
			int num = 1;
			StoryFlowAnimationSubmission submission = default;
			StoryFlowAnimationContext.StoredAnimationSubmission current = default;
			StoryFlowAnimationContext.StoredAnimationSubmission value = default;
			int num2 = default;
			StoryFlowAnimationContext.StoredAnimationSubmission value2 = default;
			KeyValuePair<StoryFlowAnimationLayerType, StoryFlowAnimationContext.StoredAnimationSubmission> current2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					_resolvedAnimationFrames.Clear();
					_resolvedSubmissionsByLayer.Clear();
					_bodyFaceOverrideWeight = 1913848805;
					if (storedSubmissions != null)
					{
						num = 0;
						break;
					}
					goto IL_01db;
				case 0:
					{
						Dictionary<object, StoryFlowAnimationContext.StoredAnimationSubmission>.ValueCollection.Enumerator enumerator = storedSubmissions.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00dc:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 0:
										_resolvedSubmissionsByLayer[submission.layerType] = current;
										break;
									case 1:
										if (!StoryFlowAnimationFrameResolver.IsSubmissionPreferred((current), (value)))
										{
											break;
										}
										goto IL_00e7;
									default:
										current = enumerator.Current;
										submission = current.submission;
										if (_resolvedSubmissionsByLayer.TryGetValue(submission.layerType, out value))
										{
											num = 1;
											continue;
										}
										goto IL_00e7;
									case 2:
										{
											if (enumerator.MoveNext())
											{
												num = 3;
												continue;
											}
											goto end_IL_0066;
										}
										IL_00e7:
										num = 0;
										continue;
									}
									goto IL_00dc;
									continue;
									end_IL_0066:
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
						num = 0;
						goto IL_0132;
					}
					IL_01db:
					num = 5;
					goto IL_0132;
					IL_0132:
					while (true)
					{
						switch (num)
						{
						case 5:
							StoryFlowAnimationLayerDescriptor.CollectAlwaysResolvedLayerTypes((List<StoryFlowAnimationLayerType>)(_descriptorResolvedLayerTypes));
							num2 = 0;
							goto IL_01c3;
						default:
							if (_resolvedSubmissionsByLayer.TryGetValue((StoryFlowAnimationLayerType)ExprUtility.Multiply((-1691519837), (0)), out value2))
							{
								num = 2;
								continue;
							}
							break;
						case 4:
							num = ((num2 < _descriptorResolvedLayerTypes.Count) ? 1 : 3);
							continue;
						case 2:
							_bodyFaceOverrideWeight = Mathf.Clamp01((((StoryFlowAnimationPlayableGraphSettings*)((nint)(&value2.submission.settings)))->GetLayerSettingsOrDefault((StoryFlowAnimationLayerType)(0)).bodyFaceOverrideWeight));
							break;
						case 1:
						{
							StoryFlowAnimationLayerType storyFlowAnimationLayerType = _descriptorResolvedLayerTypes[num2];
							_resolvedAnimationFrames.Add(((StoryFlowAnimationFrameResolver)(this)).ResolveAnimationLayerFrame((StoryFlowAnimationLayerType)((int)storyFlowAnimationLayerType), (((StoryFlowAnimationFrameResolver)(this)).GetResolvedSubmission((StoryFlowAnimationLayerType)((int)storyFlowAnimationLayerType)))));
							num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_01c3;
						}
						case 3:
							{
								Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationContext.StoredAnimationSubmission>.Enumerator enumerator2 = _resolvedSubmissionsByLayer.GetEnumerator();
								try
								{
									while (true)
									{
										IL_02a5:
										num = 2;
										while (true)
										{
											switch (num)
											{
											case 2:
												if (!enumerator2.MoveNext())
												{
													goto end_IL_0290;
												}
												num = 1;
												continue;
											case 0:
												_resolvedAnimationFrames.Add(((StoryFlowAnimationFrameResolver)(this)).ResolveAnimationLayerFrame((StoryFlowAnimationLayerType)((int)current2.Key), (current2.Value.submission)));
												break;
											default:
												current2 = enumerator2.Current;
												if (!_descriptorResolvedLayerTypes.Contains(current2.Key))
												{
													num = 0;
													continue;
												}
												break;
											}
											goto IL_02a5;
											continue;
											end_IL_0290:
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
								return 0 switch
								{
									_ => (IList<StoryFlowResolvedAnimationLayerFrame>)_resolvedAnimationFrames, 
								};
							}
							IL_01c3:
							num = 4;
							continue;
						}
						break;
					}
					goto IL_01db;
				}
			}
		}

		public void Clear()
		{
			_resolvedSubmissionsByLayer.Clear();
			_resolvedPoseStatesByLayer.Clear();
			_realtimeLoopPhaseStates.Clear();
			_resolvedAnimationFrames.Clear();
			_descriptorResolvedLayerTypes.Clear();
			_bodyFaceOverrideWeight = 1913848805;
			_proceduralMouthOverrideWeight = 1913848805;
		}

		internal void SetProceduralMouthOverrideWeight(float weight)
		{
			_proceduralMouthOverrideWeight = Mathf.Clamp01((weight));
		}

		public StoryFlowRuntimeResolvedLayerDebugSnapshot[] CreateResolvedLayerDebugSnapshots()
		{
			int num = 6;
			StoryFlowRuntimeResolvedLayerDebugSnapshot[] array4 = default;
			int num5 = default;
			StoryFlowResolvedAnimationLayerFrame storyFlowResolvedAnimationLayerFrame3 = default;
			StoryFlowAnimationContext.StoredAnimationSubmission? storedAnimationSubmission2 = default;
			int num2 = default;
			StoryFlowAnimationContext.StoredAnimationSubmission value = default;
			StoryFlowRuntimeResolvedLayerDebugSnapshot[] array = default;
			StoryFlowResolvedAnimationLayerFrame storyFlowResolvedAnimationLayerFrame2 = default;
			int num4 = default;
			StoryFlowRuntimeResolvedLayerDebugSnapshot[] array3 = default;
			while (true)
			{
				StoryFlowRuntimeResolvedLayerDebugSnapshot[] array2;
				int num3;
				StoryFlowResolvedAnimationLayerFrame storyFlowResolvedAnimationLayerFrame;
				StoryFlowAnimationContext.StoredAnimationSubmission? storedAnimationSubmission;
				switch (num)
				{
				case 5:
					array4[num5] = StoryFlowRuntimeResolvedLayerDebugSnapshot.Create((storyFlowResolvedAnimationLayerFrame3), (storedAnimationSubmission2));
					num2 += 1;
					goto IL_012b;
				case 2:
				{
					StoryFlowResolvedAnimationLayerFrame storyFlowResolvedAnimationLayerFrame4 = _resolvedAnimationFrames[num2];
					bool flag = _resolvedSubmissionsByLayer.TryGetValue(storyFlowResolvedAnimationLayerFrame4.layerType, out value);
					StoryFlowRuntimeResolvedLayerDebugSnapshot[] array5 = array;
					int num6 = num2;
					StoryFlowResolvedAnimationLayerFrame storyFlowResolvedAnimationLayerFrame5 = storyFlowResolvedAnimationLayerFrame4;
					if (!flag)
					{
						storyFlowResolvedAnimationLayerFrame2 = storyFlowResolvedAnimationLayerFrame5;
						num4 = num6;
						array3 = array5;
						num = 4;
					}
					else
					{
						storyFlowResolvedAnimationLayerFrame2 = storyFlowResolvedAnimationLayerFrame5;
						num4 = num6;
						array3 = array5;
						num = 1;
					}
					break;
				}
				case 1:
					array2 = array3;
					num3 = num4;
					storyFlowResolvedAnimationLayerFrame = storyFlowResolvedAnimationLayerFrame2;
					storedAnimationSubmission = value;
					goto IL_015b;
				case 0:
					if (num2 < _resolvedAnimationFrames.Count)
					{
						num = 2;
						break;
					}
					return array;
				default:
					if (_resolvedAnimationFrames.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						break;
					}
					return StoryFlowRuntimeResolvedLayerDebugSnapshot.EmptyArray;
				case 4:
					array2 = array3;
					num3 = num4;
					storyFlowResolvedAnimationLayerFrame = storyFlowResolvedAnimationLayerFrame2;
					storedAnimationSubmission = null;
					goto IL_015b;
				case 3:
					{
						array = new StoryFlowRuntimeResolvedLayerDebugSnapshot[_resolvedAnimationFrames.Count];
						num2 = 0;
						goto IL_012b;
					}
					IL_015b:
					storedAnimationSubmission2 = storedAnimationSubmission;
					storyFlowResolvedAnimationLayerFrame3 = storyFlowResolvedAnimationLayerFrame;
					num5 = num3;
					array4 = array2;
					num = 5;
					break;
					IL_012b:
					num = 0;
					break;
				}
			}
		}

		public unsafe void BuildGraphSettings(IList<StoryFlowResolvedAnimationLayerFrame> frames, StoryFlowAnimationGraphSettingsBuilder settings)
		{
			int num = 5;
			int num2 = default;
			StoryFlowResolvedAnimationLayerFrame storyFlowResolvedAnimationLayerFrame = default;
			StoryFlowAnimationLayerSettings storyFlowAnimationLayerSettings = default;
			while (true)
			{
				switch (num)
				{
				default:
					((StoryFlowAnimationGraphSettingsBuilder)(settings)).Begin((StoryFlowAnimationFrameResolver.ResolveGlobalSettings((IList<StoryFlowResolvedAnimationLayerFrame>)(frames))));
					num2 = 0;
					goto IL_007d;
				case 1:
					num = ((num2 < frames.Count) ? 2 : 3);
					break;
				case 4:
					settings.globalSettings.requiresRealtimeSampling |= storyFlowResolvedAnimationLayerFrame.usesRealtimeSampling;
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_007d;
				case 2:
					storyFlowResolvedAnimationLayerFrame = frames[num2];
					if (((StoryFlowAnimationFrameResolver)(this)).TryCreateLayerSettings((storyFlowResolvedAnimationLayerFrame), out *(StoryFlowAnimationLayerSettings*)((UIntPtr)(&storyFlowAnimationLayerSettings))))
					{
						num = 0;
						break;
					}
					goto IL_0052;
				case 0:
					((StoryFlowAnimationGraphSettingsBuilder)(settings)).SetLayerSettings((storyFlowAnimationLayerSettings));
					goto IL_0052;
				case 3:
					{
						StoryFlowAnimationLayerSettingsPolicy.ApplyDerivedLayerSettings((IList<StoryFlowResolvedAnimationLayerFrame>)(frames), (StoryFlowAnimationGraphSettingsBuilder)(settings));
						return;
					}
					IL_007d:
					num = 1;
					break;
					IL_0052:
					num = 4;
					break;
				}
			}
		}

		private unsafe static bool IsSubmissionPreferred(StoryFlowAnimationContext.StoredAnimationSubmission candidate, StoryFlowAnimationContext.StoredAnimationSubmission current)
		{
			return StoryFlowAnimationSubmissionPriority.IsPreferred(in *(StoryFlowAnimationContext.StoredAnimationSubmission*)((UIntPtr)(&candidate)), in *(StoryFlowAnimationContext.StoredAnimationSubmission*)((UIntPtr)(&current)));
		}

		private StoryFlowAnimationSubmission? GetResolvedSubmission(StoryFlowAnimationLayerType layerType)
		{
			int num = 0;
			StoryFlowAnimationContext.StoredAnimationSubmission value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return null;
				case 2:
					return value.submission;
				}
				num = (_resolvedSubmissionsByLayer.TryGetValue(layerType, out value) ? 2 : 1);
			}
		}

		private unsafe StoryFlowResolvedAnimationLayerFrame ResolveAnimationLayerFrame(StoryFlowAnimationLayerType layerType, StoryFlowAnimationSubmission? submission)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return StoryFlowResolvedAnimationLayerFrame.WithoutSubmission((StoryFlowAnimationLayerType)((int)layerType));
				default:
					num = ((!submission.HasValue) ? 1 : 0);
					break;
				case 0:
				{
					StoryFlowAnimationSubmission value = submission.Value;
					IList<StoryFlowAnimationClipState> list = ((StoryFlowAnimationFrameResolver)(this)).ResolveAnimationClipStates((IList<StoryFlowAnimationClipState>)(value.poseStates), (StoryFlowAnimationLayerType)((int)value.layerType));
					StoryFlowAnimationLayerSettings layerSettings = ((StoryFlowAnimationPlayableGraphSettings*)((nint)(&value.settings)))->GetLayerSettingsOrDefault((StoryFlowAnimationLayerType)((int)value.layerType), (StoryFlowAnimationFrameResolver.CreateDisabledLayerSettings((StoryFlowAnimationLayerType)((int)value.layerType))));
					layerSettings.layerType = value.layerType;
					layerSettings.priority = value.layerPriority;
					return new StoryFlowResolvedAnimationLayerFrame(value.stateKind, value.sourceId, value.layerType, value.clipBindings, list, value.settings.globalSettings, layerSettings, value.disableAnimatorRootMotion, value.interactiveLayerMuteActive, value.transitionDuration, value.transitionCurve, value.transitionMode, StoryFlowAnimationSampleTimeResolver.HasRealtimeSampling((IList<StoryFlowAnimationClipState>)(list)));
				}
				}
			}
		}

		private List<StoryFlowAnimationClipState> GetResolvedPoseStateBuffer(StoryFlowAnimationLayerType layerType)
		{
			int num = 0;
			List<StoryFlowAnimationClipState> value;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_resolvedPoseStatesByLayer.TryGetValue(layerType, out value) || value == null)
					{
						goto IL_0028;
					}
					break;
				case 1:
					value = new List<StoryFlowAnimationClipState>();
					_resolvedPoseStatesByLayer[layerType] = value;
					break;
				}
				break;
				IL_0028:
				num = 1;
			}
			return value;
		}

		private unsafe IList<StoryFlowAnimationClipState> ResolveAnimationClipStates(IList<StoryFlowAnimationClipState> states, StoryFlowAnimationLayerType layerType)
		{
			int num = 4;
			List<StoryFlowAnimationClipState> list = default;
			int num2 = default;
			StoryFlowAnimationClipState storyFlowAnimationClipState = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					list = ((StoryFlowAnimationFrameResolver)(this)).GetResolvedPoseStateBuffer((StoryFlowAnimationLayerType)((int)layerType));
					list.Clear();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_008e;
				case 1:
					if (num2 < states.Count)
					{
						num = 6;
						break;
					}
					return list;
				case 0:
					list.Add(storyFlowAnimationClipState);
					goto IL_00ff;
				case 2:
					num2 += 1;
					goto IL_008e;
				default:
					if (!StoryFlowAnimationSampleTimeResolver.HasRealtimeSampling((IList<StoryFlowAnimationClipState>)(states)))
					{
						return states;
					}
					num = 3;
					break;
				case 6:
					storyFlowAnimationClipState = states[num2];
					num = ((storyFlowAnimationClipState.sampleClock != (StoryFlowAnimationSampleClock)ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 5);
					break;
				case 5:
					{
						RealtimeLoopPhaseState realtimeLoopPhaseState = ((StoryFlowAnimationFrameResolver)(this)).GetOrCreateRealtimeLoopPhaseState((storyFlowAnimationClipState));
						StoryFlowAnimationClipState storyFlowAnimationClipState2 = ((StoryFlowAnimationClipState*)((nint)(&storyFlowAnimationClipState)))->WithRealtimeLoopReference((realtimeLoopPhaseState.referenceTime), (realtimeLoopPhaseState.referenceSourceTime));
						list.Add(((StoryFlowAnimationClipState*)((nint)(&storyFlowAnimationClipState2)))->WithTime((StoryFlowAnimationSampleTimeResolver.ResolveSampleTime((storyFlowAnimationClipState2)))));
						goto IL_00ff;
					}
					IL_00ff:
					num = 2;
					break;
					IL_008e:
					num = 1;
					break;
				}
			}
		}

		private RealtimeLoopPhaseState GetOrCreateRealtimeLoopPhaseState(StoryFlowAnimationClipState state)
		{
			int num = 1;
			StoryFlowRealtimeLoopContinuityKey realtimeContinuityKey = default;
			RealtimeLoopPhaseState value;
			while (true)
			{
				switch (num)
				{
				default:
					realtimeContinuityKey = state.realtimeContinuityKey;
					if (!_realtimeLoopPhaseStates.TryGetValue(realtimeContinuityKey, out value))
					{
						goto IL_002f;
					}
					break;
				case 0:
					value = new RealtimeLoopPhaseState(StoryFlowRuntimeClock.time, state.realtimeReferenceSourceTime);
					_realtimeLoopPhaseStates[realtimeContinuityKey] = value;
					break;
				}
				break;
				IL_002f:
				num = 0;
			}
			return value;
		}

		private static StoryFlowAnimationGraphGlobalSettings ResolveGlobalSettings(IList<StoryFlowResolvedAnimationLayerFrame> frames)
		{
			int num = 4;
			int num2 = default;
			StoryFlowResolvedAnimationLayerFrame storyFlowResolvedAnimationLayerFrame = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((num2 < frames.Count) ? 5 : 1);
					break;
				case 2:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00e2;
				default:
					storyFlowResolvedAnimationLayerFrame = StoryFlowAnimationFrameResolver.FindLayerFrame((IList<StoryFlowResolvedAnimationLayerFrame>)(frames), (StoryFlowAnimationLayerType)(0));
					num = ((!storyFlowResolvedAnimationLayerFrame.hasSubmission) ? 2 : 7);
					break;
				case 7:
					return storyFlowResolvedAnimationLayerFrame.globalSettings;
				case 0:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00e2;
				case 5:
					num = ((!frames[num2].hasSubmission) ? 0 : 3);
					break;
				case 3:
					return frames[num2].globalSettings;
				case 1:
					{
						return default;
					}
					IL_00e2:
					num = 6;
					break;
				}
			}
		}

		private static StoryFlowResolvedAnimationLayerFrame FindLayerFrame(IList<StoryFlowResolvedAnimationLayerFrame> frames, StoryFlowAnimationLayerType layerType)
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += 1;
					goto IL_006a;
				case 0:
					num = ((num2 < frames.Count) ? 5 : 3);
					break;
				case 1:
					return frames[num2];
				case 5:
					num = ((frames[num2].layerType != layerType) ? 2 : 1);
					break;
				default:
					num2 = 0;
					goto IL_006a;
				case 3:
					{
						return StoryFlowResolvedAnimationLayerFrame.WithoutSubmission((StoryFlowAnimationLayerType)((int)layerType));
					}
					IL_006a:
					num = 0;
					break;
				}
			}
		}

		private unsafe bool TryCreateLayerSettings(StoryFlowResolvedAnimationLayerFrame frame, out StoryFlowAnimationLayerSettings settings)
		{
			StoryFlowAnimationLayerDescriptor storyFlowAnimationLayerDescriptor = default;
						goto __obf_state_70_default;
			__obf_state_70_4:
				settings = StoryFlowAnimationFrameResolver.CreateDisabledLayerSettings((StoryFlowAnimationLayerType)((int)frame.layerType));
				return (byte)(1) != 0;
			__obf_state_70_1:
				if (((StoryFlowResolvedAnimationLayerFrame*)((nint)(&frame)))->hasPose)
				{
					goto IL_0068;
				}
				goto IL_00ca;
			__obf_state_70_default:
				storyFlowAnimationLayerDescriptor = StoryFlowAnimationLayerDescriptor.Get((StoryFlowAnimationLayerType)((int)frame.layerType));
				if (frame.hasSubmission)
				{
					goto __obf_state_70_7;
				}
				goto IL_00ca;
			__obf_state_70_2:
				if (storyFlowAnimationLayerDescriptor.useRuntimeWeightTransition)
				{
					goto IL_00f6;
				}
				goto __obf_state_70_0;
			__obf_state_70_0:
				settings = default;
				return (byte)(0) != 0;
			__obf_state_70_7:
				if (storyFlowAnimationLayerDescriptor.useRuntimeWeightTransition)
				{
					goto __obf_state_70_1;
				}
				goto IL_0068;
			__obf_state_70_6:
				if (!storyFlowAnimationLayerDescriptor.keepOutputPortWhenNoSubmission)
				{
					goto __obf_state_70_2;
				}
				goto IL_00f6;
			__obf_state_70_5:
				{
					settings = frame.layerSettings;
					settings.weight = ((StoryFlowAnimationFrameResolver)(this)).ComposeLayerSettingsWeight((frame), in *(StoryFlowAnimationLayerDescriptor*)((UIntPtr)(&storyFlowAnimationLayerDescriptor)));
					return (byte)(1) != 0;
				}
			IL_00ca:
				goto __obf_state_70_6;
			IL_00f6:
				goto __obf_state_70_4;
			IL_0068:
				goto __obf_state_70_5;


		}

		private float ComposeLayerSettingsWeight(StoryFlowResolvedAnimationLayerFrame frame, in StoryFlowAnimationLayerDescriptor descriptor)
		{
						goto __obf_state_71_default;
			__obf_state_71_2:
				if (frame.interactiveLayerMuteActive)
				{
					return 1913848805;
				}
				goto IL_003c;
			__obf_state_71_default:
				if (descriptor.muteWhenScrubbing)
				{
					goto __obf_state_71_2;
				}
				goto IL_003c;
			__obf_state_71_1:
				{
					return Mathf.Clamp01((ExprUtility.Multiply((frame.layerSettings.weight), (((StoryFlowAnimationFrameResolver)(this)).ResolveYieldFactor((StoryFlowAnimationLayerType)((int)frame.layerType))))));
				}
			IL_003c:
				goto __obf_state_71_1;


		}

		private float ResolveYieldFactor(StoryFlowAnimationLayerType layerType)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ExprUtility.Multiply((1908845755 - _bodyFaceOverrideWeight), (1908845755 - _proceduralMouthOverrideWeight));
				case 3:
					return 1908845755 - _bodyFaceOverrideWeight;
				default:
					num = ((layerType == (StoryFlowAnimationLayerType)(4)) ? 3 : 2);
					break;
				case 2:
					if (layerType == (StoryFlowAnimationLayerType)5)
					{
						num = 1;
						break;
					}
					return 1908845755;
				}
			}
		}

		private static StoryFlowAnimationLayerSettings CreateDisabledLayerSettings(StoryFlowAnimationLayerType layerType)
		{
			return StoryFlowAnimationLayerDescriptor.CreateDisabledSettings((StoryFlowAnimationLayerType)((int)layerType));
		}

		public bool IsResolvedWinner(StoryFlowAnimationContext.StoredAnimationSubmission storedSubmission)
		{
			StoryFlowAnimationContext.StoredAnimationSubmission value = default;
						goto __obf_state_72_default;
			__obf_state_72_0:
				return StoryFlowAnimationFrameResolver.IsSameOwner((value.owner), (storedSubmission.owner));
			__obf_state_72_default:
				if (_resolvedSubmissionsByLayer.TryGetValue(storedSubmission.submission.layerType, out value))
				{
					goto __obf_state_72_3;
				}
				goto IL_0026;
			__obf_state_72_3:
				if (value.submitOrder == storedSubmission.submitOrder)
				{
					goto __obf_state_72_0;
				}
				goto IL_0026;
			__obf_state_72_2:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_0026:
				goto __obf_state_72_2;


		}

		private static bool IsSameOwner(object left, object right)
		{
			return EqualityComparer<object>.Default.Equals(left, right);
		}
	}
}
