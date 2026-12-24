namespace VGame.UniScript.Impl
{
	[Name("获取虚拟输入", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/技能")]
	[Game.Base.UniScript.CanvasCore.Design.Description("获取Owner指定按键的虚拟输入值。Move键输出方向向量，其他键输出按下与否。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetInputValue : ATargetScriptBase, IMemoryPackable<TS_GetInputValue>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetInputValueFormatter : MemoryPackFormatter<TS_GetInputValue>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetInputValue value)
			{
				TS_GetInputValue.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetInputValue value)
			{
				TS_GetInputValue.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("Key")]
		[MemoryPackOrder(0)]
		[GatherPortsCallback]
		public EInputKey Key = (EInputKey)18;

		public override string name => $"获取{Key}虚拟输入";

		static TS_GetInputValue()
		{
			TS_GetInputValue.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2227_default;
			__obf_state_2227_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EInputKey>)(new UnmanagedFormatter<EInputKey>()));
				return;
			__obf_state_2227_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2227_5;
				}
				goto IL_00ac;
			__obf_state_2227_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetInputValue>())
				{
					goto __obf_state_2227_0;
				}
				goto IL_0082;
			__obf_state_2227_7:
				if (!MemoryPackFormatterProvider.IsRegistered<EInputKey>())
				{
					goto __obf_state_2227_4;
				}
				return;
			__obf_state_2227_6:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetInputValue[]>())
				{
					goto __obf_state_2227_1;
				}
				goto IL_00cd;
			__obf_state_2227_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetInputValue[]>)(new ArrayFormatter<TS_GetInputValue>()));
				goto IL_00cd;
			__obf_state_2227_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetInputValue>)(new TS_GetInputValueFormatter()));
				goto IL_0082;
			__obf_state_2227_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					goto IL_00ac;
				}
			IL_00cd:
				goto __obf_state_2227_3;
			IL_00ac:
				goto __obf_state_2227_7;
			IL_0082:
				goto __obf_state_2227_6;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetInputValue? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.Key, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetInputValue? value)
		{
			int num = 38;
			byte b = default;
			int num2 = default;
			int iD = default;
			EInputKey key = default;
			Dictionary<string, object> inputPortValues = default;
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
				case 32:
					if (value != null)
					{
						goto IL_01ce;
					}
					goto IL_03a6;
				case 40:
					value._name = text;
					goto IL_0917;
				case 25:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 58;
						break;
					}
					goto IL_03dd;
				case 18:
					if (8 <= b)
					{
						num = 57;
						break;
					}
					return;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_03dd;
				case 26:
					value._ID = iD;
					goto IL_0a73;
				case 12:
					value.Key = key;
					goto IL_0406;
				case 28:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 19;
						break;
					}
					goto IL_03dd;
				case 45:
					value._grouptag = grouptag;
					goto IL_0170;
				case 59:
					value._UID = uID;
					goto IL_0a5d;
				case 36:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 16;
						break;
					}
					goto IL_03dd;
				case 30:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EInputKey, int>(out key, out num2);
					goto IL_03a6;
				case 7:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 59;
						break;
					}
					goto IL_0a5d;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 60;
						break;
					}
					goto IL_03dd;
				case 53:
					if ((1) <= b)
					{
						num = 22;
						break;
					}
					goto IL_0949;
				case 14:
					num = ((value != null) ? 56 : 30);
					break;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 21;
						break;
					}
					goto IL_03dd;
				case 4:
					value._grouptag = grouptag;
					goto IL_04e2;
				case 51:
					if (6 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0490;
				case 41:
					if (7 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0604;
				case 0:
					value.Key = key;
					goto IL_0604;
				case 31:
					value._name = text;
					goto IL_02d2;
				case 50:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_04e2;
				case 39:
					if (5 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0a73;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EInputKey>(out key);
					if (b != 7)
					{
						num = 52;
						break;
					}
					goto IL_03dd;
				case 27:
					value._inputPortValues = inputPortValues;
					goto IL_034b;
				case 9:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.Key = key;
					value.nodeIndex = num2;
					return;
				case 48:
					if (8 <= b)
					{
						num = 6;
						break;
					}
					return;
				case 8:
					value = new TS_GetInputValue();
					num = (MemoryPackSerializer.release ? 53 : 7);
					break;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 2;
						break;
					}
					goto IL_03dd;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 3;
						break;
					}
					goto IL_03dd;
				case 58:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 43;
						break;
					}
					goto IL_03dd;
				case 23:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0170;
				case 47:
					b2 = (byte)num3;
					num = ((b == b2) ? 14 : 35);
					break;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
					}
					goto IL_03dd;
				case 19:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 36;
						break;
					}
					goto IL_03dd;
				case 17:
					value = null;
					return;
				case 15:
					num = ((value != null) ? 20 : 37);
					break;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EInputKey>(out key);
					if (b != 7)
					{
						num = 34;
						break;
					}
					goto IL_03dd;
				case 56:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					key = value.Key;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EInputKey>(out key);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_01ce;
				case 61:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0917;
				case 5:
					if (7 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0406;
				case 54:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 44;
						break;
					}
					goto IL_037e;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 28;
						break;
					}
					goto IL_03dd;
				case 29:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 55;
						break;
					}
					goto IL_03dd;
				case 44:
					value._tag = text2;
					goto IL_037e;
				case 42:
					if (2 <= b)
					{
						num = 31;
						break;
					}
					goto IL_02d2;
				case 49:
					value._inputPortValues = inputPortValues;
					goto IL_0490;
				case 33:
					if (6 <= b)
					{
						num = 27;
						break;
					}
					goto IL_034b;
				case 13:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetInputValue)), ((b2)), ((b)));
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 17;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 8 : 8);
					num = 47;
					break;
				case 22:
					value._UID = uID;
					goto IL_0949;
				case 57:
					value.nodeIndex = num2;
					return;
				case 55:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 25;
						break;
					}
					goto IL_03dd;
				case 46:
					value._ID = iD;
					goto IL_0305;
				case 24:
					if (4 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0311;
				case 20:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					key = value.Key;
					num2 = value.nodeIndex;
					goto IL_05ea;
				case 10:
					value._tag = text2;
					goto IL_0311;
				case 37:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					key = (EInputKey)(0);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_05ea;
				case 35:
					num = ((b <= b2) ? 15 : 13);
					break;
				case 1:
					if (5 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0305;
				case 6:
					{
						value.nodeIndex = num2;
						return;
					}
					IL_02d2:
					num = 23;
					break;
					IL_05ea:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 11 : 29);
						break;
					}
					goto IL_03dd;
					IL_0a73:
					num = 51;
					break;
					IL_0604:
					num = 18;
					break;
					IL_0311:
					num = 1;
					break;
					IL_0305:
					num = 33;
					break;
					IL_0490:
					num = 5;
					break;
					IL_04e2:
					num = 54;
					break;
					IL_01ce:
					num = 9;
					break;
					IL_037e:
					num = 39;
					break;
					IL_03a6:
					num = 8;
					break;
					IL_0949:
					num = 42;
					break;
					IL_03dd:
					num = 32;
					break;
					IL_0917:
					num = 50;
					break;
					IL_0a5d:
					num = 61;
					break;
					IL_0170:
					num = 24;
					break;
					IL_034b:
					num = 41;
					break;
					IL_0406:
					num = 48;
					break;
				}
			}
		}
	}
}
