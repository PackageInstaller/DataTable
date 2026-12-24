namespace VGame.UniScript.Impl
{
	[Name("调整攻击力", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Enable时按percent修改目标角色攻击的百分比加成、按finalPercent修改最终百分比加成；Disable时把两者清零还原。默认作用于Owner；可通过对象类型(全员/其他成员/1号位等)与是否敌方批量选择目标。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_ModifyAtk : AGlobalScriptBase, IMemoryPackable<GS_ModifyAtk>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_ModifyAtkFormatter : MemoryPackFormatter<GS_ModifyAtk>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ModifyAtk value)
			{
				GS_ModifyAtk.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_ModifyAtk value)
			{
				GS_ModifyAtk.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<FP> percent;

		[NonSerialized]
		public ValueInput<FP> finalPercent;

		[NonSerialized]
		public ValueInput<bool> isEnemy;

		[NonSerialized]
		public ValueInput<cfg.script.EOwnerType> ownerType;

		[NonSerialized]
		public FlowOutput output;

		static GS_ModifyAtk()
		{
			GS_ModifyAtk.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2120_default;
			__obf_state_2120_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ModifyAtk[]>)(new ArrayFormatter<GS_ModifyAtk>()));
				goto IL_00a3;
			__obf_state_2120_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ModifyAtk>)(new GS_ModifyAtkFormatter()));
				goto IL_0069;
			__obf_state_2120_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2120_0:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ModifyAtk[]>())
				{
					goto __obf_state_2120_1;
				}
				goto IL_00a3;
			__obf_state_2120_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ModifyAtk>())
				{
					goto __obf_state_2120_5;
				}
				goto IL_0069;
			__obf_state_2120_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2120_2;
					}
					return;
				}
			IL_0069:
				goto __obf_state_2120_0;
			IL_00a3:
				goto __obf_state_2120_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ModifyAtk? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_ModifyAtk? value)
		{
			int num = 32;
			int iD = default;
			byte b = default;
			int num3 = default;
			int num2 = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 44:
					value._ID = iD;
					goto IL_057c;
				case 24:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 13;
						break;
					}
					goto IL_0902;
				case 22:
					value._ID = iD;
					goto IL_034e;
				case 8:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 1;
						break;
					}
					goto IL_0902;
				case 33:
					if (5 <= b)
					{
						num = 44;
						break;
					}
					goto IL_057c;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 42;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 9;
					break;
				case 10:
					value.nodeIndex = num2;
					return;
				case 21:
					num = ((value != null) ? 17 : 11);
					break;
				case 41:
					if (6 <= b)
					{
						num = 16;
						break;
					}
					goto IL_017f;
				case 20:
					value._tag = text2;
					goto IL_06aa;
				case 0:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 24;
						break;
					}
					goto IL_0902;
				case 16:
					value._inputPortValues = inputPortValues;
					goto IL_017f;
				case 9:
					b2 = (byte)num3;
					num = ((b == b2) ? 21 : 53);
					break;
				case 46:
					value._grouptag = grouptag;
					goto IL_0407;
				case 5:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_074c;
				case 48:
					if (5 <= b)
					{
						num = 22;
						break;
					}
					goto IL_034e;
				case 50:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_0902;
				case 54:
					value._name = text;
					goto IL_0320;
				case 18:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_074c;
				case 31:
					if ((1) <= b)
					{
						num = 43;
						break;
					}
					goto IL_0338;
				case 27:
					if (2 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0320;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0902;
				case 35:
					if (4 <= b)
					{
						num = 37;
						break;
					}
					goto IL_08f6;
				case 49:
					value._UID = uID;
					goto IL_032c;
				case 19:
					if (3 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0407;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 23;
						break;
					}
					goto IL_0902;
				case 7:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_0902;
				case 47:
					value._name = text;
					goto IL_0121;
				case 39:
					if (7 <= b)
					{
						num = 10;
						break;
					}
					return;
				case 53:
					num = ((b > b2) ? 29 : 25);
					break;
				case 40:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 50;
						break;
					}
					goto IL_0902;
				case 26:
					if (7 <= b)
					{
						num = 30;
						break;
					}
					return;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 52;
						break;
					}
					goto IL_0902;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0542;
				case 36:
					value._inputPortValues = inputPortValues;
					goto IL_0927;
				case 42:
					value = null;
					return;
				case 34:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 6;
						break;
					}
					goto IL_0902;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0902;
				case 43:
					value._UID = uID;
					goto IL_0338;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 14;
						break;
					}
					goto IL_0902;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 15;
						break;
					}
					goto IL_0902;
				case 55:
					if (2 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0121;
				case 29:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_ModifyAtk)), ((b2)), ((b)));
					return;
				case 25:
					num = ((value != null) ? 5 : 18);
					break;
				case 28:
					if (4 <= b)
					{
						num = 20;
						break;
					}
					goto IL_06aa;
				case 2:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 30:
					value.nodeIndex = num2;
					return;
				case 12:
					value = new GS_ModifyAtk();
					num = ((!MemoryPackSerializer.release) ? 31 : 3);
					break;
				case 3:
					if ((1) <= b)
					{
						num = 49;
						break;
					}
					goto IL_032c;
				case 37:
					value._tag = text2;
					goto IL_08f6;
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
					goto IL_0173;
				case 4:
					if (6 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0927;
				case 51:
					value._grouptag = grouptag;
					goto IL_0754;
				case 38:
					if (3 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0754;
				case 45:
					if (value != null)
					{
						goto IL_0173;
					}
					goto IL_0542;
				case 6:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 2)
						{
							num = 7;
							break;
						}
						goto IL_0902;
					}
					IL_0320:
					num = 38;
					break;
					IL_0754:
					num = 35;
					break;
					IL_0173:
					num = 2;
					break;
					IL_074c:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 40 : 34);
						break;
					}
					goto IL_0902;
					IL_0407:
					num = 28;
					break;
					IL_0927:
					num = 26;
					break;
					IL_0542:
					num = 12;
					break;
					IL_057c:
					num = 4;
					break;
					IL_034e:
					num = 41;
					break;
					IL_0121:
					num = 19;
					break;
					IL_06aa:
					num = 33;
					break;
					IL_032c:
					num = 27;
					break;
					IL_017f:
					num = 39;
					break;
					IL_08f6:
					num = 48;
					break;
					IL_0902:
					num = 45;
					break;
					IL_0338:
					num = 55;
					break;
				}
			}
		}
	}
}
