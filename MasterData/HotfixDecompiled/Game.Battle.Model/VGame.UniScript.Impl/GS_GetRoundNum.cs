namespace VGame.UniScript.Impl
{
	[Name("回合数", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame")]
	[Game.Base.UniScript.CanvasCore.Design.Description("获取战斗的回合信息，输出Total总回合数和Current当前回合数。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_GetRoundNum : AGlobalScriptBase, IMemoryPackable<GS_GetRoundNum>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_GetRoundNumFormatter : MemoryPackFormatter<GS_GetRoundNum>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_GetRoundNum value)
			{
				GS_GetRoundNum.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_GetRoundNum value)
			{
				GS_GetRoundNum.Deserialize(ref reader, ref value);
			}
		}

		static GS_GetRoundNum()
		{
			GS_GetRoundNum.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2106_default;
			__obf_state_2106_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2106_4;
				}
				return;
			__obf_state_2106_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_GetRoundNum[]>)(new ArrayFormatter<GS_GetRoundNum>()));
				goto IL_0055;
			__obf_state_2106_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_GetRoundNum>)(new GS_GetRoundNumFormatter()));
				goto IL_006d;
			__obf_state_2106_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2106_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_GetRoundNum>())
				{
					goto __obf_state_2106_0;
				}
				goto IL_006d;
			__obf_state_2106_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_GetRoundNum[]>())
					{
						goto __obf_state_2106_5;
					}
					goto IL_0055;
				}
			IL_0055:
				goto __obf_state_2106_1;
			IL_006d:
				goto __obf_state_2106_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_GetRoundNum? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_GetRoundNum? value)
		{
			int num = 38;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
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
					goto IL_0893;
				case 19:
					if ((1) <= b)
					{
						num = 52;
						break;
					}
					goto IL_0339;
				case 48:
					if (7 <= b)
					{
						num = 55;
						break;
					}
					return;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 24;
						break;
					}
					goto IL_0606;
				case 35:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 28:
					if (6 <= b)
					{
						num = 11;
						break;
					}
					goto IL_06ee;
				case 21:
					b2 = (byte)num3;
					num = ((b != b2) ? 51 : 34);
					break;
				case 33:
					if (3 <= b)
					{
						num = 46;
						break;
					}
					goto IL_036a;
				case 23:
					value._ID = iD;
					goto IL_0376;
				case 32:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0612;
				case 3:
					value._grouptag = grouptag;
					goto IL_07f7;
				case 18:
					value._name = text;
					goto IL_0345;
				case 51:
					num = ((b <= b2) ? 0 : 6);
					break;
				case 27:
					value._tag = text2;
					goto IL_0258;
				case 20:
					if (2 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0345;
				case 4:
					if (7 <= b)
					{
						num = 12;
						break;
					}
					return;
				case 26:
					value._ID = iD;
					goto IL_067b;
				case 40:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 31;
						break;
					}
					goto IL_0606;
				case 30:
					if ((1) <= b)
					{
						num = 1;
						break;
					}
					goto IL_04a0;
				case 50:
					if (4 <= b)
					{
						num = 39;
						break;
					}
					goto IL_022a;
				case 52:
					value._UID = uID;
					goto IL_0339;
				case 22:
					if (value == null)
					{
						goto IL_0612;
					}
					goto IL_0893;
				case 13:
					if (3 <= b)
					{
						num = 3;
						break;
					}
					goto IL_07f7;
				case 45:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 15;
						break;
					}
					goto IL_0606;
				case 1:
					value._UID = uID;
					goto IL_04a0;
				case 17:
					value._name = text;
					goto IL_024c;
				case 2:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 40;
						break;
					}
					goto IL_0606;
				case 31:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 10;
						break;
					}
					goto IL_0606;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0606;
				case 5:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 45;
						break;
					}
					goto IL_0606;
				case 9:
					value = new GS_GetRoundNum();
					num = ((!MemoryPackSerializer.release) ? 19 : 30);
					break;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 49;
						break;
					}
					goto IL_0606;
				case 0:
					num = ((value == null) ? 41 : 42);
					break;
				case 37:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_024c;
				case 11:
					value._inputPortValues = inputPortValues;
					goto IL_06ee;
				case 41:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_05fe;
				case 42:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_05fe;
				case 39:
					value._tag = text2;
					goto IL_022a;
				case 54:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 43;
						break;
					}
					goto IL_0606;
				case 53:
					value = null;
					return;
				case 29:
					value._inputPortValues = inputPortValues;
					goto IL_03c6;
				case 25:
					if (5 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0376;
				case 16:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 2;
						break;
					}
					goto IL_0606;
				case 14:
					if (5 <= b)
					{
						num = 26;
						break;
					}
					goto IL_067b;
				case 47:
					if (6 <= b)
					{
						num = 29;
						break;
					}
					goto IL_03c6;
				case 43:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 5;
						break;
					}
					goto IL_0606;
				case 46:
					value._grouptag = grouptag;
					goto IL_036a;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_GetRoundNum)), ((b2)), ((b)));
					return;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 36;
						break;
					}
					goto IL_0606;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 53;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 21;
					break;
				case 34:
					num = ((value != null) ? 7 : 32);
					break;
				case 12:
					value.nodeIndex = num2;
					return;
				case 55:
					value.nodeIndex = num2;
					return;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 8;
						break;
					}
					goto IL_0606;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0606;
				case 44:
					{
						if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
						{
							num = 27;
							break;
						}
						goto IL_0258;
					}
					IL_0893:
					num = 35;
					break;
					IL_04a0:
					num = 37;
					break;
					IL_06ee:
					num = 48;
					break;
					IL_067b:
					num = 47;
					break;
					IL_0258:
					num = 14;
					break;
					IL_0339:
					num = 20;
					break;
					IL_03c6:
					num = 4;
					break;
					IL_0606:
					num = 22;
					break;
					IL_05fe:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 16 : 54);
						break;
					}
					goto IL_0606;
					IL_0345:
					num = 13;
					break;
					IL_07f7:
					num = 44;
					break;
					IL_0612:
					num = 9;
					break;
					IL_0376:
					num = 28;
					break;
					IL_036a:
					num = 50;
					break;
					IL_024c:
					num = 33;
					break;
					IL_022a:
					num = 25;
					break;
				}
			}
		}
	}
}
