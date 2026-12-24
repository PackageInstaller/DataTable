namespace VGame.ModelView
{
	internal sealed class CutsceneStreamingState
	{
		private sealed class SegmentLoadOperation
		{
			public readonly List<ETTask> Waiters = new List<ETTask>();

			public readonly int Generation;

			public SegmentLoadOperation(int generation)
			{
				Generation = generation;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnsureRangeAsync>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CutsceneStreamingState <>4__this;

			public float fromTime;

			public float toTime;

			private int <minSegment>5__2;

			private int <maxSegment>5__3;

			private int <generation>5__4;

			private int <segmentIndex>5__5;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CutsceneStreamingState cutsceneStreamingState = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_0102;
					}
					int num2 = 2;
					while (true)
					{
						switch (num2)
						{
						case 0:
						{
							int num3 = CutsceneResourceManifest.GetSegmentIndex((fromTime));
							int num4 = CutsceneResourceManifest.GetSegmentIndex((toTime));
							<minSegment>5__2 = Mathf.Min((num3), (num4));
							<maxSegment>5__3 = Mathf.Max((num3), (num4));
							<generation>5__4 = cutsceneStreamingState.m_generation;
							((CutsceneStreamingState)(cutsceneStreamingState)).HoldSegments((<minSegment>5__2), (<maxSegment>5__3));
							break;
						}
						case 1:
							if (!cutsceneStreamingState.m_baselineReady)
							{
								goto end_IL_0037;
							}
							num2 = 0;
							continue;
						default:
							if (!((CutsceneStreamingState)(cutsceneStreamingState)).IsActive)
							{
								goto end_IL_0037;
							}
							num2 = 1;
							continue;
						}
						goto IL_0102;
						continue;
						end_IL_0037:
						break;
					}
					goto end_IL_002b;
					IL_0102:
					try
					{
						num2 = ((num != 0) ? 3 : 7);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 8:
								if (<segmentIndex>5__5 > <maxSegment>5__3)
								{
									goto end_IL_010b;
								}
								num2 = 5;
								continue;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 4:
								((ETTask)(eTTask)).GetResult();
								if (!((CutsceneStreamingState)(cutsceneStreamingState)).IsActive)
								{
									goto end_IL_010b;
								}
								num2 = 1;
								continue;
							default:
								<segmentIndex>5__5 = <minSegment>5__2;
								break;
							case 6:
								eTTask = ((ETTask)(((CutsceneStreamingState)(cutsceneStreamingState)).EnsureSegmentAsync((<segmentIndex>5__5)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_01a4;
							case 5:
								if (!((HashSet<int>)(cutsceneStreamingState.m_failedSegments)).Contains((<segmentIndex>5__5)))
								{
									num2 = 6;
									continue;
								}
								goto IL_01b5;
							case 1:
								if (<generation>5__4 != cutsceneStreamingState.m_generation)
								{
									goto end_IL_010b;
								}
								goto IL_01b5;
							case 0:
							{
								int num5 = <segmentIndex>5__5;
								<segmentIndex>5__5 = num5 + (1);
								break;
							}
							case 7:
								{
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_01a4;
								}
								IL_01b5:
								num2 = 0;
								continue;
								IL_01a4:
								num2 = 4;
								continue;
							}
							num2 = 8;
							continue;
							end_IL_010b:
							break;
						}
					}
					finally
					{
						num2 = 4;
						int num6 = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								if (<generation>5__4 == cutsceneStreamingState.m_generation)
								{
									num2 = 1;
									continue;
								}
								break;
							case 3:
								if (num6 > <maxSegment>5__3)
								{
									break;
								}
								num2 = 0;
								continue;
							case 1:
								((CutsceneStreamingState)(cutsceneStreamingState)).UnholdSegments((<minSegment>5__2), (<maxSegment>5__3));
								num6 = <minSegment>5__2;
								goto IL_0348;
							case 0:
								((HashSet<int>)(cutsceneStreamingState.m_pinnedSegments)).Add((num6));
								num6 += ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_0348;
							default:
								{
									if (num < 0)
									{
										num2 = 2;
										continue;
									}
									break;
								}
								IL_0348:
								num2 = 3;
								continue;
							}
							break;
						}
					}
					end_IL_002b:;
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
		private struct <LoadSegmentAsync>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CutsceneStreamingState <>4__this;

			public int segmentIndex;

			public SegmentLoadOperation operation;

			private bool <success>5__2;

			private string <failReason>5__3;

			private AssetScopeBinder.LoaderLease <lease>5__4;

			private CutsceneResourceSegment <segment>5__5;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CutsceneStreamingState cutsceneStreamingState = <>4__this;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						<success>5__2 = (byte)(0) != 0;
						<failReason>5__3 = "unknown";
						<lease>5__4 = default;
					}
					try
					{
						int num2;
						if (num == 0)
						{
							num2 = 8;
							goto IL_02be;
						}
						num2 = 1;
						ALoader loader = default;
						while (true)
						{
							switch (num2)
							{
							default:
								((CutsceneResourceManifest)(cutsceneStreamingState.m_manifest)).TryGetSegment((segmentIndex), out <segment>5__5);
								if (<segment>5__5 != null)
								{
									num2 = 3;
									continue;
								}
								goto IL_0128;
							case 4:
								if (!((CutsceneStreamingState)(cutsceneStreamingState)).IsActive)
								{
									goto IL_00d9;
								}
								num2 = 6;
								continue;
							case 0:
								if (operation.Generation == cutsceneStreamingState.m_generation)
								{
									num2 = 4;
									continue;
								}
								goto IL_00d9;
							case 7:
								<failReason>5__3 = "segment empty";
								goto end_IL_0086;
							case 3:
								if (!((CutsceneResourceSegment)(<segment>5__5)).IsEmpty)
								{
									num2 = 5;
									continue;
								}
								goto IL_0128;
							case 2:
								<failReason>5__3 = ((CutsceneStreamingState)(cutsceneStreamingState)).DescribeSegmentFailure((<lease>5__4), (CutsceneStreamingState.SegmentLoadOperation)(operation), (CutsceneResourceSegment)(<segment>5__5));
								goto end_IL_0086;
							case 5:
								<lease>5__4 = ((CutsceneStreamingState)(cutsceneStreamingState)).GetOrCreateSegmentLease((segmentIndex));
								if (CutsceneStreamingState.IsSegmentLoaderActive((<lease>5__4)))
								{
									num2 = 0;
									continue;
								}
								goto IL_00d9;
							case 6:
								{
									loader = <lease>5__4.Loader;
									HashSet<string>.Enumerator enumerator = ((CutsceneResourceSegment)(<segment>5__5)).Resources.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0256:
											num2 = 1;
											while (true)
											{
												switch (num2)
												{
												case 1:
													if (((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
													{
														num2 = 0;
														continue;
													}
													goto end_IL_020d;
												}
												string text = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
												((ALoader)(loader)).AddLoadTask((string)(text));
												goto IL_0256;
												continue;
												end_IL_020d:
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
											case 0:
												((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
												break;
											default:
												if (num < ExprUtility.Multiply((-1691519837), (0)))
												{
													num2 = 0;
													continue;
												}
												break;
											}
											break;
										}
									}
									num2 = 3;
									break;
								}
								IL_00d9:
								num2 = 2;
								continue;
								IL_0128:
								num2 = 7;
								continue;
							}
							goto IL_02be;
							continue;
							end_IL_0086:
							break;
						}
						goto end_IL_007a;
						IL_02be:
						ETTask eTTask = default;
						ref <LoadSegmentAsync>d__38 reference2 = default;
						ref <LoadSegmentAsync>d__38 reference3 = default;
						int num4 = default;
						while (true)
						{
							ref <LoadSegmentAsync>d__38 reference4;
							ref <LoadSegmentAsync>d__38 reference;
							int num3;
							switch (num2)
							{
							case 6:
								<failReason>5__3 = ((CutsceneStreamingState)(cutsceneStreamingState)).DescribeSegmentFailure((<lease>5__4), (CutsceneStreamingState.SegmentLoadOperation)(operation), (CutsceneResourceSegment)(<segment>5__5));
								goto IL_040a;
							case 7:
								((ETTask)(eTTask)).GetResult();
								reference4 = ref this;
								if (CutsceneStreamingState.IsSegmentLoaderActive((<lease>5__4)))
								{
									reference2 = ref reference4;
									num2 = 0;
									continue;
								}
								goto IL_04cb;
							default:
								eTTask = ((ETTask)(((ALoader)(loader)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 11;
									continue;
								}
								goto IL_02f7;
							case 0:
								reference4 = ref reference2;
								if (operation.Generation == cutsceneStreamingState.m_generation)
								{
									reference2 = ref reference4;
									num2 = 5;
									continue;
								}
								goto IL_04cb;
							case 5:
								reference4 = ref reference2;
								if (((CutsceneStreamingState)(cutsceneStreamingState)).IsActive)
								{
									reference2 = ref reference4;
									num2 = 4;
									continue;
								}
								goto IL_04cb;
							case 9:
								((HashSet<int>)(cutsceneStreamingState.m_loadedSegments)).Add((segmentIndex));
								goto IL_040a;
							case 10:
								reference3.<success>5__2 = (byte)num4 != 0;
								num2 = (<success>5__2 ? 9 : 6);
								continue;
							case 4:
								reference = ref reference2;
								num3 = (CutsceneStreamingState.AreSegmentResourcesCached((CutsceneResourceSegment)(<segment>5__5)) ? 1 : 0);
								goto IL_04d9;
							case 11:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 8:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_02f7;
							case 1:
								reference = ref reference2;
								num3 = 0;
								goto IL_04d9;
							case 2:
								{
									<segment>5__5 = null;
									break;
								}
								IL_04d9:
								num4 = num3;
								reference3 = ref reference;
								num2 = 10;
								continue;
								IL_02f7:
								num2 = 7;
								continue;
								IL_040a:
								num2 = 2;
								continue;
								IL_04cb:
								reference2 = ref reference4;
								num2 = 1;
								continue;
							}
							break;
						}
						end_IL_007a:;
					}
					catch (Exception ex)
					{
						int num2 = 2;
						object obj4 = default;
						Exception ex2 = default;
						object obj = default;
						object obj2 = default;
						while (true)
						{
							object obj3;
							string text2;
							switch (num2)
							{
							case 0:
								obj3 = obj4;
								text2 = "null";
								goto IL_057e;
							default:
								ex2 = ex;
								<failReason>5__3 = "exception";
								if (!(UnityEngine.Object)(cutsceneStreamingState.m_cutscene) != (UnityEngine.Object)(null))
								{
									obj4 = "[Story] Cutscene segment load failed. cutscene={0}, segment={1}, error={2}";
									num2 = 0;
								}
								else
								{
									obj4 = "[Story] Cutscene segment load failed. cutscene={0}, segment={1}, error={2}";
									num2 = 1;
								}
								continue;
							case 1:
								obj3 = obj4;
								text2 = ((UnityEngine.Object)(cutsceneStreamingState.m_cutscene)).name;
								goto IL_057e;
							case 3:
								{
									Log.Error((string)(ZString.Format((string)(obj), (string)(obj2), (segmentIndex), (Exception)(ex2))));
									break;
								}
								IL_057e:
								obj2 = text2;
								obj = obj3;
								num2 = 3;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 14;
						SegmentLoadOperation value = default;
						object obj7 = default;
						object obj8 = default;
						object obj6 = default;
						while (true)
						{
							object obj5;
							string text3;
							switch (num2)
							{
							case 13:
								if (((HashSet<int>)(cutsceneStreamingState.m_failedSegments)).Add((segmentIndex)))
								{
									num2 = 12;
									continue;
								}
								goto IL_06be;
							case 11:
								if (((CutsceneStreamingState)(cutsceneStreamingState)).IsActive)
								{
									num2 = 6;
									continue;
								}
								goto IL_06be;
							case 0:
								((CutsceneStreamingState)(cutsceneStreamingState)).ReleaseSegment((segmentIndex));
								goto IL_07a4;
							case 3:
								if (cutsceneStreamingState.m_loadingSegments.TryGetValue(segmentIndex, out value))
								{
									num2 = 10;
									continue;
								}
								goto IL_0699;
							case 6:
								if (operation.Generation == cutsceneStreamingState.m_generation)
								{
									num2 = 13;
									continue;
								}
								goto IL_06be;
							case 7:
								if (!<success>5__2)
								{
									num2 = 0;
									continue;
								}
								goto IL_07a4;
							case 2:
								Log.Error((string)(ZString.Format((string)(obj7), (string)(obj8), (segmentIndex), (string)(<failReason>5__3))));
								goto IL_06be;
							case 9:
								cutsceneStreamingState.m_loadingSegments.Remove(segmentIndex);
								goto IL_0699;
							case 1:
								if (!<success>5__2)
								{
									num2 = 11;
									continue;
								}
								goto IL_06be;
							case 8:
								obj5 = obj6;
								text3 = "null";
								break;
							case 12:
								if (!(UnityEngine.Object)(cutsceneStreamingState.m_cutscene) != (UnityEngine.Object)(null))
								{
									obj6 = "[Story] Cutscene segment load failed and will not retry. Playback continues. cutscene={0}, segment={1}, reason={2}";
									num2 = 8;
								}
								else
								{
									obj6 = "[Story] Cutscene segment load failed and will not retry. Playback continues. cutscene={0}, segment={1}, reason={2}";
									num2 = 4;
								}
								continue;
							case 5:
								CutsceneStreamingState.CompleteWaiters((CutsceneStreamingState.SegmentLoadOperation)(operation));
								goto end_IL_05bc;
							case 10:
								if (value == operation)
								{
									num2 = 9;
									continue;
								}
								goto IL_0699;
							default:
								if (num < 0)
								{
									num2 = 1;
									continue;
								}
								goto end_IL_05bc;
							case 4:
								{
									obj5 = obj6;
									text3 = ((UnityEngine.Object)(cutsceneStreamingState.m_cutscene)).name;
									break;
								}
								IL_0699:
								num2 = 7;
								continue;
								IL_07a4:
								num2 = 5;
								continue;
								IL_06be:
								num2 = 3;
								continue;
							}
							obj8 = text3;
							obj7 = obj5;
							num2 = 2;
							continue;
							end_IL_05bc:
							break;
						}
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					<failReason>5__3 = null;
					<lease>5__4 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<failReason>5__3 = null;
				<lease>5__4 = default;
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
		private struct <PlayWhenReadyAsync>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CutsceneStreamingState <>4__this;

			public float sampleTime;

			public float startTime;

			public float endTime;

			public Cutscene.WrapMode wrapMode;

			public Action<Cutscene.StopMode> callback;

			public Cutscene.PlayingDirection playDirection;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CutsceneStreamingState cutsceneStreamingState = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 7);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							((ETTask)(eTTask)).GetResult();
							if (((CutsceneStreamingState)(cutsceneStreamingState)).IsActive)
							{
								num2 = 3;
								continue;
							}
							goto IL_0165;
						case 6:
							if (!((CutsceneStreamingState)(cutsceneStreamingState)).IsRangeReady((1913848805), (sampleTime)))
							{
								goto IL_0165;
							}
							num2 = 4;
							continue;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							if (!(UnityEngine.Object)(cutsceneStreamingState.m_cutscene) == (UnityEngine.Object)(null))
							{
								num2 = 6;
								continue;
							}
							goto IL_0165;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0110;
						case 5:
							((CutsceneStreamingState)(cutsceneStreamingState)).LogLoadNotReady((string)("play"), (sampleTime));
							break;
						default:
							eTTask = ((ETTask)(((CutsceneStreamingState)(cutsceneStreamingState)).EnsureRangeAsync((1913848805), (sampleTime)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0110;
						case 4:
							{
								((Cutscene)(cutsceneStreamingState.m_cutscene)).Play((startTime), (endTime), (Cutscene.WrapMode)((int)wrapMode), (Action<Cutscene.StopMode>)(callback), (Cutscene.PlayingDirection)((int)playDirection));
								break;
							}
							IL_0165:
							num2 = 5;
							continue;
							IL_0110:
							num2 = 2;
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
		private struct <SeekWhenReadyAsync>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CutsceneStreamingState <>4__this;

			public float targetTime;

			private float <fromTime>5__2;

			private bool <pauseForLoading>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CutsceneStreamingState cutsceneStreamingState = <>4__this;
				try
				{
					if (num != 0)
					{
						int num2 = 0;
						ref <SeekWhenReadyAsync>d__27 reference4 = default;
						ref <SeekWhenReadyAsync>d__27 reference6 = default;
						float num5 = default;
						ref <SeekWhenReadyAsync>d__27 reference2 = default;
						int num6 = default;
						ref <SeekWhenReadyAsync>d__27 reference7 = default;
						while (true)
						{
							ref <SeekWhenReadyAsync>d__27 reference5;
							int num4;
							ref <SeekWhenReadyAsync>d__27 reference3;
							ref <SeekWhenReadyAsync>d__27 reference;
							float num3;
							switch (num2)
							{
							case 7:
								reference5 = ref reference4;
								num4 = (((((Cutscene)(cutsceneStreamingState.m_cutscene)).isPaused ? 1 : 0) == 0) ? 1 : 0);
								goto IL_0177;
							case 2:
								break;
							case 4:
								reference5 = ref reference4;
								num4 = 0;
								goto IL_0177;
							case 6:
								reference6.<fromTime>5__2 = num5;
								reference3 = ref this;
								if ((UnityEngine.Object)(cutsceneStreamingState.m_cutscene) != (UnityEngine.Object)(null))
								{
									reference4 = ref reference3;
									num2 = 1;
									continue;
								}
								goto IL_0169;
							case 3:
								reference = ref reference2;
								num3 = targetTime;
								goto IL_013d;
							default:
								if (!(UnityEngine.Object)(cutsceneStreamingState.m_cutscene) != (UnityEngine.Object)(null))
								{
									reference2 = ref this;
									num2 = 3;
								}
								else
								{
									reference2 = ref this;
									num2 = 5;
								}
								continue;
							case 1:
								reference3 = ref reference4;
								if (((Cutscene)(cutsceneStreamingState.m_cutscene)).isActive)
								{
									reference4 = ref reference3;
									num2 = 7;
									continue;
								}
								goto IL_0169;
							case 5:
								{
									reference = ref reference2;
									num3 = ((Cutscene)(cutsceneStreamingState.m_cutscene)).currentTime;
									goto IL_013d;
								}
								IL_0169:
								reference4 = ref reference3;
								num2 = 4;
								continue;
								IL_013d:
								num5 = num3;
								reference6 = ref reference;
								num2 = 6;
								continue;
								IL_0177:
								num6 = num4;
								reference7 = ref reference5;
								num2 = 2;
								continue;
							}
							break;
						}
						reference7.<pauseForLoading>5__3 = (byte)num6 != 0;
					}
					try
					{
						int num2 = ((num == 0) ? 4 : 5);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								if (!((Cutscene)(cutsceneStreamingState.m_cutscene)).isActive)
								{
									goto IL_0297;
								}
								goto IL_02c4;
							case 6:
								((CutsceneStreamingState)(cutsceneStreamingState)).LogLoadNotReady((string)("seek"), (targetTime));
								break;
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 9:
								if (((CutsceneStreamingState)(cutsceneStreamingState)).IsRangeReady((<fromTime>5__2), (targetTime)))
								{
									num2 = 2;
									continue;
								}
								goto IL_0297;
							case 10:
								if (<pauseForLoading>5__3)
								{
									num2 = 1;
									continue;
								}
								goto IL_02c4;
							case 7:
								((ETTask)(eTTask)).GetResult();
								if (((CutsceneStreamingState)(cutsceneStreamingState)).IsActive)
								{
									num2 = 11;
									continue;
								}
								goto IL_0297;
							case 4:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0258;
							case 8:
								eTTask = ((ETTask)(((CutsceneStreamingState)(cutsceneStreamingState)).EnsureRangeAsync((<fromTime>5__2), (targetTime)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0258;
							case 3:
								((Cutscene)(cutsceneStreamingState.m_cutscene)).PauseForStreaming();
								goto IL_020e;
							default:
								if (<pauseForLoading>5__3)
								{
									num2 = 3;
									continue;
								}
								goto IL_020e;
							case 11:
								if (!(UnityEngine.Object)(cutsceneStreamingState.m_cutscene) == (UnityEngine.Object)(null))
								{
									num2 = 10;
									continue;
								}
								goto IL_0297;
							case 2:
								{
									((Cutscene)(cutsceneStreamingState.m_cutscene)).SeekTo((targetTime));
									((CutsceneStreamingState)(cutsceneStreamingState)).PrefetchSegment((CutsceneResourceManifest.GetSegmentIndex((targetTime)) + (1)));
									break;
								}
								IL_0297:
								num2 = 6;
								continue;
								IL_020e:
								num2 = 8;
								continue;
								IL_0258:
								num2 = 7;
								continue;
								IL_02c4:
								num2 = 9;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 1:
								if ((UnityEngine.Object)(cutsceneStreamingState.m_cutscene) != (UnityEngine.Object)(null))
								{
									num2 = 2;
									continue;
								}
								break;
							default:
								if (num < 0)
								{
									num2 = 3;
									continue;
								}
								break;
							case 3:
								if (<pauseForLoading>5__3)
								{
									num2 = 1;
									continue;
								}
								break;
							case 2:
								((Cutscene)(cutsceneStreamingState.m_cutscene)).ResumeFromStreaming();
								break;
							}
							break;
						}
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SkipAllWhenReadyAsync>d__30 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CutsceneStreamingState <>4__this;

			public float terminalTime;

			private float <fromTime>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CutsceneStreamingState cutsceneStreamingState = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_00f7;
					}
					int num2 = 2;
					ref <SkipAllWhenReadyAsync>d__30 reference3 = default;
					float num4 = default;
					ref <SkipAllWhenReadyAsync>d__30 reference = default;
					while (true)
					{
						ref <SkipAllWhenReadyAsync>d__30 reference2;
						float num3;
						switch (num2)
						{
						case 3:
							reference3.<fromTime>5__2 = num4;
							break;
						case 4:
							reference2 = ref reference;
							num3 = ((Cutscene)(cutsceneStreamingState.m_cutscene)).currentTime;
							goto IL_00e6;
						case 1:
							reference2 = ref reference;
							num3 = terminalTime;
							goto IL_00e6;
						default:
							if (cutsceneStreamingState.m_stopPending)
							{
								goto end_IL_0034;
							}
							num2 = 0;
							continue;
						case 0:
							{
								cutsceneStreamingState.m_stopPending = (byte)(1) != 0;
								if (!(UnityEngine.Object)(cutsceneStreamingState.m_cutscene) != (UnityEngine.Object)(null))
								{
									reference = ref this;
									num2 = 1;
								}
								else
								{
									reference = ref this;
									num2 = 4;
								}
								continue;
							}
							IL_00e6:
							num4 = num3;
							reference3 = ref reference2;
							num2 = 3;
							continue;
						}
						goto IL_00f7;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_00f7:
					try
					{
						num2 = ((num != 0) ? 4 : 1);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								((CutsceneStreamingState)(cutsceneStreamingState)).LogLoadNotReady((string)("skip"), (terminalTime));
								break;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0284;
							default:
								eTTask = ((ETTask)(((CutsceneStreamingState)(cutsceneStreamingState)).EnsureRangeAsync((<fromTime>5__2), (terminalTime)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_0284;
							case 2:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 3:
								if (!(UnityEngine.Object)(cutsceneStreamingState.m_cutscene) == (UnityEngine.Object)(null))
								{
									num2 = 5;
									continue;
								}
								goto IL_0129;
							case 7:
								((ETTask)(eTTask)).GetResult();
								if (((CutsceneStreamingState)(cutsceneStreamingState)).IsActive)
								{
									num2 = 3;
									continue;
								}
								goto IL_0129;
							case 5:
								if (((CutsceneStreamingState)(cutsceneStreamingState)).IsRangeReady((<fromTime>5__2), (terminalTime)))
								{
									num2 = 6;
									continue;
								}
								goto IL_0129;
							case 6:
								{
									cutsceneStreamingState.m_stopPending = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									((Cutscene)(cutsceneStreamingState.m_cutscene)).SkipAll();
									break;
								}
								IL_0284:
								num2 = 7;
								continue;
								IL_0129:
								num2 = 0;
								continue;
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
									goto IL_0300;
								}
								break;
							case 0:
								cutsceneStreamingState.m_stopPending = (byte)(0) != 0;
								break;
							}
							break;
							IL_0300:
							num2 = 0;
						}
					}
					end_IL_002b:;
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
		private struct <StopWhenReadyAsync>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CutsceneStreamingState <>4__this;

			public float terminalTime;

			public Cutscene.StopMode stopMode;

			private float <fromTime>5__2;

			private bool <pauseForLoading>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CutsceneStreamingState cutsceneStreamingState = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_01d0;
					}
					int num2 = 0;
					ref <StopWhenReadyAsync>d__29 reference2 = default;
					ref <StopWhenReadyAsync>d__29 reference5 = default;
					ref <StopWhenReadyAsync>d__29 reference7 = default;
					int num6 = default;
					ref <StopWhenReadyAsync>d__29 reference3 = default;
					float num4 = default;
					while (true)
					{
						ref <StopWhenReadyAsync>d__29 reference6;
						int num5;
						ref <StopWhenReadyAsync>d__29 reference4;
						ref <StopWhenReadyAsync>d__29 reference;
						float num3;
						switch (num2)
						{
						case 5:
							cutsceneStreamingState.m_stopPending = (byte)(1) != 0;
							if (!(UnityEngine.Object)(cutsceneStreamingState.m_cutscene) != (UnityEngine.Object)(null))
							{
								reference2 = ref this;
								num2 = 3;
							}
							else
							{
								reference2 = ref this;
								num2 = 7;
							}
							continue;
						case 6:
							reference6 = ref reference5;
							num5 = (((((Cutscene)(cutsceneStreamingState.m_cutscene)).isPaused ? 1 : 0) == 0) ? 1 : 0);
							goto IL_01bf;
						case 2:
							reference6 = ref reference5;
							num5 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_01bf;
						case 8:
							reference7.<pauseForLoading>5__3 = (byte)num6 != 0;
							break;
						case 1:
							reference4 = ref reference5;
							if (((Cutscene)(cutsceneStreamingState.m_cutscene)).isActive)
							{
								reference5 = ref reference4;
								num2 = 6;
								continue;
							}
							goto IL_01b1;
						case 3:
							reference = ref reference2;
							num3 = terminalTime;
							goto IL_0185;
						default:
							if (!cutsceneStreamingState.m_stopPending)
							{
								num2 = 5;
								continue;
							}
							goto end_IL_0037;
						case 4:
							reference3.<fromTime>5__2 = num4;
							reference4 = ref this;
							if ((UnityEngine.Object)(cutsceneStreamingState.m_cutscene) != (UnityEngine.Object)(null))
							{
								reference5 = ref reference4;
								num2 = 1;
								continue;
							}
							goto IL_01b1;
						case 7:
							{
								reference = ref reference2;
								num3 = ((Cutscene)(cutsceneStreamingState.m_cutscene)).currentTime;
								goto IL_0185;
							}
							IL_01bf:
							num6 = num5;
							reference7 = ref reference6;
							num2 = 8;
							continue;
							IL_0185:
							num4 = num3;
							reference3 = ref reference;
							num2 = 4;
							continue;
							IL_01b1:
							reference5 = ref reference4;
							num2 = 2;
							continue;
						}
						goto IL_01d0;
						continue;
						end_IL_0037:
						break;
					}
					goto end_IL_002b;
					IL_01d0:
					try
					{
						num2 = ((num == 0) ? 1 : 3);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0288;
							case 8:
								if (!((CutsceneStreamingState)(cutsceneStreamingState)).IsRangeReady((<fromTime>5__2), (terminalTime)))
								{
									goto IL_0365;
								}
								num2 = 4;
								continue;
							case 2:
								((Cutscene)(cutsceneStreamingState.m_cutscene)).PauseForStreaming();
								goto IL_0359;
							case 7:
								((ETTask)(eTTask)).GetResult();
								if (((CutsceneStreamingState)(cutsceneStreamingState)).IsActive)
								{
									num2 = 9;
									continue;
								}
								goto IL_0365;
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 5:
								((CutsceneStreamingState)(cutsceneStreamingState)).LogLoadNotReady((string)("stop"), (terminalTime));
								break;
							case 6:
								eTTask = ((ETTask)(((CutsceneStreamingState)(cutsceneStreamingState)).EnsureRangeAsync((<fromTime>5__2), (terminalTime)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0288;
							default:
								if (<pauseForLoading>5__3)
								{
									num2 = 2;
									continue;
								}
								goto IL_0359;
							case 9:
								if (!(UnityEngine.Object)(cutsceneStreamingState.m_cutscene) == (UnityEngine.Object)(null))
								{
									num2 = 8;
									continue;
								}
								goto IL_0365;
							case 4:
								{
									cutsceneStreamingState.m_stopPending = (byte)(0) != 0;
									((Cutscene)(cutsceneStreamingState.m_cutscene)).Stop((Cutscene.StopMode)((int)stopMode));
									break;
								}
								IL_0365:
								num2 = 5;
								continue;
								IL_0288:
								num2 = 7;
								continue;
								IL_0359:
								num2 = 6;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 4;
						while (true)
						{
							switch (num2)
							{
							case 2:
								if (((Cutscene)(cutsceneStreamingState.m_cutscene)).isActive)
								{
									num2 = 0;
									continue;
								}
								break;
							case 1:
								((Cutscene)(cutsceneStreamingState.m_cutscene)).ResumeFromStreaming();
								break;
							default:
								if (num < 0)
								{
									num2 = 5;
									continue;
								}
								break;
							case 0:
								if (((Cutscene)(cutsceneStreamingState.m_cutscene)).isPaused)
								{
									num2 = 1;
									continue;
								}
								break;
							case 3:
								if ((UnityEngine.Object)(cutsceneStreamingState.m_cutscene) != (UnityEngine.Object)(null))
								{
									num2 = 2;
									continue;
								}
								break;
							case 5:
								cutsceneStreamingState.m_stopPending = (byte)(0) != 0;
								if (<pauseForLoading>5__3)
								{
									num2 = 3;
									continue;
								}
								break;
							}
							break;
						}
					}
					end_IL_002b:;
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
		private struct <WaitForPlaybackTimeAsync>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public float targetTime;

			public CutsceneStreamingState <>4__this;

			private int <segmentIndex>5__2;

			private bool <pauseTicket>5__3;

			private float <fromTime>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CutsceneStreamingState cutsceneStreamingState = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 2);
					CutsceneStreamingState cutsceneStreamingState4 = default;
					ref <WaitForPlaybackTimeAsync>d__26 reference3 = default;
					ETTask eTTask = default;
					ref <WaitForPlaybackTimeAsync>d__26 reference = default;
					float num3 = default;
					CutsceneStreamingState cutsceneStreamingState2 = default;
					float num5 = default;
					while (true)
					{
						CutsceneStreamingState cutsceneStreamingState3;
						float num6;
						ref <WaitForPlaybackTimeAsync>d__26 reference2;
						float num4;
						switch (num2)
						{
						case 0:
							cutsceneStreamingState3 = cutsceneStreamingState4;
							num6 = targetTime;
							goto IL_026b;
						case 11:
							cutsceneStreamingState.m_waitingSegment = <segmentIndex>5__2;
							<pauseTicket>5__3 = (byte)(0) != 0;
							if (!(UnityEngine.Object)(cutsceneStreamingState.m_cutscene) != (UnityEngine.Object)(null))
							{
								reference3 = ref this;
								num2 = 6;
							}
							else
							{
								reference3 = ref this;
								num2 = 7;
							}
							continue;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01bc;
						case 7:
							reference2 = ref reference3;
							num4 = ((Cutscene)(cutsceneStreamingState.m_cutscene)).currentTime;
							goto IL_0297;
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 12:
							reference.<fromTime>5__4 = num3;
							break;
						case 1:
							if (!(UnityEngine.Object)(cutsceneStreamingState.m_cutscene) != (UnityEngine.Object)(null))
							{
								cutsceneStreamingState4 = cutsceneStreamingState;
								num2 = 0;
							}
							else
							{
								cutsceneStreamingState4 = cutsceneStreamingState;
								num2 = 8;
							}
							continue;
						case 9:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 6:
							reference2 = ref reference3;
							num4 = targetTime;
							goto IL_0297;
						case 8:
							cutsceneStreamingState3 = cutsceneStreamingState4;
							num6 = ((Cutscene)(cutsceneStreamingState.m_cutscene)).currentTime;
							goto IL_026b;
						case 5:
							eTTask = ((ETTask)(((CutsceneStreamingState)(cutsceneStreamingState2)).EnsureRangeAsync((num5), (targetTime)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_01bc;
						case 3:
							<segmentIndex>5__2 = CutsceneResourceManifest.GetSegmentIndex((targetTime));
							num2 = ((cutsceneStreamingState.m_waitingSegment == <segmentIndex>5__2) ? 1 : 11);
							continue;
						default:
							{
								if (num != (1))
								{
									num2 = 3;
									continue;
								}
								break;
							}
							IL_0297:
							num3 = num4;
							reference = ref reference2;
							num2 = 12;
							continue;
							IL_01bc:
							num2 = 9;
							continue;
							IL_026b:
							num5 = num6;
							cutsceneStreamingState2 = cutsceneStreamingState3;
							num2 = 5;
							continue;
						}
						try
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								case 6:
									eTTask = ((ETTask)(((CutsceneStreamingState)(cutsceneStreamingState)).EnsureRangeAsync((<fromTime>5__4), (targetTime)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 3;
										continue;
									}
									goto IL_0365;
								case 8:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0365;
								case 5:
									if ((UnityEngine.Object)(cutsceneStreamingState.m_cutscene) != (UnityEngine.Object)(null))
									{
										num2 = 1;
										continue;
									}
									goto IL_0335;
								case 1:
									((Cutscene)(cutsceneStreamingState.m_cutscene)).PauseForStreaming();
									<pauseTicket>5__3 = (byte)(1) != 0;
									goto IL_0335;
								case 3:
									num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								default:
									num2 = ((num == (1)) ? 8 : 5);
									continue;
								case 4:
									((ETTask)(eTTask)).GetResult();
									if (((CutsceneStreamingState)(cutsceneStreamingState)).IsActive)
									{
										num2 = 2;
										continue;
									}
									break;
								case 7:
									((CutsceneStreamingState)(cutsceneStreamingState)).PrefetchSegment((ExprUtility.Add((<segmentIndex>5__2), (1))));
									break;
								case 2:
									{
										if (((CutsceneStreamingState)(cutsceneStreamingState)).IsRangeReady((<fromTime>5__4), (targetTime)))
										{
											num2 = 7;
											continue;
										}
										break;
									}
									IL_0365:
									num2 = 4;
									continue;
									IL_0335:
									num2 = 6;
									continue;
								}
								break;
							}
						}
						finally
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								case 3:
									if ((UnityEngine.Object)(cutsceneStreamingState.m_cutscene) != (UnityEngine.Object)(null))
									{
										num2 = 1;
										break;
									}
									goto end_IL_0493;
								case 2:
									if (<pauseTicket>5__3)
									{
										num2 = 3;
										break;
									}
									goto end_IL_0493;
								default:
									if (num < 0)
									{
										num2 = 5;
										break;
									}
									goto end_IL_0493;
								case 1:
									((Cutscene)(cutsceneStreamingState.m_cutscene)).ResumeFromStreaming();
									goto end_IL_0493;
								case 4:
									cutsceneStreamingState.m_waitingSegment = -1;
									goto IL_050a;
								case 5:
									{
										if (cutsceneStreamingState.m_waitingSegment == <segmentIndex>5__2)
										{
											num2 = 4;
											break;
										}
										goto IL_050a;
									}
									IL_050a:
									num2 = 2;
									break;
								}
								continue;
								end_IL_0493:
								break;
							}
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private readonly Cutscene m_cutscene;

		private readonly CutsceneResourceManifest m_manifest;

		private readonly bool m_baselineReady;

		private readonly HashSet<int> m_loadedSegments;

		private readonly HashSet<int> m_failedSegments;

		private readonly HashSet<int> m_pinnedSegments;

		private readonly Dictionary<int, int> m_heldSegments;

		private readonly Dictionary<int, AssetScopeBinder.LoaderLease> m_segmentLeases;

		private readonly Dictionary<int, SegmentLoadOperation> m_loadingSegments;

		private int m_generation;

		private int m_waitingSegment;

		private bool m_stopPending;

		public bool IsActive { get; private set; }

		public bool BaselineReady => m_baselineReady;

		public unsafe CutsceneStreamingState(Cutscene cutscene, CutsceneResourceManifest manifest, bool baselineReady, AssetScopeBinder.LoaderLease firstSegmentLease, bool firstSegmentReady)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					m_segmentLeases[ExprUtility.Multiply((-1691519837), (0))] = firstSegmentLease;
					((HashSet<int>)(m_loadedSegments)).Add((0));
					return;
				default:
					m_loadedSegments = new HashSet<int>();
					m_failedSegments = new HashSet<int>();
					m_pinnedSegments = new HashSet<int>();
					m_heldSegments = new Dictionary<int, int>();
					m_segmentLeases = new Dictionary<int, AssetScopeBinder.LoaderLease>();
					m_loadingSegments = new Dictionary<int, SegmentLoadOperation>();
					m_waitingSegment = -1;
					IsActive = (byte)(1) != 0;
					base..ctor();
					m_cutscene = cutscene;
					m_manifest = manifest;
					m_baselineReady = baselineReady;
					num = ((!(((AssetScopeBinder.LoaderLease*)((nint)(&firstSegmentLease)))->IsValid & firstSegmentReady)) ? 0 : 1);
					break;
				case 2:
					((HashSet<int>)(m_failedSegments)).Add((ExprUtility.Multiply((-1691519837), (0))));
					return;
				case 0:
					if (((AssetScopeBinder.LoaderLease*)((nint)(&firstSegmentLease)))->IsValid)
					{
						num = 4;
						break;
					}
					if (!firstSegmentReady)
					{
						num = 2;
						break;
					}
					return;
				case 4:
					AssetScopeBinder.Release((firstSegmentLease));
					((HashSet<int>)(m_failedSegments)).Add((ExprUtility.Multiply((-1691519837), (0))));
					return;
				}
			}
		}

		public CutsceneSegmentLoadView GetLoadView(int segmentIndex)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((HashSet<int>)(m_loadedSegments)).Contains((segmentIndex)))
					{
						num = 0;
						break;
					}
					return (CutsceneSegmentLoadView)2;
				case 4:
					if (!((HashSet<int>)(m_failedSegments)).Contains((segmentIndex)))
					{
						num = 5;
						break;
					}
					return (CutsceneSegmentLoadView)5;
				case 5:
					if (!m_loadingSegments.ContainsKey(segmentIndex))
					{
						num = 1;
						break;
					}
					return (CutsceneSegmentLoadView)3;
				case 3:
					return (CutsceneSegmentLoadView)(1);
				default:
					num = ((!((CutsceneStreamingState)(this)).HasResources((segmentIndex))) ? 3 : 4);
					break;
				case 0:
					return (CutsceneSegmentLoadView)(4);
				}
			}
		}

		public bool IsRangeReady(float fromTime, float toTime)
		{
			int num = 9;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					int num4 = CutsceneResourceManifest.GetSegmentIndex((fromTime));
					int num5 = CutsceneResourceManifest.GetSegmentIndex((toTime));
					int num6 = Mathf.Min((num4), (num5));
					num3 = Mathf.Max((num4), (num5));
					num2 = num6;
					goto IL_0141;
				}
				case 3:
					if (((CutsceneStreamingState)(this)).HasResources((num2)))
					{
						num = 8;
						break;
					}
					goto IL_0044;
				case 0:
					return (byte)(0) != 0;
				default:
					num = (m_baselineReady ? 5 : 2);
					break;
				case 7:
					if (!((HashSet<int>)(m_failedSegments)).Contains((num2)))
					{
						num = 3;
						break;
					}
					goto IL_0044;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0141;
				case 8:
					if (!((HashSet<int>)(m_loadedSegments)).Contains((num2)))
					{
						num = 0;
						break;
					}
					goto IL_0044;
				case 6:
					num = ((num2 > num3) ? 4 : 7);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					{
						return (byte)(1) != 0;
					}
					IL_0141:
					num = 6;
					break;
					IL_0044:
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<EnsureRangeAsync>d__22))]
		public unsafe ETTask EnsureRangeAsync(float fromTime, float toTime)
		{
			<EnsureRangeAsync>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.fromTime = fromTime;
			obj.toTime = toTime;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CutsceneStreamingState.<EnsureRangeAsync>d__22*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void BeginPlayback(float time, int direction)
		{
			int num = 3;
			int num2 = default;
			object obj2 = default;
			object obj3 = default;
			object obj4 = default;
			while (true)
			{
				object obj;
				string text;
				switch (num)
				{
				default:
					if (!((CutsceneStreamingState)(this)).IsActive)
					{
						return;
					}
					num = 4;
					break;
				case 4:
					num2 = CutsceneResourceManifest.GetSegmentIndex((time));
					if (!((CutsceneStreamingState)(this)).IsRangeReady((1913848805), (time)))
					{
						num = 0;
						break;
					}
					goto IL_005a;
				case 2:
					obj = obj2;
					text = ((UnityEngine.Object)(m_cutscene)).name;
					goto IL_00e8;
				case 0:
					if (!(UnityEngine.Object)(m_cutscene) != (UnityEngine.Object)(null))
					{
						obj2 = "[Story] Cutscene started before segment was ready. cutscene={0}, segment={1}";
						num = 1;
					}
					else
					{
						obj2 = "[Story] Cutscene started before segment was ready. cutscene={0}, segment={1}";
						num = 2;
					}
					break;
				case 5:
					Log.Error((string)(ZString.Format((string)(obj3), (string)(obj4), (num2))));
					goto IL_005a;
				case 1:
					obj = obj2;
					text = "null";
					goto IL_00e8;
				case 6:
					{
						((CutsceneStreamingState)(this)).PrefetchSegment((num2 + CutsceneStreamingState.NormalizeDirection((direction))));
						return;
					}
					IL_005a:
					num = 6;
					break;
					IL_00e8:
					obj4 = text;
					obj3 = obj;
					num = 5;
					break;
				}
			}
		}

		public void PrefetchNext(float time, int direction)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((CutsceneStreamingState)(this)).IsActive)
					{
						return;
					}
					break;
				case 1:
				{
					int num2 = CutsceneResourceManifest.GetSegmentIndex((time));
					((CutsceneStreamingState)(this)).PrefetchSegment((ExprUtility.Add((num2), (CutsceneStreamingState.NormalizeDirection((direction))))));
					return;
				}
				}
				num = 1;
			}
		}

		public unsafe void OnSampleCompleted(float time, int direction)
		{
			int num = 3;
			List<int> list = default;
			int key = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if ((UnityEngine.Object)(m_cutscene) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0098;
				case 0:
					if (((Cutscene)(m_cutscene)).playingWrapMode != Cutscene.WrapMode.Once)
					{
						num = 4;
						break;
					}
					goto IL_0098;
				default:
					if (!((CutsceneStreamingState)(this)).IsActive)
					{
						return;
					}
					num = 2;
					break;
				case 4:
					((HashSet<int>)(m_pinnedSegments)).Clear();
					return;
				case 1:
					{
						int num2 = CutsceneResourceManifest.GetSegmentIndex((time));
						int num3 = num2 + CutsceneStreamingState.NormalizeDirection((direction));
						VGame.Core.Pool.PooledObject<List<int>> pooledObject = VGame.Core.Pool.ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list)));
						try
						{
							switch (0)
							{
							default:
							{
								Dictionary<int, AssetScopeBinder.LoaderLease>.Enumerator enumerator = m_segmentLeases.GetEnumerator();
								try
								{
									while (true)
									{
										IL_01ae:
										num = 2;
										while (true)
										{
											switch (num)
											{
											case 4:
												if (!((HashSet<int>)(m_pinnedSegments)).Contains((key)))
												{
													num = 6;
													continue;
												}
												break;
											case 2:
												if (!enumerator.MoveNext())
												{
													goto end_IL_0101;
												}
												num = 5;
												continue;
											case 1:
												if (key != num3)
												{
													num = 4;
													continue;
												}
												break;
											case 0:
												if (!m_loadingSegments.ContainsKey(key))
												{
													num = 3;
													continue;
												}
												break;
											case 6:
												if (!m_heldSegments.ContainsKey(key))
												{
													num = 0;
													continue;
												}
												break;
											case 3:
												list.Add(key);
												break;
											default:
												key = enumerator.Current.Key;
												if (key != num2)
												{
													num = 1;
													continue;
												}
												break;
											}
											goto IL_01ae;
											continue;
											end_IL_0101:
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
								while (true)
								{
									switch (num)
									{
									case 2:
										num = ((num4 >= list.Count) ? 3 : 0);
										break;
									case 0:
										((CutsceneStreamingState)(this)).ReleaseSegment((list[num4]));
										num4 = ExprUtility.Add((num4), (1));
										goto IL_0282;
									default:
										num4 = 0;
										goto IL_0282;
									case 3:
										{
											((HashSet<int>)(m_pinnedSegments)).Clear();
											return;
										}
										IL_0282:
										num = 2;
										break;
									}
								}
							}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_0098:
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<WaitForPlaybackTimeAsync>d__26))]
		public unsafe ETTask WaitForPlaybackTimeAsync(float targetTime)
		{
			<WaitForPlaybackTimeAsync>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.targetTime = targetTime;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CutsceneStreamingState.<WaitForPlaybackTimeAsync>d__26*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SeekWhenReadyAsync>d__27))]
		public unsafe ETTask SeekWhenReadyAsync(float targetTime)
		{
			<SeekWhenReadyAsync>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.targetTime = targetTime;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CutsceneStreamingState.<SeekWhenReadyAsync>d__27*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayWhenReadyAsync>d__28))]
		public unsafe ETTask PlayWhenReadyAsync(float startTime, float endTime, Cutscene.WrapMode wrapMode, Action<Cutscene.StopMode> callback, Cutscene.PlayingDirection playDirection, float sampleTime)
		{
			<PlayWhenReadyAsync>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.startTime = startTime;
			obj.endTime = endTime;
			obj.wrapMode = wrapMode;
			obj.callback = callback;
			obj.playDirection = playDirection;
			obj.sampleTime = sampleTime;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CutsceneStreamingState.<PlayWhenReadyAsync>d__28*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<StopWhenReadyAsync>d__29))]
		public unsafe ETTask StopWhenReadyAsync(Cutscene.StopMode stopMode, float terminalTime)
		{
			<StopWhenReadyAsync>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.stopMode = stopMode;
			obj.terminalTime = terminalTime;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CutsceneStreamingState.<StopWhenReadyAsync>d__29*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SkipAllWhenReadyAsync>d__30))]
		public unsafe ETTask SkipAllWhenReadyAsync(float terminalTime)
		{
			<SkipAllWhenReadyAsync>d__30 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.terminalTime = terminalTime;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CutsceneStreamingState.<SkipAllWhenReadyAsync>d__30*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void Cancel()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((CutsceneStreamingState)(this)).IsActive)
					{
						return;
					}
					break;
				case 1:
					((CutsceneStreamingState)(this)).EndPlayback();
					((CutsceneStreamingState)(this)).IsActive = (((byte)(0))) != 0;
					return;
				}
				num = 1;
			}
		}

		public void EndPlayback()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((CutsceneStreamingState)(this)).IsActive)
					{
						return;
					}
					break;
				case 1:
				{
					m_generation += ExprUtility.Xor((-2097817526), (-2097817525));
					m_waitingSegment = -1;
					m_stopPending = (byte)(0) != 0;
					Dictionary<int, SegmentLoadOperation>.ValueCollection.Enumerator enumerator = m_loadingSegments.Values.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00c4:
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
									goto end_IL_008c;
								}
								CutsceneStreamingState.CompleteWaiters((CutsceneStreamingState.SegmentLoadOperation)(enumerator.Current));
								goto IL_00c4;
								continue;
								end_IL_008c:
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
					m_loadingSegments.Clear();
					Dictionary<int, AssetScopeBinder.LoaderLease>.ValueCollection.Enumerator enumerator2 = m_segmentLeases.Values.GetEnumerator();
					try
					{
						while (true)
						{
							IL_016c:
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
									goto end_IL_0134;
								}
								AssetScopeBinder.Release((enumerator2.Current));
								goto IL_016c;
								continue;
								end_IL_0134:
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
					}
					m_segmentLeases.Clear();
					((HashSet<int>)(m_loadedSegments)).Clear();
					((HashSet<int>)(m_failedSegments)).Clear();
					((HashSet<int>)(m_pinnedSegments)).Clear();
					m_heldSegments.Clear();
					return;
				}
				}
				num = 1;
			}
		}

		private void HoldSegments(int minSegment, int maxSegment)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					m_heldSegments[num2] = m_heldSegments.GetValueOrDefault(num2) + ExprUtility.Xor((-2097817526), (-2097817525));
					num2 = ExprUtility.Add((num2), (1));
					break;
				default:
					num2 = minSegment;
					break;
				case 0:
					if (num2 > maxSegment)
					{
						return;
					}
					num = 1;
					continue;
				}
				num = 0;
			}
		}

		private void UnholdSegments(int minSegment, int maxSegment)
		{
			int num = 5;
			int num2 = default;
			int value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					m_heldSegments[num2] = value - (1);
					goto IL_0058;
				case 3:
					num = ((value > (1)) ? 0 : 2);
					break;
				case 1:
					if (m_heldSegments.TryGetValue(num2, out value))
					{
						num = 3;
						break;
					}
					goto IL_0058;
				case 2:
					m_heldSegments.Remove(num2);
					goto IL_0058;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0091;
				case 6:
					if (num2 <= maxSegment)
					{
						num = 1;
						break;
					}
					return;
				default:
					{
						num2 = minSegment;
						goto IL_0091;
					}
					IL_0091:
					num = 6;
					break;
					IL_0058:
					num = 4;
					break;
				}
			}
		}

		internal void PrefetchSegment(int segmentIndex)
		{
						goto __obf_state_925_default;
			__obf_state_925_default:
				if (!((CutsceneStreamingState)(this)).IsActive)
				{
					return;
				}
				goto __obf_state_925_3;
			__obf_state_925_3:
				if (segmentIndex >= 0)
				{
					goto __obf_state_925_2;
				}
				return;
			__obf_state_925_0:
				if (!((HashSet<int>)(m_loadedSegments)).Contains((segmentIndex)))
				{
					goto __obf_state_925_6;
				}
				return;
			__obf_state_925_6:
				if (!((HashSet<int>)(m_failedSegments)).Contains((segmentIndex)))
				{
					goto __obf_state_925_5;
				}
				return;
			__obf_state_925_2:
				if (!((CutsceneStreamingState)(this)).HasResources((segmentIndex)))
				{
					return;
				}
				goto __obf_state_925_0;
			__obf_state_925_5:
				if (m_loadingSegments.ContainsKey(segmentIndex))
				{
					return;
				}
				goto __obf_state_925_1;
			__obf_state_925_1:
				((CutsceneStreamingState)(this)).StartSegmentLoad((segmentIndex));
				return;


		}

		private ETTask EnsureSegmentAsync(int segmentIndex)
		{
			int num = 2;
			SegmentLoadOperation value = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (segmentIndex >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						break;
					}
					goto IL_00d6;
				case 6:
				{
					value = new SegmentLoadOperation(m_generation);
					m_loadingSegments.Add(segmentIndex, value);
					ETTask eTTask2 = ETTask.Create((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					value.Waiters.Add(eTTask2);
					((ETTask)(((CutsceneStreamingState)(this)).LoadSegmentAsync((segmentIndex), (CutsceneStreamingState.SegmentLoadOperation)(value)))).Coroutine();
					return eTTask2;
				}
				case 1:
					num = (m_loadingSegments.TryGetValue(segmentIndex, out value) ? 0 : 6);
					break;
				case 5:
					if (((HashSet<int>)(m_failedSegments)).Contains((segmentIndex)))
					{
						goto IL_00d6;
					}
					num = 1;
					break;
				case 3:
					if (((CutsceneStreamingState)(this)).HasResources((segmentIndex)))
					{
						num = 8;
						break;
					}
					goto IL_00d6;
				case 7:
					return ETTask.CompletedTask;
				default:
					if (((CutsceneStreamingState)(this)).IsActive)
					{
						num = 4;
						break;
					}
					goto IL_00d6;
				case 8:
					if (!((HashSet<int>)(m_loadedSegments)).Contains((segmentIndex)))
					{
						num = 5;
						break;
					}
					goto IL_00d6;
				case 0:
					{
						ETTask eTTask = ETTask.Create((((byte)(0))) != 0);
						value.Waiters.Add(eTTask);
						return eTTask;
					}
					IL_00d6:
					num = 7;
					break;
				}
			}
		}

		private SegmentLoadOperation StartSegmentLoad(int segmentIndex)
		{
			SegmentLoadOperation segmentLoadOperation = new SegmentLoadOperation(m_generation);
			m_loadingSegments.Add(segmentIndex, segmentLoadOperation);
			((ETTask)(((CutsceneStreamingState)(this)).LoadSegmentAsync((segmentIndex), (CutsceneStreamingState.SegmentLoadOperation)(segmentLoadOperation)))).Coroutine();
			return segmentLoadOperation;
		}

		[AsyncStateMachine(typeof(<LoadSegmentAsync>d__38))]
		private unsafe ETTask LoadSegmentAsync(int segmentIndex, SegmentLoadOperation operation)
		{
			<LoadSegmentAsync>d__38 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.segmentIndex = segmentIndex;
			obj.operation = operation;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CutsceneStreamingState.<LoadSegmentAsync>d__38*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe static bool AreSegmentResourcesCached(CutsceneResourceSegment segment)
		{
			switch (0)
			{
			default:
			{
				HashSet<string>.Enumerator enumerator = ((CutsceneResourceSegment)(segment)).Resources.GetEnumerator();
				try
				{
					while (true)
					{
						IL_008c:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								return (byte)(0) != 0;
							case 2:
								if (!((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									goto end_IL_0033;
								}
								num = 1;
								continue;
							}
							if (AssetCache.GetCacheObject((string)(((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current)) == null)
							{
								num = 0;
								continue;
							}
							goto IL_008c;
							continue;
							end_IL_0033:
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
				return 0 switch
				{
					_ => (byte)(1) != 0, 
				};
			}
			}
		}

		private unsafe string DescribeSegmentFailure(AssetScopeBinder.LoaderLease lease, SegmentLoadOperation operation, CutsceneResourceSegment segment)
		{
			int num = 2;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ZString.Format((string)("playback restarted (operationGeneration={0}, currentGeneration={1})"), (operation.Generation), (m_generation));
				case 4:
					num = ((operation.Generation == m_generation) ? 3 : 1);
					break;
				default:
					if (((CutsceneStreamingState)(this)).IsActive)
					{
						num = 4;
						break;
					}
					return "streaming state inactive";
				case 3:
					if (CutsceneStreamingState.IsSegmentLoaderActive((lease)))
					{
						num = 0;
						break;
					}
					return "loader released";
				case 0:
				{
					Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
					try
					{
						switch (0)
						{
						default:
						{
							int num2 = 0;
							HashSet<string>.Enumerator enumerator = ((CutsceneResourceSegment)(segment)).Resources.GetEnumerator();
							try
							{
								while (true)
								{
									IL_01cd:
									num = 5;
									while (true)
									{
										switch (num)
										{
										default:
											text = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
											if (AssetCache.GetCacheObject((string)(text)) == null)
											{
												num = 2;
												continue;
											}
											break;
										case 0:
											if (num2 > (1))
											{
												num = 1;
												continue;
											}
											goto IL_0153;
										case 5:
											if (((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
											{
												num = 3;
												continue;
											}
											goto end_IL_00f8;
										case 2:
											num2 = ExprUtility.Add((num2), (1));
											if (num2 <= 5)
											{
												num = 0;
												continue;
											}
											break;
										case 4:
											((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(text));
											break;
										case 1:
											{
												((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(", "));
												goto IL_0153;
											}
											IL_0153:
											num = 4;
											continue;
										}
										goto IL_01cd;
										continue;
										end_IL_00f8:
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
							return ((num2 != 0) ? 1 : 0) switch
							{
								1 => ZString.Format((string)("resources not cached (total={0}): {1}"), (num2), (string)(utf16ValueStringBuilder.ToString())), 
								_ => "unknown", 
							};
						}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)utf16ValueStringBuilder/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
		}

		private static void CompleteWaiters(SegmentLoadOperation operation)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((ETTask)(operation.Waiters[num2])).SetResult();
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0073;
				default:
					num2 = 0;
					goto IL_0073;
				case 1:
					num = ((num2 >= operation.Waiters.Count) ? 3 : 0);
					break;
				case 3:
					{
						operation.Waiters.Clear();
						return;
					}
					IL_0073:
					num = 1;
					break;
				}
			}
		}

		private void LogLoadNotReady(string operation, float targetTime)
		{
			int num = 3;
			object obj5 = default;
			object obj7 = default;
			object obj = default;
			object obj2 = default;
			object obj3 = default;
			while (true)
			{
				object obj4;
				object obj6;
				string text;
				switch (num)
				{
				case 1:
					obj4 = obj5;
					obj6 = obj7;
					text = ((UnityEngine.Object)(m_cutscene)).name;
					goto IL_0072;
				case 2:
					obj4 = obj5;
					obj6 = obj7;
					text = "null";
					goto IL_0072;
				case 0:
					{
						Log.Error((string)(ZString.Format((string)(obj), (string)(obj2), (string)(obj3), (targetTime))));
						return;
					}
					IL_0072:
					obj3 = text;
					obj2 = obj6;
					obj = obj4;
					num = 0;
					continue;
				}
				if (!(UnityEngine.Object)(m_cutscene) != (UnityEngine.Object)(null))
				{
					obj7 = operation;
					obj5 = "[Story] Cutscene cannot {0}: required segments failed to load. cutscene={1}, target={2}";
					num = 2;
				}
				else
				{
					obj7 = operation;
					obj5 = "[Story] Cutscene cannot {0}: required segments failed to load. cutscene={1}, target={2}";
					num = 1;
				}
			}
		}

		private unsafe bool HasResources(int segmentIndex)
		{
			int num = 1;
			CutsceneResourceSegment cutsceneResourceSegment = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (((CutsceneResourceSegment)(cutsceneResourceSegment)).IsEmpty ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 0:
					return (byte)(0) != 0;
				}
				num = ((!((CutsceneResourceManifest)(m_manifest)).TryGetSegment((segmentIndex), out *(CutsceneResourceSegment*)((UIntPtr)(&cutsceneResourceSegment)))) ? 0 : 2);
			}
		}

		private unsafe AssetScopeBinder.LoaderLease GetOrCreateSegmentLease(int segmentIndex)
		{
			int num = 3;
			AssetScopeBinder.LoaderLease value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (CutsceneStreamingState.IsSegmentLoaderActive((value)))
					{
						return value;
					}
					goto IL_0028;
				default:
					if (m_segmentLeases.TryGetValue(segmentIndex, out value))
					{
						num = 2;
						continue;
					}
					goto IL_0028;
				case 0:
					m_segmentLeases[segmentIndex] = value;
					break;
				case 1:
					{
						value = AssetScopeBinder.AcquireLoader((string)(ZString.Format((string)("cutscene_segment_{0}"), (segmentIndex))));
						if (((AssetScopeBinder.LoaderLease*)((nint)(&value)))->IsValid)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0028:
					num = 1;
					continue;
				}
				break;
			}
			return value;
		}

		private unsafe static bool IsSegmentLoaderActive(AssetScopeBinder.LoaderLease lease)
		{
						goto __obf_state_926_default;
			__obf_state_926_default:
				if (((AssetScopeBinder.LoaderLease*)((nint)(&lease)))->IsValid)
				{
					goto __obf_state_926_2;
				}
				goto IL_0036;
			__obf_state_926_0:
				return ((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).IsLeaseActive((ALoader)(lease.Loader), (lease.LeaseId));
			__obf_state_926_2:
				if (ET.Singleton<LoaderComponent>.Instance != null)
				{
					goto __obf_state_926_0;
				}
				goto IL_0036;
			__obf_state_926_3:
				{
					return (byte)(0) != 0;
				}
			IL_0036:
				goto __obf_state_926_3;


		}

		private void ReleaseSegment(int segmentIndex)
		{
			int num = 0;
			AssetScopeBinder.LoaderLease value = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = (m_segmentLeases.TryGetValue(segmentIndex, out value) ? 2 : 1);
					break;
				case 1:
					((HashSet<int>)(m_loadedSegments)).Remove((segmentIndex));
					return;
				case 2:
					m_segmentLeases.Remove(segmentIndex);
					((HashSet<int>)(m_loadedSegments)).Remove((segmentIndex));
					AssetScopeBinder.Release((value));
					return;
				}
			}
		}

		private static int NormalizeDirection(int direction)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ExprUtility.Xor((-2097817526), (-2097817525));
				}
				if (direction >= ExprUtility.Multiply((-1691519837), (0)))
				{
					num = 0;
					continue;
				}
				return -1;
			}
		}
	}
}
