namespace StoryFlowSequencer
{
	public static class StoryFlowCutsceneContinuityBridge
	{
		private sealed class ReferenceComparer : IEqualityComparer<object>
		{
			public static readonly ReferenceComparer instance = new ReferenceComparer();

			public new bool Equals(object left, object right)
			{
				return left == right;
			}

			public int GetHashCode(object value)
			{
				return ((value != null) ? 0 : 1) switch
				{
					0 => RuntimeHelpers.GetHashCode(value), 
					_ => 0, 
				};
			}
		}

		private sealed class SegmentState
		{
			public bool continuesPreviousActorOutput;

			public StoryFlowSegmentStationIdentity stationIdentity;

			public bool hasReportedStartup;
		}

		private struct StartupDebugRecord
		{
			public bool hasValue;

			public string cutsceneName;

			public bool segmentRegistered;

			public bool continuesPreviousOutput;

			public StoryFlowSegmentStartupReportKind reportKind;

			public bool stationIdentityChanged;

			public string stationIdentitySummary;

			public int frame;
		}

		private const int ImplicitSuccessorMaxFrameGap = 1;

		private static readonly Dictionary<object, SegmentState> Segments = new Dictionary<object, SegmentState>(ReferenceComparer.instance);

		private static object _currentSegmentOwner;

		private static bool _hasImplicitSuccessorCandidate;

		private static int _implicitSuccessorCandidateFrame;

		private static StoryFlowSegmentStationIdentity _lastResolvedStationIdentity;

		private static bool _hasLastResolvedStationIdentity;

		private static StartupDebugRecord _lastStartup;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetRuntimeState()
		{
			Segments.Clear();
			_currentSegmentOwner = null;
			_hasImplicitSuccessorCandidate = false;
			_implicitSuccessorCandidateFrame = 0;
			_lastResolvedStationIdentity = default;
			_hasLastResolvedStationIdentity = false;
			_lastStartup = default;
		}

		public unsafe static void BeginSegment(object cutsceneOwner)
		{
			if (cutsceneOwner == null)
			{
				return;
			}
			int num = 1;
			Dictionary<object, SegmentState> dictionary5 = default;
			object obj4 = default;
			SegmentState segmentState6 = default;
			SegmentState segmentState8 = default;
			Cutscene cutscene = default;
			StoryFlowSegmentStationIdentity storyFlowSegmentStationIdentity2 = default;
			int num4 = default;
			int num2 = default;
			Dictionary<object, SegmentState> dictionary2 = default;
			object obj = default;
			SegmentState segmentState = default;
			SegmentState segmentState2 = default;
			StoryFlowSegmentStationIdentity stationIdentity = default;
			while (true)
			{
				Dictionary<object, SegmentState> dictionary4;
				object obj3;
				SegmentState segmentState5;
				SegmentState segmentState7;
				Dictionary<object, SegmentState> dictionary3;
				object obj2;
				SegmentState segmentState4;
				SegmentState segmentState3;
				StoryFlowSegmentStationIdentity storyFlowSegmentStationIdentity;
				int num3;
				switch (num)
				{
				case 4:
					dictionary4 = dictionary5;
					obj3 = obj4;
					segmentState5 = segmentState6;
					segmentState7 = segmentState8;
					if (!StoryFlowPlacementIdentityQuery.TryCollectOpeningSegmentIdentity((Cutscene)(cutscene), out *(StoryFlowSegmentStationIdentity*)((UIntPtr)(&storyFlowSegmentStationIdentity2))))
					{
						goto IL_0179;
					}
					segmentState8 = segmentState7;
					segmentState6 = segmentState5;
					obj4 = obj3;
					dictionary5 = dictionary4;
					num = 5;
					break;
				case 5:
					dictionary3 = dictionary5;
					obj2 = obj4;
					segmentState4 = segmentState6;
					segmentState3 = segmentState8;
					storyFlowSegmentStationIdentity = storyFlowSegmentStationIdentity2;
					goto IL_01a1;
				case 0:
				{
					bool continuesPreviousActorOutput = (byte)num4 != 0;
					_hasImplicitSuccessorCandidate = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					dictionary4 = Segments;
					obj3 = cutsceneOwner;
					segmentState5 = new SegmentState
					{
						continuesPreviousActorOutput = continuesPreviousActorOutput
					};
					segmentState7 = segmentState5;
					cutscene = cutsceneOwner as Cutscene;
					if ((object)cutscene != null)
					{
						segmentState8 = segmentState7;
						segmentState6 = segmentState5;
						obj4 = obj3;
						dictionary5 = dictionary4;
						num = 4;
						break;
					}
					goto IL_0179;
				}
				case 3:
					num3 = 0;
					goto IL_0157;
				case 7:
					num3 = ((((num2 > ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0157;
				case 8:
					dictionary3 = dictionary5;
					obj2 = obj4;
					segmentState4 = segmentState6;
					segmentState3 = segmentState8;
					storyFlowSegmentStationIdentity = default;
					goto IL_01a1;
				case 6:
					if (num2 >= 0)
					{
						num = 7;
						break;
					}
					goto IL_0131;
				default:
				{
					bool hasImplicitSuccessorCandidate = _hasImplicitSuccessorCandidate;
					num2 = Time.frameCount - _implicitSuccessorCandidateFrame;
					if (hasImplicitSuccessorCandidate)
					{
						num = 6;
						break;
					}
					goto IL_0131;
				}
				case 2:
					{
						Dictionary<object, SegmentState> dictionary = dictionary2;
						object key = obj;
						SegmentState value = segmentState;
						segmentState2.stationIdentity = stationIdentity;
						dictionary[key] = value;
						_currentSegmentOwner = cutsceneOwner;
						return;
					}
					IL_01a1:
					stationIdentity = storyFlowSegmentStationIdentity;
					segmentState2 = segmentState3;
					segmentState = segmentState4;
					obj = obj2;
					dictionary2 = dictionary3;
					num = 2;
					break;
					IL_0131:
					num = 3;
					break;
					IL_0157:
					num4 = num3;
					num = 0;
					break;
					IL_0179:
					segmentState8 = segmentState7;
					segmentState6 = segmentState5;
					obj4 = obj3;
					dictionary5 = dictionary4;
					num = 8;
					break;
				}
			}
		}

		public unsafe static void EndSegment(object cutsceneOwner)
		{
			if (cutsceneOwner == null)
			{
				return;
			}
			Cutscene cutscene = default;
			StoryFlowSegmentStationIdentity lastResolvedStationIdentity = default;
						goto __obf_state_54_default;
			__obf_state_54_0:
				if (StoryFlowPlacementIdentityQuery.TryCollectSegmentIdentityAt((Cutscene)(cutscene), (((Cutscene)(cutscene)).currentTime), out *(StoryFlowSegmentStationIdentity*)((UIntPtr)(&lastResolvedStationIdentity))))
				{
					goto __obf_state_54_3;
				}
				goto IL_0058;
			__obf_state_54_default:
				if (!Segments.Remove(cutsceneOwner))
				{
					return;
				}
				goto __obf_state_54_2;
			__obf_state_54_4:
				if (_currentSegmentOwner == cutsceneOwner)
				{
					goto __obf_state_54_6;
				}
				return;
			__obf_state_54_1:
				_lastResolvedStationIdentity = default;
				_hasLastResolvedStationIdentity = (byte)(0) != 0;
				goto IL_007f;
			__obf_state_54_3:
				_lastResolvedStationIdentity = lastResolvedStationIdentity;
				_hasLastResolvedStationIdentity = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				goto IL_007f;
			__obf_state_54_2:
				StoryFlowTransitionIntentCenter.ReleaseCutsceneScope((cutsceneOwner));
				cutscene = cutsceneOwner as Cutscene;
				if ((object)cutscene != null)
				{
					goto __obf_state_54_0;
				}
				goto IL_0058;
			__obf_state_54_6:
				{
					_currentSegmentOwner = null;
					_hasImplicitSuccessorCandidate = (byte)(1) != 0;
					_implicitSuccessorCandidateFrame = Time.frameCount;
					return;
				}
			IL_0058:
				goto __obf_state_54_1;
			IL_007f:
				goto __obf_state_54_4;


		}

		public static bool ReportActorStartupContinuity(object cutsceneOwner)
		{
			int num = ((cutsceneOwner != null) ? 1 : 9);
			SegmentState value = default;
			bool flag3 = default;
			int num4 = default;
			StoryFlowSegmentStartupReportKind storyFlowSegmentStartupReportKind = default;
			bool flag2 = default;
			int num7 = default;
			bool flag = default;
			int num6 = default;
			while (true)
			{
				int num2;
				int num5;
				int num3;
				switch (num)
				{
				case 1:
					num = ((!Segments.TryGetValue(cutsceneOwner, out value)) ? 4 : 12);
					break;
				case 5:
					num2 = 1;
					goto IL_0259;
				case 7:
					flag3 = (byte)num4 != 0;
					num = (flag3 ? 10 : 2);
					break;
				case 4:
					num5 = 0;
					goto IL_024b;
				case 11:
					num3 = 0;
					goto IL_0267;
				case 10:
					StoryFlowTransitionIntentCenter.NotifySegmentContextSwitch((cutsceneOwner));
					storyFlowSegmentStartupReportKind = (StoryFlowSegmentStartupReportKind)2;
					goto IL_014e;
				case 12:
					num5 = ((value != null) ? 1 : 0);
					goto IL_024b;
				case 3:
					if (value.hasReportedStartup)
					{
						return flag2;
					}
					goto IL_0059;
				case 14:
					num3 = (StoryFlowCutsceneContinuityBridge.ResolveStationIdentityChanged((value.stationIdentity)) ? 1 : 0);
					goto IL_0267;
				case 6:
					value.hasReportedStartup = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_00c4;
				case 13:
					flag2 = (byte)num7 != 0;
					if (flag)
					{
						num = 3;
						break;
					}
					goto IL_0059;
				case 2:
					StoryFlowTransitionIntentCenter.NotifySegmentHandoff((cutsceneOwner));
					storyFlowSegmentStartupReportKind = (StoryFlowSegmentStartupReportKind)(1);
					goto IL_014e;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					flag = (byte)num6 != 0;
					num = (flag ? 16 : 5);
					break;
				case 8:
					flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					storyFlowSegmentStartupReportKind = (StoryFlowSegmentStartupReportKind)(0);
					if (flag2)
					{
						num = (flag ? 14 : 11);
						break;
					}
					goto IL_014e;
				case 16:
					num2 = (value.continuesPreviousActorOutput ? 1 : 0);
					goto IL_0259;
				case 15:
					{
						StoryFlowCutsceneContinuityBridge.RecordStartupForDebug((cutsceneOwner), ((flag ? ((byte)1) : ((byte)0))) != 0, ((flag2 ? ((byte)1) : ((byte)0))) != 0, (StoryFlowSegmentStartupReportKind)((int)storyFlowSegmentStartupReportKind), ((flag3 ? ((byte)1) : ((byte)0))) != 0, (StoryFlowCutsceneContinuityBridge.SegmentState)(value));
						return flag2;
					}
					IL_0267:
					num4 = num3;
					num = 7;
					break;
					IL_024b:
					num6 = num5;
					num = 0;
					break;
					IL_0259:
					num7 = num2;
					num = 13;
					break;
					IL_0059:
					num = 8;
					break;
					IL_014e:
					if (flag)
					{
						num = 6;
						break;
					}
					goto IL_00c4;
					IL_00c4:
					num = 15;
					break;
				}
			}
		}

		private unsafe static bool ResolveStationIdentityChanged(StoryFlowSegmentStationIdentity segmentIdentity)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				case 3:
					num = ((((StoryFlowSegmentStationIdentity*)((nint)(&segmentIdentity)))->isValid && _hasLastResolvedStationIdentity) ? 4 : 2);
					break;
				default:
					num = ((!((StoryFlowSegmentStationIdentity*)((nint)(&segmentIdentity)))->isValid && !_hasLastResolvedStationIdentity) ? 1 : 3);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (((StoryFlowSegmentStationIdentity*)((nint)(&segmentIdentity)))->Equals((_lastResolvedStationIdentity)) ? 1 : 0) == 0;
				}
			}
		}

		private unsafe static string DescribeStationIdentity(in StoryFlowSegmentStationIdentity identity)
		{
			int num = 2;
			string text = default;
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				default:
					if (((StoryFlowSegmentStationIdentity*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref identity)))->isValid)
					{
						num = 0;
						break;
					}
					return "无站位事实";
				case 4:
					text2 = ((UnityEngine.Object)(identity.placementPreset)).name;
					goto IL_0109;
				case 7:
					return StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(text), (string)(" @ 挂点["), (string)(identity.sceneAnchorName), (string)("](未解析)"));
				case 3:
					return StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(text), (string)(" @ 世界基准"));
				case 0:
					if ((UnityEngine.Object)(identity.placementPreset) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					text2 = "<null>";
					goto IL_0109;
				case 1:
					text = (string)obj;
					num = ((!string.IsNullOrEmpty(identity.sceneAnchorName)) ? 6 : 3);
					break;
				case 6:
					num = (identity.hasAnchorWorldPose ? 5 : 7);
					break;
				case 5:
					{
						return StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(text), (string)(" @ 挂点["), (string)(identity.sceneAnchorName), (string)("] 场景["), (string)(identity.anchorSceneName), (string)("] 位置("), (identity.anchorWorldPosXMm), (string)(", "), (identity.anchorWorldPosYMm), (string)(", "), (identity.anchorWorldPosZMm), (string)("mm)"));
					}
					IL_0109:
					obj = text2;
					num = 1;
					break;
				}
			}
		}

		public unsafe static StoryFlowSegmentContinuityDebugSnapshot GetDebugSnapshot()
		{
			int num = 1;
			int num3 = default;
			object obj2 = default;
			int num5 = default;
			int num7 = default;
			int num9 = default;
			int num11 = default;
			object obj4 = default;
			int hasResolvedStartup = default;
			object lastStartupCutsceneName = default;
			int lastStartupSegmentRegistered = default;
			int lastStartupContinuesPreviousOutput = default;
			int lastStartupReportKind = default;
			int lastStartupStationIdentityChanged = default;
			object lastStartupStationIdentitySummary = default;
			object lastStationIdentitySummary = default;
			while (true)
			{
				int num2;
				object obj;
				int num4;
				int num6;
				int num8;
				int num10;
				object obj3;
				string text;
				switch (num)
				{
				case 0:
					num2 = num3;
					obj = obj2;
					num4 = num5;
					num6 = num7;
					num8 = num9;
					num10 = num11;
					obj3 = obj4;
					text = "无站位事实";
					goto IL_00d5;
				case 2:
					num2 = num3;
					obj = obj2;
					num4 = num5;
					num6 = num7;
					num8 = num9;
					num10 = num11;
					obj3 = obj4;
					text = StoryFlowCutsceneContinuityBridge.DescribeStationIdentity(in *(StoryFlowSegmentStationIdentity*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _lastResolvedStationIdentity)));
					goto IL_00d5;
				case 3:
					{
						return new StoryFlowSegmentContinuityDebugSnapshot((byte)hasResolvedStartup != 0, (string)lastStartupCutsceneName, (byte)lastStartupSegmentRegistered != 0, (byte)lastStartupContinuesPreviousOutput != 0, (StoryFlowSegmentStartupReportKind)lastStartupReportKind, (byte)lastStartupStationIdentityChanged != 0, (string)lastStartupStationIdentitySummary, (string)lastStationIdentitySummary, _lastStartup.frame, Segments.Count, StoryFlowCutsceneContinuityBridge.CountStaleSegments(), _hasImplicitSuccessorCandidate, _implicitSuccessorCandidateFrame, Time.frameCount, 1);
					}
					IL_00d5:
					lastStationIdentitySummary = text;
					lastStartupStationIdentitySummary = obj3;
					lastStartupStationIdentityChanged = num10;
					lastStartupReportKind = num8;
					lastStartupContinuesPreviousOutput = num6;
					lastStartupSegmentRegistered = num4;
					lastStartupCutsceneName = obj;
					hasResolvedStartup = num2;
					num = 3;
					continue;
				}
				bool hasValue = _lastStartup.hasValue;
				string cutsceneName = _lastStartup.cutsceneName;
				bool segmentRegistered = _lastStartup.segmentRegistered;
				bool continuesPreviousOutput = _lastStartup.continuesPreviousOutput;
				StoryFlowSegmentStartupReportKind reportKind = _lastStartup.reportKind;
				bool stationIdentityChanged = _lastStartup.stationIdentityChanged;
				string stationIdentitySummary = _lastStartup.stationIdentitySummary;
				if (!_hasLastResolvedStationIdentity)
				{
					obj4 = stationIdentitySummary;
					num11 = (stationIdentityChanged ? 1 : 0);
					num9 = (int)reportKind;
					num7 = (continuesPreviousOutput ? 1 : 0);
					num5 = (segmentRegistered ? 1 : 0);
					obj2 = cutsceneName;
					num3 = (hasValue ? 1 : 0);
					num = 0;
				}
				else
				{
					obj4 = stationIdentitySummary;
					num11 = (stationIdentityChanged ? 1 : 0);
					num9 = (int)reportKind;
					num7 = (continuesPreviousOutput ? 1 : 0);
					num5 = (segmentRegistered ? 1 : 0);
					obj2 = cutsceneName;
					num3 = (hasValue ? 1 : 0);
					num = 2;
				}
			}
		}

		private static int CountStaleSegments()
		{
			switch (0)
			{
			default:
			{
				int num = ExprUtility.Multiply((-1691519837), (0));
				Dictionary<object, SegmentState>.Enumerator enumerator = Segments.GetEnumerator();
				try
				{
					UnityEngine.Object obj = default;
					while (true)
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 2:
								if ((UnityEngine.Object)(obj) == (UnityEngine.Object)(null))
								{
									num2 = 3;
									continue;
								}
								break;
							default:
								obj = enumerator.Current.Key as UnityEngine.Object;
								if ((object)obj != null)
								{
									num2 = 2;
									continue;
								}
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num2 = 0;
									continue;
								}
								return num;
							case 3:
								num += 1;
								break;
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

		private unsafe static void RecordStartupForDebug(object cutsceneOwner, bool segmentRegistered, bool continuesPreviousActorOutput, StoryFlowSegmentStartupReportKind reportKind, bool stationIdentityChanged, SegmentState segment)
		{
			int num = 4;
			ref StartupDebugRecord reference4 = default;
			ref StartupDebugRecord reference6 = default;
			object cutsceneName = default;
			StartupDebugRecord lastStartup = default;
			ref StartupDebugRecord reference3 = default;
			UnityEngine.Object obj = default;
			ref StartupDebugRecord reference = default;
			object stationIdentitySummary = default;
			while (true)
			{
				ref StartupDebugRecord reference5;
				string text2;
				ref StartupDebugRecord reference2;
				string text;
				switch (num)
				{
				case 3:
					reference5 = ref reference4;
					text2 = cutsceneOwner.GetType().Name;
					goto IL_00f8;
				case 0:
					reference6.cutsceneName = (string)cutsceneName;
					lastStartup.segmentRegistered = segmentRegistered;
					lastStartup.continuesPreviousOutput = continuesPreviousActorOutput;
					lastStartup.reportKind = reportKind;
					lastStartup.stationIdentityChanged = stationIdentityChanged;
					if (segment == null)
					{
						reference3 = ref lastStartup;
						num = 1;
					}
					else
					{
						reference3 = ref lastStartup;
						num = 6;
					}
					break;
				case 2:
					reference5 = ref reference4;
					text2 = ((UnityEngine.Object)(obj)).name;
					goto IL_00f8;
				case 1:
					reference2 = ref reference3;
					text = "未登记段（无身份读取）";
					goto IL_0121;
				default:
					obj = cutsceneOwner as UnityEngine.Object;
					lastStartup = new StartupDebugRecord
					{
						hasValue = ((byte)(1) != 0)
					};
					if (!(UnityEngine.Object)(obj) != (UnityEngine.Object)(null))
					{
						reference4 = ref lastStartup;
						num = 3;
					}
					else
					{
						reference4 = ref lastStartup;
						num = 2;
					}
					break;
				case 6:
					reference2 = ref reference3;
					text = StoryFlowCutsceneContinuityBridge.DescribeStationIdentity(in *(StoryFlowSegmentStationIdentity*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref segment.stationIdentity)));
					goto IL_0121;
				case 5:
					{
						reference.stationIdentitySummary = (string)stationIdentitySummary;
						lastStartup.frame = Time.frameCount;
						_lastStartup = lastStartup;
						return;
					}
					IL_00f8:
					cutsceneName = text2;
					reference6 = ref reference5;
					num = 0;
					break;
					IL_0121:
					stationIdentitySummary = text;
					reference = ref reference2;
					num = 5;
					break;
				}
			}
		}
	}
}
