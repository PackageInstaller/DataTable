namespace VGame.Function.Biz
{
	public static class CosTmpKeyHandle
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static NetworkErrorHandle <>9__3_0;

			internal void <RequestAsync>b__3_0(NET_ERROR_TYPE _)
			{
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public Scene clientScene;

			internal ETTask<CosTmpKeyInfo> <Start>b__0(EnumZoneCosTmpKeyType type)
			{
				return CosTmpKeyHandle.RequestAsync((Scene)(clientScene), (EnumZoneCosTmpKeyType)((int)type));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public EnumZoneCosTmpKeyType type;

			internal void <RequestAsync>b__1(string retMsg, int retCode)
			{
				Log.LogWarning((string)(ZString.Format((string)("[CosTmpKey] type={0} 被服务器拒绝, retCode={1}, retMsg={2}"), (EnumZoneCosTmpKeyType)((int)type), (retCode), (string)(retMsg))));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestAsync>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<CosTmpKeyInfo> <>t__builder;

			public EnumZoneCosTmpKeyType type;

			public Scene clientScene;

			private <>c__DisplayClass3_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CosTmpKeyInfo cosTmpKeyInfo;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					object obj6 = default;
					object obj = default;
					ETTask<NetworkResult<ZoneCosTmpKeyResp>> eTTask = default;
					NetworkComponent networkComponent = default;
					int num3 = default;
					ZoneCosTmpKeyReq zoneCosTmpKeyReq = default;
					int num4 = default;
					double num5 = default;
					int num6 = default;
					NetworkErrorHandle networkErrorHandle = default;
					Scene scene = default;
					NetworkResult<ZoneCosTmpKeyResp> networkResult = default;
					ZoneCosTmpKeyResp zoneCosTmpKeyResp = default;
					NetworkComponent networkComponent3 = default;
					object obj3 = default;
					while (true)
					{
						object obj4;
						NetworkComponent networkComponent2;
						int num7;
						ZoneCosTmpKeyReq zoneCosTmpKeyReq2;
						int num8;
						double num9;
						int num10;
						NetworkErrorHandle networkErrorHandle2;
						object obj5;
						object obj2;
						switch (num2)
						{
						case 4:
							obj4 = obj6;
							if (obj4 == null)
							{
								obj = obj4;
								num2 = 10;
								continue;
							}
							goto IL_03b2;
						case 13:
							eTTask = ((ETTask<NetworkResult<ZoneCosTmpKeyResp>>)(((NetworkComponent)(networkComponent)).SendAsync<ZoneCosTmpKeyResp>(((uint)num3), (IMsg)(zoneCosTmpKeyReq), (((byte)num4)) != 0, (num5), (num6), (NetworkErrorHandle)(networkErrorHandle), (NetworkReceiveErrorHandle)((NetworkReceiveErrorHandle)((string retMsg, int retCode) =>
							{
								Log.LogWarning((string)(ZString.Format((string)("[CosTmpKey] type={0} 被服务器拒绝, retCode={1}, retMsg={2}"), (EnumZoneCosTmpKeyType)((int)<>8__1.type), (retCode), (string)(retMsg))));
							}))))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCosTmpKeyResp>>)(eTTask)).IsCompleted)
							{
								num2 = 17;
								continue;
							}
							goto IL_0093;
						default:
						{
							<>8__1 = new <>c__DisplayClass3_0();
							<>8__1.type = type;
							Scene scene2 = clientScene;
							if (scene2 == null)
							{
								scene = scene2;
								num2 = 7;
							}
							else
							{
								scene = scene2;
								num2 = 5;
							}
							continue;
						}
						case 9:
						{
							ZoneCosTmpKeyResp zoneCosTmpKeyResp2 = ((NetworkResult<ZoneCosTmpKeyResp>*)((nint)(&networkResult)))->Data;
							if (zoneCosTmpKeyResp2 == null)
							{
								zoneCosTmpKeyResp = zoneCosTmpKeyResp2;
								num2 = 6;
							}
							else
							{
								zoneCosTmpKeyResp = zoneCosTmpKeyResp2;
								num2 = 1;
							}
							continue;
						}
						case 16:
						{
							ZoneCosTmpKeyReq zoneCosTmpKeyReq3 = new ZoneCosTmpKeyReq();
							((ZoneCosTmpKeyReq)(zoneCosTmpKeyReq3)).Type = ((int)<>8__1.type);
							ZoneCosTmpKeyReq zoneCosTmpKeyReq4 = zoneCosTmpKeyReq3;
							networkComponent2 = networkComponent3;
							num7 = 51384343;
							zoneCosTmpKeyReq2 = zoneCosTmpKeyReq4;
							num8 = 0;
							num9 = -117324750;
							num10 = -1;
							networkErrorHandle2 = <>c.<>9__3_0;
							if (networkErrorHandle2 == null)
							{
								networkErrorHandle = networkErrorHandle2;
								num6 = num10;
								num5 = num9;
								num4 = num8;
								zoneCosTmpKeyReq = zoneCosTmpKeyReq2;
								num3 = num7;
								networkComponent = networkComponent2;
								num2 = 8;
								continue;
							}
							goto IL_0360;
						}
						case 11:
							Log.LogWarning((string)("[CosTmpKey] NetworkComponent 为空，无法请求临时密钥"));
							cosTmpKeyInfo = null;
							break;
						case 1:
							obj5 = ((ZoneCosTmpKeyResp)(zoneCosTmpKeyResp)).Info;
							goto IL_0396;
						case 12:
							networkComponent3 = (NetworkComponent)obj3;
							num2 = ((networkComponent3 == null) ? 11 : 16);
							continue;
						case 17:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<CosTmpKeyInfo>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCosTmpKeyResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							networkComponent2 = networkComponent;
							num7 = num3;
							zoneCosTmpKeyReq2 = zoneCosTmpKeyReq;
							num8 = num4;
							num9 = num5;
							num10 = num6;
							networkErrorHandle2 = (<>c.<>9__3_0 = (NET_ERROR_TYPE _) =>
							{
							});
							goto IL_0360;
						case 2:
							eTTask = (ETTask<NetworkResult<ZoneCosTmpKeyResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0093;
						case 6:
							obj5 = null;
							goto IL_0396;
						case 15:
							Log.LogWarning((string)(ZString.Format((string)("[CosTmpKey] type={0} 请求失败, ErrorCode={1}"), (EnumZoneCosTmpKeyType)((int)<>8__1.type), (((NetworkResult<ZoneCosTmpKeyResp>*)((nint)(&networkResult)))->ErrorCode))));
							cosTmpKeyInfo = null;
							break;
						case 0:
							networkResult = ((ETTask<NetworkResult<ZoneCosTmpKeyResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneCosTmpKeyResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 9 : 15);
							continue;
						case 10:
							obj4 = obj;
							Log.LogWarning((string)(ZString.Format((string)("[CosTmpKey] type={0} 响应 Info 为空"), (EnumZoneCosTmpKeyType)((int)<>8__1.type))));
							goto IL_03b2;
						case 7:
							obj2 = null;
							goto IL_0338;
						case 5:
							obj2 = ((Entity)(scene)).GetComponent<NetworkComponent>();
							goto IL_0338;
						case 14:
							{
								cosTmpKeyInfo = (CosTmpKeyInfo)obj;
								break;
							}
							IL_0338:
							obj3 = obj2;
							num2 = 12;
							continue;
							IL_03b2:
							obj = obj4;
							num2 = 14;
							continue;
							IL_0093:
							num2 = 0;
							continue;
							IL_0396:
							obj6 = obj5;
							num2 = 4;
							continue;
							IL_0360:
							networkErrorHandle = networkErrorHandle2;
							num6 = num10;
							num5 = num9;
							num4 = num8;
							zoneCosTmpKeyReq = zoneCosTmpKeyReq2;
							num3 = num7;
							networkComponent = networkComponent2;
							num2 = 13;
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder<CosTmpKeyInfo>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				((ETAsyncTaskMethodBuilder<CosTmpKeyInfo>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((CosTmpKeyInfo)(cosTmpKeyInfo));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<CosTmpKeyInfo>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const double RequestTimeout = 5.0;

		public static void Start(Scene clientScene)
		{
			int num = 1;
			<>c__DisplayClass1_0 obj = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass1_0();
					obj.clientScene = clientScene;
					num = ((obj.clientScene != null) ? 0 : 2);
					break;
				case 2:
					Log.LogError((string)("[CosTmpKey] Start 收到空 clientScene，COS 上传不可用"));
					return;
				case 0:
					CosTmpKeyService.Clear();
					CosTmpKeyService.Fetcher = obj.<Start>b__0;
					return;
				}
			}
		}

		public static void Stop()
		{
			CosTmpKeyService.Fetcher = null;
			CosTmpKeyService.Clear();
		}

		[AsyncStateMachine(typeof(<RequestAsync>d__3))]
		private unsafe static ETTask<CosTmpKeyInfo> RequestAsync(Scene clientScene, EnumZoneCosTmpKeyType type)
		{
			<RequestAsync>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<CosTmpKeyInfo>.Create();
			obj.clientScene = clientScene;
			obj.type = type;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<CosTmpKeyInfo>*)((nint)(&obj.<>t__builder)))->Start(ref *(CosTmpKeyHandle.<RequestAsync>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<CosTmpKeyInfo>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
