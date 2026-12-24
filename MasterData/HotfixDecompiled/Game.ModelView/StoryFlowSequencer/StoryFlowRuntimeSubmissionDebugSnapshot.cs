namespace StoryFlowSequencer
{
	public readonly struct StoryFlowRuntimeSubmissionDebugSnapshot
	{
		public static readonly StoryFlowRuntimeSubmissionDebugSnapshot[] EmptyArray = new StoryFlowRuntimeSubmissionDebugSnapshot[0];

		public readonly string storageKey;

		public readonly string ownerName;

		public readonly string ownerType;

		public readonly UnityEngine.Object ownerObject;

		public readonly string trackId;

		public readonly StoryFlowTrackStateKind stateKind;

		public readonly StoryFlowAnimationLayerType layerType;

		public readonly int priority;

		public readonly int submitOrder;

		public readonly float rootTime;

		public readonly float previousRootTime;

		public readonly int poseCount;

		public readonly int clipBindingCount;

		public readonly bool isResolvedWinner;

		public readonly bool usesRealtimeSampling;

		public readonly StoryFlowTransitionMode transitionMode;

		internal static StoryFlowRuntimeSubmissionDebugSnapshot Create(string storageKey, StoryFlowAnimationContext.StoredAnimationSubmission storedSubmission, bool isResolvedWinner)
		{
			int num = 2;
			object obj17 = default;
			object obj19 = default;
			object obj21 = default;
			UnityEngine.Object obj23 = default;
			object obj25 = default;
			int num26 = default;
			int num28 = default;
			int num30 = default;
			int num32 = default;
			float num34 = default;
			float num36 = default;
			StoryFlowAnimationSubmission submission = default;
			object obj7 = default;
			object obj9 = default;
			object obj11 = default;
			UnityEngine.Object obj13 = default;
			object obj15 = default;
			int num11 = default;
			int num13 = default;
			int num15 = default;
			int num17 = default;
			float num19 = default;
			float num21 = default;
			int num23 = default;
			object obj27 = default;
			object obj29 = default;
			object obj31 = default;
			UnityEngine.Object obj33 = default;
			object obj35 = default;
			int num39 = default;
			int num41 = default;
			int num43 = default;
			int num45 = default;
			float num47 = default;
			float num49 = default;
			int num51 = default;
			object obj = default;
			object obj2 = default;
			object obj3 = default;
			UnityEngine.Object obj4 = default;
			object obj5 = default;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			float num6 = default;
			float num7 = default;
			int num8 = default;
			int num9 = default;
			while (true)
			{
				object obj16;
				object obj18;
				object obj20;
				UnityEngine.Object obj22;
				object obj24;
				int num25;
				int num27;
				int num29;
				int num31;
				float num33;
				float num35;
				int num37;
				object obj6;
				object obj8;
				object obj10;
				UnityEngine.Object obj12;
				object obj14;
				int num10;
				int num12;
				int num14;
				int num16;
				float num18;
				float num20;
				int num22;
				int num24;
				switch (num)
				{
				case 1:
					obj16 = obj17;
					obj18 = obj19;
					obj20 = obj21;
					obj22 = obj23;
					obj24 = obj25;
					num25 = num26;
					num27 = num28;
					num29 = num30;
					num31 = num32;
					num33 = num34;
					num35 = num36;
					num37 = submission.poseStates.Count;
					goto IL_01a6;
				default:
				{
					submission = storedSubmission.submission;
					string text = StoryFlowRuntimeOwnerDebugSnapshot.GetOwnerName((storedSubmission.owner));
					string text2 = StoryFlowRuntimeOwnerDebugSnapshot.GetOwnerTypeName((storedSubmission.owner));
					UnityEngine.Object obj36 = storedSubmission.owner as UnityEngine.Object;
					string text3 = submission.trackId;
					StoryFlowTrackStateKind storyFlowTrackStateKind = submission.stateKind;
					StoryFlowAnimationLayerType storyFlowAnimationLayerType = submission.layerType;
					int layerPriority = submission.layerPriority;
					int num52 = storedSubmission.submitOrder;
					float num53 = submission.rootTime;
					float num54 = submission.previousRootTime;
					if (submission.poseStates == null)
					{
						num36 = num54;
						num34 = num53;
						num32 = num52;
						num30 = layerPriority;
						num28 = (int)storyFlowAnimationLayerType;
						num26 = (int)storyFlowTrackStateKind;
						obj25 = text3;
						obj23 = obj36;
						obj21 = text2;
						obj19 = text;
						obj17 = storageKey;
						num = 5;
					}
					else
					{
						num36 = num54;
						num34 = num53;
						num32 = num52;
						num30 = layerPriority;
						num28 = (int)storyFlowAnimationLayerType;
						num26 = (int)storyFlowTrackStateKind;
						obj25 = text3;
						obj23 = obj36;
						obj21 = text2;
						obj19 = text;
						obj17 = storageKey;
						num = 1;
					}
					break;
				}
				case 4:
					obj6 = obj7;
					obj8 = obj9;
					obj10 = obj11;
					obj12 = obj13;
					obj14 = obj15;
					num10 = num11;
					num12 = num13;
					num14 = num15;
					num16 = num17;
					num18 = num19;
					num20 = num21;
					num22 = num23;
					num24 = 0;
					goto IL_020f;
				case 3:
				{
					object obj26 = obj27;
					object obj28 = obj29;
					object obj30 = obj31;
					UnityEngine.Object obj32 = obj33;
					object obj34 = obj35;
					int num38 = num39;
					int num40 = num41;
					int num42 = num43;
					int num44 = num45;
					float num46 = num47;
					float num48 = num49;
					int num50 = num51;
					if (submission.clipBindings == null)
					{
						num23 = num50;
						num21 = num48;
						num19 = num46;
						num17 = num44;
						num15 = num42;
						num13 = num40;
						num11 = num38;
						obj15 = obj34;
						obj13 = obj32;
						obj11 = obj30;
						obj9 = obj28;
						obj7 = obj26;
						num = 4;
					}
					else
					{
						num23 = num50;
						num21 = num48;
						num19 = num46;
						num17 = num44;
						num15 = num42;
						num13 = num40;
						num11 = num38;
						obj15 = obj34;
						obj13 = obj32;
						obj11 = obj30;
						obj9 = obj28;
						obj7 = obj26;
						num = 0;
					}
					break;
				}
				case 5:
					obj16 = obj17;
					obj18 = obj19;
					obj20 = obj21;
					obj22 = obj23;
					obj24 = obj25;
					num25 = num26;
					num27 = num28;
					num29 = num30;
					num31 = num32;
					num33 = num34;
					num35 = num36;
					num37 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01a6;
				case 0:
					obj6 = obj7;
					obj8 = obj9;
					obj10 = obj11;
					obj12 = obj13;
					obj14 = obj15;
					num10 = num11;
					num12 = num13;
					num14 = num15;
					num16 = num17;
					num18 = num19;
					num20 = num21;
					num22 = num23;
					num24 = submission.clipBindings.Count;
					goto IL_020f;
				case 6:
					{
						return new StoryFlowRuntimeSubmissionDebugSnapshot((string)obj, (string)obj2, (string)obj3, obj4, (string)obj5, (StoryFlowTrackStateKind)num2, (StoryFlowAnimationLayerType)num3, num4, num5, num6, num7, num8, num9, isResolvedWinner, StoryFlowAnimationSampleTimeResolver.HasRealtimeSampling((IList<StoryFlowAnimationClipState>)(submission.poseStates)), submission.transitionMode);
					}
					IL_01a6:
					num51 = num37;
					num49 = num35;
					num47 = num33;
					num45 = num31;
					num43 = num29;
					num41 = num27;
					num39 = num25;
					obj35 = obj24;
					obj33 = obj22;
					obj31 = obj20;
					obj29 = obj18;
					obj27 = obj16;
					num = 3;
					break;
					IL_020f:
					num9 = num24;
					num8 = num22;
					num7 = num20;
					num6 = num18;
					num5 = num16;
					num4 = num14;
					num3 = num12;
					num2 = num10;
					obj5 = obj14;
					obj4 = obj12;
					obj3 = obj10;
					obj2 = obj8;
					obj = obj6;
					num = 6;
					break;
				}
			}
		}

		private StoryFlowRuntimeSubmissionDebugSnapshot(string storageKey, string ownerName, string ownerType, UnityEngine.Object ownerObject, string trackId, StoryFlowTrackStateKind stateKind, StoryFlowAnimationLayerType layerType, int priority, int submitOrder, float rootTime, float previousRootTime, int poseCount, int clipBindingCount, bool isResolvedWinner, bool usesRealtimeSampling, StoryFlowTransitionMode transitionMode)
		{
			this.storageKey = storageKey;
			this.ownerName = ownerName;
			this.ownerType = ownerType;
			this.ownerObject = ownerObject;
			this.trackId = trackId;
			this.stateKind = stateKind;
			this.layerType = layerType;
			this.priority = priority;
			this.submitOrder = submitOrder;
			this.rootTime = rootTime;
			this.previousRootTime = previousRootTime;
			this.poseCount = poseCount;
			this.clipBindingCount = clipBindingCount;
			this.isResolvedWinner = isResolvedWinner;
			this.usesRealtimeSampling = usesRealtimeSampling;
			this.transitionMode = transitionMode;
		}
	}
}
