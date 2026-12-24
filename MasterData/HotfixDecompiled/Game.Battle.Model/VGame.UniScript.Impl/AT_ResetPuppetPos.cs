namespace VGame.UniScript.Impl
{
	[Name("重置傀儡位置", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_ResetPuppetPos : SimpleTask, IMemoryPackable<AT_ResetPuppetPos>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_ResetPuppetPosFormatter : MemoryPackFormatter<AT_ResetPuppetPos>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ResetPuppetPos value)
			{
				AT_ResetPuppetPos.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_ResetPuppetPos value)
			{
				AT_ResetPuppetPos.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("bs")]
		[MemoryPackOrder(0)]
		[ArgIndex(0)]
		public bool bSelf = (byte)(1) != 0;

		[fsSerializeAs("k")]
		[MemoryPackOrder(1)]
		[ArgIndex(1)]
		public string key = "Def";

		static AT_ResetPuppetPos()
		{
			AT_ResetPuppetPos.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2290_default;
			__obf_state_2290_2:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ResetPuppetPos[]>())
				{
					goto __obf_state_2290_1;
				}
				return;
			__obf_state_2290_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ResetPuppetPos[]>)(new ArrayFormatter<AT_ResetPuppetPos>()));
				return;
			__obf_state_2290_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ResetPuppetPos>())
				{
					goto __obf_state_2290_0;
				}
				goto IL_0034;
			__obf_state_2290_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ResetPuppetPos>)(new AT_ResetPuppetPosFormatter()));
					goto IL_0034;
				}
			IL_0034:
				goto __obf_state_2290_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ResetPuppetPos? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.bSelf);
			writer.WriteString(value.key);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_ResetPuppetPos? value)
		{
			int num = 5;
			byte b = default;
			byte b2 = default;
			bool flag = default;
			int num2 = default;
			bool isUserDisabled = default;
			string text = default;
			AT_ResetPuppetPos aT_ResetPuppetPos = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_01c4;
				case 22:
					value.key = text;
					goto IL_01c4;
				case 26:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_01da;
				case 19:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_ResetPuppetPos)), ((b2)), ((b)));
					goto IL_01c4;
				case 0:
					return;
				case 14:
					value.bSelf = flag;
					goto IL_045f;
				case 23:
					value = null;
					goto IL_01c4;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 2)
					{
						num = 12;
						break;
					}
					goto IL_01b8;
				case 33:
					if ((1) <= b)
					{
						num = 24;
						break;
					}
					goto IL_0275;
				case 9:
					b2 = (byte)num2;
					num = ((b == b2) ? 3 : 34);
					break;
				case 3:
					num = ((value != null) ? 17 : 16);
					break;
				case 32:
					if (2 <= b)
					{
						num = 14;
						break;
					}
					goto IL_045f;
				case 21:
					isUserDisabled = value._isUserDisabled;
					flag = value.bSelf;
					text = value.key;
					goto IL_0454;
				case 8:
					num = ((value != null) ? 21 : 13);
					break;
				case 2:
					value._isUserDisabled = isUserDisabled;
					goto IL_016a;
				case 29:
					value.key = text;
					goto IL_01c4;
				case 13:
					isUserDisabled = (byte)(0) != 0;
					flag = (byte)(0) != 0;
					text = null;
					goto IL_0454;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 2)
					{
						num = 28;
						break;
					}
					goto IL_01b8;
				case 28:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
					}
					goto IL_01b8;
				case 11:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 2;
						break;
					}
					goto IL_016a;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = (MemoryPackSerializer.release ? 3 : 3);
						num = 9;
					}
					else
					{
						num = 23;
					}
					break;
				case 7:
					value.bSelf = flag;
					goto IL_01da;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out isUserDisabled, out flag);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_0250;
				case 17:
					isUserDisabled = value._isUserDisabled;
					flag = value.bSelf;
					text = value.key;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_017f;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 25;
						break;
					}
					goto IL_01b8;
				case 27:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_01c4;
				case 18:
				{
					AT_ResetPuppetPos? obj = value;
					if (obj == null)
					{
						aT_ResetPuppetPos = obj;
						num = 0;
					}
					else
					{
						aT_ResetPuppetPos = obj;
						num = 6;
					}
					break;
				}
				case 31:
					value._isUserDisabled = isUserDisabled;
					value.bSelf = flag;
					value.key = text;
					goto IL_01c4;
				case 10:
					value = new AT_ResetPuppetPos();
					num = (MemoryPackSerializer.release ? 33 : 11);
					break;
				case 15:
					if (value != null)
					{
						goto IL_017f;
					}
					goto IL_0250;
				case 12:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					_ = 3;
					goto IL_01b8;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 20;
						break;
					}
					goto IL_01b8;
				case 24:
					value._isUserDisabled = isUserDisabled;
					goto IL_0275;
				case 34:
					num = ((b <= b2) ? 8 : 19);
					break;
				case 6:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_ResetPuppetPos)).OnAfterDeserialize();
						return;
					}
					IL_0454:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 4 : 30);
						break;
					}
					goto IL_01b8;
					IL_01b8:
					num = 15;
					break;
					IL_045f:
					num = 27;
					break;
					IL_017f:
					num = 31;
					break;
					IL_0250:
					num = 10;
					break;
					IL_01da:
					num = 1;
					break;
					IL_01c4:
					num = 18;
					break;
					IL_0275:
					num = 32;
					break;
					IL_016a:
					num = 26;
					break;
				}
			}
		}
	}
}
