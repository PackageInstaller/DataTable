namespace VGame.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class TriggerGroupInfo : IMemoryPackable<TriggerGroupInfo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TriggerGroupInfoFormatter : MemoryPackFormatter<TriggerGroupInfo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TriggerGroupInfo value)
			{
				TriggerGroupInfo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TriggerGroupInfo value)
			{
				TriggerGroupInfo.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("id")]
		[MemoryPackOrder(0)]
		public int id;

		[fsSerializeAs("name")]
		[MemoryPackOrder(1)]
		public string name;

		[fsSerializeAs("type")]
		[MemoryPackOrder(2)]
		public TriggerGroupType type = (TriggerGroupType)(1);

		[fsSerializeAs("enabled")]
		[MemoryPackOrder(3)]
		public bool enabled = (byte)(1) != 0;

		[fsSerializeAs("graphs")]
		[MemoryPackOrder(4)]
		[fsHideInInspector]
		public List<TriggerGraph> graphs = new List<TriggerGraph>();

		public TriggerGraph GetTriggerGraph(int triggerId)
		{
			int num2 = default;
			int count = default;
						goto __obf_state_1207_default;
			__obf_state_1207_4:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				count = graphs.Count;
				goto IL_0090;
			__obf_state_1207_0:
				{
					TriggerGraph triggerGraph = graphs[num2];
					if (((Graph)(triggerGraph)).graphId == triggerId)
					{
						return triggerGraph;
					}
					goto __obf_state_1207_1;
				}
			__obf_state_1207_default:
				if (graphs == null)
				{
					return null;
				}
				goto __obf_state_1207_4;
			__obf_state_1207_1:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_0090;
			__obf_state_1207_2:
				{
					if (num2 < count)
					{
						goto __obf_state_1207_0;
					}
					return null;
				}
			IL_0090:
				goto __obf_state_1207_2;


		}

		static TriggerGroupInfo()
		{
			TriggerGroupInfo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (!MemoryPackFormatterProvider.IsRegistered<List<TriggerGraph>>())
					{
						num = 3;
						continue;
					}
					return;
				case 5:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TriggerGroupInfo>)(new TriggerGroupInfoFormatter()));
					break;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<TriggerGraph>>)(new ListFormatter<TriggerGraph>()));
					return;
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TriggerGroupType>)(new UnmanagedFormatter<TriggerGroupType>()));
					goto IL_007a;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TriggerGroupInfo[]>)(new ArrayFormatter<TriggerGroupInfo>()));
					goto IL_00c5;
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<TriggerGroupType>())
					{
						num = 0;
						continue;
					}
					goto IL_007a;
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<TriggerGroupInfo[]>())
					{
						num = 4;
						continue;
					}
					goto IL_00c5;
				default:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<TriggerGroupInfo>())
						{
							num = 5;
							continue;
						}
						break;
					}
					IL_00c5:
					num = 1;
					continue;
					IL_007a:
					num = 6;
					continue;
				}
				num = 2;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TriggerGroupInfo? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.id);
			writer.WriteString(value.name);
			writer.WriteUnmanaged(in value.type, in value.enabled);
			ListFormatter.SerializePackable(ref writer, value.graphs);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TriggerGroupInfo? value)
		{
			int num = 35;
			bool flag = default;
			byte b = default;
			int num2 = default;
			TriggerGroupType triggerGroupType = default;
			List<TriggerGraph> list = default;
			string text = default;
			int num3 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					value.enabled = flag;
					goto IL_0193;
				case 36:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_02e0;
				case 1:
					num2 = 0;
					text = null;
					triggerGroupType = (TriggerGroupType)ExprUtility.Multiply((-1691519837), (0));
					flag = (byte)(0) != 0;
					list = null;
					goto IL_056d;
				case 23:
					if (3 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0500;
				case 34:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 12;
						break;
					}
					goto IL_0461;
				case 40:
					value.type = triggerGroupType;
					goto IL_0500;
				case 33:
					value.enabled = flag;
					goto IL_03b3;
				case 10:
					value.id = num2;
					goto IL_0215;
				case 11:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0518;
				case 6:
					value.type = triggerGroupType;
					goto IL_0590;
				case 37:
					num2 = value.id;
					text = value.name;
					triggerGroupType = value.type;
					flag = value.enabled;
					list = value.graphs;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TriggerGroupType>(out *(TriggerGroupType*)((UIntPtr)(&triggerGroupType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					ListFormatter.DeserializePackable(ref reader, ref *(List<TriggerGraph?>?*)((UIntPtr)(&list)));
					goto IL_00f9;
				case 27:
					value.name = text;
					goto IL_0518;
				case 32:
					value.id = num2;
					value.name = text;
					value.type = triggerGroupType;
					value.enabled = flag;
					value.graphs = list;
					return;
				case 4:
					if (4 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0193;
				case 41:
					ListFormatter.DeserializePackable(ref reader, ref *(List<TriggerGraph?>?*)((UIntPtr)(&list)));
					if (b != 5)
					{
					}
					goto IL_02e0;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 4)
					{
						num = 41;
						break;
					}
					goto IL_02e0;
				case 38:
					value = new TriggerGroupInfo();
					num = ((!MemoryPackSerializer.release) ? 42 : 34);
					break;
				case 2:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_072a;
				case 13:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 33;
						break;
					}
					goto IL_03b3;
				case 39:
					num = ((value != null) ? 8 : 1);
					break;
				case 3:
					value.graphs = list;
					return;
				case 18:
					if (5 <= b)
					{
						num = 3;
						break;
					}
					return;
				case 31:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0590;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 7;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 5 : 5);
					num = 21;
					break;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != (1))
					{
						num = 36;
						break;
					}
					goto IL_02e0;
				case 14:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 20;
						break;
					}
					goto IL_02e0;
				case 5:
					num = ((b <= b2) ? 39 : 43);
					break;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TriggerGroupType>(out *(TriggerGroupType*)((UIntPtr)(&triggerGroupType)));
					if (b != 3)
					{
						num = 24;
						break;
					}
					goto IL_02e0;
				case 16:
					num = ((value == null) ? 17 : 37);
					break;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != (1))
					{
						num = 14;
						break;
					}
					goto IL_02e0;
				case 21:
					b2 = (byte)num3;
					num = ((b == b2) ? 16 : 5);
					break;
				case 29:
					if (value != null)
					{
						goto IL_00f9;
					}
					goto IL_04a1;
				case 42:
					if ((1) <= b)
					{
						num = 10;
						break;
					}
					goto IL_0215;
				case 43:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(TriggerGroupInfo)), ((b2)), ((b)));
					return;
				case 7:
					value = null;
					return;
				case 0:
					value.name = text;
					goto IL_072a;
				case 19:
					ListFormatter.DeserializePackable(ref reader, ref *(List<TriggerGraph?>?*)((UIntPtr)(&list)));
					_ = 5;
					goto IL_02e0;
				case 8:
					num2 = value.id;
					text = value.name;
					triggerGroupType = value.type;
					flag = value.enabled;
					list = value.graphs;
					goto IL_056d;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TriggerGroupType>(out *(TriggerGroupType*)((UIntPtr)(&triggerGroupType)));
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_02e0;
				case 28:
					value.graphs = list;
					return;
				case 22:
					if (5 <= b)
					{
						num = 28;
						break;
					}
					return;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 4)
					{
						num = 19;
						break;
					}
					goto IL_02e0;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TriggerGroupType, bool>(out *(TriggerGroupType*)((UIntPtr)(&triggerGroupType)), out *(bool*)((UIntPtr)(&flag)));
					list = ListFormatter.DeserializePackable<TriggerGraph>(ref reader);
					goto IL_04a1;
				case 12:
					{
						value.id = num2;
						goto IL_0461;
					}
					IL_056d:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 30 : 15);
						break;
					}
					goto IL_02e0;
					IL_04a1:
					num = 38;
					break;
					IL_0193:
					num = 18;
					break;
					IL_00f9:
					num = 32;
					break;
					IL_0590:
					num = 4;
					break;
					IL_02e0:
					num = 29;
					break;
					IL_0518:
					num = 23;
					break;
					IL_03b3:
					num = 22;
					break;
					IL_0215:
					num = 11;
					break;
					IL_0461:
					num = 2;
					break;
					IL_072a:
					num = 31;
					break;
					IL_0500:
					num = 13;
					break;
				}
			}
		}
	}
}
