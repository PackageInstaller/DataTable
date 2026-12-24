namespace Game.Base.UniScript.CanvasCore
{
	[MemoryPackable(GenerateType.Object)]
	public class UniFSM : FSM, IMemoryPackable<UniFSM>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class UniFSMFormatter : MemoryPackFormatter<UniFSM>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref UniFSM value)
			{
				UniFSM.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref UniFSM value)
			{
				UniFSM.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(UniFSM?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[NonSerialized]
		[fsHideInInspector]
		public List<ETTask> StateUpdateTask = new List<ETTask>();

		public override void OnStateEnter()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((FSM)(this)).OnStateEnter();
				((UniFSM)(this)).SetStateUpdateTask();
				return;
			}
			TraceRt.E0((ExprUtility.Xor((553278631), (993356483))));
			goto IL_0021;
		}

		public unsafe void SetStateUpdateTask()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0023;
			IL_0023:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				List<ETTask> list = default;
				PooledObject<List<ETTask>> pooledObject = ListPool<ETTask>.Get(out *(List<ETTask>*)((UIntPtr)(&list)));
				try
				{
					num = 3;
					int num3 = default;
					List<ETTask> list2 = default;
					ETTask eTTask = default;
					int num2 = default;
					List<ETTask> list4 = default;
					while (true)
					{
						List<ETTask> list5;
						ETTask eTTask2;
						List<ETTask> list3;
						switch (num)
						{
						case 1:
							((ETTask)(list[num3])).SetResult();
							num3 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_014c;
						case 8:
							list5 = list2;
							eTTask2 = eTTask;
							TraceRt.WS((136078047));
							goto IL_01e2;
						case 7:
							if (num3 < list.Count)
							{
								num = 1;
								continue;
							}
							return;
						case 9:
							list5 = list;
							eTTask2 = StateUpdateTask[num2];
							if (TraceRt.On)
							{
								eTTask = eTTask2;
								list2 = list5;
								num = 8;
								continue;
							}
							goto IL_01e2;
						case 4:
							list4.Clear();
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_014c;
						case 5:
							num = ((num2 >= StateUpdateTask.Count) ? 6 : 9);
							continue;
						case 2:
							list3 = list4;
							TraceRt.WS((44933868));
							break;
						case 6:
							list3 = StateUpdateTask;
							if (TraceRt.On)
							{
								list4 = list3;
								num = 2;
								continue;
							}
							break;
						default:
							num2 = 0;
							goto IL_0187;
						case 0:
							{
								list2.Add(eTTask);
								num2 = ExprUtility.Add((num2), (1));
								goto IL_0187;
							}
							IL_0187:
							num = 5;
							continue;
							IL_014c:
							num = 7;
							continue;
							IL_01e2:
							eTTask = eTTask2;
							list2 = list5;
							num = 0;
							continue;
						}
						list4 = list3;
						num = 4;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
			TraceRt.E0((345919749));
			goto IL_0023;
		}

		static UniFSM()
		{
			UniFSM.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<UniFSM[]>())
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<UniFSM>)(new UniFSMFormatter()));
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<UniFSM>())
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<UniFSM[]>)(new ArrayFormatter<UniFSM>()));
					return;
				}
				num = 1;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref UniFSM? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			UniFSM? obj = value;
			if (obj != null)
			{
				((Graph)(obj)).OnBeforeSerialize();
			}
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value.name);
			writer.WritePackable(in value._graphSource);
			writer.WriteUnmanaged(in value._graphId, in value._graphCurIndex, in value._nodeCurIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref UniFSM? value)
		{
			int num = 46;
			GraphSource graphSource = default;
			byte b = default;
			int graphCurIndex = default;
			int num2 = default;
			UniFSM uniFSM = default;
			int nodeCurIndex = default;
			string text = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GraphSource?*)((UIntPtr)(&graphSource)));
					if (b != 2)
					{
						num = 13;
						break;
					}
					goto IL_02cd;
				case 20:
					if (5 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0518;
				case 30:
					value._graphCurIndex = graphCurIndex;
					goto IL_054b;
				case 29:
					value._graphId = num2;
					goto IL_03d4;
				case 16:
					if (2 <= b)
					{
						num = 39;
						break;
					}
					goto IL_053f;
				case 13:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 3)
					{
						num = 28;
						break;
					}
					goto IL_02cd;
				case 7:
					if (3 <= b)
					{
						num = 37;
						break;
					}
					goto IL_05ee;
				case 2:
					value.name = text;
					goto IL_0639;
				case 37:
					value._graphId = num2;
					goto IL_05ee;
				case 8:
					num = ((value != null) ? 6 : 3);
					break;
				case 4:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					goto IL_0639;
				case 26:
				{
					UniFSM? obj = value;
					if (obj == null)
					{
						uniFSM = obj;
						num = 42;
					}
					else
					{
						uniFSM = obj;
						num = 41;
					}
					break;
				}
				case 22:
					value._nodeCurIndex = nodeCurIndex;
					goto IL_0518;
				case 38:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&nodeCurIndex)));
					if (b != 5)
					{
					}
					goto IL_02cd;
				case 32:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					graphSource = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<GraphSource>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int>(out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&graphCurIndex)), out *(int*)((UIntPtr)(&nodeCurIndex)));
					goto IL_0362;
				case 3:
					text = null;
					graphSource = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					graphCurIndex = 0;
					nodeCurIndex = 0;
					goto IL_0284;
				case 10:
					text = value.name;
					graphSource = value._graphSource;
					num2 = value._graphId;
					graphCurIndex = value._graphCurIndex;
					nodeCurIndex = value._nodeCurIndex;
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GraphSource?*)((UIntPtr)(&graphSource)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphCurIndex)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&nodeCurIndex)));
					goto IL_0500;
				case 34:
					value._nodeCurIndex = nodeCurIndex;
					goto IL_0518;
				case 39:
					value._graphSource = graphSource;
					goto IL_053f;
				case 11:
					if (5 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0518;
				case 5:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_03d4;
				case 12:
					if (4 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0733;
				case 43:
					value = null;
					goto IL_0518;
				case 18:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphCurIndex)));
					if (b != 4)
					{
						num = 38;
						break;
					}
					goto IL_02cd;
				case 23:
					value.name = text;
					value._graphSource = graphSource;
					value._graphId = num2;
					value._graphCurIndex = graphCurIndex;
					value._nodeCurIndex = nodeCurIndex;
					goto IL_0518;
				case 40:
					value = new UniFSM();
					num = (MemoryPackSerializer.release ? 45 : 4);
					break;
				case 9:
					num = ((value == null) ? 32 : 10);
					break;
				case 24:
					if (value == null)
					{
						goto IL_0362;
					}
					goto IL_0500;
				case 31:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 3)
					{
						num = 18;
						break;
					}
					goto IL_02cd;
				case 35:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(UniFSM)), ((b2)), ((b)));
					goto IL_0518;
				case 21:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 1;
						break;
					}
					goto IL_02cd;
				case 42:
					return;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 43;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 5 : 5);
					num = 25;
					break;
				case 6:
					text = value.name;
					graphSource = value._graphSource;
					num2 = value._graphId;
					graphCurIndex = value._graphCurIndex;
					nodeCurIndex = value._nodeCurIndex;
					goto IL_0284;
				case 17:
					if (4 <= b)
					{
						num = 30;
						break;
					}
					goto IL_054b;
				case 0:
					num = ((b <= b2) ? 8 : 35);
					break;
				case 14:
					value.name = text;
					goto IL_01e4;
				case 44:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&nodeCurIndex)));
					_ = 5;
					goto IL_02cd;
				case 33:
					value._graphSource = graphSource;
					goto IL_017e;
				case 36:
					value._graphCurIndex = graphCurIndex;
					goto IL_0733;
				case 28:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphCurIndex)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 44;
						break;
					}
					goto IL_02cd;
				case 25:
					b2 = (byte)num3;
					num = ((b != b2) ? 0 : 9);
					break;
				case 45:
					if ((1) <= b)
					{
						num = 14;
						break;
					}
					goto IL_01e4;
				case 27:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 15;
						break;
					}
					goto IL_02cd;
				case 1:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GraphSource?*)((UIntPtr)(&graphSource)));
					if (b != 2)
					{
						num = 31;
						break;
					}
					goto IL_02cd;
				case 19:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_017e;
				case 41:
					{
						((Graph)(uniFSM)).OnAfterMemoryPackDeserialize();
						return;
					}
					IL_0284:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 27 : 21);
						break;
					}
					goto IL_02cd;
					IL_053f:
					num = 7;
					break;
					IL_0362:
					num = 40;
					break;
					IL_017e:
					num = 5;
					break;
					IL_01e4:
					num = 19;
					break;
					IL_03d4:
					num = 17;
					break;
					IL_054b:
					num = 11;
					break;
					IL_0639:
					num = 16;
					break;
					IL_02cd:
					num = 24;
					break;
					IL_05ee:
					num = 12;
					break;
					IL_0733:
					num = 20;
					break;
					IL_0518:
					num = 26;
					break;
					IL_0500:
					num = 23;
					break;
				}
			}
		}
	}
}
