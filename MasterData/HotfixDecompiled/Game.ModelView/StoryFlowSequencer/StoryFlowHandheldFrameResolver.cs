namespace StoryFlowSequencer
{
	internal sealed class StoryFlowHandheldFrameResolver
	{
		private struct SlotWinner
		{
			public StoryFlowHandheldSlotState slotState;

			public IList<StoryFlowAnimationClipState> objectAnimationStates;

			public IList<StoryFlowAnimationClipState> handOverrideClipStates;

			public StoryFlowFrameSourceId sourceId;

			public StoryFlowHandheldSourceKind sourceKind;

			public int submitOrder;

			public float rootTime;

			public StoryFlowTransitionMode transitionMode;

			public float transitionDuration;

			public AnimationCurve transitionCurve;
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<StoryFlowResolvedHandheldSlotFrame> <>9__12_0;

			internal int <BuildResolvedSlots>b__12_0(StoryFlowResolvedHandheldSlotFrame left, StoryFlowResolvedHandheldSlotFrame right)
			{
				int slotId = left.slotId;
				return slotId.CompareTo(right.slotId);
			}
		}

		private readonly Dictionary<int, SlotWinner> _slotWinners = new Dictionary<int, SlotWinner>();

		private readonly List<StoryFlowResolvedHandheldSlotFrame> _resolvedSlots = new List<StoryFlowResolvedHandheldSlotFrame>();

		private readonly List<StoryFlowAnimationClipState> _derivedRightStates = new List<StoryFlowAnimationClipState>();

		private readonly List<StoryFlowAnimationClipState> _derivedLeftStates = new List<StoryFlowAnimationClipState>();

		private StoryFlowResolvedHandheldFrame _resolvedFrame;

		public StoryFlowResolvedHandheldFrame resolvedFrame => _resolvedFrame;

		public void Resolve(Dictionary<object, StoryFlowHandheldContext.StoredHandheldSubmission>.ValueCollection storedSubmissions)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					_slotWinners.Clear();
					if (storedSubmissions != null)
					{
						goto IL_0031;
					}
					break;
				case 0:
				{
					Dictionary<object, StoryFlowHandheldContext.StoredHandheldSubmission>.ValueCollection.Enumerator enumerator = storedSubmissions.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0083:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0048;
									}
									num = 0;
									continue;
								}
								StoryFlowHandheldContext.StoredHandheldSubmission current = enumerator.Current;
								((StoryFlowHandheldFrameResolver)(this)).CollectSubmission((current));
								goto IL_0083;
								continue;
								end_IL_0048:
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
					break;
				}
				}
				break;
				IL_0031:
				num = 0;
			}
			switch (0)
			{
			}
			((StoryFlowHandheldFrameResolver)(this)).BuildResolvedSlots();
			_resolvedFrame = new StoryFlowResolvedHandheldFrame(_resolvedSlots, ((StoryFlowHandheldFrameResolver)(this)).BuildDerivedOverride((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0), ((StoryFlowHandheldFrameResolver)(this)).BuildDerivedOverride((((byte)(0))) != 0));
		}

		public void Clear()
		{
			_slotWinners.Clear();
			_resolvedSlots.Clear();
			_derivedRightStates.Clear();
			_derivedLeftStates.Clear();
			_resolvedFrame = default;
		}

		private unsafe void CollectSubmission(StoryFlowHandheldContext.StoredHandheldSubmission stored)
		{
			int num = 7;
			StoryFlowHandheldSlotState slotState = default;
			SlotWinner value = default;
			int num3 = default;
			int num4 = default;
			StoryFlowHandheldSubmission submission = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 6:
					num = (_slotWinners.TryGetValue(slotState.slotId, out value) ? 1 : 8);
					continue;
				case 3:
					num3 += 1;
					goto IL_010c;
				case 0:
					if (num4 != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00e9;
				default:
					submission = stored.submission;
					if (submission.slotStates != null)
					{
						num = 5;
						continue;
					}
					return;
				case 2:
					if (num3 >= submission.slotStates.Count)
					{
						return;
					}
					num = 9;
					continue;
				case 9:
					slotState = submission.slotStates[num3];
					if (((StoryFlowHandheldSlotState*)((nint)(&slotState)))->hasHandheld)
					{
						num = 6;
						continue;
					}
					goto IL_00e9;
				case 5:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_010c;
				case 8:
					num2 = 1;
					break;
				case 1:
					num2 = (StoryFlowHandheldFrameResolver.IsPreferred((StoryFlowHandheldSourceKind)((int)submission.sourceKind), (stored.submitOrder), (value)) ? 1 : 0);
					break;
				case 4:
					{
						_slotWinners[slotState.slotId] = new SlotWinner
						{
							slotState = slotState,
							objectAnimationStates = submission.objectAnimationStates,
							handOverrideClipStates = submission.handOverrideClipStates,
							sourceId = submission.sourceId,
							sourceKind = submission.sourceKind,
							submitOrder = stored.submitOrder,
							rootTime = submission.rootTime,
							transitionMode = submission.transitionMode,
							transitionDuration = submission.transitionDuration,
							transitionCurve = submission.transitionCurve
						};
						goto IL_00e9;
					}
					IL_00e9:
					num = 3;
					continue;
					IL_010c:
					num = 2;
					continue;
				}
				num4 = num2;
				num = 0;
			}
		}

		private static bool IsPreferred(StoryFlowHandheldSourceKind candidateKind, int candidateOrder, SlotWinner current)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return candidateKind < current.sourceKind;
				case 2:
					return ((candidateOrder < current.submitOrder) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				}
				num = ((candidateKind == current.sourceKind) ? 2 : 0);
			}
		}

		private void BuildResolvedSlots()
		{
			switch (0)
			{
			default:
			{
				_resolvedSlots.Clear();
				Dictionary<int, SlotWinner>.Enumerator enumerator = _slotWinners.GetEnumerator();
				int num;
				try
				{
					while (true)
					{
						IL_004b:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0039;
								}
								num = 1;
								continue;
							}
							KeyValuePair<int, SlotWinner> current = enumerator.Current;
							_resolvedSlots.Add(new StoryFlowResolvedHandheldSlotFrame(current.Key, current.Value.slotState, current.Value.objectAnimationStates, current.Value.handOverrideClipStates, current.Value.sourceId, current.Value.sourceKind, current.Value.transitionMode, current.Value.transitionDuration, current.Value.transitionCurve));
							goto IL_004b;
							continue;
							end_IL_0039:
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
				List<StoryFlowResolvedHandheldSlotFrame> list = default;
				Comparison<StoryFlowResolvedHandheldSlotFrame> comparison = default;
				while (true)
				{
					List<StoryFlowResolvedHandheldSlotFrame> list2;
					Comparison<StoryFlowResolvedHandheldSlotFrame> comparison2;
					switch (num)
					{
					case 2:
						list2 = list;
						comparison2 = (<>c.<>9__12_0 = (StoryFlowResolvedHandheldSlotFrame left, StoryFlowResolvedHandheldSlotFrame right) =>
						{
							int slotId = left.slotId;
							return slotId.CompareTo(right.slotId);
						});
						goto IL_0170;
					default:
						list2 = _resolvedSlots;
						comparison2 = <>c.<>9__12_0;
						if (comparison2 == null)
						{
							comparison = comparison2;
							list = list2;
							num = 2;
							break;
						}
						goto IL_0170;
					case 1:
						{
							list.Sort(comparison);
							return;
						}
						IL_0170:
						comparison = comparison2;
						list = list2;
						num = 1;
						break;
					}
				}
			}
			}
		}

		private unsafe StoryFlowHandOverrideSubmission? BuildDerivedOverride(bool isRight)
		{
			int num;
			if (isRight)
			{
				num = 0;
				goto IL_0009;
			}
			int num2 = 2;
			goto IL_003c;
			IL_0009:
			int num3 = default;
			switch (num)
			{
			case 1:
			{
				StoryFlowHandOverrideTargets storyFlowHandOverrideTargets = (StoryFlowHandOverrideTargets)num3;
				SlotWinner? slotWinner = null;
				int num4 = 0;
				Dictionary<int, SlotWinner>.Enumerator enumerator = _slotWinners.GetEnumerator();
				try
				{
					KeyValuePair<int, SlotWinner> current = default;
					StoryFlowHandheldHandOverrideConfig handOverride = default;
					while (true)
					{
						IL_0137:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 7:
								slotWinner = current.Value;
								num4 = current.Key;
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 6;
									continue;
								}
								goto end_IL_0077;
							case 2:
								if (current.Value.sourceKind >= slotWinner.Value.sourceKind)
								{
									num = 4;
									continue;
								}
								goto IL_00f3;
							default:
								current = enumerator.Current;
								handOverride = current.Value.slotState.handOverride;
								if (((StoryFlowHandheldHandOverrideConfig*)((nint)(&handOverride)))->hasOverride)
								{
									num = 3;
									continue;
								}
								break;
							case 5:
								if (current.Key >= num4)
								{
									break;
								}
								goto IL_00f3;
							case 1:
								if (slotWinner.HasValue)
								{
									num = 2;
									continue;
								}
								goto IL_00f3;
							case 3:
								if (((StoryFlowHandOverrideTargets)((int)handOverride.targetHands)).Includes((StoryFlowHandOverrideTargets)((int)storyFlowHandOverrideTargets)))
								{
									num = 1;
									continue;
								}
								break;
							case 4:
								{
									if (current.Value.sourceKind == slotWinner.Value.sourceKind)
									{
										num = 5;
										continue;
									}
									break;
								}
								IL_00f3:
								num = 7;
								continue;
							}
							goto IL_0137;
							continue;
							end_IL_0077:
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
				StoryFlowFrameSourceId storyFlowFrameSourceId2 = default;
				float num6 = default;
				float num8 = default;
				List<StoryFlowAnimationClipState> list = default;
				List<StoryFlowAnimationClipState> list3 = default;
				SlotWinner value = default;
				StoryFlowFrameSourceId sourceId = default;
				float rootTime = default;
				float previousRootTime = default;
				object obj = default;
				while (true)
				{
					StoryFlowFrameSourceId storyFlowFrameSourceId;
					float num5;
					float num7;
					string text;
					List<StoryFlowAnimationClipState> list2;
					switch (num)
					{
					case 1:
						return null;
					default:
						num = (slotWinner.HasValue ? 4 : 1);
						break;
					case 3:
						storyFlowFrameSourceId = storyFlowFrameSourceId2;
						num5 = num6;
						num7 = num8;
						text = "Handheld→Left";
						goto IL_0317;
					case 5:
					{
						list = list3;
						StoryFlowAnimationStateUtility.CopyStateRange((IList<StoryFlowAnimationClipState>)(value.handOverrideClipStates), (value.slotState.handOverride.clipStateStart), (value.slotState.handOverride.clipStateCount), (List<StoryFlowAnimationClipState>)(list));
						StoryFlowFrameSourceId sourceId2 = value.sourceId;
						float rootTime2 = value.rootTime;
						float rootTime3 = value.rootTime;
						if (!isRight)
						{
							num8 = rootTime3;
							num6 = rootTime2;
							storyFlowFrameSourceId2 = sourceId2;
							num = 3;
						}
						else
						{
							num8 = rootTime3;
							num6 = rootTime2;
							storyFlowFrameSourceId2 = sourceId2;
							num = 2;
						}
						break;
					}
					case 4:
						value = slotWinner.Value;
						if (isRight)
						{
							list2 = _derivedRightStates;
							goto IL_02e5;
						}
						num = 6;
						break;
					case 6:
						list2 = _derivedLeftStates;
						goto IL_02e5;
					case 2:
						storyFlowFrameSourceId = storyFlowFrameSourceId2;
						num5 = num6;
						num7 = num8;
						text = "Handheld→Right";
						goto IL_0317;
					case 7:
						{
							return new StoryFlowHandOverrideSubmission(sourceId, rootTime, previousRootTime, StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(obj)), StoryFlowHandheldFrameResolver.MapDerivedSourceKind((StoryFlowHandheldSourceKind)((int)value.sourceKind)), storyFlowHandOverrideTargets, list, 1908845755, value.transitionMode, value.transitionDuration, value.transitionCurve);
						}
						IL_0317:
						obj = text;
						previousRootTime = num7;
						rootTime = num5;
						sourceId = storyFlowFrameSourceId;
						num = 7;
						break;
						IL_02e5:
						list3 = list2;
						num = 5;
						break;
					}
				}
			}
			}
			num2 = 1;
			goto IL_003c;
			IL_003c:
			num3 = num2;
			num = 1;
			goto IL_0009;
		}

		private static StoryFlowHandOverrideSourceKind MapDerivedSourceKind(StoryFlowHandheldSourceKind sourceKind)
		{
			if (sourceKind != StoryFlowHandheldSourceKind.Track)
			{
				return (StoryFlowHandOverrideSourceKind)2;
			}
			return 0 switch
			{
				_ => (StoryFlowHandOverrideSourceKind)ExprUtility.Xor((-2097817526), (-2097817525)), 
			};
		}
	}
}
