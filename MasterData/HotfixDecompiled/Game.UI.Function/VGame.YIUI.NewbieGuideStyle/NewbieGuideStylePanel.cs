namespace VGame.YIUI.NewbieGuideStyle
{
	[PanelEvent]
	public sealed class NewbieGuideStylePanel : NewbieGuideStylePanelBase, IYIUIOpen<NewbieGuideStyleData>, IYIUIOpen, IYIUIBanClose
	{
		private struct ItemFollowBinding
		{
			public NewbieGuideStyleItem Item;

			public bool ByHole;

			public int HoleIndex;

			public Vector2 BaseCenter;
		}

		private sealed class PreviewHighlightFollower : MonoBehaviour
		{
			public RectTransform Target;

			public RectTransform Space;

			private RectTransform _rect;

			private static readonly Vector3[] s_corners = new Vector3[4];

			private void Awake()
			{
				_rect = (RectTransform)((UnityEngine.Component)(this)).transform;
			}

			private unsafe void LateUpdate()
			{
								goto __obf_state_489_default;
				__obf_state_489_4:
					((GameObject)(((UnityEngine.Component)(this)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				__obf_state_489_0:
					if ((UnityEngine.Object)(Space) == (UnityEngine.Object)(null))
					{
						goto IL_0025;
					}
					goto __obf_state_489_1;
				__obf_state_489_2:
					if (!((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeSelf)
					{
						return;
					}
					goto __obf_state_489_4;
				__obf_state_489_default:
					if (!(UnityEngine.Object)(Target) == (UnityEngine.Object)(null))
					{
						goto __obf_state_489_0;
					}
					goto IL_0025;
				__obf_state_489_1:
					{
						((RectTransform)(Target)).GetWorldCorners((s_corners));
						Vector3 vector = ((Transform)(Space)).InverseTransformPoint((s_corners[ExprUtility.Multiply((-1691519837), (0))]));
						Vector3 vector2 = ((Transform)(Space)).InverseTransformPoint((s_corners[2]));
						Rect rect = ((RectTransform)(Space)).rect;
						((RectTransform)(_rect)).offsetMin = (new Vector2(Mathf.Min((vector.x), (vector2.x)) - ((Rect*)((nint)(&rect)))->xMin, ExprUtility.Subtract((Mathf.Min((vector.y), (vector2.y))), (((Rect*)((nint)(&rect)))->yMin))));
						((RectTransform)(_rect)).offsetMax = (new Vector2(Mathf.Max((vector.x), (vector2.x)) - ((Rect*)((nint)(&rect)))->xMin, Mathf.Max((vector.y), (vector2.y)) - ((Rect*)((nint)(&rect)))->yMin));
						return;
					}
				IL_0025:
					goto __obf_state_489_2;


			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass102_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<ReportMissingHoleTargets>b__0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Func<ETTask> close;

				public <>c__DisplayClass102_0 <>4__this;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass102_0 obj = <>4__this;
					try
					{
						int num2 = ((num != 0) ? 2 : 0);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								eTTask = ((ETTask)(close())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_009f;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_009f;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									((ETTask)(obj.waiter)).SetResult();
									break;
								}
								IL_009f:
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

			public ETTask waiter;

			[AsyncStateMachine(typeof(<<ReportMissingHoleTargets>b__0>d))]
			internal unsafe ETTask <ReportMissingHoleTargets>b__0(MessageBoxStyle style, Func<ETTask> close)
			{
				<<ReportMissingHoleTargets>b__0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.close = close;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ApplyData>d__51 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public NewbieGuideStylePanel <>4__this;

			public NewbieGuideStyleData data;

			public bool reusing;

			private int <blockCode>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideStylePanel newbieGuideStylePanel = <>4__this;
				bool flag;
				try
				{
					if (num != 0)
					{
						int num2 = 0;
						ref <ApplyData>d__51 reference = default;
						int num4 = default;
						ref <ApplyData>d__51 reference3 = default;
						while (true)
						{
							ref <ApplyData>d__51 reference2;
							int num3;
							switch (num2)
							{
							case 2:
								reference2 = ref reference;
								num3 = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).BanLayerOptionForever();
								goto IL_00d2;
							case 1:
								reference2 = ref reference;
								num3 = 0;
								goto IL_00d2;
							case 3:
								break;
							default:
								{
									((NewbieGuideStylePanel)(newbieGuideStylePanel)).ReleaseStepReadyBlock();
									if (YIUIFramework.Singleton<PanelMgr>.Inst == null)
									{
										reference = ref this;
										num2 = 1;
									}
									else
									{
										reference = ref this;
										num2 = 2;
									}
									continue;
								}
								IL_00d2:
								num4 = num3;
								reference3 = ref reference2;
								num2 = 3;
								continue;
							}
							break;
						}
						reference3.<blockCode>5__2 = num4;
						newbieGuideStylePanel._stepReadyBlockCode = <blockCode>5__2;
					}
					try
					{
						int num2 = ((num != 0) ? 1 : 0);
						ETTask<bool> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								eTTask = ((ETTask<bool>)(((NewbieGuideStylePanel)(newbieGuideStylePanel)).ApplyDataCore((NewbieGuideStyleData)(data), ((reusing ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_0144;
							case 0:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0144;
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								{
									flag = ((ETTask<bool>)(eTTask)).GetResult();
									break;
								}
								IL_0144:
								num2 = 2;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 2;
									continue;
								}
								break;
							case 0:
								((NewbieGuideStylePanel)(newbieGuideStylePanel)).ReleaseStepReadyBlock();
								break;
							case 2:
								if (newbieGuideStylePanel._stepReadyBlockCode == <blockCode>5__2)
								{
									num2 = 0;
									continue;
								}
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ApplyDataCore>d__53 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public NewbieGuideStylePanel <>4__this;

			public bool reusing;

			public NewbieGuideStyleData data;

			private bool <skipStepShow>5__2;

			private int <stepGeneration>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideStylePanel newbieGuideStylePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = num switch
					{
						1 => 23, 
						0 => 21, 
						2 => 17, 
						_ => 31, 
					};
					object obj6 = default;
					int num26 = default;
					int num28 = default;
					int num30 = default;
					int num32 = default;
					int num34 = default;
					ETTask eTTask = default;
					List<string> list2 = default;
					ref <ApplyDataCore>d__53 reference2 = default;
					ref <ApplyDataCore>d__53 reference4 = default;
					object obj2 = default;
					int num4 = default;
					int num6 = default;
					int num8 = default;
					int num10 = default;
					List<GuideHole> list = default;
					object obj4 = default;
					int num24 = default;
					int num23 = default;
					int num22 = default;
					int num21 = default;
					int num20 = default;
					List<GuideCompositePresent> list3 = default;
					ref <ApplyDataCore>d__53 reference3 = default;
					int num13 = default;
					object obj3 = default;
					int num14 = default;
					int num15 = default;
					int num16 = default;
					int num17 = default;
					int num18 = default;
					int num19 = default;
					while (true)
					{
						object obj5;
						int num25;
						int num27;
						int num29;
						int num31;
						int num33;
						int num35;
						ref <ApplyDataCore>d__53 reference5;
						object obj;
						int num3;
						int num5;
						int num7;
						int num9;
						int num11;
						ref <ApplyDataCore>d__53 reference;
						int num12;
						switch (num2)
						{
						case 29:
							obj5 = obj6;
							num25 = num26;
							num27 = num28;
							num29 = num30;
							num31 = num32;
							num33 = num34;
							num35 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_084f;
						case 6:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 17:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_018e;
						case 2:
							((ETTask)(((NewbieGuideStylePanel)(newbieGuideStylePanel)).ReportMissingHoleTargets((List<string>)(list2)))).Coroutine();
							flag = (byte)(1) != 0;
							break;
						case 19:
							reference5 = ref reference2;
							if (reusing)
							{
								reference4 = ref reference5;
								num2 = 10;
								continue;
							}
							goto IL_07a7;
						case 28:
							if (!newbieGuideStylePanel._stepLoopPlaying)
							{
								num2 = 16;
								continue;
							}
							goto IL_012c;
						case 24:
							obj = obj2;
							num3 = num4;
							num5 = num6;
							num7 = num8;
							num9 = num10;
							num11 = list.Count;
							goto IL_0803;
						case 11:
							flag = (byte)(0) != 0;
							break;
						case 4:
						{
							((NewbieGuideStylePanel)(newbieGuideStylePanel)).ApplyClickDescPositionState();
							int guideID = newbieGuideStylePanel._data.GuideID;
							int stepID = newbieGuideStylePanel._data.StepID;
							EGuideCompleteMode completeMode = newbieGuideStylePanel._data.CompleteMode;
							int delayMs = newbieGuideStylePanel._data.DelayMs;
							List<GuideHole> holes = newbieGuideStylePanel._data.Holes;
							if (holes == null)
							{
								list = holes;
								num10 = delayMs;
								num8 = (int)completeMode;
								num6 = stepID;
								num4 = guideID;
								obj2 = "[新手引导][_data] 赋值(正式) GuideID:{0} StepID:{1} 完成方式:{2} 延迟:{3}ms 挖孔:{4} 表现:{5} CompleteEventKey:{6}";
								num2 = 27;
							}
							else
							{
								list = holes;
								num10 = delayMs;
								num8 = (int)completeMode;
								num6 = stepID;
								num4 = guideID;
								obj2 = "[新手引导][_data] 赋值(正式) GuideID:{0} StepID:{1} 完成方式:{2} 延迟:{3}ms 挖孔:{4} 表现:{5} CompleteEventKey:{6}";
								num2 = 24;
							}
							continue;
						}
						case 26:
							((ETTask)(eTTask)).GetResult();
							goto IL_012c;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							reference = ref reference2;
							num12 = ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_07c3;
						case 13:
						{
							object obj7 = obj4;
							int num36 = num24;
							int num37 = num23;
							int num38 = num22;
							int num39 = num21;
							int num40 = num20;
							List<GuideCompositePresent> items = newbieGuideStylePanel._data.Items;
							if (items == null)
							{
								list3 = items;
								num34 = num40;
								num32 = num39;
								num30 = num38;
								num28 = num37;
								num26 = num36;
								obj6 = obj7;
								num2 = 29;
							}
							else
							{
								list3 = items;
								num34 = num40;
								num32 = num39;
								num30 = num38;
								num28 = num37;
								num26 = num36;
								obj6 = obj7;
								num2 = 12;
							}
							continue;
						}
						case 12:
							obj5 = obj6;
							num25 = num26;
							num27 = num28;
							num29 = num30;
							num31 = num32;
							num33 = num34;
							num35 = list3.Count;
							goto IL_084f;
						case 21:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0281;
						default:
							((NewbieGuideStylePanel)(newbieGuideStylePanel)).CancelStepAnimations();
							((NewbieGuideStylePanel)(newbieGuideStylePanel)).StopCompleteLogic();
							if (!newbieGuideStylePanel._skipNextStepShow)
							{
								reference2 = ref this;
								num2 = 19;
							}
							else
							{
								reference2 = ref this;
								num2 = 3;
							}
							continue;
						case 7:
							reference = ref reference4;
							num12 = (data.EnterSeamlessly ? 1 : 0);
							goto IL_07c3;
						case 33:
							reference3.<skipStepShow>5__2 = (byte)num13 != 0;
							newbieGuideStylePanel._skipNextStepShow = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							<stepGeneration>5__3 = newbieGuideStylePanel._stepGeneration;
							newbieGuideStylePanel._stepAnimationCancel = new ETCancellationToken();
							newbieGuideStylePanel._isPreview = (byte)(0) != 0;
							((NewbieGuideStylePanel)(newbieGuideStylePanel)).ClearPreviewHighlight();
							((NewbieGuideStylePanel)(newbieGuideStylePanel)).HideTimeoutPersistentTip();
							newbieGuideStylePanel._data = data;
							num2 = ((newbieGuideStylePanel._data != null) ? 4 : 11);
							continue;
						case 30:
							eTTask = ((ETTask)(((NewbieGuideStylePanel)(newbieGuideStylePanel)).PlayStepShowThenLoopAsync((ETCancellationToken)(newbieGuideStylePanel._stepAnimationCancel)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_018e;
						case 14:
							((NewbieGuideStylePanel)(newbieGuideStylePanel)).RefreshHole();
							list2 = ((NewbieGuideStylePanel)(newbieGuideStylePanel)).CollectMissingHoles();
							num2 = ((list2.Count <= 0) ? 8 : 2);
							continue;
						case 32:
							flag = (byte)(1) != 0;
							break;
						case 10:
							reference5 = ref reference4;
							if (data != null)
							{
								reference4 = ref reference5;
								num2 = 7;
								continue;
							}
							goto IL_07a7;
						case 25:
							((ETTask)(eTTask)).GetResult();
							num2 = (((NewbieGuideStylePanel)(newbieGuideStylePanel)).IsCurrentStep((NewbieGuideStyleData)(data), (<stepGeneration>5__3)) ? 5 : 0);
							continue;
						case 0:
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 15:
							reference = ref reference4;
							num12 = 0;
							goto IL_07c3;
						case 5:
							((NewbieGuideStylePanel)(newbieGuideStylePanel)).RefreshContinueButton();
							((NewbieGuideStylePanel)(newbieGuideStylePanel)).StartCompleteLogic();
							((NewbieGuideStylePanel)(newbieGuideStylePanel)).ReleaseStepReadyBlock();
							((NewbieGuideStylePanel)(newbieGuideStylePanel)).TryPlayHoleEffectShowAnim((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							num2 = (<skipStepShow>5__2 ? 28 : 30);
							continue;
						case 23:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02f0;
						case 9:
							Log.Info((string)(ZString.Format((string)(obj3), (num14), (num15), (EGuideCompleteMode)(num16), (num17), (num18), (num19), (string)(newbieGuideStylePanel._data.CompleteEventKey))));
							GuideSpecialTargetUtil.ClearTargetCache();
							newbieGuideStylePanel._resultFired = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideWaitEventNotify>)(new Action<Evt_NewbieGuideWaitEventNotify>(newbieGuideStylePanel.OnWaitEventNotify)), (((byte)(0))) != 0);
							newbieGuideStylePanel._targetRectCache.Clear();
							NewbieGuideLocator.ClearCache();
							eTTask = ((ETTask)(((NewbieGuideStylePanel)(newbieGuideStylePanel)).PreloadImages())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0281;
						case 18:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 22:
							((ETTask)(eTTask)).GetResult();
							num2 = ((!((NewbieGuideStylePanel)(newbieGuideStylePanel)).IsCurrentStep((NewbieGuideStyleData)(data), (<stepGeneration>5__3))) ? 32 : 14);
							continue;
						case 8:
							eTTask = ((ETTask)(((NewbieGuideStylePanel)(newbieGuideStylePanel)).RefreshItems())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 18;
								continue;
							}
							goto IL_02f0;
						case 27:
							obj = obj2;
							num3 = num4;
							num5 = num6;
							num7 = num8;
							num9 = num10;
							num11 = 0;
							goto IL_0803;
						case 16:
							((NewbieGuideStylePanel)(newbieGuideStylePanel)).PlayStepLoop((ETCancellationToken)(newbieGuideStylePanel._stepAnimationCancel));
							goto IL_012c;
						case 20:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_07c3:
							num13 = num12;
							reference3 = ref reference;
							num2 = 33;
							continue;
							IL_02f0:
							num2 = 25;
							continue;
							IL_018e:
							num2 = 26;
							continue;
							IL_0803:
							num20 = num11;
							num21 = num9;
							num22 = num7;
							num23 = num5;
							num24 = num3;
							obj4 = obj;
							num2 = 13;
							continue;
							IL_012c:
							num2 = 20;
							continue;
							IL_084f:
							num19 = num35;
							num18 = num33;
							num17 = num31;
							num16 = num29;
							num15 = num27;
							num14 = num25;
							obj3 = obj5;
							num2 = 9;
							continue;
							IL_07a7:
							reference4 = ref reference5;
							num2 = 15;
							continue;
							IL_0281:
							num2 = 22;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <FinishStepAsync>d__71 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideStylePanel <>4__this;

			public bool success;

			public string reason;

			private NewbieGuideStyleData <data>5__2;

			private int <stepGeneration>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideStylePanel newbieGuideStylePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 12);
					int num3 = default;
					ETTask eTTask = default;
					while (true)
					{
						bool flag;
						switch (num2)
						{
						case 9:
							num2 = ((num3 != 0) ? 1 : 2);
							continue;
						case 0:
							((ETTask)(eTTask)).GetResult();
							if (!((NewbieGuideStylePanel)(newbieGuideStylePanel)).IsCurrentStep((NewbieGuideStyleData)(<data>5__2), (<stepGeneration>5__3)))
							{
								break;
							}
							goto IL_00b6;
						case 7:
							<data>5__2 = newbieGuideStylePanel._data;
							<stepGeneration>5__3 = newbieGuideStylePanel._stepGeneration;
							newbieGuideStylePanel._resultFired = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							newbieGuideStylePanel._stepReady = (byte)(0) != 0;
							((NewbieGuideStylePanel)(newbieGuideStylePanel)).StopCompleteLogic();
							num2 = (success ? 10 : 11);
							continue;
						case 3:
							if (newbieGuideStylePanel._resultFired)
							{
								break;
							}
							num2 = 7;
							continue;
						case 2:
							((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideStepAdvancing
							{
								GuideID = <data>5__2.GuideID,
								StepID = <data>5__2.StepID,
								Success = success
							}));
							eTTask = ((ETTask)(((NewbieGuideStylePanel)(newbieGuideStylePanel)).PlayStepExitAnimationsAsync((ETCancellationToken)(newbieGuideStylePanel._stepAnimationCancel)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0220;
						case 11:
							flag = <data>5__2.SeamlessNextOnFailure;
							goto IL_02cd;
						case 1:
							newbieGuideStylePanel._skipNextStepShow = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							goto IL_00b6;
						default:
							if (newbieGuideStylePanel._data != null)
							{
								num2 = 6;
								continue;
							}
							break;
						case 6:
							if (!newbieGuideStylePanel._isPreview)
							{
								num2 = 3;
								continue;
							}
							break;
						case 10:
							flag = <data>5__2.SeamlessNextOnSuccess;
							goto IL_02cd;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0220;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							{
								newbieGuideStylePanel._stepAnimationCancel = null;
								NewbieGuideStylePanel.PublishStepResult((NewbieGuideStyleData)(<data>5__2), ((success ? ((byte)1) : ((byte)0))) != 0, (string)(reason));
								break;
							}
							IL_00b6:
							num2 = 5;
							continue;
							IL_02cd:
							num3 = (flag ? 1 : 0);
							num2 = 9;
							continue;
							IL_0220:
							num2 = 0;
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
					<data>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<data>5__2 = null;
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
		private struct <OnOpen>d__49 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public NewbieGuideStylePanel <>4__this;

			public NewbieGuideStyleData data;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideStylePanel newbieGuideStylePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bb;
						default:
							eTTask = ((ETTask<bool>)(((NewbieGuideStylePanel)(newbieGuideStylePanel)).ApplyData((NewbieGuideStyleData)(data), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00bb;
						case 3:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_00bb:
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayFocusShowThenLoopAsync>d__77 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideStylePanel <>4__this;

			private UIAnimationAdapter <adapter>5__2;

			private int <startFrame>5__3;

			private ETCancellationToken <cancel>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideStylePanel newbieGuideStylePanel = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_0112;
					}
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 1:
							Log.Warning((string)(ZString.Format((string)("[新手引导][挖孔特效] Focus 链跳过 adapter为空 {0}"), (string)(((NewbieGuideStylePanel)(newbieGuideStylePanel)).BuildFocusAnimDiag()))));
							goto end_IL_0037;
						default:
							<adapter>5__2 = newbieGuideStylePanel._stepAnimationAdapter;
							num2 = ((!(UnityEngine.Object)(<adapter>5__2) == (UnityEngine.Object)(null)) ? 2 : 1);
							continue;
						case 2:
							<startFrame>5__3 = Time.frameCount;
							Log.Info((string)(ZString.Format((string)("[新手引导][挖孔特效] Focus 链开始 {0}"), (string)(((NewbieGuideStylePanel)(newbieGuideStylePanel)).BuildFocusAnimDiag()))));
							((NewbieGuideStylePanel)(newbieGuideStylePanel)).StopFocusEffect();
							<cancel>5__4 = new ETCancellationToken();
							newbieGuideStylePanel._focusEffectCancel = <cancel>5__4;
							break;
						}
						goto IL_0112;
						continue;
						end_IL_0037:
						break;
					}
					goto end_IL_002b;
					IL_0112:
					try
					{
						num2 = ((num == 0) ? 0 : 1);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0137;
							default:
								newbieGuideStylePanel._focusShowPlaying = (byte)(1) != 0;
								eTTask = ((ETTask)(((UIAnimationAdapter)(<adapter>5__2)).Play((string)("UI_NewbieGuideStylePanel_FocusShow"), (((byte)(1))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (1), (ETCancellationToken)(<cancel>5__4), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_0137;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0137:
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
						default:
							Log.Error((Exception)(ex));
							break;
						}
						goto end_IL_002b;
					}
					num2 = 6;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							bool flag = (UnityEngine.Object)(newbieGuideStylePanel.OwnerGameObject) == (UnityEngine.Object)(null);
							bool flag2 = (UnityEngine.Object)(<adapter>5__2) == (UnityEngine.Object)(null);
							num3 = ExprUtility.Subtract((Time.frameCount), (<startFrame>5__3));
							if (flag | flag2)
							{
								num2 = 4;
								continue;
							}
							goto IL_02c4;
						}
						case 3:
							num2 = ((!((ETCancellationToken)(<cancel>5__4)).IsDispose()) ? 2 : 0);
							continue;
						case 0:
							Log.Info((string)(ZString.Format((string)("[新手引导][挖孔特效] FocusShow 返回后令牌已取消，不接 FocusLoop costFrames:{0} {1}"), (num3), (string)(((NewbieGuideStylePanel)(newbieGuideStylePanel)).BuildFocusAnimDiag()))));
							break;
						case 1:
							Log.Info((string)(ZString.Format((string)("[新手引导][挖孔特效] FocusShow 返回后令牌已被替换，不接 FocusLoop costFrames:{0} {1}"), (num3), (string)(((NewbieGuideStylePanel)(newbieGuideStylePanel)).BuildFocusAnimDiag()))));
							break;
						case 5:
							num2 = ((newbieGuideStylePanel._focusEffectCancel == <cancel>5__4) ? 3 : 1);
							continue;
						case 4:
							Log.Warning((string)(ZString.Format((string)("[新手引导][挖孔特效] FocusShow 等待结束后面板/适配器已销毁 costFrames:{0} {1}"), (num3), (string)(((NewbieGuideStylePanel)(newbieGuideStylePanel)).BuildFocusAnimDiag()))));
							goto IL_02c4;
						case 2:
							{
								newbieGuideStylePanel._focusShowPlaying = (byte)(0) != 0;
								newbieGuideStylePanel._focusLoopPlaying = (byte)(1) != 0;
								Log.Info((string)(ZString.Format((string)("[新手引导][挖孔特效] FocusShow 播完，接 FocusLoop costFrames:{0} {1}"), (num3), (string)(((NewbieGuideStylePanel)(newbieGuideStylePanel)).BuildFocusAnimDiag()))));
								((ETTask)(((UIAnimationAdapter)(<adapter>5__2)).Play((string)("UI_NewbieGuideStylePanel_FocusLoop"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (((byte)(0))) != 0, (1), (ETCancellationToken)(<cancel>5__4), (1913848805), (((byte)(0))) != 0))).Coroutine();
								Log.Info((string)(ZString.Format((string)("[新手引导][挖孔特效] FocusLoop Play 调用已返回 frame:{0}"), (Time.frameCount))));
								break;
							}
							IL_02c4:
							num2 = 5;
							continue;
						}
						break;
					}
					end_IL_002b:;
				}
				catch (Exception ex2)
				{
					switch (0)
					{
					}
					Exception ex3 = ex2;
					<>1__state = -2;
					<adapter>5__2 = null;
					<cancel>5__4 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<adapter>5__2 = null;
				<cancel>5__4 = null;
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
		private struct <PlayStepAnimationAsync>d__84 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideStylePanel <>4__this;

			public string clipName;

			public ETCancellationToken cancellationToken;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideStylePanel newbieGuideStylePanel = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_006c;
					}
					switch (0)
					{
					}
					UIAnimationAdapter stepAnimationAdapter = newbieGuideStylePanel._stepAnimationAdapter;
					if (!(UnityEngine.Object)(stepAnimationAdapter) == (UnityEngine.Object)(null))
					{
						goto IL_006c;
					}
					goto end_IL_002b;
					IL_006c:
					try
					{
						int num2 = ((num == 0) ? 0 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_014c;
							default:
							{
								float num3 = ((NewbieGuideStylePanel)(newbieGuideStylePanel)).GetStepAnimCrossFade((string)(clipName));
								eTTask = ((ETTask)(((UIAnimationAdapter)(stepAnimationAdapter)).Play((string)(clipName), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(cancellationToken), (num3), (((byte)(0))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_014c;
							}
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_014c:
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
						default:
							Log.Error((Exception)(ex));
							break;
						}
					}
					end_IL_002b:;
				}
				catch (Exception ex2)
				{
					switch (0)
					{
					}
					Exception ex3 = ex2;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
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
		private struct <PlayStepExitAnimationsAsync>d__72 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideStylePanel <>4__this;

			public ETCancellationToken cancellationToken;

			private PanelMgr <panelMgr>5__2;

			private int <blockCode>5__3;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__tasks>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideStylePanel newbieGuideStylePanel = <>4__this;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						((NewbieGuideStylePanel)(newbieGuideStylePanel)).StopFocusEffect();
						((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(ExprUtility.Multiply((-1691519837), (0))), (string)("Play_ui_common_guide_lucency_fade"), ((ulong)(0)), (((byte)(0))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						<panelMgr>5__2 = newbieGuideStylePanel.m_PanelMgr;
						<blockCode>5__3 = ((PanelMgr)(<panelMgr>5__2)).BanLayerOptionForever();
					}
					try
					{
						List<ETTask> list = default;
						if (num != 0)
						{
							switch (0)
							{
							}
							<__tasks>5__4 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
						}
						try
						{
							int num2;
							if (num != 0)
							{
								switch (0)
								{
								}
								List<NewbieGuideStyleItem>.Enumerator enumerator = newbieGuideStylePanel._items.GetEnumerator();
								try
								{
									NewbieGuideStyleItem current = default;
									while (true)
									{
										IL_017b:
										num2 = 3;
										while (true)
										{
											switch (num2)
											{
											case 3:
												if (!enumerator.MoveNext())
												{
													goto end_IL_0160;
												}
												num2 = 2;
												continue;
											case 0:
												list.Add(((NewbieGuideStyleItem)(current)).PlayHideAnimation((ETCancellationToken)(cancellationToken)));
												break;
											default:
												current = enumerator.Current;
												if (current != null)
												{
													num2 = 1;
													continue;
												}
												break;
											case 1:
												if ((UnityEngine.Object)(current.OwnerGameObject) != (UnityEngine.Object)(null))
												{
													num2 = 0;
													continue;
												}
												break;
											}
											goto IL_017b;
											continue;
											end_IL_0160:
											break;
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
										default:
											if (num < ExprUtility.Multiply((-1691519837), (0)))
											{
												goto IL_0228;
											}
											break;
										case 1:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_0228:
										num2 = 1;
									}
								}
								num2 = 0;
							}
							else
							{
								num2 = 3;
							}
							ETTask eTTask = default;
							while (true)
							{
								switch (num2)
								{
								default:
									list.Add(((NewbieGuideStylePanel)(newbieGuideStylePanel)).PlayStepAnimationAsync((string)("UI_NewbieGuideStylePanel_Hide"), (ETCancellationToken)(cancellationToken)));
									eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 2;
										continue;
									}
									goto IL_031b;
								case 2:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 3:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_031b;
								case 1:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_031b:
									num2 = 1;
									continue;
								}
								break;
							}
						}
						finally
						{
							int num2 = 1;
							while (true)
							{
								switch (num2)
								{
								case 0:
									((IDisposable)<__tasks>5__4/*cast due to constrained. prefix*/).Dispose();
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
						switch (0)
						{
						default:
							<__tasks>5__4 = default;
							break;
						}
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 0:
								((PanelMgr)(<panelMgr>5__2)).RecoverLayerOptionForever((<blockCode>5__3));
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
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<panelMgr>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<panelMgr>5__2 = null;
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
		private struct <PlayStepShowThenLoopAsync>d__85 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideStylePanel <>4__this;

			public ETCancellationToken cancellationToken;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideStylePanel newbieGuideStylePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 7);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							if (((ETCancellationToken)(cancellationToken)).IsDispose())
							{
								break;
							}
							num2 = 8;
							continue;
						case 4:
							if (newbieGuideStylePanel._stepReady)
							{
								num2 = 6;
								continue;
							}
							break;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							if (newbieGuideStylePanel._stepAnimationCancel != cancellationToken)
							{
								break;
							}
							num2 = 4;
							continue;
						default:
							((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(ExprUtility.Multiply((-1691519837), (0))), (string)("Play_ui_common_guide_lucency"), ((ulong)(0)), (((byte)(0))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
							eTTask = ((ETTask)(((NewbieGuideStylePanel)(newbieGuideStylePanel)).PlayStepAnimationAsync((string)("UI_NewbieGuideStylePanel_Show"), (ETCancellationToken)(cancellationToken)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0211;
						case 3:
							((ETTask)(eTTask)).GetResult();
							if (cancellationToken != null)
							{
								num2 = 0;
								continue;
							}
							break;
						case 6:
							if (!newbieGuideStylePanel._resultFired)
							{
								num2 = 5;
								continue;
							}
							break;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0211;
						case 5:
							{
								((NewbieGuideStylePanel)(newbieGuideStylePanel)).PlayStepLoop((ETCancellationToken)(cancellationToken));
								break;
							}
							IL_0211:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PreloadImages>d__111 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideStylePanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<string>> <_>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideStylePanel newbieGuideStylePanel = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_008a;
					}
					int num2 = 0;
					List<string> list = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							<_>5__2 = VGame.Core.Pool.ListPool<string>.Get(out list);
							break;
						default:
							if (((NewbieGuideStyleData)(newbieGuideStylePanel._data)).HasItem)
							{
								goto IL_0080;
							}
							goto end_IL_0034;
						}
						goto IL_008a;
						IL_0080:
						num2 = 1;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_008a:
					try
					{
						num2 = ((num == 0) ? 5 : 3);
						ETTask eTTask = default;
						string text = default;
						int num3 = default;
						GuideCompositePresent guideCompositePresent = default;
						while (true)
						{
							switch (num2)
							{
							case 5:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0126;
							case 6:
								if (!list.Contains(text))
								{
									num2 = 10;
									continue;
								}
								goto IL_0132;
							case 11:
								num3 += 1;
								goto IL_00d2;
							case 8:
								eTTask = ((ETTask)(ResUtils.LoadListAssetsAsync<GameObject>((List<string>)(list), (string)("NewbieGuideStylePanel")))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0126;
							case 7:
								text = NewbieGuideStyleItem.ResolvePicturePrefabPath((EGuidePictureType)((int)guideCompositePresent.PictureType));
								if (!string.IsNullOrEmpty(text))
								{
									num2 = 6;
									continue;
								}
								goto IL_0132;
							case 2:
								guideCompositePresent = newbieGuideStylePanel._data.Items[num3];
								if (guideCompositePresent != null)
								{
									num2 = 7;
									continue;
								}
								goto IL_0132;
							case 10:
								list.Add(text);
								goto IL_0132;
							default:
								num3 = 0;
								goto IL_00d2;
							case 9:
								num2 = ((num3 >= newbieGuideStylePanel._data.Items.Count) ? 1 : 2);
								continue;
							case 4:
								((ETTask)(eTTask)).GetResult();
								break;
							case 1:
								if (list.Count > ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 8;
									continue;
								}
								break;
							case 0:
								{
									num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								}
								IL_00d2:
								num2 = 9;
								continue;
								IL_0126:
								num2 = 4;
								continue;
								IL_0132:
								num2 = 11;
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
							case 0:
								((IDisposable)<_>5__2/*cast due to constrained. prefix*/).Dispose();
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
					end_IL_002b:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<_>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<_>5__2 = default;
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
		private struct <PreviewRefreshAsync>d__126 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideStylePanel <>4__this;

			public NewbieGuideStyleData data;

			public int gen;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideStylePanel newbieGuideStylePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							if (gen != newbieGuideStylePanel._previewRefreshGen)
							{
								break;
							}
							num2 = 8;
							continue;
						case 6:
							((ETTask)(eTTask)).GetResult();
							if (newbieGuideStylePanel != null)
							{
								num2 = 1;
								continue;
							}
							break;
						case 4:
							if (newbieGuideStylePanel._data != data)
							{
								break;
							}
							num2 = 7;
							continue;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007d;
						case 1:
							if (newbieGuideStylePanel._data != null)
							{
								num2 = 5;
								continue;
							}
							break;
						case 5:
							if (newbieGuideStylePanel._isPreview)
							{
								num2 = 4;
								continue;
							}
							break;
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_007d;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							{
								GuideSpecialTargetUtil.ClearTargetCache();
								((NewbieGuideStylePanel)(newbieGuideStylePanel)).BuildTargetCache();
								((NewbieGuideStylePanel)(newbieGuideStylePanel)).RefreshHole();
								((NewbieGuideStylePanel)(newbieGuideStylePanel)).ApplyClickDescPositionState();
								((NewbieGuideStylePanel)(newbieGuideStylePanel)).BuildItemsView();
								((NewbieGuideStylePanel)(newbieGuideStylePanel)).RefreshContinueButton();
								((NewbieGuideStylePanel)(newbieGuideStylePanel)).SetPreviewHighlight((string)(NewbieGuidePreview.HighlightPanel), (string)(NewbieGuidePreview.HighlightPath));
								break;
							}
							IL_007d:
							num2 = 6;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RefreshComposite>d__50 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideStylePanel <>4__this;

			public NewbieGuideStyleData data;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideStylePanel newbieGuideStylePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask<bool>)(((NewbieGuideStylePanel)(newbieGuideStylePanel)).ApplyData((NewbieGuideStyleData)(data), (((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00fd;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fd;
						case 0:
							{
								((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_00fd:
							num2 = 0;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RefreshItems>d__116 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideStylePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideStylePanel newbieGuideStylePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00dc;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00dc;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								((NewbieGuideStylePanel)(newbieGuideStylePanel)).BuildItemsView();
								break;
							}
							IL_00dc:
							num2 = 0;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ReportMissingHoleTargets>d__102 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public List<string> missingHoles;

			public NewbieGuideStylePanel <>4__this;

			private NewbieGuideStyleData <data>5__2;

			private int <stepGeneration>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideStylePanel newbieGuideStylePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 8 : 7);
					ETTask eTTask = default;
					string text = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c7;
						case 3:
							if (!<data>5__2.FailurePinConnected)
							{
								num2 = 10;
								continue;
							}
							goto IL_021b;
						case 5:
							((ETTask)(eTTask)).GetResult();
							goto IL_021b;
						case 10:
						{
							<>c__DisplayClass102_0 CS$<>8__locals3 = new <>c__DisplayClass102_0();
							((NewbieGuideStylePanel)(newbieGuideStylePanel)).HideBlockingNodesForMissingTargetPopup();
							CS$<>8__locals3.waiter = ETTask.Create((((byte)(1))) != 0);
							string contentText = ZString.Format((string)("引导挖孔目标未找到 请提单给小黑\n引导ID：{0}\nStepID：{1}\n目标Key：{2}"), (<data>5__2.GuideID), (<data>5__2.StepID), (string)(text));
							PopupData popupData = new PopupData
							{
								Title = "提示",
								ContentText = contentText,
								Style = (MessageBoxStyle)(1),
								OkLabel = "确定",
								PopupState = (CommonPopupState)(1),
								Callback = [AsyncStateMachine(typeof(<>c__DisplayClass102_0.<<ReportMissingHoleTargets>b__0>d))] (MessageBoxStyle style, Func<ETTask> close) =>
								{
									<>c__DisplayClass102_0.<<ReportMissingHoleTargets>b__0>d obj = default;
									obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
									obj.<>4__this = CS$<>8__locals3;
									obj.close = close;
									obj.<>1__state = -1;
									((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
									return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
								}
							};
							TraceRt.ViewEnter((487984364));
							UIHelper.ShowPopup((PopupData)(popupData));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(CS$<>8__locals3.waiter)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00c7;
						}
						case 6:
							if (missingHoles.Count != 0)
							{
								num2 = 0;
								continue;
							}
							break;
						default:
							if (missingHoles == null)
							{
								break;
							}
							num2 = 6;
							continue;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							<data>5__2 = newbieGuideStylePanel._data;
							<stepGeneration>5__3 = newbieGuideStylePanel._stepGeneration;
							text = string.Join("；", missingHoles);
							Log.Error((string)(ZString.Format((string)("[新手引导] 挖孔目标未找到 GuideID:{0} StepID:{1} 目标Key:{2}"), (<data>5__2.GuideID), (<data>5__2.StepID), (string)(text))));
							if (GameOptions.EnableDebug)
							{
								num2 = 3;
								continue;
							}
							goto IL_021b;
						case 0:
							if (newbieGuideStylePanel._data != null)
							{
								num2 = 9;
								continue;
							}
							break;
						case 2:
							if (((NewbieGuideStylePanel)(newbieGuideStylePanel)).IsCurrentStep((NewbieGuideStyleData)(<data>5__2), (<stepGeneration>5__3)))
							{
								num2 = 4;
								continue;
							}
							break;
						case 4:
							{
								((NewbieGuideStylePanel)(newbieGuideStylePanel)).FireFailure((string)(ZString.Format((string)("目标未找到:{0}"), (string)(missingHoles[ExprUtility.Multiply((-1691519837), (0))]))));
								break;
							}
							IL_00c7:
							num2 = 5;
							continue;
							IL_021b:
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
					<data>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<data>5__2 = null;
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
		private struct <RunDelayThenAutoFinish>d__69 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideStylePanel <>4__this;

			public int generation;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideStylePanel newbieGuideStylePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							if (generation == newbieGuideStylePanel._completeGeneration)
							{
								num2 = 6;
								continue;
							}
							break;
						case 1:
							((ETTask)(eTTask)).GetResult();
							goto IL_0135;
						case 7:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((newbieGuideStylePanel._data.DelayMs), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00ef;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ef;
						default:
							if (newbieGuideStylePanel._data.DelayMs > 0)
							{
								num2 = 7;
								continue;
							}
							goto IL_0135;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							if (newbieGuideStylePanel._data != null)
							{
								num2 = 0;
								continue;
							}
							break;
						case 0:
							{
								((NewbieGuideStylePanel)(newbieGuideStylePanel)).FireFinish();
								break;
							}
							IL_0135:
							num2 = 2;
							continue;
							IL_00ef:
							num2 = 1;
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
		private struct <RunTimeoutCountdown>d__63 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideStylePanel <>4__this;

			public int generation;

			private int <timeOutMs>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideStylePanel newbieGuideStylePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 8 : 1);
					ETTask eTTask = default;
					ETCancellationToken completeCancel = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							if (!newbieGuideStylePanel._isPreview)
							{
								num2 = 4;
								continue;
							}
							break;
						case 2:
							if (!newbieGuideStylePanel._resultFired)
							{
								num2 = 0;
								continue;
							}
							break;
						case 3:
							if (newbieGuideStylePanel._data != null)
							{
								num2 = 2;
								continue;
							}
							break;
						case 7:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((<timeOutMs>5__2), (ETCancellationToken)(completeCancel), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00ad;
						default:
							completeCancel = newbieGuideStylePanel._completeCancel;
							<timeOutMs>5__2 = ((TbGuideCONST)(((Tables)(CfgManager.tables)).TbGuideCONST)).GuideTimeOutTime;
							if (<timeOutMs>5__2 > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 7;
								continue;
							}
							break;
						case 6:
							((ETTask)(eTTask)).GetResult();
							if (generation != newbieGuideStylePanel._completeGeneration)
							{
								break;
							}
							num2 = 3;
							continue;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ad;
						case 4:
							{
								newbieGuideStylePanel._timedOut = (byte)(1) != 0;
								newbieGuideStylePanel._timeoutClickCount = 0;
								int num3 = ((TbGuideCONST)(((Tables)(CfgManager.tables)).TbGuideCONST)).GuideTimeOutClickCount;
								((NewbieGuideStylePanel)(newbieGuideStylePanel)).ShowTimeoutPersistentTip((num3));
								Log.Info((string)(ZString.Format((string)("[新手引导] WaitEvent 超时({0}ms)，显示持续提示，开始累计非目标点击(阈值 {1}) GuideID:{2} StepID:{3}"), (<timeOutMs>5__2), (num3), (newbieGuideStylePanel._data.GuideID), (newbieGuideStylePanel._data.StepID))));
								break;
							}
							IL_00ad:
							num2 = 6;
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

		private NewbieGuideStyleData _data;

		private bool _isPreview;

		private readonly List<NewbieGuideStyleItem> _items = new List<NewbieGuideStyleItem>();

		private readonly List<ItemFollowBinding> _itemFollows = new List<ItemFollowBinding>();

		private readonly Dictionary<string, Rect?> _targetRectCache = new Dictionary<string, Rect?>();

		private GameObject _weakGuideTarget;

		private EventTrigger _holeMaskTrigger;

		private bool _timedOut;

		private int _timeoutClickCount;

		private EventTrigger _weakGuideTrigger;

		private bool _resultFired;

		private bool _stepReady;

		private int _stepReadyBlockCode;

		private int _stepGeneration;

		private ETCancellationToken _stepAnimationCancel;

		private UIAnimationAdapter _stepAnimationAdapter;

		private const string StepShowClip = "UI_NewbieGuideStylePanel_Show";

		private const string StepHideClip = "UI_NewbieGuideStylePanel_Hide";

		private const string StepLoopClip = "UI_NewbieGuideStylePanel_Loop";

		private bool _stepLoopPlaying;

		private const string FocusShowClip = "UI_NewbieGuideStylePanel_FocusShow";

		private const string FocusLoopClip = "UI_NewbieGuideStylePanel_FocusLoop";

		private const int FocusAnimLayer = 1;

		private ETCancellationToken _focusEffectCancel;

		private bool _focusShowPlaying;

		private bool _focusLoopPlaying;

		private const string ShowAnimSound = "Play_ui_common_guide_lucency";

		private const string HideAnimSound = "Play_ui_common_guide_lucency_fade";

		private const int ClickSoundId = 9999;

		private static readonly FieldInfo s_GuideKeyField = typeof(UIEventBind).GetField("m_GuideCompleteEventKey", (BindingFlags)36);

		private static readonly FieldInfo s_GuideEnabledField = typeof(UIEventBind).GetField("m_GuideCallbackEnabled", (BindingFlags)36);

		private static readonly FieldInfo s_GuidePreInvokeField = typeof(UIEventBind).GetField("m_GuideCallbackPreInvoke", (BindingFlags)36);

		private static readonly FieldInfo s_BindEventNameField = typeof(UIEventBind).GetField("m_EventName", (BindingFlags)36);

		private UIEventBind _injectedBind;

		private int _completeGeneration;

		private ETCancellationToken _completeCancel;

		private int _previewRefreshGen;

		private GameObject _previewHighlightGo;

		private static readonly Color PreviewHighlightColor = new Color(-300083321, 568517748, 1908845755, 568517748);

		private bool _skipNextStepShow;

		private readonly List<string> _missingHoles = new List<string>();

		private bool IsWeakGuide
		{
			get
			{
								goto __obf_state_490_default;
				__obf_state_490_1:
					if (!((NewbieGuideStyleData)(_data)).HasHole)
					{
						goto __obf_state_490_2;
					}
					goto IL_0054;
				__obf_state_490_default:
					if (_data != null)
					{
						goto __obf_state_490_1;
					}
					goto IL_0054;
				__obf_state_490_2:
					return _data.CompleteMode == (EGuideCompleteMode)(1);
				__obf_state_490_0:
					{
						return (byte)(0) != 0;
					}
				IL_0054:
					goto __obf_state_490_0;


			}
		}

		private RectTransform Space
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return OwnerRectTransform;
					case 1:
						return ((NewbieGuideStylePanelBase)(this)).u_ComAllViewParentRectTransform;
					}
					num = ((UnityEngine.Object)(((NewbieGuideStylePanelBase)(this)).u_ComAllViewParentRectTransform) != (UnityEngine.Object)(null) ? 1 : 0);
				}
			}
		}

		private Canvas SpaceCanvas => OwnerCanvas;

		public bool DoBanClose()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 4:
					return _stepAnimationCancel == null;
				case 2:
					num = (_resultFired ? 4 : 3);
					break;
				default:
					if (!_isPreview)
					{
						num = 1;
						break;
					}
					goto IL_008e;
				case 1:
					if (_data != null)
					{
						num = 2;
						break;
					}
					goto IL_008e;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					{
						return (byte)(1) != 0;
					}
					IL_008e:
					num = 5;
					break;
				}
			}
		}

		protected override void Initialize()
		{
			_stepAnimationAdapter = ((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComNewbieGuideStylePanelUIAnimationAdapter"));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__49))]
		public unsafe ETTask<bool> OnOpen(NewbieGuideStyleData data)
		{
			<OnOpen>d__49 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RefreshComposite>d__50))]
		public unsafe ETTask RefreshComposite(NewbieGuideStyleData data)
		{
			<RefreshComposite>d__50 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ApplyData>d__51))]
		private unsafe ETTask<bool> ApplyData(NewbieGuideStyleData data, bool reusing)
		{
			<ApplyData>d__51 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.reusing = reusing;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ReleaseStepReadyBlock()
		{
			int num = 3;
			int stepReadyBlockCode = default;
			PanelMgr panelMgr = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					stepReadyBlockCode = _stepReadyBlockCode;
					_stepReadyBlockCode = 0;
					PanelMgr panelMgr2 = YIUIFramework.Singleton<PanelMgr>.Inst;
					if (panelMgr2 == null)
					{
						panelMgr = panelMgr2;
						num = 2;
					}
					else
					{
						panelMgr = panelMgr2;
						num = 1;
					}
					break;
				}
				default:
					if (_stepReadyBlockCode == 0)
					{
						return;
					}
					num = 0;
					break;
				case 2:
					return;
				case 1:
					((PanelMgr)(panelMgr)).RecoverLayerOptionForever((stepReadyBlockCode));
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<ApplyDataCore>d__53))]
		private unsafe ETTask<bool> ApplyDataCore(NewbieGuideStyleData data, bool reusing)
		{
			<ApplyDataCore>d__53 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.reusing = reusing;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnClose()
		{
			int num = 8;
			ETCancellationToken eTCancellationToken = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					((NewbieGuideStylePanel)(this)).CancelStepAnimations();
					_completeGeneration += 1;
					ETCancellationToken completeCancel = _completeCancel;
					if (completeCancel == null)
					{
						eTCancellationToken = completeCancel;
						num = 4;
					}
					else
					{
						eTCancellationToken = completeCancel;
						num = 2;
					}
					break;
				}
				case 13:
					if ((UnityEngine.Object)(((NewbieGuideStylePanelBase)(this)).u_ComClickRectTransform) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_025f;
				case 7:
					if (!_resultFired)
					{
						num = 9;
						break;
					}
					goto IL_02f2;
				case 0:
					((NewbieGuideStylePanel)(this)).ClearPreviewHighlight();
					if ((UnityEngine.Object)(((NewbieGuideStylePanelBase)(this)).u_ComHoleImageImage) != (UnityEngine.Object)(null))
					{
						num = 17;
						break;
					}
					goto IL_02dc;
				case 10:
					if ((UnityEngine.Object)(((NewbieGuideStylePanelBase)(this)).u_ComDelayClickRectTransform) != (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_013c;
				case 18:
					if (_focusLoopPlaying)
					{
						goto IL_0212;
					}
					goto IL_02e7;
				case 17:
					((GameObject)(((UnityEngine.Component)(((NewbieGuideStylePanelBase)(this)).u_ComHoleImageImage)).gameObject)).Active((((byte)(0))) != 0);
					goto IL_02dc;
				case 14:
					Log.Warning((string)(ZString.Format((string)("[新手引导] 引导界面被外部关闭(未完成)，按失败上报 GuideID:{0} StepID:{1}"), (_data.GuideID), (_data.StepID))));
					_resultFired = (byte)(1) != 0;
					NewbieGuideStylePanel.PublishStepResult((NewbieGuideStyleData)(_data), (((byte)(0))) != 0, (string)("引导界面被外部关闭"));
					goto IL_02f2;
				case 5:
					((GameObject)(((UnityEngine.Component)(((NewbieGuideStylePanelBase)(this)).u_ComClickRectTransform)).gameObject)).Active((((byte)(0))) != 0);
					goto IL_025f;
				case 6:
					((NewbieGuideStylePanelBase)(this)).u_ComHoleImageNewbieGuideHoleRaycastFilter.OnHoleFollowUpdated = null;
					goto IL_00c1;
				case 11:
					Log.Info((string)(ZString.Format((string)("[新手引导][挖孔特效] OnClose 时特效链仍在播 {0}"), (string)(((NewbieGuideStylePanel)(this)).BuildFocusAnimDiag()))));
					goto IL_02e7;
				case 15:
					GuideSpecialTargetUtil.ClearTargetCache();
					if (_data != null)
					{
						num = 7;
						break;
					}
					goto IL_02f2;
				case 3:
					_completeCancel = null;
					if ((UnityEngine.Object)(((NewbieGuideStylePanelBase)(this)).u_ComHoleImageNewbieGuideHoleRaycastFilter) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_00c1;
				case 2:
					((ETCancellationToken)(eTCancellationToken)).Cancel();
					goto case 4;
				case 4:
					num = 3;
					break;
				case 12:
					((GameObject)(((UnityEngine.Component)(((NewbieGuideStylePanelBase)(this)).u_ComDelayClickRectTransform)).gameObject)).Active((((byte)(0))) != 0);
					goto IL_013c;
				case 9:
					if (!_isPreview)
					{
						num = 14;
						break;
					}
					goto IL_02f2;
				default:
					if (!_focusShowPlaying)
					{
						num = 18;
						break;
					}
					goto IL_0212;
				case 16:
					{
						((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideWaitEventNotify>)(new Action<Evt_NewbieGuideWaitEventNotify>(OnWaitEventNotify)));
						UIEventBind.OnGuideCallbackFired -= (Action<string>)(new Action<string>(OnUIEventBindGuideCallback));
						((NewbieGuideStylePanel)(this)).RestoreWaitEventBind();
						((NewbieGuideStylePanel)(this)).ClearItems();
						_targetRectCache.Clear();
						NewbieGuideLocator.ClearCache();
						((NewbieGuideStylePanel)(this)).StopWeakGuideWatch();
						((NewbieGuideStylePanel)(this)).StopHoleMaskFallback();
						_weakGuideTarget = null;
						_data = null;
						_skipNextStepShow = (byte)(0) != 0;
						((NewbieGuideStylePanel)(this)).ReleaseStepReadyBlock();
						GuideWaitEventBuffer.Clear();
						return;
					}
					IL_02dc:
					num = 13;
					break;
					IL_025f:
					num = 10;
					break;
					IL_02f2:
					num = 1;
					break;
					IL_00c1:
					num = 16;
					break;
					IL_0212:
					num = 11;
					break;
					IL_02e7:
					num = 0;
					break;
					IL_013c:
					num = 15;
					break;
				}
			}
		}

		public void NotifyGraphStopped()
		{
			int num = 0;
			object obj3 = default;
			NewbieGuideStyleData newbieGuideStyleData = default;
			object obj = default;
			int num2 = default;
			while (true)
			{
				object obj2;
				int num3;
				switch (num)
				{
				case 2:
					obj2 = obj3;
					num3 = newbieGuideStyleData.GuideID;
					goto IL_0083;
				case 4:
				{
					NewbieGuideStyleData data = _data;
					if (data == null)
					{
						newbieGuideStyleData = data;
						obj3 = "[新手引导] NotifyGraphStopped：取消内部异步任务 GuideID:{0}";
						num = 1;
					}
					else
					{
						newbieGuideStyleData = data;
						obj3 = "[新手引导] NotifyGraphStopped：取消内部异步任务 GuideID:{0}";
						num = 2;
					}
					break;
				}
				default:
					if (!_isPreview)
					{
						num = 4;
						break;
					}
					return;
				case 1:
					obj2 = obj3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0083;
				case 3:
					{
						Log.Warning((string)(ZString.Format((string)(obj), (num2))));
						_resultFired = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						((NewbieGuideStylePanel)(this)).CancelStepAnimations();
						((NewbieGuideStylePanel)(this)).StopCompleteLogic();
						_skipNextStepShow = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						GuideWaitEventBuffer.Clear();
						return;
					}
					IL_0083:
					num2 = num3;
					obj = obj2;
					num = 3;
					break;
				}
			}
		}

		protected override void OnEventU_ComBtn_ContinueAction()
		{
						goto __obf_state_491_default;
			__obf_state_491_5:
				if (_stepReady)
				{
					goto __obf_state_491_2;
				}
				return;
			__obf_state_491_1:
				if (((NewbieGuideStylePanel)(this)).RecheckTargetOrFail())
				{
					return;
				}
				goto __obf_state_491_3;
			__obf_state_491_default:
				if (_data != null)
				{
					goto __obf_state_491_5;
				}
				return;
			__obf_state_491_2:
				if (!_resultFired)
				{
					goto __obf_state_491_0;
				}
				return;
			__obf_state_491_0:
				if (!_isPreview)
				{
					goto __obf_state_491_4;
				}
				return;
			__obf_state_491_4:
				if (((NewbieGuideStylePanel)(this)).IsWeakGuide)
				{
					return;
				}
				goto __obf_state_491_1;
			__obf_state_491_3:
				Log.Info((string)(ZString.Format((string)("[新手引导] 组合引导面板：点击继续，通知完成 GuideID:{0} StepID:{1}"), (_data.GuideID), (_data.StepID))));
				((NewbieGuideStylePanel)(this)).FireFinish();
				return;


		}

		private void OnWaitEventNotify(Evt_NewbieGuideWaitEventNotify evt)
		{
						goto __obf_state_492_default;
			__obf_state_492_default:
				if (_data == null)
				{
					return;
				}
				goto __obf_state_492_0;
			__obf_state_492_5:
				if (_resultFired)
				{
					return;
				}
				goto __obf_state_492_1;
			__obf_state_492_4:
				if (evt.Key != _data.CompleteEventKey)
				{
					return;
				}
				goto __obf_state_492_3;
			__obf_state_492_1:
				if (_isPreview)
				{
					return;
				}
				goto __obf_state_492_4;
			__obf_state_492_0:
				if (_stepReady)
				{
					goto __obf_state_492_5;
				}
				return;
			__obf_state_492_3:
				GuideWaitEventBuffer.TryConsumeOrClear((string)(evt.Key));
				((NewbieGuideStylePanel)(this)).FireFinish();
				return;


		}

		public bool IsWaitingCompleteEvent(string key)
		{
						goto __obf_state_493_default;
			__obf_state_493_5:
				if (_stepReady)
				{
					goto __obf_state_493_6;
				}
				goto IL_004e;
			__obf_state_493_2:
				if (!string.IsNullOrEmpty(key))
				{
					goto __obf_state_493_1;
				}
				goto IL_004e;
			__obf_state_493_6:
				if (!_resultFired)
				{
					goto __obf_state_493_4;
				}
				goto IL_004e;
			__obf_state_493_default:
				if (_data != null)
				{
					goto __obf_state_493_5;
				}
				goto IL_004e;
			__obf_state_493_1:
				if (_data.CompleteMode == (EGuideCompleteMode)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_493_3;
				}
				goto IL_004e;
			__obf_state_493_3:
				return _data.CompleteEventKey == key;
			__obf_state_493_4:
				if (!_isPreview)
				{
					goto __obf_state_493_2;
				}
				goto IL_004e;
			__obf_state_493_7:
				{
					return (byte)(0) != 0;
				}
			IL_004e:
				goto __obf_state_493_7;


		}

		private void OnUIEventBindGuideCallback(string key)
		{
			((NewbieGuideStylePanel)(this)).OnWaitEventNotify((new Evt_NewbieGuideWaitEventNotify
			{
				Key = key
			}));
		}

		private void StartCompleteLogic()
		{
			int num = 2;
			ETCancellationToken eTCancellationToken = default;
			int completeGeneration = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					((ETCancellationToken)(eTCancellationToken)).Cancel();
					goto case 10;
				case 8:
					((ETTask)(((NewbieGuideStylePanel)(this)).RunDelayThenAutoFinish((completeGeneration)))).Coroutine();
					return;
				case 4:
					_completeCancel = new ETCancellationToken();
					((GameObject)(((UnityEngine.Component)(((NewbieGuideStylePanelBase)(this)).u_ComDelayClickRectTransform)).gameObject)).Active((((byte)(0))) != 0);
					_stepReady = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					switch (_data.CompleteMode)
					{
					default:
						return;
					case EGuideCompleteMode.Timer:
						num = 8;
						break;
					case EGuideCompleteMode.WaitEvent:
						num = 0;
						break;
					case EGuideCompleteMode.AnyClick:
						num = 3;
						break;
					}
					break;
				case 5:
					num = ((!((NewbieGuideStylePanel)(this)).IsWeakGuide) ? 11 : 9);
					break;
				case 1:
					((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).BanLayerOption(((float)_data.DelayMs / 474423589));
					return;
				case 11:
					((NewbieGuideStylePanel)(this)).StartHoleMaskFallbackWatch((completeGeneration));
					return;
				case 7:
					((NewbieGuideStylePanel)(this)).FireFinish();
					return;
				case 12:
					UIEventBind.OnGuideCallbackFired -= (Action<string>)(new Action<string>(OnUIEventBindGuideCallback));
					UIEventBind.OnGuideCallbackFired += (Action<string>)(new Action<string>(OnUIEventBindGuideCallback));
					((NewbieGuideStylePanel)(this)).InjectWaitEventBind();
					if (_data.DelayMs > 0)
					{
						num = 13;
						break;
					}
					goto IL_0130;
				case 9:
					((NewbieGuideStylePanel)(this)).StartWeakGuideWatch();
					return;
				case 13:
					((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).BanLayerOption(((float)_data.DelayMs / 474423589));
					goto IL_0130;
				case 0:
					num = ((!GuideWaitEventBuffer.TryConsumeOrClear((string)(_data.CompleteEventKey))) ? 12 : 7);
					break;
				case 3:
					if (_data.DelayMs > 0)
					{
						num = 1;
						break;
					}
					return;
				case 10:
					num = 4;
					break;
				default:
					{
						_completeGeneration += ExprUtility.Xor((-2097817526), (-2097817525));
						completeGeneration = _completeGeneration;
						ETCancellationToken completeCancel = _completeCancel;
						if (completeCancel == null)
						{
							eTCancellationToken = completeCancel;
							num = 10;
						}
						else
						{
							eTCancellationToken = completeCancel;
							num = 6;
						}
						break;
					}
					IL_0130:
					num = 5;
					break;
				}
			}
		}

		private void StartHoleMaskFallbackWatch(int generation)
		{
						goto __obf_state_494_default;
			__obf_state_494_1:
				{
					_holeMaskTrigger = GameObjectExt.GetOrAddComponent<EventTrigger>((GameObject)(((UnityEngine.Component)(((NewbieGuideStylePanelBase)(this)).u_ComHoleImageImage)).gameObject));
					((EventTrigger)(_holeMaskTrigger)).triggers.Clear();
					EventTrigger.Entry entry = new EventTrigger.Entry
					{
						eventID = (EventTriggerType)(4)
					};
					((UnityEvent<BaseEventData>)(entry.callback)).AddListener((UnityAction<BaseEventData>)((UnityAction<BaseEventData>)((BaseEventData _) =>
					{
						((NewbieGuideStylePanel)(this)).OnHoleMaskClick();
					})));
					((EventTrigger)(_holeMaskTrigger)).triggers.Add(entry);
					goto IL_0108;
				}
			__obf_state_494_default:
				_timedOut = (byte)(0) != 0;
				_timeoutClickCount = ExprUtility.Multiply((-1691519837), (0));
				((NewbieGuideStylePanel)(this)).HideTimeoutPersistentTip();
				if ((UnityEngine.Object)(((NewbieGuideStylePanelBase)(this)).u_ComHoleImageImage) != (UnityEngine.Object)(null))
				{
					goto __obf_state_494_1;
				}
				goto IL_0108;
			__obf_state_494_2:
				{
					((ETTask)(((NewbieGuideStylePanel)(this)).RunTimeoutCountdown((generation)))).Coroutine();
					return;
				}
			IL_0108:
				goto __obf_state_494_2;


		}

		private void StopHoleMaskFallback()
		{
						goto __obf_state_495_default;
			__obf_state_495_1:
				((EventTrigger)(_holeMaskTrigger)).triggers.Clear();
				_holeMaskTrigger = null;
				goto IL_001a;
			__obf_state_495_default:
				if ((UnityEngine.Object)(_holeMaskTrigger) != (UnityEngine.Object)(null))
				{
					goto __obf_state_495_1;
				}
				goto IL_001a;
			__obf_state_495_2:
				{
					((NewbieGuideStylePanel)(this)).HideTimeoutPersistentTip();
					_timedOut = (byte)(0) != 0;
					_timeoutClickCount = ExprUtility.Multiply((-1691519837), (0));
					return;
				}
			IL_001a:
				goto __obf_state_495_2;


		}

		[AsyncStateMachine(typeof(<RunTimeoutCountdown>d__63))]
		private unsafe ETTask RunTimeoutCountdown(int generation)
		{
			<RunTimeoutCountdown>d__63 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.generation = generation;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnHoleMaskClick()
		{
			int num = 9;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (_stepReady)
					{
						num = 3;
						break;
					}
					return;
				default:
					if (_data != null)
					{
						num = 2;
						break;
					}
					return;
				case 8:
					if (!_isPreview)
					{
						num = 0;
						break;
					}
					return;
				case 6:
					if (((NewbieGuideStylePanel)(this)).RecheckTargetOrFail())
					{
						return;
					}
					num = 4;
					break;
				case 7:
					_timeoutClickCount = ExprUtility.Add((_timeoutClickCount), (1));
					num4 = ((TbGuideCONST)(((Tables)(CfgManager.tables)).TbGuideCONST)).GuideTimeOutClickCount;
					if (num4 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 5;
						break;
					}
					return;
				case 0:
					((NewbieGuideStylePanel)(this)).TryPlayHoleEffectShowAnim((((byte)(1))) != 0);
					num = ((!_timedOut) ? 6 : 7);
					break;
				case 1:
					Log.Warning((string)(ZString.Format((string)("[新手引导] WaitEvent 超时后非目标点击达到 {0} 次，按失败推进 GuideID:{1} StepID:{2}"), (_timeoutClickCount), (_data.GuideID), (_data.StepID))));
					((NewbieGuideStylePanel)(this)).FireFailure((string)(ZString.Format((string)("超时后非目标点击达到阈值:{0}"), (num4))));
					return;
				case 3:
					if (!_resultFired)
					{
						num = 8;
						break;
					}
					return;
				case 5:
					if (_timeoutClickCount >= num4)
					{
						num = 1;
						break;
					}
					return;
				case 4:
				{
					string text = Lang.GetText((ExprUtility.Xor((1726039318), (1727273435))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = 0;
					TraceRt.ViewEnter((ExprUtility.Multiply((78124691), (462554992))));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				}
			}
		}

		private void TryPlayHoleEffectShowAnim(bool playClickSound = false)
		{
						goto __obf_state_496_default;
			__obf_state_496_default:
				if (!((NewbieGuideStylePanel)(this)).HasAnyHoleShowEffect())
				{
					return;
				}
				if (playClickSound)
				{
					goto __obf_state_496_1;
				}
				goto IL_0036;
			__obf_state_496_1:
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((9999), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
				goto IL_0036;
			__obf_state_496_0:
				{
					((ETTask)(((NewbieGuideStylePanel)(this)).PlayFocusShowThenLoopAsync())).Coroutine();
					return;
				}
			IL_0036:
				goto __obf_state_496_0;


		}

		private bool HasAnyHoleShowEffect()
		{
			int num = 2;
			List<GuideHole> list = default;
			object obj2 = default;
			int num2 = default;
			GuideHole guideHole = default;
			NewbieGuideStyleData newbieGuideStyleData = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					return (byte)(1) != 0;
				case 9:
					list = (List<GuideHole>)obj2;
					num = ((list != null) ? 11 : 7);
					continue;
				case 11:
					num2 = 0;
					goto IL_00c3;
				case 3:
					num = ((num2 >= list.Count) ? 6 : 0);
					continue;
				case 7:
					return (byte)(0) != 0;
				case 1:
					num2 += 1;
					goto IL_00c3;
				case 0:
					guideHole = list[num2];
					if (guideHole != null)
					{
						num = 10;
						continue;
					}
					goto IL_00a0;
				case 10:
					if (guideHole.ShowEffect)
					{
						num = 5;
						continue;
					}
					goto IL_00a0;
				case 8:
					obj = newbieGuideStyleData.Holes;
					goto IL_013b;
				case 4:
					obj = null;
					goto IL_013b;
				case 6:
					{
						return (byte)(0) != 0;
					}
					IL_013b:
					obj2 = obj;
					num = 9;
					continue;
					IL_00c3:
					num = 3;
					continue;
					IL_00a0:
					num = 1;
					continue;
				}
				NewbieGuideStyleData data = _data;
				if (data == null)
				{
					newbieGuideStyleData = data;
					num = 4;
				}
				else
				{
					newbieGuideStyleData = data;
					num = 8;
				}
			}
		}

		private void ShowTimeoutPersistentTip(int clickCount)
		{
						goto __obf_state_497_default;
			__obf_state_497_default:
				if ((UnityEngine.Object)(((NewbieGuideStylePanelBase)(this)).u_ComRef_W_TextTextMeshProUGUI) != (UnityEngine.Object)(null))
				{
					goto __obf_state_497_2;
				}
				goto IL_010c;
			__obf_state_497_2:
				((TMP_Text)(((NewbieGuideStylePanelBase)(this)).u_ComRef_W_TextTextMeshProUGUI)).text = (string)(ZString.Format((string)(Lang.GetText((1400014), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (clickCount)));
				goto IL_010c;
			__obf_state_497_5:
				((GameObject)(((UnityEngine.Component)(((NewbieGuideStylePanelBase)(this)).u_ComRT_TipsRectTransform)).gameObject)).Active((((byte)(1))) != 0);
				goto IL_004e;
			__obf_state_497_1:
				((ETTask)(((UIAnimationAdapter)(((NewbieGuideStylePanelBase)(this)).u_ComLock_TipsUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (0)))).Coroutine();
				return;
			__obf_state_497_0:
				if ((UnityEngine.Object)(((NewbieGuideStylePanelBase)(this)).u_ComLock_TipsUIAnimationAdapter) != (UnityEngine.Object)(null))
				{
					goto __obf_state_497_1;
				}
				return;
			__obf_state_497_4:
				{
					if ((UnityEngine.Object)(((NewbieGuideStylePanelBase)(this)).u_ComRT_TipsRectTransform) != (UnityEngine.Object)(null))
					{
						goto __obf_state_497_5;
					}
					goto IL_004e;
				}
			IL_010c:
				goto __obf_state_497_4;
			IL_004e:
				goto __obf_state_497_0;


		}

		private void HideTimeoutPersistentTip()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((GameObject)(((UnityEngine.Component)(((NewbieGuideStylePanelBase)(this)).u_ComRT_TipsRectTransform)).gameObject)).Active((((byte)(0))) != 0);
					return;
				}
				if ((UnityEngine.Object)(((NewbieGuideStylePanelBase)(this)).u_ComRT_TipsRectTransform) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<RunDelayThenAutoFinish>d__69))]
		private unsafe ETTask RunDelayThenAutoFinish(int generation)
		{
			<RunDelayThenAutoFinish>d__69 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.generation = generation;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void FireFinish()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_stepReady)
					{
						return;
					}
					break;
				case 1:
					((ETTask)(((NewbieGuideStylePanel)(this)).FinishStepAsync((((byte)(1))) != 0, (string)(null)))).Coroutine();
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<FinishStepAsync>d__71))]
		private unsafe ETTask FinishStepAsync(bool success, string reason)
		{
			<FinishStepAsync>d__71 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.success = success;
			obj.reason = reason;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayStepExitAnimationsAsync>d__72))]
		private unsafe ETTask PlayStepExitAnimationsAsync(ETCancellationToken cancellationToken)
		{
			<PlayStepExitAnimationsAsync>d__72 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.cancellationToken = cancellationToken;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void PublishStepResult(NewbieGuideStyleData data, bool success, string reason)
		{
			switch (success ? 0 : 1)
			{
			default:
				((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideNotifyFinish
				{
					GuideID = data.GuideID,
					StepID = data.StepID
				}));
				break;
			case 1:
				((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideNotifyFailure
				{
					GuideID = data.GuideID,
					StepID = data.StepID,
					Reason = reason
				}));
				break;
			}
		}

		private bool IsCurrentStep(NewbieGuideStyleData data, int generation)
		{
			int num;
			if (this != null)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0024;
			IL_0024:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(OwnerGameObject) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					if (!_isPreview)
					{
						num = 4;
						continue;
					}
					break;
				case 0:
					if (data == _data)
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					return generation == _stepGeneration;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				break;
			}
			goto IL_0024;
		}

		private void StopCompleteLogic()
		{
			int num = 3;
			ETCancellationToken eTCancellationToken = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 2:
					((ETCancellationToken)(eTCancellationToken)).Cancel();
					goto case 0;
				case 1:
					_completeCancel = null;
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideWaitEventNotify>)(new Action<Evt_NewbieGuideWaitEventNotify>(OnWaitEventNotify)));
					UIEventBind.OnGuideCallbackFired -= (Action<string>)(new Action<string>(OnUIEventBindGuideCallback));
					((NewbieGuideStylePanel)(this)).StopWeakGuideWatch();
					((NewbieGuideStylePanel)(this)).StopHoleMaskFallback();
					((NewbieGuideStylePanel)(this)).RestoreWaitEventBind();
					return;
				}
				_completeGeneration = ExprUtility.Add((_completeGeneration), (ExprUtility.Xor((-2097817526), (-2097817525))));
				ETCancellationToken completeCancel = _completeCancel;
				if (completeCancel == null)
				{
					eTCancellationToken = completeCancel;
					num = 0;
				}
				else
				{
					eTCancellationToken = completeCancel;
					num = 2;
				}
			}
		}

		private void CancelStepAnimations()
		{
			int num = 1;
			ETCancellationToken eTCancellationToken = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((ETCancellationToken)(eTCancellationToken)).Cancel();
					goto case 2;
				case 2:
					num = 0;
					continue;
				case 0:
					_stepAnimationCancel = null;
					return;
				}
				_stepGeneration += 1;
				_stepReady = (byte)(0) != 0;
				((NewbieGuideStylePanel)(this)).StopFocusEffect();
				((NewbieGuideStylePanel)(this)).StopStepLoop();
				ETCancellationToken stepAnimationCancel = _stepAnimationCancel;
				if (stepAnimationCancel == null)
				{
					eTCancellationToken = stepAnimationCancel;
					num = 2;
				}
				else
				{
					eTCancellationToken = stepAnimationCancel;
					num = 3;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayFocusShowThenLoopAsync>d__77))]
		private unsafe ETTask PlayFocusShowThenLoopAsync()
		{
			<PlayFocusShowThenLoopAsync>d__77 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void StopFocusEffect()
		{
			int num = 3;
			ETCancellationToken eTCancellationToken = default;
			UIAnimationAdapter uIAnimationAdapter2 = default;
			UIAnimationAdapter uIAnimationAdapter = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					_focusEffectCancel = null;
					if (_focusShowPlaying)
					{
						num = 11;
						break;
					}
					goto IL_009e;
				default:
				{
					ETCancellationToken focusEffectCancel = _focusEffectCancel;
					if (focusEffectCancel == null)
					{
						eTCancellationToken = focusEffectCancel;
						num = 10;
					}
					else
					{
						eTCancellationToken = focusEffectCancel;
						num = 0;
					}
					break;
				}
				case 10:
					num = 4;
					break;
				case 9:
					num = 8;
					break;
				case 5:
					num = 7;
					break;
				case 8:
					_focusLoopPlaying = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				case 1:
					((UIAnimationAdapter)(uIAnimationAdapter2)).Stop((string)("UI_NewbieGuideStylePanel_FocusLoop"));
					goto case 9;
				case 11:
				{
					Log.Info((string)(ZString.Format((string)("[新手引导][挖孔特效] StopFocusEffect 中断在播 FocusShow {0}"), (string)(((NewbieGuideStylePanel)(this)).BuildFocusAnimDiag()))));
					UIAnimationAdapter stepAnimationAdapter2 = _stepAnimationAdapter;
					if ((object)stepAnimationAdapter2 == null)
					{
						uIAnimationAdapter = stepAnimationAdapter2;
						num = 5;
					}
					else
					{
						uIAnimationAdapter = stepAnimationAdapter2;
						num = 6;
					}
					break;
				}
				case 7:
					_focusShowPlaying = (byte)(0) != 0;
					goto IL_009e;
				case 0:
					((ETCancellationToken)(eTCancellationToken)).Cancel();
					goto case 10;
				case 2:
				{
					Log.Info((string)(ZString.Format((string)("[新手引导][挖孔特效] StopFocusEffect 停止在播 FocusLoop {0}"), (string)(((NewbieGuideStylePanel)(this)).BuildFocusAnimDiag()))));
					UIAnimationAdapter stepAnimationAdapter = _stepAnimationAdapter;
					if ((object)stepAnimationAdapter == null)
					{
						uIAnimationAdapter2 = stepAnimationAdapter;
						num = 9;
					}
					else
					{
						uIAnimationAdapter2 = stepAnimationAdapter;
						num = 1;
					}
					break;
				}
				case 12:
					if (_focusLoopPlaying)
					{
						num = 2;
						break;
					}
					return;
				case 6:
					{
						((UIAnimationAdapter)(uIAnimationAdapter)).Stop((string)("UI_NewbieGuideStylePanel_FocusShow"));
						goto case 5;
					}
					IL_009e:
					num = 12;
					break;
				}
			}
		}

		private string BuildFocusAnimDiag()
		{
			int num = 2;
			int num4 = default;
			int num7 = default;
			int num3 = default;
			while (true)
			{
				int num6;
				int num5;
				switch (num)
				{
				case 1:
					num4 = num7;
					num = ((_data == null) ? 6 : 5);
					break;
				case 5:
					num6 = _data.StepID;
					goto IL_00b8;
				case 6:
					num6 = 0;
					goto IL_00b8;
				case 3:
					num5 = _data.GuideID;
					goto IL_00aa;
				default:
					num = ((_data == null) ? 4 : 3);
					break;
				case 4:
					num5 = 0;
					goto IL_00aa;
				case 0:
					{
						int num2 = num3;
						bool flag = (UnityEngine.Object)(OwnerGameObject) == (UnityEngine.Object)(null);
						string text = ((NewbieGuideStylePanel)(this)).DescribeFocusAdapter();
						string text2 = ((NewbieGuideStylePanel)(this)).DescribeFocusSetting();
						string text3 = ((NewbieGuideStylePanel)(this)).DescribeFocusAnimation();
						return ZString.Format((string)("GuideID:{0} StepID:{1} ownerDestroyed:{2} focusShowPlaying:{3} focusLoopPlaying:{4} adapter:{5} setting:{6} anim:{7} frame:{8}"), (num4), (num2), ((flag ? ((byte)1) : ((byte)0))) != 0, ((_focusShowPlaying ? ((byte)1) : ((byte)0))) != 0, ((_focusLoopPlaying ? ((byte)1) : ((byte)0))) != 0, (string)(text), (string)(text2), (string)(text3), (Time.frameCount));
					}
					IL_00b8:
					num3 = num6;
					num = 0;
					break;
					IL_00aa:
					num7 = num5;
					num = 1;
					break;
				}
			}
		}

		private string DescribeFocusAdapter()
		{
			int num = 1;
			UIAnimationAdapter stepAnimationAdapter = default;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if ((UnityEngine.Object)(stepAnimationAdapter) == (UnityEngine.Object)(null))
					{
						return "destroyed";
					}
					try
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								gameObject = ((UnityEngine.Component)(stepAnimationAdapter)).gameObject;
								num = ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null) ? 1 : 0);
								break;
							case 1:
								return "goNULL";
							case 0:
							{
								string text = ((UnityEngine.Object)(gameObject)).name;
								bool flag = ((GameObject)(gameObject)).activeSelf;
								bool flag2 = ((GameObject)(gameObject)).activeInHierarchy;
								return ZString.Format((string)("ok({0} activeSelf:{1} activeInHierarchy:{2})"), (string)(text), ((flag ? ((byte)1) : ((byte)0))) != 0, ((flag2 ? ((byte)1) : ((byte)0))) != 0);
							}
							}
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
						{
							Exception ex2 = ex;
							return ZString.Format((string)("err:{0}"), (string)(ex2.GetType().Name));
						}
						}
					}
				default:
					stepAnimationAdapter = _stepAnimationAdapter;
					if ((object)stepAnimationAdapter != null)
					{
						num = 0;
						break;
					}
					return "NULL";
				}
			}
		}

		private string DescribeFocusSetting()
		{
			int num = 2;
			UIAnimationAdapter stepAnimationAdapter = default;
			string text = default;
			UIAnimSetting animSetting = default;
			Dictionary<string, AnimMappingItem> animationMappings = default;
			while (true)
			{
				switch (num)
				{
				default:
					stepAnimationAdapter = _stepAnimationAdapter;
					if ((object)stepAnimationAdapter == null)
					{
						return "adapterNULL";
					}
					num = 3;
					break;
				case 3:
					if ((UnityEngine.Object)(stepAnimationAdapter) == (UnityEngine.Object)(null))
					{
						return "adapterDestroyed";
					}
					num = 1;
					break;
				case 5:
					text = ((UnityEngine.Object)(animSetting)).name;
					animationMappings = animSetting.animationMappings;
					num = ((animationMappings == null) ? 4 : 0);
					break;
				case 1:
					animSetting = stepAnimationAdapter.animSetting;
					if ((UnityEngine.Object)(animSetting) == (UnityEngine.Object)(null))
					{
						return "NULL";
					}
					num = 5;
					break;
				case 4:
					return ZString.Format((string)("{0}(mappings=NULL)"), (string)(text));
				case 0:
				{
					int count = animationMappings.Count;
					bool flag = animationMappings.ContainsKey("UI_NewbieGuideStylePanel_FocusShow");
					bool flag2 = animationMappings.ContainsKey("UI_NewbieGuideStylePanel_FocusLoop");
					return ZString.Format((string)("{0}(mappings={1} FocusShow:{2} FocusLoop:{3})"), (string)(text), (count), ((flag ? ((byte)1) : ((byte)0))) != 0, ((flag2 ? ((byte)1) : ((byte)0))) != 0);
				}
				}
			}
		}

		private string DescribeFocusAnimation()
		{
			GameObject gameObject = default;
			UIAnimationAdapter stepAnimationAdapter = default;
			UnityEngine.Animation animation = default;
						goto __obf_state_498_default;
			__obf_state_498_2:
				gameObject = ((UnityEngine.Component)(stepAnimationAdapter)).gameObject;
				if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
				{
					goto __obf_state_498_1;
				}
				return "goNULL";
			__obf_state_498_default:
				stepAnimationAdapter = _stepAnimationAdapter;
				if ((object)stepAnimationAdapter != null)
				{
					goto __obf_state_498_3;
				}
				return "adapterNULL";
			__obf_state_498_1:
				animation = ((GameObject)(gameObject)).GetComponent<UnityEngine.Animation>();
				if (!(UnityEngine.Object)(animation) == (UnityEngine.Object)(null))
				{
					goto __obf_state_498_0;
				}
				return "NULL";
			__obf_state_498_3:
				if ((UnityEngine.Object)(stepAnimationAdapter) == (UnityEngine.Object)(null))
				{
					return "adapterDestroyed";
				}
				goto __obf_state_498_2;
			__obf_state_498_0:
				{
					string text = ((UnityEngine.Object)(animation)).name;
					bool flag = ((Behaviour)(animation)).enabled;
					int num2 = ((UnityEngine.Animation)(animation)).GetClipCount();
					bool flag2 = (UnityEngine.Object)(((UnityEngine.Animation)(animation)).GetClip((string)("UI_NewbieGuideStylePanel_FocusShow"))) != (UnityEngine.Object)(null);
					bool flag3 = (UnityEngine.Object)(((UnityEngine.Animation)(animation)).GetClip((string)("UI_NewbieGuideStylePanel_FocusLoop"))) != (UnityEngine.Object)(null);
					string text2 = NewbieGuideStylePanel.CollectFocusClipNames((UnityEngine.Animation)(animation));
					return ZString.Format((string)("{0}(enabled:{1} clips={2} FocusShow:{3} FocusLoop:{4} list:[{5}])"), (string)(text), ((flag ? ((byte)1) : ((byte)0))) != 0, (num2), ((flag2 ? ((byte)1) : ((byte)0))) != 0, ((flag3 ? ((byte)1) : ((byte)0))) != 0, (string)(text2));
				}


		}

		private unsafe static string CollectFocusClipNames(UnityEngine.Animation anim)
		{
			int num = 0;
			UnityEngine.AnimationState animationState = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(anim) == (UnityEngine.Object)(null))
					{
						return "NULL";
					}
					break;
				case 1:
				{
					Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
					try
					{
						switch (0)
						{
						default:
						{
							bool flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							IEnumerator enumerator = anim.GetEnumerator();
							try
							{
								while (true)
								{
									IL_00da:
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 0:
											((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)(44))));
											goto IL_00d1;
										case 1:
											if (enumerator.MoveNext())
											{
												num = 2;
												continue;
											}
											goto end_IL_008d;
										case 3:
											break;
										default:
											{
												animationState = (UnityEngine.AnimationState)enumerator.Current;
												if (!flag)
												{
													num = 0;
													continue;
												}
												goto IL_00d1;
											}
											IL_00d1:
											num = 3;
											continue;
										}
										flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
										((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(((UnityEngine.AnimationState)(animationState)).name));
										goto IL_00da;
										continue;
										end_IL_008d:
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
									if (enumerator is IDisposable disposable)
									{
										disposable.Dispose();
									}
									break;
								}
							}
							return 0 switch
							{
								_ => utf16ValueStringBuilder.ToString(), 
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
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<PlayStepAnimationAsync>d__84))]
		private unsafe ETTask PlayStepAnimationAsync(string clipName, ETCancellationToken cancellationToken)
		{
			<PlayStepAnimationAsync>d__84 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.clipName = clipName;
			obj.cancellationToken = cancellationToken;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayStepShowThenLoopAsync>d__85))]
		private unsafe ETTask PlayStepShowThenLoopAsync(ETCancellationToken cancellationToken)
		{
			<PlayStepShowThenLoopAsync>d__85 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.cancellationToken = cancellationToken;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PlayStepLoop(ETCancellationToken cancellationToken)
		{
			int num = 1;
			UIAnimationAdapter stepAnimationAdapter = default;
			while (true)
			{
				switch (num)
				{
				default:
					stepAnimationAdapter = _stepAnimationAdapter;
					if ((UnityEngine.Object)(stepAnimationAdapter) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					_stepLoopPlaying = (byte)(1) != 0;
					((ETTask)(((UIAnimationAdapter)(stepAnimationAdapter)).Play((string)("UI_NewbieGuideStylePanel_Loop"), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (0), (ETCancellationToken)(cancellationToken), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
					return;
				}
				num = 0;
			}
		}

		private void StopStepLoop()
		{
			int num = 2;
			UIAnimationAdapter uIAnimationAdapter = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					UIAnimationAdapter stepAnimationAdapter = _stepAnimationAdapter;
					if ((object)stepAnimationAdapter == null)
					{
						uIAnimationAdapter = stepAnimationAdapter;
						num = 3;
					}
					else
					{
						uIAnimationAdapter = stepAnimationAdapter;
						num = 4;
					}
					break;
				}
				case 4:
					((UIAnimationAdapter)(uIAnimationAdapter)).Stop((string)("UI_NewbieGuideStylePanel_Loop"));
					goto case 3;
				case 3:
					num = 0;
					break;
				default:
					if (_stepLoopPlaying)
					{
						num = 1;
						break;
					}
					return;
				case 0:
					_stepLoopPlaying = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				}
			}
		}

		private float GetStepAnimCrossFade(string clipName)
		{
			int num = 3;
			UIAnimationAdapter uIAnimationAdapter = default;
			UIAnimSetting uIAnimSetting = default;
			object obj2 = default;
			UIAnimEventItem current = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					if (string.IsNullOrEmpty(clipName))
					{
						goto IL_0097;
					}
					num = 4;
					continue;
				case 1:
					obj = uIAnimationAdapter.animSetting;
					goto IL_00b9;
				case 6:
					uIAnimSetting = (UIAnimSetting)obj2;
					if (!(UnityEngine.Object)(uIAnimSetting) == (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					goto IL_0097;
				case 5:
					obj = null;
					goto IL_00b9;
				default:
				{
					UIAnimationAdapter stepAnimationAdapter = _stepAnimationAdapter;
					if ((object)stepAnimationAdapter == null)
					{
						uIAnimationAdapter = stepAnimationAdapter;
						num = 5;
					}
					else
					{
						uIAnimationAdapter = stepAnimationAdapter;
						num = 1;
					}
					continue;
				}
				case 4:
					if (uIAnimSetting.animationEventMappings != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						Dictionary<UIAnimationAdapter.UIAnimEvent, UIAnimEventItem>.ValueCollection.Enumerator enumerator = uIAnimSetting.animationEventMappings.Values.GetEnumerator();
						try
						{
							while (true)
							{
								IL_014b:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (current.ClipName == clipName)
										{
											num = 1;
											continue;
										}
										break;
									case 3:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_00e1;
									case 1:
										return current.CrossFadeTime;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 2;
											continue;
										}
										break;
									}
									goto IL_014b;
									continue;
									end_IL_00e1:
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
					IL_00b9:
					obj2 = obj;
					num = 6;
					continue;
					IL_0097:
					return 1913848805;
				}
				break;
			}
			num = 1;
			UIAnimEventItem current2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (uIAnimSetting.customEventMappings != null)
					{
						goto IL_01af;
					}
					break;
				case 0:
				{
					Dictionary<string, UIAnimEventItem>.ValueCollection.Enumerator enumerator2 = uIAnimSetting.customEventMappings.Values.GetEnumerator();
					try
					{
						while (true)
						{
							IL_022b:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator2.MoveNext())
									{
										goto end_IL_01d3;
									}
									num = 2;
									continue;
								default:
									current2 = enumerator2.Current;
									if (current2 != null)
									{
										num = 3;
										continue;
									}
									break;
								case 3:
									if (current2.ClipName == clipName)
									{
										num = 1;
										continue;
									}
									break;
								case 1:
									return current2.CrossFadeTime;
								}
								goto IL_022b;
								continue;
								end_IL_01d3:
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
				IL_01af:
				num = 0;
			}
			return 1913848805;
		}

		private void StartWeakGuideWatch()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 1:
					Log.Warning((string)(ZString.Format((string)("[新手引导] 弱引导：未找到持有事件Key:{0} 的 UIEventBind，点击失败判定不生效"), (string)(_data.CompleteEventKey))));
					return;
				case 0:
					num = ((UnityEngine.Object)(((NewbieGuideStylePanelBase)(this)).u_ComDelayClickRectTransform) == (UnityEngine.Object)(null) ? 2 : 3);
					break;
				default:
					_weakGuideTarget = ((NewbieGuideStylePanel)(this)).FindWeakGuideTarget();
					num = ((!(UnityEngine.Object)(_weakGuideTarget) == (UnityEngine.Object)(null)) ? 0 : 1);
					break;
				case 2:
					Log.Error((string)("[新手引导] 弱引导：u_Co mDelayClickRectTransform 不存在，无法挂载点击拦截"));
					return;
				case 3:
				{
					_weakGuideTrigger = GameObjectExt.GetOrAddComponent<EventTrigger>((GameObject)(((UnityEngine.Component)(((NewbieGuideStylePanelBase)(this)).u_ComDelayClickRectTransform)).gameObject));
					((EventTrigger)(_weakGuideTrigger)).triggers.Clear();
					EventTrigger.Entry entry = new EventTrigger.Entry
					{
						eventID = (EventTriggerType)ExprUtility.Add((2018297415), (-2018297411))
					};
					((UnityEvent<BaseEventData>)(entry.callback)).AddListener((UnityAction<BaseEventData>)((UnityAction<BaseEventData>)((BaseEventData data) =>
					{
						((NewbieGuideStylePanel)(this)).OnWeakGuideClick((PointerEventData)((PointerEventData)data));
					})));
					((EventTrigger)(_weakGuideTrigger)).triggers.Add(entry);
					((GameObject)(((UnityEngine.Component)(((NewbieGuideStylePanelBase)(this)).u_ComDelayClickRectTransform)).gameObject)).Active((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
				}
			}
		}

		private void StopWeakGuideWatch()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((GameObject)(((UnityEngine.Component)(((NewbieGuideStylePanelBase)(this)).u_ComDelayClickRectTransform)).gameObject)).Active((((byte)(0))) != 0);
					return;
				}
				_weakGuideTarget = null;
				if ((UnityEngine.Object)(((NewbieGuideStylePanelBase)(this)).u_ComDelayClickRectTransform) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private unsafe void OnWeakGuideClick(PointerEventData eventData)
		{
			int num = 1;
			UnityEngine.EventSystems.EventSystem eventSystem = default;
			RaycastResult current = default;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(_weakGuideTarget) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				case 0:
					eventSystem = UnityEngine.EventSystems.EventSystem.current;
					if ((UnityEngine.Object)(eventSystem) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				case 2:
				{
					List<RaycastResult> list = new List<RaycastResult>();
					((UnityEngine.EventSystems.EventSystem)(eventSystem)).RaycastAll((PointerEventData)(eventData), (List<RaycastResult>)(list));
					List<RaycastResult>.Enumerator enumerator = list.GetEnumerator();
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
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 6;
									continue;
								default:
									current = enumerator.Current;
									if (!(UnityEngine.Object)(((RaycastResult*)((nint)(&current)))->gameObject) == (UnityEngine.Object)(null))
									{
										num = 7;
										continue;
									}
									break;
								case 4:
									ExecuteEvents.Execute((GameObject)(gameObject), (BaseEventData)(eventData), (ExecuteEvents.EventFunction<IPointerClickHandler>)(ExecuteEvents.pointerClickHandler));
									if (((NewbieGuideStylePanel)(this)).IsInWeakGuideTarget((GameObject)(gameObject)))
									{
										return;
									}
									num = 3;
									continue;
								case 7:
									if ((UnityEngine.Object)(((NewbieGuideStylePanelBase)(this)).u_ComDelayClickRectTransform) != (UnityEngine.Object)(null))
									{
										num = 2;
										continue;
									}
									goto IL_0110;
								case 2:
									if ((UnityEngine.Object)(((RaycastResult*)((nint)(&current)))->gameObject) == (UnityEngine.Object)(((UnityEngine.Component)(((NewbieGuideStylePanelBase)(this)).u_ComDelayClickRectTransform)).gameObject))
									{
										break;
									}
									goto IL_0110;
								case 0:
									if (!((Transform)(((GameObject)(((RaycastResult*)((nint)(&current)))->gameObject)).transform)).IsChildOf((Transform)(OwnerRectTransform)))
									{
										num = 5;
										continue;
									}
									break;
								case 3:
									Log.Info((string)(ZString.Format((string)("[新手引导] 弱引导：点击非目标按钮，本步失败 命中:{0}"), (string)(((UnityEngine.Object)(gameObject)).name))));
									((NewbieGuideStylePanel)(this)).FireFailure((string)(ZString.Format((string)("弱引导非目标点击:{0}"), (string)(((UnityEngine.Object)(gameObject)).name))));
									return;
								case 5:
									{
										gameObject = ExecuteEvents.GetEventHandler<IPointerClickHandler>((GameObject)(((RaycastResult*)((nint)(&current)))->gameObject));
										if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
										{
											num = 4;
											continue;
										}
										break;
									}
									IL_0110:
									num = 0;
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

		private GameObject FindWeakGuideTarget()
		{
			int num = 5;
			NewbieGuideStyleData newbieGuideStyleData = default;
			object value = default;
			UIEventBind uIEventBind = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					obj = newbieGuideStyleData.CompleteEventKey;
					goto IL_0098;
				case 3:
					obj = null;
					goto IL_0098;
				case 0:
					if (!string.IsNullOrEmpty((string)value))
					{
						num = 2;
						continue;
					}
					return null;
				case 2:
					uIEventBind = ((NewbieGuideStylePanel)(this)).FindWaitEventBind();
					if (!(UnityEngine.Object)(uIEventBind) != (UnityEngine.Object)(null))
					{
						return null;
					}
					num = 1;
					continue;
				case 1:
					{
						return ((UnityEngine.Component)(uIEventBind)).gameObject;
					}
					IL_0098:
					value = obj;
					num = 0;
					continue;
				}
				NewbieGuideStyleData data = _data;
				if (data == null)
				{
					newbieGuideStyleData = data;
					num = 3;
				}
				else
				{
					newbieGuideStyleData = data;
					num = 4;
				}
			}
		}

		private UIEventBind FindWaitEventBind()
		{
			int num = 4;
			UIEventBind[] array2 = default;
			int num2 = default;
			NewbieGuideStyleData newbieGuideStyleData = default;
			UIEventBind[] array = default;
			RectTransform rectTransform = default;
			object value = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
				{
					UIEventBind uIEventBind = array2[num2];
					if (s_BindEventNameField.GetValue(uIEventBind) as string == _data.CompleteEventBindName)
					{
						return uIEventBind;
					}
					num = 2;
					continue;
				}
				case 2:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0172;
				case 10:
					obj = newbieGuideStyleData.CompleteEventPanelPath;
					goto IL_020f;
				case 8:
					array = ((UnityEngine.Component)(rectTransform)).GetComponents<UIEventBind>();
					if (array.Length == 0)
					{
						return null;
					}
					num = 7;
					continue;
				case 9:
					if (string.IsNullOrEmpty(_data.CompleteEventPath))
					{
						goto IL_00d9;
					}
					num = 5;
					continue;
				case 11:
					if (!string.IsNullOrEmpty((string)value))
					{
						num = 9;
						continue;
					}
					goto IL_00d9;
				case 6:
					if (s_BindEventNameField != null)
					{
						num = 3;
						continue;
					}
					goto IL_00a0;
				case 12:
					obj = null;
					goto IL_020f;
				case 0:
					if (num2 < array2.Length)
					{
						num = 1;
						continue;
					}
					goto IL_00a0;
				case 7:
					if (!string.IsNullOrEmpty(_data.CompleteEventBindName))
					{
						num = 6;
						continue;
					}
					goto IL_00a0;
				case 3:
					array2 = array;
					num2 = 0;
					goto IL_0172;
				case 5:
					rectTransform = NewbieGuideLocator.FindTargetRect((string)(_data.CompleteEventPanelPath), (string)(_data.CompleteEventPath));
					if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						num = 8;
						continue;
					}
					return null;
				case 13:
					{
						return array[0];
					}
					IL_00d9:
					return null;
					IL_0172:
					num = 0;
					continue;
					IL_00a0:
					num = 13;
					continue;
					IL_020f:
					value = obj;
					num = 11;
					continue;
				}
				NewbieGuideStyleData data = _data;
				if (data == null)
				{
					newbieGuideStyleData = data;
					num = 12;
				}
				else
				{
					newbieGuideStyleData = data;
					num = 10;
				}
			}
		}

		private void InjectWaitEventBind()
		{
			int num = 10;
			FieldInfo fieldInfo3 = default;
			object value = default;
			NewbieGuideStyleData newbieGuideStyleData = default;
			UIEventBind uIEventBind = default;
			FieldInfo fieldInfo2 = default;
			FieldInfo fieldInfo5 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 14:
				{
					FieldInfo fieldInfo6 = s_GuidePreInvokeField;
					if ((object)fieldInfo6 == null)
					{
						fieldInfo3 = fieldInfo6;
						num = 12;
					}
					else
					{
						fieldInfo3 = fieldInfo6;
						num = 11;
					}
					continue;
				}
				case 5:
					if (string.IsNullOrEmpty((string)value))
					{
						return;
					}
					num = 9;
					continue;
				case 7:
					obj = newbieGuideStyleData.CompleteEventKey;
					goto IL_01c1;
				case 9:
					uIEventBind = ((NewbieGuideStylePanel)(this)).FindWaitEventBind();
					num = ((UnityEngine.Object)(uIEventBind) == (UnityEngine.Object)(null) ? 6 : 1);
					continue;
				case 0:
					fieldInfo2.SetValue(uIEventBind, _data.CompleteEventKey);
					goto case 2;
				case 6:
					Log.Warning((string)(ZString.Format((string)("[新手引导] WaitEvent 按钮未找到(按路径动态注入失败，仅外部事件派发可用) panel:{0} path:{1}"), (string)(_data.CompleteEventPanelPath), (string)(_data.CompleteEventPath))));
					return;
				case 13:
					obj = null;
					goto IL_01c1;
				case 12:
					num = 3;
					continue;
				case 8:
					num = 14;
					continue;
				case 15:
					fieldInfo5.SetValue(uIEventBind, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0);
					goto case 8;
				case 2:
					num = 4;
					continue;
				case 4:
				{
					FieldInfo fieldInfo4 = s_GuideEnabledField;
					if ((object)fieldInfo4 == null)
					{
						fieldInfo5 = fieldInfo4;
						num = 8;
					}
					else
					{
						fieldInfo5 = fieldInfo4;
						num = 15;
					}
					continue;
				}
				case 11:
					fieldInfo3.SetValue(uIEventBind, _data.CompleteEventPreInvoke);
					goto case 12;
				case 1:
				{
					FieldInfo fieldInfo = s_GuideKeyField;
					if ((object)fieldInfo == null)
					{
						fieldInfo2 = fieldInfo;
						num = 2;
					}
					else
					{
						fieldInfo2 = fieldInfo;
						num = 0;
					}
					continue;
				}
				case 3:
					{
						_injectedBind = uIEventBind;
						return;
					}
					IL_01c1:
					value = obj;
					num = 5;
					continue;
				}
				((NewbieGuideStylePanel)(this)).RestoreWaitEventBind();
				NewbieGuideStyleData data = _data;
				if (data == null)
				{
					newbieGuideStyleData = data;
					num = 13;
				}
				else
				{
					newbieGuideStyleData = data;
					num = 7;
				}
			}
		}

		private void RestoreWaitEventBind()
		{
			int num = 7;
			FieldInfo fieldInfo4 = default;
			FieldInfo fieldInfo2 = default;
			FieldInfo fieldInfo = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					fieldInfo4.SetValue(_injectedBind, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
					goto case 3;
				default:
					if (!(UnityEngine.Object)(_injectedBind) == (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					return;
				case 5:
					num = 10;
					break;
				case 1:
				{
					FieldInfo fieldInfo6 = s_GuideKeyField;
					if ((object)fieldInfo6 == null)
					{
						fieldInfo2 = fieldInfo6;
						num = 8;
					}
					else
					{
						fieldInfo2 = fieldInfo6;
						num = 2;
					}
					break;
				}
				case 4:
				{
					FieldInfo fieldInfo5 = s_GuidePreInvokeField;
					if ((object)fieldInfo5 == null)
					{
						fieldInfo = fieldInfo5;
						num = 5;
					}
					else
					{
						fieldInfo = fieldInfo5;
						num = 0;
					}
					break;
				}
				case 3:
					num = 1;
					break;
				case 9:
				{
					FieldInfo fieldInfo3 = s_GuideEnabledField;
					if ((object)fieldInfo3 == null)
					{
						fieldInfo4 = fieldInfo3;
						num = 3;
					}
					else
					{
						fieldInfo4 = fieldInfo3;
						num = 6;
					}
					break;
				}
				case 8:
					num = 4;
					break;
				case 2:
					fieldInfo2.SetValue(_injectedBind, null);
					goto case 8;
				case 0:
					fieldInfo.SetValue(_injectedBind, (byte)(0) != 0);
					goto case 5;
				case 10:
					_injectedBind = null;
					return;
				}
			}
		}

		private bool IsInWeakGuideTarget(GameObject go)
		{
			int num = 1;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(1) != 0;
				case 3:
					num = ((!(UnityEngine.Object)(transform) != (UnityEngine.Object)(null)) ? 8 : 2);
					break;
				default:
					if (!(UnityEngine.Object)(go) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_00fe;
				case 2:
					num = ((!(UnityEngine.Object)(((UnityEngine.Component)(transform)).gameObject) == (UnityEngine.Object)(_weakGuideTarget)) ? 7 : 6);
					break;
				case 5:
					if (!(UnityEngine.Object)(_weakGuideTarget) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_00fe;
				case 0:
					return (byte)(0) != 0;
				case 7:
					transform = ((Transform)(transform)).parent;
					goto IL_0071;
				case 4:
					transform = ((GameObject)(go)).transform;
					goto IL_0071;
				case 8:
					{
						return (byte)(0) != 0;
					}
					IL_0071:
					num = 3;
					break;
					IL_00fe:
					num = 0;
					break;
				}
			}
		}

		private void FireFailure(string reason)
		{
			((ETTask)(((NewbieGuideStylePanel)(this)).FinishStepAsync((((byte)(0))) != 0, (string)(reason)))).Coroutine();
		}

		private List<string> CollectMissingHoles()
		{
			int num = 5;
			List<GuideHole> list = default;
			object obj = default;
			NewbieGuideStyleData newbieGuideStyleData = default;
			GuideHole current = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					list = (List<GuideHole>)obj;
					num = ((list != null) ? 0 : 4);
					break;
				case 4:
					return _missingHoles;
				case 2:
					obj2 = null;
					goto IL_0090;
				default:
				{
					_missingHoles.Clear();
					NewbieGuideStyleData data = _data;
					if (data == null)
					{
						newbieGuideStyleData = data;
						num = 2;
					}
					else
					{
						newbieGuideStyleData = data;
						num = 3;
					}
					break;
				}
				case 3:
					obj2 = newbieGuideStyleData.Holes;
					goto IL_0090;
				case 0:
					{
						List<GuideHole>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00f3:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (current.TargetMissingAsFailure)
										{
											num = 6;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 1;
											continue;
										}
										break;
									case 4:
										if (string.IsNullOrEmpty(current.TargetKeys))
										{
											break;
										}
										goto IL_01b6;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 5;
											continue;
										}
										goto end_IL_00ae;
									case 6:
										if (current.SpecialTargetType == EGuideSpecialTargetType.None)
										{
											num = 4;
											continue;
										}
										goto IL_01b6;
									case 3:
										_missingHoles.Add(NewbieGuideStylePanel.DescribeTarget((EGuideSpecialTargetType)((int)current.SpecialTargetType), (string)(current.SpecialTargetParam), (string)(current.TargetPanelPath), (string)(current.TargetKeys)));
										break;
									case 0:
										{
											if (!((NewbieGuideStylePanel)(this)).GetTargetLocalRect((EGuideSpecialTargetType)((int)current.SpecialTargetType), (string)(current.SpecialTargetParam), (string)(current.TargetPanelPath), (string)(current.TargetKeys)).HasValue)
											{
												num = 3;
												continue;
											}
											break;
										}
										IL_01b6:
										num = 0;
										continue;
									}
									goto IL_00f3;
									continue;
									end_IL_00ae:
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
							_ => _missingHoles, 
						};
					}
					IL_0090:
					obj = obj2;
					num = 1;
					break;
				}
			}
		}

		private bool CheckTargetMissingAsFailure(out string missingKey)
		{
			int num = 2;
			List<string> list = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					missingKey = list[0];
					return (byte)(1) != 0;
				default:
					list = ((NewbieGuideStylePanel)(this)).CollectMissingHoles();
					num = ((list.Count > 0) ? 1 : 0);
					break;
				case 0:
					missingKey = null;
					return (byte)(0) != 0;
				}
			}
		}

		private void HideBlockingNodesForMissingTargetPopup()
		{
						goto __obf_state_499_default;
			__obf_state_499_2:
				((GameObject)(((UnityEngine.Component)(((NewbieGuideStylePanelBase)(this)).u_ComDelayClickRectTransform)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				return;
			__obf_state_499_3:
				((GameObject)(((UnityEngine.Component)(((NewbieGuideStylePanelBase)(this)).u_ComHoleImageImage)).gameObject)).Active((((byte)(0))) != 0);
				goto IL_0066;
			__obf_state_499_default:
				if ((UnityEngine.Object)(((NewbieGuideStylePanelBase)(this)).u_ComHoleImageImage) != (UnityEngine.Object)(null))
				{
					goto __obf_state_499_3;
				}
				goto IL_0066;
			__obf_state_499_5:
				if ((UnityEngine.Object)(((NewbieGuideStylePanelBase)(this)).u_ComClickRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_499_4;
				}
				goto IL_0026;
			__obf_state_499_4:
				((GameObject)(((UnityEngine.Component)(((NewbieGuideStylePanelBase)(this)).u_ComClickRectTransform)).gameObject)).Active((((byte)(0))) != 0);
				goto IL_0026;
			__obf_state_499_1:
				{
					if ((UnityEngine.Object)(((NewbieGuideStylePanelBase)(this)).u_ComDelayClickRectTransform) != (UnityEngine.Object)(null))
					{
						goto __obf_state_499_2;
					}
					return;
				}
			IL_0066:
				goto __obf_state_499_5;
			IL_0026:
				goto __obf_state_499_1;


		}

		[AsyncStateMachine(typeof(<ReportMissingHoleTargets>d__102))]
		private unsafe ETTask ReportMissingHoleTargets(List<string> missingHoles)
		{
			<ReportMissingHoleTargets>d__102 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.missingHoles = missingHoles;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe bool RecheckTargetOrFail()
		{
			int num = 7;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (_stepReady)
					{
						num = 2;
						break;
					}
					goto IL_007f;
				default:
					if (_data != null)
					{
						num = 4;
						break;
					}
					goto IL_007f;
				case 2:
					if (!_resultFired)
					{
						num = 0;
						break;
					}
					goto IL_007f;
				case 3:
					num = ((!((NewbieGuideStylePanel)(this)).CheckTargetMissingAsFailure(out text)) ? 1 : 6);
					break;
				case 0:
					if (!_isPreview)
					{
						num = 3;
						break;
					}
					goto IL_007f;
				case 6:
					Log.Warning((string)(ZString.Format((string)("[新手引导] 点击时复检：目标不可用(不存在/未激活/不可见/不可点击)，按失败推进 Key:{0} GuideID:{1} StepID:{2}"), (string)(text), (_data.GuideID), (_data.StepID))));
					((NewbieGuideStylePanel)(this)).FireFailure((string)(ZString.Format((string)("目标不可用:{0}"), (string)(text))));
					return (byte)(1) != 0;
				case 5:
					return (byte)(0) != 0;
				case 1:
					{
						return (byte)(0) != 0;
					}
					IL_007f:
					num = 5;
					break;
				}
			}
		}

		private void BuildTargetCache()
		{
			int num = 2;
			HashSet<string> hashSet = default;
			GuideHole current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					hashSet = new HashSet<string>();
					if (_data.Holes != null)
					{
						num = 1;
						break;
					}
					return;
				default:
					_targetRectCache.Clear();
					if (_data != null)
					{
						num = 0;
						break;
					}
					return;
				case 1:
				{
					List<GuideHole>.Enumerator enumerator = _data.Holes.GetEnumerator();
					try
					{
						while (true)
						{
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 4:
									NewbieGuideStylePanel.ReportMissingTargetIfNull((((NewbieGuideStylePanel)(this)).GetTargetLocalRect((EGuideSpecialTargetType)((int)current.SpecialTargetType), (string)(current.SpecialTargetParam), (string)(current.TargetPanelPath), (string)(current.TargetKeys))), (EGuideSpecialTargetType)((int)current.SpecialTargetType), (string)(current.SpecialTargetParam), (string)(current.TargetPanelPath), (string)(current.TargetKeys), (string)("挖孔"), (HashSet<string>)(hashSet));
									break;
								case 2:
									if (string.IsNullOrEmpty(current.TargetKeys))
									{
										break;
									}
									goto IL_00f4;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 0;
										continue;
									}
									break;
								case 0:
									if (current.SpecialTargetType == EGuideSpecialTargetType.None)
									{
										num = 2;
										continue;
									}
									goto IL_00f4;
								case 3:
									{
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 1;
										continue;
									}
									IL_00f4:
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

		private static void ReportMissingTargetIfNull(Rect? resolved, EGuideSpecialTargetType specialType, string specialParam, string panelName, string targetKeys, string source, HashSet<string> reported)
		{
			int num = 3;
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				case 0:
					text2 = "K:" + panelName + "#" + targetKeys;
					goto IL_006e;
				case 1:
					text2 = $"S:{specialType}#{specialParam}";
					goto IL_006e;
				case 2:
					{
						string text = (string)obj;
						((HashSet<string>)(reported)).Add((string)(text));
						return;
					}
					IL_006e:
					obj = text2;
					num = 2;
					continue;
				}
				if (resolved.HasValue)
				{
					return;
				}
				num = ((specialType != EGuideSpecialTargetType.None) ? 1 : 0);
			}
		}

		private static string DescribeTarget(EGuideSpecialTargetType specialType, string specialParam, string panelName, string targetKeys)
		{
			return ((specialType == EGuideSpecialTargetType.None) ? 0 : 1) switch
			{
				1 => $"{specialType}#{specialParam}", 
				_ => panelName + "#" + targetKeys, 
			};
		}

		private unsafe Rect? GetTargetLocalRect(EGuideSpecialTargetType specialType, string specialParam, string panelName, string targetKeys)
		{
			int num;
			if (specialType == EGuideSpecialTargetType.None)
			{
				num = 5;
				goto IL_0009;
			}
			goto IL_002a;
			IL_002a:
			num = 2;
			goto IL_0009;
			IL_0009:
			string key = default;
			Rect value = default;
			Rect? rect2 = default;
			while (true)
			{
				Rect? rect3;
				switch (num)
				{
				case 2:
				{
					key = NewbieGuideStylePanel.TargetCacheKey((EGuideSpecialTargetType)((int)specialType), (string)(specialParam), (string)(panelName), (string)(targetKeys));
					if (!_targetRectCache.TryGetValue(key, out var value2))
					{
						num = 1;
						continue;
					}
					return value2;
				}
				case 0:
					return null;
				case 4:
					rect3 = null;
					goto IL_00cb;
				case 1:
					if (!((NewbieGuideStylePanel)(this)).TryResolveTargetLocalRect((EGuideSpecialTargetType)((int)specialType), (string)(specialParam), (string)(panelName), (string)(targetKeys), (((byte)(0))) != 0, out value))
					{
						num = 4;
						continue;
					}
					rect3 = value;
					goto IL_00cb;
				case 3:
					{
						Rect? rect = rect2;
						_targetRectCache[key] = rect;
						return rect;
					}
					IL_00cb:
					rect2 = rect3;
					num = 3;
					continue;
				}
				if (!string.IsNullOrEmpty(targetKeys))
				{
					break;
				}
				num = 0;
			}
			goto IL_002a;
		}

		private static string TargetCacheKey(EGuideSpecialTargetType specialType, string specialParam, string panelName, string targetKeys)
		{
			return ((specialType == EGuideSpecialTargetType.None) ? 0 : 1) switch
			{
				1 => $"S:{specialType}#{specialParam}", 
				_ => "K:" + panelName + "#" + targetKeys, 
			};
		}

		private unsafe Rect? ResolvePresentTargetRect(EGuidePresentTargetType type, int holeRef)
		{
			int num = 2;
			GuideHole guideHole = default;
			object obj2 = default;
			RectTransform rectTransform = default;
			NewbieGuideStyleData newbieGuideStyleData = default;
			Rect value = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 6:
					guideHole = _data.Holes[holeRef - (1)];
					if (guideHole != null)
					{
						num = 10;
						break;
					}
					goto IL_0053;
				case 0:
					return null;
				case 1:
					if (holeRef <= _data.Holes.Count)
					{
						num = 6;
						break;
					}
					goto IL_0053;
				case 15:
					if (obj2 != null)
					{
						num = 1;
						break;
					}
					goto IL_0053;
				default:
					num = ((type != (EGuidePresentTargetType)(1)) ? 11 : 4);
					break;
				case 14:
					if (GuideSpecialTargetUtil.TryResolveScreenCenter((((type == (EGuidePresentTargetType)2) ? ((byte)1) : ((byte)0))) != 0, out rectTransform))
					{
						num = 12;
						break;
					}
					goto IL_022d;
				case 13:
					obj = null;
					goto IL_0265;
				case 10:
					return ((NewbieGuideStylePanel)(this)).GetTargetLocalRect((EGuideSpecialTargetType)((int)guideHole.SpecialTargetType), (string)(guideHole.SpecialTargetParam), (string)(guideHole.TargetPanelPath), (string)(guideHole.TargetKeys));
				case 4:
					if (holeRef >= ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 5;
						break;
					}
					goto IL_0053;
				case 5:
				{
					NewbieGuideStyleData data = _data;
					if (data == null)
					{
						newbieGuideStyleData = data;
						num = 13;
					}
					else
					{
						newbieGuideStyleData = data;
						num = 7;
					}
					break;
				}
				case 9:
					return null;
				case 12:
					if (NewbieGuideLocator.TryGetLocalRect((RectTransform)(rectTransform), (Vector2.zero), (RectTransform)(((NewbieGuideStylePanel)(this)).Space), (Canvas)(((NewbieGuideStylePanel)(this)).SpaceCanvas), out value))
					{
						num = 8;
						break;
					}
					goto IL_022d;
				case 11:
					num = (((uint)ExprUtility.Subtract(((int)type), (2)) <= (uint)ExprUtility.Xor((-2097817526), (-2097817525))) ? 14 : 3);
					break;
				case 8:
					return value;
				case 7:
					obj = newbieGuideStyleData.Holes;
					goto IL_0265;
				case 3:
					{
						return null;
					}
					IL_022d:
					num = 0;
					break;
					IL_0053:
					num = 9;
					break;
					IL_0265:
					obj2 = obj;
					num = 15;
					break;
				}
			}
		}

		private unsafe bool TryResolveTargetLocalRect(EGuideSpecialTargetType specialType, string specialParam, string panelName, string targetKeys, bool live, out Rect localRect)
		{
			int num = 1;
			RectTransform rectTransform2 = default;
			List<RectTransform> list = default;
			int num3 = default;
			string[] array = default;
			RectTransform rectTransform = default;
			string text = default;
			int result = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = (string.IsNullOrEmpty(targetKeys) ? 4 : 6);
					break;
				case 5:
					num = ((!GuideSpecialTargetUtil.TryResolve((EGuideSpecialTargetType)((int)specialType), (string)(specialParam), ((live ? ((byte)1) : ((byte)0))) != 0, out rectTransform2)) ? 2 : 0);
					break;
				case 0:
					return NewbieGuideLocator.TryGetLocalRect((RectTransform)(rectTransform2), (Vector2.zero), (RectTransform)(((NewbieGuideStylePanel)(this)).Space), (Canvas)(((NewbieGuideStylePanel)(this)).SpaceCanvas), out localRect);
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					localRect = default;
					num = ((specialType != EGuideSpecialTargetType.None) ? 5 : 3);
					break;
				case 6:
				{
					VGame.Core.Pool.PooledObject<List<RectTransform>> pooledObject = VGame.Core.Pool.ListPool<RectTransform>.Get(out list);
					try
					{
						num = 10;
						while (true)
						{
							int num2;
							switch (num)
							{
							case 1:
								num = ((num3 >= array.Length) ? 7 : 8);
								break;
							case 9:
								rectTransform = NewbieGuideLocator.FindTargetRect((string)(panelName), (string)(text));
								num = ((!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null)) ? 2 : 5);
								break;
							case 5:
								return (byte)(0) != 0;
							case 7:
								num = ((list.Count > ExprUtility.Multiply((-1691519837), (0))) ? 6 : 4);
								break;
							case 8:
								text = array[num3].Trim();
								if (!string.IsNullOrEmpty(text))
								{
									num = 9;
									break;
								}
								goto IL_0248;
							case 4:
								num2 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_02d1;
							case 2:
								list.Add(rectTransform);
								goto IL_0248;
							case 0:
								num3 = ExprUtility.Add((num3), (1));
								goto IL_0254;
							default:
								array = targetKeys.Split((char)(44), (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
								num3 = 0;
								goto IL_0254;
							case 6:
								num2 = (NewbieGuideLocator.TryGetLocalRect((IReadOnlyList<RectTransform>)(list), (Vector2.zero), (RectTransform)(((NewbieGuideStylePanel)(this)).Space), (Canvas)(((NewbieGuideStylePanel)(this)).SpaceCanvas), out localRect) ? 1 : 0);
								goto IL_02d1;
							case 3:
								{
									return (byte)result != 0;
								}
								IL_0254:
								num = 1;
								break;
								IL_02d1:
								result = num2;
								num = 3;
								break;
								IL_0248:
								num = 0;
								break;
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
				}
			}
		}

		[AsyncStateMachine(typeof(<PreloadImages>d__111))]
		private unsafe ETTask PreloadImages()
		{
			<PreloadImages>d__111 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshHole()
		{
			int num = 1;
			NewbieGuideHoleRaycastFilter newbieGuideHoleRaycastFilter4 = default;
			NewbieGuideHoleRaycastFilter newbieGuideHoleRaycastFilter = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 10:
					num = 3;
					break;
				case 3:
				{
					NewbieGuideHoleRaycastFilter newbieGuideHoleRaycastFilter3 = ((NewbieGuideStylePanelBase)(this)).u_ComHoleImageNewbieGuideHoleRaycastFilter;
					if ((object)newbieGuideHoleRaycastFilter3 == null)
					{
						newbieGuideHoleRaycastFilter4 = newbieGuideHoleRaycastFilter3;
						num = 13;
					}
					else
					{
						newbieGuideHoleRaycastFilter4 = newbieGuideHoleRaycastFilter3;
						num = 0;
					}
					break;
				}
				case 8:
					((NewbieGuideStylePanelBase)(this)).u_ComHoleImageNewbieGuideHoleRaycastFilter.OnHoleFollowUpdated = null;
					return;
				case 11:
					num3 = 0;
					goto IL_01da;
				case 4:
				{
					NewbieGuideHoleRaycastFilter newbieGuideHoleRaycastFilter2 = ((NewbieGuideStylePanelBase)(this)).u_ComHoleImageNewbieGuideHoleRaycastFilter;
					if ((object)newbieGuideHoleRaycastFilter2 == null)
					{
						newbieGuideHoleRaycastFilter = newbieGuideHoleRaycastFilter2;
						num = 10;
					}
					else
					{
						newbieGuideHoleRaycastFilter = newbieGuideHoleRaycastFilter2;
						num = 12;
					}
					break;
				}
				case 13:
					num = 2;
					break;
				case 7:
					num3 = (((NewbieGuideStyleData)(_data)).HasHole ? 1 : 0);
					goto IL_01da;
				case 0:
					((NewbieGuideHoleRaycastFilter)(newbieGuideHoleRaycastFilter4)).SetHoles((List<GuideHole>)(null), (Transform)(((NewbieGuideStylePanel)(this)).Space), (NewbieGuideHoleRaycastFilter.HoleTargetResolver)(new NewbieGuideHoleRaycastFilter.HoleTargetResolver(ResolveHoleTargetRect)), (1913848805));
					goto case 13;
				default:
					if (!(UnityEngine.Object)(((NewbieGuideStylePanelBase)(this)).u_ComHoleImageImage) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return;
				case 5:
					num = ((_data == null) ? 11 : 7);
					break;
				case 2:
					if (!(UnityEngine.Object)(((NewbieGuideStylePanelBase)(this)).u_ComHoleImageNewbieGuideHoleRaycastFilter) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = 8;
					break;
				case 9:
				{
					bool flag = (byte)num2 != 0;
					((GameObject)(((UnityEngine.Component)(((NewbieGuideStylePanelBase)(this)).u_ComHoleImageImage)).gameObject)).Active(((flag ? ((byte)1) : ((byte)0))) != 0);
					num = (flag ? 6 : 4);
					break;
				}
				case 12:
					((NewbieGuideHoleRaycastFilter)(newbieGuideHoleRaycastFilter)).Setup((Image)(((NewbieGuideStylePanelBase)(this)).u_ComHoleImageImage), (MultiMaskUI)(((NewbieGuideStylePanelBase)(this)).u_ComHoleImageMultiMaskUI));
					goto case 10;
				case 6:
					{
						RectTransform rectTransform = ((Graphic)(((NewbieGuideStylePanelBase)(this)).u_ComHoleImageImage)).rectTransform;
						((RectTransform)(rectTransform)).anchorMin = (Vector2.zero);
						((RectTransform)(rectTransform)).anchorMax = (Vector2.one);
						((RectTransform)(rectTransform)).offsetMin = (Vector2.zero);
						((RectTransform)(rectTransform)).offsetMax = (Vector2.zero);
						((NewbieGuideHoleRaycastFilter)(((NewbieGuideStylePanelBase)(this)).u_ComHoleImageNewbieGuideHoleRaycastFilter)).Setup((Image)(((NewbieGuideStylePanelBase)(this)).u_ComHoleImageImage), (MultiMaskUI)(((NewbieGuideStylePanelBase)(this)).u_ComHoleImageMultiMaskUI));
						((NewbieGuideHoleRaycastFilter)(((NewbieGuideStylePanelBase)(this)).u_ComHoleImageNewbieGuideHoleRaycastFilter)).SetHoles((List<GuideHole>)(_data.Holes), (Transform)(((NewbieGuideStylePanel)(this)).Space), (NewbieGuideHoleRaycastFilter.HoleTargetResolver)(new NewbieGuideHoleRaycastFilter.HoleTargetResolver(ResolveHoleTargetRect)), (_data.MaskSoftness));
						((NewbieGuideStylePanelBase)(this)).u_ComHoleImageNewbieGuideHoleRaycastFilter.OnHoleFollowUpdated = OnHoleFollowUpdated;
						return;
					}
					IL_01da:
					num2 = num3;
					num = 9;
					break;
				}
			}
		}

		private Rect? ResolveHoleTargetRect(GuideHole hole)
		{
			int num = 1;
			Rect? rect = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (hole.SpecialTargetType == EGuideSpecialTargetType.None)
					{
						num = 2;
						continue;
					}
					goto IL_0022;
				default:
					rect = ((NewbieGuideStylePanel)(this)).ResolveHoleTargetRectCore((GuideHole)(hole));
					if (rect.HasValue)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					_targetRectCache[NewbieGuideStylePanel.TargetCacheKey((EGuideSpecialTargetType)((int)hole.SpecialTargetType), (string)(hole.SpecialTargetParam), (string)(hole.TargetPanelPath), (string)(hole.TargetKeys))] = rect;
					break;
				case 2:
					if (string.IsNullOrEmpty(hole.TargetKeys))
					{
						break;
					}
					goto IL_0022;
				case 0:
					{
						if (hole.FollowTarget)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0022:
					num = 4;
					continue;
				}
				break;
			}
			return rect;
		}

		private unsafe Rect? ResolveHoleTargetRectCore(GuideHole hole)
		{
			int num = 0;
			Rect value2 = default;
			Rect value = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return ((NewbieGuideStylePanel)(this)).GetTargetLocalRect((EGuideSpecialTargetType)((int)hole.SpecialTargetType), (string)(hole.SpecialTargetParam), (string)(hole.TargetPanelPath), (string)(hole.TargetKeys));
				default:
					if (hole.IncludeChildrenBounds)
					{
						num = 5;
						break;
					}
					goto IL_0072;
				case 5:
					if (((NewbieGuideStylePanel)(this)).TryResolveHoleChildrenBoundsRect((GuideHole)(hole), ((hole.FollowTarget ? ((byte)1) : ((byte)0))) != 0, out value2))
					{
						num = 4;
						break;
					}
					goto IL_0072;
				case 6:
					num = ((!((NewbieGuideStylePanel)(this)).TryResolveTargetLocalRect((EGuideSpecialTargetType)((int)hole.SpecialTargetType), (string)(hole.SpecialTargetParam), (string)(hole.TargetPanelPath), (string)(hole.TargetKeys), (((byte)(1))) != 0, out value)) ? 1 : 7);
					break;
				case 2:
					num = (hole.FollowTarget ? 6 : 3);
					break;
				case 1:
					return null;
				case 4:
					return value2;
				case 7:
					{
						return value;
					}
					IL_0072:
					num = 2;
					break;
				}
			}
		}

		private unsafe bool TryResolveHoleChildrenBoundsRect(GuideHole hole, bool live, out Rect localRect)
		{
			int num = 13;
			bool flag = default;
			Rect rect = default;
			string[] array = default;
			int num2 = default;
			RectTransform rectTransform = default;
			string text = default;
			Rect rect2 = default;
			Rect rect4 = default;
			RectTransform rectTransform2 = default;
			while (true)
			{
				Rect rect3;
				switch (num)
				{
				case 11:
					flag = (byte)(0) != 0;
					rect = default;
					array = hole.TargetKeys.Split((char)(44), (StringSplitOptions)(0));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0118;
				case 12:
					num2 += 1;
					goto IL_0118;
				case 3:
					rectTransform = NewbieGuideLocator.FindTargetRect((string)(hole.TargetPanelPath), (string)(text));
					num = ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null) ? 9 : 10);
					break;
				case 0:
					return (byte)(0) != 0;
				case 10:
					if (!NewbieGuideLocator.TryGetChildrenBoundsLocalRect((RectTransform)(rectTransform), (RectTransform)(((NewbieGuideStylePanel)(this)).Space), (Canvas)(((NewbieGuideStylePanel)(this)).SpaceCanvas), out rect2))
					{
						goto IL_0130;
					}
					if (!flag)
					{
						rect3 = rect2;
						goto IL_0329;
					}
					num = 15;
					break;
				case 6:
					num = ((!string.IsNullOrEmpty(hole.TargetKeys)) ? 11 : 0);
					break;
				case 9:
					return (byte)(0) != 0;
				case 15:
					rect3 = Rect.MinMaxRect((Mathf.Min((((Rect*)((nint)(&rect)))->xMin), (((Rect*)((nint)(&rect2)))->xMin))), (Mathf.Min((((Rect*)((nint)(&rect)))->yMin), (((Rect*)((nint)(&rect2)))->yMin))), (Mathf.Max((((Rect*)((nint)(&rect)))->xMax), (((Rect*)((nint)(&rect2)))->xMax))), (Mathf.Max((((Rect*)((nint)(&rect)))->yMax), (((Rect*)((nint)(&rect2)))->yMax))));
					goto IL_0329;
				case 7:
					text = array[num2].Trim();
					if (!string.IsNullOrEmpty(text))
					{
						num = 3;
						break;
					}
					goto IL_0130;
				case 8:
					num = ((num2 >= array.Length) ? 14 : 7);
					break;
				case 4:
					rect = rect4;
					flag = (byte)(1) != 0;
					goto IL_0130;
				case 1:
					num = (GuideSpecialTargetUtil.TryResolve((EGuideSpecialTargetType)((int)hole.SpecialTargetType), (string)(hole.SpecialTargetParam), ((live ? ((byte)1) : ((byte)0))) != 0, out rectTransform2) ? 5 : 2);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return NewbieGuideLocator.TryGetChildrenBoundsLocalRect((RectTransform)(rectTransform2), (RectTransform)(((NewbieGuideStylePanel)(this)).Space), (Canvas)(((NewbieGuideStylePanel)(this)).SpaceCanvas), out localRect);
				default:
					localRect = default;
					num = ((hole.SpecialTargetType != EGuideSpecialTargetType.None) ? 1 : 6);
					break;
				case 14:
					{
						localRect = rect;
						return flag;
					}
					IL_0118:
					num = 8;
					break;
					IL_0329:
					rect4 = rect3;
					num = 4;
					break;
					IL_0130:
					num = 12;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<RefreshItems>d__116))]
		private unsafe ETTask RefreshItems()
		{
			<RefreshItems>d__116 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshContinueButton()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 4:
					num3 = ((_data.CompleteMode == (EGuideCompleteMode)(0)) ? 1 : 0);
					goto IL_008e;
				case 3:
					num = ((_data == null) ? 0 : 4);
					continue;
				case 0:
					num3 = 0;
					goto IL_008e;
				case 2:
					{
						bool flag = (byte)num2 != 0;
						((GameObject)(((UnityEngine.Component)(((NewbieGuideStylePanelBase)(this)).u_ComClickRectTransform)).gameObject)).Active(((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_008e:
					num2 = num3;
					num = 2;
					continue;
				}
				if (!(UnityEngine.Object)(((NewbieGuideStylePanelBase)(this)).u_ComClickRectTransform) == (UnityEngine.Object)(null))
				{
					num = 3;
					continue;
				}
				return;
			}
		}

		private void ApplyClickDescPositionState()
		{
			((NewbieGuideStylePanelBase)(this)).ApplyStatePosition((NewbieGuideStylePanelBase.EPosition)((int)((NewbieGuideStylePanel)(this)).GetClickDescPositionState()));
		}

		private EPosition GetClickDescPositionState()
		{
			int num = 1;
			EGuideClickDescPosition clickDescPosition = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (EPosition)ExprUtility.Xor((-2097817526), (-2097817525));
				case 5:
					if (clickDescPosition != (EGuideClickDescPosition)2)
					{
						return (EPosition)2;
					}
					num = 3;
					break;
				case 0:
					if (_data.CompleteMode == EGuideCompleteMode.AnyClick)
					{
						num = 2;
						break;
					}
					goto IL_0040;
				default:
					if (_data != null)
					{
						num = 0;
						break;
					}
					goto IL_0040;
				case 2:
					clickDescPosition = _data.ClickDescPosition;
					num = ((clickDescPosition != (EGuideClickDescPosition)(1)) ? 5 : 4);
					break;
				case 3:
					{
						return (EPosition)ExprUtility.Multiply((-1691519837), (0));
					}
					IL_0040:
					return (EPosition)2;
				}
			}
		}

		private void BuildItemsView()
		{
			int num = 17;
			NewbieGuideStyleItem newbieGuideStyleItem = default;
			int num3 = default;
			Rect? rect5 = default;
			int num2 = default;
			Rect? rect7 = default;
			GuideCompositePresent guideCompositePresent = default;
			Rect? rect = default;
			Rect? rect4 = default;
			Rect? rect2 = default;
			NewbieGuideStyleItem newbieGuideStyleItem2 = default;
			int num4 = default;
			while (true)
			{
				Rect? rect3;
				switch (num)
				{
				case 5:
					if ((UnityEngine.Object)(newbieGuideStyleItem.OwnerGameObject) == (UnityEngine.Object)(null))
					{
						goto IL_02a1;
					}
					goto IL_034f;
				case 16:
					num = ((num3 < _data.Items.Count) ? 15 : 3);
					continue;
				case 12:
					rect5 = ((NewbieGuideStylePanel)(this)).CalcHolesBaseRect();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num3 = 0;
					goto IL_0395;
				case 10:
				{
					Rect? rect6 = rect7;
					((ETTask)(((NewbieGuideStyleItem)(newbieGuideStyleItem)).Refresh((GuideCompositePresent)(guideCompositePresent), (rect), (rect6)))).Coroutine();
					((NewbieGuideStylePanel)(this)).TryBindItemFollow((NewbieGuideStyleItem)(newbieGuideStyleItem), (GuideCompositePresent)(guideCompositePresent), (rect4));
					goto IL_03ad;
				}
				case 13:
					num2 += 1;
					rect4 = ((NewbieGuideStylePanel)(this)).ResolvePresentTargetRect((EGuidePresentTargetType)((int)guideCompositePresent.TargetType), (guideCompositePresent.TargetHoleIndex));
					rect2 = rect4 ?? rect5;
					num = 22;
					continue;
				case 1:
					num3 += 1;
					goto IL_0395;
				case 22:
					rect = rect2;
					rect3 = ((NewbieGuideStylePanel)(this)).ResolvePresentTargetRect((EGuidePresentTargetType)((int)guideCompositePresent.EndTargetType), (guideCompositePresent.EndTargetHoleIndex)) ?? rect;
					break;
				case 20:
					newbieGuideStyleItem2 = _items[num4];
					if (newbieGuideStyleItem2 != null)
					{
						num = 2;
						continue;
					}
					goto IL_02e7;
				case 18:
					num = ((num2 < _items.Count) ? 0 : 14);
					continue;
				case 2:
					if ((UnityEngine.Object)(newbieGuideStyleItem2.OwnerGameObject) != (UnityEngine.Object)(null))
					{
						num = 9;
						continue;
					}
					goto IL_02e7;
				case 7:
					newbieGuideStyleItem = YIUIFactory.Instantiate<NewbieGuideStyleItem>((RectTransform)(((NewbieGuideStylePanel)(this)).Space));
					if (newbieGuideStyleItem != null)
					{
						num = 6;
						continue;
					}
					goto IL_03ad;
				case 11:
					_items.Add(newbieGuideStyleItem);
					goto IL_034f;
				default:
					_itemFollows.Clear();
					if (_data != null)
					{
						num = 8;
						continue;
					}
					goto IL_0251;
				case 15:
					guideCompositePresent = _data.Items[num3];
					if (guideCompositePresent != null)
					{
						num = 18;
						continue;
					}
					goto IL_03ad;
				case 4:
					_items.RemoveAt(num4);
					num4 -= 1;
					goto IL_035b;
				case 21:
					if (num4 >= num2)
					{
						num = 20;
						continue;
					}
					return;
				case 6:
					_items[num2] = newbieGuideStyleItem;
					goto IL_034f;
				case 3:
					num4 = _items.Count - (1);
					goto IL_035b;
				case 9:
					UnityEngine.Object.Destroy((UnityEngine.Object)(newbieGuideStyleItem2.OwnerGameObject));
					goto IL_02e7;
				case 19:
					((NewbieGuideStylePanel)(this)).ClearItems();
					return;
				case 14:
					newbieGuideStyleItem = YIUIFactory.Instantiate<NewbieGuideStyleItem>((RectTransform)(((NewbieGuideStylePanel)(this)).Space));
					if (newbieGuideStyleItem != null)
					{
						num = 11;
						continue;
					}
					goto IL_03ad;
				case 8:
					if (((NewbieGuideStyleData)(_data)).HasItem)
					{
						num = 12;
						continue;
					}
					goto IL_0251;
				case 0:
					{
						newbieGuideStyleItem = _items[num2];
						if (newbieGuideStyleItem != null)
						{
							num = 5;
							continue;
						}
						goto IL_02a1;
					}
					IL_0395:
					num = 16;
					continue;
					IL_035b:
					num = 21;
					continue;
					IL_034f:
					num = 13;
					continue;
					IL_0251:
					num = 19;
					continue;
					IL_02a1:
					num = 7;
					continue;
					IL_03ad:
					num = 1;
					continue;
					IL_02e7:
					num = 4;
					continue;
				}
				rect7 = rect3;
				num = 10;
			}
		}

		private unsafe void TryBindItemFollow(NewbieGuideStyleItem item, GuideCompositePresent itemData, Rect? ownRect)
		{
			if (item == null || itemData == null)
			{
				return;
			}
			int num = 6;
			Rect? rect = default;
			Rect? rect3 = default;
			bool flag = default;
			NewbieGuideStyleData newbieGuideStyleData = default;
			object obj = default;
			while (true)
			{
				Rect? rect2;
				object obj2;
				switch (num)
				{
				case 7:
					rect = rect3;
					if (!rect.HasValue)
					{
						return;
					}
					num = 0;
					break;
				case 9:
					if (!((NewbieGuideStylePanel)(this)).HasFollowHole((GuideCompositePresent)(itemData), ((flag ? ((byte)1) : ((byte)0))) != 0))
					{
						return;
					}
					if (!flag)
					{
						num = 5;
						break;
					}
					rect2 = ownRect;
					goto IL_0156;
				case 1:
					obj2 = newbieGuideStyleData.Holes;
					goto IL_0148;
				case 5:
					rect2 = ((NewbieGuideStylePanel)(this)).CalcHolesBaseRect();
					goto IL_0156;
				case 8:
					flag = itemData.TargetType == (EGuidePresentTargetType)ExprUtility.Xor((-2097817526), (-2097817525));
					if (!flag)
					{
						num = 3;
						break;
					}
					goto IL_0063;
				default:
				{
					NewbieGuideStyleData data = _data;
					if (data == null)
					{
						newbieGuideStyleData = data;
						num = 2;
					}
					else
					{
						newbieGuideStyleData = data;
						num = 1;
					}
					break;
				}
				case 2:
					obj2 = null;
					goto IL_0148;
				case 4:
					if (obj == null)
					{
						return;
					}
					num = 8;
					break;
				case 3:
					if (ownRect.HasValue)
					{
						return;
					}
					goto IL_0063;
				case 0:
					{
						List<ItemFollowBinding> itemFollows = _itemFollows;
						ItemFollowBinding item2 = new ItemFollowBinding
						{
							Item = item,
							ByHole = flag,
							HoleIndex = itemData.TargetHoleIndex
						};
						Rect value = rect.Value;
						item2.BaseCenter = ((Rect*)((nint)(&value)))->center;
						itemFollows.Add(item2);
						return;
					}
					IL_0148:
					obj = obj2;
					num = 4;
					break;
					IL_0156:
					rect3 = rect2;
					num = 7;
					break;
					IL_0063:
					num = 9;
					break;
				}
			}
		}

		private bool HasFollowHole(GuideCompositePresent itemData, bool byHole)
		{
			int num = (byHole ? 4 : 1);
			int num2 = default;
			GuideHole current = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return _data.Holes[num2].FollowTarget;
				case 3:
					return (byte)(0) != 0;
				case 2:
					if (_data.Holes[num2] != null)
					{
						num = 5;
						break;
					}
					goto IL_002a;
				case 0:
					if (num2 < _data.Holes.Count)
					{
						num = 2;
						break;
					}
					goto IL_002a;
				default:
					num2 = itemData.TargetHoleIndex - (1);
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						break;
					}
					goto IL_002a;
				case 1:
					{
						List<GuideHole>.Enumerator enumerator = _data.Holes.GetEnumerator();
						try
						{
							while (true)
							{
								IL_015a:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 3:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0104;
										}
										num = 0;
										continue;
									case 2:
										return (byte)(1) != 0;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 1;
											continue;
										}
										break;
									case 1:
										if (current.FollowTarget)
										{
											num = 2;
											continue;
										}
										break;
									}
									goto IL_015a;
									continue;
									end_IL_0104:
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
							_ => (byte)(0) != 0, 
						};
					}
					IL_002a:
					num = 3;
					break;
				}
			}
		}

		private unsafe void OnHoleFollowUpdated()
		{
			int num = 7;
			ItemFollowBinding itemFollowBinding = default;
			Rect? rect2 = default;
			Rect? rect3 = default;
			int num2 = default;
			while (true)
			{
				Rect? rect;
				switch (num)
				{
				case 8:
					num = ((!itemFollowBinding.ByHole) ? 3 : 2);
					continue;
				case 9:
				{
					NewbieGuideStyleItem item = itemFollowBinding.Item;
					Rect value = rect2.Value;
					((NewbieGuideStyleItem)(item)).SetFollowDelta(((((Rect*)((nint)(&value)))->center) - (itemFollowBinding.BaseCenter)));
					goto IL_00b1;
				}
				case 2:
					rect = ((NewbieGuideStylePanel)(this)).ResolvePresentTargetRect((EGuidePresentTargetType)(1), (itemFollowBinding.HoleIndex));
					break;
				case 5:
					rect2 = rect3;
					if (rect2.HasValue)
					{
						num = 9;
						continue;
					}
					goto IL_00b1;
				default:
					num2 = 0;
					goto IL_00c9;
				case 4:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00c9;
				case 1:
					if (!(UnityEngine.Object)(itemFollowBinding.Item.OwnerGameObject) == (UnityEngine.Object)(null))
					{
						num = 8;
						continue;
					}
					goto IL_00b1;
				case 3:
					rect = ((NewbieGuideStylePanel)(this)).CalcHolesBaseRect();
					break;
				case 0:
					if (num2 < _itemFollows.Count)
					{
						num = 6;
						continue;
					}
					return;
				case 6:
					{
						itemFollowBinding = _itemFollows[num2];
						if (itemFollowBinding.Item != null)
						{
							num = 1;
							continue;
						}
						goto IL_00b1;
					}
					IL_00b1:
					num = 4;
					continue;
					IL_00c9:
					num = 0;
					continue;
				}
				rect3 = rect;
				num = 5;
			}
		}

		private unsafe Rect? CalcHolesBaseRect()
		{
			int num = 1;
			NewbieGuideStyleData newbieGuideStyleData = default;
			object obj2 = default;
			Rect? rect2 = default;
			GuideHole current = default;
			Rect rect3 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					return null;
				case 4:
					obj = null;
					goto IL_0083;
				default:
				{
					NewbieGuideStyleData data = _data;
					if (data == null)
					{
						newbieGuideStyleData = data;
						num = 4;
					}
					else
					{
						newbieGuideStyleData = data;
						num = 2;
					}
					break;
				}
				case 2:
					obj = newbieGuideStyleData.Holes;
					goto IL_0083;
				case 3:
					num = ((obj2 != null) ? 5 : 0);
					break;
				case 5:
					{
						bool flag = (byte)(0) != 0;
						Rect value = default;
						List<GuideHole>.Enumerator enumerator = _data.Holes.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0152:
								num = 2;
								while (true)
								{
									Rect rect;
									switch (num)
									{
									case 1:
										rect2 = ((NewbieGuideStylePanel)(this)).GetTargetLocalRect((EGuideSpecialTargetType)((int)current.SpecialTargetType), (string)(current.SpecialTargetParam), (string)(current.TargetPanelPath), (string)(current.TargetKeys));
										if (rect2.HasValue)
										{
											num = (flag ? 0 : 4);
											continue;
										}
										break;
									case 3:
										value = rect3;
										flag = (byte)(1) != 0;
										break;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 1;
											continue;
										}
										break;
									case 0:
									{
										float num2 = ((Rect*)((nint)(&value)))->xMin;
										Rect value2 = rect2.Value;
										float num3 = Mathf.Min((num2), (((Rect*)((nint)(&value2)))->xMin));
										float num4 = ((Rect*)((nint)(&value)))->yMin;
										value2 = rect2.Value;
										float num5 = Mathf.Min((num4), (((Rect*)((nint)(&value2)))->yMin));
										float num6 = ((Rect*)((nint)(&value)))->xMax;
										value2 = rect2.Value;
										float num7 = Mathf.Max((num6), (((Rect*)((nint)(&value2)))->xMax));
										float num8 = ((Rect*)((nint)(&value)))->yMax;
										value2 = rect2.Value;
										rect = Rect.MinMaxRect((num3), (num5), (num7), (Mathf.Max((num8), (((Rect*)((nint)(&value2)))->yMax))));
										goto IL_0246;
									}
									case 2:
										if (enumerator.MoveNext())
										{
											num = 5;
											continue;
										}
										goto end_IL_00c2;
									case 4:
										{
											rect = rect2.Value;
											goto IL_0246;
										}
										IL_0246:
										rect3 = rect;
										num = 3;
										continue;
									}
									goto IL_0152;
									continue;
									end_IL_00c2:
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
						return ((!flag) ? 1 : 0) switch
						{
							0 => (Rect?)value, 
							_ => null, 
						};
					}
					IL_0083:
					obj2 = obj;
					num = 3;
					break;
				}
			}
		}

		public void PreviewRefresh(NewbieGuideStyleData data)
		{
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 5:
					((GameObject)(((UnityEngine.Component)(((NewbieGuideStylePanelBase)(this)).u_ComDelayClickRectTransform)).gameObject)).Active((((byte)(0))) != 0);
					goto IL_00a1;
				case 2:
					((GameObject)(((UnityEngine.Component)(((NewbieGuideStylePanelBase)(this)).u_ComClickRectTransform)).gameObject)).Active((((byte)(0))) != 0);
					goto IL_00ac;
				case 0:
					num = ((_data == null) ? 4 : 1);
					break;
				default:
					((NewbieGuideStylePanel)(this)).CancelStepAnimations();
					((NewbieGuideStylePanel)(this)).StopCompleteLogic();
					_isPreview = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					_data = data;
					_skipNextStepShow = (byte)(0) != 0;
					_previewRefreshGen = ExprUtility.Add((_previewRefreshGen), (ExprUtility.Xor((-2097817526), (-2097817525))));
					GuideSpecialTargetUtil.ClearTargetCache();
					if ((UnityEngine.Object)(((NewbieGuideStylePanelBase)(this)).u_ComClickRectTransform) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_00ac;
				case 7:
					((GameObject)(((UnityEngine.Component)(((NewbieGuideStylePanelBase)(this)).u_ComHoleImageImage)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 3:
					if ((UnityEngine.Object)(((NewbieGuideStylePanelBase)(this)).u_ComDelayClickRectTransform) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_00a1;
				case 4:
					((NewbieGuideStylePanel)(this)).ClearItems();
					((NewbieGuideStylePanel)(this)).ClearPreviewHighlight();
					if ((UnityEngine.Object)(((NewbieGuideStylePanelBase)(this)).u_ComHoleImageImage) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					return;
				case 1:
					{
						((ETTask)(((NewbieGuideStylePanel)(this)).PreviewRefreshAsync((NewbieGuideStyleData)(data), (_previewRefreshGen)))).Coroutine();
						return;
					}
					IL_00a1:
					num = 0;
					break;
					IL_00ac:
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PreviewRefreshAsync>d__126))]
		private unsafe ETTask PreviewRefreshAsync(NewbieGuideStyleData data, int gen)
		{
			<PreviewRefreshAsync>d__126 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.gen = gen;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ClearItems()
		{
			int num = 3;
			NewbieGuideStyleItem newbieGuideStyleItem = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					UnityEngine.Object.Destroy((UnityEngine.Object)(newbieGuideStyleItem.OwnerGameObject));
					goto IL_007a;
				default:
					_itemFollows.Clear();
					num2 = 0;
					goto IL_0082;
				case 0:
					if ((UnityEngine.Object)(newbieGuideStyleItem.OwnerGameObject) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_007a;
				case 5:
					num2 += 1;
					goto IL_0082;
				case 4:
					num = ((num2 < _items.Count) ? 1 : 2);
					break;
				case 1:
					newbieGuideStyleItem = _items[num2];
					if (newbieGuideStyleItem != null)
					{
						num = 0;
						break;
					}
					goto IL_007a;
				case 2:
					{
						_items.Clear();
						return;
					}
					IL_0082:
					num = 4;
					break;
					IL_007a:
					num = 5;
					break;
				}
			}
		}

		public void SetPreviewHighlight(string panelName, string relPath)
		{
			int num = 7;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					((NewbieGuideStylePanel)(this)).ClearPreviewHighlight();
					return;
				default:
					if (_isPreview)
					{
						num = 0;
						break;
					}
					goto IL_008b;
				case 3:
					if ((UnityEngine.Object)(_previewHighlightGo) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0046;
				case 4:
					rectTransform = NewbieGuideLocator.FindTargetRect((string)(panelName), (string)(relPath));
					num = ((!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null)) ? 3 : 5);
					break;
				case 0:
					if (!string.IsNullOrEmpty(panelName))
					{
						num = 1;
						break;
					}
					goto IL_008b;
				case 1:
					if (!string.IsNullOrEmpty(relPath))
					{
						num = 4;
						break;
					}
					goto IL_008b;
				case 2:
				{
					System.Type[] array = new System.Type[2];
					array[ExprUtility.Multiply((-1691519837), (0))] = typeof(RectTransform);
					array[1] = typeof(Image);
					_previewHighlightGo = new GameObject("PreviewHighlight", array);
					RectTransform rectTransform2 = (RectTransform)((GameObject)(_previewHighlightGo)).transform;
					((Transform)(rectTransform2)).SetParent((Transform)(((NewbieGuideStylePanel)(this)).Space), (((byte)(0))) != 0);
					((RectTransform)(rectTransform2)).anchorMin = (Vector2.zero);
					((RectTransform)(rectTransform2)).anchorMax = (Vector2.zero);
					((RectTransform)(rectTransform2)).anchoredPosition = (Vector2.zero);
					Image image = ((GameObject)(_previewHighlightGo)).GetComponent<Image>();
					((Image)(image)).sprite = (Sprite)(null);
					((Graphic)(image)).color = (PreviewHighlightColor);
					((Graphic)(image)).raycastTarget = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					((GameObject)(_previewHighlightGo)).AddComponent<NewbieGuideStylePanel.PreviewHighlightFollower>().Space = ((NewbieGuideStylePanel)(this)).Space;
					goto IL_0046;
				}
				case 5:
					((NewbieGuideStylePanel)(this)).ClearPreviewHighlight();
					return;
				case 6:
					{
						((GameObject)(_previewHighlightGo)).GetComponent<NewbieGuideStylePanel.PreviewHighlightFollower>().Target = rectTransform;
						((GameObject)(_previewHighlightGo)).SetActive((((byte)(1))) != 0);
						return;
					}
					IL_008b:
					num = 8;
					break;
					IL_0046:
					num = 6;
					break;
				}
			}
		}

		private void ClearPreviewHighlight()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(_previewHighlightGo) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					UnityEngine.Object.Destroy((UnityEngine.Object)(_previewHighlightGo));
					_previewHighlightGo = null;
					return;
				}
				num = 1;
			}
		}
	}
}
