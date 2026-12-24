namespace VGame.YIUI.GloryMemory
{
	public sealed class SlotDetailsView : SlotDetailsViewBase, IYIUIOpen<int, int, bool>, IYIUIOpen
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass22_0
		{
			public List<(string title, string content)> contentList;

			public SlotDetailsView <>4__this;

			internal void <OpenUpgradeTip>b__1(object o)
			{
				int num = 0;
				ScrollRulesGroup scrollRulesGroup = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						((ScrollRulesGroup)(scrollRulesGroup)).SetData((List<(string title, string content)>)(contentList));
						return;
					}
					scrollRulesGroup = o as ScrollRulesGroup;
					if (scrollRulesGroup != null)
					{
						num = 1;
						continue;
					}
					return;
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SlotDetailsView <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__list>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SlotDetailsView slotDetailsView = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__list>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num == 0) ? 1 : 3);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00f8;
							default:
								list.Add(((SlotDetailsView)(slotDetailsView)).<>n__1());
								list.Add(((SlotDetailsView)(slotDetailsView)).PlayNextBtnHideAnimation());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_00f8;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00f8:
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
									goto IL_01bf;
								}
								break;
							case 0:
								((IDisposable)<__list>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_01bf:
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
					<__list>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__list>5__2 = default;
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
		private struct <OnOpen>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006d;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_006d;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_006d:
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
		private struct <OnOpen>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public SlotDetailsView <>4__this;

			public int teamId;

			public int showPos;

			public bool showNextStep;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SlotDetailsView slotDetailsView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 4);
					ETTask eTTask = default;
					GloryMemorySlotDetailData gloryMemorySlotDetailData = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f2;
						case 1:
							((ETTask)(eTTask)).GetResult();
							slotDetailsView._teamId = teamId;
							slotDetailsView._showPos = showPos;
							slotDetailsView._showNextStep = showNextStep;
							gloryMemorySlotDetailData = ((GloryMemoryComponent)(((SlotDetailsView)(slotDetailsView))._gloryMemoryComponent)).GetSlotDetailDataByTeamIdAndShowPosition((teamId), (showPos));
							num2 = ((gloryMemorySlotDetailData == null) ? 2 : 5);
							continue;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00f2;
						case 2:
						{
							Log.LogError((string)("[GloryMemory][UI] 槽位详情不存在: teamId={0}, showPos={1}"), (teamId), (showPos));
							int num3 = 0;
							int num4 = 0;
							TraceRt.ViewEnter((495469574));
							UIHelper.ShowTips((string)("队伍详情数据不存在"), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							flag = (byte)(0) != 0;
							break;
						}
						case 5:
							{
								((SlotDetailsView)(slotDetailsView)).SetData((GloryMemorySlotDetailData)(gloryMemorySlotDetailData));
								flag = (byte)(1) != 0;
								break;
							}
							IL_00f2:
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
		private struct <OnOpenTween>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SlotDetailsView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SlotDetailsView slotDetailsView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 8 : 7);
					ETTask eTTask = default;
					CultivationSettlementComponent cultivationSettlementComponent2 = default;
					NewbieGuideComponent newbieGuideComponent = default;
					int num4 = default;
					while (true)
					{
						int num3;
						switch (num2)
						{
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_013e;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							num3 = (((cultivationSettlementComponent2.FinalSuccess ? 1 : 0) == 0) ? 1 : 0);
							break;
						default:
							eTTask = ((ETTask)(((SlotDetailsView)(slotDetailsView)).<>n__0())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_013e;
						case 2:
							if (((NewbieGuideComponent)(newbieGuideComponent)).IsGuideCompleted((0x6FAC19BA ^ 1870787691)))
							{
								num2 = 3;
								continue;
							}
							goto end_IL_0037;
						case 6:
							num3 = ExprUtility.Multiply((-1691519837), (0));
							break;
						case 3:
							((NewbieGuideComponent)(newbieGuideComponent)).TryStartCultivationFailurePopGuide();
							goto end_IL_0037;
						case 0:
							if (num4 != 0)
							{
								num2 = 2;
								continue;
							}
							goto end_IL_0037;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								((ETTask)(((SlotDetailsView)(slotDetailsView)).PlayNextBtnShowAnimation())).Coroutine();
								newbieGuideComponent = ((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp();
								CultivationSettlementComponent cultivationSettlementComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).SettlementComp();
								if (cultivationSettlementComponent == null)
								{
									cultivationSettlementComponent2 = cultivationSettlementComponent;
									num2 = 6;
								}
								else
								{
									cultivationSettlementComponent2 = cultivationSettlementComponent;
									num2 = 1;
								}
								continue;
							}
							IL_013e:
							num2 = 4;
							continue;
						}
						num4 = num3;
						num2 = 0;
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
		private struct <OpenCoreBoxEditorAsync>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SlotDetailsView <>4__this;

			private TeamSaveData <saveData>5__2;

			private VGame.Battle.Model.TeamExtraBuildData <extraData>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SlotDetailsView slotDetailsView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 11 : 5);
					GloryMemorySlotDetailData gloryMemorySlotDetailData = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							gloryMemorySlotDetailData = ((GloryMemoryComponent)(((SlotDetailsView)(slotDetailsView))._gloryMemoryComponent)).GetSlotDetailDataByTeamIdAndShowPosition((slotDetailsView._teamId), (slotDetailsView._showPos));
							num2 = ((gloryMemorySlotDetailData != null) ? 2 : 8);
							continue;
						case 1:
							<saveData>5__2 = ((GloryMemoryComponent)(((SlotDetailsView)(slotDetailsView))._gloryMemoryComponent)).GetTeamSaveDataFromSlotDetail((GloryMemorySlotDetailData)(gloryMemorySlotDetailData), (((byte)(0))) != 0);
							((GloryMemoryComponent)(((SlotDetailsView)(slotDetailsView))._gloryMemoryComponent)).BeginCellBoxEdit((slotDetailsView._teamId), (gloryMemorySlotDetailData.ThirdKey), (TeamSaveData)(<saveData>5__2));
							<extraData>5__3 = ((GloryMemoryComponent)(((SlotDetailsView)(slotDetailsView))._gloryMemoryComponent)).GetExtraBuildDataFromSlotDetail((GloryMemorySlotDetailData)(gloryMemorySlotDetailData));
							eTTask = ((ETTask)(((BaseView)(slotDetailsView)).CloseAsync((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_03a5;
						case 8:
						{
							int num5 = 0;
							int num6 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((353300239));
							UIHelper.ShowTips((string)("请求队伍详情数据失败"), (TipsMode)(num5), (num6));
							TraceRt.ViewExit();
							break;
						}
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03b1;
						default:
							num2 = ((num != (1)) ? 9 : 3);
							continue;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03a5;
						case 2:
							num2 = ((gloryMemorySlotDetailData.CellBox != null) ? 1 : 6);
							continue;
						case 10:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
						{
							int num3 = 0;
							int num4 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((270338211));
							UIHelper.ShowTips((string)("芯盒数据不存在"), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							break;
						}
						case 7:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync((string)("BoardEditorPanelPanel"), (TeamSaveData)(<saveData>5__2), (0), (VGame.Battle.Model.TeamExtraBuildData)(<extraData>5__3), (eBoardEditorOpenMode)(0), (string)("SlotDetailsView"), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_03b1;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_03a5:
							num2 = 7;
							continue;
							IL_03b1:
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
					<saveData>5__2 = null;
					<extraData>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<saveData>5__2 = null;
				<extraData>5__3 = null;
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
		private struct <PlayNextBtnHideAnimation>d__36 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SlotDetailsView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SlotDetailsView slotDetailsView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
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
						default:
						{
							CanvasGroup canvasGroup = ((UnityEngine.Component)(((SlotDetailsViewBase)(slotDetailsView)).u_UIBtn_Common_Big.OwnerRectTransform)).GetOrAddComponent<CanvasGroup>();
							((CanvasGroup)(canvasGroup)).alpha = (1908845755);
							((CanvasGroup)(canvasGroup)).DOFade((1913848805), (-300083321));
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((200), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0147;
						}
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0147;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((UIBase)(((SlotDetailsViewBase)(slotDetailsView)).u_UIBtn_Common_Big)).SetActive(((slotDetailsView._showNextStep ? ((byte)1) : ((byte)0))) != 0);
								break;
							}
							IL_0147:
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
		private struct <PlayNextBtnShowAnimation>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SlotDetailsView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SlotDetailsView slotDetailsView = <>4__this;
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
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c8;
						default:
						{
							((UIBase)(((SlotDetailsViewBase)(slotDetailsView)).u_UIBtn_Common_Big)).SetActive(((slotDetailsView._showNextStep ? ((byte)1) : ((byte)0))) != 0);
							CanvasGroup canvasGroup = ((UnityEngine.Component)(((SlotDetailsViewBase)(slotDetailsView)).u_UIBtn_Common_Big.OwnerRectTransform)).GetOrAddComponent<CanvasGroup>();
							((CanvasGroup)(canvasGroup)).alpha = (1913848805);
							((CanvasGroup)(canvasGroup)).DOFade((1908845755), (-300083321));
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((200), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00c8;
						}
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00c8:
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

		private List<Item_CharacterDetails> _characterDetailsList = new List<Item_CharacterDetails>();

		private bool _showNextStep;

		private GloryMemorySlotDetailData _currentData;

		private int _teamId;

		private int _showPos;

		private bool _clickPopConfirm;

		private GloryMemoryComponent _gloryMemoryComponent => ((Entity)(YIUIComponent.ClientScene)).GloryMemoryComp();

		public int TeamId => _teamId;

		public int ShowPos => _showPos;

		public bool ShowNextStep => _showNextStep;

		protected override void Initialize()
		{
			int num = 3;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_GloryMemorySlotDetailChanged>)(new Action<Evt_GloryMemorySlotDetailChanged>(OnSlotDetailChanged)), (((byte)(0))) != 0);
					goto case 0;
				case 2:
					((TMP_Text)(((SlotDetailsViewBase)(this)).u_ComTxt_TipsTextMeshProUGUI)).text = (string)(Lang.GetText((1440011), (((byte)(0))) != 0));
					return;
				}
				_characterDetailsList.Add(((SlotDetailsViewBase)(this)).u_UIItem_CharacterDetails_1);
				_characterDetailsList.Add(((SlotDetailsViewBase)(this)).u_UIItem_CharacterDetails_2);
				_characterDetailsList.Add(((SlotDetailsViewBase)(this)).u_UIItem_CharacterDetails_3);
				_characterDetailsList.Add(((SlotDetailsViewBase)(this)).u_UIItem_CharacterDetails_4);
				((Btn_Common_Big)(((SlotDetailsViewBase)(this)).u_UIBtn_Common_Big)).SetBtnName((string)("下一步"));
				((Btn_Common_Big)(((SlotDetailsViewBase)(this)).u_UIBtn_Common_Big)).SetBtnAction((UnityAction)(new UnityAction(OnClickNextStep)));
				((UIBase)(((SlotDetailsViewBase)(this)).u_UIBtn_Common_Big)).SetActive((((byte)(0))) != 0);
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 0;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 1;
				}
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideFlowStart>)(new Action<Evt_NewbieGuideFlowStart>(OnGuideFlowStart)), (((byte)(0))) != 0);
		}

		protected override void OnDisable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideFlowStart>)(new Action<Evt_NewbieGuideFlowStart>(OnGuideFlowStart)));
		}

		protected override void OnDestroy()
		{
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_GloryMemorySlotDetailChanged>)(new Action<Evt_GloryMemorySlotDetailChanged>(OnSlotDetailChanged)));
					return;
				}
				((Btn_Common_Big)(((SlotDetailsViewBase)(this)).u_UIBtn_Common_Big)).RemoveAllBtnActions();
				EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 0;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 1;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__13))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__14))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenStart()
		{
			((BaseView)(this)).OnOpenTweenStart();
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30132), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__16))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__17))]
		public unsafe ETTask<bool> OnOpen(int teamId, int showPos, bool showNextStep)
		{
			<OnOpen>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.teamId = teamId;
			obj.showPos = showPos;
			obj.showNextStep = showNextStep;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnClickNextStep()
		{
			int num = 3;
			GloryMemoryPanel gloryMemoryPanel = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					_showNextStep = (byte)(0) != 0;
					gloryMemoryPanel = ((BaseView)(this)).Owner as GloryMemoryPanel;
					num = ((gloryMemoryPanel == null) ? 1 : 2);
					continue;
				case 2:
					((GloryMemoryPanel)(gloryMemoryPanel)).OpenTeamBriefViewAfterSettle();
					return;
				case 1:
					Log.LogError((string)("[GloryMemory][UI] SlotDetailsView 找不到所属 GloryMemoryPanel"));
					return;
				}
				if (!_showNextStep)
				{
					return;
				}
				num = 0;
			}
		}

		protected override void OnEventOpenCoreBoxAction()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30014), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
			((ETTask)(((SlotDetailsView)(this)).OpenCoreBoxEditorAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<OpenCoreBoxEditorAsync>d__20))]
		private unsafe ETTask OpenCoreBoxEditorAsync()
		{
			<OpenCoreBoxEditorAsync>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventClickUpgradeTipAction()
		{
			((SlotDetailsView)(this)).OpenUpgradeTip();
		}

		private void OpenUpgradeTip()
		{
			int num = 0;
			<>c__DisplayClass22_0 CS$<>8__locals5 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 2:
					num3 = 1440009;
					goto IL_0099;
				default:
					CS$<>8__locals5 = new <>c__DisplayClass22_0();
					CS$<>8__locals5.<>4__this = this;
					num = ((((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).GetScriptType() == (cfg.Cultivation.EScriptType)(1)) ? 2 : 1);
					break;
				case 1:
					num3 = ExprUtility.Add((-1318243605), (1319683613));
					goto IL_0099;
				case 3:
					{
						List<TextParagraph> list = Lang.GetTextParagraphs((string)(Lang.GetText((num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)));
						CS$<>8__locals5.contentList = new List<(string, string)>(list.Count);
						List<TextParagraph>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0140:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00f3;
										}
										num = 0;
										continue;
									}
									TextParagraph current = enumerator.Current;
									CS$<>8__locals5.contentList.Add((current.Title, current.Content));
									goto IL_0140;
									continue;
									end_IL_00f3:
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
							Title = Lang.GetText((ExprUtility.Xor((-1985654976), (-1984907705))), (((byte)(0))) != 0),
							ContentPrefabPath = "VGameUI/Common/Prefabs/Item/ScrollRulesGroup.prefab",
							UIType = typeof(ScrollRulesGroup),
							SetupUIAction = CS$<>8__locals5.<OpenUpgradeTip>b__1,
							OkLabel = Lang.GetText((1440010), (((byte)(0))) != 0),
							Style = (MessageBoxStyle)(1),
							PopupState = (CommonPopupState)2,
							ConfirmBtnStyle = (BtnPopupStyle)ExprUtility.Multiply((-1691519837), (0)),
							Callback = callback
						};
						TraceRt.ViewEnter((371095858));
						UIHelper.ShowPopup((PopupData)(popupData));
						TraceRt.ViewExit();
						return;
					}
					IL_0099:
					num2 = num3;
					num = 3;
					break;
				}
			}
		}

		private void OnGuideFlowStart(Evt_NewbieGuideFlowStart evt)
		{
			int num = 2;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					((SlotDetailsView)(this)).OpenUpgradeTip();
					System.Action completeCallback = evt.CompleteCallback;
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
				default:
					if (evt.GuideId == ExprUtility.Multiply((1971437075), (-984452589)))
					{
						num = 1;
						break;
					}
					return;
				case 0:
					return;
				case 3:
					action();
					return;
				}
			}
		}

		private void OnFindGuideTarget(Evt_NewbieGuideFindTargetUI evt)
		{
			if (evt == null)
			{
				return;
			}
			int num = 7;
			int result = default;
			Item_CharacterDetails item_CharacterDetails = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (result > _characterDetailsList.Count)
					{
						return;
					}
					num = 2;
					break;
				case 9:
					if ((UnityEngine.Object)(item_CharacterDetails.OwnerRectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				case 4:
					num = ((evt.Type != (EGuideSpecialTargetType)2011) ? 11 : 3);
					break;
				case 6:
					if (!int.TryParse(evt.Param, out result))
					{
						return;
					}
					num = 8;
					break;
				case 11:
					if (evt.Type != (EGuideSpecialTargetType)5807)
					{
						return;
					}
					num = 6;
					break;
				case 5:
					item_CharacterDetails = _characterDetailsList[result - (1)];
					if (item_CharacterDetails != null)
					{
						num = 9;
						break;
					}
					return;
				case 1:
					if (((SlotDetailsView)(this)).FindMemberByShowPos((List<GloryMemorySlotMemberDetailData>)(_currentData.Members), (result - (1))) == null)
					{
						return;
					}
					num = 5;
					break;
				case 8:
					if (result < (1))
					{
						return;
					}
					num = 10;
					break;
				default:
					if (!(UnityEngine.Object)(evt.Result) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 2:
					if (_currentData == null)
					{
						return;
					}
					num = 1;
					break;
				case 3:
					evt.Result = ((SlotDetailsViewBase)(this)).u_ComTips_UpgradeRectTransform;
					return;
				case 0:
					evt.Result = ((Transform)(item_CharacterDetails.OwnerRectTransform)).parent as RectTransform;
					return;
				}
			}
		}

		public void SetData(GloryMemorySlotDetailData data)
		{
			int num = ((data == null) ? 3 : 5);
			Dictionary<int, Dictionary<cfg.numeric.ENumericId, FP>> dictionary = default;
			int num2 = default;
			GloryMemorySlotMemberDetailData gloryMemorySlotMemberDetailData = default;
			Dictionary<cfg.numeric.ENumericId, FP> value = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					_currentData = data;
					((Item_TeamLogo)(((SlotDetailsViewBase)(this)).u_UIItem_TeamLogo)).SetData((((byte)(0))) != 0, (_teamId), (GloryMemorySlotDetailData)(data), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((Item_TeamRating_3)(((SlotDetailsViewBase)(this)).u_UIItem_TeamRating_3)).SetData((data.Point), (data.Grade), (data.ScriptID));
					((TMP_Text)(((SlotDetailsViewBase)(this)).u_ComTxt_FansNumTextMeshProUGUI)).text = (string)(ZString.Format((string)("粉丝数: {0}"), (data.Fans)));
					dictionary = ((SlotDetailsView)(this)).BuildSlotAttrDict((GloryMemorySlotDetailData)(data));
					num2 = 0;
					goto IL_01a8;
				case 6:
					gloryMemorySlotMemberDetailData = ((SlotDetailsView)(this)).FindMemberByShowPos((List<GloryMemorySlotMemberDetailData>)(data.Members), (num2));
					value = null;
					if (gloryMemorySlotMemberDetailData != null && dictionary != null)
					{
						num = 4;
						break;
					}
					goto IL_016c;
				case 2:
					((Item_CharacterDetails)(_characterDetailsList[num2])).SetData((_teamId), (GloryMemorySlotMemberDetailData)(gloryMemorySlotMemberDetailData), (Dictionary<cfg.numeric.ENumericId, FP>)(value));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01a8;
				default:
					Log.Error((string)("SlotDetailsView SetData data is null"));
					return;
				case 1:
					num = ((num2 < _characterDetailsList.Count) ? 6 : 0);
					break;
				case 4:
					dictionary.TryGetValue(gloryMemorySlotMemberDetailData.Vtype, out value);
					goto IL_016c;
				case 0:
					{
						((SlotDetailsView)(this)).RefreshUpgradeTipShow();
						return;
					}
					IL_01a8:
					num = 1;
					break;
					IL_016c:
					num = 2;
					break;
				}
			}
		}

		private void OnSlotDetailChanged(Evt_GloryMemorySlotDetailChanged evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (evt.TeamId != _teamId)
					{
						return;
					}
					break;
				case 1:
				{
					GloryMemorySlotDetailData gloryMemorySlotDetailData = ((GloryMemoryComponent)(((SlotDetailsView)(this))._gloryMemoryComponent)).GetSlotDetailDataByTeamIdAndShowPosition((_teamId), (_showPos));
					((SlotDetailsView)(this)).SetData((GloryMemorySlotDetailData)(gloryMemorySlotDetailData));
					return;
				}
				}
				num = 1;
			}
		}

		private Dictionary<int, Dictionary<cfg.numeric.ENumericId, FP>> BuildSlotAttrDict(GloryMemorySlotDetailData data)
		{
			object obj = data?.CellBox;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (obj == null)
					{
						return null;
					}
					break;
				case 0:
				{
					TeamPresetComponent teamPresetComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<TeamPresetComponent>();
					TeamSaveData teamSaveData = ((GloryMemoryComponent)(((SlotDetailsView)(this))._gloryMemoryComponent)).GetTeamSaveDataFromSlotDetail((GloryMemorySlotDetailData)(data), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = ((GloryMemoryComponent)(((SlotDetailsView)(this))._gloryMemoryComponent)).GetExtraBuildDataFromSlotDetail((GloryMemorySlotDetailData)(data));
					TraceRt.ViewEnter((0x47A3F42D ^ 1381854295));
					TeamAttrBuildReult teamAttrBuildReult = BattleAPI.GetAttrData((TeamPresetComponent)(teamPresetComponent), (TeamSaveData)(teamSaveData), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData));
					TraceRt.ViewExit();
					return teamAttrBuildReult.result;
				}
				}
				num = 0;
			}
		}

		private GloryMemorySlotMemberDetailData FindMemberByShowPos(List<GloryMemorySlotMemberDetailData> members, int showPos)
		{
			if (members == null)
			{
				return null;
			}
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (num2 < members.Count)
					{
						num = 2;
						break;
					}
					return null;
				case 1:
					num2 += 1;
					goto IL_0077;
				case 2:
					num = ((members[num2].ShowPos != showPos) ? 1 : 0);
					break;
				case 0:
					return members[num2];
				default:
					{
						num2 = 0;
						goto IL_0077;
					}
					IL_0077:
					num = 4;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayNextBtnShowAnimation>d__35))]
		private unsafe ETTask PlayNextBtnShowAnimation()
		{
			<PlayNextBtnShowAnimation>d__35 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayNextBtnHideAnimation>d__36))]
		private unsafe ETTask PlayNextBtnHideAnimation()
		{
			<PlayNextBtnHideAnimation>d__36 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshUpgradeTipShow()
		{
			int num = 4;
			CultivationSettlementComponent cultivationSettlementComponent2 = default;
			bool flag2 = default;
			YIUI_GloryMemoryComponent yIUI_GloryMemoryComponent = default;
			bool flag = default;
			GameObject gameObject3 = default;
			bool flag3 = default;
			int num4 = default;
			GameObject gameObject = default;
			int num2 = default;
			while (true)
			{
				int num3;
				GameObject gameObject2;
				int num5;
				switch (num)
				{
				case 8:
					num3 = (cultivationSettlementComponent2.FinalSuccess ? 1 : 0);
					goto IL_0169;
				default:
					flag2 = ((NewbieGuideComponent)(((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp())).IsGuideCompleted((6001001));
					yIUI_GloryMemoryComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_GloryMemoryComponent>();
					flag = (byte)(0) != 0;
					if (yIUI_GloryMemoryComponent != null)
					{
						num = 0;
						break;
					}
					goto IL_00d6;
				case 6:
					gameObject2 = gameObject3;
					num5 = 0;
					goto IL_0193;
				case 5:
				{
					flag3 = (byte)num4 != 0;
					GameObject gameObject4 = ((UnityEngine.Component)(((SlotDetailsViewBase)(this)).u_ComTips_UpgradeRectTransform)).gameObject;
					if ((_clickPopConfirm | flag2) & flag)
					{
						gameObject3 = gameObject4;
						num = 2;
					}
					else
					{
						gameObject3 = gameObject4;
						num = 6;
					}
					break;
				}
				case 2:
					gameObject2 = gameObject3;
					num5 = (((flag3 ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_0193;
				case 1:
				{
					CultivationSettlementComponent cultivationSettlementComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).SettlementComp();
					if (cultivationSettlementComponent == null)
					{
						cultivationSettlementComponent2 = cultivationSettlementComponent;
						num = 3;
					}
					else
					{
						cultivationSettlementComponent2 = cultivationSettlementComponent;
						num = 8;
					}
					break;
				}
				case 3:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0169;
				case 0:
					flag = yIUI_GloryMemoryComponent.OpenMode == (EOpenGloryMode)(1);
					goto IL_00d6;
				case 7:
					{
						((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
						return;
					}
					IL_0169:
					num4 = num3;
					num = 5;
					break;
					IL_00d6:
					num = 1;
					break;
					IL_0193:
					num2 = num5;
					gameObject = gameObject2;
					num = 7;
					break;
				}
			}
		}
	}
}
