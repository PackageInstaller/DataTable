namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class RowData : IMemoryPackable<RowData>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class RowDataFormatter : MemoryPackFormatter<RowData>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref RowData value)
			{
				RowData.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref RowData value)
			{
				RowData.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("elements")]
		[MemoryPackOrder(0)]
		public List<CellData> elements;

		[MemoryPackConstructor]
		public RowData()
		{
			elements = new List<CellData>();
			base..ctor();
		}

		public RowData(RowData other)
		{
			switch (0)
			{
			default:
			{
				elements = new List<CellData>();
				base..ctor();
				elements.Clear();
				List<CellData>.Enumerator enumerator = other.elements.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							}
							break;
						}
						CellData current = enumerator.Current;
						elements.Add(new CellData(current));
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
			}
			}
		}

		static RowData()
		{
			RowData.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2468_default;
			__obf_state_2468_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<CellData>>)(new ListFormatter<CellData>()));
				return;
			__obf_state_2468_default:
				if (!MemoryPackFormatterProvider.IsRegistered<RowData>())
				{
					goto __obf_state_2468_3;
				}
				goto IL_0026;
			__obf_state_2468_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<RowData[]>)(new ArrayFormatter<RowData>()));
				goto IL_0096;
			__obf_state_2468_5:
				if (!MemoryPackFormatterProvider.IsRegistered<RowData[]>())
				{
					goto __obf_state_2468_1;
				}
				goto IL_0096;
			__obf_state_2468_0:
				if (!MemoryPackFormatterProvider.IsRegistered<List<CellData>>())
				{
					goto __obf_state_2468_2;
				}
				return;
			__obf_state_2468_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<RowData>)(new RowDataFormatter()));
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_2468_5;
			IL_0096:
				goto __obf_state_2468_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref RowData? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Xor((-2097817526), (-2097817525)) : (1));
			writer.WriteObjectHeader(memberCount);
			ListFormatter.SerializePackable(ref writer, value.elements);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref RowData? value)
		{
			int num = 18;
			byte b2 = default;
			byte b = default;
			List<CellData> list = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 5:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(RowData)), ((b2)), ((b)));
					return;
				case 4:
					list = null;
					goto IL_0174;
				case 11:
					list = ListFormatter.DeserializePackable<CellData>(ref reader);
					goto IL_01ef;
				case 9:
					num3 = 1;
					goto IL_02d5;
				case 15:
					num = ((value != null) ? 13 : 4);
					break;
				case 14:
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (b != (1))
					{
					}
					goto IL_026f;
				case 13:
					list = value.elements;
					goto IL_0174;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 9 : 16);
					}
					else
					{
						num = 0;
					}
					break;
				case 20:
					ListFormatter.DeserializePackable(ref reader, ref list);
					ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_026f;
				case 16:
					num3 = 1;
					goto IL_02d5;
				case 1:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					return;
				case 21:
					b2 = (byte)num2;
					num = ((b == b2) ? 7 : 17);
					break;
				case 3:
					if (value != null)
					{
						goto IL_0080;
					}
					goto IL_01ef;
				case 12:
					if ((1) <= b)
					{
						num = 8;
						break;
					}
					return;
				case 2:
					value.elements = list;
					return;
				case 7:
					num = ((value != null) ? 19 : 11);
					break;
				case 0:
					value = null;
					return;
				case 17:
					num = ((b > b2) ? 5 : 15);
					break;
				case 8:
					value.elements = list;
					return;
				case 6:
					value.elements = list;
					return;
				case 19:
					list = value.elements;
					ListFormatter.DeserializePackable(ref reader, ref list);
					goto IL_0080;
				case 10:
					{
						value = new RowData();
						num = ((!MemoryPackSerializer.release) ? 12 : 1);
						break;
					}
					IL_01ef:
					num = 10;
					break;
					IL_0174:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 14 : 20);
						break;
					}
					goto IL_026f;
					IL_0080:
					num = 6;
					break;
					IL_026f:
					num = 3;
					break;
					IL_02d5:
					num2 = num3;
					num = 21;
					break;
				}
			}
		}
	}
}
