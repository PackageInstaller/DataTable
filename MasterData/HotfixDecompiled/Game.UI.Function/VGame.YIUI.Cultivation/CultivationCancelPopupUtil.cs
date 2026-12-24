namespace VGame.YIUI.Cultivation
{
	public static class CultivationCancelPopupUtil
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass8_0
		{
			public bool isAbandonConfirm;

			internal void <CreatePopupData>b__0(object ui)
			{
				int num = 0;
				Item_AbandoningCultivation item_AbandoningCultivation = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						((Item_AbandoningCultivation)(item_AbandoningCultivation)).SetData(((isAbandonConfirm ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					item_AbandoningCultivation = ui as Item_AbandoningCultivation;
					if (item_AbandoningCultivation != null)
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
		private struct <ForfeitInCultivationAsync>d__13 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 5 : 8);
					ETTask<bool> eTTask = default;
					ETTask eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
						{
							CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
							int num3 = ((CultivationComponent)(cultivationComponent)).GetScriptID((((byte)(1))) != 0);
							eTTask = ((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationComponent)(cultivationComponent)).NetworkComp())).RequestCultivateScriptForfeit((num3), (ECultivateScriptForfeitType)(2)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								break;
							}
							goto IL_00bd;
						}
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
						{
							Scene clientScene = YIUIComponent.ClientScene;
							TraceRt.ViewEnter((0x3F1E54FF ^ 542634787));
							ETTask eTTask3 = SystemDomainChangeHelper.GotoLobbyAsync((Scene)(clientScene), (string)(""));
							TraceRt.ViewExit();
							eTTask2 = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 3;
								break;
							}
							goto IL_020e;
						}
						case 7:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_020e;
						case 3:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 6:
							if (((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 1;
								break;
							}
							goto end_IL_0030;
						case 2:
							((ETTask)(eTTask2)).GetResult();
							goto end_IL_0030;
						case 5:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bd;
						default:
							{
								num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 7 : 0);
								break;
							}
							IL_020e:
							num2 = 2;
							break;
							IL_00bd:
							num2 = 6;
							break;
						}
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
		private struct <OnAbandonInCultivationCallback>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Func<ETTask> closeAction;

			public MessageBoxStyle style;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 0 : 8);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_002c;
						case 9:
							eTTask = ((ETTask)(closeAction())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								break;
							}
							goto IL_01a8;
						case 2:
							eTTask = ((ETTask)(CultivationCancelPopupUtil.ForfeitInCultivationAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								break;
							}
							goto IL_011c;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011c;
						case 1:
							if (!CultivationCancelPopupUtil.CanAbandonAsync())
							{
								goto end_IL_002c;
							}
							num2 = 2;
							break;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01a8;
						case 4:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							((ETTask)(eTTask)).GetResult();
							if (style == (MessageBoxStyle)(1))
							{
								num2 = 1;
								break;
							}
							goto end_IL_002c;
						default:
							{
								num2 = ((num == (1)) ? 6 : 9);
								break;
							}
							IL_011c:
							num2 = 3;
							break;
							IL_01a8:
							num2 = 7;
							break;
						}
						continue;
						end_IL_002c:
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
		private struct <OnAbandonOutsideCultivationCallback>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Func<ETTask> closeAction;

			public MessageBoxStyle style;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 4 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							if (!CultivationCancelPopupUtil.CanAbandonAsync())
							{
								goto end_IL_002c;
							}
							num2 = 2;
							continue;
						case 7:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							((ETTask)(eTTask)).GetResult();
							if (style == (MessageBoxStyle)(1))
							{
								num2 = 5;
								continue;
							}
							goto end_IL_002c;
						default:
							num2 = ((num == (1)) ? 8 : 0);
							continue;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 3:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_002c;
						case 9:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_014c;
						case 0:
							eTTask = ((ETTask)(closeAction())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_014c;
						case 2:
							{
								eTTask = ((ETTask)(CultivationEntryUtil.ForfeitOutsideCultivation())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 7;
									continue;
								}
								break;
							}
							IL_014c:
							num2 = 6;
							continue;
						}
						num2 = 3;
						continue;
						end_IL_002c:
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
		private struct <OnProgressPopupCallback>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MessageBoxStyle style;

			public Func<ETTask> closeAction;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = num switch
					{
						3 => 19, 
						2 => 2, 
						4 => 6, 
						0 => 3, 
						1 => 16, 
						_ => 18, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 17:
							num = (<>1__state = 4);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 19:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0154;
						case 13:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(closeAction())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_03ae;
						case 15:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0111;
						case 7:
							((ETTask)(eTTask)).GetResult();
							break;
						case 8:
							eTTask = ((ETTask)(CultivationEntryUtil.ContinueCultivation())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_0342;
						case 16:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03ae;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_024c;
						default:
							num2 = ((style == (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525))) ? 8 : 9);
							continue;
						case 11:
							((ETTask)(eTTask)).GetResult();
							break;
						case 9:
							num2 = ((style != (MessageBoxStyle)2) ? 4 : 12);
							continue;
						case 1:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(CultivationCancelPopupUtil.ShowAbandonConfirmPopupAsync((((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0154;
						case 4:
							eTTask = ((ETTask)(closeAction())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 17;
								continue;
							}
							goto IL_024c;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0342;
						case 12:
							eTTask = ((ETTask)(closeAction())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0111;
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 14:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_03ae:
							num2 = 7;
							continue;
							IL_0154:
							num2 = 11;
							continue;
							IL_024c:
							num2 = 14;
							continue;
							IL_0342:
							num2 = 13;
							continue;
							IL_0111:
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
		private struct <ShowAbandonConfirmPopupAsync>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public bool fromCultivation;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 1 : 6);
					object obj3 = default;
					string text2 = default;
					string text3 = default;
					bool flag = default;
					Func<MessageBoxStyle, Func<ETTask>, ETTask> func = default;
					ETTask eTTask = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 5:
						{
							PopupData popupData = CultivationCancelPopupUtil.CreatePopupData((string)(obj3), (string)(text2), (string)(text3), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0, (Func<MessageBoxStyle, Func<ETTask>, ETTask>)(func));
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PopupPanel, PopupData>((PopupData)(popupData), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_01f1;
						}
						case 4:
							obj = obj2;
							func = OnAbandonOutsideCultivationCallback;
							goto IL_0254;
						case 2:
						{
							string text = Lang.GetText((300126), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							text2 = Lang.GetText((300130), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							text3 = Lang.GetText((ExprUtility.Multiply((-945970005), (-1896139997))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							if (fromCultivation)
							{
								obj2 = text;
								num2 = 7;
							}
							else
							{
								obj2 = text;
								num2 = 4;
							}
							continue;
						}
						default:
							flag = CultivationCancelPopupUtil.CanAbandonAsync();
							if (!flag)
							{
								break;
							}
							num2 = 2;
							continue;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							obj = obj2;
							func = OnAbandonInCultivationCallback;
							goto IL_0254;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f1;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0254:
							obj3 = obj;
							num2 = 5;
							continue;
							IL_01f1:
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
		private struct <ShowProgressPopupAsync>d__6 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							bool flag = CultivationCancelPopupUtil.CanAbandonAsync();
							PopupData popupData = CultivationCancelPopupUtil.CreatePopupData((string)(CultivationCancelPopupUtil.GetCurrentScriptTitle()), (string)(Lang.GetText((300888), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (string)(Lang.GetText((300887), (((byte)(0))) != 0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0, (Func<MessageBoxStyle, Func<ETTask>, ETTask>)(new Func<MessageBoxStyle, Func<ETTask>, ETTask>(OnProgressPopupCallback)));
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PopupPanel, PopupData>((PopupData)(popupData), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_010a;
						}
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010a;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_010a:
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

		private const int GiveupCultivationTitle = 300126;

		private const int GiveupCultivationLeftBtn = 300129;

		private const int GiveupCultivationRightBtn = 300130;

		private const int ContinueCultivationLabel = 300888;

		private const int AbandonCurrentLabel = 300887;

		public static readonly int FirstStoryScriptID = 50001;

		[AsyncStateMachine(typeof(<ShowProgressPopupAsync>d__6))]
		public unsafe static ETTask ShowProgressPopupAsync()
		{
			<ShowProgressPopupAsync>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowAbandonConfirmPopupAsync>d__7))]
		public unsafe static ETTask ShowAbandonConfirmPopupAsync(bool fromCultivation)
		{
			<ShowAbandonConfirmPopupAsync>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.fromCultivation = fromCultivation;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static PopupData CreatePopupData(string title, string okLabel, string cancelLabel, bool isAbandonConfirm, bool canAbandon, Func<MessageBoxStyle, Func<ETTask>, ETTask> callback)
		{
			int num = 0;
			<>c__DisplayClass8_0 obj = default;
			MessageBoxStyle messageBoxStyle = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass8_0();
					obj.isAbandonConfirm = isAbandonConfirm;
					num = (obj.isAbandonConfirm ? 3 : 5);
					break;
				case 3:
					messageBoxStyle = (MessageBoxStyle)6;
					if (canAbandon)
					{
						num = 1;
						break;
					}
					goto IL_0026;
				case 5:
					messageBoxStyle = (MessageBoxStyle)5;
					if (canAbandon)
					{
						num = 2;
						break;
					}
					goto IL_0026;
				case 1:
					messageBoxStyle = (MessageBoxStyle)((int)messageBoxStyle | (1));
					goto IL_0026;
				case 2:
					messageBoxStyle = (MessageBoxStyle)((int)messageBoxStyle | 2);
					goto IL_0026;
				case 4:
					{
						return new PopupData
						{
							Title = title,
							OkLabel = okLabel,
							CancelLabel = cancelLabel,
							Style = messageBoxStyle,
							PopupState = (CommonPopupState)(1),
							ContentPrefabPath = "VGameUI/Common/Prefabs/Cultivation/Item_AbandoningCultivation.prefab",
							UIType = typeof(Item_AbandoningCultivation),
							SetupUIAction = obj.<CreatePopupData>b__0,
							Callback = callback
						};
					}
					IL_0026:
					num = 4;
					break;
				}
			}
		}

		public static bool CanAbandonAsync()
		{
			int num = 5;
			FunctionUnlockComponent functionUnlockComponent = default;
			CultivationComponent cultivationComponent = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(0x23965891 ^ 597055631)))
					{
						goto IL_008c;
					}
					num = 4;
					break;
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					cultivationComponent = ((Entity)(clientScene)).CultivationComp();
					functionUnlockComponent = ((Entity)(clientScene)).FunctionUnlockComp();
					if (CultivationUtil.IsValidScriptState((EnumCultivateScriptState)((int)((CultivationComponent)(cultivationComponent)).GetScriptState())))
					{
						num = 0;
						break;
					}
					goto IL_008c;
				}
				case 4:
					num3 = ((CultivationComponent)(cultivationComponent)).GetScriptID((((byte)(1))) != 0);
					num = ((num3 == FirstStoryScriptID) ? 3 : 1);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(1) != 0;
				case 3:
					{
						int num2 = ((CultivationComponent)(cultivationComponent)).GetCurrentScriptStartCount();
						Log.LogInfo((string)("CanAbandonAsync: startCount = {0} scriptID = {1}"), (num2), (num3));
						return num2 > (1);
					}
					IL_008c:
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnProgressPopupCallback>d__10))]
		private unsafe static ETTask OnProgressPopupCallback(MessageBoxStyle style, Func<ETTask> closeAction)
		{
			<OnProgressPopupCallback>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.style = style;
			obj.closeAction = closeAction;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnAbandonInCultivationCallback>d__11))]
		private unsafe static ETTask OnAbandonInCultivationCallback(MessageBoxStyle style, Func<ETTask> closeAction)
		{
			<OnAbandonInCultivationCallback>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.style = style;
			obj.closeAction = closeAction;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnAbandonOutsideCultivationCallback>d__12))]
		private unsafe static ETTask OnAbandonOutsideCultivationCallback(MessageBoxStyle style, Func<ETTask> closeAction)
		{
			<OnAbandonOutsideCultivationCallback>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.style = style;
			obj.closeAction = closeAction;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ForfeitInCultivationAsync>d__13))]
		private unsafe static ETTask ForfeitInCultivationAsync()
		{
			<ForfeitInCultivationAsync>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static string GetCurrentScriptTitle()
		{
			int num = 1;
			int num2 = default;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.Error((string)(ZString.Format((string)("[CultivationCancel][Popup] 剧本配置不存在 scriptID: {0}"), (num2))));
					return string.Empty;
				case 0:
					return YIUIL10N.GetText((((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Name));
				}
				num2 = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).GetScriptID((((byte)(1))) != 0);
				cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((num2));
				num = ((cCultivationScript != null) ? 0 : 2);
			}
		}
	}
}
