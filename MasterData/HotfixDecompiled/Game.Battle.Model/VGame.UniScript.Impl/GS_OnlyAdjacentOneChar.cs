namespace VGame.UniScript.Impl
{
	[Name("仅与一个角色相邻时", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("空节点，暂无逻辑实现，仅作占位。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_OnlyAdjacentOneChar : AGlobalScriptBase, IMemoryPackable<GS_OnlyAdjacentOneChar>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_OnlyAdjacentOneCharFormatter : MemoryPackFormatter<GS_OnlyAdjacentOneChar>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_OnlyAdjacentOneChar value)
			{
				GS_OnlyAdjacentOneChar.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_OnlyAdjacentOneChar value)
			{
				GS_OnlyAdjacentOneChar.Deserialize(ref reader, ref value);
			}
		}

		static GS_OnlyAdjacentOneChar()
		{
			GS_OnlyAdjacentOneChar.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2128_default;
			__obf_state_2128_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_OnlyAdjacentOneChar>())
				{
					goto __obf_state_2128_0;
				}
				goto IL_0073;
			__obf_state_2128_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_OnlyAdjacentOneChar[]>)(new ArrayFormatter<GS_OnlyAdjacentOneChar>()));
				goto IL_004d;
			__obf_state_2128_4:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_OnlyAdjacentOneChar[]>())
				{
					goto __obf_state_2128_5;
				}
				goto IL_004d;
			__obf_state_2128_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2128_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_OnlyAdjacentOneChar>)(new GS_OnlyAdjacentOneCharFormatter()));
				goto IL_0073;
			__obf_state_2128_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2128_2;
					}
					return;
				}
			IL_0073:
				goto __obf_state_2128_4;
			IL_004d:
				goto __obf_state_2128_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_OnlyAdjacentOneChar? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_OnlyAdjacentOneChar? value)
		{
			int num = 37;
			byte b2 = default;
			int num3 = default;
			byte b = default;
			int num2 = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 39:
					b2 = (byte)num3;
					num = ((b != b2) ? 17 : 18);
					break;
				case 23:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 19;
						break;
					}
					goto IL_03c7;
				case 5:
					value._UID = uID;
					goto IL_0141;
				case 11:
					value.nodeIndex = num2;
					return;
				case 19:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 1;
						break;
					}
					goto IL_03c7;
				case 50:
					if (7 <= b)
					{
						num = 14;
						break;
					}
					return;
				case 3:
					value._tag = text2;
					goto IL_037d;
				case 52:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 47;
						break;
					}
					goto IL_0688;
				case 10:
					num = ((value == null) ? 48 : 0);
					break;
				case 34:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 12;
						break;
					}
					goto IL_032a;
				case 7:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 23;
						break;
					}
					goto IL_03c7;
				case 32:
					value._inputPortValues = inputPortValues;
					goto IL_0843;
				case 48:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0934;
				case 15:
					if (7 <= b)
					{
						num = 11;
						break;
					}
					return;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 6;
						break;
					}
					goto IL_03c7;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_03c7;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_03c7;
				case 12:
					value._UID = uID;
					goto IL_032a;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 21;
						break;
					}
					goto IL_03c7;
				case 18:
					num = ((value != null) ? 54 : 40);
					break;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 7;
						break;
					}
					goto IL_03c7;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 30;
						break;
					}
					goto IL_03c7;
				case 33:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 3;
						break;
					}
					goto IL_037d;
				case 41:
					value._ID = iD;
					goto IL_0789;
				case 0:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0934;
				case 38:
					if (value != null)
					{
						goto IL_0135;
					}
					goto IL_05b0;
				case 14:
					value.nodeIndex = num2;
					return;
				case 47:
					value._tag = text2;
					goto IL_0688;
				case 13:
					value = new GS_OnlyAdjacentOneChar();
					num = ((!MemoryPackSerializer.release) ? 46 : 34);
					break;
				case 40:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_05b0;
				case 8:
					if (2 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0632;
				case 42:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 55:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 22;
						break;
					}
					goto IL_03c7;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 39;
					}
					else
					{
						num = 53;
					}
					break;
				case 43:
					if (6 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0843;
				case 25:
					value._grouptag = grouptag;
					goto IL_0723;
				case 44:
					value._name = text;
					goto IL_0129;
				case 36:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 27;
						break;
					}
					goto IL_03c7;
				case 53:
					value = null;
					return;
				case 49:
					if (2 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0129;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 2;
						break;
					}
					goto IL_03c7;
				case 51:
					if (6 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0159;
				case 20:
					value._grouptag = grouptag;
					goto IL_00ff;
				case 31:
					value._name = text;
					goto IL_0632;
				case 35:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0723;
				case 16:
					value._ID = iD;
					goto IL_0446;
				case 4:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_00ff;
				case 22:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 28;
						break;
					}
					goto IL_03c7;
				case 24:
					value._inputPortValues = inputPortValues;
					goto IL_0159;
				case 27:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 55;
						break;
					}
					goto IL_03c7;
				case 17:
					num = ((b > b2) ? 26 : 10);
					break;
				case 46:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0141;
				case 29:
					if (5 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0789;
				case 54:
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
					goto IL_0135;
				case 26:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_OnlyAdjacentOneChar)), ((b2)), ((b)));
					return;
				case 45:
					{
						if (5 <= b)
						{
							num = 16;
							break;
						}
						goto IL_0446;
					}
					IL_0688:
					num = 29;
					break;
					IL_0446:
					num = 43;
					break;
					IL_00ff:
					num = 33;
					break;
					IL_0159:
					num = 15;
					break;
					IL_037d:
					num = 45;
					break;
					IL_0934:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 36 : 9);
						break;
					}
					goto IL_03c7;
					IL_0129:
					num = 35;
					break;
					IL_0723:
					num = 52;
					break;
					IL_0843:
					num = 50;
					break;
					IL_03c7:
					num = 38;
					break;
					IL_0632:
					num = 4;
					break;
					IL_032a:
					num = 49;
					break;
					IL_0135:
					num = 42;
					break;
					IL_05b0:
					num = 13;
					break;
					IL_0789:
					num = 51;
					break;
					IL_0141:
					num = 8;
					break;
				}
			}
		}
	}
}
