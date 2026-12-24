namespace VGame.UniScript.Impl
{
	[Name("选择闪避", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("从传入的闪避类型列表中，按Owner的策略随机选一个闪避方向输出（列表为空则默认后闪）。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_SelectDodge : AGlobalScriptBase, IMemoryPackable<GS_SelectDodge>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_SelectDodgeFormatter : MemoryPackFormatter<GS_SelectDodge>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SelectDodge value)
			{
				GS_SelectDodge.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_SelectDodge value)
			{
				GS_SelectDodge.Deserialize(ref reader, ref value);
			}
		}

		static GS_SelectDodge()
		{
			GS_SelectDodge.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2149_default;
			__obf_state_2149_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SelectDodge>())
				{
					goto __obf_state_2149_2;
				}
				goto IL_00ab;
			__obf_state_2149_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2149_0;
				}
				return;
			__obf_state_2149_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SelectDodge>)(new GS_SelectDodgeFormatter()));
				goto IL_00ab;
			__obf_state_2149_1:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_SelectDodge[]>())
				{
					goto __obf_state_2149_3;
				}
				goto IL_0073;
			__obf_state_2149_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2149_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_SelectDodge[]>)(new ArrayFormatter<GS_SelectDodge>()));
					goto IL_0073;
				}
			IL_0073:
				goto __obf_state_2149_5;
			IL_00ab:
				goto __obf_state_2149_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_SelectDodge? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_SelectDodge? value)
		{
			int num = 40;
			int num2 = default;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			byte b2 = default;
			int iD = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					value.nodeIndex = num2;
					return;
				case 20:
					value._UID = uID;
					goto IL_05c4;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 31;
						break;
					}
					goto IL_0608;
				case 5:
					if (2 <= b)
					{
						num = 46;
						break;
					}
					goto IL_062c;
				case 2:
					value._grouptag = grouptag;
					goto IL_0301;
				case 3:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 9;
						break;
					}
					goto IL_0608;
				case 33:
					if ((1) <= b)
					{
						num = 0;
						break;
					}
					goto IL_012e;
				case 26:
					value._inputPortValues = inputPortValues;
					goto IL_0228;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0608;
				case 16:
					value._inputPortValues = inputPortValues;
					goto IL_0234;
				case 36:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_SelectDodge)), ((b2)), ((b)));
					return;
				case 51:
					num = ((b <= b2) ? 38 : 36);
					break;
				case 6:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 3;
						break;
					}
					goto IL_0608;
				case 24:
					value = null;
					return;
				case 1:
					value.nodeIndex = num2;
					return;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 48;
						break;
					}
					goto IL_0608;
				case 13:
					if (3 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0301;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0608;
				case 55:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 50;
						break;
					}
					goto IL_0608;
				case 28:
					if (7 <= b)
					{
						num = 17;
						break;
					}
					return;
				case 11:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_05e6;
				case 50:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 41;
						break;
					}
					goto IL_0608;
				case 39:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_032a;
				case 14:
					num = ((value == null) ? 39 : 19);
					break;
				case 54:
					value._tag = text;
					goto IL_01eb;
				case 42:
					if (4 <= b)
					{
						num = 52;
						break;
					}
					goto IL_00f3;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 24;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 47;
					break;
				case 10:
					value._ID = iD;
					goto IL_07ef;
				case 4:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_047a;
				case 0:
					value._UID = uID;
					goto IL_012e;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 43;
						break;
					}
					goto IL_0608;
				case 18:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 53:
					value._ID = iD;
					goto IL_082b;
				case 34:
					if (5 <= b)
					{
						num = 53;
						break;
					}
					goto IL_082b;
				case 8:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 54;
						break;
					}
					goto IL_01eb;
				case 46:
					value._name = text2;
					goto IL_062c;
				case 30:
					if (5 <= b)
					{
						num = 10;
						break;
					}
					goto IL_07ef;
				case 47:
					b2 = (byte)num3;
					num = ((b != b2) ? 51 : 14);
					break;
				case 12:
					value = new GS_SelectDodge();
					num = (MemoryPackSerializer.release ? 22 : 33);
					break;
				case 27:
					value._name = text2;
					goto IL_05e6;
				case 35:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					return;
				case 49:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_047a;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 6;
						break;
					}
					goto IL_0608;
				case 7:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_046e;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 44;
						break;
					}
					goto IL_0608;
				case 52:
					value._tag = text;
					goto IL_00f3;
				case 29:
					if (6 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0228;
				case 41:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 45;
						break;
					}
					goto IL_0608;
				case 21:
					value._grouptag = grouptag;
					goto IL_046e;
				case 23:
					if (6 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0234;
				case 22:
					if ((1) <= b)
					{
						num = 20;
						break;
					}
					goto IL_05c4;
				case 37:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 55;
						break;
					}
					goto IL_0608;
				case 19:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0146;
				case 32:
					if (value != null)
					{
						goto IL_0146;
					}
					goto IL_032a;
				case 9:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 25;
						break;
					}
					goto IL_0608;
				case 38:
					{
						num = ((value == null) ? 4 : 49);
						break;
					}
					IL_032a:
					num = 12;
					break;
					IL_0146:
					num = 18;
					break;
					IL_05e6:
					num = 13;
					break;
					IL_0301:
					num = 8;
					break;
					IL_046e:
					num = 42;
					break;
					IL_05c4:
					num = 11;
					break;
					IL_062c:
					num = 7;
					break;
					IL_082b:
					num = 29;
					break;
					IL_047a:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 37 : 15);
						break;
					}
					goto IL_0608;
					IL_07ef:
					num = 23;
					break;
					IL_0234:
					num = 35;
					break;
					IL_0228:
					num = 28;
					break;
					IL_00f3:
					num = 34;
					break;
					IL_01eb:
					num = 30;
					break;
					IL_0608:
					num = 32;
					break;
					IL_012e:
					num = 5;
					break;
				}
			}
		}
	}
}
