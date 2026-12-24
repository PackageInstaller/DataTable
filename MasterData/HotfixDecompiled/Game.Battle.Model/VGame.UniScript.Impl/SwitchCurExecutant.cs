namespace VGame.UniScript.Impl
{
	[Name("Switch Cur Executant", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Switchers")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Switch Cur Executant", "")]
	[HasRefreshButton]
	[MemoryPackable(GenerateType.Object)]
	public class SwitchCurExecutant : FlowControlNode, IMemoryPackable<SwitchCurExecutant>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SwitchCurExecutantFormatter : MemoryPackFormatter<SwitchCurExecutant>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchCurExecutant value)
			{
				SwitchCurExecutant.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SwitchCurExecutant value)
			{
				SwitchCurExecutant.Deserialize(ref reader, ref value);
			}
		}

		static SwitchCurExecutant()
		{
			SwitchCurExecutant.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2195_default;
			__obf_state_2195_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchCurExecutant>)(new SwitchCurExecutantFormatter()));
				goto IL_0026;
			__obf_state_2195_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchCurExecutant>())
				{
					goto __obf_state_2195_4;
				}
				goto IL_0026;
			__obf_state_2195_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2195_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2195_5;
				}
				return;
			__obf_state_2195_3:
				if (!MemoryPackFormatterProvider.IsRegistered<SwitchCurExecutant[]>())
				{
					goto __obf_state_2195_1;
				}
				goto IL_0076;
			__obf_state_2195_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SwitchCurExecutant[]>)(new ArrayFormatter<SwitchCurExecutant>()));
					goto IL_0076;
				}
			IL_0026:
				goto __obf_state_2195_3;
			IL_0076:
				goto __obf_state_2195_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SwitchCurExecutant? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SwitchCurExecutant? value)
		{
			int num = 19;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_057c;
				case 34:
					value._ID = iD;
					goto IL_0235;
				case 42:
					if (6 <= b)
					{
						num = 14;
						break;
					}
					goto IL_07c1;
				case 2:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0565;
				case 50:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 38;
						break;
					}
					goto IL_02b9;
				case 45:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 25;
						break;
					}
					goto IL_02b9;
				case 8:
					if (6 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0323;
				case 12:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 43;
						break;
					}
					goto IL_0307;
				case 53:
					value.nodeIndex = num2;
					return;
				case 16:
					value._tag = text2;
					goto IL_025d;
				case 14:
					value._inputPortValues = inputPortValues;
					goto IL_07c1;
				case 26:
					if (3 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0531;
				case 29:
					if (5 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0235;
				case 39:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 46;
						break;
					}
					goto IL_02b9;
				case 25:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_02b9;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_02b9;
				case 20:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 50;
						break;
					}
					goto IL_02b9;
				case 37:
					value._inputPortValues = inputPortValues;
					goto IL_0323;
				case 43:
					value._UID = uID;
					goto IL_0307;
				case 7:
					if (4 <= b)
					{
						num = 16;
						break;
					}
					goto IL_025d;
				case 15:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0565;
				case 27:
					num = ((value != null) ? 17 : 11);
					break;
				case 28:
					value._ID = iD;
					goto IL_037f;
				case 9:
					if (7 <= b)
					{
						num = 53;
						break;
					}
					return;
				case 6:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 22:
					b2 = (byte)num3;
					num = ((b == b2) ? 27 : 41);
					break;
				case 32:
					if (3 <= b)
					{
						num = 48;
						break;
					}
					goto IL_06ed;
				case 10:
					num = ((value != null) ? 15 : 2);
					break;
				case 23:
					if (5 <= b)
					{
						num = 28;
						break;
					}
					goto IL_037f;
				case 48:
					value._grouptag = grouptag;
					goto IL_06ed;
				case 33:
					value = null;
					return;
				case 18:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 21;
						break;
					}
					goto IL_095d;
				case 51:
					value._grouptag = grouptag;
					goto IL_0531;
				case 17:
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
					goto IL_048e;
				case 24:
					if (7 <= b)
					{
						num = 3;
						break;
					}
					return;
				case 35:
					value = new SwitchCurExecutant();
					num = ((!MemoryPackSerializer.release) ? 12 : 40);
					break;
				case 30:
					if (value != null)
					{
						goto IL_048e;
					}
					goto IL_057c;
				case 44:
					value._name = text;
					goto IL_0229;
				case 36:
					if (2 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0229;
				case 41:
					num = ((b <= b2) ? 10 : 4);
					break;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 49;
						break;
					}
					goto IL_02b9;
				case 1:
					value._name = text;
					goto IL_03bd;
				case 47:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 20;
						break;
					}
					goto IL_02b9;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 13;
						break;
					}
					goto IL_02b9;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SwitchCurExecutant)), ((b2)), ((b)));
					return;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 0;
						break;
					}
					goto IL_02b9;
				case 54:
					value._UID = uID;
					goto IL_021d;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_02b9;
				case 21:
					value._tag = text2;
					goto IL_095d;
				case 3:
					value.nodeIndex = num2;
					return;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 31;
						break;
					}
					goto IL_02b9;
				case 5:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_03bd;
				case 40:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 54;
						break;
					}
					goto IL_021d;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 33;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 22;
					break;
				case 46:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 52;
						break;
					}
					goto IL_02b9;
				case 55:
					{
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							num = 47;
							break;
						}
						goto IL_02b9;
					}
					IL_07c1:
					num = 9;
					break;
					IL_0565:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 55 : 45);
						break;
					}
					goto IL_02b9;
					IL_021d:
					num = 36;
					break;
					IL_03bd:
					num = 32;
					break;
					IL_0235:
					num = 42;
					break;
					IL_0531:
					num = 18;
					break;
					IL_0229:
					num = 26;
					break;
					IL_025d:
					num = 23;
					break;
					IL_048e:
					num = 6;
					break;
					IL_095d:
					num = 29;
					break;
					IL_02b9:
					num = 30;
					break;
					IL_0307:
					num = 5;
					break;
					IL_06ed:
					num = 7;
					break;
					IL_0323:
					num = 24;
					break;
					IL_037f:
					num = 8;
					break;
					IL_057c:
					num = 35;
					break;
				}
			}
		}
	}
}
