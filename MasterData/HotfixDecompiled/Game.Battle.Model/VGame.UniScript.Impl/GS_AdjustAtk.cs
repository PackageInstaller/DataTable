namespace VGame.UniScript.Impl
{
	[Name("调整攻击力", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Enable时按percent修改目标角色伤害的百分比加成、按finalPercent修改最终百分比加成；Disable时把两者清零还原。默认作用于Owner；可通过对象类型(全员/其他成员/1号位等)与是否敌方批量选择目标。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_AdjustAtk : AGlobalScriptBase, IMemoryPackable<GS_AdjustAtk>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_AdjustAtkFormatter : MemoryPackFormatter<GS_AdjustAtk>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_AdjustAtk value)
			{
				GS_AdjustAtk.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_AdjustAtk value)
			{
				GS_AdjustAtk.Deserialize(ref reader, ref value);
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
		public FlowOutput outEnable;

		[NonSerialized]
		public FlowOutput outDisable;

		static GS_AdjustAtk()
		{
			GS_AdjustAtk.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2072_default;
			__obf_state_2072_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_AdjustAtk>)(new GS_AdjustAtkFormatter()));
				goto IL_00b1;
			__obf_state_2072_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2072_2;
				}
				return;
			__obf_state_2072_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_AdjustAtk[]>)(new ArrayFormatter<GS_AdjustAtk>()));
				goto IL_0055;
			__obf_state_2072_0:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_AdjustAtk[]>())
				{
					goto __obf_state_2072_3;
				}
				goto IL_0055;
			__obf_state_2072_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_AdjustAtk>())
				{
					goto __obf_state_2072_1;
				}
				goto IL_00b1;
			__obf_state_2072_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_00b1:
				goto __obf_state_2072_0;
			IL_0055:
				goto __obf_state_2072_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_AdjustAtk? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_AdjustAtk? value)
		{
			int num = 7;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			int iD = default;
			int num2 = default;
			byte b2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 40:
					value._grouptag = grouptag;
					goto IL_035f;
				case 29:
					if (value != null)
					{
						goto IL_040c;
					}
					goto IL_0536;
				case 32:
					value = new GS_AdjustAtk();
					num = (MemoryPackSerializer.release ? 12 : 3);
					break;
				case 5:
					value._inputPortValues = inputPortValues;
					goto IL_0191;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 51;
						break;
					}
					goto IL_0496;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 31;
						break;
					}
					goto IL_0496;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 43;
						break;
					}
					goto IL_0496;
				case 23:
					value._inputPortValues = inputPortValues;
					goto IL_032b;
				case 41:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 45;
						break;
					}
					goto IL_0496;
				case 34:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 0:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_048a;
				case 10:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 41;
						break;
					}
					goto IL_0496;
				case 21:
					value._grouptag = grouptag;
					goto IL_048a;
				case 17:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 48;
						break;
					}
					goto IL_0496;
				case 28:
					if (6 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0191;
				case 51:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 50;
						break;
					}
					goto IL_0496;
				case 36:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_04a2;
				case 25:
					if (4 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0900;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0496;
				case 50:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 33;
						break;
					}
					goto IL_0496;
				case 20:
					if (7 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 18:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_04f4;
				case 53:
					if (5 <= b)
					{
						num = 1;
						break;
					}
					goto IL_021c;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_AdjustAtk)), ((b2)), ((b)));
					return;
				case 55:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_019d;
				case 42:
					num = ((b <= b2) ? 19 : 4);
					break;
				case 1:
					value._ID = iD;
					goto IL_021c;
				case 54:
					value.nodeIndex = num2;
					return;
				case 44:
					value._ID = iD;
					goto IL_065e;
				case 13:
					if (5 <= b)
					{
						num = 44;
						break;
					}
					goto IL_065e;
				case 39:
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
					goto IL_040c;
				case 22:
					value._name = text2;
					goto IL_04f4;
				case 3:
					if ((1) <= b)
					{
						num = 49;
						break;
					}
					goto IL_051e;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 16;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 46;
					break;
				case 48:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_0496;
				case 15:
					value.nodeIndex = num2;
					return;
				case 12:
					if ((1) <= b)
					{
						num = 24;
						break;
					}
					goto IL_0185;
				case 2:
					if (3 <= b)
					{
						num = 40;
						break;
					}
					goto IL_035f;
				case 30:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0536;
				case 19:
					num = ((value == null) ? 38 : 55);
					break;
				case 8:
					value._name = text2;
					goto IL_04a2;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 14;
						break;
					}
					goto IL_0496;
				case 33:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 26;
						break;
					}
					goto IL_0496;
				case 38:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_019d;
				case 49:
					value._UID = uID;
					goto IL_051e;
				case 35:
					if (6 <= b)
					{
						num = 23;
						break;
					}
					goto IL_032b;
				case 6:
					value._tag = text;
					goto IL_07c3;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 27;
						break;
					}
					goto IL_0496;
				case 52:
					num = ((value != null) ? 39 : 30);
					break;
				case 37:
					if (7 <= b)
					{
						num = 54;
						break;
					}
					return;
				case 46:
					b2 = (byte)num3;
					num = ((b == b2) ? 52 : 42);
					break;
				case 9:
					if (4 <= b)
					{
						num = 6;
						break;
					}
					goto IL_07c3;
				case 47:
					value._tag = text;
					goto IL_0900;
				case 24:
					value._UID = uID;
					goto IL_0185;
				case 16:
					value = null;
					return;
				case 43:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
						if (b != 7)
						{
						}
						goto IL_0496;
					}
					IL_040c:
					num = 34;
					break;
					IL_0900:
					num = 53;
					break;
					IL_07c3:
					num = 13;
					break;
					IL_0536:
					num = 32;
					break;
					IL_04a2:
					num = 0;
					break;
					IL_0496:
					num = 29;
					break;
					IL_0185:
					num = 36;
					break;
					IL_0191:
					num = 37;
					break;
					IL_051e:
					num = 18;
					break;
					IL_048a:
					num = 9;
					break;
					IL_065e:
					num = 35;
					break;
					IL_019d:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 11 : 17);
						break;
					}
					goto IL_0496;
					IL_035f:
					num = 25;
					break;
					IL_032b:
					num = 20;
					break;
					IL_021c:
					num = 28;
					break;
					IL_04f4:
					num = 2;
					break;
				}
			}
		}
	}
}
