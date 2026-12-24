namespace VGame.Battle.Model
{
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	public class BuffGraph : FlowGraph, IMemoryPackable<BuffGraph>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class BuffGraphFormatter : MemoryPackFormatter<BuffGraph>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BuffGraph value)
			{
				BuffGraph.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref BuffGraph value)
			{
				VGame.Battle.Model.BuffGraph.Deserialize(ref reader, ref value);
			}
		}

		public SimpleBuff buff;

		public override bool UseBinary => (byte)(1) != 0;

		public static BuffGraph CreateDefault()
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
				return JSONSerializer.Deserialize<VGame.Battle.Model.BuffGraph>((string)("{\"graphSource\":{}}"));
			}
			TraceRt.E0((272169851));
			goto IL_0029;
		}

		static BuffGraph()
		{
			VGame.Battle.Model.BuffGraph.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2440_default;
			__obf_state_2440_default:
				if (!MemoryPackFormatterProvider.IsRegistered<VGame.Battle.Model.BuffGraph>())
				{
					goto __obf_state_2440_0;
				}
				goto IL_0045;
			__obf_state_2440_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<VGame.Battle.Model.BuffGraph[]>)(new ArrayFormatter<BuffGraph>()));
				return;
			__obf_state_2440_2:
				if (!MemoryPackFormatterProvider.IsRegistered<VGame.Battle.Model.BuffGraph[]>())
				{
					goto __obf_state_2440_1;
				}
				return;
			__obf_state_2440_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<VGame.Battle.Model.BuffGraph>)(new BuffGraphFormatter()));
					goto IL_0045;
				}
			IL_0045:
				goto __obf_state_2440_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BuffGraph? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			BuffGraph? obj = value;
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref BuffGraph? value)
		{
			int num = 16;
			GraphSource graphSource = default;
			byte b = default;
			int num3 = default;
			int graphCurIndex = default;
			int nodeCurIndex = default;
			BuffGraph buffGraph = default;
			byte b2 = default;
			int num2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref graphSource);
					if (b != 2)
					{
						num = 28;
						break;
					}
					goto IL_02d1;
				case 27:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					graphSource = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<GraphSource>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int>(out num3, out graphCurIndex, out nodeCurIndex);
					goto IL_00db;
				case 3:
				{
					BuffGraph? obj = value;
					if (obj == null)
					{
						buffGraph = obj;
						num = 9;
					}
					else
					{
						buffGraph = obj;
						num = 43;
					}
					break;
				}
				case 2:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 40;
						break;
					}
					goto IL_0486;
				case 29:
					if ((1) <= b)
					{
						num = 22;
						break;
					}
					goto IL_0222;
				case 25:
					if (3 <= b)
					{
						num = 36;
						break;
					}
					goto IL_03e7;
				case 36:
					value._graphId = num3;
					goto IL_03e7;
				case 4:
					if (value == null)
					{
						goto IL_00db;
					}
					goto IL_0271;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 3)
					{
						num = 23;
						break;
					}
					goto IL_02d1;
				case 31:
					value._graphId = num3;
					goto IL_06bb;
				case 15:
					value._graphSource = graphSource;
					goto IL_02bd;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_02d1;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out nodeCurIndex);
					if (b != 5)
					{
					}
					goto IL_02d1;
				case 11:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 17;
						break;
					}
					goto IL_02d1;
				case 42:
					num = ((value != null) ? 18 : 27);
					break;
				case 37:
					value = null;
					goto IL_042e;
				case 41:
					if (4 <= b)
					{
						num = 12;
						break;
					}
					goto IL_03db;
				case 14:
					value._graphSource = graphSource;
					goto IL_04c4;
				case 12:
					value._graphCurIndex = graphCurIndex;
					goto IL_03db;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out graphCurIndex);
					if (b != 4)
					{
						num = 34;
						break;
					}
					goto IL_02d1;
				case 33:
					value._nodeCurIndex = nodeCurIndex;
					goto IL_042e;
				case 44:
					num = ((value == null) ? 32 : 45);
					break;
				case 8:
					if (3 <= b)
					{
						num = 31;
						break;
					}
					goto IL_06bb;
				case 9:
					return;
				case 22:
					value.name = text;
					goto IL_0222;
				case 1:
					value = new BuffGraph();
					num = ((!MemoryPackSerializer.release) ? 2 : 29);
					break;
				case 45:
					text = value.name;
					graphSource = value._graphSource;
					num3 = value._graphId;
					graphCurIndex = value._graphCurIndex;
					nodeCurIndex = value._nodeCurIndex;
					goto IL_0666;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref graphSource);
					if (b != 2)
					{
						num = 20;
						break;
					}
					goto IL_02d1;
				case 35:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(BuffGraph)), ((b2)), ((b)));
					goto IL_042e;
				case 40:
					value.name = text;
					goto IL_0486;
				case 24:
					b2 = (byte)num2;
					num = ((b != b2) ? 6 : 42);
					break;
				case 18:
					text = value.name;
					graphSource = value._graphSource;
					num3 = value._graphId;
					graphCurIndex = value._graphCurIndex;
					nodeCurIndex = value._nodeCurIndex;
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref graphSource);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out graphCurIndex);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out nodeCurIndex);
					goto IL_0271;
				case 46:
					value._graphCurIndex = graphCurIndex;
					goto IL_0216;
				case 32:
					text = null;
					graphSource = null;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					graphCurIndex = 0;
					nodeCurIndex = 0;
					goto IL_0666;
				case 5:
					if (2 <= b)
					{
						num = 15;
						break;
					}
					goto IL_02bd;
				case 13:
					value.name = text;
					value._graphSource = graphSource;
					value._graphId = num3;
					value._graphCurIndex = graphCurIndex;
					value._nodeCurIndex = nodeCurIndex;
					goto IL_042e;
				case 39:
					if (5 <= b)
					{
						num = 38;
						break;
					}
					goto IL_042e;
				case 19:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_042e;
				case 6:
					num = ((b <= b2) ? 44 : 35);
					break;
				case 38:
					value._nodeCurIndex = nodeCurIndex;
					goto IL_042e;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out nodeCurIndex);
					_ = 5;
					goto IL_02d1;
				case 21:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 0;
						break;
					}
					goto IL_02d1;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out graphCurIndex);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 30;
						break;
					}
					goto IL_02d1;
				case 26:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 46;
						break;
					}
					goto IL_0216;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 37;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 5 : 5);
					num = 24;
					break;
				case 7:
					if (2 <= b)
					{
						num = 14;
						break;
					}
					goto IL_04c4;
				case 43:
					{
						((Graph)(buffGraph)).OnAfterMemoryPackDeserialize();
						return;
					}
					IL_0222:
					num = 5;
					break;
					IL_03db:
					num = 19;
					break;
					IL_042e:
					num = 3;
					break;
					IL_00db:
					num = 1;
					break;
					IL_0486:
					num = 7;
					break;
					IL_02bd:
					num = 25;
					break;
					IL_0216:
					num = 39;
					break;
					IL_06bb:
					num = 41;
					break;
					IL_0666:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 11 : 21);
						break;
					}
					goto IL_02d1;
					IL_0271:
					num = 13;
					break;
					IL_02d1:
					num = 4;
					break;
					IL_03e7:
					num = 26;
					break;
					IL_04c4:
					num = 8;
					break;
				}
			}
		}
	}
}
