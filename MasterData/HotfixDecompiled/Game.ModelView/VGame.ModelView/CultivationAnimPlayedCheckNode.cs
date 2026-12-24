namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("养成动画播放查询", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("151b23", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class CultivationAnimPlayedCheckNode : TriggerNode, IMemoryPackable<CultivationAnimPlayedCheckNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CultivationAnimPlayedCheckNodeFormatter : MemoryPackFormatter<CultivationAnimPlayedCheckNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CultivationAnimPlayedCheckNode value)
			{
				CultivationAnimPlayedCheckNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CultivationAnimPlayedCheckNode value)
			{
				CultivationAnimPlayedCheckNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("characterIP")]
		[MemoryPackOrder(1)]
		[Game.Base.UniScript.CanvasCore.Design.Name("角色IP", 0)]
		public IPCharacterEnum characterIP;

		[fsSerializeAs("matchMode")]
		[MemoryPackOrder(2)]
		[Game.Base.UniScript.CanvasCore.Design.Name("匹配模式", 0)]
		public ECultivationAnimVariantMatchMode matchMode = (ECultivationAnimVariantMatchMode)(1);

		[fsSerializeAs("variants")]
		[MemoryPackOrder(3)]
		[Game.Base.UniScript.CanvasCore.Design.Name("动画列表", 0)]
		public List<ECultivationAnimVariant> variants = new List<ECultivationAnimVariant>();

		[NonSerialized]
		public FlowOutput playedOutput;

		[NonSerialized]
		public FlowOutput notPlayedOutput;

		static CultivationAnimPlayedCheckNode()
		{
			CultivationAnimPlayedCheckNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_906_default;
			__obf_state_906_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IPCharacterEnum>)(new UnmanagedFormatter<IPCharacterEnum>()));
				goto IL_0049;
			__obf_state_906_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_906_0;
				}
				goto IL_0161;
			__obf_state_906_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<ECultivationAnimVariant>>)(new ListFormatter<ECultivationAnimVariant>()));
				goto IL_00d0;
			__obf_state_906_12:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CultivationAnimPlayedCheckNode>)(new CultivationAnimPlayedCheckNodeFormatter()));
				goto IL_012c;
			__obf_state_906_2:
				if (!MemoryPackFormatterProvider.IsRegistered<ECultivationAnimVariantMatchMode>())
				{
					goto __obf_state_906_5;
				}
				goto IL_0121;
			__obf_state_906_10:
				if (!MemoryPackFormatterProvider.IsRegistered<CultivationAnimPlayedCheckNode[]>())
				{
					goto __obf_state_906_3;
				}
				goto IL_016c;
			__obf_state_906_4:
				if (!MemoryPackFormatterProvider.IsRegistered<IPCharacterEnum>())
				{
					goto __obf_state_906_9;
				}
				goto IL_0049;
			__obf_state_906_8:
				if (!MemoryPackFormatterProvider.IsRegistered<List<ECultivationAnimVariant>>())
				{
					goto __obf_state_906_7;
				}
				goto IL_00d0;
			__obf_state_906_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ECultivationAnimVariantMatchMode>)(new UnmanagedFormatter<ECultivationAnimVariantMatchMode>()));
				goto IL_0121;
			__obf_state_906_11:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ECultivationAnimVariant>)(new UnmanagedFormatter<ECultivationAnimVariant>()));
				return;
			__obf_state_906_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CultivationAnimPlayedCheckNode>())
				{
					goto __obf_state_906_12;
				}
				goto IL_012c;
			__obf_state_906_6:
				if (!MemoryPackFormatterProvider.IsRegistered<ECultivationAnimVariant>())
				{
					goto __obf_state_906_11;
				}
				return;
			__obf_state_906_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CultivationAnimPlayedCheckNode[]>)(new ArrayFormatter<CultivationAnimPlayedCheckNode>()));
				goto IL_016c;
			__obf_state_906_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					goto IL_0161;
				}
			IL_00d0:
				goto __obf_state_906_6;
			IL_0049:
				goto __obf_state_906_2;
			IL_0161:
				goto __obf_state_906_4;
			IL_016c:
				goto __obf_state_906_1;
			IL_0121:
				goto __obf_state_906_8;
			IL_012c:
				goto __obf_state_906_10;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CultivationAnimPlayedCheckNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (10) : (10));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.characterIP, in value.matchMode);
			writer.WriteValue(in value.variants);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CultivationAnimPlayedCheckNode? value)
		{
			int num = 67;
			ECultivationAnimVariantMatchMode eCultivationAnimVariantMatchMode = default;
			byte b = default;
			List<ECultivationAnimVariant> list = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			IPCharacterEnum iPCharacterEnum = default;
			int num2 = default;
			byte b2 = default;
			int num4 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECultivationAnimVariantMatchMode>(out *(ECultivationAnimVariantMatchMode*)((UIntPtr)(&eCultivationAnimVariantMatchMode)));
					if (b != 8)
					{
						num = 15;
						break;
					}
					goto IL_0c27;
				case 71:
					value.variants = list;
					goto IL_08ac;
				case 25:
					if (5 <= b)
					{
						num = 16;
						break;
					}
					goto IL_031a;
				case 14:
					if (6 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0616;
				case 56:
					if (value != null)
					{
						goto IL_035c;
					}
					goto IL_03e7;
				case 72:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					iPCharacterEnum = (IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0));
					eCultivationAnimVariantMatchMode = (ECultivationAnimVariantMatchMode)(0);
					list = null;
					num2 = 0;
					goto IL_0234;
				case 12:
					if (9 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0b4b;
				case 32:
					if (10 <= b)
					{
						num = 45;
						break;
					}
					return;
				case 39:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 19;
						break;
					}
					goto IL_0c27;
				case 65:
					if (2 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0b0d;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 0 : 58);
					}
					else
					{
						num = 9;
					}
					break;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<ECultivationAnimVariant>?*)((UIntPtr)(&list)));
					if (b != 9)
					{
						num = 46;
						break;
					}
					goto IL_0c27;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 33;
						break;
					}
					goto IL_0c27;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&iPCharacterEnum)));
					if (b != 7)
					{
						num = 4;
						break;
					}
					goto IL_0c27;
				case 26:
					value._grouptag = grouptag;
					goto IL_088d;
				case 70:
					value.matchMode = eCultivationAnimVariantMatchMode;
					goto IL_0c42;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&iPCharacterEnum)));
					if (b != 7)
					{
						num = 43;
						break;
					}
					goto IL_0c27;
				case 21:
					value.matchMode = eCultivationAnimVariantMatchMode;
					goto IL_01b2;
				case 73:
					b2 = (byte)num4;
					num = ((b != b2) ? 57 : 49);
					break;
				case 19:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 1;
						break;
					}
					goto IL_0c27;
				case 0:
					num3 = 10;
					goto IL_0cce;
				case 3:
					value._name = text2;
					goto IL_0b0d;
				case 44:
					num = ((value != null) ? 60 : 72);
					break;
				case 35:
					value._tag = text;
					goto IL_04b2;
				case 7:
					value._UID = uID;
					goto IL_0881;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					ExprUtility.Add((-201418147), (201418157));
					goto IL_0c27;
				case 5:
					value._UID = uID;
					goto IL_0cb6;
				case 38:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0cb6;
				case 61:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 69;
						break;
					}
					goto IL_0c27;
				case 29:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.characterIP = iPCharacterEnum;
					value.matchMode = eCultivationAnimVariantMatchMode;
					value.variants = list;
					value.nodeIndex = num2;
					return;
				case 31:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 61;
						break;
					}
					goto IL_0c27;
				case 50:
					if (8 <= b)
					{
						num = 70;
						break;
					}
					goto IL_0c42;
				case 62:
					if (4 <= b)
					{
						num = 64;
						break;
					}
					goto IL_030e;
				case 68:
					value._ID = iD;
					goto IL_0bab;
				case 42:
					value.characterIP = iPCharacterEnum;
					goto IL_0302;
				case 40:
					if (8 <= b)
					{
						num = 21;
						break;
					}
					goto IL_01b2;
				case 6:
					if (4 <= b)
					{
						num = 35;
						break;
					}
					goto IL_04b2;
				case 9:
					value = null;
					return;
				case 58:
					num3 = 10;
					goto IL_0cce;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 18;
						break;
					}
					goto IL_0c27;
				case 57:
					num = ((b <= b2) ? 44 : 75);
					break;
				case 41:
					if (5 <= b)
					{
						num = 68;
						break;
					}
					goto IL_0bab;
				case 63:
					value.characterIP = iPCharacterEnum;
					goto IL_0350;
				case 28:
					value = new CultivationAnimPlayedCheckNode();
					num = (MemoryPackSerializer.release ? 38 : 22);
					break;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<ECultivationAnimVariant>?*)((UIntPtr)(&list)));
					if (b != 9)
					{
						num = 66;
						break;
					}
					goto IL_0c27;
				case 48:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					iPCharacterEnum = value.characterIP;
					eCultivationAnimVariantMatchMode = value.matchMode;
					list = value.variants;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&iPCharacterEnum)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECultivationAnimVariantMatchMode>(out *(ECultivationAnimVariantMatchMode*)((UIntPtr)(&eCultivationAnimVariantMatchMode)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<ECultivationAnimVariant>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_035c;
				case 37:
					if (3 <= b)
					{
						num = 26;
						break;
					}
					goto IL_088d;
				case 53:
					value.variants = list;
					goto IL_0b4b;
				case 24:
					if (7 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0302;
				case 34:
					value._inputPortValues = inputPortValues;
					goto IL_049a;
				case 69:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 10;
						break;
					}
					goto IL_0c27;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 27;
						break;
					}
					goto IL_0c27;
				case 59:
					value._name = text2;
					goto IL_044b;
				case 22:
					if ((1) <= b)
					{
						num = 7;
						break;
					}
					goto IL_0881;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 54;
						break;
					}
					goto IL_0c27;
				case 51:
					value._inputPortValues = inputPortValues;
					goto IL_0616;
				case 45:
					value.nodeIndex = num2;
					return;
				case 75:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CultivationAnimPlayedCheckNode)), ((b2)), ((b)));
					return;
				case 52:
					if (10 <= b)
					{
						num = 36;
						break;
					}
					return;
				case 16:
					value._ID = iD;
					goto IL_031a;
				case 49:
					num = ((value == null) ? 74 : 48);
					break;
				case 74:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum, ECultivationAnimVariantMatchMode>(out *(IPCharacterEnum*)((UIntPtr)(&iPCharacterEnum)), out *(ECultivationAnimVariantMatchMode*)((UIntPtr)(&eCultivationAnimVariantMatchMode)));
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<ECultivationAnimVariant>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_03e7;
				case 13:
					if (2 <= b)
					{
						num = 59;
						break;
					}
					goto IL_044b;
				case 11:
					if (9 <= b)
					{
						num = 71;
						break;
					}
					goto IL_08ac;
				case 30:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_0c27;
				case 60:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					iPCharacterEnum = value.characterIP;
					eCultivationAnimVariantMatchMode = value.matchMode;
					list = value.variants;
					num2 = value.nodeIndex;
					goto IL_0234;
				case 20:
					value._grouptag = grouptag;
					goto IL_0b2f;
				case 17:
					if (6 <= b)
					{
						num = 34;
						break;
					}
					goto IL_049a;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECultivationAnimVariantMatchMode>(out *(ECultivationAnimVariantMatchMode*)((UIntPtr)(&eCultivationAnimVariantMatchMode)));
					if (b != 8)
					{
						num = 47;
						break;
					}
					goto IL_0c27;
				case 8:
					if (7 <= b)
					{
						num = 63;
						break;
					}
					goto IL_0350;
				case 23:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0b2f;
				case 1:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 55;
						break;
					}
					goto IL_0c27;
				case 2:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 39;
						break;
					}
					goto IL_0c27;
				case 36:
					value.nodeIndex = num2;
					return;
				case 64:
					value._tag = text;
					goto IL_030e;
				case 66:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
						if (b != 10)
						{
						}
						goto IL_0c27;
					}
					IL_0cce:
					num4 = num3;
					num = 73;
					break;
					IL_0c27:
					num = 56;
					break;
					IL_0b4b:
					num = 32;
					break;
					IL_0b2f:
					num = 6;
					break;
					IL_01b2:
					num = 11;
					break;
					IL_0234:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 30 : 2);
						break;
					}
					goto IL_0c27;
					IL_0c42:
					num = 12;
					break;
					IL_044b:
					num = 23;
					break;
					IL_088d:
					num = 62;
					break;
					IL_049a:
					num = 24;
					break;
					IL_031a:
					num = 14;
					break;
					IL_08ac:
					num = 52;
					break;
					IL_0350:
					num = 40;
					break;
					IL_035c:
					num = 29;
					break;
					IL_03e7:
					num = 28;
					break;
					IL_0302:
					num = 50;
					break;
					IL_0bab:
					num = 17;
					break;
					IL_030e:
					num = 41;
					break;
					IL_0b0d:
					num = 37;
					break;
					IL_0616:
					num = 8;
					break;
					IL_0cb6:
					num = 65;
					break;
					IL_0881:
					num = 13;
					break;
					IL_04b2:
					num = 25;
					break;
				}
			}
		}
	}
}
