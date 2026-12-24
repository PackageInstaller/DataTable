namespace VGame.Model.SDK
{
	public static class CosTmpKeyService
	{
		private sealed class Entry
		{
			public CosTmpKey Key;

			public bool Fetching;

			public long NextRetryAt;

			public readonly List<ETTask<CosTmpKey>> Waiters = new List<ETTask<CosTmpKey>>();
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <FetchAsync>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<CosTmpKey> <>t__builder;

			public EnumZoneCosTmpKeyType type;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CosTmpKey cosTmpKey2;
				try
				{
					int num2 = ((num == 0) ? 12 : 13);
					CosTmpKeyInfo cosTmpKeyInfo = default;
					Func<EnumZoneCosTmpKeyType, ETTask<CosTmpKeyInfo>> fetcher = default;
					ETTask<CosTmpKeyInfo> eTTask = default;
					string text = default;
					string text2 = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							if (!string.IsNullOrEmpty(((CosTmpKeyInfo)(cosTmpKeyInfo)).TmpSecretKey))
							{
								num2 = 7;
								continue;
							}
							goto IL_0109;
						case 3:
							cosTmpKey2 = null;
							break;
						default:
							fetcher = Fetcher;
							num2 = ((fetcher != null) ? 4 : 14);
							continue;
						case 2:
							if (!string.IsNullOrEmpty(((CosTmpKeyInfo)(cosTmpKeyInfo)).TmpSecretId))
							{
								num2 = 0;
								continue;
							}
							goto IL_0109;
						case 14:
							Log.LogError((string)("[CosTmpKey] Fetcher 未注入（尚未完成区服登录？），无法获取临时密钥"));
							cosTmpKey2 = null;
							break;
						case 11:
							Log.LogError((string)(ZString.Format((string)("[CosTmpKey] type={0} 返回字段缺失: hasId={1} hasKey={2} hasToken={3} region={4}"), (EnumZoneCosTmpKeyType)((int)type), ((((string.IsNullOrEmpty(((CosTmpKeyInfo)(cosTmpKeyInfo)).TmpSecretId) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0, ((((string.IsNullOrEmpty(((CosTmpKeyInfo)(cosTmpKeyInfo)).TmpSecretKey) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0, ((((string.IsNullOrEmpty(((CosTmpKeyInfo)(cosTmpKeyInfo)).Token) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0, (string)(((CosTmpKeyInfo)(cosTmpKeyInfo)).Region))));
							cosTmpKey2 = null;
							break;
						case 4:
							eTTask = ((ETTask<CosTmpKeyInfo>)(fetcher(type))).GetAwaiter();
							if (!((ETTask<CosTmpKeyInfo>)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_00fd;
						case 6:
							Log.LogError((string)(ZString.Format((string)("[CosTmpKey] type={0} path 格式非法: {1}"), (EnumZoneCosTmpKeyType)((int)type), (string)(((CosTmpKeyInfo)(cosTmpKeyInfo)).Path))));
							cosTmpKey2 = null;
							break;
						case 5:
							cosTmpKeyInfo = ((ETTask<CosTmpKeyInfo>)(eTTask)).GetResult();
							num2 = ((cosTmpKeyInfo == null) ? 3 : 2);
							continue;
						case 7:
							if (!string.IsNullOrEmpty(((CosTmpKeyInfo)(cosTmpKeyInfo)).Token))
							{
								num2 = 1;
								continue;
							}
							goto IL_0109;
						case 1:
							if (!string.IsNullOrEmpty(((CosTmpKeyInfo)(cosTmpKeyInfo)).Region))
							{
								num2 = 10;
								continue;
							}
							goto IL_0109;
						case 9:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<CosTmpKey>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<CosTmpKeyInfo>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 10:
							num2 = ((!CosTmpKeyService.TryParsePath((string)(((CosTmpKeyInfo)(cosTmpKeyInfo)).Path), out *(string*)((UIntPtr)(&text)), out *(string*)((UIntPtr)(&text2)))) ? 6 : 8);
							continue;
						case 12:
							eTTask = (ETTask<CosTmpKeyInfo>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fd;
						case 8:
							{
								CosTmpKey cosTmpKey = new CosTmpKey
								{
									TmpSecretId = ((CosTmpKeyInfo)(cosTmpKeyInfo)).TmpSecretId,
									TmpSecretKey = ((CosTmpKeyInfo)(cosTmpKeyInfo)).TmpSecretKey,
									Token = ((CosTmpKeyInfo)(cosTmpKeyInfo)).Token,
									Region = ((CosTmpKeyInfo)(cosTmpKeyInfo)).Region,
									ExpiredTime = (long)((CosTmpKeyInfo)(cosTmpKeyInfo)).ExpiredTime,
									Bucket = text,
									KeyPrefix = text2
								};
								Log.LogInfo((string)(ZString.Format((string)("[CosTmpKey] type={0} 获取成功 bucket={1} prefix={2} region={3} 剩余 {4}s"), (EnumZoneCosTmpKeyType)((int)type), (string)(text), (string)(text2), (string)(cosTmpKey.Region), (ExprUtility.Subtract((cosTmpKey.ExpiredTime), (ServerTimeUtil.GetCurrentUnixSeconds()))))));
								cosTmpKey2 = cosTmpKey;
								break;
							}
							IL_0109:
							num2 = 11;
							continue;
							IL_00fd:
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
					((ETAsyncTaskMethodBuilder<CosTmpKey>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<CosTmpKey>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((CosTmpKey)(cosTmpKey2));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<CosTmpKey>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GetAsync>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<CosTmpKey> <>t__builder;

			public EnumZoneCosTmpKeyType type;

			public bool forceRefresh;

			private Entry <entry>5__2;

			private CosTmpKey <key>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CosTmpKey cosTmpKey;
				try
				{
					int num2 = ((num == 0) ? 7 : 6);
					ETTask<CosTmpKey> eTTask2 = default;
					long num3 = default;
					ETTask<CosTmpKey>[] array = default;
					int num4 = default;
					Entry value = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							cosTmpKey = ((ETTask<CosTmpKey>)(eTTask2)).GetResult();
							goto end_IL_0030;
						case 5:
							if (<entry>5__2.Key.ExpiredTime - num3 > 60)
							{
								num2 = 9;
								continue;
							}
							goto IL_027a;
						case 11:
							<entry>5__2 = new Entry();
							_entries[type] = <entry>5__2;
							goto IL_02fa;
						case 7:
							eTTask2 = (ETTask<CosTmpKey>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0249;
						case 9:
							cosTmpKey = <entry>5__2.Key;
							goto end_IL_0030;
						case 1:
							Log.LogWarning((string)(ZString.Format((string)("[CosTmpKey] type={0} 处于失败退避期，剩余 {1}s"), (EnumZoneCosTmpKeyType)((int)type), (<entry>5__2.NextRetryAt - num3))));
							cosTmpKey = null;
							goto end_IL_0030;
						case 2:
							<entry>5__2.Fetching = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							<key>5__3 = null;
							break;
						case 10:
							if (!_entries.TryGetValue(type, out <entry>5__2))
							{
								num2 = 11;
								continue;
							}
							goto IL_02fa;
						case 13:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<CosTmpKey>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<CosTmpKey>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 4:
							num3 = ServerTimeUtil.GetCurrentUnixSeconds();
							if (!forceRefresh)
							{
								num2 = 14;
								continue;
							}
							goto IL_027a;
						case 0:
							num2 = ((!<entry>5__2.Fetching) ? 12 : 8);
							continue;
						case 12:
							num2 = ((num3 < <entry>5__2.NextRetryAt) ? 1 : 2);
							continue;
						case 14:
							if (<entry>5__2.Key != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_027a;
						case 8:
						{
							ETTask<CosTmpKey> eTTask = ETTask<CosTmpKey>.Create((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							<entry>5__2.Waiters.Add(eTTask);
							eTTask2 = ((ETTask<CosTmpKey>)(eTTask)).GetAwaiter();
							if (!((ETTask<CosTmpKey>)(eTTask2)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_0249;
						}
						default:
							{
								if (num != (1))
								{
									num2 = 10;
									continue;
								}
								break;
							}
							IL_0249:
							num2 = 3;
							continue;
							IL_02fa:
							num2 = 4;
							continue;
							IL_027a:
							num2 = 0;
							continue;
						}
						try
						{
							num2 = 2;
							while (true)
							{
								switch (num2)
								{
								case 3:
									eTTask2 = ((ETTask<CosTmpKey>)(CosTmpKeyService.FetchAsync((EnumZoneCosTmpKeyType)((int)type)))).GetAwaiter();
									if (!((ETTask<CosTmpKey>)(eTTask2)).IsCompleted)
									{
										num2 = 1;
										continue;
									}
									goto IL_03cb;
								default:
									num2 = ((num == (1)) ? 4 : 3);
									continue;
								case 1:
									num = (<>1__state = 1);
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder<CosTmpKey>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<CosTmpKey>*)((UIntPtr)(&eTTask2)), ref this);
									return;
								case 4:
									eTTask2 = (ETTask<CosTmpKey>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_03cb;
								case 0:
									{
										CosTmpKey cosTmpKey2 = ((ETTask<CosTmpKey>)(eTTask2)).GetResult();
										<key>5__3 = cosTmpKey2;
										break;
									}
									IL_03cb:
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
							default:
							{
								Exception ex2 = ex;
								Log.LogError((string)(ZString.Format((string)("[CosTmpKey] type={0} 拉取异常: {1}"), (EnumZoneCosTmpKeyType)((int)type), (Exception)(ex2))));
								break;
							}
							}
						}
						finally
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								case 0:
									<entry>5__2.Fetching = (byte)(0) != 0;
									break;
								default:
									if (num < 0)
									{
										num2 = 0;
										continue;
									}
									break;
								}
								break;
							}
						}
						num2 = 4;
						while (true)
						{
							switch (num2)
							{
							case 8:
								<key>5__3 = null;
								goto IL_0641;
							case 1:
								<entry>5__2.Key = <key>5__3;
								<entry>5__2.NextRetryAt = 0;
								goto IL_0641;
							case 6:
							{
								ETTask<CosTmpKey>[] array2 = <entry>5__2.Waiters.ToArray();
								<entry>5__2.Waiters.Clear();
								array = array2;
								num4 = 0;
								goto IL_0690;
							}
							case 9:
								if (num4 < array.Length)
								{
									num2 = 0;
									continue;
								}
								goto IL_0563;
							default:
								if (_entries.TryGetValue(type, out value))
								{
									num2 = 7;
									continue;
								}
								goto IL_05bb;
							case 5:
								num2 = ((<key>5__3 != null) ? 1 : 2);
								continue;
							case 7:
								if (value == <entry>5__2)
								{
									num2 = 5;
									continue;
								}
								goto IL_05bb;
							case 0:
								((ETTask<CosTmpKey>)(array[num4])).SetResult((CosTmpKey)(<key>5__3));
								num4 += 1;
								goto IL_0690;
							case 2:
								<entry>5__2.NextRetryAt = ServerTimeUtil.GetCurrentUnixSeconds() + 5;
								goto IL_0641;
							case 3:
								if (<entry>5__2.Waiters.Count > 0)
								{
									num2 = 6;
									continue;
								}
								goto IL_0563;
							case 10:
								{
									cosTmpKey = <key>5__3;
									break;
								}
								IL_0641:
								num2 = 3;
								continue;
								IL_0690:
								num2 = 9;
								continue;
								IL_05bb:
								num2 = 8;
								continue;
								IL_0563:
								num2 = 10;
								continue;
							}
							break;
						}
						break;
						continue;
						end_IL_0030:
						break;
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					<entry>5__2 = null;
					<key>5__3 = null;
					((ETAsyncTaskMethodBuilder<CosTmpKey>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<entry>5__2 = null;
				<key>5__3 = null;
				((ETAsyncTaskMethodBuilder<CosTmpKey>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((CosTmpKey)(cosTmpKey));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<CosTmpKey>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const long RefreshAheadSeconds = 60L;

		private const long FailBackoffSeconds = 5L;

		public static Func<EnumZoneCosTmpKeyType, ETTask<CosTmpKeyInfo>> Fetcher;

		[StaticField]
		private static Dictionary<EnumZoneCosTmpKeyType, Entry> _entries = new Dictionary<EnumZoneCosTmpKeyType, Entry>();

		[AsyncStateMachine(typeof(<GetAsync>d__5))]
		public unsafe static ETTask<CosTmpKey> GetAsync(EnumZoneCosTmpKeyType type, bool forceRefresh = false)
		{
			<GetAsync>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<CosTmpKey>.Create();
			obj.type = type;
			obj.forceRefresh = forceRefresh;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<CosTmpKey>*)((nint)(&obj.<>t__builder)))->Start(ref *(CosTmpKeyService.<GetAsync>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<CosTmpKey>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void Clear()
		{
			_entries = new Dictionary<EnumZoneCosTmpKeyType, Entry>();
		}

		[AsyncStateMachine(typeof(<FetchAsync>d__7))]
		private unsafe static ETTask<CosTmpKey> FetchAsync(EnumZoneCosTmpKeyType type)
		{
			<FetchAsync>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<CosTmpKey>.Create();
			obj.type = type;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<CosTmpKey>*)((nint)(&obj.<>t__builder)))->Start(ref *(CosTmpKeyService.<FetchAsync>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<CosTmpKey>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static bool TryParsePath(string path, out string bucket, out string keyPrefix)
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 = path.IndexOf((char)47);
					if (num2 > 0)
					{
						num = 3;
						break;
					}
					goto IL_0049;
				case 1:
					bucket = path.Substring(0, num2);
					keyPrefix = path.Substring(ExprUtility.Add((num2), (1)));
					if (keyPrefix.EndsWith("*"))
					{
						num = 2;
						break;
					}
					goto IL_0102;
				case 6:
					return (byte)(0) != 0;
				case 3:
					if (num2 != path.Length - (1))
					{
						num = 1;
						break;
					}
					goto IL_0049;
				case 4:
					return (byte)(0) != 0;
				default:
					bucket = null;
					keyPrefix = null;
					num = (string.IsNullOrEmpty(path) ? 6 : 7);
					break;
				case 2:
					keyPrefix = keyPrefix.Substring(0, ExprUtility.Subtract((keyPrefix.Length), (ExprUtility.Xor((-2097817526), (-2097817525)))));
					goto IL_0102;
				case 0:
					{
						return keyPrefix.Length > 0;
					}
					IL_0049:
					num = 4;
					break;
					IL_0102:
					num = 0;
					break;
				}
			}
		}

		public static string BuildObjectKey(CosTmpKey key, string fileName, string cosStem)
		{
			int num = 1;
			object path = default;
			string text = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				case 3:
					text2 = string.Empty;
					goto IL_012b;
				default:
					num = ((!key.KeyPrefix.Contains("/*/")) ? 5 : 2);
					break;
				case 2:
				{
					int num2 = cosStem.LastIndexOf((char)47);
					return ZString.Concat((string)(key.KeyPrefix.Replace("*", cosStem.Substring(0, num2))), (string)(cosStem.Substring(ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)))))), (string)(Path.GetExtension(fileName)));
				}
				case 5:
					text2 = fileName;
					if (text2 == null)
					{
						path = text2;
						num = 3;
						break;
					}
					goto IL_012b;
				case 0:
					text = Path.GetFileName((string)path).Replace((char)47, (char)(95)).Replace((char)(92), (char)ExprUtility.Multiply((961009273), (-355420265)));
					if (!string.IsNullOrEmpty(text))
					{
						num = 4;
						break;
					}
					return null;
				case 4:
					{
						return ZString.Concat((string)(key.KeyPrefix), (string)(text));
					}
					IL_012b:
					path = text2;
					num = 0;
					break;
				}
			}
		}
	}
}
