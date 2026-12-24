namespace VGame.UniScript.Impl
{
	[Name("换人组合判定", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("判断本次换人的旧成员和新成员的配置ID是否都在chrList里，用于触发换人组合效果。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_CheckChangeMemberCombo : AGlobalScriptBase, IMemoryPackable<GS_CheckChangeMemberCombo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_CheckChangeMemberComboFormatter : MemoryPackFormatter<GS_CheckChangeMemberCombo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_CheckChangeMemberCombo value)
			{
				GS_CheckChangeMemberCombo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_CheckChangeMemberCombo value)
			{
				GS_CheckChangeMemberCombo.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<List<int>> chrList;

		static GS_CheckChangeMemberCombo()
		{
			GS_CheckChangeMemberCombo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2082_default;
			__obf_state_2082_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2082_3:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_CheckChangeMemberCombo[]>())
				{
					goto __obf_state_2082_5;
				}
				goto IL_0047;
			__obf_state_2082_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_CheckChangeMemberCombo[]>)(new ArrayFormatter<GS_CheckChangeMemberCombo>()));
				goto IL_0047;
			__obf_state_2082_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_CheckChangeMemberCombo>())
				{
					goto __obf_state_2082_2;
				}
				goto IL_003f;
			__obf_state_2082_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2082_4;
				}
				return;
			__obf_state_2082_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_CheckChangeMemberCombo>)(new GS_CheckChangeMemberComboFormatter()));
					goto IL_003f;
				}
			IL_0047:
				goto __obf_state_2082_0;
			IL_003f:
				goto __obf_state_2082_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_CheckChangeMemberCombo? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_CheckChangeMemberCombo? value)
		{
			int num = 29;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			Dictionary<string, object> inputPortValues = default;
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
				case 52:
					value = null;
					return;
				case 23:
					if (7 <= b)
					{
						num = 25;
						break;
					}
					return;
				case 24:
					value._tag = text;
					goto IL_08e5;
				case 13:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 5;
						break;
					}
					goto IL_0366;
				case 12:
					value.nodeIndex = num2;
					return;
				case 15:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 36;
						break;
					}
					goto IL_0366;
				case 44:
					num = ((b > b2) ? 32 : 10);
					break;
				case 45:
					if (4 <= b)
					{
						num = 24;
						break;
					}
					goto IL_08e5;
				case 55:
					value._inputPortValues = inputPortValues;
					goto IL_07d8;
				case 19:
					value._inputPortValues = inputPortValues;
					goto IL_011e;
				case 20:
					value = new GS_CheckChangeMemberCombo();
					num = (MemoryPackSerializer.release ? 54 : 35);
					break;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0366;
				case 22:
					value._name = text2;
					goto IL_07cc;
				case 41:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_0361;
				case 16:
					if (6 <= b)
					{
						num = 19;
						break;
					}
					goto IL_011e;
				case 21:
					value._grouptag = grouptag;
					goto IL_01ba;
				case 18:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_07cc;
				case 3:
					value._UID = uID;
					goto IL_0170;
				case 10:
					num = ((value == null) ? 41 : 6);
					break;
				case 5:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 48;
						break;
					}
					goto IL_0366;
				case 53:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 13;
						break;
					}
					goto IL_0366;
				case 6:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0361;
				case 4:
					if (6 <= b)
					{
						num = 55;
						break;
					}
					goto IL_07d8;
				case 42:
					value._ID = iD;
					goto IL_087c;
				case 37:
					value._grouptag = grouptag;
					goto IL_090e;
				case 2:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 53;
						break;
					}
					goto IL_0366;
				case 43:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_012a;
				case 34:
					b2 = (byte)num3;
					num = ((b != b2) ? 44 : 0);
					break;
				case 17:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 15;
						break;
					}
					goto IL_0366;
				case 35:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 1;
						break;
					}
					goto IL_04a9;
				case 11:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_01ba;
				case 36:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 8;
						break;
					}
					goto IL_0366;
				case 14:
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
					goto IL_037e;
				case 54:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_0170;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 52;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 34;
					break;
				case 39:
					value._tag = text;
					goto IL_02f8;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 27;
						break;
					}
					goto IL_0366;
				case 32:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_CheckChangeMemberCombo)), ((b2)), ((b)));
					return;
				case 7:
					if (3 <= b)
					{
						num = 37;
						break;
					}
					goto IL_090e;
				case 33:
					value._name = text2;
					goto IL_012a;
				case 49:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0366;
				case 46:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 17;
						break;
					}
					goto IL_0366;
				case 50:
					if (4 <= b)
					{
						num = 39;
						break;
					}
					goto IL_02f8;
				case 0:
					num = ((value == null) ? 47 : 14);
					break;
				case 51:
					if (7 <= b)
					{
						num = 12;
						break;
					}
					return;
				case 40:
					value._ID = iD;
					goto IL_0825;
				case 47:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_03c8;
				case 1:
					value._UID = uID;
					goto IL_04a9;
				case 25:
					value.nodeIndex = num2;
					return;
				case 30:
					if (5 <= b)
					{
						num = 42;
						break;
					}
					goto IL_087c;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 31;
						break;
					}
					goto IL_0366;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 9;
						break;
					}
					goto IL_0366;
				case 38:
					if (5 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0825;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 28;
						break;
					}
					goto IL_0366;
				case 26:
					{
						if (value != null)
						{
							goto IL_037e;
						}
						goto IL_03c8;
					}
					IL_0366:
					num = 26;
					break;
					IL_03c8:
					num = 20;
					break;
					IL_0825:
					num = 16;
					break;
					IL_0170:
					num = 43;
					break;
					IL_01ba:
					num = 45;
					break;
					IL_02f8:
					num = 30;
					break;
					IL_08e5:
					num = 38;
					break;
					IL_0361:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 46 : 2);
						break;
					}
					goto IL_0366;
					IL_037e:
					num = 49;
					break;
					IL_07cc:
					num = 11;
					break;
					IL_04a9:
					num = 18;
					break;
					IL_012a:
					num = 7;
					break;
					IL_011e:
					num = 51;
					break;
					IL_090e:
					num = 50;
					break;
					IL_087c:
					num = 4;
					break;
					IL_07d8:
					num = 23;
					break;
				}
			}
		}
	}
}
