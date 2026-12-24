namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class DungeonSyncCmd : IMemoryPackable<DungeonSyncCmd>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class DungeonSyncCmdFormatter : MemoryPackFormatter<DungeonSyncCmd>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DungeonSyncCmd value)
			{
				DungeonSyncCmd.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DungeonSyncCmd value)
			{
				DungeonSyncCmd.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		public int vkey;

		[MemoryPackOrder(1)]
		public int playerId;

		[MemoryPackOrder(2)]
		public int clientFrameId;

		[MemoryPackOrder(3)]
		public List<int> args = new List<int>();

		static DungeonSyncCmd()
		{
			DungeonSyncCmd.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2394_default;
			__obf_state_2394_default:
				if (!MemoryPackFormatterProvider.IsRegistered<DungeonSyncCmd>())
				{
					goto __obf_state_2394_2;
				}
				goto IL_007f;
			__obf_state_2394_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				return;
			__obf_state_2394_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DungeonSyncCmd>)(new DungeonSyncCmdFormatter()));
				goto IL_007f;
			__obf_state_2394_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DungeonSyncCmd[]>)(new ArrayFormatter<DungeonSyncCmd>()));
				goto IL_008a;
			__obf_state_2394_0:
				if (!MemoryPackFormatterProvider.IsRegistered<DungeonSyncCmd[]>())
				{
					goto __obf_state_2394_5;
				}
				goto IL_008a;
			__obf_state_2394_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
					{
						goto __obf_state_2394_4;
					}
					return;
				}
			IL_007f:
				goto __obf_state_2394_0;
			IL_008a:
				goto __obf_state_2394_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DungeonSyncCmd? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.vkey, in value.playerId, in value.clientFrameId);
			writer.WriteValue(in value.args);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DungeonSyncCmd? value)
		{
			int num = 29;
			byte b = default;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			List<int> list = default;
			byte b2 = default;
			int num6 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 31:
					if (2 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0289;
				case 24:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 36;
						break;
					}
					goto IL_0254;
				case 6:
					if (3 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0466;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int>(out num2, out num3, out num4);
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					goto IL_01b9;
				case 9:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0399;
				case 14:
					value.vkey = num2;
					goto IL_05c2;
				case 0:
					num2 = value.vkey;
					num3 = value.playerId;
					num4 = value.clientFrameId;
					list = value.args;
					goto IL_0382;
				case 28:
					value = null;
					return;
				case 3:
					num = ((value == null) ? 5 : 10);
					break;
				case 8:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					return;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					_ = 4;
					goto IL_05e5;
				case 21:
					if ((1) <= b)
					{
						num = 14;
						break;
					}
					goto IL_05c2;
				case 36:
					value.vkey = num2;
					goto IL_0254;
				case 2:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(DungeonSyncCmd)), ((b2)), ((b)));
					return;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 2)
					{
						num = 32;
						break;
					}
					goto IL_05e5;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != (1))
					{
						num = 1;
						break;
					}
					goto IL_05e5;
				case 11:
					num = ((value != null) ? 0 : 30);
					break;
				case 30:
					num2 = 0;
					num3 = 0;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					list = null;
					goto IL_0382;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 12 : 34);
					}
					else
					{
						num = 28;
					}
					break;
				case 4:
					value.playerId = num3;
					goto IL_0289;
				case 13:
					value.clientFrameId = num4;
					goto IL_0466;
				case 38:
					value = new DungeonSyncCmd();
					num = ((!MemoryPackSerializer.release) ? 24 : 21);
					break;
				case 34:
					num5 = 4;
					goto IL_062f;
				case 22:
					value.clientFrameId = num4;
					goto IL_0399;
				case 19:
					b2 = (byte)num6;
					num = ((b == b2) ? 3 : 33);
					break;
				case 10:
					num2 = value.vkey;
					num3 = value.playerId;
					num4 = value.clientFrameId;
					list = value.args;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					goto IL_04ff;
				case 7:
					if (4 <= b)
					{
						num = 20;
						break;
					}
					return;
				case 33:
					num = ((b > b2) ? 2 : 11);
					break;
				case 25:
					if (2 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0248;
				case 18:
					value.playerId = num3;
					goto IL_0248;
				case 12:
					num5 = 4;
					goto IL_062f;
				case 27:
					value.args = list;
					return;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != (1))
					{
						num = 23;
						break;
					}
					goto IL_05e5;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 2)
					{
						num = 16;
						break;
					}
					goto IL_05e5;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					if (b != 3)
					{
						num = 17;
						break;
					}
					goto IL_05e5;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					if (b != 3)
					{
						num = 35;
						break;
					}
					goto IL_05e5;
				case 39:
					value.vkey = num2;
					value.playerId = num3;
					value.clientFrameId = num4;
					value.args = list;
					return;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 4)
					{
					}
					goto IL_05e5;
				case 20:
					value.args = list;
					return;
				case 15:
					{
						if (value == null)
						{
							goto IL_01b9;
						}
						goto IL_04ff;
					}
					IL_01b9:
					num = 38;
					break;
					IL_0248:
					num = 6;
					break;
					IL_04ff:
					num = 39;
					break;
					IL_062f:
					num6 = num5;
					num = 19;
					break;
					IL_0382:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 26 : 37);
						break;
					}
					goto IL_05e5;
					IL_0466:
					num = 8;
					break;
					IL_0289:
					num = 9;
					break;
					IL_05e5:
					num = 15;
					break;
					IL_05c2:
					num = 31;
					break;
					IL_0254:
					num = 25;
					break;
					IL_0399:
					num = 7;
					break;
				}
			}
		}
	}
}
