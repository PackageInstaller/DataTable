namespace VGame.UniScript.Impl
{
	[Name("根据属性名改属性值", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("按attrName(格挡值/闪避值/会心值/破招值/攻击/抗压)修改目标对应属性的Add部分，值为attrValue；抗压额外触发一次HealGuard。默认作用于addTarget(未连接时为Owner)；可通过对象类型(全员/其他成员/1号位等)与是否敌方批量选择目标(此时忽略addTarget)。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_ModifyAttrByName : AGlobalScriptBase, IMemoryPackable<GS_ModifyAttrByName>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_ModifyAttrByNameFormatter : MemoryPackFormatter<GS_ModifyAttrByName>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ModifyAttrByName value)
			{
				GS_ModifyAttrByName.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_ModifyAttrByName value)
			{
				GS_ModifyAttrByName.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<string> attrName;

		[NonSerialized]
		public ValueInput<FP> attrValue;

		[NonSerialized]
		public ValueInput<Unit> addTarget;

		[NonSerialized]
		public ValueInput<bool> isEnemy;

		[NonSerialized]
		public ValueInput<cfg.script.EOwnerType> ownerType;

		[NonSerialized]
		public FlowOutput output;

		static GS_ModifyAttrByName()
		{
			GS_ModifyAttrByName.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2121_default;
			__obf_state_2121_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2121_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ModifyAttrByName>())
				{
					goto __obf_state_2121_3;
				}
				goto IL_009e;
			__obf_state_2121_5:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ModifyAttrByName[]>())
				{
					goto __obf_state_2121_1;
				}
				goto IL_005e;
			__obf_state_2121_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ModifyAttrByName>)(new GS_ModifyAttrByNameFormatter()));
				goto IL_009e;
			__obf_state_2121_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ModifyAttrByName[]>)(new ArrayFormatter<GS_ModifyAttrByName>()));
				goto IL_005e;
			__obf_state_2121_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2121_0;
					}
					return;
				}
			IL_009e:
				goto __obf_state_2121_5;
			IL_005e:
				goto __obf_state_2121_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ModifyAttrByName? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_ModifyAttrByName? value)
		{
			int num = 53;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 54:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0514;
				case 40:
					if (value == null)
					{
						goto IL_040c;
					}
					goto IL_0514;
				case 48:
					value._inputPortValues = inputPortValues;
					goto IL_030a;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_0359;
				case 32:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 35;
						break;
					}
					goto IL_0359;
				case 21:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_ModifyAttrByName)), ((b2)), ((b)));
					return;
				case 42:
					value = null;
					return;
				case 43:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_0359;
				case 23:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0474;
				case 34:
					if (5 <= b)
					{
						num = 17;
						break;
					}
					goto IL_08b7;
				case 25:
					value._inputPortValues = inputPortValues;
					goto IL_0875;
				case 7:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num3 = 0;
					goto IL_02be;
				case 10:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 43;
						break;
					}
					goto IL_0359;
				case 12:
					if (7 <= b)
					{
						num = 11;
						break;
					}
					return;
				case 41:
					if (2 <= b)
					{
						num = 6;
						break;
					}
					goto IL_070f;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 39;
						break;
					}
					goto IL_0359;
				case 14:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 0:
					value.nodeIndex = num3;
					return;
				case 36:
					num = ((value == null) ? 7 : 22);
					break;
				case 45:
					value._ID = iD;
					goto IL_079b;
				case 4:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 32;
						break;
					}
					goto IL_0359;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 55;
						break;
					}
					goto IL_0359;
				case 2:
					value._UID = uID;
					goto IL_052c;
				case 15:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 1;
						break;
					}
					goto IL_078f;
				case 18:
					value = new GS_ModifyAttrByName();
					num = (MemoryPackSerializer.release ? 24 : 13);
					break;
				case 8:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 28;
						break;
					}
					goto IL_0359;
				case 5:
					if (3 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0198;
				case 19:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 50;
						break;
					}
					goto IL_0359;
				case 33:
					value._name = text2;
					goto IL_0474;
				case 27:
					value._UID = uID;
					goto IL_03c4;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_0359;
				case 44:
					if (6 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0875;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 38;
						break;
					}
					goto IL_0359;
				case 30:
					if (6 <= b)
					{
						num = 48;
						break;
					}
					goto IL_030a;
				case 26:
					if (4 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0902;
				case 3:
					num = ((value == null) ? 52 : 54);
					break;
				case 1:
					value._tag = text;
					goto IL_078f;
				case 22:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_02be;
				case 20:
					num = ((b <= b2) ? 36 : 21);
					break;
				case 35:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 19;
						break;
					}
					goto IL_0359;
				case 31:
					b2 = (byte)num2;
					num = ((b != b2) ? 20 : 3);
					break;
				case 17:
					value._ID = iD;
					goto IL_08b7;
				case 24:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					goto IL_052c;
				case 52:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_040c;
				case 47:
					value._grouptag = grouptag;
					goto IL_048c;
				case 13:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 27;
						break;
					}
					goto IL_03c4;
				case 29:
					if (7 <= b)
					{
						num = 0;
						break;
					}
					return;
				case 11:
					value.nodeIndex = num3;
					return;
				case 28:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 16;
						break;
					}
					goto IL_0359;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 51;
						break;
					}
					goto IL_0359;
				case 6:
					value._name = text2;
					goto IL_070f;
				case 37:
					if (5 <= b)
					{
						num = 45;
						break;
					}
					goto IL_079b;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 42;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 7 : 7);
					num = 31;
					break;
				case 46:
					if (3 <= b)
					{
						num = 47;
						break;
					}
					goto IL_048c;
				case 9:
					value._tag = text;
					goto IL_0902;
				case 49:
					{
						value._grouptag = grouptag;
						goto IL_0198;
					}
					IL_079b:
					num = 44;
					break;
					IL_048c:
					num = 15;
					break;
					IL_070f:
					num = 5;
					break;
					IL_0514:
					num = 14;
					break;
					IL_02be:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 10 : 4);
						break;
					}
					goto IL_0359;
					IL_0359:
					num = 40;
					break;
					IL_0902:
					num = 37;
					break;
					IL_030a:
					num = 29;
					break;
					IL_03c4:
					num = 23;
					break;
					IL_0875:
					num = 12;
					break;
					IL_0198:
					num = 26;
					break;
					IL_08b7:
					num = 30;
					break;
					IL_040c:
					num = 18;
					break;
					IL_078f:
					num = 34;
					break;
					IL_052c:
					num = 41;
					break;
					IL_0474:
					num = 46;
					break;
				}
			}
		}
	}
}
