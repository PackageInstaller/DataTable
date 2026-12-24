namespace VGame.YIUI.CultivationSchedule
{
	[PanelEvent]
	public sealed class CultivationSchedulePanel : CultivationSchedulePanelBase, IYIUIOpen<cfg.Cultivation.ECharacterScheduleType>, IYIUIOpen
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CultivationCharacterStatusData, bool> <>9__51_0;

			internal bool <UpdateStatuses>b__51_0(CultivationCharacterStatusData x)
			{
				return x.IsStatusVisible;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <BackCallback>d__56 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSchedulePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSchedulePanel cultivationSchedulePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 1);
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 3:
						{
							CultivationNetworkComponent cultivationNetworkComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).NetworkComp();
							CultivationCharacterData[] array = new CultivationCharacterData[1];
							array[0] = cultivationSchedulePanel._character;
							eTTask2 = ((ETTask<bool>)(((CultivationNetworkComponent)(cultivationNetworkComponent)).RequestCultivateArrange((IEnumerable<CultivationCharacterData>)(array), (((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 2;
								break;
							}
							goto IL_0070;
						}
						case 6:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0070;
						case 7:
							if (((ETTask<bool>)(eTTask2)).GetResult())
							{
								num2 = 8;
								break;
							}
							goto end_IL_0037;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 4 : 3);
							break;
						case 8:
							eTTask = ((ETTask)(((BasePanel)(cultivationSchedulePanel)).CloseAsync((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								break;
							}
							goto IL_0079;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 4:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0079;
							}
							IL_0079:
							num2 = 0;
							break;
							IL_0070:
							num2 = 7;
							break;
						}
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
		private struct <CloseCurrentView>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSchedulePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSchedulePanel cultivationSchedulePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008e;
						case 3:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0034;
						default:
							if (cultivationSchedulePanel.u_CurrentOpenView != null)
							{
								num2 = 1;
								break;
							}
							goto end_IL_0034;
						case 1:
							{
								eTTask = ((ETTask)(((BaseView)(cultivationSchedulePanel.u_CurrentOpenView)).CloseAsync((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 4;
									break;
								}
								goto IL_008e;
							}
							IL_008e:
							num2 = 3;
							break;
						}
						continue;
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
		private struct <HideHeader>d__57 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSchedulePanel <>4__this;

			public bool tween;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSchedulePanel cultivationSchedulePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						default:
							eTTask = ((ETTask)(((CultivationHeaderComp)(((CultivationSchedulePanelBase)(cultivationSchedulePanel)).u_UICultivationHeaderComp)).HideHeader(((tween ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0050;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0050:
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
		private struct <HidePanel>d__79 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSchedulePanel <>4__this;

			private int <foreverCode>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSchedulePanel cultivationSchedulePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0065;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							<foreverCode>5__2 = ((PanelMgr)(cultivationSchedulePanel.m_PanelMgr)).BanLayerOptionForever();
							eTTask = ((ETTask)(((BaseWindow)(cultivationSchedulePanel)).OnCloseTween())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0065;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((PanelMgr)(cultivationSchedulePanel.m_PanelMgr)).RecoverLayerOptionForever((<foreverCode>5__2));
								break;
							}
							IL_0065:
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
		private struct <MarkTabViewed>d__85 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ERedDot redDot;

			public CultivationSchedulePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSchedulePanel cultivationSchedulePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 1);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							if (((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 0;
								continue;
							}
							break;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e9;
						default:
							eTTask = ((ETTask<bool>)(CultivationHudUnlockUtil.MarkScheduleTabViewed((ERedDot)((int)redDot)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00e9;
						case 0:
							{
								((CultivationSchedulePanel)(cultivationSchedulePanel)).RefreshDetailTabs();
								break;
							}
							IL_00e9:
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
		private struct <MatchCharacterAvatars>d__40 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSchedulePanel <>4__this;

			private RectTransform <parent>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSchedulePanel cultivationSchedulePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d9;
						case 1:
							if (!(UnityEngine.Object)(<parent>5__2) == (UnityEngine.Object)(null))
							{
								num2 = 4;
								continue;
							}
							break;
						case 5:
							if (((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult() != YIUIAsyncMatchResult.Committed)
							{
								break;
							}
							num2 = 1;
							continue;
						default:
							<parent>5__2 = ((CultivationSchedulePanelBase)(cultivationSchedulePanel)).u_ComSlot_HeadGroupYIUIMatchUIElementSlot.rectTransform;
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<CultivationCharacterData>)(cultivationSchedulePanel._characters), (PooledUIElementCollection<Item_Cultivation_HeadGroup>)(cultivationSchedulePanel._avatarComponents), (Action<CultivationCharacterData, Item_Cultivation_HeadGroup, int>)(new Action<CultivationCharacterData, Item_Cultivation_HeadGroup, int>(cultivationSchedulePanel.SetAvatarComponentDataAction)), (RectTransform)(<parent>5__2), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00d9;
						case 4:
							{
								LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(<parent>5__2));
								break;
							}
							IL_00d9:
							num2 = 5;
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
					<parent>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<parent>5__2 = null;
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
		private struct <OnCloseTween>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSchedulePanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSchedulePanel cultivationSchedulePanel = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 3 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								list.Add(((Animator)(((CultivationSchedulePanelBase)(cultivationSchedulePanel)).u_ComCultivationSchedulePanelAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
								list.Add(((CultivationSchedulePanel)(cultivationSchedulePanel)).CloseCurrentView());
								list.Add(((CultivationSchedulePanel)(cultivationSchedulePanel)).HideHeader((((byte)(1))) != 0));
								list.Add(((CultivationSchedulePanel)(cultivationSchedulePanel)).PlayStatusHideAnimation());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_0197;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0197;
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0197:
								num2 = 0;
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
									goto IL_0243;
								}
								break;
							case 0:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0243:
							num2 = 0;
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
		private struct <OnOpen>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationSchedulePanel <>4__this;

			public cfg.Cultivation.ECharacterScheduleType scheduleType;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSchedulePanel cultivationSchedulePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_009f;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009f;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								cultivationSchedulePanel._defaultScheduleType = scheduleType;
								((CultivationSchedulePanel)(cultivationSchedulePanel)).Update();
								((CultivationSchedulePanel)(cultivationSchedulePanel)).RefreshDetailTabs();
								flag = (byte)(1) != 0;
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
		private struct <OnOpenTween>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSchedulePanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSchedulePanel cultivationSchedulePanel = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num == 0) ? 1 : 3);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								list.Add(((Animator)(((CultivationSchedulePanelBase)(cultivationSchedulePanel)).u_ComCultivationSchedulePanelAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0));
								list.Add(((CultivationSchedulePanel)(cultivationSchedulePanel)).OpenDefaultView());
								list.Add(((CultivationSchedulePanel)(cultivationSchedulePanel)).UpdateHeader());
								list.Add(((CultivationSchedulePanel)(cultivationSchedulePanel)).PlayStatusShowAnimation());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_0187;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0187;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0187:
								num2 = 0;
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
		private struct <OpenDefaultView>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSchedulePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSchedulePanel cultivationSchedulePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 3);
					ETTask<CultivationScheduleWatchView> eTTask = default;
					ETTask<CultivationScheduleView> eTTask2 = default;
					CultivationComponent cultivationComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask<CultivationScheduleWatchView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d6;
						case 2:
							eTTask2 = ((ETTask<CultivationScheduleView>)(((BasePanel)(cultivationSchedulePanel)).OpenViewAsync<CultivationScheduleView, cfg.Cultivation.ECharacterScheduleType>((cfg.Cultivation.ECharacterScheduleType)((int)cultivationSchedulePanel._defaultScheduleType)))).GetAwaiter();
							if (!((ETTask<CultivationScheduleView>)(eTTask2)).IsCompleted)
							{
								num2 = 8;
								break;
							}
							goto IL_016a;
						case 7:
							eTTask2 = (ETTask<CultivationScheduleView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016a;
						case 9:
							cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
							if (!CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)((CultivationComponent)(cultivationComponent)).GetScheduleType())))
							{
								num2 = 6;
								break;
							}
							goto end_IL_0037;
						case 10:
							((ETTask<CultivationScheduleView>)(eTTask2)).GetResult();
							goto end_IL_0037;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 5:
							((ETTask<CultivationScheduleWatchView>)(eTTask)).GetResult();
							goto end_IL_0037;
						case 1:
							eTTask = ((ETTask<CultivationScheduleWatchView>)(((BasePanel)(cultivationSchedulePanel)).OpenViewAsync<CultivationScheduleWatchView>())).GetAwaiter();
							if (!((ETTask<CultivationScheduleWatchView>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								break;
							}
							goto IL_00d6;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 7 : 9);
							break;
						case 6:
							{
								num2 = (((CultivationScheduleComponent)(((CultivationComponent)(cultivationComponent)).ScheduleComp())).IsSelectingWatchingCharacter() ? 1 : 2);
								break;
							}
							IL_00d6:
							num2 = 5;
							break;
							IL_016a:
							num2 = 10;
							break;
						}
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
		private struct <PlayStatusHideAnimation>d__30 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSchedulePanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSchedulePanel cultivationSchedulePanel = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2;
						if (num != 0)
						{
							switch (0)
							{
							}
							IEnumerator<CultivationStatusBrief> enumerator = cultivationSchedulePanel._statusBriefs.GetEnumerator();
							try
							{
								while (true)
								{
									IL_00bb:
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										case 0:
											if (!enumerator.MoveNext())
											{
												goto end_IL_00a0;
											}
											num2 = 1;
											continue;
										}
										CultivationStatusBrief current = enumerator.Current;
										list.Add(((CultivationStatusBrief)(current)).PlayHideAnimation());
										goto IL_00bb;
										continue;
										end_IL_00a0:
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
							num2 = 1;
						}
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_01b7;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01b7;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_01b7:
								num2 = 0;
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
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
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
		private struct <PlayStatusShowAnimation>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSchedulePanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSchedulePanel cultivationSchedulePanel = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2;
						if (num != 0)
						{
							switch (0)
							{
							}
							IEnumerator<CultivationStatusBrief> enumerator = cultivationSchedulePanel._statusBriefs.GetEnumerator();
							try
							{
								while (true)
								{
									IL_00bb:
									num2 = 1;
									while (true)
									{
										switch (num2)
										{
										case 1:
											if (!enumerator.MoveNext())
											{
												goto end_IL_00a0;
											}
											num2 = 0;
											continue;
										}
										CultivationStatusBrief current = enumerator.Current;
										list.Add(((CultivationStatusBrief)(current)).PlayShowAnimation());
										goto IL_00bb;
										continue;
										end_IL_00a0:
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
									if (num < ExprUtility.Multiply((-1691519837), (0)))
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
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0186;
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_0186;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0186:
								num2 = 0;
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
		private struct <ShowPanel>d__80 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSchedulePanel <>4__this;

			private int <foreverCode>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSchedulePanel cultivationSchedulePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (!((UIBase)(cultivationSchedulePanel)).ActiveSelf)
							{
								num2 = 0;
								continue;
							}
							goto IL_0152;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012e;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							<foreverCode>5__2 = ((PanelMgr)(cultivationSchedulePanel.m_PanelMgr)).BanLayerOptionForever();
							eTTask = ((ETTask)(((BaseWindow)(cultivationSchedulePanel)).OnOpenTween())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_012e;
						case 0:
							((UIBase)(cultivationSchedulePanel)).SetActive((((byte)(1))) != 0);
							goto IL_0152;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((PanelMgr)(cultivationSchedulePanel.m_PanelMgr)).RecoverLayerOptionForever((<foreverCode>5__2));
								break;
							}
							IL_0152:
							num2 = 2;
							continue;
							IL_012e:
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
		private struct <StatusClickCallback>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationCharacterStatusData data;

			public CultivationStatusBrief status;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012d;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_CommonStatusTipsPanel, Panel_CommonStatusTipsPanelData>((Panel_CommonStatusTipsPanelData)(new Panel_CommonStatusTipsPanelData
							{
								characterStatus = data,
								target = status.OwnerRectTransform,
								offset = CultivationConstants.StatusDetailShift
							}), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_012d;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_012d:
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
		private struct <UpdateHeader>d__55 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSchedulePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSchedulePanel cultivationSchedulePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							HeaderCultivationViewData headerCultivationViewData = CultivationViewUtil.ConstructHeaderViewDataForMainPanel();
							headerCultivationViewData.ShowBackButton = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							headerCultivationViewData.ShowHomeButton = (byte)(0) != 0;
							headerCultivationViewData.BackCallback = cultivationSchedulePanel.BackCallback;
							eTTask = ((ETTask)(((CultivationHeaderComp)(((CultivationSchedulePanelBase)(cultivationSchedulePanel)).u_UICultivationHeaderComp)).ShowHeader((HeaderCultivationViewData)(headerCultivationViewData)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00d1;
						}
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d1;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00d1:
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

		private cfg.Cultivation.ECharacterScheduleType _defaultScheduleType = (cfg.Cultivation.ECharacterScheduleType)(1);

		private readonly List<(ECultivationStorySourceType Type, int LogicID, bool IsGuideStory)> _hidingStories = new List<(ECultivationStorySourceType, int, bool)>();

		private CultivationCharacterData _character;

		private readonly List<CultivationCharacterStatusData> _statuses = new List<CultivationCharacterStatusData>();

		private List<CultivationCharacterData> _characters;

		private PooledUIElementCollection<Item_Cultivation_HeadGroup> _avatarComponents;

		private List<cfg.ip_character.IPCharacterEnum> _boxCharacters = new List<cfg.ip_character.IPCharacterEnum>();

		private PooledUIElementCollection<Item_BoxLogicHead> _boxLogicHeads;

		private PooledUIElementCollection<CultivationStatusBrief> _statusBriefs;

		private CMultiScroll _multiScroll;

		protected override void Initialize()
		{
			((CultivationSchedulePanel)(this)).InitAvatarComponents();
			((CultivationSchedulePanel)(this)).InitStatusComponents();
			((CultivationSchedulePanel)(this)).InitStyleViewComponent();
			((CultivationSchedulePanel)(this)).InitCoreBoxViewText();
			((CultivationSchedulePanel)(this)).InitTabView();
		}

		protected override void OnDestroy()
		{
			((CultivationSchedulePanel)(this)).DestroyAvatarComponents();
		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterScheduleChanged>)(new Action<Evt_CultivationCharacterScheduleChanged>(OnScheduleChanged)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationScheduleConfirmed>)(new Action<Evt_CultivationScheduleConfirmed>(OnScheduleConfirmed)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationEditingCharacterChanged>)(new Action<Evt_UI_CultivationEditingCharacterChanged>(OnEditingCharacterChanged)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterPositionChanged>)(new Action<Evt_CultivationCharacterPositionChanged>(OnCharacterPositionChanged)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterFormChanged>)(new Action<Evt_CultivationCharacterFormChanged>(OnCharacterFormChanged)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterPressureChanged>)(new Action<Evt_CultivationCharacterPressureChanged>(OnCharacterPressureChanged)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterAttributesChanged>)(new Action<Evt_CultivationCharacterAttributesChanged>(OnCharacterAttributesChanged)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterSpecialitiesChanged>)(new Action<Evt_CultivationCharacterSpecialitiesChanged>(OnCharacterSpecialitiesChanged)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterStatusesChanged>)(new Action<Evt_CultivationCharacterStatusesChanged>(OnCharacterStatuesChanged)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationLogicStoryPlayStart>)(new Action<Evt_CultivationLogicStoryPlayStart>(OnBubbleStoryStart)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationLogicStoryPlayEnd>)(new Action<Evt_CultivationLogicStoryPlayEnd>(OnBubbleStoryEnd)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationUpdateScheduleConfirmState>)(new Action<Evt_UI_CultivationUpdateScheduleConfirmState>(OnRefreshScheduleConfirmState)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationUpdateScheduleRewardBonus>)(new Action<Evt_UI_CultivationUpdateScheduleRewardBonus>(OnRefreshScheduleRewardBonus)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationUpdateSchedulePressureBonus>)(new Action<Evt_UI_CultivationUpdateSchedulePressureBonus>(OnRefreshSchedulePressuresBonus)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationUpdateLiveExtraCondition>)(new Action<Evt_UI_CultivationUpdateLiveExtraCondition>(OnRefreshLiveExtraCondition)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationScheduleTopOptionChange>)(new Action<Evt_UI_CultivationScheduleTopOptionChange>(OnScheduleTopOptionChanged)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationScheduleShowSkillDetail>)(new Action<Evt_UI_CultivationScheduleShowSkillDetail>(OnStyleViewComponentShowPop)), (((byte)(0))) != 0);
			((YIUI_CultivationMainComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_CultivationMainComponent>())).SetCharactersInteractTriggerEnable((((byte)(0))) != 0);
		}

		protected override void OnDisable()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterScheduleChanged>)(new Action<Evt_CultivationCharacterScheduleChanged>(OnScheduleChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationScheduleConfirmed>)(new Action<Evt_CultivationScheduleConfirmed>(OnScheduleConfirmed)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationEditingCharacterChanged>)(new Action<Evt_UI_CultivationEditingCharacterChanged>(OnEditingCharacterChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterPositionChanged>)(new Action<Evt_CultivationCharacterPositionChanged>(OnCharacterPositionChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterFormChanged>)(new Action<Evt_CultivationCharacterFormChanged>(OnCharacterFormChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterPressureChanged>)(new Action<Evt_CultivationCharacterPressureChanged>(OnCharacterPressureChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterAttributesChanged>)(new Action<Evt_CultivationCharacterAttributesChanged>(OnCharacterAttributesChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterSpecialitiesChanged>)(new Action<Evt_CultivationCharacterSpecialitiesChanged>(OnCharacterSpecialitiesChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterStatusesChanged>)(new Action<Evt_CultivationCharacterStatusesChanged>(OnCharacterStatuesChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationLogicStoryPlayStart>)(new Action<Evt_CultivationLogicStoryPlayStart>(OnBubbleStoryStart)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationLogicStoryPlayEnd>)(new Action<Evt_CultivationLogicStoryPlayEnd>(OnBubbleStoryEnd)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationUpdateScheduleConfirmState>)(new Action<Evt_UI_CultivationUpdateScheduleConfirmState>(OnRefreshScheduleConfirmState)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationUpdateScheduleRewardBonus>)(new Action<Evt_UI_CultivationUpdateScheduleRewardBonus>(OnRefreshScheduleRewardBonus)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationUpdateSchedulePressureBonus>)(new Action<Evt_UI_CultivationUpdateSchedulePressureBonus>(OnRefreshSchedulePressuresBonus)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationUpdateLiveExtraCondition>)(new Action<Evt_UI_CultivationUpdateLiveExtraCondition>(OnRefreshLiveExtraCondition)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationScheduleTopOptionChange>)(new Action<Evt_UI_CultivationScheduleTopOptionChange>(OnScheduleTopOptionChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationScheduleShowSkillDetail>)(new Action<Evt_UI_CultivationScheduleShowSkillDetail>(OnStyleViewComponentShowPop)));
		}

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			((BasePanel)(this)).GetDependentRes((List<string>)(lstRes), (ParamVo)(paramVo));
			lstRes.Add("VGameUI/Common/Prefabs/CommonStatusTips.prefab");
		}

		[AsyncStateMachine(typeof(<OnOpen>d__7))]
		public unsafe ETTask<bool> OnOpen(cfg.Cultivation.ECharacterScheduleType scheduleType)
		{
			<OnOpen>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.scheduleType = scheduleType;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((default));
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__9))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenEnd()
		{
			((NewbieGuideComponent)(((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp())).TryStartDay4WeatherGuide();
			((BasePanel)(this)).OnOpenTweenEnd();
		}

		protected override void OnCloseTweenStart()
		{
			((BasePanel)(this)).OnCloseTweenStart();
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((default));
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__12))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnCloseTweenEnd()
		{
			((CultivationSchedulePanel)(this)).SetAvatarComponentsExpand((((byte)(0))) != 0);
			((BasePanel)(this)).OnCloseTweenEnd();
		}

		protected override void OnEventScheduleTabChangeAction(int p1)
		{
			int num = 2;
			CMultiScroll cMultiScroll = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((CMultiScroll)(cMultiScroll)).ScrollToIndex((p1));
					return;
				}
				CMultiScroll multiScroll = _multiScroll;
				if ((object)multiScroll == null)
				{
					cMultiScroll = multiScroll;
					num = 0;
				}
				else
				{
					cMultiScroll = multiScroll;
					num = 1;
				}
			}
		}

		private void InitCoreBoxViewText()
		{
			((TMP_Text)(((CultivationSchedulePanelBase)(this)).u_ComTxt_Title300616TextMeshProUGUI)).text = (string)(Lang.GetText((300616), (((byte)(0))) != 0));
			((TMP_Text)(((CultivationSchedulePanelBase)(this)).u_ComTxt_Title300618TextMeshProUGUI)).text = (string)(Lang.GetText((300618), (((byte)(0))) != 0));
			((TMP_Text)(((CultivationSchedulePanelBase)(this)).u_ComTxt_Title300619TextMeshProUGUI)).text = (string)(Lang.GetText((300619), (((byte)(0))) != 0));
			((TMP_Text)(((CultivationSchedulePanelBase)(this)).u_ComTxt_Title300620TextMeshProUGUI)).text = (string)(Lang.GetText((300620), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
			((TMP_Text)(((CultivationSchedulePanelBase)(this)).u_ComTxt_Title300621TextMeshProUGUI)).text = (string)(Lang.GetText((300621), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
			((TMP_Text)(((CultivationSchedulePanelBase)(this)).u_ComTxt_Title300622TextMeshProUGUI)).text = (string)(Lang.GetText((ExprUtility.Xor((253114145), (252879215))), (((byte)(0))) != 0));
		}

		private void InitAvatarComponents()
		{
			_characters = new List<CultivationCharacterData>();
			_avatarComponents = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_Cultivation_HeadGroup>((UIBase)(this));
			_boxLogicHeads = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_BoxLogicHead>((UIBase)(this));
		}

		private void DestroyAvatarComponents()
		{
			int num = 9;
			PooledUIElementCollection<CultivationStatusBrief> pooledUIElementCollection3 = default;
			PooledUIElementCollection<Item_Cultivation_HeadGroup> pooledUIElementCollection2 = default;
			PooledUIElementCollection<Item_BoxLogicHead> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((PooledUIElementCollection<CultivationStatusBrief>)(pooledUIElementCollection3)).Dispose();
					goto case 5;
				default:
				{
					PooledUIElementCollection<Item_Cultivation_HeadGroup> avatarComponents = _avatarComponents;
					if (avatarComponents == null)
					{
						pooledUIElementCollection2 = avatarComponents;
						num = 0;
					}
					else
					{
						pooledUIElementCollection2 = avatarComponents;
						num = 7;
					}
					break;
				}
				case 6:
				{
					_boxLogicHeads = null;
					PooledUIElementCollection<CultivationStatusBrief> statusBriefs = _statusBriefs;
					if (statusBriefs == null)
					{
						pooledUIElementCollection3 = statusBriefs;
						num = 5;
					}
					else
					{
						pooledUIElementCollection3 = statusBriefs;
						num = 2;
					}
					break;
				}
				case 3:
					num = 6;
					break;
				case 5:
					num = 8;
					break;
				case 0:
					num = 4;
					break;
				case 7:
					((PooledUIElementCollection<Item_Cultivation_HeadGroup>)(pooledUIElementCollection2)).Dispose();
					goto case 0;
				case 1:
					((PooledUIElementCollection<Item_BoxLogicHead>)(pooledUIElementCollection)).Dispose();
					goto case 3;
				case 4:
				{
					_avatarComponents = null;
					PooledUIElementCollection<Item_BoxLogicHead> boxLogicHeads = _boxLogicHeads;
					if (boxLogicHeads == null)
					{
						pooledUIElementCollection = boxLogicHeads;
						num = 3;
					}
					else
					{
						pooledUIElementCollection = boxLogicHeads;
						num = 1;
					}
					break;
				}
				case 8:
					_statusBriefs = null;
					return;
				}
			}
		}

		private void InitStatusComponents()
		{
			_statusBriefs = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<CultivationStatusBrief>((UIBase)(this), (ExprUtility.Add((2018297415), (-2018297411))));
		}

		[AsyncStateMachine(typeof(<StatusClickCallback>d__26))]
		private unsafe ETTask StatusClickCallback(CultivationCharacterStatusData data, CultivationStatusBrief status)
		{
			<StatusClickCallback>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.data = data;
			obj.status = status;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenDefaultView>d__27))]
		private unsafe ETTask OpenDefaultView()
		{
			<OpenDefaultView>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CloseCurrentView>d__28))]
		private unsafe ETTask CloseCurrentView()
		{
			<CloseCurrentView>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayStatusShowAnimation>d__29))]
		private unsafe ETTask PlayStatusShowAnimation()
		{
			<PlayStatusShowAnimation>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayStatusHideAnimation>d__30))]
		private unsafe ETTask PlayStatusHideAnimation()
		{
			<PlayStatusHideAnimation>d__30 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void Update()
		{
			((CultivationSchedulePanel)(this)).UpdateCharacters();
			((CultivationSchedulePanel)(this)).UpdateSelectedCharacter();
		}

		private void InitStyleViewComponent()
		{
			((StyleViewComponent)(((CultivationSchedulePanelBase)(this)).u_UIStyleViewComponent)).InitSetting((((byte)(1))) != 0, (StyleViewType)(4), (Button)(((UnityEngine.Component)(((CultivationSchedulePanelBase)(this)).u_ComMaskDetailRectTransform)).GetComponent<UIButton>()), (Action<int, int>)(null));
		}

		private void UpdateStyleViewComponent(int addWillpower = 0)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((StyleViewComponent)(((CultivationSchedulePanelBase)(this)).u_UIStyleViewComponent)).SetData((num2), (TeamSaveData)(null), (VGame.Battle.Model.TeamExtraBuildData)(null), (num3), (addWillpower), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (IList<int>)(null));
					return;
				}
				DungeonComponent dungeonComponent = ((Entity)(YIUIComponent.ClientScene)).DungeonComp();
				num3 = ((DungeonComponent)(dungeonComponent)).GetCharacterAttribute((cfg.ip_character.IPCharacterEnum)((int)_character.IP), (cfg.Cultivation.EAttributeType)(0), (((byte)(1))) != 0);
				num3 += addWillpower;
				num2 = ((DungeonComponent)(dungeonComponent)).GetVtypeByIPCharacterEnum((cfg.ip_character.IPCharacterEnum)((int)_character.IP));
				if (num2 != -1)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void UpdateCoreBoxViewComponent()
		{
			CultivationScheduleComponent cultivationScheduleComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp();
			Dictionary<int, int> dictionary = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetScheduledAttributeRewards();
			Dictionary<int, int> dictionary2 = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetCoreBoxCharacterAttributeRewards();
			((CultivationSchedulePanel)(this)).UpdateCoreBoxTotalLogic((dictionary2.GetValueOrDefault(ExprUtility.Xor((-2097817526), (-2097817525)), 0)));
			((CultivationSchedulePanel)(this)).UpdateCoreBoxCharacter();
			((CultivationSchedulePanel)(this)).UpdateCoreBoxTotalPerception((dictionary.GetValueOrDefault(2, 0)));
			((CultivationSchedulePanel)(this)).UpdateCoreBoxCell((dictionary.GetValueOrDefault(2, ExprUtility.Multiply((-1691519837), (0)))));
		}

		private void UpdateCoreBoxTotalLogic(int add)
		{
			int num = 0;
			TextMeshProUGUI textMeshProUGUI3 = default;
			int num2 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 3:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = ZString.Format((string)("{0}<color=#d7ff5d>+{1}</color>"), (num2), (add));
					goto IL_00a9;
				case 2:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = num2.ToString();
					goto IL_00a9;
				case 1:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						return;
					}
					IL_00a9:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 1;
					continue;
				}
				num2 = ((CultivationBattleComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).BattleComp())).GetCurrentCoreBoxAllAttributes((cfg.Cultivation.EAttributeType)(1));
				TextMeshProUGUI textMeshProUGUI4 = ((CultivationSchedulePanelBase)(this)).u_ComTxt_ValueTotalLogicTextMeshProUGUI;
				if (add <= 0)
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 2;
				}
				else
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 3;
				}
			}
		}

		private void UpdateCoreBoxCharacter()
		{
			switch (0)
			{
			default:
			{
				CultivationScriptComponent cultivationScriptComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp();
				CultivationBattleComponent cultivationBattleComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).BattleComp();
				_boxCharacters.Clear();
				using (IEnumerator<cfg.ip_character.IPCharacterEnum> enumerator = ((CultivationBattleComponent)(cultivationBattleComponent)).GetCurrentCoreBoxCharacters().GetEnumerator())
				{
					CultivationCharacterData cultivationCharacterData = default;
					List<cfg.ip_character.IPCharacterEnum> list2 = default;
					int item = default;
					List<cfg.ip_character.IPCharacterEnum> list3 = default;
					while (true)
					{
						IL_00e9:
						int num = 1;
						while (true)
						{
							List<cfg.ip_character.IPCharacterEnum> list;
							int num2;
							switch (num)
							{
							default:
							{
								cfg.ip_character.IPCharacterEnum current = enumerator.Current;
								cultivationCharacterData = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)current));
								List<cfg.ip_character.IPCharacterEnum> boxCharacters = _boxCharacters;
								if (cultivationCharacterData == null)
								{
									list2 = boxCharacters;
									num = 4;
								}
								else
								{
									list2 = boxCharacters;
									num = 2;
								}
								continue;
							}
							case 1:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								goto end_IL_0074;
							case 0:
								goto IL_00c5;
							case 2:
								list = list2;
								num2 = (int)cultivationCharacterData.IP;
								break;
							case 4:
								list = list2;
								num2 = 0;
								break;
							}
							item = num2;
							list3 = list;
							num = 0;
							continue;
							IL_00c5:
							list3.Add((cfg.ip_character.IPCharacterEnum)item);
							goto IL_00e9;
							continue;
							end_IL_0074:
							break;
						}
						break;
					}
				}
				while (true)
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							num = ((_boxCharacters.Count >= 3) ? 0 : 2);
							continue;
						case 0:
							((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<cfg.ip_character.IPCharacterEnum>)(_boxCharacters), (PooledUIElementCollection<Item_BoxLogicHead>)(_boxLogicHeads), (Action<cfg.ip_character.IPCharacterEnum, Item_BoxLogicHead, int>)(new Action<cfg.ip_character.IPCharacterEnum, Item_BoxLogicHead, int>(SetBoxLogicHeadDataAction)), (RectTransform)(((CultivationSchedulePanelBase)(this)).u_ComSlot_CharaHeadYIUIMatchUIElementSlot.rectTransform), (default)))).Coroutine();
							return;
						}
						break;
					}
					_boxCharacters.Add((cfg.ip_character.IPCharacterEnum)(0));
				}
			}
			}
		}

		private void UpdateCoreBoxTotalPerception(int add)
		{
			int num = 1;
			TextMeshProUGUI textMeshProUGUI3 = default;
			int num2 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 0:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = num2.ToString();
					goto IL_00ae;
				case 2:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = ZString.Format((string)("{0}<color=#d7ff5d>+{1}</color>"), (num2), (add));
					goto IL_00ae;
				case 3:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						return;
					}
					IL_00ae:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 3;
					continue;
				}
				num2 = ((CultivationBattleComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).BattleComp())).GetTargetAllAttributes((cfg.Cultivation.EAttributeType)(2), (((byte)(0))) != 0);
				TextMeshProUGUI textMeshProUGUI4 = ((CultivationSchedulePanelBase)(this)).u_ComTxt_ValueTotalPerceptionTextMeshProUGUI;
				if (add <= 0)
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 0;
				}
				else
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 2;
				}
			}
		}

		private void UpdateCoreBoxCell(int addPerception)
		{
			int num = 8;
			int num2 = default;
			(int, int, bool, int) tuple = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((TMP_Text)(((CultivationSchedulePanelBase)(this)).u_ComTxt_ValueCellInfoTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}/{1}"), (num2), (tuple.Item1)));
					goto IL_01e9;
				case 5:
					((TMP_Text)(((CultivationSchedulePanelBase)(this)).u_ComTxt_TipsTextMeshProUGUI)).text = (string)(ZString.Format((string)(Lang.GetText((300623), (((byte)(0))) != 0)), (tuple.Item4)));
					goto IL_0160;
				case 0:
					((TMP_Text)(((CultivationSchedulePanelBase)(this)).u_ComTxt_TipsTextMeshProUGUI)).text = (string)(Lang.GetText((300811), (((byte)(0))) != 0));
					goto IL_0160;
				case 4:
					((TMP_Text)(((CultivationSchedulePanelBase)(this)).u_ComTxt_ValueCellInfoTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}/{1}>{2}"), (num2), (tuple.Item1), (tuple.Item2)));
					goto IL_01e9;
				case 7:
					((GameObject)(((UnityEngine.Component)(((CultivationSchedulePanelBase)(this)).u_ComTipsRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 6:
					((GameObject)(((UnityEngine.Component)(((CultivationSchedulePanelBase)(this)).u_ComTipsRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					num = ((!tuple.Item3) ? 0 : 5);
					break;
				case 3:
					num = ((tuple.Item1 <= ExprUtility.Multiply((-1691519837), (0))) ? 7 : 6);
					break;
				default:
				{
					CultivationBattleComponent cultivationBattleComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).BattleComp();
					num2 = ((CultivationBattleComponent)(cultivationBattleComponent)).GetCurrentCoreBoxUnlockCellCount();
					tuple = ((CultivationBattleComponent)(cultivationBattleComponent)).GetCurrentCoreBoxCellPreviewMax((addPerception));
					num = ((tuple.Item2 <= tuple.Item1) ? 2 : 4);
					break;
				}
				case 1:
					{
						((TMP_Text)(((CultivationSchedulePanelBase)(this)).u_ComTxt_TipsTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(1), (string)(null), (((byte)(1))) != 0);
						return;
					}
					IL_0160:
					num = 1;
					break;
					IL_01e9:
					num = 3;
					break;
				}
			}
		}

		private void UpdateCharacters()
		{
			switch (0)
			{
			}
			CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
			((CultivationScheduleComponent)(((CultivationComponent)(cultivationComponent)).ScheduleComp())).GetEditingCharacterPosition();
			CultivationScriptComponent cultivationScriptComponent = ((CultivationComponent)(cultivationComponent)).ScriptComp();
			_characters.Clear();
			using (IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(cultivationScriptComponent)).GetDayCharacters().GetEnumerator())
			{
				while (true)
				{
					IL_00a5:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							goto end_IL_006c;
						}
						CultivationCharacterData current = enumerator.Current;
						_characters.Add(current);
						goto IL_00a5;
						continue;
						end_IL_006c:
						break;
					}
					break;
				}
			}
			switch (0)
			{
			}
			((ETTask)(((CultivationSchedulePanel)(this)).MatchCharacterAvatars())).Coroutine();
		}

		[AsyncStateMachine(typeof(<MatchCharacterAvatars>d__40))]
		private unsafe ETTask MatchCharacterAvatars()
		{
			<MatchCharacterAvatars>d__40 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetBoxLogicHeadDataAction(cfg.ip_character.IPCharacterEnum ip, Item_BoxLogicHead item, int index)
		{
			((Item_BoxLogicHead)(item)).Update((cfg.ip_character.IPCharacterEnum)((int)ip));
		}

		private Item_Cultivation_HeadGroup CreateItem_Cultivation_HeadGroup(int arg)
		{
			return YIUIFactory.Instantiate<Item_Cultivation_HeadGroup>((RectTransform)(((CultivationSchedulePanelBase)(this)).u_ComSlot_HeadGroupYIUIMatchUIElementSlot.rectTransform));
		}

		private void SetAvatarComponentDataAction(CultivationCharacterData character, Item_Cultivation_HeadGroup item, int index)
		{
			int num = ((CultivationScheduleComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp())).GetEditingCharacterPosition();
			((Item_Cultivation_HeadGroup)(item)).Update((CultivationCharacterData)(character));
			((Item_Cultivation_HeadGroup)(item)).UpdateSelect((((character.Position == num) ? ((byte)1) : ((byte)0))) != 0);
		}

		private void UpdateSelectedCharacter()
		{
			int num = 0;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				switch (num)
				{
				default:
					cultivationCharacterData = ((CultivationScriptComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp())).GetEditingCharacter();
					if (cultivationCharacterData == null)
					{
						return;
					}
					break;
				case 1:
					_character = cultivationCharacterData;
					((CultivationSchedulePanel)(this)).UpdateName();
					((CultivationSchedulePanel)(this)).UpdatePressure();
					((CultivationSchedulePanel)(this)).UpdateModifiedPressure();
					((CultivationSchedulePanel)(this)).UpdateAttributes();
					((CultivationSchedulePanel)(this)).UpdateStyleViewComponent((ExprUtility.Multiply((-1691519837), (0))));
					((CultivationSchedulePanel)(this)).UpdateGrowthAttributes();
					((CultivationScheduleTip)(((CultivationSchedulePanelBase)(this)).u_UICultivationScheduleTip)).UpdateSchedules((CultivationCharacterData)(_character), (Transform)(null));
					((CultivationSchedulePanel)(this)).UpdateStatuses();
					return;
				}
				num = 1;
			}
		}

		private void UpdateName()
		{
			((TMP_Text)(((CultivationSchedulePanelBase)(this)).u_ComText_CharacterNameTextMeshProUGUI)).text = (string)(_character.Name);
		}

		private void UpdatePressure()
		{
			((Item_PressureBar)(((CultivationSchedulePanelBase)(this)).u_UIItem_PressureBar)).UpdateOrigin((_character.Pressure), (_character.PressureMax));
		}

		private void UpdateModifiedPressure()
		{
			int num = ((CultivationScheduleComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp())).GetScheduledPressureChange((CultivationCharacterData)(_character));
			((Item_PressureBar)(((CultivationSchedulePanelBase)(this)).u_UIItem_PressureBar)).UpdateModified((num));
		}

		private void UpdateAttributes()
		{
			((Item_CultiveRating_Board)(((CultivationSchedulePanelBase)(this)).u_UIItem_CultiveRating_Board)).UpdateAttributes((Dictionary<int, int>)(_character.Attributes));
		}

		private void UpdateGrowthAttributes()
		{
			int num = 0;
			Dictionary<int, int> dictionary = default;
			while (true)
			{
				switch (num)
				{
				default:
					((CultivationSchedulePanel)(this)).UpdateCoreBoxViewComponent();
					dictionary = ((CultivationScheduleComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp())).GetScheduledAttributeRewards((CultivationCharacterData)(_character));
					if (dictionary == null)
					{
						return;
					}
					break;
				case 1:
					((CultivationSchedulePanel)(this)).UpdateAttributeGrowth((cfg.Cultivation.EAttributeType)(0), (dictionary.GetValueOrDefault(0, 0)));
					((CultivationSchedulePanel)(this)).UpdateAttributeGrowth((cfg.Cultivation.EAttributeType)(1), (dictionary.GetValueOrDefault(ExprUtility.Xor((-2097817526), (-2097817525)), ExprUtility.Multiply((-1691519837), (0)))));
					((CultivationSchedulePanel)(this)).UpdateAttributeGrowth((cfg.Cultivation.EAttributeType)(2), (dictionary.GetValueOrDefault(2, ExprUtility.Multiply((-1691519837), (0)))));
					return;
				}
				num = 1;
			}
		}

		private void UpdateAttributeGrowth(cfg.Cultivation.EAttributeType type, int growthValue)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((Item_CultiveRating_Board)(((CultivationSchedulePanelBase)(this)).u_UIItem_CultiveRating_Board)).UpdateAttributeGrowth((cfg.Cultivation.EAttributeType)((int)type), (growthValue));
					if (type == cfg.Cultivation.EAttributeType.Willpower)
					{
						break;
					}
					return;
				case 0:
					((CultivationSchedulePanel)(this)).UpdateStyleViewComponent((growthValue));
					return;
				}
				num = 0;
			}
		}

		private void UpdateStatuses()
		{
			int num = 0;
			CultivationCharacterData cultivationCharacterData = default;
			List<CultivationCharacterStatusData> list = default;
			Func<CultivationCharacterStatusData, bool> func = default;
			while (true)
			{
				CultivationCharacterData cultivationCharacterData2;
				List<CultivationCharacterStatusData> list2;
				Func<CultivationCharacterStatusData, bool> func2;
				switch (num)
				{
				case 1:
					cultivationCharacterData2 = cultivationCharacterData;
					list2 = list;
					func2 = (<>c.<>9__51_0 = (CultivationCharacterStatusData x) => x.IsStatusVisible);
					goto IL_0061;
				default:
					cultivationCharacterData2 = _character;
					list2 = _statuses;
					func2 = <>c.<>9__51_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						cultivationCharacterData = cultivationCharacterData2;
						num = 1;
						break;
					}
					goto IL_0061;
				case 2:
					{
						((CultivationCharacterData)(cultivationCharacterData)).GetStatusList((List<CultivationCharacterStatusData>)(list), (Func<CultivationCharacterStatusData, bool>)(func));
						((CultivationSchedulePanel)(this)).GetSortStatusList();
						((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<CultivationCharacterStatusData>)(_statuses), (PooledUIElementCollection<CultivationStatusBrief>)(_statusBriefs), (Action<CultivationCharacterStatusData, CultivationStatusBrief, int>)(new Action<CultivationCharacterStatusData, CultivationStatusBrief, int>(SetStatusBriefDataAction)), (RectTransform)(((CultivationSchedulePanelBase)(this)).u_ComContainer_StatusesRectTransform), (default)))).Coroutine();
						return;
					}
					IL_0061:
					func = func2;
					list = list2;
					cultivationCharacterData = cultivationCharacterData2;
					num = 2;
					break;
				}
			}
		}

		private void SetStatusBriefDataAction(CultivationCharacterStatusData data, CultivationStatusBrief item, int index)
		{
			((CultivationStatusBrief)(item)).SetCharacterStatusClick((Func<CultivationCharacterStatusData, CultivationStatusBrief, ETTask>)(new Func<CultivationCharacterStatusData, CultivationStatusBrief, ETTask>(StatusClickCallback)));
			((CultivationStatusBrief)(item)).UpdateCharacterStatus((CultivationCharacterStatusData)(data));
			((ETTask)(((CultivationStatusBrief)(item)).PlayShowAnimation())).Coroutine();
		}

		private void GetSortStatusList()
		{
			_statuses.Sort((CultivationCharacterStatusData s1, CultivationCharacterStatusData s2) =>
			{
				int value = ((CultivationSchedulePanel)(this)).GetPriorityFromConfig((s1.ID));
				return ((CultivationSchedulePanel)(this)).GetPriorityFromConfig((s2.ID)).CompareTo(value);
			});
		}

		private int GetPriorityFromConfig(int statusId)
		{
			int num = 6;
			cfg.Cultivation.CCultivationStatus cCultivationStatus = default;
			cfg.Cultivation.CultivateStatusTypeBase cultivateStatusTypeBase = default;
			while (true)
			{
				switch (num)
				{
				default:
					cCultivationStatus = ((cfg.Cultivation.TbCultivationStatus)(((Tables)(CfgManager.tables)).TbCultivationStatus)).GetOrDefault((statusId));
					num = ((cCultivationStatus != null) ? 1 : 4);
					break;
				case 5:
					return 2;
				case 1:
					cultivateStatusTypeBase = ((cfg.Cultivation.CCultivationStatus)(cCultivationStatus)).StatusType;
					num = ((!(cultivateStatusTypeBase is cfg.Cultivation.CultivateStatusTypeLeader)) ? 3 : 5);
					break;
				case 4:
					return 0;
				case 0:
					return ExprUtility.Xor((-2097817526), (-2097817525));
				case 3:
					num = ((!(cultivateStatusTypeBase is cfg.Cultivation.CultivateStatusTypeCharacterInit)) ? 2 : 0);
					break;
				case 2:
					return 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<UpdateHeader>d__55))]
		private unsafe ETTask UpdateHeader()
		{
			<UpdateHeader>d__55 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<BackCallback>d__56))]
		private unsafe ETTask BackCallback()
		{
			<BackCallback>d__56 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<HideHeader>d__57))]
		private unsafe ETTask HideHeader(bool tween = false)
		{
			<HideHeader>d__57 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.tween = tween;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnEditingCharacterChanged(Evt_UI_CultivationEditingCharacterChanged evt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((evt.CharacterPosition == -1) ? 0 : 2);
					break;
				case 0:
					((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
					return;
				case 2:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
					((CultivationSchedulePanel)(this)).UpdateCharactersSelectState();
					((CultivationSchedulePanel)(this)).UpdateSelectedCharacter();
					((CultivationSchedulePanel)(this)).UpdateCurrentView();
					return;
				}
			}
		}

		private void UpdateCharactersSelectState()
		{
			((CultivationSchedulePanel)(this)).UpdateCharacters();
		}

		private void UpdateCharactersScheduleState()
		{
			((CultivationSchedulePanel)(this)).UpdateCharacters();
		}

		private void UpdateCurrentView()
		{
			int num = 3;
			BaseView baseView = default;
			CultivationScheduleView cultivationScheduleView = default;
			CultivationScheduleWatchView cultivationScheduleWatchView = default;
			while (true)
			{
				switch (num)
				{
				default:
					baseView = u_CurrentOpenView;
					cultivationScheduleView = baseView as CultivationScheduleView;
					num = ((cultivationScheduleView == null) ? 0 : 2);
					break;
				case 2:
					((CultivationScheduleView)(cultivationScheduleView)).Update();
					return;
				case 0:
					cultivationScheduleWatchView = baseView as CultivationScheduleWatchView;
					if (cultivationScheduleWatchView != null)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					((CultivationScheduleWatchView)(cultivationScheduleWatchView)).Update();
					return;
				}
			}
		}

		private void OnScheduleChanged(Evt_CultivationCharacterScheduleChanged evt)
		{
			((CultivationSchedulePanel)(this)).UpdateModifiedPressure();
			((CultivationSchedulePanel)(this)).UpdateGrowthAttributes();
			((CultivationScheduleTip)(((CultivationSchedulePanelBase)(this)).u_UICultivationScheduleTip)).UpdateSchedules((CultivationCharacterData)(_character), (Transform)(null));
			((CultivationSchedulePanel)(this)).UpdateCharactersScheduleState();
		}

		private void OnScheduleConfirmed(Evt_CultivationScheduleConfirmed evt)
		{
			((CultivationSchedulePanel)(this)).UpdateCharactersScheduleState();
			((CultivationSchedulePanel)(this)).SwitchToNextUnconfirmedCharacter();
		}

		private void SwitchToNextUnconfirmedCharacter()
		{
			int num = 1;
			CultivationScheduleComponent cultivationScheduleComponent = default;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((CultivationScheduleComponent)(cultivationScheduleComponent)).SetEditingCharacterPosition((cultivationCharacterData.Position), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (1));
					return;
				default:
				{
					CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					cultivationScheduleComponent = ((CultivationComponent)(cultivationComponent)).ScheduleComp();
					cultivationCharacterData = ((CultivationScriptComponent)(((CultivationComponent)(cultivationComponent)).ScriptComp())).GetNextUnconfirmedCharacter((cfg.ip_character.IPCharacterEnum)((int)_character.IP));
					num = ((cultivationCharacterData == null) ? 2 : 0);
					break;
				}
				case 2:
					((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
					((NewbieGuideComponent)(((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp())).TryStartSurveyGuide();
					return;
				}
			}
		}

		private void OnCharacterPositionChanged(Evt_CultivationCharacterPositionChanged evt)
		{
			((CultivationSchedulePanel)(this)).UpdateCharacters();
		}

		private void OnCharacterFormChanged(Evt_CultivationCharacterFormChanged evt)
		{
			((CultivationSchedulePanel)(this)).UpdateCharacters();
		}

		private void OnCharacterPressureChanged(Evt_CultivationCharacterPressureChanged evt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((ICultivationCharacterPropertyChangeEvt<CultivationCharacterPressureChangeInfo>)(evt)).IsCharacterChanged((cfg.ip_character.IPCharacterEnum)((int)_character.IP)))
					{
						break;
					}
					return;
				case 0:
					((CultivationSchedulePanel)(this)).UpdatePressure();
					((CultivationSchedulePanel)(this)).UpdateModifiedPressure();
					return;
				}
				num = 0;
			}
		}

		private void OnCharacterAttributesChanged(Evt_CultivationCharacterAttributesChanged evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CultivationSchedulePanel)(this)).UpdateAttributes();
					((CultivationSchedulePanel)(this)).UpdateGrowthAttributes();
					return;
				}
				if (!((ICultivationCharacterPropertyChangeEvt<CultivationCharacterAttributeChangeInfo>)(evt)).IsCharacterChanged((cfg.ip_character.IPCharacterEnum)((int)_character.IP)))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void OnCharacterSpecialitiesChanged(Evt_CultivationCharacterSpecialitiesChanged evt)
		{
			((CultivationScheduleTip)(((CultivationSchedulePanelBase)(this)).u_UICultivationScheduleTip)).UpdateSchedules((CultivationCharacterData)(_character), (Transform)(null));
		}

		private void OnCharacterStatuesChanged(Evt_CultivationCharacterStatusesChanged evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CultivationSchedulePanel)(this)).UpdateStatuses();
					return;
				}
				if (((ICultivationCharacterPropertyChangeEvt<CultivationCharacterStatusChangeInfo>)(evt)).IsCharacterChanged((cfg.ip_character.IPCharacterEnum)((int)_character.IP)))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void OnRefreshScheduleConfirmState(Evt_UI_CultivationUpdateScheduleConfirmState evt)
		{
			((CultivationSchedulePanel)(this)).UpdateCharactersScheduleState();
		}

		private void OnRefreshScheduleRewardBonus(Evt_UI_CultivationUpdateScheduleRewardBonus evt)
		{
			((CultivationSchedulePanel)(this)).UpdateGrowthAttributes();
		}

		private void OnRefreshSchedulePressuresBonus(Evt_UI_CultivationUpdateSchedulePressureBonus evt)
		{
			((CultivationSchedulePanel)(this)).UpdateModifiedPressure();
		}

		private void OnRefreshLiveExtraCondition(Evt_UI_CultivationUpdateLiveExtraCondition evt)
		{
			((CultivationSchedulePanel)(this)).UpdateGrowthAttributes();
			((CultivationScheduleTip)(((CultivationSchedulePanelBase)(this)).u_UICultivationScheduleTip)).UpdateSchedules((CultivationCharacterData)(_character), (Transform)(null));
		}

		private void OnBubbleStoryStart(Evt_CultivationLogicStoryPlayStart evt)
		{
						goto __obf_state_734_default;
			__obf_state_734_5:
				if (evt.Type != (ECultivationStorySourceType)2)
				{
					return;
				}
				goto IL_009a;
			__obf_state_734_1:
				if (evt.Type == (ECultivationStorySourceType)2)
				{
					goto __obf_state_734_2;
				}
				goto IL_0049;
			__obf_state_734_0:
				if (evt.Type != (ECultivationStorySourceType)3)
				{
					goto __obf_state_734_5;
				}
				goto IL_009a;
			__obf_state_734_2:
				if (!CultivationStoryUtil.ShouldHideForStageStory((evt.LogicID)))
				{
					return;
				}
				goto IL_0049;
			__obf_state_734_default:
				if (!evt.IsGuideStory)
				{
					goto __obf_state_734_0;
				}
				goto IL_009a;
			__obf_state_734_3:
				if (!evt.IsGuideStory)
				{
					goto __obf_state_734_1;
				}
				goto IL_0049;
			__obf_state_734_6:
				{
					_hidingStories.Add((evt.Type, evt.LogicID, evt.IsGuideStory));
					((ETTask)(((CultivationSchedulePanel)(this)).HidePanel())).Coroutine();
					return;
				}
			IL_009a:
				goto __obf_state_734_3;
			IL_0049:
				goto __obf_state_734_6;


		}

		private void OnBubbleStoryEnd(Evt_CultivationLogicStoryPlayEnd evt)
		{
						goto __obf_state_735_default;
			__obf_state_735_2:
				if (_hidingStories.Count <= 0)
				{
					goto __obf_state_735_0;
				}
				return;
			__obf_state_735_default:
				if (!_hidingStories.Remove((evt.Type, evt.LogicID, evt.IsGuideStory)))
				{
					return;
				}
				goto __obf_state_735_2;
			__obf_state_735_0:
				((ETTask)(((CultivationSchedulePanel)(this)).ShowPanel())).Coroutine();
				return;


		}

		private void OnScheduleTopOptionChanged(Evt_UI_CultivationScheduleTopOptionChange evt)
		{
			((CultivationSchedulePanel)(this)).SetAvatarComponentsExpand((((evt.TopOption == 2) ? ((byte)1) : ((byte)0))) != 0);
		}

		private void SetAvatarComponentsExpand(bool expand)
		{
			switch (0)
			{
			}
			using (IEnumerator<Item_Cultivation_HeadGroup> enumerator = _avatarComponents.GetEnumerator())
			{
				while (true)
				{
					IL_0065:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								goto end_IL_002e;
							}
							num = 1;
							continue;
						}
						((Item_Cultivation_HeadGroup)(enumerator.Current)).SetIsExpand(((expand ? ((byte)1) : ((byte)0))) != 0);
						goto IL_0065;
						continue;
						end_IL_002e:
						break;
					}
					break;
				}
			}
			switch (0)
			{
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((CultivationSchedulePanelBase)(this)).u_ComSlot_HeadGroupYIUIMatchUIElementSlot.rectTransform));
		}

		[AsyncStateMachine(typeof(<HidePanel>d__79))]
		private unsafe ETTask HidePanel()
		{
			<HidePanel>d__79 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowPanel>d__80))]
		private unsafe ETTask ShowPanel()
		{
			<ShowPanel>d__80 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe void InitTabView()
		{
			_multiScroll = ((UnityEngine.Component)(((CultivationSchedulePanelBase)(this)).u_ComThreeViewScrollRect)).GetOrAddComponent<CMultiScroll>();
			Rect rect = ((RectTransform)(((CultivationSchedulePanelBase)(this)).u_ComImg_SelectLineRectTransform)).rect;
			float num = ((Rect*)((nint)(&rect)))->width;
			List<MultiScrollItem> list = new List<MultiScrollItem>
			{
				new MultiScrollItem(),
				new MultiScrollItem
				{
					LoopScrollRect = ((Group_StyleSkillListBase)(((StyleViewComponentBase)(((CultivationSchedulePanelBase)(this)).u_UIStyleViewComponent)).u_UIGroup_StyleSkillList)).u_ComLoopScrollVerticalLoopVerticalScrollRect,
					Direction = (ScrollOrientation)ExprUtility.Xor((-2097817526), (-2097817525))
				},
				new MultiScrollItem()
			};
			((CMultiScroll)(_multiScroll)).Init((ScrollOrientation)(ExprUtility.Multiply((-1691519837), (0))), (ScrollRect)(((CultivationSchedulePanelBase)(this)).u_ComThreeViewScrollRect), (List<MultiScrollItem>)(list), (RectTransform)(((CultivationSchedulePanelBase)(this)).u_ComImg_SelectLineRectTransform), (Action<int>)(new Action<int>(OnTabChange)), (System.Action)(new System.Action(OnBeforeScroll)), (num));
		}

		private void OnTabChange(int index)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (index == 2)
					{
						num = 1;
						break;
					}
					return;
				default:
					((CultivationSchedulePanel)(this)).OnBeforeScroll();
					((CultivationSchedulePanelBase)(this)).ApplyStateTabSelect((CultivationSchedulePanelBase.ETabSelect)(index));
					num = ((index == (1)) ? 2 : 0);
					break;
				case 2:
					((ETTask)(((CultivationSchedulePanel)(this)).MarkTabViewed((ERedDot)(42)))).Coroutine();
					return;
				case 1:
					((ETTask)(((CultivationSchedulePanel)(this)).MarkTabViewed((ERedDot)(43)))).Coroutine();
					return;
				}
			}
		}

		private void RefreshDetailTabs()
		{
			bool flag = default;
						goto __obf_state_736_default;
			__obf_state_736_1:
				((Behaviour)(_multiScroll)).enabled = ((flag ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0114;
			__obf_state_736_default:
				flag = CultivationHudUnlockUtil.IsScheduleDetailTabUnlocked();
				((GameObject)(((UnityEngine.Component)(((CultivationSchedulePanelBase)(this)).u_ComSkillLock)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
				((GameObject)(((UnityEngine.Component)(((CultivationSchedulePanelBase)(this)).u_ComCoreBoxLock)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
				((GameObject)(((UnityEngine.Component)(((CultivationSchedulePanelBase)(this)).u_ComSkillRedPointRectTransform)).gameObject)).SetActive(((CultivationHudUnlockUtil.ShouldShowScheduleTabRedPoint((ERedDot)(42)) ? ((byte)1) : ((byte)0))) != 0);
				((GameObject)(((UnityEngine.Component)(((CultivationSchedulePanelBase)(this)).u_ComCoreBoxRedPointRectTransform)).gameObject)).SetActive(((CultivationHudUnlockUtil.ShouldShowScheduleTabRedPoint((ERedDot)(ExprUtility.Xor((-239410172), (-239410129)))) ? ((byte)1) : ((byte)0))) != 0);
				if ((UnityEngine.Object)(_multiScroll) != (UnityEngine.Object)(null))
				{
					goto __obf_state_736_1;
				}
				goto IL_0114;
			__obf_state_736_2:
				{
					((ScrollRect)(((CultivationSchedulePanelBase)(this)).u_ComThreeViewScrollRect)).horizontal = ((flag ? ((byte)1) : ((byte)0))) != 0;
					return;
				}
			IL_0114:
				goto __obf_state_736_2;


		}

		[AsyncStateMachine(typeof(<MarkTabViewed>d__85))]
		private unsafe ETTask MarkTabViewed(ERedDot redDot)
		{
			<MarkTabViewed>d__85 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.redDot = redDot;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnBeforeScroll()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((default));
		}

		private void OnStyleViewComponentShowPop(Evt_UI_CultivationScheduleShowSkillDetail evt)
		{
						goto __obf_state_737_default;
			__obf_state_737_1:
				((Transform)(evt.PopSlot)).SetParent((Transform)(((CultivationSchedulePanelBase)(this)).u_ComTempRectTransform), (((byte)(1))) != 0);
				Canvas.ForceUpdateCanvases();
				ClampVerticalToScreen((RectTransform)(evt.PopSlot), (Camera)(((UICameraMgr)(UICameraMgr.Instance)).uiCamera));
				return;
			__obf_state_737_3:
				((Transform)(evt.CloseSlot)).SetParent((Transform)(((CultivationSchedulePanelBase)(this)).u_ComTempRectTransform), (((byte)(1))) != 0);
				goto IL_00ea;
			__obf_state_737_default:
				if ((UnityEngine.Object)(evt.CloseSlot) != (UnityEngine.Object)(null))
				{
					goto __obf_state_737_3;
				}
				goto IL_00ea;
			__obf_state_737_0:
				{
					if ((UnityEngine.Object)(evt.PopSlot) != (UnityEngine.Object)(null))
					{
						goto __obf_state_737_1;
					}
					return;
				}
			IL_00ea:
				goto __obf_state_737_0;


		}
	}
}
