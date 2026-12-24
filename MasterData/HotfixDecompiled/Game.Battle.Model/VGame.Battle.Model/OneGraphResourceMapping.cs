namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class OneGraphResourceMapping : IMemoryPackable<OneGraphResourceMapping>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class OneGraphResourceMappingFormatter : MemoryPackFormatter<OneGraphResourceMapping>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref OneGraphResourceMapping value)
			{
				OneGraphResourceMapping.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref OneGraphResourceMapping value)
			{
				OneGraphResourceMapping.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("id")]
		[MemoryPackOrder(0)]
		public int GraphId;

		[fsSerializeAs("t")]
		[MemoryPackOrder(1)]
		public EGraphType GraphType;

		[fsSerializeAs("ml")]
		[MemoryPackOrder(2)]
		public List<int> refMacro = new List<int>();

		[fsSerializeAs("tl")]
		[MemoryPackOrder(3)]
		public List<string> refTimeline = new List<string>();

		public bool IsEmptyData()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return refTimeline.Count == 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((refMacro.Count != 0) ? 2 : 1);
			}
		}

		static OneGraphResourceMapping()
		{
			OneGraphResourceMapping.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 7:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<EGraphType>)(new UnmanagedFormatter<EGraphType>()));
					goto IL_0052;
				case 0:
					if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
					{
						num = 8;
						continue;
					}
					return;
				case 5:
					if (!MemoryPackFormatterProvider.IsRegistered<OneGraphResourceMapping[]>())
					{
						num = 9;
						continue;
					}
					goto IL_0089;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<OneGraphResourceMapping>)(new OneGraphResourceMappingFormatter()));
					goto IL_00cf;
				case 8:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
					return;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<OneGraphResourceMapping>())
					{
						num = 2;
						continue;
					}
					goto IL_00cf;
				case 3:
					if (!MemoryPackFormatterProvider.IsRegistered<EGraphType>())
					{
						num = 7;
						continue;
					}
					goto IL_0052;
				case 6:
					if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
					{
						num = 1;
						continue;
					}
					break;
				case 9:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<OneGraphResourceMapping[]>)(new ArrayFormatter<OneGraphResourceMapping>()));
						goto IL_0089;
					}
					IL_0089:
					num = 3;
					continue;
					IL_0052:
					num = 6;
					continue;
					IL_00cf:
					num = 5;
					continue;
				}
				num = 0;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref OneGraphResourceMapping? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.GraphId, in value.GraphType);
			writer.WriteValue(in value.refMacro);
			writer.WriteValue(in value.refTimeline);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref OneGraphResourceMapping? value)
		{
			int num = 32;
			int graphId = default;
			EGraphType graphType = default;
			List<int> list2 = default;
			List<string> list = default;
			byte b2 = default;
			byte b = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					value.GraphId = graphId;
					goto IL_055c;
				case 33:
					value.GraphId = graphId;
					value.GraphType = graphType;
					value.refMacro = list2;
					value.refTimeline = list;
					return;
				case 2:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(OneGraphResourceMapping)), ((b2)), ((b)));
					return;
				case 21:
					value.GraphId = graphId;
					goto IL_017c;
				case 17:
					value.refMacro = list2;
					goto IL_03c6;
				case 10:
					value = new OneGraphResourceMapping();
					num = ((!MemoryPackSerializer.release) ? 39 : 23);
					break;
				case 37:
					value.GraphType = graphType;
					goto IL_0216;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out graphId);
					if (b != (1))
					{
						num = 38;
						break;
					}
					goto IL_0155;
				case 11:
					b2 = (byte)num3;
					num = ((b != b2) ? 8 : 28);
					break;
				case 25:
					if (2 <= b)
					{
						num = 36;
						break;
					}
					goto IL_00b3;
				case 36:
					value.GraphType = graphType;
					goto IL_00b3;
				case 0:
					if (4 <= b)
					{
						num = 4;
						break;
					}
					return;
				case 6:
					graphId = value.GraphId;
					graphType = value.GraphType;
					list2 = value.refMacro;
					list = value.refTimeline;
					goto IL_0143;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					_ = 4;
					goto IL_0155;
				case 5:
					if (2 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0216;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, EGraphType>(out graphId, out graphType);
					list2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					goto IL_0188;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list2);
					if (b != 3)
					{
						num = 29;
						break;
					}
					goto IL_0155;
				case 8:
					num = ((b > b2) ? 2 : 35);
					break;
				case 30:
					graphId = ExprUtility.Multiply((-1691519837), (0));
					graphType = (EGraphType)ExprUtility.Multiply((-1691519837), (0));
					list2 = null;
					list = null;
					goto IL_0143;
				case 20:
					if (3 <= b)
					{
						num = 17;
						break;
					}
					goto IL_03c6;
				case 28:
					num = ((value == null) ? 16 : 26);
					break;
				case 3:
					num2 = 4;
					goto IL_0644;
				case 12:
					value.refTimeline = list;
					return;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out graphId);
					if (b != (1))
					{
						num = 19;
						break;
					}
					goto IL_0155;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 3 : 13);
					}
					else
					{
						num = 7;
					}
					break;
				case 13:
					num2 = 4;
					goto IL_0644;
				case 23:
					if ((1) <= b)
					{
						num = 1;
						break;
					}
					goto IL_055c;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGraphType>(out graphType);
					if (b != 2)
					{
						num = 9;
						break;
					}
					goto IL_0155;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGraphType>(out graphType);
					if (b != 2)
					{
						num = 22;
						break;
					}
					goto IL_0155;
				case 24:
					if (value != null)
					{
						goto IL_00cc;
					}
					goto IL_0188;
				case 39:
					if ((1) <= b)
					{
						num = 21;
						break;
					}
					goto IL_017c;
				case 14:
					if (4 <= b)
					{
						num = 12;
						break;
					}
					return;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list2);
					if (b != 3)
					{
						num = 27;
						break;
					}
					goto IL_0155;
				case 35:
					num = ((value != null) ? 6 : 30);
					break;
				case 7:
					value = null;
					return;
				case 15:
					value.refMacro = list2;
					goto IL_01cc;
				case 4:
					value.refTimeline = list;
					return;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 4)
					{
					}
					goto IL_0155;
				case 26:
					graphId = value.GraphId;
					graphType = value.GraphType;
					list2 = value.refMacro;
					list = value.refTimeline;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out graphId);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGraphType>(out graphType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					goto IL_00cc;
				case 31:
					{
						if (3 <= b)
						{
							num = 15;
							break;
						}
						goto IL_01cc;
					}
					IL_01cc:
					num = 14;
					break;
					IL_0143:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 34 : 18);
						break;
					}
					goto IL_0155;
					IL_055c:
					num = 25;
					break;
					IL_00cc:
					num = 33;
					break;
					IL_03c6:
					num = 0;
					break;
					IL_00b3:
					num = 20;
					break;
					IL_017c:
					num = 5;
					break;
					IL_0644:
					num3 = num2;
					num = 11;
					break;
					IL_0155:
					num = 24;
					break;
					IL_0216:
					num = 31;
					break;
					IL_0188:
					num = 10;
					break;
				}
			}
		}
	}
}
