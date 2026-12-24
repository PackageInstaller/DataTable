namespace VGame.UniScript.Impl
{
	[Name("增加PP上限", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("按当前PP值的百分比增加Owner队伍的PP上限，同时同步增加当前PP。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_AddMaxPP : AGlobalScriptBase, IMemoryPackable<GS_AddMaxPP>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_AddMaxPPFormatter : MemoryPackFormatter<GS_AddMaxPP>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_AddMaxPP value)
			{
				GS_AddMaxPP.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_AddMaxPP value)
			{
				GS_AddMaxPP.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<FP> percentAdd;

		[NonSerialized]
		public FlowOutput output;

		static GS_AddMaxPP()
		{
			GS_AddMaxPP.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2070_default;
			__obf_state_2070_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2070_2;
				}
				return;
			__obf_state_2070_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_AddMaxPP>())
				{
					goto __obf_state_2070_4;
				}
				goto IL_005e;
			__obf_state_2070_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_AddMaxPP[]>)(new ArrayFormatter<GS_AddMaxPP>()));
				goto IL_0074;
			__obf_state_2070_0:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_AddMaxPP[]>())
				{
					goto __obf_state_2070_1;
				}
				goto IL_0074;
			__obf_state_2070_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_AddMaxPP>)(new GS_AddMaxPPFormatter()));
				goto IL_005e;
			__obf_state_2070_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_005e:
				goto __obf_state_2070_0;
			IL_0074:
				goto __obf_state_2070_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_AddMaxPP? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_AddMaxPP? value)
		{
			int num = 39;
			byte b = default;
			int iD = default;
			byte b2 = default;
			int num2 = default;
			string grouptag = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 22:
					num = ((value != null) ? 11 : 18);
					break;
				case 20:
					value._grouptag = grouptag;
					goto IL_0514;
				case 2:
					if ((1) <= b)
					{
						num = 44;
						break;
					}
					goto IL_05ab;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 24;
						break;
					}
					goto IL_0414;
				case 41:
					if (7 <= b)
					{
						num = 55;
						break;
					}
					return;
				case 8:
					if (5 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0361;
				case 32:
					b2 = (byte)num2;
					num = ((b != b2) ? 27 : 22);
					break;
				case 29:
					if (7 <= b)
					{
						num = 48;
						break;
					}
					return;
				case 11:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0420;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_0414;
				case 16:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 51:
					if (4 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0349;
				case 19:
					if (4 <= b)
					{
						num = 34;
						break;
					}
					goto IL_01ee;
				case 14:
					if (value == null)
					{
						goto IL_0135;
					}
					goto IL_0420;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 32;
					}
					else
					{
						num = 26;
					}
					break;
				case 30:
					if ((1) <= b)
					{
						num = 10;
						break;
					}
					goto IL_01a2;
				case 5:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 13;
						break;
					}
					goto IL_0414;
				case 42:
					value._name = text2;
					goto IL_01d6;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_0414;
				case 52:
					num = ((value != null) ? 6 : 28);
					break;
				case 45:
					if (3 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0300;
				case 18:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0135;
				case 44:
					value._UID = uID;
					goto IL_05ab;
				case 49:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0899;
				case 23:
					value = new GS_AddMaxPP();
					num = (MemoryPackSerializer.release ? 2 : 30);
					break;
				case 38:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 5;
						break;
					}
					goto IL_0414;
				case 28:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num3 = 0;
					goto IL_05f2;
				case 53:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_AddMaxPP)), ((b2)), ((b)));
					return;
				case 10:
					value._UID = uID;
					goto IL_01a2;
				case 0:
					value._tag = text;
					goto IL_0349;
				case 25:
					value._name = text2;
					goto IL_0899;
				case 33:
					value._ID = iD;
					goto IL_06ed;
				case 17:
					if (6 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0617;
				case 6:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_05f2;
				case 9:
					value._inputPortValues = inputPortValues;
					goto IL_0617;
				case 31:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 47;
						break;
					}
					goto IL_0414;
				case 48:
					value.nodeIndex = num3;
					return;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 43;
						break;
					}
					goto IL_0414;
				case 36:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 31;
						break;
					}
					goto IL_0414;
				case 27:
					num = ((b <= b2) ? 52 : 53);
					break;
				case 26:
					value = null;
					return;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 40;
						break;
					}
					goto IL_0414;
				case 34:
					value._tag = text;
					goto IL_01ee;
				case 54:
					value._grouptag = grouptag;
					goto IL_0300;
				case 21:
					value._inputPortValues = inputPortValues;
					goto IL_07e5;
				case 12:
					value._ID = iD;
					goto IL_0361;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 1;
						break;
					}
					goto IL_0414;
				case 55:
					value.nodeIndex = num3;
					return;
				case 50:
					if (2 <= b)
					{
						num = 42;
						break;
					}
					goto IL_01d6;
				case 4:
					if (6 <= b)
					{
						num = 21;
						break;
					}
					goto IL_07e5;
				case 3:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 36;
						break;
					}
					goto IL_0414;
				case 13:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 15;
						break;
					}
					goto IL_0414;
				case 46:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 3;
						break;
					}
					goto IL_0414;
				case 37:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_06ed;
				case 35:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0514;
				case 7:
					{
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != (1))
						{
							num = 38;
							break;
						}
						goto IL_0414;
					}
					IL_01a2:
					num = 49;
					break;
					IL_05ab:
					num = 50;
					break;
					IL_07e5:
					num = 29;
					break;
					IL_0361:
					num = 4;
					break;
					IL_0135:
					num = 23;
					break;
					IL_01ee:
					num = 37;
					break;
					IL_0617:
					num = 41;
					break;
					IL_06ed:
					num = 17;
					break;
					IL_05f2:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 46 : 7);
						break;
					}
					goto IL_0414;
					IL_0514:
					num = 19;
					break;
					IL_0349:
					num = 8;
					break;
					IL_0420:
					num = 16;
					break;
					IL_0899:
					num = 45;
					break;
					IL_0300:
					num = 51;
					break;
					IL_0414:
					num = 14;
					break;
					IL_01d6:
					num = 35;
					break;
				}
			}
		}
	}
}
