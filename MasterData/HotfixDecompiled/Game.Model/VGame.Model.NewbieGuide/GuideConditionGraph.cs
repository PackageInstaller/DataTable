namespace VGame.Model.NewbieGuide
{
	[MemoryPackable(GenerateType.Object)]
	public class GuideConditionGraph : GuideGraph, IMemoryPackable<GuideConditionGraph>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GuideConditionGraphFormatter : MemoryPackFormatter<GuideConditionGraph>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideConditionGraph value)
			{
				GuideConditionGraph.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideConditionGraph value)
			{
				GuideConditionGraph.Deserialize(ref reader, ref value);
			}
		}

		static GuideConditionGraph()
		{
			GuideConditionGraph.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1237_default;
			__obf_state_1237_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideConditionGraph[]>)(new ArrayFormatter<GuideConditionGraph>()));
				return;
			__obf_state_1237_2:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideConditionGraph[]>())
				{
					goto __obf_state_1237_1;
				}
				return;
			__obf_state_1237_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideConditionGraph>())
				{
					goto __obf_state_1237_0;
				}
				goto IL_0037;
			__obf_state_1237_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideConditionGraph>)(new GuideConditionGraphFormatter()));
					goto IL_0037;
				}
			IL_0037:
				goto __obf_state_1237_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideConditionGraph? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			GuideConditionGraph? obj = value;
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideConditionGraph? value)
		{
			int num = 17;
			byte b = default;
			int nodeCurIndex = default;
			int num2 = default;
			GraphSource graphSource = default;
			int graphCurIndex = default;
			byte b2 = default;
			int num3 = default;
			GuideConditionGraph guideConditionGraph = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					if ((1) <= b)
					{
						num = 26;
						break;
					}
					goto IL_0106;
				case 26:
					value.name = text;
					goto IL_0106;
				case 45:
					value._nodeCurIndex = nodeCurIndex;
					goto IL_00fa;
				case 37:
					if (4 <= b)
					{
						num = 11;
						break;
					}
					goto IL_024e;
				case 25:
					value = null;
					goto IL_00fa;
				case 13:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_069e;
				case 1:
					value = new GuideConditionGraph();
					num = (MemoryPackSerializer.release ? 23 : 16);
					break;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 3)
					{
						num = 6;
						break;
					}
					goto IL_0686;
				case 32:
					value.name = text;
					goto IL_0716;
				case 35:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					graphSource = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<GraphSource>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int>(out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&graphCurIndex)), out *(int*)((UIntPtr)(&nodeCurIndex)));
					goto IL_070a;
				case 44:
					if (3 <= b)
					{
						num = 3;
						break;
					}
					goto IL_03ac;
				case 8:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 40;
						break;
					}
					goto IL_0686;
				case 20:
					b2 = (byte)num3;
					num = ((b != b2) ? 33 : 36);
					break;
				case 9:
					value._graphId = num2;
					goto IL_069e;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&nodeCurIndex)));
					_ = 5;
					goto IL_0686;
				case 33:
					num = ((b > b2) ? 4 : 22);
					break;
				case 42:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 18;
						break;
					}
					goto IL_0686;
				case 28:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 10;
						break;
					}
					goto IL_05a4;
				case 23:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 32;
						break;
					}
					goto IL_0716;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GraphSource?*)((UIntPtr)(&graphSource)));
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_0686;
				case 11:
					value._graphCurIndex = graphCurIndex;
					goto IL_024e;
				case 22:
					num = ((value == null) ? 12 : 19);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = (MemoryPackSerializer.release ? 5 : 5);
						num = 20;
					}
					else
					{
						num = 25;
					}
					break;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GraphSource?*)((UIntPtr)(&graphSource)));
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_0686;
				case 38:
					value.name = text;
					value._graphSource = graphSource;
					value._graphId = num2;
					value._graphCurIndex = graphCurIndex;
					value._nodeCurIndex = nodeCurIndex;
					goto IL_00fa;
				case 14:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_067a;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(GuideConditionGraph)), ((b2)), ((b)));
					goto IL_00fa;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 3)
					{
						num = 27;
						break;
					}
					goto IL_0686;
				case 46:
				{
					GuideConditionGraph? obj = value;
					if (obj == null)
					{
						guideConditionGraph = obj;
						num = 21;
					}
					else
					{
						guideConditionGraph = obj;
						num = 29;
					}
					break;
				}
				case 19:
					text = value.name;
					graphSource = value._graphSource;
					num2 = value._graphId;
					graphCurIndex = value._graphCurIndex;
					nodeCurIndex = value._nodeCurIndex;
					goto IL_01fd;
				case 2:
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
					goto IL_064b;
				case 43:
					if (5 <= b)
					{
						num = 39;
						break;
					}
					goto IL_00fa;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphCurIndex)));
					if (b != 4)
					{
						num = 15;
						break;
					}
					goto IL_0686;
				case 3:
					value._graphId = num2;
					goto IL_03ac;
				case 7:
					if (5 <= b)
					{
						num = 45;
						break;
					}
					goto IL_00fa;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&nodeCurIndex)));
					if (b != 5)
					{
					}
					goto IL_0686;
				case 21:
					return;
				case 31:
					value._graphSource = graphSource;
					goto IL_0374;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphCurIndex)));
					if (b != 4)
					{
						num = 41;
						break;
					}
					goto IL_0686;
				case 34:
					if (value != null)
					{
						goto IL_064b;
					}
					goto IL_070a;
				case 39:
					value._nodeCurIndex = nodeCurIndex;
					goto IL_00fa;
				case 30:
					if (2 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0374;
				case 5:
					value._graphSource = graphSource;
					goto IL_067a;
				case 12:
					text = null;
					graphSource = null;
					num2 = 0;
					graphCurIndex = 0;
					nodeCurIndex = 0;
					goto IL_01fd;
				case 36:
					num = ((value != null) ? 2 : 35);
					break;
				case 10:
					value._graphCurIndex = graphCurIndex;
					goto IL_05a4;
				case 29:
					{
						((Graph)(guideConditionGraph)).OnAfterMemoryPackDeserialize();
						return;
					}
					IL_0374:
					num = 13;
					break;
					IL_069e:
					num = 28;
					break;
					IL_064b:
					num = 38;
					break;
					IL_01fd:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 42 : 8);
						break;
					}
					goto IL_0686;
					IL_0106:
					num = 14;
					break;
					IL_024e:
					num = 7;
					break;
					IL_067a:
					num = 44;
					break;
					IL_03ac:
					num = 37;
					break;
					IL_070a:
					num = 1;
					break;
					IL_0716:
					num = 30;
					break;
					IL_0686:
					num = 34;
					break;
					IL_00fa:
					num = 46;
					break;
					IL_05a4:
					num = 43;
					break;
				}
			}
		}
	}
}
