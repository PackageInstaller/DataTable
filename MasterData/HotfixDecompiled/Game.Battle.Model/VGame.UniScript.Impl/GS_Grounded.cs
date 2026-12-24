namespace VGame.UniScript.Impl
{
	[Name("是否落地", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/技能")]
	[Game.Base.UniScript.CanvasCore.Design.Description("判断Target当前是否处于落地状态；不传Target则默认判断Owner。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_Grounded : AGlobalScriptBase, IMemoryPackable<GS_Grounded>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_GroundedFormatter : MemoryPackFormatter<GS_Grounded>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_Grounded value)
			{
				GS_Grounded.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_Grounded value)
			{
				GS_Grounded.Deserialize(ref reader, ref value);
			}
		}

		static GS_Grounded()
		{
			GS_Grounded.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2108_default;
			__obf_state_2108_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_Grounded[]>)(new ArrayFormatter<GS_Grounded>()));
				goto IL_0053;
			__obf_state_2108_3:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_Grounded[]>())
				{
					goto __obf_state_2108_0;
				}
				goto IL_0053;
			__obf_state_2108_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2108_2;
				}
				return;
			__obf_state_2108_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_Grounded>())
				{
					goto __obf_state_2108_5;
				}
				goto IL_006b;
			__obf_state_2108_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_Grounded>)(new GS_GroundedFormatter()));
				goto IL_006b;
			__obf_state_2108_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_0053:
				goto __obf_state_2108_1;
			IL_006b:
				goto __obf_state_2108_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_Grounded? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_Grounded? value)
		{
			int num = 50;
			byte b2 = default;
			int num2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num3 = default;
			byte b = default;
			while (true)
			{
				switch (num)
				{
				case 47:
					value._grouptag = grouptag;
					goto IL_038a;
				case 49:
					num = ((value == null) ? 10 : 28);
					break;
				case 27:
					if (7 <= b2)
					{
						num = 2;
						break;
					}
					return;
				case 23:
					value._tag = text2;
					goto IL_06b9;
				case 5:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 22;
						break;
					}
					goto IL_0121;
				case 2:
					value.nodeIndex = num2;
					return;
				case 35:
					if (2 <= b2)
					{
						num = 45;
						break;
					}
					goto IL_0519;
				case 52:
					value.nodeIndex = num2;
					return;
				case 16:
					value = new GS_Grounded();
					num = (MemoryPackSerializer.release ? 36 : 17);
					break;
				case 33:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_01e8;
				case 46:
					if (7 <= b2)
					{
						num = 52;
						break;
					}
					return;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b2 != 6)
					{
						num = 6;
						break;
					}
					goto IL_0121;
				case 38:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 4;
						break;
					}
					goto IL_0121;
				case 28:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0224;
				case 15:
					if (6 <= b2)
					{
						num = 41;
						break;
					}
					goto IL_03e3;
				case 45:
					value._name = text;
					goto IL_0519;
				case 11:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_01e8;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b2 != 5)
					{
						num = 39;
						break;
					}
					goto IL_0121;
				case 53:
					if (5 <= b2)
					{
						num = 12;
						break;
					}
					goto IL_0812;
				case 48:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 5;
						break;
					}
					goto IL_0121;
				case 34:
					value._name = text;
					goto IL_00f3;
				case 40:
					if (value != null)
					{
						goto IL_0224;
					}
					goto IL_048c;
				case 20:
					if (3 <= b2)
					{
						num = 44;
						break;
					}
					goto IL_04c6;
				case 25:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 54;
						break;
					}
					goto IL_0121;
				case 54:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 9;
						break;
					}
					goto IL_0121;
				case 22:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 29;
						break;
					}
					goto IL_0121;
				case 9:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 38;
						break;
					}
					goto IL_0121;
				case 55:
					num = ((value == null) ? 33 : 11);
					break;
				case 12:
					value._ID = iD;
					goto IL_0812;
				case 41:
					value._inputPortValues = inputPortValues;
					goto IL_03e3;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = 32;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 31;
					break;
				case 17:
					if ((1) <= b2)
					{
						num = 14;
						break;
					}
					goto IL_05ba;
				case 43:
					value._tag = text2;
					goto IL_06c5;
				case 3:
					if (2 <= b2)
					{
						num = 34;
						break;
					}
					goto IL_00f3;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b2 != 5)
					{
						num = 30;
						break;
					}
					goto IL_0121;
				case 18:
					value._UID = uID;
					goto IL_0355;
				case 7:
					if (4 <= b2)
					{
						num = 23;
						break;
					}
					goto IL_06b9;
				case 21:
					if (3 <= b2)
					{
						num = 47;
						break;
					}
					goto IL_038a;
				case 8:
					value._inputPortValues = inputPortValues;
					goto IL_0531;
				case 26:
					value._ID = iD;
					goto IL_05d2;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_Grounded)), ((b)), ((b2)));
					return;
				case 44:
					value._grouptag = grouptag;
					goto IL_04c6;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b2 != 6)
					{
						num = 51;
						break;
					}
					goto IL_0121;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0121;
				case 19:
					if (5 <= b2)
					{
						num = 26;
						break;
					}
					goto IL_05d2;
				case 13:
					if (6 <= b2)
					{
						num = 8;
						break;
					}
					goto IL_0531;
				case 0:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 36:
					if ((1) <= b2)
					{
						num = 18;
						break;
					}
					goto IL_0355;
				case 42:
					num = ((b2 > b) ? 24 : 55);
					break;
				case 14:
					value._UID = uID;
					goto IL_05ba;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b2 != 7)
					{
					}
					goto IL_0121;
				case 1:
					if (4 <= b2)
					{
						num = 43;
						break;
					}
					goto IL_06c5;
				case 32:
					value = null;
					return;
				case 37:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 48;
						break;
					}
					goto IL_0121;
				case 31:
					b = (byte)num3;
					num = ((b2 != b) ? 42 : 49);
					break;
				case 10:
					{
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
						inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
						goto IL_048c;
					}
					IL_0812:
					num = 15;
					break;
					IL_0519:
					num = 20;
					break;
					IL_05d2:
					num = 13;
					break;
					IL_0531:
					num = 27;
					break;
					IL_03e3:
					num = 46;
					break;
					IL_0355:
					num = 35;
					break;
					IL_0224:
					num = 0;
					break;
					IL_06c5:
					num = 53;
					break;
					IL_05ba:
					num = 3;
					break;
					IL_01e8:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 25 : 37);
						break;
					}
					goto IL_0121;
					IL_0121:
					num = 40;
					break;
					IL_06b9:
					num = 19;
					break;
					IL_038a:
					num = 7;
					break;
					IL_04c6:
					num = 1;
					break;
					IL_048c:
					num = 16;
					break;
					IL_00f3:
					num = 21;
					break;
				}
			}
		}
	}
}
