namespace VGame.UniScript.Impl
{
	[Name("根据属性名改属性值", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("按attrName(格挡值/闪避值/会心值/破招值/攻击/抗压)修改目标对应属性的Add部分，值为attrValue；抗压额外触发一次HealGuard。默认作用于target(未连接时为Owner)；可通过对象类型(全员/其他成员/1号位等)与是否敌方批量选择目标(此时忽略target)。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_ModifyNumericByName : AGlobalScriptBase, IMemoryPackable<GS_ModifyNumericByName>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_ModifyNumericByNameFormatter : MemoryPackFormatter<GS_ModifyNumericByName>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ModifyNumericByName value)
			{
				GS_ModifyNumericByName.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_ModifyNumericByName value)
			{
				GS_ModifyNumericByName.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<string> attrName;

		[NonSerialized]
		public ValueInput<FP> attrValue;

		[NonSerialized]
		public ValueInput<Unit> target;

		[NonSerialized]
		public ValueInput<bool> isEnemy;

		[NonSerialized]
		public ValueInput<cfg.script.EOwnerType> ownerType;

		[NonSerialized]
		public FlowOutput output;

		static GS_ModifyNumericByName()
		{
			GS_ModifyNumericByName.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2122_default;
			__obf_state_2122_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2122_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ModifyNumericByName>)(new GS_ModifyNumericByNameFormatter()));
				goto IL_00b4;
			__obf_state_2122_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ModifyNumericByName[]>)(new ArrayFormatter<GS_ModifyNumericByName>()));
				goto IL_005b;
			__obf_state_2122_5:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ModifyNumericByName[]>())
				{
					goto __obf_state_2122_3;
				}
				goto IL_005b;
			__obf_state_2122_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ModifyNumericByName>())
				{
					goto __obf_state_2122_4;
				}
				goto IL_00b4;
			__obf_state_2122_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2122_2;
					}
					return;
				}
			IL_00b4:
				goto __obf_state_2122_5;
			IL_005b:
				goto __obf_state_2122_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ModifyNumericByName? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_ModifyNumericByName? value)
		{
			int num = 49;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			byte b = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 45:
					num = ((value != null) ? 17 : 55);
					break;
				case 33:
					value._tag = text2;
					goto IL_025e;
				case 17:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_0871;
				case 43:
					if (6 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0464;
				case 27:
					value._grouptag = grouptag;
					goto IL_0299;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_01a2;
				case 30:
					value._inputPortValues = inputPortValues;
					goto IL_067d;
				case 35:
					value._name = text;
					goto IL_08d4;
				case 13:
					value._UID = uID;
					goto IL_076a;
				case 28:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 44;
						break;
					}
					goto IL_01a2;
				case 36:
					value._name = text;
					goto IL_08b5;
				case 18:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_07ff;
				case 9:
					if (7 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 1:
					value._ID = iD;
					goto IL_0328;
				case 53:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 21;
						break;
					}
					goto IL_01a2;
				case 12:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_01a2;
				case 5:
					value._UID = uID;
					goto IL_037b;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 20;
						break;
					}
					goto IL_01a2;
				case 0:
					num = ((b <= b2) ? 45 : 25);
					break;
				case 23:
					if (3 <= b)
					{
						num = 16;
						break;
					}
					goto IL_018a;
				case 7:
					value.nodeIndex = num3;
					return;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 54;
						break;
					}
					goto IL_01a2;
				case 25:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_ModifyNumericByName)), ((b2)), ((b)));
					return;
				case 51:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 28;
						break;
					}
					goto IL_01a2;
				case 52:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_026a;
				case 21:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 10;
						break;
					}
					goto IL_01a2;
				case 41:
					num = ((value == null) ? 2 : 52);
					break;
				case 46:
					if ((1) <= b)
					{
						num = 13;
						break;
					}
					goto IL_076a;
				case 40:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 26;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 29;
					break;
				case 37:
					if (7 <= b)
					{
						num = 7;
						break;
					}
					return;
				case 54:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 53;
						break;
					}
					goto IL_01a2;
				case 22:
					value._inputPortValues = inputPortValues;
					goto IL_0464;
				case 38:
					if (4 <= b)
					{
						num = 33;
						break;
					}
					goto IL_025e;
				case 48:
					if (5 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0328;
				case 2:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_087c;
				case 55:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num3 = 0;
					goto IL_0871;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 4;
						break;
					}
					goto IL_01a2;
				case 16:
					value._grouptag = grouptag;
					goto IL_018a;
				case 26:
					value = null;
					return;
				case 32:
					value._tag = text2;
					goto IL_02bd;
				case 31:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 51;
						break;
					}
					goto IL_01a2;
				case 42:
					value = new GS_ModifyNumericByName();
					num = ((!MemoryPackSerializer.release) ? 46 : 50);
					break;
				case 34:
					if (2 <= b)
					{
						num = 35;
						break;
					}
					goto IL_08d4;
				case 3:
					if (6 <= b)
					{
						num = 30;
						break;
					}
					goto IL_067d;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_01a2;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 14;
						break;
					}
					goto IL_01a2;
				case 15:
					value.nodeIndex = num3;
					return;
				case 19:
					if (value != null)
					{
						goto IL_026a;
					}
					goto IL_087c;
				case 50:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_037b;
				case 24:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0299;
				case 39:
					if (2 <= b)
					{
						num = 36;
						break;
					}
					goto IL_08b5;
				case 29:
					b2 = (byte)num2;
					num = ((b == b2) ? 41 : 0);
					break;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 47;
						break;
					}
					goto IL_01a2;
				case 8:
					if (4 <= b)
					{
						num = 32;
						break;
					}
					goto IL_02bd;
				case 6:
					{
						value._ID = iD;
						goto IL_07ff;
					}
					IL_01a2:
					num = 19;
					break;
					IL_0464:
					num = 37;
					break;
					IL_037b:
					num = 34;
					break;
					IL_0871:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 11 : 12);
						break;
					}
					goto IL_01a2;
					IL_0328:
					num = 3;
					break;
					IL_02bd:
					num = 48;
					break;
					IL_087c:
					num = 42;
					break;
					IL_025e:
					num = 18;
					break;
					IL_07ff:
					num = 43;
					break;
					IL_08b5:
					num = 23;
					break;
					IL_076a:
					num = 39;
					break;
					IL_08d4:
					num = 24;
					break;
					IL_067d:
					num = 9;
					break;
					IL_026a:
					num = 40;
					break;
					IL_0299:
					num = 8;
					break;
					IL_018a:
					num = 38;
					break;
				}
			}
		}
	}
}
