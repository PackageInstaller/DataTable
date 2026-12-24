namespace VGame.YIUI.PVPJoinRoom
{
	[PanelEvent]
	public sealed class PVPJoinRoomPanel : PVPJoinRoomPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnConfirmJoinRoomAsync>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPInviteComponent inviteComp;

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
					int num2 = ((num == 0) ? 5 : 3);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							if (!((PVPInviteComponent)(inviteComp)).RoomErrorShown)
							{
								num2 = 0;
								continue;
							}
							break;
						case 5:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0090;
						default:
							eTTask = ((ETTask<bool>)(((PVPInviteComponent)(inviteComp)).JoinRoom((code)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0090;
						case 1:
							if (!((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 2;
								continue;
							}
							break;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								string text = Lang.GetText((0x6888F040 ^ 1754033223), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								int num3 = 0;
								int num4 = 0;
								TraceRt.ViewEnter((323065555));
								UIHelper.ShowTips((string)(text), (TipsMode)(num3), (num4));
								TraceRt.ViewExit();
								break;
							}
							IL_0090:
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
		private struct <OnOpen>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PVPJoinRoomPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PVPJoinRoomPanel pVPJoinRoomPanel = <>4__this;
				bool flag;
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
							goto IL_00a8;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00a8;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((Item_NumericKeypad)(((PVPJoinRoomPanelBase)(pVPJoinRoomPanel)).u_UIItem_NumericKeypad)).ClearInput();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00a8:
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

		protected override void Initialize()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((PVPJoinRoomPanelBase)(this)).u_UIItem_NumericKeypad.OnConfirm = OnConfirmJoinRoom;
					((PVPJoinRoomPanelBase)(this)).u_UIItem_NumericKeypad.OnClose = OnClickClose;
					return;
				}
				if (((PVPJoinRoomPanelBase)(this)).u_UIItem_NumericKeypad != null)
				{
					num = 0;
					continue;
				}
				return;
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
		}

		protected override void OnDestroy()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((PVPJoinRoomPanelBase)(this)).u_UIItem_NumericKeypad.OnConfirm = null;
					((PVPJoinRoomPanelBase)(this)).u_UIItem_NumericKeypad.OnClose = null;
					return;
				}
				if (((PVPJoinRoomPanelBase)(this)).u_UIItem_NumericKeypad != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__5))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnConfirmJoinRoom(string inviteCode)
		{
			int num = 3;
			PVPArenaComponent pVPArenaComponent2 = default;
			PVPInviteComponent pVPInviteComponent = default;
			object obj2 = default;
			int result = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
				{
					Log.Error((string)("[PVPJoinRoom] PVPInviteComponent 未就绪"));
					string text2 = Lang.GetText((ExprUtility.Xor((1753804864), (1754033223))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					int num4 = ExprUtility.Multiply((-1691519837), (0));
					int num5 = 0;
					TraceRt.ViewEnter((67737892));
					UIHelper.ShowTips((string)(text2), (TipsMode)(num4), (num5));
					TraceRt.ViewExit();
					return;
				}
				case 9:
				{
					string text = Lang.GetText((302086), (((byte)(0))) != 0);
					int num2 = 0;
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((269295935));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				default:
					if (!string.IsNullOrEmpty(inviteCode))
					{
						num = 2;
						break;
					}
					goto IL_01e3;
				case 4:
				{
					PVPArenaComponent pVPArenaComponent = ((Entity)(YIUIComponent.ClientScene)).PVPArenaComp();
					if (pVPArenaComponent == null)
					{
						pVPArenaComponent2 = pVPArenaComponent;
						num = 0;
					}
					else
					{
						pVPArenaComponent2 = pVPArenaComponent;
						num = 8;
					}
					break;
				}
				case 8:
					obj = ((PVPArenaComponent)(pVPArenaComponent2)).InviteComp();
					goto IL_0206;
				case 1:
					pVPInviteComponent = (PVPInviteComponent)obj2;
					num = ((pVPInviteComponent != null) ? 10 : 5);
					break;
				case 6:
					if (int.TryParse(inviteCode, out result))
					{
						num = 7;
						break;
					}
					goto IL_01e3;
				case 7:
					if (result <= 0)
					{
						goto IL_01e3;
					}
					num = 4;
					break;
				case 0:
					obj = null;
					goto IL_0206;
				case 2:
					if (inviteCode.Length == 6)
					{
						num = 6;
						break;
					}
					goto IL_01e3;
				case 10:
					{
						((ETTask)(((PVPJoinRoomPanel)(this)).OnConfirmJoinRoomAsync((PVPInviteComponent)(pVPInviteComponent), (result)))).Coroutine();
						return;
					}
					IL_01e3:
					num = 9;
					break;
					IL_0206:
					obj2 = obj;
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnConfirmJoinRoomAsync>d__7))]
		private unsafe ETTask OnConfirmJoinRoomAsync(PVPInviteComponent inviteComp, int code)
		{
			<OnConfirmJoinRoomAsync>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.inviteComp = inviteComp;
			obj.code = code;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnClickClose()
		{
			((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
		}
	}
}
