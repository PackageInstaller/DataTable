namespace VGame.YIUI.ActivityCenter
{
	public sealed class NewSevenGuideActivity : NewSevenGuideActivityBase, IActivity
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Action<Item_ManualTask, int> <>9__47_0;

			internal void <HoldVisibleShowPose>b__47_0(Item_ManualTask item, int visibleIndex)
			{
				((Item_ManualTask)(item)).HoldShowPose();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <FlushReportsAsync>d__58 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewSevenGuideActivity <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewSevenGuideActivity newSevenGuideActivity = <>4__this;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						newSevenGuideActivity.m_Reporting = (byte)(1) != 0;
					}
					int num2;
					try
					{
						if (num != 0)
						{
							goto IL_00af;
						}
						num2 = 5;
						goto IL_006c;
						IL_006c:
						int num5 = default;
						ActivityData activityData = default;
						int num4 = default;
						int num6 = default;
						ActivityCenterComponent activityCenterComponent = default;
						ETTask<bool> eTTask = default;
						while (true)
						{
							int num3;
							switch (num2)
							{
							default:
							{
								num5 = newSevenGuideActivity.m_PendingReportDays[0];
								newSevenGuideActivity.m_PendingReportDays.RemoveAt(0);
								ActivityData data = newSevenGuideActivity.m_Data;
								if (data == null)
								{
									activityData = data;
									num2 = 3;
								}
								else
								{
									activityData = data;
									num2 = 6;
								}
								continue;
							}
							case 4:
								num4 = num6;
								activityCenterComponent = ((NewSevenGuideActivity)(newSevenGuideActivity)).GetActivityCenter();
								num2 = ((num4 > 0 && activityCenterComponent != null) ? 9 : 7);
								continue;
							case 1:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								((ETTask<bool>)(eTTask)).GetResult();
								break;
							case 3:
								num3 = 0;
								goto IL_0268;
							case 7:
								newSevenGuideActivity.m_PendingReportDays.Clear();
								goto end_IL_006c;
							case 8:
								if (newSevenGuideActivity.m_PendingReportDays.Count <= 0)
								{
									goto end_IL_006c;
								}
								num2 = 0;
								continue;
							case 5:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01f5;
							case 9:
								eTTask = ((ETTask<bool>)(((ActivityCenterComponent)(activityCenterComponent)).ReportNewGuideDayClicked((num4), (num5)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_01f5;
							case 6:
								{
									num3 = activityData.ActId;
									goto IL_0268;
								}
								IL_01f5:
								num2 = 2;
								continue;
								IL_0268:
								num6 = num3;
								num2 = 4;
								continue;
							}
							goto IL_00af;
							continue;
							end_IL_006c:
							break;
						}
						goto end_IL_0063;
						IL_00af:
						num2 = 8;
						goto IL_006c;
						end_IL_0063:;
					}
					finally
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_0293;
								}
								break;
							case 1:
								newSevenGuideActivity.m_Reporting = (byte)(0) != 0;
								break;
							}
							break;
							IL_0293:
							num2 = 1;
						}
					}
					num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 1:
							if (((UIBase)(newSevenGuideActivity)).ActiveSelf)
							{
								num2 = 2;
								continue;
							}
							goto IL_02f2;
						case 2:
							((NewSevenGuideActivity)(newSevenGuideActivity)).RefreshDays();
							goto IL_02f2;
						default:
							if (!newSevenGuideActivity.m_Destroyed)
							{
								num2 = 1;
								continue;
							}
							goto IL_02f2;
						case 3:
							{
								((NewSevenGuideActivity)(newSevenGuideActivity)).TryCloseActRedDot();
								break;
							}
							IL_02f2:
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
		private struct <OnClaimClick>d__59 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public NewSevenGuideActivity <>4__this;

			public int taskId;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewSevenGuideActivity newSevenGuideActivity = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_00db;
					}
					int num2 = 3;
					ActivityCenterComponent activityCenterComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							activityCenterComponent = ((NewSevenGuideActivity)(newSevenGuideActivity)).GetActivityCenter();
							if (activityCenterComponent == null)
							{
								goto end_IL_0034;
							}
							num2 = 0;
							continue;
						case 4:
							if (newSevenGuideActivity.m_Data != null)
							{
								num2 = 2;
								continue;
							}
							goto end_IL_0034;
						default:
							if (!newSevenGuideActivity.m_Claiming)
							{
								num2 = 4;
								continue;
							}
							goto end_IL_0034;
						case 0:
							newSevenGuideActivity.m_Claiming = (byte)(1) != 0;
							break;
						case 2:
							if (((NewSevenGuideActivity)(newSevenGuideActivity)).CanClaim((taskId)))
							{
								num2 = 1;
								continue;
							}
							goto end_IL_0034;
						}
						goto IL_00db;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_00db:
					try
					{
						num2 = ((num != 0) ? 3 : 0);
						ETTask<bool> awaiter = default;
						while (true)
						{
							switch (num2)
							{
							default:
								awaiter = ((ETTask<bool>)(((ActivityCenterComponent)(activityCenterComponent)).ClaimActTaskReward((newSevenGuideActivity.m_Data.ActId), (taskId)))).GetAwaiter();
								if (!((ETTask<bool>)(awaiter)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_01b1;
							case 0:
								awaiter = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01b1;
							case 1:
								if (((ETTask<bool>)(awaiter)).GetResult())
								{
									num2 = 4;
									continue;
								}
								break;
							case 4:
								((NewSevenGuideActivity)(newSevenGuideActivity)).RefreshAll((newSevenGuideActivity.m_CurDay));
								((NewSevenGuideActivity)(newSevenGuideActivity)).ReportAllNewDaysIfNeeded();
								((NewSevenGuideActivity)(newSevenGuideActivity)).TryCloseActRedDot();
								break;
							case 2:
								{
									num = (<>1__state = 0);
									<>u__1 = awaiter;
									<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								IL_01b1:
								num2 = 1;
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
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									goto IL_0210;
								}
								break;
							case 0:
								newSevenGuideActivity.m_Claiming = (byte)(0) != 0;
								break;
							}
							break;
							IL_0210:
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
					Exception exception = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayByAnimEventHide>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewSevenGuideActivity <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <>7__wrap1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewSevenGuideActivity newSevenGuideActivity = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						newSevenGuideActivity.m_ShowPoseVersion += 1;
						newSevenGuideActivity.m_ListShowing = (byte)(0) != 0;
						<>7__wrap1 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 10 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 5:
								list.Add(((YIUILoopScroll<NewSevenGuideActivityTaskData, Item_ManualTask>)(newSevenGuideActivity.m_Scroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(1), (((byte)(0))) != 0));
								goto IL_01bd;
							case 3:
								list.Add(((Item_Manual_CardRarity)(((NewSevenGuideActivityBase)(newSevenGuideActivity)).u_UIItem_Manual_CardRarity)).StopClaimableLoop());
								goto IL_01a4;
							case 9:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 7;
									continue;
								}
								goto IL_0131;
							default:
								list.Add(((NewSevenGuideActivity)(newSevenGuideActivity)).<>n__1());
								if (newSevenGuideActivity.m_Scroll != null)
								{
									num2 = 8;
									continue;
								}
								goto IL_01bd;
							case 8:
								if (!newSevenGuideActivity.m_Destroyed)
								{
									num2 = 5;
									continue;
								}
								goto IL_01bd;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0131;
							case 0:
								list.Add(((Item_Manual_DailyBonus)(((NewSevenGuideActivityBase)(newSevenGuideActivity)).u_UIItem_Manual_DailyBonus)).StopClaimableLoop());
								goto IL_01ff;
							case 1:
								if (((NewSevenGuideActivityBase)(newSevenGuideActivity)).u_UIItem_Manual_DailyBonus != null)
								{
									num2 = 0;
									continue;
								}
								goto IL_01ff;
							case 7:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 6:
								if (((NewSevenGuideActivityBase)(newSevenGuideActivity)).u_UIItem_Manual_CardRarity != null)
								{
									num2 = 3;
									continue;
								}
								goto IL_01a4;
							case 4:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0131:
								num2 = 4;
								continue;
								IL_01ff:
								num2 = 6;
								continue;
								IL_01a4:
								num2 = 9;
								continue;
								IL_01bd:
								num2 = 1;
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
							default:
								if (num < 0)
								{
									goto IL_02d2;
								}
								break;
							case 1:
								((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_02d2:
							num2 = 1;
						}
					}
					switch (0)
					{
					default:
						<>7__wrap1 = default;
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
		private struct <PlayByAnimEventShow>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewSevenGuideActivity <>4__this;

			private int <version>5__2;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <>7__wrap2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewSevenGuideActivity newSevenGuideActivity = <>4__this;
				try
				{
					List<ETTask> list = default;
					int num2;
					if (num != 0)
					{
						num2 = 8;
						Item_Manual_DailyBonus item_Manual_DailyBonus2 = default;
						Item_Manual_CardRarity item_Manual_CardRarity2 = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								((Item_Manual_DailyBonus)(item_Manual_DailyBonus2)).ResumeClaimableLoop();
								goto case 1;
							case 3:
								((Item_Manual_CardRarity)(item_Manual_CardRarity2)).ResumeClaimableLoop();
								goto case 7;
							case 7:
								num2 = 2;
								continue;
							case 6:
							{
								Item_Manual_DailyBonus item_Manual_DailyBonus = ((NewSevenGuideActivityBase)(newSevenGuideActivity)).u_UIItem_Manual_DailyBonus;
								if (item_Manual_DailyBonus == null)
								{
									item_Manual_DailyBonus2 = item_Manual_DailyBonus;
									num2 = 1;
								}
								else
								{
									item_Manual_DailyBonus2 = item_Manual_DailyBonus;
									num2 = 0;
								}
								continue;
							}
							case 2:
								break;
							case 1:
								num2 = 4;
								continue;
							default:
								<version>5__2 = (newSevenGuideActivity.m_ShowPoseVersion = ExprUtility.Add((newSevenGuideActivity.m_ShowPoseVersion), (1)));
								newSevenGuideActivity.m_ListShowing = (byte)(1) != 0;
								if (newSevenGuideActivity.m_Data != null)
								{
									num2 = 5;
									continue;
								}
								goto IL_0141;
							case 4:
							{
								Item_Manual_CardRarity item_Manual_CardRarity = ((NewSevenGuideActivityBase)(newSevenGuideActivity)).u_UIItem_Manual_CardRarity;
								if (item_Manual_CardRarity == null)
								{
									item_Manual_CardRarity2 = item_Manual_CardRarity;
									num2 = 7;
								}
								else
								{
									item_Manual_CardRarity2 = item_Manual_CardRarity;
									num2 = 3;
								}
								continue;
							}
							case 5:
								{
									((NewSevenGuideActivity)(newSevenGuideActivity)).RefreshDays();
									goto IL_0141;
								}
								IL_0141:
								num2 = 6;
								continue;
							}
							break;
						}
						<>7__wrap2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						num2 = ((num != 0) ? 2 : 5);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 4:
								Canvas.ForceUpdateCanvases();
								list.Add(((YIUILoopScroll<NewSevenGuideActivityTaskData, Item_ManualTask>)(newSevenGuideActivity.m_Scroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)(1))) != 0));
								goto IL_01ff;
							case 5:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0208;
							case 3:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_0208;
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								list.Add(((NewSevenGuideActivity)(newSevenGuideActivity)).<>n__0());
								if (newSevenGuideActivity.m_Scroll != null)
								{
									num2 = 6;
									continue;
								}
								goto IL_01ff;
							case 6:
								if (!newSevenGuideActivity.m_Destroyed)
								{
									num2 = 4;
									continue;
								}
								goto IL_01ff;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0208:
								num2 = 0;
								continue;
								IL_01ff:
								num2 = 3;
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
							default:
								if (num < 0)
								{
									goto IL_0336;
								}
								break;
							case 1:
								((IDisposable)<>7__wrap2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0336:
							num2 = 1;
						}
					}
					num2 = 3;
					while (true)
					{
						switch (num2)
						{
						case 1:
							if (!((GameObject)(newSevenGuideActivity.OwnerGameObject)).activeInHierarchy)
							{
								break;
							}
							num2 = 0;
							continue;
						default:
							<>7__wrap2 = default;
							if (<version>5__2 != newSevenGuideActivity.m_ShowPoseVersion)
							{
								break;
							}
							num2 = 4;
							continue;
						case 4:
							if (newSevenGuideActivity.m_Destroyed)
							{
								break;
							}
							num2 = 2;
							continue;
						case 2:
							if (!(UnityEngine.Object)(newSevenGuideActivity.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								num2 = 1;
								continue;
							}
							break;
						case 0:
							newSevenGuideActivity.m_ListShowing = (byte)(0) != 0;
							((NewSevenGuideActivity)(newSevenGuideActivity)).HoldVisibleShowPose();
							break;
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
		private struct <PlayContentShowAsync>d__39 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewSevenGuideActivity <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewSevenGuideActivity newSevenGuideActivity = <>4__this;
				try
				{
					switch (0)
					{
					default:
						try
						{
							int num2 = ((num == 0) ? 1 : 0);
							ETTask eTTask = default;
							while (true)
							{
								switch (num2)
								{
								case 1:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_007b;
								case 2:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								default:
									eTTask = ((ETTask)(((UIBase)(newSevenGuideActivity)).PlayByCustomAnimEvent((string)("DayContentShow")))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 2;
										continue;
									}
									goto IL_007b;
								case 3:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_007b:
									num2 = 3;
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
								default:
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										goto IL_0148;
									}
									break;
								case 1:
									newSevenGuideActivity.m_ContentShowing = (byte)(0) != 0;
									break;
								}
								break;
								IL_0148:
								num2 = 1;
							}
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
		private struct <SwitchDayAsync>d__52 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewSevenGuideActivity <>4__this;

			private bool <needContentHide>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewSevenGuideActivity newSevenGuideActivity = <>4__this;
				try
				{
					switch (0)
					{
					default:
						{
							int num2;
							try
							{
								num2 = ((num != 0) ? 11 : 2);
								int num6 = default;
								ETTask eTTask = default;
								int num4 = default;
								while (true)
								{
									int num5;
									int num3;
									switch (num2)
									{
									case 0:
										num5 = num6;
										((NewSevenGuideActivity)(newSevenGuideActivity)).PlayContentShow();
										break;
									case 2:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_00a1;
									case 4:
										num3 = ((((newSevenGuideActivity.m_TargetDay == newSevenGuideActivity.m_CurDay) ? 1 : 0) == 0) ? 1 : 0);
										if (num3 != 0)
										{
											num4 = num3;
											num2 = 8;
											continue;
										}
										goto IL_0279;
									case 7:
										eTTask = ((ETTask)(((UIBase)(newSevenGuideActivity)).PlayByCustomAnimEvent((string)("DayContentHide")))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 5;
											continue;
										}
										goto IL_00a1;
									case 6:
										((ETTask)(eTTask)).GetResult();
										if (newSevenGuideActivity.m_Destroyed)
										{
											goto end_IL_0034;
										}
										goto IL_0208;
									case 10:
										num5 = num4;
										if (<needContentHide>5__2)
										{
											num6 = num5;
											num2 = 0;
											continue;
										}
										break;
									case 8:
										num3 = num4;
										newSevenGuideActivity.m_CurDay = newSevenGuideActivity.m_TargetDay;
										((NewSevenGuideActivity)(newSevenGuideActivity)).RefreshAll((newSevenGuideActivity.m_CurDay));
										goto IL_0279;
									case 5:
										num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
										return;
									case 3:
										((NewSevenGuideActivity)(newSevenGuideActivity)).PlayTaskDayRefresh();
										goto end_IL_0057;
									case 1:
										if (num6 != 0)
										{
											num2 = 9;
											continue;
										}
										goto end_IL_0057;
									case 9:
										if (newSevenGuideActivity.m_TargetDay == newSevenGuideActivity.m_CurDay)
										{
											num2 = 3;
											continue;
										}
										goto end_IL_0057;
									default:
										{
											<needContentHide>5__2 = (newSevenGuideActivity.m_ContentShowing ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
											if (<needContentHide>5__2)
											{
												num2 = 7;
												continue;
											}
											goto IL_0208;
										}
										IL_0279:
										num4 = num3;
										num2 = 10;
										continue;
										IL_0208:
										num2 = 4;
										continue;
										IL_00a1:
										num2 = 6;
										continue;
									}
									num6 = num5;
									num2 = 1;
									continue;
									end_IL_0057:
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
										newSevenGuideActivity.m_SwitchPending = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
							num2 = 2;
							while (true)
							{
								switch (num2)
								{
								default:
									if (!newSevenGuideActivity.m_Destroyed)
									{
										num2 = 0;
										continue;
									}
									break;
								case 1:
									newSevenGuideActivity.m_SwitchPending = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									((ETTask)(((NewSevenGuideActivity)(newSevenGuideActivity)).SwitchDayAsync())).Coroutine();
									break;
								case 0:
									if (newSevenGuideActivity.m_TargetDay != newSevenGuideActivity.m_CurDay)
									{
										num2 = 1;
										continue;
									}
									break;
								}
								break;
							}
							break;
						}
						end_IL_0034:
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

		private const int UnlockDayTextId = 1500091;

		private const string AnimDayContentShow = "DayContentShow";

		private const string AnimDayContentHide = "DayContentHide";

		private const int DayCount = 7;

		private ActivityData m_Data;

		private YIUILoopScroll<NewSevenGuideActivityTaskData, Item_ManualTask> m_Scroll;

		private readonly List<NewSevenGuideActivityTaskData> m_Tasks = new List<NewSevenGuideActivityTaskData>();

		private NewSevenGuideActivityTaskData m_CurDailyBonusData;

		private NewSevenGuideActivityTaskData m_cardRarityData;

		private Action<int> m_OnClaim;

		private Action<int> m_OnJump;

		private Action<int> m_OnTabClick;

		private bool m_Claiming;

		private int m_CurDay;

		private int m_UnlockDay;

		private YIUILoopScroll<NewSevenGuideActivityDayData, Item_ManualDays> m_DayScroll;

		private readonly List<NewSevenGuideActivityDayData> m_Days = new List<NewSevenGuideActivityDayData>(7);

		private bool m_Destroyed;

		private readonly List<int> m_PendingReportDays = new List<int>();

		private bool m_Reporting;

		private int m_TargetDay;

		private bool m_SwitchPending;

		private bool m_ContentShowing;

		private bool m_DaysFilled;

		private bool m_ListShowing;

		private int m_ListShowDelayFrame;

		private int m_ListShowIntervalFrame;

		private int m_ShowPoseVersion;

		protected override void Initialize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					m_Days.Add(new NewSevenGuideActivityDayData
					{
						Day = num2
					});
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0068;
				case 0:
					num = ((num2 <= 7) ? 2 : 3);
					break;
				default:
				{
					m_OnClaim = OnClaimClick;
					m_OnJump = OnJumpClick;
					m_OnTabClick = OnTabClick;
					((UnityEngine.Events.UnityEvent)(((Button)(((NewSevenGuideActivityBase)(this)).u_ComBtn_HelpUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickTips)));
					m_Scroll = new YIUILoopScroll<NewSevenGuideActivityTaskData, Item_ManualTask>(((NewSevenGuideActivityBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect, OnTaskRender);
					UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect loopHorizontalScrollRect = ((NewSevenGuideActivityBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect;
					m_DayScroll = new YIUILoopScroll<NewSevenGuideActivityDayData, Item_ManualDays>(loopHorizontalScrollRect, OnDayRender);
					((YIUILoopScroll<NewSevenGuideActivityDayData, Item_ManualDays>)(m_DayScroll)).CanDrag = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(loopHorizontalScrollRect)).scrollSensitivity = (1913848805);
					num2 = 1;
					goto IL_0068;
				}
				case 3:
					{
						((NewSevenGuideActivity)(this)).ReadShowStagger();
						return;
					}
					IL_0068:
					num = 0;
					break;
				}
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			((NewSevenGuideActivity)(this)).ReportAllNewDaysIfNeeded();
		}

		protected override void OnDestroy()
		{
			m_Destroyed = (byte)(1) != 0;
			m_DayScroll = null;
		}

		[AsyncStateMachine(typeof(<PlayByAnimEventShow>d__33))]
		public unsafe override ETTask PlayByAnimEventShow()
		{
			<PlayByAnimEventShow>d__33 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayByAnimEventHide>d__34))]
		public unsafe override ETTask PlayByAnimEventHide()
		{
			<PlayByAnimEventHide>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public ETTask OnOpen()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Multiply((880142767), (-879470389))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
			return ETTask.CompletedTask;
		}

		public void SetActivity(ActivityData data)
		{
			int num = 11;
			int curDay = default;
			bool flag2 = default;
			bool flag = default;
			NewSevenGuideActivity newSevenGuideActivity2 = default;
			NewSevenGuideActivity newSevenGuideActivity3 = default;
			object obj2 = default;
			int unlockDay = default;
			int num2 = default;
			while (true)
			{
				NewSevenGuideActivity newSevenGuideActivity;
				object obj;
				int num3;
				switch (num)
				{
				case 6:
					((NewSevenGuideActivity)(this)).PlayTaskDayRefresh();
					goto IL_0144;
				case 9:
					if (curDay > 0)
					{
						num = 0;
						break;
					}
					goto IL_0107;
				case 15:
					m_TargetDay = m_CurDay;
					((NewSevenGuideActivity)(this)).RefreshAll((m_CurDay));
					if (!flag2)
					{
						if (!flag)
						{
							num = 12;
							break;
						}
						goto IL_0144;
					}
					num = 7;
					break;
				case 8:
					newSevenGuideActivity = newSevenGuideActivity2;
					obj = data.Skin;
					goto IL_0251;
				case 10:
					ActivitySkinApplier.ApplyViewSkin((BaseComponent)(newSevenGuideActivity3), (ActivitySkin)(obj2));
					m_UnlockDay = ((NewSevenGuideActivity)(this)).ResolveUnlockDay();
					if (!flag)
					{
						num = 9;
						break;
					}
					goto IL_0107;
				case 1:
					if (curDay != unlockDay)
					{
						goto IL_00b2;
					}
					goto IL_0107;
				case 13:
					num3 = (((((GameObject)(OwnerGameObject)).activeInHierarchy ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_0227;
				case 4:
					num3 = 0;
					goto IL_0227;
				case 2:
					m_CurDay = m_UnlockDay;
					goto IL_00b2;
				case 12:
					if (m_CurDay != curDay)
					{
						num = 6;
						break;
					}
					goto IL_0144;
				case 7:
					((NewSevenGuideActivity)(this)).PlayContentShow();
					goto IL_0144;
				case 0:
					if (curDay <= m_UnlockDay)
					{
						num = 1;
						break;
					}
					goto IL_0107;
				case 14:
					flag2 = (byte)num2 != 0;
					m_Data = data;
					if (data == null)
					{
						newSevenGuideActivity2 = this;
						num = 5;
					}
					else
					{
						newSevenGuideActivity2 = this;
						num = 8;
					}
					break;
				default:
					flag = m_Data == null;
					curDay = m_CurDay;
					unlockDay = m_UnlockDay;
					num = ((UnityEngine.Object)(OwnerGameObject) != (UnityEngine.Object)(null) ? 13 : 4);
					break;
				case 5:
					newSevenGuideActivity = newSevenGuideActivity2;
					obj = null;
					goto IL_0251;
				case 3:
					{
						((NewSevenGuideActivity)(this)).TryCloseActRedDot();
						return;
					}
					IL_0251:
					obj2 = obj;
					newSevenGuideActivity3 = newSevenGuideActivity;
					num = 10;
					break;
					IL_0144:
					num = 3;
					break;
					IL_0107:
					num = 2;
					break;
					IL_0227:
					num2 = num3;
					num = 14;
					break;
					IL_00b2:
					num = 15;
					break;
				}
			}
		}

		public void RefreshAll(int curDay)
		{
			RectTransform rectTransform = default;
						goto __obf_state_1117_default;
			__obf_state_1117_3:
				m_UnlockDay = ((NewSevenGuideActivity)(this)).ResolveUnlockDay();
				NewSevenGuideActivityDataHelper.GetNormalTaskData((m_Data.ActId), (ZoneActClientDetailInfo)(m_Data.Detail), (List<NewSevenGuideActivityTaskData>)(m_Tasks), (curDay));
				m_CurDailyBonusData = NewSevenGuideActivityDataHelper.GetDailyBonusTaskData((m_Data.ActId), (ZoneActClientDetailInfo)(m_Data.Detail), (curDay));
				m_cardRarityData = NewSevenGuideActivityDataHelper.GetCardRarityTaskData((m_Data.ActId), (ZoneActClientDetailInfo)(m_Data.Detail), (m_UnlockDay));
				if (m_Tasks.Count == 0)
				{
					goto __obf_state_1117_6;
				}
				goto IL_017b;
			__obf_state_1117_1:
				if (m_Destroyed)
				{
					return;
				}
				goto __obf_state_1117_3;
			__obf_state_1117_0:
				LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(rectTransform));
				goto IL_0158;
			__obf_state_1117_5:
				rectTransform = ((UnityEngine.Component)(((NewSevenGuideActivityBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect)).transform as RectTransform;
				if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1117_0;
				}
				goto IL_0158;
			__obf_state_1117_6:
				Log.LogWarning((string)("[Act][Daily] 详情无任务数据 actId={0}"), (m_Data.ActId));
				goto IL_017b;
			__obf_state_1117_default:
				if (m_Data != null)
				{
					goto __obf_state_1117_1;
				}
				return;
			__obf_state_1117_4:
				{
					((YIUILoopScroll<NewSevenGuideActivityTaskData, Item_ManualTask>)(m_Scroll)).SetDataRefresh((IList<NewSevenGuideActivityTaskData>)(m_Tasks));
					((NewSevenGuideActivity)(this)).RefreshDailyBonus();
					((NewSevenGuideActivity)(this)).RefreshCardRarity();
					((NewSevenGuideActivity)(this)).RefreshDays();
					return;
				}
			IL_017b:
				goto __obf_state_1117_5;
			IL_0158:
				goto __obf_state_1117_4;


		}

		private void PlayContentShow()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (m_ContentShowing)
					{
						return;
					}
					break;
				case 0:
					m_ContentShowing = (byte)(1) != 0;
					((ETTask)(((NewSevenGuideActivity)(this)).PlayContentShowAsync())).Coroutine();
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<PlayContentShowAsync>d__39))]
		private unsafe ETTask PlayContentShowAsync()
		{
			<PlayContentShowAsync>d__39 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ForEachVisibleRow(Action<Item_ManualTask, int> action)
		{
			int num = 6;
			int num2 = default;
			int num4 = default;
			int num3 = default;
			Item_ManualTask item_ManualTask = default;
			RectTransform rectTransform = default;
			object obj3 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				GameObject gameObject;
				switch (num)
				{
				case 5:
					if (num2 >= num4)
					{
						return;
					}
					num = 2;
					continue;
				case 9:
					if (m_Scroll == null)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					num3 = ((YIUILoopScroll<NewSevenGuideActivityTaskData, Item_ManualTask>)(m_Scroll)).ItemStart;
					num4 = ((YIUILoopScroll<NewSevenGuideActivityTaskData, Item_ManualTask>)(m_Scroll)).ItemEnd;
					if (!(UnityEngine.Object)(((NewSevenGuideActivityBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect) != (UnityEngine.Object)(null))
					{
						obj2 = null;
						goto IL_01f6;
					}
					num = 8;
					continue;
				case 4:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00d9;
				default:
					if (m_Destroyed)
					{
						return;
					}
					num = 9;
					continue;
				case 7:
					action(item_ManualTask, num2 - num3);
					goto IL_006c;
				case 8:
					obj2 = ((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((NewSevenGuideActivityBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect)).content;
					goto IL_01f6;
				case 11:
					rectTransform = (RectTransform)obj3;
					num2 = num3;
					goto IL_00d9;
				case 10:
					if (!(UnityEngine.Object)(((Transform)(item_ManualTask.OwnerRectTransform)).parent) != (UnityEngine.Object)(rectTransform))
					{
						num = 7;
						continue;
					}
					goto IL_006c;
				case 3:
					if (((GameObject)(item_ManualTask.OwnerGameObject)).activeInHierarchy)
					{
						num = 10;
						continue;
					}
					goto IL_006c;
				case 0:
					if (!(UnityEngine.Object)(obj) == (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					goto IL_006c;
				case 2:
					{
						item_ManualTask = ((YIUILoopScroll<NewSevenGuideActivityTaskData, Item_ManualTask>)(m_Scroll)).GetItemByIndex((num2), (((byte)(0))) != 0);
						gameObject = item_ManualTask?.OwnerGameObject;
						break;
					}
					IL_00d9:
					num = 5;
					continue;
					IL_01f6:
					obj3 = obj2;
					num = 11;
					continue;
					IL_006c:
					num = 4;
					continue;
				}
				obj = gameObject;
				num = 0;
			}
		}

		private void PlayTaskDayRefresh()
		{
			Canvas.ForceUpdateCanvases();
			int delayFrame = m_ListShowDelayFrame;
			int intervalFrame = m_ListShowIntervalFrame;
			((NewSevenGuideActivity)(this)).ForEachVisibleRow((Action<Item_ManualTask, int>)((Action<Item_ManualTask, int>)((Item_ManualTask item, int visibleIndex) =>
			{
				((Item_ManualTask)(item)).PlayDayRefresh((delayFrame + visibleIndex * intervalFrame));
			})));
		}

		private void OnClickTips()
		{
			switch (0)
			{
			}
			List<TextParagraph> list = Lang.GetTextParagraphs((string)(Lang.GetText((((CActConfig)(m_Data.Cfg)).Desc), (((byte)(0))) != 0)));
			List<(string title, string content)> contentList = new List<(string, string)>(list.Count);
			List<TextParagraph>.Enumerator enumerator = list.GetEnumerator();
			try
			{
				while (true)
				{
					IL_008c:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								goto end_IL_0079;
							}
							num = 1;
							continue;
						}
						TextParagraph current = enumerator.Current;
						contentList.Add((current.Title, current.Content));
						goto IL_008c;
						continue;
						end_IL_0079:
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
			PopupData popupData = new PopupData
			{
				Title = ActivityName.GetRuleTitle((ActivityData)(m_Data)),
				Style = (MessageBoxStyle)ExprUtility.Add((2018297415), (-2018297411)),
				CloseOnClickBackground = ((byte)(1) != 0),
				PopupState = (CommonPopupState)2,
				ContentPrefabPath = "VGameUI/Common/Prefabs/Item/ScrollRulesGroup.prefab",
				UIType = typeof(ScrollRulesGroup),
				SetupUIAction = (object o) =>
				{
					ScrollRulesGroup scrollRulesGroup = default;
										goto __obf_state_1118_default;
					__obf_state_1118_0:
						((ScrollRulesGroup)(scrollRulesGroup)).SetData((List<(string title, string content)>)(contentList));
						return;
					__obf_state_1118_default:
						scrollRulesGroup = o as ScrollRulesGroup;
						if (scrollRulesGroup == null)
						{
							return;
						}
						goto __obf_state_1118_0;


				}
			};
			TraceRt.ViewEnter((511362902));
			UIHelper.ShowPopup((PopupData)(popupData));
			TraceRt.ViewExit();
		}

		private void RefreshDailyBonus()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((UIBase)(((NewSevenGuideActivityBase)(this)).u_UIItem_Manual_DailyBonus)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					Log.LogWarning((string)("[Act][NewSevenGuide] 当天无每日奖励任务 actId={0} day={1}"), (m_Data.ActId), (m_CurDay));
					return;
				default:
					num = ((m_CurDailyBonusData == null) ? 0 : 2);
					break;
				case 2:
					((UIBase)(((NewSevenGuideActivityBase)(this)).u_UIItem_Manual_DailyBonus)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((Item_Manual_DailyBonus)(((NewSevenGuideActivityBase)(this)).u_UIItem_Manual_DailyBonus)).SetData((NewSevenGuideActivityTaskData)(m_CurDailyBonusData), (Action<int>)(m_OnClaim));
					return;
				}
			}
		}

		private void RefreshCardRarity()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((m_cardRarityData == null) ? 2 : 1);
					break;
				case 2:
					((UIBase)(((NewSevenGuideActivityBase)(this)).u_UIItem_Manual_CardRarity)).SetActive((((byte)(0))) != 0);
					Log.LogWarning((string)("[Act][NewSevenGuide] 未配置大奖任务 actId={0}"), (m_Data.ActId));
					return;
				case 1:
					((UIBase)(((NewSevenGuideActivityBase)(this)).u_UIItem_Manual_CardRarity)).SetActive((((byte)(1))) != 0);
					((Item_Manual_CardRarity)(((NewSevenGuideActivityBase)(this)).u_UIItem_Manual_CardRarity)).SetData((NewSevenGuideActivityTaskData)(m_cardRarityData), (Action<int>)(m_OnClaim));
					return;
				}
			}
		}

		private void OnTaskRender(int index, NewSevenGuideActivityTaskData data, Item_ManualTask item, bool select)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((Item_ManualTask)(item)).SetData((NewSevenGuideActivityTaskData)(data), (index), (Action<int>)(m_OnJump));
					num = (m_ListShowing ? 0 : 2);
					break;
				case 0:
					((Item_ManualTask)(item)).PlayShowStagger((m_ListShowDelayFrame + Mathf.Max((ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Subtract((index), (((YIUILoopScroll<NewSevenGuideActivityTaskData, Item_ManualTask>)(m_Scroll)).ItemStart)))) * m_ListShowIntervalFrame));
					return;
				case 2:
					((Item_ManualTask)(item)).HoldShowPose();
					return;
				}
			}
		}

		private unsafe void ReadShowStagger()
		{
			int num = 0;
			YIUIMultipleElementAnimEventSetting yIUIMultipleElementAnimEventSetting = default;
			YIUIMultipleElementAnimEvent yIUIMultipleElementAnimEvent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					m_ListShowDelayFrame = yIUIMultipleElementAnimEventSetting.DelayFrame;
					m_ListShowIntervalFrame = yIUIMultipleElementAnimEventSetting.IntervalFrame;
					return;
				case 1:
					if (((YIUISerializedDictionary<UIAnimationAdapter.UIAnimEvent, YIUIMultipleElementAnimEventSetting>)(yIUIMultipleElementAnimEvent.MultipleElementAnimEventSetting)).TryGetValue((UIAnimationAdapter.UIAnimEvent)(0), out yIUIMultipleElementAnimEventSetting))
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					yIUIMultipleElementAnimEvent = (YIUIMultipleElementAnimEvent)obj2;
					if ((UnityEngine.Object)(yIUIMultipleElementAnimEvent) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					return;
				default:
					if (!(UnityEngine.Object)(((NewSevenGuideActivityBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect) != (UnityEngine.Object)(null))
					{
						obj = null;
						break;
					}
					num = 4;
					continue;
				case 4:
					obj = ((UnityEngine.Component)(((NewSevenGuideActivityBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect)).GetComponent<YIUIMultipleElementAnimEvent>();
					break;
				}
				obj2 = obj;
				num = 2;
			}
		}

		private void HoldVisibleShowPose()
		{
			int num = 0;
			NewSevenGuideActivity newSevenGuideActivity = default;
			Action<Item_ManualTask, int> action = default;
			while (true)
			{
				NewSevenGuideActivity newSevenGuideActivity2;
				Action<Item_ManualTask, int> action2;
				switch (num)
				{
				case 1:
					newSevenGuideActivity2 = newSevenGuideActivity;
					action2 = (<>c.<>9__47_0 = (Item_ManualTask item, int visibleIndex) =>
					{
						((Item_ManualTask)(item)).HoldShowPose();
					});
					goto IL_0052;
				default:
					newSevenGuideActivity2 = this;
					action2 = <>c.<>9__47_0;
					if (action2 == null)
					{
						action = action2;
						newSevenGuideActivity = newSevenGuideActivity2;
						num = 1;
						break;
					}
					goto IL_0052;
				case 2:
					{
						((NewSevenGuideActivity)(newSevenGuideActivity)).ForEachVisibleRow((Action<Item_ManualTask, int>)(action));
						return;
					}
					IL_0052:
					action = action2;
					newSevenGuideActivity = newSevenGuideActivity2;
					num = 2;
					break;
				}
			}
		}

		private void OnDayRender(int index, NewSevenGuideActivityDayData data, Item_ManualDays item, bool select)
		{
			int num = 0;
			int num10 = default;
			ActivityData activityData3 = default;
			ActivityData activityData = default;
			int num5 = default;
			int num8 = default;
			int num7 = default;
			bool flag2 = default;
			object obj3 = default;
			ActivityData activityData2 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				int num9;
				object obj4;
				int num3;
				int num4;
				object obj2;
				switch (num)
				{
				case 2:
					num9 = num10;
					obj4 = activityData3.Detail;
					goto IL_0102;
				default:
				{
					ActivityData data3 = m_Data;
					if (data3 == null)
					{
						activityData = data3;
						num = 7;
					}
					else
					{
						activityData = data3;
						num = 8;
					}
					break;
				}
				case 7:
					num3 = 0;
					goto IL_00d7;
				case 1:
					num4 = num5;
					obj2 = null;
					goto IL_012f;
				case 4:
				{
					int num11 = num8;
					ActivityData data4 = m_Data;
					if (data4 == null)
					{
						activityData3 = data4;
						num10 = num11;
						num = 9;
					}
					else
					{
						activityData3 = data4;
						num10 = num11;
						num = 2;
					}
					break;
				}
				case 9:
					num9 = num10;
					obj4 = null;
					goto IL_0102;
				case 5:
				{
					int num6 = num7;
					flag2 = NewSevenGuideActivityDataHelper.IsDayNew((ZoneActClientDetailInfo)(obj3), (data.Day), (m_UnlockDay));
					ActivityData data2 = m_Data;
					if (data2 == null)
					{
						activityData2 = data2;
						num5 = num6;
						num = 1;
					}
					else
					{
						activityData2 = data2;
						num5 = num6;
						num = 3;
					}
					break;
				}
				case 3:
					num4 = num5;
					obj2 = activityData2.Detail;
					goto IL_012f;
				case 8:
					num3 = activityData.ActId;
					goto IL_00d7;
				case 6:
					{
						bool flag = NewSevenGuideActivityDataHelper.IsDayClaimable((num2), (ZoneActClientDetailInfo)(obj), (data.Day));
						((Item_ManualDays)(item)).SetData((data.Day), (m_UnlockDay), (((data.Day == m_CurDay) ? ((byte)1) : ((byte)0))) != 0, ((data.Completed ? ((byte)1) : ((byte)0))) != 0, ((flag2 ? ((byte)1) : ((byte)0))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0, (Action<int>)(m_OnTabClick));
						return;
					}
					IL_00d7:
					num8 = num3;
					num = 4;
					break;
					IL_0102:
					obj3 = obj4;
					num7 = num9;
					num = 5;
					break;
					IL_012f:
					obj = obj2;
					num2 = num4;
					num = 6;
					break;
				}
			}
		}

		private void RefreshDays()
		{
			int num = 7;
			int num2 = default;
			RectTransform rectTransform2 = default;
			ActivityData activityData2 = default;
			RectTransform rectTransform = default;
			ActivityData activityData = default;
			int num3 = default;
			int num4 = default;
			ZoneActClientDetailInfo zoneActClientDetailInfo = default;
			object obj = default;
			while (true)
			{
				int num5;
				object obj2;
				switch (num)
				{
				case 15:
					num = ((num2 < m_Days.Count) ? 13 : 0);
					break;
				case 5:
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(rectTransform2));
					goto IL_0222;
				case 8:
					num5 = activityData2.ActId;
					goto IL_029a;
				case 1:
					obj2 = null;
					goto IL_02c4;
				case 6:
				{
					ActivityData data2 = m_Data;
					if (data2 == null)
					{
						activityData2 = data2;
						num = 14;
					}
					else
					{
						activityData2 = data2;
						num = 8;
					}
					break;
				}
				case 16:
					if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_0097;
				case 17:
					if (m_DayScroll != null)
					{
						num = 9;
						break;
					}
					return;
				case 14:
					num5 = 0;
					goto IL_029a;
				case 11:
					obj2 = activityData.Detail;
					goto IL_02c4;
				default:
					if (!m_Destroyed)
					{
						num = 17;
						break;
					}
					return;
				case 9:
					rectTransform2 = ((UnityEngine.Component)(((NewSevenGuideActivityBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect)).transform as RectTransform;
					if ((UnityEngine.Object)(rectTransform2) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0222;
				case 0:
					rectTransform = ((YIUILoopScroll<NewSevenGuideActivityDayData, Item_ManualDays>)(m_DayScroll)).Content;
					if (m_DaysFilled)
					{
						num = 16;
						break;
					}
					goto IL_0097;
				case 12:
					if (((Transform)(rectTransform)).childCount != 0)
					{
						num = 10;
						break;
					}
					goto IL_0097;
				case 4:
				{
					num3 = num4;
					ActivityData data = m_Data;
					if (data == null)
					{
						activityData = data;
						num = 1;
					}
					else
					{
						activityData = data;
						num = 11;
					}
					break;
				}
				case 3:
					((YIUILoopScroll<NewSevenGuideActivityDayData, Item_ManualDays>)(m_DayScroll)).SetDataRefresh((IList<NewSevenGuideActivityDayData>)(m_Days));
					m_DaysFilled = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				case 2:
					zoneActClientDetailInfo = (ZoneActClientDetailInfo)obj;
					num2 = 0;
					goto IL_0064;
				case 13:
				{
					NewSevenGuideActivityDayData newSevenGuideActivityDayData = m_Days[num2];
					newSevenGuideActivityDayData.Completed = NewSevenGuideActivityDataHelper.IsDayCompleted((num3), (ZoneActClientDetailInfo)(zoneActClientDetailInfo), (newSevenGuideActivityDayData.Day));
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0064;
				}
				case 10:
					{
						((YIUILoopScroll<NewSevenGuideActivityDayData, Item_ManualDays>)(m_DayScroll)).UpdateDataOnly((IList<NewSevenGuideActivityDayData>)(m_Days));
						((YIUILoopScroll<NewSevenGuideActivityDayData, Item_ManualDays>)(m_DayScroll)).RefreshCells();
						return;
					}
					IL_0064:
					num = 15;
					break;
					IL_0222:
					num = 6;
					break;
					IL_02c4:
					obj = obj2;
					num = 2;
					break;
					IL_029a:
					num4 = num5;
					num = 4;
					break;
					IL_0097:
					num = 3;
					break;
				}
			}
		}

		private int ResolveUnlockDay()
		{
			int num = 0;
			int? num4 = default;
			int valueOrDefault = default;
			ActivityData activityData = default;
			ZoneActClientDetailInfo zoneActClientDetailInfo = default;
			ZoneAct4Detail zoneAct4Detail2 = default;
			while (true)
			{
				int? num2;
				switch (num)
				{
				case 4:
				{
					int? num3 = num4;
					valueOrDefault = num3.GetValueOrDefault();
					num = ((valueOrDefault > ExprUtility.Multiply((-1691519837), (0))) ? 9 : 3);
					break;
				}
				case 6:
				{
					ZoneActClientDetailInfo detail = activityData.Detail;
					if (detail == null)
					{
						zoneActClientDetailInfo = detail;
						num = 7;
					}
					else
					{
						zoneActClientDetailInfo = detail;
						num = 8;
					}
					break;
				}
				case 3:
					return 1;
				case 8:
				{
					ZoneAct4Detail zoneAct4Detail = ((ZoneActClientDetailInfo)(zoneActClientDetailInfo)).Act4Detail;
					if (zoneAct4Detail == null)
					{
						zoneAct4Detail2 = zoneAct4Detail;
						num = 1;
					}
					else
					{
						zoneAct4Detail2 = zoneAct4Detail;
						num = 5;
					}
					break;
				}
				case 1:
					num2 = null;
					goto IL_014e;
				default:
				{
					ActivityData data = m_Data;
					if (data == null)
					{
						activityData = data;
						num = 2;
					}
					else
					{
						activityData = data;
						num = 6;
					}
					break;
				}
				case 5:
					num2 = ((ZoneAct4Detail)(zoneAct4Detail2)).CurDay;
					goto IL_014e;
				case 7:
					num2 = null;
					goto IL_014e;
				case 9:
					if (valueOrDefault <= 7)
					{
						return valueOrDefault;
					}
					return 7;
				case 2:
					{
						num2 = null;
						goto IL_014e;
					}
					IL_014e:
					num4 = num2;
					num = 4;
					break;
				}
			}
		}

		private void OnTabClick(int day)
		{
			int num = 1;
			ActivityData activityData = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 9:
					num = ((day != m_CurDay) ? 6 : 10);
					break;
				case 0:
					obj = activityData.Detail;
					goto IL_01eb;
				case 4:
					((NewSevenGuideActivity)(this)).ReportUnlockDayIfNeeded();
					goto IL_004d;
				case 8:
					if (NewSevenGuideActivityDataHelper.IsDayNew((ZoneActClientDetailInfo)(obj2), (day), (m_UnlockDay)))
					{
						num = 12;
						break;
					}
					goto IL_01b1;
				case 11:
					obj = null;
					goto IL_01eb;
				case 7:
				{
					ActivityData data = m_Data;
					if (data == null)
					{
						activityData = data;
						num = 11;
					}
					else
					{
						activityData = data;
						num = 0;
					}
					break;
				}
				default:
					num = ((day <= m_UnlockDay) ? 7 : 3);
					break;
				case 12:
					((NewSevenGuideActivity)(this)).QueueDayReport((day));
					goto IL_01b1;
				case 5:
					if (day != m_UnlockDay)
					{
						num = 4;
						break;
					}
					goto IL_004d;
				case 3:
				{
					string text = ZString.Format((string)(Lang.GetText((ExprUtility.Multiply((-229183947), (-69105617))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (day));
					int num2 = 0;
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((201163236));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 10:
					((NewSevenGuideActivity)(this)).RefreshDays();
					return;
				case 2:
					m_TargetDay = day;
					if (!m_SwitchPending)
					{
						num = 9;
						break;
					}
					return;
				case 6:
					{
						m_SwitchPending = (byte)(1) != 0;
						((ETTask)(((NewSevenGuideActivity)(this)).SwitchDayAsync())).Coroutine();
						return;
					}
					IL_01b1:
					num = 5;
					break;
					IL_004d:
					num = 2;
					break;
					IL_01eb:
					obj2 = obj;
					num = 8;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<SwitchDayAsync>d__52))]
		private unsafe ETTask SwitchDayAsync()
		{
			<SwitchDayAsync>d__52 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void TryCloseActRedDot()
		{
			int num = 6;
			ActivityData activityData2 = default;
			int num2 = default;
			int num3 = default;
			ActivityCenterComponent activityCenterComponent = default;
			ActivityData activityData = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 4:
					num4 = activityData2.ActId;
					goto IL_00d8;
				case 2:
					num4 = 0;
					goto IL_00d8;
				case 0:
					num2 = num3;
					activityCenterComponent = ((NewSevenGuideActivity)(this)).GetActivityCenter();
					if (num2 <= 0 || activityCenterComponent == null)
					{
						return;
					}
					num = 1;
					break;
				default:
				{
					ActivityData data = m_Data;
					if (data == null)
					{
						activityData2 = data;
						num = 2;
					}
					else
					{
						activityData2 = data;
						num = 4;
					}
					break;
				}
				case 3:
					if (!NewSevenGuideActivity.HasInnerRedDot((ActivityData)(activityData)))
					{
						num = 5;
						break;
					}
					return;
				case 1:
					activityData = ((ActivityCenterComponent)(activityCenterComponent)).GetActivity((num2));
					if (activityData == null)
					{
						return;
					}
					num = 3;
					break;
				case 5:
					{
						((ActivityCenterComponent)(activityCenterComponent)).CloseActRedDot((num2));
						return;
					}
					IL_00d8:
					num3 = num4;
					num = 0;
					break;
				}
			}
		}

		private static bool HasInnerRedDot(ActivityData data)
		{
			int num = 2;
			int actId = default;
			ZoneActClientDetailInfo detail = default;
			int num2 = default;
			int num3 = default;
			int num6 = default;
			int num8 = default;
			ZoneAct4Detail zoneAct4Detail2 = default;
			int num7 = default;
			NewSevenGuideActivityTaskData newSevenGuideActivityTaskData = default;
			while (true)
			{
				int num5;
				int num4;
				switch (num)
				{
				default:
					actId = data.ActId;
					detail = data.Detail;
					num = ((detail != null) ? 6 : 16);
					break;
				case 8:
					num = ((num2 > num3) ? 5 : 15);
					break;
				case 9:
					num6 = num8;
					num = ((num6 <= 0) ? 3 : 14);
					break;
				case 3:
					num5 = 1;
					goto IL_0262;
				case 15:
					if (!NewSevenGuideActivityDataHelper.IsDayNew((ZoneActClientDetailInfo)(detail), (num2), (num3)))
					{
						num = 12;
						break;
					}
					goto IL_01b0;
				case 13:
					num4 = ((ZoneAct4Detail)(zoneAct4Detail2)).CurDay;
					goto IL_0254;
				case 16:
					return (byte)(1) != 0;
				case 11:
					num3 = num7;
					num2 = 1;
					goto IL_0170;
				case 7:
					return newSevenGuideActivityTaskData.State == (EnumComRewardStatus)(1);
				case 6:
				{
					ZoneAct4Detail zoneAct4Detail = ((ZoneActClientDetailInfo)(detail)).Act4Detail;
					if (zoneAct4Detail == null)
					{
						zoneAct4Detail2 = zoneAct4Detail;
						num = 0;
					}
					else
					{
						zoneAct4Detail2 = zoneAct4Detail;
						num = 13;
					}
					break;
				}
				case 14:
					num5 = ((num6 > 7) ? 7 : num6);
					goto IL_0262;
				case 0:
					num4 = 0;
					goto IL_0254;
				case 10:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 12:
					if (!NewSevenGuideActivityDataHelper.IsDayClaimable((actId), (ZoneActClientDetailInfo)(detail), (num2)))
					{
						num = 1;
						break;
					}
					goto IL_01b0;
				case 5:
					newSevenGuideActivityTaskData = NewSevenGuideActivityDataHelper.GetCardRarityTaskData((actId), (ZoneActClientDetailInfo)(detail), (num3));
					num = ((newSevenGuideActivityTaskData != null) ? 7 : 4);
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0170;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_01b0:
					num = 10;
					break;
					IL_0262:
					num7 = num5;
					num = 11;
					break;
					IL_0170:
					num = 8;
					break;
					IL_0254:
					num8 = num4;
					num = 9;
					break;
				}
			}
		}

		private void ReportUnlockDayIfNeeded()
		{
			int num = 2;
			ActivityData activityData = default;
			int unlockDay = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					obj = activityData.Detail;
					goto IL_009c;
				default:
					unlockDay = m_UnlockDay;
					if (unlockDay <= 0)
					{
						return;
					}
					num = 4;
					break;
				case 4:
				{
					ActivityData data = m_Data;
					if (data == null)
					{
						activityData = data;
						num = 5;
					}
					else
					{
						activityData = data;
						num = 3;
					}
					break;
				}
				case 1:
					if (!NewSevenGuideActivityDataHelper.IsDayNew((ZoneActClientDetailInfo)(obj2), (unlockDay), (m_UnlockDay)))
					{
						return;
					}
					num = 0;
					break;
				case 5:
					obj = null;
					goto IL_009c;
				case 0:
					{
						((NewSevenGuideActivity)(this)).QueueDayReport((unlockDay));
						return;
					}
					IL_009c:
					obj2 = obj;
					num = 1;
					break;
				}
			}
		}

		private void ReportAllNewDaysIfNeeded()
		{
			int num = 1;
			ActivityData activityData = default;
			int num2 = default;
			ZoneActClientDetailInfo zoneActClientDetailInfo = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
				{
					ActivityData data = m_Data;
					if (data == null)
					{
						activityData = data;
						num = 2;
					}
					else
					{
						activityData = data;
						num = 4;
					}
					continue;
				}
				case 7:
					if (num2 > m_UnlockDay)
					{
						return;
					}
					num = 0;
					continue;
				case 2:
					obj = null;
					break;
				case 3:
					num2 += 1;
					goto IL_0055;
				case 6:
					zoneActClientDetailInfo = (ZoneActClientDetailInfo)obj2;
					num2 = 1;
					goto IL_0055;
				case 4:
					obj = activityData.Detail;
					break;
				case 0:
					if (NewSevenGuideActivityDataHelper.IsDayNew((ZoneActClientDetailInfo)(zoneActClientDetailInfo), (num2), (m_UnlockDay)))
					{
						num = 5;
						continue;
					}
					goto IL_00af;
				case 5:
					{
						((NewSevenGuideActivity)(this)).QueueDayReport((num2));
						goto IL_00af;
					}
					IL_00af:
					num = 3;
					continue;
					IL_0055:
					num = 7;
					continue;
				}
				obj2 = obj;
				num = 6;
			}
		}

		private void QueueDayReport(int day)
		{
						goto __obf_state_1119_default;
			__obf_state_1119_1:
				((ETTask)(((NewSevenGuideActivity)(this)).FlushReportsAsync())).Coroutine();
				return;
			__obf_state_1119_default:
				if (day > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1119_2;
				}
				return;
			__obf_state_1119_2:
				if (!m_PendingReportDays.Contains(day))
				{
					goto __obf_state_1119_3;
				}
				return;
			__obf_state_1119_3:
				m_PendingReportDays.Add(day);
				if (!m_Reporting)
				{
					goto __obf_state_1119_1;
				}
				return;


		}

		[AsyncStateMachine(typeof(<FlushReportsAsync>d__58))]
		private unsafe ETTask FlushReportsAsync()
		{
			<FlushReportsAsync>d__58 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnClaimClick>d__59))]
		private void OnClaimClick(int taskId)
		{
			<OnClaimClick>d__59 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.taskId = taskId;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		private void OnJumpClick(int jumpId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (jumpId <= 0)
					{
						return;
					}
					break;
				case 0:
					PanelOpenHelper.OpenPanel((jumpId));
					return;
				}
				num = 0;
			}
		}

		private bool CanClaim(int taskId)
		{
			int num = 8;
			ActivityData activityData = default;
			ZoneActClientDetailInfo zoneActClientDetailInfo = default;
			ActivityData activityData2 = default;
			object obj4 = default;
			object obj5 = default;
			int? num3 = default;
			RepeatedField<ZoneActTaskDataItemMsg> repeatedField = default;
			object obj = default;
			EnumComRewardStatus enumComRewardStatus = default;
			ZoneActTaskDataItemMsg current = default;
			while (true)
			{
				object obj2;
				object obj3;
				int? num2;
				switch (num)
				{
				case 3:
				{
					ZoneActClientDetailInfo detail = activityData.Detail;
					if (detail == null)
					{
						zoneActClientDetailInfo = detail;
						num = 4;
					}
					else
					{
						zoneActClientDetailInfo = detail;
						num = 9;
					}
					break;
				}
				default:
				{
					ActivityData data2 = m_Data;
					if (data2 == null)
					{
						activityData = data2;
						num = 5;
					}
					else
					{
						activityData = data2;
						num = 3;
					}
					break;
				}
				case 5:
					obj2 = null;
					goto IL_0140;
				case 7:
				{
					ActivityData data = m_Data;
					if (data == null)
					{
						activityData2 = data;
						obj4 = "[Act][Daily] 无活动详情，忽略领奖点击 actId={0} taskId={1}";
						num = 10;
					}
					else
					{
						activityData2 = data;
						obj4 = "[Act][Daily] 无活动详情，忽略领奖点击 actId={0} taskId={1}";
						num = 1;
					}
					break;
				}
				case 6:
					Log.LogWarning((string)(obj5), (num3), (taskId));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					obj2 = null;
					goto IL_0140;
				case 1:
					obj3 = obj4;
					num2 = activityData2.ActId;
					goto IL_016e;
				case 9:
					obj2 = ((ZoneActClientDetailInfo)(zoneActClientDetailInfo)).TaskList;
					goto IL_0140;
				case 10:
					obj3 = obj4;
					num2 = null;
					goto IL_016e;
				case 0:
					repeatedField = (RepeatedField<ZoneActTaskDataItemMsg>)obj;
					num = ((repeatedField == null) ? 7 : 2);
					break;
				case 2:
					{
						using (IEnumerator<ZoneActTaskDataItemMsg> enumerator = repeatedField.GetEnumerator())
						{
							while (true)
							{
								IL_0218:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 2:
										enumComRewardStatus = (EnumComRewardStatus)((ZoneActTaskDataItemMsg)(current)).Status;
										num = ((enumComRewardStatus == (EnumComRewardStatus)ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 4);
										continue;
									case 0:
										return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									case 4:
										Log.LogWarning((string)("[Act][Daily] 任务{0}不可领取 state={1}"), (taskId), (EnumComRewardStatus)((int)enumComRewardStatus));
										return (byte)(0) != 0;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 3;
											continue;
										}
										goto end_IL_018e;
									}
									current = enumerator.Current;
									if (((ZoneActTaskDataItemMsg)(current)).TaskId == taskId)
									{
										num = 2;
										continue;
									}
									goto IL_0218;
									continue;
									end_IL_018e:
									break;
								}
								break;
							}
						}
						switch (0)
						{
						default:
							Log.LogWarning((string)("[Act][Daily] 详情无该任务 taskId={0}"), (taskId));
							return (byte)(0) != 0;
						}
					}
					IL_0140:
					obj = obj2;
					num = 0;
					break;
					IL_016e:
					num3 = num2;
					obj5 = obj3;
					num = 6;
					break;
				}
			}
		}

		private ActivityCenterComponent GetActivityCenter()
		{
			return ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
		}
	}
}
