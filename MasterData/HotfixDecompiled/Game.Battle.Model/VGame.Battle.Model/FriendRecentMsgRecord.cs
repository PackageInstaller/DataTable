namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class FriendRecentMsgRecord : IMemoryPackable<FriendRecentMsgRecord>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FriendRecentMsgRecordFormatter : MemoryPackFormatter<FriendRecentMsgRecord>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FriendRecentMsgRecord value)
			{
				FriendRecentMsgRecord.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FriendRecentMsgRecord value)
			{
				FriendRecentMsgRecord.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("FriendId")]
		[MemoryPackOrder(0)]
		public int FriendId;

		[fsSerializeAs("Msg")]
		[MemoryPackOrder(1)]
		public PhoneTxt Msg;

		static FriendRecentMsgRecord()
		{
			FriendRecentMsgRecord.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2506_default;
			__obf_state_2506_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FriendRecentMsgRecord>)(new FriendRecentMsgRecordFormatter()));
				goto IL_001e;
			__obf_state_2506_default:
				if (!MemoryPackFormatterProvider.IsRegistered<FriendRecentMsgRecord>())
				{
					goto __obf_state_2506_0;
				}
				goto IL_001e;
			__obf_state_2506_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FriendRecentMsgRecord[]>)(new ArrayFormatter<FriendRecentMsgRecord>()));
				return;
			__obf_state_2506_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<FriendRecentMsgRecord[]>())
					{
						goto __obf_state_2506_2;
					}
					return;
				}
			IL_001e:
				goto __obf_state_2506_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FriendRecentMsgRecord? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.FriendId);
			writer.WritePackable(in value.Msg);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FriendRecentMsgRecord? value)
		{
			int num = 11;
			int friendId = default;
			PhoneTxt msg = default;
			byte b2 = default;
			int num2 = default;
			byte b = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					friendId = value.FriendId;
					msg = value.Msg;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out friendId);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref msg);
					goto IL_007b;
				case 2:
					b2 = (byte)num2;
					num = ((b == b2) ? 7 : 21);
					break;
				case 10:
					value = null;
					return;
				case 18:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(FriendRecentMsgRecord)), ((b2)), ((b)));
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
						num = 2;
					}
					else
					{
						num = 10;
					}
					break;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out friendId);
					if (b != (1))
					{
						num = 0;
						break;
					}
					goto IL_0202;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref msg);
					if (b != 2)
					{
					}
					goto IL_0202;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref msg);
					_ = 2;
					goto IL_0202;
				case 8:
					friendId = ExprUtility.Multiply((-1691519837), (0));
					msg = null;
					goto IL_031e;
				case 24:
					friendId = value.FriendId;
					msg = value.Msg;
					goto IL_031e;
				case 4:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					return;
				case 20:
					num = ((value != null) ? 24 : 8);
					break;
				case 6:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					return;
				case 25:
					value.Msg = msg;
					return;
				case 22:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_0284;
				case 7:
					num = ((value != null) ? 15 : 16);
					break;
				case 23:
					if ((1) <= b)
					{
						num = 1;
						break;
					}
					goto IL_009a;
				case 9:
					value = new FriendRecentMsgRecord();
					num = ((!MemoryPackSerializer.release) ? 23 : 22);
					break;
				case 21:
					num = ((b > b2) ? 18 : 20);
					break;
				case 1:
					value.FriendId = friendId;
					goto IL_009a;
				case 3:
					value.FriendId = friendId;
					goto IL_0284;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out friendId);
					if (b != (1))
					{
						num = 17;
						break;
					}
					goto IL_0202;
				case 5:
					value.Msg = msg;
					return;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out friendId);
					msg = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<PhoneTxt>();
					goto IL_0305;
				case 12:
					if (value != null)
					{
						goto IL_007b;
					}
					goto IL_0305;
				case 19:
					{
						value.FriendId = friendId;
						value.Msg = msg;
						return;
					}
					IL_0305:
					num = 9;
					break;
					IL_031e:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 14 : 13);
						break;
					}
					goto IL_0202;
					IL_007b:
					num = 19;
					break;
					IL_009a:
					num = 4;
					break;
					IL_0284:
					num = 6;
					break;
					IL_0202:
					num = 12;
					break;
				}
			}
		}
	}
}
