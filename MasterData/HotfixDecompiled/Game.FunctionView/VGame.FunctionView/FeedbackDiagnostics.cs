namespace VGame.FunctionView
{
	public static class FeedbackDiagnostics
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<FileInfo, DateTime> <>9__12_0;

			public static Func<FileInfo, string> <>9__12_1;

			internal DateTime <MostRecent>b__12_0(FileInfo file)
			{
				return file.LastWriteTimeUtc;
			}

			internal string <MostRecent>b__12_1(FileInfo file)
			{
				return file.Name;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass8_0
		{
			public string packagePath;

			public string recordRoot;

			public string logRoot;

			internal bool <SaveAndUpload>b__0()
			{
				return FeedbackDiagnostics.WritePackage((string)(packagePath), (string)(recordRoot), (string)(logRoot));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SaveAndUpload>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			private <>c__DisplayClass8_0 <>8__1;

			private LocalStorageComponent <storage>5__2;

			private ulong <accountUid>5__3;

			private DateTime <created>5__4;

			private Guid <packageId>5__5;

			private TaskAwaiter<bool> <>u__1;

			private object <>u__2;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 1:
							<>8__1 = new <>c__DisplayClass8_0();
							<>8__1.packagePath = null;
							break;
						default:
							if ((uint)num > (uint)(1))
							{
								goto IL_0045;
							}
							break;
						}
						break;
						IL_0045:
						num2 = 1;
					}
					try
					{
						num2 = ((num != 0) ? 3 : 12);
						TaskAwaiter<bool> taskAwaiter = default;
						ETTask<string> eTTask = default;
						ref <SaveAndUpload>d__8 reference = default;
						Scene scene2 = default;
						CosSDKModule cosSDKModule = default;
						ref <SaveAndUpload>d__8 reference2 = default;
						object obj = default;
						while (true)
						{
							ref <SaveAndUpload>d__8 reference3;
							object obj2;
							switch (num2)
							{
							case 6:
								if (((LocalStorageComponent)(<storage>5__2)).GetAccountUid() != <accountUid>5__3)
								{
									break;
								}
								num2 = 14;
								continue;
							case 8:
								Log.Warning((string)("反馈诊断包上传失败，CosSDKModule 未初始化"));
								break;
							case 13:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = taskAwaiter;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter<bool>*)((UIntPtr)(&taskAwaiter)), ref this);
								return;
							case 2:
								if (((Entity)(<storage>5__2)).IsDisposed)
								{
									break;
								}
								num2 = 6;
								continue;
							case 0:
								num = (<>1__state = 1);
								<>u__2 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<string>*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								num2 = ((num == (1)) ? 9 : 15);
								continue;
							case 12:
								taskAwaiter = <>u__1;
								<>u__1 = default;
								num = (<>1__state = -1);
								goto IL_0106;
							case 9:
								eTTask = (ETTask<string>)<>u__2;
								<>u__2 = null;
								num = (<>1__state = -1);
								goto IL_0359;
							case 7:
								reference3 = ref reference;
								obj2 = null;
								goto IL_0484;
							case 11:
								if (!taskAwaiter.GetResult())
								{
									break;
								}
								num2 = 2;
								continue;
							case 4:
							{
								<>8__1.recordRoot = ((LocalStorageComponent)(<storage>5__2)).FormatDungeonRecordRoot();
								<accountUid>5__3 = ((LocalStorageComponent)(<storage>5__2)).GetAccountUid();
								<>8__1.logRoot = UnityEngine.Application.persistentDataPath;
								string path = System.IO.Path.Combine(UnityEngine.Application.temporaryCachePath, "BugFeedback");
								<created>5__4 = DateTime.UtcNow;
								<packageId>5__5 = Guid.NewGuid();
								string path2 = ZString.Format((string)("feedback_{0:yyyyMMdd_HHmmss}_{1:N}.zip"), (<created>5__4), (<packageId>5__5));
								<>8__1.packagePath = System.IO.Path.Combine(path, path2);
								taskAwaiter = System.Threading.Tasks.Task.Run(() => FeedbackDiagnostics.WritePackage((string)(<>8__1.packagePath), (string)(<>8__1.recordRoot), (string)(<>8__1.logRoot))).GetAwaiter();
								if (!taskAwaiter.IsCompleted)
								{
									num2 = 13;
									continue;
								}
								goto IL_0106;
							}
							case 5:
								reference3 = ref reference;
								obj2 = ((Entity)(scene2)).LocalStorageComp();
								goto IL_0484;
							case 14:
								cosSDKModule = ((SDKManager)(SDKManager.Instance)).GetModule<CosSDKModule>();
								num2 = ((cosSDKModule == null) ? 8 : 10);
								continue;
							case 16:
								reference2.<storage>5__2 = (LocalStorageComponent)obj;
								if (<storage>5__2 == null)
								{
									break;
								}
								num2 = 4;
								continue;
							case 15:
							{
								Scene scene = this.scene;
								if (scene == null)
								{
									scene2 = scene;
									reference = ref this;
									num2 = 7;
								}
								else
								{
									scene2 = scene;
									reference = ref this;
									num2 = 5;
								}
								continue;
							}
							case 10:
							{
								string text = ZString.Format((string)("feedback/{0}_{1:N}"), (string)(<created>5__4.AddHours(249066162).ToString("yyyyMMdd'/'HHmmss", CultureInfo.InvariantCulture)), (<packageId>5__5));
								eTTask = ((ETTask<string>)(((CosSDKModule)(cosSDKModule)).UploadBattleLogAsync((string)(<>8__1.packagePath), (string)(text)))).GetAwaiter();
								if (!((ETTask<string>)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0359;
							}
							case 1:
								{
									((ETTask<string>)(eTTask)).GetResult();
									<storage>5__2 = null;
									<packageId>5__5 = default;
									break;
								}
								IL_0106:
								num2 = 11;
								continue;
								IL_0484:
								obj = obj2;
								reference2 = ref reference3;
								num2 = 16;
								continue;
								IL_0359:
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
						default:
						{
							Exception ex2 = ex;
							Log.Warning((string)(ZString.Concat((string)("反馈诊断包处理失败 "), (string)(ex2.Message))));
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
								FeedbackDiagnostics.TryDeleteFile((string)(<>8__1.packagePath));
								break;
							case 2:
								if (<>8__1.packagePath != null)
								{
									num2 = 0;
									continue;
								}
								break;
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 2;
									continue;
								}
								break;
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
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

		private const int RecordCount = 10;

		private const int LogCount = 3;

		private const int LogTailBytes = 512000;

		internal static string GetRecordHistoryPath(string recordRoot)
		{
			return System.IO.Path.Combine(recordRoot, "PveHistory");
		}

		internal static void PruneRecordHistory(string historyPath)
		{
			FeedbackDiagnostics.PruneFiles((string)(historyPath), (string)("*.rd"), (10), (Func<FileInfo, bool>)(null));
		}

		internal static void PrunePvpRecords(string recordRoot)
		{
			FeedbackDiagnostics.PruneFiles((string)(recordRoot), (string)("record_*_*_*_????????_??????.rd"), (10), (Func<FileInfo, bool>)(new Func<FileInfo, bool>(HasRecordTimestamp)));
		}

		private static bool HasRecordTimestamp(FileInfo file)
		{
			string fileNameWithoutExtension = default;
			int num2 = default;
						goto __obf_state_104_default;
			__obf_state_104_default:
				fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(file.Name);
				num2 = fileNameWithoutExtension.Length - "yyyyMMdd_HHmmss".Length;
				if (num2 > 0)
				{
					goto __obf_state_104_2;
				}
				goto IL_0054;
			__obf_state_104_3:
				{
					DateTime result;
					return DateTime.TryParseExact(fileNameWithoutExtension.Substring(num2), "yyyyMMdd_HHmmss", CultureInfo.InvariantCulture, (DateTimeStyles)(0), out result);
				}
			__obf_state_104_2:
				if (fileNameWithoutExtension[num2 - (1)] == 95)
				{
					goto __obf_state_104_3;
				}
				goto IL_0054;
			__obf_state_104_1:
				{
					return (byte)(0) != 0;
				}
			IL_0054:
				goto __obf_state_104_1;


		}

		private static void PruneFiles(string directory, string pattern, int count, Func<FileInfo, bool> matches = null)
		{
			Exception ex = default;
			try
			{
				int num = 1;
				IEnumerable<FileInfo> enumerable = default;
				while (true)
				{
					switch (num)
					{
					default:
						enumerable = FeedbackDiagnostics.GetFiles((string)(directory), (string)(pattern));
						if (matches != null)
						{
							num = 2;
							break;
						}
						goto IL_002a;
					case 2:
						enumerable = ((IEnumerable<FileInfo>)(enumerable)).Where((Func<FileInfo, bool>)(matches));
						goto IL_002a;
					case 0:
						{
							using IEnumerator<FileInfo> enumerator = ((IEnumerable<FileInfo>)(FeedbackDiagnostics.MostRecent((IEnumerable<FileInfo>)(enumerable)))).Skip((count)).GetEnumerator();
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
								FeedbackDiagnostics.TryDeleteFile((string)(enumerator.Current.FullName));
							}
						}
						IL_002a:
						num = 0;
						break;
					}
				}
			}
			catch (object obj) when (((Func<bool>)delegate
			{
				// Could not convert BlockContainer to single expression
				object obj2 = obj;
				int num = 3;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out int num3);
				Exception ex2 = default;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out int num2);
				int num4 = default;
				int result = default;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out Exception obj3);
				while (true)
				{
					switch (num)
					{
					case 4:
						num3 = ((ex is UnauthorizedAccessException) ? 1 : 0);
						goto IL_0187;
					case 6:
						ex = ex2;
						num = ((!(ex is IOException)) ? 4 : 5);
						continue;
					case 0:
						num2 = (((uint)num4 > (uint)(0)) ? 1 : 0);
						goto IL_0194;
					case 5:
						num3 = 1;
						goto IL_0187;
					case 1:
						num2 = 0;
						goto IL_0194;
					case 2:
						{
							return (byte)result != 0;
						}
						IL_0187:
						num4 = num3;
						num = 0;
						continue;
						IL_0194:
						result = num2;
						num = 2;
						continue;
					}
					obj3 = obj2 as Exception;
					if (obj3 == null)
					{
						ex2 = obj3;
						num = 1;
					}
					else
					{
						ex2 = obj3;
						num = 6;
					}
				}
			}).Invoke())
			{
				object obj4 = obj;
				switch (0)
				{
				}
				Log.Warning((string)(ZString.Concat((string)("枚举待清理的本地文件失败 "), (string)(ex.Message))));
			}
		}

		[AsyncStateMachine(typeof(<SaveAndUpload>d__8))]
		public unsafe static ETTask SaveAndUpload(Scene scene)
		{
			<SaveAndUpload>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(FeedbackDiagnostics.<SaveAndUpload>d__8*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool WritePackage(string packagePath, string recordRoot, string logRoot)
		{
			switch (0)
			{
			default:
			{
				Directory.CreateDirectory(System.IO.Path.GetDirectoryName(packagePath));
				string text = ZString.Concat((string)(packagePath), (string)(".tmp"));
				byte[] array = ArrayPool<byte>.Shared.Rent(32768);
				try
				{
					switch (0)
					{
					default:
					{
						using (FileStream stream = File.Create(text))
						{
							switch (0)
							{
							default:
							{
								using (ZipArchive zipArchive = new ZipArchive(stream, (ZipArchiveMode)(1)))
								{
									int num = 0;
									while (true)
									{
										switch (num)
										{
										case 1:
											return (byte)(0) != 0;
										default:
										{
											FileInfo[] history = FeedbackDiagnostics.GetFiles((string)(FeedbackDiagnostics.GetRecordHistoryPath((string)(recordRoot))), (string)("*.rd"));
											IEnumerable<FileInfo> enumerable = ((IEnumerable<FileInfo>)(FeedbackDiagnostics.GetFiles((string)(recordRoot), (string)("*.rd")))).Where((Func<FileInfo, bool>)((Func<FileInfo, bool>)((FileInfo file) => (FeedbackDiagnostics.HasArchivedCopy((FileInfo)(file), (history)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0)))));
											if (FeedbackDiagnostics.AppendFiles((ZipArchive)(zipArchive), (IEnumerable<FileInfo>)(FeedbackDiagnostics.MostRecent((IEnumerable<FileInfo>)(((IEnumerable<FileInfo>)(enumerable)).Concat((IEnumerable<FileInfo>)(history))))), (string)("records/"), (10), (-1), (array)) + FeedbackDiagnostics.AppendFiles((ZipArchive)(zipArchive), (IEnumerable<FileInfo>)(FeedbackDiagnostics.MostRecent((IEnumerable<FileInfo>)(FeedbackDiagnostics.GetFiles((string)(logRoot), (string)("game_*.log"))))), (string)("logs/"), (3), (512000), (array)) == 0)
											{
												num = 1;
												continue;
											}
											break;
										}
										}
										break;
									}
								}
								break;
							}
							}
						}
						switch (0)
						{
						default:
							File.Move(text, packagePath);
							return (byte)(1) != 0;
						}
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						ArrayPool<byte>.Shared.Return(array, (byte)(0) != 0);
						FeedbackDiagnostics.TryDeleteFile((string)(text));
						break;
					}
				}
			}
			}
		}

		private static bool HasArchivedCopy(FileInfo record, FileInfo[] history)
		{
			string prefix = ZString.Concat((string)(System.IO.Path.GetFileNameWithoutExtension(record.Name)), (string)("_"));
			return ((IEnumerable<FileInfo>)(history)).Any((Func<FileInfo, bool>)((Func<FileInfo, bool>)((FileInfo file) =>
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((file.LastWriteTimeUtc >= record.LastWriteTimeUtc) ? 2 : 1);
						break;
					case 2:
						return file.Name.StartsWith(prefix, (StringComparison)ExprUtility.Add((2018297415), (-2018297411)));
					case 1:
						return (byte)(0) != 0;
					}
				}
			})));
		}

		private static FileInfo[] GetFiles(string directory, string pattern)
		{
			int num = 1;
			DirectoryInfo directoryInfo = default;
			while (true)
			{
				switch (num)
				{
				default:
					directoryInfo = new DirectoryInfo(directory);
					if (!directoryInfo.Exists)
					{
						return Array.Empty<FileInfo>();
					}
					break;
				case 0:
					return directoryInfo.GetFiles(pattern);
				}
				num = 0;
			}
		}

		private static IOrderedEnumerable<FileInfo> MostRecent(IEnumerable<FileInfo> files)
		{
			int num = 2;
			Func<FileInfo, DateTime> func2 = default;
			IEnumerable<FileInfo> enumerable = default;
			IOrderedEnumerable<FileInfo> orderedEnumerable = default;
			Func<FileInfo, string> func = default;
			while (true)
			{
				IEnumerable<FileInfo> enumerable2;
				Func<FileInfo, DateTime> func4;
				IOrderedEnumerable<FileInfo> orderedEnumerable2;
				Func<FileInfo, string> func3;
				switch (num)
				{
				default:
					enumerable2 = files;
					func4 = <>c.<>9__12_0;
					if (func4 == null)
					{
						func2 = func4;
						enumerable = enumerable2;
						num = 3;
						break;
					}
					goto IL_008f;
				case 4:
					orderedEnumerable2 = orderedEnumerable;
					func3 = (<>c.<>9__12_1 = (FileInfo file) => file.Name);
					goto IL_00aa;
				case 3:
					enumerable2 = enumerable;
					func4 = (<>c.<>9__12_0 = (FileInfo file) => file.LastWriteTimeUtc);
					goto IL_008f;
				case 0:
					orderedEnumerable2 = ((IEnumerable<FileInfo>)(enumerable)).OrderByDescending((Func<FileInfo, DateTime>)(func2));
					func3 = <>c.<>9__12_1;
					if (func3 == null)
					{
						func = func3;
						orderedEnumerable = orderedEnumerable2;
						num = 4;
						break;
					}
					goto IL_00aa;
				case 1:
					{
						return ((IOrderedEnumerable<FileInfo>)(orderedEnumerable)).ThenBy((Func<FileInfo, string>)(func), (IComparer<string>)(StringComparer.Ordinal));
					}
					IL_008f:
					func2 = func4;
					enumerable = enumerable2;
					num = 0;
					break;
					IL_00aa:
					func = func3;
					orderedEnumerable = orderedEnumerable2;
					num = 1;
					break;
				}
			}
		}

		private static int AppendFiles(ZipArchive zip, IEnumerable<FileInfo> files, string folder, int limit, long maxBytes, byte[] buffer)
		{
			switch (0)
			{
			default:
			{
				int num = 0;
				using (IEnumerator<FileInfo> enumerator = files.GetEnumerator())
				{
					long num5 = default;
					long length = default;
					bool flag = default;
					int num3 = default;
					int num4 = default;
					while (true)
					{
						switch (0)
						{
						default:
							if (!enumerator.MoveNext())
							{
								break;
							}
							switch (0)
							{
							default:
							{
								FileInfo current = enumerator.Current;
								using (FileStream fileStream = FeedbackDiagnostics.TryOpen((FileInfo)(current)))
								{
									if (fileStream == null)
									{
										continue;
									}
									int num2 = 1;
									while (true)
									{
										switch (num2)
										{
										case 0:
											num5 = Math.Min(length, maxBytes);
											flag = num5 < length;
											if (flag)
											{
												num2 = 3;
												continue;
											}
											goto IL_0089;
										case 3:
											fileStream.Position = length - num5;
											goto IL_0089;
										default:
											length = fileStream.Length;
											if (length != 0L)
											{
												num2 = 0;
												continue;
											}
											goto end_IL_0067;
										case 2:
											{
												using (Stream stream = ((ZipArchiveEntry)(((ZipArchive)(zip)).CreateEntry((string)(ZString.Concat((string)(folder), (string)(current.Name))), (CompressionLevel)(1)))).Open())
												{
													while (true)
													{
														IL_017d:
														num2 = 2;
														while (true)
														{
															switch (num2)
															{
															case 2:
																if (num5 <= ExprUtility.Multiply((-1691519837), (0)))
																{
																	goto IL_0232;
																}
																num2 = 4;
																continue;
															case 6:
																if (num3 < num4)
																{
																	num2 = 1;
																	continue;
																}
																goto IL_01cb;
															case 5:
																goto IL_0190;
															case 0:
																num3 += ExprUtility.Xor((-2097817526), (-2097817525));
																break;
															case 1:
																if (ExprUtility.And((buffer[num3]), (192)) == 128)
																{
																	num2 = 0;
																	continue;
																}
																goto IL_01cb;
															default:
																num4 = fileStream.Read(buffer, 0, (int)Math.Min(num5, buffer.Length));
																if (num4 != 0)
																{
																	num2 = 7;
																	continue;
																}
																goto IL_0232;
															case 3:
																if ((num = ExprUtility.Add((num), (1))) == limit)
																{
																	goto end_IL_0072;
																}
																goto end_IL_012c;
															case 7:
																num3 = 0;
																if (flag)
																{
																	break;
																}
																goto IL_01b3;
															case 8:
																{
																	flag = num3 == num4;
																	goto IL_01b3;
																}
																IL_01b3:
																num2 = 5;
																continue;
																IL_01cb:
																num2 = 8;
																continue;
																IL_0232:
																num2 = 3;
																continue;
															}
															num2 = 6;
															continue;
															IL_0190:
															stream.Write(buffer, num3, ExprUtility.Subtract((num4), (num3)));
															num5 -= num4;
															goto IL_017d;
															continue;
															end_IL_012c:
															break;
														}
														break;
													}
												}
												goto end_IL_0067;
											}
											IL_0089:
											num2 = 2;
											continue;
											end_IL_0072:
											break;
										}
										break;
									}
									break;
									end_IL_0067:;
								}
								continue;
							}
							}
							break;
						}
						break;
					}
				}
				return num;
			}
			}
		}

		private static FileStream TryOpen(FileInfo file)
		{
			try
			{
				return 0 switch
				{
					_ => file.Open((FileMode)3, (FileAccess)(1), (FileShare)7), 
				};
			}
			catch (IOException)
			{
				return 0 switch
				{
					_ => (FileStream)null, 
				};
			}
			catch (UnauthorizedAccessException)
			{
				return 0 switch
				{
					_ => (FileStream)null, 
				};
			}
		}

		private static void TryDeleteFile(string path)
		{
			Exception ex = default;
			try
			{
				switch (0)
				{
				}
				File.Delete(path);
			}
			catch (object obj) when (((Func<bool>)delegate
			{
				// Could not convert BlockContainer to single expression
				object obj2 = obj;
				int num = 2;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out int num3);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out int num2);
				Exception ex2 = default;
				int num4 = default;
				int result = default;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out Exception obj3);
				while (true)
				{
					switch (num)
					{
					case 0:
						num3 = ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_00e0;
					case 6:
						num3 = ((ex is UnauthorizedAccessException) ? 1 : 0);
						goto IL_00e0;
					case 3:
						num2 = 0;
						goto IL_00ed;
					case 5:
						ex = ex2;
						num = ((ex is IOException) ? 0 : 6);
						continue;
					case 4:
						num2 = (((uint)num4 > (uint)(0)) ? 1 : 0);
						goto IL_00ed;
					case 1:
						{
							return (byte)result != 0;
						}
						IL_00ed:
						result = num2;
						num = 1;
						continue;
						IL_00e0:
						num4 = num3;
						num = 4;
						continue;
					}
					obj3 = obj2 as Exception;
					if (obj3 == null)
					{
						ex2 = obj3;
						num = 3;
					}
					else
					{
						ex2 = obj3;
						num = 5;
					}
				}
			}).Invoke())
			{
				object obj4 = obj;
				switch (0)
				{
				}
				Log.Warning((string)(ZString.Concat((string)("清理本地文件失败 "), (string)(ex.Message))));
			}
		}
	}
}
