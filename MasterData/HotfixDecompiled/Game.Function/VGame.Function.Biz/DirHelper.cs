namespace VGame.Function.Biz
{
	public static class DirHelper
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ConnectDirAsync>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<(int, string)> <>t__builder;

			public string url;

			public Scene clientScene;

			public ChannelType platform;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				(int, string) tuple;
				try
				{
					int num2 = ((num != 0) ? 0 : 7);
					ETTask<(int, string)> eTTask = default;
					DirSession dirSession = default;
					while (true)
					{
						switch (num2)
						{
						default:
							num2 = (string.IsNullOrEmpty(url) ? 1 : 5);
							continue;
						case 9:
							tuple = (-1, "DirSession 未注册");
							break;
						case 4:
							eTTask = ((ETTask<(int, string)>)(((DirSession)(dirSession)).ConnectAsync((ChannelType)((int)platform), (string)(url)))).GetAwaiter();
							if (!((ETTask<(int, string)>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00da;
						case 1:
							tuple = (-1, "Dir Url 为空");
							break;
						case 2:
							dirSession = ((Entity)(clientScene)).GetComponent<DirSession>();
							num2 = ((dirSession == null) ? 9 : 4);
							continue;
						case 5:
							if (!url.StartsWith("tcp://"))
							{
								num2 = 8;
								continue;
							}
							goto IL_0120;
						case 8:
							url = ZString.Concat((string)("tcp://"), (string)(url));
							goto IL_0120;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<(int, string)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<(int, string)>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							eTTask = (ETTask<(int, string)>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00da;
						case 3:
							{
								tuple = ((ETTask<(int, string)>)(eTTask)).GetResult();
								break;
							}
							IL_0120:
							num2 = 2;
							continue;
							IL_00da:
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
					((ETAsyncTaskMethodBuilder<(int, string)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<(int, string)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((tuple));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<(int, string)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnterZoneAsync>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<NetworkResult<DirCSEnterZoneResp>> <>t__builder;

			public Scene clientScene;

			public int zoneId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NetworkResult<DirCSEnterZoneResp> networkResult;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask<NetworkResult<DirCSEnterZoneResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<NetworkResult<DirCSEnterZoneResp>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<DirCSEnterZoneResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							eTTask = (ETTask<NetworkResult<DirCSEnterZoneResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004f;
						default:
						{
							NetworkComponent networkComponent = ((Entity)(clientScene)).GetComponent<NetworkComponent>();
							DirCSEnterZoneReq dirCSEnterZoneReq = new DirCSEnterZoneReq();
							((DirCSEnterZoneReq)(dirCSEnterZoneReq)).ZoneId = (zoneId);
							((DirCSEnterZoneReq)(dirCSEnterZoneReq)).ClientVersion = (DirHelper.GetClientVersion());
							((DirCSEnterZoneReq)(dirCSEnterZoneReq)).ClientResVersion = (DirHelper.GetClientResVersion());
							DirCSEnterZoneReq dirCSEnterZoneReq2 = dirCSEnterZoneReq;
							eTTask = ((ETTask<NetworkResult<DirCSEnterZoneResp>>)(((NetworkComponent)(networkComponent)).SendAsync<DirCSEnterZoneResp>(((uint)134221827), (IMsg)(dirCSEnterZoneReq2), (((byte)(1))) != 0, (-652000555), (ExprUtility.Xor((-2097817526), (-2097817525))), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<DirCSEnterZoneResp>>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_004f;
						}
						case 1:
							{
								networkResult = ((ETTask<NetworkResult<DirCSEnterZoneResp>>)(eTTask)).GetResult();
								break;
							}
							IL_004f:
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
					((ETAsyncTaskMethodBuilder<NetworkResult<DirCSEnterZoneResp>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<NetworkResult<DirCSEnterZoneResp>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((networkResult));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<NetworkResult<DirCSEnterZoneResp>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GetAllZoneListAsync>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<(int errCode, string errMsg)> <>t__builder;

			public List<DirZoneInfo> result;

			public List<DirZoneInfo> regZones;

			public Scene clientScene;

			private int <begin>5__2;

			private int <loop>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				(int, string) tuple;
				try
				{
					int num2 = ((num == 0) ? 31 : 8);
					int num7 = default;
					DirCSGetListResp dirCSGetListResp3 = default;
					int num14 = default;
					NetworkResult<DirCSGetListResp> networkResult = default;
					DirCSGetListResp dirCSGetListResp4 = default;
					int num5 = default;
					int num6 = default;
					DirCSGetListResp dirCSGetListResp = default;
					ETTask<NetworkResult<DirCSGetListResp>> eTTask = default;
					int num10 = default;
					object obj4 = default;
					object obj = default;
					int? num13 = default;
					List<DirZoneInfo> list2 = default;
					RetInfo retInfo4 = default;
					RetInfo retInfo = default;
					while (true)
					{
						int num8;
						object obj2;
						int? num3;
						int num11;
						int num9;
						object obj3;
						switch (num2)
						{
						case 21:
							num8 = num7;
							obj2 = "GetZoneList 失败";
							goto IL_068c;
						case 26:
							if (((RepeatedField<DirZoneInfo>)(((DirCSGetListResp)(dirCSGetListResp3)).ZoneInfo)).Count >= 20)
							{
								num2 = 37;
								continue;
							}
							goto IL_02d4;
						case 37:
							<begin>5__2 += ((RepeatedField<DirZoneInfo>)(((DirCSGetListResp)(dirCSGetListResp3)).ZoneInfo)).Count;
							goto IL_02bc;
						case 30:
							num3 = null;
							goto IL_0610;
						case 27:
						{
							int num15 = num14;
							DirCSGetListResp dirCSGetListResp5 = ((NetworkResult<DirCSGetListResp>*)((nint)(&networkResult)))->Data;
							if (dirCSGetListResp5 == null)
							{
								dirCSGetListResp4 = dirCSGetListResp5;
								num5 = num15;
								num2 = 32;
							}
							else
							{
								dirCSGetListResp4 = dirCSGetListResp5;
								num5 = num15;
								num2 = 7;
							}
							continue;
						}
						case 5:
							num11 = ((NetworkResult<DirCSGetListResp>*)((nint)(&networkResult)))->ErrorCode;
							goto IL_061e;
						case 24:
							num9 = num6;
							obj3 = null;
							goto IL_066c;
						case 32:
							num9 = num5;
							obj3 = null;
							goto IL_066c;
						case 14:
							if (regZones != null)
							{
								num2 = 18;
								continue;
							}
							goto IL_023f;
						case 19:
						{
							DirCSGetListResp dirCSGetListResp2 = ((NetworkResult<DirCSGetListResp>*)((nint)(&networkResult)))->Data;
							if (dirCSGetListResp2 == null)
							{
								dirCSGetListResp = dirCSGetListResp2;
								num2 = 30;
							}
							else
							{
								dirCSGetListResp = dirCSGetListResp2;
								num2 = 33;
							}
							continue;
						}
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<(int, string)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<DirCSGetListResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 31:
							eTTask = (ETTask<NetworkResult<DirCSGetListResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0450;
						case 28:
							regZones.AddRange(((DirCSGetListResp)(dirCSGetListResp3)).RegZones);
							goto IL_023f;
						case 13:
						{
							int num16 = <loop>5__3;
							<loop>5__3 = num16 + ExprUtility.Xor((-2097817526), (-2097817525));
							if (num16 >= 64)
							{
								goto IL_02d4;
							}
							num2 = 9;
							continue;
						}
						case 18:
							if (((DirCSGetListResp)(dirCSGetListResp3)).RegZones != null)
							{
								num2 = 28;
								continue;
							}
							goto IL_023f;
						case 15:
							result.AddRange(((DirCSGetListResp)(dirCSGetListResp3)).ZoneInfo);
							goto IL_0513;
						case 16:
							if (((DirCSGetListResp)(dirCSGetListResp3)).ZoneInfo != null)
							{
								num2 = 26;
								continue;
							}
							goto IL_02d4;
						case 25:
							dirCSGetListResp3 = ((NetworkResult<DirCSGetListResp>*)((nint)(&networkResult)))->Data;
							if (((DirCSGetListResp)(dirCSGetListResp3)).ZoneInfo != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_0513;
						case 29:
							tuple = (-1, "result 列表为空");
							break;
						case 17:
							num8 = num10;
							obj2 = obj4;
							if (obj2 == null)
							{
								obj = obj2;
								num7 = num8;
								num2 = 21;
								continue;
							}
							goto IL_068c;
						case 34:
						{
							int? num12 = num13;
							if (num12.HasValue)
							{
								num11 = num12.GetValueOrDefault();
								goto IL_061e;
							}
							num2 = 5;
							continue;
						}
						case 0:
							list2.Clear();
							goto case 10;
						case 20:
							num9 = num6;
							obj3 = ((RetInfo)(retInfo4)).RetMsg;
							goto IL_066c;
						case 9:
							eTTask = ((ETTask<NetworkResult<DirCSGetListResp>>)(DirHelper.GetZoneListPageAsync((Scene)(clientScene), (<begin>5__2), (ExprUtility.Multiply((-875938825), (1760768908)))))).GetAwaiter();
							if (!((ETTask<NetworkResult<DirCSGetListResp>>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0450;
						default:
							num2 = ((result == null) ? 29 : 35);
							continue;
						case 11:
						{
							int item = num7;
							string item2 = (string)obj;
							tuple = (item, item2);
							break;
						}
						case 6:
							num3 = null;
							goto IL_0610;
						case 4:
							if (((RepeatedField<DirZoneInfo>)(((DirCSGetListResp)(dirCSGetListResp3)).ZoneInfo)).Count > 0)
							{
								num2 = 15;
								continue;
							}
							goto IL_0513;
						case 7:
						{
							int num4 = num5;
							RetInfo retInfo3 = ((DirCSGetListResp)(dirCSGetListResp4)).RetInfo;
							if (retInfo3 == null)
							{
								retInfo4 = retInfo3;
								num6 = num4;
								num2 = 24;
							}
							else
							{
								retInfo4 = retInfo3;
								num6 = num4;
								num2 = 20;
							}
							continue;
						}
						case 23:
							if (<loop>5__3 == (1))
							{
								num2 = 14;
								continue;
							}
							goto IL_023f;
						case 12:
							if (((NetworkResult<DirCSGetListResp>*)((nint)(&networkResult)))->Data != null)
							{
								num2 = 25;
								continue;
							}
							goto IL_0392;
						case 10:
							num2 = 1;
							continue;
						case 22:
							networkResult = ((ETTask<NetworkResult<DirCSGetListResp>>)(eTTask)).GetResult();
							if (((NetworkResult<DirCSGetListResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 12;
								continue;
							}
							goto IL_0392;
						case 1:
							<begin>5__2 = ExprUtility.Xor((-2097817526), (-2097817525));
							<loop>5__3 = 0;
							goto IL_02bc;
						case 33:
						{
							RetInfo retInfo2 = ((DirCSGetListResp)(dirCSGetListResp)).RetInfo;
							if (retInfo2 == null)
							{
								retInfo = retInfo2;
								num2 = 6;
							}
							else
							{
								retInfo = retInfo2;
								num2 = 36;
							}
							continue;
						}
						case 35:
						{
							result.Clear();
							List<DirZoneInfo> list = regZones;
							if (list == null)
							{
								list2 = list;
								num2 = 10;
							}
							else
							{
								list2 = list;
								num2 = 0;
							}
							continue;
						}
						case 36:
							num3 = ((RetInfo)(retInfo)).RetCode;
							goto IL_0610;
						case 2:
							{
								tuple = (0, string.Empty);
								break;
							}
							IL_0450:
							num2 = 22;
							continue;
							IL_02bc:
							num2 = 13;
							continue;
							IL_0392:
							num2 = 19;
							continue;
							IL_068c:
							obj = obj2;
							num7 = num8;
							num2 = 11;
							continue;
							IL_023f:
							num2 = 16;
							continue;
							IL_066c:
							obj4 = obj3;
							num10 = num9;
							num2 = 17;
							continue;
							IL_061e:
							num14 = num11;
							num2 = 27;
							continue;
							IL_02d4:
							num2 = 2;
							continue;
							IL_0513:
							num2 = 23;
							continue;
							IL_0610:
							num13 = num3;
							num2 = 34;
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
					((ETAsyncTaskMethodBuilder<(int, string)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<(int, string)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((tuple));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<(int, string)>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GetZoneInfoAsync>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<NetworkResult<DirCSGetInfoResp>> <>t__builder;

			public Scene clientScene;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NetworkResult<DirCSGetInfoResp> networkResult;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask<NetworkResult<DirCSGetInfoResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							NetworkComponent networkComponent = ((Entity)(clientScene)).GetComponent<NetworkComponent>();
							DirCSGetInfoReq dirCSGetInfoReq = new DirCSGetInfoReq();
							((DirCSGetInfoReq)(dirCSGetInfoReq)).ClientVersion = (DirHelper.GetClientVersion());
							DirCSGetInfoReq dirCSGetInfoReq2 = dirCSGetInfoReq;
							eTTask = ((ETTask<NetworkResult<DirCSGetInfoResp>>)(((NetworkComponent)(networkComponent)).SendAsync<DirCSGetInfoResp>(((uint)134221825), (IMsg)(dirCSGetInfoReq2), (((byte)(1))) != 0, (-652000555), (1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<DirCSGetInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00d3;
						}
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<NetworkResult<DirCSGetInfoResp>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<DirCSGetInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							eTTask = (ETTask<NetworkResult<DirCSGetInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d3;
						case 3:
							{
								networkResult = ((ETTask<NetworkResult<DirCSGetInfoResp>>)(eTTask)).GetResult();
								break;
							}
							IL_00d3:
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
					((ETAsyncTaskMethodBuilder<NetworkResult<DirCSGetInfoResp>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<NetworkResult<DirCSGetInfoResp>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((networkResult));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<NetworkResult<DirCSGetInfoResp>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GetZoneListPageAsync>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<NetworkResult<DirCSGetListResp>> <>t__builder;

			public Scene clientScene;

			public int begin;

			public int num;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NetworkResult<DirCSGetListResp> networkResult;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask<NetworkResult<DirCSGetListResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask<NetworkResult<DirCSGetListResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_005e;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<NetworkResult<DirCSGetListResp>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<DirCSGetListResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							NetworkComponent networkComponent = ((Entity)(clientScene)).GetComponent<NetworkComponent>();
							DirCSGetListReq dirCSGetListReq = new DirCSGetListReq();
							((DirCSGetListReq)(dirCSGetListReq)).ListBegin = (begin);
							((DirCSGetListReq)(dirCSGetListReq)).ZoneNum = (this.num);
							((DirCSGetListReq)(dirCSGetListReq)).ClientVersion = (DirHelper.GetClientVersion());
							DirCSGetListReq dirCSGetListReq2 = dirCSGetListReq;
							eTTask = ((ETTask<NetworkResult<DirCSGetListResp>>)(((NetworkComponent)(networkComponent)).SendAsync<DirCSGetListResp>(((uint)134221826), (IMsg)(dirCSGetListReq2), (((byte)(1))) != 0, (-652000555), (1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<DirCSGetListResp>>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_005e;
						}
						case 3:
							{
								networkResult = ((ETTask<NetworkResult<DirCSGetListResp>>)(eTTask)).GetResult();
								break;
							}
							IL_005e:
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
					((ETAsyncTaskMethodBuilder<NetworkResult<DirCSGetListResp>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<NetworkResult<DirCSGetListResp>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((networkResult));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<NetworkResult<DirCSGetListResp>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const int ZONE_LIST_PAGE_SIZE = 20;

		[AsyncStateMachine(typeof(<ConnectDirAsync>d__1))]
		public unsafe static ETTask<(int, string)> ConnectDirAsync(Scene clientScene, ChannelType platform, string url)
		{
			<ConnectDirAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<(int, string)>.Create();
			obj.clientScene = clientScene;
			obj.platform = platform;
			obj.url = url;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<(int, string)>*)((nint)(&obj.<>t__builder)))->Start(ref *(DirHelper.<ConnectDirAsync>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<(int, string)>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void DisconnectDir(Scene clientScene)
		{
			object obj;
			if (clientScene == null)
			{
				obj = null;
				goto IL_0046;
			}
			int num = 0;
			goto IL_0008;
			IL_0008:
			object obj4 = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 3:
				{
					object obj3 = obj4;
					if (obj3 == null)
					{
						obj2 = obj3;
						num = 2;
					}
					else
					{
						obj2 = obj3;
						num = 1;
					}
					continue;
				}
				case 1:
					((DirSession)(obj2)).Stop();
					return;
				}
				break;
			}
			obj = ((Entity)(clientScene)).GetComponent<DirSession>();
			goto IL_0046;
			IL_0046:
			obj4 = obj;
			num = 3;
			goto IL_0008;
		}

		public static bool IsDirConnected(Scene clientScene)
		{
			object obj;
			if (clientScene == null)
			{
				obj = null;
				goto IL_0060;
			}
			int num = 3;
			goto IL_0008;
			IL_0008:
			DirSession dirSession = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((DirSession)(dirSession)).IsConnected();
				case 2:
					dirSession = (DirSession)obj2;
					num = ((dirSession == null) ? 1 : 0);
					continue;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				break;
			}
			obj = ((Entity)(clientScene)).GetComponent<DirSession>();
			goto IL_0060;
			IL_0060:
			obj2 = obj;
			num = 2;
			goto IL_0008;
		}

		[AsyncStateMachine(typeof(<GetZoneInfoAsync>d__4))]
		public unsafe static ETTask<NetworkResult<DirCSGetInfoResp>> GetZoneInfoAsync(Scene clientScene)
		{
			<GetZoneInfoAsync>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<NetworkResult<DirCSGetInfoResp>>.Create();
			obj.clientScene = clientScene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<NetworkResult<DirCSGetInfoResp>>*)((nint)(&obj.<>t__builder)))->Start(ref *(DirHelper.<GetZoneInfoAsync>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<NetworkResult<DirCSGetInfoResp>>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GetZoneListPageAsync>d__5))]
		public unsafe static ETTask<NetworkResult<DirCSGetListResp>> GetZoneListPageAsync(Scene clientScene, int begin, int num)
		{
			<GetZoneListPageAsync>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<NetworkResult<DirCSGetListResp>>.Create();
			obj.clientScene = clientScene;
			obj.begin = begin;
			obj.num = num;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<NetworkResult<DirCSGetListResp>>*)((nint)(&obj.<>t__builder)))->Start(ref *(DirHelper.<GetZoneListPageAsync>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<NetworkResult<DirCSGetListResp>>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GetAllZoneListAsync>d__6))]
		public unsafe static ETTask<(int errCode, string errMsg)> GetAllZoneListAsync(Scene clientScene, List<DirZoneInfo> result, List<DirZoneInfo> regZones = null)
		{
			<GetAllZoneListAsync>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<(int, string)>.Create();
			obj.clientScene = clientScene;
			obj.result = result;
			obj.regZones = regZones;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<(int, string)>*)((nint)(&obj.<>t__builder)))->Start(ref *(DirHelper.<GetAllZoneListAsync>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<(int, string)>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnterZoneAsync>d__7))]
		public unsafe static ETTask<NetworkResult<DirCSEnterZoneResp>> EnterZoneAsync(Scene clientScene, int zoneId)
		{
			<EnterZoneAsync>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<NetworkResult<DirCSEnterZoneResp>>.Create();
			obj.clientScene = clientScene;
			obj.zoneId = zoneId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<NetworkResult<DirCSEnterZoneResp>>*)((nint)(&obj.<>t__builder)))->Start(ref *(DirHelper.<EnterZoneAsync>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<NetworkResult<DirCSEnterZoneResp>>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static uint GetClientVersion()
		{
			return (uint)VersionUtil.toSimpleVersion((string)(VersionManager.AppVersion));
		}

		private static uint GetClientResVersion()
		{
			string text;
			if (VersionManager.Instance == null)
			{
				text = "0.0.0.0";
				goto IL_0041;
			}
			int num = 1;
			goto IL_0008;
			IL_0008:
			object obj = default;
			switch (num)
			{
			case 0:
				return (uint)VersionUtil.toSimpleVersion((string)(obj));
			}
			text = ((VersionManager)(VersionManager.Instance)).ResVersion;
			goto IL_0041;
			IL_0041:
			obj = text;
			num = 0;
			goto IL_0008;
		}
	}
}
