namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class DungeonSyncFrame : IMemoryPackable<DungeonSyncFrame>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class DungeonSyncFrameFormatter : MemoryPackFormatter<DungeonSyncFrame>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DungeonSyncFrame value)
			{
				DungeonSyncFrame.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DungeonSyncFrame value)
			{
				DungeonSyncFrame.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		public int frameId;

		[MemoryPackOrder(1)]
		public List<DungeonSyncCmd> cmdlst = new List<DungeonSyncCmd>();

		[MemoryPackOrder(2)]
		public bool duringPause;

		static DungeonSyncFrame()
		{
			DungeonSyncFrame.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2393_default;
			__obf_state_2393_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DungeonSyncFrame>)(new DungeonSyncFrameFormatter()));
				goto IL_00b1;
			__obf_state_2393_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<DungeonSyncCmd>>)(new ListFormatter<DungeonSyncCmd>()));
				return;
			__obf_state_2393_4:
				if (!MemoryPackFormatterProvider.IsRegistered<List<DungeonSyncCmd>>())
				{
					goto __obf_state_2393_2;
				}
				return;
			__obf_state_2393_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DungeonSyncFrame[]>)(new ArrayFormatter<DungeonSyncFrame>()));
				goto IL_0098;
			__obf_state_2393_0:
				if (!MemoryPackFormatterProvider.IsRegistered<DungeonSyncFrame[]>())
				{
					goto __obf_state_2393_3;
				}
				goto IL_0098;
			__obf_state_2393_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<DungeonSyncFrame>())
					{
						goto __obf_state_2393_1;
					}
					goto IL_00b1;
				}
			IL_0098:
				goto __obf_state_2393_4;
			IL_00b1:
				goto __obf_state_2393_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DungeonSyncFrame? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.frameId);
			ListFormatter.SerializePackable(ref writer, value.cmdlst);
			writer.WriteUnmanaged(in value.duringPause);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DungeonSyncFrame? value)
		{
			int num = 27;
			byte b = default;
			int num3 = default;
			bool flag = default;
			List<DungeonSyncCmd> list = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 30:
					if ((1) <= b)
					{
						num = 4;
						break;
					}
					goto IL_02fc;
				case 22:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					return;
				case 4:
					value.frameId = num3;
					goto IL_02fc;
				case 10:
					num = ((value != null) ? 6 : 0);
					break;
				case 12:
					value.duringPause = flag;
					return;
				case 5:
					if ((1) <= b)
					{
						num = 8;
						break;
					}
					goto IL_00ca;
				case 23:
					value.duringPause = flag;
					return;
				case 6:
					num3 = value.frameId;
					list = value.cmdlst;
					flag = value.duringPause;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					ListFormatter.DeserializePackable(ref reader, ref list);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					goto IL_01ec;
				case 31:
					value.frameId = num3;
					value.cmdlst = list;
					value.duringPause = flag;
					return;
				case 9:
					value.cmdlst = list;
					goto IL_00ab;
				case 18:
					value.cmdlst = list;
					goto IL_00ff;
				case 11:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(DungeonSyncFrame)), ((b2)), ((b)));
					return;
				case 14:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_00ab;
				case 24:
					if (2 <= b)
					{
						num = 18;
						break;
					}
					goto IL_00ff;
				case 26:
					b2 = (byte)num2;
					num = ((b != b2) ? 19 : 10);
					break;
				case 15:
					num3 = value.frameId;
					list = value.cmdlst;
					flag = value.duringPause;
					goto IL_0372;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					list = ListFormatter.DeserializePackable<DungeonSyncCmd>(ref reader);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					goto IL_029c;
				case 17:
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (b != 2)
					{
						num = 1;
						break;
					}
					goto IL_033a;
				case 7:
					value = null;
					return;
				case 3:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					return;
				case 25:
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (b != 2)
					{
						num = 13;
						break;
					}
					goto IL_033a;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					_ = 3;
					goto IL_033a;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != (1))
					{
						num = 25;
						break;
					}
					goto IL_033a;
				case 8:
					value.frameId = num3;
					goto IL_00ca;
				case 28:
					num = ((value != null) ? 15 : 20);
					break;
				case 20:
					num3 = 0;
					list = null;
					flag = (byte)(0) != 0;
					goto IL_0372;
				case 19:
					num = ((b > b2) ? 11 : 28);
					break;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != (1))
					{
						num = 17;
						break;
					}
					goto IL_033a;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 7;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
					num = 26;
					break;
				case 16:
					value = new DungeonSyncFrame();
					num = (MemoryPackSerializer.release ? 30 : 5);
					break;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 3)
					{
					}
					goto IL_033a;
				case 2:
					{
						if (value != null)
						{
							goto IL_01ec;
						}
						goto IL_029c;
					}
					IL_02fc:
					num = 24;
					break;
					IL_00ff:
					num = 22;
					break;
					IL_00ab:
					num = 3;
					break;
					IL_01ec:
					num = 31;
					break;
					IL_029c:
					num = 16;
					break;
					IL_0372:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 29 : 21);
						break;
					}
					goto IL_033a;
					IL_00ca:
					num = 14;
					break;
					IL_033a:
					num = 2;
					break;
				}
			}
		}
	}
}
