namespace VGame.Model.NewbieGuide
{
	[MemoryPackable(GenerateType.Object)]
	public class GuideInfo : IMemoryPackable<GuideInfo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GuideInfoFormatter : MemoryPackFormatter<GuideInfo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideInfo value)
			{
				GuideInfo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideInfo value)
			{
				GuideInfo.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("guideId")]
		[MemoryPackOrder(0)]
		public int guideId;

		[fsSerializeAs("desc")]
		[MemoryPackOrder(1)]
		public string desc;

		[fsSerializeAs("conditionGraph")]
		[MemoryPackOrder(2)]
		public GuideConditionGraph conditionGraph;

		[fsSerializeAs("flowGraph")]
		[MemoryPackOrder(3)]
		public GuideFlowGraph flowGraph;

		[fsIgnore]
		[MemoryPackIgnore]
		public int dirty;

		static GuideInfo()
		{
			GuideInfo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1239_default;
			__obf_state_1239_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideInfo>)(new GuideInfoFormatter()));
				goto IL_001e;
			__obf_state_1239_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideInfo>())
				{
					goto __obf_state_1239_3;
				}
				goto IL_001e;
			__obf_state_1239_0:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideInfo[]>())
				{
					goto __obf_state_1239_1;
				}
				return;
			__obf_state_1239_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideInfo[]>)(new ArrayFormatter<GuideInfo>()));
					return;
				}
			IL_001e:
				goto __obf_state_1239_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideInfo? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.guideId);
			writer.WriteString(value.desc);
			writer.WritePackable(in value.conditionGraph);
			writer.WritePackable(in value.flowGraph);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideInfo? value)
		{
			int num = 23;
			byte b = default;
			GuideConditionGraph guideConditionGraph = default;
			int num2 = default;
			GuideFlowGraph guideFlowGraph = default;
			string text = default;
			byte b2 = default;
			int num4 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 39:
					if ((1) <= b)
					{
						num = 22;
						break;
					}
					goto IL_0595;
				case 37:
					value.conditionGraph = guideConditionGraph;
					goto IL_0413;
				case 1:
					if (4 <= b)
					{
						num = 3;
						break;
					}
					return;
				case 17:
					value.desc = text;
					goto IL_04ab;
				case 12:
					value.guideId = num2;
					goto IL_0155;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 19 : 14);
					}
					else
					{
						num = 20;
					}
					break;
				case 31:
					if (3 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0413;
				case 9:
					if (2 <= b)
					{
						num = 36;
						break;
					}
					goto IL_04b7;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != (1))
					{
						num = 5;
						break;
					}
					goto IL_0105;
				case 34:
					num2 = 0;
					text = null;
					guideConditionGraph = null;
					guideFlowGraph = null;
					goto IL_062d;
				case 14:
					num3 = 4;
					goto IL_0641;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GuideFlowGraph?*)((UIntPtr)(&guideFlowGraph)));
					if (b != 4)
					{
					}
					goto IL_0105;
				case 0:
					num2 = value.guideId;
					text = value.desc;
					guideConditionGraph = value.conditionGraph;
					guideFlowGraph = value.flowGraph;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GuideConditionGraph?*)((UIntPtr)(&guideConditionGraph)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GuideFlowGraph?*)((UIntPtr)(&guideFlowGraph)));
					goto IL_05a1;
				case 24:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 21;
						break;
					}
					goto IL_0105;
				case 30:
					if (value == null)
					{
						goto IL_03c4;
					}
					goto IL_05a1;
				case 13:
					value = new GuideInfo();
					num = (MemoryPackSerializer.release ? 39 : 38);
					break;
				case 18:
					num = ((b > b2) ? 4 : 15);
					break;
				case 35:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_04ab;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GuideFlowGraph?*)((UIntPtr)(&guideFlowGraph)));
					_ = 4;
					goto IL_0105;
				case 2:
					b2 = (byte)num4;
					num = ((b == b2) ? 6 : 18);
					break;
				case 36:
					value.desc = text;
					goto IL_04b7;
				case 22:
					value.guideId = num2;
					goto IL_0595;
				case 11:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_033c;
				case 20:
					value = null;
					return;
				case 38:
					if ((1) <= b)
					{
						num = 12;
						break;
					}
					goto IL_0155;
				case 19:
					num3 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0641;
				case 5:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_0105;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GuideConditionGraph?*)((UIntPtr)(&guideConditionGraph)));
					if (b != 3)
					{
						num = 29;
						break;
					}
					goto IL_0105;
				case 15:
					num = ((value != null) ? 26 : 34);
					break;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != (1))
					{
						num = 24;
						break;
					}
					goto IL_0105;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(GuideInfo)), ((b2)), ((b)));
					return;
				case 27:
					value.conditionGraph = guideConditionGraph;
					goto IL_033c;
				case 33:
					if (4 <= b)
					{
						num = 8;
						break;
					}
					return;
				case 8:
					value.flowGraph = guideFlowGraph;
					return;
				case 6:
					num = ((value == null) ? 32 : 0);
					break;
				case 3:
					value.flowGraph = guideFlowGraph;
					return;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(GuideConditionGraph?*)((UIntPtr)(&guideConditionGraph)));
					if (b != 3)
					{
						num = 7;
						break;
					}
					goto IL_0105;
				case 26:
					num2 = value.guideId;
					text = value.desc;
					guideConditionGraph = value.conditionGraph;
					guideFlowGraph = value.flowGraph;
					goto IL_062d;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					guideConditionGraph = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<GuideConditionGraph>();
					guideFlowGraph = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<GuideFlowGraph>();
					goto IL_03c4;
				case 28:
					{
						value.guideId = num2;
						value.desc = text;
						value.conditionGraph = guideConditionGraph;
						value.flowGraph = guideFlowGraph;
						return;
					}
					IL_0641:
					num4 = num3;
					num = 2;
					break;
					IL_062d:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 16 : 25);
						break;
					}
					goto IL_0105;
					IL_0155:
					num = 35;
					break;
					IL_0105:
					num = 30;
					break;
					IL_033c:
					num = 1;
					break;
					IL_04ab:
					num = 31;
					break;
					IL_04b7:
					num = 11;
					break;
					IL_0595:
					num = 9;
					break;
					IL_03c4:
					num = 13;
					break;
					IL_0413:
					num = 33;
					break;
					IL_05a1:
					num = 28;
					break;
				}
			}
		}
	}
}
