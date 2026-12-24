namespace VGame.YIUI.GloryMemory
{
	public sealed class TeamBriefView : TeamBriefViewBase, IYIUIOpen<int>, IYIUIOpen
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass84_0
		{
			public int idx;

			public TeamBriefView <>4__this;

			internal void <RegisterSlotDrag>b__3(PointerEventData e)
			{
				((TeamBriefView)(<>4__this)).OnSlotBeginDrag((idx), (PointerEventData)(e));
			}

			internal void <RegisterSlotDrag>b__4(PointerEventData e)
			{
				((TeamBriefView)(<>4__this)).OnSlotDrag((idx), (PointerEventData)(e));
			}

			internal void <RegisterSlotDrag>b__5(PointerEventData e)
			{
				((TeamBriefView)(<>4__this)).OnSlotEndDrag((idx), (PointerEventData)(e));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ConfirmAndSaveAsync>d__44 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamBriefView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamBriefView CS$<>8__locals12 = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 19);
					ETTask<bool> eTTask2 = default;
					int[] array = default;
					int num3 = default;
					ETTask<SlotReplaceView> eTTask = default;
					int num4 = default;
					object obj = default;
					int num5 = default;
					while (true)
					{
						string text;
						switch (num2)
						{
						case 17:
							((ETTask)(((TeamBriefView)(CS$<>8__locals12)).RequestSaveSlotAsync())).Coroutine();
							break;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 2:
							num2 = (TeamBriefView.IsTempSlotInFormalSlot((array), (num3)) ? 11 : 6);
							continue;
						case 8:
							eTTask = ((ETTask<SlotReplaceView>)(((BaseView)(CS$<>8__locals12)).OpenViewAsync<SlotReplaceView, SlotReplaceViewParam>((SlotReplaceViewParam)(new SlotReplaceViewParam
							{
								TempSlotData = ((TeamBriefView)(CS$<>8__locals12)).GetSlotDataBySlotId((num3)),
								ReplaceSlotData = ((TeamBriefView)(CS$<>8__locals12)).GetSlotDataBySlotId((num4)),
								TempTargetSlotIndex = TeamBriefView.GetTempFormalSlotIndex((array), (num3)),
								OnConfirm = () =>
								{
									((ETTask)(((TeamBriefView)(CS$<>8__locals12)).RequestSaveSlotAsync())).Coroutine();
								}
							})))).GetAwaiter();
							if (!((ETTask<SlotReplaceView>)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_049a;
						case 18:
						{
							string text2 = ((string)(Lang.GetText((ExprUtility.Xor((1811695126), (1811243483))), (((byte)(0))) != 0))).ToStyle((ETextStyle)(2), (((byte)(0))) != 0);
							int num6 = 0;
							int num7 = 0;
							TraceRt.ViewEnter((188510440));
							UIHelper.ShowTips((string)(text2), (TipsMode)(num6), (num7));
							TraceRt.ViewExit();
							break;
						}
						case 11:
							num4 = array[4];
							num2 = ((num4 != -1) ? 8 : 14);
							continue;
						case 15:
							text = Lang.GetText((300681), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto IL_0521;
						case 4:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03ab;
						case 7:
						{
							object obj2 = obj;
							int num8 = 3;
							int num9 = 1;
							int num10 = 1;
							int num11 = 1;
							TraceRt.ViewEnter((131594496));
							ETTask<bool> eTTask3 = UIHelper.ShowMessageBoxAsync((string)(obj2), (MessageBoxStyle)(num8), (MessageBoxType)(num9), (string)("确 认"), (string)("取 消"), (((byte)num10)) != 0, (BtnColor)(num11));
							TraceRt.ViewExit();
							eTTask2 = ((ETTask<bool>)(eTTask3)).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_03ab;
						}
						default:
							num2 = ((num == (1)) ? 16 : 3);
							continue;
						case 0:
							num5 = ((TeamBriefView)(CS$<>8__locals12)).GetUsableSlotCount() - ((TeamBriefView)(CS$<>8__locals12)).GetInitialFormalSlotCount();
							num2 = ((num5 <= 0) ? 15 : 12);
							continue;
						case 13:
							((ETTask)(((TeamBriefView)(CS$<>8__locals12)).RequestSaveSlotAsync())).Coroutine();
							break;
						case 9:
							if (!((ETTask<bool>)(eTTask2)).GetResult())
							{
								break;
							}
							num2 = 17;
							continue;
						case 12:
							text = ZString.Format((string)(Lang.GetText((300682), (((byte)(0))) != 0)), (num5));
							goto IL_0521;
						case 16:
							eTTask = (ETTask<SlotReplaceView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_049a;
						case 10:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							num2 = ((!((GloryMemoryComponent)(((TeamBriefView)(CS$<>8__locals12))._gloryMemoryComponent)).IsFirstGloryMemory()) ? 0 : 18);
							continue;
						case 14:
							((ETTask)(((TeamBriefView)(CS$<>8__locals12)).RequestSaveSlotAsync())).Coroutine();
							break;
						case 3:
							array = ((TeamBriefView)(CS$<>8__locals12)).GetFinalSlotLayout();
							num3 = CS$<>8__locals12._initialSlotIds[4];
							num2 = ((num3 != -1) ? 2 : 13);
							continue;
						case 5:
							{
								((ETTask<SlotReplaceView>)(eTTask)).GetResult();
								break;
							}
							IL_03ab:
							num2 = 9;
							continue;
							IL_0521:
							obj = text;
							num2 = 7;
							continue;
							IL_049a:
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
		private struct <EndDragWithTargetEmptyAsync>d__93 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamBriefView <>4__this;

			public int[] oldLayout;

			public int slotIndex;

			public int targetIndex;

			public Vector3 dragWorldPos;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamBriefView teamBriefView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 4);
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
						case 3:
							((ETTask)(eTTask)).GetResult();
							if (!(UnityEngine.Object)(teamBriefView.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								num2 = 1;
								continue;
							}
							break;
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((80), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00d2;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d2;
						case 1:
							{
								((TeamBriefView)(teamBriefView)).RefreshLayout();
								((ETTask)(((TeamBriefView)(teamBriefView)).PlayDropAnimation((oldLayout), (slotIndex), (targetIndex), (dragWorldPos)))).Coroutine();
								break;
							}
							IL_00d2:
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
		private struct <HideDraggingSlotAsync>d__103 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamBriefView <>4__this;

			public int version;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamBriefView teamBriefView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((Item_Dragging_Teamers)(((TeamBriefView)(teamBriefView))._draggingSlot)).PlayHideAsync((0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0161;
						case 1:
							if ((UnityEngine.Object)(teamBriefView.OwnerGameObject) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 0;
							continue;
						case 4:
							((ETTask)(eTTask)).GetResult();
							if (version != teamBriefView._draggingSlotAnimVersion)
							{
								break;
							}
							num2 = 1;
							continue;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0161;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								((UIBase)(((TeamBriefView)(teamBriefView))._draggingSlot)).SetActive((((byte)(0))) != 0);
								break;
							}
							IL_0161:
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
		private struct <OnOpen>d__23 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0098;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0098;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0098:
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

			public int teamId;

			public TeamBriefView <>4__this;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				TeamBriefView teamBriefView = <>4__this;
				bool flag;
				try
				{
					switch (0)
					{
					default:
						Log.LogInfo((string)("TeamDetailsView OnOpen teamId={0}"), (teamId));
						((TeamBriefView)(teamBriefView)).SetData((teamId));
						((GameObject)(((UnityEngine.Component)(((TeamBriefViewBase)(teamBriefView)).u_ComBtn_ExplainRectTransform)).gameObject)).SetActive(((((((TeamBriefView)(teamBriefView)).IsSettleMode() ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
						((TeamBriefView)(teamBriefView)).RefreshChapterRedPoint();
						flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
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
		private struct <OnOpenTween>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamBriefView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamBriefView teamBriefView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							((ETTask)(((TeamBriefView)(teamBriefView)).<>n__0())).Coroutine();
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((ExprUtility.Multiply((-1222258517), (-646131112))), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0162;
						case 4:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30132), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							goto IL_00c5;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0162;
						default:
							if (teamBriefView._hasTempSlot)
							{
								num2 = 4;
								continue;
							}
							goto IL_00c5;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0162:
							num2 = 5;
							continue;
							IL_00c5:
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
		private struct <OnTeamChangedTask>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamBriefView <>4__this;

			public Evt_GloryMemoryTeamChanged evt;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamBriefView teamBriefView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 7 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
						{
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30133), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
							ETTask[] array = new ETTask[3];
							array[0] = ((UIAnimationAdapter)(((TeamBriefViewBase)(teamBriefView)).u_ComUIAnimationAdapter)).PlayByCustomAnimEvent((string)("UI_TeamBriefView_Switch_Hide"));
							array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((UIAnimationAdapter)(((Item_TeamLogoBase)(((TeamBriefViewBase)(teamBriefView)).u_UIItem_TeamLogo)).u_ComUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(1), (0));
							array[2] = ((UIAnimationAdapter)(((Item_SmallVisualTeamSlotBase)(((TeamBriefViewBase)(teamBriefView)).u_UITempTeamSlot)).u_ComUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(1), (0));
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((array)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_03b6;
						}
						case 4:
						{
							((ETTask)(eTTask)).GetResult();
							((TeamBriefView)(teamBriefView)).SetData((evt.TeamId));
							((TeamBriefView)(teamBriefView)).RefreshChapterRedPoint();
							ETTask[] array2 = new ETTask[3];
							array2[0] = ((UIAnimationAdapter)(((TeamBriefViewBase)(teamBriefView)).u_ComUIAnimationAdapter)).PlayByCustomAnimEvent((string)("UI_TeamBriefView_Switch_Show"));
							array2[1] = ((UIAnimationAdapter)(((Item_TeamLogoBase)(((TeamBriefViewBase)(teamBriefView)).u_UIItem_TeamLogo)).u_ComUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (0));
							array2[2] = ((UIAnimationAdapter)(((Item_SmallVisualTeamSlotBase)(((TeamBriefViewBase)(teamBriefView)).u_UITempTeamSlot)).u_ComUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))));
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((array2)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0060;
						}
						default:
							num2 = ((num != (1)) ? 6 : 0);
							continue;
						case 5:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03b6;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0060;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0060:
							num2 = 3;
							continue;
							IL_03b6:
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
		private struct <OpenSlotDetailsAsync>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamBriefView <>4__this;

			public int showPos;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamBriefView teamBriefView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 12 : 6);
					ETTask<bool> eTTask2 = default;
					GloryMemoryPanel gloryMemoryPanel2 = default;
					ETTask<SlotDetailsView> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							num2 = (((ETTask<bool>)(eTTask2)).GetResult() ? 7 : 9);
							continue;
						case 10:
							eTTask2 = ((ETTask<bool>)(((GloryMemoryNetworkComponent)(((GloryMemoryComponent)(((TeamBriefView)(teamBriefView))._gloryMemoryComponent)).NetworkComp())).EnsureTeamDetailAsync((teamBriefView._teamId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0092;
						default:
							num2 = ((num != (1)) ? 10 : 2);
							continue;
						case 0:
							((GloryMemoryPanel)(gloryMemoryPanel2)).EnterNormalDetailBrowsing();
							goto case 8;
						case 7:
						{
							GloryMemoryPanel gloryMemoryPanel = ((TeamBriefView)(teamBriefView))._gloryMemoryPanel;
							if (gloryMemoryPanel == null)
							{
								gloryMemoryPanel2 = gloryMemoryPanel;
								num2 = 8;
							}
							else
							{
								gloryMemoryPanel2 = gloryMemoryPanel;
								num2 = 0;
							}
							continue;
						}
						case 8:
							num2 = 11;
							continue;
						case 11:
							eTTask = ((ETTask<SlotDetailsView>)(((BaseView)(teamBriefView)).OpenViewAsync<SlotDetailsView, int, int, bool>((teamBriefView._teamId), (showPos), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask<SlotDetailsView>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0080;
						case 12:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0092;
						case 9:
						{
							int num3 = 0;
							int num4 = 0;
							TraceRt.ViewEnter((ExprUtility.Xor((-645282210), (-799339381))));
							UIHelper.ShowTips((string)("请求队伍详情数据失败"), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							break;
						}
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 3:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask<SlotDetailsView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0080;
						case 1:
							{
								((ETTask<SlotDetailsView>)(eTTask)).GetResult();
								break;
							}
							IL_0080:
							num2 = 1;
							continue;
							IL_0092:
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
		private struct <OpenTeamStoryViewAsync>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamBriefView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamBriefView teamBriefView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 9 : 5);
					ETTask<bool> eTTask2 = default;
					ETTask<TeamStoryView> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							Log.LogError((string)("请求背景故事数据失败"));
							break;
						case 7:
							eTTask2 = ((ETTask<bool>)(((GloryMemoryNetworkComponent)(((GloryMemoryComponent)(((TeamBriefView)(teamBriefView))._gloryMemoryComponent)).NetworkComp())).EnsureBackgroundStoryAsync((teamBriefView._teamId)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_012b;
						case 9:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012b;
						case 8:
							num2 = (((ETTask<bool>)(eTTask2)).GetResult() ? 1 : 4);
							continue;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 2:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num != (1)) ? 7 : 3);
							continue;
						case 3:
							eTTask = (ETTask<TeamStoryView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0200;
						case 1:
							eTTask = ((ETTask<TeamStoryView>)(((BaseView)(teamBriefView)).OpenViewAsync<TeamStoryView, int>((teamBriefView._teamId)))).GetAwaiter();
							if (!((ETTask<TeamStoryView>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0200;
						case 0:
							{
								((ETTask<TeamStoryView>)(eTTask)).GetResult();
								break;
							}
							IL_012b:
							num2 = 8;
							continue;
							IL_0200:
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
		private struct <PlayCompactFlipAnimation>d__104 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamBriefView <>4__this;

			public int[] oldLayout;

			public int dragSourceIndex;

			public int targetIndex;

			public Vector3? dragWorldPos;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamBriefView teamBriefView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 28 : 3);
					ETTask eTTask = default;
					float num8 = default;
					int num13 = default;
					int num14 = default;
					int num9 = default;
					int num4 = default;
					int num7 = default;
					Vector3 vector5 = default;
					Vector3 vector3 = default;
					int num6 = default;
					int num12 = default;
					bool flag = default;
					int num3 = default;
					int num11 = default;
					int num5 = default;
					Vector3 vector = default;
					while (true)
					{
						Vector3 vector4;
						int num10;
						switch (num2)
						{
						case 6:
							vector4 = dragWorldPos.Value;
							goto IL_0647;
						case 2:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync(((long)ExprUtility.Multiply((num8 - 2059607708), (474423589))), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_03c9;
						case 15:
							num13 = 1;
							num14 = 0;
							num8 = 1913848805;
							num9 = 0;
							num4 = 0;
							goto IL_0414;
						case 27:
							num10 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_062b;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 7 : 22);
							continue;
						case 16:
							((Item_TeamSlot)(((TeamBriefViewBase)(teamBriefView)).Item_TeamSlotList[num7])).PlayContentFlyIn((vector5), (645235676), (1913848805));
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((250), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 18;
								continue;
							}
							goto IL_01b9;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b9;
						case 9:
						{
							Vector3 vector2 = vector3;
							((Item_TeamSlot)(((TeamBriefViewBase)(teamBriefView)).Item_TeamSlotList[num6])).PlayContentFlyIn((vector2), (645235676), (num8));
							num8 += 1414372032;
							num9 += 1;
							goto IL_0509;
						}
						case 0:
							num7 += 1;
							if (num7 >= 4)
							{
								break;
							}
							num2 = 13;
							continue;
						case 25:
							((ETTask)(eTTask)).GetResult();
							goto IL_0521;
						case 17:
							if (targetIndex >= 0)
							{
								num2 = 24;
								continue;
							}
							goto IL_0170;
						case 23:
						{
							bool flag2 = (byte)num12 != 0;
							if (flag)
							{
								num3 = num13;
							}
							else
							{
								num3 = ((!flag2) ? 2 : num14);
							}
							num2 = 12;
							continue;
						}
						case 13:
							if (((TeamBriefView)(teamBriefView)).TryGetFlyInSource((oldLayout), (num7), out num11, out vector5))
							{
								num2 = 16;
								continue;
							}
							goto IL_0521;
						case 26:
							if (num4 >= 3)
							{
								if (num9 == 0)
								{
									break;
								}
								num2 = 2;
								continue;
							}
							num2 = 4;
							continue;
						case 4:
							num6 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_053a;
						case 14:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
							if (dragWorldPos.HasValue)
							{
								num2 = 6;
								continue;
							}
							goto IL_037b;
						case 19:
							num10 = ((teamBriefView._slotIds[num6] == oldLayout[targetIndex]) ? 1 : 0);
							goto IL_062b;
						case 24:
							if (oldLayout[targetIndex] != -1)
							{
								num2 = 19;
								continue;
							}
							goto IL_0170;
						case 1:
							num6 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_053a;
						case 5:
							if (((TeamBriefView)(teamBriefView)).TryGetFlyInSource((oldLayout), (num6), out num5, out vector))
							{
								num2 = 21;
								continue;
							}
							goto IL_0509;
						case 22:
							((TeamBriefView)(teamBriefView)).StopFlipAnimations();
							num2 = 15;
							continue;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03c9;
						case 20:
							num4 = ExprUtility.Add((num4), (1));
							goto IL_0414;
						case 10:
							num2 = ((num6 < 4) ? 5 : 20);
							continue;
						case 18:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 21:
							flag = num5 == dragSourceIndex;
							if (!flag)
							{
								num2 = 17;
								continue;
							}
							goto IL_0170;
						case 12:
							if (num3 == num4)
							{
								if (flag)
								{
									num2 = 11;
									continue;
								}
								goto IL_037b;
							}
							goto IL_0509;
						case 8:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0170:
							num2 = 27;
							continue;
							IL_0521:
							num2 = 0;
							continue;
							IL_0509:
							num2 = 1;
							continue;
							IL_037b:
							vector4 = vector;
							goto IL_0647;
							IL_053a:
							num2 = 10;
							continue;
							IL_01b9:
							num2 = 25;
							continue;
							IL_0647:
							vector3 = vector4;
							num2 = 9;
							continue;
							IL_062b:
							num12 = num10;
							num2 = 23;
							continue;
							IL_03c9:
							num2 = 8;
							continue;
							IL_0414:
							num2 = 26;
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
		private struct <RefreshBadgesAsync>d__53 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GloryMemoryTeamBriefData teamBriefData;

			public TeamBriefView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamBriefView teamBriefView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 8 : 0);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<int>)(teamBriefView._badgeDisplayDataList), (PooledUIElementCollection<Item_TeamBadge>)(teamBriefView._badgeList), (Action<int, Item_TeamBadge, int>)(new Action<int, Item_TeamBadge, int>(teamBriefView.SetBadgeItemData)), (RectTransform)(((TeamBriefViewBase)(teamBriefView)).u_ComSlot_BadgesYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00f2;
						case 5:
							if (((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult() != YIUIAsyncMatchResult.Committed)
							{
								break;
							}
							goto IL_010a;
						case 6:
							num2 = ((num3 >= 6) ? 4 : 7);
							continue;
						case 7:
							teamBriefView._badgeDisplayDataList.Add(-1);
							num3 = ExprUtility.Add((num3), (1));
							goto IL_01ec;
						case 8:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f2;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							teamBriefView._badgeDisplayDataList.Clear();
							teamBriefView._badgeDisplayDataList.AddRange(teamBriefData.BadgeDisplayList);
							num3 = teamBriefView._badgeDisplayDataList.Count;
							goto IL_01ec;
						default:
							if (teamBriefData.BadgeDisplayList != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_010a;
						case 3:
							{
								((TeamBriefView)(teamBriefView)).RefreshBadgeRedPointPosition();
								break;
							}
							IL_010a:
							num2 = 3;
							continue;
							IL_01ec:
							num2 = 6;
							continue;
							IL_00f2:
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
		private struct <RequestSaveSlotAsync>d__48 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TeamBriefView <>4__this;

			private GloryMemoryNetworkComponent <networkComp>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TeamBriefView teamBriefView = <>4__this;
				try
				{
					int num2 = 2;
					int[] array = default;
					int num3 = default;
					ETTask<bool> eTTask = default;
					ZoneGloryMemorySaveSlotReq.Types.Action action = default;
					int num15 = default;
					int num4 = default;
					int num9 = default;
					int num13 = default;
					int item = default;
					int num14 = default;
					bool flag = default;
					int num11 = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							if (!teamBriefView._saveSlotRequesting)
							{
								num2 = 0;
								continue;
							}
							goto end_IL_0032;
						case 0:
							teamBriefView._saveSlotRequesting = (byte)(1) != 0;
							break;
						default:
							if ((uint)num > (uint)(1))
							{
								num2 = 1;
								continue;
							}
							break;
						}
						try
						{
							num2 = ((num != 0) ? 35 : 31);
							while (true)
							{
								int num10;
								int num12;
								switch (num2)
								{
								case 5:
									num10 = (TeamBriefView.IsTempSlotInFormalSlot((array), (num3)) ? 1 : 0);
									goto IL_09b2;
								case 26:
									<networkComp>5__2 = ((GloryMemoryComponent)(((TeamBriefView)(teamBriefView))._gloryMemoryComponent)).NetworkComp();
									eTTask = ((ETTask<bool>)(((GloryMemoryNetworkComponent)(<networkComp>5__2)).RequestGloryMemorySaveSlot((teamBriefView._teamId), (ZoneGloryMemorySaveSlotReq.Types.Action)((int)action), (num15), (IList<int>)(teamBriefView._saveSlotIdList)))).GetAwaiter();
									if (!((ETTask<bool>)(eTTask)).IsCompleted)
									{
										num2 = 9;
										continue;
									}
									goto IL_0367;
								case 30:
									num4 = array[num9];
									if (num4 != -1)
									{
										num2 = 18;
										continue;
									}
									goto IL_098e;
								case 22:
									num9 += 1;
									goto IL_0200;
								case 15:
									action = (ZoneGloryMemorySaveSlotReq.Types.Action)num13;
									goto IL_0708;
								case 13:
									num15 = -1;
									item = -1;
									if (action == (ZoneGloryMemorySaveSlotReq.Types.Action)(1))
									{
										num2 = 37;
										continue;
									}
									goto IL_03e7;
								case 31:
									eTTask = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0367;
								case 37:
									num14 = array[4];
									num2 = ((num14 != -1) ? 33 : 3);
									continue;
								case 17:
									((ETTask)(((TeamBriefView)(teamBriefView))._uiComp.OpenCallback())).Coroutine();
									goto IL_0330;
								case 20:
									num12 = ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_09c0;
								case 3:
									item = ((TeamBriefView)(teamBriefView)).GetInitialFormalSlotCount();
									goto IL_03e7;
								case 19:
									if (num9 < ExprUtility.Add((2018297415), (-2018297411)))
									{
										num2 = 30;
										continue;
									}
									goto IL_098e;
								case 21:
									((GloryMemoryComponent)(((TeamBriefView)(teamBriefView))._gloryMemoryComponent)).RemoveUnsaveTeamId((teamBriefView._teamId));
									((YIUI_GloryMemoryComponent)(((TeamBriefView)(teamBriefView))._uiComp)).ClearSlotLayoutCache();
									if ((UnityEngine.Object)(teamBriefView.OwnerGameObject) == (UnityEngine.Object)(null))
									{
										break;
									}
									num2 = 28;
									continue;
								case 16:
								{
									Scene clientScene = YIUIComponent.ClientScene;
									List<ZoneCultivateRedPointClearItem> list = new List<ZoneCultivateRedPointClearItem>();
									ZoneCultivateRedPointClearItem zoneCultivateRedPointClearItem = new ZoneCultivateRedPointClearItem();
									((ZoneCultivateRedPointClearItem)(zoneCultivateRedPointClearItem)).RedPointId = (24);
									((RepeatedField<int>)(((ZoneCultivateRedPointClearItem)(zoneCultivateRedPointClearItem)).RedSysList)).Add((teamBriefView._teamId));
									list.Add(zoneCultivateRedPointClearItem);
									((ETTask<ZoneCultivateRedPointClearResp>)(RedPointNetworkUtil.RequestCultivateRedPointClear((Scene)(clientScene), (IList<ZoneCultivateRedPointClearItem>)(list)))).Coroutine();
									eTTask = ((ETTask<bool>)(((GloryMemoryNetworkComponent)(<networkComp>5__2)).RequestAndSyncGloryMemoryBriefInfo((-1), (((byte)(1))) != 0, (IList<int>)(null)))).GetAwaiter();
									if (!((ETTask<bool>)(eTTask)).IsCompleted)
									{
										num2 = 40;
										continue;
									}
									goto IL_029e;
								}
								case 1:
									Log.LogError((string)("[GloryMemory][UI] 暂存槽队伍不在初始布局中: teamId={0} slotId={1}"), (teamBriefView._teamId), (num14));
									break;
								case 28:
									((TeamBriefView)(teamBriefView)).SetData((teamBriefView._teamId));
									((GloryMemoryComponent)(((TeamBriefView)(teamBriefView))._gloryMemoryComponent)).MarkGloryMemorySaved();
									if (((TeamBriefView)(teamBriefView))._uiComp.OpenMode == (EOpenGloryMode)(1))
									{
										num2 = 24;
										continue;
									}
									goto IL_0330;
								case 34:
									if (((GloryMemoryComponent)(((TeamBriefView)(teamBriefView))._gloryMemoryComponent)).IsFirstGloryMemory())
									{
										num2 = 6;
										continue;
									}
									goto IL_08d3;
								case 18:
									num2 = ((num4 != num3) ? 38 : 39);
									continue;
								case 12:
									num2 = ((!((ETTask<bool>)(eTTask)).GetResult()) ? 11 : 21);
									continue;
								case 39:
									teamBriefView._saveSlotIdList.Add(item);
									goto IL_0852;
								case 6:
								{
									Log.LogError((string)("[GloryMemory][UI] 首张荣耀之证不允许放弃: teamId={0}"), (teamBriefView._teamId));
									string text = ((string)(Lang.GetText((ExprUtility.Xor((1811695126), (1811243483))), (((byte)(0))) != 0))).ToStyle((ETextStyle)(2), (((byte)(0))) != 0);
									int num16 = 0;
									int num17 = 0;
									TraceRt.ViewEnter((167644015));
									UIHelper.ShowTips((string)(text), (TipsMode)(num16), (num17));
									TraceRt.ViewExit();
									break;
								}
								case 8:
									eTTask = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_029e;
								case 10:
									if (num3 != -1 && !flag)
									{
										num2 = 36;
										continue;
									}
									goto IL_02f7;
								case 33:
									num15 = ((TeamBriefView)(teamBriefView)).GetInitialShowPosition((num14));
									num2 = ((num15 != -1) ? 25 : 1);
									continue;
								case 23:
									Log.LogError((string)("[GloryMemory][UI] 暂存槽位数据异常: teamId={0} tempSlotId={1}"), (teamBriefView._teamId), (num3));
									break;
								case 25:
									item = num14;
									goto IL_03e7;
								case 27:
									array = ((TeamBriefView)(teamBriefView)).GetFinalSlotLayout();
									num3 = teamBriefView._initialSlotIds[ExprUtility.Add((2018297415), (-2018297411))];
									num2 = ((num3 != -1) ? 5 : 7);
									continue;
								case 32:
									action = (ZoneGloryMemorySaveSlotReq.Types.Action)(0);
									if (num3 == -1)
									{
										goto IL_0708;
									}
									if (flag)
									{
										num2 = 20;
										continue;
									}
									num12 = 2;
									goto IL_09c0;
								default:
									num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 8 : 27);
									continue;
								case 4:
									flag = (byte)num11 != 0;
									if (num3 != -1 && !flag)
									{
										num2 = 34;
										continue;
									}
									goto IL_08d3;
								case 7:
									num10 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_09b2;
								case 14:
									num2 = ((!((ETTask<bool>)(eTTask)).GetResult()) ? 29 : 16);
									continue;
								case 9:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 2:
									teamBriefView._saveSlotIdList.Clear();
									num9 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_0200;
								case 24:
									if (((TeamBriefView)(teamBriefView))._uiComp.OpenCallback != null)
									{
										num2 = 17;
										continue;
									}
									goto IL_0330;
								case 11:
								{
									int num7 = ExprUtility.Multiply((-1691519837), (0));
									int num8 = ExprUtility.Multiply((-1691519837), (0));
									TraceRt.ViewEnter((151931514));
									UIHelper.ShowTips((string)("请求荣耀回忆数据失败"), (TipsMode)(num7), (num8));
									TraceRt.ViewExit();
									break;
								}
								case 29:
								{
									int num5 = 0;
									int num6 = ExprUtility.Multiply((-1691519837), (0));
									TraceRt.ViewEnter((1693816571 ^ 0x69FDED83));
									UIHelper.ShowTips((string)("保存槽位失败"), (TipsMode)(num5), (num6));
									TraceRt.ViewExit();
									break;
								}
								case 38:
									teamBriefView._saveSlotIdList.Add(num4);
									goto IL_0852;
								case 40:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 36:
									if (array[4] != num3)
									{
										num2 = 23;
										continue;
									}
									goto IL_02f7;
								case 0:
									{
										<networkComp>5__2 = null;
										break;
									}
									IL_029e:
									num2 = 12;
									continue;
									IL_098e:
									num2 = 26;
									continue;
									IL_09c0:
									num13 = num12;
									num2 = 15;
									continue;
									IL_0330:
									num2 = 0;
									continue;
									IL_09b2:
									num11 = num10;
									num2 = 4;
									continue;
									IL_02f7:
									num2 = 32;
									continue;
									IL_0852:
									num2 = 22;
									continue;
									IL_0367:
									num2 = 14;
									continue;
									IL_03e7:
									num2 = 2;
									continue;
									IL_0708:
									num2 = 13;
									continue;
									IL_08d3:
									num2 = 10;
									continue;
									IL_0200:
									num2 = 19;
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
										goto IL_0a1b;
									}
									break;
								case 1:
									teamBriefView._saveSlotRequesting = (byte)(0) != 0;
									break;
								}
								break;
								IL_0a1b:
								num2 = 1;
							}
						}
						break;
						continue;
						end_IL_0032:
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

		private const int BadgeSlotCount = 6;

		private const int EmptyBadgeId = -1;

		private const float BadgeRedPointOffsetX = 50f;

		private const float BadgeRedPointOffsetY = 55f;

		private int _teamId;

		private PooledUIElementCollection<Item_TeamBadge> _badgeList;

		private readonly List<int> _badgeDisplayDataList = new List<int>();

		private bool _hasTempSlot;

		private bool _saveSlotRequesting;

		private readonly List<int> _saveSlotIdList = new List<int>();

		private const int TempSlotIndex = 4;

		private const int TempShowPosition = 4;

		private const int EmptySlotId = -1;

		private const int InvalidSlotIndex = -1;

		private const int TotalSlotCount = 5;

		private const float CompactFlipDuration = 0.25f;

		private const float CompactFlipInterval = 0.12f;

		private const float DropEmptyHoldDuration = 0.08f;

		private const int DraggingSlotTopSortingOrder = 10000;

		private const int DragHoverBlockSortingOrder = 9999;

		private const bool ClearSourceSlotCharactersOnDrag = true;

		private const bool TargetToSourceFirst = true;

		private const bool SourceToTargetFromDragPosition = true;

		private const bool UseCompactFlipAnimation = false;

		private readonly int[] _slotIds = new int[5];

		private readonly bool[] _slotLocked = new bool[4];

		private readonly RectTransform[] _formalSlotRects = new RectTransform[ExprUtility.Add((2018297415), (-2018297411))];

		private readonly Vector3[] _formalSlotOriginalLocalPositions = new Vector3[ExprUtility.Add((2018297415), (-2018297411))];

		private RectTransform _tempSlotRect;

		private int _dragSourceIndex = -1;

		private int _hoverSlotIndex = -1;

		private Canvas _draggingSlotCanvas;

		private int _draggingSlotAnimVersion;

		private GameObject _dragHoverBlocker;

		private readonly int[] _initialSlotIds = new int[5];

		private Item_Dragging_Teamers _draggingSlot => ((TeamBriefViewBase)(this)).u_UIItem_Dragging_Teamers;

		private GloryMemoryComponent _gloryMemoryComponent => ((Entity)(YIUIComponent.ClientScene)).GloryMemoryComp();

		private GloryMemoryPanel _gloryMemoryPanel => ((BaseView)(this)).Owner as GloryMemoryPanel;

		private YIUI_GloryMemoryComponent _uiComp => ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_GloryMemoryComponent>();

		protected override void Initialize()
		{
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					_saveSlotRequesting = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					_badgeList = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_TeamBadge>((UIBase)(this));
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 3;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 5;
					}
					break;
				}
				case 4:
				{
					RedPointComponent redPointComponent = ((Entity)(YIUIComponent.ClientScene)).RedPointComp();
					System.Action action = OnChapterRedPointChanged;
					int[] array = new int[ExprUtility.Xor((-2097817526), (-2097817525))];
					array[0] = 26;
					((RedPointComponent)(redPointComponent)).SubscribeRedPointChange((System.Action)(action), (array));
					((TeamBriefView)(this)).RegisterSlotDrag();
					((TeamBriefView)(this)).BuildSlotRects();
					num2 = 0;
					goto IL_008b;
				}
				case 5:
					((EventDispatcherComponent)(eventDispatcherComponent2)).RegisterEvent((Action<Evt_GloryMemoryTeamChanged>)(new Action<Evt_GloryMemoryTeamChanged>(OnTeamChanged)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto case 3;
				case 0:
					num = ((num2 >= ((TeamBriefViewBase)(this)).Item_TeamSlotList.Count) ? 6 : 1);
					break;
				case 3:
					num = 4;
					break;
				case 1:
					((TeamBriefViewBase)(this)).Item_TeamSlotList[num2].OnClickDetail = OnSlotClickDetail;
					num2 += 1;
					goto IL_008b;
				case 6:
					{
						((TeamBriefViewBase)(this)).u_UITempTeamSlot.OnClickDetail = OnSlotClickDetail;
						((Btn_Common_Big)(((TeamBriefViewBase)(this)).u_UIBtn_Common_Big)).SetBtnAction((UnityAction)(new UnityAction(OnClickSave)));
						return;
					}
					IL_008b:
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
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		protected override void OnDisable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)));
		}

		protected override void OnDestroy()
		{
			int num = 3;
			PooledUIElementCollection<Item_TeamBadge> pooledUIElementCollection = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = 4;
					break;
				case 2:
					((PooledUIElementCollection<Item_TeamBadge>)(pooledUIElementCollection)).Dispose();
					goto case 1;
				case 7:
				{
					((TeamBriefViewBase)(this)).u_UITempTeamSlot.OnClickDetail = null;
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 5;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 6;
					}
					break;
				}
				case 0:
					num = ((num2 < ((TeamBriefViewBase)(this)).Item_TeamSlotList.Count) ? 9 : 7);
					break;
				case 1:
					num = 8;
					break;
				case 9:
					((TeamBriefViewBase)(this)).Item_TeamSlotList[num2].OnClickDetail = null;
					num2 += 1;
					goto IL_003d;
				case 8:
					_badgeList = null;
					((Btn_Common_Big)(((TeamBriefViewBase)(this)).u_UIBtn_Common_Big)).RemoveAllBtnActions();
					num2 = 0;
					goto IL_003d;
				default:
				{
					PooledUIElementCollection<Item_TeamBadge> badgeList = _badgeList;
					if (badgeList == null)
					{
						pooledUIElementCollection = badgeList;
						num = 1;
					}
					else
					{
						pooledUIElementCollection = badgeList;
						num = 2;
					}
					break;
				}
				case 6:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_GloryMemoryTeamChanged>)(new Action<Evt_GloryMemoryTeamChanged>(OnTeamChanged)));
					goto case 5;
				case 4:
					{
						((RedPointComponent)(((Entity)(YIUIComponent.ClientScene)).RedPointComp())).UnSubscribeRedPointChange((System.Action)(new System.Action(OnChapterRedPointChanged)));
						return;
					}
					IL_003d:
					num = 0;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__23))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__24))]
		public unsafe ETTask<bool> OnOpen(int teamId)
		{
			<OnOpen>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.teamId = teamId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__25))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenStart()
		{
			((BaseView)(this)).OnOpenTweenStart();
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30131), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
		}

		private void OnTeamChanged(Evt_GloryMemoryTeamChanged evt)
		{
			((ETTask)(((TeamBriefView)(this)).OnTeamChangedTask((evt)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<OnTeamChangedTask>d__28))]
		private unsafe ETTask OnTeamChangedTask(Evt_GloryMemoryTeamChanged evt)
		{
			<OnTeamChangedTask>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventSwitchPrevAction()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((TeamBriefView)(this)).IsSettleMode())
					{
						return;
					}
					break;
				case 0:
					Log.LogInfo((string)("TeamDetailsView OnEventSwitchPrevAction"));
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((9999), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
					((TeamBriefView)(this)).SwitchTeamByOffset((-1));
					return;
				}
				num = 0;
			}
		}

		protected override void OnEventSwitchNextAction()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((TeamBriefView)(this)).IsSettleMode())
					{
						return;
					}
					break;
				case 0:
					Log.LogInfo((string)("TeamDetailsView OnEventSwitchNextAction"));
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((9999), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
					((TeamBriefView)(this)).SwitchTeamByOffset((1));
					return;
				}
				num = 0;
			}
		}

		protected override void OnEventClickTeamStoryAction()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((9999), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
			((ETTask)(((TeamBriefView)(this)).OpenTeamStoryViewAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<OpenTeamStoryViewAsync>d__32))]
		private unsafe ETTask OpenTeamStoryViewAsync()
		{
			<OpenTeamStoryViewAsync>d__32 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnChapterRedPointChanged()
		{
			((TeamBriefView)(this)).RefreshChapterRedPoint();
		}

		private void RefreshChapterRedPoint()
		{
			((TeamBriefView)(this)).SetChapterRedPointActive((((byte)(0))) != 0);
		}

		public void SetChapterRedPointActive(bool active)
		{
			((GameObject)(((UnityEngine.Component)(((TeamBriefViewBase)(this)).u_ComItem_RedPointRectTransform)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
		}

		private void OnSlotClickDetail(int showPos)
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Multiply((1966246577), (1069259934))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
			((ETTask)(((TeamBriefView)(this)).OpenSlotDetailsAsync((showPos)))).Coroutine();
		}

		private void OnFindGuideTarget(Evt_NewbieGuideFindTargetUI evt)
		{
			int num = 17;
			int num5 = default;
			int num3 = default;
			int num2 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					if (num5 >= 4)
					{
						return;
					}
					num = 25;
					break;
				case 11:
					num = ((_slotIds[num3] == -1) ? 3 : 12);
					break;
				case 9:
					evt.Result = ((TeamBriefViewBase)(this)).Item_TeamSlotList[num2].OwnerRectTransform;
					return;
				case 24:
					if (_slotIds[4] != -1)
					{
						num = 8;
						break;
					}
					return;
				case 21:
					num = ((_slotIds[num2] == -1) ? 19 : 9);
					break;
				case 22:
					num3 = 0;
					goto IL_03f0;
				case 5:
					num = ((evt.Type != (EGuideSpecialTargetType)ExprUtility.Add((1456040701), (-1456034899))) ? 23 : 22);
					break;
				default:
					if ((UnityEngine.Object)(evt.Result) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = 5;
					break;
				case 18:
					evt.Result = ((TeamBriefViewBase)(this)).Item_TeamSlotList[num4].OwnerRectTransform;
					return;
				case 1:
					if (evt.Type == (EGuideSpecialTargetType)(0x3BE8F781 ^ 1005117743))
					{
						num = 4;
						break;
					}
					return;
				case 13:
					num2 = 0;
					goto IL_028f;
				case 7:
					evt.Result = ((Item_SmallVisualTeamSlotBase)(((TeamBriefViewBase)(this)).u_UITempTeamSlot)).u_ComBtn_DetailsRectTransform;
					return;
				case 4:
					num4 = ((TeamBriefView)(this)).FirstEmptyFormalSlotIndex();
					num = ((num4 != -1) ? 18 : 13);
					break;
				case 3:
					num3 += 1;
					goto IL_03f0;
				case 12:
					evt.Result = ((Item_TeamSlotBase)(((TeamBriefViewBase)(this)).Item_TeamSlotList[num3])).u_ComBtn_DeailsRectTransform;
					return;
				case 25:
					num = ((_slotIds[num5] != -1) ? 15 : 6);
					break;
				case 14:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_03cb;
				case 20:
					if (num2 < 4)
					{
						num = 21;
						break;
					}
					return;
				case 15:
					evt.Result = ((Item_TeamSlotBase)(((TeamBriefViewBase)(this)).Item_TeamSlotList[num5])).u_ComSlot_TeamTagRectTransform;
					return;
				case 2:
					num = ((evt.Type == (EGuideSpecialTargetType)ExprUtility.Multiply((1700375855), (86810900))) ? 0 : 1);
					break;
				case 8:
					if (!((GameObject)(((TeamBriefViewBase)(this)).u_UITempTeamSlot.OwnerGameObject)).activeInHierarchy)
					{
						return;
					}
					num = 7;
					break;
				case 6:
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_03cb;
				case 10:
					num = ((num3 < 4) ? 11 : 24);
					break;
				case 19:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_028f;
				case 23:
					num = ((evt.Type == (EGuideSpecialTargetType)(0x7D91C984 ^ 2106711855)) ? 14 : 2);
					break;
				case 0:
					{
						evt.Result = ((TeamBriefViewBase)(this)).u_ComSlot_BadgesRectTransform;
						return;
					}
					IL_028f:
					num = 20;
					break;
					IL_03cb:
					num = 16;
					break;
					IL_03f0:
					num = 10;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OpenSlotDetailsAsync>d__38))]
		private unsafe ETTask OpenSlotDetailsAsync(int showPos)
		{
			<OpenSlotDetailsAsync>d__38 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.showPos = showPos;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetData(int teamId)
		{
			int num = 2;
			GloryMemoryTeamBriefData gloryMemoryTeamBriefData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.LogError((string)("[GloryMemory][UI] 队伍简要数据不存在: teamId={0}"), (teamId));
					return;
				default:
					_teamId = teamId;
					gloryMemoryTeamBriefData = ((GloryMemoryComponent)(((TeamBriefView)(this))._gloryMemoryComponent)).GetTeamBriefDataById((teamId));
					num = ((gloryMemoryTeamBriefData != null) ? 1 : 0);
					break;
				case 1:
				{
					((TeamBriefView)(this)).BuildSlotStates();
					((TeamBriefView)(this)).RefreshLayout();
					((TeamBriefView)(this)).ShowTempSlot(((gloryMemoryTeamBriefData.HasTempSlot ? ((byte)1) : ((byte)0))) != 0);
					((TeamBriefView)(this)).SetTempSlotData((GloryMemorySlotBriefData)(((TeamBriefView)(this)).GetSlotDataBySlotId((_slotIds[4]))), ((gloryMemoryTeamBriefData.HasTempSlot ? ((byte)1) : ((byte)0))) != 0);
					((UIBase)(((TeamBriefView)(this))._draggingSlot)).SetActive((((byte)(0))) != 0);
					bool flag = (((TeamBriefView)(this)).IsSettleMode() ? 1 : 0) == 0;
					((GameObject)(((UnityEngine.Component)(((TeamBriefViewBase)(this)).u_ComPanel_SwitchRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					((Item_TeamLogo)(((TeamBriefViewBase)(this)).u_UIItem_TeamLogo)).SetData((((byte)(1))) != 0, (teamId), (GloryMemorySlotDetailData)(null), ((flag ? ((byte)1) : ((byte)0))) != 0);
					((ETTask)(((TeamBriefView)(this)).RefreshBadgesAsync((GloryMemoryTeamBriefData)(gloryMemoryTeamBriefData)))).Coroutine();
					return;
				}
				}
			}
		}

		private void SetTempSlotData(GloryMemorySlotBriefData tempSlotData, bool hasTempSlot)
		{
			int num = 2;
			Item_SmallVisualTeamSlot item_SmallVisualTeamSlot3 = default;
			GloryMemorySlotBriefData gloryMemorySlotBriefData3 = default;
			Item_SmallVisualTeamSlot item_SmallVisualTeamSlot = default;
			GloryMemorySlotBriefData gloryMemorySlotBriefData = default;
			int num2 = default;
			while (true)
			{
				Item_SmallVisualTeamSlot item_SmallVisualTeamSlot2;
				GloryMemorySlotBriefData gloryMemorySlotBriefData2;
				int num3;
				switch (num)
				{
				case 3:
					item_SmallVisualTeamSlot2 = item_SmallVisualTeamSlot3;
					gloryMemorySlotBriefData2 = gloryMemorySlotBriefData3;
					num3 = 0;
					goto IL_0075;
				case 1:
					item_SmallVisualTeamSlot2 = item_SmallVisualTeamSlot3;
					gloryMemorySlotBriefData2 = gloryMemorySlotBriefData3;
					num3 = _teamId;
					goto IL_0075;
				case 0:
					{
						((Item_SmallVisualTeamSlot)(item_SmallVisualTeamSlot)).SetData((GloryMemorySlotBriefData)(gloryMemorySlotBriefData), (num2));
						((GameObject)(((UnityEngine.Component)(((TeamBriefViewBase)(this)).u_ComTempSlotTipsRectTransform)).gameObject)).SetActive(((hasTempSlot ? ((byte)1) : ((byte)0))) != 0);
						((UIBase)(((TeamBriefViewBase)(this)).u_UIBtn_Common_Big)).SetActive(((hasTempSlot ? ((byte)1) : ((byte)0))) != 0);
						((TeamBriefView)(this)).RefreshSaveBtnName();
						return;
					}
					IL_0075:
					num2 = num3;
					gloryMemorySlotBriefData = gloryMemorySlotBriefData2;
					item_SmallVisualTeamSlot = item_SmallVisualTeamSlot2;
					num = 0;
					continue;
				}
				_hasTempSlot = hasTempSlot;
				Item_SmallVisualTeamSlot item_SmallVisualTeamSlot4 = ((TeamBriefViewBase)(this)).u_UITempTeamSlot;
				if (!((TeamBriefView)(this)).IsSettleMode())
				{
					gloryMemorySlotBriefData3 = tempSlotData;
					item_SmallVisualTeamSlot3 = item_SmallVisualTeamSlot4;
					num = 1;
				}
				else
				{
					gloryMemorySlotBriefData3 = tempSlotData;
					item_SmallVisualTeamSlot3 = item_SmallVisualTeamSlot4;
					num = 3;
				}
			}
		}

		private void RefreshSaveBtnName()
		{
			int num = 3;
			int num2 = default;
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				case 1:
					num = (TeamBriefView.IsTempSlotInFormalSlot((_slotIds), (num2)) ? 2 : 0);
					continue;
				case 0:
					text2 = Lang.GetText((300678), (((byte)(0))) != 0);
					goto IL_00b9;
				case 2:
					text2 = Lang.GetText((300679), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_00b9;
				case 4:
					{
						string text = (string)obj;
						((Btn_Common_Big)(((TeamBriefViewBase)(this)).u_UIBtn_Common_Big)).SetBtnName((string)(text));
						return;
					}
					IL_00b9:
					obj = text2;
					num = 4;
					continue;
				}
				num2 = _initialSlotIds[4];
				if (num2 != -1)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void OnClickSave()
		{
			((TeamBriefView)(this)).NotifySettlementSaveFinish();
			((ETTask)(((TeamBriefView)(this)).ConfirmAndSaveAsync())).Coroutine();
		}

		private void NotifySettlementSaveFinish()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (GuideTriggerService.RunningGuideId != (0x6FAC19BA ^ 1870787691))
					{
						return;
					}
					break;
				case 0:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
					{
						Key = "GloryMemorySettlementSave"
					}));
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<ConfirmAndSaveAsync>d__44))]
		private unsafe ETTask ConfirmAndSaveAsync()
		{
			<ConfirmAndSaveAsync>d__44 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool IsTempSlotInFormalSlot(int[] layout, int tempSlotId)
		{
			return ((TeamBriefView.GetTempFormalSlotIndex((layout), (tempSlotId)) == -1) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
		}

		private static int GetTempFormalSlotIndex(int[] layout, int tempSlotId)
		{
			int num2 = default;
						goto __obf_state_608_default;
			__obf_state_608_2:
				if (layout[num2] != tempSlotId)
				{
					goto __obf_state_608_3;
				}
				return num2;
			__obf_state_608_3:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0060;
			__obf_state_608_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0060;
			__obf_state_608_1:
				{
					if (num2 < 4)
					{
						goto __obf_state_608_2;
					}
					return -1;
				}
			IL_0060:
				goto __obf_state_608_1;


		}

		private int GetUsableSlotCount()
		{
			int num = 4;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 < 4)
					{
						num = 0;
						continue;
					}
					return num3;
				case 2:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_003a;
				default:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					num2 = 0;
					break;
				case 0:
					if (!_slotLocked[num2])
					{
						num = 2;
						continue;
					}
					goto IL_003a;
				case 1:
					{
						num2 += 1;
						break;
					}
					IL_003a:
					num = 1;
					continue;
				}
				num = 3;
			}
		}

		[AsyncStateMachine(typeof(<RequestSaveSlotAsync>d__48))]
		private unsafe ETTask RequestSaveSlotAsync()
		{
			<RequestSaveSlotAsync>d__48 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetBadgeRedpointActive(bool active)
		{
			((GameObject)(((UnityEngine.Component)(((TeamBriefViewBase)(this)).u_ComItem_RedPoint_BadgeRectTransform)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
		}

		private int GetInitialShowPosition(int slotId)
		{
			int num2 = default;
						goto __obf_state_609_default;
			__obf_state_609_2:
				num2 = 0;
				goto IL_006f;
			__obf_state_609_1:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_006f;
			__obf_state_609_default:
				if (slotId != -1)
				{
					goto __obf_state_609_2;
				}
				return -1;
			__obf_state_609_0:
				if (_initialSlotIds[num2] != slotId)
				{
					goto __obf_state_609_1;
				}
				return num2;
			__obf_state_609_3:
				{
					if (num2 < ExprUtility.Add((2018297415), (-2018297411)))
					{
						goto __obf_state_609_0;
					}
					return -1;
				}
			IL_006f:
				goto __obf_state_609_3;


		}

		private int GetInitialFormalSlotCount()
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_610_default;
			__obf_state_610_1:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_005b;
			__obf_state_610_4:
				num3 += 1;
				goto IL_0043;
			__obf_state_610_default:
				num3 = ExprUtility.Multiply((-1691519837), (0));
				num2 = 0;
				goto IL_005b;
			__obf_state_610_3:
				if (_initialSlotIds[num2] != -1)
				{
					goto __obf_state_610_4;
				}
				goto IL_0043;
			__obf_state_610_2:
				{
					if (num2 < ExprUtility.Add((2018297415), (-2018297411)))
					{
						goto __obf_state_610_3;
					}
					return num3;
				}
			IL_0043:
				goto __obf_state_610_1;
			IL_005b:
				goto __obf_state_610_2;


		}

		private void ShowTempSlot(bool show)
		{
			((UIBase)(((TeamBriefViewBase)(this)).u_UITempTeamSlot)).SetActive(((show ? ((byte)1) : ((byte)0))) != 0);
		}

		[AsyncStateMachine(typeof(<RefreshBadgesAsync>d__53))]
		private unsafe ETTask RefreshBadgesAsync(GloryMemoryTeamBriefData teamBriefData)
		{
			<RefreshBadgesAsync>d__53 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.teamBriefData = teamBriefData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshBadgeRedPointPosition()
		{
			int num = 9;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = num3;
					goto IL_0036;
				case 4:
					if (num3 >= _badgeDisplayDataList.Count)
					{
						goto IL_0036;
					}
					num = 1;
					break;
				default:
					num = ((!((GloryMemoryComponent)(((TeamBriefView)(this))._gloryMemoryComponent)).HasNewBadge((_teamId))) ? 8 : 5);
					break;
				case 5:
					num2 = 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01ac;
				case 7:
					if (num2 < ((Transform)(((TeamBriefViewBase)(this)).u_ComSlot_BadgesRectTransform)).childCount)
					{
						num = 0;
						break;
					}
					goto IL_00bf;
				case 1:
					num = ((_badgeDisplayDataList[num3] == -1) ? 2 : 6);
					break;
				case 6:
					num3 += 1;
					goto IL_01ac;
				case 8:
					((TeamBriefView)(this)).SetBadgeRedpointActive((((byte)(0))) != 0);
					return;
				case 0:
				{
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((TeamBriefViewBase)(this)).u_ComSlot_BadgesRectTransform));
					RectTransform rectTransform = (RectTransform)((Transform)(((TeamBriefViewBase)(this)).u_ComSlot_BadgesRectTransform)).GetChild((num2));
					((Transform)(((TeamBriefViewBase)(this)).u_ComItem_RedPoint_BadgeRectTransform)).position = ((((Transform)(rectTransform)).position) + (((Transform)(rectTransform)).TransformVector((new Vector3(-1668732347, 1653250265, 1913848805)))));
					goto IL_00bf;
				}
				case 3:
					{
						((TeamBriefView)(this)).SetBadgeRedpointActive((((byte)(1))) != 0);
						return;
					}
					IL_0036:
					num = 7;
					break;
					IL_00bf:
					num = 3;
					break;
					IL_01ac:
					num = 4;
					break;
				}
			}
		}

		private void SetBadgeItemData(int badgeId, Item_TeamBadge item, int index)
		{
			item.OnBadgeClicked = OnBadgeItemClicked;
			((Item_TeamBadge)(item)).SetData((badgeId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private void OnBadgeItemClicked(int badgeId)
		{
			int num = 1;
			GloryMemoryPanel gloryMemoryPanel = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((GloryMemoryPanel)(gloryMemoryPanel)).EnterNormalBadgeBrowsing();
					goto case 2;
				case 2:
					num = 0;
					continue;
				case 0:
					((ETTask<TeamBadgeView>)(((BaseView)(this)).OpenViewAsync<TeamBadgeView>())).Coroutine();
					return;
				}
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30014), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
				GloryMemoryPanel gloryMemoryPanel2 = ((TeamBriefView)(this))._gloryMemoryPanel;
				if (gloryMemoryPanel2 == null)
				{
					gloryMemoryPanel = gloryMemoryPanel2;
					num = 2;
				}
				else
				{
					gloryMemoryPanel = gloryMemoryPanel2;
					num = 3;
				}
			}
		}

		private bool IsSettleMode()
		{
			return ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_GloryMemoryComponent>().OpenMode == (EOpenGloryMode)(1);
		}

		private void SwitchTeamByOffset(int offset)
		{
			int num = 0;
			int num2 = default;
			List<GloryMemoryTeamBriefData> teamBriefList = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					Log.LogError((string)("[GloryMemory][UI] 当前队伍不在简要列表中: teamId={0}"), (_teamId));
					return;
				case 1:
					num2 = teamBriefList.FindIndex((GloryMemoryTeamBriefData x) => x.TeamId == _teamId);
					num = ((num2 >= 0) ? 5 : 4);
					break;
				case 3:
					teamBriefList = ((TeamBriefView)(this))._gloryMemoryComponent.TeamBriefList;
					if (teamBriefList != null)
					{
						num = 2;
						break;
					}
					return;
				case 2:
					if (teamBriefList.Count != 0)
					{
						num = 1;
						break;
					}
					return;
				default:
					if (((TeamBriefView)(this)).IsSettleMode())
					{
						return;
					}
					num = 3;
					break;
				case 5:
				{
					int index = (num2 + offset + teamBriefList.Count) % teamBriefList.Count;
					((YIUI_GloryMemoryComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_GloryMemoryComponent>())).SwitchTeam((teamBriefList[index].TeamId));
					return;
				}
				}
			}
		}

		private void RegisterSlotDrag()
		{
			int num = 6;
			int num2 = default;
			DragCallback dragCallback = default;
			GameObject ownerGameObject = default;
			<>c__DisplayClass84_0 obj = default;
			DragCallback dragCallback2 = default;
			GameObject ownerGameObject2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					goto IL_0042;
				case 5:
					dragCallback = ((GameObject)(ownerGameObject)).AddComponent<DragCallback>();
					goto IL_0067;
				case 2:
					obj.idx = num2;
					((DragCallback)(dragCallback2)).SetOnBeginDrag((Action<PointerEventData>)(new Action<PointerEventData>(obj.<RegisterSlotDrag>b__3)));
					((DragCallback)(dragCallback2)).SetOnDrag((Action<PointerEventData>)(new Action<PointerEventData>(obj.<RegisterSlotDrag>b__4)));
					((DragCallback)(dragCallback2)).SetOnEndDrag((Action<PointerEventData>)(new Action<PointerEventData>(obj.<RegisterSlotDrag>b__5)));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0042;
				case 0:
					dragCallback2 = ((GameObject)(ownerGameObject2)).AddComponent<DragCallback>();
					goto IL_019f;
				case 4:
					obj = new <>c__DisplayClass84_0();
					obj.<>4__this = this;
					ownerGameObject2 = ((TeamBriefViewBase)(this)).Item_TeamSlotList[num2].OwnerGameObject;
					dragCallback2 = ((GameObject)(ownerGameObject2)).GetComponent<DragCallback>();
					if ((UnityEngine.Object)(dragCallback2) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_019f;
				case 7:
					num = ((num2 >= 4) ? 1 : 4);
					break;
				case 1:
					ownerGameObject = ((TeamBriefViewBase)(this)).u_UITempTeamSlot.OwnerGameObject;
					dragCallback = ((GameObject)(ownerGameObject)).GetComponent<DragCallback>();
					if ((UnityEngine.Object)(dragCallback) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0067;
				case 3:
					{
						((DragCallback)(dragCallback)).SetOnBeginDrag((Action<PointerEventData>)((Action<PointerEventData>)((PointerEventData e) =>
						{
							((TeamBriefView)(this)).OnSlotBeginDrag((4), (PointerEventData)(e));
						})));
						((DragCallback)(dragCallback)).SetOnDrag((Action<PointerEventData>)((Action<PointerEventData>)((PointerEventData e) =>
						{
							((TeamBriefView)(this)).OnSlotDrag((4), (PointerEventData)(e));
						})));
						((DragCallback)(dragCallback)).SetOnEndDrag((Action<PointerEventData>)((Action<PointerEventData>)((PointerEventData e) =>
						{
							((TeamBriefView)(this)).OnSlotEndDrag((4), (PointerEventData)(e));
						})));
						return;
					}
					IL_0067:
					num = 3;
					break;
					IL_0042:
					num = 7;
					break;
					IL_019f:
					num = 2;
					break;
				}
			}
		}

		private void BuildSlotRects()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					_formalSlotRects[num2] = ((TeamBriefViewBase)(this)).Item_TeamSlotList[num2].OwnerRectTransform;
					_formalSlotOriginalLocalPositions[num2] = ((Transform)(_formalSlotRects[num2])).localPosition;
					num2 = ExprUtility.Add((num2), (1));
					goto IL_002e;
				default:
					num2 = 0;
					goto IL_002e;
				case 3:
					num = ((num2 < 4) ? 1 : 0);
					break;
				case 0:
					{
						_tempSlotRect = ((TeamBriefViewBase)(this)).u_UITempTeamSlot.OwnerRectTransform;
						return;
					}
					IL_002e:
					num = 3;
					break;
				}
			}
		}

		private void BuildSlotStates()
		{
			int num = 2;
			int[] array = default;
			int num3 = default;
			GloryMemorySlotBriefData gloryMemorySlotBriefData = default;
			int num13 = default;
			int num4 = default;
			int[] array4 = default;
			int num12 = default;
			GloryMemoryTeamBriefData gloryMemoryTeamBriefData = default;
			int num8 = default;
			GloryMemorySlotBriefData gloryMemorySlotBriefData2 = default;
			int num18 = default;
			int[] array7 = default;
			int num5 = default;
			int[] array5 = default;
			int num14 = default;
			int num15 = default;
			int[] array2 = default;
			int num6 = default;
			int num7 = default;
			object obj = default;
			while (true)
			{
				int[] array3;
				int num9;
				int num10;
				object obj2;
				int[] array6;
				int num16;
				int num17;
				switch (num)
				{
				case 23:
					array3 = array;
					num9 = num3;
					num10 = gloryMemorySlotBriefData.SlotId;
					goto IL_03cb;
				case 22:
					num13 = 0;
					goto IL_0091;
				case 21:
					array3 = array;
					num9 = num3;
					num10 = -1;
					goto IL_03cb;
				case 15:
					_slotLocked[num4] = (byte)(1) != 0;
					num4 = ExprUtility.Add((num4), (1));
					goto IL_02cf;
				case 16:
				{
					int[] array8 = array4;
					int num19 = num12;
					GloryMemorySlotBriefData gloryMemorySlotBriefData3 = ((GloryMemoryComponent)(((TeamBriefView)(this))._gloryMemoryComponent)).GetSlotBriefDataByShowPosition((GloryMemoryTeamBriefData)(gloryMemoryTeamBriefData), (num8));
					if (gloryMemorySlotBriefData3 == null)
					{
						gloryMemorySlotBriefData2 = gloryMemorySlotBriefData3;
						num18 = num19;
						array7 = array8;
						num = 0;
					}
					else
					{
						gloryMemorySlotBriefData2 = gloryMemorySlotBriefData3;
						num18 = num19;
						array7 = array8;
						num = 3;
					}
					break;
				}
				case 17:
					_initialSlotIds[num13] = -1;
					num13 += 1;
					goto IL_0091;
				case 18:
				{
					int[] slotIds2 = _slotIds;
					int num11 = num8;
					if (num8 + ExprUtility.Xor((-2097817526), (-2097817525)) <= gloryMemoryTeamBriefData.SlotCount)
					{
						num12 = num11;
						array4 = slotIds2;
						num = 16;
					}
					else
					{
						num12 = num11;
						array4 = slotIds2;
						num = 20;
					}
					break;
				}
				case 1:
					num = ((num4 >= 4) ? 22 : 15);
					break;
				case 14:
					num = ((num5 >= 5) ? 9 : 6);
					break;
				case 12:
					if (gloryMemoryTeamBriefData.HasTempSlot)
					{
						num = 11;
						break;
					}
					obj2 = null;
					goto IL_039d;
				case 19:
					if (num13 >= 5)
					{
						return;
					}
					num = 17;
					break;
				case 3:
					array6 = array7;
					num16 = num18;
					num17 = gloryMemorySlotBriefData2.SlotId;
					goto IL_0421;
				case 6:
					_slotIds[num5] = -1;
					num5 = ExprUtility.Add((num5), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_02db;
				case 0:
					array6 = array7;
					num16 = num18;
					num17 = -1;
					goto IL_0421;
				case 20:
					array6 = array4;
					num16 = num12;
					num17 = -1;
					goto IL_0421;
				case 5:
					array5[num14] = num15;
					num8 = 0;
					goto IL_01f6;
				case 7:
					num = ((num8 >= 4) ? 10 : 18);
					break;
				case 11:
					obj2 = ((GloryMemoryComponent)(((TeamBriefView)(this))._gloryMemoryComponent)).GetSlotBriefDataByShowPosition((GloryMemoryTeamBriefData)(gloryMemoryTeamBriefData), (4));
					goto IL_039d;
				case 9:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02cf;
				default:
					gloryMemoryTeamBriefData = ((GloryMemoryComponent)(((TeamBriefView)(this))._gloryMemoryComponent)).GetTeamBriefDataById((_teamId));
					num = ((gloryMemoryTeamBriefData == null) ? 4 : 12);
					break;
				case 8:
					array2[num6] = num7;
					_slotLocked[num8] = ExprUtility.Add((num8), (1)) > gloryMemoryTeamBriefData.UnlockedSlotCount;
					num8 += 1;
					goto IL_01f6;
				case 4:
					num5 = 0;
					goto IL_02db;
				case 13:
				{
					gloryMemorySlotBriefData = (GloryMemorySlotBriefData)obj;
					int[] slotIds = _slotIds;
					int num2 = 4;
					if (gloryMemorySlotBriefData == null)
					{
						num3 = num2;
						array = slotIds;
						num = 21;
					}
					else
					{
						num3 = num2;
						array = slotIds;
						num = 23;
					}
					break;
				}
				case 10:
					{
						_slotIds.CopyTo(_initialSlotIds, 0);
						((YIUI_GloryMemoryComponent)(((TeamBriefView)(this))._uiComp)).RestoreCachedSlotLayout((_teamId), (_slotIds));
						((TeamBriefView)(this)).ResetAllDropStates();
						((TeamBriefView)(this)).StopFlipAnimations();
						((TeamBriefView)(this)).SetDragHoverBlockerActive((((byte)(0))) != 0);
						return;
					}
					IL_02cf:
					num = 1;
					break;
					IL_0091:
					num = 19;
					break;
					IL_01f6:
					num = 7;
					break;
					IL_02db:
					num = 14;
					break;
					IL_0421:
					num7 = num17;
					num6 = num16;
					array2 = array6;
					num = 8;
					break;
					IL_039d:
					obj = obj2;
					num = 13;
					break;
					IL_03cb:
					num15 = num10;
					num14 = num9;
					array5 = array3;
					num = 5;
					break;
				}
			}
		}

		private void OnSlotBeginDrag(int slotIndex, PointerEventData eventData)
		{
						goto __obf_state_611_default;
			__obf_state_611_default:
				if (!_hasTempSlot)
				{
					return;
				}
				goto __obf_state_611_3;
			__obf_state_611_1:
				if (slotIndex < 4)
				{
					goto __obf_state_611_0;
				}
				goto IL_0059;
			__obf_state_611_0:
				if (_slotLocked[slotIndex])
				{
					return;
				}
				goto IL_0059;
			__obf_state_611_3:
				if (_slotIds[slotIndex] == -1)
				{
					return;
				}
				goto __obf_state_611_1;
			__obf_state_611_5:
				if (slotIndex == 4)
				{
					goto __obf_state_611_6;
				}
				goto IL_0038;
			__obf_state_611_6:
				((TeamBriefView)(this)).ClearTempTeamRedPoint();
				goto IL_0038;
			__obf_state_611_2:
				{
					_dragSourceIndex = slotIndex;
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((0x21F85F20 ^ 569912007), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					((TeamBriefView)(this)).SetSlotDragEmpty((slotIndex), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((TeamBriefView)(this)).PlaySlotHintHide((slotIndex));
					((Item_Dragging_Teamers)(((TeamBriefView)(this))._draggingSlot)).SetData((GloryMemorySlotBriefData)(((TeamBriefView)(this)).GetSlotDataBySlotId((_slotIds[slotIndex]))));
					((UIBase)(((TeamBriefView)(this))._draggingSlot)).SetActive((((byte)(1))) != 0);
					_draggingSlotAnimVersion += 1;
					((ETTask)(((Item_Dragging_Teamers)(((TeamBriefView)(this))._draggingSlot)).PlayShowAsync((0)))).Coroutine();
					((Transform)(((TeamBriefView)(this))._draggingSlot.OwnerRectTransform)).SetAsLastSibling();
					((TeamBriefView)(this)).MakeDraggingSlotTopmost();
					((TeamBriefView)(this)).SetDragHoverBlockerActive((((byte)(1))) != 0);
					((TeamBriefView)(this)).UpdateDraggingSlotPosition((PointerEventData)(eventData));
					((TeamBriefView)(this)).MarkAllDropStates((slotIndex));
					return;
				}
			IL_0038:
				goto __obf_state_611_2;
			IL_0059:
				goto __obf_state_611_5;


		}

		private void ClearTempTeamRedPoint()
		{
			int num = 0;
			RedPointComponent redPointComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					redPointComponent = ((Entity)(YIUIComponent.ClientScene)).RedPointComp();
					if (!((RedPointComponent)(redPointComponent)).HasSys((24), (_teamId)))
					{
						return;
					}
					break;
				case 1:
				{
					((RedPointComponent)(redPointComponent)).RemoveSysList((24), (IList<int>)(new List<int> { _teamId }));
					Scene clientScene = YIUIComponent.ClientScene;
					List<ZoneCultivateRedPointClearItem> list = new List<ZoneCultivateRedPointClearItem>();
					ZoneCultivateRedPointClearItem zoneCultivateRedPointClearItem = new ZoneCultivateRedPointClearItem();
					((ZoneCultivateRedPointClearItem)(zoneCultivateRedPointClearItem)).RedPointId = (24);
					((RepeatedField<int>)(((ZoneCultivateRedPointClearItem)(zoneCultivateRedPointClearItem)).RedSysList)).Add((_teamId));
					list.Add(zoneCultivateRedPointClearItem);
					((ETTask<ZoneCultivateRedPointClearResp>)(RedPointNetworkUtil.RequestCultivateRedPointClear((Scene)(clientScene), (IList<ZoneCultivateRedPointClearItem>)(list)))).Coroutine();
					return;
				}
				}
				num = 1;
			}
		}

		private void OnSlotDrag(int slotIndex, PointerEventData eventData)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_dragSourceIndex != slotIndex)
					{
						return;
					}
					break;
				case 0:
					((TeamBriefView)(this)).UpdateDraggingSlotPosition((PointerEventData)(eventData));
					((TeamBriefView)(this)).UpdateHoverSlot((((TeamBriefView)(this)).HitSlotIndex((((PointerEventData)(eventData)).position), (Camera)(((PointerEventData)(eventData)).pressEventCamera))));
					return;
				}
				num = 0;
			}
		}

		private void UpdateHoverSlot(int hitIndex)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_612_default;
			__obf_state_612_6:
				if (num2 != -1)
				{
					goto __obf_state_612_5;
				}
				goto IL_00a1;
			__obf_state_612_5:
				((TeamBriefView)(this)).SetSlotHover((num2), (((byte)(1))) != 0);
				goto IL_00a1;
			__obf_state_612_4:
				if (_hoverSlotIndex != -1)
				{
					goto __obf_state_612_2;
				}
				goto IL_0060;
			__obf_state_612_2:
				((TeamBriefView)(this)).SetSlotHover((_hoverSlotIndex), (((byte)(0))) != 0);
				goto IL_0060;
			__obf_state_612_1:
				num2 = num3;
				if (num2 != _hoverSlotIndex)
				{
					goto __obf_state_612_4;
				}
				return;
			__obf_state_612_default:
				num3 = ((hitIndex != _dragSourceIndex) ? hitIndex : -1);
				goto __obf_state_612_1;
			__obf_state_612_3:
				{
					_hoverSlotIndex = num2;
					return;
				}
			IL_0060:
				goto __obf_state_612_6;
			IL_00a1:
				goto __obf_state_612_3;


		}

		private void SetSlotHover(int slotIndex, bool hover)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				default:
					if (slotIndex >= 4)
					{
						num = 0;
					}
					else
					{
						num = ((!hover) ? 1 : 2);
					}
					break;
				case 2:
					((Item_TeamSlot)(((TeamBriefViewBase)(this)).Item_TeamSlotList[slotIndex])).PlayDropAreaHint();
					return;
				case 0:
					if (!((GameObject)(((TeamBriefViewBase)(this)).u_UITempTeamSlot.OwnerGameObject)).activeInHierarchy)
					{
						return;
					}
					num = (hover ? 4 : 3);
					break;
				case 1:
					((Item_TeamSlot)(((TeamBriefViewBase)(this)).Item_TeamSlotList[slotIndex])).PlayDropAreaLoop();
					return;
				case 3:
					((Item_SmallVisualTeamSlot)(((TeamBriefViewBase)(this)).u_UITempTeamSlot)).PlayDropAreaLoop();
					return;
				case 4:
					((Item_SmallVisualTeamSlot)(((TeamBriefViewBase)(this)).u_UITempTeamSlot)).PlayDropAreaHint();
					return;
				}
			}
		}

		private void OnSlotEndDrag(int slotIndex, PointerEventData eventData)
		{
			int num = 10;
			int num7 = default;
			int num8 = default;
			Vector3 vector = default;
			bool flag = default;
			VGameAudioManager vGameAudioManager2 = default;
			int[] array = default;
			int num2 = default;
			VGameAudioManager vGameAudioManager4 = default;
			int num9 = default;
			int num5 = default;
			while (true)
			{
				int num6;
				int num10;
				int num4;
				VGameAudioManager vGameAudioManager;
				int num3;
				switch (num)
				{
				case 14:
					num6 = num7;
					if (num6 != 0)
					{
						num8 = num6;
						num = 17;
						break;
					}
					goto IL_0380;
				case 16:
					((TeamBriefView)(this)).CompactFormalSlots();
					((YIUI_GloryMemoryComponent)(((TeamBriefView)(this))._uiComp)).CacheSlotLayout((_teamId), (_slotIds));
					if (slotIndex == ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 6;
						break;
					}
					goto IL_0154;
				case 18:
					num10 = 0;
					goto IL_038e;
				case 9:
					num4 = 0;
					goto IL_0364;
				case 3:
					vector = ((Transform)(((TeamBriefView)(this))._draggingSlot.OwnerRectTransform)).position;
					_dragSourceIndex = -1;
					((TeamBriefView)(this)).SetDragHoverBlockerActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((TeamBriefView)(this)).ResetAllDropStates();
					num = ((!flag) ? 13 : 2);
					break;
				case 1:
					vGameAudioManager = vGameAudioManager2;
					num3 = ExprUtility.Xor((-2045040444), (-2045027025));
					goto IL_03b8;
				case 5:
					num = ((num8 == 0) ? 18 : 11);
					break;
				default:
					if (_dragSourceIndex != slotIndex)
					{
						return;
					}
					num = 8;
					break;
				case 8:
					array = (int[])_slotIds.Clone();
					num2 = ((TeamBriefView)(this)).HitSlotIndex((((PointerEventData)(eventData)).position), (Camera)(((PointerEventData)(eventData)).pressEventCamera));
					num = ((num2 != -1) ? 12 : 9);
					break;
				case 17:
					num6 = num8;
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Add((-142024302), (142054487))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
					goto IL_0380;
				case 11:
					num10 = (((TeamBriefView)(this)).ResolveDrop((slotIndex), (num2)) ? 1 : 0);
					goto IL_038e;
				case 15:
					((VGameAudioManager)(vGameAudioManager4)).PlaySound((num9), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
					if (flag)
					{
						num = 16;
						break;
					}
					goto IL_0154;
				case 4:
				{
					flag = (byte)num5 != 0;
					VGameAudioManager vGameAudioManager3 = VGameAudioManager.Instance;
					if (!flag)
					{
						vGameAudioManager2 = vGameAudioManager3;
						num = 7;
					}
					else
					{
						vGameAudioManager2 = vGameAudioManager3;
						num = 1;
					}
					break;
				}
				case 0:
					((TeamBriefView)(this)).NotifyDragTempTeamGuideFinish();
					goto IL_0154;
				case 2:
					((TeamBriefView)(this)).SetSlotDragEmpty((num2), (((byte)(1))) != 0);
					((ETTask)(((TeamBriefView)(this)).EndDragWithTargetEmptyAsync((array), (slotIndex), (num2), (vector)))).Coroutine();
					return;
				case 12:
					num4 = (((TeamBriefView)(this)).CanDrop((slotIndex), (num2)) ? 1 : 0);
					goto IL_0364;
				case 6:
					if (num2 < 4)
					{
						num = 0;
						break;
					}
					goto IL_0154;
				case 7:
					vGameAudioManager = vGameAudioManager2;
					num3 = ExprUtility.Xor((-1621932739), (-1621937961));
					goto IL_03b8;
				case 13:
					{
						((TeamBriefView)(this)).RefreshLayout();
						((ETTask)(((TeamBriefView)(this)).PlayDropAnimation((array), (slotIndex), (num2), (vector)))).Coroutine();
						return;
					}
					IL_0154:
					num = 3;
					break;
					IL_0364:
					num7 = num4;
					num = 14;
					break;
					IL_038e:
					num5 = num10;
					num = 4;
					break;
					IL_0380:
					num8 = num6;
					num = 5;
					break;
					IL_03b8:
					num9 = num3;
					vGameAudioManager4 = vGameAudioManager;
					num = 15;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<EndDragWithTargetEmptyAsync>d__93))]
		private unsafe ETTask EndDragWithTargetEmptyAsync(int[] oldLayout, int slotIndex, int targetIndex, Vector3 dragWorldPos)
		{
			<EndDragWithTargetEmptyAsync>d__93 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.oldLayout = oldLayout;
			obj.slotIndex = slotIndex;
			obj.targetIndex = targetIndex;
			obj.dragWorldPos = dragWorldPos;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void NotifyDragTempTeamGuideFinish()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (GuideTriggerService.RunningGuideId != (0x6FAC19BA ^ 1870787691))
					{
						return;
					}
					break;
				case 1:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
					{
						Key = "GloryMemoryDragTempTeam"
					}));
					return;
				}
				num = 1;
			}
		}

		private void MarkAllDropStates(int srcIndex)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					Log.LogInfo((string)("MarkAllDropStates: i == srcIndex SrcIndex: {0}"), (srcIndex));
					goto IL_005c;
				default:
					Log.LogInfo((string)("MarkAllDropStates:  SrcIndex: {0}"), (srcIndex));
					_hoverSlotIndex = -1;
					num2 = 0;
					goto IL_01ba;
				case 0:
					num = ((num2 != srcIndex) ? 5 : 4);
					break;
				case 1:
					((Item_SmallVisualTeamSlot)(((TeamBriefViewBase)(this)).u_UITempTeamSlot)).PlayDropAreaShow();
					((TeamBriefView)(this)).ApplySlotDropState((4), ((((TeamBriefView)(this)).CanDrop((srcIndex), (ExprUtility.Add((2018297415), (-2018297411)))) ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 6:
					if (((GameObject)(((TeamBriefViewBase)(this)).u_UITempTeamSlot.OwnerGameObject)).activeInHierarchy)
					{
						num = 1;
						break;
					}
					return;
				case 8:
					num = ((num2 < ExprUtility.Add((2018297415), (-2018297411))) ? 0 : 3);
					break;
				case 3:
					if (4 != srcIndex)
					{
						num = 6;
						break;
					}
					return;
				case 5:
					Log.LogInfo((string)("MarkAllDropStates: Slot {0} PlayDropAreaShow"), (num2));
					((Item_TeamSlot)(((TeamBriefViewBase)(this)).Item_TeamSlotList[num2])).PlayDropAreaShow();
					((TeamBriefView)(this)).ApplySlotDropState((num2), ((((TeamBriefView)(this)).CanDrop((srcIndex), (num2)) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_005c;
				case 7:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_01ba;
					}
					IL_005c:
					num = 7;
					break;
					IL_01ba:
					num = 8;
					break;
				}
			}
		}

		private void ApplySlotDropState(int slotIndex, bool droppable)
		{
			int num = 8;
			Item_TeamSlot item_TeamSlot2 = default;
			Item_SmallVisualTeamSlot item_SmallVisualTeamSlot3 = default;
			Item_TeamSlot item_TeamSlot3 = default;
			int num4 = default;
			Item_SmallVisualTeamSlot item_SmallVisualTeamSlot = default;
			int num2 = default;
			while (true)
			{
				Item_TeamSlot item_TeamSlot4;
				int num5;
				Item_SmallVisualTeamSlot item_SmallVisualTeamSlot2;
				int num3;
				switch (num)
				{
				case 1:
					item_TeamSlot4 = item_TeamSlot2;
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_010e;
				case 2:
				{
					Item_TeamSlot item_TeamSlot = ((TeamBriefViewBase)(this)).Item_TeamSlotList[slotIndex];
					if (!droppable)
					{
						item_TeamSlot2 = item_TeamSlot;
						num = 1;
					}
					else
					{
						item_TeamSlot2 = item_TeamSlot;
						num = 0;
					}
					break;
				}
				case 3:
					item_SmallVisualTeamSlot2 = item_SmallVisualTeamSlot3;
					num3 = 1;
					goto IL_0135;
				case 0:
					item_TeamSlot4 = item_TeamSlot2;
					num5 = 2;
					goto IL_010e;
				case 6:
					num = ((slotIndex < 4) ? 2 : 9);
					break;
				case 5:
					((Item_TeamSlotBase)(item_TeamSlot3)).ApplyStateDropState((Item_TeamSlotBase.EDropState)(num4));
					return;
				default:
					if (slotIndex != -1)
					{
						num = 6;
						break;
					}
					return;
				case 9:
				{
					Item_SmallVisualTeamSlot item_SmallVisualTeamSlot4 = ((TeamBriefViewBase)(this)).u_UITempTeamSlot;
					if (!droppable)
					{
						item_SmallVisualTeamSlot3 = item_SmallVisualTeamSlot4;
						num = 3;
					}
					else
					{
						item_SmallVisualTeamSlot3 = item_SmallVisualTeamSlot4;
						num = 7;
					}
					break;
				}
				case 7:
					item_SmallVisualTeamSlot2 = item_SmallVisualTeamSlot3;
					num3 = 2;
					goto IL_0135;
				case 4:
					{
						((Item_SmallVisualTeamSlotBase)(item_SmallVisualTeamSlot)).ApplyStateDropState((Item_SmallVisualTeamSlotBase.EDropState)(num2));
						return;
					}
					IL_0135:
					num2 = num3;
					item_SmallVisualTeamSlot = item_SmallVisualTeamSlot2;
					num = 4;
					break;
					IL_010e:
					num4 = num5;
					item_TeamSlot3 = item_TeamSlot4;
					num = 5;
					break;
				}
			}
		}

		private void SetSlotDragEmpty(int slotIndex, bool empty)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((slotIndex >= 4) ? 1 : 2);
					continue;
				case 2:
					((Item_TeamSlot)(((TeamBriefViewBase)(this)).Item_TeamSlotList[slotIndex])).SetDragEmpty(((empty ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 1:
					((Item_SmallVisualTeamSlot)(((TeamBriefViewBase)(this)).u_UITempTeamSlot)).SetDragEmpty(((empty ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				if (slotIndex != -1)
				{
					num = 3;
					continue;
				}
				return;
			}
		}

		private void PlaySlotHintHide(int slotIndex)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ETTask)(((Item_TeamSlot)(((TeamBriefViewBase)(this)).Item_TeamSlotList[slotIndex])).PlayHintHideAsync((ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					return;
				case 3:
					num = ((slotIndex >= 4) ? 2 : 1);
					continue;
				case 2:
					((ETTask)(((Item_SmallVisualTeamSlot)(((TeamBriefViewBase)(this)).u_UITempTeamSlot)).PlayHintHideAsync((0)))).Coroutine();
					return;
				}
				if (slotIndex != -1)
				{
					num = 3;
					continue;
				}
				return;
			}
		}

		private void PlaySlotHintShow(int slotIndex, bool isInitHide = false)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((slotIndex >= ExprUtility.Add((2018297415), (-2018297411))) ? 2 : 3);
					continue;
				case 3:
					((ETTask)(((Item_TeamSlot)(((TeamBriefViewBase)(this)).Item_TeamSlotList[slotIndex])).PlayHintShowAsync((ExprUtility.Multiply((-1691519837), (0))), ((isInitHide ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
					return;
				case 2:
					((ETTask)(((Item_SmallVisualTeamSlot)(((TeamBriefViewBase)(this)).u_UITempTeamSlot)).PlayHintShowAsync((0), ((isInitHide ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
					return;
				}
				if (slotIndex == -1)
				{
					return;
				}
				num = 0;
			}
		}

		private void ResetAllDropStates()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Item_TeamSlot)(((TeamBriefViewBase)(this)).Item_TeamSlotList[num2])).StopDropArea();
					num2 += 1;
					goto IL_001e;
				default:
					_hoverSlotIndex = -1;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_001e;
				case 3:
					num = ((num2 >= 4) ? 0 : 1);
					break;
				case 0:
					{
						((Item_SmallVisualTeamSlot)(((TeamBriefViewBase)(this)).u_UITempTeamSlot)).StopDropArea();
						return;
					}
					IL_001e:
					num = 3;
					break;
				}
			}
		}

		private ETTask PlayDropAnimation(int[] oldLayout, int dragSourceIndex = -1, int targetIndex = -1, Vector3? dragWorldPos = null)
		{
			return ((TeamBriefView)(this)).PlayCompactAnimationAlternative((oldLayout), (dragSourceIndex), (targetIndex), (dragWorldPos));
		}

		private ETTask PlayCompactAnimationAlternative(int[] oldLayout, int dragSourceIndex = -1, int targetIndex = -1, Vector3? dragWorldPos = null)
		{
						goto __obf_state_613_default;
			__obf_state_613_default:
				((ETTask)(((TeamBriefView)(this)).HideDraggingSlotAsync((_draggingSlotAnimVersion += ExprUtility.Xor((-2097817526), (-2097817525)))))).Coroutine();
				((TeamBriefView)(this)).PlaySlotHintShow((dragSourceIndex), (((byte)(1))) != 0);
				if (targetIndex != dragSourceIndex)
				{
					goto __obf_state_613_0;
				}
				goto IL_0022;
			__obf_state_613_0:
				((TeamBriefView)(this)).PlaySlotHintShow((targetIndex), (((byte)(1))) != 0);
				goto IL_0022;
			__obf_state_613_1:
				{
					return ETTask.CompletedTask;
				}
			IL_0022:
				goto __obf_state_613_1;


		}

		[AsyncStateMachine(typeof(<HideDraggingSlotAsync>d__103))]
		private unsafe ETTask HideDraggingSlotAsync(int version)
		{
			<HideDraggingSlotAsync>d__103 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayCompactFlipAnimation>d__104))]
		private unsafe ETTask PlayCompactFlipAnimation(int[] oldLayout, int dragSourceIndex = -1, int targetIndex = -1, Vector3? dragWorldPos = null)
		{
			<PlayCompactFlipAnimation>d__104 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.oldLayout = oldLayout;
			obj.dragSourceIndex = dragSourceIndex;
			obj.targetIndex = targetIndex;
			obj.dragWorldPos = dragWorldPos;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool TryGetFlyInSource(int[] oldLayout, int i, out int srcIndex, out Vector3 sourceWorld)
		{
			int num = 10;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (srcIndex == i)
					{
						goto IL_009b;
					}
					num = 6;
					break;
				case 8:
					num = ((oldLayout[num2] != num3) ? 2 : 3);
					break;
				case 3:
					srcIndex = num2;
					goto IL_012d;
				case 5:
					if (num3 == -1)
					{
						goto IL_00b2;
					}
					num = 0;
					break;
				case 4:
					return (byte)(0) != 0;
				default:
					srcIndex = -1;
					sourceWorld = default;
					num3 = _slotIds[i];
					if (num3 != oldLayout[i])
					{
						num = 5;
						break;
					}
					goto IL_00b2;
				case 2:
					num2 += 1;
					goto IL_0085;
				case 11:
					if (srcIndex != -1)
					{
						num = 7;
						break;
					}
					goto IL_009b;
				case 1:
					if (num2 < 5)
					{
						num = 8;
						break;
					}
					goto IL_012d;
				case 9:
					return (byte)(0) != 0;
				case 0:
					num2 = 0;
					goto IL_0085;
				case 6:
					{
						sourceWorld = ((TeamBriefView)(this)).GetSlotOriginalWorldPosition((srcIndex));
						return (byte)(1) != 0;
					}
					IL_012d:
					num = 11;
					break;
					IL_0085:
					num = 1;
					break;
					IL_00b2:
					num = 9;
					break;
					IL_009b:
					num = 4;
					break;
				}
			}
		}

		private Vector3 GetSlotOriginalWorldPosition(int slotIndex)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((Transform)(_tempSlotRect)).position;
				case 2:
					return ((Transform)(((Transform)(_formalSlotRects[slotIndex])).parent)).TransformPoint((_formalSlotOriginalLocalPositions[slotIndex]));
				}
				num = ((slotIndex != 4) ? 2 : 0);
			}
		}

		private void StopFlipAnimations()
		{
			int num2 = default;
						goto __obf_state_614_default;
			__obf_state_614_default:
				num2 = 0;
				goto IL_001a;
			__obf_state_614_1:
				if (num2 >= 4)
				{
					return;
				}
				goto __obf_state_614_2;
			__obf_state_614_2:
				{
					RectTransform obj = _formalSlotRects[num2];
					((UnityEngine.Component)(obj)).DOKill((((byte)(0))) != 0);
					((Transform)(obj)).localPosition = (_formalSlotOriginalLocalPositions[num2]);
					((Item_TeamSlot)(((TeamBriefViewBase)(this)).Item_TeamSlotList[num2])).StopContentFly();
					num2 += 1;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_614_1;


		}

		private void MakeDraggingSlotTopmost()
		{
						goto __obf_state_615_default;
			__obf_state_615_0:
				{
					_draggingSlotCanvas = ((GameObject)(((TeamBriefView)(this))._draggingSlot.OwnerGameObject)).AddComponent<Canvas>();
					Canvas draggingSlotCanvas = _draggingSlotCanvas;
					((Canvas)(draggingSlotCanvas)).additionalShaderChannels = (AdditionalCanvasShaderChannels)((int)((Canvas)(draggingSlotCanvas)).additionalShaderChannels | 7);
					goto IL_002a;
				}
			__obf_state_615_default:
				if ((UnityEngine.Object)(_draggingSlotCanvas) == (UnityEngine.Object)(null))
				{
					goto __obf_state_615_0;
				}
				goto IL_002a;
			__obf_state_615_2:
				{
					((Canvas)(_draggingSlotCanvas)).overrideSorting = (((byte)(1))) != 0;
					((Canvas)(_draggingSlotCanvas)).sortingOrder = (10000);
					return;
				}
			IL_002a:
				goto __obf_state_615_2;


		}

		private void SetDragHoverBlockerActive(bool active)
		{
			int num = (active ? 3 : 5);
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					System.Type[] array = new System.Type[2];
					array[0] = typeof(RectTransform);
					array[1] = typeof(CanvasRenderer);
					GameObject gameObject2 = new GameObject("DragHoverBlocker", array);
					((GameObject)(gameObject2)).layer = (((GameObject)(OwnerGameObject)).layer);
					RectTransform rectTransform = (RectTransform)((GameObject)(gameObject2)).transform;
					((Transform)(rectTransform)).SetParent((Transform)(OwnerRectTransform), (((byte)(0))) != 0);
					((RectTransform)(rectTransform)).anchorMin = (Vector2.zero);
					((RectTransform)(rectTransform)).anchorMax = (Vector2.one);
					((RectTransform)(rectTransform)).offsetMin = (Vector2.zero);
					((RectTransform)(rectTransform)).offsetMax = (Vector2.zero);
					Canvas canvas = ((GameObject)(gameObject2)).AddComponent<Canvas>();
					((Canvas)(canvas)).overrideSorting = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					((Canvas)(canvas)).sortingOrder = (9999);
					Image image = ((GameObject)(gameObject2)).AddComponent<Image>();
					((Graphic)(image)).color = (Color.clear);
					((Graphic)(image)).raycastTarget = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					_dragHoverBlocker = gameObject2;
					goto IL_01ca;
				}
				case 1:
					return;
				default:
					if ((UnityEngine.Object)(_dragHoverBlocker) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_01ca;
				case 5:
				{
					GameObject dragHoverBlocker = _dragHoverBlocker;
					if ((object)dragHoverBlocker == null)
					{
						gameObject = dragHoverBlocker;
						num = 1;
					}
					else
					{
						gameObject = dragHoverBlocker;
						num = 0;
					}
					break;
				}
				case 4:
					((GameObject)(_dragHoverBlocker)).SetActive((((byte)(1))) != 0);
					return;
				case 0:
					{
						((GameObject)(gameObject)).SetActive((((byte)(0))) != 0);
						return;
					}
					IL_01ca:
					num = 4;
					break;
				}
			}
		}

		private unsafe void UpdateDraggingSlotPosition(PointerEventData eventData)
		{
			int num = 2;
			RectTransform rectTransform = default;
			Vector2 vector = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)(rectTransform), (((PointerEventData)(eventData)).position), (Camera)(((PointerEventData)(eventData)).pressEventCamera), out vector))
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((RectTransform)(((TeamBriefView)(this))._draggingSlot.OwnerRectTransform)).anchoredPosition = (vector);
					return;
				}
				rectTransform = ((Transform)(((TeamBriefView)(this))._draggingSlot.OwnerRectTransform)).parent as RectTransform;
				if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private int HitSlotIndex(Vector2 screenPos, Camera cam)
		{
			int num2 = default;
						goto __obf_state_616_default;
			__obf_state_616_default:
				if (((GameObject)(((TeamBriefViewBase)(this)).u_UITempTeamSlot.OwnerGameObject)).activeInHierarchy)
				{
					goto __obf_state_616_5;
				}
				goto IL_002a;
			__obf_state_616_1:
				return 4;
			__obf_state_616_4:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0050;
			__obf_state_616_0:
				if (!RectTransformUtility.RectangleContainsScreenPoint((RectTransform)(_formalSlotRects[num2]), (screenPos), (Camera)(cam)))
				{
					goto __obf_state_616_2;
				}
				return num2;
			__obf_state_616_6:
				if (num2 < 4)
				{
					goto __obf_state_616_0;
				}
				return -1;
			__obf_state_616_2:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0050;
			__obf_state_616_5:
				{
					if (RectTransformUtility.RectangleContainsScreenPoint((RectTransform)(_tempSlotRect), (screenPos), (Camera)(cam)))
					{
						goto __obf_state_616_1;
					}
					goto IL_002a;
				}
			IL_0050:
				goto __obf_state_616_6;
			IL_002a:
				goto __obf_state_616_4;


		}

		private bool CanDrop(int srcIndex, int dstIndex)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((srcIndex == dstIndex) ? 1 : 0);
					break;
				case 2:
					num = ((_slotIds[dstIndex] != -1) ? 8 : 5);
					break;
				case 7:
					return (byte)(1) != 0;
				case 3:
					num = ((dstIndex == 4) ? 7 : 6);
					break;
				case 5:
					return dstIndex == ((TeamBriefView)(this)).FirstEmptyFormalSlotIndex();
				case 8:
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				case 0:
					num = ((srcIndex == 4) ? 2 : 3);
					break;
				case 6:
					return ((_slotIds[dstIndex] == -1) ? 1 : 0) == 0;
				}
			}
		}

		private bool ResolveDrop(int srcIndex, int dstIndex)
		{
			int num = 9;
			while (true)
			{
				switch (num)
				{
				case 10:
					num = ((_slotIds[dstIndex] != -1) ? 4 : 5);
					break;
				case 2:
					num = ((srcIndex != ExprUtility.Add((2018297415), (-2018297411))) ? 8 : 10);
					break;
				case 5:
					_slotIds[dstIndex] = _slotIds[4];
					_slotIds[4] = -1;
					goto IL_0059;
				case 11:
				{
					ref int reference = ref _slotIds[srcIndex];
					ref int reference3 = ref _slotIds[ExprUtility.Add((2018297415), (-2018297411))];
					int num3 = _slotIds[ExprUtility.Add((2018297415), (-2018297411))];
					int num2 = _slotIds[srcIndex];
					reference = num3;
					reference3 = num2;
					goto IL_0061;
				}
				case 1:
					_slotIds[4] = _slotIds[srcIndex];
					_slotIds[srcIndex] = -1;
					goto IL_0061;
				case 4:
				{
					ref int reference = ref _slotIds[ExprUtility.Add((2018297415), (-2018297411))];
					ref int reference4 = ref _slotIds[dstIndex];
					int num2 = _slotIds[dstIndex];
					int num3 = _slotIds[4];
					reference = num2;
					reference4 = num3;
					goto IL_0059;
				}
				case 8:
					num = ((dstIndex == ExprUtility.Add((2018297415), (-2018297411))) ? 3 : 12);
					break;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					return (byte)(1) != 0;
				default:
					num = (((TeamBriefView)(this)).CanDrop((srcIndex), (dstIndex)) ? 2 : 6);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((_slotIds[4] == -1) ? 1 : 11);
					break;
				case 12:
					{
						ref int reference = ref _slotIds[srcIndex];
						ref int reference2 = ref _slotIds[dstIndex];
						int num2 = _slotIds[dstIndex];
						int num3 = _slotIds[srcIndex];
						reference = num2;
						reference2 = num3;
						return (byte)(1) != 0;
					}
					IL_0061:
					num = 7;
					break;
					IL_0059:
					num = 0;
					break;
				}
			}
		}

		private int FirstEmptyFormalSlotIndex()
		{
			int num2 = default;
						goto __obf_state_617_default;
			__obf_state_617_1:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0081;
			__obf_state_617_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0081;
			__obf_state_617_3:
				if (!_slotLocked[num2])
				{
					return num2;
				}
				goto IL_0066;
			__obf_state_617_2:
				if (_slotIds[num2] == -1)
				{
					goto __obf_state_617_3;
				}
				goto IL_0066;
			__obf_state_617_0:
				{
					if (num2 < 4)
					{
						goto __obf_state_617_2;
					}
					return -1;
				}
			IL_0066:
				goto __obf_state_617_1;
			IL_0081:
				goto __obf_state_617_0;


		}

		private void CompactFormalSlots()
		{
			int num = 6;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = 0;
					num4 = 0;
					goto IL_009c;
				case 4:
					num5 = num3;
					goto IL_005c;
				case 7:
					num = ((num4 < 4) ? 5 : 4);
					break;
				case 3:
					_slotIds[num5] = -1;
					num5 += 1;
					goto IL_005c;
				case 5:
					if (_slotIds[num4] != -1)
					{
						num = 1;
						break;
					}
					goto IL_004c;
				case 0:
					if (num5 < 4)
					{
						num = 3;
						break;
					}
					return;
				case 2:
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_009c;
				case 1:
					{
						int[] slotIds = _slotIds;
						int num2 = num3;
						num3 = num2 + (1);
						slotIds[num2] = _slotIds[num4];
						goto IL_004c;
					}
					IL_005c:
					num = 0;
					break;
					IL_004c:
					num = 2;
					break;
					IL_009c:
					num = 7;
					break;
				}
			}
		}

		private void RefreshLayout()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((num2 < 4) ? 1 : 0);
					break;
				default:
					num2 = 0;
					goto IL_004c;
				case 1:
					((Item_TeamSlot)(((TeamBriefViewBase)(this)).Item_TeamSlotList[num2])).SetData((_teamId), (num2), (GloryMemorySlotBriefData)(((TeamBriefView)(this)).GetSlotDataBySlotId((_slotIds[num2]))), ((_slotLocked[num2] ? ((byte)1) : ((byte)0))) != 0);
					num2 += 1;
					goto IL_004c;
				case 0:
					{
						((Item_SmallVisualTeamSlot)(((TeamBriefViewBase)(this)).u_UITempTeamSlot)).SetData((GloryMemorySlotBriefData)(((TeamBriefView)(this)).GetSlotDataBySlotId((_slotIds[ExprUtility.Add((2018297415), (-2018297411))]))), (ExprUtility.Multiply((-1691519837), (0))));
						((TeamBriefView)(this)).RefreshSaveBtnName();
						return;
					}
					IL_004c:
					num = 2;
					break;
				}
			}
		}

		private GloryMemorySlotBriefData GetSlotDataBySlotId(int slotId)
		{
			int num = 0;
			GloryMemoryTeamBriefData gloryMemoryTeamBriefData = default;
			object obj = default;
			GloryMemorySlotBriefData current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					gloryMemoryTeamBriefData = ((GloryMemoryComponent)(((TeamBriefView)(this))._gloryMemoryComponent)).GetTeamBriefDataById((_teamId));
					obj = gloryMemoryTeamBriefData?.SlotList;
					num = 3;
					break;
				default:
					if (slotId != -1)
					{
						num = 2;
						break;
					}
					return null;
				case 3:
					if (obj == null)
					{
						return null;
					}
					num = 1;
					break;
				case 1:
				{
					List<GloryMemorySlotBriefData>.Enumerator enumerator = gloryMemoryTeamBriefData.SlotList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00b0:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_009b;
									}
									num = 1;
									continue;
								case 2:
									return current;
								}
								current = enumerator.Current;
								if (current.SlotId == slotId)
								{
									num = 2;
									continue;
								}
								goto IL_00b0;
								continue;
								end_IL_009b:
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
					return null;
				}
				}
			}
		}

		public int[] GetFinalSlotLayout()
		{
			return (int[])_slotIds.Clone();
		}
	}
}
