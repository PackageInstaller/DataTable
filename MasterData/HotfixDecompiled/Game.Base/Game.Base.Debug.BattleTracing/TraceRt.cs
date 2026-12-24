namespace Game.Base.Debug.BattleTracing
{
	public static class TraceRt
	{
		private struct FrameStats
		{
			public int Entries;

			public int Args;

			public int Writes;

			public uint Hash;
		}

		public sealed class IncidentWindow
		{
			private readonly byte[] data;

			private readonly int length;

			private readonly int errorFrame;

			private readonly int first;

			private readonly object tailGate = new object();

			private bool waiting;

			private byte[] tail;

			internal IncidentWindow(byte[] data, int length, int errorFrame, int first, bool waiting)
			{
				this.data = data;
				this.length = length;
				this.errorFrame = errorFrame;
				this.first = first;
				this.waiting = waiting;
			}

			internal void Finish(byte[] lastFrame)
			{
				switch (0)
				{
				}
				object obj = tailGate;
				bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				try
				{
					switch (0)
					{
					}
					System.Threading.Monitor.Enter(obj, ref lockTaken);
					tail = lastFrame;
					waiting = (byte)(0) != 0;
					System.Threading.Monitor.PulseAll(tailGate);
				}
				finally
				{
					if (lockTaken)
					{
						System.Threading.Monitor.Exit(obj);
					}
				}
			}

			public byte[] Encode(string metadataJson)
			{
				switch (0)
				{
				default:
				{
					object obj = tailGate;
					bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					byte[] array;
					try
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!TraceRt.IsWriterThread)
								{
									num = 0;
									continue;
								}
								goto IL_0067;
							case 0:
								System.Threading.Monitor.Wait(tailGate, 2000);
								goto IL_0067;
							default:
								System.Threading.Monitor.Enter(obj, ref lockTaken);
								if (waiting)
								{
									num = 1;
									continue;
								}
								goto IL_0067;
							case 2:
								{
									array = tail;
									break;
								}
								IL_0067:
								num = 2;
								continue;
							}
							break;
						}
					}
					finally
					{
						if (lockTaken)
						{
							System.Threading.Monitor.Exit(obj);
						}
					}
					using MemoryStream memoryStream = new MemoryStream();
					switch (0)
					{
					default:
					{
						using (BinaryWriter binaryWriter = TraceRt.OpenTrace((Stream)(memoryStream), (string)(metadataJson), (errorFrame), (first)))
						{
							int num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									binaryWriter.Write(array);
									goto IL_0165;
								default:
									binaryWriter.Write(data, 0, length);
									if (array != null)
									{
										num = 0;
										continue;
									}
									goto IL_0165;
								case 2:
									{
										binaryWriter.Write(ExprUtility.Multiply((-1691519837), (0)));
										break;
									}
									IL_0165:
									num = 2;
									continue;
								}
								break;
							}
						}
						return 0 switch
						{
							_ => memoryStream.ToArray(), 
						};
					}
					}
				}
				}
			}
		}

		[AttributeUsage(AttributeTargets.Method)]
		public sealed class PreserveAttribute : Attribute
		{
		}

		private delegate int PayloadReader<T>(ref T value);

		private static class SentEvent<T>
		{
			internal static readonly string Name = TraceRt.PresentationTypeName((Type)(typeof(T)));

			internal static readonly PayloadReader<T> Read = Bind();

			internal static readonly int TypeHash = TraceRt.TextFingerprint((string)(Name));

			[ThreadStatic]
			internal static string Catalog;

			[ThreadStatic]
			internal static int EventId;

			[ThreadStatic]
			internal static int DispatchId;

			[ThreadStatic]
			internal static int UnknownId;

			private static PayloadReader<T> Bind()
			{
				Type type = typeof(T).Assembly.GetType("__BattleTracePayloads");
				object obj;
				if ((object)type == null)
				{
					obj = null;
				}
				else
				{
					Type[] array = new Type[1];
					array[0] = typeof(T).MakeByRefType();
					obj = type.GetMethod("Read", array);
				}
				MethodInfo methodInfo = (MethodInfo)obj;
				if (!(methodInfo == null))
				{
					return (PayloadReader<T>)methodInfo.CreateDelegate(typeof(PayloadReader<T>));
				}
				return null;
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<KeyValuePair<long, int>, (int, int, int Value)> <>9__75_0;

			public static Func<KeyValuePair<long, int[]>, (string, int, int, int, int)> <>9__78_0;

			internal (int, int, int Value) <ExternalWrites>b__75_0(KeyValuePair<long, int> kv)
			{
				return ((int)(kv.Key & (uint)-1), (int)ExprUtility.ShiftRight((kv.Key), (32)), Value: kv.Value);
			}

			internal (string, int, int, int, int) <ViewHits>b__78_0(KeyValuePair<long, int[]> kv)
			{
				return (viewKinds[(int)ExprUtility.ShiftRight((kv.Key), (ExprUtility.Multiply((1449687789), (-2044524574))))], (int)ExprUtility.And((kv.Key >> (29)), (536870911)), (int)(kv.Key & (536870911)), kv.Value[0], kv.Value[1]);
			}

			internal bool <.cctor>b__152_0(AssemblyMetadataAttribute attribute)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 4:
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 3:
						return attribute.Value == "source";
					case 1:
						num = ((!(attribute.Value == "inject")) ? 3 : 4);
						break;
					default:
						num = ((attribute.Key == "BattleTrace") ? 1 : 2);
						break;
					case 2:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				}
			}
		}

		public static bool On;

		private static readonly int ringBits = Math.Max(8, Math.Min(ExprUtility.Xor((-1461353317), (-1461353341)), TraceRt.ParseInt((string)("TRACE_RING_BITS"), (21))));

		private static int[] ring;

		private static readonly int ringMask = ExprUtility.Subtract((ExprUtility.ShiftLeft((1), (ExprUtility.And((ringBits), (31))))), (1));

		private static long pos;

		private static uint hash;

		private const int FrameSlots = 4096;

		private static int[] slotFrame;

		private static long[] slotStart;

		private static int slotCount;

		private static int frame;

		private static long frameStart;

		private static int fEntries;

		private static int fArgs;

		private static int fWrites;

		private static string outDir = Environment.GetEnvironmentVariable("TRACE_OUT");

		private static bool toFile = Environment.GetEnvironmentVariable("TRACE_FILE") == "1";

		public static Func<string> NextOutDir;

		public static Func<string, string> FullTraceMetadata;

		private static readonly bool hot = Environment.GetEnvironmentVariable("TRACE_HOT") == "1";

		private static readonly Dictionary<int, int> hotEntry = new Dictionary<int, int>();

		private static readonly Dictionary<int, int> hotSite = new Dictionary<int, int>();

		private static BinaryWriter file;

		private static readonly Dictionary<long, int> externalWrites = new Dictionary<long, int>();

		[ThreadStatic]
		private static int[] externalStack;

		[ThreadStatic]
		private static int externalSession;

		[ThreadStatic]
		private static int externalDepth;

		[ThreadStatic]
		private static int externalFrom;

		public static Action Ended;

		private static readonly int faultSite = TraceRt.ParseInt((string)("TRACE_FAULT_SITE"), (-1));

		private static readonly int faultNth = TraceRt.ParseInt((string)("TRACE_FAULT_NTH"), (1));

		private static int faultCount;

		private static readonly int faultFrom = TraceRt.ParseInt((string)("TRACE_FAULT_FROM"), (ExprUtility.Multiply((-1691519837), (0))));

		private static readonly bool faultHide = Environment.GetEnvironmentVariable("TRACE_FAULT_HIDE") == "1";

		private static int faultFrame = -1;

		private static bool begun;

		private static volatile int beginThreadId;

		private static volatile BattleLogicScopeContext battleContext;

		private static readonly int[] viewStack = new int[64];

		private static int viewDepth;

		private static int logicView;

		private static readonly Dictionary<long, int[]> viewHits = new Dictionary<long, int[]>();

		private static readonly string[] viewKinds;

		private const int VE = 0;

		private const int VW = 1;

		private const int VR = 2;

		private const int VD = 3;

		private const int VDOff = 4;

		private const int IncidentFrames = 200;

		private const int WriterBlock = 256;

		private const int EvidenceCapacity = 131072;

		private const int EvidenceWidth = 6;

		private static readonly object incidentGate;

		private static long[] incidentSlotEnd;

		private static long[] slotEvidenceStart;

		private static long[] slotEvidenceEnd;

		private static int[] evidenceRing;

		private static FrameStats[] slotStats;

		private static MemoryStream rawPrefix;

		private static MemoryStream evidencePrefix;

		private static byte[] copyBuffer;

		private static long evidencePos;

		private static long writerLimit;

		private static volatile int incidentSession;

		private static readonly int requestedIncidentFrame;

		private static bool wroteRequestedIncident;

		private static IncidentWindow pendingIncident;

		[ThreadStatic]
		private static string sendCatalog;

		[ThreadStatic]
		private static Dictionary<string, int> sendIds;

		[ThreadStatic]
		private static string presentationCatalog;

		[ThreadStatic]
		private static Dictionary<string, int> presentationIds;

		[ThreadStatic]
		private static int unknownPresentationId;

		[ThreadStatic]
		private static (Type Buffer, int Id, int Fingerprint)[] presentationSlots;

		internal static bool IsInstrumented { get; } = ((IEnumerable<AssemblyMetadataAttribute>)(typeof(TraceRt).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>())).Any((Func<AssemblyMetadataAttribute, bool>)((Func<AssemblyMetadataAttribute, bool>)((AssemblyMetadataAttribute attribute) =>
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return attribute.Value == "source";
				case 1:
					num = ((!(attribute.Value == "inject")) ? 3 : 4);
					break;
				default:
					num = ((attribute.Key == "BattleTrace") ? 1 : 2);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		})));

		private static bool IsWriterThread
		{
			get
			{
				int num = 0;
				BattleLogicScopeContext battleLogicScopeContext = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return TraceRt.IsBeginThread;
					case 1:
						return ((BattleLogicScopeContext)(battleLogicScopeContext)).IsOnRunningLogicThread;
					}
					BattleLogicScopeContext battleLogicScopeContext2 = battleContext;
					if (battleLogicScopeContext2 == null)
					{
						battleLogicScopeContext = battleLogicScopeContext2;
						num = 2;
					}
					else
					{
						battleLogicScopeContext = battleLogicScopeContext2;
						num = 1;
					}
				}
			}
		}

		private static bool IsBeginThread => beginThreadId == Environment.CurrentManagedThreadId;

		private static int ParseInt(string name, int def)
		{
			switch (0)
			{
			default:
			{
				if (!int.TryParse(Environment.GetEnvironmentVariable(name), out var result))
				{
					return def;
				}
				return result;
			}
			}
		}

		public static void PrewarmIfInstrumented()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!TraceRt.IsInstrumented)
					{
						return;
					}
					break;
				case 0:
				{
					object obj = incidentGate;
					bool lockTaken = (byte)(0) != 0;
					try
					{
						switch (0)
						{
						}
						System.Threading.Monitor.Enter(obj, ref lockTaken);
						TraceRt.PrepareBuffers();
						return;
					}
					finally
					{
						if (lockTaken)
						{
							System.Threading.Monitor.Exit(obj);
						}
					}
				}
				}
				num = 0;
			}
		}

		private static void PrepareBuffers()
		{
			int num;
			if (ring == null)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_013a;
			IL_0103:
			if (evidenceRing == null)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0165;
			IL_000b:
			switch (num)
			{
			case 4:
				break;
			default:
				goto IL_004b;
			case 2:
				goto IL_00b0;
			case 5:
				goto IL_00d5;
			case 0:
				goto IL_00f2;
			case 1:
				copyBuffer = new byte[ExprUtility.Xor((2139387043), (2139452579))];
				return;
			case 6:
				goto IL_0171;
			case 8:
				goto IL_018e;
			case 3:
				goto IL_01ae;
			}
			slotFrame = new int[4096];
			goto IL_0182;
			IL_00f2:
			evidenceRing = new int[786432];
			goto IL_0165;
			IL_0165:
			if (slotStats == null)
			{
				num = 8;
				goto IL_000b;
			}
			goto IL_00e6;
			IL_00b0:
			slotEvidenceEnd = new long[4096];
			goto IL_0103;
			IL_01ae:
			incidentSlotEnd = new long[4096];
			goto IL_0080;
			IL_00e6:
			if (copyBuffer == null)
			{
				num = 1;
				goto IL_000b;
			}
			return;
			IL_00d5:
			slotEvidenceStart = new long[4096];
			goto IL_015c;
			IL_0171:
			slotStart = new long[4096];
			goto IL_01a2;
			IL_018e:
			slotStats = new FrameStats[4096];
			goto IL_00e6;
			IL_004b:
			ring = new int[ExprUtility.Xor((-2097817526), (-2097817525)) << (ringBits & (31))];
			goto IL_013a;
			IL_013a:
			if (slotFrame == null)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0182;
			IL_0182:
			if (slotStart == null)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_01a2;
			IL_01a2:
			if (incidentSlotEnd == null)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0080;
			IL_0080:
			if (slotEvidenceStart == null)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_015c;
			IL_015c:
			if (slotEvidenceEnd == null)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0103;
		}

		public static void Begin()
		{
			switch (0)
			{
			}
			object obj = incidentGate;
			bool lockTaken = (byte)(0) != 0;
			try
			{
				switch (0)
				{
				}
				System.Threading.Monitor.Enter(obj, ref lockTaken);
				TraceRt.BeginLocked();
			}
			finally
			{
				if (lockTaken)
				{
					System.Threading.Monitor.Exit(obj);
				}
			}
		}

		private static void BeginLocked()
		{
			if (begun)
			{
				TraceRt.EndLocked();
			}
			int num = 5;
			object obj4 = default;
			Func<string, string> func = default;
			object obj3 = default;
			while (true)
			{
				object obj;
				object obj2;
				switch (num)
				{
				case 0:
				{
					string text = (string)obj4;
					file = TraceRt.OpenTrace((Stream)(File.Create(Path.Combine(outDir, "trace.bin.partial"))), (string)(text), (-1), (0));
					goto IL_00d6;
				}
				case 8:
				{
					Directory.CreateDirectory(outDir);
					Func<string, string> fullTraceMetadata = FullTraceMetadata;
					if (fullTraceMetadata == null)
					{
						func = fullTraceMetadata;
						num = 6;
					}
					else
					{
						func = fullTraceMetadata;
						num = 2;
					}
					break;
				}
				case 2:
					obj = func(outDir);
					goto IL_0271;
				case 7:
					outDir = NextOutDir();
					toFile = outDir != null;
					goto IL_00ed;
				case 1:
					obj2 = obj3;
					if (obj2 == null)
					{
						obj4 = obj2;
						num = 3;
						break;
					}
					goto IL_028a;
				default:
					TraceRt.PrepareBuffers();
					TraceRt.ResetIncident();
					pos = 0;
					hash = (uint)-2128831035;
					frame = 0;
					frameStart = 0;
					slotCount = 0;
					fEntries = (fArgs = (fWrites = 0));
					externalWrites.Clear();
					viewHits.Clear();
					faultCount = ExprUtility.Multiply((-1691519837), (0));
					faultFrame = -1;
					beginThreadId = Environment.CurrentManagedThreadId;
					battleContext = BattleLogicScopeContext.Active;
					viewDepth = (logicView = ExprUtility.Multiply((-1691519837), (0)));
					externalDepth = (externalFrom = 0);
					TraceRt.OpenSlot();
					if (NextOutDir != null)
					{
						num = 7;
						break;
					}
					goto IL_00ed;
				case 3:
					obj2 = Environment.GetEnvironmentVariable("TRACE_METADATA_JSON");
					goto IL_028a;
				case 6:
					obj = null;
					goto IL_0271;
				case 4:
					{
						int num2 = 1;
						On = (byte)num2 != 0;
						begun = (byte)num2 != 0;
						AppDomain.CurrentDomain.ProcessExit -= OnExit;
						AppDomain.CurrentDomain.ProcessExit += OnExit;
						return;
					}
					IL_0271:
					obj3 = obj;
					num = 1;
					break;
					IL_028a:
					obj4 = obj2;
					num = 0;
					break;
					IL_00ed:
					if (toFile && outDir != null)
					{
						num = 8;
						break;
					}
					goto IL_00d6;
					IL_00d6:
					num = 4;
					break;
				}
			}
		}

		private static void OnExit(object sender, EventArgs e)
		{
			TraceRt.End();
		}

		public static void End()
		{
			switch (0)
			{
			}
			object obj = incidentGate;
			bool lockTaken = (byte)(0) != 0;
			try
			{
				switch (0)
				{
				}
				System.Threading.Monitor.Enter(obj, ref lockTaken);
				TraceRt.EndLocked();
			}
			finally
			{
				if (lockTaken)
				{
					System.Threading.Monitor.Exit(obj);
				}
			}
		}

		private static void EndLocked()
		{
			if (!begun)
			{
				return;
			}
			int num;
			string text = default;
			Action action = default;
			switch (0)
			{
			default:
				{
					On = (byte)(0) != 0;
					begun = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					beginThreadId = ExprUtility.Multiply((-1691519837), (0));
					battleContext = null;
					BinaryWriter binaryWriter = file;
					try
					{
						using (binaryWriter)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									TraceRt.CloseFrame();
									if (binaryWriter != null)
									{
										goto IL_0090;
									}
									break;
								case 1:
									binaryWriter.Write(ExprUtility.Multiply((-1691519837), (0)));
									break;
								}
								break;
								IL_0090:
								num = 1;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							file = null;
							break;
						}
					}
					if (binaryWriter != null)
					{
						num = 3;
						goto IL_010a;
					}
					goto IL_0151;
				}
				IL_0151:
				num = 0;
				goto IL_010a;
				IL_010a:
				while (true)
				{
					switch (num)
					{
					case 2:
						File.Move(text + ".partial", text);
						break;
					case 1:
						File.Replace(text + ".partial", text, null);
						break;
					case 4:
						return;
					case 0:
					{
						TraceRt.WriteFiles();
						Action ended = Ended;
						if (ended == null)
						{
							action = ended;
							num = 4;
						}
						else
						{
							action = ended;
							num = 5;
						}
						continue;
					}
					default:
						text = Path.Combine(outDir, "trace.bin");
						num = (File.Exists(text) ? 1 : 2);
						continue;
					case 5:
						action();
						return;
					}
					break;
				}
				goto IL_0151;
			}
		}

		private static void WriteFiles()
		{
			if (outDir == null)
			{
				return;
			}
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					File.WriteAllText(Path.Combine(outDir, "fault.txt"), faultFrame.ToString());
					goto IL_006f;
				default:
					Directory.CreateDirectory(outDir);
					if (faultFrame >= 0)
					{
						num = 0;
						break;
					}
					goto IL_006f;
				case 1:
					{
						StringBuilder stringBuilder = new StringBuilder();
						Dictionary<int, int>.Enumerator enumerator = hotEntry.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0127:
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
										goto end_IL_00a9;
									}
									KeyValuePair<int, int> current = enumerator.Current;
									stringBuilder.Append("E,").Append(current.Key).Append((char)ExprUtility.Xor((-1719841873), (-1719841917)))
										.Append(current.Value)
										.Append((char)(10));
									goto IL_0127;
									continue;
									end_IL_00a9:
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
						enumerator = hotSite.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0206:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0191;
										}
										num = 1;
										continue;
									}
									KeyValuePair<int, int> current2 = enumerator.Current;
									stringBuilder.Append("W,").Append(current2.Key).Append((char)(44))
										.Append(current2.Value)
										.Append((char)(10));
									goto IL_0206;
									continue;
									end_IL_0191:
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
						File.WriteAllText(Path.Combine(outDir, "hot.csv"), stringBuilder.ToString());
						return;
					}
					IL_006f:
					if (!hot)
					{
						return;
					}
					num = 1;
					break;
				}
			}
		}

		private static void OpenSlot()
		{
			int num = slotCount;
			slotCount = num + (1);
			int num2 = num % 4096;
			slotFrame[num2] = frame;
			slotStart[num2] = frameStart;
			incidentSlotEnd[num2] = -1;
			slotEvidenceStart[num2] = evidencePos;
		}

		private static void CloseFrame()
		{
			int num;
			int num2;
			switch (0)
			{
			default:
				{
					num = ExprUtility.Subtract((slotCount), (ExprUtility.Xor((-2097817526), (-2097817525)))) % 4096;
					incidentSlotEnd[num] = pos;
					slotEvidenceEnd[num] = evidencePos;
					slotStats[num] = new FrameStats
					{
						Entries = fEntries,
						Args = fArgs,
						Writes = fWrites,
						Hash = hash
					};
					if (file != null)
					{
						try
						{
							switch (0)
							{
							default:
								TraceRt.WriteTraceFrame((BinaryWriter)(file), (num), (MemoryStream)(rawPrefix), (MemoryStream)(evidencePrefix), (((byte)(1))) != 0);
								break;
							}
						}
						catch
						{
							switch (0)
							{
							default:
							{
								BinaryWriter binaryWriter = file;
								file = null;
								binaryWriter.Dispose();
								throw;
							}
							}
						}
						num2 = 1;
						goto IL_0122;
					}
					goto IL_0140;
				}
				IL_0140:
				num2 = 0;
				goto IL_0122;
				IL_0122:
				switch (num2)
				{
				case 0:
					TraceRt.FinishPendingIncident((num));
					TraceRt.WriteRequestedIncident();
					return;
				}
				rawPrefix = (evidencePrefix = null);
				goto IL_0140;
			}
		}

		public static void Frame(int index)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!TraceRt.IsWriterThread)
					{
						return;
					}
					break;
				case 1:
				{
					object obj = incidentGate;
					bool lockTaken = (byte)(0) != 0;
					try
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (TraceRt.IsWriterThread)
								{
									num = 0;
									continue;
								}
								return;
							case 0:
								TraceRt.FrameLocked((index));
								return;
							}
							System.Threading.Monitor.Enter(obj, ref lockTaken);
							if (begun)
							{
								num = 2;
								continue;
							}
							return;
						}
					}
					finally
					{
						if (lockTaken)
						{
							System.Threading.Monitor.Exit(obj);
						}
					}
				}
				}
				num = 1;
			}
		}

		private static void FrameLocked(int index)
		{
			viewDepth = (logicView = 0);
			externalDepth = (externalFrom = 0);
			TraceRt.CloseFrame();
			frame = index;
			frameStart = pos;
			fEntries = (fArgs = (fWrites = 0));
			TraceRt.OpenSlot();
		}

		public static byte[] Recent(int maxFrames)
		{
			int num = 8;
			BinaryWriter binaryWriter = default;
			long num6 = default;
			int num3 = default;
			int num7 = default;
			long num5 = default;
			long num8 = default;
			long num4 = default;
			MemoryStream memoryStream = default;
			long num9 = default;
			while (true)
			{
				long num2;
				switch (num)
				{
				case 6:
					binaryWriter.Write(ring[ExprUtility.And((num6), (ringMask))]);
					num6 += 1;
					goto IL_0180;
				case 2:
					num3 = ExprUtility.Rem((slotCount - num7), (4096));
					num5 = slotStart[num3];
					if (num7 == (1))
					{
						num2 = num8;
						goto IL_01e6;
					}
					num = 5;
					break;
				case 0:
					if (num6 >= num4)
					{
						goto IL_003b;
					}
					num = 6;
					break;
				case 7:
					num7 -= 1;
					goto IL_0154;
				default:
				{
					memoryStream = new MemoryStream();
					binaryWriter = new BinaryWriter(memoryStream);
					num8 = pos;
					int val = Math.Min(slotCount, 4096);
					num7 = Math.Min(maxFrames, val);
					goto IL_0154;
				}
				case 1:
					num4 = num9;
					if (num8 - num5 <= ring.Length)
					{
						num = 3;
						break;
					}
					goto IL_003b;
				case 9:
					num = ((num7 < ExprUtility.Xor((-2097817526), (-2097817525))) ? 4 : 2);
					break;
				case 3:
					binaryWriter.Write(slotFrame[num3]);
					binaryWriter.Write((int)(num4 - num5));
					num6 = num5;
					goto IL_0180;
				case 5:
					num2 = slotStart[ExprUtility.Rem((ExprUtility.Add((num3), (1))), (4096))];
					goto IL_01e6;
				case 4:
					{
						binaryWriter.Flush();
						return memoryStream.ToArray();
					}
					IL_0180:
					num = 0;
					break;
					IL_0154:
					num = 9;
					break;
					IL_003b:
					num = 7;
					break;
					IL_01e6:
					num9 = num2;
					num = 1;
					break;
				}
			}
		}

		private static void Put(int v)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((pos & (255)) == 0L)
					{
						TraceRt.ReserveWriterBlock();
					}
					break;
				case 1:
				{
					int[] array = ring;
					long num2 = pos;
					pos = num2 + (1);
					array[num2 & ringMask] = v;
					hash = (hash ^ (uint)v) * (uint)ExprUtility.Multiply((-1569236307), (-897411777));
					return;
				}
				}
				num = 1;
			}
		}

		private static bool Skip()
		{
			int num;
			if (On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0056;
			IL_0056:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					return (int)BattleCallContext.Current == ExprUtility.Xor((-2097817526), (-2097817525));
				case 2:
					return (byte)(1) != 0;
				}
				if (!TraceRt.IsWriterThread)
				{
					break;
				}
				num = 1;
			}
			goto IL_0056;
		}

		private static bool SkipWrite(int site, int kind, long value)
		{
			int num = (On ? 0 : 3);
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (((int)BattleCallContext.Current != (1)) ? 2 : 1);
					break;
				case 2:
					return (TraceRt.IsWriterThread ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				default:
					return (byte)(1) != 0;
				case 1:
				{
					object obj = incidentGate;
					bool lockTaken = (byte)(0) != 0;
					try
					{
						num = 0;
						while (true)
						{
							int num2;
							switch (num)
							{
							case 3:
								TraceRt.ViewHit((ExprUtility.Xor((-2097817526), (-2097817525))), (logicView), (site), (value));
								goto end_IL_00b1;
							case 4:
							{
								int num3 = num4;
								long key = ((long)num3 << 32) | (uint)site;
								externalWrites.TryGetValue(key, out var value2);
								externalWrites[key] = value2 + (1);
								TraceRt.AddEvidence((kind), (num3), (site), (value));
								if (TraceRt.IsWriterThread && logicView != 0)
								{
									num = 3;
									continue;
								}
								goto end_IL_00b1;
							}
							case 1:
								num2 = 0;
								break;
							default:
								System.Threading.Monitor.Enter(obj, ref lockTaken);
								num = ((!On) ? 5 : 2);
								continue;
							case 5:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							case 2:
								if (externalSession != incidentSession)
								{
									num = 1;
									continue;
								}
								num2 = externalFrom;
								break;
							}
							num4 = num2;
							num = 4;
							continue;
							end_IL_00b1:
							break;
						}
					}
					finally
					{
						if (lockTaken)
						{
							System.Threading.Monitor.Exit(obj);
						}
					}
					return 0 switch
					{
						_ => (byte)(1) != 0, 
					};
				}
				}
			}
		}

		private static void Bump(Dictionary<int, int> d, int id)
		{
			d.TryGetValue(id, out var value);
			d[id] = value + ExprUtility.Xor((-2097817526), (-2097817525));
		}

		private static void Head(int id)
		{
						goto __obf_state_278_default;
			__obf_state_278_0:
				TraceRt.ViewHit((0), (logicView), (id), (0));
				goto IL_001e;
			__obf_state_278_default:
				fEntries += 1;
				if (hot)
				{
					goto __obf_state_278_3;
				}
				goto IL_0088;
			__obf_state_278_3:
				TraceRt.Bump((Dictionary<int, int>)(hotEntry), (id));
				goto IL_0088;
			__obf_state_278_1:
				{
					TraceRt.Put((id << 2));
					return;
				}
			IL_0088:
				if (logicView != 0)
				{
					goto __obf_state_278_0;
				}
				goto IL_001e;
			IL_001e:
				goto __obf_state_278_1;


		}

		private static void ViewHit(int kind, int view, int id, long value = 0L)
		{
			switch (0)
			{
			default:
			{
				long key = ExprUtility.Or(((long)kind << ExprUtility.Multiply((1449687789), (-2044524574))), ((long)((ulong)(uint)view << (29)))) | (uint)id;
				object obj = incidentGate;
				bool lockTaken = (byte)(0) != 0;
				try
				{
					int num = 1;
					int[] value2 = default;
					while (true)
					{
						switch (num)
						{
						case 0:
							TraceRt.AddEvidence((5 + kind), (view), (id), (value));
							num = (viewHits.TryGetValue(key, out value2) ? 3 : 2);
							break;
						case 3:
							value2[ExprUtility.Multiply((-1691519837), (0))] += 1;
							return;
						default:
							System.Threading.Monitor.Enter(obj, ref lockTaken);
							if (!On)
							{
								return;
							}
							num = 0;
							break;
						case 2:
						{
							Dictionary<long, int[]> dictionary = viewHits;
							int[] array = new int[2];
							array[0] = 1;
							array[1] = frame;
							dictionary[key] = array;
							return;
						}
						}
					}
				}
				finally
				{
					if (lockTaken)
					{
						System.Threading.Monitor.Exit(obj);
					}
				}
			}
			}
		}

		public static List<(int site, int from, int count)> ExternalWrites()
		{
			switch (0)
			{
			default:
			{
				object obj = incidentGate;
				bool lockTaken = (byte)(0) != 0;
				try
				{
					int num = 0;
					Func<KeyValuePair<long, int>, (int, int, int)> func = default;
					Dictionary<long, int> dictionary = default;
					while (true)
					{
						Dictionary<long, int> dictionary2;
						Func<KeyValuePair<long, int>, (int, int, int Value)> func2;
						switch (num)
						{
						default:
							System.Threading.Monitor.Enter(obj, ref lockTaken);
							dictionary2 = externalWrites;
							func2 = <>c.<>9__75_0;
							if (func2 == null)
							{
								func = func2;
								dictionary = dictionary2;
								num = 2;
								break;
							}
							goto IL_008e;
						case 2:
							dictionary2 = dictionary;
							func2 = (<>c.<>9__75_0 = (KeyValuePair<long, int> kv) => ((int)(kv.Key & (uint)-1), (int)ExprUtility.ShiftRight((kv.Key), (32)), Value: kv.Value));
							goto IL_008e;
						case 1:
							{
								return ((IEnumerable<(int, int, int)>)(((IEnumerable<KeyValuePair<long, int>>)(dictionary)).Select((Func<KeyValuePair<long, int>, (int, int, int)>)(func)))).ToList();
							}
							IL_008e:
							func = func2;
							dictionary = dictionary2;
							num = 1;
							break;
						}
					}
				}
				finally
				{
					if (lockTaken)
					{
						System.Threading.Monitor.Exit(obj);
					}
				}
			}
			}
		}

		public static void ExternalEnter(int from)
		{
			if (!On)
			{
				return;
			}
						goto __obf_state_279_default;
			__obf_state_279_2:
				externalSession = incidentSession;
				externalDepth = (externalFrom = 0);
				goto IL_00b7;
			__obf_state_279_1:
				externalStack = new int[16];
				goto IL_00c1;
			__obf_state_279_5:
				externalStack[externalDepth] = from;
				goto IL_0068;
			__obf_state_279_default:
				if (externalSession != incidentSession)
				{
					goto __obf_state_279_2;
				}
				goto IL_00b7;
			__obf_state_279_4:
				if (externalDepth < externalStack.Length)
				{
					goto __obf_state_279_5;
				}
				goto IL_0068;
			__obf_state_279_0:
				{
					externalDepth = ExprUtility.Add((externalDepth), (1));
					externalFrom = from;
					return;
				}
			IL_00b7:
				if (externalStack == null)
				{
					goto __obf_state_279_1;
				}
				goto IL_00c1;
			IL_00c1:
				goto __obf_state_279_4;
			IL_0068:
				goto __obf_state_279_0;


		}

		public static void ExternalExit()
		{
			if (externalDepth == 0)
			{
				return;
			}
			int num = 0;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 1:
					externalDepth -= ExprUtility.Xor((-2097817526), (-2097817525));
					num = ((externalDepth == 0) ? 3 : 4);
					continue;
				case 4:
					num3 = externalStack[Math.Min(externalDepth, externalStack.Length) - (1)];
					goto IL_00c7;
				case 3:
					num3 = 0;
					goto IL_00c7;
				case 2:
					{
						externalFrom = num2;
						return;
					}
					IL_00c7:
					num2 = num3;
					num = 2;
					continue;
				}
				if (externalSession != incidentSession)
				{
					return;
				}
				num = 1;
			}
		}

		public static List<(string kind, int view, int id, int count, int firstFrame)> ViewHits()
		{
			switch (0)
			{
			default:
			{
				object obj = incidentGate;
				bool lockTaken = (byte)(0) != 0;
				try
				{
					int num = 2;
					Func<KeyValuePair<long, int[]>, (string, int, int, int, int)> func = default;
					Dictionary<long, int[]> dictionary = default;
					while (true)
					{
						Dictionary<long, int[]> dictionary2;
						Func<KeyValuePair<long, int[]>, (string, int, int, int, int)> func2;
						switch (num)
						{
						default:
							System.Threading.Monitor.Enter(obj, ref lockTaken);
							dictionary2 = viewHits;
							func2 = <>c.<>9__78_0;
							if (func2 == null)
							{
								func = func2;
								dictionary = dictionary2;
								num = 0;
								break;
							}
							goto IL_008e;
						case 0:
							dictionary2 = dictionary;
							func2 = (<>c.<>9__78_0 = (KeyValuePair<long, int[]> kv) => (viewKinds[(int)ExprUtility.ShiftRight((kv.Key), (ExprUtility.Multiply((1449687789), (-2044524574))))], (int)ExprUtility.And((kv.Key >> (29)), (536870911)), (int)(kv.Key & (536870911)), kv.Value[0], kv.Value[1]));
							goto IL_008e;
						case 1:
							{
								return ((IEnumerable<(string, int, int, int, int)>)(((IEnumerable<KeyValuePair<long, int[]>>)(dictionary)).Select((Func<KeyValuePair<long, int[]>, (string, int, int, int, int)>)(func)))).ToList();
							}
							IL_008e:
							func = func2;
							dictionary = dictionary2;
							num = 1;
							break;
						}
					}
				}
				finally
				{
					if (lockTaken)
					{
						System.Threading.Monitor.Exit(obj);
					}
				}
			}
			}
		}

		public static void ViewEnter(int site)
		{
			if (!On)
			{
				return;
			}
						goto __obf_state_280_default;
			__obf_state_280_0:
				if (viewDepth < viewStack.Length)
				{
					goto __obf_state_280_1;
				}
				goto IL_0047;
			__obf_state_280_default:
				if (!TraceRt.IsWriterThread)
				{
					return;
				}
				goto __obf_state_280_0;
			__obf_state_280_1:
				viewStack[viewDepth] = site;
				goto IL_0047;
			__obf_state_280_3:
				{
					viewDepth = ExprUtility.Add((viewDepth), (1));
					logicView = site;
					return;
				}
			IL_0047:
				goto __obf_state_280_3;


		}

		public static void ViewExit()
		{
			if (viewDepth == 0)
			{
				return;
			}
			int num = 0;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 1:
					num3 = viewStack[ExprUtility.Subtract((Math.Min(viewDepth, viewStack.Length)), (1))];
					goto IL_00d1;
				case 3:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00d1;
				case 4:
					viewDepth = ExprUtility.Subtract((viewDepth), (1));
					num = ((viewDepth == 0) ? 3 : 1);
					continue;
				case 2:
					{
						logicView = num2;
						return;
					}
					IL_00d1:
					num2 = num3;
					num = 2;
					continue;
				}
				if (TraceRt.IsWriterThread)
				{
					num = 4;
					continue;
				}
				return;
			}
		}

		public static void ViewDirect(int site)
		{
			if (!On)
			{
				return;
			}
			int num = 0;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					num2 = 4;
					break;
				case 2:
					TraceRt.ViewHit((num3), (site), (site), (0));
					return;
				default:
					if (TraceRt.IsWriterThread)
					{
						num2 = 3;
						break;
					}
					num = 1;
					continue;
				}
				num3 = num2;
				num = 2;
			}
		}

		public static void Rand(int site)
		{
			if (logicView == 0 || !On)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					TraceRt.ViewHit((2), (logicView), (site), (ExprUtility.Multiply((-1691519837), (0))));
					return;
				}
				if (TraceRt.IsWriterThread)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public static void E0(int id)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (TraceRt.Skip())
					{
						return;
					}
					break;
				case 1:
					TraceRt.Head((id));
					return;
				}
				num = 1;
			}
		}

		public static void E1(int id, int a1)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (TraceRt.Skip())
					{
						return;
					}
					break;
				case 1:
					TraceRt.Head((id));
					TraceRt.Put((a1));
					fArgs = ExprUtility.Add((fArgs), (1));
					return;
				}
				num = 1;
			}
		}

		public static void E2(int id, int a1, int a2)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (TraceRt.Skip())
					{
						return;
					}
					break;
				case 1:
					TraceRt.Head((id));
					TraceRt.Put((a1));
					TraceRt.Put((a2));
					fArgs = ExprUtility.Add((fArgs), (2));
					return;
				}
				num = 1;
			}
		}

		public static void E3(int id, int a1, int a2, int a3)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (TraceRt.Skip())
					{
						return;
					}
					break;
				case 0:
					TraceRt.Head((id));
					TraceRt.Put((a1));
					TraceRt.Put((a2));
					TraceRt.Put((a3));
					fArgs = ExprUtility.Add((fArgs), (3));
					return;
				}
				num = 0;
			}
		}

		public static void E4(int id, int a1, int a2, int a3, int a4)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (TraceRt.Skip())
					{
						return;
					}
					break;
				case 0:
					TraceRt.Head((id));
					TraceRt.Put((a1));
					TraceRt.Put((a2));
					TraceRt.Put((a3));
					TraceRt.Put((a4));
					fArgs = ExprUtility.Add((fArgs), (4));
					return;
				}
				num = 0;
			}
		}

		public static void E5(int id, int a1, int a2, int a3, int a4, int a5)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (TraceRt.Skip())
					{
						return;
					}
					break;
				case 1:
					TraceRt.Head((id));
					TraceRt.Put((a1));
					TraceRt.Put((a2));
					TraceRt.Put((a3));
					TraceRt.Put((a4));
					TraceRt.Put((a5));
					fArgs += 5;
					return;
				}
				num = 1;
			}
		}

		public static void E6(int id, int a1, int a2, int a3, int a4, int a5, int a6)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (TraceRt.Skip())
					{
						return;
					}
					break;
				case 1:
					TraceRt.Head((id));
					TraceRt.Put((a1));
					TraceRt.Put((a2));
					TraceRt.Put((a3));
					TraceRt.Put((a4));
					TraceRt.Put((a5));
					TraceRt.Put((a6));
					fArgs = ExprUtility.Add((fArgs), (6));
					return;
				}
				num = 1;
			}
		}

		public static void E7(int id, int a1, int a2, int a3, int a4, int a5, int a6, int a7)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (TraceRt.Skip())
					{
						return;
					}
					break;
				case 0:
					TraceRt.Head((id));
					TraceRt.Put((a1));
					TraceRt.Put((a2));
					TraceRt.Put((a3));
					TraceRt.Put((a4));
					TraceRt.Put((a5));
					TraceRt.Put((a6));
					TraceRt.Put((a7));
					fArgs += 7;
					return;
				}
				num = 0;
			}
		}

		private static void Write(int site, int v)
		{
						goto __obf_state_281_default;
			__obf_state_281_3:
				TraceRt.Bump((Dictionary<int, int>)(hotSite), (site));
				goto IL_009a;
			__obf_state_281_default:
				fWrites += 1;
				if (hot)
				{
					goto __obf_state_281_3;
				}
				goto IL_009a;
			__obf_state_281_2:
				TraceRt.ViewHit((ExprUtility.Xor((-2097817526), (-2097817525))), (logicView), (site), (v));
				goto IL_001e;
			__obf_state_281_1:
				{
					TraceRt.Put((ExprUtility.Or((site << 2), (ExprUtility.Xor((-2097817526), (-2097817525))))));
					TraceRt.Put((v));
					return;
				}
			IL_001e:
				goto __obf_state_281_1;
			IL_009a:
				if (logicView != 0)
				{
					goto __obf_state_281_2;
				}
				goto IL_001e;


		}

		public static int WI(int v, int site)
		{
			int num2 = default;
						goto __obf_state_282_default;
			__obf_state_282_2:
				num2 = v;
				if (site == faultSite)
				{
					goto __obf_state_282_4;
				}
				goto IL_0055;
			__obf_state_282_default:
				if (!TraceRt.SkipWrite((site), (1), (v)))
				{
					goto __obf_state_282_2;
				}
				return v;
			__obf_state_282_5:
				v += 1;
				faultFrame = frame;
				if (!faultHide)
				{
					num2 = v;
				}
				goto IL_0055;
			__obf_state_282_4:
				if (frame >= faultFrom)
				{
					goto __obf_state_282_1;
				}
				goto IL_0055;
			__obf_state_282_1:
				if ((faultCount = ExprUtility.Add((faultCount), (1))) == faultNth)
				{
					goto __obf_state_282_5;
				}
				goto IL_0055;
			__obf_state_282_0:
				{
					TraceRt.Write((site), (num2));
					return v;
				}
			IL_0055:
				goto __obf_state_282_0;


		}

		public static long WL(long v, int site)
		{
			long num2 = default;
						goto __obf_state_283_default;
			__obf_state_283_4:
				if ((faultCount = ExprUtility.Add((faultCount), (1))) == faultNth)
				{
					goto __obf_state_283_1;
				}
				goto IL_00bd;
			__obf_state_283_5:
				if (frame >= faultFrom)
				{
					goto __obf_state_283_4;
				}
				goto IL_00bd;
			__obf_state_283_0:
				num2 = v;
				if (site == faultSite)
				{
					goto __obf_state_283_5;
				}
				goto IL_00bd;
			__obf_state_283_1:
				v += ExprUtility.Xor((-2097817526), (-2097817525));
				faultFrame = frame;
				if (!faultHide)
				{
					num2 = v;
				}
				goto IL_00bd;
			__obf_state_283_default:
				if (TraceRt.SkipWrite((site), (2), (v)))
				{
					return v;
				}
				goto __obf_state_283_0;
			__obf_state_283_2:
				{
					TraceRt.Write((site), ((int)num2 ^ (int)(num2 >> 32)));
					return v;
				}
			IL_00bd:
				goto __obf_state_283_2;


		}

		public static void WO(object o, int site)
		{
			int num = 1;
			int num14 = default;
			int num13 = default;
			int num12 = default;
			int num7 = default;
			int num9 = default;
			int num11 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				int num6;
				int num8;
				int num10;
				int num5;
				int num4;
				switch (num)
				{
				case 4:
					if (TraceRt.SkipWrite((num14), (num13), (num12)))
					{
						return;
					}
					num = 2;
					continue;
				case 7:
					num6 = num7;
					num8 = num9;
					num10 = 0;
					goto IL_00c6;
				case 6:
					num5 = num11;
					num4 = 1;
					goto IL_00f0;
				case 5:
					num6 = num7;
					num8 = num9;
					num10 = 1;
					goto IL_00c6;
				case 0:
					num5 = num11;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f0;
				case 2:
					if (o != null)
					{
						num11 = site;
						num = 6;
					}
					else
					{
						num11 = site;
						num = 0;
					}
					continue;
				case 3:
					{
						TraceRt.Write((num2), (num3));
						return;
					}
					IL_00f0:
					num3 = num4;
					num2 = num5;
					num = 3;
					continue;
					IL_00c6:
					num12 = num10;
					num13 = num8;
					num14 = num6;
					num = 4;
					continue;
				}
				int num15 = 3;
				if (o != null)
				{
					num9 = num15;
					num7 = site;
					num = 5;
				}
				else
				{
					num9 = num15;
					num7 = site;
					num = 7;
				}
			}
		}

		public static void WS(int site)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (TraceRt.SkipWrite((site), (ExprUtility.Add((2018297415), (-2018297411))), (0)))
					{
						return;
					}
					break;
				case 0:
					TraceRt.Write((site), (ExprUtility.Multiply((-1691519837), (0))));
					return;
				}
				num = 0;
			}
		}

		public static bool WB(bool v, int site)
		{
			int num = ((!v) ? 0 : 1);
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 1:
					num3 = 1;
					break;
				default:
					num3 = 0;
					break;
				case 2:
					return (uint)TraceRt.WI((num2), (site)) > (uint)(0);
				}
				num2 = num3;
				num = 2;
			}
		}

		public static T WO<T>(T v, int site) where T : class
		{
			TraceRt.WO((v), (site));
			return v;
		}

		public static T WS<T>(T v, int site)
		{
			TraceRt.WS((site));
			return v;
		}

		public static T Old<T>(T old, T assigned)
		{
			return old;
		}

		public static T TraceCall<T>(this T recv, int site) where T : class
		{
			TraceRt.WS((site));
			return recv;
		}

		private static void ResetIncident()
		{
			int num = 0;
			IncidentWindow incidentWindow = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = 2;
					continue;
				case 1:
					((TraceRt.IncidentWindow)(incidentWindow)).Finish((null));
					goto case 3;
				case 2:
					pendingIncident = null;
					incidentSession += 1;
					writerLimit = (evidencePos = ExprUtility.Multiply((-1691519837), (0)));
					rawPrefix = (evidencePrefix = null);
					wroteRequestedIncident = (byte)(0) != 0;
					return;
				}
				IncidentWindow incidentWindow2 = pendingIncident;
				if (incidentWindow2 == null)
				{
					incidentWindow = incidentWindow2;
					num = 3;
				}
				else
				{
					incidentWindow = incidentWindow2;
					num = 1;
				}
			}
		}

		private unsafe static void ReserveWriterBlock()
		{
			switch (0)
			{
			default:
			{
				object obj = incidentGate;
				bool lockTaken = (byte)(0) != 0;
				try
				{
					int num = 4;
					long num6 = default;
					long num2 = default;
					long num3 = default;
					long num4 = default;
					MemoryStream memoryStream = default;
					while (true)
					{
						long num5;
						long num7;
						switch (num)
						{
						case 3:
							num5 = num6;
							num7 = 0;
							goto IL_0151;
						case 1:
							num2 = num3 + num4 / ExprUtility.Add((2018297415), (-2018297411));
							if (writerLimit - num2 > ring.Length)
							{
								num = 2;
								break;
							}
							return;
						case 5:
						{
							long num8 = frameStart;
							MemoryStream memoryStream2 = rawPrefix;
							if (memoryStream2 == null)
							{
								memoryStream = memoryStream2;
								num6 = num8;
								num = 3;
							}
							else
							{
								memoryStream = memoryStream2;
								num6 = num8;
								num = 0;
							}
							break;
						}
						case 0:
							num5 = num6;
							num7 = memoryStream.Length;
							goto IL_0151;
						default:
							System.Threading.Monitor.Enter(obj, ref lockTaken);
							writerLimit = ExprUtility.Add((pos), (256));
							if (file != null)
							{
								num = 5;
								break;
							}
							return;
						case 2:
							{
								TraceRt.SpillPrefix(ref *(MemoryStream*)((UIntPtr)Unsafe.AsPointer(ref rawPrefix)), (ring), ((int)(num2 & ringMask)), ((int)(pos - num2)));
								return;
							}
							IL_0151:
							num4 = num7;
							num3 = num5;
							num = 1;
							break;
						}
					}
				}
				finally
				{
					if (lockTaken)
					{
						System.Threading.Monitor.Exit(obj);
					}
				}
			}
			}
		}

		private unsafe static void AddEvidence(int kind, int source, int site, long value)
		{
			int num;
			if (file != null)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_00d1;
			IL_00d1:
			num = 8;
			goto IL_000b;
			IL_000b:
			long num14 = default;
			long num13 = default;
			long num12 = default;
			long num9 = default;
			MemoryStream memoryStream = default;
			int[] array3 = default;
			int num7 = default;
			int num4 = default;
			int[] array = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				long num8;
				long num10;
				int[] array4;
				int num15;
				int num16;
				switch (num)
				{
				case 0:
					num14 = num13 + num12 / (24);
					if (evidencePos - num14 == 131072)
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					num8 = num9;
					num10 = memoryStream.Length;
					goto IL_01ad;
				case 4:
					num8 = num9;
					num10 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01ad;
				case 2:
					array4 = array3;
					num15 = num7;
					num16 = (int)ExprUtility.Subtract((pos), (frameStart));
					goto IL_01da;
				case 7:
					array4 = array3;
					num15 = num7;
					num16 = -1;
					goto IL_01da;
				case 1:
					TraceRt.SpillPrefix(ref *(MemoryStream*)((UIntPtr)Unsafe.AsPointer(ref evidencePrefix)), (evidenceRing), ((int)(num14 & ExprUtility.Multiply((890540313), (-1385315113))) * 6), (evidenceRing.Length));
					break;
				default:
				{
					long num11 = slotEvidenceStart[ExprUtility.Rem((slotCount - (1)), (4096))];
					MemoryStream memoryStream2 = evidencePrefix;
					if (memoryStream2 == null)
					{
						memoryStream = memoryStream2;
						num9 = num11;
						num = 4;
					}
					else
					{
						memoryStream = memoryStream2;
						num9 = num11;
						num = 5;
					}
					continue;
				}
				case 8:
				{
					long num5 = evidencePos;
					evidencePos = num5 + (1);
					num4 = (int)(num5 & ExprUtility.Multiply((890540313), (-1385315113))) * 6;
					int[] array2 = evidenceRing;
					int num6 = num4;
					if (!TraceRt.IsWriterThread)
					{
						num7 = num6;
						array3 = array2;
						num = 7;
					}
					else
					{
						num7 = num6;
						array3 = array2;
						num = 2;
					}
					continue;
				}
				case 3:
					{
						array[num2] = num3;
						evidenceRing[num4 + (1)] = kind;
						evidenceRing[num4 + 2] = source;
						evidenceRing[num4 + 3] = site;
						evidenceRing[num4 + (4)] = (int)value;
						evidenceRing[ExprUtility.Add((num4), (5))] = (int)(value >> 32);
						return;
					}
					IL_01ad:
					num12 = num10;
					num13 = num8;
					num = 0;
					continue;
					IL_01da:
					num3 = num16;
					num2 = num15;
					array = array4;
					num = 3;
					continue;
				}
				break;
			}
			goto IL_00d1;
		}

		public static void NumericWrite(long newRaw, long oldRaw, long entityId, int numericId, int site)
		{
			if (!On)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (oldRaw == newRaw)
					{
						return;
					}
					break;
				case 1:
				{
					object obj = incidentGate;
					bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					try
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								System.Threading.Monitor.Enter(obj, ref lockTaken);
								if (!On)
								{
									return;
								}
								break;
							case 0:
								TraceRt.AddEvidence((10), (numericId), (site), (entityId));
								TraceRt.AddEvidence((11), (numericId), (site), (oldRaw));
								TraceRt.AddEvidence((ExprUtility.Xor((-2121671537), (-2121671549))), (numericId), (site), (newRaw));
								return;
							}
							num = 0;
						}
					}
					finally
					{
						if (lockTaken)
						{
							System.Threading.Monitor.Exit(obj);
						}
					}
				}
				}
				num = 1;
			}
		}

		public static byte[] CaptureIncident(int errorFrame, string metadataJson)
		{
			return ((TraceRt.IncidentWindow)(TraceRt.FreezeIncident((errorFrame)))).Encode((string)(metadataJson));
		}

		public static IncidentWindow FreezeIncident(int errorFrame)
		{
			int num = 0;
			int num3 = default;
			int num5 = default;
			int num4 = default;
			IncidentWindow result = default;
			bool flag = default;
			int num6 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((errorFrame >= (1)) ? 1 : 2);
					break;
				case 2:
					throw new ArgumentOutOfRangeException("errorFrame");
				case 1:
				{
					int num2 = Math.Max(ExprUtility.Xor((-2097817526), (-2097817525)), ExprUtility.Add((errorFrame - ExprUtility.Multiply((-1222258517), (-646131112))), (1)));
					using MemoryStream memoryStream = new MemoryStream();
					switch (0)
					{
					default:
					{
						using BinaryWriter binaryWriter = new BinaryWriter(memoryStream, Encoding.UTF8, (byte)(1) != 0);
						switch (0)
						{
						default:
						{
							object obj = incidentGate;
							bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							try
							{
								num = 1;
								while (true)
								{
									int num7;
									switch (num)
									{
									case 4:
										TraceRt.CopyIncidentFrame((BinaryWriter)(binaryWriter), (num3));
										goto IL_02cd;
									case 13:
										num7 = 0;
										goto IL_034e;
									case 7:
										num7 = ((incidentSlotEnd[ExprUtility.Rem((ExprUtility.Subtract((slotCount), (1))), (4096))] < 0) ? 1 : 0);
										goto IL_034e;
									case 6:
										if (num5 <= errorFrame)
										{
											num = 4;
											break;
										}
										goto IL_02cd;
									case 8:
										num4 = Math.Max(ExprUtility.Multiply((-1691519837), (0)), slotCount - 4096);
										goto IL_02d9;
									case 9:
										num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
										goto IL_02d9;
									case 10:
										result = new IncidentWindow(memoryStream.GetBuffer(), checked((int)memoryStream.Length), errorFrame, num2, flag);
										if (flag)
										{
											pendingIncident = result;
										}
										num = 11;
										break;
									default:
										System.Threading.Monitor.Enter(obj, ref lockTaken);
										if (begun)
										{
											num = 5;
											break;
										}
										goto IL_026a;
									case 3:
										return pendingIncident;
									case 12:
										flag = (byte)num6 != 0;
										num = ((!flag || pendingIncident == null) ? 8 : 3);
										break;
									case 5:
										if (frame == errorFrame)
										{
											num = 7;
											break;
										}
										goto IL_026a;
									case 0:
										num = ((num4 >= slotCount) ? 10 : 2);
										break;
									case 2:
										num3 = num4 % 4096;
										num5 = slotFrame[num3];
										if (num5 >= num2)
										{
											num = 6;
											break;
										}
										goto IL_02cd;
									case 11:
										{
											return result;
										}
										IL_034e:
										num6 = num7;
										num = 12;
										break;
										IL_02d9:
										num = 0;
										break;
										IL_02cd:
										num = 9;
										break;
										IL_026a:
										num = 13;
										break;
									}
								}
							}
							finally
							{
								if (lockTaken)
								{
									System.Threading.Monitor.Exit(obj);
								}
							}
						}
						}
					}
					}
				}
				}
			}
		}

		private static bool CopyIncidentFrame(BinaryWriter writer, int slot)
		{
			int num = 5;
			long num6 = default;
			long num4 = default;
			long num3 = default;
			int num2 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 1:
					num5 = 1;
					goto IL_00f4;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num5 = ((((num6 < evidencePos - 131072) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_00f4;
				case 6:
					num6 = slotEvidenceStart[slot];
					num = ((slotEvidenceEnd[slot] == num6) ? 1 : 3);
					break;
				case 0:
					if (num4 >= num3)
					{
						num = 6;
						break;
					}
					goto IL_00b0;
				default:
					num3 = slotStart[slot];
					num4 = incidentSlotEnd[slot];
					if (num3 >= writerLimit - ring.Length)
					{
						num = 0;
						break;
					}
					goto IL_00b0;
				case 2:
					{
						bool flag = (byte)num2 != 0;
						TraceRt.WriteTraceFrame((BinaryWriter)(writer), (slot), (MemoryStream)(null), (MemoryStream)(null), ((flag ? ((byte)1) : ((byte)0))) != 0);
						return (byte)(1) != 0;
					}
					IL_00b0:
					num = 4;
					break;
					IL_00f4:
					num2 = num5;
					num = 2;
					break;
				}
			}
		}

		private static BinaryWriter OpenTrace(Stream destination, string metadataJson, int errorFrame, int first)
		{
			BinaryWriter binaryWriter = null;
			try
			{
				int num = 2;
				Encoding encoding = default;
				object s = default;
				while (true)
				{
					Encoding encoding2;
					string text;
					switch (num)
					{
					case 1:
						encoding2 = encoding;
						text = "{}";
						goto IL_00bf;
					default:
					{
						byte[] array = new byte[4];
						EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.F4083C8525C1524AFC7B09EDDC66C6A1EF558E860ACC4F1435B338464DFAE1AB), 4, 217, -1697463883);
						destination.Write(array, 0, 4);
						binaryWriter = new BinaryWriter(new BufferedStream(new GZipStream(destination, (CompressionMode)ExprUtility.Xor((-2097817526), (-2097817525))), 65536));
						encoding2 = Encoding.UTF8;
						text = metadataJson;
						if (text == null)
						{
							s = text;
							encoding = encoding2;
							num = 1;
							break;
						}
						goto IL_00bf;
					}
					case 0:
						{
							byte[] bytes = encoding.GetBytes((string)s);
							binaryWriter.Write(bytes.Length);
							binaryWriter.Write(bytes);
							binaryWriter.Write(errorFrame);
							binaryWriter.Write(first);
							return binaryWriter;
						}
						IL_00bf:
						s = text;
						encoding = encoding2;
						num = 0;
						break;
					}
				}
			}
			catch
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						binaryWriter?.Dispose();
						break;
					case 0:
						destination.Dispose();
						throw;
					}
					num = 0;
				}
			}
		}

		private static void WriteTraceFrame(BinaryWriter writer, int slot, MemoryStream raw, MemoryStream evidence, bool completeEvidence)
		{
			int num = 2;
			int num4 = default;
			int num5 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 1:
					TraceRt.WriteFrameWords((BinaryWriter)(writer), (MemoryStream)(evidence), (evidenceRing), ((int)(slotEvidenceStart[slot] & ExprUtility.Multiply((890540313), (-1385315113))) * 6), (num4));
					return;
				case 3:
				{
					num4 = num5;
					FrameStats frameStats = slotStats[slot];
					writer.Write(1);
					writer.Write(slotFrame[slot]);
					writer.Write(num2);
					writer.Write(num4);
					writer.Write(frameStats.Entries);
					writer.Write(frameStats.Args);
					writer.Write(frameStats.Writes);
					writer.Write(frameStats.Hash);
					TraceRt.WriteFrameWords((BinaryWriter)(writer), (MemoryStream)(raw), (ring), ((int)(slotStart[slot] & ringMask)), (num2));
					if (num4 > 0)
					{
						num = 1;
						continue;
					}
					return;
				}
				case 0:
					num3 = checked((int)((slotEvidenceEnd[slot] - slotEvidenceStart[slot]) * 6));
					break;
				default:
					num2 = checked((int)(incidentSlotEnd[slot] - slotStart[slot]));
					if (!completeEvidence)
					{
						num3 = -1;
						break;
					}
					num = 0;
					continue;
				}
				num5 = num3;
				num = 3;
			}
		}

		private static void WriteFrameWords(BinaryWriter writer, MemoryStream prefix, int[] source, int start, int count)
		{
			int num;
			if (prefix != null)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00a6;
			IL_00a6:
			num = 0;
			goto IL_000b;
			IL_000b:
			switch (num)
			{
			case 0:
				TraceRt.CopyWords((BinaryWriter)(writer), (source), (start), (count));
				return;
			}
			int num2 = checked((int)prefix.Length);
			writer.Write(prefix.GetBuffer(), ExprUtility.Multiply((-1691519837), (0)), num2);
			start = (int)ExprUtility.Rem((ExprUtility.Add((start), (ExprUtility.Divide((num2), (ExprUtility.Add((2018297415), (-2018297411))))))), (source.Length));
			count = ExprUtility.Subtract((count), (num2 / (4)));
			goto IL_00a6;
		}

		private static void SpillPrefix(ref MemoryStream prefix, int[] source, int start, int count)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (prefix == null)
					{
						num = 1;
						break;
					}
					goto IL_0039;
				case 1:
					prefix = new MemoryStream();
					goto IL_0039;
				case 2:
					{
						using BinaryWriter binaryWriter = new BinaryWriter(prefix, Encoding.UTF8, (byte)(1) != 0);
						switch (0)
						{
						}
						TraceRt.CopyWords((BinaryWriter)(binaryWriter), (source), (start), (count));
						return;
					}
					IL_0039:
					num = 2;
					break;
				}
			}
		}

		private static void FinishPendingIncident(int slot)
		{
			if (pendingIncident == null)
			{
				return;
			}
			using MemoryStream memoryStream = new MemoryStream();
			switch (0)
			{
			default:
			{
				using BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
				int num = 3;
				IncidentWindow incidentWindow3 = default;
				IncidentWindow incidentWindow = default;
				object obj = default;
				while (true)
				{
					IncidentWindow incidentWindow2;
					object obj2;
					switch (num)
					{
					case 1:
						incidentWindow2 = incidentWindow3;
						obj2 = memoryStream.ToArray();
						goto IL_0091;
					case 2:
						incidentWindow2 = incidentWindow3;
						obj2 = null;
						goto IL_0091;
					case 0:
						{
							((TraceRt.IncidentWindow)(incidentWindow)).Finish(((byte[])obj));
							pendingIncident = null;
							return;
						}
						IL_0091:
						obj = obj2;
						incidentWindow = incidentWindow2;
						num = 0;
						continue;
					}
					bool flag = TraceRt.CopyIncidentFrame((BinaryWriter)(binaryWriter), (slot));
					IncidentWindow incidentWindow4 = pendingIncident;
					if (!flag)
					{
						incidentWindow3 = incidentWindow4;
						num = 2;
					}
					else
					{
						incidentWindow3 = incidentWindow4;
						num = 1;
					}
				}
			}
			}
		}

		private static void CopyWords(BinaryWriter writer, int[] source, int start, int count)
		{
			if (count == 0)
			{
				return;
			}
			int num;
			if (!BitConverter.IsLittleEndian)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_004f;
			IL_000b:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					break;
				case 4:
					writer.Write(source[ExprUtility.Rem((start + num2), (source.Length))]);
					num2 += 1;
					goto IL_013c;
				case 0:
					if (num2 >= count)
					{
						return;
					}
					num = 4;
					continue;
				default:
					{
						num2 = 0;
						goto IL_013c;
					}
					IL_013c:
					num = 0;
					continue;
				}
				break;
			}
			int num3 = Math.Min(Math.Min(count, source.Length - start), copyBuffer.Length / (4));
			Buffer.BlockCopy(source, start * (4), copyBuffer, 0, ExprUtility.Multiply((num3), (4)));
			writer.Write(copyBuffer, ExprUtility.Multiply((-1691519837), (0)), num3 * (4));
			start = ExprUtility.Rem((ExprUtility.Add((start), (num3))), (source.Length));
			count = ExprUtility.Subtract((count), (num3));
			goto IL_004f;
			IL_004f:
			num = 1;
			goto IL_000b;
		}

		private static void WriteRequestedIncident()
		{
						goto __obf_state_284_default;
			__obf_state_284_0:
				if (frame < (1) || wroteRequestedIncident || outDir == null)
				{
					return;
				}
				goto __obf_state_284_1;
			__obf_state_284_default:
				if (frame != requestedIncidentFrame)
				{
					return;
				}
				goto __obf_state_284_0;
			__obf_state_284_1:
				wroteRequestedIncident = (byte)(1) != 0;
				Directory.CreateDirectory(outDir);
				File.WriteAllBytes(Path.Combine(outDir, "incident.bin"), TraceRt.CaptureIncident((frame), (string)("{}")));
				return;


		}

		public static int TextFingerprint(string value)
		{
			int num = ((value != null) ? 1 : 3);
			uint num3 = default;
			string text = default;
			int num2 = default;
						goto __obf_state_285_2;
			__obf_state_285_1:
				num3 = (uint)-2128831035;
				text = value;
				num2 = 0;
				goto IL_0022;
			__obf_state_285_2:
				if (num2 < text.Length)
				{
					goto __obf_state_285_0;
				}
				return (int)num3;
			__obf_state_285_default:
				return 0;
			__obf_state_285_0:
				{
					char c = text[num2];
					num3 = (num3 ^ c) * (uint)(16777619);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_285_2;


		}

		public static int FoldBits(long v)
		{
			return (int)ExprUtility.Xor((v), (v >> 32));
		}

		public static int FloatBits(float v)
		{
			return BitConverter.SingleToInt32Bits(v);
		}

		public static int DoubleBits(double v)
		{
			return TraceRt.FoldBits((BitConverter.DoubleToInt64Bits(v)));
		}

		public static void Sent<T>(int dispatch, int target, in T value, string catalog)
		{
			if (TraceRt.Skip())
			{
				return;
			}
			if ((object)SentEvent<T>.Catalog != catalog)
			{
				if ((object)sendCatalog != catalog)
				{
					Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.Ordinal);
					string[] array = catalog.Split((char)(10), (StringSplitOptions)(0));
					for (int i = ExprUtility.Multiply((-1691519837), (0)); i < array.Length; i += ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						string text = array[i];
						int num = text.IndexOf((char)9);
						dictionary.Add(text.Substring(ExprUtility.Add((num), (ExprUtility.Xor((-2097817526), (-2097817525))))), int.Parse(text.Substring(0, num), CultureInfo.InvariantCulture));
					}
					sendIds = dictionary;
					sendCatalog = catalog;
				}
				sendIds.TryGetValue("event|" + SentEvent<T>.Name, out SentEvent<T>.EventId);
				sendIds.TryGetValue("dispatch|" + SentEvent<T>.Name, out SentEvent<T>.DispatchId);
				SentEvent<T>.UnknownId = Math.Abs(sendIds["unknown"]);
				SentEvent<T>.Catalog = catalog;
			}
			int num2 = ((dispatch == 0) ? SentEvent<T>.EventId : SentEvent<T>.DispatchId);
			if (num2 == 0 || (num2 > 0 && SentEvent<T>.Read == null))
			{
				TraceRt.E3((SentEvent<T>.UnknownId), (dispatch), (target), (SentEvent<T>.TypeHash));
				return;
			}
			TraceRt.Head((Math.Abs(num2)));
			if (dispatch != 0)
			{
				TraceRt.Put((target));
				fArgs += 1;
			}
			if (num2 > 0)
			{
				T value2 = value;
				TraceRt.Put((SentEvent<T>.Read(ref value2)));
				fArgs += 1;
			}
		}

		public static void BatchEntry(int legacyId, int type, int index, object[] buffers, string catalog)
		{
			int num = 8;
			ref(Type, int, int) reference = default;
			Type type2 = default;
			int value = default;
			uint num2 = default;
			string text = default;
			int num3 = default;
			string text2 = default;
			object obj = default;
			Dictionary<string, int> dictionary = default;
			string[] array = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					reference = (type2, value, 0);
					goto IL_0067;
				case 16:
					if (presentationSlots.Length <= type)
					{
						num = 3;
						break;
					}
					goto IL_0094;
				case 15:
					TraceRt.Put((reference.Item3));
					fArgs += 1;
					goto IL_01a5;
				case 5:
					reference = (type2, presentationIds["unknown"], (int)num2);
					goto IL_0067;
				case 17:
				{
					char c = text[num3];
					num2 = (num2 ^ c) * (uint)(16777619);
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_03ef;
				}
				case 7:
					TraceRt.E2((legacyId), (type), (index));
					return;
				case 2:
					if ((object)catalog != presentationCatalog)
					{
						num = 4;
						break;
					}
					goto IL_0138;
				case 1:
					text2 = (string)obj + TraceRt.PresentationTypeName((Type)(type2.GetGenericArguments()[0]));
					num = ((!presentationIds.TryGetValue(text2, out value)) ? 18 : 14);
					break;
				case 4:
					dictionary = new Dictionary<string, int>(StringComparer.Ordinal);
					array = catalog.Split((char)(10), (StringSplitOptions)(0));
					num3 = 0;
					goto IL_0204;
				case 19:
					num = ((num3 >= text.Length) ? 5 : 17);
					break;
				case 12:
					num = ((type < 0) ? 7 : 2);
					break;
				case 10:
					presentationIds = dictionary;
					unknownPresentationId = dictionary["unknown"];
					presentationSlots = new (Type, int, int)[buffers.Length];
					presentationCatalog = catalog;
					goto IL_0138;
				case 13:
					TraceRt.Head((reference.Item2));
					if (reference.Item2 == unknownPresentationId)
					{
						num = 15;
						break;
					}
					goto IL_01a5;
				case 3:
					Array.Resize(ref presentationSlots, buffers.Length);
					goto IL_0094;
				case 20:
				{
					string text3 = array[num3];
					int num4 = text3.IndexOf((char)9);
					dictionary.Add(text3.Substring(num4 + ExprUtility.Xor((-2097817526), (-2097817525))), int.Parse(text3.Substring(0, num4), CultureInfo.InvariantCulture));
					num3 += 1;
					goto IL_0204;
				}
				case 0:
					obj = ((!(type2.GetGenericTypeDefinition().FullName == "VGame.Battle.Model.BattleWorldDispatchBuffer`1")) ? "event|" : "dispatch|");
					num = 1;
					break;
				case 11:
					reference = ref presentationSlots[type];
					type2 = buffers[type].GetType();
					if (reference.Item1 != type2)
					{
						num = 0;
						break;
					}
					goto IL_0067;
				case 6:
					num = ((num3 < array.Length) ? 20 : 10);
					break;
				case 18:
					num2 = (uint)-2128831035;
					text = text2;
					num3 = 0;
					goto IL_03ef;
				default:
					if (!TraceRt.Skip())
					{
						num = 12;
						break;
					}
					return;
				case 9:
					{
						TraceRt.Put((index));
						fArgs = ExprUtility.Add((fArgs), (1));
						return;
					}
					IL_0067:
					num = 13;
					break;
					IL_0094:
					num = 11;
					break;
					IL_0138:
					num = 16;
					break;
					IL_03ef:
					num = 19;
					break;
					IL_01a5:
					num = 9;
					break;
					IL_0204:
					num = 6;
					break;
				}
			}
		}

		private static string PresentationTypeName(Type t)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (t.IsGenericType ? 4 : 3);
					break;
				default:
					num = ((!t.IsArray) ? 0 : 2);
					break;
				case 3:
					return t.FullName;
				case 2:
					return TraceRt.PresentationTypeName((Type)(t.GetElementType())) + "[" + new string((char)(44), t.GetArrayRank() - (1)) + "]";
				case 4:
					return t.GetGenericTypeDefinition().FullName + "<" + string.Join(",", Array.ConvertAll(t.GetGenericArguments(), PresentationTypeName)) + ">";
				}
			}
		}

		static TraceRt()
		{
			string[] array = new string[5];
			array[0] = "E";
			array[1] = "W";
			array[2] = "R";
			array[3] = "D";
			array[ExprUtility.Add((2018297415), (-2018297411))] = "D_off";
			viewKinds = array;
			incidentGate = new object();
			requestedIncidentFrame = TraceRt.ParseInt((string)("TRACE_INCIDENT_FRAME"), (-1));
		}
	}
}
