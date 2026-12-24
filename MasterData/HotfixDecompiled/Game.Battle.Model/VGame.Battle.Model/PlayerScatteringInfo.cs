namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class PlayerScatteringInfo : ScatteringInfo, IMemoryPackable<PlayerScatteringInfo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class PlayerScatteringInfoFormatter : MemoryPackFormatter<PlayerScatteringInfo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PlayerScatteringInfo value)
			{
				PlayerScatteringInfo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref PlayerScatteringInfo value)
			{
				PlayerScatteringInfo.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("group")]
		[MemoryPackOrder(0)]
		public int group;

		static PlayerScatteringInfo()
		{
			PlayerScatteringInfo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2493_default;
			__obf_state_2493_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<PlayerScatteringInfo>)(new PlayerScatteringInfoFormatter()));
				goto IL_002e;
			__obf_state_2493_default:
				if (!MemoryPackFormatterProvider.IsRegistered<PlayerScatteringInfo>())
				{
					goto __obf_state_2493_2;
				}
				goto IL_002e;
			__obf_state_2493_0:
				if (!MemoryPackFormatterProvider.IsRegistered<PlayerScatteringInfo[]>())
				{
					goto __obf_state_2493_1;
				}
				return;
			__obf_state_2493_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<PlayerScatteringInfo[]>)(new ArrayFormatter<PlayerScatteringInfo>()));
					return;
				}
			IL_002e:
				goto __obf_state_2493_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PlayerScatteringInfo? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.id, in value.pos, in value.hidden, in value.rotation, in value.group);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref PlayerScatteringInfo? value)
		{
			int num = 0;
			int num3 = default;
			TSVector tSVector = default;
			bool flag = default;
			TSQuaternion tSQuaternion = default;
			int num2 = default;
			byte b = default;
			byte b2 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 37:
					num3 = 0;
					tSVector = default;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					tSQuaternion = default;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_05bb;
				case 14:
					value.id = num3;
					goto IL_022a;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 5;
						break;
					}
					goto IL_050a;
				case 31:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(PlayerScatteringInfo)), ((b2)), ((b)));
					return;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != (1))
					{
						num = 17;
						break;
					}
					goto IL_050a;
				case 28:
					value.id = num3;
					goto IL_0701;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					if (b != 2)
					{
						num = 32;
						break;
					}
					goto IL_050a;
				case 6:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0611;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 5;
					goto IL_050a;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 3)
					{
						num = 19;
						break;
					}
					goto IL_050a;
				case 12:
					num3 = value.id;
					tSVector = value.pos;
					flag = value.hidden;
					tSQuaternion = value.rotation;
					num2 = value.group;
					goto IL_05bb;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 3)
					{
						num = 11;
						break;
					}
					goto IL_050a;
				case 1:
					value.pos = tSVector;
					goto IL_0611;
				case 2:
					if ((1) <= b)
					{
						num = 14;
						break;
					}
					goto IL_022a;
				case 13:
					value.hidden = flag;
					goto IL_070d;
				case 26:
					value.group = num2;
					return;
				case 36:
					if (value == null)
					{
						goto IL_0190;
					}
					goto IL_037e;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 5)
					{
					}
					goto IL_050a;
				case 16:
					num3 = value.id;
					tSVector = value.pos;
					flag = value.hidden;
					tSQuaternion = value.rotation;
					num2 = value.group;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSQuaternion>(out tSQuaternion);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_037e;
				case 9:
					if (5 <= b)
					{
						num = 7;
						break;
					}
					return;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSQuaternion>(out tSQuaternion);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 41;
						break;
					}
					goto IL_050a;
				case 3:
					if (4 <= b)
					{
						num = 43;
						break;
					}
					goto IL_05a3;
				case 38:
					b2 = (byte)num4;
					num = ((b == b2) ? 40 : 21);
					break;
				case 21:
					num = ((b <= b2) ? 18 : 31);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num4 = ((!MemoryPackSerializer.release) ? 5 : 5);
						num = 38;
					}
					else
					{
						num = 34;
					}
					break;
				case 20:
					if (3 <= b)
					{
						num = 13;
						break;
					}
					goto IL_070d;
				case 15:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_06d2;
				case 27:
					value.rotation = tSQuaternion;
					goto IL_06d2;
				case 30:
					if (3 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0332;
				case 43:
					value.rotation = tSQuaternion;
					goto IL_05a3;
				case 24:
					value.id = num3;
					value.pos = tSVector;
					value.hidden = flag;
					value.rotation = tSQuaternion;
					value.group = num2;
					return;
				case 25:
					value = new PlayerScatteringInfo();
					num = ((!MemoryPackSerializer.release) ? 2 : 33);
					break;
				case 42:
					value.hidden = flag;
					goto IL_0332;
				case 40:
					num = ((value != null) ? 16 : 35);
					break;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, TSVector, bool, TSQuaternion, int>(out num3, out tSVector, out flag, out tSQuaternion, out num2);
					goto IL_0190;
				case 18:
					num = ((value == null) ? 37 : 12);
					break;
				case 29:
					if (5 <= b)
					{
						num = 26;
						break;
					}
					return;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out tSVector);
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_050a;
				case 7:
					value.group = num2;
					return;
				case 23:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_011c;
				case 33:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 28;
						break;
					}
					goto IL_0701;
				case 34:
					value = null;
					return;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSQuaternion>(out tSQuaternion);
					if (b != 4)
					{
						num = 8;
						break;
					}
					goto IL_050a;
				case 22:
					{
						value.pos = tSVector;
						goto IL_011c;
					}
					IL_037e:
					num = 24;
					break;
					IL_011c:
					num = 30;
					break;
					IL_0190:
					num = 25;
					break;
					IL_070d:
					num = 15;
					break;
					IL_050a:
					num = 36;
					break;
					IL_0332:
					num = 3;
					break;
					IL_06d2:
					num = 29;
					break;
					IL_022a:
					num = 23;
					break;
					IL_0611:
					num = 20;
					break;
					IL_0701:
					num = 6;
					break;
					IL_05a3:
					num = 9;
					break;
					IL_05bb:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 4 : 39);
						break;
					}
					goto IL_050a;
				}
			}
		}
	}
}
