namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class DirectoryFriend : IMemoryPackable<DirectoryFriend>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class DirectoryFriendFormatter : MemoryPackFormatter<DirectoryFriend>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DirectoryFriend value)
			{
				DirectoryFriend.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DirectoryFriend value)
			{
				DirectoryFriend.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("DirectoryId")]
		[MemoryPackOrder(0)]
		public int DirectoryId = ExprUtility.Multiply((844946979), (919615360));

		[fsSerializeAs("FriendId")]
		[MemoryPackOrder(1)]
		public int FriendId = 10000000;

		[fsSerializeAs("To")]
		[MemoryPackOrder(2)]
		public int To = 10000000;

		public static implicit operator DirectoryFriend(int directoryId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_008f;
			IL_008f:
			num = 1;
			goto IL_0008;
			IL_0008:
			DirectoryFriend directoryFriend6 = default;
			DirectoryFriend directoryFriend8 = default;
			int num5 = default;
			int num2 = default;
			DirectoryFriend directoryFriend2 = default;
			DirectoryFriend directoryFriend = default;
			while (true)
			{
				DirectoryFriend directoryFriend3;
				DirectoryFriend directoryFriend4;
				int num3;
				DirectoryFriend directoryFriend5;
				DirectoryFriend directoryFriend7;
				int num4;
				switch (num)
				{
				case 0:
					directoryFriend3 = directoryFriend6;
					directoryFriend8.DirectoryId = num5;
					directoryFriend4 = directoryFriend3;
					num3 = directoryId;
					if (TraceRt.On)
					{
						num2 = num3;
						directoryFriend2 = directoryFriend4;
						directoryFriend = directoryFriend3;
						num = 4;
						continue;
					}
					goto IL_00de;
				case 1:
					directoryFriend5 = new DirectoryFriend();
					directoryFriend7 = directoryFriend5;
					num4 = directoryId;
					if (TraceRt.On)
					{
						num5 = num4;
						directoryFriend8 = directoryFriend7;
						directoryFriend6 = directoryFriend5;
						num = 5;
						continue;
					}
					goto IL_00bf;
				case 5:
					directoryFriend5 = directoryFriend6;
					directoryFriend7 = directoryFriend8;
					num4 = TraceRt.WI((num5), (517901888));
					goto IL_00bf;
				case 4:
					directoryFriend3 = directoryFriend;
					directoryFriend4 = directoryFriend2;
					num3 = TraceRt.WI((num2), (177694505));
					goto IL_00de;
				case 3:
					{
						DirectoryFriend result = directoryFriend;
						directoryFriend2.FriendId = num2;
						return result;
					}
					IL_00de:
					num2 = num3;
					directoryFriend2 = directoryFriend4;
					directoryFriend = directoryFriend3;
					num = 3;
					continue;
					IL_00bf:
					num5 = num4;
					directoryFriend8 = directoryFriend7;
					directoryFriend6 = directoryFriend5;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E1((277070512), (directoryId));
			goto IL_008f;
		}

		static DirectoryFriend()
		{
			DirectoryFriend.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2504_default;
			__obf_state_2504_default:
				if (!MemoryPackFormatterProvider.IsRegistered<DirectoryFriend>())
				{
					goto __obf_state_2504_2;
				}
				goto IL_001e;
			__obf_state_2504_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DirectoryFriend[]>)(new ArrayFormatter<DirectoryFriend>()));
				return;
			__obf_state_2504_0:
				if (!MemoryPackFormatterProvider.IsRegistered<DirectoryFriend[]>())
				{
					goto __obf_state_2504_1;
				}
				return;
			__obf_state_2504_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<DirectoryFriend>)(new DirectoryFriendFormatter()));
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_2504_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DirectoryFriend? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.DirectoryId, in value.FriendId, in value.To);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DirectoryFriend? value)
		{
			int num = 6;
			int directoryId = default;
			int friendId = default;
			int to = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 26:
					directoryId = value.DirectoryId;
					friendId = value.FriendId;
					to = value.To;
					goto IL_03f3;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out to);
					if (b != 3)
					{
					}
					goto IL_0223;
				case 20:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 27;
						break;
					}
					goto IL_01bc;
				case 1:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_025c;
				case 15:
					value = new DirectoryFriend();
					num = (MemoryPackSerializer.release ? 3 : 20);
					break;
				case 19:
					value.DirectoryId = directoryId;
					goto IL_00b0;
				case 14:
					value.DirectoryId = directoryId;
					value.FriendId = friendId;
					value.To = to;
					return;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out to);
					_ = 3;
					goto IL_0223;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int>(out directoryId, out friendId, out to);
					goto IL_02da;
				case 27:
					value.DirectoryId = directoryId;
					goto IL_01bc;
				case 5:
					value.To = to;
					return;
				case 16:
					num = ((value == null) ? 9 : 4);
					break;
				case 21:
					value.FriendId = friendId;
					goto IL_01f7;
				case 3:
					if ((1) <= b)
					{
						num = 19;
						break;
					}
					goto IL_00b0;
				case 22:
					value.FriendId = friendId;
					goto IL_025c;
				case 31:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(DirectoryFriend)), ((b2)), ((b)));
					return;
				case 24:
					num = ((value == null) ? 7 : 26);
					break;
				case 0:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					return;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out friendId);
					if (b != 2)
					{
						num = 17;
						break;
					}
					goto IL_0223;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 2;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 3 : 3);
					num = 30;
					break;
				case 2:
					value = null;
					return;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out friendId);
					if (b != 2)
					{
						num = 25;
						break;
					}
					goto IL_0223;
				case 11:
					num = ((b <= b2) ? 24 : 31);
					break;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out directoryId);
					if (b != (1))
					{
						num = 23;
						break;
					}
					goto IL_0223;
				case 29:
					if (2 <= b)
					{
						num = 21;
						break;
					}
					goto IL_01f7;
				case 4:
					directoryId = value.DirectoryId;
					friendId = value.FriendId;
					to = value.To;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out directoryId);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out friendId);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out to);
					goto IL_03ad;
				case 30:
					b2 = (byte)num2;
					num = ((b == b2) ? 16 : 11);
					break;
				case 10:
					if (3 <= b)
					{
						num = 28;
						break;
					}
					return;
				case 7:
					directoryId = ExprUtility.Multiply((-1691519837), (0));
					friendId = 0;
					to = ExprUtility.Multiply((-1691519837), (0));
					goto IL_03f3;
				case 28:
					value.To = to;
					return;
				case 8:
					if (value == null)
					{
						goto IL_02da;
					}
					goto IL_03ad;
				case 12:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out directoryId);
						if (b != (1))
						{
							num = 13;
							break;
						}
						goto IL_0223;
					}
					IL_01f7:
					num = 10;
					break;
					IL_0223:
					num = 8;
					break;
					IL_01bc:
					num = 29;
					break;
					IL_03ad:
					num = 14;
					break;
					IL_02da:
					num = 15;
					break;
					IL_00b0:
					num = 1;
					break;
					IL_03f3:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 18 : 12);
						break;
					}
					goto IL_0223;
					IL_025c:
					num = 0;
					break;
				}
			}
		}
	}
}
