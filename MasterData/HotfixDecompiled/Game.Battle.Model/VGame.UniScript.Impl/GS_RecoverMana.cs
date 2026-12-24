namespace VGame.UniScript.Impl
{
	[Name("回复连携值（回蓝）", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("给目标回蓝：勾选2号位/3号位时给对应位置的成员回复recoverValue；都不勾选时给recoverTarget本人回复。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_RecoverMana : AGlobalScriptBase, IMemoryPackable<GS_RecoverMana>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_RecoverManaFormatter : MemoryPackFormatter<GS_RecoverMana>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_RecoverMana value)
			{
				GS_RecoverMana.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_RecoverMana value)
			{
				GS_RecoverMana.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<Entity> recoverTarget;

		[NonSerialized]
		public ValueInput<FP> recoverValue;

		[NonSerialized]
		public ValueInput<bool> slot2;

		[NonSerialized]
		public ValueInput<bool> slot3;

		[NonSerialized]
		public FlowOutput output;

		static GS_RecoverMana()
		{
			GS_RecoverMana.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2139_default;
			__obf_state_2139_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_RecoverMana>)(new GS_RecoverManaFormatter()));
				goto IL_002e;
			__obf_state_2139_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_RecoverMana[]>)(new ArrayFormatter<GS_RecoverMana>()));
				goto IL_00ab;
			__obf_state_2139_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2139_0;
				}
				return;
			__obf_state_2139_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_RecoverMana>())
				{
					goto __obf_state_2139_2;
				}
				goto IL_002e;
			__obf_state_2139_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2139_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_RecoverMana[]>())
					{
						goto __obf_state_2139_3;
					}
					goto IL_00ab;
				}
			IL_00ab:
				goto __obf_state_2139_4;
			IL_002e:
				goto __obf_state_2139_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_RecoverMana? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_RecoverMana? value)
		{
			int num = 22;
			byte b = default;
			byte b2 = default;
			int num3 = default;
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
				case 2:
					if (7 <= b)
					{
						num = 43;
						break;
					}
					return;
				case 15:
					b2 = (byte)num3;
					num = ((b == b2) ? 1 : 46);
					break;
				case 53:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_087b;
				case 47:
					value._UID = uID;
					goto IL_043b;
				case 27:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 53;
						break;
					}
					goto IL_087b;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_087b;
				case 29:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_012b;
				case 50:
					value._ID = iD;
					goto IL_0738;
				case 33:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_0887;
				case 35:
					value._grouptag = grouptag;
					goto IL_02b4;
				case 41:
					if ((1) <= b)
					{
						num = 30;
						break;
					}
					goto IL_070a;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_087b;
				case 19:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 0;
						break;
					}
					goto IL_0153;
				case 5:
					value._name = text2;
					goto IL_012b;
				case 10:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_02b4;
				case 14:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_RecoverMana)), ((b2)), ((b)));
					return;
				case 44:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_065f;
				case 51:
					value._inputPortValues = inputPortValues;
					goto IL_02c0;
				case 54:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0887;
				case 17:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 52;
						break;
					}
					goto IL_087b;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 45;
						break;
					}
					goto IL_087b;
				case 39:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 42;
						break;
					}
					goto IL_087b;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 40;
						break;
					}
					goto IL_087b;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 20;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 15;
					break;
				case 24:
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
					goto IL_01e4;
				case 13:
					value._name = text2;
					goto IL_090b;
				case 11:
					if (6 <= b)
					{
						num = 51;
						break;
					}
					goto IL_02c0;
				case 20:
					value = null;
					return;
				case 16:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 30:
					value._UID = uID;
					goto IL_070a;
				case 26:
					value._grouptag = grouptag;
					goto IL_03cc;
				case 37:
					if (6 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0301;
				case 55:
					if (5 <= b)
					{
						num = 34;
						break;
					}
					goto IL_01d8;
				case 6:
					if ((1) <= b)
					{
						num = 47;
						break;
					}
					goto IL_043b;
				case 31:
					num = ((value != null) ? 54 : 33);
					break;
				case 1:
					num = ((value == null) ? 44 : 24);
					break;
				case 28:
					if (5 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0738;
				case 34:
					value._ID = iD;
					goto IL_01d8;
				case 0:
					value._tag = text;
					goto IL_0153;
				case 38:
					value.nodeIndex = num2;
					return;
				case 52:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_087b;
				case 4:
					if (value != null)
					{
						goto IL_01e4;
					}
					goto IL_065f;
				case 21:
					value._tag = text;
					goto IL_08ff;
				case 7:
					value._inputPortValues = inputPortValues;
					goto IL_0301;
				case 36:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_090b;
				case 42:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 9;
						break;
					}
					goto IL_087b;
				case 46:
					num = ((b > b2) ? 14 : 31);
					break;
				case 25:
					if (7 <= b)
					{
						num = 38;
						break;
					}
					return;
				case 23:
					value = new GS_RecoverMana();
					num = (MemoryPackSerializer.release ? 6 : 41);
					break;
				case 18:
					if (4 <= b)
					{
						num = 21;
						break;
					}
					goto IL_08ff;
				case 43:
					value.nodeIndex = num2;
					return;
				case 48:
					if (3 <= b)
					{
						num = 26;
						break;
					}
					goto IL_03cc;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 3;
						break;
					}
					goto IL_087b;
				case 8:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 12;
						break;
					}
					goto IL_087b;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 49;
						break;
					}
					goto IL_087b;
				case 12:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 4)
						{
							num = 32;
							break;
						}
						goto IL_087b;
					}
					IL_012b:
					num = 48;
					break;
					IL_02c0:
					num = 25;
					break;
					IL_065f:
					num = 23;
					break;
					IL_08ff:
					num = 28;
					break;
					IL_0153:
					num = 55;
					break;
					IL_070a:
					num = 29;
					break;
					IL_02b4:
					num = 19;
					break;
					IL_01d8:
					num = 37;
					break;
					IL_0301:
					num = 2;
					break;
					IL_03cc:
					num = 18;
					break;
					IL_0887:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 17 : 27);
						break;
					}
					goto IL_087b;
					IL_090b:
					num = 10;
					break;
					IL_01e4:
					num = 16;
					break;
					IL_043b:
					num = 36;
					break;
					IL_0738:
					num = 11;
					break;
					IL_087b:
					num = 4;
					break;
				}
			}
		}
	}
}
