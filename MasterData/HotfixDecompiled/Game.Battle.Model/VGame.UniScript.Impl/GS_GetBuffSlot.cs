namespace VGame.UniScript.Impl
{
	[Name("获取Buff slot", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("获取当前Buff所在的技能槽(ownerSkill)，用于后续拿到技能对象做别的操作。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_GetBuffSlot : AGlobalScriptBase, IMemoryPackable<GS_GetBuffSlot>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_GetBuffSlotFormatter : MemoryPackFormatter<GS_GetBuffSlot>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_GetBuffSlot value)
			{
				GS_GetBuffSlot.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_GetBuffSlot value)
			{
				GS_GetBuffSlot.Deserialize(ref reader, ref value);
			}
		}

		static GS_GetBuffSlot()
		{
			GS_GetBuffSlot.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2101_default;
			__obf_state_2101_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2101_0;
				}
				return;
			__obf_state_2101_5:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_GetBuffSlot[]>())
				{
					goto __obf_state_2101_4;
				}
				goto IL_006b;
			__obf_state_2101_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_GetBuffSlot[]>)(new ArrayFormatter<GS_GetBuffSlot>()));
				goto IL_006b;
			__obf_state_2101_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_GetBuffSlot>)(new GS_GetBuffSlotFormatter()));
				goto IL_0026;
			__obf_state_2101_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_GetBuffSlot>())
				{
					goto __obf_state_2101_3;
				}
				goto IL_0026;
			__obf_state_2101_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_006b:
				goto __obf_state_2101_1;
			IL_0026:
				goto __obf_state_2101_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_GetBuffSlot? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_GetBuffSlot? value)
		{
			int num = 4;
			byte b = default;
			int num3 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 54;
					}
					else
					{
						num = 44;
					}
					break;
				case 20:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_030b;
				case 55:
					if (6 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0457;
				case 10:
					if (value != null)
					{
						goto IL_0107;
					}
					goto IL_0619;
				case 29:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 34;
						break;
					}
					goto IL_0357;
				case 43:
					value._tag = text2;
					goto IL_034b;
				case 12:
					if (5 <= b)
					{
						num = 45;
						break;
					}
					goto IL_01cd;
				case 51:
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
					goto IL_0107;
				case 22:
					value._inputPortValues = inputPortValues;
					goto IL_0457;
				case 36:
					value._name = text;
					goto IL_043f;
				case 37:
					value.nodeIndex = num2;
					return;
				case 21:
					num = ((value == null) ? 28 : 51);
					break;
				case 6:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 41;
						break;
					}
					goto IL_0357;
				case 35:
					if (5 <= b)
					{
						num = 48;
						break;
					}
					goto IL_036f;
				case 13:
					value = new GS_GetBuffSlot();
					num = ((!MemoryPackSerializer.release) ? 40 : 53);
					break;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 18;
						break;
					}
					goto IL_0357;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 49;
						break;
					}
					goto IL_0357;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 3;
						break;
					}
					goto IL_0357;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0357;
				case 53:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 52;
						break;
					}
					goto IL_0520;
				case 0:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_03b8;
				case 41:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 17;
						break;
					}
					goto IL_0357;
				case 1:
					value._name = text;
					goto IL_052c;
				case 46:
					value.nodeIndex = num2;
					return;
				case 19:
					num = ((b > b2) ? 24 : 7);
					break;
				case 54:
					b2 = (byte)num3;
					num = ((b == b2) ? 21 : 19);
					break;
				case 30:
					value._inputPortValues = inputPortValues;
					goto IL_0726;
				case 15:
					if (6 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0726;
				case 7:
					num = ((value == null) ? 20 : 11);
					break;
				case 26:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_052c;
				case 23:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 31;
						break;
					}
					goto IL_0357;
				case 34:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 6;
						break;
					}
					goto IL_0357;
				case 50:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 23;
						break;
					}
					goto IL_0357;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 5;
						break;
					}
					goto IL_0357;
				case 48:
					value._ID = iD;
					goto IL_036f;
				case 40:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 33;
						break;
					}
					goto IL_0433;
				case 32:
					if (3 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0924;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0357;
				case 47:
					if (4 <= b)
					{
						num = 16;
						break;
					}
					goto IL_06c3;
				case 25:
					if (7 <= b)
					{
						num = 46;
						break;
					}
					return;
				case 38:
					if (4 <= b)
					{
						num = 43;
						break;
					}
					goto IL_034b;
				case 16:
					value._tag = text2;
					goto IL_06c3;
				case 9:
					value._grouptag = grouptag;
					goto IL_03b8;
				case 44:
					value = null;
					return;
				case 42:
					value._grouptag = grouptag;
					goto IL_0924;
				case 14:
					if (7 <= b)
					{
						num = 37;
						break;
					}
					return;
				case 8:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_GetBuffSlot)), ((b2)), ((b)));
					return;
				case 39:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 50;
						break;
					}
					goto IL_0357;
				case 45:
					value._ID = iD;
					goto IL_01cd;
				case 33:
					value._UID = uID;
					goto IL_0433;
				case 11:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_030b;
				case 2:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 39;
						break;
					}
					goto IL_0357;
				case 52:
					value._UID = uID;
					goto IL_0520;
				case 27:
					if (2 <= b)
					{
						num = 36;
						break;
					}
					goto IL_043f;
				case 28:
					{
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
						inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
						goto IL_0619;
					}
					IL_0107:
					num = 8;
					break;
					IL_0619:
					num = 13;
					break;
					IL_06c3:
					num = 12;
					break;
					IL_0924:
					num = 47;
					break;
					IL_036f:
					num = 15;
					break;
					IL_0433:
					num = 26;
					break;
					IL_0357:
					num = 10;
					break;
					IL_0457:
					num = 14;
					break;
					IL_043f:
					num = 32;
					break;
					IL_0726:
					num = 25;
					break;
					IL_030b:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 2 : 29);
						break;
					}
					goto IL_0357;
					IL_052c:
					num = 0;
					break;
					IL_01cd:
					num = 55;
					break;
					IL_03b8:
					num = 38;
					break;
					IL_034b:
					num = 35;
					break;
					IL_0520:
					num = 27;
					break;
				}
			}
		}
	}
}
