namespace VGame.UniScript.Impl
{
	[Name("删除当前Buff", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("移除当前被动技能或Buff本身：优先走技能的移除逻辑，否则直接从Owner身上移除该Buff。", "")]
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	public class GS_RemoveCurBuff : AGlobalScriptBase, IMemoryPackable<GS_RemoveCurBuff>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_RemoveCurBuffFormatter : MemoryPackFormatter<GS_RemoveCurBuff>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_RemoveCurBuff value)
			{
				GS_RemoveCurBuff.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_RemoveCurBuff value)
			{
				GS_RemoveCurBuff.Deserialize(ref reader, ref value);
			}
		}

		static GS_RemoveCurBuff()
		{
			GS_RemoveCurBuff.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2141_default;
			__obf_state_2141_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_RemoveCurBuff[]>)(new ArrayFormatter<GS_RemoveCurBuff>()));
				goto IL_00ae;
			__obf_state_2141_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_RemoveCurBuff>())
				{
					goto __obf_state_2141_2;
				}
				goto IL_0055;
			__obf_state_2141_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2141_1;
				}
				return;
			__obf_state_2141_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_RemoveCurBuff>)(new GS_RemoveCurBuffFormatter()));
				goto IL_0055;
			__obf_state_2141_5:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_RemoveCurBuff[]>())
				{
					goto __obf_state_2141_3;
				}
				goto IL_00ae;
			__obf_state_2141_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_0055:
				goto __obf_state_2141_5;
			IL_00ae:
				goto __obf_state_2141_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_RemoveCurBuff? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_RemoveCurBuff? value)
		{
			int num = 51;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			int iD = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 55:
					value._grouptag = grouptag;
					goto IL_02a5;
				case 23:
					num = ((value != null) ? 48 : 50);
					break;
				case 19:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 46;
						break;
					}
					goto IL_0702;
				case 39:
					value._UID = uID;
					goto IL_01ac;
				case 16:
					if (2 <= b)
					{
						num = 35;
						break;
					}
					goto IL_051f;
				case 53:
					value._inputPortValues = inputPortValues;
					goto IL_052b;
				case 6:
					value._UID = uID;
					goto IL_06de;
				case 11:
					value._tag = text2;
					goto IL_04b4;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 1;
						break;
					}
					goto IL_0702;
				case 22:
					value._name = text;
					goto IL_020c;
				case 26:
					if (4 <= b)
					{
						num = 11;
						break;
					}
					goto IL_04b4;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0702;
				case 20:
					if (5 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0744;
				case 14:
					value._tag = text2;
					goto IL_010c;
				case 4:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 33;
						break;
					}
					goto IL_0702;
				case 32:
					b2 = (byte)num3;
					num = ((b != b2) ? 0 : 7);
					break;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 15;
						break;
					}
					goto IL_0702;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 32;
					}
					else
					{
						num = 28;
					}
					break;
				case 35:
					value._name = text;
					goto IL_051f;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0702;
				case 13:
					if (3 <= b)
					{
						num = 55;
						break;
					}
					goto IL_02a5;
				case 41:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 42;
						break;
					}
					goto IL_0702;
				case 24:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 8;
						break;
					}
					goto IL_0702;
				case 37:
					if (7 <= b)
					{
						num = 31;
						break;
					}
					return;
				case 43:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_020c;
				case 45:
					if (3 <= b)
					{
						num = 2;
						break;
					}
					goto IL_07d6;
				case 34:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 41;
						break;
					}
					goto IL_0702;
				case 48:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_016e;
				case 33:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 38;
						break;
					}
					goto IL_0702;
				case 29:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 25;
						break;
					}
					goto IL_0702;
				case 50:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_016e;
				case 44:
					if (5 <= b)
					{
						num = 54;
						break;
					}
					goto IL_026a;
				case 52:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_RemoveCurBuff)), ((b2)), ((b)));
					return;
				case 3:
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
					goto IL_093b;
				case 12:
					if (6 <= b)
					{
						num = 36;
						break;
					}
					goto IL_08a7;
				case 9:
					value._ID = iD;
					goto IL_0744;
				case 46:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 4;
						break;
					}
					goto IL_0702;
				case 36:
					value._inputPortValues = inputPortValues;
					goto IL_08a7;
				case 18:
					if (6 <= b)
					{
						num = 53;
						break;
					}
					goto IL_052b;
				case 47:
					if (7 <= b)
					{
						num = 30;
						break;
					}
					return;
				case 2:
					value._grouptag = grouptag;
					goto IL_07d6;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 17;
						break;
					}
					goto IL_0702;
				case 10:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_010c;
				case 40:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 6;
						break;
					}
					goto IL_06de;
				case 21:
					if (value == null)
					{
						goto IL_0366;
					}
					goto IL_093b;
				case 28:
					value = null;
					return;
				case 42:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 24;
						break;
					}
					goto IL_0702;
				case 49:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0366;
				case 27:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 39;
						break;
					}
					goto IL_01ac;
				case 0:
					num = ((b <= b2) ? 23 : 52);
					break;
				case 30:
					value.nodeIndex = num2;
					return;
				case 7:
					num = ((value == null) ? 49 : 3);
					break;
				case 54:
					value._ID = iD;
					goto IL_026a;
				case 5:
					value = new GS_RemoveCurBuff();
					num = ((!MemoryPackSerializer.release) ? 40 : 27);
					break;
				case 31:
					{
						value.nodeIndex = num2;
						return;
					}
					IL_06de:
					num = 43;
					break;
					IL_052b:
					num = 37;
					break;
					IL_051f:
					num = 45;
					break;
					IL_0366:
					num = 5;
					break;
					IL_01ac:
					num = 16;
					break;
					IL_010c:
					num = 44;
					break;
					IL_08a7:
					num = 47;
					break;
					IL_093b:
					num = 29;
					break;
					IL_026a:
					num = 12;
					break;
					IL_02a5:
					num = 26;
					break;
					IL_0744:
					num = 18;
					break;
					IL_016e:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 19 : 34);
						break;
					}
					goto IL_0702;
					IL_0702:
					num = 21;
					break;
					IL_020c:
					num = 13;
					break;
					IL_07d6:
					num = 10;
					break;
					IL_04b4:
					num = 20;
					break;
				}
			}
		}
	}
}
