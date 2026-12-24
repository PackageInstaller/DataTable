namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("获取协议卡效果是否生效中", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class GetAssistCardEffectNode : TriggerNode, IMemoryPackable<GetAssistCardEffectNode>, IMemoryPackFormatterRegister
	{
		public enum EAssistCardEffectType
		{
			None,
			NightChatClearNegtiveStatus
		}

		[MemoryPack.Internal.Preserve]
		private sealed class GetAssistCardEffectNodeFormatter : MemoryPackFormatter<GetAssistCardEffectNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetAssistCardEffectNode value)
			{
				GetAssistCardEffectNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GetAssistCardEffectNode value)
			{
				GetAssistCardEffectNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("characterSlots")]
		[MemoryPackOrder(1)]
		[Game.Base.UniScript.CanvasCore.Design.Name("协议卡效果类型", 0)]
		public EAssistCardEffectType EffectType;

		[NonSerialized]
		public FlowOutput yesOutput;

		[NonSerialized]
		public FlowOutput noOutput;

		static GetAssistCardEffectNode()
		{
			GetAssistCardEffectNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_964_default;
			__obf_state_964_7:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_964_4;
				}
				goto IL_00a5;
			__obf_state_964_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00a5;
			__obf_state_964_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GetAssistCardEffectNode>)(new GetAssistCardEffectNodeFormatter()));
				goto IL_00b0;
			__obf_state_964_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GetAssistCardEffectNode.EAssistCardEffectType>)(new UnmanagedFormatter<EAssistCardEffectType>()));
				return;
			__obf_state_964_1:
				if (!MemoryPackFormatterProvider.IsRegistered<GetAssistCardEffectNode[]>())
				{
					goto __obf_state_964_5;
				}
				goto IL_0031;
			__obf_state_964_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GetAssistCardEffectNode>())
				{
					goto __obf_state_964_6;
				}
				goto IL_00b0;
			__obf_state_964_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GetAssistCardEffectNode[]>)(new ArrayFormatter<GetAssistCardEffectNode>()));
				goto IL_0031;
			__obf_state_964_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GetAssistCardEffectNode.EAssistCardEffectType>())
					{
						goto __obf_state_964_2;
					}
					return;
				}
			IL_00a5:
				goto __obf_state_964_0;
			IL_0031:
				goto __obf_state_964_7;
			IL_00b0:
				goto __obf_state_964_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetAssistCardEffectNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.EffectType, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GetAssistCardEffectNode? value)
		{
			int num = 16;
			byte b = default;
			byte b2 = default;
			Dictionary<string, object> inputPortValues = default;
			EAssistCardEffectType effectType = default;
			int num2 = default;
			int iD = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 45:
					if (5 <= b)
					{
						num = 59;
						break;
					}
					goto IL_06c5;
				case 20:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GetAssistCardEffectNode)), ((b2)), ((b)));
					return;
				case 30:
					value = null;
					return;
				case 28:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 50;
						break;
					}
					goto IL_010b;
				case 15:
					if (8 <= b)
					{
						num = 21;
						break;
					}
					return;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 44;
						break;
					}
					goto IL_010b;
				case 22:
					value._name = text;
					goto IL_06f5;
				case 10:
					value._UID = uID;
					goto IL_039b;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 28;
						break;
					}
					goto IL_010b;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<GetAssistCardEffectNode.EAssistCardEffectType>(out *(GetAssistCardEffectNode.EAssistCardEffectType*)((UIntPtr)(&effectType)));
					if (b != 7)
					{
						num = 19;
						break;
					}
					goto IL_010b;
				case 24:
					num = ((value != null) ? 36 : 41);
					break;
				case 26:
					if (7 <= b)
					{
						num = 43;
						break;
					}
					goto IL_02a6;
				case 9:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_04b3;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_010b;
				case 57:
					num = ((value != null) ? 35 : 42);
					break;
				case 14:
					value._UID = uID;
					goto IL_076c;
				case 21:
					value.nodeIndex = num2;
					return;
				case 60:
					value._inputPortValues = inputPortValues;
					goto IL_06dd;
				case 49:
					value.EffectType = effectType;
					goto IL_02c4;
				case 7:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 18;
						break;
					}
					goto IL_010b;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 0;
						break;
					}
					goto IL_010b;
				case 52:
					if (4 <= b)
					{
						num = 37;
						break;
					}
					goto IL_04f6;
				case 31:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 29;
						break;
					}
					goto IL_010b;
				case 59:
					value._ID = iD;
					goto IL_06c5;
				case 12:
					if (5 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0190;
				case 8:
					value._grouptag = grouptag;
					goto IL_0823;
				case 56:
					if (value == null)
					{
						goto IL_0233;
					}
					goto IL_024c;
				case 43:
					value.EffectType = effectType;
					goto IL_02a6;
				case 53:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_076c;
				case 32:
					value._inputPortValues = inputPortValues;
					goto IL_0691;
				case 34:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 10;
						break;
					}
					goto IL_039b;
				case 38:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_06f5;
				case 3:
					value._tag = text2;
					goto IL_03cd;
				case 40:
					value = new GetAssistCardEffectNode();
					num = ((!MemoryPackSerializer.release) ? 53 : 34);
					break;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<GetAssistCardEffectNode.EAssistCardEffectType>(out *(GetAssistCardEffectNode.EAssistCardEffectType*)((UIntPtr)(&effectType)));
					if (b != 7)
					{
						num = 2;
						break;
					}
					goto IL_010b;
				case 61:
					num = ((b <= b2) ? 57 : 20);
					break;
				case 48:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 6;
						break;
					}
					goto IL_010b;
				case 18:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_010b;
				case 42:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					effectType = (EAssistCardEffectType)(0);
					num2 = 0;
					goto IL_02de;
				case 5:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.EffectType = effectType;
					value.nodeIndex = num2;
					return;
				case 37:
					value._tag = text2;
					goto IL_04f6;
				case 33:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 31;
						break;
					}
					goto IL_010b;
				case 55:
					if (8 <= b)
					{
						num = 39;
						break;
					}
					return;
				case 54:
					if (4 <= b)
					{
						num = 3;
						break;
					}
					goto IL_03cd;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 30;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 8 : 8);
					num = 23;
					break;
				case 1:
					value._name = text;
					goto IL_05b9;
				case 50:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 48;
						break;
					}
					goto IL_010b;
				case 41:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<GetAssistCardEffectNode.EAssistCardEffectType, int>(out *(GetAssistCardEffectNode.EAssistCardEffectType*)((UIntPtr)(&effectType)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0233;
				case 25:
					value._ID = iD;
					goto IL_0190;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_010b;
				case 36:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					effectType = value.EffectType;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<GetAssistCardEffectNode.EAssistCardEffectType>(out *(GetAssistCardEffectNode.EAssistCardEffectType*)((UIntPtr)(&effectType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_024c;
				case 13:
					if (7 <= b)
					{
						num = 49;
						break;
					}
					goto IL_02c4;
				case 51:
					if (6 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0691;
				case 4:
					if (6 <= b)
					{
						num = 60;
						break;
					}
					goto IL_06dd;
				case 47:
					if (3 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0823;
				case 27:
					value._grouptag = grouptag;
					goto IL_04b3;
				case 23:
					b2 = (byte)num3;
					num = ((b == b2) ? 24 : 61);
					break;
				case 35:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					effectType = value.EffectType;
					num2 = value.nodeIndex;
					goto IL_02de;
				case 58:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_05b9;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 17;
						break;
					}
					goto IL_010b;
				case 39:
					value.nodeIndex = num2;
					return;
				case 29:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
						if (b != 5)
						{
							num = 46;
							break;
						}
						goto IL_010b;
					}
					IL_039b:
					num = 38;
					break;
					IL_04f6:
					num = 45;
					break;
					IL_06f5:
					num = 9;
					break;
					IL_02c4:
					num = 55;
					break;
					IL_05b9:
					num = 47;
					break;
					IL_06dd:
					num = 26;
					break;
					IL_076c:
					num = 58;
					break;
					IL_02de:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 11 : 7);
						break;
					}
					goto IL_010b;
					IL_04b3:
					num = 54;
					break;
					IL_02a6:
					num = 15;
					break;
					IL_06c5:
					num = 51;
					break;
					IL_03cd:
					num = 12;
					break;
					IL_010b:
					num = 56;
					break;
					IL_0691:
					num = 13;
					break;
					IL_024c:
					num = 5;
					break;
					IL_0233:
					num = 40;
					break;
					IL_0823:
					num = 52;
					break;
					IL_0190:
					num = 4;
					break;
				}
			}
		}
	}
}
