namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class FriendItemData : IMemoryPackable<FriendItemData>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FriendItemDataFormatter : MemoryPackFormatter<FriendItemData>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FriendItemData value)
			{
				FriendItemData.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FriendItemData value)
			{
				FriendItemData.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("DirectoryId")]
		[MemoryPackOrder(0)]
		public int DirectoryId;

		[fsSerializeAs("RecentMsg")]
		[MemoryPackOrder(1)]
		public PhoneTxt RecentMsg;

		[fsSerializeAs("RedPoint")]
		[MemoryPackOrder(2)]
		public bool RedPoint = (byte)(1) != 0;

		[fsSerializeAs("RenameId")]
		[MemoryPackOrder(3)]
		public int RenameId;

		static FriendItemData()
		{
			FriendItemData.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2502_default;
			__obf_state_2502_0:
				if (!MemoryPackFormatterProvider.IsRegistered<FriendItemData[]>())
				{
					goto __obf_state_2502_1;
				}
				return;
			__obf_state_2502_default:
				if (!MemoryPackFormatterProvider.IsRegistered<FriendItemData>())
				{
					goto __obf_state_2502_2;
				}
				goto IL_0034;
			__obf_state_2502_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FriendItemData[]>)(new ArrayFormatter<FriendItemData>()));
				return;
			__obf_state_2502_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<FriendItemData>)(new FriendItemDataFormatter()));
					goto IL_0034;
				}
			IL_0034:
				goto __obf_state_2502_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FriendItemData? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.DirectoryId);
			writer.WritePackable(in value.RecentMsg);
			writer.WriteUnmanaged(in value.RedPoint, in value.RenameId);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FriendItemData? value)
		{
			int num = 20;
			byte b = default;
			bool redPoint = default;
			int renameId = default;
			PhoneTxt recentMsg = default;
			int directoryId = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 5:
					if (3 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0377;
				case 11:
					value.RedPoint = redPoint;
					goto IL_05b7;
				case 9:
					value.RenameId = renameId;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 16 : 22);
					}
					else
					{
						num = 31;
					}
					break;
				case 7:
					num = ((value == null) ? 13 : 36);
					break;
				case 37:
					if ((1) <= b)
					{
						num = 1;
						break;
					}
					goto IL_03af;
				case 24:
					value.RenameId = renameId;
					return;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref recentMsg);
					if (b != 2)
					{
						num = 17;
						break;
					}
					goto IL_043c;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref recentMsg);
					if (b != 2)
					{
						num = 29;
						break;
					}
					goto IL_043c;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out renameId);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
					}
					goto IL_043c;
				case 38:
					directoryId = value.DirectoryId;
					recentMsg = value.RecentMsg;
					redPoint = value.RedPoint;
					renameId = value.RenameId;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out directoryId);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref recentMsg);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out redPoint);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out renameId);
					goto IL_00fb;
				case 23:
					if ((1) <= b)
					{
						num = 33;
						break;
					}
					goto IL_027e;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out redPoint);
					if (b != 3)
					{
						num = 0;
						break;
					}
					goto IL_043c;
				case 34:
					value.RecentMsg = recentMsg;
					goto IL_022c;
				case 18:
					b2 = (byte)num3;
					num = ((b == b2) ? 32 : 30);
					break;
				case 31:
					value = null;
					return;
				case 6:
					if (2 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0300;
				case 15:
					value.RecentMsg = recentMsg;
					goto IL_0300;
				case 30:
					num = ((b <= b2) ? 7 : 27);
					break;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out renameId);
					ExprUtility.Add((2018297415), (-2018297411));
					goto IL_043c;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out directoryId);
					if (b != (1))
					{
						num = 12;
						break;
					}
					goto IL_043c;
				case 1:
					value.DirectoryId = directoryId;
					goto IL_03af;
				case 8:
					if (2 <= b)
					{
						num = 34;
						break;
					}
					goto IL_022c;
				case 26:
					value.DirectoryId = directoryId;
					value.RecentMsg = recentMsg;
					value.RedPoint = redPoint;
					value.RenameId = renameId;
					return;
				case 19:
					value.RedPoint = redPoint;
					goto IL_0377;
				case 13:
					directoryId = 0;
					recentMsg = null;
					redPoint = (byte)(0) != 0;
					renameId = 0;
					goto IL_041b;
				case 3:
					value = new FriendItemData();
					num = ((!MemoryPackSerializer.release) ? 23 : 37);
					break;
				case 22:
					num2 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0648;
				case 21:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 9;
						break;
					}
					return;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out redPoint);
					if (b != 3)
					{
						num = 28;
						break;
					}
					goto IL_043c;
				case 27:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(FriendItemData)), ((b2)), ((b)));
					return;
				case 33:
					value.DirectoryId = directoryId;
					goto IL_027e;
				case 14:
					if (value != null)
					{
						goto IL_00fb;
					}
					goto IL_028a;
				case 16:
					num2 = 4;
					goto IL_0648;
				case 32:
					num = ((value == null) ? 2 : 38);
					break;
				case 36:
					directoryId = value.DirectoryId;
					recentMsg = value.RecentMsg;
					redPoint = value.RedPoint;
					renameId = value.RenameId;
					goto IL_041b;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out directoryId);
					if (b != (1))
					{
						num = 10;
						break;
					}
					goto IL_043c;
				case 25:
					if (3 <= b)
					{
						num = 11;
						break;
					}
					goto IL_05b7;
				case 35:
					if (4 <= b)
					{
						num = 24;
						break;
					}
					return;
				case 2:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out directoryId);
						recentMsg = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<PhoneTxt>();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out redPoint, out renameId);
						goto IL_028a;
					}
					IL_027e:
					num = 8;
					break;
					IL_028a:
					num = 3;
					break;
					IL_00fb:
					num = 26;
					break;
					IL_0648:
					num3 = num2;
					num = 18;
					break;
					IL_041b:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 4 : 39);
						break;
					}
					goto IL_043c;
					IL_05b7:
					num = 35;
					break;
					IL_043c:
					num = 14;
					break;
					IL_03af:
					num = 6;
					break;
					IL_0300:
					num = 25;
					break;
					IL_0377:
					num = 21;
					break;
					IL_022c:
					num = 5;
					break;
				}
			}
		}
	}
}
