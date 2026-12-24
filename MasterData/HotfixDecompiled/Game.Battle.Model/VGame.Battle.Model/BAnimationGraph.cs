namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class BAnimationGraph : FlowGraph, IMemoryPackable<BAnimationGraph>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class BAnimationGraphFormatter : MemoryPackFormatter<BAnimationGraph>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BAnimationGraph value)
			{
				BAnimationGraph.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref BAnimationGraph value)
			{
				BAnimationGraph.Deserialize(ref reader, ref value);
			}
		}

		public int storyID;

		public override bool UseBinary => (byte)(1) != 0;

		public static BAnimationGraph CreateDefault()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return JSONSerializer.Deserialize<BAnimationGraph>((string)("{\"graphSource\":{}}"));
			}
			TraceRt.E0((34622597));
			goto IL_0029;
		}

		static BAnimationGraph()
		{
			BAnimationGraph.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2448_default;
			__obf_state_2448_default:
				if (!MemoryPackFormatterProvider.IsRegistered<BAnimationGraph>())
				{
					goto __obf_state_2448_1;
				}
				goto IL_0064;
			__obf_state_2448_2:
				if (!MemoryPackFormatterProvider.IsRegistered<BAnimationGraph[]>())
				{
					goto __obf_state_2448_3;
				}
				return;
			__obf_state_2448_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<BAnimationGraph>)(new BAnimationGraphFormatter()));
				goto IL_0064;
			__obf_state_2448_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<BAnimationGraph[]>)(new ArrayFormatter<BAnimationGraph>()));
					return;
				}
			IL_0064:
				goto __obf_state_2448_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BAnimationGraph? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			BAnimationGraph? obj = value;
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref BAnimationGraph? value)
		{
			int num = 35;
			GraphSource graphSource = default;
			int num2 = default;
			int graphCurIndex = default;
			int nodeCurIndex = default;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			BAnimationGraph bAnimationGraph = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 43:
					text = value.name;
					graphSource = value._graphSource;
					num2 = value._graphId;
					graphCurIndex = value._graphCurIndex;
					nodeCurIndex = value._nodeCurIndex;
					goto IL_012c;
				case 39:
					if (5 <= b)
					{
						num = 9;
						break;
					}
					goto IL_047b;
				case 44:
					value._graphSource = graphSource;
					goto IL_03f4;
				case 18:
					text = null;
					graphSource = null;
					num2 = 0;
					graphCurIndex = 0;
					nodeCurIndex = 0;
					goto IL_012c;
				case 24:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_02ea;
				case 38:
					value._nodeCurIndex = nodeCurIndex;
					goto IL_047b;
				case 42:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					graphSource = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<GraphSource>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int>(out num2, out graphCurIndex, out nodeCurIndex);
					goto IL_0676;
				case 9:
					value._nodeCurIndex = nodeCurIndex;
					goto IL_047b;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(BAnimationGraph)), ((b2)), ((b)));
					goto IL_047b;
				case 19:
					value._graphId = num2;
					goto IL_0682;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 1;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 5 : 5);
					num = 20;
					break;
				case 30:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_068e;
				case 10:
				{
					BAnimationGraph? obj = value;
					if (obj == null)
					{
						bAnimationGraph = obj;
						num = 4;
					}
					else
					{
						bAnimationGraph = obj;
						num = 0;
					}
					break;
				}
				case 29:
					if (3 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0150;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 3)
					{
						num = 31;
						break;
					}
					goto IL_0305;
				case 20:
					b2 = (byte)num3;
					num = ((b == b2) ? 41 : 46);
					break;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out graphCurIndex);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 21;
						break;
					}
					goto IL_0305;
				case 16:
					value._graphCurIndex = graphCurIndex;
					goto IL_0651;
				case 33:
					value._graphSource = graphSource;
					goto IL_02ea;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref graphSource);
					if (b != 2)
					{
						num = 28;
						break;
					}
					goto IL_0305;
				case 8:
					value._graphCurIndex = graphCurIndex;
					goto IL_05cc;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out graphCurIndex);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 45;
						break;
					}
					goto IL_0305;
				case 17:
					num = ((value != null) ? 43 : 18);
					break;
				case 7:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 16;
						break;
					}
					goto IL_0651;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 3)
					{
						num = 27;
						break;
					}
					goto IL_0305;
				case 40:
					if (value != null)
					{
						goto IL_053b;
					}
					goto IL_0676;
				case 1:
					value = null;
					goto IL_047b;
				case 32:
					value._graphId = num2;
					goto IL_0150;
				case 13:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 22;
						break;
					}
					goto IL_0305;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out nodeCurIndex);
					if (b != 5)
					{
					}
					goto IL_0305;
				case 14:
					value.name = text;
					goto IL_068e;
				case 15:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 8;
						break;
					}
					goto IL_05cc;
				case 5:
					value = new BAnimationGraph();
					num = (MemoryPackSerializer.release ? 30 : 26);
					break;
				case 3:
					text = value.name;
					graphSource = value._graphSource;
					num2 = value._graphId;
					graphCurIndex = value._graphCurIndex;
					nodeCurIndex = value._nodeCurIndex;
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref graphSource);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out graphCurIndex);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out nodeCurIndex);
					goto IL_053b;
				case 25:
					value.name = text;
					goto IL_0705;
				case 12:
					if (2 <= b)
					{
						num = 44;
						break;
					}
					goto IL_03f4;
				case 41:
					num = ((value != null) ? 3 : 42);
					break;
				case 26:
					if ((1) <= b)
					{
						num = 25;
						break;
					}
					goto IL_0705;
				case 4:
					return;
				case 11:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 36;
						break;
					}
					goto IL_0305;
				case 46:
					num = ((b <= b2) ? 17 : 6);
					break;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out nodeCurIndex);
					_ = 5;
					goto IL_0305;
				case 37:
					value.name = text;
					value._graphSource = graphSource;
					value._graphId = num2;
					value._graphCurIndex = graphCurIndex;
					value._nodeCurIndex = nodeCurIndex;
					goto IL_047b;
				case 34:
					if (5 <= b)
					{
						num = 38;
						break;
					}
					goto IL_047b;
				case 23:
					if (3 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0682;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref graphSource);
					if (b != 2)
					{
						num = 2;
						break;
					}
					goto IL_0305;
				case 0:
					{
						((Graph)(bAnimationGraph)).OnAfterMemoryPackDeserialize();
						return;
					}
					IL_012c:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 11 : 13);
						break;
					}
					goto IL_0305;
					IL_0150:
					num = 15;
					break;
					IL_02ea:
					num = 29;
					break;
					IL_068e:
					num = 24;
					break;
					IL_0705:
					num = 12;
					break;
					IL_03f4:
					num = 23;
					break;
					IL_047b:
					num = 10;
					break;
					IL_053b:
					num = 37;
					break;
					IL_0305:
					num = 40;
					break;
					IL_0682:
					num = 7;
					break;
					IL_05cc:
					num = 34;
					break;
					IL_0651:
					num = 39;
					break;
					IL_0676:
					num = 5;
					break;
				}
			}
		}
	}
}
