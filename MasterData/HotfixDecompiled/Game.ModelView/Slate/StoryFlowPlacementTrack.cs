namespace Slate
{
	[UniqueElement]
	[Name("StoryFlow 站位层轨道")]
	[Description("在 DIRECTOR 组上用站位预设编排整组角色站位。每个 Clip 引用一套站位组合预设，相邻 Clip overlap 即整组角色从组合 A 过渡到组合 B；按预设内各 Slot 的站位号路由到对应 Actor，提供站位锚点并驱动站位过渡。")]
	[Attachable(new System.Type[] { typeof(DirectorGroup) })]
	[Category("StoryFlow 序列器/站位")]
	public sealed class StoryFlowPlacementTrack : StoryFlowTransitionDrivenTrackBase
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<StoryFlowPlacementClip, bool> <>9__25_0;

			internal bool <SubmitSceneAnchorForFrame>b__25_0(StoryFlowPlacementClip clip)
			{
				return ((StoryFlowConfigurableAssetRef<StoryFlowSequencer.StoryFlowPlacementPreset>)(clip.placementPresetRef)).isConfigured;
			}
		}

		private const int PlacementTrackSourceId = 0;

		private const int DefaultWorldOriginPlacementSourceId = -1;

		private static readonly StoryFlowTransformState DefaultWorldOriginAnchorState = StoryFlowTransformState.PositionRotation((Vector3.zero), (Quaternion.identity));

		private readonly List<StoryFlowPlacementBranchAnchor> _branchAnchors = new List<StoryFlowPlacementBranchAnchor>();

		private readonly List<StoryFlowClipIdentity> _currentPlacementClipKeys = new List<StoryFlowClipIdentity>();

		private readonly List<StoryFlowClipIdentity> _lastPlacementClipKeys = new List<StoryFlowClipIdentity>();

		private readonly List<StoryFlowPlacementClip> _orderedClips = new List<StoryFlowPlacementClip>();

		private readonly Dictionary<int, List<StoryFlowPlacementBranchAnchor>> _anchorsBySlot = new Dictionary<int, List<StoryFlowPlacementBranchAnchor>>();

		private readonly Dictionary<int, StoryFlowPlacementBranchAnchor[]> _anchorArraysBySlot = new Dictionary<int, StoryFlowPlacementBranchAnchor[]>();

		private readonly HashSet<StoryFlowCharacterRuntimeComponent> _submittedRuntimes = new HashSet<StoryFlowCharacterRuntimeComponent>();

		private readonly HashSet<StoryFlowCharacterRuntimeComponent> _frameRuntimes = new HashSet<StoryFlowCharacterRuntimeComponent>();

		private readonly List<StoryFlowCharacterRuntimeComponent> _staleRuntimeBuffer = new List<StoryFlowCharacterRuntimeComponent>();

		public override string info => "站位层 Clip";

		public override string trackDisplayName => "StoryFlow 站位层轨道";

		protected override bool releaseOwnerFullyOnExit => (byte)(0) != 0;

		protected override bool earlyOutWhenNoClipCoverage => (byte)(0) != 0;

		protected override bool OnInitializeTrack()
		{
			return ((CutsceneTrack)(this)).root != null;
		}

		public void RefreshPlacementForClipLifecycle(float rootTime)
		{
			int num = 2;
			StoryFlowPlacementTrack storyFlowPlacementTrack3 = default;
			float num5 = default;
			StoryFlowPlacementTrack storyFlowPlacementTrack = default;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				StoryFlowPlacementTrack storyFlowPlacementTrack2;
				float num4;
				float num6;
				switch (num)
				{
				case 1:
					storyFlowPlacementTrack2 = storyFlowPlacementTrack3;
					num4 = num5;
					num6 = rootTime;
					goto IL_0069;
				case 3:
					storyFlowPlacementTrack2 = storyFlowPlacementTrack3;
					num4 = num5;
					num6 = ((Slate.IDirector)(((CutsceneTrack)(this)).root)).previousTime;
					goto IL_0069;
				case 0:
					{
						((StoryFlowSequencerTrackBase)(storyFlowPlacementTrack)).RequestTrackEvaluation((num2), (num3));
						return;
					}
					IL_0069:
					num3 = num6;
					num2 = num4;
					storyFlowPlacementTrack = storyFlowPlacementTrack2;
					num = 0;
					continue;
				}
				if (((CutsceneTrack)(this)).root == null)
				{
					num5 = rootTime;
					storyFlowPlacementTrack3 = this;
					num = 1;
				}
				else
				{
					num5 = rootTime;
					storyFlowPlacementTrack3 = this;
					num = 3;
				}
			}
		}

		protected override void OnEvaluateTrack(float rootTime, float previousTime)
		{
			((StoryFlowPlacementTrack)(this)).SubmitSceneAnchorForFrame((rootTime));
			bool flag = ((StoryFlowPlacementTrack)(this)).CollectBranchAnchors((rootTime), (List<StoryFlowPlacementBranchAnchor>)(_branchAnchors));
			StoryFlowTrackEvaluationSignals storyFlowTrackEvaluationSignals = ((StoryFlowTransitionDrivenTrackBase)(this)).ResolveTrackEvaluationSignals((rootTime), (previousTime));
			StoryFlowTransitionResolution storyFlowTransitionResolution = ((StoryFlowTransitionDrivenTrackBase)(this)).ResolveTransition((storyFlowTrackEvaluationSignals), (rootTime), ((((StoryFlowPlacementTrack)(this)).HasSharedIdentityWithLastFrame() ? ((byte)1) : ((byte)0))) != 0, (((byte)(1))) != 0);
			((StoryFlowPlacementTrack)(this)).PublishPlacementToActors((rootTime), (storyFlowTrackEvaluationSignals.effectivePreviousTime), (storyFlowTransitionResolution), ((flag ? ((byte)1) : ((byte)0))) != 0);
			StoryFlowTimelineStateKeyUtility.CopyClipKeys((IList<StoryFlowClipIdentity>)(_currentPlacementClipKeys), (List<StoryFlowClipIdentity>)(_lastPlacementClipKeys));
		}

		private bool HasSharedIdentityWithLastFrame()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 0:
					return StoryFlowTimelineStateKeyUtility.HasSharedClipIdentity((IList<StoryFlowClipIdentity>)(_lastPlacementClipKeys), (IList<StoryFlowClipIdentity>)(_currentPlacementClipKeys));
				}
				num = ((_lastPlacementClipKeys.Count != 0) ? 0 : 1);
			}
		}

		protected override void OnReleaseTrackOwner(bool fullRelease)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((StoryFlowPlacementTrack)(this)).ReleaseAllSubmittedRuntimes();
					_branchAnchors.Clear();
					_orderedClips.Clear();
					_anchorArraysBySlot.Clear();
					if (fullRelease)
					{
						break;
					}
					return;
				case 0:
					_currentPlacementClipKeys.Clear();
					_lastPlacementClipKeys.Clear();
					((StoryFlowTrackSamplingState)(_samplingState)).Reset();
					return;
				}
				num = 0;
			}
		}

		private void SubmitSceneAnchorForFrame(float rootTime)
		{
			int num = 2;
			StoryFlowPlacementTrack storyFlowPlacementTrack2 = default;
			List<StoryFlowPlacementClip> list2 = default;
			Func<StoryFlowPlacementClip, bool> func2 = default;
			StoryFlowPlacementClip storyFlowPlacementClip2 = default;
			int num2 = default;
			StoryFlowPlacementClip storyFlowPlacementClip = default;
			while (true)
			{
				StoryFlowPlacementTrack storyFlowPlacementTrack;
				List<StoryFlowPlacementClip> list;
				Func<StoryFlowPlacementClip, bool> func;
				switch (num)
				{
				case 7:
					((StoryFlowSequencerTrackBase)(storyFlowPlacementTrack2)).CollectBlendedClips<StoryFlowPlacementClip>((List<StoryFlowPlacementClip>)(list2), (Func<StoryFlowPlacementClip, bool>)(func2));
					storyFlowPlacementClip2 = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0039;
				case 3:
					storyFlowPlacementClip = _orderedClips[num2];
					if (rootTime >= ((Slate.ActionClip)(storyFlowPlacementClip)).startTime)
					{
						num = 4;
						break;
					}
					goto IL_00d8;
				case 0:
					num = ((num2 < _orderedClips.Count) ? 3 : 8);
					break;
				case 9:
					((StoryFlowSceneManager)(StoryFlowSceneManager.EnsureInstance())).SubmitSceneAnchor((string)(storyFlowPlacementClip2.sceneAnchorName), (StoryFlowSlateIdentityUtility.CreateClipIdentity((Slate.IDirector)(((CutsceneTrack)(this)).root), (Slate.IDirectable)(this), (Slate.IDirectable)(storyFlowPlacementClip2))));
					return;
				default:
					if (!StoryFlowSubmissionSourceRegistry.IsSubmissionAllowed((((StoryFlowSequencerTrackBase)(this)).submissionOwnerKey)))
					{
						return;
					}
					num = 1;
					break;
				case 8:
					if ((UnityEngine.Object)(storyFlowPlacementClip2) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					return;
				case 6:
					storyFlowPlacementTrack = storyFlowPlacementTrack2;
					list = list2;
					func = (<>c.<>9__25_0 = (StoryFlowPlacementClip clip) => ((StoryFlowConfigurableAssetRef<StoryFlowSequencer.StoryFlowPlacementPreset>)(clip.placementPresetRef)).isConfigured);
					goto IL_01d0;
				case 1:
					storyFlowPlacementTrack = this;
					list = _orderedClips;
					func = <>c.<>9__25_0;
					if (func == null)
					{
						func2 = func;
						list2 = list;
						storyFlowPlacementTrack2 = storyFlowPlacementTrack;
						num = 6;
						break;
					}
					goto IL_01d0;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0039;
				case 4:
					{
						if (rootTime < ((Slate.ActionClip)(storyFlowPlacementClip)).endTime)
						{
							storyFlowPlacementClip2 = storyFlowPlacementClip;
						}
						goto IL_00d8;
					}
					IL_00d8:
					num = 5;
					break;
					IL_01d0:
					func2 = func;
					list2 = list;
					storyFlowPlacementTrack2 = storyFlowPlacementTrack;
					num = 7;
					break;
					IL_0039:
					num = 0;
					break;
				}
			}
		}

		private bool CollectBranchAnchors(float rootTime, List<StoryFlowPlacementBranchAnchor> results)
		{
			int num = 7;
			StoryFlowPlacementClip storyFlowPlacementClip = default;
			int num2 = default;
			bool flag = default;
			float num3 = default;
			float num4 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					storyFlowPlacementClip = _orderedClips[num2];
					if (!(rootTime < ((Slate.ActionClip)(storyFlowPlacementClip)).startTime))
					{
						num = 3;
						continue;
					}
					goto IL_0147;
				case 6:
					flag = (byte)(1) != 0;
					num3 = Mathf.Clamp((ExprUtility.Subtract((rootTime), (((Slate.ActionClip)(storyFlowPlacementClip)).startTime))), (1913848805), (((Slate.ActionClip)(storyFlowPlacementClip)).length));
					num4 = ((StoryFlowBlendableDirectorActionClip)(storyFlowPlacementClip)).EvaluateWeight((num3));
					if (!(num4 <= 1913848805))
					{
						num = 0;
						continue;
					}
					goto IL_0147;
				case 3:
					if (!(rootTime >= ((Slate.ActionClip)(storyFlowPlacementClip)).endTime))
					{
						num = 6;
						continue;
					}
					goto IL_0147;
				case 5:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00d1;
				case 0:
				{
					float num5 = ((StoryFlowBlendableDirectorActionClip)(storyFlowPlacementClip)).GetActiveBlendDuration((num3));
					((StoryFlowPlacementClip)(storyFlowPlacementClip)).CollectBranchAnchors((rootTime), (num3), (num4), (num5), (num2), (List<StoryFlowPlacementBranchAnchor>)(results));
					_currentPlacementClipKeys.Add(StoryFlowSlateIdentityUtility.CreateClipIdentity((Slate.IDirector)(((CutsceneTrack)(this)).root), (Slate.IDirectable)(this), (Slate.IDirectable)(storyFlowPlacementClip)));
					goto IL_0147;
				}
				case 4:
					((StoryFlowPlacementTrack)(this)).CollectDefaultWorldOriginAnchors((rootTime), (((StoryFlowPlacementTrack)(this)).ResolveDefaultPlacementStartTime((rootTime))), (List<StoryFlowPlacementBranchAnchor>)(results));
					_currentPlacementClipKeys.Add(StoryFlowSlateIdentityUtility.CreateUncoveredRegionClipIdentity((Slate.IDirector)(((CutsceneTrack)(this)).root), (Slate.IDirectable)(this)));
					break;
				default:
					results.Clear();
					_currentPlacementClipKeys.Clear();
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = 0;
					goto IL_00d1;
				case 2:
					{
						if (num2 < _orderedClips.Count)
						{
							num = 1;
							continue;
						}
						if (!flag)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_0147:
					num = 5;
					continue;
					IL_00d1:
					num = 2;
					continue;
				}
				break;
			}
			return flag;
		}

		private unsafe void PublishPlacementToActors(float rootTime, float previousTime, StoryFlowTransitionResolution transition, bool hasRealClipCoverage)
		{
			switch (0)
			{
			}
			((StoryFlowPlacementTrack)(this)).GroupAnchorsBySlot((Dictionary<int, List<StoryFlowPlacementBranchAnchor>>)(_anchorsBySlot), (List<StoryFlowPlacementBranchAnchor>)(_branchAnchors));
			((HashSet<StoryFlowCharacterRuntimeComponent>)(_frameRuntimes)).Clear();
			Dictionary<int, List<StoryFlowPlacementBranchAnchor>>.Enumerator enumerator = _anchorsBySlot.GetEnumerator();
			try
			{
				int key = default;
				GameObject gameObject = default;
				List<StoryFlowPlacementBranchAnchor> value = default;
				StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent = default;
				while (true)
				{
					IL_007d:
					int num = 5;
					while (true)
					{
						switch (num)
						{
						case 3:
							if (StoryFlowCharacterManager.TryResolveActorBySlotIdSafe((key), out *(GameObject*)((UIntPtr)(&gameObject))))
							{
								num = 1;
								continue;
							}
							break;
						case 1:
							if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
							{
								num = 4;
								continue;
							}
							break;
						case 2:
						{
							StoryFlowTransformSourceKey sourceKey = StoryFlowMotionWarpKeyFactory.CreateTransformSourceKey((StoryFlowTransformSourceCategory)(1), (key), (ExprUtility.Multiply((-1691519837), (0))));
							StoryFlowPlacementSubmission storyFlowPlacementSubmission = new StoryFlowPlacementSubmission(sourceInfo: new StoryFlowTransformSourceInfo((StoryFlowTransformSourceCategory)(1), ((CutsceneTrack)(this)).name, this, sourceKey), sourceId: ((StoryFlowSequencerTrackBase)(this)).GetFrameSourceId((0)), rootTime: rootTime, previousRootTime: previousTime, transitionMode: transition.mode, branchAnchors: ((StoryFlowPlacementTrack)(this)).GetOrUpdateSlotAnchorArray((key), (List<StoryFlowPlacementBranchAnchor>)(value)), lifecyclePolicy: (StoryFlowTransformLifecyclePolicy)(0), transitionDuration: transition.transitionDuration, transitionCurve: ((StoryFlowTransitionDrivenTrackBase)(this)).jumpTransitionCurve, hasRealClipCoverage: hasRealClipCoverage);
							((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).SubmitPlacement((storyFlowPlacementSubmission), (this));
							((HashSet<StoryFlowCharacterRuntimeComponent>)(_frameRuntimes)).Add((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent));
							break;
						}
						case 4:
							storyFlowCharacterRuntimeComponent = StoryFlowCharacterRuntimeComponent.GetOrAdd((GameObject)(gameObject));
							if (!(UnityEngine.Object)(storyFlowCharacterRuntimeComponent) == (UnityEngine.Object)(null))
							{
								num = 2;
								continue;
							}
							break;
						case 5:
							if (enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							goto end_IL_0059;
						default:
						{
							KeyValuePair<int, List<StoryFlowPlacementBranchAnchor>> current = enumerator.Current;
							key = current.Key;
							value = current.Value;
							if (value.Count != 0)
							{
								num = 3;
								continue;
							}
							break;
						}
						}
						goto IL_007d;
						continue;
						end_IL_0059:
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
			}
			((StoryFlowPlacementTrack)(this)).ReleasePlacementFromStaleRuntimes();
		}

		private StoryFlowPlacementBranchAnchor[] GetOrUpdateSlotAnchorArray(int slotId, List<StoryFlowPlacementBranchAnchor> slotAnchors)
		{
			int num;
			if (slotAnchors != null)
			{
				num = slotAnchors.Count;
				goto IL_012b;
			}
			int num2 = 4;
			goto IL_000b;
			IL_012b:
			int num3 = num;
			num2 = 5;
			goto IL_000b;
			IL_000b:
			int num5 = default;
			StoryFlowPlacementBranchAnchor[] value = default;
			int num4 = default;
			while (true)
			{
				switch (num2)
				{
				case 6:
					num5 = 0;
					goto IL_0108;
				case 7:
					value = new StoryFlowPlacementBranchAnchor[num4];
					_anchorArraysBySlot[slotId] = value;
					goto IL_0120;
				case 1:
					if (value.Length != num4)
					{
						goto IL_00c2;
					}
					goto IL_0120;
				case 2:
					if (num5 < num4)
					{
						num2 = 0;
						continue;
					}
					return value;
				case 0:
					value[num5] = slotAnchors[num5];
					num5 += 1;
					goto IL_0108;
				case 3:
					if (_anchorArraysBySlot.TryGetValue(slotId, out value) && value != null)
					{
						num2 = 1;
						continue;
					}
					goto IL_00c2;
				case 5:
					{
						num4 = num3;
						if (num4 <= 0)
						{
							return null;
						}
						num2 = 3;
						continue;
					}
					IL_00c2:
					num2 = 7;
					continue;
					IL_0120:
					num2 = 6;
					continue;
					IL_0108:
					num2 = 2;
					continue;
				}
				break;
			}
			num = 0;
			goto IL_012b;
		}

		private unsafe void ReleasePlacementFromStaleRuntimes()
		{
			switch (0)
			{
			default:
			{
				_staleRuntimeBuffer.Clear();
				HashSet<StoryFlowCharacterRuntimeComponent>.Enumerator enumerator = _submittedRuntimes.GetEnumerator();
				int num;
				try
				{
					StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent = default;
					while (true)
					{
						IL_005b:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!((HashSet<StoryFlowCharacterRuntimeComponent>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									goto end_IL_003d;
								}
								num = 2;
								continue;
							case 1:
								_staleRuntimeBuffer.Add(storyFlowCharacterRuntimeComponent);
								break;
							default:
								storyFlowCharacterRuntimeComponent = ((HashSet<StoryFlowCharacterRuntimeComponent>.Enumerator*)((nint)(&enumerator)))->Current;
								if (!((HashSet<StoryFlowCharacterRuntimeComponent>)(_frameRuntimes)).Contains((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)))
								{
									num = 1;
									continue;
								}
								break;
							}
							goto IL_005b;
							continue;
							end_IL_003d:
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
				num = 1;
				int num2 = default;
				StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent3 = default;
				while (true)
				{
					switch (num)
					{
					default:
						num2 = 0;
						goto IL_0188;
					case 5:
						num = ((num2 < _staleRuntimeBuffer.Count) ? 0 : 2);
						break;
					case 0:
						storyFlowCharacterRuntimeComponent3 = _staleRuntimeBuffer[num2];
						if ((UnityEngine.Object)(storyFlowCharacterRuntimeComponent3) != (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_0104;
					case 3:
						((HashSet<StoryFlowCharacterRuntimeComponent>)(_submittedRuntimes)).Remove((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent3));
						num2 += 1;
						goto IL_0188;
					case 4:
						((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent3)).ReleaseOwner((this));
						goto IL_0104;
					case 2:
						{
							enumerator = _frameRuntimes.GetEnumerator();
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
											if (((HashSet<StoryFlowCharacterRuntimeComponent>.Enumerator*)((nint)(&enumerator)))->MoveNext())
											{
												num = 0;
												continue;
											}
											return;
										}
										break;
									}
									StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent2 = ((HashSet<StoryFlowCharacterRuntimeComponent>.Enumerator*)((nint)(&enumerator)))->Current;
									((HashSet<StoryFlowCharacterRuntimeComponent>)(_submittedRuntimes)).Add((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent2));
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
						IL_0188:
						num = 5;
						break;
						IL_0104:
						num = 3;
						break;
					}
				}
			}
			}
		}

		private unsafe void ReleaseAllSubmittedRuntimes()
		{
			switch (0)
			{
			}
			HashSet<StoryFlowCharacterRuntimeComponent>.Enumerator enumerator = _submittedRuntimes.GetEnumerator();
			try
			{
				StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent = default;
				while (true)
				{
					IL_008f:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						default:
							storyFlowCharacterRuntimeComponent = ((HashSet<StoryFlowCharacterRuntimeComponent>.Enumerator*)((nint)(&enumerator)))->Current;
							if ((UnityEngine.Object)(storyFlowCharacterRuntimeComponent) != (UnityEngine.Object)(null))
							{
								num = 1;
								continue;
							}
							break;
						case 0:
							if (((HashSet<StoryFlowCharacterRuntimeComponent>.Enumerator*)((nint)(&enumerator)))->MoveNext())
							{
								num = 2;
								continue;
							}
							goto end_IL_002e;
						case 1:
							((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).ReleaseOwner((this));
							break;
						}
						goto IL_008f;
						continue;
						end_IL_002e:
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
			}
			((HashSet<StoryFlowCharacterRuntimeComponent>)(_submittedRuntimes)).Clear();
			((HashSet<StoryFlowCharacterRuntimeComponent>)(_frameRuntimes)).Clear();
		}

		private void CollectDefaultWorldOriginAnchors(float rootTime, float defaultStartTime, List<StoryFlowPlacementBranchAnchor> results)
		{
			IReadOnlyList<StoryFlowPlacementSlotOption> readOnlyList = default;
			float localTime = default;
			int num2 = default;
			int slotId = default;
						goto __obf_state_396_default;
			__obf_state_396_default:
				readOnlyList = StoryFlowSequencerConfigManager.GetPlacementSlotOptions();
				if (readOnlyList == null)
				{
					return;
				}
				goto __obf_state_396_0;
			__obf_state_396_0:
				localTime = Mathf.Max((1913848805), (ExprUtility.Subtract((rootTime), (defaultStartTime))));
				num2 = 0;
				goto IL_0047;
			__obf_state_396_1:
				{
					StoryFlowPlacementBranchKey branchKey = StoryFlowMotionWarpKeyFactory.CreatePlacementBranchKey((slotId), (StoryFlowSequencer.StoryFlowPlacementPreset)(null), (-1), (num2));
					StoryFlowTransformSourceKey sourceKey = StoryFlowMotionWarpKeyFactory.CreateTransformSourceKey((StoryFlowTransformSourceCategory)(1), (slotId), (-1));
					results.Add(new StoryFlowPlacementBranchAnchor(sourceInfo: new StoryFlowTransformSourceInfo((StoryFlowTransformSourceCategory)(1), "默认世界原点站位", null, sourceKey), branchKey: branchKey, anchorState: DefaultWorldOriginAnchorState, rootTime: rootTime, localTime: localTime, weight: 1908845755, blendDuration: 1913848805));
					goto IL_0028;
				}
			__obf_state_396_3:
				slotId = readOnlyList[num2].slotId;
				if (slotId > 0)
				{
					goto __obf_state_396_1;
				}
				goto IL_0028;
			__obf_state_396_5:
				num2 += 1;
				goto IL_0047;
			__obf_state_396_2:
				{
					if (num2 < readOnlyList.Count)
					{
						goto __obf_state_396_3;
					}
					return;
				}
			IL_0047:
				goto __obf_state_396_2;
			IL_0028:
				goto __obf_state_396_5;


		}

		private float ResolveDefaultPlacementStartTime(float rootTime)
		{
			int num3 = default;
			float num2 = default;
			StoryFlowPlacementClip storyFlowPlacementClip = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (num3 < _orderedClips.Count)
					{
						num = 1;
						continue;
					}
					return num2;
				case 3:
					num3 += 1;
					goto IL_0022;
				case 1:
					storyFlowPlacementClip = _orderedClips[num3];
					if (((Slate.ActionClip)(storyFlowPlacementClip)).endTime <= rootTime)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = 1913848805;
					num3 = 0;
					goto IL_0022;
				case 0:
					{
						num2 = Mathf.Max((num2), (((Slate.ActionClip)(storyFlowPlacementClip)).endTime));
						break;
					}
					IL_0022:
					num = 4;
					continue;
				}
				num = 3;
			}
		}

		private unsafe void GroupAnchorsBySlot(Dictionary<int, List<StoryFlowPlacementBranchAnchor>> bySlot, List<StoryFlowPlacementBranchAnchor> anchors)
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, List<StoryFlowPlacementBranchAnchor>>.Enumerator enumerator = bySlot.GetEnumerator();
				int num;
				try
				{
					while (true)
					{
						IL_0054:
						num = 1;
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
								goto end_IL_002d;
							}
							enumerator.Current.Value.Clear();
							goto IL_0054;
							continue;
							end_IL_002d:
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
				num = 4;
				List<StoryFlowPlacementBranchAnchor> value = default;
				StoryFlowPlacementBranchAnchor item = default;
				int num2 = default;
								goto __obf_state_397_2;
				__obf_state_397_3:
					value.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0108;
				__obf_state_397_1:
					if (num2 >= anchors.Count)
					{
						return;
					}
					goto __obf_state_397_0;
				__obf_state_397_0:
					item = anchors[num2];
					if (!bySlot.TryGetValue(((StoryFlowPlacementBranchAnchor*)((nint)(&item)))->slotId, out value))
					{
						goto __obf_state_397_2;
					}
					goto IL_00ff;
				__obf_state_397_2:
					value = new List<StoryFlowPlacementBranchAnchor>();
					bySlot[((StoryFlowPlacementBranchAnchor*)((nint)(&item)))->slotId] = value;
					goto IL_00ff;
				__obf_state_397_default:
					{
						num2 = 0;
						goto IL_0108;
					}
				IL_00ff:
					goto __obf_state_397_3;
				IL_0108:
					goto __obf_state_397_1;


			}
			}
		}
	}
}
