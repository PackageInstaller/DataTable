namespace VGame.Function.Network
{
	[FriendOf(typeof(NetworkComponent))]
	[FriendOf(typeof(NetworkComponent))]
	public static class NetworkComponentSystem
	{
		[EntitySystem]
		public class VGame_Model_Network_NetworkComponent_AwakeSystem : AwakeSystem<NetworkComponent>
		{
			protected override void Awake(NetworkComponent self)
			{
				NetworkComponentSystem.Awake((NetworkComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Model_Network_NetworkComponent_StartSystem : StartSystem<NetworkComponent>
		{
			protected override void Start(NetworkComponent self)
			{
				NetworkComponentSystem.Start((NetworkComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Model_Network_NetworkComponent_DestroySystem : DestroySystem<NetworkComponent>
		{
			protected override void Destroy(NetworkComponent self)
			{
				NetworkComponentSystem.Destroy((NetworkComponent)(self));
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Action<ConnectorState, ConnectorResult> <>9__33_2;

			internal void <SetupConnectionCallbacks>b__33_2(ConnectorState state, ConnectorResult result)
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 2:
						LoadingTipStack.Show((string)("网络连接中…"));
						return;
					case 0:
						LoadingTipStack.Hide();
						return;
					case 1:
					{
						int extend = result.Extend;
						LoadingTipStack.Show((string)(ZString.Concat((string)("排队中… 当前位置:"), (extend))));
						return;
					}
					}
					switch (ExprUtility.Subtract(((int)state), (ExprUtility.Xor((-2097817526), (-2097817525)))))
					{
					case 1:
						num = 0;
						break;
					default:
						return;
					case 2:
						num = 1;
						break;
					case 0:
						num = 2;
						break;
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass12_0<T> where T : class, IMsg
		{
			public NetworkErrorHandle sendErrorCallback;
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass12_1<T> where T : class, IMsg
		{
			public NET_ERROR_TYPE deferredError;

			public <>c__DisplayClass12_0<T> CS$<>8__locals1;

			internal void <SendAsync>b__0(NET_ERROR_TYPE errorType)
			{
				if (errorType == (NET_ERROR_TYPE)ExprUtility.Add((2018297415), (-2018297411)) || errorType == (NET_ERROR_TYPE)2)
				{
					deferredError = errorType;
				}
				else
				{
					CS$<>8__locals1.sendErrorCallback(errorType);
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass17_0
		{
			public NetworkComponent self;

			internal void <ShowTimeoutPopup>b__0(MessageBoxCallbackData data)
			{
				int num = 2;
				NetworkComponent networkComponent3 = default;
				NetworkComponent networkComponent = default;
				int num2 = default;
				while (true)
				{
					NetworkComponent networkComponent2;
					int num3;
					switch (num)
					{
					case 0:
						networkComponent2 = networkComponent3;
						num3 = 1;
						goto IL_006f;
					case 1:
						networkComponent2 = networkComponent3;
						num3 = 0;
						goto IL_006f;
					case 3:
						{
							NetworkComponentSystem.ResolveTimeoutPopup((NetworkComponent)(networkComponent), (NetTimeoutPopupResult)(num2));
							return;
						}
						IL_006f:
						num2 = num3;
						networkComponent = networkComponent2;
						num = 3;
						continue;
					}
					NetworkComponent networkComponent4 = self;
					if (data.style != (MessageBoxStyle)(1))
					{
						networkComponent3 = networkComponent4;
						num = 0;
					}
					else
					{
						networkComponent3 = networkComponent4;
						num = 1;
					}
				}
			}

			internal void <ShowTimeoutPopup>b__1()
			{
				NetworkComponentSystem.ResolveTimeoutPopup((NetworkComponent)(self), (NetTimeoutPopupResult)(2));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass25_0
		{
			public NetworkComponent self;

			public bool isTicketExpired;

			internal void <OnZoneDisconnect>b__0(MessageBoxCallbackData _)
			{
				NetworkComponentSystem.OnDisconnectPopupConfirm((NetworkComponent)(self), ((isTicketExpired ? ((byte)1) : ((byte)0))) != 0);
			}

			internal void <OnZoneDisconnect>b__1()
			{
				NetworkComponentSystem.OnDisconnectPopupConfirm((NetworkComponent)(self), ((isTicketExpired ? ((byte)1) : ((byte)0))) != 0);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass33_0
		{
			public NetworkComponent self;

			public GCloudConnection conn;

			internal void <SetupConnectionCallbacks>b__0(IConnector connector)
			{
				int num = 4;
				MSDKLoginRet accountInfo = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						LoginSDKModule.RefreshWeGameAccountInfo();
						accountInfo = NetworkComponent.AccountInfo;
						if (accountInfo != null)
						{
							num = 3;
							break;
						}
						goto IL_0142;
					case 5:
						((IConnector)(connector)).SetAuthInfo((AuthType)(4096), (((MSDKLoginRet)(accountInfo)).ChannelId), (string)("28310"), (string)(((MSDKLoginRet)(accountInfo)).OpenId), (string)(((MSDKLoginRet)(accountInfo)).Token), (string)(""));
						return;
					case 1:
					{
						ChannelType platform = NetTransportComponent.EPConfig.Platform;
						((IConnector)(connector)).SetAuthInfo((AuthType)(ExprUtility.Multiply((-1691519837), (0))), ((int)platform), (string)("28310"), (string)(NetTransportComponent.EPConfig.EditorOpenID), (string)(""), (string)(""));
						return;
					}
					default:
						((IConnector)(connector)).SetSyncInfo(((uint)((NetworkComponent)(self)).GetCurrentZoneId()), (new byte[ExprUtility.Multiply((-1691519837), (0))]), (0));
						num = ((Define.directLogin || Define.autoTestDirectLogin) ? 1 : 0);
						break;
					case 3:
						if (((MSDKLoginRet)(accountInfo)).Token != null)
						{
							num = 5;
							break;
						}
						goto IL_0142;
					case 2:
						{
							UnityEngine.Debug.LogError(("[Login] ApolloConnection create failed! account or token is null!"));
							return;
						}
						IL_0142:
						num = 2;
						break;
					}
				}
			}

			internal void <SetupConnectionCallbacks>b__1()
			{
				int num = 0;
				MSDKLoginRet accountInfo = default;
				string text = default;
				object obj = default;
				object obj2 = default;
				object obj3 = default;
				object obj4 = default;
				object obj5 = default;
				object obj6 = default;
				object obj7 = default;
				while (true)
				{
					object obj8;
					object obj9;
					object obj10;
					string text4;
					switch (num)
					{
					case 2:
					{
						PlayerComponent playerComponent = ((Entity)(((Entity)(conn)).ClientScene())).GetComponent<PlayerComponent>();
						((PlayerComponent)(playerComponent)).OpenID = (string)(((MSDKLoginRet)(accountInfo)).OpenId);
						text = DictionaryUtils.GetStringByKey((Dictionary<string, object>)(Json.Deserialize((string)(((MSDKLoginRet)(accountInfo)).ChannelInfo)) as Dictionary<string, object>), (string)("pay_token"), (string)(""));
						((PlayerComponent)(playerComponent)).QQPayToken = (string)(text);
						((EventDispatcherComponent)(((Entity)(conn)).RootDispatcher())).FireEvent((default));
						string text2 = ((MSDKLoginRet)(accountInfo)).OpenId;
						string text3 = ((MSDKLoginRet)(accountInfo)).Pf;
						if (string.IsNullOrEmpty(text))
						{
							obj = text3;
							obj2 = text2;
							obj3 = "[Login] ApolloConnection, Account: OpenId = {0}, pf = {1}, QQPay = {2}";
							num = 1;
						}
						else
						{
							obj = text3;
							obj2 = text2;
							obj3 = "[Login] ApolloConnection, Account: OpenId = {0}, pf = {1}, QQPay = {2}";
							num = 3;
						}
						break;
					}
					case 1:
						obj8 = obj3;
						obj9 = obj2;
						obj10 = obj;
						text4 = "NotExisted";
						goto IL_014e;
					case 3:
						obj8 = obj3;
						obj9 = obj2;
						obj10 = obj;
						text4 = text;
						goto IL_014e;
					case 4:
						Log.Info((string)(ZString.Format((string)(obj4), (string)(obj5), (string)(obj6), (string)(obj7))));
						return;
					default:
						{
							accountInfo = NetworkComponent.AccountInfo;
							if (accountInfo != null)
							{
								num = 2;
								break;
							}
							return;
						}
						IL_014e:
						obj7 = text4;
						obj6 = obj10;
						obj5 = obj9;
						obj4 = obj8;
						num = 4;
						break;
					}
				}
			}

			internal uint <SetupConnectionCallbacks>b__3()
			{
				return ((NetworkComponent)(self)).SceneServerSerialOffset;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SendAsync>d__12<T> : IAsyncStateMachine where T : class, IMsg
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<NetworkResult<T>> <>t__builder;

			public uint cmdId;

			public NetworkErrorHandle sendErrorHandle;

			public NetworkComponent self;

			public NetworkReceiveErrorHandle receiveErrorHandle;

			public int connID;

			private <>c__DisplayClass12_0<T> <>8__1;

			private <>c__DisplayClass12_1<T> <>8__2;

			public IMsg message;

			public bool displayTip;

			public double timeout;

			private bool <silentError>5__2;

			private NetworkReceiveErrorHandle <receiveErrorCallback>5__3;

			private int <retryCount>5__4;

			private bool <canWaitRecovery>5__5;

			private ETCancellationToken <cancellationToken>5__6;

			private NetworkResult<T> <rsp>5__7;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				NetworkResult<T> result;
				try
				{
					ETTask<NetworkResult<T>> awaiter3;
					ETTask<NetTimeoutPopupResult> awaiter2;
					ETTask<bool> awaiter;
					NetworkErrorHandle errorCallback;
					NetworkResult<T> result2;
					switch (num)
					{
					default:
					{
						<>8__1 = new <>c__DisplayClass12_0<T>();
						string name = typeof(T).Name;
						Log.Info((string)(ZString.Format((string)("[Network] Send request: {0}, cmd: {1}"), (string)(name), (cmdId))));
						<silentError>5__2 = NetworkComponentSystem.IsSilentErrorCmd((cmdId));
						<>8__1.sendErrorCallback = sendErrorHandle ?? (<silentError>5__2 ? new NetworkErrorHandle(self.SilentSendErrorHandler) : new NetworkErrorHandle(self.DefaultSendErrorHandler));
						<receiveErrorCallback>5__3 = receiveErrorHandle ?? (<silentError>5__2 ? new NetworkReceiveErrorHandle(self.SilentReceiveErrorHandler) : new NetworkReceiveErrorHandle(self.DefaultReceiveErrorHandler));
						<retryCount>5__4 = 0;
						<canWaitRecovery>5__5 = NetworkComponentSystem.CanWaitRecovery((NetworkComponent)(self), (cmdId), (connID));
						goto IL_011e;
					}
					case 0:
						awaiter = (ETTask<bool>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_01fc;
					case 1:
						awaiter3 = (ETTask<NetworkResult<T>>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0338;
					case 2:
						awaiter2 = (ETTask<NetTimeoutPopupResult>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_0483;
					case 3:
						{
							awaiter = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_056c;
						}
						IL_0483:
						if (((ETTask<NetTimeoutPopupResult>)(awaiter2)).GetResult() == NetTimeoutPopupResult.Retry)
						{
							<retryCount>5__4 = 0;
							<>8__2 = null;
							<cancellationToken>5__6 = null;
							<rsp>5__7 = default;
							goto IL_011e;
						}
						result = new NetworkResult<T>(null, 3);
						goto end_IL_0007;
						IL_011e:
						<>8__2 = new <>c__DisplayClass12_1<T>();
						<>8__2.CS$<>8__locals1 = <>8__1;
						if (<canWaitRecovery>5__5 && ((ZoneSession)(self.zoneSession)).IsRecovering())
						{
							Log.Info((string)(ZString.Format((string)("[Network] 断线恢复中，协议等待恢复后发送, cmd: {0}"), (cmdId))));
							awaiter = ((ETTask<bool>)(((ZoneSession)(self.zoneSession)).WaitRecoveryAsync())).GetAwaiter();
							if (!((ETTask<bool>)(awaiter)).IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_01fc;
						}
						goto IL_0253;
						IL_0253:
						<>8__2.deferredError = (NET_ERROR_TYPE)(0);
						errorCallback = <>8__2.CS$<>8__locals1.sendErrorCallback;
						if (<canWaitRecovery>5__5)
						{
							errorCallback = (NET_ERROR_TYPE errorType) =>
							{
								if (errorType == (NET_ERROR_TYPE)ExprUtility.Add((2018297415), (-2018297411)) || errorType == (NET_ERROR_TYPE)2)
								{
									<>8__2.deferredError = errorType;
								}
								else
								{
									<>8__2.CS$<>8__locals1.sendErrorCallback(errorType);
								}
							};
						}
						<cancellationToken>5__6 = new ETCancellationToken();
						awaiter3 = self.transportComponent.SendAsync<T>(cmdId, message, displayTip, errorCallback, timeout, connID).NewContext(<cancellationToken>5__6).GetAwaiter();
						if (!awaiter3.IsCompleted)
						{
							num = (<>1__state = 1);
							<>u__1 = awaiter3;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
							return;
						}
						goto IL_0338;
						IL_056c:
						if (((ETTask<bool>)(awaiter)).GetResult())
						{
							Log.Info((string)(ZString.Format((string)("[Network] 断线恢复成功，重发协议, cmd: {0}"), (cmdId))));
							goto IL_011e;
						}
						<>8__2.CS$<>8__locals1.sendErrorCallback((<>8__2.deferredError != NET_ERROR_TYPE.SUCCESS) ? <>8__2.deferredError : ((NET_ERROR_TYPE)<rsp>5__7.ErrorCode));
						result = <rsp>5__7;
						goto end_IL_0007;
						IL_0338:
						result2 = awaiter3.GetResult();
						<rsp>5__7 = result2;
						if (((ETCancellationToken)(<cancellationToken>5__6)).IsCancel())
						{
							if (!((NetworkComponent)(self)).NeedRetryMsg((cmdId), (connID)))
							{
								break;
							}
							if (<retryCount>5__4 < 3)
							{
								int num2 = <retryCount>5__4;
								<retryCount>5__4 = num2 + (1);
							}
							else
							{
								if (((displayTip ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) | <silentError>5__2)
								{
									break;
								}
								if (!<canWaitRecovery>5__5 || !((ZoneSession)(self.zoneSession)).IsRecovering())
								{
									awaiter2 = ((ETTask<NetTimeoutPopupResult>)(NetworkComponentSystem.WaitTimeoutPopupAsync((NetworkComponent)(self), (cmdId)))).GetAwaiter();
									if (!((ETTask<NetTimeoutPopupResult>)(awaiter2)).IsCompleted)
									{
										num = (<>1__state = 2);
										<>u__1 = awaiter2;
										<>t__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
										return;
									}
									goto IL_0483;
								}
								<retryCount>5__4 = 0;
							}
							goto IL_011e;
						}
						if (<canWaitRecovery>5__5 && (<rsp>5__7.ErrorCode == 4 || <rsp>5__7.ErrorCode == 2))
						{
							awaiter = ((ETTask<bool>)(NetworkComponentSystem.WaitRecoveryAfterDisconnectAsync((NetworkComponent)(self)))).GetAwaiter();
							if (!((ETTask<bool>)(awaiter)).IsCompleted)
							{
								num = (<>1__state = 3);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_056c;
						}
						if (!<rsp>5__7.IsCompleteSuccess && <rsp>5__7.Data is IResp resp)
						{
							<receiveErrorCallback>5__3(((RetInfo)(((IResp)(resp)).RetInfo)).RetMsg, ((RetInfo)(((IResp)(resp)).RetInfo)).RetCode);
						}
						result = <rsp>5__7;
						goto end_IL_0007;
						IL_01fc:
						if (((ETTask<bool>)(awaiter)).GetResult())
						{
							goto IL_0253;
						}
						<>8__2.CS$<>8__locals1.sendErrorCallback((NET_ERROR_TYPE)(4));
						result = new NetworkResult<T>(null, ExprUtility.Add((2018297415), (-2018297411)));
						goto end_IL_0007;
					}
					<>8__1.sendErrorCallback((NET_ERROR_TYPE)3);
					result = new NetworkResult<T>(null, 3);
					end_IL_0007:;
				}
				catch (Exception exception)
				{
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>8__1 = null;
					<receiveErrorCallback>5__3 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>8__1 = null;
				<receiveErrorCallback>5__3 = null;
				<>t__builder.SetResult(result);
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
		private struct <WaitRecoveryAfterDisconnectAsync>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public NetworkComponent self;

			private ZoneSession <zoneSession>5__2;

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
					int num2 = ((num != 0) ? 14 : 10);
					ETTask eTTask2 = default;
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 9:
							if (!((ZoneSession)(<zoneSession>5__2)).IsRecovering())
							{
								num2 = 11;
								continue;
							}
							goto IL_00fe;
						case 10:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0316;
						case 15:
							if (!((Entity)(<zoneSession>5__2)).IsDisposed)
							{
								num2 = 0;
								continue;
							}
							goto IL_00f2;
						case 12:
							if (!((Entity)(self)).IsDisposed)
							{
								num2 = 15;
								continue;
							}
							goto IL_00f2;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 2);
							continue;
						case 13:
							flag = (byte)(0) != 0;
							break;
						case 5:
							eTTask = ((ETTask<bool>)(((ZoneSession)(<zoneSession>5__2)).WaitRecoveryAsync())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_010a;
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010a;
						case 6:
							((ETTask)(eTTask2)).GetResult();
							goto IL_00fe;
						case 1:
							<zoneSession>5__2 = self.zoneSession;
							num2 = ((<zoneSession>5__2 == null) ? 13 : 9);
							continue;
						case 0:
							if (((ZoneSession)(<zoneSession>5__2)).IsRecovering())
							{
								num2 = 5;
								continue;
							}
							goto IL_00f2;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 11:
							eTTask2 = ((ETTask)(((TimerComponent)(Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0316;
						case 3:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_00fe:
							num2 = 12;
							continue;
							IL_00f2:
							num2 = 8;
							continue;
							IL_010a:
							num2 = 4;
							continue;
							IL_0316:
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
					<zoneSession>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<zoneSession>5__2 = null;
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
		private struct <WaitTimeoutPopupAsync>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<NetTimeoutPopupResult> <>t__builder;

			public NetworkComponent self;

			public uint cmdId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NetTimeoutPopupResult netTimeoutPopupResult;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask<NetTimeoutPopupResult> eTTask = default;
					ETTask<NetTimeoutPopupResult> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							NetworkComponentSystem.ShowTimeoutPopup((NetworkComponent)(self), (cmdId));
							goto IL_0159;
						case 3:
							eTTask = (ETTask<NetTimeoutPopupResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016d;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<NetTimeoutPopupResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetTimeoutPopupResult>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask2 = ETTask<NetTimeoutPopupResult>.Create((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							self.timeoutPopupWaiters.Add(eTTask2);
							if (!self.timeoutPopupShowing)
							{
								num2 = 0;
								continue;
							}
							goto IL_0159;
						case 4:
							eTTask = ((ETTask<NetTimeoutPopupResult>)(eTTask2)).GetAwaiter();
							if (!((ETTask<NetTimeoutPopupResult>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_016d;
						case 5:
							{
								netTimeoutPopupResult = ((ETTask<NetTimeoutPopupResult>)(eTTask)).GetResult();
								break;
							}
							IL_0159:
							num2 = 4;
							continue;
							IL_016d:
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
					((ETAsyncTaskMethodBuilder<NetTimeoutPopupResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<NetTimeoutPopupResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((NetTimeoutPopupResult)((int)netTimeoutPopupResult));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<NetTimeoutPopupResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static readonly HashSet<uint> SilentErrorCmdIds;

		[EntitySystem]
		private static void Awake(this NetworkComponent self)
		{
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterEvent<Evt_FixedUpdate>((System.Action)(new System.Action(self.FixUpdate)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterEvent((Action<Evt_OnZoneDisconnect>)(new Action<Evt_OnZoneDisconnect>(self.OnZoneDisconnect)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterEvent((Action<Evt_GCloudAuthorizationResult>)(new Action<Evt_GCloudAuthorizationResult>(self.OnGCloudAuthorizationResult)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterEvent((Action<Evt_GCloudConnectTimeout>)(new Action<Evt_GCloudConnectTimeout>(self.OnGCloudConnectTimeout)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		[EntitySystem]
		private static void Start(this NetworkComponent self)
		{
			self.transportComponent = ((Entity)(((Entity)(self)).Root())).GetComponent<NetTransportComponent>();
			self.zoneSession = ((Entity)(((Entity)(self)).Root())).GetComponent<ZoneSession>();
			NetworkComponentSystem.BindingProto((NetworkComponent)(self));
			MessageRouter messageRouter = ((NetTransportComponent)(self.transportComponent)).GetRouter();
			((MessageRouter)(messageRouter)).IsPopNetError = (Func<bool>)((Func<bool>)(() => self.isPopNetError));
			((MessageRouter)(messageRouter)).IsReconnecting = (Func<bool>)((Func<bool>)(() =>
			{
				int num = 2;
				ZoneSession zoneSession = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					default:
					{
						ZoneSession zoneSession2 = self.zoneSession;
						if (zoneSession2 == null)
						{
							zoneSession = zoneSession2;
							num = 0;
						}
						else
						{
							zoneSession = zoneSession2;
							num = 1;
						}
						break;
					}
					case 1:
						return ((ZoneSession)(zoneSession)).IsConnectReconnecting();
					}
				}
			}));
			((MessageRouter)(messageRouter)).ShowRequestLoading = (Action<int>)((Action<int>)((int code) =>
			{
				EventSystem eventSystem = Singleton<EventSystem>.Instance;
				Scene scene = ((Entity)(self)).ClientScene();
				Evt_ShowMiniLoading evt_ShowMiniLoading = new Evt_ShowMiniLoading
				{
					Code = code,
					ShowMask = ((byte)(1) != 0),
					Content = "网络连接中...",
					ShowLoad = ((byte)(1) != 0)
				};
				TraceRt.ViewEnter((115369032));
				((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowMiniLoading));
				TraceRt.ViewExit();
			}));
			((MessageRouter)(messageRouter)).HideRequestLoading = (Action<int>)((Action<int>)((int code) =>
			{
				EventSystem eventSystem = Singleton<EventSystem>.Instance;
				Scene scene = ((Entity)(self)).ClientScene();
				Evt_HideMiniLoading evt_HideMiniLoading = new Evt_HideMiniLoading
				{
					Code = code
				};
				TraceRt.ViewEnter((11171504));
				((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_HideMiniLoading));
				TraceRt.ViewExit();
			}));
			NetTransportComponent.RegisterLoginCmd(((uint)(51384321)));
		}

		[EntitySystem]
		private static void Destroy(this NetworkComponent self)
		{
			int num = 5;
			MessageRouter messageRouter = default;
			object obj = default;
			NetTransportComponent netTransportComponent = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					messageRouter = (MessageRouter)obj;
					if (messageRouter != null)
					{
						num = 1;
						continue;
					}
					goto IL_0026;
				case 4:
					obj2 = ((NetTransportComponent)(netTransportComponent)).GetRouter();
					goto IL_014f;
				case 1:
					((MessageRouter)(messageRouter)).IsPopNetError = (Func<bool>)(null);
					((MessageRouter)(messageRouter)).IsReconnecting = (Func<bool>)(null);
					((MessageRouter)(messageRouter)).ShowRequestLoading = (Action<int>)(null);
					((MessageRouter)(messageRouter)).HideRequestLoading = (Action<int>)(null);
					goto IL_0026;
				case 2:
					obj2 = null;
					goto IL_014f;
				case 3:
					{
						self.transportComponent = ((Entity)(((Entity)(self)).Root())).GetComponent<NetTransportComponent>();
						self.zoneSession = ((Entity)(((Entity)(self)).Root())).GetComponent<ZoneSession>();
						NetworkComponentSystem.BindingProto((NetworkComponent)(self));
						return;
					}
					IL_0026:
					num = 3;
					continue;
					IL_014f:
					obj = obj2;
					num = 0;
					continue;
				}
				((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterEvent<Evt_FixedUpdate>((System.Action)(new System.Action(self.FixUpdate)));
				((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterEvent((Action<Evt_OnZoneDisconnect>)(new Action<Evt_OnZoneDisconnect>(self.OnZoneDisconnect)));
				((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterEvent((Action<Evt_GCloudAuthorizationResult>)(new Action<Evt_GCloudAuthorizationResult>(self.OnGCloudAuthorizationResult)));
				((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterEvent((Action<Evt_GCloudConnectTimeout>)(new Action<Evt_GCloudConnectTimeout>(self.OnGCloudConnectTimeout)));
				NetworkComponentSystem.CompleteTimeoutPopupWaiters((NetworkComponent)(self), (NetTimeoutPopupResult)(2));
				NetTransportComponent transportComponent = self.transportComponent;
				if (transportComponent == null)
				{
					netTransportComponent = transportComponent;
					num = 2;
				}
				else
				{
					netTransportComponent = transportComponent;
					num = 4;
				}
			}
		}

		private static void OnGCloudAuthorizationResult(this NetworkComponent self, Evt_GCloudAuthorizationResult evt)
		{
			VGameReport.Report((string)("Game_MSDK_Authorized"), (string)("result"), (string)(evt.Code.ToString()));
		}

		private static void OnGCloudConnectTimeout(this NetworkComponent self, Evt_GCloudConnectTimeout evt)
		{
			VGameReport.reportConnectTimeOut((string)(evt.Url));
		}

		public static void SetZoneId(this NetworkComponent self, int zoneId)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.transportComponent != null)
					{
						break;
					}
					return;
				case 1:
					((NetTransportComponent)(self.transportComponent)).ZoneId = (zoneId);
					return;
				}
				num = 1;
			}
		}

		public static int GetCurrentZoneId(this NetworkComponent self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.transportComponent != null)
					{
						break;
					}
					return -1;
				case 1:
					return ((NetTransportComponent)(self.transportComponent)).ZoneId;
				}
				num = 1;
			}
		}

		public static void RegisterCmdType(this NetworkComponent self, uint cmdId, System.Type type)
		{
			((NetTransportComponent)(self.transportComponent)).RegisterCmdType((cmdId), (System.Type)(type));
		}

		public static void RemoveCmdType(this NetworkComponent self, uint cmdId)
		{
			((NetTransportComponent)(self.transportComponent)).RemoveCmdType((cmdId));
		}

		public static System.Type GetCmdType(this NetworkComponent self, uint cmdId)
		{
			return ((NetTransportComponent)(self.transportComponent)).GetCmdType((cmdId));
		}

		private static bool IsSilentErrorCmd(uint cmdId)
		{
			return ((HashSet<uint>)(SilentErrorCmdIds)).Contains((cmdId));
		}

		[AsyncStateMachine(typeof(<SendAsync>d__12<>))]
		public static ETTask<NetworkResult<T>> SendAsync<T>(this NetworkComponent self, uint cmdId, IMsg message, bool displayTip = true, double timeout = 10.0, int connID = -1, NetworkErrorHandle sendErrorHandle = null, NetworkReceiveErrorHandle receiveErrorHandle = null) where T : class, IMsg
		{
			<SendAsync>d__12<T> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<NetworkResult<T>>.Create();
			stateMachine.self = self;
			stateMachine.cmdId = cmdId;
			stateMachine.message = message;
			stateMachine.displayTip = displayTip;
			stateMachine.timeout = timeout;
			stateMachine.connID = connID;
			stateMachine.sendErrorHandle = sendErrorHandle;
			stateMachine.receiveErrorHandle = receiveErrorHandle;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		private static bool CanWaitRecovery(this NetworkComponent self, uint cmdId, int connID)
		{
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 1:
					if (connID != -1)
					{
						num = 0;
						break;
					}
					goto IL_006e;
				default:
					num = ((self.zoneSession != null) ? 1 : 6);
					break;
				case 0:
					if (connID != 2)
					{
						num = 5;
						break;
					}
					goto IL_006e;
				case 2:
					num = ((cmdId != (uint)(51384321)) ? 3 : 4);
					break;
				case 3:
					return ((cmdId == (uint)(51384322)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 5:
					return (byte)(0) != 0;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_006e:
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<WaitRecoveryAfterDisconnectAsync>d__14))]
		private unsafe static ETTask<bool> WaitRecoveryAfterDisconnectAsync(this NetworkComponent self)
		{
			<WaitRecoveryAfterDisconnectAsync>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(NetworkComponentSystem.<WaitRecoveryAfterDisconnectAsync>d__14*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void HandleApplicationPause(this NetworkComponent self, bool pause)
		{
			int num = 1;
			float pauseStartTime = default;
			ZoneSession zoneSession3 = default;
			ZoneSession zoneSession = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return;
				case 8:
					if (!self.isAppPaused)
					{
						return;
					}
					num = 6;
					break;
				default:
					pauseStartTime = Time.realtimeSinceStartup;
					num = (pause ? 5 : 8);
					break;
				case 4:
					((ZoneSession)(zoneSession3)).OnApplicationPause();
					return;
				case 7:
				{
					self.isAppPaused = (byte)(1) != 0;
					self.pauseStartTime = pauseStartTime;
					Log.Info((string)("[Network] 应用切到后台"));
					ZoneSession zoneSession4 = self.zoneSession;
					if (zoneSession4 == null)
					{
						zoneSession3 = zoneSession4;
						num = 2;
					}
					else
					{
						zoneSession3 = zoneSession4;
						num = 4;
					}
					break;
				}
				case 5:
					if (!self.isAppPaused)
					{
						num = 7;
						break;
					}
					return;
				case 6:
				{
					self.isAppPaused = (byte)(0) != 0;
					ZoneSession zoneSession2 = self.zoneSession;
					if (zoneSession2 == null)
					{
						zoneSession = zoneSession2;
						num = 3;
					}
					else
					{
						zoneSession = zoneSession2;
						num = 0;
					}
					break;
				}
				case 2:
					return;
				case 0:
					((ZoneSession)(zoneSession)).OnApplicationResume();
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<WaitTimeoutPopupAsync>d__16))]
		private unsafe static ETTask<NetTimeoutPopupResult> WaitTimeoutPopupAsync(this NetworkComponent self, uint cmdId)
		{
			<WaitTimeoutPopupAsync>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<NetTimeoutPopupResult>.Create();
			obj.self = self;
			obj.cmdId = cmdId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<NetTimeoutPopupResult>*)((nint)(&obj.<>t__builder)))->Start(ref *(NetworkComponentSystem.<WaitTimeoutPopupAsync>d__16*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<NetTimeoutPopupResult>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void ShowTimeoutPopup(this NetworkComponent self, uint cmdId)
		{
			int num = 7;
			<>c__DisplayClass17_0 obj3 = default;
			NetTransportComponent netTransportComponent = default;
			MessageRouter messageRouter2 = default;
			object obj2 = default;
			while (true)
			{
				string text;
				switch (num)
				{
				default:
				{
					obj3 = new <>c__DisplayClass17_0();
					obj3.self = self;
					obj3.self.timeoutPopupShowing = (byte)(1) != 0;
					obj3.self.isPopNetError = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					NetTransportComponent transportComponent = obj3.self.transportComponent;
					if (transportComponent == null)
					{
						netTransportComponent = transportComponent;
						num = 0;
					}
					else
					{
						netTransportComponent = transportComponent;
						num = 3;
					}
					break;
				}
				case 6:
					text = ZString.Format((string)("[{0}]:发送超时, 请检查网络后重试\n"), (cmdId));
					goto IL_0148;
				case 1:
					((EventDispatcherComponent)(((Entity)(obj3.self)).RootDispatcher())).FireEvent((default));
					if (Define.ShowEnvSelect)
					{
						num = 6;
						break;
					}
					text = "发送超时, 请检查网络后重试\n";
					goto IL_0148;
				case 0:
				case 2:
					num = 1;
					break;
				case 5:
					((MessageRouter)(messageRouter2)).HideNetworkRequestLoading();
					goto case 0;
				case 3:
				{
					MessageRouter messageRouter = ((NetTransportComponent)(netTransportComponent)).GetRouter();
					if (messageRouter == null)
					{
						messageRouter2 = messageRouter;
						num = 2;
					}
					else
					{
						messageRouter2 = messageRouter;
						num = 5;
					}
					break;
				}
				case 4:
					{
						object obj = obj2;
						Action<MessageBoxCallbackData> action = obj3.<ShowTimeoutPopup>b__0;
						int num2 = 3;
						int num3 = ExprUtility.Xor((-2097817526), (-2097817525));
						int num4 = 1;
						int num5 = 1;
						System.Action action2 = obj3.<ShowTimeoutPopup>b__1;
						TraceRt.ViewEnter((ExprUtility.Xor((389295109), (473095319))));
						UIHelper.ShowMessageBox((string)(obj), (Action<MessageBoxCallbackData>)(action), (MessageBoxStyle)(num2), (MessageBoxType)(num3), (string)("重试"), (string)("返回登录"), (((byte)num4)) != 0, (BtnColor)(num5), (System.Action)(action2));
						TraceRt.ViewExit();
						return;
					}
					IL_0148:
					obj2 = text;
					num = 4;
					break;
				}
			}
		}

		private static void ResolveTimeoutPopup(this NetworkComponent self, NetTimeoutPopupResult result)
		{
						goto __obf_state_193_default;
			__obf_state_193_0:
				if (result == (NetTimeoutPopupResult)(1))
				{
					NetworkComponentSystem.BackToLoginAfterTimeout();
				}
				goto __obf_state_193_3;
			__obf_state_193_default:
				if (((Entity)(self)).IsDisposed)
				{
					return;
				}
				goto __obf_state_193_2;
			__obf_state_193_2:
				if (!self.timeoutPopupShowing)
				{
					return;
				}
				goto __obf_state_193_0;
			__obf_state_193_3:
				NetworkComponentSystem.CompleteTimeoutPopupWaiters((NetworkComponent)(self), (NetTimeoutPopupResult)((int)result));
				return;


		}

		private static void CompleteTimeoutPopupWaiters(this NetworkComponent self, NetTimeoutPopupResult result)
		{
			int num = 1;
			int num2 = default;
			ETTask<NetTimeoutPopupResult>[] array2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= array2.Length)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
					((ETTask<NetTimeoutPopupResult>)(array2[num2])).SetResult((NetTimeoutPopupResult)((int)result));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_001e;
				case 3:
					{
						ETTask<NetTimeoutPopupResult>[] array = self.timeoutPopupWaiters.ToArray();
						self.timeoutPopupWaiters.Clear();
						array2 = array;
						num2 = 0;
						goto IL_001e;
					}
					IL_001e:
					num = 0;
					continue;
				}
				self.timeoutPopupShowing = (byte)(0) != 0;
				self.isPopNetError = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				if (self.timeoutPopupWaiters.Count != 0)
				{
					num = 3;
					continue;
				}
				return;
			}
		}

		private static void BackToLoginAfterTimeout()
		{
			Log.Warning((string)("[Network] 协议超时，玩家选择返回登录界面"));
			TraceRt.ViewEnter((169916064));
			UIHelper.ClearMessageBox();
			TraceRt.ViewExit();
			SDKUtil.LogoutGame((((byte)(0))) != 0);
		}

		public static void DefaultSendErrorHandler(this NetworkComponent self, NET_ERROR_TYPE errortype)
		{
			int num = 10;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					Log.Warning((string)(ZString.Concat((string)("[Network] Connect 已断开，跳过协议错误弹窗, errorType="), (NET_ERROR_TYPE)((int)errortype))));
					return;
				case 0:
					if (errortype != (NET_ERROR_TYPE)2)
					{
						num = 9;
						break;
					}
					goto IL_0049;
				case 11:
					text = "";
					switch (ExprUtility.Subtract(((int)errortype), (ExprUtility.Xor((-2097817526), (-2097817525)))))
					{
					case 1:
						num = 3;
						goto end_IL_0007;
					case 0:
						num = 7;
						goto end_IL_0007;
					case 4:
						num = 12;
						goto end_IL_0007;
					case 2:
						text = "协议发送超时";
						break;
					}
					goto IL_0186;
				case 2:
					if (!((ZoneSession)(self.zoneSession)).IsConnectReconnecting())
					{
						goto IL_00fb;
					}
					goto IL_012c;
				case 12:
					text = "连接错误";
					goto IL_0186;
				case 7:
					text = "协议已在队列中";
					goto IL_0186;
				case 9:
					if (errortype == (NET_ERROR_TYPE)3)
					{
						goto IL_0049;
					}
					goto IL_00fb;
				case 4:
					num = (self.isDisconnectPopupShowing ? 8 : 0);
					break;
				case 3:
					text = "协议发送错误";
					goto IL_0186;
				case 6:
					if (!((ZoneSession)(self.zoneSession)).IsRecovering())
					{
						num = 2;
						break;
					}
					goto IL_012c;
				case 5:
					if (self.zoneSession != null)
					{
						num = 6;
						break;
					}
					goto IL_00fb;
				case 13:
					Log.Warning((string)(ZString.Concat((string)("[Network] 断线恢复中，跳过协议错误弹窗, errorType="), (NET_ERROR_TYPE)((int)errortype))));
					return;
				default:
					if (errortype != (NET_ERROR_TYPE)ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 4;
						break;
					}
					return;
				case 1:
					{
						NetWorkUtils.ShowErrorMessage((string)(text), ((int)errortype), (Scene)(((Entity)(self)).ClientScene()), (System.Action)(null));
						return;
					}
					IL_0186:
					num = 1;
					break;
					IL_0049:
					num = 5;
					break;
					IL_012c:
					num = 13;
					break;
					IL_00fb:
					num = 11;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		public static void DefaultReceiveErrorHandler(this NetworkComponent self, string retMsg, int retCode)
		{
			NetWorkUtils.ShowErrorMessageFromServer((string)(retMsg), (retCode), (Scene)(((Entity)(self)).ClientScene()), (System.Action)(null));
		}

		public static void SilentSendErrorHandler(this NetworkComponent self, NET_ERROR_TYPE errortype)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((errortype != (NET_ERROR_TYPE)(4)) ? 1 : 0);
					break;
				case 0:
					Log.LogInfo((string)("[Network] SilentSendError cmd cleared by disconnect, errorType:{0}"), (NET_ERROR_TYPE)((int)errortype));
					return;
				case 1:
					Log.LogWarning((string)("[Network] SilentSendError cmd send failed, errorType:{0}"), (NET_ERROR_TYPE)((int)errortype));
					return;
				}
			}
		}

		public static void SilentReceiveErrorHandler(this NetworkComponent self, string retMsg, int retCode)
		{
			Log.LogError((string)("[Network] SilentReceiveError code:{0} msg:{1}"), (retCode), (string)(retMsg));
		}

		private static void OnZoneDisconnect(this NetworkComponent self, Evt_OnZoneDisconnect evt)
		{
			int num = 19;
			<>c__DisplayClass25_0 obj2 = default;
			int num6 = default;
			object data = default;
			string text3 = default;
			NetTransportComponent netTransportComponent = default;
			MessageRouter messageRouter = default;
			int num9 = default;
			object obj3 = default;
			object obj = default;
			while (true)
			{
				int num8;
				string text4;
				switch (num)
				{
				case 8:
					TraceRt.ViewEnter((78178678));
					UIHelper.ClearMessageBox();
					TraceRt.ViewExit();
					obj2.self.isDisconnectPopupShowing = (byte)(1) != 0;
					if (obj2.isTicketExpired)
					{
						num = 9;
						break;
					}
					goto IL_0301;
				case 4:
					num = ((num6 == ExprUtility.Xor((1568782519), (1568782435))) ? 7 : 2);
					break;
				case 0:
					num = ((!BattleToolBoxLocalDebugSession.IsActive) ? 13 : 11);
					break;
				case 6:
					num8 = 0;
					goto IL_033a;
				default:
					obj2 = new <>c__DisplayClass25_0();
					obj2.self = self;
					data = evt.data;
					num = ((data is int) ? 17 : 6);
					break;
				case 10:
				case 16:
					num = 8;
					break;
				case 9:
					if (!SDKUtil.IsPCPlatform)
					{
						goto IL_0301;
					}
					text4 = "退出";
					goto IL_038e;
				case 7:
					text3 = "鉴权失败，请重新登录";
					goto IL_0209;
				case 14:
					text3 = "网络连接已断开，请重新登录";
					obj2.isTicketExpired = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num = (NetWorkUtils.IsLoginTicketExpired((num6)) ? 15 : 4);
					break;
				case 1:
				{
					MessageRouter messageRouter2 = ((NetTransportComponent)(netTransportComponent)).GetRouter();
					if (messageRouter2 == null)
					{
						messageRouter = messageRouter2;
						num = 16;
					}
					else
					{
						messageRouter = messageRouter2;
						num = 3;
					}
					break;
				}
				case 3:
					((MessageRouter)(messageRouter)).HideNetworkRequestLoading();
					goto case 10;
				case 13:
				{
					NetworkComponentSystem.CompleteTimeoutPopupWaiters((NetworkComponent)(obj2.self), (NetTimeoutPopupResult)(2));
					NetTransportComponent transportComponent = obj2.self.transportComponent;
					if (transportComponent == null)
					{
						netTransportComponent = transportComponent;
						num = 10;
					}
					else
					{
						netTransportComponent = transportComponent;
						num = 1;
					}
					break;
				}
				case 5:
					num6 = num9;
					Log.Warning((string)(ZString.Concat((string)("[Network] OnZoneDisconnect: 连接彻底断开, errorCode="), (num6))));
					if (obj2.self.isDisconnectPopupShowing)
					{
						return;
					}
					num = 14;
					break;
				case 17:
				{
					int num7 = (int)data;
					num8 = num7;
					goto IL_033a;
				}
				case 18:
					text3 = (string)obj3;
					obj2.isTicketExpired = (byte)(1) != 0;
					goto IL_0209;
				case 2:
					if (num6 == ExprUtility.Xor((51314966), (51315163)))
					{
						text3 = "服务器连接断开，请重新登录";
					}
					goto IL_0209;
				case 11:
					Log.Info((string)("BattleToolBox local debug session suppressed the disconnect popup."));
					return;
				case 15:
					obj3 = ((!SDKUtil.IsPCPlatform) ? "登录信息已过期，请重新登录" : "登录信息已过期，请重新启动游戏");
					num = 18;
					break;
				case 12:
					{
						string text = (string)obj;
						string text2 = text3;
						Action<MessageBoxCallbackData> action = obj2.<OnZoneDisconnect>b__0;
						int num2 = 1;
						int num3 = 1;
						int num4 = 1;
						int num5 = 1;
						System.Action action2 = obj2.<OnZoneDisconnect>b__1;
						TraceRt.ViewEnter((250359059));
						UIHelper.ShowMessageBox((string)(text2), (Action<MessageBoxCallbackData>)(action), (MessageBoxStyle)(num2), (MessageBoxType)(num3), (string)(text), (string)(""), (((byte)num4)) != 0, (BtnColor)(num5), (System.Action)(action2));
						TraceRt.ViewExit();
						return;
					}
					IL_0209:
					num = 0;
					break;
					IL_038e:
					obj = text4;
					num = 12;
					break;
					IL_033a:
					num9 = num8;
					num = 5;
					break;
					IL_0301:
					text4 = "返回登录";
					goto IL_038e;
				}
			}
		}

		private static void OnDisconnectPopupConfirm(this NetworkComponent self, bool isTicketExpired)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!self.isDisconnectPopupShowing)
					{
						return;
					}
					num = 4;
					break;
				case 4:
					self.isDisconnectPopupShowing = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num = (isTicketExpired ? 1 : 0);
					break;
				default:
					if (!((Entity)(self)).IsDisposed)
					{
						num = 3;
						break;
					}
					return;
				case 1:
					SDKUtil.HandleLoginTicketExpired();
					return;
				case 0:
					Log.Warning((string)("[Network] Connect 断开，玩家确认返回登录界面"));
					SDKUtil.LogoutGame((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			}
		}

		public static void ResetDisconnectPopupState(this NetworkComponent self)
		{
			self.isDisconnectPopupShowing = (byte)(0) != 0;
		}

		public static void ClearReTryBoxOnDisconnected(this NetworkComponent self, object conn)
		{
		}

		public static bool NeedRetryMsg(this NetworkComponent self, uint cmdId, int connID = -1)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = ((connID == (1)) ? 1 : 3);
					break;
				case 5:
					if (cmdId != (uint)(51384321))
					{
						num = 6;
						break;
					}
					goto IL_00a3;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					if (cmdId != (uint)(51384322))
					{
						num = 5;
						break;
					}
					goto IL_00a3;
				case 3:
					num = (((ZoneSession)(self.zoneSession)).IsConnOK ? 4 : 7);
					break;
				case 1:
					return (byte)(0) != 0;
				case 6:
					{
						return (byte)(1) != 0;
					}
					IL_00a3:
					num = 2;
					break;
				}
			}
		}

		public static void AddMessageCallback(this NetworkComponent self, uint cmdId, NetworkMessageHandle handle)
		{
			((NetTransportComponent)(self.transportComponent)).AddMessageCallback((cmdId), (NetworkMessageHandle)(handle));
		}

		public static void RemoveMessageCallback(this NetworkComponent self, uint cmdId, NetworkMessageHandle handle)
		{
			((NetTransportComponent)(self.transportComponent)).RemoveMessageCallback((cmdId), (NetworkMessageHandle)(handle));
		}

		public static GCloudConnection CreateConnection(this NetworkComponent self, int connID = -1, string url = "", bool isDefault = true, int classType = 0, bool autoDis = true)
		{
			int num = 1;
			GCloudConnection gCloudConnection = default;
			while (true)
			{
				switch (num)
				{
				default:
					gCloudConnection = ((NetTransportComponent)(self.transportComponent)).CreateConnection((connID), (string)(url), ((isDefault ? ((byte)1) : ((byte)0))) != 0, (classType), ((autoDis ? ((byte)1) : ((byte)0))) != 0);
					if (gCloudConnection != null)
					{
						goto IL_0041;
					}
					break;
				case 0:
					NetworkComponentSystem.SetupConnectionCallbacks((NetworkComponent)(self), (GCloudConnection)(gCloudConnection));
					break;
				}
				break;
				IL_0041:
				num = 0;
			}
			return gCloudConnection;
		}

		private static void SetupConnectionCallbacks(this NetworkComponent self, GCloudConnection conn)
		{
			int num = 1;
			GCloudConnection gCloudConnection = default;
			<>c__DisplayClass33_0 obj = default;
			Action<ConnectorState, ConnectorResult> action = default;
			while (true)
			{
				GCloudConnection gCloudConnection2;
				Action<ConnectorState, ConnectorResult> action2;
				switch (num)
				{
				case 0:
					gCloudConnection2 = gCloudConnection;
					action2 = (<>c.<>9__33_2 = (ConnectorState state, ConnectorResult result) =>
					{
						int num2 = 3;
						while (true)
						{
							switch (num2)
							{
							case 2:
								LoadingTipStack.Show((string)("网络连接中…"));
								return;
							case 0:
								LoadingTipStack.Hide();
								return;
							default:
								switch (ExprUtility.Subtract(((int)state), (ExprUtility.Xor((-2097817526), (-2097817525)))))
								{
								case 1:
									num2 = 0;
									break;
								default:
									return;
								case 2:
									num2 = 1;
									break;
								case 0:
									num2 = 2;
									break;
								}
								break;
							case 1:
							{
								int extend = result.Extend;
								LoadingTipStack.Show((string)(ZString.Concat((string)("排队中… 当前位置:"), (extend))));
								return;
							}
							}
						}
					});
					goto IL_00a6;
				default:
					obj = new <>c__DisplayClass33_0();
					obj.self = self;
					obj.conn = conn;
					((GCloudConnection)(obj.conn)).SetupAuth = (Action<IConnector>)(new Action<IConnector>(obj.<SetupConnectionCallbacks>b__0));
					((GCloudConnection)(obj.conn)).OnAuthenticated = (System.Action)(new System.Action(obj.<SetupConnectionCallbacks>b__1));
					gCloudConnection2 = obj.conn;
					action2 = <>c.<>9__33_2;
					if (action2 == null)
					{
						action = action2;
						gCloudConnection = gCloudConnection2;
						num = 0;
						break;
					}
					goto IL_00a6;
				case 2:
					{
						((GCloudConnection)(gCloudConnection)).OnStateChangedNotify = (Action<ConnectorState, ConnectorResult>)(action);
						((GCloudConnection)(obj.conn)).GetSerialOffset = (Func<uint>)(new Func<uint>(obj.<SetupConnectionCallbacks>b__3));
						return;
					}
					IL_00a6:
					action = action2;
					gCloudConnection = gCloudConnection2;
					num = 2;
					break;
				}
			}
		}

		public static void ResetNetCacheSetting(this NetworkComponent self, bool serialMode, uint? serialStart)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					NetTransportComponent.isOldNet = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((NetTransportComponent)(self.transportComponent)).ReSetMsgID(((uint)ExprUtility.Multiply((-1691519837), (0))));
					return;
				default:
					self.scenesvr_serial_start = null;
					num = ((!serialStart.HasValue) ? 0 : 2);
					break;
				case 2:
					NetTransportComponent.isOldNet = (serialMode ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					self.scenesvr_serial_start = serialStart;
					return;
				}
			}
		}

		public static void Update(this NetworkComponent self)
		{
			int num = 0;
			ZoneSession zoneSession = default;
			while (true)
			{
				switch (num)
				{
				default:
					NetworkComponentSystem.CompensateFrozenTime((NetworkComponent)(self));
					if (!NetTransportComponent._fix_udpate)
					{
						num = 2;
						break;
					}
					goto IL_0084;
				case 4:
				{
					NetTransportComponent._fix_udpate = (byte)(0) != 0;
					ZoneSession zoneSession2 = self.zoneSession;
					if (zoneSession2 == null)
					{
						zoneSession = zoneSession2;
						num = 5;
					}
					else
					{
						zoneSession = zoneSession2;
						num = 3;
					}
					break;
				}
				case 2:
					if (self.transportComponent != null)
					{
						num = 1;
						break;
					}
					goto IL_0084;
				case 5:
					return;
				case 1:
					((NetTransportComponent)(self.transportComponent)).Update();
					goto IL_0084;
				case 3:
					{
						((ZoneSession)(zoneSession)).Update();
						return;
					}
					IL_0084:
					num = 4;
					break;
				}
			}
		}

		public static void FixUpdate(this NetworkComponent self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((NetTransportComponent)(self.transportComponent)).Update();
					return;
				}
				NetworkComponentSystem.CompensateFrozenTime((NetworkComponent)(self));
				NetTransportComponent._fix_udpate = (byte)(1) != 0;
				if (self.transportComponent != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private static void CompensateFrozenTime(this NetworkComponent self)
		{
			int num = 0;
			float num2 = default;
			float num3 = default;
			NetTransportComponent netTransportComponent = default;
			MessageRouter messageRouter2 = default;
			ZoneSession zoneSession = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 = num3 - self.lastNetUpdateTime;
					self.lastNetUpdateTime = num3;
					if (num2 < 1908845755)
					{
						return;
					}
					num = 3;
					break;
				case 7:
				{
					MessageRouter messageRouter = ((NetTransportComponent)(netTransportComponent)).GetRouter();
					if (messageRouter == null)
					{
						messageRouter2 = messageRouter;
						num = 1;
					}
					else
					{
						messageRouter2 = messageRouter;
						num = 8;
					}
					break;
				}
				case 4:
					self.lastNetUpdateTime = num3;
					return;
				default:
					num3 = Time.realtimeSinceStartup;
					num = ((self.lastNetUpdateTime < 1913848805) ? 4 : 6);
					break;
				case 2:
					return;
				case 3:
				{
					Log.Info((string)(ZString.Format((string)("[Network] 网络逻辑帧卡住 {0:F1}s"), (num2))));
					NetTransportComponent transportComponent = self.transportComponent;
					if (transportComponent == null)
					{
						netTransportComponent = transportComponent;
						num = 10;
					}
					else
					{
						netTransportComponent = transportComponent;
						num = 7;
					}
					break;
				}
				case 8:
					((MessageRouter)(messageRouter2)).ShiftWaitingStartTime((num2));
					goto case 1;
				case 9:
				{
					ZoneSession zoneSession2 = self.zoneSession;
					if (zoneSession2 == null)
					{
						zoneSession = zoneSession2;
						num = 2;
					}
					else
					{
						zoneSession = zoneSession2;
						num = 5;
					}
					break;
				}
				case 1:
				case 10:
					num = 9;
					break;
				case 5:
					((ZoneSession)(zoneSession)).OnNetworkFrozen((num2));
					return;
				}
			}
		}

		public static void DumpListener(this NetworkComponent self, string fix, List<System.Type> lstIgnore = null)
		{
			int num = 0;
			StringBuilder stringBuilder9 = default;
			StringBuilder stringBuilder6 = default;
			object obj11 = default;
			object obj13 = default;
			KeyValuePair<uint, NetworkMessageHandle> current = default;
			StringBuilder stringBuilder4 = default;
			object obj9 = default;
			object obj8 = default;
			object obj7 = default;
			StringBuilder stringBuilder3 = default;
			object obj2 = default;
			object obj4 = default;
			object obj6 = default;
			StringBuilder stringBuilder = default;
			object format = default;
			object arg = default;
			object arg2 = default;
			object arg3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					stringBuilder9 = new StringBuilder();
					stringBuilder9.AppendLine(ZString.Concat((string)(fix), (string)(DateTime.Now.ToString("_yyyyMMdd_HHmmss"))));
					if (self.transportComponent != null)
					{
						goto IL_0058;
					}
					break;
				case 1:
				{
					Dictionary<uint, NetworkMessageHandle>.Enumerator enumerator = ((MessageRouter)(((NetTransportComponent)(self.transportComponent)).GetRouter())).NormalCallbacks.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0200:
							num = 3;
							while (true)
							{
								StringBuilder stringBuilder5;
								object obj10;
								object obj12;
								string text;
								StringBuilder stringBuilder7;
								object obj14;
								object obj15;
								object obj16;
								string text2;
								switch (num)
								{
								case 0:
									stringBuilder5 = stringBuilder6;
									obj10 = obj11;
									obj12 = obj13;
									text = "";
									goto IL_02e7;
								case 4:
									stringBuilder5 = stringBuilder6;
									obj10 = obj11;
									obj12 = obj13;
									text = current.Value.Target.ToString();
									goto IL_02e7;
								case 2:
									stringBuilder7 = stringBuilder4;
									obj14 = obj9;
									obj15 = obj8;
									obj16 = obj7;
									text2 = "";
									goto IL_0323;
								case 5:
								{
									StringBuilder stringBuilder2 = stringBuilder3;
									object obj = obj2;
									object obj3 = obj4;
									object obj5 = obj6;
									if (current.Value == null)
									{
										obj7 = obj5;
										obj8 = obj3;
										obj9 = obj;
										stringBuilder4 = stringBuilder2;
										num = 2;
									}
									else
									{
										obj7 = obj5;
										obj8 = obj3;
										obj9 = obj;
										stringBuilder4 = stringBuilder2;
										num = 6;
									}
									continue;
								}
								case 6:
									stringBuilder7 = stringBuilder4;
									obj14 = obj9;
									obj15 = obj8;
									obj16 = obj7;
									text2 = current.Value.Method.ToString();
									goto IL_0323;
								default:
								{
									StringBuilder stringBuilder8 = stringBuilder9;
									object obj17 = current.Key;
									if (current.Value == null)
									{
										obj13 = obj17;
										obj11 = "CMD:{0}, Target:{1}, Method:{2}\n";
										stringBuilder6 = stringBuilder8;
										num = 0;
									}
									else
									{
										obj13 = obj17;
										obj11 = "CMD:{0}, Target:{1}, Method:{2}\n";
										stringBuilder6 = stringBuilder8;
										num = 4;
									}
									continue;
								}
								case 3:
								{
									if (!enumerator.MoveNext())
									{
										goto end_IL_01c4;
									}
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 2:
											goto IL_00cf;
										case 0:
											goto end_IL_008a;
										}
										current = enumerator.Current;
										if (current.Value != null)
										{
											num = 2;
											continue;
										}
										goto IL_023d;
										IL_00cf:
										if (current.Value.Target != null && lstIgnore != null)
										{
											num = 0;
											continue;
										}
										goto IL_023d;
										continue;
										end_IL_008a:
										break;
									}
									bool flag = (byte)(0) != 0;
									List<System.Type>.Enumerator enumerator2 = lstIgnore.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0141:
											num = 2;
											while (true)
											{
												switch (num)
												{
												case 1:
													flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
													goto end_IL_0111;
												case 2:
													if (!enumerator2.MoveNext())
													{
														goto end_IL_0111;
													}
													num = 0;
													continue;
												}
												System.Type current2 = enumerator2.Current;
												if (current.Value.Target.GetType().IsSubclassOf(current2))
												{
													num = 1;
													continue;
												}
												goto IL_0141;
												continue;
												end_IL_0111:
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
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									if (flag)
									{
										break;
									}
									goto IL_023d;
								}
								case 1:
									{
										stringBuilder.AppendFormat((string)format, arg, arg2, arg3);
										break;
									}
									IL_02e7:
									obj6 = text;
									obj4 = obj12;
									obj2 = obj10;
									stringBuilder3 = stringBuilder5;
									num = 5;
									continue;
									IL_023d:
									num = 7;
									continue;
									IL_0323:
									arg3 = text2;
									arg2 = obj16;
									arg = obj15;
									format = obj14;
									stringBuilder = stringBuilder7;
									num = 1;
									continue;
								}
								goto IL_0200;
								continue;
								end_IL_01c4:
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
					break;
				}
				}
				break;
				IL_0058:
				num = 1;
			}
			switch (0)
			{
			}
			Log.Info((string)(stringBuilder9.ToString()));
		}

		private static void BindingProto(this NetworkComponent self)
		{
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51384321)), (System.Type)(typeof(ZoneLoginResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51384322)), (System.Type)(typeof(ZoneHeartBeatResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51384323)), (System.Type)(typeof(ZoneHeartBeatResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51384324)), (System.Type)(typeof(ZoneSvrNotify)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51388417)), (System.Type)(typeof(ZoneCultivateInfoResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51388424)), (System.Type)(typeof(ZoneCultivateChangeNextStageResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51388419), (System.Type)(typeof(ZoneCultivateArrangeResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51388421), (System.Type)(typeof(ZoneCultivateScheduleWatchInfoResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51388545), (System.Type)(typeof(ZoneCultivateDaySettleStageShowResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51388546), (System.Type)(typeof(ZoneCultivateNightHealthStageShowResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51384325)), (System.Type)(typeof(ZoneGmCmdResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Add((640806460), (-589417913))), (System.Type)(typeof(ZoneCultivateSetNightHealthResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51388513)), (System.Type)(typeof(ZoneCultivatePlotEndResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51388518)), (System.Type)(typeof(ZoneCultivateExpandLogicResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51388454)), (System.Type)(typeof(ZoneCultivateCellBoxCalTaskResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Add((2135830010), (-2084441577))), (System.Type)(typeof(ZoneCultivateShopInfoResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51388434)), (System.Type)(typeof(ZoneCultivateShopRefreshItemResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Xor((232354860), (248075327))), (System.Type)(typeof(ZoneCultivateShopTradeResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51388436), (System.Type)(typeof(ZoneCultivateUpgradeChessCardResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51396609), (System.Type)(typeof(ZoneFightPvpStartMatchResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51396610), (System.Type)(typeof(ZoneFightPvpCancelMatchResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51396611), (System.Type)(typeof(ZoneFightPvpMatchNotify)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51396612), (System.Type)(typeof(ZoneFightPvpGameBeginNotify)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51396613)), (System.Type)(typeof(ZoneFightPvpGameEndNotify)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51396614), (System.Type)(typeof(ZoneFightPvpHistoryListResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51396615), (System.Type)(typeof(ZoneFightPvpHisotryDetailResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51404803)), (System.Type)(typeof(ZoneVtuberIPCharacterUnlockResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Xor((1358800455), (1408091715))), (System.Type)(typeof(ZoneVtuberIPCharacterUpgradeResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51404802)), (System.Type)(typeof(ZoneVtuberUnlockedInfoResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51404805)), (System.Type)(typeof(ZoneVtuberUpgradeAttributeResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51404808), (System.Type)(typeof(ZoneVtuberIPCharacterInfoResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51404814), (System.Type)(typeof(ZoneVtuberIPCharacterListInfoResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51425281)), (System.Type)(typeof(ZoneChessBagInfoResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Multiply((-1242949557), (1489580387))), (System.Type)(typeof(ZoneAssistCardInfoResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51429378)), (System.Type)(typeof(ZoneAssistCardUpgradeResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Xor((1933379143), (1882048067))), (System.Type)(typeof(ZoneAssistCardEquipResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51425282)), (System.Type)(typeof(ZoneChessBagUnlockResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51425283)), (System.Type)(typeof(ZoneChessBagRenameResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Multiply((436594159), (522898763))), (System.Type)(typeof(ZoneAssistCardUnlokcEnergyCountResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51433473), (System.Type)(typeof(ZoneMemoryCardInfoResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51433474), (System.Type)(typeof(ZoneMemoryCardBriefInfoResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51433475)), (System.Type)(typeof(ZoneMemoryCardRepairResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51433476)), (System.Type)(typeof(ZoneMemoryCardRecycleResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51433477)), (System.Type)(typeof(ZoneMemoryCardCollectResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Add((-1090062151), (1141495629))), (System.Type)(typeof(ZoneMemoryCardRenameResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Multiply((1077832223), (-1597847861))), (System.Type)(typeof(ZoneCultivateInquiryStoryRewardResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51388529), (System.Type)(typeof(ZoneCultivateScriptInfoResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51388530), (System.Type)(typeof(ZoneCultivateSelectScriptResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51388533)), (System.Type)(typeof(ZoneCultivateScriptForfeitResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51388531), (System.Type)(typeof(ZoneCultivatesScriptCompleteResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51388536)), (System.Type)(typeof(ZoneCultivateMakeupPhysicalResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Add((1099044951), (-1047656419))), (System.Type)(typeof(ZoneCultivateSaveChessCardResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51429382)), (System.Type)(typeof(ZoneAssistCardUnlokcEnergyCostResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Multiply((1719831617), (-839599545))), (System.Type)(typeof(ZoneCultivateUnlockScriptResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51388432)), (System.Type)(typeof(ZoneCultivateInfoBoardResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51388576), (System.Type)(typeof(ZoneCultivateCommissionStartResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51388577), (System.Type)(typeof(ZoneCultivateCommissionQueryResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51388578), (System.Type)(typeof(ZoneCultivateCommissionClaimResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51388579)), (System.Type)(typeof(ZoneCultivateCommissionCancelResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51388580), (System.Type)(typeof(ZoneCultivateCommissionConfirmResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Multiply((281923349), (-1746042758))), (System.Type)(typeof(ZoneItemUseResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51392513), (System.Type)(typeof(ZoneItemClearRecentResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51392515)), (System.Type)(typeof(ZoneItemListResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51384323)), (System.Type)(typeof(ZoneInfoChangeNotify)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Add((493881418), (-442480713))), (System.Type)(typeof(ZoneMailGetListResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Multiply((70840085), (-2100502406))), (System.Type)(typeof(ZoneMailModifyStatusResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Xor((855855804), (806552255))), (System.Type)(typeof(ZoneMailRecvAttachmentsResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51400708), (System.Type)(typeof(ZoneMailDeleteResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Xor((-1047292434), (-1031551509))), (System.Type)(typeof(ZoneMailGetCntResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51400710)), (System.Type)(typeof(ZoneMailCollectResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51388449), (System.Type)(typeof(ZoneCultivateCellBoxInfoResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51388450)), (System.Type)(typeof(ZoneCultivateCellBoxSetResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51388453)), (System.Type)(typeof(ZoneCultivateCellBoxTextInfoSetResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51408897)), (System.Type)(typeof(ZoneArenaMainInfoResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51408898), (System.Type)(typeof(ZoneArenaEnterResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51408899), (System.Type)(typeof(ZoneArenaRefreshStyleResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51408900)), (System.Type)(typeof(ZoneArenaSelectStyleResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51408901), (System.Type)(typeof(ZoneArenaSelectCellBoxResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51408902)), (System.Type)(typeof(ZoneArenaSetCellBoxResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51408903)), (System.Type)(typeof(ZoneArenaSettleResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51408904)), (System.Type)(typeof(ZoneArenaGetRoundRewardResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51408913)), (System.Type)(typeof(ZoneArenaShopInfoResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51408914)), (System.Type)(typeof(ZoneArenaShopRefreshItemResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51408915), (System.Type)(typeof(ZoneArenaShopTradeResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51408916), (System.Type)(typeof(ZoneArenaShopUpgradeChessCardResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51396616)), (System.Type)(typeof(ZoneFightPvpGameEndResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51437569), (System.Type)(typeof(ZoneRoomCreateResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Add((1343856405), (-1292418835))), (System.Type)(typeof(ZoneRoomInviteCodeResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51437571)), (System.Type)(typeof(ZoneRoomJoinRoomResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Multiply((1722295879), (1086238172))), (System.Type)(typeof(ZoneRoomSetGloryMemoryResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Xor((242255342), (224421355))), (System.Type)(typeof(ZoneRoomSetReadyResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51437575)), (System.Type)(typeof(ZoneRoomSetExplosionPointResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51437576)), (System.Type)(typeof(ZoneRoomSetShowSelfResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51437577), (System.Type)(typeof(ZoneRoomGetRoomHistoryResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51437581)), (System.Type)(typeof(ZoneRoomGetRoomHistoryDetailResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51437578)), (System.Type)(typeof(ZoneRoomKickGuestResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51437579)), (System.Type)(typeof(ZoneRoomQuitRoomResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51437580)), (System.Type)(typeof(ZoneRoomGetRoomInfoResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51462145)), (System.Type)(typeof(ZoneLadderSetGloryMemoryResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Xor((2136477267), (2085121603))), (System.Type)(typeof(ZoneVtuberPersonalStoryCompleteStoryResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51404815), (System.Type)(typeof(ZoneVtuberFavorRewardResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(1070925392 ^ 0x3CC52627)), (System.Type)(typeof(ZoneCultivateLastUsedCharacterResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Add((544578677), (-493190163))), (System.Type)(typeof(ZoneCultivateStoryRecordFieldInfoResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51388515), (System.Type)(typeof(ZoneCultivateStoryRecordSetFieldInfoResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Multiply((-1877949461), (-376007144))), (System.Type)(typeof(ZoneNewbieGuideSetResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51412993), (System.Type)(typeof(ZoneAchievementInfoResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51412995)), (System.Type)(typeof(ZoneAchievementRewardResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51384331), (System.Type)(typeof(ZoneCientOssLogResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51384332), (System.Type)(typeof(ZoneClientSystemStoryResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51384333)), (System.Type)(typeof(ZoneClientSystemStoryStatusResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51384342), (System.Type)(typeof(ZoneClientSystemStoryCompleteStoryResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51396888), (System.Type)(typeof(ZoneFightPveGetOpponentResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51396897), (System.Type)(typeof(ZoneFightPveFightInfoResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Multiply((995648763), (-1726653341))), (System.Type)(typeof(ZoneFightPveStartResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Xor((572574597), (556829335))), (System.Type)(typeof(ZoneFightPveEndResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51396887), (System.Type)(typeof(ZoneFightPvePreSettleResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51396898)), (System.Type)(typeof(ZoneFightPveBacktrackResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51396896), (System.Type)(typeof(ZoneFightPveFightPatchConfigResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51384335), (System.Type)(typeof(ZonePrologueFightResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51417089)), (System.Type)(typeof(ZoneFriendGetListResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51417090)), (System.Type)(typeof(ZoneFriendSearchResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51417091)), (System.Type)(typeof(ZoneFriendOperateResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51421185)), (System.Type)(typeof(ZoneChatSendResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51384336)), (System.Type)(typeof(ZoneAceJudgeTextResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51388516)), (System.Type)(typeof(ZoneCultivateStoryAchievementCompleteResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)134221825), (System.Type)(typeof(DirCSGetInfoResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)134221826), (System.Type)(typeof(DirCSGetListResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)134221827), (System.Type)(typeof(DirCSEnterZoneResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51384339), (System.Type)(typeof(ZoneClientPhoneStoryResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51449857)), (System.Type)(typeof(ZoneCoachTowerMainInfoResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51449858), (System.Type)(typeof(ZoneCoachTowerPrivilegeSwitchResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51449859)), (System.Type)(typeof(ZoneCoachTowerClearRedPointResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51445761)), (System.Type)(typeof(ZoneMyidolMainInfoResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51445762)), (System.Type)(typeof(ZoneMyidolFollowResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(0x734F62BC ^ 1885233855)), (System.Type)(typeof(ZoneMyidolSendLetterResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51445764), (System.Type)(typeof(ZoneMyidolWearMedalResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Multiply((31434223), (-284832437))), (System.Type)(typeof(ZoneStreamerMyidolGetResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Xor((681969849), (733415615))), (System.Type)(typeof(ZoneStreamerMyidolRewardResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51445767), (System.Type)(typeof(ZoneMyidolStreamerStatusResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51388425)), (System.Type)(typeof(ZoneCultivateRedPointClearResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51441665), (System.Type)(typeof(ZoneGloryMemoryBriefInfoResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51441666), (System.Type)(typeof(ZoneGloryMemoryTeamDetailResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51441667), (System.Type)(typeof(ZoneGloryMemoryBadgeEditResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51441668), (System.Type)(typeof(ZoneGloryMemoryBadgeConditionResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51441669), (System.Type)(typeof(ZoneGloryMemoryBackgroundStoryResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Multiply((1757710003), (1078176851))), (System.Type)(typeof(ZoneGloryMemoryChapterClaimResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51441670)), (System.Type)(typeof(ZoneGloryMemorySaveSlotResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51441671)), (System.Type)(typeof(ZoneGloryMemoryCellBoxEditResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Multiply((1107043307), (-955369960))), (System.Type)(typeof(ZoneGloryMemorySlotEditResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51458050)), (System.Type)(typeof(ZoneStoryArchivePlotProgressResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51458053)), (System.Type)(typeof(ZoneStoryArchiveLoadStoryDetailResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51458052)), (System.Type)(typeof(ZoneStoryArchiveSaveStoryDetailResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51458051)), (System.Type)(typeof(ZoneStoryArchiveTaskRewardResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51458049)), (System.Type)(typeof(ZoneStoryArchiveScriptUnlockInfoResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51470337)), (System.Type)(typeof(ZoneActGetListResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(0x66C41F15 ^ 1708490519)), (System.Type)(typeof(ZoneActGetInfoResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51470340), (System.Type)(typeof(ZoneActRunCmdResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51470339), (System.Type)(typeof(ZoneActTaskRewardResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51470353)), (System.Type)(typeof(ZoneAct3BlessSendResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Xor((-230535035), (-246206313))), (System.Type)(typeof(ZoneAct3BlessLikeResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Add((-1083397129), (1134781469))), (System.Type)(typeof(ZoneGetSystemInfoResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Multiply((1959154161), (877558407))), (System.Type)(typeof(ZoneCosTmpKeyResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51384341), (System.Type)(typeof(ZoneAntiDataReportResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Multiply((-1043658677), (1378644323))), (System.Type)(typeof(ZoneTaskClientTriggerResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)(51466242)), (System.Type)(typeof(ZoneTaskInfoResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)ExprUtility.Xor((1122899730), (1107179387))), (System.Type)(typeof(ZoneCultivatePhoneGorupInfoResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51384344), (System.Type)(typeof(ZoneGetFacePhotoResp)));
			((NetworkComponent)(self)).RegisterCmdType(((uint)51384345), (System.Type)(typeof(ZoneGetBasicBannerResp)));
		}

		static NetworkComponentSystem()
		{
			HashSet<uint> hashSet = new HashSet<uint>();
			((HashSet<uint>)(hashSet)).Add(((uint)51384331));
			((HashSet<uint>)(hashSet)).Add(((uint)(0x66C41F15 ^ 1708490519)));
			SilentErrorCmdIds = hashSet;
		}
	}
}
