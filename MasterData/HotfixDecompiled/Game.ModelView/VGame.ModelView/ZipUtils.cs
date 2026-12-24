namespace VGame.ModelView
{
	public class ZipUtils
	{
		private enum State
		{
			None,
			Running,
			Success,
			Fail
		}

		private class UnzipTask
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <WaitCoroutine>d__14 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public UnzipTask <>4__this;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					UnzipTask unzipTask = <>4__this;
					try
					{
						if (num != 0)
						{
							goto IL_01c3;
						}
						int num2 = 10;
						goto IL_0037;
						IL_0037:
						ETTask eTTask = default;
						State state = default;
						float num4 = default;
						float num5 = default;
						while (true)
						{
							float num3;
							switch (num2)
							{
							case 6:
								((ETTask)(eTTask)).GetResult();
								break;
							default:
								if (unzipTask.totalCount != 0)
								{
									num2 = 12;
									continue;
								}
								num3 = 1908845755;
								goto IL_0330;
							case 9:
								state = unzipTask.state;
								num2 = ((state != (State)2) ? 8 : 1);
								continue;
							case 14:
								num4 = num5;
								Log.Info((string)(ZString.Format((string)("[UnzipTask] Progress: {0}, currentCount: {1}, totalCount: {2}"), (num4), (unzipTask.currentCount), (unzipTask.totalCount))));
								if (unzipTask.progressCallback != null)
								{
									num2 = 4;
									continue;
								}
								goto IL_00a4;
							case 8:
								if (state != (State)3)
								{
									goto end_IL_0037;
								}
								num2 = 15;
								continue;
							case 10:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_02f6;
							case 13:
								unzipTask.progressCallback(num4, unzipTask.currentCount, unzipTask.totalCount);
								goto IL_00a4;
							case 15:
								Log.Info((string)("[UnzipTask] UnZip failed!"));
								if (unzipTask.failCallback != null)
								{
									num2 = 16;
									continue;
								}
								goto IL_013f;
							case 1:
								Log.Info((string)("[UnzipTask] UnZip success!"));
								if (unzipTask.successCallback != null)
								{
									num2 = 0;
									continue;
								}
								goto IL_013f;
							case 0:
								unzipTask.successCallback();
								goto IL_013f;
							case 2:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 11:
								num2 = ((unzipTask.state == (State)(1)) ? 7 : 9);
								continue;
							case 4:
								if (unzipTask.totalCount != 0)
								{
									num2 = 13;
									continue;
								}
								goto IL_00a4;
							case 5:
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((300), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_02f6;
							case 12:
								num3 = (float)unzipTask.currentCount / (float)unzipTask.totalCount;
								goto IL_0330;
							case 16:
								unzipTask.failCallback(unzipTask.error);
								goto IL_013f;
							case 3:
								{
									unzipTask.state = (State)(0);
									goto end_IL_0037;
								}
								IL_00a4:
								num2 = 5;
								continue;
								IL_0330:
								num5 = num3;
								num2 = 14;
								continue;
								IL_013f:
								num2 = 3;
								continue;
								IL_02f6:
								num2 = 6;
								continue;
							}
							goto IL_01c3;
							continue;
							end_IL_0037:
							break;
						}
						goto end_IL_002b;
						IL_01c3:
						num2 = 11;
						goto IL_0037;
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

			private const int BufferSize = 10240;

			private Thread thread;

			private string src;

			private string dstDir;

			private State state;

			private string error = "";

			private int currentCount;

			private int totalCount;

			private Action successCallback;

			private Action<string> failCallback;

			private Action<float, int, int> progressCallback;

			public UnzipTask(string src, string dstDir, Action successCB, Action<string> failCB, Action<float, int, int> progressCB)
			{
				this.src = src;
				this.dstDir = dstDir;
				successCallback = successCB;
				failCallback = failCB;
				progressCallback = progressCB;
			}

			public void Run()
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						Log.Error((string)(ZString.Concat((string)("[UnzipTask] Src is not exist, src: "), (string)(src))));
						if (failCallback == null)
						{
							return;
						}
						num = 0;
						continue;
					case 0:
						failCallback("源解压文件不存在");
						return;
					}
					if (!File.Exists(src))
					{
						num = 1;
						continue;
					}
					try
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								if (!Directory.Exists(dstDir))
								{
									goto IL_0094;
								}
								break;
							case 0:
								Directory.CreateDirectory(dstDir);
								Log.Info((string)(ZString.Concat((string)("[UnzipTask] Create directory: "), (string)(dstDir))));
								break;
							}
							break;
							IL_0094:
							num = 0;
						}
					}
					catch (Exception ex)
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								Log.Error((string)(ZString.Concat((string)("[UnzipTask] Create directory failed! dir: "), (string)(dstDir))));
								Log.Error((Exception)(ex));
								if (failCallback != null)
								{
									break;
								}
								return;
							case 1:
								failCallback("创建目录失败");
								return;
							}
							num = 1;
						}
					}
					switch (0)
					{
					}
					thread = new Thread(UnzipThread);
					thread.IsBackground = (byte)(1) != 0;
					thread.Start();
					state = (State)(1);
					((ETTask)(((ZipUtils.UnzipTask)(this)).WaitCoroutine())).Coroutine();
					return;
				}
			}

			private void UnzipThread()
			{
				string text = "";
				try
				{
					switch (0)
					{
					}
					using (FileStream fileStream = File.Open(src, (FileMode)3, (FileAccess)(1), (FileShare)ExprUtility.Xor((-2097817526), (-2097817525))))
					{
						switch (0)
						{
						default:
						{
							using (ZipInputStream zipInputStream = new ZipInputStream(fileStream))
							{
								int num = 2;
								string fileName = default;
								ZipEntry zipEntry = default;
								ZipFile zipFile = default;
								FileInfo fileInfo = default;
								byte[] buffer = default;
								while (true)
								{
									switch (num)
									{
									case 4:
										fileName = System.IO.Path.GetFileName(((ZipEntry)(zipEntry)).Name);
										if (!string.IsNullOrEmpty(fileName))
										{
											num = 5;
											break;
										}
										goto IL_02b9;
									case 0:
										text = ((ZipEntry)(zipEntry)).Name;
										num = (((ZipEntry)(zipEntry)).IsDirectory ? 3 : 4);
										break;
									case 5:
										if (fileName.Trim().Length > ExprUtility.Multiply((-1691519837), (0)))
										{
											num = 1;
											break;
										}
										goto IL_02b9;
									case 3:
										Directory.CreateDirectory(System.IO.Path.Combine(dstDir, System.IO.Path.GetDirectoryName(((ZipEntry)(zipEntry)).Name)));
										goto IL_02b9;
									default:
										zipFile = new ZipFile(fileStream);
										totalCount = Convert.ToInt32(((ZipFile)(zipFile)).Count);
										fileStream.Seek(0, (SeekOrigin)(0));
										zipEntry = ((ZipInputStream)(zipInputStream)).GetNextEntry();
										goto IL_0310;
									case 1:
										{
											fileInfo = new FileInfo(System.IO.Path.Combine(dstDir, ((ZipEntry)(zipEntry)).Name));
											using (FileStream fileStream2 = fileInfo.Create())
											{
												num = 1;
												while (true)
												{
													switch (num)
													{
													default:
													{
														buffer = new byte[10240];
														int num2 = 0;
														goto IL_0265;
													}
													case 2:
													{
														int num2 = zipInputStream.Read(buffer, 0, 10240);
														fileStream2.Write(buffer, ExprUtility.Multiply((-1691519837), (0)), num2);
														if (num2 != 10240)
														{
															num = 0;
															continue;
														}
														goto IL_0265;
													}
													case 0:
														{
															fileStream2.Flush();
															fileStream2.Close();
															break;
														}
														IL_0265:
														num = 2;
														continue;
													}
													break;
												}
											}
											num = 1;
											goto IL_02a4;
										}
										IL_0310:
										if (zipEntry != null)
										{
											num = 0;
											break;
										}
										num = 0;
										goto IL_02a4;
										IL_02b9:
										num = 2;
										goto IL_02a4;
										IL_02a4:
										switch (num)
										{
										case 2:
											goto IL_02e9;
										case 0:
											((ZipFile)(zipFile)).Close();
											zipInputStream.Close();
											fileStream.Close();
											goto end_IL_007e;
										}
										fileInfo.LastWriteTime = ((ZipEntry)(zipEntry)).DateTime;
										goto IL_02b9;
										IL_02e9:
										currentCount += 1;
										zipEntry = ((ZipInputStream)(zipInputStream)).GetNextEntry();
										goto IL_0310;
									}
									continue;
									end_IL_007e:
									break;
								}
							}
							break;
						}
						}
					}
					switch (0)
					{
					}
					state = (State)2;
				}
				catch (Exception ex)
				{
					int num = 3;
					Exception ex2 = default;
					UnzipTask unzipTask2 = default;
					object obj3 = default;
					UnzipTask unzipTask = default;
					object obj = default;
					object obj2 = default;
					while (true)
					{
						UnzipTask unzipTask3;
						object obj4;
						string text2;
						switch (num)
						{
						case 6:
							error = "手机存储空间不足";
							goto IL_043f;
						case 4:
							if (!ex2.Message.Contains("Could not find a part of the path"))
							{
								num = 2;
								break;
							}
							goto IL_0418;
						case 7:
							unzipTask3 = unzipTask2;
							obj4 = obj3;
							text2 = "";
							goto IL_04b0;
						default:
							ex2 = ex;
							state = (State)3;
							if (!ex2.Message.Contains("Disk full"))
							{
								num = 4;
								break;
							}
							goto IL_0418;
						case 5:
							unzipTask3 = unzipTask2;
							obj4 = obj3;
							text2 = ZString.Concat((string)("["), (string)(text), (string)("]"));
							goto IL_04b0;
						case 2:
							if (!string.IsNullOrEmpty(text))
							{
								obj3 = "解压错误，请清理磁盘重试{0}! ";
								unzipTask2 = this;
								num = 5;
							}
							else
							{
								obj3 = "解压错误，请清理磁盘重试{0}! ";
								unzipTask2 = this;
								num = 7;
							}
							break;
						case 0:
							unzipTask.error = ZString.Format((string)(obj), (string)(obj2));
							Log.Error((string)(error));
							goto IL_043f;
						case 1:
							{
								Log.Error((Exception)(ex2));
								return;
							}
							IL_0418:
							num = 6;
							break;
							IL_043f:
							num = 1;
							break;
							IL_04b0:
							obj2 = text2;
							obj = obj4;
							unzipTask = unzipTask3;
							num = 0;
							break;
						}
					}
				}
			}

			[AsyncStateMachine(typeof(<WaitCoroutine>d__14))]
			private unsafe ETTask WaitCoroutine()
			{
				<WaitCoroutine>d__14 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ZipUtils.UnzipTask.<WaitCoroutine>d__14*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		private class ReadTextFileTask
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <WaitCoroutine>d__11 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public ReadTextFileTask <>4__this;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					ReadTextFileTask readTextFileTask = <>4__this;
					try
					{
						if (num != 0)
						{
							goto IL_0158;
						}
						int num2 = 9;
						goto IL_0037;
						IL_0037:
						ETTask eTTask = default;
						State state = default;
						while (true)
						{
							switch (num2)
							{
							default:
								Log.Info((string)("[ReadTextFileTask] Waiting task ........"));
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((300), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_01ab;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 0:
								readTextFileTask.failCallback(readTextFileTask.error);
								goto IL_0140;
							case 7:
								num2 = ((readTextFileTask.state == (State)(1)) ? 4 : 5);
								continue;
							case 10:
								if (state != (State)3)
								{
									goto end_IL_0037;
								}
								num2 = 1;
								continue;
							case 1:
								Log.Info((string)("[ReadTextFileTask] UnZip failed!"));
								if (readTextFileTask.failCallback != null)
								{
									num2 = 0;
									continue;
								}
								goto IL_0140;
							case 6:
								readTextFileTask.successCallback(readTextFileTask.text);
								goto IL_0140;
							case 11:
								((ETTask)(eTTask)).GetResult();
								break;
							case 5:
								state = readTextFileTask.state;
								num2 = ((state == (State)2) ? 8 : 10);
								continue;
							case 9:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01ab;
							case 8:
								Log.Info((string)("[ReadTextFileTask] UnZip success!"));
								if (readTextFileTask.successCallback != null)
								{
									num2 = 6;
									continue;
								}
								goto IL_0140;
							case 3:
								{
									readTextFileTask.state = (State)(0);
									goto end_IL_0037;
								}
								IL_01ab:
								num2 = 11;
								continue;
								IL_0140:
								num2 = 3;
								continue;
							}
							goto IL_0158;
							continue;
							end_IL_0037:
							break;
						}
						goto end_IL_002b;
						IL_0158:
						num2 = 7;
						goto IL_0037;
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

			private Thread thread;

			private string src;

			private string fileInzipToRead;

			private string text;

			private State state;

			private string error = "";

			private Action<string> successCallback;

			private Action<string> failCallback;

			public ReadTextFileTask(string src, string inZipFile, Action<string> successCB, Action<string> failCB)
			{
				this.src = src;
				fileInzipToRead = inZipFile;
				successCallback = successCB;
				failCallback = failCB;
			}

			public void Run()
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					default:
						num = (File.Exists(src) ? 1 : 2);
						break;
					case 0:
						failCallback("源解压文件不存在");
						return;
					case 2:
						Log.Error((string)(ZString.Concat((string)("[UnzipTask] Src is not exist, src: "), (string)(src))));
						if (failCallback != null)
						{
							num = 0;
							break;
						}
						return;
					case 1:
						thread = new Thread(ReadFileThread);
						thread.IsBackground = (byte)(1) != 0;
						thread.Start();
						state = (State)(1);
						((ETTask)(((ZipUtils.ReadTextFileTask)(this)).WaitCoroutine())).Coroutine();
						return;
					}
				}
			}

			private void ReadFileThread()
			{
				try
				{
					switch (0)
					{
					default:
					{
						using (FileStream fileStream = File.OpenRead(src))
						{
							int num = 0;
							ZipFile zipFile = default;
							long ticks2 = default;
							string text = default;
							ZipEntry zipEntry = default;
							while (true)
							{
								switch (num)
								{
								default:
									zipFile = new ZipFile(fileStream);
									ticks2 = DateTime.Now.Ticks;
									text = fileInzipToRead;
									Log.Info((string)(ZString.Concat((string)("[ReadTextFileTask] unpackTask get zipFileEntry start:"), (string)(text))));
									zipEntry = ((ZipFile)(zipFile)).GetEntry((string)(text));
									Log.Info((string)(ZString.Concat((string)("[ReadTextFileTask] unpackTask get zipFileEntry end:"), (ZipEntry)(zipEntry))));
									num = ((zipEntry == null) ? 2 : 1);
									continue;
								case 2:
									state = (State)3;
									error = "文件不存在";
									return;
								case 1:
								{
									using (Stream stream = ((ZipFile)(zipFile)).GetInputStream((ZipEntry)(zipEntry)))
									{
										switch (0)
										{
										default:
										{
											using (StreamReader streamReader = new StreamReader(stream))
											{
												switch (0)
												{
												default:
												{
													long ticks = DateTime.Now.Ticks;
													Log.Info((string)(ZString.Concat((string)("[ReadTextFileTask] unpack["), (string)(text), (string)("] find in zip cost time: "), (new System.TimeSpan(ticks).Subtract(new System.TimeSpan(ticks2)).TotalMilliseconds))));
													this.text = streamReader.ReadToEnd();
													long ticks3 = DateTime.Now.Ticks;
													Log.Info((string)(ZString.Concat((string)("[ReadTextFileTask] unpack["), (string)(text), (string)("] copy cost time: "), (new System.TimeSpan(ticks3).Subtract(new System.TimeSpan(ticks)).TotalMilliseconds))));
													streamReader.Close();
													stream.Close();
													break;
												}
												}
											}
											break;
										}
										}
									}
									switch (0)
									{
									default:
										((ZipFile)(zipFile)).Close();
										fileStream.Close();
										break;
									}
									break;
								}
								}
								break;
							}
						}
						switch (0)
						{
						default:
							state = (State)2;
							break;
						}
						break;
					}
					}
				}
				catch (Exception ex)
				{
					int num = 2;
					Exception ex2 = default;
					while (true)
					{
						switch (num)
						{
						default:
							ex2 = ex;
							state = (State)3;
							if (!ex2.Message.Contains("Disk full"))
							{
								num = 3;
								continue;
							}
							goto IL_02ee;
						case 3:
							if (ex2.Message.Contains("Could not find a part of the path"))
							{
								goto IL_02ee;
							}
							num = 1;
							continue;
						case 1:
							error = ZString.Concat((string)("解压错误，请清理磁盘重试["), (string)(fileInzipToRead), (string)("]! "));
							Log.Error((string)(ZString.Concat((string)("unpack err["), (string)(fileInzipToRead), (string)("]! "))));
							goto IL_0356;
						case 4:
							error = "手机存储空间不足";
							goto IL_0356;
						case 0:
							{
								Log.Error((string)(error));
								break;
							}
							IL_0356:
							num = 0;
							continue;
							IL_02ee:
							num = 4;
							continue;
						}
						break;
					}
				}
				switch (0)
				{
				}
				Log.Info((string)("[ReadTextFileTask] unpcak task end........"));
			}

			[AsyncStateMachine(typeof(<WaitCoroutine>d__11))]
			private unsafe ETTask WaitCoroutine()
			{
				<WaitCoroutine>d__11 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ZipUtils.ReadTextFileTask.<WaitCoroutine>d__11*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		public static byte[] Zip(byte[] bytes)
		{
			using MemoryStream memoryStream = new MemoryStream();
			switch (0)
			{
			default:
			{
				using (GZipOutputStream destination = new GZipOutputStream(memoryStream))
				{
					switch (0)
					{
					default:
					{
						using (MemoryStream memoryStream2 = new MemoryStream(bytes))
						{
							switch (0)
							{
							default:
								memoryStream2.CopyTo(destination);
								break;
							}
						}
						break;
					}
					}
				}
				return 0 switch
				{
					_ => memoryStream.ToArray(), 
				};
			}
			}
		}

		public static byte[] UnZip(byte[] bytes)
		{
			switch (0)
			{
			default:
			{
				using MemoryStream baseInputStream = new MemoryStream(bytes);
				switch (0)
				{
				default:
				{
					using GZipInputStream gZipInputStream = new GZipInputStream(baseInputStream);
					using MemoryStream memoryStream = new MemoryStream();
					switch (0)
					{
					default:
						gZipInputStream.CopyTo(memoryStream);
						return memoryStream.ToArray();
					}
				}
				}
			}
			}
		}

		public static void Unzip(string src, string dstDir, Action successCallback = null, Action<string> failCallback = null, Action<float, int, int> progressCallback = null)
		{
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 1:
					Log.Error((string)(ZString.Concat((string)("[ZipUtils] File is not exist! path: "), (string)(src))));
					if (failCallback == null)
					{
						return;
					}
					num = 2;
					break;
				case 5:
					if (string.IsNullOrEmpty(dstDir))
					{
						if (failCallback != null)
						{
							num = 0;
							break;
						}
						goto IL_00bf;
					}
					num = 3;
					break;
				case 0:
					failCallback("目标文件夹错误");
					goto IL_00bf;
				case 4:
					Log.Error((string)("[ZipUtils] Empty destination"));
					return;
				case 2:
					failCallback("源解压文件不存在");
					return;
				default:
					Log.Info((string)(ZString.Concat((string)("[ZipUtils] Unzip src: "), (string)(src), (string)(", dstDir: "), (string)(dstDir))));
					num = (File.Exists(src) ? 5 : 1);
					break;
				case 3:
					{
						((ZipUtils.UnzipTask)(new UnzipTask(src, dstDir, successCallback, failCallback, progressCallback))).Run();
						return;
					}
					IL_00bf:
					num = 4;
					break;
				}
			}
		}

		public static void ReadTextFileInZip(string src, string fileToRead, Action<string> successCallback = null, Action<string> failCallback = null)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = (string.IsNullOrEmpty(fileToRead) ? 4 : 0);
					break;
				case 4:
					Log.Error((string)("[ZipUtils] Empty fileToRead"));
					if (failCallback != null)
					{
						num = 2;
						break;
					}
					return;
				default:
					Log.Info((string)(ZString.Concat((string)("[ZipUtils][ReadTextFileInZip] src: "), (string)(src), (string)(", fileToRead: "), (string)(fileToRead))));
					num = ((!File.Exists(src)) ? 3 : 6);
					break;
				case 3:
					Log.Error((string)(ZString.Concat((string)("[ZipUtils][ReadTextFileInZip] File is not exist! path: "), (string)(src))));
					if (failCallback == null)
					{
						return;
					}
					num = 1;
					break;
				case 2:
					failCallback("指定文件错误");
					return;
				case 1:
					failCallback("源解压文件不存在");
					return;
				case 0:
					((ZipUtils.ReadTextFileTask)(new ReadTextFileTask(src, fileToRead, successCallback, failCallback))).Run();
					return;
				}
			}
		}
	}
}
