namespace VGame.Model.NewbieGuide
{
	[MemoryPackable(GenerateType.Object)]
	public class GuideFlowGraph : GuideGraph, IMemoryPackable<GuideFlowGraph>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GuideFlowGraphFormatter : MemoryPackFormatter<GuideFlowGraph>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideFlowGraph value)
			{
				GuideFlowGraph.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideFlowGraph value)
			{
				GuideFlowGraph.Deserialize(ref reader, ref value);
			}
		}

		[fsIgnore]
		[MemoryPackIgnore]
		public int StartNodeId;

		static GuideFlowGraph()
		{
			GuideFlowGraph.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1238_default;
			__obf_state_1238_0:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideFlowGraph[]>())
				{
					goto __obf_state_1238_1;
				}
				return;
			__obf_state_1238_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideFlowGraph[]>)(new ArrayFormatter<GuideFlowGraph>()));
				return;
			__obf_state_1238_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideFlowGraph>())
				{
					goto __obf_state_1238_3;
				}
				goto IL_002c;
			__obf_state_1238_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideFlowGraph>)(new GuideFlowGraphFormatter()));
					goto IL_002c;
				}
			IL_002c:
				goto __obf_state_1238_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideFlowGraph? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			GuideFlowGraph? obj = value;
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideFlowGraph? value)
		{
			int num = 1;
			int nodeCurIndex = default;
			byte b = default;
			GraphSource graphSource = default;
			int num2 = default;
			int graphCurIndex = default;
			byte b2 = default;
			int num3 = default;
			GuideFlowGraph guideFlowGraph = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&nodeCurIndex)));
					if (b != 5)
					{
					}
					goto IL_04a4;
				case 34:
					value = null;
					goto IL_04fb;
				case 11:
					text = value.name;
					graphSource = value._graphSource;
					num2 = value._graphId;
					graphCurIndex = value._graphCurIndex;
					nodeCurIndex = value._nodeCurIndex;
					goto IL_02fe;
				case 25:
					value.name = text;
					value._graphSource = graphSource;
					value._graphId = num2;
					value._graphCurIndex = graphCurIndex;
					value._nodeCurIndex = nodeCurIndex;
					goto IL_04fb;
				case 3:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_04fb;
				case 9:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(GuideFlowGraph)), ((b2)), ((b)));
					goto IL_04fb;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 34;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 5 : 5);
					num = 20;
					break;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphCurIndex)));
					if (b != 4)
					{
						num = 43;
						break;
					}
					goto IL_04a4;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 3)
					{
						num = 38;
						break;
					}
					goto IL_04a4;
				case 35:
					value._graphId = num2;
					goto IL_03c7;
				case 26:
					value._graphCurIndex = graphCurIndex;
					goto IL_017a;
				case 24:
					if (5 <= b)
					{
						num = 15;
						break;
					}
					goto IL_04fb;
				case 36:
					text = null;
					graphSource = null;
					num2 = 0;
					graphCurIndex = 0;
					nodeCurIndex = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02fe;
				case 42:
					if (value == null)
					{
						goto IL_01c5;
					}
					goto IL_0566;
				case 30:
					value = new GuideFlowGraph();
					num = ((!MemoryPackSerializer.release) ? 13 : 10);
					break;
				case 17:
					value.name = text;
					goto IL_05fa;
				case 15:
					value._nodeCurIndex = nodeCurIndex;
					goto IL_04fb;
				case 27:
					num = ((b > b2) ? 9 : 23);
					break;
				case 13:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 37;
						break;
					}
					goto IL_044a;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&nodeCurIndex)));
					_ = 5;
					goto IL_04a4;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GraphSource?*)((UIntPtr)(&graphSource)));
					if (b != 2)
					{
						num = 41;
						break;
					}
					goto IL_04a4;
				case 0:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					graphSource = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<GraphSource>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int>(out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&graphCurIndex)), out *(int*)((UIntPtr)(&nodeCurIndex)));
					goto IL_01c5;
				case 21:
				{
					GuideFlowGraph? obj = value;
					if (obj == null)
					{
						guideFlowGraph = obj;
						num = 12;
					}
					else
					{
						guideFlowGraph = obj;
						num = 39;
					}
					break;
				}
				case 40:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 14;
						break;
					}
					goto IL_04a4;
				case 33:
					value._nodeCurIndex = nodeCurIndex;
					goto IL_04fb;
				case 29:
					value._graphSource = graphSource;
					goto IL_0724;
				case 20:
					b2 = (byte)num3;
					num = ((b == b2) ? 19 : 27);
					break;
				case 45:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_022a;
				case 4:
					value._graphId = num2;
					goto IL_022a;
				case 18:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0724;
				case 16:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_03c7;
				case 12:
					return;
				case 2:
					value._graphCurIndex = graphCurIndex;
					goto IL_0431;
				case 46:
					text = value.name;
					graphSource = value._graphSource;
					num2 = value._graphId;
					graphCurIndex = value._graphCurIndex;
					nodeCurIndex = value._nodeCurIndex;
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GraphSource?*)((UIntPtr)(&graphSource)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphCurIndex)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&nodeCurIndex)));
					goto IL_0566;
				case 37:
					value.name = text;
					goto IL_044a;
				case 19:
					num = ((value == null) ? 0 : 46);
					break;
				case 28:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 2;
						break;
					}
					goto IL_0431;
				case 8:
					if (4 <= b)
					{
						num = 26;
						break;
					}
					goto IL_017a;
				case 10:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 17;
						break;
					}
					goto IL_05fa;
				case 7:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 44;
						break;
					}
					goto IL_04a4;
				case 22:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0315;
				case 23:
					num = ((value == null) ? 36 : 11);
					break;
				case 5:
					value._graphSource = graphSource;
					goto IL_0315;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 3)
					{
						num = 31;
						break;
					}
					goto IL_04a4;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphCurIndex)));
					if (b != 4)
					{
						num = 6;
						break;
					}
					goto IL_04a4;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GraphSource?*)((UIntPtr)(&graphSource)));
					if (b != 2)
					{
						num = 32;
						break;
					}
					goto IL_04a4;
				case 39:
					{
						((Graph)(guideFlowGraph)).OnAfterMemoryPackDeserialize();
						return;
					}
					IL_05fa:
					num = 22;
					break;
					IL_04fb:
					num = 21;
					break;
					IL_0315:
					num = 16;
					break;
					IL_0566:
					num = 25;
					break;
					IL_01c5:
					num = 30;
					break;
					IL_0431:
					num = 3;
					break;
					IL_017a:
					num = 24;
					break;
					IL_03c7:
					num = 28;
					break;
					IL_022a:
					num = 8;
					break;
					IL_0724:
					num = 45;
					break;
					IL_02fe:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 7 : 40);
						break;
					}
					goto IL_04a4;
					IL_044a:
					num = 18;
					break;
					IL_04a4:
					num = 42;
					break;
				}
			}
		}
	}
}
