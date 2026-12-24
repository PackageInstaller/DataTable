namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class CellData : IMemoryPackable<CellData>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CellDataFormatter : MemoryPackFormatter<CellData>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CellData value)
			{
				CellData.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CellData value)
			{
				CellData.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("type")]
		[MemoryPackOrder(0)]
		public int type;

		[fsSerializeAs("group")]
		[MemoryPackOrder(1)]
		public int group;

		[fsSerializeAs("buffState")]
		[MemoryPackOrder(2)]
		public cfg.Board.ECellBuff buffState;

		[fsSerializeAs("bHasLock")]
		[MemoryPackOrder(3)]
		public bool bHasLock;

		public bool bBuff => (uint)buffState > (uint)(0);

		[MemoryPackConstructor]
		public CellData()
		{
		}

		public CellData(CellData other)
		{
			type = other.type;
			group = other.group;
			buffState = other.buffState;
			bHasLock = other.bHasLock;
		}

		public void SetType(int _type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 1;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			CellData cellData = default;
			while (true)
			{
				CellData cellData2;
				int num3;
				switch (num)
				{
				case 1:
					cellData2 = this;
					num3 = _type;
					if (TraceRt.On)
					{
						num2 = num3;
						cellData = cellData2;
						num = 0;
						continue;
					}
					goto IL_008c;
				case 0:
					cellData2 = cellData;
					num3 = TraceRt.WI((num2), (ExprUtility.Multiply((1207642307), (-154264877))));
					goto IL_008c;
				case 3:
					{
						cellData.type = num2;
						return;
					}
					IL_008c:
					num2 = num3;
					cellData = cellData2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E1((443131639), (_type));
			goto IL_0020;
		}

		public void SetGroup(int _group)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 2;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			CellData cellData = default;
			while (true)
			{
				CellData cellData2;
				int num3;
				switch (num)
				{
				case 2:
					cellData2 = this;
					num3 = _group;
					if (TraceRt.On)
					{
						num2 = num3;
						cellData = cellData2;
						num = 3;
						continue;
					}
					goto IL_0074;
				case 3:
					cellData2 = cellData;
					num3 = TraceRt.WI((num2), (164751701));
					goto IL_0074;
				case 0:
					{
						cellData.group = num2;
						return;
					}
					IL_0074:
					num2 = num3;
					cellData = cellData2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E1((184519766), (_group));
			goto IL_0020;
		}

		public void SetBuff(cfg.Board.ECellBuff _buffState)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0049;
			IL_0049:
			num = 2;
			goto IL_0008;
			IL_0008:
			CellData cellData = default;
			int num2 = default;
			while (true)
			{
				CellData cellData2;
				int num3;
				switch (num)
				{
				case 3:
					cellData2 = cellData;
					num3 = TraceRt.WI((num2), (202500044));
					goto IL_0088;
				case 2:
					cellData2 = this;
					num3 = (int)_buffState;
					if (TraceRt.On)
					{
						num2 = num3;
						cellData = cellData2;
						num = 3;
						continue;
					}
					goto IL_0088;
				case 0:
					{
						cellData.buffState = (cfg.Board.ECellBuff)num2;
						return;
					}
					IL_0088:
					num2 = num3;
					cellData = cellData2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((938864316), (-671980217))));
			goto IL_0049;
		}

		static CellData()
		{
			CellData.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2467_default;
			__obf_state_2467_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CellData>())
				{
					goto __obf_state_2467_4;
				}
				goto IL_003c;
			__obf_state_2467_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CellData[]>())
				{
					goto __obf_state_2467_2;
				}
				goto IL_005a;
			__obf_state_2467_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Board.ECellBuff>)(new UnmanagedFormatter<cfg.Board.ECellBuff>()));
				return;
			__obf_state_2467_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CellData[]>)(new ArrayFormatter<CellData>()));
				goto IL_005a;
			__obf_state_2467_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CellData>)(new CellDataFormatter()));
				goto IL_003c;
			__obf_state_2467_5:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.Board.ECellBuff>())
					{
						goto __obf_state_2467_3;
					}
					return;
				}
			IL_003c:
				goto __obf_state_2467_1;
			IL_005a:
				goto __obf_state_2467_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CellData? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.type, in value.group, in value.buffState, in value.bHasLock);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CellData? value)
		{
			int num = 5;
			int num3 = default;
			byte b = default;
			int num2 = default;
			cfg.Board.ECellBuff eCellBuff = default;
			bool flag = default;
			byte b2 = default;
			int num5 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 2)
					{
						num = 31;
						break;
					}
					goto IL_028a;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, cfg.Board.ECellBuff, bool>(out num2, out num3, out eCellBuff, out flag);
					goto IL_0319;
				case 35:
					value.type = num2;
					goto IL_050d;
				case 8:
					num4 = 4;
					goto IL_0655;
				case 15:
					if (3 <= b)
					{
						num = 19;
						break;
					}
					goto IL_03fb;
				case 3:
					num = ((value == null) ? 11 : 9);
					break;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out eCellBuff);
					if (b != 3)
					{
						num = 24;
						break;
					}
					goto IL_028a;
				case 23:
					value.group = num3;
					goto IL_0442;
				case 26:
					if (4 <= b)
					{
						num = 20;
						break;
					}
					return;
				case 21:
					num = ((b > b2) ? 30 : 3);
					break;
				case 11:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num3 = 0;
					eCellBuff = (cfg.Board.ECellBuff)(0);
					flag = (byte)(0) != 0;
					goto IL_0296;
				case 37:
					b2 = (byte)num5;
					num = ((b != b2) ? 21 : 28);
					break;
				case 33:
					value.bHasLock = flag;
					return;
				case 9:
					num2 = value.type;
					num3 = value.group;
					eCellBuff = value.buffState;
					flag = value.bHasLock;
					goto IL_0296;
				case 38:
					num4 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0655;
				case 19:
					value.buffState = eCellBuff;
					goto IL_03fb;
				case 25:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 0;
						break;
					}
					goto IL_045a;
				case 27:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_010c;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_028a;
				case 32:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0466;
				case 12:
					value.group = num3;
					goto IL_0466;
				case 28:
					num = ((value != null) ? 13 : 18);
					break;
				case 4:
					value.type = num2;
					value.group = num3;
					value.buffState = eCellBuff;
					value.bHasLock = flag;
					return;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != (1))
					{
						num = 7;
						break;
					}
					goto IL_028a;
				case 36:
					if (4 <= b)
					{
						num = 33;
						break;
					}
					return;
				case 0:
					value.type = num2;
					goto IL_045a;
				case 1:
					if (value == null)
					{
						goto IL_0319;
					}
					goto IL_03e2;
				case 20:
					value.bHasLock = flag;
					return;
				case 22:
					value.buffState = eCellBuff;
					goto IL_010c;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 4)
					{
					}
					goto IL_028a;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 6;
						break;
					}
					goto IL_028a;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 38 : 8);
					}
					else
					{
						num = 29;
					}
					break;
				case 29:
					value = null;
					return;
				case 10:
					value = new CellData();
					num = ((!MemoryPackSerializer.release) ? 25 : 16);
					break;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					_ = 4;
					goto IL_028a;
				case 2:
					if (2 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0442;
				case 30:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CellData)), ((b2)), ((b)));
					return;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out eCellBuff);
					if (b != 3)
					{
						num = 14;
						break;
					}
					goto IL_028a;
				case 16:
					if ((1) <= b)
					{
						num = 35;
						break;
					}
					goto IL_050d;
				case 13:
					{
						num2 = value.type;
						num3 = value.group;
						eCellBuff = value.buffState;
						flag = value.bHasLock;
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.ECellBuff>(out eCellBuff);
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
						goto IL_03e2;
					}
					IL_0296:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 34 : 17);
						break;
					}
					goto IL_028a;
					IL_028a:
					num = 1;
					break;
					IL_03fb:
					num = 26;
					break;
					IL_0655:
					num5 = num4;
					num = 37;
					break;
					IL_03e2:
					num = 4;
					break;
					IL_050d:
					num = 2;
					break;
					IL_0442:
					num = 27;
					break;
					IL_0466:
					num = 15;
					break;
					IL_010c:
					num = 36;
					break;
					IL_0319:
					num = 10;
					break;
					IL_045a:
					num = 32;
					break;
				}
			}
		}
	}
}
