namespace VGame.UniScript.Impl
{
	[Name("检查僵持Token", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("检查当前回合攻/防双方是否持有僵持Token(Weak)，输出Atk/Def/Both/Any四个bool，以及僵持出手方和受击方；防有攻无时防守方反手出手。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_CheckStaleToken : AGlobalScriptBase, IMemoryPackable<GS_CheckStaleToken>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_CheckStaleTokenFormatter : MemoryPackFormatter<GS_CheckStaleToken>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_CheckStaleToken value)
			{
				GS_CheckStaleToken.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_CheckStaleToken value)
			{
				GS_CheckStaleToken.Deserialize(ref reader, ref value);
			}
		}

		static GS_CheckStaleToken()
		{
			GS_CheckStaleToken.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2083_default;
			__obf_state_2083_4:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_CheckStaleToken[]>())
				{
					goto __obf_state_2083_1;
				}
				goto IL_006e;
			__obf_state_2083_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2083_2;
				}
				return;
			__obf_state_2083_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_CheckStaleToken[]>)(new ArrayFormatter<GS_CheckStaleToken>()));
				goto IL_006e;
			__obf_state_2083_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2083_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_CheckStaleToken>)(new GS_CheckStaleTokenFormatter()));
				goto IL_0055;
			__obf_state_2083_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_CheckStaleToken>())
					{
						goto __obf_state_2083_5;
					}
					goto IL_0055;
				}
			IL_0055:
				goto __obf_state_2083_4;
			IL_006e:
				goto __obf_state_2083_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_CheckStaleToken? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_CheckStaleToken? value)
		{
			int num = 0;
			int num3 = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_056d;
				case 1:
					value._name = text2;
					goto IL_07aa;
				case 5:
					value._UID = uID;
					goto IL_0156;
				case 41:
					value.nodeIndex = num3;
					return;
				case 10:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_CheckStaleToken)), ((b)), ((b2)));
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = 39;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 24;
					break;
				case 19:
					if (3 <= b2)
					{
						num = 2;
						break;
					}
					goto IL_03ff;
				case 21:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 34;
						break;
					}
					goto IL_056d;
				case 13:
					value._tag = text;
					goto IL_06fd;
				case 12:
					if (3 <= b2)
					{
						num = 16;
						break;
					}
					goto IL_0398;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b2 != 5)
					{
						num = 3;
						break;
					}
					goto IL_056d;
				case 27:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 30;
						break;
					}
					goto IL_056d;
				case 31:
					if (7 <= b2)
					{
						num = 41;
						break;
					}
					return;
				case 36:
					if (2 <= b2)
					{
						num = 1;
						break;
					}
					goto IL_07aa;
				case 42:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_06ba;
				case 47:
					value._ID = iD;
					goto IL_0948;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b2 != 6)
					{
						num = 45;
						break;
					}
					goto IL_056d;
				case 52:
					if (6 <= b2)
					{
						num = 29;
						break;
					}
					goto IL_0530;
				case 39:
					value = null;
					return;
				case 6:
					value._ID = iD;
					goto IL_0190;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b2 != 7)
					{
					}
					goto IL_056d;
				case 44:
					if (value == null)
					{
						goto IL_06ba;
					}
					goto IL_093c;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b2 != 5)
					{
						num = 4;
						break;
					}
					goto IL_056d;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b2 != 6)
					{
						num = 53;
						break;
					}
					goto IL_056d;
				case 46:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 5;
						break;
					}
					goto IL_0156;
				case 29:
					value._inputPortValues = inputPortValues;
					goto IL_0530;
				case 25:
					value._inputPortValues = inputPortValues;
					goto IL_0677;
				case 7:
					if (4 <= b2)
					{
						num = 49;
						break;
					}
					goto IL_0694;
				case 33:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 18;
						break;
					}
					goto IL_056d;
				case 30:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 20;
						break;
					}
					goto IL_056d;
				case 16:
					value._grouptag = grouptag;
					goto IL_0398;
				case 55:
					if (2 <= b2)
					{
						num = 51;
						break;
					}
					goto IL_0683;
				case 34:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 33;
						break;
					}
					goto IL_056d;
				case 40:
					if (6 <= b2)
					{
						num = 25;
						break;
					}
					goto IL_0677;
				case 14:
					num = ((value != null) ? 26 : 17);
					break;
				case 43:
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
					goto IL_093c;
				case 38:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 15:
					num = ((b2 <= b) ? 14 : 10);
					break;
				case 2:
					value._grouptag = grouptag;
					goto IL_03ff;
				case 17:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num3 = 0;
					goto IL_08fd;
				case 20:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 8;
						break;
					}
					goto IL_056d;
				case 50:
					num = ((value != null) ? 43 : 42);
					break;
				case 35:
					if (5 <= b2)
					{
						num = 47;
						break;
					}
					goto IL_0948;
				case 48:
					value.nodeIndex = num3;
					return;
				case 22:
					if (7 <= b2)
					{
						num = 48;
						break;
					}
					return;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 27;
						break;
					}
					goto IL_056d;
				case 51:
					value._name = text2;
					goto IL_0683;
				case 37:
					value._UID = uID;
					goto IL_01f1;
				case 49:
					value._tag = text;
					goto IL_0694;
				case 54:
					if (4 <= b2)
					{
						num = 13;
						break;
					}
					goto IL_06fd;
				case 26:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_08fd;
				case 28:
					if (5 <= b2)
					{
						num = 6;
						break;
					}
					goto IL_0190;
				case 32:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 37;
						break;
					}
					goto IL_01f1;
				case 18:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 23;
						break;
					}
					goto IL_056d;
				case 11:
					value = new GS_CheckStaleToken();
					num = (MemoryPackSerializer.release ? 46 : 32);
					break;
				case 24:
					{
						b = (byte)num2;
						num = ((b2 == b) ? 50 : 15);
						break;
					}
					IL_0190:
					num = 52;
					break;
					IL_0530:
					num = 22;
					break;
					IL_0156:
					num = 36;
					break;
					IL_01f1:
					num = 55;
					break;
					IL_0948:
					num = 40;
					break;
					IL_06ba:
					num = 11;
					break;
					IL_08fd:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 21 : 9);
						break;
					}
					goto IL_056d;
					IL_056d:
					num = 44;
					break;
					IL_07aa:
					num = 19;
					break;
					IL_0398:
					num = 54;
					break;
					IL_0683:
					num = 12;
					break;
					IL_06fd:
					num = 28;
					break;
					IL_0694:
					num = 35;
					break;
					IL_0677:
					num = 31;
					break;
					IL_03ff:
					num = 7;
					break;
					IL_093c:
					num = 38;
					break;
				}
			}
		}
	}
}
