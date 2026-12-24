namespace VGame.Function
{
	public static class TextUtils
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ReConnect>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Action<bool> onConnectCallback;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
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
							goto IL_011a;
						default:
						{
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = SceneUtil.FirstClientScene();
							Evt_ConnectServer evt_ConnectServer = new Evt_ConnectServer(onConnectCallback);
							TraceRt.ViewEnter((190553300));
							ETTask eTTask2 = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_ConnectServer));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_011a;
						}
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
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
		private struct <SensitiveWordFilter>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<string> <>t__builder;

			public string text;

			public bool isRetry;

			private ConnectorComponent <connector>5__2;

			private ZoneSession <zoneSession>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				string text;
				try
				{
					int num2 = num switch
					{
						2 => 11, 
						1 => 18, 
						0 => 10, 
						_ => 22, 
					};
					ETTask<NetworkResult<ZoneAceJudgeTextResp>> eTTask2 = default;
					NetworkResult<ZoneAceJudgeTextResp> networkResult = default;
					ETTask<string> eTTask3 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
						{
							<zoneSession>5__3 = ((Entity)(SceneUtil.FirstClientScene())).GetComponent<ZoneSession>();
							ZoneAceJudgeTextReq zoneAceJudgeTextReq = new ZoneAceJudgeTextReq();
							((ZoneAceJudgeTextReq)(zoneAceJudgeTextReq)).Text = (string)(this.text);
							((ZoneAceJudgeTextReq)(zoneAceJudgeTextReq)).Type = (1);
							eTTask2 = ((ETTask<NetworkResult<ZoneAceJudgeTextResp>>)(((NetworkComponent)(((Entity)(SceneUtil.FirstClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneAceJudgeTextResp>(((uint)(51384336)), (IMsg)(zoneAceJudgeTextReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(new NetworkErrorHandle(SendErrorCallback)), (NetworkReceiveErrorHandle)(new NetworkReceiveErrorHandle(ReceiveErrorCallback))))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneAceJudgeTextResp>>)(eTTask2)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_046c;
						}
						case 15:
							networkResult = ((ETTask<NetworkResult<ZoneAceJudgeTextResp>>)(eTTask2)).GetResult();
							if (!((NetworkResult<ZoneAceJudgeTextResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 1;
								continue;
							}
							goto IL_0256;
						case 11:
							eTTask3 = (ETTask<string>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0161;
						case 4:
							text = null;
							break;
						case 20:
							if (!((ZoneSession)(<zoneSession>5__3)).isLogin)
							{
								num2 = 13;
								continue;
							}
							goto IL_02f7;
						case 18:
							eTTask2 = (ETTask<NetworkResult<ZoneAceJudgeTextResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_046c;
						case 17:
							eTTask3 = ((ETTask<string>)(TextUtils.SensitiveWordFilter((string)(this.text), (((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask<string>)(eTTask3)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0161;
						case 0:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<string>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneAceJudgeTextResp>>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 5:
							text = this.text;
							break;
						case 12:
							num2 = (isRetry ? 16 : 17);
							continue;
						case 8:
						{
							string text2 = ((ETTask<string>)(eTTask3)).GetResult();
							this.text = text2;
							goto IL_0256;
						}
						case 19:
							num2 = ((!string.IsNullOrEmpty(this.text)) ? 9 : 5);
							continue;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<string>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 13:
							((ConnectorComponent)(<connector>5__2)).CloseConnection();
							goto IL_02f7;
						case 16:
							this.text = null;
							goto IL_0256;
						case 21:
							eTTask = ((ETTask)(TextUtils.ReConnect((Action<bool>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_029f;
						case 6:
							num = (<>1__state = 2);
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder<string>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<string>*)((UIntPtr)(&eTTask3)), ref this);
							return;
						case 1:
							num2 = ((!((NetworkResult<ZoneAceJudgeTextResp>*)((nint)(&networkResult)))->IsSuccess) ? 12 : 14);
							continue;
						default:
							<connector>5__2 = ((Entity)(SceneUtil.FirstClientScene())).GetComponent<ConnectorComponent>();
							if (!((ConnectorComponent)(<connector>5__2)).IsConnected())
							{
								num2 = 21;
								continue;
							}
							goto IL_037b;
						case 7:
							((ETTask)(eTTask)).GetResult();
							if (!((ConnectorComponent)(<connector>5__2)).IsConnected())
							{
								num2 = 4;
								continue;
							}
							goto IL_037b;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_029f;
						case 14:
							this.text = ((ZoneAceJudgeTextResp)(((NetworkResult<ZoneAceJudgeTextResp>*)((nint)(&networkResult)))->Data)).FilterText;
							goto IL_0256;
						case 2:
							{
								text = this.text;
								break;
							}
							IL_037b:
							num2 = 19;
							continue;
							IL_02f7:
							num2 = 2;
							continue;
							IL_029f:
							num2 = 7;
							continue;
							IL_0161:
							num2 = 8;
							continue;
							IL_046c:
							num2 = 15;
							continue;
							IL_0256:
							num2 = 20;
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
					<connector>5__2 = null;
					<zoneSession>5__3 = null;
					((ETAsyncTaskMethodBuilder<string>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<connector>5__2 = null;
				<zoneSession>5__3 = null;
				((ETAsyncTaskMethodBuilder<string>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((string)(text));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<string>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[AsyncStateMachine(typeof(<SensitiveWordFilter>d__0))]
		public unsafe static ETTask<string> SensitiveWordFilter(string text, bool isRetry = false)
		{
			<SensitiveWordFilter>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<string>.Create();
			obj.text = text;
			obj.isRetry = isRetry;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<string>*)((nint)(&obj.<>t__builder)))->Start(ref *(TextUtils.<SensitiveWordFilter>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<string>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void SendErrorCallback(NET_ERROR_TYPE errorType)
		{
		}

		[AsyncStateMachine(typeof(<ReConnect>d__2))]
		public unsafe static ETTask ReConnect(Action<bool> onConnectCallback)
		{
			<ReConnect>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.onConnectCallback = onConnectCallback;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(TextUtils.<ReConnect>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void ReceiveErrorCallback(string retMsg, int retCode)
		{
		}

		public static string GetStatusRichText(string text)
		{
			return ZString.Format((string)("<color=#fcff4cff>{0}</color>"), (string)(text));
		}
	}
}
