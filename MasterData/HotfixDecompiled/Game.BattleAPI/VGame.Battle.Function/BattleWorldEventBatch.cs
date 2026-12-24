namespace VGame.Battle.Function
{
	internal sealed class BattleWorldEventBatch
	{
		private struct Entry
		{
			public int Type;

			public int Index;
		}

		private BattleWorldEventBuffer[] buffers = new BattleWorldEventBuffer[16];

		private Entry[] entries = new Entry[64];

		private PresentationCommand[] commands = new PresentationCommand[16];

		private int commandCount;

		public int Count { get; private set; }

		public IBattlePresentationBlock Block { get; set; }

		public bool IsEmpty
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((BattleWorldEventBatch)(this)).Block == null;
					case 2:
						return (byte)(0) != 0;
					}
					num = ((((BattleWorldEventBatch)(this)).Count != 0) ? 2 : 1);
				}
			}
		}

		public long CommitSequence { get; set; }

		public long Tick { get; set; }

		public int CommandCount => commandCount;

		public bool HasSceneEvents { get; private set; }

		public ref readonly PresentationCommand CommandAt(int index)
		{
			return ref commands[index];
		}

		public void Add<T>(in T evt) where T : struct
		{
			int id = BattleWorldEventType<T>.Id;
			if (id >= buffers.Length)
			{
				Array.Resize(ref buffers, Math.Max(id + (1), buffers.Length * 2));
			}
			BattleWorldEventBuffer<T> battleWorldEventBuffer = buffers[id] as BattleWorldEventBuffer<T>;
			if (battleWorldEventBuffer == null)
			{
				battleWorldEventBuffer = new BattleWorldEventBuffer<T>();
				buffers[id] = battleWorldEventBuffer;
			}
			((BattleWorldEventBatch)(this)).AddEntry((id), (battleWorldEventBuffer.Add(in evt)));
			((BattleWorldEventBatch)(this)).HasSceneEvents = (((byte)(1))) != 0;
		}

		public void AddDispatch<T>(EventDispatcher target, int viewId, in T evt)
		{
			int id = BattleWorldDispatchType<T>.Id;
			if (id >= buffers.Length)
			{
				Array.Resize(ref buffers, Math.Max(id + (1), buffers.Length * 2));
			}
			BattleWorldDispatchBuffer<T> battleWorldDispatchBuffer = buffers[id] as BattleWorldDispatchBuffer<T>;
			if (battleWorldDispatchBuffer == null)
			{
				battleWorldDispatchBuffer = new BattleWorldDispatchBuffer<T>();
				buffers[id] = battleWorldDispatchBuffer;
			}
			((BattleWorldEventBatch)(this)).AddEntry((id), (battleWorldDispatchBuffer.Add(target, viewId, in evt)));
		}

		public void AddCommand(in PresentationCommand command)
		{
						goto __obf_state_74_default;
			__obf_state_74_1:
				Array.Resize(ref commands, commandCount * 2);
				goto IL_001a;
			__obf_state_74_default:
				if (commandCount == commands.Length)
				{
					goto __obf_state_74_1;
				}
				goto IL_001a;
			__obf_state_74_2:
				{
					commands[commandCount] = command;
					int num2 = -1;
					int num3 = commandCount;
					commandCount = num3 + (1);
					((BattleWorldEventBatch)(this)).AddEntry((num2), (num3));
					return;
				}
			IL_001a:
				goto __obf_state_74_2;


		}

		public unsafe void Replay(Scene scene, IBattleLogService log)
		{
			int num = 1;
			int num2 = default;
			Exception ex2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					goto IL_0131;
				case 0:
					{
						Entry entry = entries[num2];
						try
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 0:
									((BattleWorldEventBuffer)(buffers[entry.Type])).Publish((Scene)(scene), (entry.Index));
									break;
								default:
									num = ((entry.Type < 0) ? 1 : 0);
									continue;
								case 1:
									((PresentationCommand*)((nint)Unsafe.AsPointer(ref commands[entry.Index])))->Execute();
									break;
								}
								break;
							}
						}
						catch (Exception ex)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									((IBattleLogService)(log)).Error((string)(ZString.Concat((string)("Battle presentation replay failed: "), (Exception)(ex2))));
									break;
								default:
									ex2 = ex;
									if (log != null)
									{
										num = 1;
										continue;
									}
									break;
								}
								break;
							}
						}
						num = 0;
						goto IL_0121;
					}
					IL_0121:
					switch (num)
					{
					case 1:
						if (num2 >= ((BattleWorldEventBatch)(this)).Count)
						{
							return;
						}
						goto end_IL_0007;
					}
					num2 += 1;
					goto IL_0131;
					IL_0131:
					num = 1;
					goto IL_0121;
					end_IL_0007:
					break;
				}
				num = 0;
			}
		}

		public void Clear()
		{
			int num = 6;
			int num2 = default;
			BattleWorldEventBuffer battleWorldEventBuffer = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					BattleWorldEventBuffer obj = buffers[num2];
					if (obj == null)
					{
						battleWorldEventBuffer = obj;
						num = 4;
					}
					else
					{
						battleWorldEventBuffer = obj;
						num = 0;
					}
					break;
				}
				case 0:
					((BattleWorldEventBuffer)(battleWorldEventBuffer)).Clear();
					goto case 4;
				case 4:
					num = 3;
					break;
				case 5:
					num = ((num2 >= buffers.Length) ? 1 : 2);
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_003f;
				case 3:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_003f;
				case 1:
					{
						Array.Clear(commands, 0, commandCount);
						commandCount = 0;
						((BattleWorldEventBatch)(this)).HasSceneEvents = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
						((BattleWorldEventBatch)(this)).Block = (IBattlePresentationBlock)(null);
						((BattleWorldEventBatch)(this)).Count = (0);
						((BattleWorldEventBatch)(this)).CommitSequence = (0);
						((BattleWorldEventBatch)(this)).Tick = (0);
						return;
					}
					IL_003f:
					num = 5;
					break;
				}
			}
		}

		private void AddEntry(int type, int index)
		{
						goto __obf_state_75_default;
			__obf_state_75_default:
				if (((BattleWorldEventBatch)(this)).Count == entries.Length)
				{
					goto __obf_state_75_0;
				}
				goto IL_005f;
			__obf_state_75_0:
				Array.Resize(ref entries, ((BattleWorldEventBatch)(this)).Count * 2);
				goto IL_005f;
			__obf_state_75_2:
				{
					Entry[] array = entries;
					int num2 = ((BattleWorldEventBatch)(this)).Count;
					((BattleWorldEventBatch)(this)).Count = (num2 + ExprUtility.Xor((-2097817526), (-2097817525)));
					array[num2] = new Entry
					{
						Type = type,
						Index = index
					};
					return;
				}
			IL_005f:
				goto __obf_state_75_2;


		}
	}
}
