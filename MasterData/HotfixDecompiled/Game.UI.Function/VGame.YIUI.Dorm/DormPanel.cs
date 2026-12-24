namespace VGame.YIUI.Dorm
{
	public sealed class DormPanel : DormPanelBase, IYIUIOpen<cfg.ip_character.IPCharacterEnum>, IYIUIOpen, IYIUIOpen<cfg.ip_character.IPCharacterEnum, DormMainView>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<BackFromCharacterDetail>b__52_0>d : IAsyncStateMachine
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
						int num2 = ((num != 0) ? 1 : 3);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00bc;
							case 0:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<CharacterDetailsPanel>((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_00bc;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00bc:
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
			private struct <<OpenCharacterDetailPanel>b__51_0>d : IAsyncStateMachine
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
						int num2 = ((num == 0) ? 3 : 1);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<DormPanel>((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_00da;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00da;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00da:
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

			public static readonly <>c <>9 = new <>c();

			public static Func<ETTask> <>9__51_0;

			public static Func<ETTask> <>9__52_0;

			[AsyncStateMachine(typeof(<<OpenCharacterDetailPanel>b__51_0>d))]
			internal unsafe ETTask <OpenCharacterDetailPanel>b__51_0()
			{
				<<OpenCharacterDetailPanel>b__51_0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}

			[AsyncStateMachine(typeof(<<BackFromCharacterDetail>b__52_0>d))]
			internal unsafe ETTask <BackFromCharacterDetail>b__52_0()
			{
				<<BackFromCharacterDetail>b__52_0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass58_0
		{
			public cfg.ip_character.IPCharacterEnum ipFilter;

			public DormPanel <>4__this;

			public Dictionary<int, EnumComRewardStatus> statuses;

			internal bool <SortAwardRewards>b__0(IPCharacterData x)
			{
				return x.IP == ipFilter;
			}

			internal int <SortAwardRewards>b__1(cfg.ip_character.CFavorLevelReward a, cfg.ip_character.CFavorLevelReward b)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
					{
						int num2 = ((DormPanel)(<>4__this)).AwardClaimSortOrder((Dictionary<int, EnumComRewardStatus>)(statuses), (((cfg.ip_character.CFavorLevelReward)(a)).LevelID)).CompareTo(((DormPanel)(<>4__this)).AwardClaimSortOrder((Dictionary<int, EnumComRewardStatus>)(statuses), (((cfg.ip_character.CFavorLevelReward)(b)).LevelID)));
						if (num2 != 0)
						{
							return num2;
						}
						break;
					}
					case 0:
						return ((cfg.ip_character.CFavorLevelReward)(a)).LevelID.CompareTo(((cfg.ip_character.CFavorLevelReward)(b)).LevelID);
					}
					num = 0;
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <BackFromCharacterDetail>d__52 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormPanel dormPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 5 : 8);
					ETTask eTTask = default;
					int num4 = default;
					object obj2 = default;
					Func<ETTask> func2 = default;
					while (true)
					{
						int num3;
						object obj;
						Func<ETTask> func;
						switch (num2)
						{
						case 9:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<DormPanel, cfg.ip_character.IPCharacterEnum>((cfg.ip_character.IPCharacterEnum)((int)dormPanel._ipCharacterEnum), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0074;
						case 6:
							num3 = num4;
							obj = obj2;
							func = (<>c.<>9__52_0 = [AsyncStateMachine(typeof(<>c.<<BackFromCharacterDetail>b__52_0>d))] () =>
							{
								<>c.<<BackFromCharacterDetail>b__52_0>d obj3 = default;
								obj3.<>t__builder = ETAsyncTaskMethodBuilder.Create();
								obj3.<>1__state = -1;
								((ETAsyncTaskMethodBuilder*)((nint)(&obj3.<>t__builder)))->Start(ref obj3);
								return ((ETAsyncTaskMethodBuilder*)((nint)(&obj3.<>t__builder)))->Task;
							});
							goto IL_025a;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ee;
						case 4:
							eTTask = ((ETTask)(SystemStoryUtil.PlayDormitoryStory((cfg.ip_character.IPCharacterEnum)(num4), (string)(obj2), (Func<ETTask>)(func2)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00ee;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 1);
							continue;
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0074;
						case 2:
							num3 = (int)dormPanel._ipCharacterEnum;
							obj = "CommonLoadingPanel";
							func = <>c.<>9__52_0;
							if (func == null)
							{
								func2 = func;
								obj2 = obj;
								num4 = num3;
								num2 = 6;
								continue;
							}
							goto IL_025a;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_025a:
							func2 = func;
							obj2 = obj;
							num4 = num3;
							num2 = 4;
							continue;
							IL_0074:
							num2 = 3;
							continue;
							IL_00ee:
							num2 = 9;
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
		private struct <BackFromCharacterUnlockPanel>d__46 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public bool playAnyStory;

			public DormPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormPanel dormPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 4);
					object obj = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							obj = (playAnyStory ? "CommonLoadingPanel" : string.Empty);
							num2 = 1;
							continue;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
						{
							string text = (string)obj;
							((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<CharacterUnlockPanel>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).Coroutine();
							eTTask = ((ETTask)(SystemStoryUtil.PlayDormitoryStory((cfg.ip_character.IPCharacterEnum)((int)dormPanel._ipCharacterEnum), (string)(text), (Func<ETTask>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_013b;
						}
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_013b;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_013b:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CloseNavigationWithAnim>d__39 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormPanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormPanel dormPanel = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_0099;
					}
					int num2 = 1;
					List<ETTask> list = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (((GameObject)(((UnityEngine.Component)(((DormPanelBase)(dormPanel)).u_ComTxtPanelRectTransform)).gameObject)).activeSelf)
							{
								goto IL_0076;
							}
							goto end_IL_0034;
						case 0:
							<__taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
							break;
						}
						goto IL_0099;
						IL_0076:
						num2 = 0;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_0099:
					try
					{
						num2 = ((num != 0) ? 0 : 2);
						int num3 = default;
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 5:
								num2 = ((num3 < dormPanel._navBtns.Count) ? 4 : 3);
								continue;
							case 3:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 6;
									continue;
								}
								goto IL_00d3;
							case 4:
								list.Add(((btnItem)(dormPanel._navBtns[num3])).HideAnim());
								num3 += 1;
								goto IL_018e;
							default:
								num3 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_018e;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00d3;
							case 6:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									((DormPanel)(dormPanel)).SetNavigationVisible((((byte)(0))) != 0);
									break;
								}
								IL_018e:
								num2 = 5;
								continue;
								IL_00d3:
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
							case 0:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							default:
								if (num < 0)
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
					<__taskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__taskList>5__2 = default;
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
		private struct <HideAndCloseAwardList>d__82 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormPanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormPanel dormPanel = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_00e5;
					}
					int num2 = 0;
					List<ETTask> list = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (((GameObject)(((UnityEngine.Component)(((DormPanelBase)(dormPanel)).u_ComNode_AwardListRectTransform)).gameObject)).activeSelf)
							{
								goto IL_00d8;
							}
							goto end_IL_0034;
						case 1:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30030), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
							<__taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
							break;
						}
						goto IL_00e5;
						IL_00d8:
						num2 = 1;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_00e5:
					try
					{
						num2 = ((num == 0) ? 3 : 0);
						ETTask eTTask = default;
						Item_UnlockReward item_UnlockReward = default;
						int num3 = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_029e;
							case 5:
								list.Add(((Item_UnlockReward)(item_UnlockReward)).PlayHideAnimation());
								goto IL_02c2;
							case 2:
								item_UnlockReward = ((YIUILoopScroll<cfg.ip_character.CFavorLevelReward, Item_UnlockReward>)(dormPanel._awardLoop)).GetItemByIndex((num3), (((byte)(0))) != 0);
								if (item_UnlockReward != null)
								{
									num2 = 5;
									continue;
								}
								goto IL_02c2;
							case 7:
								num2 = ((num3 >= ((YIUILoopScroll<cfg.ip_character.CFavorLevelReward, Item_UnlockReward>)(dormPanel._awardLoop)).ItemCount) ? 1 : 2);
								continue;
							default:
								list.Add(((UIAnimationAdapter)(((DormPanelBase)(dormPanel)).u_ComUIAnimationAdapter)).Play((string)("UI_DormPanel_Node_AwardList_Hide"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
								num3 = 0;
								goto IL_0292;
							case 6:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 1:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 6;
									continue;
								}
								goto IL_029e;
							case 8:
								num3 += ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_0292;
							case 4:
								{
									((ETTask)(eTTask)).GetResult();
									((YIUILoopScroll<cfg.ip_character.CFavorLevelReward, Item_UnlockReward>)(dormPanel._awardLoop)).ClearSelect((((byte)(1))) != 0);
									((DormPanel)(dormPanel)).ResetAwardListState();
									((GameObject)(((UnityEngine.Component)(((DormPanelBase)(dormPanel)).u_ComNode_AwardListRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
									break;
								}
								IL_0292:
								num2 = 7;
								continue;
								IL_02c2:
								num2 = 8;
								continue;
								IL_029e:
								num2 = 4;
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
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							default:
								if (num < 0)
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
					<__taskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__taskList>5__2 = default;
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
		private struct <HideAndCloseCharacterScrollView>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormPanel dormPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = ((ETTask)(((BaseView)(((DormPanelBase)(dormPanel)).u_UIDormitoryView)).CloseAsync((((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0054;
						default:
							if (((UIBase)(((DormPanelBase)(dormPanel)).u_UIDormitoryView)).ActiveSelf)
							{
								num2 = 1;
								continue;
							}
							break;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0054;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((DormitoryView)(((DormPanelBase)(dormPanel)).u_UIDormitoryView)).ResetConfigure();
								((DormPanel)(dormPanel)).OnCharacterListViewClosed();
								break;
							}
							IL_0054:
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
		private struct <HideAndClosePropsScrollView>d__84 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormPanel <>4__this;

			private GameObject <go>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormPanel dormPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((DormPanelBase)(dormPanel)).u_ComUIAnimationAdapter_1)).Play((string)("UI_DormPanel_PropsScrollView_Hide"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0194;
						default:
							<go>5__2 = ((UnityEngine.Component)(((DormPanelBase)(dormPanel)).u_ComPropsScrollViewRectTransform)).gameObject;
							if (!((GameObject)(<go>5__2)).activeSelf)
							{
								break;
							}
							num2 = 3;
							continue;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0194;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								((GameObject)(<go>5__2)).SetActive((((byte)(0))) != 0);
								break;
							}
							IL_0194:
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
					<go>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<go>5__2 = null;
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
		private struct <HideForReviewPlay>d__86 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormPanel dormPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (dormPanel._hiddenForReview)
							{
								break;
							}
							num2 = 3;
							continue;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d5;
						case 3:
							dormPanel._hiddenForReview = (byte)(1) != 0;
							((DormPanel)(dormPanel)).SetActiveForReview((((byte)(0))) != 0);
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00d5;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00d5:
							num2 = 4;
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
		private struct <OnCloseTween>d__31 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormPanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList1>5__2;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList2>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormPanel dormPanel = <>4__this;
				try
				{
					int num2 = 1;
					List<ETTask> list = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							<__taskList1>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
							break;
						default:
							if ((uint)num > (uint)(1))
							{
								goto IL_0070;
							}
							break;
						}
						break;
						IL_0070:
						num2 = 0;
					}
					try
					{
						num2 = ((num == 0) ? 4 : 1);
						ETTask eTTask = default;
						List<ETTask> list2 = default;
						while (true)
						{
							switch (num2)
							{
							case 4:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01cd;
							case 0:
								((ETTask)(eTTask)).GetResult();
								<__taskList2>5__3 = VGame.Core.Pool.ListPool<ETTask>.Get(out list2);
								break;
							default:
								if (num != (1))
								{
									num2 = 3;
									continue;
								}
								break;
							case 3:
								list.Add(((DormPanel)(dormPanel)).HideAndCloseCharacterScrollView());
								list.Add(((DormPanel)(dormPanel)).HideAndCloseAwardList());
								list.Add(((DormPanel)(dormPanel)).HideAndClosePropsScrollView());
								list.Add(((DormPanel)(dormPanel)).CloseNavigationWithAnim());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_01cd;
							case 2:
								{
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								}
								IL_01cd:
								num2 = 0;
								continue;
							}
							break;
						}
						try
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								case 4:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0364;
								case 3:
									list2.Add(((Panel_Back)(((DormPanelBase)(dormPanel)).u_UIPanel_Back)).PlayHideAnim());
									list2.Add(((Animator)(((DormPanelBase)(dormPanel)).u_ComDormPanelAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
									eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list2)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 2;
										continue;
									}
									goto IL_0364;
								case 2:
									num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								default:
									num2 = ((num == (1)) ? 4 : 3);
									continue;
								case 1:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_0364:
									num2 = 1;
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
										goto IL_03a9;
									}
									break;
								case 1:
									((IDisposable)<__taskList2>5__3/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_03a9:
								num2 = 1;
							}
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
								((IDisposable)<__taskList1>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							default:
								if (num < 0)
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
					<>1__state = -2;
					<__taskList1>5__2 = default;
					<__taskList2>5__3 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<__taskList1>5__2 = default;
				<__taskList2>5__3 = default;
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
		private struct <OnEventClickCharacter>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormPanel dormPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((DormPanel)(dormPanel)).OpenCharacterDetailPanel())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0063;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0063;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fc;
						case 5:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 2);
							continue;
						case 2:
							((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).LeaveSystem((ESystemType)(3));
							eTTask = ((ETTask)(((DormPanel)(dormPanel)).HideAndCloseCharacterScrollView())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00fc;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0063:
							num2 = 4;
							continue;
							IL_00fc:
							num2 = 7;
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
		private struct <OnEventClickEnterStoryAction>d__49 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormPanel dormPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<DormStoryPanel, cfg.ip_character.IPCharacterEnum>((cfg.ip_character.IPCharacterEnum)((int)dormPanel._ipCharacterEnum), (EWindowOpenOption)(0)))).Coroutine();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_011a;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011a;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_011a:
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
		private struct <OnOpen>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DormPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormPanel dormPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 5);
					IPCharacterData iPCharacterData = default;
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							iPCharacterData = ((CharacterComponent)(((Entity)(YIUIComponent.ClientScene)).CharacterComp())).GetUnlockedIPCharacter((Func<IPCharacterData, bool>)(null));
							num2 = ((iPCharacterData == null) ? 4 : 2);
							continue;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							flag = (byte)(0) != 0;
							break;
						case 2:
							eTTask = ((ETTask<bool>)(((DormPanel)(dormPanel)).OnOpen((cfg.ip_character.IPCharacterEnum)((int)iPCharacterData.IP)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0113;
						case 5:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0113;
						case 3:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0113:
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
		private struct <OnOpen>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DormPanel <>4__this;

			public cfg.ip_character.IPCharacterEnum p1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormPanel dormPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 3 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fb;
						default:
							dormPanel._ipCharacterEnum = p1;
							eTTask = ((ETTask)(((DormPanel)(dormPanel)).RefreshUnlockedCharacterDetailsAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00fb;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((UIBase)(((DormPanelBase)(dormPanel)).u_UIDormitoryView)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								((DormPanel)(dormPanel)).BuildAwardData((cfg.ip_character.IPCharacterEnum)((int)dormPanel._ipCharacterEnum));
								((DormPanel)(dormPanel)).ApplyAwardContent();
								((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_UpdateCharaSelectDromEntra
								{
									IPCharacterEnum = dormPanel._ipCharacterEnum
								}));
								((DormPanel)(dormPanel)).UpdateCharacterInfo((cfg.ip_character.IPCharacterEnum)((int)dormPanel._ipCharacterEnum));
								((DormPanel)(dormPanel)).UpdateRedDot();
								((DormPanel)(dormPanel)).UpdateRoles();
								((DormPanel)(dormPanel)).SetMainView((DormMainView)(0));
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00fb:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <OnOpen>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DormPanel <>4__this;

			public cfg.ip_character.IPCharacterEnum p1;

			public DormMainView p2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormPanel dormPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask<bool>)(((BasePanel)(dormPanel)).Open((cfg.ip_character.IPCharacterEnum)((int)p1)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0050;
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask<bool>)(eTTask)).GetResult();
								((DormPanel)(dormPanel)).SetMainView((DormMainView)((int)p2));
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0050:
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <OnOpenTween>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormPanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormPanel dormPanel = <>4__this;
				try
				{
					int num2 = 1;
					List<ETTask> list = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							<__taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
							break;
						default:
							if ((uint)num > (uint)(1))
							{
								goto IL_0070;
							}
							break;
						}
						break;
						IL_0070:
						num2 = 0;
					}
					try
					{
						num2 = ((num == 0) ? 2 : 0);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 5:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 8:
								((ETTask)(eTTask)).GetResult();
								if (GuideTriggerService.RunningGuideId == 2200011)
								{
									num2 = 4;
									break;
								}
								goto end_IL_0083;
							case 3:
								list.Add(((Panel_Back)(((DormPanelBase)(dormPanel)).u_UIPanel_Back)).PlayShowAnim());
								list.Add(((Animator)(((DormPanelBase)(dormPanel)).u_ComDormPanelAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0));
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 5;
									break;
								}
								goto IL_029a;
							case 7:
								((ETTask)(eTTask)).GetResult();
								goto end_IL_0083;
							case 6:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_02e0;
							case 4:
								eTTask = ((ETTask)(((DormPanel)(dormPanel)).WaitGuideAwardButtonReadyAsync())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									break;
								}
								goto IL_02e0;
							case 1:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 6);
								break;
							case 2:
								{
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_029a;
								}
								IL_029a:
								num2 = 8;
								break;
								IL_02e0:
								num2 = 7;
								break;
							}
							continue;
							end_IL_0083:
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
									goto IL_032e;
								}
								break;
							case 1:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_032e:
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
					<__taskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<__taskList>5__2 = default;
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
		private struct <OpenAwardListAsync>d__83 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormPanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <>7__wrap1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormPanel dormPanel = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_0137;
					}
					int num2 = 0;
					ETTask item = default;
					List<ETTask> list = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							((YIUILoopScroll<cfg.ip_character.CFavorLevelReward, Item_UnlockReward>)(dormPanel._awardLoop)).SetDataRefresh((IList<cfg.ip_character.CFavorLevelReward>)(dormPanel._awardRewards));
							((DormPanel)(dormPanel)).ApplyAwardContent();
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30029), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							item = ((DormPanel)(dormPanel)).PlayAwardListShow();
							<>7__wrap1 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
							break;
						default:
						{
							bool flag = ((GameObject)(((UnityEngine.Component)(((DormPanelBase)(dormPanel)).u_ComNode_AwardListRectTransform)).gameObject)).activeSelf;
							((GameObject)(((UnityEngine.Component)(((DormPanelBase)(dormPanel)).u_ComNode_AwardListRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
							if (!flag)
							{
								goto IL_012a;
							}
							goto end_IL_0037;
						}
						}
						goto IL_0137;
						IL_012a:
						num2 = 1;
						continue;
						end_IL_0037:
						break;
					}
					goto end_IL_002b;
					IL_0137:
					try
					{
						num2 = ((num == 0) ? 5 : 8);
						int num3 = default;
						ETTask eTTask = default;
						Item_UnlockReward item_UnlockReward = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								num3 += 1;
								goto IL_029a;
							default:
								list.Add(item);
								num3 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_029a;
							case 5:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_02d5;
							case 3:
								item_UnlockReward = ((YIUILoopScroll<cfg.ip_character.CFavorLevelReward, Item_UnlockReward>)(dormPanel._awardLoop)).GetItemByIndex((num3), (((byte)(0))) != 0);
								if (item_UnlockReward != null)
								{
									num2 = 2;
									continue;
								}
								goto IL_0185;
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 4:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_02d5;
							case 6:
								num2 = ((num3 >= ((YIUILoopScroll<cfg.ip_character.CFavorLevelReward, Item_UnlockReward>)(dormPanel._awardLoop)).ItemCount) ? 4 : 3);
								continue;
							case 2:
								list.Add(((Item_UnlockReward)(item_UnlockReward)).PlayShowAnimation());
								goto IL_0185;
							case 7:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_02d5:
								num2 = 7;
								continue;
								IL_029a:
								num2 = 6;
								continue;
								IL_0185:
								num2 = 1;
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
									goto IL_0323;
								}
								break;
							case 1:
								((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0323:
							num2 = 1;
						}
					}
					switch (0)
					{
					default:
						<>7__wrap1 = default;
						break;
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
		private struct <OpenCharacterDetailPanel>d__51 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormPanel CS$<>8__locals4 = <>4__this;
				try
				{
					int num2 = num switch
					{
						0 => 12, 
						1 => 3, 
						2 => 4, 
						_ => 5, 
					};
					ETTask<bool> eTTask2 = default;
					int num3 = default;
					object obj = default;
					ETTask eTTask = default;
					Func<ETTask> func = default;
					while (true)
					{
						int num4;
						object obj2;
						Func<ETTask> func2;
						switch (num2)
						{
						default:
							eTTask2 = ((ETTask<bool>)(((CharacterComponent)(((Entity)(YIUIComponent.ClientScene)).CharacterComp())).RequestCharacterDetailInfo((cfg.ip_character.IPCharacterEnum)((int)CS$<>8__locals4._ipCharacterEnum)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00c2;
						case 9:
							if (((ETTask<bool>)(eTTask2)).GetResult())
							{
								num2 = 1;
								continue;
							}
							break;
						case 0:
							num4 = num3;
							obj2 = obj;
							func2 = (<>c.<>9__51_0 = [AsyncStateMachine(typeof(<>c.<<OpenCharacterDetailPanel>b__51_0>d))] () =>
							{
								<>c.<<OpenCharacterDetailPanel>b__51_0>d obj3 = default;
								obj3.<>t__builder = ETAsyncTaskMethodBuilder.Create();
								obj3.<>1__state = -1;
								((ETAsyncTaskMethodBuilder*)((nint)(&obj3.<>t__builder)))->Start(ref obj3);
								return ((ETAsyncTaskMethodBuilder*)((nint)(&obj3.<>t__builder)))->Task;
							});
							goto IL_0340;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02fe;
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<CharacterDetailsPanel, int, bool, System.Action, string>(((int)CS$<>8__locals4._ipCharacterEnum), (((byte)(1))) != 0, (System.Action)((System.Action)(() =>
							{
								((ETTask)(((DormPanel)(CS$<>8__locals4)).BackFromCharacterDetail())).Coroutine();
							})), (string)("DormPanel"), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_027f;
						case 10:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_027f;
						case 12:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c2;
						case 1:
							num4 = (int)CS$<>8__locals4._ipCharacterEnum;
							obj2 = "CommonLoadingPanel";
							func2 = <>c.<>9__51_0;
							if (func2 == null)
							{
								func = func2;
								obj = obj2;
								num3 = num4;
								num2 = 0;
								continue;
							}
							goto IL_0340;
						case 11:
							eTTask = ((ETTask)(SystemStoryUtil.PlayCharacterDetailStory((cfg.ip_character.IPCharacterEnum)(num3), (string)(obj), (Func<ETTask>)(func)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_02fe;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00c2:
							num2 = 9;
							continue;
							IL_027f:
							num2 = 2;
							continue;
							IL_02fe:
							num2 = 8;
							continue;
							IL_0340:
							func = func2;
							obj = obj2;
							num3 = num4;
							num2 = 11;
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
		private struct <OpenCharacterListAsync>d__77 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormPanel dormPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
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
							eTTask = ((ETTask<bool>)(((BaseView)(((DormPanelBase)(dormPanel)).u_UIDormitoryView)).Open())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0091;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0091;
						case 0:
							{
								((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0091:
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
		private struct <PlayAwardListShow>d__80 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormPanel dormPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((DormPanelBase)(dormPanel)).u_ComUIAnimationAdapter)).Play((string)("UI_DormPanel_Node_AwardList_Show"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(1))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_004d;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004d;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_004d:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayDormStory>d__70 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormPanel <>4__this;

			public cfg.ip_character.IPCharacterEnum ipCharacterEnum;

			private object <>7__wrap1;

			private int <>7__wrap2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormPanel dormPanel = <>4__this;
				try
				{
					int num2 = 0;
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					object obj2 = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							if (num != 3)
							{
								num2 = 1;
								continue;
							}
							num2 = 0;
							break;
						default:
							if ((uint)num > (uint)2)
							{
								num2 = 2;
								continue;
							}
							goto IL_009d;
						case 1:
							{
								<>7__wrap1 = null;
								<>7__wrap2 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_009d;
							}
							IL_009d:
							try
							{
								num2 = num switch
								{
									1 => 2, 
									0 => 7, 
									2 => 4, 
									_ => 8, 
								};
								while (true)
								{
									switch (num2)
									{
									case 7:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_0146;
									default:
										eTTask = ((ETTask)(((BaseWindow)(dormPanel)).OnCloseTween())).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 10;
											continue;
										}
										goto IL_0146;
									case 6:
										((ETTask)(eTTask)).GetResult();
										eTTask = ((ETTask)(SystemStoryUtil.PlayDormitoryStory((cfg.ip_character.IPCharacterEnum)((int)ipCharacterEnum), (string)(((TbLoadingCONST)(((Tables)(CfgManager.tables)).TbLoadingCONST)).DormitoryCharacterSwitchLoading), (Func<ETTask>)(null)))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 5;
											continue;
										}
										goto IL_01ff;
									case 1:
										((ETTask)(eTTask)).GetResult();
										eTTask2 = ((ETTask<bool>)(((CharacterComponent)(((Entity)(YIUIComponent.ClientScene)).CharacterComp())).RequestCharacterDetailInfo((cfg.ip_character.IPCharacterEnum)((int)ipCharacterEnum)))).GetAwaiter();
										if (!((ETTask<bool>)(eTTask2)).IsCompleted)
										{
											num2 = 3;
											continue;
										}
										goto IL_0100;
									case 10:
										num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
										return;
									case 5:
										num = (<>1__state = 1);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
										return;
									case 4:
										eTTask2 = (ETTask<bool>)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_0100;
									case 3:
										num = (<>1__state = 2);
										<>u__1 = eTTask2;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
										return;
									case 9:
										if (((ETTask<bool>)(eTTask2)).GetResult())
										{
											num2 = 0;
											continue;
										}
										break;
									case 0:
										((DormPanel)(dormPanel)).UpdateCharacterInfo((cfg.ip_character.IPCharacterEnum)((int)ipCharacterEnum));
										((DormPanel)(dormPanel)).BuildAwardData((cfg.ip_character.IPCharacterEnum)((int)ipCharacterEnum));
										break;
									case 2:
										{
											eTTask = (ETTask)<>u__1;
											<>u__1 = null;
											num = (<>1__state = -1);
											goto IL_01ff;
										}
										IL_0146:
										num2 = 6;
										continue;
										IL_0100:
										num2 = 9;
										continue;
										IL_01ff:
										num2 = 1;
										continue;
									}
									break;
								}
							}
							catch (object obj)
							{
								obj2 = 0 switch
								{
									_ => <>7__wrap1 = obj, 
								};
							}
							num2 = 6;
							break;
						}
						break;
					}
					Exception source = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
						{
							Exception obj3 = obj2 as Exception;
							if (obj3 == null)
							{
								source = obj3;
								num2 = 7;
							}
							else
							{
								source = obj3;
								num2 = 2;
							}
							continue;
						}
						case 4:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_04c5;
						case 2:
							ExceptionDispatchInfo.Capture(source).Throw();
							goto IL_03f6;
						case 7:
							throw obj2;
						case 1:
							((ETTask)(eTTask)).GetResult();
							obj2 = <>7__wrap1;
							if (obj2 != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_03f6;
						default:
							eTTask = ((ETTask)(((BaseWindow)(dormPanel)).OnOpenTween())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_04c5;
						case 3:
							{
								<>7__wrap1 = null;
								break;
							}
							IL_03f6:
							num2 = 3;
							continue;
							IL_04c5:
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
		private struct <PlayPropsScrollViewShow>d__81 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormPanel dormPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d0;
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((DormPanelBase)(dormPanel)).u_ComUIAnimationAdapter_1)).Play((string)("UI_DormPanel_PropsScrollView_Show"), (((byte)(1))) != 0, (0), (((byte)(1))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00d0;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00d0:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RefreshUnlockedCharacterDetailsAsync>d__67 : IAsyncStateMachine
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
					CharacterComponent characterComponent = default;
					List<int> list = default;
					int num2;
					if (num != 0)
					{
						switch (0)
						{
						}
						characterComponent = ((Entity)(YIUIComponent.ClientScene)).CharacterComp();
						list = new List<int>();
						IEnumerator<IPCharacterData> enumerator = ((CharacterComponent)(characterComponent)).GetUnlockedIPCharacters((Func<IPCharacterData, bool>)(null)).GetEnumerator();
						try
						{
							while (true)
							{
								IL_00b9:
								num2 = 1;
								while (true)
								{
									switch (num2)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_007c;
										}
										num2 = 0;
										continue;
									}
									IPCharacterData current = enumerator.Current;
									list.Add((int)current.IP);
									goto IL_00b9;
									continue;
									end_IL_007c:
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
								if (num < 0)
								{
									enumerator?.Dispose();
								}
								break;
							}
						}
						num2 = 2;
					}
					else
					{
						num2 = 3;
					}
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if (list.Count == 0)
							{
								break;
							}
							num2 = 1;
							continue;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_015e;
						case 1:
							eTTask = ((ETTask<bool>)(((CharacterComponent)(characterComponent)).RequestCharacterDetailInfoList((List<int>)(list)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_015e;
						case 0:
							{
								((ETTask<bool>)(eTTask)).GetResult();
								DormRedPointHelper.RefreshEntrance();
								break;
							}
							IL_015e:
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
		private struct <ShowAfterReviewPlay>d__87 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormPanel dormPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							((DormPanel)(dormPanel)).SetActiveForReview((((byte)(1))) != 0);
							dormPanel._hiddenForReview = (byte)(0) != 0;
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0106;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0106;
						default:
							if (dormPanel._hiddenForReview)
							{
								num2 = 1;
								continue;
							}
							break;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0106:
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
		private struct <WaitGuideAwardButtonReadyAsync>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private int <elapsed>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 5 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_025d;
						case 6:
							num2 = ((<elapsed>5__2 < 5000) ? 8 : 9);
							continue;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0112;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							((ETTask)(eTTask)).GetResult();
							<elapsed>5__2 += 100;
							goto IL_016e;
						case 2:
							((ETTask)(eTTask)).GetResult();
							<elapsed>5__2 = 0;
							goto IL_016e;
						case 0:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((100), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0112;
						case 8:
							if (!DormPanel.IsGuideAwardButtonReady())
							{
								num2 = 11;
								continue;
							}
							break;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_025d;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 7 : 4);
							continue;
						case 9:
							{
								Log.Warning((string)("[新手引导] 宿舍奖励按钮在超时内仍未就绪，继续 2200011"));
								break;
							}
							IL_0112:
							num2 = 10;
							continue;
							IL_025d:
							num2 = 2;
							continue;
							IL_016e:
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

		private cfg.ip_character.IPCharacterEnum _ipCharacterEnum;

		private YIUILoopScroll<cfg.ip_character.CFavorLevelReward, Item_UnlockReward> _awardLoop;

		private readonly List<cfg.ip_character.CFavorLevelReward> _awardRewards = new List<cfg.ip_character.CFavorLevelReward>();

		private DormMainView _mainView;

		private bool _keepNavigationWhenBack;

		private bool _navWasOpen;

		private readonly List<btnItem> _navBtns = new List<btnItem>();

		private bool _hiddenForReview;

		private bool _skipLifecycleForReview;

		private const int Play_ui_system_common_list_expansion = 30029;

		private const int Play_ui_system_common_list_hide = 30030;

		private const int AwardBottomAlignMaxCount = 5;

		private const int GuideAwardButtonReadyTimeoutMs = 5000;

		private const int GuideAwardButtonReadyPollMs = 100;

		private const string GuideAwardButtonPath = "UIRoot/Back/Node_Award/btnAward";

		private const string AwardListShowAnim = "UI_DormPanel_Node_AwardList_Show";

		private const string AwardListHideAnim = "UI_DormPanel_Node_AwardList_Hide";

		private const string PropsScrollViewShowAnim = "UI_DormPanel_PropsScrollView_Show";

		private const string PropsScrollViewHideAnim = "UI_DormPanel_PropsScrollView_Hide";

		public RectTransform AwardListViewport
		{
			get
			{
								goto __obf_state_700_default;
				__obf_state_700_1:
					if (((GameObject)(((UnityEngine.Component)(((DormPanelBase)(this)).u_ComContentRectTransform)).gameObject)).activeInHierarchy)
					{
						goto __obf_state_700_2;
					}
					goto IL_0045;
				__obf_state_700_default:
					if ((UnityEngine.Object)(((DormPanelBase)(this)).u_ComContentRectTransform) != (UnityEngine.Object)(null))
					{
						goto __obf_state_700_1;
					}
					goto IL_0045;
				__obf_state_700_2:
					{
						return ((DormPanelBase)(this)).u_ComAwardScrollVerticalRectTransform;
					}
				IL_0045:
					return null;


			}
		}

		protected override void Initialize()
		{
			((TMP_Text)(((DormPanelBase)(this)).u_ComText_TitleTextMeshProUGUI)).text = (string)(Lang.GetText((300603), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
			((UIBase)(((DormPanelBase)(this)).u_UIDormitoryView)).SetActive((((byte)(0))) != 0);
			_awardLoop = new YIUILoopScroll<cfg.ip_character.CFavorLevelReward, Item_UnlockReward>(((DormPanelBase)(this)).u_ComAwardScrollVerticalLoopVerticalScrollRect, AwardItemRenderer);
			((UnityEngine.Events.UnityEvent)(((Button)(((DormPanelBase)(this)).u_ComBtnAddUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickAdd)));
			((UIBase)(((Panel_BackBase)(((DormPanelBase)(this)).u_UIPanel_Back)).u_UIBtn_Menu)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((Panel_Back)(((DormPanelBase)(this)).u_UIPanel_Back)).SetClickBack((System.Action)(new System.Action(OnClickBack)));
			((GameObject)(((UnityEngine.Component)(((DormPanelBase)(this)).u_ComNatigationScrollViewRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((DormPanel)(this)).PrepareClickArea();
		}

		protected override void OnEnable()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_DormitoryCharacterDataChanged>)(new Action<Evt_UI_DormitoryCharacterDataChanged>(OnCharacterDataChanged)), (((byte)(0))) != 0);
					((DormPanel)(this)).UpdateRedDot();
					((DormPanel)(this)).UpdateRoles();
					((DormPanel)(this)).ResetAwardListState();
					((DormPanel)(this)).UpdateViewButtonState();
					num = (_keepNavigationWhenBack ? 0 : 1);
					break;
				default:
					if (!_skipLifecycleForReview)
					{
						num = 3;
						break;
					}
					return;
				case 0:
					((DormPanel)(this)).SetNavigationVisible(((_navWasOpen ? ((byte)1) : ((byte)0))) != 0);
					_keepNavigationWhenBack = (byte)(0) != 0;
					return;
				case 1:
					((DormPanel)(this)).SetNavigationVisible((((byte)(0))) != 0);
					return;
				}
			}
		}

		protected override void OnDisable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_skipLifecycleForReview)
					{
						return;
					}
					break;
				case 1:
					_hiddenForReview = (byte)(0) != 0;
					((ETTask)(((DormPanel)(this)).HideAndCloseCharacterScrollView())).Coroutine();
					((ETTask)(((DormPanel)(this)).HideAndCloseAwardList())).Coroutine();
					((ETTask)(((DormPanel)(this)).HideAndClosePropsScrollView())).Coroutine();
					((GameObject)(((UnityEngine.Component)(((DormPanelBase)(this)).u_ComClickAreaRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_DormitoryCharacterDataChanged>)(new Action<Evt_UI_DormitoryCharacterDataChanged>(OnCharacterDataChanged)));
					return;
				}
				num = 1;
			}
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<OnOpen>d__23))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__24))]
		public unsafe ETTask<bool> OnOpen(cfg.ip_character.IPCharacterEnum p1)
		{
			<OnOpen>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__25))]
		public unsafe ETTask<bool> OnOpen(cfg.ip_character.IPCharacterEnum p1, DormMainView p2)
		{
			<OnOpen>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.p2 = p2;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnClose()
		{
			((BaseWindow)(this)).OnClose();
			((DataAnalysisComponent)(((Entity)(YIUIComponent.ClientScene)).DataAnalysisComp())).ClosePanelTimeLog((string)("DormPanel"));
			_keepNavigationWhenBack = (byte)(0) != 0;
			_navWasOpen = (byte)(0) != 0;
		}

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).EnterSystem((ESystemType)(3));
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__28))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<WaitGuideAwardButtonReadyAsync>d__29))]
		private unsafe ETTask WaitGuideAwardButtonReadyAsync()
		{
			<WaitGuideAwardButtonReadyAsync>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool IsGuideAwardButtonReady()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 2:
					return (UnityEngine.Object)(NewbieGuideLocator.FindTargetRect((string)("DormPanel"), (string)("UIRoot/Back/Node_Award/btnAward"))) != (UnityEngine.Object)(null);
				}
				num = ((!((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened((string)("DormPanel"), (((byte)(1))) != 0)) ? 1 : 2);
			}
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__31))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__31 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnClickBack()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).CloseTopPanelInPanelStackAsync((((byte)(1))) != 0, (((byte)(0))) != 0))).Coroutine();
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).LeaveSystem((ESystemType)(3));
		}

		protected override void OnEventClickCharacterAction()
		{
			((ETTask)(((DormPanel)(this)).OnEventClickCharacter())).Coroutine();
		}

		[AsyncStateMachine(typeof(<OnEventClickCharacter>d__34))]
		private unsafe ETTask OnEventClickCharacter()
		{
			<OnEventClickCharacter>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<HideAndCloseCharacterScrollView>d__35))]
		private unsafe ETTask HideAndCloseCharacterScrollView()
		{
			<HideAndCloseCharacterScrollView>d__35 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventClickNatigationAction()
		{
			((DormPanel)(this)).ToggleNavigation();
		}

		private void ToggleNavigation()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ETTask)(((DormPanel)(this)).CloseNavigationWithAnim())).Coroutine();
					return;
				default:
					num = (((GameObject)(((UnityEngine.Component)(((DormPanelBase)(this)).u_ComTxtPanelRectTransform)).gameObject)).activeSelf ? 1 : 2);
					break;
				case 2:
					((DormPanel)(this)).SetNavigationVisible((((byte)(1))) != 0);
					return;
				}
			}
		}

		private void SetNavigationVisible(bool visible)
		{
			int num = 3;
			Btn_Menu btn_Menu3 = default;
			Btn_Menu btn_Menu = default;
			int num2 = default;
			while (true)
			{
				Btn_Menu btn_Menu2;
				int num3;
				switch (num)
				{
				case 0:
					btn_Menu2 = btn_Menu3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00a6;
				case 1:
					btn_Menu2 = btn_Menu3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00a6;
				case 2:
					{
						((Btn_Menu)(btn_Menu)).SetState((Btn_MenuBase.EBtnState)(num2));
						return;
					}
					IL_00a6:
					num2 = num3;
					btn_Menu = btn_Menu2;
					num = 2;
					continue;
				}
				((GameObject)(((UnityEngine.Component)(((DormPanelBase)(this)).u_ComTxtPanelRectTransform)).gameObject)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
				Btn_Menu btn_Menu4 = ((Panel_BackBase)(((DormPanelBase)(this)).u_UIPanel_Back)).u_UIBtn_Menu;
				if (!visible)
				{
					btn_Menu3 = btn_Menu4;
					num = 1;
				}
				else
				{
					btn_Menu3 = btn_Menu4;
					num = 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<CloseNavigationWithAnim>d__39))]
		private unsafe ETTask CloseNavigationWithAnim()
		{
			<CloseNavigationWithAnim>d__39 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventClickFavorabilityAction()
		{
			((DormPanel)(this)).OnClickAdd();
		}

		protected override void OnEventOnAwardListAction()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
			{
				Key = "u_EventOnAwardList"
			}));
			((DormPanel)(this)).OnClickAward();
		}

		private void OnClickAward()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((_mainView != (DormMainView)3) ? 1 : 0);
					break;
				case 1:
					((DormPanel)(this)).SetMainView((DormMainView)(3));
					((DormPanel)(this)).ResetAwardListState();
					return;
				case 0:
					((DormPanel)(this)).SetMainView((DormMainView)(ExprUtility.Multiply((-1691519837), (0))));
					return;
				}
			}
		}

		private void OnClickAdd()
		{
			((DormPanel)(this)).OnClickProps();
		}

		private void OnClickProps()
		{
			int num = 1;
			DormPanel dormPanel3 = default;
			DormPanel dormPanel = default;
			int num2 = default;
			while (true)
			{
				DormPanel dormPanel2;
				int num3;
				switch (num)
				{
				case 0:
					dormPanel2 = dormPanel3;
					num3 = 0;
					goto IL_0073;
				case 3:
					dormPanel2 = dormPanel3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0073;
				case 2:
					{
						((DormPanel)(dormPanel)).SetMainView((DormMainView)(num2));
						return;
					}
					IL_0073:
					num2 = num3;
					dormPanel = dormPanel2;
					num = 2;
					continue;
				}
				if (_mainView != (DormMainView)(1))
				{
					dormPanel3 = this;
					num = 3;
				}
				else
				{
					dormPanel3 = this;
					num = 0;
				}
			}
		}

		protected override void OnEventClickCharacterListAction()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!((UIBase)(((DormPanelBase)(this)).u_UIDormitoryView)).ActiveSelf) ? 0 : 1);
					break;
				case 1:
					((DormPanel)(this)).SetMainView((DormMainView)(0));
					return;
				case 0:
					((DormPanel)(this)).SetMainView((DormMainView)(2));
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<BackFromCharacterUnlockPanel>d__46))]
		private unsafe ETTask BackFromCharacterUnlockPanel(bool playAnyStory)
		{
			<BackFromCharacterUnlockPanel>d__46 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.playAnyStory = playAnyStory;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void HomeFromCharacterUnlockPanel(bool playAnyStory)
		{
			Scene clientScene = YIUIComponent.ClientScene;
			TraceRt.ViewEnter((ExprUtility.Multiply((136370693), (-2112676241))));
			ETTask eTTask = SystemDomainChangeHelper.GotoLobbyAsync((Scene)(clientScene), (string)(""));
			TraceRt.ViewExit();
			((ETTask)(eTTask)).Coroutine();
		}

		protected override void OnEventCloseStoryAction()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 3:
					((DormPanel)(this)).OnClickAward();
					return;
				case 2:
					((GameObject)(((UnityEngine.Component)(((DormPanelBase)(this)).u_ComClickAreaRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num = ((_mainView != (DormMainView)3) ? 0 : 3);
					break;
				case 1:
					if (_mainView != (DormMainView)(1))
					{
						return;
					}
					goto IL_008d;
				default:
					if (_mainView != (DormMainView)3)
					{
						num = 1;
						break;
					}
					goto IL_008d;
				case 0:
					{
						((DormPanel)(this)).OnClickProps();
						return;
					}
					IL_008d:
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnEventClickEnterStoryAction>d__49))]
		protected unsafe override ETTask OnEventClickEnterStoryAction()
		{
			<OnEventClickEnterStoryAction>d__49 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void UpdateRoles()
		{
			((DormitoryView)(((DormPanelBase)(this)).u_UIDormitoryView)).RefreshData((cfg.ip_character.IPCharacterEnum)((int)_ipCharacterEnum));
		}

		[AsyncStateMachine(typeof(<OpenCharacterDetailPanel>d__51))]
		private unsafe ETTask OpenCharacterDetailPanel()
		{
			<OpenCharacterDetailPanel>d__51 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<BackFromCharacterDetail>d__52))]
		private unsafe ETTask BackFromCharacterDetail()
		{
			<BackFromCharacterDetail>d__52 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void BuildAwardData(cfg.ip_character.IPCharacterEnum ipFilter)
		{
			switch (0)
			{
			default:
			{
				_awardRewards.Clear();
				List<cfg.ip_character.CFavorLevelReward>.Enumerator enumerator = ((cfg.ip_character.TbCharacterFavorRewardList)(((Tables)(CfgManager.tables)).TbCharacterFavorRewardList)).DataList.GetEnumerator();
				int num;
				try
				{
					cfg.ip_character.CFavorLevelReward current = default;
					while (true)
					{
						IL_0069:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								_awardRewards.Add(current);
								break;
							case 2:
								if (((cfg.ip_character.CFavorLevelReward)(current)).RewardID != 0)
								{
									num = 1;
									continue;
								}
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0051;
								}
								num = 3;
								continue;
							default:
								current = enumerator.Current;
								if (((cfg.ip_character.CFavorLevelReward)(current)).IPID == ipFilter)
								{
									num = 2;
									continue;
								}
								break;
							}
							goto IL_0069;
							continue;
							end_IL_0051:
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
				while (true)
				{
					switch (num)
					{
					default:
						((DormPanel)(this)).SortAwardRewards((cfg.ip_character.IPCharacterEnum)((int)ipFilter));
						if (!((GameObject)(((UnityEngine.Component)(((DormPanelBase)(this)).u_ComNode_AwardListRectTransform)).gameObject)).activeSelf)
						{
							return;
						}
						break;
					case 1:
						((YIUILoopScroll<cfg.ip_character.CFavorLevelReward, Item_UnlockReward>)(_awardLoop)).SetDataRefresh((IList<cfg.ip_character.CFavorLevelReward>)(_awardRewards));
						((DormPanel)(this)).ApplyAwardContent();
						return;
					}
					num = 1;
				}
			}
			}
		}

		public bool TryCollectAwardIconRects(List<RectTransform> results)
		{
			results?.Clear();
			int num;
			if (results != null)
			{
				num = 8;
				goto IL_000b;
			}
			goto IL_00ed;
			IL_000b:
			int num2 = default;
			Item_UnlockReward item_UnlockReward2 = default;
			RectTransform rectTransform = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
				{
					Item_UnlockReward item_UnlockReward = ((YIUILoopScroll<cfg.ip_character.CFavorLevelReward, Item_UnlockReward>)(_awardLoop)).GetItemByIndex((num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (item_UnlockReward == null)
					{
						item_UnlockReward2 = item_UnlockReward;
						num = 1;
					}
					else
					{
						item_UnlockReward2 = item_UnlockReward;
						num = 4;
					}
					continue;
				}
				case 10:
					rectTransform = (RectTransform)obj;
					if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					goto IL_013c;
				case 3:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00d2;
				case 4:
					obj2 = ((Item_UnlockRewardBase)(item_UnlockReward2)).u_ComNode_AwardRectTransform;
					goto IL_01e6;
				case 0:
					if (((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).activeInHierarchy)
					{
						num = 9;
						continue;
					}
					goto IL_013c;
				case 6:
					if (!(UnityEngine.Object)(((DormPanel)(this)).AwardListViewport) == (UnityEngine.Object)(null))
					{
						num = 7;
						continue;
					}
					break;
				case 7:
					num2 = 0;
					goto IL_00d2;
				case 11:
					return (byte)(0) != 0;
				case 1:
					obj2 = null;
					goto IL_01e6;
				case 9:
					results.Add(rectTransform);
					goto IL_013c;
				default:
					if (_awardLoop != null)
					{
						num = 6;
						continue;
					}
					break;
				case 5:
					num = ((num2 >= ((YIUILoopScroll<cfg.ip_character.CFavorLevelReward, Item_UnlockReward>)(_awardLoop)).ItemCount) ? 12 : 2);
					continue;
				case 12:
					{
						return results.Count > 0;
					}
					IL_00d2:
					num = 5;
					continue;
					IL_013c:
					num = 3;
					continue;
					IL_01e6:
					obj = obj2;
					num = 10;
					continue;
				}
				break;
			}
			goto IL_00ed;
			IL_00ed:
			num = 11;
			goto IL_000b;
		}

		private unsafe void ApplyAwardContent()
		{
			int num = 2;
			ref Vector2 reference3 = default;
			RectTransform rectTransform2 = default;
			RectTransform rectTransform = default;
			ref Vector2 reference = default;
			float y = default;
			Vector2 vector = default;
			while (true)
			{
				ref Vector2 reference2;
				float num2;
				switch (num)
				{
				case 1:
				{
					reference2 = ref reference3;
					float y2 = ((RectTransform)(rectTransform2)).anchoredPosition.y;
					Rect rect = ((RectTransform)(rectTransform)).rect;
					num2 = y2 - ((Rect*)((nint)(&rect)))->height;
					goto IL_0102;
				}
				case 3:
					reference2 = ref reference3;
					num2 = 1913848805;
					goto IL_0102;
				case 0:
					{
						reference.y = y;
						((RectTransform)(rectTransform)).anchoredPosition = (vector);
						return;
					}
					IL_0102:
					y = num2;
					reference = ref reference2;
					num = 0;
					continue;
				}
				bool flag = ((_awardRewards.Count < 5) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				((GameObject)(((UnityEngine.Component)(((DormPanelBase)(this)).u_ComImg_IlneRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
				rectTransform = ((DormPanelBase)(this)).u_ComContentRectTransform;
				rectTransform2 = (RectTransform)((UnityEngine.Component)(((DormPanelBase)(this)).u_ComAwardScrollVerticalLoopVerticalScrollRect)).transform;
				vector = ((RectTransform)(rectTransform)).anchoredPosition;
				if (!flag)
				{
					reference3 = ref vector;
					num = 1;
				}
				else
				{
					reference3 = ref vector;
					num = 3;
				}
			}
		}

		private void SortAwardRewards(cfg.ip_character.IPCharacterEnum ipFilter)
		{
			int num = 3;
			<>c__DisplayClass58_0 obj4 = default;
			IPCharacterData iPCharacterData = default;
			<>c__DisplayClass58_0 obj = default;
			object statuses = default;
			<>c__DisplayClass58_0 obj2 = default;
			while (true)
			{
				<>c__DisplayClass58_0 obj3;
				object obj5;
				switch (num)
				{
				case 1:
					obj3 = obj4;
					obj5 = iPCharacterData.FavorRewardStatuses;
					goto IL_008b;
				case 2:
					obj3 = obj4;
					obj5 = null;
					goto IL_008b;
				case 0:
					{
						obj.statuses = (Dictionary<int, EnumComRewardStatus>)statuses;
						_awardRewards.Sort(obj2.<SortAwardRewards>b__1);
						return;
					}
					IL_008b:
					statuses = obj5;
					obj = obj3;
					num = 0;
					continue;
				}
				obj2 = new <>c__DisplayClass58_0();
				obj2.ipFilter = ipFilter;
				obj2.<>4__this = this;
				<>c__DisplayClass58_0 obj6 = obj2;
				IPCharacterData iPCharacterData2 = ((CharacterComponent)(((Entity)(YIUIComponent.ClientScene)).CharacterComp())).GetIPCharacter((Func<IPCharacterData, bool>)(new Func<IPCharacterData, bool>(obj2.<SortAwardRewards>b__0)));
				if (iPCharacterData2 == null)
				{
					iPCharacterData = iPCharacterData2;
					obj4 = obj6;
					num = 2;
				}
				else
				{
					iPCharacterData = iPCharacterData2;
					obj4 = obj6;
					num = 1;
				}
			}
		}

		private int AwardClaimSortOrder(Dictionary<int, EnumComRewardStatus> statuses, int levelId)
		{
			int num;
			if (statuses != null)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_006a;
			IL_006a:
			num = 3;
			goto IL_000b;
			IL_000b:
			EnumComRewardStatus value = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((value == (EnumComRewardStatus)(1)) ? 0 : 5);
					continue;
				case 5:
					if (value == (EnumComRewardStatus)2)
					{
						return 2;
					}
					num = 2;
					continue;
				case 0:
					return 0;
				case 3:
					return ExprUtility.Xor((-2097817526), (-2097817525));
				case 2:
					return ExprUtility.Xor((-2097817526), (-2097817525));
				}
				if (!statuses.TryGetValue(levelId, out value))
				{
					break;
				}
				num = 4;
			}
			goto IL_006a;
		}

		private T CreateItem<T>(Transform parent, string assPath) where T : UIBase, IUIBasePoolable
		{
			T val = UIBasePoolManager<T>.GetUIBasePool(assPath, parent, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, ExprUtility.Xor((-2097817526), (-2097817525)), ExprUtility.Add((-2060908889), (2060908989))).Get();
			((Transform)(val.OwnerRectTransform)).SetParent((Transform)(parent), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			return val;
		}

		private void InitNavigation()
		{
			int num = 1;
			TbNavigationMenu tbNavigationMenu = default;
			CNavigationMenu current = default;
			while (true)
			{
				switch (num)
				{
				default:
					_navBtns.Clear();
					tbNavigationMenu = ((Tables)(CfgManager.tables)).TbNavigationMenu;
					if (tbNavigationMenu == null)
					{
						return;
					}
					break;
				case 0:
				{
					List<NavigationItem> list = new List<NavigationItem>();
					List<CNavigationMenu>.Enumerator enumerator = ((TbNavigationMenu)(tbNavigationMenu)).DataList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00ed:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									list.Add(new NavigationItem
									{
										ESystemType = ((CNavigationMenu)(current)).Type,
										Sequence = ((CNavigationMenu)(current)).Sequence
									});
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_0070;
								default:
									current = enumerator.Current;
									if (((CNavigationMenu)(current)).Type != (ESystemType)3)
									{
										num = 0;
										continue;
									}
									break;
								}
								goto IL_00ed;
								continue;
								end_IL_0070:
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
					default:
					{
						list.Sort(default(NavigationItemComparer));
						List<NavigationItem>.Enumerator enumerator2 = list.GetEnumerator();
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
										if (!enumerator2.MoveNext())
										{
											return;
										}
										num = 0;
										continue;
									}
									break;
								}
								NavigationItem current2 = enumerator2.Current;
								btnItem btnItem2 = ((DormPanel)(this)).CreateItem<btnItem>((Transform)(((DormPanelBase)(this)).u_ComNatigationContentRectTransform), (string)(DormPanelBase.btnItem));
								((btnItem)(btnItem2)).UpdateInfo((ESystemType)((int)current2.ESystemType), (Action<ESystemType>)(new Action<ESystemType>(SystemAction)));
								_navBtns.Add(btnItem2);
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
					}
					}
				}
				}
				num = 0;
			}
		}

		private void SystemAction(ESystemType eSystemType)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<AchievementPanel>((EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					return;
				case 0:
					if (eSystemType != (ESystemType)(12))
					{
						return;
					}
					num = 1;
					break;
				default:
					_keepNavigationWhenBack = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					_navWasOpen = ((GameObject)(((UnityEngine.Component)(((DormPanelBase)(this)).u_ComTxtPanelRectTransform)).gameObject)).activeSelf;
					num = ((eSystemType == (ESystemType)8) ? 3 : 0);
					break;
				case 1:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<BagPanel, int>((0), (EWindowOpenOption)(0)))).Coroutine();
					return;
				}
			}
		}

		private void OnClickCharacterFromList(cfg.ip_character.IPCharacterEnum ipCharacterEnum)
		{
			((DormPanel)(this)).OnClickCharacter((cfg.ip_character.IPCharacterEnum)((int)ipCharacterEnum));
		}

		private void OnClickAddFromList()
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<CharacterUnlockPanel, Action<bool>, Action<bool>>((Action<bool>)((Action<bool>)((bool playAnyStory) =>
			{
				((ETTask)(((DormPanel)(this)).BackFromCharacterUnlockPanel(((playAnyStory ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
			})), (Action<bool>)(new Action<bool>(HomeFromCharacterUnlockPanel)), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}

		private void OnClickCharacter(cfg.ip_character.IPCharacterEnum ipCharacterEnum)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_ipCharacterEnum == ipCharacterEnum)
					{
						return;
					}
					break;
				case 1:
					_ipCharacterEnum = ipCharacterEnum;
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_UpdateCharaSelectDromEntra
					{
						IPCharacterEnum = ipCharacterEnum
					}));
					((DormPanel)(this)).UpdateRedDot();
					((DormitoryComponent)(((Entity)(YIUIComponent.ClientScene)).DormitoryComp())).SetCurrentDormCharacter((cfg.ip_character.IPCharacterEnum)((int)ipCharacterEnum));
					((ETTask)(((DormPanel)(this)).PlayDormStory((cfg.ip_character.IPCharacterEnum)((int)ipCharacterEnum)))).Coroutine();
					return;
				}
				num = 1;
			}
		}

		private void UpdateRedDot()
		{
			DormRedPointHelper.RefreshInDorm((cfg.ip_character.IPCharacterEnum)((int)_ipCharacterEnum));
		}

		[AsyncStateMachine(typeof(<RefreshUnlockedCharacterDetailsAsync>d__67))]
		private unsafe ETTask RefreshUnlockedCharacterDetailsAsync()
		{
			<RefreshUnlockedCharacterDetailsAsync>d__67 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnCharacterDataChanged(Evt_UI_DormitoryCharacterDataChanged evt)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((DormPanel)(this)).UpdateCharacterInfo((cfg.ip_character.IPCharacterEnum)((int)_ipCharacterEnum));
					if (Item_UnlockReward.DeferAwardListRefresh)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					((DormPanel)(this)).BuildAwardData((cfg.ip_character.IPCharacterEnum)((int)_ipCharacterEnum));
					return;
				}
				((DormPanel)(this)).UpdateRedDot();
				((DormPanel)(this)).UpdateRoles();
				if (evt.CharacterIP != _ipCharacterEnum)
				{
					return;
				}
				num = 0;
			}
		}

		public void RefreshAwardListAfterClaim()
		{
			((DormPanel)(this)).BuildAwardData((cfg.ip_character.IPCharacterEnum)((int)_ipCharacterEnum));
		}

		[AsyncStateMachine(typeof(<PlayDormStory>d__70))]
		private unsafe ETTask PlayDormStory(cfg.ip_character.IPCharacterEnum ipCharacterEnum)
		{
			<PlayDormStory>d__70 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.ipCharacterEnum = ipCharacterEnum;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void AwardItemRenderer(int index, cfg.ip_character.CFavorLevelReward data, Item_UnlockReward item, bool select)
		{
			IPCharacterData iPCharacterData = ((CharacterComponent)(((Entity)(YIUIComponent.ClientScene)).CharacterComp())).GetIPCharacter((Func<IPCharacterData, bool>)((Func<IPCharacterData, bool>)((IPCharacterData x) => x.IP == _ipCharacterEnum)));
			((Item_UnlockReward)(item)).UpdateData((cfg.ip_character.IPCharacterEnum)((int)_ipCharacterEnum), (cfg.ip_character.CFavorLevelReward)(data), (Dictionary<int, EnumComRewardStatus>)(iPCharacterData.FavorRewardStatuses), (Dictionary<int, FavorRewardShowData>)(iPCharacterData.FavorRewardShows));
		}

		private void SetMainView(DormMainView view)
		{
			int num = 9;
			while (true)
			{
				switch (num)
				{
				case 3:
					((ETTask)(((DormPanel)(this)).HideAndCloseAwardList())).Coroutine();
					goto IL_0181;
				case 10:
					((ETTask)(((DormPanel)(this)).HideAndCloseCharacterScrollView())).Coroutine();
					goto IL_02f9;
				case 0:
					((YIUILoopScroll<cfg.ip_character.CFavorLevelReward, Item_UnlockReward>)(_awardLoop)).ClearSelect((((byte)(1))) != 0);
					((DormPanel)(this)).ResetAwardListState();
					goto IL_0181;
				case 5:
					if (view != (DormMainView)2)
					{
						num = 10;
						break;
					}
					goto IL_02f9;
				default:
					if (_mainView == (DormMainView)2)
					{
						num = 5;
						break;
					}
					goto IL_02f9;
				case 12:
					((ETTask)(((DormPanel)(this)).OpenAwardListAsync())).Coroutine();
					goto IL_01f4;
				case 8:
					((GameObject)(((UnityEngine.Component)(((DormPanelBase)(this)).u_ComPropsScrollViewRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((DormPanel)(this)).PlayPopupUISound((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((ETTask)(((DormPanel)(this)).PlayPropsScrollViewShow())).Coroutine();
					goto IL_0255;
				case 4:
					num = ((!((GameObject)(((UnityEngine.Component)(((DormPanelBase)(this)).u_ComNode_AwardListRectTransform)).gameObject)).activeSelf) ? 0 : 3);
					break;
				case 6:
					if (view == (DormMainView)2)
					{
						num = 7;
						break;
					}
					goto IL_007f;
				case 14:
					_mainView = view;
					((DormPanel)(this)).UpdateViewButtonState();
					if (view != (DormMainView)3)
					{
						num = 4;
						break;
					}
					goto IL_0181;
				case 13:
					((ETTask)(((DormPanel)(this)).HideAndClosePropsScrollView())).Coroutine();
					((DormPanel)(this)).PlayPopupUISound((((byte)(0))) != 0);
					goto IL_0255;
				case 7:
					((DormitoryView)(((DormPanelBase)(this)).u_UIDormitoryView)).Configure((cfg.ip_character.IPCharacterEnum)((int)_ipCharacterEnum), (Action<cfg.ip_character.IPCharacterEnum>)(new Action<cfg.ip_character.IPCharacterEnum>(OnClickCharacterFromList)), (System.Action)(new System.Action(OnClickAddFromList)), (((byte)(1))) != 0, (System.Action)(new System.Action(OnCharacterListViewClosed)));
					((ETTask)(((DormPanel)(this)).OpenCharacterListAsync())).Coroutine();
					goto IL_007f;
				case 1:
				{
					bool flag = view == (DormMainView)(1);
					bool flag2 = ((GameObject)(((UnityEngine.Component)(((DormPanelBase)(this)).u_ComPropsScrollViewRectTransform)).gameObject)).activeSelf;
					if (flag)
					{
						if (!flag2)
						{
							num = 8;
							break;
						}
					}
					else if (flag2)
					{
						num = 13;
						break;
					}
					goto IL_0255;
				}
				case 11:
					if (view == (DormMainView)3)
					{
						num = 12;
						break;
					}
					goto IL_01f4;
				case 2:
					{
						((DormPanel)(this)).SyncClickArea();
						return;
					}
					IL_01f4:
					num = 14;
					break;
					IL_0181:
					num = 2;
					break;
					IL_007f:
					num = 11;
					break;
					IL_02f9:
					num = 1;
					break;
					IL_0255:
					num = 6;
					break;
				}
			}
		}

		private void UpdateViewButtonState()
		{
			int num = 9;
			DormPanel dormPanel5 = default;
			int num4 = default;
			DormPanel dormPanel6 = default;
			DormPanel dormPanel4 = default;
			DormPanel dormPanel3 = default;
			DormPanel dormPanel2 = default;
			int num3 = default;
			DormPanel dormPanel = default;
			int num2 = default;
			while (true)
			{
				DormPanel dormPanel9;
				int num7;
				DormPanel dormPanel7;
				int num5;
				DormPanel dormPanel8;
				int num6;
				switch (num)
				{
				case 7:
					((DormPanelBase)(dormPanel5)).ApplyStatebuttonstatue((DormPanelBase.Ebuttonstatue)(num4));
					if (_mainView != (DormMainView)2)
					{
						dormPanel6 = this;
						num = 8;
					}
					else
					{
						dormPanel6 = this;
						num = 4;
					}
					break;
				default:
					if (_mainView != (DormMainView)(1))
					{
						dormPanel4 = this;
						num = 1;
					}
					else
					{
						dormPanel4 = this;
						num = 2;
					}
					break;
				case 2:
					dormPanel9 = dormPanel4;
					num7 = 1;
					goto IL_012b;
				case 0:
					dormPanel7 = dormPanel3;
					num5 = 0;
					goto IL_017b;
				case 1:
					dormPanel9 = dormPanel4;
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_012b;
				case 4:
					dormPanel8 = dormPanel6;
					num6 = 1;
					goto IL_0152;
				case 8:
					dormPanel8 = dormPanel6;
					num6 = 0;
					goto IL_0152;
				case 5:
					dormPanel7 = dormPanel3;
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_017b;
				case 6:
					((DormPanelBase)(dormPanel2)).ApplyStatenormalandexpand((DormPanelBase.Enormalandexpand)(num3));
					if (_mainView != (DormMainView)3)
					{
						dormPanel3 = this;
						num = 0;
					}
					else
					{
						dormPanel3 = this;
						num = 5;
					}
					break;
				case 3:
					{
						((DormPanelBase)(dormPanel)).ApplyStateBgColor((DormPanelBase.EBgColor)(num2));
						return;
					}
					IL_0152:
					num3 = num6;
					dormPanel2 = dormPanel8;
					num = 6;
					break;
					IL_017b:
					num2 = num5;
					dormPanel = dormPanel7;
					num = 3;
					break;
					IL_012b:
					num4 = num7;
					dormPanel5 = dormPanel9;
					num = 7;
					break;
				}
			}
		}

		private void ResetAwardListState()
		{
			((YIUILoopScroll<cfg.ip_character.CFavorLevelReward, Item_UnlockReward>)(_awardLoop)).ClearSelect((((byte)(1))) != 0);
		}

		private void PrepareClickArea()
		{
			int num = 1;
			RectTransform rectTransform = default;
			Image image = default;
			while (true)
			{
				RectTransform rectTransform2;
				switch (num)
				{
				case 0:
				{
					rectTransform2 = rectTransform;
					Color color = ((Graphic)(image)).color;
					color.a = 1913848805;
					((Graphic)(image)).color = (color);
					goto IL_00b2;
				}
				default:
					rectTransform2 = ((DormPanelBase)(this)).u_ComClickAreaRectTransform;
					((Transform)(rectTransform2)).SetParent((Transform)(((Transform)(((DormPanelBase)(this)).u_ComPropsScrollViewRectTransform)).parent), (((byte)(0))) != 0);
					((Transform)(rectTransform2)).SetAsFirstSibling();
					image = ((UnityEngine.Component)(rectTransform2)).GetComponent<Image>();
					if ((UnityEngine.Object)(image) != (UnityEngine.Object)(null))
					{
						rectTransform = rectTransform2;
						num = 0;
						break;
					}
					goto IL_00b2;
				case 2:
					{
						((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
						return;
					}
					IL_00b2:
					rectTransform = rectTransform2;
					num = 2;
					break;
				}
			}
		}

		private void SyncClickArea()
		{
			int num = 3;
			GameObject gameObject3 = default;
			GameObject gameObject = default;
			int num2 = default;
			while (true)
			{
				GameObject gameObject2;
				int num3;
				switch (num)
				{
				case 2:
					gameObject2 = gameObject3;
					num3 = 1;
					goto IL_008c;
				case 1:
					gameObject2 = gameObject3;
					num3 = ((_mainView == (DormMainView)ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0);
					goto IL_008c;
				case 0:
					{
						((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
						return;
					}
					IL_008c:
					num2 = num3;
					gameObject = gameObject2;
					num = 0;
					continue;
				}
				GameObject gameObject4 = ((UnityEngine.Component)(((DormPanelBase)(this)).u_ComClickAreaRectTransform)).gameObject;
				if (_mainView != (DormMainView)3)
				{
					gameObject3 = gameObject4;
					num = 1;
				}
				else
				{
					gameObject3 = gameObject4;
					num = 2;
				}
			}
		}

		[AsyncStateMachine(typeof(<OpenCharacterListAsync>d__77))]
		private unsafe ETTask OpenCharacterListAsync()
		{
			<OpenCharacterListAsync>d__77 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnCharacterListViewClosed()
		{
						goto __obf_state_701_default;
			__obf_state_701_default:
				if (_mainView == (DormMainView)2)
				{
					goto __obf_state_701_2;
				}
				goto IL_0039;
			__obf_state_701_2:
				_mainView = (DormMainView)(0);
				goto IL_0039;
			__obf_state_701_0:
				{
					((DormPanel)(this)).UpdateViewButtonState();
					return;
				}
			IL_0039:
				goto __obf_state_701_0;


		}

		private void UpdateCharacterInfo(cfg.ip_character.IPCharacterEnum ipCharacterEnum)
		{
			int num = 0;
			IPCharacterData iPCharacterData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UIDataValueBase<uint>)(((DormPanelBase)(this)).u_DataLevel)).SetValue(((uint)iPCharacterData.FavorLevel), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
					((UIDataValueBase<uint>)(((DormPanelBase)(this)).u_DataNum)).SetValue(((uint)iPCharacterData.FavorExp), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((UIDataValueBase<uint>)(((DormPanelBase)(this)).u_DataMaxNum)).SetValue(((uint)iPCharacterData.FavorExpMax), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
				iPCharacterData = ((CharacterComponent)(((Entity)(YIUIComponent.ClientScene)).CharacterComp())).GetUnlockedIPCharacter((Func<IPCharacterData, bool>)((Func<IPCharacterData, bool>)((IPCharacterData x) => x.IP == ipCharacterEnum)));
				if (iPCharacterData != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<PlayAwardListShow>d__80))]
		private unsafe ETTask PlayAwardListShow()
		{
			<PlayAwardListShow>d__80 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayPropsScrollViewShow>d__81))]
		private unsafe ETTask PlayPropsScrollViewShow()
		{
			<PlayPropsScrollViewShow>d__81 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<HideAndCloseAwardList>d__82))]
		private unsafe ETTask HideAndCloseAwardList()
		{
			<HideAndCloseAwardList>d__82 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenAwardListAsync>d__83))]
		private unsafe ETTask OpenAwardListAsync()
		{
			<OpenAwardListAsync>d__83 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<HideAndClosePropsScrollView>d__84))]
		private unsafe ETTask HideAndClosePropsScrollView()
		{
			<HideAndClosePropsScrollView>d__84 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PlayPopupUISound(bool isOpen)
		{
			switch (isOpen ? 0 : 1)
			{
			default:
			{
				ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
				Scene clientScene2 = YIUIComponent.ClientScene;
				Evt_PlaySoundUIOpenTween evt_PlaySoundUIOpenTween = new Evt_PlaySoundUIOpenTween
				{
					Category = (EUICategory)(1)
				};
				TraceRt.ViewEnter((91362162));
				((ET.EventSystem)(eventSystem2)).Publish((Scene)(clientScene2), (evt_PlaySoundUIOpenTween));
				TraceRt.ViewExit();
				break;
			}
			case 1:
			{
				ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
				Scene clientScene = YIUIComponent.ClientScene;
				Evt_PlaySoundUICloseTween evt_PlaySoundUICloseTween = new Evt_PlaySoundUICloseTween
				{
					Category = (EUICategory)(1)
				};
				TraceRt.ViewEnter((ExprUtility.Add((-926087707), (940181133))));
				((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_PlaySoundUICloseTween));
				TraceRt.ViewExit();
				break;
			}
			}
		}

		[AsyncStateMachine(typeof(<HideForReviewPlay>d__86))]
		public unsafe ETTask HideForReviewPlay()
		{
			<HideForReviewPlay>d__86 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowAfterReviewPlay>d__87))]
		public unsafe ETTask ShowAfterReviewPlay()
		{
			<ShowAfterReviewPlay>d__87 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetActiveForReview(bool active)
		{
			switch (0)
			{
			}
			_skipLifecycleForReview = (byte)(1) != 0;
			try
			{
				switch (0)
				{
				}
				((UIBase)(this)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
			}
			finally
			{
				switch (0)
				{
				default:
					_skipLifecycleForReview = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					break;
				}
			}
		}
	}
}
