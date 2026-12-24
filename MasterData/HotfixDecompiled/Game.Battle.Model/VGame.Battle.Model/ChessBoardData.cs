namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class ChessBoardData : IMemoryPackable<ChessBoardData>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ChessBoardDataFormatter : MemoryPackFormatter<ChessBoardData>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ChessBoardData value)
			{
				ChessBoardData.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ChessBoardData value)
			{
				ChessBoardData.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		[fsSerializeAs("pos")]
		public Vector2_Int pos;

		[MemoryPackOrder(1)]
		[fsSerializeAs("info")]
		public ChessSaveInfo info;

		[MemoryPackOrder(2)]
		[fsSerializeAs("idx")]
		public int idx;

		public int id => info.id;

		public void SetPos(Vector2_Int _Pos)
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
			Vector2_Int vector2_Int = default;
			ChessBoardData chessBoardData = default;
			while (true)
			{
				ChessBoardData chessBoardData2;
				Vector2_Int vector2_Int2;
				switch (num)
				{
				case 1:
					chessBoardData2 = this;
					vector2_Int2 = _Pos;
					if (TraceRt.On)
					{
						vector2_Int = vector2_Int2;
						chessBoardData = chessBoardData2;
						num = 0;
						continue;
					}
					goto IL_0094;
				case 0:
					chessBoardData2 = chessBoardData;
					vector2_Int2 = vector2_Int;
					TraceRt.WS((ExprUtility.Xor((1608466538), (1336642379))));
					goto IL_0094;
				case 3:
					{
						chessBoardData.pos = vector2_Int;
						return;
					}
					IL_0094:
					vector2_Int = vector2_Int2;
					chessBoardData = chessBoardData2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((923466561), (1498091502))));
			goto IL_0020;
		}

		[MemoryPackConstructor]
		public ChessBoardData()
		{
		}

		public ChessBoardData(ChessBoardData chess)
		{
			info = chess.info;
			idx = chess.idx;
			pos = chess.pos;
		}

		public ChessBoardData(ChessSaveInfo _info, Vector2_Int _pos, int _idx)
		{
			info = _info;
			idx = _idx;
			pos = _pos;
		}

		public bool IsHoldOnCell(int x, int y, Vector2_Int Size)
		{
						goto __obf_state_2469_default;
			__obf_state_2469_2:
				if (x < pos.x + Size.x)
				{
					goto __obf_state_2469_3;
				}
				goto IL_0041;
			__obf_state_2469_default:
				if (x >= pos.x)
				{
					goto __obf_state_2469_4;
				}
				goto IL_0041;
			__obf_state_2469_3:
				return y < pos.y + Size.y;
			__obf_state_2469_4:
				if (y >= pos.y)
				{
					goto __obf_state_2469_2;
				}
				goto IL_0041;
			__obf_state_2469_0:
				{
					return (byte)(0) != 0;
				}
			IL_0041:
				goto __obf_state_2469_0;


		}

		static ChessBoardData()
		{
			ChessBoardData.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2470_default;
			__obf_state_2470_0:
				if (!MemoryPackFormatterProvider.IsRegistered<ChessBoardData[]>())
				{
					goto __obf_state_2470_3;
				}
				return;
			__obf_state_2470_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ChessBoardData[]>)(new ArrayFormatter<ChessBoardData>()));
				return;
			__obf_state_2470_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ChessBoardData>)(new ChessBoardDataFormatter()));
				goto IL_0056;
			__obf_state_2470_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<ChessBoardData>())
					{
						goto __obf_state_2470_1;
					}
					goto IL_0056;
				}
			IL_0056:
				goto __obf_state_2470_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ChessBoardData? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.pos, in value.info, in value.idx);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ChessBoardData? value)
		{
			int num = 0;
			byte b = default;
			int num3 = default;
			ChessSaveInfo chessSaveInfo = default;
			int num2 = default;
			byte b2 = default;
			Vector2_Int vector2_Int = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 13;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 3 : 3);
					num = 15;
					break;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ChessSaveInfo>(out chessSaveInfo);
					if (b != 2)
					{
						num = 21;
						break;
					}
					goto IL_03fb;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 3)
					{
					}
					goto IL_03fb;
				case 4:
					if (value == null)
					{
						goto IL_0225;
					}
					goto IL_03e3;
				case 15:
					b2 = (byte)num3;
					num = ((b != b2) ? 10 : 8);
					break;
				case 12:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_01f3;
				case 25:
					value.pos = vector2_Int;
					value.info = chessSaveInfo;
					value.idx = num2;
					return;
				case 23:
					value.info = chessSaveInfo;
					goto IL_02d6;
				case 3:
					if (3 <= b)
					{
						num = 19;
						break;
					}
					return;
				case 6:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0173;
				case 1:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 24;
						break;
					}
					goto IL_03d7;
				case 16:
					value = new ChessBoardData();
					num = ((!MemoryPackSerializer.release) ? 12 : 1);
					break;
				case 31:
					vector2_Int = value.pos;
					chessSaveInfo = value.info;
					num2 = value.idx;
					goto IL_023d;
				case 14:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(ChessBoardData)), ((b2)), ((b)));
					return;
				case 5:
					value.pos = vector2_Int;
					goto IL_01f3;
				case 29:
					value.idx = num2;
					return;
				case 8:
					num = ((value != null) ? 9 : 27);
					break;
				case 13:
					value = null;
					return;
				case 17:
					vector2_Int = default;
					chessSaveInfo = default;
					num2 = 0;
					goto IL_023d;
				case 26:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					return;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2_Int, ChessSaveInfo, int>(out vector2_Int, out chessSaveInfo, out num2);
					goto IL_0225;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2_Int>(out vector2_Int);
					if (b != (1))
					{
						num = 20;
						break;
					}
					goto IL_03fb;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 3;
					goto IL_03fb;
				case 10:
					num = ((b <= b2) ? 2 : 14);
					break;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2_Int>(out vector2_Int);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 28;
						break;
					}
					goto IL_03fb;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ChessSaveInfo>(out chessSaveInfo);
					if (b != 2)
					{
						num = 7;
						break;
					}
					goto IL_03fb;
				case 30:
					if (2 <= b)
					{
						num = 23;
						break;
					}
					goto IL_02d6;
				case 22:
					value.info = chessSaveInfo;
					goto IL_0173;
				case 24:
					value.pos = vector2_Int;
					goto IL_03d7;
				case 19:
					value.idx = num2;
					return;
				case 2:
					num = ((value != null) ? 31 : 17);
					break;
				case 9:
					{
						vector2_Int = value.pos;
						chessSaveInfo = value.info;
						num2 = value.idx;
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Vector2_Int>(out vector2_Int);
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ChessSaveInfo>(out chessSaveInfo);
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
						goto IL_03e3;
					}
					IL_03d7:
					num = 30;
					break;
					IL_0225:
					num = 16;
					break;
					IL_0173:
					num = 26;
					break;
					IL_02d6:
					num = 3;
					break;
					IL_023d:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 11 : 18);
						break;
					}
					goto IL_03fb;
					IL_01f3:
					num = 6;
					break;
					IL_03fb:
					num = 4;
					break;
					IL_03e3:
					num = 25;
					break;
				}
			}
		}
	}
}
