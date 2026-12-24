namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class SiteScatteringInfo : ScatteringInfo, IMemoryPackable<SiteScatteringInfo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SiteScatteringInfoFormatter : MemoryPackFormatter<SiteScatteringInfo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SiteScatteringInfo value)
			{
				SiteScatteringInfo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SiteScatteringInfo value)
			{
				SiteScatteringInfo.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("group")]
		[MemoryPackOrder(0)]
		public int group;

		[fsSerializeAs("key")]
		[MemoryPackOrder(1)]
		public string key;

		[fsSerializeAs("slot")]
		[MemoryPackOrder(2)]
		public bool isSlot;

		static SiteScatteringInfo()
		{
			SiteScatteringInfo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2494_default;
			__obf_state_2494_1:
				if (!MemoryPackFormatterProvider.IsRegistered<SiteScatteringInfo[]>())
				{
					goto __obf_state_2494_2;
				}
				return;
			__obf_state_2494_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SiteScatteringInfo[]>)(new ArrayFormatter<SiteScatteringInfo>()));
				return;
			__obf_state_2494_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SiteScatteringInfo>())
				{
					goto __obf_state_2494_0;
				}
				goto IL_003c;
			__obf_state_2494_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SiteScatteringInfo>)(new SiteScatteringInfoFormatter()));
					goto IL_003c;
				}
			IL_003c:
				goto __obf_state_2494_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SiteScatteringInfo? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.id, in value.pos, in value.hidden, in value.rotation, in value.group);
			writer.WriteString(value.key);
			writer.WriteUnmanaged(in value.isSlot);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SiteScatteringInfo? value)
		{
			int num = 8;
			byte b = default;
			int num2 = default;
			int num3 = default;
			bool flag = default;
			TSVector tSVector = default;
			TSQuaternion tSQuaternion = default;
			bool flag2 = default;
			byte b2 = default;
			int num4 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 32:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0892;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 5)
					{
						num = 10;
						break;
					}
					goto IL_0489;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 26;
						break;
					}
					goto IL_0489;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
					}
					goto IL_0489;
				case 35:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_05d3;
				case 5:
					num = ((value != null) ? 21 : 54);
					break;
				case 16:
					value.isSlot = flag;
					return;
				case 1:
					value.pos = tSVector;
					goto IL_06b3;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSQuaternion>(out tSQuaternion);
					if (b != 4)
					{
						num = 11;
						break;
					}
					goto IL_0489;
				case 45:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 20;
						break;
					}
					goto IL_0489;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 3)
					{
						num = 14;
						break;
					}
					goto IL_0489;
				case 9:
					value.pos = tSVector;
					goto IL_06e3;
				case 18:
					num = ((value == null) ? 33 : 25);
					break;
				case 44:
					value.group = num2;
					goto IL_05a1;
				case 28:
					if (value != null)
					{
						goto IL_02ed;
					}
					goto IL_0589;
				case 30:
					if (5 <= b)
					{
						num = 34;
						break;
					}
					goto IL_02b2;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 5)
					{
						num = 45;
						break;
					}
					goto IL_0489;
				case 31:
					value.id = num3;
					goto IL_0886;
				case 4:
					value.isSlot = flag;
					return;
				case 40:
					if (6 <= b)
					{
						num = 36;
						break;
					}
					goto IL_032f;
				case 49:
					if (4 <= b)
					{
						num = 39;
						break;
					}
					goto IL_06ef;
				case 27:
					value.rotation = tSQuaternion;
					goto IL_05d3;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSQuaternion>(out tSQuaternion);
					if (b != 4)
					{
						num = 55;
						break;
					}
					goto IL_0489;
				case 24:
					value.id = num3;
					value.pos = tSVector;
					value.hidden = flag2;
					value.rotation = tSQuaternion;
					value.group = num2;
					value.key = text;
					value.isSlot = flag;
					return;
				case 2:
					value = null;
					return;
				case 12:
					b2 = (byte)num4;
					num = ((b == b2) ? 18 : 23);
					break;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 3)
					{
						num = 41;
						break;
					}
					goto IL_0489;
				case 39:
					value.rotation = tSQuaternion;
					goto IL_06ef;
				case 6:
					if (3 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0900;
				case 17:
					value.id = num3;
					goto IL_0571;
				case 54:
					num3 = 0;
					tSVector = default;
					flag2 = (byte)(0) != 0;
					tSQuaternion = default;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					text = null;
					flag = (byte)(0) != 0;
					goto IL_0635;
				case 46:
					value = new SiteScatteringInfo();
					num = (MemoryPackSerializer.release ? 51 : 42);
					break;
				case 29:
					value.hidden = flag2;
					goto IL_0892;
				case 36:
					value.key = text;
					goto IL_032f;
				case 19:
					if (7 <= b)
					{
						num = 16;
						break;
					}
					return;
				case 53:
					value.hidden = flag2;
					goto IL_0900;
				case 15:
					if (7 <= b)
					{
						num = 4;
						break;
					}
					return;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_0489;
				case 23:
					num = ((b <= b2) ? 5 : 52);
					break;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, TSVector, bool, TSQuaternion, int>(out num3, out tSVector, out flag2, out tSQuaternion, out num2);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					goto IL_0589;
				case 34:
					value.group = num2;
					goto IL_02b2;
				case 22:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_06e3;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					_ = 7;
					goto IL_0489;
				case 25:
					num3 = value.id;
					tSVector = value.pos;
					flag2 = value.hidden;
					tSQuaternion = value.rotation;
					num2 = value.group;
					text = value.key;
					flag = value.isSlot;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSQuaternion>(out tSQuaternion);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					goto IL_02ed;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					if (b != 2)
					{
						num = 13;
						break;
					}
					goto IL_0489;
				case 21:
					num3 = value.id;
					tSVector = value.pos;
					flag2 = value.hidden;
					tSQuaternion = value.rotation;
					num2 = value.group;
					text = value.key;
					flag = value.isSlot;
					goto IL_0635;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 2;
						break;
					}
					num4 = (MemoryPackSerializer.release ? 7 : 7);
					num = 12;
					break;
				case 47:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_06b3;
				case 52:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SiteScatteringInfo)), ((b2)), ((b)));
					return;
				case 10:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 50;
						break;
					}
					goto IL_0489;
				case 48:
					if (5 <= b)
					{
						num = 44;
						break;
					}
					goto IL_05a1;
				case 3:
					if (6 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0203;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != (1))
					{
						num = 43;
						break;
					}
					goto IL_0489;
				case 38:
					value.key = text;
					goto IL_0203;
				case 51:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 17;
						break;
					}
					goto IL_0571;
				case 42:
					{
						if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
						{
							num = 31;
							break;
						}
						goto IL_0886;
					}
					IL_032f:
					num = 19;
					break;
					IL_0203:
					num = 15;
					break;
					IL_0886:
					num = 47;
					break;
					IL_0892:
					num = 49;
					break;
					IL_02ed:
					num = 24;
					break;
					IL_02b2:
					num = 3;
					break;
					IL_0589:
					num = 46;
					break;
					IL_05a1:
					num = 40;
					break;
					IL_0489:
					num = 28;
					break;
					IL_05d3:
					num = 30;
					break;
					IL_06e3:
					num = 32;
					break;
					IL_0635:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 37 : 7);
						break;
					}
					goto IL_0489;
					IL_0571:
					num = 22;
					break;
					IL_0900:
					num = 35;
					break;
					IL_06b3:
					num = 6;
					break;
					IL_06ef:
					num = 48;
					break;
				}
			}
		}
	}
}
