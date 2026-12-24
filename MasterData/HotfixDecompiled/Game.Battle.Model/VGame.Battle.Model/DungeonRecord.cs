namespace VGame.Battle.Model
{
	[MemoryPackable(GenerateType.Object)]
	public class DungeonRecord : IMemoryPackable<DungeonRecord>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class DungeonRecordFormatter : MemoryPackFormatter<DungeonRecord>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DungeonRecord value)
			{
				DungeonRecord.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DungeonRecord value)
			{
				DungeonRecord.Deserialize(ref reader, ref value);
			}
		}

		[MemoryPackOrder(0)]
		public int fightType;

		[MemoryPackOrder(1)]
		public int sceneId;

		[MemoryPackOrder(2)]
		public int seed;

		[MemoryPackOrder(3)]
		public List<(int, bool, byte[], byte[])> teamDatas;

		[MemoryPackOrder(4)]
		public int currentFrame;

		[MemoryPackIgnore]
		public bool PlayUntilSettlement;

		[MemoryPackOrder(5)]
		public List<DungeonSyncFrame> framelst = new List<DungeonSyncFrame>();

		[MemoryPackOrder(6)]
		public int winGroup;

		[MemoryPackOrder(7)]
		public uint app_ver;

		[MemoryPackOrder(8)]
		public uint res_ver;

		[MemoryPackOrder(9)]
		public ulong hash_code;

		[MemoryPackOrder(10)]
		public List<int> roundFeature;

		[MemoryPackOrder(11)]
		public int battleID;

		[MemoryPackOrder(12)]
		public List<DungeonFrameHash> frameHashes;

		[MemoryPackOrder(13)]
		public int[] tacticRoleIds;

		[MemoryPackOrder(14)]
		public int enemyLineupRuleId;

		[MemoryPackOrder(15)]
		public byte[] patchHash;

		public const int CatchUpSpeed = 12;

		public bool Broken => currentFrame == -1;

		public bool IsFrameTooLong => currentFrame > (14400);

		public bool BrokenOrTooLong
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((DungeonRecord)(this)).IsFrameTooLong;
					case 0:
						return (byte)(1) != 0;
					}
					num = ((!((DungeonRecord)(this)).Broken) ? 2 : 0);
				}
			}
		}

		static DungeonRecord()
		{
			DungeonRecord.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2396_default;
			__obf_state_2396_14:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_2396_8;
				}
				goto IL_0134;
			__obf_state_2396_16:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<(int, bool, byte[], byte[])>)(new ValueTupleFormatter<int, bool, byte[], byte[]>()));
				goto IL_00dd;
			__obf_state_2396_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DungeonRecord>)(new DungeonRecordFormatter()));
				goto IL_020c;
			__obf_state_2396_17:
				if (!MemoryPackFormatterProvider.IsRegistered<List<(int, bool, byte[], byte[])>>())
				{
					goto __obf_state_2396_0;
				}
				goto IL_006a;
			__obf_state_2396_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<DungeonSyncFrame>>)(new ListFormatter<DungeonSyncFrame>()));
				goto IL_0217;
			__obf_state_2396_11:
				if (!MemoryPackFormatterProvider.IsRegistered<List<DungeonSyncFrame>>())
				{
					goto __obf_state_2396_6;
				}
				goto IL_0217;
			__obf_state_2396_default:
				if (!MemoryPackFormatterProvider.IsRegistered<DungeonRecord>())
				{
					goto __obf_state_2396_3;
				}
				goto IL_020c;
			__obf_state_2396_15:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<byte[]>)(new ArrayFormatter<byte>()));
				goto IL_00c7;
			__obf_state_2396_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DungeonRecord[]>)(new ArrayFormatter<DungeonRecord>()));
				goto IL_00d2;
			__obf_state_2396_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				goto IL_0134;
			__obf_state_2396_10:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<int[]>)(new ArrayFormatter<int>()));
				return;
			__obf_state_2396_5:
				if (!MemoryPackFormatterProvider.IsRegistered<List<DungeonFrameHash>>())
				{
					goto __obf_state_2396_13;
				}
				goto IL_024a;
			__obf_state_2396_7:
				if (!MemoryPackFormatterProvider.IsRegistered<int[]>())
				{
					goto __obf_state_2396_10;
				}
				return;
			__obf_state_2396_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<(int, bool, byte[], byte[])>>)(new ListFormatter<(int, bool, byte[], byte[])>()));
				goto IL_006a;
			__obf_state_2396_13:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<DungeonFrameHash>>)(new ListFormatter<DungeonFrameHash>()));
				goto IL_024a;
			__obf_state_2396_12:
				if (!MemoryPackFormatterProvider.IsRegistered<byte[]>())
				{
					goto __obf_state_2396_15;
				}
				goto IL_00c7;
			__obf_state_2396_4:
				if (!MemoryPackFormatterProvider.IsRegistered<(int, bool, byte[], byte[])>())
				{
					goto __obf_state_2396_16;
				}
				goto IL_00dd;
			__obf_state_2396_9:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<DungeonRecord[]>())
					{
						goto __obf_state_2396_2;
					}
					goto IL_00d2;
				}
			IL_0134:
				goto __obf_state_2396_5;
			IL_006a:
				goto __obf_state_2396_4;
			IL_020c:
				goto __obf_state_2396_9;
			IL_024a:
				goto __obf_state_2396_7;
			IL_00d2:
				goto __obf_state_2396_17;
			IL_00c7:
				goto __obf_state_2396_11;
			IL_00dd:
				goto __obf_state_2396_12;
			IL_0217:
				goto __obf_state_2396_14;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DungeonRecord? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 16 : 16);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.fightType, in value.sceneId, in value.seed);
			writer.WriteValue(in value.teamDatas);
			writer.WriteUnmanaged(in value.currentFrame);
			ListFormatter.SerializePackable(ref writer, value.framelst);
			writer.WriteUnmanaged(in value.winGroup, in value.app_ver, in value.res_ver, in value.hash_code);
			writer.WriteValue(in value.roundFeature);
			writer.WriteUnmanaged(in value.battleID);
			ListFormatter.SerializePackable(ref writer, value.frameHashes);
			writer.WriteUnmanagedArray(value.tacticRoleIds);
			writer.WriteUnmanaged(in value.enemyLineupRuleId);
			writer.WriteUnmanagedArray(value.patchHash);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DungeonRecord? value)
		{
			int num = 89;
			int num11 = default;
			byte b = default;
			int num7 = default;
			int num4 = default;
			uint num8 = default;
			uint num9 = default;
			byte[] array2 = default;
			int num5 = default;
			int num6 = default;
			List<DungeonSyncFrame> list = default;
			int[] array = default;
			byte b2 = default;
			int num3 = default;
			List<int> list3 = default;
			int num10 = default;
			List<DungeonFrameHash> list4 = default;
			List<(int, bool, byte[], byte[])> list2 = default;
			ulong num2 = default;
			int num12 = default;
			while (true)
			{
				switch (num)
				{
				case 30:
					value.enemyLineupRuleId = num11;
					goto IL_1247;
				case 4:
					if (9 <= b)
					{
						num = 81;
						break;
					}
					goto IL_04b8;
				case 59:
					value.winGroup = num7;
					goto IL_0675;
				case 35:
					value.sceneId = num4;
					goto IL_0848;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<uint>(out num8);
					if (b != 8)
					{
						num = 53;
						break;
					}
					goto IL_0546;
				case 42:
					if ((1) <= b)
					{
						num = 6;
						break;
					}
					goto IL_020f;
				case 102:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<uint>(out num9);
					if (b != 9)
					{
						num = 72;
						break;
					}
					goto IL_0546;
				case 109:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanagedArray(ref array2);
					_ = 16;
					goto IL_0546;
				case 86:
					if (11 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0a67;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num5);
					if (b != 3)
					{
						num = 50;
						break;
					}
					goto IL_0546;
				case 37:
					value.app_ver = num8;
					goto IL_049c;
				case 92:
					value.seed = num5;
					goto IL_11e8;
				case 54:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 79;
						break;
					}
					goto IL_04c4;
				case 83:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num6);
					if (b != 5)
					{
						num = 76;
						break;
					}
					goto IL_0546;
				case 49:
					value.framelst = list;
					goto IL_0281;
				case 46:
					value.seed = num5;
					goto IL_01f5;
				case 71:
					num = ((value != null) ? 88 : 84);
					break;
				case 11:
					if (9 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0b02;
				case 104:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 13;
						break;
					}
					goto IL_069b;
				case 10:
					value.tacticRoleIds = array;
					goto IL_0ea7;
				case 23:
					num = ((b > b2) ? 51 : 71);
					break;
				case 6:
					value.fightType = num3;
					goto IL_020f;
				case 93:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 91;
						break;
					}
					goto IL_0a9c;
				case 13:
					value.tacticRoleIds = array;
					goto IL_069b;
				case 67:
					if (6 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0281;
				case 20:
					if (2 <= b)
					{
						num = 55;
						break;
					}
					goto IL_082c;
				case 47:
					value.roundFeature = list3;
					goto IL_0a67;
				case 75:
					value.battleID = num10;
					goto IL_0702;
				case 45:
					ListFormatter.DeserializePackable(ref reader, ref list4);
					if (b != 13)
					{
						num = 74;
						break;
					}
					goto IL_0546;
				case 38:
					value.teamDatas = list2;
					goto IL_028d;
				case 80:
					if (4 <= b)
					{
						num = 38;
						break;
					}
					goto IL_028d;
				case 90:
					value.teamDatas = list2;
					goto IL_0b0e;
				case 8:
					value.res_ver = num9;
					goto IL_0b02;
				case 17:
					if (16 <= b)
					{
						num = 82;
						break;
					}
					return;
				case 14:
					if ((12) <= b)
					{
						num = 75;
						break;
					}
					goto IL_0702;
				case 74:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanagedArray(ref array);
					if (b != 14)
					{
						num = 69;
						break;
					}
					goto IL_0546;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ulong>(out num2);
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 62;
						break;
					}
					goto IL_0546;
				case 76:
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (b != 6)
					{
						num = 105;
						break;
					}
					goto IL_0546;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num10);
					if (b != (12))
					{
						num = 58;
						break;
					}
					goto IL_0546;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ulong>(out num2);
					if (b != 10)
					{
						num = 29;
						break;
					}
					goto IL_0546;
				case 97:
					value.app_ver = num8;
					goto IL_0ef0;
				case 33:
					value.frameHashes = list4;
					goto IL_09a1;
				case 105:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num7);
					if (b != 7)
					{
						num = 16;
						break;
					}
					goto IL_0546;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != (1))
					{
						num = 48;
						break;
					}
					goto IL_0546;
				case 99:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 30;
						break;
					}
					goto IL_1247;
				case 63:
					value.winGroup = num7;
					goto IL_0b7b;
				case 41:
					value.patchHash = array2;
					return;
				case 91:
					value.battleID = num10;
					goto IL_0a9c;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_0546;
				case 55:
					value.sceneId = num4;
					goto IL_082c;
				case 9:
					if (5 <= b)
					{
						num = 21;
						break;
					}
					goto IL_07a7;
				case 73:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 10;
						break;
					}
					goto IL_0ea7;
				case 101:
					if (5 <= b)
					{
						num = 68;
						break;
					}
					goto IL_10ea;
				case 52:
					value.hash_code = num2;
					goto IL_0fec;
				case 34:
					if (3 <= b)
					{
						num = 46;
						break;
					}
					goto IL_01f5;
				case 107:
					ListFormatter.DeserializePackable(ref reader, ref list);
					if (b != 6)
					{
						num = 87;
						break;
					}
					goto IL_0546;
				case 88:
					num3 = value.fightType;
					num4 = value.sceneId;
					num5 = value.seed;
					list2 = value.teamDatas;
					num6 = value.currentFrame;
					list = value.framelst;
					num7 = value.winGroup;
					num8 = value.app_ver;
					num9 = value.res_ver;
					num2 = value.hash_code;
					list3 = value.roundFeature;
					num10 = value.battleID;
					list4 = value.frameHashes;
					array = value.tacticRoleIds;
					num11 = value.enemyLineupRuleId;
					array2 = value.patchHash;
					goto IL_0647;
				case 60:
					if (value != null)
					{
						goto IL_07cd;
					}
					goto IL_108a;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					if (b != 2)
					{
						num = 94;
						break;
					}
					goto IL_0546;
				case 12:
					if (4 <= b)
					{
						num = 90;
						break;
					}
					goto IL_0b0e;
				case 87:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num7);
					if (b != 7)
					{
						num = 95;
						break;
					}
					goto IL_0546;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list3);
					if (b != 11)
					{
						num = 61;
						break;
					}
					goto IL_0546;
				case 96:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num11);
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 85;
						break;
					}
					goto IL_0546;
				case 77:
					if (13 <= b)
					{
						num = 33;
						break;
					}
					goto IL_09a1;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != (1))
					{
						num = 27;
						break;
					}
					goto IL_0546;
				case 65:
					if (7 <= b)
					{
						num = 59;
						break;
					}
					goto IL_0675;
				case 24:
					value = null;
					return;
				case 94:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num5);
					if (b != 3)
					{
						num = 31;
						break;
					}
					goto IL_0546;
				case 81:
					value.res_ver = num9;
					goto IL_04b8;
				case 85:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanagedArray(ref array2);
					if (b != 16)
					{
					}
					goto IL_0546;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num11);
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 109;
						break;
					}
					goto IL_0546;
				case 95:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<uint>(out num8);
					if (b != 8)
					{
						num = 102;
						break;
					}
					goto IL_0546;
				case 108:
					if (8 <= b)
					{
						num = 37;
						break;
					}
					goto IL_049c;
				case 70:
					if (6 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0783;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 24;
						break;
					}
					num12 = (MemoryPackSerializer.release ? 16 : 16);
					num = 56;
					break;
				case 68:
					value.currentFrame = num6;
					goto IL_10ea;
				case 0:
					value.hash_code = num2;
					goto IL_0fd4;
				case 21:
					value.currentFrame = num6;
					goto IL_07a7;
				case 7:
					num = ((value != null) ? 44 : 66);
					break;
				case 82:
					value.patchHash = array2;
					return;
				case 103:
					if (2 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0848;
				case 32:
					if (8 <= b)
					{
						num = 97;
						break;
					}
					goto IL_0ef0;
				case 44:
					num3 = value.fightType;
					num4 = value.sceneId;
					num5 = value.seed;
					list2 = value.teamDatas;
					num6 = value.currentFrame;
					list = value.framelst;
					num7 = value.winGroup;
					num8 = value.app_ver;
					num9 = value.res_ver;
					num2 = value.hash_code;
					list3 = value.roundFeature;
					num10 = value.battleID;
					list4 = value.frameHashes;
					array = value.tacticRoleIds;
					num11 = value.enemyLineupRuleId;
					array2 = value.patchHash;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num5);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<(int, bool, byte[], byte[])>?*)((UIntPtr)(&list2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num6);
					ListFormatter.DeserializePackable(ref reader, ref list);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num7);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<uint>(out num8);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<uint>(out num9);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ulong>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num10);
					ListFormatter.DeserializePackable(ref reader, ref list4);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanagedArray(ref array);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num11);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanagedArray(ref array2);
					goto IL_07cd;
				case 84:
					num3 = 0;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					num5 = ExprUtility.Multiply((-1691519837), (0));
					list2 = null;
					num6 = ExprUtility.Multiply((-1691519837), (0));
					list = null;
					num7 = ExprUtility.Multiply((-1691519837), (0));
					num8 = (uint)ExprUtility.Multiply((-1691519837), (0));
					num9 = (uint)ExprUtility.Multiply((-1691519837), (0));
					num2 = (ulong)(0);
					list3 = null;
					num10 = 0;
					list4 = null;
					array = null;
					num11 = 0;
					array2 = null;
					goto IL_0647;
				case 106:
					if (7 <= b)
					{
						num = 63;
						break;
					}
					goto IL_0b7b;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num6);
					if (b != 5)
					{
						num = 107;
						break;
					}
					goto IL_0546;
				case 26:
					value.frameHashes = list4;
					goto IL_12a7;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list3);
					if (b != 11)
					{
						num = 18;
						break;
					}
					goto IL_0546;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int>(out num3, out num4, out num5);
					list2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<(int, bool, byte[], byte[])>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num6);
					list = ListFormatter.DeserializePackable<DungeonSyncFrame>(ref reader);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, uint, uint, ulong>(out num7, out num8, out num9, out num2);
					list3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num10);
					list4 = ListFormatter.DeserializePackable<DungeonFrameHash>(ref reader);
					array = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanagedArray<int>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num11);
					array2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanagedArray<byte>();
					goto IL_108a;
				case 40:
					value = new DungeonRecord();
					num = (MemoryPackSerializer.release ? 28 : 42);
					break;
				case 79:
					value.roundFeature = list3;
					goto IL_04c4;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanagedArray(ref array);
					if (b != 14)
					{
						num = 96;
						break;
					}
					goto IL_0546;
				case 2:
					if (10 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0fd4;
				case 58:
					ListFormatter.DeserializePackable(ref reader, ref list4);
					if (b != 13)
					{
						num = 64;
						break;
					}
					goto IL_0546;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<(int, bool, byte[], byte[])>?*)((UIntPtr)(&list2)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 5;
						break;
					}
					goto IL_0546;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<(int, bool, byte[], byte[])>?*)((UIntPtr)(&list2)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 83;
						break;
					}
					goto IL_0546;
				case 22:
					if (13 <= b)
					{
						num = 26;
						break;
					}
					goto IL_12a7;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num10);
					if (b != (12))
					{
						num = 45;
						break;
					}
					goto IL_0546;
				case 36:
					if (3 <= b)
					{
						num = 92;
						break;
					}
					goto IL_11e8;
				case 56:
					b2 = (byte)num12;
					num = ((b == b2) ? 7 : 23);
					break;
				case 78:
					if (16 <= b)
					{
						num = 41;
						break;
					}
					return;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<uint>(out num9);
					if (b != 9)
					{
						num = 25;
						break;
					}
					goto IL_0546;
				case 1:
					value.enemyLineupRuleId = num11;
					goto IL_11dc;
				case 98:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 1;
						break;
					}
					goto IL_11dc;
				case 51:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(DungeonRecord)), ((b2)), ((b)));
					return;
				case 100:
					if (10 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0fec;
				case 57:
					value.fightType = num3;
					goto IL_039d;
				case 19:
					value.fightType = num3;
					value.sceneId = num4;
					value.seed = num5;
					value.teamDatas = list2;
					value.currentFrame = num6;
					value.framelst = list;
					value.winGroup = num7;
					value.app_ver = num8;
					value.res_ver = num9;
					value.hash_code = num2;
					value.roundFeature = list3;
					value.battleID = num10;
					value.frameHashes = list4;
					value.tacticRoleIds = array;
					value.enemyLineupRuleId = num11;
					value.patchHash = array2;
					return;
				case 3:
					value.framelst = list;
					goto IL_0783;
				case 28:
					{
						if ((1) <= b)
						{
							num = 57;
							break;
						}
						goto IL_039d;
					}
					IL_039d:
					num = 103;
					break;
					IL_11dc:
					num = 17;
					break;
					IL_0675:
					num = 32;
					break;
					IL_0b0e:
					num = 9;
					break;
					IL_0a67:
					num = 93;
					break;
					IL_028d:
					num = 101;
					break;
					IL_12a7:
					num = 104;
					break;
					IL_0702:
					num = 22;
					break;
					IL_082c:
					num = 34;
					break;
					IL_0fd4:
					num = 86;
					break;
					IL_1247:
					num = 78;
					break;
					IL_0a9c:
					num = 77;
					break;
					IL_0783:
					num = 106;
					break;
					IL_04b8:
					num = 100;
					break;
					IL_020f:
					num = 20;
					break;
					IL_0ea7:
					num = 98;
					break;
					IL_069b:
					num = 99;
					break;
					IL_0b02:
					num = 2;
					break;
					IL_07cd:
					num = 19;
					break;
					IL_108a:
					num = 40;
					break;
					IL_0647:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 15 : 43);
						break;
					}
					goto IL_0546;
					IL_0546:
					num = 60;
					break;
					IL_01f5:
					num = 80;
					break;
					IL_0fec:
					num = 54;
					break;
					IL_0281:
					num = 65;
					break;
					IL_10ea:
					num = 67;
					break;
					IL_0848:
					num = 36;
					break;
					IL_07a7:
					num = 70;
					break;
					IL_0b7b:
					num = 108;
					break;
					IL_04c4:
					num = 14;
					break;
					IL_09a1:
					num = 73;
					break;
					IL_0ef0:
					num = 4;
					break;
					IL_11e8:
					num = 12;
					break;
					IL_049c:
					num = 11;
					break;
				}
			}
		}
	}
}
