namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class NpcScatteringInfo : ScatteringInfo, IMemoryPackable<NpcScatteringInfo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class NpcScatteringInfoFormatter : MemoryPackFormatter<NpcScatteringInfo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref NpcScatteringInfo value)
			{
				NpcScatteringInfo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref NpcScatteringInfo value)
			{
				NpcScatteringInfo.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("alias")]
		[MemoryPackOrder(0)]
		public string alias;

		[fsSerializeAs("owned")]
		[MemoryPackOrder(1)]
		public bool owned = (byte)(1) != 0;

		[fsSerializeAs("group")]
		[MemoryPackOrder(2)]
		public int group;

		static NpcScatteringInfo()
		{
			NpcScatteringInfo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2492_default;
			__obf_state_2492_3:
				if (!MemoryPackFormatterProvider.IsRegistered<NpcScatteringInfo[]>())
				{
					goto __obf_state_2492_2;
				}
				return;
			__obf_state_2492_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<NpcScatteringInfo[]>)(new ArrayFormatter<NpcScatteringInfo>()));
				return;
			__obf_state_2492_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<NpcScatteringInfo>)(new NpcScatteringInfoFormatter()));
				goto IL_0044;
			__obf_state_2492_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<NpcScatteringInfo>())
					{
						goto __obf_state_2492_0;
					}
					goto IL_0044;
				}
			IL_0044:
				goto __obf_state_2492_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref NpcScatteringInfo? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.id, in value.pos, in value.hidden, in value.rotation);
			writer.WriteString(value.alias);
			writer.WriteUnmanaged(in value.owned, in value.group);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref NpcScatteringInfo? value)
		{
			int num = 0;
			int num3 = default;
			bool flag2 = default;
			TSQuaternion tSQuaternion = default;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			int num4 = default;
			TSVector tSVector = default;
			bool flag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_06c1;
				case 44:
					value.owned = flag2;
					goto IL_092c;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSQuaternion>(out tSQuaternion);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 55;
						break;
					}
					goto IL_06c1;
				case 26:
					value.id = num2;
					goto IL_067f;
				case 48:
					value = new NpcScatteringInfo();
					num = (MemoryPackSerializer.release ? 53 : 6);
					break;
				case 52:
					if (5 <= b)
					{
						num = 25;
						break;
					}
					goto IL_05c5;
				case 19:
					if (2 <= b)
					{
						num = 37;
						break;
					}
					goto IL_034d;
				case 1:
					b2 = (byte)num4;
					num = ((b == b2) ? 51 : 10);
					break;
				case 13:
					value.group = num3;
					return;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_06c1;
				case 27:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0218;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num4 = (MemoryPackSerializer.release ? 7 : 7);
						num = 1;
					}
					else
					{
						num = 43;
					}
					break;
				case 3:
					if (7 <= b)
					{
						num = 13;
						break;
					}
					return;
				case 45:
					value.rotation = tSQuaternion;
					goto IL_02f9;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					if (b != 2)
					{
						num = 7;
						break;
					}
					goto IL_06c1;
				case 10:
					num = ((b <= b2) ? 30 : 23);
					break;
				case 23:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(NpcScatteringInfo)), ((b2)), ((b)));
					return;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSQuaternion>(out tSQuaternion);
					if (b != 4)
					{
						num = 18;
						break;
					}
					goto IL_06c1;
				case 11:
					value.pos = tSVector;
					goto IL_0218;
				case 51:
					num = ((value == null) ? 31 : 38);
					break;
				case 43:
					value = null;
					return;
				case 30:
					num = ((value == null) ? 39 : 9);
					break;
				case 37:
					value.pos = tSVector;
					goto IL_034d;
				case 17:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0628;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 6)
					{
						num = 20;
						break;
					}
					goto IL_06c1;
				case 35:
					if (6 <= b)
					{
						num = 44;
						break;
					}
					goto IL_092c;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 3)
					{
						num = 54;
						break;
					}
					goto IL_06c1;
				case 24:
					if (5 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0492;
				case 22:
					value.hidden = flag;
					goto IL_0628;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 14;
						break;
					}
					goto IL_06c1;
				case 49:
					if (value == null)
					{
						goto IL_010d;
					}
					goto IL_016c;
				case 15:
					if (7 <= b)
					{
						num = 40;
						break;
					}
					return;
				case 6:
					if ((1) <= b)
					{
						num = 33;
						break;
					}
					goto IL_0184;
				case 9:
					num2 = value.id;
					tSVector = value.pos;
					flag = value.hidden;
					tSQuaternion = value.rotation;
					text = value.alias;
					flag2 = value.owned;
					num3 = value.group;
					goto IL_0603;
				case 34:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0359;
				case 16:
					value.rotation = tSQuaternion;
					goto IL_0920;
				case 32:
					if (4 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0920;
				case 4:
					if (4 <= b)
					{
						num = 45;
						break;
					}
					goto IL_02f9;
				case 40:
					value.group = num3;
					return;
				case 47:
					value.owned = flag2;
					goto IL_042a;
				case 18:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 50;
						break;
					}
					goto IL_06c1;
				case 46:
					if (6 <= b)
					{
						num = 47;
						break;
					}
					goto IL_042a;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 6)
					{
						num = 5;
						break;
					}
					goto IL_06c1;
				case 42:
					value.alias = text;
					goto IL_0492;
				case 33:
					value.id = num2;
					goto IL_0184;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, TSVector, bool, TSQuaternion>(out num2, out tSVector, out flag, out tSQuaternion);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out flag2, out num3);
					goto IL_010d;
				case 53:
					if ((1) <= b)
					{
						num = 26;
						break;
					}
					goto IL_067f;
				case 55:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 12;
						break;
					}
					goto IL_06c1;
				case 21:
					value.id = num2;
					value.pos = tSVector;
					value.hidden = flag;
					value.rotation = tSQuaternion;
					value.alias = text;
					value.owned = flag2;
					value.group = num3;
					return;
				case 39:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					tSVector = default;
					flag = (byte)(0) != 0;
					tSQuaternion = default;
					text = null;
					flag2 = (byte)(0) != 0;
					num3 = 0;
					goto IL_0603;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 3)
					{
						num = 41;
						break;
					}
					goto IL_06c1;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != (1))
					{
						num = 2;
						break;
					}
					goto IL_06c1;
				case 29:
					value.hidden = flag;
					goto IL_0359;
				case 38:
					num2 = value.id;
					tSVector = value.pos;
					flag = value.hidden;
					tSQuaternion = value.rotation;
					text = value.alias;
					flag2 = value.owned;
					num3 = value.group;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSQuaternion>(out tSQuaternion);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_016c;
				case 25:
					value.alias = text;
					goto IL_05c5;
				case 14:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
						if (b != 2)
						{
							num = 8;
							break;
						}
						goto IL_06c1;
					}
					IL_06c1:
					num = 49;
					break;
					IL_042a:
					num = 15;
					break;
					IL_034d:
					num = 17;
					break;
					IL_0920:
					num = 52;
					break;
					IL_02f9:
					num = 24;
					break;
					IL_0359:
					num = 4;
					break;
					IL_0603:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 28 : 36);
						break;
					}
					goto IL_06c1;
					IL_0184:
					num = 19;
					break;
					IL_05c5:
					num = 46;
					break;
					IL_016c:
					num = 21;
					break;
					IL_010d:
					num = 48;
					break;
					IL_092c:
					num = 3;
					break;
					IL_0492:
					num = 35;
					break;
					IL_0218:
					num = 34;
					break;
					IL_0628:
					num = 32;
					break;
					IL_067f:
					num = 27;
					break;
				}
			}
		}
	}
}
