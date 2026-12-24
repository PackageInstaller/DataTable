namespace VGame.Function.Biz
{
	public static class TssDataReporteHandle
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static NetworkErrorHandle <>9__7_0;

			public static NetworkReceiveErrorHandle <>9__7_1;

			internal void <SendAntiData>b__7_0(NET_ERROR_TYPE _)
			{
			}

			internal void <SendAntiData>b__7_1(string retMsg, int retCode)
			{
				Log.LogWarning((string)(ZString.Format((string)("{0} anti_data 上报被服务器拒绝, retCode={1}, retMsg={2}"), (string)("[Tss]"), (retCode), (string)(retMsg))));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public Scene clientScene;

			internal ETTask<bool> <Start>b__0(string antiData)
			{
				return TssDataReporteHandle.SendAntiData((Scene)(clientScene), (string)(antiData));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SendAntiData>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Scene clientScene;

			public string antiData;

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
					int num2 = ((num == 0) ? 2 : 3);
					ETTask<NetworkResult<ZoneAntiDataReportResp>> eTTask = default;
					NetworkComponent networkComponent2 = default;
					int num9 = default;
					ZoneAntiDataReportReq zoneAntiDataReportReq = default;
					int num7 = default;
					double num5 = default;
					int num3 = default;
					NetworkErrorHandle networkErrorHandle = default;
					NetworkReceiveErrorHandle networkReceiveErrorHandle = default;
					NetworkComponent networkComponent5 = default;
					int num12 = default;
					ZoneAntiDataReportReq zoneAntiDataReportReq4 = default;
					int num14 = default;
					double num16 = default;
					int num18 = default;
					NetworkErrorHandle networkErrorHandle4 = default;
					NetworkComponent networkComponent = default;
					Scene scene = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						NetworkComponent networkComponent3;
						int num10;
						ZoneAntiDataReportReq zoneAntiDataReportReq2;
						int num8;
						double num6;
						int num4;
						NetworkErrorHandle networkErrorHandle2;
						NetworkReceiveErrorHandle networkReceiveErrorHandle2;
						NetworkComponent networkComponent4;
						int num11;
						ZoneAntiDataReportReq zoneAntiDataReportReq3;
						int num13;
						double num15;
						int num17;
						NetworkErrorHandle networkErrorHandle3;
						switch (num2)
						{
						case 12:
							obj = null;
							goto IL_0296;
						case 10:
							eTTask = ((ETTask<NetworkResult<ZoneAntiDataReportResp>>)(((NetworkComponent)(networkComponent2)).SendAsync<ZoneAntiDataReportResp>(((uint)num9), (IMsg)(zoneAntiDataReportReq), (((byte)num7)) != 0, (num5), (num3), (NetworkErrorHandle)(networkErrorHandle), (NetworkReceiveErrorHandle)(networkReceiveErrorHandle)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneAntiDataReportResp>>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00d9;
						case 4:
							networkComponent3 = networkComponent5;
							num10 = num12;
							zoneAntiDataReportReq2 = zoneAntiDataReportReq4;
							num8 = num14;
							num6 = num16;
							num4 = num18;
							networkErrorHandle2 = networkErrorHandle4;
							networkReceiveErrorHandle2 = <>c.<>9__7_1;
							if (networkReceiveErrorHandle2 == null)
							{
								networkReceiveErrorHandle = networkReceiveErrorHandle2;
								networkErrorHandle = networkErrorHandle2;
								num3 = num4;
								num5 = num6;
								num7 = num8;
								zoneAntiDataReportReq = zoneAntiDataReportReq2;
								num9 = num10;
								networkComponent2 = networkComponent3;
								num2 = 11;
								continue;
							}
							goto IL_02f4;
						case 0:
							Log.LogWarning((string)(ZString.Concat((string)("[Tss]"), (string)(" NetworkComponent 为空，本条 anti_data 保留待补发"))));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 7:
						{
							ZoneAntiDataReportReq zoneAntiDataReportReq5 = new ZoneAntiDataReportReq();
							((ZoneAntiDataReportReq)(zoneAntiDataReportReq5)).AntiData = (string)(antiData);
							ZoneAntiDataReportReq zoneAntiDataReportReq6 = zoneAntiDataReportReq5;
							networkComponent4 = networkComponent;
							num11 = 51384341;
							zoneAntiDataReportReq3 = zoneAntiDataReportReq6;
							num13 = ExprUtility.Multiply((-1691519837), (0));
							num15 = -652000555;
							num17 = -1;
							networkErrorHandle3 = <>c.<>9__7_0;
							if (networkErrorHandle3 == null)
							{
								networkErrorHandle4 = networkErrorHandle3;
								num18 = num17;
								num16 = num15;
								num14 = num13;
								zoneAntiDataReportReq4 = zoneAntiDataReportReq3;
								num12 = num11;
								networkComponent5 = networkComponent4;
								num2 = 9;
								continue;
							}
							goto IL_02be;
						}
						case 9:
							networkComponent4 = networkComponent5;
							num11 = num12;
							zoneAntiDataReportReq3 = zoneAntiDataReportReq4;
							num13 = num14;
							num15 = num16;
							num17 = num18;
							networkErrorHandle3 = (<>c.<>9__7_0 = (NET_ERROR_TYPE _) =>
							{
							});
							goto IL_02be;
						case 11:
							networkComponent3 = networkComponent2;
							num10 = num9;
							zoneAntiDataReportReq2 = zoneAntiDataReportReq;
							num8 = num7;
							num6 = num5;
							num4 = num3;
							networkErrorHandle2 = networkErrorHandle;
							networkReceiveErrorHandle2 = (<>c.<>9__7_1 = (string retMsg, int retCode) =>
							{
								Log.LogWarning((string)(ZString.Format((string)("{0} anti_data 上报被服务器拒绝, retCode={1}, retMsg={2}"), (string)("[Tss]"), (retCode), (string)(retMsg))));
							});
							goto IL_02f4;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneAntiDataReportResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							eTTask = (ETTask<NetworkResult<ZoneAntiDataReportResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d9;
						default:
						{
							Scene scene2 = clientScene;
							if (scene2 == null)
							{
								scene = scene2;
								num2 = 12;
							}
							else
							{
								scene = scene2;
								num2 = 8;
							}
							continue;
						}
						case 6:
							networkComponent = (NetworkComponent)obj2;
							num2 = ((networkComponent == null) ? 0 : 7);
							continue;
						case 8:
							obj = ((Entity)(scene)).GetComponent<NetworkComponent>();
							goto IL_0296;
						case 5:
							{
								NetworkResult<ZoneAntiDataReportResp> networkResult = ((ETTask<NetworkResult<ZoneAntiDataReportResp>>)(eTTask)).GetResult();
								flag = ((NetworkResult<ZoneAntiDataReportResp>*)((nint)(&networkResult)))->IsCompleteSuccess;
								break;
							}
							IL_02f4:
							networkReceiveErrorHandle = networkReceiveErrorHandle2;
							networkErrorHandle = networkErrorHandle2;
							num3 = num4;
							num5 = num6;
							num7 = num8;
							zoneAntiDataReportReq = zoneAntiDataReportReq2;
							num9 = num10;
							networkComponent2 = networkComponent3;
							num2 = 10;
							continue;
							IL_0296:
							obj2 = obj;
							num2 = 6;
							continue;
							IL_00d9:
							num2 = 5;
							continue;
							IL_02be:
							networkErrorHandle4 = networkErrorHandle3;
							num18 = num17;
							num16 = num15;
							num14 = num13;
							zoneAntiDataReportReq4 = zoneAntiDataReportReq3;
							num12 = num11;
							networkComponent5 = networkComponent4;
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

		private const string LogTag = "[Tss]";

		private static EventDispatcherComponent _dispatcher;

		private static TssSDKModule _module;

		public static void Start(Scene clientScene)
		{
			int num = 6;
			TssSDKModule tssSDKModule = default;
			<>c__DisplayClass3_0 obj = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					Log.LogError((string)(ZString.Concat((string)("[Tss]"), (string)(" Start 收到空 clientScene，反外挂上报未开启"))));
					return;
				case 5:
					tssSDKModule = ((SDKManager)(SDKManager.Instance)).GetModule<TssSDKModule>();
					num = ((tssSDKModule != null) ? 7 : 2);
					break;
				default:
					obj = new <>c__DisplayClass3_0();
					obj.clientScene = clientScene;
					num = ((obj.clientScene == null) ? 3 : 5);
					break;
				case 4:
					Log.LogError((string)(ZString.Concat((string)("[Tss]"), (string)(" RootDispatcher 为空，帧钩子未挂上，TickReport 不会被驱动（上报实际不会发生）"))));
					goto IL_0113;
				case 0:
					_dispatcher = eventDispatcherComponent;
					((EventDispatcherComponent)(_dispatcher)).RegisterEvent<Evt_UnityUpdate>((System.Action)(new System.Action(OnUnityUpdate)), (((byte)(0))) != 0);
					goto IL_0113;
				case 7:
					TssSDKModule.AntiDataSender = obj.<Start>b__0;
					TssDataReporteHandle.Detach();
					_module = tssSDKModule;
					eventDispatcherComponent = ((Entity)(obj.clientScene)).RootDispatcher();
					num = ((eventDispatcherComponent == null) ? 4 : 0);
					break;
				case 2:
					Log.LogError((string)(ZString.Concat((string)("[Tss]"), (string)(" 未找到安全 SDK 模块，反外挂上报未开启（检查 SDKManager.Initialize 的平台分支）"))));
					return;
				case 1:
					{
						((TssSDKModule)(tssSDKModule)).StartReport();
						return;
					}
					IL_0113:
					num = 1;
					break;
				}
			}
		}

		public static void Stop()
		{
			int num = 0;
			int num3 = default;
			TssSDKModule tssSDKModule = default;
			int num5 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 4:
					num2 = num3;
					((TssSDKModule)(tssSDKModule)).StopReport();
					goto IL_00bb;
				case 2:
					Log.LogInfo((string)(ZString.Concat((string)("[Tss]"), (string)(" 已停止上报"))));
					return;
				case 1:
				{
					int num4 = num5;
					TssSDKModule.AntiDataSender = null;
					if (num4 != 0)
					{
						num = 2;
						continue;
					}
					return;
				}
				case 3:
					{
						num2 = num3;
						goto IL_00bb;
					}
					IL_00bb:
					num5 = num2;
					num = 1;
					continue;
				}
				bool flag = _dispatcher != null;
				TssDataReporteHandle.Detach();
				TssSDKModule tssSDKModule2 = ((SDKManager)(SDKManager.Instance)).GetModule<TssSDKModule>();
				if (tssSDKModule2 == null)
				{
					tssSDKModule = tssSDKModule2;
					num3 = (flag ? 1 : 0);
					num = 3;
				}
				else
				{
					tssSDKModule = tssSDKModule2;
					num3 = (flag ? 1 : 0);
					num = 4;
				}
			}
		}

		private static void Detach()
		{
			int num;
			if (_dispatcher != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				_module = null;
				return;
			}
			((EventDispatcherComponent)(_dispatcher)).UnRegisterEvent<Evt_UnityUpdate>((System.Action)(new System.Action(OnUnityUpdate)));
			_dispatcher = null;
			goto IL_0021;
		}

		private static void OnUnityUpdate()
		{
			int num = 0;
			TssSDKModule tssSDKModule = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((TssSDKModule)(tssSDKModule)).TickReport();
					return;
				}
				TssSDKModule module = _module;
				if (module == null)
				{
					tssSDKModule = module;
					num = 2;
				}
				else
				{
					tssSDKModule = module;
					num = 1;
				}
			}
		}

		[AsyncStateMachine(typeof(<SendAntiData>d__7))]
		private unsafe static ETTask<bool> SendAntiData(Scene clientScene, string antiData)
		{
			<SendAntiData>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.clientScene = clientScene;
			obj.antiData = antiData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(TssDataReporteHandle.<SendAntiData>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
