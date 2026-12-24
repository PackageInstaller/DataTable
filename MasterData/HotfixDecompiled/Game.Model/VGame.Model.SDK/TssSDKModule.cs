namespace VGame.Model.SDK
{
	public sealed class TssSDKModule : SDKModuleBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <FlushPendingAsync>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TssSDKModule <>4__this;

			private Func<string, ETTask<bool>> <sender>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TssSDKModule tssSDKModule = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_0118;
					}
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						default:
							if (tssSDKModule._isFlushing)
							{
								goto end_IL_0037;
							}
							num2 = 3;
							continue;
						case 4:
							Log.LogError((string)(ZString.Format((string)("[Tss] AntiDataSender 未注入，{0} 条 anti_data 无法上报（检查 Function 层上报入口是否已启动）"), (tssSDKModule._pendingAntiData.Count))));
							goto end_IL_0037;
						case 2:
							tssSDKModule._isFlushing = (byte)(1) != 0;
							break;
						case 1:
							if (tssSDKModule._pendingAntiData.Count > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 4;
								continue;
							}
							goto end_IL_0037;
						case 3:
							<sender>5__2 = AntiDataSender;
							num2 = ((<sender>5__2 == null) ? 1 : 2);
							continue;
						}
						goto IL_0118;
						continue;
						end_IL_0037:
						break;
					}
					goto end_IL_002b;
					IL_0118:
					try
					{
						if (num == 0)
						{
							goto IL_0150;
						}
						goto IL_0330;
						IL_0330:
						num2 = 1;
						goto IL_0296;
						IL_0296:
						while (true)
						{
							switch (num2)
							{
							case 0:
								break;
							default:
								Log.LogWarning((string)(ZString.Format((string)("[Tss] 上报 anti_data 失败，待补发 {0} 条"), (tssSDKModule._pendingAntiData.Count))));
								goto end_IL_0118;
							case 2:
								goto IL_02ec;
							case 1:
								if (tssSDKModule._reporting)
								{
									num2 = 2;
									continue;
								}
								goto end_IL_0118;
							}
							break;
						}
						tssSDKModule._pendingAntiData.Dequeue();
						goto IL_0330;
						IL_02ec:
						string arg = default;
						if (tssSDKModule._pendingAntiData.Count > 0)
						{
							switch (0)
							{
							}
							arg = tssSDKModule._pendingAntiData.Peek();
							goto IL_0150;
						}
						goto end_IL_0118;
						IL_0150:
						bool flag;
						try
						{
							num2 = ((num != 0) ? 3 : 0);
							ETTask<bool> eTTask = default;
							while (true)
							{
								switch (num2)
								{
								case 0:
									eTTask = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_01eb;
								case 1:
									num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
									return;
								default:
									eTTask = ((ETTask<bool>)(<sender>5__2(arg))).GetAwaiter();
									if (!((ETTask<bool>)(eTTask)).IsCompleted)
									{
										num2 = 1;
										continue;
									}
									goto IL_01eb;
								case 2:
									{
										flag = ((ETTask<bool>)(eTTask)).GetResult();
										break;
									}
									IL_01eb:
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
							default:
							{
								Exception ex2 = ex;
								Log.LogError((string)(ZString.Format((string)("[Tss] 上报 anti_data 异常: {0}"), (string)(ex2.Message))));
								break;
							}
							}
							goto end_IL_0118;
						}
						num2 = (flag ? 0 : 3);
						goto IL_0296;
						end_IL_0118:;
					}
					finally
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									goto IL_0356;
								}
								break;
							case 1:
								tssSDKModule._isFlushing = (byte)(0) != 0;
								break;
							}
							break;
							IL_0356:
							num2 = 1;
						}
					}
					end_IL_002b:;
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					<sender>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<sender>5__2 = null;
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

		private const float ReportIntervalSeconds = 5f;

		private const int MaxReportDataLength = 1024;

		private const int MaxCoreDataLength = 128;

		private const int MaxPendingCount = 64;

		private bool _reporting;

		private float _lastReportTime;

		private readonly Queue<string> _pendingAntiData = new Queue<string>();

		private bool _isFlushing;

		private static int TssGameId = 714456880;

		public static Func<string, ETTask<bool>> AntiDataSender;

		public override string ModuleName => "Tss";

		public override void Initialize(Scene scene)
		{
			((SDKModuleBase)(this)).Initialize((Scene)(scene));
			((TssSDKModule)(this)).InitTss();
		}

		public override void Dispose()
		{
			((TssSDKModule)(this)).StopReport();
			((SDKModuleBase)(this)).Dispose();
		}

		public void InitTss()
		{
			TssSDK.Init((TssGameId));
			Log.LogInfo((string)(ZString.Format((string)("[Tss] SDK 已初始化, gameId={0}"), (TssGameId))));
		}

		public void OnLoginSuccess(string openId, int channelType)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.LogWarning((string)("[Tss] OnLoginSuccess 收到空 openId，跳过 SetUserInfo（上报数据将无法关联到玩家）"));
					return;
				default:
					num = ((!string.IsNullOrEmpty(openId)) ? 1 : 0);
					break;
				case 1:
				{
					TssSDKEntryType tssSDKEntryType = TssSDKModule.ToEntryType((channelType));
					TssSDK.SetUserInfo(((int)tssSDKEntryType), (string)(openId));
					Log.LogInfo((string)(ZString.Format((string)("[Tss] 渠道登录信息已下发 SDK: openId={0}, entryType={1}"), (string)(TssSDKModule.MaskId((string)(openId))), (TssSDKEntryType)((int)tssSDKEntryType))));
					return;
				}
				}
			}
		}

		public void Logout()
		{
			((TssSDKModule)(this)).StopReport();
			int count = _pendingAntiData.Count;
			_pendingAntiData.Clear();
			TssSDK.Ioctl((18), (string)("Logout"));
			Log.LogInfo((string)(ZString.Format((string)("[Tss] 已登出并清空上行缓存, 丢弃待补发 {0} 条"), (count))));
		}

		public void OnApplicationQuit()
		{
			((TssSDKModule)(this)).StopReport();
		}

		public unsafe void OnRecvServerData(string antiData)
		{
			int num = 3;
			byte[] array = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					Log.LogError((string)(ZString.Format((string)("[Tss] 下行 anti_data 解码失败，长度={0}"), (antiData.Length))));
					return;
				case 0:
					num = ((!TssSDKModule.TryDecodeAntiData((string)(antiData), out *(byte[]*)((UIntPtr)(&array)))) ? 1 : 2);
					continue;
				case 2:
					((TssSDKModule)(this)).OnRecvServerData((array));
					return;
				}
				if (string.IsNullOrEmpty(antiData))
				{
					return;
				}
				num = 0;
			}
		}

		public void OnRecvServerData(byte[] data)
		{
			if (data == null)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (data.Length != 0)
					{
						break;
					}
					return;
				case 0:
					TssSDK.OnRecvData((data));
					return;
				}
				num = 0;
			}
		}

		public void StartReport()
		{
			_reporting = (byte)(1) != 0;
			_lastReportTime = ExprUtility.Subtract((ET.Game.realtimeSinceStartup), (-2146324607));
			Log.LogInfo((string)(ZString.Format((string)("[Tss] 反外挂数据上报已开启，待补发 {0} 条"), (_pendingAntiData.Count))));
		}

		public void StopReport()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_reporting)
					{
						return;
					}
					break;
				case 1:
					_reporting = (byte)(0) != 0;
					Log.LogInfo((string)(ZString.Format((string)("[Tss] 反外挂数据上报已停止，残留待补发 {0} 条"), (_pendingAntiData.Count))));
					return;
				}
				num = 1;
			}
		}

		public void TickReport()
		{
			float realtimeSinceStartup = default;
						goto __obf_state_1232_default;
			__obf_state_1232_default:
				if (_reporting)
				{
					goto __obf_state_1232_1;
				}
				return;
			__obf_state_1232_1:
				realtimeSinceStartup = ET.Game.realtimeSinceStartup;
				if (!(ExprUtility.Subtract((realtimeSinceStartup), (_lastReportTime)) < -2146324607))
				{
					goto __obf_state_1232_0;
				}
				return;
			__obf_state_1232_0:
				_lastReportTime = realtimeSinceStartup;
				((TssSDKModule)(this)).CollectReportData();
				((ETTask)(((TssSDKModule)(this)).FlushPendingAsync())).Coroutine();
				return;


		}

		private void CollectReportData()
		{
			int num = 2;
			byte[] array = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((array.Length <= ExprUtility.Xor((-188772189), (-188771165))) ? 4 : 1);
					continue;
				case 0:
					if (array.Length == 0)
					{
						return;
					}
					num = 3;
					continue;
				case 1:
					Log.LogWarning((string)(ZString.Format((string)("[Tss] 上行 anti_data 长度异常({0})，丢弃"), (array.Length))));
					return;
				case 4:
					((TssSDKModule)(this)).EnqueueAntiData((string)(Convert.ToBase64String(array)));
					return;
				}
				array = TssSDK.GetReportData();
				if (array != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void EnqueueAntiData(string antiData)
		{
						goto __obf_state_1233_default;
			__obf_state_1233_0:
				_pendingAntiData.Dequeue();
				Log.LogWarning((string)(ZString.Format((string)("[Tss] 上行缓存已满({0})，丢弃最旧的一条 anti_data"), (64))));
				goto IL_0079;
			__obf_state_1233_2:
				if (_pendingAntiData.Count >= 64)
				{
					goto __obf_state_1233_0;
				}
				goto IL_0079;
			__obf_state_1233_default:
				if (string.IsNullOrEmpty(antiData))
				{
					return;
				}
				goto __obf_state_1233_2;
			__obf_state_1233_1:
				{
					_pendingAntiData.Enqueue(antiData);
					return;
				}
			IL_0079:
				goto __obf_state_1233_1;


		}

		[AsyncStateMachine(typeof(<FlushPendingAsync>d__25))]
		private unsafe ETTask FlushPendingAsync()
		{
			<FlushPendingAsync>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(TssSDKModule.<FlushPendingAsync>d__25*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public string GetCoreReportData()
		{
			byte[] array = default;
						goto __obf_state_1234_default;
			__obf_state_1234_0:
				if (array.Length != 0)
				{
					goto __obf_state_1234_2;
				}
				goto IL_0026;
			__obf_state_1234_2:
				if (array.Length <= 128)
				{
					goto __obf_state_1234_3;
				}
				return string.Empty;
			__obf_state_1234_default:
				array = TssSDK.GetReportData2();
				if (array != null)
				{
					goto __obf_state_1234_0;
				}
				goto IL_0026;
			__obf_state_1234_3:
				{
					return Encoding.ASCII.GetString(array);
				}
			IL_0026:
				return string.Empty;


		}

		private static bool TryDecodeAntiData(string antiData, out byte[] data)
		{
			switch (0)
			{
			default:
				data = null;
				try
				{
					int num = 1;
					int result = default;
					while (true)
					{
						int num2;
						switch (num)
						{
						case 3:
							num2 = 0;
							goto IL_0089;
						case 2:
							num2 = (((nuint)data.LongLength > (nuint)ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
							goto IL_0089;
						default:
							data = Convert.FromBase64String(antiData);
							num = ((data != null) ? 2 : 3);
							break;
						case 0:
							{
								return (byte)result != 0;
							}
							IL_0089:
							result = num2;
							num = 0;
							break;
						}
					}
				}
				catch (FormatException)
				{
					return 0 switch
					{
						_ => (byte)(0) != 0, 
					};
				}
			}
		}

		private static string MaskId(string id)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((id.Length <= 6) ? 3 : 0);
					continue;
				case 3:
					return ZString.Concat((string)(id.Substring(ExprUtility.Multiply((-1691519837), (0)), 1)), (string)("***"));
				case 0:
					return ZString.Concat((string)(id.Substring(0, 3)), (string)("***"), (string)(id.Substring(id.Length - 3)), (string)("(len="), (id.Length), (string)(")"));
				}
				if (string.IsNullOrEmpty(id))
				{
					return "<empty>";
				}
				num = 2;
			}
		}

		private static TssSDKEntryType ToEntryType(int channelType)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (TssSDKEntryType)(1);
				case 1:
					num = ((channelType != 2) ? 2 : 0);
					continue;
				case 2:
					return (TssSDKEntryType)(99);
				}
				if (channelType == ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					return (TssSDKEntryType)2;
				}
				num = 1;
			}
		}

		public static bool IsEmulator()
		{
			int num = 0;
			int result = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (uint)result > (uint)(0);
				case 2:
					return (byte)(0) != 0;
				}
				num = (int.TryParse(TssSDK.Ioctl((10), (string)("IsEmulator")), out result) ? 1 : 2);
			}
		}

		public static void EnableGameReport()
		{
			TssSDK.EnableGameReport();
		}
	}
}
