namespace VGame.YIUI
{
	public class PopupAct : IPresentationAct
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass8_0
		{
			public bool signaled;

			public ETTask tcs;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Execute>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<EActResult> <>t__builder;

			public PopupAct <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PopupAct popupAct = <>4__this;
				EActResult eActResult;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					<>c__DisplayClass8_0 CS$<>8__locals6 = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
						{
							CommonPopupData popupData = popupAct._popupData;
							TraceRt.ViewEnter((0x15069498 ^ 430963943));
							UIHelper.ShowCommonPopup((CommonPopupData)(popupData));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(CS$<>8__locals6.tcs)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_021a;
						}
						case 5:
							CS$<>8__locals6.tcs = ETTask.Create((((byte)(0))) != 0);
							CS$<>8__locals6.signaled = (byte)(0) != 0;
							num2 = ((popupAct._popupData.Callback == null) ? 3 : 8);
							continue;
						case 3:
							popupAct._popupData.Callback = OnPopupClosed;
							goto IL_01a2;
						case 6:
							eActResult = (EActResult)(1);
							break;
						case 8:
						{
							CommonPopupData popupData2 = popupAct._popupData;
							popupData2.Callback = (Action<CommonPopupCallbackData>)Delegate.Combine(popupData2.Callback, new Action<CommonPopupCallbackData>(OnPopupClosed));
							goto IL_01a2;
						}
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_021a;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<EActResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							CS$<>8__locals6 = new <>c__DisplayClass8_0();
							num2 = ((popupAct._popupData == null) ? 6 : 5);
							continue;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								eActResult = (EActResult)(0);
								break;
							}
							IL_021a:
							num2 = 4;
							continue;
							IL_01a2:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<EActResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<EActResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((EActResult)((int)eActResult));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<EActResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly CommonPopupData _popupData;

		public string DebugName => "Popup";

		public int TimeoutMs { get; set; } = 0x5D583F03 ^ 1566102883;

		public PopupAct(CommonPopupData popupData)
		{
			_popupData = popupData;
		}

		[AsyncStateMachine(typeof(<Execute>d__8))]
		public unsafe ETTask<EActResult> Execute(PresentationContext context)
		{
			<Execute>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<EActResult>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<EActResult>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<EActResult>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
