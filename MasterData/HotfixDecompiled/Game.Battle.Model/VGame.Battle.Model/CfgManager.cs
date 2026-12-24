namespace VGame.Battle.Model
{
	public sealed class CfgManager
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadAll>d__17 : IAsyncStateMachine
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
					int num2;
					if (num == 0)
					{
						num2 = 0;
						goto IL_0171;
					}
					ALoader aLoader = default;
					if (GameOptions.EnableAALoadDll)
					{
						switch (0)
						{
						}
						aLoader = ((LoaderComponent)(Singleton<LoaderComponent>.Instance)).Get((string)("data"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0);
						List<string>.Enumerator enumerator = Tables.GetConfigTablePaths().GetEnumerator();
						try
						{
							while (true)
							{
								IL_00ba:
								num2 = 0;
								while (true)
								{
									switch (num2)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00a9;
										}
										num2 = 1;
										continue;
									}
									string current = enumerator.Current;
									((ALoader)(aLoader)).AddLoadTask((string)(GameCfgPath.Key((string)(GameCfgPath.Data((string)(ZString.Concat((string)(current), (string)(".bytes"))))))));
									goto IL_00ba;
									continue;
									end_IL_00a9:
									break;
								}
								break;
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
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								default:
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										num2 = 0;
										continue;
									}
									break;
								}
								break;
							}
						}
						num2 = 1;
						goto IL_0171;
					}
					goto end_IL_0024;
					IL_0171:
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c6;
						default:
							eTTask = ((ETTask)(((ALoader)(aLoader)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_01c6;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01c6:
							num2 = 3;
							continue;
						}
						break;
					}
					end_IL_0024:;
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

		private static Tables _cache;

		public Tables Tables;

		public static bool IsLoaded => _cache != null;

		public static Tables LoadedTables => _cache;

		public static byte[] BattlePatchHash { get; private set; }

		public static Tables tables
		{
			get
			{
				BattleExecutionContext battleExecutionContext = default;
								goto __obf_state_2390_default;
				__obf_state_2390_default:
					battleExecutionContext = BattleExecutionContext.Current;
					if (battleExecutionContext != null)
					{
						goto __obf_state_2390_2;
					}
					goto IL_001a;
				__obf_state_2390_1:
					if (((BattleConfigSnapshot)(((BattleExecutionContext)(battleExecutionContext)).Config)).Tables is Tables result)
					{
						return result;
					}
					goto IL_001a;
				__obf_state_2390_2:
					{
						if (((BattleConfigSnapshot)(((BattleExecutionContext)(battleExecutionContext)).Config)).Frozen)
						{
							goto __obf_state_2390_1;
						}
						goto IL_001a;
					}
				IL_001a:
					if (_cache == null)
					{
						new CfgManager();
					}
					return _cache;


			}
		}

		public static void Reload()
		{
			new CfgManager();
		}

		public static void ReloadBeforeBattle(byte[] patch, Func<bool> reload)
		{
			using SHA256 sHA = SHA256.Create();
			int num = 0;
			byte[] array = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (BattleThreadHostGate.HasActiveWorker ? 3 : 1);
					continue;
				case 3:
					throw new InvalidOperationException("配置补丁必须在战斗开始前应用：战斗中改表会让后台线程读到半更新的数据。");
				case 1:
					if (reload())
					{
						num = 4;
						continue;
					}
					return;
				case 4:
					CfgManager.BattlePatchHash = (array);
					return;
				}
				array = sHA.ComputeHash(patch);
				if (array.AsSpan().SequenceEqual(CfgManager.BattlePatchHash))
				{
					return;
				}
				num = 2;
			}
		}

		public CfgManager()
		{
			try
			{
				switch (0)
				{
				default:
					Tables = new Tables(LoadByteBuf);
					break;
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
					Log.Error((Exception)(ex));
					Tables = new Tables(FailSafeBytesLoader);
					break;
				}
			}
			switch (0)
			{
			}
			_cache = Tables;
			CfgManager.BattlePatchHash = (null);
		}

		public static Dictionary<string, object> GetDeviceTables()
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			TbAndroidCpuDevices value = new TbAndroidCpuDevices(CfgManager.LoadDeviceByteBuf((string)("profile_tbandroidcpudevices")));
			dictionary.Add("Profile.TbAndroidCpuDevices", value);
			TbAndroidCpuIds value2 = new TbAndroidCpuIds(CfgManager.LoadDeviceByteBuf((string)("profile_tbandroidcpuids")));
			dictionary.Add("Profile.TbAndroidCpuIds", value2);
			TbSpecialDevices value3 = new TbSpecialDevices(CfgManager.LoadDeviceByteBuf((string)("profile_tbspecialdevices")));
			dictionary.Add("Profile.TbSpecialDevices", value3);
			TbDeviceProfile value4 = new TbDeviceProfile(CfgManager.LoadDeviceByteBuf((string)("profile_tbdeviceprofile")));
			dictionary.Add("Profile.TbDeviceProfile", value4);
			TbIOSDevicesId value5 = new TbIOSDevicesId(CfgManager.LoadDeviceByteBuf((string)("profile_tbiosdevicesid")));
			dictionary.Add("Profile.TbIOSDevicesId", value5);
			TbPCCpuDevices value6 = new TbPCCpuDevices(CfgManager.LoadByteBuf((string)("profile_tbpccpudevices")));
			dictionary.Add("Profile.TbPCCpuDevices", value6);
			TbPCGpuDevices value7 = new TbPCGpuDevices(CfgManager.LoadByteBuf((string)("profile_tbpcgpudevices")));
			dictionary.Add("Profile.TbPCGpuDevices", value7);
			TbPCCpuHedtRules value8 = new TbPCCpuHedtRules(CfgManager.LoadByteBuf((string)("profile_tbpccpuhedtrules")));
			dictionary.Add("Profile.TbPCCpuHedtRules", value8);
			TbPCCpuGenerationRules value9 = new TbPCCpuGenerationRules(CfgManager.LoadByteBuf((string)("profile_tbpccpugenerationrules")));
			dictionary.Add("Profile.TbPCCpuGenerationRules", value9);
			return dictionary;
		}

		private unsafe static ByteBuf LoadDeviceByteBuf(string file)
		{
			byte[] array = default;
			string text = default;
			byte[] array2 = default;
			TextAsset textAsset = default;
			TextAsset textAsset2 = default;
			AsyncOperationHandle<TextAsset> asyncOperationHandle = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					array = PatchPathLayout.ReadBytes((string)(text));
					if (array == null)
					{
						if (GameOptions.EnableAALoadDll)
						{
							num = 5;
							continue;
						}
						break;
					}
					num = 6;
					continue;
				default:
					text = GameCfgPath.Key((string)(GameCfgPath.Data((string)(ZString.Concat((string)(file), (string)(".bytes"))))));
					if (PatchPathLayout.TryReadHotUpdateBytes((string)(text), out array2) && array2 != null)
					{
						num = 0;
						continue;
					}
					goto IL_0095;
				case 4:
					textAsset = AssetCache.GetCachedAsset<TextAsset>((string)(text));
					if ((UnityEngine.Object)(textAsset) != (UnityEngine.Object)(null))
					{
						num = 7;
						continue;
					}
					goto IL_003c;
				case 1:
				{
					byte[] bytes = ((TextAsset)(textAsset2)).bytes;
					Addressables.Release((asyncOperationHandle));
					return new ByteBuf(bytes);
				}
				case 0:
					if (array2.Length != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0095;
				case 5:
					asyncOperationHandle = Addressables.LoadAssetAsync<TextAsset>((text));
					textAsset2 = ((AsyncOperationHandle<TextAsset>*)((nint)(&asyncOperationHandle)))->WaitForCompletion();
					num = ((!(UnityEngine.Object)(textAsset2) != (UnityEngine.Object)(null)) ? 9 : 1);
					continue;
				case 8:
					return new ByteBuf(array2);
				case 9:
					if (((AsyncOperationHandle<TextAsset>*)((nint)(&asyncOperationHandle)))->IsValid())
					{
						num = 10;
						continue;
					}
					break;
				case 10:
					Addressables.Release((asyncOperationHandle));
					break;
				case 6:
					return new ByteBuf(array);
				case 7:
					{
						return new ByteBuf(((TextAsset)(textAsset)).bytes);
					}
					IL_0095:
					if (GameOptions.EnableAALoadDll)
					{
						num = 4;
						continue;
					}
					goto IL_003c;
					IL_003c:
					num = 3;
					continue;
				}
				break;
			}
			return new ByteBuf();
		}

		[AsyncStateMachine(typeof(<LoadAll>d__17))]
		public unsafe static ETTask LoadAll()
		{
			<LoadAll>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static ByteBuf FailSafeBytesLoader(string file)
		{
			return new ByteBuf();
		}

		private static ByteBuf LoadByteBuf(string file)
		{
			int num = (GameOptions.EnableAALoadDll ? 3 : 2);
			TextAsset textAsset = default;
			byte[] array = default;
			while (true)
			{
				ByteBuf result;
				switch (num)
				{
				default:
					result = null;
					textAsset = AssetCache.GetCachedAsset<TextAsset>((string)(GameCfgPath.Key((string)(GameCfgPath.Data((string)(ZString.Concat((string)(file), (string)(".bytes"))))))));
					if ((UnityEngine.Object)(textAsset) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_009a;
				case 1:
					result = new ByteBuf(((TextAsset)(textAsset)).bytes);
					goto IL_009a;
				case 2:
					array = PatchPathLayout.ReadBytes((string)(GameCfgPath.Key((string)(GameCfgPath.Data((string)(ZString.Concat((string)(file), (string)(".bytes"))))))));
					if (array == null)
					{
						return null;
					}
					num = 0;
					break;
				case 0:
					{
						return new ByteBuf(array);
					}
					IL_009a:
					return result;
				}
			}
		}

		public unsafe static string LoadJsonStr(string file)
		{
			int num = ((!GameOptions.EnableAALoadDll) ? 4 : 0);
			string result = default;
			TextAsset textAsset = default;
			string text = default;
			string text2 = default;
						goto __obf_state_2391_2;
			__obf_state_2391_2:
				result = ((TextAsset)(textAsset)).text;
				goto IL_004a;
			__obf_state_2391_default:
				text = file;
				text2 = GameCfgPath.Key((string)("Data"));
				if (text.StartsWith(text2, (StringComparison)5))
				{
					goto __obf_state_2391_3;
				}
				goto IL_005c;
			__obf_state_2391_1:
				{
					result = null;
					AsyncOperationHandle<TextAsset> asyncOperationHandle = Addressables.LoadAssetAsync<TextAsset>((text));
					textAsset = ((AsyncOperationHandle<TextAsset>*)((nint)(&asyncOperationHandle)))->WaitForCompletion();
					if ((UnityEngine.Object)(textAsset) != (UnityEngine.Object)(null))
					{
						goto __obf_state_2391_2;
					}
					goto IL_004a;
				}
			__obf_state_2391_3:
				text = text.Substring(text2.Length);
				goto IL_005c;
			__obf_state_2391_5:
				Addressables.Release((TextAsset)(textAsset));
				return result;
			__obf_state_2391_4:
				{
					return PatchPathLayout.ReadText((string)(file));
				}
			IL_004a:
				goto __obf_state_2391_5;
			IL_005c:
				goto __obf_state_2391_1;


		}
	}
}
