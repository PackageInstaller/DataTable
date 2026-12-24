namespace VGame.YIUI.DormStory
{
	public static class DormStoryReviewHelper
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public bool hidePlayed;

			internal void <Play>b__0()
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (hidePlayed)
						{
							return;
						}
						break;
					case 0:
						hidePlayed = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						((ETTask)(DormStoryReviewHelper.HideDormUiForReview())).Coroutine();
						return;
					}
					num = 0;
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <HideDormUiForReview>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <_>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					DormStoryPanel dormStoryPanel = default;
					DormPanel dormPanel = default;
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						dormStoryPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<DormStoryPanel>();
						dormPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<DormPanel>();
						<_>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2;
						if (num != 0)
						{
							if (dormStoryPanel == null)
							{
								goto IL_0129;
							}
							num2 = 4;
						}
						else
						{
							num2 = 5;
						}
						goto IL_0090;
						IL_0129:
						if (dormPanel != null)
						{
							num2 = 3;
							goto IL_0090;
						}
						goto IL_015c;
						IL_0149:
						list.Add(((DormStoryPanel)(dormStoryPanel)).HideForReviewPlay());
						goto IL_0129;
						IL_015c:
						num2 = 6;
						goto IL_0090;
						IL_0090:
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								break;
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 6:
								if (list.Count > 0)
								{
									num2 = 2;
									continue;
								}
								goto end_IL_0087;
							default:
								goto IL_0149;
							case 0:
								((ETTask)(eTTask)).GetResult();
								goto end_IL_0087;
							case 2:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_00bd;
							case 5:
								{
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_00bd;
								}
								IL_00bd:
								num2 = 0;
								continue;
							}
							break;
						}
						list.Add(((DormPanel)(dormPanel)).HideForReviewPlay());
						goto IL_015c;
						end_IL_0087:;
					}
					finally
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									goto IL_023f;
								}
								break;
							case 1:
								((IDisposable)<_>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_023f:
							num2 = 1;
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
					<_>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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
		private struct <Play>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int storyId;

			private <>c__DisplayClass0_0 <>8__1;

			public int branchId;

			public cfg.ip_character.IPCharacterEnum ip;

			private Scene <clientScene>5__2;

			private object <>u__1;

			private object <>7__wrap2;

			private int <>7__wrap3;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					ETTask eTTask2 = default;
					List<int> list = default;
					LogicStartArgs logicArgs = default;
					object obj2 = default;
					int num2;
					ETTask<List<int>> eTTask = default;
					PlotRecapComponent plotRecapComponent = default;
					CBasic cBasic = default;
					bool flag = default;
					int num6 = default;
					switch (num)
					{
					default:
						num2 = 5;
						goto IL_0030;
					case 0:
						num2 = 3;
						goto IL_0030;
					case 1:
						try
						{
							num2 = 2;
							while (true)
							{
								switch (num2)
								{
								case 4:
									eTTask2 = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_045e;
								default:
									num2 = ((num != (1)) ? 1 : 4);
									continue;
								case 0:
									num = (<>1__state = 1);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
									return;
								case 1:
								{
									ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
									Scene scene = <clientScene>5__2;
									Evt_PlayStoryReview evt_PlayStoryReview = new Evt_PlayStoryReview(storyId, branchId, list, logicArgs, new List<int>())
									{
										LoadingPanelName = "BlackScreenLoadingPanel"
									};
									TraceRt.ViewEnter((ExprUtility.Multiply((565359955), (-1287476048))));
									ETTask eTTask3 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_PlayStoryReview));
									TraceRt.ViewExit();
									eTTask2 = ((ETTask)(eTTask3)).GetAwaiter();
									if (!((ETTask)(eTTask2)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_045e;
								}
								case 3:
									{
										((ETTask)(eTTask2)).GetResult();
										break;
									}
									IL_045e:
									num2 = 3;
									continue;
								}
								break;
							}
						}
						catch (object obj)
						{
							obj2 = 0 switch
							{
								_ => <>7__wrap2 = obj, 
							};
						}
						num2 = 2;
						break;
					case 2:
						{
							num2 = 0;
							break;
						}
						IL_0030:
						while (true)
						{
							int num3;
							switch (num2)
							{
							case 10:
								eTTask = ((ETTask<List<int>>)(((PlotRecapComponent)(plotRecapComponent)).RequestStoryReadNodesAsync((storyId), (storyId)))).GetAwaiter();
								if (!((ETTask<List<int>>)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_01a7;
							case 13:
								Log.LogError((string)("[DormStory] 回看剧情 ID 无效 storyId={0}"), (storyId));
								goto end_IL_0030;
							case 7:
								num3 = 0;
								goto IL_03ec;
							default:
								<>8__1 = new <>c__DisplayClass0_0();
								num2 = ((storyId > 0) ? 0 : 13);
								continue;
							case 0:
								<clientScene>5__2 = YIUIComponent.ClientScene;
								if (<clientScene>5__2 == null)
								{
									goto end_IL_0030;
								}
								num2 = 4;
								continue;
							case 11:
							{
								list = ((ETTask<List<int>>)(eTTask)).GetResult();
								CBasic cBasic2 = ((TBBasic)(((Tables)(CfgManager.tables)).TBBasic)).GetOrDefault((storyId));
								if (cBasic2 == null)
								{
									cBasic = cBasic2;
									num2 = 7;
								}
								else
								{
									cBasic = cBasic2;
									num2 = 12;
								}
								continue;
							}
							case 3:
								eTTask = (ETTask<List<int>>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01a7;
							case 9:
							{
								<>8__1.hidePlayed = (byte)(0) != 0;
								System.Action firstStoryLoadFinish = () =>
								{
									int num7 = 1;
									while (true)
									{
										switch (num7)
										{
										default:
											if (<>8__1.hidePlayed)
											{
												return;
											}
											break;
										case 0:
											<>8__1.hidePlayed = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
											((ETTask)(DormStoryReviewHelper.HideDormUiForReview())).Coroutine();
											return;
										}
										num7 = 0;
									}
								};
								logicArgs = new LogicStartArgs(storyId, (ESystemType)(0), ExprUtility.Multiply((-1691519837), (0)), 0, null, null, null, null, null, (byte)(0) != 0, firstStoryLoadFinish);
								((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).FreezePanelStackManagement((((byte)(1))) != 0);
								<>7__wrap2 = null;
								<>7__wrap3 = ExprUtility.Multiply((-1691519837), (0));
								break;
							}
							case 1:
								flag = (byte)num6 != 0;
								if (list != null)
								{
									num2 = 6;
									continue;
								}
								goto IL_0393;
							case 4:
								plotRecapComponent = ((Entity)(<clientScene>5__2)).PlotRecapComp();
								num2 = ((plotRecapComponent != null) ? 10 : 14);
								continue;
							case 8:
							{
								Log.LogError((string)("[DormStory] 没有已读节点，取消回顾 storyId={0}"), (storyId));
								int num4 = 0;
								int num5 = 0;
								TraceRt.ViewEnter((258423445));
								UIHelper.ShowTips((string)("暂无可回看剧情"), (TipsMode)(num4), (num5));
								TraceRt.ViewExit();
								goto end_IL_0030;
							}
							case 12:
								num3 = (((CBasic)(cBasic)).UnCheckNodeReaded ? 1 : 0);
								goto IL_03ec;
							case 2:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 6:
								if (list.Count != 0 || flag)
								{
									num2 = 9;
									continue;
								}
								goto IL_0393;
							case 14:
								{
									Log.Error((string)("[DormStory] PlotRecapComponent 未初始化"));
									goto end_IL_0030;
								}
								IL_01a7:
								num2 = 11;
								continue;
								IL_0393:
								num2 = 8;
								continue;
								IL_03ec:
								num6 = num3;
								num2 = 1;
								continue;
							}
							goto case 1;
							continue;
							end_IL_0030:
							break;
						}
						goto end_IL_0024;
					}
					Exception source = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0601;
						case 1:
							throw obj2;
						case 5:
						{
							Exception obj3 = obj2 as Exception;
							if (obj3 == null)
							{
								source = obj3;
								num2 = 1;
							}
							else
							{
								source = obj3;
								num2 = 6;
							}
							continue;
						}
						case 6:
							ExceptionDispatchInfo.Capture(source).Throw();
							goto IL_060a;
						default:
							eTTask2 = ((ETTask)(SystemStoryUtil.PlayDormitoryStory((cfg.ip_character.IPCharacterEnum)((int)ip), (string)("BlackScreenLoadingPanel"), (Func<ETTask>)(new Func<ETTask>(ShowDormUiAfterReview))))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0601;
						case 3:
							num = (<>1__state = 2);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 7:
							((ETTask)(eTTask2)).GetResult();
							((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).UnfreezePanelStackManagement();
							obj2 = <>7__wrap2;
							if (obj2 != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_060a;
						case 4:
							{
								<>7__wrap2 = null;
								break;
							}
							IL_0601:
							num2 = 7;
							continue;
							IL_060a:
							num2 = 4;
							continue;
						}
						break;
					}
					end_IL_0024:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<>8__1 = null;
					<clientScene>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>8__1 = null;
				<clientScene>5__2 = null;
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
		private struct <ShowDormUiAfterReview>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 6 : 8);
					ETTask eTTask = default;
					DormStoryPanel dormStoryPanel = default;
					DormPanel dormPanel = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = ((ETTask)(((DormStoryPanel)(dormStoryPanel)).ShowAfterReviewPlay())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							break;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_002d;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 9 : 4);
							continue;
						case 10:
							dormStoryPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<DormStoryPanel>();
							if (dormStoryPanel != null)
							{
								num2 = 1;
								continue;
							}
							goto end_IL_002d;
						case 5:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = ((ETTask)(((DormPanel)(dormPanel)).ShowAfterReviewPlay())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00aa;
						case 7:
							((ETTask)(eTTask)).GetResult();
							goto IL_0134;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00aa;
						case 9:
							{
								dormPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<DormPanel>();
								if (dormPanel != null)
								{
									num2 = 0;
									continue;
								}
								goto IL_0134;
							}
							IL_0134:
							num2 = 10;
							continue;
							IL_00aa:
							num2 = 7;
							continue;
						}
						num2 = 3;
						continue;
						end_IL_002d:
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

		[AsyncStateMachine(typeof(<Play>d__0))]
		public unsafe static ETTask Play(int storyId, cfg.ip_character.IPCharacterEnum ip, int branchId = -1)
		{
			<Play>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.storyId = storyId;
			obj.ip = ip;
			obj.branchId = branchId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<HideDormUiForReview>d__1))]
		private unsafe static ETTask HideDormUiForReview()
		{
			<HideDormUiForReview>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowDormUiAfterReview>d__2))]
		private unsafe static ETTask ShowDormUiAfterReview()
		{
			<ShowDormUiAfterReview>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
