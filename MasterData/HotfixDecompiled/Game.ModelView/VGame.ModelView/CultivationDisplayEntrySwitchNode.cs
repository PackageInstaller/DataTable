namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("养成入场全局或单人Cutscene选择", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("151b23", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class CultivationDisplayEntrySwitchNode : TriggerNode, IMemoryPackable<CultivationDisplayEntrySwitchNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CultivationDisplayEntrySwitchNodeFormatter : MemoryPackFormatter<CultivationDisplayEntrySwitchNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CultivationDisplayEntrySwitchNode value)
			{
				CultivationDisplayEntrySwitchNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CultivationDisplayEntrySwitchNode value)
			{
				CultivationDisplayEntrySwitchNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("characterNum")]
		[Game.Base.UniScript.CanvasCore.Design.Name("可交互角色数量", 0)]
		[MemoryPackOrder(0)]
		public int characterNum = ExprUtility.Add((2018297415), (-2018297411));

		[NonSerialized]
		public FlowOutput globalCamOutput;

		static CultivationDisplayEntrySwitchNode()
		{
			CultivationDisplayEntrySwitchNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_907_default;
			__obf_state_907_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_907_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CultivationDisplayEntrySwitchNode>())
				{
					goto __obf_state_907_4;
				}
				goto IL_003f;
			__obf_state_907_3:
				if (!MemoryPackFormatterProvider.IsRegistered<CultivationDisplayEntrySwitchNode[]>())
				{
					goto __obf_state_907_0;
				}
				goto IL_006b;
			__obf_state_907_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CultivationDisplayEntrySwitchNode[]>)(new ArrayFormatter<CultivationDisplayEntrySwitchNode>()));
				goto IL_006b;
			__obf_state_907_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_907_5;
				}
				return;
			__obf_state_907_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CultivationDisplayEntrySwitchNode>)(new CultivationDisplayEntrySwitchNodeFormatter()));
					goto IL_003f;
				}
			IL_003f:
				goto __obf_state_907_3;
			IL_006b:
				goto __obf_state_907_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CultivationDisplayEntrySwitchNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.characterNum, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CultivationDisplayEntrySwitchNode? value)
		{
			int num = 44;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			int num3 = default;
			byte b = default;
			int num4 = default;
			byte b2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&num3)));
					goto IL_062c;
				case 60:
					value.nodeIndex = num3;
					return;
				case 45:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 30;
						break;
					}
					goto IL_04c6;
				case 46:
					value._name = text2;
					goto IL_028a;
				case 37:
					num = ((value != null) ? 29 : 54);
					break;
				case 32:
					value._grouptag = grouptag;
					goto IL_01bf;
				case 59:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 35;
						break;
					}
					goto IL_04c6;
				case 8:
					if (2 <= b)
					{
						num = 46;
						break;
					}
					goto IL_028a;
				case 5:
					if (7 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0378;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 31;
						break;
					}
					goto IL_04c6;
				case 53:
					value._tag = text;
					goto IL_0a39;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
						num = 7;
						break;
					}
					goto IL_04c6;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num4 = (MemoryPackSerializer.release ? 8 : 8);
						num = 56;
					}
					else
					{
						num = 39;
					}
					break;
				case 48:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0272;
				case 61:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CultivationDisplayEntrySwitchNode)), ((b2)), ((b)));
					return;
				case 58:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 0;
						break;
					}
					goto IL_07af;
				case 4:
					if (8 <= b)
					{
						num = 60;
						break;
					}
					return;
				case 0:
					value._UID = uID;
					goto IL_07af;
				case 12:
					if (6 <= b)
					{
						num = 42;
						break;
					}
					goto IL_089b;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 40;
						break;
					}
					goto IL_04c6;
				case 36:
					value._ID = iD;
					goto IL_0726;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 2;
						break;
					}
					goto IL_04c6;
				case 50:
					if (5 <= b)
					{
						num = 16;
						break;
					}
					goto IL_019b;
				case 20:
					if (5 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0726;
				case 51:
					value._UID = uID;
					goto IL_0a6a;
				case 42:
					value._inputPortValues = inputPortValues;
					goto IL_089b;
				case 19:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 51;
						break;
					}
					goto IL_0a6a;
				case 30:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 57;
						break;
					}
					goto IL_04c6;
				case 3:
					if (6 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0390;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 26;
						break;
					}
					goto IL_04c6;
				case 27:
					value._tag = text;
					goto IL_046c;
				case 18:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 53;
						break;
					}
					goto IL_0a39;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
						num = 34;
						break;
					}
					goto IL_04c6;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 8;
					goto IL_04c6;
				case 43:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_046c;
				case 39:
					value = null;
					return;
				case 15:
					value.characterNum = num2;
					goto IL_0638;
				case 9:
					if (3 <= b)
					{
						num = 32;
						break;
					}
					goto IL_01bf;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 8)
					{
					}
					goto IL_04c6;
				case 54:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0611;
				case 25:
					if (7 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0638;
				case 11:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 1;
						break;
					}
					goto IL_04c6;
				case 56:
					b2 = (byte)num4;
					num = ((b == b2) ? 22 : 6);
					break;
				case 24:
					if (value == null)
					{
						goto IL_062c;
					}
					goto IL_0a5e;
				case 57:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 11;
						break;
					}
					goto IL_04c6;
				case 41:
					value = new CultivationDisplayEntrySwitchNode();
					num = (MemoryPackSerializer.release ? 19 : 58);
					break;
				case 23:
					value._grouptag = grouptag;
					goto IL_0272;
				case 10:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.characterNum;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_0a5e;
				case 28:
					value.nodeIndex = num3;
					return;
				case 49:
					value.characterNum = num2;
					goto IL_0378;
				case 38:
					if (8 <= b)
					{
						num = 28;
						break;
					}
					return;
				case 29:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.characterNum;
					num3 = value.nodeIndex;
					goto IL_0611;
				case 22:
					num = ((value != null) ? 10 : 17);
					break;
				case 33:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.characterNum = num2;
					value.nodeIndex = num3;
					return;
				case 47:
					value._inputPortValues = inputPortValues;
					goto IL_0390;
				case 13:
					if (2 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0222;
				case 52:
					value._name = text2;
					goto IL_0222;
				case 14:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 21;
						break;
					}
					goto IL_04c6;
				case 35:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 14;
						break;
					}
					goto IL_04c6;
				case 55:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 59;
						break;
					}
					goto IL_04c6;
				case 16:
					value._ID = iD;
					goto IL_019b;
				case 6:
					{
						num = ((b > b2) ? 61 : 37);
						break;
					}
					IL_0726:
					num = 3;
					break;
					IL_0378:
					num = 38;
					break;
					IL_089b:
					num = 25;
					break;
					IL_0222:
					num = 9;
					break;
					IL_062c:
					num = 41;
					break;
					IL_07af:
					num = 8;
					break;
					IL_0a5e:
					num = 33;
					break;
					IL_04c6:
					num = 24;
					break;
					IL_0272:
					num = 43;
					break;
					IL_0611:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 45 : 55);
						break;
					}
					goto IL_04c6;
					IL_01bf:
					num = 18;
					break;
					IL_0638:
					num = 4;
					break;
					IL_046c:
					num = 50;
					break;
					IL_0390:
					num = 5;
					break;
					IL_0a39:
					num = 20;
					break;
					IL_0a6a:
					num = 13;
					break;
					IL_028a:
					num = 48;
					break;
					IL_019b:
					num = 12;
					break;
				}
			}
		}
	}
}
