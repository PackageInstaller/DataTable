namespace StoryFlowSequencer
{
	public static class StoryFlowRuntimeDebugLogger
	{
		public static bool isVerboseLogEnabled { get; set; }

		[Conditional("UNITY_EDITOR")]
		internal static void TraceSubmissionAccepted(GameObject actor, object owner, StoryFlowAnimationSubmission submission, int submissionCount, int revision, bool startsNewTransition)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!StoryFlowRuntimeDebugLogger.isVerboseLogEnabled)
					{
						return;
					}
					break;
				case 1:
					StoryFlowSequencerDebug.Log((string)(StoryFlowRuntimeDebugLogger.FormatSubmission((GameObject)(actor), (owner), (submission), (submissionCount), (revision), ((startsNewTransition ? ((byte)1) : ((byte)0))) != 0)), (UnityEngine.Object)(actor));
					return;
				}
				num = 1;
			}
		}

		[Conditional("UNITY_EDITOR")]
		internal static void TraceSubmissionSkipped(GameObject actor, object owner, StoryFlowAnimationSubmission submission)
		{
			int num = 4;
			object obj9 = default;
			object obj11 = default;
			object obj13 = default;
			object obj15 = default;
			object obj17 = default;
			int num4 = default;
			object obj19 = default;
			object obj = default;
			object obj2 = default;
			object obj3 = default;
			object obj4 = default;
			object obj5 = default;
			int num2 = default;
			object obj6 = default;
			object obj7 = default;
			while (true)
			{
				object obj8;
				object obj10;
				object obj12;
				object obj14;
				object obj16;
				int num3;
				object obj18;
				string text;
				switch (num)
				{
				case 1:
					obj8 = obj9;
					obj10 = obj11;
					obj12 = obj13;
					obj14 = obj15;
					obj16 = obj17;
					num3 = num4;
					obj18 = obj19;
					text = "<none>";
					goto IL_00da;
				case 3:
					obj8 = obj9;
					obj10 = obj11;
					obj12 = obj13;
					obj14 = obj15;
					obj16 = obj17;
					num3 = num4;
					obj18 = obj19;
					text = submission.trackId;
					goto IL_00da;
				case 0:
				{
					string text2 = StoryFlowRuntimeDebugLogger.GetActorName((GameObject)(actor));
					string text3 = StoryFlowRuntimeDebugLogger.GetOwnerName((owner));
					StoryFlowAnimationLayerType layerType = submission.layerType;
					if (!string.IsNullOrEmpty(submission.trackId))
					{
						obj19 = ", Track=";
						num4 = (int)layerType;
						obj17 = ", Layer=";
						obj15 = text3;
						obj13 = ", Owner=";
						obj11 = text2;
						obj9 = "[StoryFlowRuntime] Skip equivalent submission Actor=";
						num = 3;
					}
					else
					{
						obj19 = ", Track=";
						num4 = (int)layerType;
						obj17 = ", Layer=";
						obj15 = text3;
						obj13 = ", Owner=";
						obj11 = text2;
						obj9 = "[StoryFlowRuntime] Skip equivalent submission Actor=";
						num = 1;
					}
					break;
				}
				default:
					if (!StoryFlowRuntimeDebugLogger.isVerboseLogEnabled)
					{
						return;
					}
					num = 0;
					break;
				case 2:
					{
						StoryFlowSequencerDebug.Log((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(obj), (string)(obj2), (string)(obj3), (string)(obj4), (string)(obj5), (StoryFlowAnimationLayerType)(num2), (string)(obj6), (string)(obj7))), (UnityEngine.Object)(actor));
						return;
					}
					IL_00da:
					obj7 = text;
					obj6 = obj18;
					num2 = num3;
					obj5 = obj16;
					obj4 = obj14;
					obj3 = obj12;
					obj2 = obj10;
					obj = obj8;
					num = 2;
					break;
				}
			}
		}

		[Conditional("UNITY_EDITOR")]
		internal static void TraceCommit(GameObject actor, int commitVersion, int submissionCount, int resolvedLayerCount, bool hasNewSubmission, IList<StoryFlowResolvedAnimationLayerFrame> frames)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!StoryFlowRuntimeDebugLogger.isVerboseLogEnabled)
					{
						return;
					}
					break;
				case 1:
					StoryFlowSequencerDebug.Log((string)(StoryFlowRuntimeDebugLogger.FormatCommit((GameObject)(actor), (commitVersion), (submissionCount), (resolvedLayerCount), ((hasNewSubmission ? ((byte)1) : ((byte)0))) != 0, (IList<StoryFlowResolvedAnimationLayerFrame>)(frames))), (UnityEngine.Object)(actor));
					return;
				}
				num = 1;
			}
		}

		[Conditional("UNITY_EDITOR")]
		internal static void TraceEmptyCommit(GameObject actor, int commitVersion)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!StoryFlowRuntimeDebugLogger.isVerboseLogEnabled)
					{
						return;
					}
					break;
				case 0:
					StoryFlowSequencerDebug.Log((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("[StoryFlowRuntime] Commit skipped because there is no submission. Actor="), (string)(StoryFlowRuntimeDebugLogger.GetActorName((GameObject)(actor))), (string)(", Version="), (commitVersion))), (UnityEngine.Object)(actor));
					return;
				}
				num = 0;
			}
		}

		[Conditional("UNITY_EDITOR")]
		internal static void TraceBaselineEvaluation(GameObject actor, int commitVersion, bool evaluated)
		{
			int num = 0;
			object obj9 = default;
			object obj8 = default;
			object obj7 = default;
			int num3 = default;
			object obj6 = default;
			object obj = default;
			object obj2 = default;
			object obj3 = default;
			int num2 = default;
			object obj4 = default;
			object obj5 = default;
			while (true)
			{
				object obj10;
				object obj11;
				object obj12;
				int num4;
				object obj13;
				string text2;
				switch (num)
				{
				case 4:
					obj10 = obj9;
					obj11 = obj8;
					obj12 = obj7;
					num4 = num3;
					obj13 = obj6;
					text2 = "No";
					goto IL_00d5;
				case 2:
					if (!StoryFlowTransitionDebugger.ShouldLogPipeline((ExprUtility.Multiply((-1691519837), (0)))))
					{
						return;
					}
					goto IL_0038;
				default:
					if (!StoryFlowRuntimeDebugLogger.isVerboseLogEnabled)
					{
						num = 2;
						break;
					}
					goto IL_0038;
				case 5:
					obj10 = obj9;
					obj11 = obj8;
					obj12 = obj7;
					num4 = num3;
					obj13 = obj6;
					text2 = "Yes";
					goto IL_00d5;
				case 1:
				{
					string text = StoryFlowRuntimeDebugLogger.GetActorName((GameObject)(actor));
					if (!evaluated)
					{
						obj6 = ", Replayed=";
						num3 = commitVersion;
						obj7 = ", Version=";
						obj8 = text;
						obj9 = "[StoryFlowRuntime] Pose baseline replay for external solver. Actor=";
						num = 4;
					}
					else
					{
						obj6 = ", Replayed=";
						num3 = commitVersion;
						obj7 = ", Version=";
						obj8 = text;
						obj9 = "[StoryFlowRuntime] Pose baseline replay for external solver. Actor=";
						num = 5;
					}
					break;
				}
				case 3:
					{
						StoryFlowSequencerDebug.Log((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(obj), (string)(obj2), (string)(obj3), (num2), (string)(obj4), (string)(obj5))), (UnityEngine.Object)(actor));
						return;
					}
					IL_0038:
					num = 1;
					break;
					IL_00d5:
					obj5 = text2;
					obj4 = obj13;
					num2 = num4;
					obj3 = obj12;
					obj2 = obj11;
					obj = obj10;
					num = 3;
					break;
				}
			}
		}

		[Conditional("UNITY_EDITOR")]
		internal static void TraceOwnerReleased(GameObject actor, object owner, bool removedSubmission, int ownerCount, int submissionCount)
		{
			int num = 2;
			object obj16 = default;
			object obj14 = default;
			object obj12 = default;
			object obj10 = default;
			object obj8 = default;
			object obj = default;
			object obj2 = default;
			object obj3 = default;
			object obj4 = default;
			object obj5 = default;
			object obj6 = default;
			while (true)
			{
				object obj7;
				object obj9;
				object obj11;
				object obj13;
				object obj15;
				string text;
				switch (num)
				{
				case 1:
				{
					string text2 = StoryFlowRuntimeDebugLogger.GetActorName((GameObject)(actor));
					string text3 = StoryFlowRuntimeDebugLogger.GetOwnerName((owner));
					if (!removedSubmission)
					{
						obj16 = ", RemovedSubmission=";
						obj14 = text3;
						obj12 = ", Owner=";
						obj10 = text2;
						obj8 = "[StoryFlowRuntime] Release owner Actor=";
						num = 0;
					}
					else
					{
						obj16 = ", RemovedSubmission=";
						obj14 = text3;
						obj12 = ", Owner=";
						obj10 = text2;
						obj8 = "[StoryFlowRuntime] Release owner Actor=";
						num = 3;
					}
					break;
				}
				case 0:
					obj7 = obj8;
					obj9 = obj10;
					obj11 = obj12;
					obj13 = obj14;
					obj15 = obj16;
					text = "No";
					goto IL_00ab;
				default:
					if (StoryFlowRuntimeDebugLogger.isVerboseLogEnabled)
					{
						num = 1;
						break;
					}
					return;
				case 3:
					obj7 = obj8;
					obj9 = obj10;
					obj11 = obj12;
					obj13 = obj14;
					obj15 = obj16;
					text = "Yes";
					goto IL_00ab;
				case 4:
					{
						StoryFlowSequencerDebug.Log((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(obj), (string)(obj2), (string)(obj3), (string)(obj4), (string)(obj5), (string)(obj6), (string)(", OwnerCount="), (ownerCount), (string)(", SubmissionCount="), (submissionCount))), (UnityEngine.Object)(actor));
						return;
					}
					IL_00ab:
					obj6 = text;
					obj5 = obj15;
					obj4 = obj13;
					obj3 = obj11;
					obj2 = obj9;
					obj = obj7;
					num = 4;
					break;
				}
			}
		}

		[Conditional("UNITY_EDITOR")]
		internal static void TraceContextDestroyed(GameObject actor)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!StoryFlowRuntimeDebugLogger.isVerboseLogEnabled)
					{
						return;
					}
					break;
				case 1:
					StoryFlowSequencerDebug.Log((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("[StoryFlowRuntime] Destroy context Actor="), (string)(StoryFlowRuntimeDebugLogger.GetActorName((GameObject)(actor))))), (UnityEngine.Object)(actor));
					return;
				}
				num = 1;
			}
		}

		private static string GetActorName(GameObject actor)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(actor) != (UnityEngine.Object)(null))
					{
						return "<none>";
					}
					break;
				case 1:
					return ((UnityEngine.Object)(actor)).name;
				}
				num = 1;
			}
		}

		private static string GetOwnerName(object owner)
		{
			if (owner == null)
			{
				return "<none>";
			}
			return 0 switch
			{
				_ => owner.GetType().Name, 
			};
		}

		private static string FormatSubmission(GameObject actor, object owner, StoryFlowAnimationSubmission submission, int submissionCount, int revision, bool startsNewTransition)
		{
			int num = 5;
			StringBuilder stringBuilder9 = default;
			StringBuilder stringBuilder8 = default;
			object value2 = default;
			StringBuilder stringBuilder13 = default;
			StringBuilder stringBuilder11 = default;
			StringBuilder stringBuilder7 = default;
			StringBuilder stringBuilder5 = default;
			StringBuilder stringBuilder2 = default;
			StringBuilder stringBuilder3 = default;
			object value = default;
			while (true)
			{
				StringBuilder stringBuilder10;
				StringBuilder stringBuilder12;
				string text2;
				StringBuilder stringBuilder4;
				StringBuilder stringBuilder6;
				string text;
				switch (num)
				{
				case 1:
				{
					StringBuilder stringBuilder16 = stringBuilder9;
					StringBuilder stringBuilder17 = stringBuilder8.Append((string)value2).Append(", State=").Append(submission.stateKind)
						.Append(", Layer=")
						.Append(submission.layerType)
						.Append(", Priority=")
						.Append(submission.layerPriority)
						.Append(", RootTime=")
						.Append(StoryFlowRuntimeDebugLogger.FormatFloat((submission.rootTime)))
						.Append(", PoseCount=")
						.Append(StoryFlowRuntimeDebugLogger.GetCount<StoryFlowAnimationClipState>((ICollection<StoryFlowAnimationClipState>)(submission.poseStates)))
						.Append(", ClipBindingCount=")
						.Append(StoryFlowRuntimeDebugLogger.GetCount<StoryFlowAnimationPlayableClipBinding>((ICollection<StoryFlowAnimationPlayableClipBinding>)(submission.clipBindings)))
						.Append(", StartsNewTransition=");
					if (!startsNewTransition)
					{
						stringBuilder13 = stringBuilder17;
						stringBuilder11 = stringBuilder16;
						num = 4;
					}
					else
					{
						stringBuilder13 = stringBuilder17;
						stringBuilder11 = stringBuilder16;
						num = 0;
					}
					break;
				}
				default:
				{
					StringBuilder stringBuilder14 = new StringBuilder(ExprUtility.Multiply((-1546547293), (589040384)));
					StringBuilder stringBuilder15 = stringBuilder14.Append("[StoryFlowRuntime] Submit Actor=").Append(StoryFlowRuntimeDebugLogger.GetActorName((GameObject)(actor))).Append(", Owner=")
						.Append(StoryFlowRuntimeDebugLogger.GetOwnerName((owner)))
						.Append(", Track=");
					if (!string.IsNullOrEmpty(submission.trackId))
					{
						stringBuilder7 = stringBuilder15;
						stringBuilder5 = stringBuilder14;
						num = 6;
					}
					else
					{
						stringBuilder7 = stringBuilder15;
						stringBuilder5 = stringBuilder14;
						num = 3;
					}
					break;
				}
				case 4:
					stringBuilder10 = stringBuilder11;
					stringBuilder12 = stringBuilder13;
					text2 = "No";
					goto IL_01d6;
				case 0:
					stringBuilder10 = stringBuilder11;
					stringBuilder12 = stringBuilder13;
					text2 = "Yes";
					goto IL_01d6;
				case 3:
					stringBuilder4 = stringBuilder5;
					stringBuilder6 = stringBuilder7;
					text = "<none>";
					goto IL_01a8;
				case 6:
					stringBuilder4 = stringBuilder5;
					stringBuilder6 = stringBuilder7;
					text = submission.trackId;
					goto IL_01a8;
				case 2:
					{
						StringBuilder stringBuilder = stringBuilder2;
						stringBuilder3.Append((string)value).Append(", SubmissionCount=").Append(submissionCount)
							.Append(", Revision=")
							.Append(revision);
						return stringBuilder.ToString();
					}
					IL_01a8:
					value2 = text;
					stringBuilder8 = stringBuilder6;
					stringBuilder9 = stringBuilder4;
					num = 1;
					break;
					IL_01d6:
					value = text2;
					stringBuilder3 = stringBuilder12;
					stringBuilder2 = stringBuilder10;
					num = 2;
					break;
				}
			}
		}

		private unsafe static string FormatCommit(GameObject actor, int commitVersion, int submissionCount, int resolvedLayerCount, bool hasNewSubmission, IList<StoryFlowResolvedAnimationLayerFrame> frames)
		{
			int num = 11;
			StringBuilder stringBuilder10 = default;
			StoryFlowResolvedAnimationLayerFrame storyFlowResolvedAnimationLayerFrame = default;
			int num2 = default;
			StringBuilder stringBuilder = default;
			StringBuilder stringBuilder14 = default;
			object value4 = default;
			StringBuilder stringBuilder16 = default;
			StringBuilder stringBuilder3 = default;
			StringBuilder stringBuilder8 = default;
			StringBuilder stringBuilder4 = default;
			object value = default;
			StringBuilder stringBuilder18 = default;
			object value5 = default;
			StringBuilder stringBuilder13 = default;
			StringBuilder stringBuilder7 = default;
			object value3 = default;
			StringBuilder stringBuilder5 = default;
			object value2 = default;
			while (true)
			{
				StringBuilder stringBuilder9;
				string text2;
				StringBuilder stringBuilder21;
				string text5;
				StringBuilder stringBuilder15;
				string text4;
				StringBuilder stringBuilder12;
				string text3;
				StringBuilder stringBuilder2;
				string text;
				switch (num)
				{
				case 1:
					stringBuilder9 = stringBuilder10;
					text2 = "No";
					goto IL_0319;
				case 9:
				{
					storyFlowResolvedAnimationLayerFrame = frames[num2];
					StringBuilder stringBuilder19 = stringBuilder.Append("  [").Append(num2).Append("] Layer=")
						.Append(storyFlowResolvedAnimationLayerFrame.layerType)
						.Append(", HasSubmission=");
					if (!storyFlowResolvedAnimationLayerFrame.hasSubmission)
					{
						stringBuilder10 = stringBuilder19;
						num = 1;
					}
					else
					{
						stringBuilder10 = stringBuilder19;
						num = 3;
					}
					break;
				}
				case 4:
				{
					StringBuilder stringBuilder20 = stringBuilder14.Append((string)value4).Append(", Realtime=");
					if (!storyFlowResolvedAnimationLayerFrame.usesRealtimeSampling)
					{
						stringBuilder16 = stringBuilder20;
						num = 16;
					}
					else
					{
						stringBuilder16 = stringBuilder20;
						num = 15;
					}
					break;
				}
				default:
				{
					stringBuilder = new StringBuilder(384);
					StringBuilder stringBuilder11 = stringBuilder.Append("[StoryFlowRuntime] Commit Actor=").Append(StoryFlowRuntimeDebugLogger.GetActorName((GameObject)(actor))).Append(", Version=")
						.Append(commitVersion)
						.Append(", HasNewSubmission=");
					if (!hasNewSubmission)
					{
						stringBuilder3 = stringBuilder11;
						num = 13;
					}
					else
					{
						stringBuilder3 = stringBuilder11;
						num = 8;
					}
					break;
				}
				case 3:
					stringBuilder9 = stringBuilder10;
					text2 = "Yes";
					goto IL_0319;
				case 7:
					stringBuilder21 = stringBuilder8;
					text5 = "No";
					goto IL_0342;
				case 14:
					stringBuilder4.Append((string)value).Append(", SubmissionCount=").Append(submissionCount)
						.Append(", ResolvedLayerCount=")
						.Append(resolvedLayerCount)
						.AppendLine();
					if (frames != null)
					{
						num = 17;
						break;
					}
					goto IL_0213;
				case 19:
					stringBuilder21 = stringBuilder8;
					text5 = "Yes";
					goto IL_0342;
				case 5:
				{
					StringBuilder stringBuilder17 = stringBuilder18.Append((string)value5).Append(", PoseCount=").Append(StoryFlowRuntimeDebugLogger.GetCount<StoryFlowAnimationClipState>((ICollection<StoryFlowAnimationClipState>)(storyFlowResolvedAnimationLayerFrame.poseStates)))
						.Append(", SubmittedWeight=");
					if (!storyFlowResolvedAnimationLayerFrame.hasSubmission)
					{
						stringBuilder13 = stringBuilder17;
						num = 10;
					}
					else
					{
						stringBuilder13 = stringBuilder17;
						num = 12;
					}
					break;
				}
				case 15:
					stringBuilder15 = stringBuilder16;
					text4 = "Yes";
					goto IL_0394;
				case 16:
					stringBuilder15 = stringBuilder16;
					text4 = "No";
					goto IL_0394;
				case 12:
					stringBuilder12 = stringBuilder13;
					text3 = StoryFlowRuntimeDebugLogger.FormatFloat((storyFlowResolvedAnimationLayerFrame.layerSettings.weight));
					goto IL_036b;
				case 6:
					if (num2 < frames.Count)
					{
						num = 9;
						break;
					}
					goto IL_0213;
				case 17:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_026a;
				case 10:
					stringBuilder12 = stringBuilder13;
					text3 = "-";
					goto IL_036b;
				case 2:
				{
					StringBuilder stringBuilder6 = stringBuilder7.Append((string)value3).Append(", HasPose=");
					if (!((StoryFlowResolvedAnimationLayerFrame*)((nint)(&storyFlowResolvedAnimationLayerFrame)))->hasPose)
					{
						stringBuilder8 = stringBuilder6;
						num = 7;
					}
					else
					{
						stringBuilder8 = stringBuilder6;
						num = 19;
					}
					break;
				}
				case 0:
					stringBuilder5.Append((string)value2).Append(", Transition=").Append(storyFlowResolvedAnimationLayerFrame.transitionMode)
						.AppendLine();
					num2 += 1;
					goto IL_026a;
				case 13:
					stringBuilder2 = stringBuilder3;
					text = "No";
					goto IL_02f0;
				case 8:
					stringBuilder2 = stringBuilder3;
					text = "Yes";
					goto IL_02f0;
				case 18:
					{
						return stringBuilder.ToString();
					}
					IL_02f0:
					value = text;
					stringBuilder4 = stringBuilder2;
					num = 14;
					break;
					IL_026a:
					num = 6;
					break;
					IL_0319:
					value3 = text2;
					stringBuilder7 = stringBuilder9;
					num = 2;
					break;
					IL_036b:
					value4 = text3;
					stringBuilder14 = stringBuilder12;
					num = 4;
					break;
					IL_0394:
					value2 = text4;
					stringBuilder5 = stringBuilder15;
					num = 0;
					break;
					IL_0213:
					num = 18;
					break;
					IL_0342:
					value5 = text5;
					stringBuilder18 = stringBuilder21;
					num = 5;
					break;
				}
			}
		}

		private static int GetCount<T>(ICollection<T> values)
		{
			return values?.Count ?? (0);
		}

		private static string FormatFloat(float value)
		{
			return value.ToString("0.###", CultureInfo.InvariantCulture);
		}
	}
}
