namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("标记养成动画已播放", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("151b23", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class CultivationAnimMarkPlayedNode : TriggerNode, IMemoryPackable<CultivationAnimMarkPlayedNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CultivationAnimMarkPlayedNodeFormatter : MemoryPackFormatter<CultivationAnimMarkPlayedNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CultivationAnimMarkPlayedNode value)
			{
				CultivationAnimMarkPlayedNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CultivationAnimMarkPlayedNode value)
			{
				CultivationAnimMarkPlayedNode.Deserialize(ref reader, ref value);
			}
		}

		[HideInInspector]
		[fsSerializeAs("animState")]
		[MemoryPackOrder(1)]
		public ECultivationAnimState animState = (ECultivationAnimState)3;

		[HideInInspector]
		[fsSerializeAs("characterID")]
		[MemoryPackOrder(2)]
		public int characterID = 10005000;

		[HideInInspector]
		[fsSerializeAs("skipNextCharacterAnimStateClear")]
		[MemoryPackOrder(3)]
		public bool skipNextCharacterAnimStateClear;

		static CultivationAnimMarkPlayedNode()
		{
			CultivationAnimMarkPlayedNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_905_default;
			__obf_state_905_4:
				if (!MemoryPackFormatterProvider.IsRegistered<ECultivationAnimState>())
				{
					goto __obf_state_905_3;
				}
				return;
			__obf_state_905_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CultivationAnimMarkPlayedNode[]>)(new ArrayFormatter<CultivationAnimMarkPlayedNode>()));
				goto IL_008a;
			__obf_state_905_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CultivationAnimMarkPlayedNode>())
				{
					goto __obf_state_905_7;
				}
				goto IL_0095;
			__obf_state_905_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_905_6;
				}
				goto IL_00e1;
			__obf_state_905_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00e1;
			__obf_state_905_5:
				if (!MemoryPackFormatterProvider.IsRegistered<CultivationAnimMarkPlayedNode[]>())
				{
					goto __obf_state_905_1;
				}
				goto IL_008a;
			__obf_state_905_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CultivationAnimMarkPlayedNode>)(new CultivationAnimMarkPlayedNodeFormatter()));
				goto IL_0095;
			__obf_state_905_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ECultivationAnimState>)(new UnmanagedFormatter<ECultivationAnimState>()));
					return;
				}
			IL_008a:
				goto __obf_state_905_0;
			IL_00e1:
				goto __obf_state_905_4;
			IL_0095:
				goto __obf_state_905_5;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CultivationAnimMarkPlayedNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.animState, in value.characterID, in value.skipNextCharacterAnimStateClear, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CultivationAnimMarkPlayedNode? value)
		{
			int num = 68;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			int num2 = default;
			int num3 = default;
			int iD = default;
			ECultivationAnimState eCultivationAnimState = default;
			bool flag = default;
			byte b2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			int num4 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 45:
					value._inputPortValues = inputPortValues;
					goto IL_050a;
				case 10:
					value._UID = uID;
					goto IL_078f;
				case 47:
					if (2 <= b)
					{
						num = 14;
						break;
					}
					goto IL_05f8;
				case 1:
					num5 = 10;
					goto IL_0cec;
				case 27:
					if (7 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0732;
				case 31:
					value._tag = text;
					goto IL_0a5e;
				case 37:
					value.characterID = num2;
					goto IL_07df;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 73;
						break;
					}
					goto IL_0364;
				case 38:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 4;
						break;
					}
					goto IL_0364;
				case 50:
					value = new CultivationAnimMarkPlayedNode();
					num = (MemoryPackSerializer.release ? 43 : 75);
					break;
				case 42:
					value.nodeIndex = num3;
					return;
				case 59:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.animState = eCultivationAnimState;
					value.characterID = num2;
					value.skipNextCharacterAnimStateClear = flag;
					value.nodeIndex = num3;
					return;
				case 49:
					if (4 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0203;
				case 3:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 46;
						break;
					}
					return;
				case 60:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CultivationAnimMarkPlayedNode)), ((b2)), ((b)));
					return;
				case 34:
					if (value != null)
					{
						goto IL_05b8;
					}
					goto IL_07d3;
				case 23:
					if (6 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0773;
				case 44:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 63;
						break;
					}
					goto IL_0364;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 10;
					goto IL_0364;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 1 : 5);
					}
					else
					{
						num = 67;
					}
					break;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 41;
						break;
					}
					goto IL_0364;
				case 15:
					value._tag = text;
					goto IL_0203;
				case 25:
					value.skipNextCharacterAnimStateClear = flag;
					goto IL_0c7f;
				case 4:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 2;
						break;
					}
					goto IL_0364;
				case 56:
					if (10 <= b)
					{
						num = 42;
						break;
					}
					return;
				case 73:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECultivationAnimState>(out *(ECultivationAnimState*)((UIntPtr)(&eCultivationAnimState)));
					if (b != 7)
					{
						num = 40;
						break;
					}
					goto IL_0364;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
						num = 24;
						break;
					}
					goto IL_0364;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 9)
					{
						num = 11;
						break;
					}
					goto IL_0364;
				case 57:
					if (9 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0290;
				case 67:
					value = null;
					return;
				case 0:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_01c3;
				case 52:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 19;
						break;
					}
					goto IL_0364;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECultivationAnimState>(out *(ECultivationAnimState*)((UIntPtr)(&eCultivationAnimState)));
					if (b != 7)
					{
						num = 16;
						break;
					}
					goto IL_0364;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
					}
					goto IL_0364;
				case 33:
					value._ID = iD;
					goto IL_01c3;
				case 65:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 8;
						break;
					}
					goto IL_0364;
				case 17:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					eCultivationAnimState = value.animState;
					num2 = value.characterID;
					flag = value.skipNextCharacterAnimStateClear;
					num3 = value.nodeIndex;
					goto IL_0304;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
						num = 32;
						break;
					}
					goto IL_0364;
				case 7:
					value._name = text2;
					goto IL_0370;
				case 5:
					num5 = 10;
					goto IL_0cec;
				case 69:
					num = ((value != null) ? 54 : 48);
					break;
				case 70:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0370;
				case 43:
					if ((1) <= b)
					{
						num = 10;
						break;
					}
					goto IL_078f;
				case 58:
					value._grouptag = grouptag;
					goto IL_02ca;
				case 63:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 52;
						break;
					}
					goto IL_0364;
				case 21:
					value.animState = eCultivationAnimState;
					goto IL_0732;
				case 9:
					value._grouptag = grouptag;
					goto IL_01cf;
				case 54:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					eCultivationAnimState = value.animState;
					num2 = value.characterID;
					flag = value.skipNextCharacterAnimStateClear;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECultivationAnimState>(out *(ECultivationAnimState*)((UIntPtr)(&eCultivationAnimState)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_05b8;
				case 75:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 20;
						break;
					}
					goto IL_0c67;
				case 71:
					if (9 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0c7f;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 62;
						break;
					}
					goto IL_0364;
				case 66:
					value._ID = iD;
					goto IL_0284;
				case 48:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ECultivationAnimState, int, bool, int>(out *(ECultivationAnimState*)((UIntPtr)(&eCultivationAnimState)), out *(int*)((UIntPtr)(&num2)), out *(bool*)((UIntPtr)(&flag)), out *(int*)((UIntPtr)(&num3)));
					goto IL_07d3;
				case 55:
					num = ((value != null) ? 17 : 6);
					break;
				case 53:
					if (3 <= b)
					{
						num = 58;
						break;
					}
					goto IL_02ca;
				case 64:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_01cf;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 13;
						break;
					}
					goto IL_0364;
				case 46:
					value.nodeIndex = num3;
					return;
				case 29:
					value.characterID = num2;
					goto IL_0813;
				case 35:
					value.skipNextCharacterAnimStateClear = flag;
					goto IL_0290;
				case 51:
					if (8 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0813;
				case 74:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 31;
						break;
					}
					goto IL_0a5e;
				case 28:
					b2 = (byte)num4;
					num = ((b == b2) ? 69 : 22);
					break;
				case 22:
					num = ((b > b2) ? 60 : 55);
					break;
				case 30:
					if (6 <= b)
					{
						num = 45;
						break;
					}
					goto IL_050a;
				case 20:
					value._UID = uID;
					goto IL_0c67;
				case 72:
					value.animState = eCultivationAnimState;
					goto IL_0278;
				case 8:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 38;
						break;
					}
					goto IL_0364;
				case 14:
					value._name = text2;
					goto IL_05f8;
				case 6:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					eCultivationAnimState = (ECultivationAnimState)(0);
					num2 = 0;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0304;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 9)
					{
						num = 61;
						break;
					}
					goto IL_0364;
				case 26:
					if (5 <= b)
					{
						num = 66;
						break;
					}
					goto IL_0284;
				case 19:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 12;
						break;
					}
					goto IL_0364;
				case 36:
					if (8 <= b)
					{
						num = 37;
						break;
					}
					goto IL_07df;
				case 18:
					if (7 <= b)
					{
						num = 72;
						break;
					}
					goto IL_0278;
				case 39:
					{
						value._inputPortValues = inputPortValues;
						goto IL_0773;
					}
					IL_0364:
					num = 34;
					break;
					IL_0c7f:
					num = 56;
					break;
					IL_0278:
					num = 36;
					break;
					IL_07df:
					num = 71;
					break;
					IL_0a5e:
					num = 0;
					break;
					IL_0813:
					num = 57;
					break;
					IL_0732:
					num = 51;
					break;
					IL_0284:
					num = 23;
					break;
					IL_0773:
					num = 27;
					break;
					IL_0c67:
					num = 70;
					break;
					IL_01cf:
					num = 74;
					break;
					IL_05b8:
					num = 59;
					break;
					IL_02ca:
					num = 49;
					break;
					IL_07d3:
					num = 50;
					break;
					IL_0cec:
					num4 = num5;
					num = 28;
					break;
					IL_0370:
					num = 64;
					break;
					IL_0304:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 65 : 44);
						break;
					}
					goto IL_0364;
					IL_0203:
					num = 26;
					break;
					IL_050a:
					num = 18;
					break;
					IL_05f8:
					num = 53;
					break;
					IL_01c3:
					num = 30;
					break;
					IL_0290:
					num = 3;
					break;
					IL_078f:
					num = 47;
					break;
				}
			}
		}
	}
}
