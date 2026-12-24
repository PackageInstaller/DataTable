namespace StoryFlowSequencer
{
	internal sealed class StoryFlowHandOverrideFrameResolver
	{
		private StoryFlowResolvedHandOverrideFrame _resolvedFrame;

		public StoryFlowResolvedHandOverrideFrame resolvedFrame => _resolvedFrame;

		public unsafe void Resolve(Dictionary<object, StoryFlowHandOverrideContext.StoredHandOverrideSubmission>.ValueCollection storedSubmissions, StoryFlowHandOverrideSubmission? derivedRight, StoryFlowHandOverrideSubmission? derivedLeft)
		{
			object obj = default;
			StoryFlowHandOverrideSubmission? storyFlowHandOverrideSubmission = StoryFlowHandOverrideFrameResolver.FindStoreWinner((Dictionary<object, StoryFlowHandOverrideContext.StoredHandOverrideSubmission>.ValueCollection)(storedSubmissions), (StoryFlowHandOverrideTargets)(1), out *(object*)((UIntPtr)(&obj)));
			object obj2 = default;
			StoryFlowHandOverrideSubmission? storyFlowHandOverrideSubmission2 = StoryFlowHandOverrideFrameResolver.FindStoreWinner((Dictionary<object, StoryFlowHandOverrideContext.StoredHandOverrideSubmission>.ValueCollection)(storedSubmissions), (StoryFlowHandOverrideTargets)(2), out *(object*)((UIntPtr)(&obj2)));
			object obj3 = default;
			StoryFlowHandOverrideSubmission? storyFlowHandOverrideSubmission3 = StoryFlowHandOverrideFrameResolver.FindLatestEmptyState((Dictionary<object, StoryFlowHandOverrideContext.StoredHandOverrideSubmission>.ValueCollection)(storedSubmissions), out *(object*)((UIntPtr)(&obj3)));
			_resolvedFrame = new StoryFlowResolvedHandOverrideFrame(StoryFlowHandOverrideFrameResolver.ResolveHand((storyFlowHandOverrideSubmission), (obj), (derivedRight), (storyFlowHandOverrideSubmission3), (obj3)), StoryFlowHandOverrideFrameResolver.ResolveHand((storyFlowHandOverrideSubmission2), (obj2), (derivedLeft), (storyFlowHandOverrideSubmission3), (obj3)));
		}

		public void Clear()
		{
			_resolvedFrame = default;
		}

		private unsafe static StoryFlowHandOverrideSubmission? FindStoreWinner(Dictionary<object, StoryFlowHandOverrideContext.StoredHandOverrideSubmission>.ValueCollection storedSubmissions, StoryFlowHandOverrideTargets hand, out object owner)
		{
			int num = 2;
			StoryFlowHandOverrideSubmission? result = default;
			int num2 = default;
			StoryFlowHandOverrideContext.StoredHandOverrideSubmission current = default;
			StoryFlowHandOverrideSubmission submission = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return null;
				default:
					result = null;
					num2 = -2147483648;
					owner = null;
					num = ((storedSubmissions == null) ? 1 : 0);
					break;
				case 0:
				{
					Dictionary<object, StoryFlowHandOverrideContext.StoredHandOverrideSubmission>.ValueCollection.Enumerator enumerator = storedSubmissions.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (current.submitOrder < num2)
									{
										break;
									}
									goto IL_008b;
								default:
									current = enumerator.Current;
									submission = current.submission;
									if (StoryFlowHandOverrideFrameResolver.CoversHand(in *(StoryFlowHandOverrideSubmission*)((UIntPtr)(&submission)), (StoryFlowHandOverrideTargets)((int)hand)))
									{
										num = 4;
										continue;
									}
									break;
								case 1:
									if (result.HasValue)
									{
										num = 0;
										continue;
									}
									goto IL_008b;
								case 3:
									result = submission;
									owner = current.owner;
									num2 = current.submitOrder;
									break;
								case 4:
									if (((StoryFlowHandOverrideSubmission*)((nint)(&submission)))->hasOverride)
									{
										num = 1;
										continue;
									}
									break;
								case 2:
									{
										if (enumerator.MoveNext())
										{
											num = 5;
											continue;
										}
										return result;
									}
									IL_008b:
									num = 3;
									continue;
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

		private unsafe static StoryFlowHandOverrideHandFrame ResolveHand(StoryFlowHandOverrideSubmission? storeWinner, object storeWinnerOwner, StoryFlowHandOverrideSubmission? derived, StoryFlowHandOverrideSubmission? latestEmptyState, object emptyStateOwner)
		{
			int num = 9;
			StoryFlowHandOverrideSubmission? storyFlowHandOverrideSubmission = default;
			StoryFlowHandOverrideSubmission? storyFlowHandOverrideSubmission2 = default;
			int num3 = default;
			StoryFlowFrameSourceId storyFlowFrameSourceId2 = default;
			int num5 = default;
			IList<StoryFlowAnimationClipState> list2 = default;
			float num7 = default;
			int num9 = default;
			float num11 = default;
			AnimationCurve animationCurve2 = default;
			float num13 = default;
			float num15 = default;
			int hasOverride = default;
			StoryFlowFrameSourceId sourceId = default;
			int sourceKind = default;
			IList<StoryFlowAnimationClipState> clipStates = default;
			float weight = default;
			int transitionMode = default;
			float transitionDuration = default;
			AnimationCurve transitionCurve = default;
			float rootTime = default;
			float previousRootTime = default;
			object owner = default;
			while (true)
			{
				int num2;
				StoryFlowFrameSourceId storyFlowFrameSourceId;
				int num4;
				IList<StoryFlowAnimationClipState> list;
				float num6;
				int num8;
				float num10;
				AnimationCurve animationCurve;
				float num12;
				float num14;
				object obj;
				switch (num)
				{
				case 6:
					return StoryFlowHandOverrideHandFrame.WithoutOverride();
				case 8:
				{
					StoryFlowHandOverrideSubmission value2 = latestEmptyState.Value;
					return StoryFlowHandOverrideHandFrame.WithoutOverride((StoryFlowTransitionMode)((int)value2.transitionMode), (value2.transitionDuration), (AnimationCurve)(value2.transitionCurve), (emptyStateOwner));
				}
				case 7:
					storyFlowHandOverrideSubmission = storyFlowHandOverrideSubmission2;
					if (storyFlowHandOverrideSubmission.HasValue)
					{
						num = 4;
						break;
					}
					goto IL_0058;
				case 5:
					num2 = num3;
					storyFlowFrameSourceId = storyFlowFrameSourceId2;
					num4 = num5;
					list = list2;
					num6 = num7;
					num8 = num9;
					num10 = num11;
					animationCurve = animationCurve2;
					num12 = num13;
					num14 = num15;
					obj = storeWinnerOwner;
					goto IL_01e2;
				default:
					storyFlowHandOverrideSubmission2 = storeWinner ?? derived;
					num = 7;
					break;
				case 2:
				{
					StoryFlowHandOverrideSubmission value3 = storyFlowHandOverrideSubmission.Value;
					int num16 = ExprUtility.Xor((-2097817526), (-2097817525));
					StoryFlowFrameSourceId sourceId2 = value3.sourceId;
					StoryFlowHandOverrideSourceKind sourceKind2 = value3.sourceKind;
					IList<StoryFlowAnimationClipState> clipStates2 = value3.clipStates;
					float weight2 = value3.weight;
					StoryFlowTransitionMode transitionMode2 = value3.transitionMode;
					float transitionDuration2 = value3.transitionDuration;
					AnimationCurve transitionCurve2 = value3.transitionCurve;
					float rootTime2 = value3.rootTime;
					float previousRootTime2 = value3.previousRootTime;
					if (!storeWinner.HasValue)
					{
						num15 = previousRootTime2;
						num13 = rootTime2;
						animationCurve2 = transitionCurve2;
						num11 = transitionDuration2;
						num9 = (int)transitionMode2;
						num7 = weight2;
						list2 = clipStates2;
						num5 = (int)sourceKind2;
						storyFlowFrameSourceId2 = sourceId2;
						num3 = num16;
						num = 1;
					}
					else
					{
						num15 = previousRootTime2;
						num13 = rootTime2;
						animationCurve2 = transitionCurve2;
						num11 = transitionDuration2;
						num9 = (int)transitionMode2;
						num7 = weight2;
						list2 = clipStates2;
						num5 = (int)sourceKind2;
						storyFlowFrameSourceId2 = sourceId2;
						num3 = num16;
						num = 5;
					}
					break;
				}
				case 1:
					num2 = num3;
					storyFlowFrameSourceId = storyFlowFrameSourceId2;
					num4 = num5;
					list = list2;
					num6 = num7;
					num8 = num9;
					num10 = num11;
					animationCurve = animationCurve2;
					num12 = num13;
					num14 = num15;
					obj = null;
					goto IL_01e2;
				case 3:
					num = (latestEmptyState.HasValue ? 8 : 6);
					break;
				case 4:
				{
					StoryFlowHandOverrideSubmission value = storyFlowHandOverrideSubmission.Value;
					if (((StoryFlowHandOverrideSubmission*)((nint)(&value)))->hasOverride)
					{
						num = 2;
						break;
					}
					goto IL_0058;
				}
				case 0:
					{
						return new StoryFlowHandOverrideHandFrame((byte)hasOverride != 0, sourceId, (StoryFlowHandOverrideSourceKind)sourceKind, clipStates, weight, (StoryFlowTransitionMode)transitionMode, transitionDuration, transitionCurve, rootTime, previousRootTime, owner);
					}
					IL_01e2:
					owner = obj;
					previousRootTime = num14;
					rootTime = num12;
					transitionCurve = animationCurve;
					transitionDuration = num10;
					transitionMode = num8;
					weight = num6;
					clipStates = list;
					sourceKind = num4;
					sourceId = storyFlowFrameSourceId;
					hasOverride = num2;
					num = 0;
					break;
					IL_0058:
					num = 3;
					break;
				}
			}
		}

		private unsafe static StoryFlowHandOverrideSubmission? FindLatestEmptyState(Dictionary<object, StoryFlowHandOverrideContext.StoredHandOverrideSubmission>.ValueCollection storedSubmissions, out object owner)
		{
			int num = 2;
			StoryFlowHandOverrideContext.StoredHandOverrideSubmission current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return null;
				default:
					owner = null;
					num = ((storedSubmissions != null) ? 1 : 0);
					break;
				case 1:
				{
					StoryFlowHandOverrideSubmission? result = null;
					int num2 = -2147483648;
					Dictionary<object, StoryFlowHandOverrideContext.StoredHandOverrideSubmission>.ValueCollection.Enumerator enumerator = storedSubmissions.GetEnumerator();
					try
					{
						while (true)
						{
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (result.HasValue)
									{
										num = 1;
										continue;
									}
									goto IL_00a1;
								case 3:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									return result;
								default:
									current = enumerator.Current;
									if (!((StoryFlowHandOverrideSubmission*)((nint)(&current.submission)))->hasOverride)
									{
										num = 0;
										continue;
									}
									break;
								case 4:
									result = current.submission;
									owner = current.owner;
									num2 = current.submitOrder;
									break;
								case 1:
									{
										if (current.submitOrder < num2)
										{
											break;
										}
										goto IL_00a1;
									}
									IL_00a1:
									num = 4;
									continue;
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

		private static bool CoversHand(in StoryFlowHandOverrideSubmission submission, StoryFlowHandOverrideTargets hand)
		{
			return ((StoryFlowHandOverrideTargets)((int)submission.targetHands)).Includes((StoryFlowHandOverrideTargets)((int)hand));
		}
	}
}
