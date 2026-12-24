namespace VGame.FunctionView
{
	public static class RecordSafeSaveSystem
	{
		[Serializable]
		private sealed class IncidentMetadata
		{
			public string matchId;

			public string side;

			public uint appVer;

			public uint resVer;

			public string configFormat;

			public string mapSha256;

			public string symbolsSha256;

			public string rdSha256;

			public int rdEndFrame;

			public int logicHashVersion;

			public int logicHashFirstFrame;

			public string logicHashes;
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<DirectoryInfo, bool> <>9__8_0;

			public static Func<DirectoryInfo, DateTime> <>9__8_1;

			public static Func<DirectoryInfo, string> <>9__8_2;

			internal bool <PruneIncidents>b__8_0(DirectoryInfo dir)
			{
								goto __obf_state_105_default;
				__obf_state_105_default:
					if (((Regex)(IncidentName)).IsMatch((string)(dir.Name)))
					{
						goto __obf_state_105_1;
					}
					goto IL_004f;
				__obf_state_105_1:
					if (((uint)dir.Attributes & (uint)ExprUtility.Xor((-188772189), (-188771165))) == 0)
					{
						goto __obf_state_105_3;
					}
					goto IL_004f;
				__obf_state_105_3:
					return (ActiveIncidents.ContainsKey(dir.Name) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				__obf_state_105_0:
					{
						return (byte)(0) != 0;
					}
				IL_004f:
					goto __obf_state_105_0;


			}

			internal DateTime <PruneIncidents>b__8_1(DirectoryInfo dir)
			{
				return dir.LastWriteTimeUtc;
			}

			internal string <PruneIncidents>b__8_2(DirectoryInfo dir)
			{
				return dir.Name;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass11_0
		{
			public string rootPath;

			internal void <TrySave>b__0()
			{
				FeedbackDiagnostics.PrunePvpRecords((string)(rootPath));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0
		{
			public Evt_PVPSaveTrack evt;

			public string json;

			public string incidentDir;

			public string rdPath;

			public byte[] rd;

			public string tracePath;

			public string dir;

			public string stem;

			public string cosStem;

			internal void <SavePvpIncident>b__0()
			{
				int num = 2;
				Func<string, byte[]> func = default;
				object obj = default;
				while (true)
				{
					object obj2;
					switch (num)
					{
					case 0:
						obj2 = null;
						goto IL_005b;
					case 1:
						obj2 = func(json);
						goto IL_005b;
					case 3:
						{
							byte[] array = (byte[])obj;
							RecordSafeSaveSystem.WriteIncidentFiles((string)(incidentDir), (string)(rdPath), (rd), (string)(tracePath), (array));
							return;
						}
						IL_005b:
						obj = obj2;
						num = 3;
						continue;
					}
					Func<string, byte[]> encodeTrace = evt.encodeTrace;
					if (encodeTrace == null)
					{
						func = encodeTrace;
						num = 0;
					}
					else
					{
						func = encodeTrace;
						num = 1;
					}
				}
			}

			internal void <SavePvpIncident>b__1()
			{
				((ETTask)(RecordSafeSaveSystem.CompleteIncident((string)(dir), (string)(stem), (string)(rdPath), (string)(tracePath), (string)(cosStem)))).Coroutine();
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass7_0
		{
			public string stem;

			public string root;

			internal void <CompleteIncident>b__0()
			{
				switch (0)
				{
				}
				object incidentCleanupLock = IncidentCleanupLock;
				bool lockTaken = (byte)(0) != 0;
				try
				{
					switch (0)
					{
					}
					Monitor.Enter(incidentCleanupLock, ref lockTaken);
					ActiveIncidents.TryRemove(stem, out var _);
					RecordSafeSaveSystem.PruneIncidents((string)(root));
				}
				finally
				{
					if (lockTaken)
					{
						Monitor.Exit(incidentCleanupLock);
					}
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CompleteIncident>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public string stem;

			public string root;

			public string tracePath;

			public string rdPath;

			public string cosStem;

			private <>c__DisplayClass7_0 <>8__1;

			private object <>7__wrap1;

			private int <>7__wrap2;

			private object <>u__1;

			private TaskAwaiter <>u__2;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = 2;
					ETTask eTTask = default;
					object obj2 = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if ((uint)num > (uint)(1))
							{
								num2 = 1;
								continue;
							}
							goto IL_00c3;
						case 0:
							<>8__1 = new <>c__DisplayClass7_0();
							<>8__1.stem = stem;
							<>8__1.root = root;
							<>7__wrap1 = null;
							<>7__wrap2 = 0;
							goto IL_00c3;
						case 1:
							{
								if (num != 2)
								{
									num2 = 0;
									continue;
								}
								num2 = 2;
								break;
							}
							IL_00c3:
							try
							{
								num2 = ((num == 0) ? 8 : 6);
								while (true)
								{
									switch (num2)
									{
									case 9:
										((ETTask)(eTTask)).GetResult();
										break;
									case 0:
										eTTask = ((ETTask)(HttpUploadHelper.UploadFile((string)(rdPath), (string)(cosStem)))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 7;
											continue;
										}
										goto IL_0149;
									default:
										num2 = ((num != (1)) ? 4 : 1);
										continue;
									case 8:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_01e1;
									case 4:
										Log.Info((string)(ZString.Concat((string)("PVP 不同步现场已保存 "), (string)(<>8__1.stem))));
										num2 = ((tracePath == null) ? 0 : 5);
										continue;
									case 1:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_0149;
									case 7:
										num = (<>1__state = 1);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
										return;
									case 5:
										eTTask = ((ETTask)(HttpUploadHelper.UploadIncident((string)(rdPath), (string)(tracePath), (string)(cosStem)))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 3;
											continue;
										}
										goto IL_01e1;
									case 3:
										num = (<>1__state = 0);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
										return;
									case 2:
										{
											((ETTask)(eTTask)).GetResult();
											break;
										}
										IL_0149:
										num2 = 2;
										continue;
										IL_01e1:
										num2 = 9;
										continue;
									}
									break;
								}
							}
							catch (object obj)
							{
								obj2 = 0 switch
								{
									_ => <>7__wrap1 = obj, 
								};
							}
							num2 = 0;
							break;
						}
						break;
					}
					TaskAwaiter taskAwaiter = default;
					Exception source = default;
					while (true)
					{
						switch (num2)
						{
						default:
							taskAwaiter = System.Threading.Tasks.Task.Run(() =>
							{
								switch (0)
								{
								default:
								{
									object incidentCleanupLock = IncidentCleanupLock;
									bool lockTaken = (byte)(0) != 0;
									try
									{
										switch (0)
										{
										default:
										{
											Monitor.Enter(incidentCleanupLock, ref lockTaken);
											ActiveIncidents.TryRemove(<>8__1.stem, out var _);
											RecordSafeSaveSystem.PruneIncidents((string)(<>8__1.root));
											break;
										}
										}
										break;
									}
									finally
									{
										if (lockTaken)
										{
											Monitor.Exit(incidentCleanupLock);
										}
									}
								}
								}
							}).GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_040c;
						case 7:
							ExceptionDispatchInfo.Capture(source).Throw();
							goto IL_03f0;
						case 6:
						{
							Exception obj3 = obj2 as Exception;
							if (obj3 == null)
							{
								source = obj3;
								num2 = 3;
							}
							else
							{
								source = obj3;
								num2 = 7;
							}
							continue;
						}
						case 5:
							taskAwaiter.GetResult();
							obj2 = <>7__wrap1;
							if (obj2 != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_03f0;
						case 2:
							taskAwaiter = <>u__2;
							<>u__2 = default;
							num = (<>1__state = -1);
							goto IL_040c;
						case 3:
							throw obj2;
						case 4:
							num = (<>1__state = 2);
							<>u__2 = taskAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter*)((UIntPtr)(&taskAwaiter)), ref this);
							return;
						case 1:
							{
								<>7__wrap1 = null;
								break;
							}
							IL_03f0:
							num2 = 1;
							continue;
							IL_040c:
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
		private struct <SavePvpIncident>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Evt_PVPSaveTrack evt;

			public Scene battleScene;

			private <>c__DisplayClass6_0 <>8__1;

			private MainThreadSynchronizationContext <mainThread>5__2;

			private TaskAwaiter <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					if (num != 0)
					{
						int num2 = 4;
						IncidentMetadata incidentMetadata6 = default;
						IncidentMetadata incidentMetadata8 = default;
						IncidentMetadata incidentMetadata2 = default;
						IncidentMetadata incidentMetadata4 = default;
						IncidentMetadata incidentMetadata13 = default;
						IncidentMetadata incidentMetadata14 = default;
						object configFormat = default;
						BattleRecordSnapshot record = default;
						BattleStateComponent battleStateComponent = default;
						int logicHashVersion = default;
						IncidentMetadata incidentMetadata10 = default;
						IncidentMetadata incidentMetadata11 = default;
						while (true)
						{
							IncidentMetadata incidentMetadata5;
							IncidentMetadata incidentMetadata7;
							string text;
							IncidentMetadata incidentMetadata;
							IncidentMetadata incidentMetadata3;
							int num3;
							switch (num2)
							{
							case 2:
								incidentMetadata5 = incidentMetadata6;
								incidentMetadata7 = incidentMetadata8;
								text = "json";
								goto IL_024d;
							case 1:
								incidentMetadata = incidentMetadata2;
								incidentMetadata3 = incidentMetadata4;
								num3 = 1111752963;
								goto IL_027f;
							case 0:
							{
								IncidentMetadata incidentMetadata12 = incidentMetadata13;
								incidentMetadata14.configFormat = (string)configFormat;
								incidentMetadata12.rdEndFrame = record.frameIndex;
								if (<>8__1.evt.logicHashes != null)
								{
									incidentMetadata4 = incidentMetadata12;
									incidentMetadata2 = incidentMetadata12;
									num2 = 1;
								}
								else
								{
									incidentMetadata4 = incidentMetadata12;
									incidentMetadata2 = incidentMetadata12;
									num2 = 5;
								}
								continue;
							}
							default:
							{
								<>8__1 = new <>c__DisplayClass6_0();
								<>8__1.evt = evt;
								battleStateComponent = ((Entity)(battleScene)).GetComponent<BattleStateComponent>();
								record = <>8__1.evt.record;
								<>8__1.rd = RecordSafeSaveSystem.BuildRecord((BattleStateComponent)(battleStateComponent), (<>8__1.evt.sceneId), (<>8__1.evt.battleId), (<>8__1.evt.seed), (List<int>)(<>8__1.evt.roundFeatures), (new Evt_SaveBattleRecord
								{
									currentFrame = record.frameIndex,
									winGroup = record.winGroup,
									frames = record.frames,
									frameHashes = record.frameHashes,
									productHash = record.hash
								}));
								IncidentMetadata incidentMetadata9 = new IncidentMetadata
								{
									matchId = ((BattleStateComponent)(battleStateComponent)).gameSid.ToString(CultureInfo.InvariantCulture)
								};
								SID sID = ((BattleStateComponent)(battleStateComponent)).MyTeamSid;
								incidentMetadata9.side = ((SID*)((nint)(&sID)))->RoleIndex.ToString(CultureInfo.InvariantCulture);
								incidentMetadata9.appVer = RecordSafeSaveSystem.CurrentAppVer();
								incidentMetadata9.resVer = RecordSafeSaveSystem.CurrentResVer();
								if (!SerializeHelper.UseBinary)
								{
									incidentMetadata8 = incidentMetadata9;
									incidentMetadata6 = incidentMetadata9;
									num2 = 2;
								}
								else
								{
									incidentMetadata8 = incidentMetadata9;
									incidentMetadata6 = incidentMetadata9;
									num2 = 6;
								}
								continue;
							}
							case 6:
								incidentMetadata5 = incidentMetadata6;
								incidentMetadata7 = incidentMetadata8;
								text = "binary";
								goto IL_024d;
							case 5:
								incidentMetadata = incidentMetadata2;
								incidentMetadata3 = incidentMetadata4;
								num3 = 0;
								goto IL_027f;
							case 3:
								break;
								IL_027f:
								logicHashVersion = num3;
								incidentMetadata10 = incidentMetadata3;
								incidentMetadata11 = incidentMetadata;
								num2 = 3;
								continue;
								IL_024d:
								configFormat = text;
								incidentMetadata14 = incidentMetadata7;
								incidentMetadata13 = incidentMetadata5;
								num2 = 0;
								continue;
							}
							break;
						}
						IncidentMetadata incidentMetadata15 = incidentMetadata11;
						incidentMetadata10.logicHashVersion = logicHashVersion;
						incidentMetadata15.logicHashFirstFrame = <>8__1.evt.logicHashFirstFrame;
						incidentMetadata15.logicHashes = <>8__1.evt.logicHashes;
						IncidentMetadata incidentMetadata16 = incidentMetadata15;
						IEnumerator<AssemblyMetadataAttribute> enumerator = typeof(BattleStateComponent).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().GetEnumerator();
						try
						{
							AssemblyMetadataAttribute current = default;
							while (true)
							{
								IL_032a:
								num2 = 3;
								while (true)
								{
									switch (num2)
									{
									case 1:
										if (current.Key == "BattleTraceSymbolsSha256")
										{
											num2 = 2;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										num2 = ((!(current.Key == "BattleTraceMapSha256")) ? 1 : 4);
										continue;
									case 4:
										incidentMetadata16.mapSha256 = current.Value;
										break;
									case 3:
										if (enumerator.MoveNext())
										{
											num2 = 0;
											continue;
										}
										goto end_IL_02ed;
									case 2:
										incidentMetadata16.symbolsSha256 = current.Value;
										break;
									}
									goto IL_032a;
									continue;
									end_IL_02ed:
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
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									enumerator?.Dispose();
								}
								break;
							}
						}
						SHA256 sHA = SHA256.Create();
						try
						{
							switch (0)
							{
							default:
								incidentMetadata16.rdSha256 = BitConverter.ToString(sHA.ComputeHash(<>8__1.rd)).Replace("-", "").ToLowerInvariant();
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								if (num < 0)
								{
									((IDisposable)sHA)?.Dispose();
								}
								break;
							}
						}
						num2 = 1;
						<>c__DisplayClass6_0 obj3 = default;
						<>c__DisplayClass6_0 obj = default;
						object tracePath = default;
						while (true)
						{
							<>c__DisplayClass6_0 obj2;
							object obj4;
							switch (num2)
							{
							case 3:
								Log.Warning((string)(ZString.Concat((string)("PVP 不同步时 BattleTrace 未记录，保留原始录像 "), (string)(<>8__1.stem))));
								goto IL_0513;
							case 0:
								obj2 = obj3;
								obj4 = System.IO.Path.Combine(<>8__1.incidentDir, ZString.Concat((string)(<>8__1.stem), (string)(".bin")));
								goto IL_0761;
							case 6:
								Log.Warning((string)(ZString.Format((string)("PVP 原始录像截至第 {0} 帧，未覆盖服务器报错的第 {1} 帧"), (record.frameIndex), (<>8__1.evt.errorFrameIndex))));
								goto IL_0739;
							default:
							{
								<>8__1.json = JsonUtility.ToJson((incidentMetadata16));
								<>8__1.dir = System.IO.Path.Combine(UnityEngine.Application.persistentDataPath, "BattleSync");
								Guid guid = Guid.NewGuid();
								<>8__1.stem = ZString.Format((string)("pvp_{0}_{1}_{2}_{3:N}"), (string)(incidentMetadata16.matchId), (<>8__1.evt.errorFrameIndex), (string)(incidentMetadata16.side), (guid));
								DateTime dateTime = DateTimeOffset.FromUnixTimeSeconds((long)(((BattleStateComponent)(battleStateComponent)).gameSid >> 32)).UtcDateTime.AddHours(249066162);
								<>8__1.cosStem = ZString.Format((string)("pvp_desync/{0}/{1}/{2}_{3}_{4:N}"), (string)(dateTime.ToString("yyyyMMdd", CultureInfo.InvariantCulture)), (string)(incidentMetadata16.matchId), (string)(incidentMetadata16.side), (<>8__1.evt.errorFrameIndex), (guid));
								<>8__1.incidentDir = System.IO.Path.Combine(<>8__1.dir, <>8__1.stem);
								<>8__1.rdPath = System.IO.Path.Combine(<>8__1.incidentDir, ZString.Concat((string)(<>8__1.stem), (string)(".rd")));
								<>c__DisplayClass6_0 obj5 = <>8__1;
								if (<>8__1.evt.encodeTrace != null)
								{
									obj3 = obj5;
									num2 = 0;
								}
								else
								{
									obj3 = obj5;
									num2 = 5;
								}
								continue;
							}
							case 5:
								obj2 = obj3;
								obj4 = null;
								goto IL_0761;
							case 7:
								if (record.frameIndex < <>8__1.evt.errorFrameIndex)
								{
									num2 = 6;
									continue;
								}
								goto IL_0739;
							case 2:
								break;
							case 4:
								{
									obj.tracePath = (string)tracePath;
									if (<>8__1.tracePath == null)
									{
										num2 = 3;
										continue;
									}
									goto IL_0513;
								}
								IL_0761:
								tracePath = obj4;
								obj = obj2;
								num2 = 4;
								continue;
								IL_0513:
								num2 = 7;
								continue;
								IL_0739:
								num2 = 2;
								continue;
							}
							break;
						}
						<mainThread>5__2 = ET.Singleton<MainThreadSynchronizationContext>.Instance;
						ActiveIncidents.TryAdd(<>8__1.stem, (byte)(0));
					}
					try
					{
						int num2 = ((num == 0) ? 3 : 0);
						TaskAwaiter taskAwaiter = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								num = (<>1__state = 0);
								<>u__1 = taskAwaiter;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter*)((UIntPtr)(&taskAwaiter)), ref this);
								return;
							case 3:
								taskAwaiter = <>u__1;
								<>u__1 = default;
								num = (<>1__state = -1);
								goto IL_080d;
							default:
								taskAwaiter = System.Threading.Tasks.Task.Run(() =>
								{
									int num4 = 2;
									Func<string, byte[]> func = default;
									object obj7 = default;
									while (true)
									{
										object obj8;
										switch (num4)
										{
										case 0:
											obj8 = null;
											goto IL_005b;
										default:
										{
											Func<string, byte[]> encodeTrace = <>8__1.evt.encodeTrace;
											if (encodeTrace == null)
											{
												func = encodeTrace;
												num4 = 0;
											}
											else
											{
												func = encodeTrace;
												num4 = 1;
											}
											break;
										}
										case 1:
											obj8 = func(<>8__1.json);
											goto IL_005b;
										case 3:
											{
												byte[] array = (byte[])obj7;
												RecordSafeSaveSystem.WriteIncidentFiles((string)(<>8__1.incidentDir), (string)(<>8__1.rdPath), (<>8__1.rd), (string)(<>8__1.tracePath), (array));
												return;
											}
											IL_005b:
											obj7 = obj8;
											num4 = 3;
											break;
										}
									}
								}).GetAwaiter();
								if (!taskAwaiter.IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_080d;
							case 2:
								{
									taskAwaiter.GetResult();
									((MainThreadSynchronizationContext)(<mainThread>5__2)).Post((System.Action)((System.Action)(() =>
									{
										((ETTask)(RecordSafeSaveSystem.CompleteIncident((string)(<>8__1.dir), (string)(<>8__1.stem), (string)(<>8__1.rdPath), (string)(<>8__1.tracePath), (string)(<>8__1.cosStem)))).Coroutine();
									})));
									break;
								}
								IL_080d:
								num2 = 2;
								continue;
							}
							break;
						}
					}
					catch
					{
						switch (0)
						{
						default:
						{
							ActiveIncidents.TryRemove(<>8__1.stem, out var _);
							throw;
						}
						}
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
					<mainThread>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				<mainThread>5__2 = null;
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

		private const int IncidentCount = 10;

		private const string ExpiredIncidentSuffix = ".expired";

		private static readonly Regex IncidentName = new Regex("\\Apvp_[0-9]+_[0-9]+_-?[0-9]+_[0-9a-fA-F]{32}\\z");

		private static readonly ConcurrentDictionary<string, byte> ActiveIncidents = new ConcurrentDictionary<string, byte>();

		private static readonly object IncidentCleanupLock = new object();

		[AsyncStateMachine(typeof(<SavePvpIncident>d__6))]
		public unsafe static ETTask SavePvpIncident(Scene battleScene, Evt_PVPSaveTrack evt)
		{
			<SavePvpIncident>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.battleScene = battleScene;
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(RecordSafeSaveSystem.<SavePvpIncident>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CompleteIncident>d__7))]
		private unsafe static ETTask CompleteIncident(string root, string stem, string rdPath, string tracePath, string cosStem)
		{
			<CompleteIncident>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.root = root;
			obj.stem = stem;
			obj.rdPath = rdPath;
			obj.tracePath = tracePath;
			obj.cosStem = cosStem;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(RecordSafeSaveSystem.<CompleteIncident>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void PruneIncidents(string root)
		{
			Exception ex = default;
			try
			{
				int num = 6;
				DirectoryInfo[] directories = default;
				DirectoryInfo[] array = default;
				int num2 = default;
				DirectoryInfo[] array2 = default;
				Func<DirectoryInfo, bool> func4 = default;
				Func<DirectoryInfo, DateTime> func2 = default;
				IEnumerable<DirectoryInfo> enumerable = default;
				DirectoryInfo directoryInfo = default;
				string text = default;
				IOrderedEnumerable<DirectoryInfo> orderedEnumerable = default;
				Func<DirectoryInfo, string> func = default;
				while (true)
				{
					IEnumerable<DirectoryInfo> enumerable2;
					Func<DirectoryInfo, DateTime> func5;
					DirectoryInfo[] array3;
					Func<DirectoryInfo, bool> func6;
					IOrderedEnumerable<DirectoryInfo> orderedEnumerable2;
					Func<DirectoryInfo, string> func3;
					switch (num)
					{
					default:
						directories = new DirectoryInfo(root).GetDirectories("pvp_*");
						array = directories;
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_01fa;
					case 8:
						enumerable2 = ((IEnumerable<DirectoryInfo>)(array2)).Where((Func<DirectoryInfo, bool>)(func4));
						func5 = <>c.<>9__8_1;
						if (func5 == null)
						{
							func2 = func5;
							enumerable = enumerable2;
							num = 12;
							break;
						}
						goto IL_0276;
					case 11:
						RecordSafeSaveSystem.DeleteIncident((DirectoryInfo)(directoryInfo), (string)(text));
						goto IL_0048;
					case 4:
						if (((uint)directoryInfo.Attributes & (uint)(1024)) == 0)
						{
							num = 2;
							break;
						}
						goto IL_0048;
					case 13:
						array3 = directories;
						func6 = <>c.<>9__8_0;
						if (func6 == null)
						{
							func4 = func6;
							array2 = array3;
							num = 10;
							break;
						}
						goto IL_0256;
					case 2:
						text = directoryInfo.Name.Substring(ExprUtility.Multiply((-1691519837), (0)), directoryInfo.Name.Length - ".expired".Length);
						if (((Regex)(IncidentName)).IsMatch((string)(text)))
						{
							num = 11;
							break;
						}
						goto IL_0048;
					case 5:
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_01fa;
					case 10:
						array3 = array2;
						func6 = (<>c.<>9__8_0 = (DirectoryInfo dir) =>
						{
														goto __obf_state_106_default;
							__obf_state_106_default:
								if (((Regex)(IncidentName)).IsMatch((string)(dir.Name)))
								{
									goto __obf_state_106_1;
								}
								goto IL_004f;
							__obf_state_106_1:
								if (((uint)dir.Attributes & (uint)ExprUtility.Xor((-188772189), (-188771165))) == 0)
								{
									goto __obf_state_106_3;
								}
								goto IL_004f;
							__obf_state_106_3:
								return (ActiveIncidents.ContainsKey(dir.Name) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
							__obf_state_106_0:
								{
									return (byte)(0) != 0;
								}
							IL_004f:
								goto __obf_state_106_0;


						});
						goto IL_0256;
					case 12:
						enumerable2 = enumerable;
						func5 = (<>c.<>9__8_1 = (DirectoryInfo dir) => dir.LastWriteTimeUtc);
						goto IL_0276;
					case 7:
						orderedEnumerable2 = orderedEnumerable;
						func3 = (<>c.<>9__8_2 = (DirectoryInfo dir) => dir.Name);
						goto IL_0296;
					case 0:
						orderedEnumerable2 = ((IEnumerable<DirectoryInfo>)(enumerable)).OrderByDescending((Func<DirectoryInfo, DateTime>)(func2));
						func3 = <>c.<>9__8_2;
						if (func3 == null)
						{
							func = func3;
							orderedEnumerable = orderedEnumerable2;
							num = 7;
							break;
						}
						goto IL_0296;
					case 3:
						directoryInfo = array[num2];
						if (directoryInfo.Name.EndsWith(".expired", (StringComparison)(4)))
						{
							num = 4;
							break;
						}
						goto IL_0048;
					case 9:
						num = ((num2 >= array.Length) ? 13 : 3);
						break;
					case 1:
						{
							using IEnumerator<DirectoryInfo> enumerator = ((IEnumerable<DirectoryInfo>)(((IOrderedEnumerable<DirectoryInfo>)(orderedEnumerable)).ThenBy((Func<DirectoryInfo, string>)(func), (IComparer<string>)(StringComparer.Ordinal)))).Skip((10)).GetEnumerator();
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
								DirectoryInfo current = enumerator.Current;
								RecordSafeSaveSystem.DeleteIncident((DirectoryInfo)(current), (string)(current.Name));
							}
						}
						IL_0048:
						num = 5;
						break;
						IL_0296:
						func = func3;
						orderedEnumerable = orderedEnumerable2;
						num = 1;
						break;
						IL_01fa:
						num = 9;
						break;
						IL_0276:
						func2 = func5;
						enumerable = enumerable2;
						num = 0;
						break;
						IL_0256:
						func4 = func6;
						array2 = array3;
						num = 8;
						break;
					}
				}
			}
			catch (object obj) when (((Func<bool>)delegate
			{
				// Could not convert BlockContainer to single expression
				object obj2 = obj;
				int num = 4;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out int num4);
				int num5 = default;
				Exception ex2 = default;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out int num3);
				int result = default;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out Exception obj3);
				while (true)
				{
					switch (num)
					{
					case 5:
						num4 = (((uint)num5 > (uint)(0)) ? 1 : 0);
						goto IL_0411;
					case 2:
						ex = ex2;
						num = ((!(ex is IOException)) ? 0 : 6);
						continue;
					case 6:
						num3 = 1;
						goto IL_0403;
					case 1:
						num4 = 0;
						goto IL_0411;
					case 0:
						num3 = ((ex is UnauthorizedAccessException) ? 1 : 0);
						goto IL_0403;
					case 3:
						{
							return (byte)result != 0;
						}
						IL_0411:
						result = num4;
						num = 3;
						continue;
						IL_0403:
						num5 = num3;
						num = 5;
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
						num = 2;
					}
				}
			}).Invoke())
			{
				object obj4 = obj;
				switch (0)
				{
				}
				Log.Warning((string)(ZString.Concat((string)("清理旧不同步现场失败 "), (string)(ex.Message))));
			}
		}

		private static void DeleteIncident(DirectoryInfo dir, string stem)
		{
			switch (0)
			{
			}
			Exception ex = default;
			try
			{
				int num = 3;
				FileSystemInfo[] array = default;
				FileSystemInfo[] fileSystemInfos = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 6:
						dir.MoveTo(ZString.Concat((string)(dir.FullName), (string)(".expired")));
						goto IL_00a7;
					case 0:
						array = fileSystemInfos;
						num2 = 0;
						goto IL_0138;
					case 1:
						num = ((num2 >= array.Length) ? 4 : 5);
						continue;
					case 5:
					{
						FileSystemInfo fileSystemInfo = array[num2];
						File.Delete(System.IO.Path.Combine(dir.FullName, fileSystemInfo.Name));
						num2 += 1;
						goto IL_0138;
					}
					case 2:
						if (dir.Name == stem)
						{
							num = 6;
							continue;
						}
						goto IL_00a7;
					case 4:
						{
							dir.Delete();
							return;
						}
						IL_00a7:
						num = 0;
						continue;
						IL_0138:
						num = 1;
						continue;
					}
					fileSystemInfos = dir.GetFileSystemInfos();
					if (((IEnumerable<FileSystemInfo>)(fileSystemInfos)).Any((Func<FileSystemInfo, bool>)((Func<FileSystemInfo, bool>)((FileSystemInfo entry) =>
					{
												goto __obf_state_107_default;
						__obf_state_107_5:
							return entry.Extension != ".log";
						__obf_state_107_4:
							return (byte)(0) != 0;
						__obf_state_107_1:
							if (string.Equals(System.IO.Path.GetFileNameWithoutExtension(entry.Name), stem, (StringComparison)(4)))
							{
								goto __obf_state_107_2;
							}
							goto IL_004e;
						__obf_state_107_2:
							if (entry.Extension != ".rd")
							{
								goto __obf_state_107_0;
							}
							goto IL_0056;
						__obf_state_107_default:
							if (entry is FileInfo)
							{
								goto __obf_state_107_1;
							}
							goto IL_004e;
						__obf_state_107_0:
							if (entry.Extension != ".bin")
							{
								goto __obf_state_107_5;
							}
							goto IL_0056;
						__obf_state_107_6:
							{
								return (byte)(1) != 0;
							}
						IL_004e:
							goto __obf_state_107_6;
						IL_0056:
							goto __obf_state_107_4;


					}))))
					{
						return;
					}
					num = 2;
				}
			}
			catch (object obj) when (((Func<bool>)delegate
			{
				// Could not convert BlockContainer to single expression
				object obj2 = obj;
				int num = 4;
				Exception ex2 = default;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out int num4);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out int num3);
				int num5 = default;
				int result = default;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out Exception obj3);
				while (true)
				{
					switch (num)
					{
					case 2:
						ex = ex2;
						num = ((!(ex is IOException)) ? 0 : 5);
						continue;
					case 1:
						num4 = 0;
						goto IL_021f;
					case 0:
						num3 = ((ex is UnauthorizedAccessException) ? 1 : 0);
						goto IL_0211;
					case 6:
						num4 = (((uint)num5 > (uint)(0)) ? 1 : 0);
						goto IL_021f;
					case 5:
						num3 = 1;
						goto IL_0211;
					case 3:
						{
							return (byte)result != 0;
						}
						IL_0211:
						num5 = num3;
						num = 6;
						continue;
						IL_021f:
						result = num4;
						num = 3;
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
						num = 2;
					}
				}
			}).Invoke())
			{
				object obj4 = obj;
				switch (0)
				{
				}
				Log.Warning((string)(ZString.Concat((string)("清理旧不同步现场失败 "), (string)(ex.Message))));
			}
		}

		private static void WriteIncidentFiles(string incidentDir, string rdPath, byte[] rd, string tracePath, byte[] trace)
		{
			switch (0)
			{
			default:
			{
				string text = ZString.Concat((string)(incidentDir), (string)(".pending"));
				Directory.CreateDirectory(text);
				try
				{
										goto __obf_state_108_default;
					__obf_state_108_default:
						File.WriteAllBytes(System.IO.Path.Combine(text, System.IO.Path.GetFileName(rdPath)), rd);
						if (tracePath != null)
						{
							goto __obf_state_108_2;
						}
						goto IL_0088;
					__obf_state_108_2:
						File.WriteAllBytes(System.IO.Path.Combine(text, System.IO.Path.GetFileName(tracePath)), trace);
						goto IL_0088;
					__obf_state_108_1:
						{
							Directory.Move(text, incidentDir);
							return;
						}
					IL_0088:
						goto __obf_state_108_1;


				}
				finally
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						default:
							if (Directory.Exists(text))
							{
								goto IL_00c1;
							}
							break;
						case 1:
							Directory.Delete(text, (byte)(1) != 0);
							break;
						}
						break;
						IL_00c1:
						num = 1;
					}
				}
			}
			}
		}

		public static void TrySave(Scene clientScene, Evt_SaveBattleRecord evt)
		{
			int num = 5;
			Scene scene3 = default;
			Scene scene2 = default;
			<>c__DisplayClass11_0 obj = default;
			byte[] array = default;
			BattleStateComponent battleStateComponent = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			List<int> list = default;
			Scene scene5 = default;
			object obj3 = default;
			int num2 = default;
			string text = default;
			while (true)
			{
				Scene scene4;
				object obj2;
				switch (num)
				{
				case 9:
					scene4 = scene3;
					obj2 = ((Entity)(scene2)).GetComponent<BattleStateComponent>();
					goto IL_02ea;
				case 6:
					System.Threading.Tasks.Task.Run((System.Action)obj.<TrySave>b__0);
					goto IL_02b2;
				case 11:
					Directory.CreateDirectory(obj.rootPath);
					goto IL_01ca;
				case 2:
					array = RecordSafeSaveSystem.BuildRecord((BattleStateComponent)(battleStateComponent), (((BattleWorldSnapshot)(battleWorldSnapshot)).SceneId), (((BattleWorldSnapshot)(battleWorldSnapshot)).BattleId), (((BattleWorldSnapshot)(battleWorldSnapshot)).Seed), (List<int>)(list), (evt));
					string.IsNullOrEmpty(evt.fix);
					obj.rootPath = ((LocalStorageComponent)(((Entity)(clientScene)).LocalStorageComp())).FormatDungeonRecordRoot();
					if (!Directory.Exists(obj.rootPath))
					{
						num = 11;
						break;
					}
					goto IL_01ca;
				case 7:
				{
					Scene scene6 = scene5;
					battleStateComponent = (BattleStateComponent)obj3;
					TraceRt.ViewEnter((372210983));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene6));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleStateComponent != null && battleWorldSnapshot != null)
					{
						num = 3;
						break;
					}
					return;
				}
				case 13:
					list.Add(((BattleWorldSnapshot)(battleWorldSnapshot)).SceneRoundFeature((num2)));
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_02be;
				case 12:
					if (!evt.nameWithoutTime)
					{
						num = 6;
						break;
					}
					goto IL_02b2;
				case 1:
					scene4 = scene3;
					obj2 = null;
					goto IL_02ea;
				case 3:
					list = new List<int>(((BattleWorldSnapshot)(battleWorldSnapshot)).FeatureCount);
					num2 = 0;
					goto IL_02be;
				case 8:
					RecordSafeSaveSystem.SaveFeedbackRecord((string)(obj.rootPath), (string)(text), (array));
					goto IL_00bf;
				case 4:
					text = ((LocalStorageComponent)(((Entity)(clientScene)).LocalStorageComp())).FormatDungeonRecordPath((((BattleStateComponent)(battleStateComponent)).DungeonType), (((BattleWorldSnapshot)(battleWorldSnapshot)).BattleId), ((((evt.nameWithoutTime ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					RecordSafeSaveSystem.WriteAtomically((string)(text), (array));
					if (evt.keepForFeedback)
					{
						num = 8;
						break;
					}
					goto IL_00bf;
				case 0:
					num = ((num2 >= ((BattleWorldSnapshot)(battleWorldSnapshot)).FeatureCount) ? 2 : 13);
					break;
				default:
				{
					obj = new <>c__DisplayClass11_0();
					Scene scene = ((Scene)(clientScene)).CurrentScene();
					if (scene == null)
					{
						scene2 = scene;
						scene3 = scene;
						num = 1;
					}
					else
					{
						scene2 = scene;
						scene3 = scene;
						num = 9;
					}
					break;
				}
				case 10:
					{
						Log.Info((string)(ZString.Format((string)("SaveBattleRecord, path:{0}"), (string)(text))));
						return;
					}
					IL_02ea:
					obj3 = obj2;
					scene5 = scene4;
					num = 7;
					break;
					IL_01ca:
					num = 4;
					break;
					IL_00bf:
					num = 12;
					break;
					IL_02be:
					num = 0;
					break;
					IL_02b2:
					num = 10;
					break;
				}
			}
		}

		private static void SaveFeedbackRecord(string rootPath, string path, byte[] data)
		{
			try
			{
				switch (0)
				{
				}
				string text = FeedbackDiagnostics.GetRecordHistoryPath((string)(rootPath));
				Directory.CreateDirectory(text);
				string path2 = ZString.Format((string)("{0}_{1:N}.rd"), (string)(System.IO.Path.GetFileNameWithoutExtension(path)), (Guid.NewGuid()));
				RecordSafeSaveSystem.WriteAtomically((string)(System.IO.Path.Combine(text, path2)), (data));
				FeedbackDiagnostics.PruneRecordHistory((string)(text));
			}
			catch (IOException ex)
			{
				switch (0)
				{
				}
				IOException ex2 = ex;
				Log.Warning((string)(ZString.Concat((string)("保存反馈录像失败 "), (string)(ex2.Message))));
			}
			catch (UnauthorizedAccessException ex3)
			{
				switch (0)
				{
				}
				UnauthorizedAccessException ex4 = ex3;
				Log.Warning((string)(ZString.Concat((string)("保存反馈录像失败 "), (string)(ex4.Message))));
			}
		}

		public static bool MatchesCurrentConfig(VGame.Battle.Model.DungeonRecord record)
		{
						goto __obf_state_109_default;
			__obf_state_109_1:
				if (VersionUtil.CompareBattleVersion(((int)record.res_ver), ((int)RecordSafeSaveSystem.CurrentResVer())))
				{
					goto __obf_state_109_2;
				}
				goto IL_003c;
			__obf_state_109_2:
				return record.patchHash.AsSpan().SequenceEqual(CfgManager.BattlePatchHash);
			__obf_state_109_default:
				if (VersionUtil.CompareBattleVersion(((int)record.app_ver), ((int)RecordSafeSaveSystem.CurrentAppVer())))
				{
					goto __obf_state_109_1;
				}
				goto IL_003c;
			__obf_state_109_0:
				{
					return (byte)(0) != 0;
				}
			IL_003c:
				goto __obf_state_109_0;


		}

		private static uint CurrentAppVer()
		{
			return (uint)LoginHelper.GetClientAppVersion();
		}

		private static uint CurrentResVer()
		{
			return (uint)LoginHelper.GetClientResVersion();
		}

		private static byte[] BuildRecord(BattleStateComponent battleStateComp, int sceneId, int battleId, int seed, List<int> roundFeatures, Evt_SaveBattleRecord evt)
		{
			switch (0)
			{
			default:
			{
				List<SyncFrame> frames = evt.frames;
				int winGroup = evt.winGroup;
				VGame.Battle.Model.DungeonRecord dungeonRecord = new VGame.Battle.Model.DungeonRecord();
				dungeonRecord.app_ver = RecordSafeSaveSystem.CurrentAppVer();
				dungeonRecord.res_ver = RecordSafeSaveSystem.CurrentResVer();
				dungeonRecord.patchHash = CfgManager.BattlePatchHash;
				dungeonRecord.fightType = ((BattleStateComponent)(battleStateComp)).FightType;
				dungeonRecord.sceneId = sceneId;
				dungeonRecord.seed = seed;
				dungeonRecord.teamDatas = new List<(int, bool, byte[], byte[])>();
				List<(int, bool, TeamSaveData, VGame.Battle.Model.TeamExtraBuildData)>.Enumerator enumerator = ((BattleStateComponent)(battleStateComp)).TeamDatas.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0151:
						int num = 1;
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
								goto end_IL_00a7;
							}
							(int, bool, TeamSaveData, VGame.Battle.Model.TeamExtraBuildData) current = enumerator.Current;
							byte[] item = MemoryPackSerializeHelper.SerializeToBytes((System.Type)(typeof(TeamSaveData)), (current.Item3), (((byte)(1))) != 0);
							byte[] item2 = MemoryPackSerializeHelper.SerializeToBytes((System.Type)(typeof(VGame.Battle.Model.TeamExtraBuildData)), (current.Item4), (((byte)(1))) != 0);
							dungeonRecord.teamDatas.Add((current.Item1, current.Item2, item, item2));
							goto IL_0151;
							continue;
							end_IL_00a7:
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
					dungeonRecord.hash_code = evt.productHash;
					dungeonRecord.currentFrame = evt.currentFrame;
					List<SyncFrame>.Enumerator enumerator2 = frames.GetEnumerator();
					int num;
					try
					{
						while (true)
						{
							IL_0219:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (enumerator2.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_01d2;
								}
								SyncFrame current2 = enumerator2.Current;
								dungeonRecord.framelst.Add(BattleRecordedInputFrame.ToRecord((SyncFrame)(current2)));
								goto IL_0219;
								continue;
								end_IL_01d2:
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
					num = 0;
					VGame.Battle.Model.DungeonRecord dungeonRecord2 = default;
					List<DungeonFrameHash> frameHashes = default;
					while (true)
					{
						VGame.Battle.Model.DungeonRecord dungeonRecord3;
						List<DungeonFrameHash> list;
						switch (num)
						{
						case 2:
							dungeonRecord3 = dungeonRecord2;
							list = new List<DungeonFrameHash>();
							goto IL_02e4;
						default:
							dungeonRecord.roundFeature = roundFeatures;
							dungeonRecord.battleID = battleId;
							dungeonRecord.enemyLineupRuleId = ((BattleSetupData)(((BattleStateComponent)(battleStateComp)).Setup)).EnemyLineupRuleId;
							dungeonRecord.tacticRoleIds = ((BattleSetupData)(((BattleStateComponent)(battleStateComp)).Setup)).OpeningTacticRoleIds;
							dungeonRecord3 = dungeonRecord;
							list = evt.frameHashes;
							if (list == null)
							{
								frameHashes = list;
								dungeonRecord2 = dungeonRecord3;
								num = 2;
								break;
							}
							goto IL_02e4;
						case 1:
							{
								dungeonRecord2.frameHashes = frameHashes;
								dungeonRecord.winGroup = winGroup;
								return MemoryPackSerializeHelper.SerializeToBytes((VGame.Battle.Model.DungeonRecord)(dungeonRecord), (((byte)(1))) != 0);
							}
							IL_02e4:
							frameHashes = list;
							dungeonRecord2 = dungeonRecord3;
							num = 1;
							break;
						}
					}
				}
				}
			}
			}
		}

		private static void WriteAtomically(string path, byte[] data)
		{
			switch (0)
			{
			default:
			{
				string text = ZString.Concat((string)(path), (string)(".tmp"));
				using (FileStream fileStream = new FileStream(text, (FileMode)2, (FileAccess)2, (FileShare)ExprUtility.Multiply((-1691519837), (0))))
				{
					switch (0)
					{
					default:
						fileStream.Write(data, 0, data.Length);
						fileStream.Flush();
						break;
					}
				}
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						File.Replace(text, path, null);
						return;
					default:
						num = (File.Exists(path) ? 2 : 0);
						break;
					case 0:
						File.Move(text, path);
						return;
					}
				}
			}
			}
		}
	}
}
