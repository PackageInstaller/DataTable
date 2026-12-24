namespace VGame.Function.NewbieGuide
{
	[DelayedNotificationHandler]
	[FriendOf(typeof(DelayedNotificationComponent))]
	public class GuideNotificationHandler : DelayedNotificationHandler<GuideNotificationData>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass13_0
		{
			public bool success;

			public ETTask finish;

			internal void <RunGuideFlowAsync>b__0(int id, bool execSuccess)
			{
				success = execSuccess;
				((ETTask)(finish)).SetResult();
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass14_0
		{
			public EGuideConditionResult result;

			public ETTask tcs;

			internal void <EvaluateConditionAsync>b__0(EGuideConditionResult r)
			{
				result = r;
				((ETTask)(tcs)).SetResult();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EvaluateConditionAsync>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<EGuideConditionResult> <>t__builder;

			public GuideConditionGraphRunner runner;

			public int guideId;

			private <>c__DisplayClass14_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				EGuideConditionResult eGuideConditionResult;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							<>8__1 = new <>c__DisplayClass14_0();
							<>8__1.tcs = ETTask.Create((((byte)(0))) != 0);
							<>8__1.result = (EGuideConditionResult)(0);
							((GuideConditionGraphRunner)(runner)).Evaluate((guideId), (Action<EGuideConditionResult>)((Action<EGuideConditionResult>)((EGuideConditionResult r) =>
							{
								<>8__1.result = r;
								((ETTask)(<>8__1.tcs)).SetResult();
							})));
							eTTask = ((ETTask)(<>8__1.tcs)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0046;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<EGuideConditionResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0046;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								eGuideConditionResult = <>8__1.result;
								break;
							}
							IL_0046:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder<EGuideConditionResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				((ETAsyncTaskMethodBuilder<EGuideConditionResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((EGuideConditionResult)((int)eGuideConditionResult));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<EGuideConditionResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Handle>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GuideNotificationData data;

			public DelayedNotificationComponent comp;

			public GuideNotificationHandler <>4__this;

			private bool <flowExecuted>5__2;

			private bool <isUIOpenTrigger>5__3;

			private GuideTriggerScheduler <scheduler>5__4;

			private int <resetVersion>5__5;

			private List<GuideIndexEntry> <candidates>5__6;

			private NewbieGuideComponent <guideComp>5__7;

			private bool <anyUnknown>5__8;

			private object <>u__1;

			private int <i>5__9;

			private int <guideId>5__10;

			private bool <canReplay>5__11;

			private bool <needReplay>5__12;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GuideNotificationHandler guideNotificationHandler = <>4__this;
				try
				{
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 1:
							<flowExecuted>5__2 = (byte)(0) != 0;
							<isUIOpenTrigger>5__3 = data.TriggerType == (EGuideTriggerType)2;
							if (<isUIOpenTrigger>5__3)
							{
								num2 = 2;
								continue;
							}
							break;
						default:
							if ((uint)num > (uint)3)
							{
								num2 = 1;
								continue;
							}
							break;
						case 2:
							GuideReplayTracker.BeginInflight((string)(data.TriggerArgs.PanelOrViewName));
							break;
						}
						break;
					}
					try
					{
						switch (num)
						{
						case 0:
							break;
						default:
							goto IL_058b;
						case 1:
							goto IL_06d9;
						case 2:
						case 3:
							goto IL_07a7;
						}
						num2 = 19;
						goto IL_00cb;
						IL_07a7:
						ETTask eTTask = default;
						try
						{
							num2 = 5;
							while (true)
							{
								switch (num2)
								{
								case 0:
									num2 = ((num != 3) ? 8 : 9);
									continue;
								case 8:
									if (<guideComp>5__7 != null)
									{
										num2 = 10;
										continue;
									}
									goto IL_08fa;
								case 9:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0967;
								case 4:
									num = (<>1__state = 3);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 2:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_080f;
								case 6:
									eTTask = ((ETTask)(GuideNotificationHandler.RunGuideFlowAsync((GuideTriggerScheduler)(<scheduler>5__4), (<guideId>5__10), (TriggerContext)(data.Ctx), (System.Action)(new System.Action(EndGuideLayerBlock))))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 4;
										continue;
									}
									goto IL_0967;
								case 7:
									((ETTask)(eTTask)).GetResult();
									goto IL_08fa;
								default:
									num2 = ((num == 2) ? 2 : 0);
									continue;
								case 10:
									eTTask = ((ETTask)(((NewbieGuideComponent)(<guideComp>5__7)).PreloadFlowGraphResourcesAsync((<guideId>5__10)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 3;
										continue;
									}
									goto IL_080f;
								case 3:
									num = (<>1__state = 2);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 1:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_0967:
									num2 = 1;
									continue;
									IL_08fa:
									num2 = 6;
									continue;
									IL_080f:
									num2 = 7;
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
								if (num < 0)
								{
									GuideNotificationHandler.EndGuideLayerBlock();
								}
								break;
							}
						}
						num2 = 1;
						goto IL_09fc;
						IL_06d9:
						num2 = 18;
						goto IL_00cb;
						IL_058b:
						num2 = 30;
						goto IL_00cb;
						IL_00cb:
						ETTask<EGuideConditionResult> eTTask2 = default;
						ref <Handle>d__0 reference6 = default;
						Scene scene = default;
						object obj3 = default;
						int num8 = default;
						int num7 = default;
						ref <Handle>d__0 reference2 = default;
						ref <Handle>d__0 reference3 = default;
						object obj4 = default;
						object obj2 = default;
						int num5 = default;
						List<GuideIndexEntry> list = default;
						int num9 = default;
						ref <Handle>d__0 reference4 = default;
						GuideIndexEntry guideIndexEntry = default;
						while (true)
						{
							ref <Handle>d__0 reference5;
							object obj5;
							ref <Handle>d__0 reference;
							int num3;
							object obj;
							int num4;
							int num6;
							switch (num2)
							{
							case 3:
								break;
							default:
								goto IL_019a;
							case 5:
								((ETTask)(eTTask)).GetResult();
								goto IL_0154;
							case 0:
								goto IL_01d9;
							case 17:
								eTTask = ((ETTask)(((NewbieGuideComponent)(<guideComp>5__7)).PreloadConditionGraphResourcesAsync((List<GuideIndexEntry>)(<candidates>5__6)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_0261;
							case 25:
								goto IL_0246;
							case 7:
								if (<candidates>5__6.Count != 0)
								{
									num2 = 25;
									continue;
								}
								goto end_IL_00bf;
							case 9:
								goto IL_029a;
							case 31:
								if (((GuideTriggerScheduler)(<scheduler>5__4)).ResetVersion == <resetVersion>5__5)
								{
									num2 = 22;
									continue;
								}
								goto end_IL_00bf;
							case 15:
								goto IL_02dd;
							case 14:
								goto IL_02fe;
							case 8:
								eTTask2 = ((ETTask<EGuideConditionResult>)(GuideNotificationHandler.EvaluateConditionAsync((GuideConditionGraphRunner)(((GuideTriggerScheduler)(<scheduler>5__4)).ConditionRunner), (<guideId>5__10)))).GetAwaiter();
								if (!((ETTask<EGuideConditionResult>)(eTTask2)).IsCompleted)
								{
									num2 = 24;
									continue;
								}
								goto IL_016c;
							case 22:
								goto end_IL_00cb;
							case 13:
								goto IL_0393;
							case 29:
								reference5 = ref reference6;
								obj5 = ((Entity)(scene)).GetComponent<NewbieGuideComponent>();
								goto IL_076a;
							case 19:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0261;
							case 12:
								reference5 = ref reference6;
								obj5 = null;
								goto IL_076a;
							case 21:
								Log.Info((string)(ZString.Format((string)(obj3), (num8), (num7), (ENotificationScopeType)((int)comp.CurrentScope))));
								GuideNotificationHandler.BeginGuideLayerBlock();
								<scheduler>5__4 = GuideTriggerService.Scheduler;
								<resetVersion>5__5 = ((GuideTriggerScheduler)(<scheduler>5__4)).ResetVersion;
								<candidates>5__6 = data.Candidates;
								if (<candidates>5__6 != null)
								{
									num2 = 7;
									continue;
								}
								goto end_IL_00bf;
							case 27:
								goto IL_0483;
							case 20:
								goto IL_04b9;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 24:
								num = (<>1__state = 1);
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<EGuideConditionResult>*)((UIntPtr)(&eTTask2)), ref this);
								return;
							case 4:
								reference = ref reference2;
								num3 = 0;
								goto IL_0796;
							case 16:
								reference3.<guideComp>5__7 = (NewbieGuideComponent)obj4;
								if (<guideComp>5__7 != null)
								{
									num2 = 17;
									continue;
								}
								goto IL_0154;
							case 10:
								obj = obj2;
								num4 = num5;
								num6 = 0;
								goto IL_0738;
							case 18:
								eTTask2 = (ETTask<EGuideConditionResult>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_016c;
							case 1:
								goto IL_05f9;
							case 11:
								obj = obj2;
								num4 = num5;
								num6 = list.Count;
								goto IL_0738;
							case 6:
								if (!((GuideFlowRunner)(((GuideTriggerScheduler)(<scheduler>5__4)).FlowRunner)).IsRunning)
								{
									num2 = 1;
									continue;
								}
								goto end_IL_00bf;
							case 23:
								goto IL_0647;
							case 28:
								Log.Warning((string)(ZString.Format((string)("[新手引导] 触发界面已不存活或未激活，按失败处理 guideId:{0} panel:{1}"), (<guideId>5__10), (string)(data.TriggerArgs.PanelOrViewName))));
								GuideNotificationHandler.CallFinishedCallback((TriggerContext)(data.Ctx), (((byte)(0))) != 0);
								goto end_IL_00bf;
							case 26:
								{
									reference = ref reference2;
									num3 = (GuideTriggerScheduler.CanReplayOnGuideNotify((<guideId>5__10)) ? 1 : 0);
									goto IL_0796;
								}
								IL_0738:
								num7 = num6;
								num8 = num4;
								obj3 = obj;
								num2 = 21;
								continue;
								IL_0796:
								num9 = num3;
								reference4 = ref reference;
								num2 = 23;
								continue;
								IL_076a:
								obj4 = obj5;
								reference3 = ref reference5;
								num2 = 16;
								continue;
								IL_0154:
								num2 = 31;
								continue;
								IL_016c:
								num2 = 0;
								continue;
								IL_0261:
								num2 = 5;
								continue;
							}
							<anyUnknown>5__8 = (byte)(1) != 0;
							goto IL_0a7d;
							IL_0647:
							reference4.<canReplay>5__11 = (byte)num9 != 0;
							if (((GuideTriggerScheduler)(<scheduler>5__4)).IsGuideCompleted((<guideId>5__10)))
							{
								num2 = 13;
								continue;
							}
							goto IL_0282;
							IL_029a:
							guideIndexEntry = <candidates>5__6[<i>5__9];
							if (guideIndexEntry != null)
							{
								num2 = 27;
								continue;
							}
							goto IL_0a7d;
							IL_05f9:
							num2 = (GuideNotificationHandler.IsTriggerPanelAlive((GuideNotificationData)(data)) ? 20 : 28);
							continue;
							IL_019a:
							int guideId = data.GuideId;
							List<GuideIndexEntry> candidates = data.Candidates;
							if (candidates == null)
							{
								list = candidates;
								num5 = guideId;
								obj2 = "[新手引导][调试] 通知派发进入 handler guideId:{0} 候选数:{1} 作用域:{2}";
								num2 = 10;
							}
							else
							{
								list = candidates;
								num5 = guideId;
								obj2 = "[新手引导][调试] 通知派发进入 handler guideId:{0} 候选数:{1} 作用域:{2}";
								num2 = 11;
							}
							continue;
							IL_0246:
							Scene scene2 = SceneUtil.FirstClientScene();
							if (scene2 == null)
							{
								scene = scene2;
								reference6 = ref this;
								num2 = 12;
							}
							else
							{
								scene = scene2;
								reference6 = ref this;
								num2 = 29;
							}
							continue;
							IL_0483:
							<guideId>5__10 = guideIndexEntry.GuideId;
							if (data.TriggerType == (EGuideTriggerType)ExprUtility.Add((2018297415), (-2018297411)))
							{
								reference2 = ref this;
								num2 = 26;
							}
							else
							{
								reference2 = ref this;
								num2 = 4;
							}
							continue;
							IL_0a7d:
							num2 = 3;
							goto IL_09fc;
							IL_06e5:
							num2 = 6;
							continue;
							IL_0393:
							if (<canReplay>5__11)
							{
								goto IL_0282;
							}
							goto IL_0a7d;
							IL_0282:
							num2 = 8;
							continue;
							IL_02fe:
							if (((GuideTriggerScheduler)(<scheduler>5__4)).IsGuideCompleted((<guideId>5__10)))
							{
								num2 = 15;
								continue;
							}
							goto IL_06e5;
							IL_01d9:
							EGuideConditionResult eGuideConditionResult = ((ETTask<EGuideConditionResult>)(eTTask2)).GetResult();
							if (eGuideConditionResult != (EGuideConditionResult)(1))
							{
								if (eGuideConditionResult == EGuideConditionResult.Unknown)
								{
									num2 = 3;
									continue;
								}
								goto IL_0a7d;
							}
							num2 = 14;
							continue;
							IL_02dd:
							if (<canReplay>5__11)
							{
								goto IL_06e5;
							}
							goto IL_0a7d;
							continue;
							end_IL_00cb:
							break;
						}
						<anyUnknown>5__8 = (byte)(0) != 0;
						<i>5__9 = 0;
						goto IL_0abe;
						IL_04b9:
						<flowExecuted>5__2 = (byte)(1) != 0;
						<needReplay>5__12 = GuideNotificationHandler.RecordReplayGuide((GuideNotificationData)(data), (<guideId>5__10));
						goto IL_07a7;
						IL_0abe:
						num2 = 6;
						goto IL_09fc;
						IL_06c1:
						num2 = 9;
						goto IL_00cb;
						IL_09fc:
						while (true)
						{
							switch (num2)
							{
							case 0:
								GuideNotificationHandler.EndGuideLayerBlock();
								if (!<anyUnknown>5__8)
								{
									num2 = 2;
									continue;
								}
								goto IL_0ad4;
							case 5:
								GuideNotificationHandler.TryReplayUIOpenTrigger((GuideNotificationData)(data));
								goto end_IL_00bf;
							case 3:
								break;
							case 6:
								goto IL_0aa6;
							default:
								if (<needReplay>5__12)
								{
									num2 = 5;
									continue;
								}
								goto end_IL_00bf;
							case 2:
								GuideNotificationHandler.ForceCallCompleted((TriggerContext)(data.Ctx), (data.GuideId), (string)("所有候选引导条件拒绝(不执行)"));
								goto IL_0ad4;
							case 4:
								{
									<scheduler>5__4 = null;
									<candidates>5__6 = null;
									<guideComp>5__7 = null;
									goto end_IL_00bf;
								}
								IL_0ad4:
								num2 = 4;
								continue;
							}
							break;
							IL_0aa6:
							if (<i>5__9 >= <candidates>5__6.Count)
							{
								num2 = 0;
								continue;
							}
							goto IL_06c1;
						}
						int num10 = <i>5__9;
						<i>5__9 = num10 + ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0abe;
						end_IL_00bf:;
					}
					finally
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 5:
								GuideNotificationHandler.EndGuideLayerBlock();
								if (<flowExecuted>5__2)
								{
									num2 = 6;
									break;
								}
								goto IL_0b84;
							case 6:
								if (data.TriggerType != (EGuideTriggerType)2)
								{
									goto IL_0b84;
								}
								goto IL_0c1e;
							case 0:
								((DelayedNotificationHandler<GuideNotificationData>)(guideNotificationHandler)).Continue();
								goto end_IL_0b34;
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 5;
									break;
								}
								goto end_IL_0b34;
							case 2:
								GuideReplayTracker.Clear((string)(data.TriggerArgs.PanelOrViewName));
								goto IL_0c1e;
							case 3:
								GuideReplayTracker.EndInflight((string)(data.TriggerArgs.PanelOrViewName));
								goto IL_0bf6;
							case 4:
								{
									if (<isUIOpenTrigger>5__3)
									{
										num2 = 3;
										break;
									}
									goto IL_0bf6;
								}
								IL_0bf6:
								num2 = 0;
								break;
								IL_0b84:
								num2 = 2;
								break;
								IL_0c1e:
								num2 = 4;
								break;
							}
							continue;
							end_IL_0b34:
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
		private struct <RunGuideFlowAsync>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GuideTriggerScheduler scheduler;

			public int guideId;

			public System.Action onWillStart;

			private <>c__DisplayClass13_0 <>8__1;

			public TriggerContext ctx;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 2 : 4);
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					FunctionUnlockComponent functionUnlockComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							((GuideTriggerScheduler)(scheduler)).MarkLocalCompleted((guideId));
							break;
						case 6:
							Log.Warning((string)(ZString.Format((string)("[新手引导] 引导执行失败 guideId:{0}，不按完成上报，不触发 GuideFinished"), (guideId))));
							GuideNotificationHandler.CallFinishedCallback((TriggerContext)(ctx), ((<>8__1.success ? ((byte)1) : ((byte)0))) != 0);
							goto end_IL_0030;
						case 5:
							((ETTask)(eTTask)).GetResult();
							num2 = (<>8__1.success ? 1 : 6);
							continue;
						default:
							if (num != (1))
							{
								num2 = 3;
								continue;
							}
							break;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_015e;
						case 3:
							{
								<>8__1 = new <>c__DisplayClass13_0();
								<>8__1.finish = ETTask.Create((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								<>8__1.success = (byte)(0) != 0;
								((GuideFlowRunner)(((GuideTriggerScheduler)(scheduler)).FlowRunner)).Run((guideId), (Action<int, bool>)((Action<int, bool>)((int id, bool execSuccess) =>
								{
									<>8__1.success = execSuccess;
									((ETTask)(<>8__1.finish)).SetResult();
								})), (System.Action)(onWillStart));
								eTTask = ((ETTask)(<>8__1.finish)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_015e;
							}
							IL_015e:
							num2 = 5;
							continue;
						}
						try
						{
							switch (0)
							{
							default:
							{
								if (num != ExprUtility.Xor((-2097817526), (-2097817525)))
								{
									GuideNotificationHandler.BeginReportWaitLayerBlock();
								}
								bool flag;
								try
								{
									num2 = 1;
									while (true)
									{
										switch (num2)
										{
										default:
											num2 = ((num == (1)) ? 3 : 0);
											continue;
										case 0:
											eTTask2 = ((ETTask<bool>)(GuideTriggerScheduler.SaveFirstLockStoryModeFlag((guideId), (1), (((byte)(1))) != 0))).GetAwaiter();
											if (!((ETTask<bool>)(eTTask2)).IsCompleted)
											{
												num2 = 2;
												continue;
											}
											goto IL_0314;
										case 3:
											eTTask2 = (ETTask<bool>)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_0314;
										case 2:
											num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
											<>u__1 = eTTask2;
											((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
											return;
										case 4:
											{
												flag = ((ETTask<bool>)(eTTask2)).GetResult();
												break;
											}
											IL_0314:
											num2 = 4;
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
										if (num < 0)
										{
											GuideNotificationHandler.EndReportWaitLayerBlock();
										}
										break;
									}
								}
								if (!flag)
								{
									break;
								}
								num2 = 1;
								while (true)
								{
									switch (num2)
									{
									default:
									{
										((GuideTriggerScheduler)(scheduler)).ClearLocalCompleted((guideId));
										((EventDispatcherComponent)(((Entity)(SceneUtil.FirstClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_NewbieGuideFinished
										{
											GuideId = guideId
										}));
										EventSystem eventSystem = Singleton<EventSystem>.Instance;
										Scene scene = SceneUtil.FirstClientScene();
										Evt_NewbieGuideTrigger evt_NewbieGuideTrigger = new Evt_NewbieGuideTrigger
										{
											Type = (EGuideTriggerType)3,
											Args = GuideTriggerArgs.ForGuideFinished((guideId))
										};
										TraceRt.ViewEnter((ExprUtility.Add((-1826657962), (-2078108233))));
										((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_NewbieGuideTrigger));
										TraceRt.ViewExit();
										FunctionUnlockComponent functionUnlockComponent2 = ((Entity)(SceneUtil.FirstClientScene())).FunctionUnlockComp();
										if (functionUnlockComponent2 == null)
										{
											functionUnlockComponent = functionUnlockComponent2;
											num2 = 2;
										}
										else
										{
											functionUnlockComponent = functionUnlockComponent2;
											num2 = 0;
										}
										continue;
									}
									case 0:
										((ETTask)(((FunctionUnlockComponent)(functionUnlockComponent)).RefreshFromServerAsync())).Coroutine();
										break;
									case 2:
										break;
									}
									break;
								}
								break;
							}
							}
						}
						finally
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								case 1:
									GuideNotificationHandler.CallFinishedCallback((TriggerContext)(ctx), ((<>8__1.success ? ((byte)1) : ((byte)0))) != 0);
									break;
								default:
									if (num < 0)
									{
										num2 = 1;
										continue;
									}
									break;
								}
								break;
							}
						}
						break;
						continue;
						end_IL_0030:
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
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
		private struct <WatchGuideLayerBlockTimeoutAsync>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int code;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 2 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d8;
						case 3:
							((ETTask)(eTTask)).GetResult();
							if (_guideLayerBlockCode != code)
							{
								break;
							}
							num2 = 1;
							continue;
						default:
							eTTask = ((ETTask)(((TimerComponent)(Singleton<TimerComponent>.Instance)).WaitAsync((1500), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00d8;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								Log.Warning((string)(ZString.Format((string)("[引导拦截][流程图加载] 超时{0}秒未解除，强制放开(流程图加载异常偏慢) {1}"), (-1719887780), (string)(GuideTimeStamp.Stamp()))));
								GuideNotificationHandler.EndGuideLayerBlock();
								break;
							}
							IL_00d8:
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

		private const float GuideLayerBlockTimeoutSec = 1.5f;

		private static int _guideLayerBlockCode;

		private static int _reportWaitLayerBlockCode;

		[AsyncStateMachine(typeof(<Handle>d__0))]
		protected unsafe override ETTask Handle(DelayedNotificationComponent comp, GuideNotificationData data)
		{
			<Handle>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.comp = comp;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideNotificationHandler.<Handle>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void BeginGuideLayerBlock()
		{
			if (_guideLayerBlockCode != 0)
			{
				return;
			}
			int num = 1;
			int guideLayerBlockCode = default;
			Func<int> func = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 3:
					_guideLayerBlockCode = guideLayerBlockCode;
					if (_guideLayerBlockCode == 0)
					{
						return;
					}
					num = 0;
					continue;
				case 4:
					num2 = func();
					goto IL_0081;
				case 2:
					num2 = 0;
					goto IL_0081;
				case 0:
					{
						((ETTask)(GuideNotificationHandler.WatchGuideLayerBlockTimeoutAsync((_guideLayerBlockCode)))).Coroutine();
						return;
					}
					IL_0081:
					guideLayerBlockCode = num2;
					num = 3;
					continue;
				}
				Func<int> begin = NewbieGuideLayerBlockBridge.Begin;
				if (begin == null)
				{
					func = begin;
					num = 2;
				}
				else
				{
					func = begin;
					num = 4;
				}
			}
		}

		private static void EndGuideLayerBlock()
		{
			if (_guideLayerBlockCode == 0)
			{
				return;
			}
			int num = 2;
			Action<int> action = default;
			int guideLayerBlockCode = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					action(guideLayerBlockCode);
					return;
				}
				guideLayerBlockCode = _guideLayerBlockCode;
				_guideLayerBlockCode = 0;
				Action<int> end = NewbieGuideLayerBlockBridge.End;
				if (end == null)
				{
					action = end;
					num = 1;
				}
				else
				{
					action = end;
					num = 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<WatchGuideLayerBlockTimeoutAsync>d__5))]
		private unsafe static ETTask WatchGuideLayerBlockTimeoutAsync(int code)
		{
			<WatchGuideLayerBlockTimeoutAsync>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.code = code;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideNotificationHandler.<WatchGuideLayerBlockTimeoutAsync>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void BeginReportWaitLayerBlock()
		{
			if (_reportWaitLayerBlockCode != 0)
			{
				return;
			}
			int num = 3;
			Func<int> func = default;
			int reportWaitLayerBlockCode = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 2:
					num2 = func();
					goto IL_0065;
				case 0:
					num2 = 0;
					goto IL_0065;
				case 1:
					{
						_reportWaitLayerBlockCode = reportWaitLayerBlockCode;
						return;
					}
					IL_0065:
					reportWaitLayerBlockCode = num2;
					num = 1;
					continue;
				}
				Func<int> begin = NewbieGuideLayerBlockBridge.Begin;
				if (begin == null)
				{
					func = begin;
					num = 0;
				}
				else
				{
					func = begin;
					num = 2;
				}
			}
		}

		private static void EndReportWaitLayerBlock()
		{
			if (_reportWaitLayerBlockCode == 0)
			{
				return;
			}
			int num = 2;
			Action<int> action = default;
			int reportWaitLayerBlockCode = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					action(reportWaitLayerBlockCode);
					return;
				}
				reportWaitLayerBlockCode = _reportWaitLayerBlockCode;
				_reportWaitLayerBlockCode = 0;
				Action<int> end = NewbieGuideLayerBlockBridge.End;
				if (end == null)
				{
					action = end;
					num = 0;
				}
				else
				{
					action = end;
					num = 1;
				}
			}
		}

		private static bool IsTriggerPanelAlive(GuideNotificationData data)
		{
			int num = 0;
			Func<bool> triggerAliveChecker = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					triggerAliveChecker = data.TriggerAliveChecker;
					num = ((triggerAliveChecker == null) ? 3 : 2);
					break;
				case 1:
					return (byte)(1) != 0;
				case 2:
					return triggerAliveChecker();
				default:
					num = ((data.TriggerType == (EGuideTriggerType)2) ? 4 : 1);
					break;
				case 3:
					return (byte)(1) != 0;
				}
			}
		}

		private static bool RecordReplayGuide(GuideNotificationData data, int executedGuideId)
		{
			int num = 4;
			string panelOrViewName = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!GuideNotificationHandler.IsReplayPanel((string)(panelOrViewName)))
					{
						goto IL_00a1;
					}
					num = 1;
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					panelOrViewName = data.TriggerArgs.PanelOrViewName;
					if (!string.IsNullOrEmpty(panelOrViewName))
					{
						num = 3;
						break;
					}
					goto IL_00a1;
				default:
					num = ((data.TriggerType != (EGuideTriggerType)2) ? 5 : 0);
					break;
				case 2:
					return (byte)(0) != 0;
				case 1:
					{
						GuideReplayTracker.Add((string)(panelOrViewName), (executedGuideId));
						return (byte)(1) != 0;
					}
					IL_00a1:
					num = 2;
					break;
				}
			}
		}

		private static void TryReplayUIOpenTrigger(GuideNotificationData data)
		{
			int num = 0;
			string panelOrViewName = default;
			while (true)
			{
				switch (num)
				{
				default:
					panelOrViewName = data.TriggerArgs.PanelOrViewName;
					num = (GuideNotificationHandler.IsTriggerPanelAlive((GuideNotificationData)(data)) ? 2 : 1);
					break;
				case 1:
					Log.Info((string)(ZString.Format((string)("[新手引导] 重入结束：界面已不存活或非active panel:{0}"), (string)(panelOrViewName))));
					GuideReplayTracker.Clear((string)(panelOrViewName));
					return;
				case 2:
				{
					Log.Info((string)(ZString.Format((string)("[新手引导] 界面打开引导结束，重入触发 panel:{0}"), (string)(panelOrViewName))));
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = SceneUtil.FirstClientScene();
					Evt_NewbieGuideTrigger evt_NewbieGuideTrigger = new Evt_NewbieGuideTrigger
					{
						Type = data.TriggerType,
						Args = data.TriggerArgs,
						TriggerAliveChecker = data.TriggerAliveChecker,
						IsReplay = ((byte)(1) != 0)
					};
					TraceRt.ViewEnter((420060110));
					((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_NewbieGuideTrigger));
					TraceRt.ViewExit();
					return;
				}
				}
			}
		}

		private static bool IsReplayPanel(string panelName)
		{
			int num = 0;
			string[] array = default;
			int num2 = default;
			string text = default;
			Tables tables2 = default;
			TbGuideCONST tbGuideCONST2 = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 7:
					num = ((!(array[num2].Trim() == panelName)) ? 4 : 11);
					break;
				case 2:
					array = text.Split((char)(0x7D30D9B4 ^ 2100353423), (StringSplitOptions)(0));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0146;
				case 9:
				{
					TbGuideCONST tbGuideCONST = ((Tables)(tables2)).TbGuideCONST;
					if (tbGuideCONST == null)
					{
						tbGuideCONST2 = tbGuideCONST;
						num = 6;
					}
					else
					{
						tbGuideCONST2 = tbGuideCONST;
						num = 5;
					}
					break;
				}
				case 3:
					obj = null;
					goto IL_01a6;
				case 12:
					num = ((num2 < array.Length) ? 7 : 10);
					break;
				case 5:
					obj = ((TbGuideCONST)(tbGuideCONST2)).GuideReplayPanelName;
					goto IL_01a6;
				case 11:
					return (byte)(1) != 0;
				case 4:
					num2 += 1;
					goto IL_0146;
				case 8:
					return (byte)(0) != 0;
				default:
				{
					Tables tables = CfgManager.tables;
					if (tables == null)
					{
						tables2 = tables;
						num = 3;
					}
					else
					{
						tables2 = tables;
						num = 9;
					}
					break;
				}
				case 1:
					text = (string)obj2;
					num = ((!string.IsNullOrWhiteSpace(text)) ? 2 : 8);
					break;
				case 6:
					obj = null;
					goto IL_01a6;
				case 10:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_01a6:
					obj2 = obj;
					num = 1;
					break;
					IL_0146:
					num = 12;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<RunGuideFlowAsync>d__13))]
		private unsafe static ETTask RunGuideFlowAsync(GuideTriggerScheduler scheduler, int guideId, TriggerContext ctx, System.Action onWillStart = null)
		{
			<RunGuideFlowAsync>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scheduler = scheduler;
			obj.guideId = guideId;
			obj.ctx = ctx;
			obj.onWillStart = onWillStart;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideNotificationHandler.<RunGuideFlowAsync>d__13*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EvaluateConditionAsync>d__14))]
		private unsafe static ETTask<EGuideConditionResult> EvaluateConditionAsync(GuideConditionGraphRunner runner, int guideId)
		{
			<EvaluateConditionAsync>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<EGuideConditionResult>.Create();
			obj.runner = runner;
			obj.guideId = guideId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<EGuideConditionResult>*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideNotificationHandler.<EvaluateConditionAsync>d__14*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<EGuideConditionResult>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void ForceCallCompleted(TriggerContext ctx, int guideId, string reason)
		{
			if (ctx == null)
			{
				return;
			}
			int num = 2;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (!ctx.ForceCallComplete)
					{
						return;
					}
					goto IL_0045;
				case 0:
					return;
				case 1:
				{
					ctx.Consumed = (byte)(1) != 0;
					System.Action completeCallback = ctx.CompleteCallback;
					if (completeCallback == null)
					{
						action = completeCallback;
						num = 0;
					}
					else
					{
						action = completeCallback;
						num = 3;
					}
					break;
				}
				case 4:
					if (!ctx.ForceTrigger)
					{
						num = 5;
						break;
					}
					goto IL_0045;
				default:
					if (!ctx.Consumed)
					{
						num = 4;
						break;
					}
					return;
				case 3:
					{
						action();
						return;
					}
					IL_0045:
					num = 1;
					break;
				}
			}
		}

		private static void CallFinishedCallback(TriggerContext ctx, bool success)
		{
			if (ctx == null)
			{
				return;
			}
			int num = 0;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!ctx.Consumed)
					{
						if (!success)
						{
							num = 3;
							break;
						}
						goto IL_0033;
					}
					return;
				case 3:
					if (!ctx.ForceTrigger)
					{
						return;
					}
					goto IL_0033;
				case 1:
					return;
				case 4:
				{
					ctx.Consumed = (byte)(1) != 0;
					System.Action completeCallback = ctx.CompleteCallback;
					if (completeCallback == null)
					{
						action = completeCallback;
						num = 1;
					}
					else
					{
						action = completeCallback;
						num = 2;
					}
					break;
				}
				case 2:
					{
						action();
						return;
					}
					IL_0033:
					num = 4;
					break;
				}
			}
		}
	}
}
