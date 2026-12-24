namespace VGame.Mono.Graphics
{
	public class ShaderPreLoader : SingletonMono<ShaderPreLoader>
	{
		[Flags]
		public enum CachedBootScope
		{
			None = 0,
			BattleCommon = 1,
			Scene = 2,
			Character = 4,
			Puppet = 8,
			RecentUnits = 0x10,
			Categories = 0x20,
			BattleItem = 0x40,
			AllUnits = BattleCommon | Scene | Character | Puppet | RecentUnits | BattleItem
		}

		private static class BootShaderCache
		{
			public const string MainAddress = "ShaderCollection/ShaderVariantsPrefab.prefab";

			private const string CompletedKey = "ShaderWarmup.CompletedContent.v2";

			private static string s_content;

			public static int CoveredQuality { get; private set; }

			public static bool CheckContent()
			{
				try
				{
					switch (0)
					{
					default:
						s_content = ShaderPreLoader.BootShaderCache.ComputeContent();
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
						s_content = null;
						Log.Warning((string)(ZString.Concat((string)("[ShaderPreloader][启动编译]"), (string)(" 无法读取 Shader 依赖："), (string)(ex2.Message))));
						break;
					}
					}
				}
				int num = 13;
				int num7 = default;
				string text = default;
				int num8 = default;
				int num9 = default;
				bool flag = default;
				int num6 = default;
				int num10 = default;
				bool flag2 = default;
				int num13 = default;
				int num4 = default;
				int num5 = default;
				while (true)
				{
					int num15;
					int num11;
					int num3;
					int num12;
					int num14;
					int num2;
					switch (num)
					{
					case 7:
						num15 = num7;
						PlayerPrefs.DeleteKey((string)("ShaderWarmup.CompletedContent.v2"));
						goto IL_038f;
					case 6:
						if (text.Length == s_content.Length + 2)
						{
							num = 3;
							continue;
						}
						goto IL_0156;
					case 11:
						num8 = num9;
						if (num8 >= (1))
						{
							num = 14;
							continue;
						}
						goto IL_014a;
					case 10:
						if (((uint)ExprUtility.Or((num7), (ShaderPreLoader.UpdateStartupUnits() ? 1 : 0)) | (flag ? 1u : 0u)) != 0)
						{
							PlayerPrefs.Save();
						}
						break;
					case 5:
						num15 = num6;
						if (flag)
						{
							num7 = num15;
							num = 7;
							continue;
						}
						goto IL_038f;
					case 12:
						num11 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_031d;
					case 0:
					{
						ShaderPreLoader.BootShaderCache.CoveredQuality = (num10);
						flag2 = ((ShaderPreLoader.BootShaderCache.CoveredQuality < ShaderPreLoader.BootQuality((((byte)(0))) != 0)) ? 1 : 0) == 0;
						bool flag3 = ((ShaderWarmup.CheckHasFullShaderCache() == flag2) ? 1 : 0) == 0;
						if (ShaderPreLoader.BootShaderCache.CoveredQuality == 0)
						{
							num13 = (flag3 ? 1 : 0);
							num = 9;
						}
						else
						{
							num13 = (flag3 ? 1 : 0);
							num = 15;
						}
						continue;
					}
					case 3:
						if (!text.StartsWith(s_content + ":", (StringComparison)(4)))
						{
							goto IL_0156;
						}
						num = 8;
						continue;
					case 2:
						num3 = num6;
						ShaderWarmup.SetHasFullShaderCache(((flag2 ? ((byte)1) : ((byte)0))) != 0);
						goto IL_0373;
					case 15:
						num12 = num13;
						num14 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0355;
					case 9:
						num12 = num13;
						num14 = (PlayerPrefs.HasKey((string)("ShaderWarmup.CompletedContent.v2")) ? 1 : 0);
						goto IL_0355;
					case 8:
						num11 = text[ExprUtility.Subtract((text.Length), (ExprUtility.Xor((-2097817526), (-2097817525))))] - (2107430259 ^ 0x7D9CD543);
						goto IL_031d;
					case 14:
						if (num8 > 3)
						{
							goto IL_014a;
						}
						num2 = num8;
						goto IL_032b;
					default:
						text = PlayerPrefs.GetString((string)("ShaderWarmup.CompletedContent.v2"), (string)(string.Empty));
						if (s_content != null)
						{
							num = 6;
							continue;
						}
						goto IL_0156;
					case 1:
						num3 = num4;
						flag = (byte)num5 != 0;
						if (num3 != 0)
						{
							num6 = num3;
							num = 2;
							continue;
						}
						goto IL_0373;
					case 4:
						{
							num2 = 0;
							goto IL_032b;
						}
						IL_0156:
						num = 12;
						continue;
						IL_032b:
						num10 = num2;
						num = 0;
						continue;
						IL_0355:
						num5 = num14;
						num4 = num12;
						num = 1;
						continue;
						IL_0373:
						num6 = num3;
						num = 5;
						continue;
						IL_014a:
						num = 4;
						continue;
						IL_031d:
						num9 = num11;
						num = 11;
						continue;
						IL_038f:
						num7 = num15;
						num = 10;
						continue;
					}
					break;
				}
				return flag2;
			}

			public static void Commit(int quality)
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						Log.Warning((string)(ZString.Concat((string)("[ShaderPreloader][启动编译]"), (string)(" 缺少可信的 Shader 内容标识，不写完成标记"))));
						return;
					default:
						num = ((!string.IsNullOrEmpty(s_content)) ? 1 : 0);
						break;
					case 1:
						ShaderPreLoader.BootShaderCache.CoveredQuality = (Math.Max(ShaderPreLoader.BootShaderCache.CoveredQuality, quality));
						PlayerPrefs.SetString((string)("ShaderWarmup.CompletedContent.v2"), (string)(s_content + ":" + ShaderPreLoader.BootShaderCache.CoveredQuality));
						ShaderWarmup.SetHasFullShaderCache((((byte)(1))) != 0);
						ShaderPreLoader.UpdateStartupUnits();
						PlayerPrefs.Save();
						return;
					}
				}
			}

			private unsafe static string ComputeContent()
			{
				switch (0)
				{
				default:
				{
					HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
					<>c__DisplayClass9_0 obj = default;
					obj.visited = new HashSet<IResourceLocation>();
					obj.hashes = new HashSet<string>(StringComparer.Ordinal);
					int num;
					using (IEnumerator<IResourceLocator> enumerator = Addressables.ResourceLocators.GetEnumerator())
					{
						IResourceLocator current = default;
						IEnumerable<object> enumerable = default;
						string text = default;
						IList<IResourceLocation> list = default;
						object current2 = default;
						IResourceLocation resourceLocation = default;
						while (true)
						{
							switch (0)
							{
							default:
							{
								if (!enumerator.MoveNext())
								{
									break;
								}
								num = 0;
								while (true)
								{
									object obj2;
									switch (num)
									{
									default:
										current = enumerator.Current;
										obj2 = ((IResourceLocator)(current)).Keys;
										if (obj2 == null)
										{
											enumerable = (IEnumerable<object>)obj2;
											num = 1;
											continue;
										}
										goto IL_00b1;
									case 1:
										obj2 = Array.Empty<object>();
										goto IL_00b1;
									case 2:
										break;
										IL_00b1:
										enumerable = (IEnumerable<object>)obj2;
										num = 2;
										continue;
									}
									break;
								}
								using (IEnumerator<object> enumerator2 = enumerable.GetEnumerator())
								{
									while (true)
									{
										IL_010c:
										num = 4;
										while (true)
										{
											switch (num)
											{
											case 10:
												if (!((HashSet<string>)(hashSet)).Contains((string)(text)))
												{
													num = 0;
													continue;
												}
												break;
											case 1:
												if (!text.StartsWith("ShaderCollection/WarmupUnits/", (StringComparison)(4)))
												{
													break;
												}
												goto IL_0178;
											case 2:
												return null;
											case 4:
												if (enumerator2.MoveNext())
												{
													num = 7;
													continue;
												}
												goto end_IL_00ce;
											case 6:
												if (list.Count > 0)
												{
													num = 3;
													continue;
												}
												break;
											case 9:
												((HashSet<string>)(hashSet)).Add((string)(text));
												break;
											default:
												current2 = enumerator2.Current;
												text = current2 as string;
												if (text != null)
												{
													num = 5;
													continue;
												}
												break;
											case 5:
												if (text != "ShaderCollection/ShaderVariantsPrefab.prefab")
												{
													num = 1;
													continue;
												}
												goto IL_0178;
											case 3:
												resourceLocation = list[0];
												if (((IResourceLocation)(resourceLocation)).HasDependencies)
												{
													num = 8;
													continue;
												}
												goto IL_0190;
											case 8:
												if (AddDependencies((IResourceLocation)(resourceLocation), ref *(ShaderPreLoader.BootShaderCache.<>c__DisplayClass9_0*)((UIntPtr)(&obj))))
												{
													num = 9;
													continue;
												}
												goto IL_0190;
											case 0:
												{
													if (((IResourceLocator)(current)).Locate((current2), (Type)(typeof(GameObject)), out *(IList<IResourceLocation>*)((UIntPtr)(&list))) && list != null)
													{
														num = 6;
														continue;
													}
													break;
												}
												IL_0178:
												num = 10;
												continue;
												IL_0190:
												num = 2;
												continue;
											}
											goto IL_010c;
											continue;
											end_IL_00ce:
											break;
										}
										break;
									}
								}
								continue;
							}
							}
							break;
						}
					}
					num = 1;
					while (true)
					{
						switch (num)
						{
						case 2:
							if (((HashSet<string>)(obj.hashes)).Count != 0)
							{
								num = 0;
								break;
							}
							goto IL_031f;
						default:
							if (((HashSet<string>)(hashSet)).Contains((string)("ShaderCollection/ShaderVariantsPrefab.prefab")))
							{
								num = 2;
								break;
							}
							goto IL_031f;
						case 0:
							{
								List<string> list2 = new List<string>(hashSet);
								list2.AddRange(obj.hashes);
								list2.Sort(StringComparer.Ordinal);
								using SHA256 sHA = SHA256.Create();
								switch (0)
								{
								default:
								{
									byte[] array = sHA.ComputeHash(Encoding.UTF8.GetBytes(string.Join("\n", list2)));
									return SystemInfo.graphicsDeviceType.ToString() + ":" + BitConverter.ToString(array).Replace("-", string.Empty);
								}
								}
							}
							IL_031f:
							return null;
						}
					}
				}
				}
			}
		}

		private struct EngineWarmupSettings
		{
			public bool Applied;

			public int BatchSize;

			public int MaxPending;
		}

		private struct WarmupUnitPlan
		{
			public string Address;

			public string Name;

			public List<string> Groups;
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Predicate<ShaderWarmup> <>9__121_0;

			internal bool <PreloadBattleMirror>b__121_0(ShaderWarmup w)
			{
				return (UnityEngine.Object)(w) == (UnityEngine.Object)(null);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass114_0
		{
			public ShaderPreLoader <>4__this;

			public float progressStart;

			public float progressEnd;

			public bool finished;

			internal void <RunBootStep>b__0(float p)
			{
				<>4__this._bootProgress = Mathf.Max((<>4__this._bootProgress), (Mathf.Lerp((progressStart), (progressEnd), (p))));
			}

			internal void <RunBootStep>b__1(ShaderWarmup _)
			{
				finished = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass140_0
		{
			public Action<float> onProgress;

			public List<WarmupUnitPlan> units;

			public ShaderPreLoader <>4__this;

			public Action<ShaderWarmup> <>9__1;

			internal void <RunBattleWarmup>b__1(ShaderWarmup w)
			{
				<>4__this._battleWarmups.Remove(w);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass140_1
		{
			public int index;

			public <>c__DisplayClass140_0 CS$<>8__locals1;

			internal void <RunBattleWarmup>b__0(float p)
			{
				int num = 2;
				Action<float> action = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						action(((float)index + p) / (float)CS$<>8__locals1.units.Count);
						return;
					}
					Action<float> action2 = CS$<>8__locals1.onProgress;
					if (action2 == null)
					{
						action = action2;
						num = 0;
					}
					else
					{
						action = action2;
						num = 1;
					}
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PreloadBattleCharacters>d__120 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public List<string> prefabs;

			public Action<float> onProgress;

			public ShaderPreLoader <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ShaderPreLoader CS$<>8__locals15 = <>4__this;
				try
				{
					int num2;
					if (num != 0)
					{
						if (Index.Define.BattleShaderWarmup)
						{
							num2 = 2;
							goto IL_0034;
						}
						goto IL_0055;
					}
					goto IL_0198;
					IL_0055:
					object obj = ((!Index.Define.BattleShaderWarmup) ? "[BattleShaderWarmup] 跳过：Define.BattleShaderWarmup 未开启" : "[BattleShaderWarmup] 跳过：本场没有需要预热的角色 prefab");
					num2 = 1;
					goto IL_0034;
					IL_0198:
					try
					{
						num2 = ((num != 0) ? 0 : 3);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_027b;
							default:
								eTTask = ((ETTask)(((ShaderPreLoader)(CS$<>8__locals15)).RunBattleWarmup((List<string>)(prefabs), (string)("[BattleShaderWarmup]"), (((byte)(0))) != 0, (Action<float>)((Action<float>)((float p) =>
								{
									CS$<>8__locals15._unitProgress = p;
									((ShaderPreLoader)(CS$<>8__locals15)).ReportBattleProgress();
								}))))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_027b;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_027b:
								num2 = 1;
								continue;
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
								CS$<>8__locals15._battleUnitPassRunning = (byte)(0) != 0;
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
					switch (0)
					{
					default:
						CS$<>8__locals15._unitProgress = 1908845755;
						((ShaderPreLoader)(CS$<>8__locals15)).ReportBattleProgress();
						break;
					}
					goto end_IL_002b;
					IL_0034:
					Action<float> action = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							break;
						default:
							goto IL_0089;
						case 1:
							goto IL_009f;
						case 3:
							goto end_IL_0034;
						case 5:
							goto end_IL_002b;
						case 4:
							action(1908845755);
							goto end_IL_002b;
						}
						if (prefabs.Count == 0)
						{
							goto IL_0055;
						}
						num2 = 3;
						continue;
						IL_009f:
						Log.Info((string)(obj));
						Action<float> action2 = onProgress;
						if (action2 == null)
						{
							action = action2;
							num2 = 5;
						}
						else
						{
							action = action2;
							num2 = 4;
						}
						continue;
						IL_0089:
						if (prefabs != null)
						{
							num2 = 0;
							continue;
						}
						goto IL_0055;
						continue;
						end_IL_0034:
						break;
					}
					s_battleOwner = CS$<>8__locals15;
					CS$<>8__locals15._battleWarmupAborted = (byte)(0) != 0;
					CS$<>8__locals15._battleTimeoutDeadline = 943836882;
					CS$<>8__locals15._battleProgressCallback = onProgress;
					CS$<>8__locals15._battleProgress = (CS$<>8__locals15._unitProgress = (CS$<>8__locals15._mirrorProgress = 1913848805));
					CS$<>8__locals15._hasMirrorWarmup = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					CS$<>8__locals15._battleUnitPassRunning = (byte)(1) != 0;
					goto IL_0198;
					end_IL_002b:;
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
		private struct <PreloadBattleMirror>d__121 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public List<string> groups;

			public ShaderPreLoader <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ShaderPreLoader CS$<>8__locals10 = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 6 : 17);
					ETTask eTTask = default;
					List<ShaderWarmup> list2 = default;
					int num3 = default;
					Predicate<ShaderWarmup> match = default;
					while (true)
					{
						List<ShaderWarmup> list;
						Predicate<ShaderWarmup> predicate;
						switch (num2)
						{
						case 0:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 20;
								continue;
							}
							goto IL_01f9;
						case 1:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012b;
						default:
							if (num != ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								if (Index.Define.BattleShaderWarmup)
								{
									num2 = 10;
									continue;
								}
								break;
							}
							num2 = 8;
							continue;
						case 12:
							list = list2;
							predicate = (<>c.<>9__121_0 = (ShaderWarmup w) => (UnityEngine.Object)(w) == (UnityEngine.Object)(null));
							goto IL_041b;
						case 5:
							num3 = ShaderPreLoader.ResolveBattleWarmupLevel();
							num2 = ((num3 < 4) ? 4 : 15);
							continue;
						case 19:
							((ETTask)(eTTask)).GetResult();
							goto IL_0381;
						case 2:
							((ETTask)(eTTask)).GetResult();
							goto IL_0375;
						case 3:
							if (CS$<>8__locals10._battleWarmups.Count <= ExprUtility.Multiply((-1691519837), (0)))
							{
								goto IL_01bc;
							}
							goto IL_035c;
						case 9:
							if (!CS$<>8__locals10._battleUnitPassRunning)
							{
								num2 = 16;
								continue;
							}
							goto IL_035c;
						case 14:
							if (list2.RemoveAll(match) >= 0)
							{
								num2 = 3;
								continue;
							}
							goto IL_01bc;
						case 4:
							Log.Info((string)(ZString.Format((string)("{0} 跳过：战斗预热分级 L{1}，不预热镜面反射分组"), (string)("[BattleShaderWarmup][镜面反射]"), (num3))));
							break;
						case 7:
							if (!CS$<>8__locals10._battleWarmupAborted)
							{
								num2 = 11;
								continue;
							}
							goto IL_0381;
						case 13:
							if (groups.Count != 0)
							{
								num2 = 5;
								continue;
							}
							break;
						case 20:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 15:
							CS$<>8__locals10._hasMirrorWarmup = (byte)(1) != 0;
							goto IL_0375;
						case 16:
							list = CS$<>8__locals10._battleWarmups;
							predicate = <>c.<>9__121_0;
							if (predicate == null)
							{
								match = predicate;
								list2 = list;
								num2 = 12;
								continue;
							}
							goto IL_041b;
						case 10:
							if (groups == null)
							{
								break;
							}
							num2 = 13;
							continue;
						case 11:
							eTTask = ((ETTask)(((ShaderPreLoader)(CS$<>8__locals10)).RunBattleWarmup((List<string>)(groups), (string)("[BattleShaderWarmup][镜面反射]"), (((byte)(1))) != 0, (Action<float>)((Action<float>)((float p) =>
							{
								CS$<>8__locals10._mirrorProgress = p;
								((ShaderPreLoader)(CS$<>8__locals10)).ReportBattleProgress();
							}))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_012b;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f9;
						case 18:
							{
								CS$<>8__locals10._mirrorProgress = 1908845755;
								((ShaderPreLoader)(CS$<>8__locals10)).ReportBattleProgress();
								break;
							}
							IL_012b:
							num2 = 19;
							continue;
							IL_041b:
							match = predicate;
							list2 = list;
							num2 = 14;
							continue;
							IL_01f9:
							num2 = 2;
							continue;
							IL_01bc:
							num2 = 7;
							continue;
							IL_035c:
							num2 = 0;
							continue;
							IL_0375:
							num2 = 9;
							continue;
							IL_0381:
							num2 = 18;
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
		private struct <ReleaseBootInstancesAsync>d__110 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ShaderPreLoader <>4__this;

			private int <leaked>5__2;

			private float <waitUntil>5__3;

			private List<AssetBundleUnloadOperation> <unloading>5__4;

			private object <>u__1;

			private List<AssetBundleUnloadOperation>.Enumerator <>7__wrap4;

			private AssetBundleUnloadOperation <op>5__6;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ShaderPreLoader shaderPreLoader = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 4);
					ETTask eTTask = default;
					int num3 = default;
					GameObject[] array = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
						{
							int num4 = <leaked>5__2;
							<leaked>5__2 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_026c;
						}
						case 9:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0179;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0179;
						case 1:
							num3 += 1;
							goto IL_0126;
						case 2:
						{
							GameObject gameObject = array[num3];
							if (((ShaderPreLoader)(shaderPreLoader)).ReleaseBootInstance((GameObject)(gameObject)))
							{
								num2 = 5;
								continue;
							}
							goto IL_026c;
						}
						default:
							if (num != (1))
							{
								num2 = 6;
								continue;
							}
							break;
						case 0:
							num2 = ((num3 >= array.Length) ? 9 : 2);
							continue;
						case 6:
							<leaked>5__2 = 0;
							array = shaderPreLoader._bootInstances.ToArray();
							num3 = 0;
							goto IL_0126;
						case 7:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							{
								((ETTask)(eTTask)).GetResult();
								<waitUntil>5__3 = Time.realtimeSinceStartup + -875652431;
								<unloading>5__4 = new List<AssetBundleUnloadOperation>(AssetBundleProvider.UnloadingBundles.Values);
								<>7__wrap4 = <unloading>5__4.GetEnumerator();
								break;
							}
							IL_026c:
							num2 = 1;
							continue;
							IL_0179:
							num2 = 8;
							continue;
							IL_0126:
							num2 = 0;
							continue;
						}
						break;
					}
					try
					{
						num2 = 7;
						while (true)
						{
							switch (num2)
							{
							case 8:
								<op>5__6 = null;
								goto IL_038a;
							case 6:
								if (!(Time.realtimeSinceStartup < <waitUntil>5__3))
								{
									goto IL_034a;
								}
								num2 = 9;
								break;
							case 4:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 3:
								((ETTask)(eTTask)).GetResult();
								goto IL_03ed;
							case 1:
								<op>5__6 = <>7__wrap4.Current;
								goto IL_03ed;
							case 9:
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 4;
									break;
								}
								goto IL_03cf;
							case 0:
								if (<op>5__6 != null)
								{
									num2 = 2;
									break;
								}
								goto IL_034a;
							case 5:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_03cf;
							case 10:
								if (<>7__wrap4.MoveNext())
								{
									num2 = 1;
									break;
								}
								goto end_IL_0280;
							default:
								if (num == ExprUtility.Xor((-2097817526), (-2097817525)))
								{
									num2 = 5;
									break;
								}
								goto IL_038a;
							case 2:
								{
									if (!((AsyncOperation)(<op>5__6)).isDone)
									{
										num2 = 6;
										break;
									}
									goto IL_034a;
								}
								IL_034a:
								num2 = 8;
								break;
								IL_038a:
								num2 = 10;
								break;
								IL_03cf:
								num2 = 3;
								break;
								IL_03ed:
								num2 = 0;
								break;
							}
							continue;
							end_IL_0280:
							break;
						}
					}
					finally
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_0494;
								}
								break;
							case 1:
								((IDisposable)<>7__wrap4/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0494:
							num2 = 1;
						}
					}
					num2 = 3;
					object obj5 = default;
					object obj4 = default;
					int num9 = default;
					int num8 = default;
					object obj = default;
					object obj2 = default;
					int num5 = default;
					int num6 = default;
					object obj3 = default;
					while (true)
					{
						object obj6;
						object obj7;
						int num10;
						int num11;
						string text;
						switch (num2)
						{
						case 2:
							obj6 = obj5;
							obj7 = obj4;
							num10 = num9;
							num11 = num8;
							text = "（等待超时）";
							goto IL_055b;
						case 1:
							obj6 = obj5;
							obj7 = obj4;
							num10 = num9;
							num11 = num8;
							text = string.Empty;
							goto IL_055b;
						default:
						{
							<>7__wrap4 = default;
							int num7 = <leaked>5__2;
							int count = <unloading>5__4.Count;
							if (!(Time.realtimeSinceStartup < <waitUntil>5__3))
							{
								num8 = count;
								num9 = num7;
								obj4 = "[ShaderPreloader][启动编译]";
								obj5 = "{0} 预热实例已全部释放（兜底释放 {1} 个），等待卸载 bundle {2} 个{3}";
								num2 = 2;
							}
							else
							{
								num8 = count;
								num9 = num7;
								obj4 = "[ShaderPreloader][启动编译]";
								obj5 = "{0} 预热实例已全部释放（兜底释放 {1} 个），等待卸载 bundle {2} 个{3}";
								num2 = 1;
							}
							continue;
						}
						case 0:
							{
								Log.Info((string)(ZString.Format((string)(obj), (string)(obj2), (num5), (num6), (string)(obj3))));
								break;
							}
							IL_055b:
							obj3 = text;
							num6 = num11;
							num5 = num10;
							obj2 = obj7;
							obj = obj6;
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
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<unloading>5__4 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<unloading>5__4 = null;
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
		private struct <RunBattleWarmup>d__140 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Action<float> onProgress;

			public ShaderPreLoader <>4__this;

			public List<string> groups;

			public string logTag;

			public bool mirror;

			private <>c__DisplayClass140_0 <>8__1;

			private int <i>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ShaderPreLoader shaderPreLoader = <>4__this;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						<>8__1 = new <>c__DisplayClass140_0();
						<>8__1.onProgress = onProgress;
						<>8__1.<>4__this = <>4__this;
						<>8__1.units = ((ShaderPreLoader)(shaderPreLoader)).PrepareWarmupUnits((List<string>)(groups), (string)(logTag), ((mirror ? ((byte)1) : ((byte)0))) != 0, (ShaderPreLoader.ResolveBattleWarmupLevel()));
						shaderPreLoader._runningBattlePasses += 1;
					}
					try
					{
						int num2 = ((num == 0) ? 16 : 4);
						ETTask eTTask = default;
						<>c__DisplayClass140_1 obj = default;
						ShaderWarmup shaderWarmup6 = default;
						float timePerFrameMs = default;
						ShaderWarmup shaderWarmup5 = default;
						Action<ShaderWarmup> action2 = default;
						ShaderWarmup shaderWarmup2 = default;
						ShaderWarmup shaderWarmup4 = default;
						AsyncOperationHandle<GameObject> asyncOperationHandle = default;
						ETTask eTTask2 = default;
						WarmupUnitPlan warmupUnitPlan = default;
						while (true)
						{
							ShaderWarmup shaderWarmup;
							Action<ShaderWarmup> action;
							ShaderWarmup shaderWarmup3;
							float num3;
							switch (num2)
							{
							case 14:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 16:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01b5;
							case 10:
								Log.Info((string)(ZString.Format((string)("{0} 超过 loading 预热时长上限，剩余 {1} 个单位不再预热"), (string)(logTag), (ExprUtility.Subtract((obj.CS$<>8__locals1.units.Count), (<i>5__2))))));
								goto end_IL_00db;
							case 17:
								shaderWarmup6._timePerFrameMs = timePerFrameMs;
								shaderWarmup5._frameBudgetRatio = BattleFrameBudgetRatio;
								shaderWarmup5._useEngineAsyncWarmup = ShaderWarmup.BattleUseEngineAsyncWarmup;
								obj.index = <i>5__2;
								shaderWarmup5._progressCallback = obj.<RunBattleWarmup>b__0;
								shaderWarmup = shaderWarmup5;
								action = obj.CS$<>8__locals1.<>9__1;
								if (action == null)
								{
									action2 = action;
									shaderWarmup2 = shaderWarmup;
									num2 = 1;
									continue;
								}
								break;
							case 7:
								shaderWarmup3 = shaderWarmup4;
								num3 = PcBattleMsPerFrame;
								goto IL_0654;
							case 9:
								if (Time.realtimeSinceStartup >= shaderPreLoader._battleTimeoutDeadline)
								{
									num2 = 10;
									continue;
								}
								goto IL_026e;
							case 20:
							{
								int num4 = <i>5__2;
								<i>5__2 = num4 + (1);
								goto IL_016e;
							}
							case 6:
								obj = new <>c__DisplayClass140_1();
								obj.CS$<>8__locals1 = <>8__1;
								if (!shaderPreLoader._battleWarmupAborted)
								{
									num2 = 11;
									continue;
								}
								goto end_IL_00db;
							case 18:
								((ShaderWarmup)(shaderWarmup5)).StartTimeout((Mathf.Max((1908845755), (shaderPreLoader._battleTimeoutDeadline - Time.realtimeSinceStartup))));
								goto IL_0303;
							case 15:
							{
								UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(((AsyncOperationHandle<GameObject>*)((nint)(&asyncOperationHandle)))->Result));
								eTTask2 = ETTask.Create((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								shaderWarmup5 = ((GameObject)(((AsyncOperationHandle<GameObject>*)((nint)(&asyncOperationHandle)))->Result)).GetComponent<ShaderWarmup>();
								shaderWarmup5._warmupType = (ShaderWarmUpType)ExprUtility.Xor((-2097817526), (-2097817525));
								shaderWarmup5._prefabNameList = warmupUnitPlan.Groups;
								shaderWarmup5._warmupTask = eTTask2;
								shaderWarmup5._logTag = ZString.Concat((string)(logTag), (string)("["), (string)(warmupUnitPlan.Name), (string)("]"));
								shaderWarmup5._exactQualityOnly = (byte)(1) != 0;
								shaderWarmup5._ignoreGlobalControl = (byte)(1) != 0;
								shaderWarmup5._enableCheckTimeOut = (byte)(1) != 0;
								shaderWarmup5._deferTimeout = (byte)(1) != 0;
								ShaderWarmup shaderWarmup7 = shaderWarmup5;
								if (!Application.isMobilePlatform)
								{
									shaderWarmup4 = shaderWarmup7;
									num2 = 7;
								}
								else
								{
									shaderWarmup4 = shaderWarmup7;
									num2 = 12;
								}
								continue;
							}
							case 19:
								eTTask = ((ETTask)(eTTask2)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 14;
									continue;
								}
								goto IL_01b5;
							case 8:
								warmupUnitPlan = obj.CS$<>8__locals1.units[<i>5__2];
								asyncOperationHandle = Addressables.InstantiateAsync((warmupUnitPlan.Address), (Transform)(null), (((byte)(0))) != 0, (((byte)(1))) != 0);
								((AsyncOperationHandle<GameObject>*)((nint)(&asyncOperationHandle)))->WaitForCompletion();
								if (((AsyncOperationHandle<GameObject>*)((nint)(&asyncOperationHandle)))->Status == (AsyncOperationStatus)ExprUtility.Xor((-2097817526), (-2097817525)))
								{
									num2 = 5;
									continue;
								}
								goto IL_030f;
							case 5:
								if (!(UnityEngine.Object)(((AsyncOperationHandle<GameObject>*)((nint)(&asyncOperationHandle)))->Result) == (UnityEngine.Object)(null))
								{
									num2 = 15;
									continue;
								}
								goto IL_030f;
							case 13:
								((ShaderWarmup)(shaderWarmup2)).SetCompleteCallback((Action<ShaderWarmup>)(action2));
								shaderPreLoader._battleWarmups.Add(shaderWarmup5);
								if (shaderPreLoader._battleTimeoutDeadline > 1913848805)
								{
									num2 = 18;
									continue;
								}
								goto IL_0303;
							case 12:
								shaderWarmup3 = shaderWarmup4;
								num3 = MobileBattleMsPerFrame;
								goto IL_0654;
							case 0:
								if (<i>5__2 >= <>8__1.units.Count)
								{
									goto end_IL_00db;
								}
								num2 = 6;
								continue;
							case 1:
								shaderWarmup = shaderWarmup2;
								action = (obj.CS$<>8__locals1.<>9__1 = (ShaderWarmup w) =>
								{
									obj.CS$<>8__locals1.<>4__this._battleWarmups.Remove(w);
								});
								break;
							case 2:
								((ETTask)(eTTask)).GetResult();
								goto IL_0291;
							case 11:
								if (shaderPreLoader._battleTimeoutDeadline > 1913848805)
								{
									num2 = 9;
									continue;
								}
								goto IL_026e;
							default:
								<i>5__2 = 0;
								goto IL_016e;
							case 3:
								{
									Log.LogError((string)(ZString.Concat((string)(logTag), (string)(" 单位预热 prefab 实例化失败："), (string)(warmupUnitPlan.Address))));
									goto IL_0291;
								}
								IL_0291:
								num2 = 20;
								continue;
								IL_01b5:
								num2 = 2;
								continue;
								IL_026e:
								num2 = 8;
								continue;
								IL_0654:
								timePerFrameMs = num3;
								shaderWarmup6 = shaderWarmup3;
								num2 = 17;
								continue;
								IL_030f:
								num2 = 3;
								continue;
								IL_0303:
								num2 = 19;
								continue;
								IL_016e:
								num2 = 0;
								continue;
							}
							action2 = action;
							shaderWarmup2 = shaderWarmup;
							num2 = 13;
							continue;
							end_IL_00db:
							break;
						}
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 0:
								shaderPreLoader._runningBattlePasses = ExprUtility.Subtract((shaderPreLoader._runningBattlePasses), (1));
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
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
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
		private struct <RunBootStep>d__114 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ShaderPreLoader <>4__this;

			public float progressEnd;

			public ShaderWarmup warmup;

			public float deadline;

			public int covered;

			private <>c__DisplayClass114_0 <>8__1;

			private GameObject <go>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ShaderPreLoader shaderPreLoader = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 8 : 13);
					float num4 = default;
					ETTask eTTask = default;
					ShaderWarmup shaderWarmup3 = default;
					ETTask eTTask2 = default;
					ShaderWarmup shaderWarmup = default;
					float timePerFrameMs = default;
					int num3 = default;
					while (true)
					{
						int num6;
						ShaderWarmup shaderWarmup2;
						float num5;
						switch (num2)
						{
						case 6:
							if (num4 <= 1913848805)
							{
								goto IL_015e;
							}
							num2 = 1;
							continue;
						case 21:
							((ETTask)(eTTask)).GetResult();
							if (((ShaderPreLoader)(shaderPreLoader)).ReleaseBootInstance((GameObject)(<go>5__2)))
							{
								num2 = 10;
								continue;
							}
							goto IL_0190;
						case 0:
							num6 = ((Time.realtimeSinceStartup < deadline) ? 1 : 0);
							goto IL_060f;
						case 17:
							<go>5__2 = ((UnityEngine.Component)(warmup)).gameObject;
							shaderPreLoader._bootInstances.Add(<go>5__2);
							num4 = ExprUtility.Subtract((deadline), (Time.realtimeSinceStartup));
							if (!shaderPreLoader._bootAborted)
							{
								num2 = 6;
								continue;
							}
							goto IL_015e;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_037f;
						case 20:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ec;
						case 22:
							((ShaderPreLoader)(shaderPreLoader)).ReleaseBootInstance((GameObject)(<go>5__2));
							flag = (byte)(0) != 0;
							break;
						case 16:
							<>8__1 = new <>c__DisplayClass114_0();
							<>8__1.<>4__this = <>4__this;
							<>8__1.progressEnd = progressEnd;
							num2 = ((UnityEngine.Object)(warmup) == (UnityEngine.Object)(null) ? 9 : 17);
							continue;
						case 23:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							shaderWarmup2 = shaderWarmup3;
							num5 = PcBattleMsPerFrame;
							goto IL_05ff;
						case 2:
							if (<>8__1.finished)
							{
								num2 = 19;
								continue;
							}
							goto IL_01fd;
						case 10:
							Log.Warning((string)(ZString.Concat((string)("[ShaderPreloader][启动编译]"), (string)(" 预热实例结束后没有释放，已兜底释放："), (string)(((UnityEngine.Object)(<go>5__2)).name))));
							goto IL_0190;
						case 15:
							((ETTask)(eTTask)).GetResult();
							shaderPreLoader._bootWarmup = null;
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_00ec;
						case 12:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							num6 = 0;
							goto IL_060f;
						case 9:
							flag = (byte)(0) != 0;
							break;
						case 18:
						{
							eTTask2 = ETTask.Create((((byte)(0))) != 0);
							UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(<go>5__2));
							warmup._warmupTask = eTTask2;
							warmup._exactQualityOnly = shaderPreLoader._bootExactQuality;
							warmup._ignoreGlobalControl = (byte)(1) != 0;
							warmup._deferTimeout = (byte)(1) != 0;
							ShaderWarmup shaderWarmup4 = warmup;
							if (!Application.isMobilePlatform)
							{
								shaderWarmup3 = shaderWarmup4;
								num2 = 4;
							}
							else
							{
								shaderWarmup3 = shaderWarmup4;
								num2 = 11;
							}
							continue;
						}
						case 19:
							if (!shaderPreLoader._bootAborted)
							{
								num2 = 0;
								continue;
							}
							goto IL_01fd;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 20 : 16);
							continue;
						case 3:
							ShaderPreLoader.SkipCoveredQuality((ShaderWarmup)(warmup), (covered));
							goto IL_04a7;
						case 11:
							shaderWarmup2 = shaderWarmup3;
							num5 = MobileBattleMsPerFrame;
							goto IL_05ff;
						case 7:
							shaderWarmup._timePerFrameMs = timePerFrameMs;
							warmup._frameBudgetRatio = BattleFrameBudgetRatio;
							warmup._useEngineAsyncWarmup = ShaderWarmup.BattleUseEngineAsyncWarmup;
							<>8__1.progressStart = shaderPreLoader._bootProgress;
							warmup._progressCallback = (float p) =>
							{
								<>8__1.<>4__this._bootProgress = Mathf.Max((<>8__1.<>4__this._bootProgress), (Mathf.Lerp((<>8__1.progressStart), (<>8__1.progressEnd), (p))));
							};
							<>8__1.finished = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							((ShaderWarmup)(warmup)).SetCompleteCallback((Action<ShaderWarmup>)((Action<ShaderWarmup>)((ShaderWarmup _) =>
							{
								<>8__1.finished = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							})));
							shaderPreLoader._bootWarmup = warmup;
							((ShaderWarmup)(warmup)).StartTimeout((num4));
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 23;
								continue;
							}
							goto IL_037f;
						case 1:
							if (covered > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 3;
								continue;
							}
							goto IL_04a7;
						case 14:
							{
								flag = (byte)num3 != 0;
								break;
							}
							IL_00ec:
							num2 = 21;
							continue;
							IL_04a7:
							num2 = 18;
							continue;
							IL_037f:
							num2 = 15;
							continue;
							IL_060f:
							num3 = num6;
							num2 = 14;
							continue;
							IL_01fd:
							num2 = 5;
							continue;
							IL_05ff:
							timePerFrameMs = num5;
							shaderWarmup = shaderWarmup2;
							num2 = 7;
							continue;
							IL_015e:
							num2 = 22;
							continue;
							IL_0190:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>8__1 = null;
					<go>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>8__1 = null;
				<go>5__2 = null;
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
		private struct <RunBootWarmup>d__100 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ShaderPreLoader <>4__this;

			public bool cached;

			public ShaderWarmUpType warmUpType;

			public List<string> battleUnits;

			public float timeoutSeconds;

			public ETTask task;

			private bool <completed>5__2;

			private int <quality>5__3;

			private int <savedTargetFps>5__4;

			private EngineWarmupSettings <engineSettings>5__5;

			private int <level>5__6;

			private bool <mobile>5__7;

			private int <covered>5__8;

			private List<string> <coveredUnits>5__9;

			private List<string> <units>5__10;

			private bool <unitsMerged>5__11;

			private float <startTime>5__12;

			private float <deadline>5__13;

			private AsyncOperationHandle<GameObject> <handle>5__14;

			private AsyncOperationHandle<GameObject> <prefetch>5__15;

			private int <prefetchIndex>5__16;

			private int <warmedUnits>5__17;

			private object <>u__1;

			private float <categoryEnd>5__18;

			private int <i>5__19;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ShaderPreLoader shaderPreLoader = <>4__this;
				try
				{
					int num2 = 1;
					while (true)
					{
						switch (num2)
						{
						case 0:
							<completed>5__2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							<quality>5__3 = 0;
							<savedTargetFps>5__4 = Application.targetFrameRate;
							<engineSettings>5__5 = default;
							break;
						default:
							if ((uint)num > (uint)5)
							{
								goto IL_0043;
							}
							break;
						}
						break;
						IL_0043:
						num2 = 0;
					}
					try
					{
						num2 = 0;
						ETTask<bool> eTTask2 = default;
						ref <RunBootWarmup>d__100 reference7 = default;
						object obj2 = default;
						bool flag = default;
						ref <RunBootWarmup>d__100 reference2 = default;
						ref <RunBootWarmup>d__100 reference8 = default;
						ref <RunBootWarmup>d__100 reference10 = default;
						ShaderWarmup shaderWarmup = default;
						List<string> list2 = default;
						List<string> list4 = default;
						int num4 = default;
						ref <RunBootWarmup>d__100 reference6 = default;
						ETTask eTTask = default;
						ref <RunBootWarmup>d__100 reference4 = default;
						List<string> list6 = default;
						List<string> list5 = default;
						int num8 = default;
						ref <RunBootWarmup>d__100 reference17 = default;
						int num14 = default;
						ref <RunBootWarmup>d__100 reference16 = default;
						float num13 = default;
						ref <RunBootWarmup>d__100 reference15 = default;
						int num12 = default;
						ref <RunBootWarmup>d__100 reference13 = default;
						int num10 = default;
						ShaderPreloader_OnStart shaderPreloader_OnStart = default;
						int count = default;
						string current = default;
						ref <RunBootWarmup>d__100 reference19 = default;
						List<string> list9 = default;
						int num19 = default;
						ShaderWarmup shaderWarmup2 = default;
						List<string> list8 = default;
						float num20 = default;
						ref <RunBootWarmup>d__100 reference20 = default;
						AsyncOperationHandle<GameObject> asyncOperationHandle2 = default;
						int num18 = default;
						object obj4 = default;
						object obj5 = default;
						int num24 = default;
						ref <RunBootWarmup>d__100 reference22 = default;
						ref <RunBootWarmup>d__100 reference23 = default;
						int num27 = default;
						int num26 = default;
						object obj7 = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								if (num != 5)
								{
									goto IL_00fa;
								}
								num2 = 4;
								break;
							default:
								{
									if ((uint)num > (uint)ExprUtility.Add((2018297415), (-2018297411)))
									{
										goto IL_00d7;
									}
									goto IL_00fa;
								}
								IL_00fa:
								try
								{
									switch (num)
									{
									default:
										num2 = 6;
										goto IL_0106;
									case 1:
										num2 = 28;
										goto IL_0106;
									case 0:
										num2 = 15;
										goto IL_0106;
									case 2:
									case 3:
									case 4:
										break;
										IL_0106:
										while (true)
										{
											ref <RunBootWarmup>d__100 reference14;
											int num11;
											ref <RunBootWarmup>d__100 reference9;
											ref <RunBootWarmup>d__100 reference12;
											int num9;
											List<string> list;
											List<string> list3;
											int num7;
											ref <RunBootWarmup>d__100 reference5;
											object obj;
											ref <RunBootWarmup>d__100 reference11;
											float num6;
											ref <RunBootWarmup>d__100 reference;
											int num3;
											int num5;
											ref <RunBootWarmup>d__100 reference3;
											switch (num2)
											{
											case 10:
												num = (<>1__state = 1);
												<>u__1 = eTTask2;
												((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
												return;
											case 27:
												reference7.<units>5__10 = ShaderPreLoader.BuildBootUnitAddresses((List<string>)(obj2), ((flag ? ((byte)1) : ((byte)0))) != 0);
												if (cached)
												{
													reference2 = ref this;
													num2 = 33;
												}
												else
												{
													reference2 = ref this;
													num2 = 46;
												}
												continue;
											case 18:
												reference14 = ref reference8;
												num11 = ShaderPreLoader.ResolveBattleWarmupLevel();
												goto IL_0a28;
											case 42:
												if (s_deviceGrade <= 0)
												{
													num2 = 29;
													continue;
												}
												goto IL_01d6;
											case 26:
												<mobile>5__7 = ShaderPreLoader.IsMobileWarmup;
												shaderPreLoader._bootExactQuality = ShaderPreLoader.UseExactBootQuality(((cached ? ((byte)1) : ((byte)0))) != 0);
												reference9 = ref this;
												if (!cached)
												{
													reference10 = ref reference9;
													num2 = 30;
													continue;
												}
												goto IL_0a46;
											case 4:
												reference12 = ref reference10;
												num9 = ShaderPreLoader.BootShaderCache.CoveredQuality;
												goto IL_0a62;
											case 21:
												<startTime>5__12 = Time.realtimeSinceStartup;
												<deadline>5__13 = <startTime>5__12 + timeoutSeconds;
												Log.Info((string)(ZString.Format((string)("{0} 开始：cached={1} 分类={2} 单位={3} 分级=L{4}"), (string)("[ShaderPreloader][启动编译]"), ((cached ? ((byte)1) : ((byte)0))) != 0, (ShaderWarmUpType)((int)warmUpType), (<units>5__10.Count), (<level>5__6))));
												<completed>5__2 = (byte)(1) != 0;
												if (warmUpType != ShaderWarmUpType.Unknown)
												{
													num2 = 3;
													continue;
												}
												goto IL_03a7;
											case 3:
												shaderWarmup = ShaderPreLoader.InstantiateWarmup((string)("ShaderCollection/ShaderVariantsPrefab.prefab"), (ShaderWarmUpType)((int)warmUpType), (List<string>)(null));
												shaderPreLoader._bootProgress = 1555229842;
												if ((UnityEngine.Object)(shaderWarmup) != (UnityEngine.Object)(null))
												{
													num2 = 11;
													continue;
												}
												goto IL_03bf;
											case 47:
												list = list2;
												list3 = list4;
												num7 = (int)shaderPreLoader._cachedBootScope;
												goto IL_0af8;
											case 0:
												flag = (byte)num4 != 0;
												if (!cached)
												{
													reference6 = ref this;
													num2 = 1;
												}
												else
												{
													reference6 = ref this;
													num2 = 48;
												}
												continue;
											case 1:
												reference5 = ref reference6;
												obj = battleUnits;
												goto IL_0a9c;
											case 39:
												<level>5__6 = Mathf.Clamp((PlayerPrefs.GetInt((string)("ShaderWarmupBattleLevel"), (<level>5__6))), (1), (4));
												goto IL_01d6;
											case 29:
												if (BattleWarmupLevelOverride <= ExprUtility.Multiply((-1691519837), (0)))
												{
													num2 = 39;
													continue;
												}
												goto IL_01d6;
											case 15:
												eTTask = (ETTask)<>u__1;
												<>u__1 = null;
												num = (<>1__state = -1);
												goto IL_0613;
											case 23:
												reference11 = ref reference4;
												num6 = 1671585825;
												goto IL_0b34;
											case 45:
												<coveredUnits>5__9 = shaderWarmup.startupWarmupUnits;
												goto IL_07ed;
											case 33:
												reference = ref reference2;
												num3 = ((ExprUtility.And(((int)shaderPreLoader._cachedBootScope), (95)) == 0) ? 1 : 0);
												goto IL_0ac8;
											case 19:
												if (<level>5__6 < 2)
												{
													num2 = 7;
													continue;
												}
												goto IL_09e1;
											case 17:
												num5 = ((((uint)shaderPreLoader._cachedBootScope & (uint)16) > (uint)(0)) ? 1 : 0);
												goto IL_0a72;
											case 37:
												ShaderPreLoader.AddPrefabStartupUnits((List<string>)(list6), (List<string>)(list5), (ShaderPreLoader.CachedBootScope)(num8));
												goto IL_03bf;
											case 34:
												reference17.<covered>5__8 = num14;
												<coveredUnits>5__9 = null;
												num2 = (cached ? 17 : 14);
												continue;
											case 31:
											{
												List<string> list7 = <units>5__10;
												List<string> startupWarmupUnits = shaderWarmup.startupWarmupUnits;
												if (!cached)
												{
													list4 = startupWarmupUnits;
													list2 = list7;
													num2 = 40;
												}
												else
												{
													list4 = startupWarmupUnits;
													list2 = list7;
													num2 = 47;
												}
												continue;
											}
											case 22:
												num = (<>1__state = 0);
												<>u__1 = eTTask;
												((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
												return;
											case 13:
												reference16.<categoryEnd>5__18 = num13;
												eTTask2 = ((ETTask<bool>)(((ShaderPreLoader)(shaderPreLoader)).RunBootStep((ShaderWarmup)(shaderWarmup), (<deadline>5__13), (<categoryEnd>5__18), (<covered>5__8)))).GetAwaiter();
												if (!((ETTask<bool>)(eTTask2)).IsCompleted)
												{
													num2 = 10;
													continue;
												}
												goto IL_071d;
											case 36:
												reference3 = ref this;
												if (<unitsMerged>5__11)
												{
													reference4 = ref reference3;
													num2 = 44;
													continue;
												}
												goto IL_0b18;
											case 48:
												reference5 = ref reference6;
												obj = null;
												goto IL_0a9c;
											case 7:
												warmUpType &= (ShaderWarmUpType)-513;
												goto IL_09e1;
											case 40:
												list = list2;
												list3 = list4;
												num7 = 95;
												goto IL_0af8;
											case 11:
												shaderWarmup._logTag = ZString.Concat((string)("[ShaderPreloader][启动编译]"), (string)("[分类]"));
												if (<covered>5__8 > 0)
												{
													num2 = 45;
													continue;
												}
												goto IL_07ed;
											case 43:
												reference15.<level>5__6 = num12;
												if (cached)
												{
													num2 = 42;
													continue;
												}
												goto IL_01d6;
											case 5:
												<quality>5__3 = ShaderPreLoader.BootQuality(((cached ? ((byte)1) : ((byte)0))) != 0);
												ShaderWarmup.SetWarmupQuality((<quality>5__3));
												ShaderPreLoader.InvalidateWarmedVariants((string)("启动编译着色器前"));
												if (!shaderPreLoader._bootAborted)
												{
													num2 = 20;
													continue;
												}
												goto end_IL_0106;
											case 2:
												reference14 = ref reference8;
												num11 = ExprUtility.Add((2018297415), (-2018297411));
												goto IL_0a28;
											case 8:
												reference13.<unitsMerged>5__11 = (byte)num10 != 0;
												if (cached)
												{
													num2 = 12;
													continue;
												}
												goto IL_092a;
											case 38:
												reference12 = ref reference10;
												num9 = 0;
												goto IL_0a62;
											case 35:
												((ShaderPreLoader)(shaderPreLoader)).ShowBootProgress();
												eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
												if (!((ETTask)(eTTask)).IsCompleted)
												{
													num2 = 22;
													continue;
												}
												goto IL_0613;
											case 32:
												shaderPreloader_OnStart = ShaderPreloader_OnStart.GetInstance();
												if ((UnityEngine.Object)(shaderPreloader_OnStart) != (UnityEngine.Object)(null))
												{
													num2 = 24;
													continue;
												}
												goto IL_09a9;
											case 12:
												<engineSettings>5__5 = ShaderPreLoader.ApplyCachedBootEngineSettings();
												goto IL_092a;
											case 25:
												reference11 = ref reference4;
												num6 = -874934629;
												goto IL_0b34;
											case 9:
											{
												bool flag2 = ((ETTask<bool>)(eTTask2)).GetResult();
												<completed>5__2 = flag2;
												shaderPreLoader._bootProgress = <categoryEnd>5__18;
												goto IL_03a7;
											}
											case 14:
												num5 = ExprUtility.Xor((-2097817526), (-2097817525));
												goto IL_0a72;
											case 30:
												reference9 = ref reference10;
												if (<quality>5__3 <= ShaderPreLoader.BootShaderCache.CoveredQuality)
												{
													goto IL_0a46;
												}
												reference10 = ref reference9;
												num2 = 4;
												continue;
											case 20:
												if (!cached)
												{
													reference8 = ref this;
													num2 = 2;
												}
												else
												{
													reference8 = ref this;
													num2 = 18;
												}
												continue;
											default:
												Application.targetFrameRate = (60);
												s_bootOwner = shaderPreLoader;
												shaderPreLoader._bootRunning = (byte)(1) != 0;
												shaderPreLoader._bootAborted = (byte)(0) != 0;
												shaderPreLoader._bootProgress = 1913848805;
												if (!cached)
												{
													num2 = 35;
													continue;
												}
												goto IL_0751;
											case 41:
												<handle>5__14 = default;
												<prefetch>5__15 = default;
												<prefetchIndex>5__16 = -1;
												<warmedUnits>5__17 = ExprUtility.Multiply((-1691519837), (0));
												break;
											case 28:
												eTTask2 = (ETTask<bool>)<>u__1;
												<>u__1 = null;
												num = (<>1__state = -1);
												goto IL_071d;
											case 24:
												Log.Info((string)(ZString.Concat((string)("[ShaderPreloader][启动编译]"), (string)(" 底包启动预热还在，先销毁"))));
												((ShaderPreloader_OnStart)(shaderPreloader_OnStart)).PauseShaderWarmup();
												((ShaderPreloader_OnStart)(shaderPreloader_OnStart)).DoDestroy();
												goto IL_09a9;
											case 44:
												reference3 = ref reference4;
												if (<units>5__10.Count != 0)
												{
													goto IL_0b18;
												}
												reference4 = ref reference3;
												num2 = 25;
												continue;
											case 46:
												reference = ref reference2;
												num3 = ExprUtility.Xor((-2097817526), (-2097817525));
												goto IL_0ac8;
											case 16:
												{
													((ETTask)(eTTask)).GetResult();
													goto IL_0751;
												}
												IL_0a9c:
												obj2 = obj;
												reference7 = ref reference5;
												num2 = 27;
												continue;
												IL_0751:
												num2 = 32;
												continue;
												IL_01d6:
												num2 = 19;
												continue;
												IL_09a9:
												num2 = 5;
												continue;
												IL_0af8:
												num8 = num7;
												list5 = list3;
												list6 = list;
												num2 = 37;
												continue;
												IL_092a:
												num2 = 21;
												continue;
												IL_03bf:
												num2 = 36;
												continue;
												IL_0a28:
												num12 = num11;
												reference15 = ref reference14;
												num2 = 43;
												continue;
												IL_0b18:
												reference4 = ref reference3;
												num2 = 23;
												continue;
												IL_03a7:
												num2 = 41;
												continue;
												IL_071d:
												num2 = 9;
												continue;
												IL_0a62:
												num14 = num9;
												reference17 = ref reference12;
												num2 = 34;
												continue;
												IL_0a72:
												num4 = num5;
												num2 = 0;
												continue;
												IL_0a46:
												reference10 = ref reference9;
												num2 = 38;
												continue;
												IL_09e1:
												num2 = 26;
												continue;
												IL_0ac8:
												num10 = num3;
												reference13 = ref reference;
												num2 = 8;
												continue;
												IL_07ed:
												num2 = 31;
												continue;
												IL_0b34:
												num13 = num6;
												reference16 = ref reference11;
												num2 = 13;
												continue;
												IL_0613:
												num2 = 16;
												continue;
											}
											goto end_IL_09ee;
											continue;
											end_IL_0106:
											break;
										}
										goto end_IL_00fa;
										end_IL_09ee:
										break;
									}
									try
									{
										num2 = 8;
										while (true)
										{
											int num15;
											switch (num2)
											{
											case 5:
												if (!shaderPreLoader._cachedBootUnitsReady)
												{
													num2 = 7;
													break;
												}
												goto IL_0b9b;
											case 6:
												if (<unitsMerged>5__11)
												{
													goto end_IL_0b4c;
												}
												goto IL_0c46;
											default:
												switch (num - 2)
												{
												case 0:
													num2 = 1;
													goto end_IL_0b4e;
												default:
													num2 = 4;
													goto end_IL_0b4e;
												case 1:
													num2 = 3;
													break;
												case 2:
													num2 = 28;
													break;
												}
												goto IL_0e26;
											case 10:
												eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
												if (!((ETTask)(eTTask)).IsCompleted)
												{
													num2 = 0;
													break;
												}
												goto IL_0cd4;
											case 9:
												if (!(Time.realtimeSinceStartup < <deadline>5__13))
												{
													goto IL_0b9b;
												}
												num2 = 10;
												break;
											case 7:
												if (!shaderPreLoader._bootAborted)
												{
													num2 = 9;
													break;
												}
												goto IL_0b9b;
											case 0:
												num = (<>1__state = 2);
												<>u__1 = eTTask;
												((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
												return;
											case 1:
												eTTask = (ETTask)<>u__1;
												<>u__1 = null;
												num = (<>1__state = -1);
												goto IL_0cd4;
											case 4:
												<i>5__19 = 0;
												goto IL_130f;
											case 11:
												((ETTask)(eTTask)).GetResult();
												goto IL_0c46;
											case 2:
												if (<i>5__19 >= <units>5__10.Count)
												{
													num2 = 6;
													break;
												}
												goto IL_1076;
											case 3:
												{
													count = <units>5__10.Count;
													List<string>.Enumerator enumerator = ShaderPreLoader.BuildBootUnitAddresses((List<string>)(shaderPreLoader._cachedBootUnits), (((byte)(0))) != 0).GetEnumerator();
													try
													{
														while (true)
														{
															IL_0dc7:
															num2 = 2;
															while (true)
															{
																switch (num2)
																{
																default:
																	current = enumerator.Current;
																	if (!<units>5__10.Contains(current))
																	{
																		num2 = 0;
																		continue;
																	}
																	break;
																case 2:
																	if (enumerator.MoveNext())
																	{
																		num2 = 1;
																		continue;
																	}
																	goto end_IL_0d6a;
																case 0:
																	<units>5__10.Add(current);
																	break;
																}
																goto IL_0dc7;
																continue;
																end_IL_0d6a:
																break;
															}
															break;
														}
													}
													finally
													{
														num2 = 0;
														while (true)
														{
															switch (num2)
															{
															default:
																if (num < 0)
																{
																	goto IL_0e06;
																}
																break;
															case 1:
																((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
																break;
															}
															break;
															IL_0e06:
															num2 = 1;
														}
													}
													num2 = 6;
													goto IL_0e26;
												}
												IL_1076:
												num2 = 25;
												goto IL_0e26;
												IL_130f:
												num2 = 36;
												goto IL_0e26;
												IL_0c46:
												num2 = 5;
												break;
												IL_0cd4:
												num2 = 11;
												break;
												IL_0e26:
												while (true)
												{
													int num16;
													ref <RunBootWarmup>d__100 reference18;
													AsyncOperationHandle<GameObject> asyncOperationHandle;
													object obj6;
													int num17;
													object obj3;
													switch (num2)
													{
													case 12:
														num16 = 0;
														goto IL_1781;
													case 35:
														<completed>5__2 = (byte)(0) != 0;
														Log.Warning((string)(ZString.Concat((string)("[ShaderPreloader][启动编译]"), (string)(" 单位加载或实例化失败："), (string)(<units>5__10[<i>5__19]))));
														goto IL_1082;
													case 24:
														break;
													case 28:
														eTTask2 = (ETTask<bool>)<>u__1;
														<>u__1 = null;
														num = (<>1__state = -1);
														goto IL_0ff7;
													case 29:
														goto end_IL_0e26;
													case 10:
														goto IL_100f;
													case 36:
														if (!shaderPreLoader._bootAborted)
														{
															num2 = 7;
															continue;
														}
														goto end_IL_0b4c;
													case 32:
														if (!((AsyncOperationHandle<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <handle>5__14)))->IsValid())
														{
															num2 = 1;
															continue;
														}
														goto IL_13ba;
													case 26:
														goto IL_1053;
													case 34:
														reference18 = ref reference19;
														asyncOperationHandle = <prefetch>5__15;
														goto IL_1739;
													case 5:
														num16 = (list9.Contains(<units>5__10[<i>5__19]) ? 1 : 0);
														goto IL_1781;
													case 11:
														goto IL_10b7;
													case 31:
														num = (<>1__state = 4);
														<>u__1 = eTTask2;
														((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
														return;
													case 3:
														eTTask = (ETTask)<>u__1;
														<>u__1 = null;
														num = (<>1__state = -1);
														goto IL_169d;
													case 18:
														<completed>5__2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
														goto IL_1082;
													case 9:
														shaderPreLoader._bootProgress = <categoryEnd>5__18;
														goto IL_0fbe;
													default:
														goto IL_11b7;
													case 30:
													{
														int num21 = num19;
														eTTask2 = ((ETTask<bool>)(((ShaderPreLoader)(shaderPreLoader)).RunBootStep((ShaderWarmup)(shaderWarmup2), (<deadline>5__13), (<categoryEnd>5__18), (num21)))).GetAwaiter();
														if (!((ETTask<bool>)(eTTask2)).IsCompleted)
														{
															num2 = 31;
															continue;
														}
														goto IL_0ff7;
													}
													case 7:
														goto IL_126d;
													case 22:
														goto IL_1293;
													case 14:
														if (list8.Count <= ExprUtility.Multiply((-1691519837), (0)))
														{
															goto IL_1082;
														}
														goto IL_1703;
													case 25:
														num20 = (<unitsMerged>5__11 ? -874934629 : 1674237483);
														num2 = 33;
														continue;
													case 15:
														reference20.<handle>5__14 = asyncOperationHandle2;
														<prefetch>5__15 = default;
														<prefetchIndex>5__16 = -1;
														if (ExprUtility.Add((<i>5__19), (1)) < <units>5__10.Count)
														{
															num2 = 13;
															continue;
														}
														goto IL_16d6;
													case 40:
														eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
														if (!((ETTask)(eTTask)).IsCompleted)
														{
															num2 = 27;
															continue;
														}
														goto IL_169d;
													case 19:
														((ETTask)(eTTask)).GetResult();
														goto IL_13ba;
													case 13:
														<prefetch>5__15 = ShaderPreLoader.PrefetchBootUnit((string)(<units>5__10[ExprUtility.Add((<i>5__19), (ExprUtility.Xor((-2097817526), (-2097817525))))]));
														<prefetchIndex>5__16 = <i>5__19 + (1);
														goto IL_16d6;
													case 4:
														if ((UnityEngine.Object)(((AsyncOperationHandle<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <handle>5__14)))->Result) != (UnityEngine.Object)(null))
														{
															num2 = 21;
															continue;
														}
														goto IL_0f67;
													case 21:
														obj6 = ShaderPreLoader.SelectUnitGroups((ShaderWarmup)(((GameObject)(((AsyncOperationHandle<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <handle>5__14)))->Result)).GetComponent<ShaderWarmup>()), (<level>5__6), ((<mobile>5__7 ? ((byte)1) : ((byte)0))) != 0);
														goto IL_1749;
													case 33:
														goto IL_1496;
													case 0:
														if (list8.Count > 0)
														{
															num2 = 37;
															continue;
														}
														goto IL_0ef9;
													case 20:
														goto IL_1507;
													case 41:
														if (((AsyncOperationHandle<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <handle>5__14)))->Status == (AsyncOperationStatus)(1))
														{
															num2 = 4;
															continue;
														}
														goto IL_0f67;
													case 38:
														if (num18 == 0)
														{
															num2 = 39;
															continue;
														}
														num17 = <covered>5__8;
														goto IL_178f;
													case 39:
														num17 = ExprUtility.Multiply((-1691519837), (0));
														goto IL_178f;
													case 1:
														<completed>5__2 = (byte)(0) != 0;
														Log.Warning((string)(ZString.Concat((string)("[ShaderPreloader][启动编译]"), (string)(" 单位加载句柄无效："), (string)(<units>5__10[<i>5__19]))));
														shaderPreLoader._bootProgress = <categoryEnd>5__18;
														goto IL_0fbe;
													case 16:
														if (!shaderPreLoader._bootAborted)
														{
															num2 = 8;
															continue;
														}
														goto end_IL_0b4c;
													case 17:
														reference18 = ref reference19;
														asyncOperationHandle = ShaderPreLoader.PrefetchBootUnit((string)(<units>5__10[<i>5__19]));
														goto IL_1739;
													case 27:
														num = (<>1__state = 3);
														<>u__1 = eTTask;
														((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
														return;
													case 23:
														list8 = (List<string>)obj4;
														if (list8 != null)
														{
															num2 = 0;
															continue;
														}
														goto IL_0ef9;
													case 8:
														if (!(Time.realtimeSinceStartup >= <deadline>5__13))
														{
															num2 = 41;
															continue;
														}
														goto end_IL_0b4c;
													case 37:
														obj3 = ShaderPreLoader.InstantiateWarmup((string)(<units>5__10[<i>5__19]), (ShaderWarmUpType)(1), (List<string>)(list8));
														goto IL_1757;
													case 2:
														{
															num15 = <warmedUnits>5__17;
															<warmedUnits>5__17 = num15 + (1);
															goto IL_1082;
														}
														IL_169d:
														num2 = 19;
														continue;
														IL_1739:
														asyncOperationHandle2 = asyncOperationHandle;
														reference20 = ref reference18;
														num2 = 15;
														continue;
														IL_178f:
														num19 = num17;
														num2 = 30;
														continue;
														IL_0ef9:
														obj3 = null;
														goto IL_1757;
														IL_1757:
														obj5 = obj3;
														num2 = 20;
														continue;
														IL_0f67:
														obj6 = null;
														goto IL_1749;
														IL_1749:
														obj4 = obj6;
														num2 = 23;
														continue;
														IL_13ba:
														num2 = 24;
														continue;
														IL_1781:
														num18 = num16;
														num2 = 38;
														continue;
														IL_16d6:
														num2 = 32;
														continue;
														IL_0ff7:
														num2 = 26;
														continue;
														IL_1082:
														num2 = 9;
														continue;
														IL_0fbe:
														num2 = 29;
														continue;
													}
													if (!((AsyncOperationHandle<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <handle>5__14)))->IsDone)
													{
														num2 = 10;
														continue;
													}
													goto IL_12e7;
													IL_1507:
													shaderWarmup2 = (ShaderWarmup)obj5;
													Addressables.Release((<handle>5__14));
													<handle>5__14 = default;
													if ((UnityEngine.Object)(shaderWarmup2) != (UnityEngine.Object)(null))
													{
														num2 = 11;
														continue;
													}
													if (list8 != null)
													{
														num2 = 14;
														continue;
													}
													goto IL_1703;
													IL_10b7:
													shaderWarmup2._logTag = ZString.Concat((string)("[ShaderPreloader][启动编译]"), (string)("["), (string)(Path.GetFileNameWithoutExtension(<units>5__10[<i>5__19])), (string)("]"));
													List<string> list10 = <coveredUnits>5__9;
													if (list10 == null)
													{
														list9 = list10;
														num2 = 12;
													}
													else
													{
														list9 = list10;
														num2 = 5;
													}
													continue;
													IL_100f:
													if (!shaderPreLoader._bootAborted)
													{
														num2 = 22;
														continue;
													}
													goto IL_12e7;
													IL_12e7:
													num2 = 16;
													continue;
													IL_1496:
													float num22 = num20;
													<categoryEnd>5__18 = Mathf.Lerp((shaderPreLoader._bootProgress), (num22), (ExprUtility.Divide((1908845755), (<units>5__10.Count - <i>5__19))));
													if (<prefetchIndex>5__16 != <i>5__19)
													{
														reference19 = ref this;
														num2 = 17;
													}
													else
													{
														reference19 = ref this;
														num2 = 34;
													}
													continue;
													IL_1053:
													num2 = ((!((ETTask<bool>)(eTTask2)).GetResult()) ? 18 : 2);
													continue;
													IL_1293:
													if (!(Time.realtimeSinceStartup < <deadline>5__13))
													{
														goto IL_12e7;
													}
													num2 = 40;
													continue;
													IL_1703:
													num2 = 35;
													continue;
													end_IL_0e26:
													break;
												}
												num15 = <i>5__19;
												<i>5__19 = num15 + (1);
												goto IL_130f;
												IL_126d:
												if (Time.realtimeSinceStartup < <deadline>5__13)
												{
													num2 = 2;
													break;
												}
												goto end_IL_0b4c;
												IL_0b9b:
												num2 = 3;
												break;
												IL_11b7:
												<unitsMerged>5__11 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
												Log.Info((string)(ZString.Format((string)("{0} 读完配置，补上 {1} 个战斗单位，共 {2} 个"), (string)("[ShaderPreloader][启动编译]"), (ExprUtility.Subtract((<units>5__10.Count), (count))), (<units>5__10.Count))));
												if (<i>5__19 < <units>5__10.Count)
												{
													goto IL_1076;
												}
												goto end_IL_0b4c;
												end_IL_0b4e:
												break;
											}
											continue;
											end_IL_0b4c:
											break;
										}
									}
									finally
									{
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											case 2:
												Addressables.Release((<handle>5__14));
												goto IL_17e1;
											default:
												if (num < 0)
												{
													num2 = 1;
													break;
												}
												goto end_IL_17a9;
											case 4:
												Addressables.Release((<prefetch>5__15));
												goto end_IL_17a9;
											case 3:
												if (((AsyncOperationHandle<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <prefetch>5__15)))->IsValid())
												{
													num2 = 4;
													break;
												}
												goto end_IL_17a9;
											case 1:
												{
													if (((AsyncOperationHandle<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <handle>5__14)))->IsValid())
													{
														num2 = 2;
														break;
													}
													goto IL_17e1;
												}
												IL_17e1:
												num2 = 3;
												break;
											}
											continue;
											end_IL_17a9:
											break;
										}
									}
									num2 = 0;
									while (true)
									{
										ref <RunBootWarmup>d__100 reference24;
										int num28;
										ref <RunBootWarmup>d__100 reference21;
										int num23;
										int num25;
										switch (num2)
										{
										default:
											reference24 = ref this;
											num28 = (<completed>5__2 ? 1 : 0);
											if (<unitsMerged>5__11)
											{
												num24 = num28;
												reference22 = ref reference24;
												num2 = 4;
												continue;
											}
											goto IL_1913;
										case 4:
											reference24 = ref reference22;
											num28 = num24;
											if (!shaderPreLoader._bootAborted)
											{
												num24 = num28;
												reference22 = ref reference24;
												num2 = 1;
												continue;
											}
											goto IL_1913;
										case 5:
											reference23.<completed>5__2 = (byte)(num27 & num26) != 0;
											obj7 = (<completed>5__2 ? "{0} 完成，预热 {2}/{3} 个战斗单位，耗时 {1:F1}s" : "{0} 未完成（加载失败、超时或中止），预热 {2}/{3} 个战斗单位，耗时 {1:F1}s");
											num2 = 2;
											continue;
										case 3:
											reference21 = ref reference22;
											num23 = num24;
											num25 = 0;
											goto IL_1923;
										case 1:
											reference21 = ref reference22;
											num23 = num24;
											num25 = ((Time.realtimeSinceStartup < <deadline>5__13) ? 1 : 0);
											goto IL_1923;
										case 2:
											{
												Log.Info((string)(ZString.Format((string)(obj7), (string)("[ShaderPreloader][启动编译]"), (ExprUtility.Subtract((Time.realtimeSinceStartup), (<startTime>5__12))), (<warmedUnits>5__17), (<units>5__10.Count))));
												<coveredUnits>5__9 = null;
												<units>5__10 = null;
												<handle>5__14 = default;
												<prefetch>5__15 = default;
												break;
											}
											IL_1923:
											num26 = num25;
											num27 = num23;
											reference23 = ref reference21;
											num2 = 5;
											continue;
											IL_1913:
											num24 = num28;
											reference22 = ref reference24;
											num2 = 3;
											continue;
										}
										break;
									}
									goto IL_1ac4;
									end_IL_00fa:;
								}
								catch (Exception ex)
								{
									switch (0)
									{
									default:
										<completed>5__2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
										Log.Error((Exception)(ex));
										break;
									}
									goto IL_1ac4;
								}
								goto end_IL_00b0;
								IL_1ac4:
								num2 = 6;
								break;
							}
							while (true)
							{
								switch (num2)
								{
								case 3:
									if (!shaderPreLoader._bootAborted)
									{
										num2 = 1;
										continue;
									}
									break;
								default:
									shaderPreLoader._bootProgress = -874934629;
									eTTask = ((ETTask)(((ShaderPreLoader)(shaderPreLoader)).ReleaseBootInstancesAsync())).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 2;
										continue;
									}
									goto IL_1ad0;
								case 5:
									ShaderPreLoader.BootShaderCache.Commit((<quality>5__3));
									break;
								case 4:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_1ad0;
								case 2:
									num = (<>1__state = 5);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 1:
									if (<quality>5__3 == ShaderPreLoader.BootQuality((((byte)(0))) != 0))
									{
										num2 = 5;
										continue;
									}
									break;
								case 0:
									{
										((ETTask)(eTTask)).GetResult();
										if (((cached ? 1 : 0) == 0) & <completed>5__2)
										{
											num2 = 3;
											continue;
										}
										break;
									}
									IL_1ad0:
									num2 = 0;
									continue;
								}
								break;
							}
							break;
							IL_00d7:
							num2 = 1;
							continue;
							end_IL_00b0:
							break;
						}
					}
					catch (Exception ex2)
					{
						switch (0)
						{
						default:
							Log.Error((Exception)(ex2));
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							if (num >= 0)
							{
								break;
							}
							try
							{
								num2 = 0;
								while (true)
								{
									switch (num2)
									{
									case 1:
										shaderPreLoader._bootUiVisible = (byte)(0) != 0;
										((ShaderPreLoader)(shaderPreLoader)).UpdateLoadingProgress((1908845755));
										break;
									default:
										ShaderPreLoader.RestoreEngineSettings((<engineSettings>5__5));
										if (shaderPreLoader._bootUiVisible)
										{
											num2 = 1;
											continue;
										}
										break;
									}
									break;
								}
							}
							finally
							{
								num2 = 3;
								ETTask eTTask3 = default;
								while (true)
								{
									switch (num2)
									{
									case 2:
										((ETTask)(eTTask3)).SetResult();
										break;
									case 1:
									{
										Application.targetFrameRate = (<savedTargetFps>5__4);
										shaderPreLoader._bootRunning = (byte)(0) != 0;
										shaderPreLoader._bootWarmup = null;
										s_bootOwner = null;
										shaderPreLoader.isWarming = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
										ETTask eTTask4 = task;
										if (eTTask4 == null)
										{
											eTTask3 = eTTask4;
											num2 = 0;
										}
										else
										{
											eTTask3 = eTTask4;
											num2 = 2;
										}
										continue;
									}
									default:
										if (num < 0)
										{
											num2 = 1;
											continue;
										}
										break;
									case 0:
										break;
									}
									break;
								}
							}
							break;
						}
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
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
		private struct <WaitCachedBootWarmup>d__99 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ShaderPreLoader <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ShaderPreLoader shaderPreLoader = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 5);
					ETTask eTTask = default;
					ETTask cachedBootTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							if (((ETTask)(cachedBootTask)).IsCompleted)
							{
								break;
							}
							num2 = 4;
							continue;
						default:
							cachedBootTask = shaderPreLoader._cachedBootTask;
							if (cachedBootTask != null)
							{
								num2 = 0;
								continue;
							}
							break;
						case 4:
							shaderPreLoader._cachedBootUnitsReady = (byte)(1) != 0;
							((ShaderPreLoader)(shaderPreLoader)).ShowBootProgress();
							Log.Info((string)(ZString.Format((string)("{0} 进登录前冷启动预热还没结束（{1:F0}%），显示编译界面等待"), (string)("[ShaderPreloader][启动编译]"), (ExprUtility.Multiply((((ShaderPreLoader)(shaderPreLoader)).GetWarmupProgress()), (-1148162845))))));
							eTTask = ((ETTask)(cachedBootTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0087;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0087;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0087:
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

		public List<ShaderWarmup> _shaderWarmupList = new List<ShaderWarmup>();

		private int _lastReportedPercent = -1;

		private float _lastProgressUpdateTime;

		private const float PROGRESS_UPDATE_INTERVAL = 0.5f;

		public static bool enable = (byte)(1) != 0;

		private bool isWarming;

		public static float MobileBattleTimeoutSeconds = -21897952;

		public static float PcBattleTimeoutSeconds = -18040530;

		public static float MobileBattleMsPerFrame = -1553389130;

		public static float PcBattleMsPerFrame = 942803408;

		public static float BattleFrameBudgetRatio = 2016692562;

		public const string PcOnlyGroupSuffix = "|pc";

		public const string BattleCommonGroup = "BattleCommon";

		public static bool SimulateMobileWarmup;

		private const string BattleLogTag = "[BattleShaderWarmup]";

		private const string BattleMirrorLogTag = "[BattleShaderWarmup][镜面反射]";

		private readonly List<ShaderWarmup> _battleWarmups = new List<ShaderWarmup>();

		private float _battleTimeoutDeadline = 943836882;

		private Action<float> _battleProgressCallback;

		private float _battleProgress;

		private float _unitProgress;

		private float _mirrorProgress;

		private bool _hasMirrorWarmup;

		private readonly List<AsyncOperationHandle<GameObject>> _battleShaderHolds = new List<AsyncOperationHandle<GameObject>>();

		public const string WarmupUnitAssetDir = "Assets/ArtRes/Shaders/ShaderCollection/WarmupUnits";

		private const string WarmupUnitAddressPrefix = "ShaderCollection/WarmupUnits/";

		public static int BattleWarmupLevelOverride = ExprUtility.Multiply((-1691519837), (0));

		private static int s_deviceGrade;

		private bool _battleUnitPassRunning;

		private int _runningBattlePasses;

		private bool _battleWarmupAborted;

		private static ShaderPreLoader s_battleOwner;

		public const string WarmupQualityPrefsKey = "ShaderWarmupQuality";

		private const int RecentWarmupUnitCapacity = 32;

		public static bool StartupUnitWarmupEnable = (byte)(1) != 0;

		private const string StartupUnitWarmupDebugPrefsKey = "ShaderWarmupStartupUnitsDebug";

		public const int WarmupQualityLow = 1;

		public const int WarmupQualityMiddle = 2;

		public const int WarmupQualityHigh = 3;

		private static int s_appliedQuality;

		private static bool s_qualityProfileReady;

		private static readonly FieldInfo s_warmedKeysField = typeof(ShaderWarmup).GetField("s_warmedVariantKeys", (BindingFlags)(40));

		public static bool SilentWarmupEnable = (byte)(0) != 0;

		public static int SilentWarmupFrameInterval = 10;

		private const string BootLogTag = "[ShaderPreloader][启动编译]";

		private bool _bootRunning;

		private bool _bootAborted;

		private const float BootCategoryLoaded = 0.05f;

		private const float BootCategoryDone = 0.5f;

		private const float BootUnitsDone = 0.98f;

		private float _bootProgress;

		private ShaderWarmup _bootWarmup;

		private static ShaderPreLoader s_bootOwner;

		private readonly List<GameObject> _bootInstances = new List<GameObject>();

		private bool _bootUiVisible;

		public static float CachedBootTimeoutSeconds = -954085569;

		private const ShaderWarmUpType MobileBootWarmupType = ShaderWarmUpType.Character | ShaderWarmUpType.Effect | ShaderWarmUpType.Scene | ShaderWarmUpType.UI | ShaderWarmUpType.Common | ShaderWarmUpType.CustomSVC_XUZHANG | ShaderWarmUpType.CharacterCapture;

		private const ShaderWarmUpType CachedCategories = ShaderWarmUpType.UI | ShaderWarmUpType.Common;

		private ETTask _cachedBootTask;

		private List<string> _cachedBootUnits;

		private bool _cachedBootUnitsReady;

		private CachedBootScope _cachedBootScope;

		public const CachedBootScope DefaultCachedBootScope = CachedBootScope.AllUnits | CachedBootScope.Categories;

		public static ShaderWarmUpType CachedBootCategoryTypes = (ShaderWarmUpType)(958);

		private const string BattleSceneUnitAddressPrefix = "ShaderCollection/WarmupUnits/Scenes_Battle_";

		public static int CachedBootAsyncBatchSize = 256;

		public static int CachedBootAsyncMaxPending = 512;

		private const string CachedBootEnablePrefsKey = "ShaderWarmupCachedBootEnable";

		private const string CachedBootScopePrefsKey = "ShaderWarmupCachedBootScope";

		private const string CachedBootExactQualityPrefsKey = "ShaderWarmupCachedBootExactQuality";

		private const string CachedBootParallelPrefsKey = "ShaderWarmupCachedBootParallel";

		private bool _bootExactQuality;

		private const float BundleUnloadWaitSeconds = 3f;

		public static bool IsMobileWarmup
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!Application.isMobilePlatform)
						{
							return SimulateMobileWarmup;
						}
						break;
					case 0:
						return (byte)(1) != 0;
					}
					num = 0;
				}
			}
		}

		public static bool CachedBootWarmupEnable
		{
			get
			{
				return PlayerPrefs.GetInt((string)("ShaderWarmupCachedBootEnable"), (1)) == (1);
			}
			set
			{
				int num = 2;
				object obj3 = default;
				object obj = default;
				int num2 = default;
				while (true)
				{
					object obj2;
					int num3;
					switch (num)
					{
					case 3:
						obj2 = obj3;
						num3 = 0;
						goto IL_005e;
					case 1:
						obj2 = obj3;
						num3 = 1;
						goto IL_005e;
					case 0:
						{
							ShaderPreLoader.SavePrefsInt((string)(obj), (num2));
							return;
						}
						IL_005e:
						num2 = num3;
						obj = obj2;
						num = 0;
						continue;
					}
					if (!value)
					{
						obj3 = "ShaderWarmupCachedBootEnable";
						num = 3;
					}
					else
					{
						obj3 = "ShaderWarmupCachedBootEnable";
						num = 1;
					}
				}
			}
		}

		public static CachedBootScope CachedBootScopeSetting
		{
			get
			{
				return (CachedBootScope)PlayerPrefs.GetInt((string)("ShaderWarmupCachedBootScope"), (127));
			}
			set
			{
				ShaderPreLoader.SavePrefsInt((string)("ShaderWarmupCachedBootScope"), ((int)value));
			}
		}

		public static bool CachedBootExactQuality
		{
			get
			{
				return PlayerPrefs.GetInt((string)("ShaderWarmupCachedBootExactQuality"), (1)) == (1);
			}
			set
			{
				int num = 0;
				object obj3 = default;
				object obj = default;
				int num2 = default;
				while (true)
				{
					object obj2;
					int num3;
					switch (num)
					{
					case 1:
						obj2 = obj3;
						num3 = 0;
						goto IL_0067;
					case 3:
						obj2 = obj3;
						num3 = ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0067;
					case 2:
						{
							ShaderPreLoader.SavePrefsInt((string)(obj), (num2));
							return;
						}
						IL_0067:
						num2 = num3;
						obj = obj2;
						num = 2;
						continue;
					}
					if (!value)
					{
						obj3 = "ShaderWarmupCachedBootExactQuality";
						num = 1;
					}
					else
					{
						obj3 = "ShaderWarmupCachedBootExactQuality";
						num = 3;
					}
				}
			}
		}

		public static bool CachedBootParallelCompile
		{
			get
			{
				return PlayerPrefs.GetInt((string)("ShaderWarmupCachedBootParallel"), (0)) == ExprUtility.Xor((-2097817526), (-2097817525));
			}
			set
			{
				int num = 2;
				object obj3 = default;
				object obj = default;
				int num2 = default;
				while (true)
				{
					object obj2;
					int num3;
					switch (num)
					{
					case 3:
						obj2 = obj3;
						num3 = ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0067;
					case 1:
						obj2 = obj3;
						num3 = 0;
						goto IL_0067;
					case 0:
						{
							ShaderPreLoader.SavePrefsInt((string)(obj), (num2));
							return;
						}
						IL_0067:
						num2 = num3;
						obj = obj2;
						num = 0;
						continue;
					}
					if (!value)
					{
						obj3 = "ShaderWarmupCachedBootParallel";
						num = 1;
					}
					else
					{
						obj3 = "ShaderWarmupCachedBootParallel";
						num = 3;
					}
				}
			}
		}

		public bool HasCachedBootWarmup => _cachedBootTask != null;

		public CachedBootScope ActiveCachedBootScope => _cachedBootScope;

		public static bool StartupUnitWarmupDebugEnable
		{
			get
			{
				int num = 2;
				object obj3 = default;
				object obj = default;
				int num2 = default;
				while (true)
				{
					object obj2;
					int num3;
					switch (num)
					{
					case 0:
						obj2 = obj3;
						num3 = 1;
						goto IL_007b;
					case 1:
						obj2 = obj3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_007b;
					case 3:
						{
							return PlayerPrefs.GetInt((string)(obj), (num2)) == (1);
						}
						IL_007b:
						num2 = num3;
						obj = obj2;
						num = 3;
						continue;
					}
					if (ShaderPreLoader.BootShaderCache.CoveredQuality <= 0)
					{
						obj3 = "ShaderWarmupStartupUnitsDebug";
						num = 0;
					}
					else
					{
						obj3 = "ShaderWarmupStartupUnitsDebug";
						num = 1;
					}
				}
			}
			set
			{
				int num = 1;
				object obj3 = default;
				object obj = default;
				int num2 = default;
				while (true)
				{
					object obj2;
					int num3;
					switch (num)
					{
					case 2:
						obj2 = obj3;
						num3 = 1;
						goto IL_005e;
					case 3:
						obj2 = obj3;
						num3 = 0;
						goto IL_005e;
					case 0:
						{
							PlayerPrefs.SetInt((string)(obj), (num2));
							ShaderPreLoader.UpdateStartupUnits();
							PlayerPrefs.Save();
							return;
						}
						IL_005e:
						num2 = num3;
						obj = obj2;
						num = 0;
						continue;
					}
					if (!value)
					{
						obj3 = "ShaderWarmupStartupUnitsDebug";
						num = 3;
					}
					else
					{
						obj3 = "ShaderWarmupStartupUnitsDebug";
						num = 2;
					}
				}
			}
		}

		private void Awake()
		{
			Index.Define.BattleShaderWarmup = (byte)(1) != 0;
		}

		private void Update()
		{
			float num2 = default;
						goto __obf_state_295_default;
			__obf_state_295_2:
				num2 = Time.realtimeSinceStartup;
				if (num2 - _lastProgressUpdateTime < 1671585825)
				{
					return;
				}
				goto __obf_state_295_1;
			__obf_state_295_default:
				if (!_bootUiVisible)
				{
					return;
				}
				goto __obf_state_295_2;
			__obf_state_295_1:
				_lastProgressUpdateTime = num2;
				((ShaderPreLoader)(this)).UpdateLoadingProgress((_bootProgress));
				return;


		}

		private void ShowBootProgress()
		{
			_bootUiVisible = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			_lastReportedPercent = -1;
			_lastProgressUpdateTime = Time.realtimeSinceStartup;
			((ShaderPreLoader)(this)).UpdateLoadingProgress((_bootProgress));
		}

		public float GetWarmupProgress()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_shaderWarmupList.Count == 0)
					{
						goto IL_0039;
					}
					num = 3;
					break;
				case 0:
					if (_shaderWarmupList != null)
					{
						num = 1;
						break;
					}
					goto IL_0039;
				default:
					num = ((!_bootRunning) ? 0 : 4);
					break;
				case 4:
					return _bootProgress;
				case 3:
					{
						float num2 = 1913848805;
						List<ShaderWarmup>.Enumerator enumerator = _shaderWarmupList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00c6:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_0094;
									}
									ShaderWarmup current = enumerator.Current;
									num2 += ((ShaderWarmup)(current)).GetWarmupProgress();
									goto IL_00c6;
									continue;
									end_IL_0094:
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
						return 0 switch
						{
							_ => ExprUtility.Divide((num2), (_shaderWarmupList.Count)), 
						};
					}
					IL_0039:
					return 1913848805;
				}
			}
		}

		public void PreloadPrefabShaderWithDynamicMat(ETTask warmUpTask, List<string> prefabNameList = null)
		{
			((ShaderPreLoader)(this)).PreloadShader((ShaderWarmUpType)(33), (ETTask)(warmUpTask), (List<string>)(prefabNameList));
		}

		public void PreloadCommonShader(ETTask warmUpTask, List<string> battleUnits = null)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 4:
					((ETTask)(warmUpTask)).SetResult();
					return;
				case 3:
					((ShaderPreLoader)(this)).PreloadShader((ShaderWarmUpType)(144), (ETTask)(null), (List<string>)(null));
					goto IL_00be;
				case 0:
					if (!ShaderPreLoader.HasValidBootShaderCache())
					{
						num = 1;
						continue;
					}
					if (SilentWarmupEnable)
					{
						num = 3;
						continue;
					}
					goto IL_00be;
				case 2:
					((ETTask)(warmUpTask)).SetResult();
					return;
				case 1:
					{
						isWarming = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						((ETTask)(((ShaderPreLoader)(this)).RunBootWarmup((ShaderWarmUpType)(926), (ETTask)(warmUpTask), (List<string>)(battleUnits), (ShaderWarmup.WARMUP_TIMEOUT_SECONDS), (((byte)(0))) != 0))).Coroutine();
						return;
					}
					IL_00be:
					if (warmUpTask == null)
					{
						return;
					}
					num = 4;
					continue;
				}
				if (isWarming)
				{
					if (warmUpTask == null)
					{
						return;
					}
					num = 2;
				}
				else
				{
					num = 0;
				}
			}
		}

		public void StartCachedBootWarmup()
		{
			int num = 1;
			CachedBootScope cachedBootScope = default;
			ShaderWarmUpType shaderWarmUpType = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					cachedBootScope = (CachedBootScope)((int)ShaderPreLoader.CachedBootScopeSetting & 32);
					shaderWarmUpType = (ShaderWarmUpType)((int)CachedBootCategoryTypes & (144));
					num = ((cachedBootScope != CachedBootScope.None && shaderWarmUpType != ShaderWarmUpType.Unknown) ? 4 : 6);
					break;
				default:
					if (_cachedBootTask != null)
					{
						return;
					}
					num = 0;
					break;
				case 2:
					if (!ShaderPreLoader.BootShaderCache.CheckContent())
					{
						return;
					}
					num = 3;
					break;
				case 3:
					if (ShaderPreLoader.CachedBootWarmupEnable)
					{
						num = 5;
						break;
					}
					return;
				case 0:
					if (isWarming)
					{
						return;
					}
					num = 2;
					break;
				case 6:
					Log.Info((string)(ZString.Concat((string)("[ShaderPreloader][启动编译]"), (string)(" 冷启动预热范围为空，跳过"))));
					return;
				case 4:
					isWarming = (byte)(1) != 0;
					_bootUiVisible = (byte)(0) != 0;
					_cachedBootScope = cachedBootScope;
					_cachedBootTask = ETTask.Create((((byte)(0))) != 0);
					((ETTask)(((ShaderPreLoader)(this)).RunBootWarmup((ShaderWarmUpType)((int)shaderWarmUpType), (ETTask)(_cachedBootTask), (List<string>)(null), (CachedBootTimeoutSeconds), (((byte)(1))) != 0))).Coroutine();
					return;
				}
			}
		}

		public void SetCachedBootUnits(List<string> battleUnits)
		{
			_cachedBootUnits = battleUnits;
			_cachedBootUnitsReady = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		[AsyncStateMachine(typeof(<WaitCachedBootWarmup>d__99))]
		public unsafe ETTask WaitCachedBootWarmup()
		{
			<WaitCachedBootWarmup>d__99 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ShaderPreLoader.<WaitCachedBootWarmup>d__99*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RunBootWarmup>d__100))]
		private unsafe ETTask RunBootWarmup(ShaderWarmUpType warmUpType, ETTask task, List<string> battleUnits, float timeoutSeconds, bool cached)
		{
			<RunBootWarmup>d__100 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.warmUpType = warmUpType;
			obj.task = task;
			obj.battleUnits = battleUnits;
			obj.timeoutSeconds = timeoutSeconds;
			obj.cached = cached;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ShaderPreLoader.<RunBootWarmup>d__100*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static bool HasValidBootShaderCache()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((ShaderPreLoader.BootShaderCache.CoveredQuality < ShaderPreLoader.BootQuality((((byte)(0))) != 0)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 0:
					return (byte)(0) != 0;
				}
				num = ((!ShaderWarmup.CheckHasFullShaderCache()) ? 0 : 1);
			}
		}

		public static bool UseExactBootQuality(bool cached)
		{
			return ((!cached) ? 0 : 1) switch
			{
				0 => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				_ => ShaderPreLoader.CachedBootExactQuality, 
			};
		}

		public unsafe static int BootQuality(bool cached = false)
		{
			int num2 = default;
			string text = default;
						goto __obf_state_296_default;
			__obf_state_296_3:
				if (num2 > 3)
				{
					goto IL_0022;
				}
				goto IL_002c;
			__obf_state_296_0:
				num2 = ShaderPreLoader.GetDeviceWarmupQuality((s_deviceGrade));
				goto IL_002c;
			__obf_state_296_1:
				num2 = PlayerPrefs.GetInt((string)("ShaderWarmupQuality"), (0));
				goto IL_009a;
			__obf_state_296_default:
				num2 = ShaderPreLoader.GetWarmupQuality(out *(string*)((UIntPtr)(&text)));
				if (num2 == 0)
				{
					goto __obf_state_296_1;
				}
				goto IL_009a;
			__obf_state_296_4:
				{
					if (num2 >= (1))
					{
						goto __obf_state_296_3;
					}
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_296_0;
			IL_002c:
				if (cached || num2 != 0)
				{
					return num2;
				}
				return 3;
			IL_009a:
				goto __obf_state_296_4;


		}

		private static EngineWarmupSettings ApplyCachedBootEngineSettings()
		{
			int num = 0;
			int num5 = default;
			EngineWarmupSettings result = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 2:
					num4 = 256;
					goto IL_0144;
				case 1:
					if (num5 == 3)
					{
						num = 4;
						break;
					}
					num4 = 64;
					goto IL_0144;
				case 4:
					num4 = ExprUtility.Multiply((1057169443), (1866974592));
					goto IL_0144;
				default:
					result = default;
					if (ShaderWarmup.BattleUseEngineAsyncWarmup)
					{
						num = 6;
						break;
					}
					goto IL_006c;
				case 3:
					Log.Info((string)(ZString.Concat((string)("[ShaderPreloader][启动编译]"), (string)(" 当前设备不走引擎后台异步编译，冷启动预热按同步预热"))));
					return result;
				case 7:
					result.Applied = (byte)(1) != 0;
					result.BatchSize = ShaderWarmup.EngineAsyncBatchSize;
					result.MaxPending = ShaderWarmup.EngineAsyncMaxPending;
					num5 = ShaderPreLoader.StartupDeviceLevel();
					num = ((num5 == 4) ? 2 : 1);
					break;
				case 6:
					if (ShaderWarmup.IsEngineAsyncWarmupBackground())
					{
						num = 7;
						break;
					}
					goto IL_006c;
				case 5:
					{
						int num2 = num3;
						ShaderWarmup.EngineAsyncBatchSize = Mathf.Clamp((CachedBootAsyncBatchSize), (1), (num2));
						ShaderWarmup.EngineAsyncMaxPending = Mathf.Clamp((CachedBootAsyncMaxPending), (1), (num2 * 2));
						Log.Info((string)(ZString.Format((string)("{0} 冷启动预热引擎异步：每批 {1}，排队阈值 {2}；{3}"), (string)("[ShaderPreloader][启动编译]"), (ShaderWarmup.EngineAsyncBatchSize), (ShaderWarmup.EngineAsyncMaxPending), (string)(ShaderWarmup.GetEngineWarmupStatus()))));
						return result;
					}
					IL_0144:
					num3 = num4;
					num = 5;
					break;
					IL_006c:
					num = 3;
					break;
				}
			}
		}

		private static void RestoreEngineSettings(EngineWarmupSettings saved)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!saved.Applied)
					{
						return;
					}
					break;
				case 0:
					ShaderWarmup.EngineAsyncBatchSize = saved.BatchSize;
					ShaderWarmup.EngineAsyncMaxPending = saved.MaxPending;
					return;
				}
				num = 0;
			}
		}

		private static void AddPrefabStartupUnits(List<string> units, List<string> startupUnits, CachedBootScope scope)
		{
			if (startupUnits == null)
			{
				return;
			}
			int num = 2;
			bool flag = default;
			string current = default;
			while (true)
			{
				switch (num)
				{
				default:
					flag = ((uint)scope & (uint)(79)) == (uint)ExprUtility.Xor((-1379296056), (-1379296121));
					if (!flag)
					{
						num = 1;
						break;
					}
					goto IL_001c;
				case 1:
					if (ExprUtility.And(((int)scope), (2)) == 0)
					{
						return;
					}
					goto IL_001c;
				case 0:
					{
						List<string>.Enumerator enumerator = startupUnits.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 4:
										if (units.Contains(current))
										{
											break;
										}
										if (!flag)
										{
											num = 3;
											continue;
										}
										goto IL_00a6;
									case 3:
										if (!current.StartsWith("ShaderCollection/WarmupUnits/Scenes_Battle_", (StringComparison)(4)))
										{
											break;
										}
										goto IL_00a6;
									case 0:
										units.Add(current);
										break;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										return;
									default:
										{
											current = enumerator.Current;
											if (!string.IsNullOrEmpty(current))
											{
												num = 4;
												continue;
											}
											break;
										}
										IL_00a6:
										num = 0;
										continue;
									}
									break;
								}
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
					}
					IL_001c:
					num = 0;
					break;
				}
			}
		}

		private static AsyncOperationHandle<GameObject> PrefetchBootUnit(string address)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return default;
				case 1:
					return Addressables.LoadAssetAsync<GameObject>((address));
				}
				num = ((!ResManager.AssetExist((string)(address))) ? 2 : 1);
			}
		}

		[AsyncStateMachine(typeof(<ReleaseBootInstancesAsync>d__110))]
		private unsafe ETTask ReleaseBootInstancesAsync()
		{
			<ReleaseBootInstancesAsync>d__110 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ShaderPreLoader.<ReleaseBootInstancesAsync>d__110*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool ReleaseBootInstance(GameObject go)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					_bootInstances.Remove(go);
					num = ((UnityEngine.Object)(go) == (UnityEngine.Object)(null) ? 1 : 3);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
					UnityEngine.Object.Destroy((UnityEngine.Object)(go));
					goto IL_0087;
				case 3:
					if (!Addressables.ReleaseInstance((GameObject)(go)))
					{
						num = 0;
						break;
					}
					goto IL_0087;
				case 4:
					{
						return (byte)(1) != 0;
					}
					IL_0087:
					num = 4;
					break;
				}
			}
		}

		private unsafe static void SkipCoveredQuality(ShaderWarmup warmup, int covered)
		{
			int num = 0;
			<>c__DisplayClass113_0 obj = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj.covered = covered;
					obj.kept = new List<SerializeShaderVariant>();
					if (warmup._warmupType == (ShaderWarmUpType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						break;
					}
					num = 0;
					while (true)
					{
						switch (num)
						{
						default:
							Filter((List<SerializeShaderVariant>)(warmup.UIShaderVariants), ref *(ShaderPreLoader.<>c__DisplayClass113_0*)((UIntPtr)(&obj)));
							Filter((List<SerializeShaderVariant>)(warmup.CommonShaderVariants), ref *(ShaderPreLoader.<>c__DisplayClass113_0*)((UIntPtr)(&obj)));
							Filter((List<SerializeShaderVariant>)(warmup.SceneShaderVariants), ref *(ShaderPreLoader.<>c__DisplayClass113_0*)((UIntPtr)(&obj)));
							Filter((List<SerializeShaderVariant>)(warmup.CharacterShaderVariants), ref *(ShaderPreLoader.<>c__DisplayClass113_0*)((UIntPtr)(&obj)));
							Filter((List<SerializeShaderVariant>)(warmup.EffectShaderVariants), ref *(ShaderPreLoader.<>c__DisplayClass113_0*)((UIntPtr)(&obj)));
							Filter((List<SerializeShaderVariant>)(warmup.DynamicMatShaderVariants), ref *(ShaderPreLoader.<>c__DisplayClass113_0*)((UIntPtr)(&obj)));
							Filter((List<SerializeShaderVariant>)(warmup.CustomXuzhangShaderVariants), ref *(ShaderPreLoader.<>c__DisplayClass113_0*)((UIntPtr)(&obj)));
							if (warmup.CharacterCaptureVariantGroups != null)
							{
								break;
							}
							return;
						case 1:
						{
							List<CharacterCaptureVariantGroup>.Enumerator enumerator2 = warmup.CharacterCaptureVariantGroups.GetEnumerator();
							try
							{
								while (true)
								{
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 0:
											if (enumerator2.MoveNext())
											{
												num = 1;
												continue;
											}
											return;
										}
										break;
									}
									Filter((List<SerializeShaderVariant>)(enumerator2.Current.shaderVariants), ref *(ShaderPreLoader.<>c__DisplayClass113_0*)((UIntPtr)(&obj)));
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
						}
						}
						num = 1;
					}
				case 1:
				{
					List<SerializeShaderVariantList>.Enumerator enumerator = warmup.prefabShaderVariantsListNew.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return;
								}
								break;
							}
							Filter((List<SerializeShaderVariant>)(enumerator.Current.shaderVariants), ref *(ShaderPreLoader.<>c__DisplayClass113_0*)((UIntPtr)(&obj)));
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
				}
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<RunBootStep>d__114))]
		private unsafe ETTask<bool> RunBootStep(ShaderWarmup warmup, float deadline, float progressEnd, int covered)
		{
			<RunBootStep>d__114 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.warmup = warmup;
			obj.deadline = deadline;
			obj.progressEnd = progressEnd;
			obj.covered = covered;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ShaderPreLoader.<RunBootStep>d__114*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe static ShaderWarmup InstantiateWarmup(string address, ShaderWarmUpType warmUpType, List<string> groups = null)
		{
			switch (0)
			{
			default:
			{
				AsyncOperationHandle<GameObject> asyncOperationHandle = Addressables.InstantiateAsync((address), (Transform)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				ShaderWarmup shaderWarmup = null;
				int num;
				try
				{
					num = 0;
					while (true)
					{
						switch (num)
						{
						default:
							((AsyncOperationHandle<GameObject>*)((nint)(&asyncOperationHandle)))->WaitForCompletion();
							if (((AsyncOperationHandle<GameObject>*)((nint)(&asyncOperationHandle)))->Status == (AsyncOperationStatus)(1))
							{
								num = 1;
								continue;
							}
							break;
						case 1:
							if ((UnityEngine.Object)(((AsyncOperationHandle<GameObject>*)((nint)(&asyncOperationHandle)))->Result) != (UnityEngine.Object)(null))
							{
								num = 2;
								continue;
							}
							break;
						case 2:
							shaderWarmup = ((GameObject)(((AsyncOperationHandle<GameObject>*)((nint)(&asyncOperationHandle)))->Result)).GetComponent<ShaderWarmup>();
							break;
						}
						break;
					}
				}
				finally
				{
					num = 2;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (((AsyncOperationHandle<GameObject>*)((nint)(&asyncOperationHandle)))->IsValid())
							{
								num = 0;
								continue;
							}
							break;
						default:
							if ((UnityEngine.Object)(shaderWarmup) == (UnityEngine.Object)(null))
							{
								num = 1;
								continue;
							}
							break;
						case 0:
							Addressables.Release((asyncOperationHandle));
							break;
						}
						break;
					}
				}
				num = 2;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((!(UnityEngine.Object)(shaderWarmup) == (UnityEngine.Object)(null)) ? 0 : 1);
						break;
					case 1:
						Log.LogError((string)(ZString.Concat((string)("[ShaderPreloader][启动编译]"), (string)(" 预热 prefab 加载失败或缺少组件："), (string)(address))));
						return null;
					case 0:
						shaderWarmup._warmupType = warmUpType;
						shaderWarmup._prefabNameList = groups;
						return shaderWarmup;
					}
				}
			}
			}
		}

		private static List<string> SelectUnitGroups(ShaderWarmup unit, int level, bool mobile)
		{
			int num = 1;
			string flagName = default;
			SerializeShaderVariantList current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(unit) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_001c;
				case 0:
					if (unit.prefabShaderVariantsListNew != null)
					{
						num = 2;
						break;
					}
					goto IL_001c;
				case 2:
					{
						List<string> list = null;
						List<SerializeShaderVariantList>.Enumerator enumerator = unit.prefabShaderVariantsListNew.GetEnumerator();
						try
						{
							while (true)
							{
								num = 9;
								while (true)
								{
									switch (num)
									{
									case 7:
										if (flagName.Contains("|pc"))
										{
											break;
										}
										goto IL_0223;
									case 9:
										if (enumerator.MoveNext())
										{
											num = 8;
											continue;
										}
										return list;
									case 1:
										if (flagName.EndsWith("|capture", (StringComparison)ExprUtility.Add((2018297415), (-2018297411))))
										{
											break;
										}
										goto IL_022f;
									case 4:
										if (current.shaderVariants != null)
										{
											num = 6;
											continue;
										}
										break;
									case 0:
										list.Add(flagName);
										break;
									case 11:
										if (flagName.EndsWith("|mirror", (StringComparison)(4)))
										{
											break;
										}
										goto IL_00cc;
									case 5:
										if (level < 2)
										{
											num = 1;
											continue;
										}
										goto IL_022f;
									case 3:
										if (level < 3)
										{
											num = 2;
											continue;
										}
										goto IL_01a2;
									case 2:
										if (flagName.EndsWith("|rendered", (StringComparison)(4)))
										{
											break;
										}
										goto IL_01a2;
									default:
										current = enumerator.Current;
										flagName = current.flagName;
										if (!string.IsNullOrEmpty(flagName))
										{
											num = 4;
											continue;
										}
										break;
									case 10:
										if (level < 4)
										{
											num = 11;
											continue;
										}
										goto IL_00cc;
									case 6:
										{
											if (current.shaderVariants.Count == 0)
											{
												break;
											}
											if (list == null)
											{
												list = new List<string>();
											}
											if (mobile)
											{
												num = 7;
												continue;
											}
											goto IL_0223;
										}
										IL_00cc:
										num = 0;
										continue;
										IL_0223:
										num = 5;
										continue;
										IL_022f:
										num = 3;
										continue;
										IL_01a2:
										num = 10;
										continue;
									}
									break;
								}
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
					}
					IL_001c:
					return null;
				}
			}
		}

		private static List<string> BuildBootUnitAddresses(List<string> battleUnits, bool includeRecent = true)
		{
			int num = 3;
			int num2 = default;
			string[] array = default;
			List<string> list = default;
			string text2 = default;
			string text = default;
			string current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00ec;
				case 6:
					if (num2 >= array.Length)
					{
						goto IL_0136;
					}
					num = 1;
					break;
				default:
					list = new List<string>();
					if (includeRecent)
					{
						num = 7;
						break;
					}
					goto IL_0136;
				case 2:
					if (ResManager.AssetExist((string)(text2)))
					{
						num = 8;
						break;
					}
					goto IL_0050;
				case 1:
					text2 = array[num2];
					if (text2.Length > 0)
					{
						num = 4;
						break;
					}
					goto IL_0050;
				case 8:
					list.Add(text2);
					goto IL_0050;
				case 4:
					if (!list.Contains(text2))
					{
						num = 2;
						break;
					}
					goto IL_0050;
				case 7:
					array = PlayerPrefs.GetString((string)("ShaderWarmupRecentUnits"), (string)(string.Empty)).Split((char)(0x7D30D9B4 ^ 2100353423), (StringSplitOptions)(0));
					num2 = 0;
					goto IL_00ec;
				case 5:
					{
						List<string>.Enumerator enumerator = battleUnits.GetEnumerator();
						try
						{
							while (true)
							{
								num = 4;
								while (true)
								{
									switch (num)
									{
									case 2:
										text = ShaderPreLoader.GetWarmupUnitAddress((string)(ShaderPreLoader.GetWarmupUnitBase((string)(current))));
										if (!list.Contains(text))
										{
											num = 0;
											continue;
										}
										break;
									case 1:
										list.Add(text);
										break;
									case 4:
										if (enumerator.MoveNext())
										{
											num = 3;
											continue;
										}
										return list;
									case 0:
										if (ResManager.AssetExist((string)(text)))
										{
											num = 1;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (!string.IsNullOrEmpty(current))
										{
											num = 2;
											continue;
										}
										break;
									}
									break;
								}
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
					}
					IL_0136:
					if (battleUnits == null)
					{
						return list;
					}
					num = 5;
					break;
					IL_0050:
					num = 0;
					break;
					IL_00ec:
					num = 6;
					break;
				}
			}
		}

		public static void AbortBootWarmup(string reason)
		{
			ShaderWarmup bootWarmup = default;
			ShaderPreLoader shaderPreLoader = default;
						goto __obf_state_297_default;
			__obf_state_297_3:
				if (!Addressables.ReleaseInstance((GameObject)(((UnityEngine.Component)(bootWarmup)).gameObject)))
				{
					goto __obf_state_297_0;
				}
				return;
			__obf_state_297_0:
				UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(bootWarmup)).gameObject));
				return;
			__obf_state_297_4:
				shaderPreLoader._bootAborted = (byte)(1) != 0;
				Log.Warning((string)(ZString.Format((string)("{0} {1}，中止启动编译"), (string)("[ShaderPreloader][启动编译]"), (string)(reason))));
				bootWarmup = shaderPreLoader._bootWarmup;
				if ((UnityEngine.Object)(bootWarmup) != (UnityEngine.Object)(null))
				{
					goto __obf_state_297_3;
				}
				return;
			__obf_state_297_default:
				shaderPreLoader = s_bootOwner;
				if ((UnityEngine.Object)(shaderPreLoader) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_297_2;
			__obf_state_297_2:
				if (!shaderPreLoader._bootRunning)
				{
					return;
				}
				goto __obf_state_297_4;


		}

		public void PreloadShader(ShaderWarmUpType warmUpType, ETTask task = null, List<string> prefabNameList = null)
		{
			switch (0)
			{
			}
			ShaderWarmup shaderWarmup = ((ShaderPreLoader)(this)).GetShaderWarmup((ShaderWarmUpType)((int)warmUpType));
			if (!(UnityEngine.Object)(shaderWarmup) == (UnityEngine.Object)(null))
			{
				return;
			}
			try
			{
				shaderWarmup = 0 switch
				{
					_ => ShaderPreLoader.InstantiateWarmup((string)("ShaderCollection/ShaderVariantsPrefab.prefab"), (ShaderWarmUpType)((int)warmUpType), (List<string>)(prefabNameList)), 
				};
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
					Log.Error((Exception)(ex));
					break;
				}
			}
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((ETTask)(task)).SetResult();
					return;
				case 1:
					((UnityEngine.Object)(((UnityEngine.Component)(shaderWarmup)).gameObject)).hideFlags = (HideFlags)(0);
					shaderWarmup._warmupTask = task;
					shaderWarmup._enableCheckTimeOut = (ShaderWarmup.CheckHasFullShaderCache() ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					((ShaderWarmup)(shaderWarmup)).SetCompleteCallback((Action<ShaderWarmup>)(new Action<ShaderWarmup>(OnWarmupComplete)));
					_shaderWarmupList.Add(shaderWarmup);
					Log.Info((string)("[ShaderPreloader] ShaderVariantsPrefab Load Success!"));
					ShaderPreLoader.StartShaderWarmup((ShaderWarmUpType)((int)warmUpType), (-1));
					return;
				}
				if ((UnityEngine.Object)(shaderWarmup) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				if (task != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<PreloadBattleCharacters>d__120))]
		public unsafe ETTask PreloadBattleCharacters(List<string> prefabs, Action<float> onProgress)
		{
			<PreloadBattleCharacters>d__120 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.prefabs = prefabs;
			obj.onProgress = onProgress;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ShaderPreLoader.<PreloadBattleCharacters>d__120*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PreloadBattleMirror>d__121))]
		public unsafe ETTask PreloadBattleMirror(List<string> groups)
		{
			<PreloadBattleMirror>d__121 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.groups = groups;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ShaderPreLoader.<PreloadBattleMirror>d__121*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void AbortBattleWarmup(string reason)
		{
			int num = 7;
			ShaderPreLoader shaderPreLoader = default;
			ShaderWarmup shaderWarmup = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (shaderPreLoader._runningBattlePasses == 0)
					{
						num = 2;
						break;
					}
					goto IL_011e;
				default:
					shaderPreLoader = s_battleOwner;
					if ((UnityEngine.Object)(shaderPreLoader) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 5;
					break;
				case 8:
					UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(shaderWarmup)).gameObject));
					goto IL_019b;
				case 4:
					shaderPreLoader._battleWarmupAborted = (byte)(1) != 0;
					Log.Warning((string)(ZString.Format((string)("{0} {1}，中止本场剩余预热"), (string)("[BattleShaderWarmup]"), (string)(reason))));
					num2 = shaderPreLoader._battleWarmups.Count - (1);
					goto IL_015c;
				case 9:
					num = ((num2 >= 0) ? 0 : 1);
					break;
				case 6:
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_015c;
				case 2:
					if (shaderPreLoader._battleWarmups.Count == 0)
					{
						return;
					}
					goto IL_011e;
				case 3:
					if (!Addressables.ReleaseInstance((GameObject)(((UnityEngine.Component)(shaderWarmup)).gameObject)))
					{
						num = 8;
						break;
					}
					goto IL_019b;
				case 0:
					shaderWarmup = shaderPreLoader._battleWarmups[num2];
					if ((UnityEngine.Object)(shaderWarmup) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_019b;
				case 1:
					{
						shaderPreLoader._battleWarmups.Clear();
						return;
					}
					IL_019b:
					num = 6;
					break;
					IL_011e:
					num = 4;
					break;
					IL_015c:
					num = 9;
					break;
				}
			}
		}

		public static string GetWarmupUnitBase(string group)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = group.IndexOf((char)(124));
					if (num2 >= 0)
					{
						break;
					}
					return group;
				case 1:
					return group.Substring(0, num2);
				}
				num = 1;
			}
		}

		public static string GetWarmupUnitName(string unitBase)
		{
			int num = 13;
			char c = default;
			char[] array = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 11:
					c = array[num2];
					if (c >= ExprUtility.Multiply((-808052565), (1334960931)))
					{
						num = 4;
						break;
					}
					goto IL_011d;
				case 6:
					if (c >= (2107430259 ^ 0x7D9CD543))
					{
						num = 0;
						break;
					}
					goto IL_00ee;
				default:
					if (!unitBase.EndsWith(".prefab", (StringComparison)5))
					{
						text = unitBase;
						goto IL_0226;
					}
					num = 8;
					break;
				case 10:
					if (c > 90)
					{
						goto IL_00cd;
					}
					goto IL_00e3;
				case 5:
					if (c >= 65)
					{
						num = 10;
						break;
					}
					goto IL_00cd;
				case 4:
					if (c <= ExprUtility.Add((-2075063251), (2075063373)))
					{
						goto IL_00e3;
					}
					goto IL_011d;
				case 3:
					array[num2] = (char)(95);
					goto IL_00e3;
				case 8:
					text = unitBase.Substring(ExprUtility.Multiply((-1691519837), (0)), unitBase.Length - ".prefab".Length);
					goto IL_0226;
				case 0:
					if (c <= 57)
					{
						goto IL_00e3;
					}
					goto IL_00ee;
				case 7:
					if (c != 45)
					{
						num = 3;
						break;
					}
					goto IL_00e3;
				case 9:
					array = ((string)obj).ToCharArray();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_009a;
				case 14:
					num2 += 1;
					goto IL_009a;
				case 2:
					if (c != 95)
					{
						num = 7;
						break;
					}
					goto IL_00e3;
				case 1:
					num = ((num2 < array.Length) ? 11 : 12);
					break;
				case 12:
					{
						return new string(array);
					}
					IL_00ee:
					num = 2;
					break;
					IL_0226:
					obj = text;
					num = 9;
					break;
					IL_009a:
					num = 1;
					break;
					IL_011d:
					num = 5;
					break;
					IL_00cd:
					num = 6;
					break;
					IL_00e3:
					num = 14;
					break;
				}
			}
		}

		public static string GetWarmupUnitAddress(string unitBase)
		{
			return ZString.Concat((string)("ShaderCollection/WarmupUnits/"), (string)(ShaderPreLoader.GetWarmupUnitName((string)(unitBase))), (string)(".prefab"));
		}

		private static int ResolveBattleWarmupLevel()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ShaderPreLoader.ResolveDeviceBattleWarmupLevel();
				case 1:
					return Mathf.Clamp((BattleWarmupLevelOverride), (1), (ExprUtility.Add((2018297415), (-2018297411))));
				}
				num = ((BattleWarmupLevelOverride <= 0) ? 0 : 1);
			}
		}

		private static int ResolveDeviceBattleWarmupLevel()
		{
						goto __obf_state_298_default;
			__obf_state_298_1:
				if (s_deviceGrade != 3)
				{
					goto __obf_state_298_0;
				}
				return 3;
			__obf_state_298_default:
				if (s_deviceGrade > 0)
				{
					goto __obf_state_298_2;
				}
				return 3;
			__obf_state_298_2:
				if (s_deviceGrade > 2)
				{
					goto __obf_state_298_1;
				}
				return 2;
			__obf_state_298_0:
				return ExprUtility.Add((2018297415), (-2018297411));


		}

		private static bool UpdateStartupUnits()
		{
			int num = 2;
			object obj3 = default;
			object obj = default;
			int num2 = default;
			while (true)
			{
				object obj2;
				object obj4;
				int num3;
				switch (num)
				{
				default:
					obj2 = "ShaderWarmupStartupUnits";
					if (StartupUnitWarmupEnable)
					{
						obj3 = obj2;
						num = 1;
						break;
					}
					goto IL_0075;
				case 4:
					obj4 = obj3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_008a;
				case 0:
					obj4 = obj3;
					num3 = 0;
					goto IL_008a;
				case 1:
					obj2 = obj3;
					if (!ShaderPreLoader.StartupUnitWarmupDebugEnable)
					{
						goto IL_0075;
					}
					obj3 = obj2;
					num = 4;
					break;
				case 3:
					{
						return ShaderPreLoader.SetPrefsInt((string)(obj), (num2));
					}
					IL_0075:
					obj3 = obj2;
					num = 0;
					break;
					IL_008a:
					num2 = num3;
					obj = obj4;
					num = 3;
					break;
				}
			}
		}

		private static int StartupDeviceLevel()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = PlayerPrefs.GetInt((string)("ShaderWarmupBattleLevel"), (2));
					if (num2 != 3)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					if (num2 != 4)
					{
						return 2;
					}
					break;
				default:
					num = ((s_deviceGrade <= 0) ? 3 : 1);
					continue;
				case 1:
					return ShaderPreLoader.ResolveDeviceBattleWarmupLevel();
				}
				break;
			}
			return num2;
		}

		private static void RecordStartupWarmupPrefs()
		{
			int num = 3;
			object obj4 = default;
			object obj5 = default;
			int num4 = default;
			int num3 = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				int num2;
				switch (num)
				{
				case 4:
					obj = obj4;
					num2 = 8;
					goto IL_00fc;
				case 5:
					obj = obj4;
					num2 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_00fc;
				case 2:
					if (ShaderPreLoader.SetPrefsInt((string)(obj5), (num4)) | ShaderPreLoader.SetPrefsInt((string)("ShaderWarmupBattleLevel"), (num3)) | ShaderPreLoader.UpdateStartupUnits())
					{
						PlayerPrefs.Save();
					}
					return;
				default:
					num3 = ShaderPreLoader.StartupDeviceLevel();
					if (num3 != ExprUtility.Add((2018297415), (-2018297411)))
					{
						obj2 = "ShaderWarmupStartupMaxDrawPerFrame";
						num = 1;
					}
					else
					{
						obj2 = "ShaderWarmupStartupMaxDrawPerFrame";
						num = 0;
					}
					break;
				case 1:
				{
					object obj3 = obj2;
					if (num3 != 3)
					{
						obj4 = obj3;
						num = 5;
					}
					else
					{
						obj4 = obj3;
						num = 4;
					}
					break;
				}
				case 0:
					{
						obj = obj2;
						num2 = 16;
						goto IL_00fc;
					}
					IL_00fc:
					num4 = num2;
					obj5 = obj;
					num = 2;
					break;
				}
			}
		}

		private static void RecordRecentWarmupUnits(List<WarmupUnitPlan> plans)
		{
			switch (0)
			{
			default:
			{
				string text = PlayerPrefs.GetString((string)("ShaderWarmupRecentUnits"), (string)(string.Empty));
				List<string> list = new List<string>(32);
				List<WarmupUnitPlan>.Enumerator enumerator = plans.GetEnumerator();
				int num;
				try
				{
					WarmupUnitPlan current = default;
					while (true)
					{
						IL_00c6:
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (list.Count < 32)
								{
									num = 1;
									continue;
								}
								break;
							case 3:
								list.Add(current.Address);
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_004d;
								}
								num = 2;
								continue;
							case 1:
								if (!list.Contains(current.Address))
								{
									num = 3;
									continue;
								}
								break;
							}
							goto IL_00c6;
							continue;
							end_IL_004d:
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
				num = 0;
				string text3 = default;
				int num2 = default;
				string[] array = default;
				string text2 = default;
				while (true)
				{
					switch (num)
					{
					case 6:
						if (!list.Contains(text3))
						{
							num = 5;
							break;
						}
						goto IL_0222;
					case 8:
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_0216;
					default:
						array = text.Split((char)(0x7D30D9B4 ^ 2100353423), (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
						num2 = 0;
						goto IL_0216;
					case 4:
						text2 = string.Join(";", list);
						if (text2 == text)
						{
							return;
						}
						num = 3;
						break;
					case 1:
						if (text3.Length > ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 6;
							break;
						}
						goto IL_0222;
					case 2:
						num = ((num2 < array.Length) ? 7 : 4);
						break;
					case 5:
						list.Add(text3);
						goto IL_0222;
					case 7:
						text3 = array[num2];
						if (list.Count < 32)
						{
							num = 1;
							break;
						}
						goto IL_0222;
					case 3:
						{
							PlayerPrefs.SetString((string)("ShaderWarmupRecentUnits"), (string)(text2));
							PlayerPrefs.Save();
							return;
						}
						IL_0216:
						num = 2;
						break;
						IL_0222:
						num = 8;
						break;
					}
				}
			}
			}
		}

		private static void SavePrefsInt(string key, int value)
		{
			switch (0)
			{
			}
			if (ShaderPreLoader.SetPrefsInt((string)(key), (value)))
			{
				PlayerPrefs.Save();
			}
		}

		private static bool SetPrefsInt(string key, int value)
		{
						goto __obf_state_299_default;
			__obf_state_299_3:
				return (byte)(0) != 0;
			__obf_state_299_1:
				if (PlayerPrefs.GetInt((string)(key)) == value)
				{
					goto __obf_state_299_3;
				}
				goto IL_004a;
			__obf_state_299_default:
				if (PlayerPrefs.HasKey((string)(key)))
				{
					goto __obf_state_299_1;
				}
				goto IL_004a;
			__obf_state_299_0:
				{
					PlayerPrefs.SetInt((string)(key), (value));
					return (byte)(1) != 0;
				}
			IL_004a:
				goto __obf_state_299_0;


		}

		public static void InvalidateWarmedVariants(string reason)
		{
			try
			{
				int num = 4;
				FieldInfo fieldInfo = default;
				HashSet<string> hashSet = default;
				object obj = default;
				while (true)
				{
					object obj2;
					switch (num)
					{
					case 3:
						obj2 = null;
						goto IL_00a3;
					case 1:
						obj2 = fieldInfo.GetValue(null);
						goto IL_00a3;
					case 5:
						hashSet = obj as HashSet<string>;
						num = ((hashSet == null) ? 2 : 0);
						continue;
					case 2:
						Log.Warning((string)(ZString.Concat((string)("[ShaderPreloader] 找不到 ShaderWarmup.s_warmedVariantKeys，"), (string)(reason), (string)("后无法作废已预热记录"))));
						return;
					case 0:
						{
							int num2 = ((HashSet<string>)(hashSet)).Count;
							((HashSet<string>)(hashSet)).Clear();
							Log.Info((string)(ZString.Format((string)("[ShaderPreloader] {0}，作废本进程已预热记录 {1} 条"), (string)(reason), (num2))));
							return;
						}
						IL_00a3:
						obj = obj2;
						num = 5;
						continue;
					}
					FieldInfo fieldInfo2 = s_warmedKeysField;
					if ((object)fieldInfo2 == null)
					{
						fieldInfo = fieldInfo2;
						num = 3;
					}
					else
					{
						fieldInfo = fieldInfo2;
						num = 1;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				Log.Warning((string)(ZString.Concat((string)("[ShaderPreloader] 作废已预热记录失败："), (string)(ex2.Message))));
			}
		}

		public unsafe static void ReleaseBattleShaders()
		{
			int num = 1;
			ShaderPreLoader shaderPreLoader = default;
			AsyncOperationHandle<GameObject> current = default;
			while (true)
			{
				switch (num)
				{
				default:
					shaderPreLoader = s_battleOwner;
					if ((UnityEngine.Object)(shaderPreLoader) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
				{
					List<AsyncOperationHandle<GameObject>>.Enumerator enumerator = shaderPreLoader._battleShaderHolds.GetEnumerator();
					try
					{
						while (true)
						{
							IL_007d:
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (((AsyncOperationHandle<GameObject>*)((nint)(&current)))->IsValid())
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									Addressables.Release((current));
									break;
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0051;
									}
									num = 1;
									continue;
								}
								goto IL_007d;
								continue;
								end_IL_0051:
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
					switch (0)
					{
					}
					shaderPreLoader._battleShaderHolds.Clear();
					return;
				}
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<RunBattleWarmup>d__140))]
		private unsafe ETTask RunBattleWarmup(List<string> groups, string logTag, bool mirror, Action<float> onProgress)
		{
			<RunBattleWarmup>d__140 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.groups = groups;
			obj.logTag = logTag;
			obj.mirror = mirror;
			obj.onProgress = onProgress;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ShaderPreLoader.<RunBattleWarmup>d__140*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe List<WarmupUnitPlan> PrepareWarmupUnits(List<string> groups, string logTag, bool mirror, int level)
		{
			switch (0)
			{
			default:
			{
				Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>(StringComparer.Ordinal);
				List<string> list = new List<string>();
				List<string>.Enumerator enumerator = groups.GetEnumerator();
				try
				{
					List<string> value = default;
					string text = default;
					string current = default;
					while (true)
					{
						IL_00c5:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								value = (dictionary[text] = new List<string>());
								list.Add(text);
								goto IL_008f;
							case 3:
								if (!value.Contains(current))
								{
									num = 4;
									continue;
								}
								break;
							case 4:
								value.Add(current);
								break;
							default:
								current = enumerator.Current;
								if (!string.IsNullOrEmpty(current))
								{
									num = 5;
									continue;
								}
								break;
							case 5:
								text = ShaderPreLoader.GetWarmupUnitBase((string)(current));
								if (!dictionary.TryGetValue(text, out value))
								{
									num = 1;
									continue;
								}
								goto IL_008f;
							case 2:
								{
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_003f;
								}
								IL_008f:
								num = 3;
								continue;
							}
							goto IL_00c5;
							continue;
							end_IL_003f:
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
				switch (0)
				{
				default:
				{
					List<WarmupUnitPlan> list3 = new List<WarmupUnitPlan>();
					Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
					try
					{
						switch (0)
						{
						default:
						{
							Utf16ValueStringBuilder utf16ValueStringBuilder2 = ZString.CreateStringBuilder();
							try
							{
								switch (0)
								{
								default:
								{
									int num2 = 0;
									enumerator = list.GetEnumerator();
									int num;
									try
									{
										ShaderWarmup shaderWarmup = default;
										AsyncOperationHandle<GameObject> asyncOperationHandle = default;
										List<string> list4 = default;
										string text2 = default;
										string current2 = default;
										int num9 = default;
										int num6 = default;
										int num5 = default;
										string current3 = default;
										int num7 = default;
										int num8 = default;
										while (true)
										{
											IL_05f8:
											num = 1;
											while (true)
											{
												switch (num)
												{
												case 3:
													if ((UnityEngine.Object)(shaderWarmup) != (UnityEngine.Object)(null))
													{
														num = 4;
														continue;
													}
													break;
												case 4:
													_battleShaderHolds.Remove(asyncOperationHandle);
													Addressables.Release((asyncOperationHandle));
													break;
												default:
													num = ((list4.Count > ExprUtility.Multiply((-1691519837), (0))) ? 0 : 3);
													continue;
												case 0:
													list3.Add(new WarmupUnitPlan
													{
														Address = text2,
														Name = ShaderPreLoader.GetWarmupUnitName((string)(current2)),
														Groups = list4
													});
													break;
												case 1:
												{
													if (!enumerator.MoveNext())
													{
														goto end_IL_0571;
													}
													switch (0)
													{
													}
													current2 = enumerator.Current;
													text2 = ShaderPreLoader.GetWarmupUnitAddress((string)(current2));
													shaderWarmup = ((ShaderPreLoader)(this)).HoldWarmupUnit((string)(text2), out *(AsyncOperationHandle<GameObject>*)((UIntPtr)(&asyncOperationHandle)));
													list4 = new List<string>();
													List<string>.Enumerator enumerator2 = dictionary[current2].GetEnumerator();
													try
													{
														while (true)
														{
															IL_0459:
															num = 15;
															while (true)
															{
																int num4;
																int num3;
																switch (num)
																{
																case 11:
																	num9 = num6;
																	num5 = ShaderPreLoader.CountUnitGroup((ShaderWarmup)(shaderWarmup), (string)(current3));
																	num = ((ExprUtility.Add((num7), (num9)) + num5 != 0) ? 6 : 8);
																	continue;
																case 10:
																	num7 = num8;
																	if (!mirror)
																	{
																		num = 2;
																		continue;
																	}
																	goto IL_02d8;
																case 7:
																	num4 = ExprUtility.Multiply((-1691519837), (0));
																	goto IL_052c;
																case 16:
																	list4.Add(ZString.Concat((string)(current3), (string)("|rendered")));
																	goto IL_04ab;
																case 3:
																	num3 = ShaderPreLoader.CountUnitGroup((ShaderWarmup)(shaderWarmup), (string)(ZString.Concat((string)(current3), (string)("|capture"))));
																	goto IL_051e;
																case 13:
																	if (level < 2)
																	{
																		goto IL_044d;
																	}
																	num = 3;
																	continue;
																case 12:
																	num2 += num7 + num9 + num5;
																	((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder2)))->Append((string)(ZString.Format((string)("\n  {0}：采集 {1} / 渲染补充 {2} / 静态 {3}"), (string)(current3), (num7), (num9), (num5))));
																	break;
																case 1:
																	if (num9 > ExprUtility.Multiply((-1691519837), (0)))
																	{
																		num = 16;
																		continue;
																	}
																	goto IL_04ab;
																case 0:
																	if (num7 > ExprUtility.Multiply((-1691519837), (0)))
																	{
																		num = 4;
																		continue;
																	}
																	goto IL_04b7;
																case 4:
																	list4.Add(ZString.Concat((string)(current3), (string)("|capture")));
																	goto IL_04b7;
																default:
																	current3 = enumerator2.Current;
																	if (!mirror)
																	{
																		num = 13;
																		continue;
																	}
																	goto IL_044d;
																case 6:
																	if (num5 > 0)
																	{
																		num = 17;
																		continue;
																	}
																	goto IL_0340;
																case 17:
																	list4.Add(current3);
																	goto IL_0340;
																case 8:
																	((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(current3));
																	((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)32)));
																	break;
																case 14:
																	num4 = ShaderPreLoader.CountUnitGroup((ShaderWarmup)(shaderWarmup), (string)(ZString.Concat((string)(current3), (string)("|rendered"))));
																	goto IL_052c;
																case 5:
																	num3 = 0;
																	goto IL_051e;
																case 2:
																	if (level >= 3)
																	{
																		num = 14;
																		continue;
																	}
																	goto IL_02d8;
																case 15:
																	{
																		if (enumerator2.MoveNext())
																		{
																			num = 9;
																			continue;
																		}
																		goto end_IL_0230;
																	}
																	IL_04ab:
																	num = 12;
																	continue;
																	IL_0340:
																	num = 0;
																	continue;
																	IL_052c:
																	num6 = num4;
																	num = 11;
																	continue;
																	IL_04b7:
																	num = 1;
																	continue;
																	IL_044d:
																	num = 5;
																	continue;
																	IL_02d8:
																	num = 7;
																	continue;
																	IL_051e:
																	num8 = num3;
																	num = 10;
																	continue;
																}
																goto IL_0459;
																continue;
																end_IL_0230:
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
													num = 2;
													continue;
												}
												}
												goto IL_05f8;
												continue;
												end_IL_0571:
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
									num = 1;
									object obj9 = default;
									object obj10 = default;
									object obj11 = default;
									object obj12 = default;
									int num18 = default;
									int num19 = default;
									int num20 = default;
									int num21 = default;
									object obj13 = default;
									object obj2 = default;
									object obj4 = default;
									object obj6 = default;
									object obj8 = default;
									int num11 = default;
									int num13 = default;
									int num15 = default;
									int num17 = default;
									string text5 = default;
									while (true)
									{
										object obj;
										object obj3;
										object obj5;
										object obj7;
										int num10;
										int num12;
										int num14;
										int num16;
										string text3;
										switch (num)
										{
										case 5:
											Log.Info((string)(ZString.Format((string)(obj9), (string)(obj10), (string)(obj11), (string)(obj12), (num18), (num19), (num20), (num21), (string)(obj13), (string)(utf16ValueStringBuilder2.ToString()))));
											if (!mirror)
											{
												num = 3;
												continue;
											}
											goto IL_06e5;
										case 2:
											obj = obj2;
											obj3 = obj4;
											obj5 = obj6;
											obj7 = obj8;
											num10 = num11;
											num12 = num13;
											num14 = num15;
											num16 = num17;
											text3 = utf16ValueStringBuilder.ToString();
											goto IL_07d9;
										case 3:
											ShaderPreLoader.RecordRecentWarmupUnits((List<ShaderPreLoader.WarmupUnitPlan>)(list3));
											goto IL_06e5;
										case 0:
											obj = obj2;
											obj3 = obj4;
											obj5 = obj6;
											obj7 = obj8;
											num10 = num11;
											num12 = num13;
											num14 = num15;
											num16 = num17;
											text3 = "无";
											goto IL_07d9;
										case 4:
											{
												return list3;
											}
											IL_06e5:
											num = 4;
											continue;
											IL_07d9:
											obj13 = text3;
											num21 = num16;
											num20 = num14;
											num19 = num12;
											num18 = num10;
											obj12 = obj7;
											obj11 = obj5;
											obj10 = obj3;
											obj9 = obj;
											num = 5;
											continue;
										}
										string text4 = ((EGraphicQuality)ShaderPreLoader.GetWarmupQuality(out *(string*)((UIntPtr)(&text5)))/*cast due to constrained. prefix*/).ToString();
										string text6 = text5;
										int count = list3.Count;
										int count2 = groups.Count;
										int num22 = num2;
										if (((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Length <= 0)
										{
											num17 = num22;
											num15 = count2;
											num13 = count;
											num11 = level;
											obj8 = text6;
											obj6 = text4;
											obj4 = logTag;
											obj2 = "{0} 档位 {1}（{2}），分级 L{3}，按单位预热 {4} 个单位（分组 {5} 个），变体 {6}（档位过滤前）；无预热数据：{7}{8}";
											num = 0;
										}
										else
										{
											num17 = num22;
											num15 = count2;
											num13 = count;
											num11 = level;
											obj8 = text6;
											obj6 = text4;
											obj4 = logTag;
											obj2 = "{0} 档位 {1}（{2}），分级 L{3}，按单位预热 {4} 个单位（分组 {5} 个），变体 {6}（档位过滤前）；无预热数据：{7}{8}";
											num = 2;
										}
									}
								}
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)utf16ValueStringBuilder2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
						}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)utf16ValueStringBuilder/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
			}
		}

		private unsafe ShaderWarmup HoldWarmupUnit(string address, out AsyncOperationHandle<GameObject> handle)
		{
						goto __obf_state_300_default;
			__obf_state_300_5:
				if (((AsyncOperationHandle<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref handle)))->IsValid())
				{
					goto __obf_state_300_4;
				}
				goto IL_0030;
			__obf_state_300_3:
				handle = Addressables.LoadAssetAsync<GameObject>((address));
				((AsyncOperationHandle<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref handle)))->WaitForCompletion();
				if (((AsyncOperationHandle<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref handle)))->Status == (AsyncOperationStatus)(1))
				{
					goto __obf_state_300_1;
				}
				goto IL_0099;
			__obf_state_300_default:
				handle = default;
				if (ResManager.AssetExist((string)(address)))
				{
					goto __obf_state_300_3;
				}
				return null;
			__obf_state_300_4:
				Addressables.Release((handle));
				goto IL_0030;
			__obf_state_300_1:
				if (!(UnityEngine.Object)(((AsyncOperationHandle<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref handle)))->Result) == (UnityEngine.Object)(null))
				{
					goto __obf_state_300_2;
				}
				goto IL_0099;
			__obf_state_300_2:
				{
					_battleShaderHolds.Add(handle);
					return ((GameObject)(((AsyncOperationHandle<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref handle)))->Result)).GetComponent<ShaderWarmup>();
				}
			IL_0030:
				return null;
			IL_0099:
				goto __obf_state_300_5;


		}

		private static int CountUnitGroup(ShaderWarmup source, string flagName)
		{
			int num = 2;
			SerializeShaderVariantList current = default;
			List<SerializeShaderVariant> list = default;
			int result = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (source.prefabShaderVariantsListNew != null)
					{
						num = 3;
						break;
					}
					goto IL_004c;
				case 1:
					return 0;
				default:
					if (!(UnityEngine.Object)(source) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_004c;
				case 3:
					{
						List<SerializeShaderVariantList>.Enumerator enumerator = source.prefabShaderVariantsListNew.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00e9:
								num = 2;
								while (true)
								{
									int num2;
									switch (num)
									{
									case 0:
									{
										List<SerializeShaderVariant> shaderVariants = current.shaderVariants;
										if (shaderVariants == null)
										{
											list = shaderVariants;
											num = 1;
										}
										else
										{
											list = shaderVariants;
											num = 3;
										}
										continue;
									}
									case 5:
										return result;
									default:
										goto IL_00b5;
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0078;
										}
										num = 4;
										continue;
									case 3:
										num2 = list.Count;
										break;
									case 1:
										num2 = 0;
										break;
									}
									result = num2;
									num = 5;
									continue;
									IL_00b5:
									current = enumerator.Current;
									if (current.flagName == flagName)
									{
										num = 0;
										continue;
									}
									goto IL_00e9;
									continue;
									end_IL_0078:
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
						return 0 switch
						{
							_ => ExprUtility.Multiply((-1691519837), (0)), 
						};
					}
					IL_004c:
					num = 1;
					break;
				}
			}
		}

		private static int GetWarmupQuality(out string source)
		{
			int num = 5;
			ref string reference3 = default;
			ref string reference = default;
			object obj = default;
			while (true)
			{
				ref string reference2;
				string text;
				switch (num)
				{
				case 1:
					reference2 = ref reference3;
					text = "未确定";
					goto IL_0109;
				default:
					source = "全局关键字";
					if (!Shader.IsKeywordEnabled((string)("QUALITY_HIGH")))
					{
						num = 2;
						break;
					}
					return 3;
				case 2:
					if (Shader.IsKeywordEnabled((string)("QUALITY_MEDIUM")))
					{
						return 2;
					}
					num = 7;
					break;
				case 3:
					return ExprUtility.Xor((-2097817526), (-2097817525));
				case 7:
					num = (Shader.IsKeywordEnabled((string)("QUALITY_LOW")) ? 3 : 0);
					break;
				case 0:
					if (s_appliedQuality <= ExprUtility.Multiply((-1691519837), (0)))
					{
						reference3 = ref source;
						num = 1;
					}
					else
					{
						reference3 = ref source;
						num = 4;
					}
					break;
				case 4:
					reference2 = ref reference3;
					text = "已记录档位";
					goto IL_0109;
				case 6:
					{
						reference = (string)obj;
						return s_appliedQuality;
					}
					IL_0109:
					obj = text;
					reference = ref reference2;
					num = 6;
					break;
				}
			}
		}

		private void ReportBattleProgress()
		{
			int num = 5;
			float num2 = default;
			Action<float> action = default;
			float num4 = default;
			while (true)
			{
				float num3;
				switch (num)
				{
				case 2:
					return;
				default:
					num = ((!_hasMirrorWarmup) ? 4 : 0);
					break;
				case 1:
				{
					_battleProgress = num2;
					Action<float> battleProgressCallback = _battleProgressCallback;
					if (battleProgressCallback == null)
					{
						action = battleProgressCallback;
						num = 2;
					}
					else
					{
						action = battleProgressCallback;
						num = 6;
					}
					break;
				}
				case 4:
					num3 = _unitProgress;
					goto IL_009d;
				case 3:
					num2 = num4;
					if (num2 <= _battleProgress)
					{
						return;
					}
					num = 1;
					break;
				case 0:
					num3 = ExprUtility.Add((_unitProgress), (_mirrorProgress)) * 1671585825;
					goto IL_009d;
				case 6:
					{
						action(num2);
						return;
					}
					IL_009d:
					num4 = num3;
					num = 3;
					break;
				}
			}
		}

		public void BeginBattleExtraWait()
		{
			int num = 0;
			float num3 = default;
			while (true)
			{
				float num4;
				switch (num)
				{
				default:
					num4 = (Application.isMobilePlatform ? MobileBattleTimeoutSeconds : PcBattleTimeoutSeconds);
					break;
				case 1:
				{
					float num2 = num3;
					_battleTimeoutDeadline = ExprUtility.Add((Time.realtimeSinceStartup), (num2));
					List<ShaderWarmup>.Enumerator enumerator = _battleWarmups.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return;
								}
								break;
							}
							((ShaderWarmup)(enumerator.Current)).StartTimeout((num2));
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
				}
				}
				num3 = num4;
				num = 1;
			}
		}

		public static void PauseShaderWarmup()
		{
			switch (UnityEngine.Rendering.Universal.RenderManager.isInBattleScene ? 0 : (SilentWarmupEnable ? 1 : 2))
			{
			case 1:
				ShaderPreLoader.StartShaderWarmup((SilentWarmupFrameInterval));
				break;
			default:
				ShaderWarmup.SetWarmupEnable((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				break;
			case 2:
				ShaderWarmup.SetWarmupEnable((((byte)(0))) != 0);
				break;
			}
		}

		public static void OnShaderQualityApplied(int quality)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (quality <= 0)
					{
						return;
					}
					break;
				case 0:
					s_appliedQuality = quality;
					ShaderWarmup.SetWarmupQuality((quality));
					ShaderPreLoader.RecordAppliedQuality();
					return;
				}
				num = 0;
			}
		}

		public static void SetQualityProfileReady(bool ready)
		{
						goto __obf_state_301_default;
			__obf_state_301_0:
				s_qualityProfileReady = ready;
				if (ready)
				{
					goto __obf_state_301_1;
				}
				return;
			__obf_state_301_default:
				if (s_qualityProfileReady == ready)
				{
					return;
				}
				goto __obf_state_301_0;
			__obf_state_301_1:
				if (s_appliedQuality > 0)
				{
					ShaderPreLoader.RecordAppliedQuality();
				}
				return;


		}

		private static void RecordAppliedQuality()
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_302_default;
			__obf_state_302_4:
				if (num3 >= (1))
				{
					goto __obf_state_302_3;
				}
				goto IL_00b4;
			__obf_state_302_3:
				if (num3 <= 3)
				{
					return;
				}
				goto IL_00b4;
			__obf_state_302_1:
				if (num2 > ShaderPreLoader.BootShaderCache.CoveredQuality)
				{
					goto __obf_state_302_0;
				}
				goto IL_0093;
			__obf_state_302_5:
				PlayerPrefs.SetInt((string)("ShaderWarmupQuality"), (num2));
				if (ShaderPreLoader.BootShaderCache.CoveredQuality > 0)
				{
					goto __obf_state_302_1;
				}
				goto IL_0093;
			__obf_state_302_0:
				ShaderWarmup.SetHasFullShaderCache((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				goto IL_0093;
			__obf_state_302_default:
				num2 = s_appliedQuality;
				num3 = PlayerPrefs.GetInt((string)("ShaderWarmupQuality"), (ExprUtility.Multiply((-1691519837), (0))));
				if (num3 == num2)
				{
					return;
				}
				if (!s_qualityProfileReady)
				{
					goto __obf_state_302_4;
				}
				goto IL_00b4;
			__obf_state_302_6:
				{
					PlayerPrefs.Save();
					Log.Info((string)(ZString.Format((string)("[ShaderPreloader] 记录预热档位 {0}（底包启动预热按它过滤）"), (EGraphicQuality)(num2))));
					return;
				}
			IL_0093:
				goto __obf_state_302_6;
			IL_00b4:
				goto __obf_state_302_5;


		}

		public static void SetWarmupQuality(int deviceGrade)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					ShaderWarmup.SetWarmupQuality((s_appliedQuality));
					return;
				case 0:
					ShaderWarmup.SetWarmupQuality((ShaderPreLoader.GetDeviceWarmupQuality((deviceGrade))));
					return;
				}
				s_deviceGrade = deviceGrade;
				ShaderPreLoader.RecordStartupWarmupPrefs();
				num = ((s_appliedQuality > ExprUtility.Multiply((-1691519837), (0))) ? 2 : 0);
			}
		}

		public static int GetDeviceWarmupQuality(int deviceGrade)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (deviceGrade >= 5)
					{
						return 3;
					}
					num = 3;
					break;
				case 0:
					return ExprUtility.Multiply((-1691519837), (0));
				case 2:
					num = ((deviceGrade >= (1)) ? 4 : 0);
					break;
				case 3:
					if (deviceGrade < 3)
					{
						num = 2;
						break;
					}
					return 2;
				case 4:
					return 1;
				}
			}
		}

		public static void StartLoadingShaderWarmup()
		{
			switch ((!SilentWarmupEnable) ? 0 : 1)
			{
			default:
				ShaderWarmup.SetWarmupEnable((((byte)(0))) != 0);
				break;
			case 0:
				ShaderPreLoader.StartShaderWarmup((-1));
				break;
			}
		}

		public static void StartShaderWarmup(int warmupFrameInterval = -1)
		{
			ShaderWarmup._warmupFrameInterval = warmupFrameInterval;
			ShaderWarmup.SetWarmupEnable((((byte)(1))) != 0);
		}

		public static void StartShaderWarmup(ShaderWarmUpType warmUpType, int warmupFrameInterval = -1)
		{
			ShaderWarmup._warmupFrameInterval = warmupFrameInterval;
			ShaderWarmup.SetWarmupEnable((((byte)(1))) != 0);
		}

		private void OnWarmupComplete(ShaderWarmup shaderWarmup)
		{
						goto __obf_state_303_default;
			__obf_state_303_1:
				_shaderWarmupList.Remove(shaderWarmup);
				if (_shaderWarmupList.Count == 0)
				{
					goto __obf_state_303_0;
				}
				return;
			__obf_state_303_default:
				if (_shaderWarmupList != null)
				{
					goto __obf_state_303_3;
				}
				return;
			__obf_state_303_3:
				if (_shaderWarmupList.Count == 0)
				{
					return;
				}
				goto __obf_state_303_1;
			__obf_state_303_0:
				isWarming = (byte)(0) != 0;
				return;


		}

		private void UpdateLoadingProgress(float progress)
		{
			int num2 = default;
						goto __obf_state_304_default;
			__obf_state_304_2:
				{
					bool isStart = _lastReportedPercent < 0;
					_lastReportedPercent = num2;
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					ET.Scene scene = ((Root)(ET.Singleton<Root>.Instance)).Scene;
					Evt_ShaderWarmupProgress evt_ShaderWarmupProgress = new Evt_ShaderWarmupProgress
					{
						IsStart = isStart,
						Percent = num2
					};
					TraceRt.ViewEnter((455941797));
					ETTask eTTask = ((ET.EventSystem)(eventSystem)).PublishAsync((ET.Scene)(scene), (evt_ShaderWarmupProgress));
					TraceRt.ViewExit();
					((ETTask)(eTTask)).Coroutine();
					return;
				}
			__obf_state_304_1:
				if (((Root)(ET.Singleton<Root>.Instance)).Scene != null)
				{
					goto __obf_state_304_2;
				}
				return;
			__obf_state_304_4:
				if (ET.Singleton<ET.EventSystem>.Instance != null)
				{
					goto __obf_state_304_3;
				}
				return;
			__obf_state_304_default:
				num2 = Mathf.RoundToInt((Mathf.Clamp01((progress)) * -1148162845));
				if (num2 <= _lastReportedPercent)
				{
					return;
				}
				goto __obf_state_304_4;
			__obf_state_304_3:
				if (ET.Singleton<Root>.Instance != null)
				{
					goto __obf_state_304_1;
				}
				return;


		}

		private ShaderWarmup GetShaderWarmup(ShaderWarmUpType warmUpType)
		{
			int num = 2;
			ShaderWarmup current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_shaderWarmupList.Count == 0)
					{
						goto IL_0043;
					}
					num = 0;
					break;
				default:
					if (_shaderWarmupList != null)
					{
						num = 1;
						break;
					}
					goto IL_0043;
				case 0:
					{
						List<ShaderWarmup>.Enumerator enumerator = _shaderWarmupList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_007f:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_0061;
									case 1:
										return current;
									}
									current = enumerator.Current;
									if (current._warmupType == warmUpType)
									{
										num = 1;
										continue;
									}
									goto IL_007f;
									continue;
									end_IL_0061:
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
						return null;
					}
					IL_0043:
					return null;
				}
			}
		}
	}
}
