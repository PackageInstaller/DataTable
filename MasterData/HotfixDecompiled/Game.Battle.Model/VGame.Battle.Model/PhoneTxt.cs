namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class PhoneTxt : IMemoryPackable<PhoneTxt>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class PhoneTxtFormatter : MemoryPackFormatter<PhoneTxt>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PhoneTxt value)
			{
				PhoneTxt.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref PhoneTxt value)
			{
				PhoneTxt.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("TxtId")]
		[MemoryPackOrder(0)]
		public int TxtId;

		[fsSerializeAs("Txt")]
		[MemoryPackOrder(1)]
		public string Txt;

		public static implicit operator string(PhoneTxt phoneTxt)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_00ba;
			IL_00ba:
			num = 5;
			goto IL_0008;
			IL_0008:
			Text text = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!string.IsNullOrWhiteSpace(phoneTxt.Txt)) ? 4 : 3);
					continue;
				case 3:
					text = ((TbPhoneText)(((Tables)(CfgManager.tables)).TbPhoneText)).GetOrDefault((phoneTxt.TxtId));
					if (text == null)
					{
						return string.Empty;
					}
					num = 0;
					continue;
				case 4:
					return phoneTxt.Txt;
				case 5:
					if (phoneTxt != null)
					{
						num = 1;
						continue;
					}
					return string.Empty;
				case 0:
					return ((Text)(text)).Zh;
				}
				break;
			}
			TraceRt.E0((255513055));
			goto IL_00ba;
		}

		public static implicit operator PhoneTxt(string str)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 3;
			goto IL_0008;
			IL_0008:
			object obj = default;
			PhoneTxt phoneTxt2 = default;
			PhoneTxt phoneTxt = default;
			while (true)
			{
				PhoneTxt phoneTxt3;
				PhoneTxt phoneTxt4;
				object obj2;
				switch (num)
				{
				case 3:
					phoneTxt3 = new PhoneTxt();
					phoneTxt4 = phoneTxt3;
					obj2 = str;
					if (TraceRt.On)
					{
						obj = obj2;
						phoneTxt2 = phoneTxt4;
						phoneTxt = phoneTxt3;
						num = 2;
						continue;
					}
					goto IL_0087;
				case 2:
					phoneTxt3 = phoneTxt;
					phoneTxt4 = phoneTxt2;
					obj2 = obj;
					TraceRt.WO((obj2), (275092389));
					goto IL_0087;
				case 1:
					{
						PhoneTxt result = phoneTxt;
						phoneTxt2.Txt = (string)obj;
						return result;
					}
					IL_0087:
					obj = obj2;
					phoneTxt2 = phoneTxt4;
					phoneTxt = phoneTxt3;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((362510609));
			goto IL_0020;
		}

		public static implicit operator PhoneTxt(int txtId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			PhoneTxt phoneTxt2 = default;
			PhoneTxt phoneTxt = default;
			while (true)
			{
				PhoneTxt phoneTxt3;
				PhoneTxt phoneTxt4;
				int num3;
				switch (num)
				{
				case 0:
					phoneTxt3 = new PhoneTxt();
					phoneTxt4 = phoneTxt3;
					num3 = txtId;
					if (TraceRt.On)
					{
						num2 = num3;
						phoneTxt2 = phoneTxt4;
						phoneTxt = phoneTxt3;
						num = 3;
						continue;
					}
					goto IL_008d;
				case 3:
					phoneTxt3 = phoneTxt;
					phoneTxt4 = phoneTxt2;
					num3 = TraceRt.WI((num2), (450045659));
					goto IL_008d;
				case 2:
					{
						PhoneTxt result = phoneTxt;
						phoneTxt2.TxtId = num2;
						return result;
					}
					IL_008d:
					num2 = num3;
					phoneTxt2 = phoneTxt4;
					phoneTxt = phoneTxt3;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Xor((-382480205), (-260662589))), (txtId));
			goto IL_0020;
		}

		static PhoneTxt()
		{
			PhoneTxt.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2507_default;
			__obf_state_2507_2:
				if (!MemoryPackFormatterProvider.IsRegistered<PhoneTxt[]>())
				{
					goto __obf_state_2507_3;
				}
				return;
			__obf_state_2507_default:
				if (!MemoryPackFormatterProvider.IsRegistered<PhoneTxt>())
				{
					goto __obf_state_2507_1;
				}
				goto IL_0053;
			__obf_state_2507_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<PhoneTxt>)(new PhoneTxtFormatter()));
				goto IL_0053;
			__obf_state_2507_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<PhoneTxt[]>)(new ArrayFormatter<PhoneTxt>()));
					return;
				}
			IL_0053:
				goto __obf_state_2507_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PhoneTxt? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.TxtId);
			writer.WriteString(value.Txt);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref PhoneTxt? value)
		{
			int num = 16;
			int txtId = default;
			string txt = default;
			byte b2 = default;
			int num2 = default;
			byte b = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					txt = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					_ = 2;
					goto IL_02bd;
				case 21:
					txtId = value.TxtId;
					txt = value.Txt;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out txtId);
					txt = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_0169;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
						num = 25;
					}
					else
					{
						num = 23;
					}
					break;
				case 19:
					num = ((value != null) ? 21 : 24);
					break;
				case 9:
					if ((1) <= b2)
					{
						num = 0;
						break;
					}
					goto IL_02f0;
				case 20:
					if (value != null)
					{
						goto IL_0169;
					}
					goto IL_02a5;
				case 6:
					txtId = 0;
					txt = null;
					goto IL_034e;
				case 3:
					value.Txt = txt;
					return;
				case 0:
					value.TxtId = txtId;
					goto IL_02f0;
				case 18:
					num = ((value == null) ? 6 : 5);
					break;
				case 11:
					value = new PhoneTxt();
					num = ((!MemoryPackSerializer.release) ? 22 : 9);
					break;
				case 10:
					if (2 <= b2)
					{
						num = 13;
						break;
					}
					return;
				case 22:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 17;
						break;
					}
					goto IL_03ba;
				case 17:
					value.TxtId = txtId;
					goto IL_03ba;
				case 12:
					txt = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
					}
					goto IL_02bd;
				case 13:
					value.Txt = txt;
					return;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out txtId);
					if (b2 != (1))
					{
						num = 4;
						break;
					}
					goto IL_02bd;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out txtId);
					if (b2 != (1))
					{
						num = 12;
						break;
					}
					goto IL_02bd;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out txtId);
					txt = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_02a5;
				case 7:
					value.TxtId = txtId;
					value.Txt = txt;
					return;
				case 2:
					if (2 <= b2)
					{
						num = 3;
						break;
					}
					return;
				case 5:
					txtId = value.TxtId;
					txt = value.Txt;
					goto IL_034e;
				case 23:
					value = null;
					return;
				case 15:
					num = ((b2 > b) ? 14 : 18);
					break;
				case 14:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(PhoneTxt)), ((b)), ((b2)));
					return;
				case 25:
					{
						b = (byte)num2;
						num = ((b2 == b) ? 19 : 15);
						break;
					}
					IL_034e:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 1 : 8);
						break;
					}
					goto IL_02bd;
					IL_02bd:
					num = 20;
					break;
					IL_0169:
					num = 7;
					break;
					IL_02a5:
					num = 11;
					break;
					IL_03ba:
					num = 2;
					break;
					IL_02f0:
					num = 10;
					break;
				}
			}
		}
	}
}
