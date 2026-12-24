namespace VGame.UniScript.Impl
{
	[Name("CharacterIdEqual", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("判断character的配置ID是否等于id，同时输出True/False两条流和一个bool值(Value)。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_CharacterIdEqual : AGlobalScriptBase, IMemoryPackable<GS_CharacterIdEqual>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_CharacterIdEqualFormatter : MemoryPackFormatter<GS_CharacterIdEqual>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_CharacterIdEqual value)
			{
				GS_CharacterIdEqual.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_CharacterIdEqual value)
			{
				GS_CharacterIdEqual.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<Unit> character;

		[NonSerialized]
		public ValueInput<int> id;

		[NonSerialized]
		public FlowOutput outTrue;

		[NonSerialized]
		public FlowOutput outFalse;

		static GS_CharacterIdEqual()
		{
			GS_CharacterIdEqual.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2077_default;
			__obf_state_2077_3:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_CharacterIdEqual[]>())
				{
					goto __obf_state_2077_5;
				}
				goto IL_0073;
			__obf_state_2077_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2077_4;
				}
				return;
			__obf_state_2077_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_CharacterIdEqual>)(new GS_CharacterIdEqualFormatter()));
				goto IL_0026;
			__obf_state_2077_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_CharacterIdEqual[]>)(new ArrayFormatter<GS_CharacterIdEqual>()));
				goto IL_0073;
			__obf_state_2077_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_CharacterIdEqual>())
				{
					goto __obf_state_2077_0;
				}
				goto IL_0026;
			__obf_state_2077_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_0026:
				goto __obf_state_2077_3;
			IL_0073:
				goto __obf_state_2077_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_CharacterIdEqual? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_CharacterIdEqual? value)
		{
			int num = 53;
			byte b = default;
			int num2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text = default;
			string text2 = default;
			string grouptag = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 49:
					value = null;
					return;
				case 25:
					if (7 <= b)
					{
						num = 31;
						break;
					}
					return;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_02f6;
				case 31:
					value.nodeIndex = num2;
					return;
				case 42:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_085b;
				case 44:
					value._UID = uID;
					goto IL_05d3;
				case 5:
					if (7 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 28;
						break;
					}
					goto IL_02f6;
				case 39:
					value._tag = text2;
					goto IL_078c;
				case 54:
					value._inputPortValues = inputPortValues;
					goto IL_04ae;
				case 33:
					value._name = text;
					goto IL_085b;
				case 13:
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
					goto IL_0245;
				case 46:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 24;
						break;
					}
					goto IL_02f6;
				case 30:
					if (5 <= b)
					{
						num = 51;
						break;
					}
					goto IL_01db;
				case 8:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 50;
						break;
					}
					goto IL_02f6;
				case 36:
					if (6 <= b)
					{
						num = 54;
						break;
					}
					goto IL_04ae;
				case 0:
					value._inputPortValues = inputPortValues;
					goto IL_015e;
				case 50:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 4;
						break;
					}
					goto IL_02f6;
				case 21:
					num = ((value != null) ? 13 : 7);
					break;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_02f6;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 43;
						break;
					}
					goto IL_02f6;
				case 38:
					num = ((value == null) ? 29 : 20);
					break;
				case 10:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 44;
						break;
					}
					goto IL_05d3;
				case 45:
					value._tag = text2;
					goto IL_03f9;
				case 20:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0891;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 37;
						break;
					}
					goto IL_02f6;
				case 32:
					value._UID = uID;
					goto IL_03ad;
				case 15:
					value.nodeIndex = num2;
					return;
				case 4:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 2;
						break;
					}
					goto IL_02f6;
				case 40:
					value._grouptag = grouptag;
					goto IL_017e;
				case 34:
					value = new GS_CharacterIdEqual();
					num = ((!MemoryPackSerializer.release) ? 22 : 10);
					break;
				case 26:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 46;
						break;
					}
					goto IL_02f6;
				case 52:
					if (5 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0780;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 23;
						break;
					}
					goto IL_02f6;
				case 47:
					value._name = text;
					goto IL_072e;
				case 29:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0891;
				case 18:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 6:
					if (2 <= b)
					{
						num = 47;
						break;
					}
					goto IL_072e;
				case 22:
					if ((1) <= b)
					{
						num = 32;
						break;
					}
					goto IL_03ad;
				case 11:
					if (6 <= b)
					{
						num = 0;
						break;
					}
					goto IL_015e;
				case 2:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 48;
						break;
					}
					goto IL_02f6;
				case 17:
					value._ID = iD;
					goto IL_0780;
				case 55:
					num = ((b <= b2) ? 38 : 35);
					break;
				case 14:
					if (4 <= b)
					{
						num = 45;
						break;
					}
					goto IL_03f9;
				case 27:
					value._grouptag = grouptag;
					goto IL_0951;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 41;
						break;
					}
					goto IL_02f6;
				case 16:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0951;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 1;
					}
					else
					{
						num = 49;
					}
					break;
				case 12:
					if (4 <= b)
					{
						num = 39;
						break;
					}
					goto IL_078c;
				case 51:
					value._ID = iD;
					goto IL_01db;
				case 3:
					if (3 <= b)
					{
						num = 40;
						break;
					}
					goto IL_017e;
				case 1:
					b2 = (byte)num3;
					num = ((b == b2) ? 21 : 55);
					break;
				case 19:
					if (value != null)
					{
						goto IL_0245;
					}
					goto IL_059a;
				case 7:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_059a;
				case 35:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_CharacterIdEqual)), ((b2)), ((b)));
					return;
				case 41:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 2)
						{
							num = 26;
							break;
						}
						goto IL_02f6;
					}
					IL_059a:
					num = 34;
					break;
					IL_02f6:
					num = 19;
					break;
					IL_05d3:
					num = 42;
					break;
					IL_0951:
					num = 14;
					break;
					IL_015e:
					num = 5;
					break;
					IL_085b:
					num = 3;
					break;
					IL_072e:
					num = 16;
					break;
					IL_01db:
					num = 11;
					break;
					IL_0780:
					num = 36;
					break;
					IL_0245:
					num = 18;
					break;
					IL_017e:
					num = 12;
					break;
					IL_03ad:
					num = 6;
					break;
					IL_0891:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 9 : 8);
						break;
					}
					goto IL_02f6;
					IL_04ae:
					num = 25;
					break;
					IL_078c:
					num = 30;
					break;
					IL_03f9:
					num = 52;
					break;
				}
			}
		}
	}
}
