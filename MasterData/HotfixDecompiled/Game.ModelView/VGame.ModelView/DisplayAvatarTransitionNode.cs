namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("替代物过渡剧情", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("151b23", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class DisplayAvatarTransitionNode : TriggerNode, IMemoryPackable<DisplayAvatarTransitionNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class DisplayAvatarTransitionNodeFormatter : MemoryPackFormatter<DisplayAvatarTransitionNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DisplayAvatarTransitionNode value)
			{
				DisplayAvatarTransitionNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DisplayAvatarTransitionNode value)
			{
				DisplayAvatarTransitionNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("slotIndex")]
		[MemoryPackOrder(0)]
		public int slotIndex;

		static DisplayAvatarTransitionNode()
		{
			DisplayAvatarTransitionNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_949_default;
			__obf_state_949_default:
				if (!MemoryPackFormatterProvider.IsRegistered<DisplayAvatarTransitionNode>())
				{
					goto __obf_state_949_0;
				}
				goto IL_0076;
			__obf_state_949_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DisplayAvatarTransitionNode[]>)(new ArrayFormatter<DisplayAvatarTransitionNode>()));
				goto IL_0034;
			__obf_state_949_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DisplayAvatarTransitionNode>)(new DisplayAvatarTransitionNodeFormatter()));
				goto IL_0076;
			__obf_state_949_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_949_2;
				}
				return;
			__obf_state_949_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_949_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<DisplayAvatarTransitionNode[]>())
					{
						goto __obf_state_949_5;
					}
					goto IL_0034;
				}
			IL_0076:
				goto __obf_state_949_1;
			IL_0034:
				goto __obf_state_949_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DisplayAvatarTransitionNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.slotIndex, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DisplayAvatarTransitionNode? value)
		{
			int num = 19;
			byte b2 = default;
			int num4 = default;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (value == null)
					{
						goto IL_0176;
					}
					goto IL_070d;
				case 23:
					b2 = (byte)num4;
					num = ((b == b2) ? 33 : 18);
					break;
				case 42:
					value._ID = iD;
					goto IL_010b;
				case 8:
					value._name = text2;
					goto IL_0160;
				case 43:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(DisplayAvatarTransitionNode)), ((b2)), ((b)));
					return;
				case 16:
					value._UID = uID;
					goto IL_0597;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num4 = (MemoryPackSerializer.release ? 8 : 8);
						num = 23;
					}
					else
					{
						num = 25;
					}
					break;
				case 45:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&num3)));
					goto IL_0176;
				case 30:
					value._UID = uID;
					goto IL_02ab;
				case 53:
					if (8 <= b)
					{
						num = 7;
						break;
					}
					return;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 48;
						break;
					}
					goto IL_0a22;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 8)
					{
					}
					goto IL_0a22;
				case 47:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.slotIndex;
					num3 = value.nodeIndex;
					goto IL_0120;
				case 6:
					value._inputPortValues = inputPortValues;
					goto IL_012b;
				case 35:
					if (7 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0719;
				case 4:
					value._name = text2;
					goto IL_047e;
				case 20:
					if (7 <= b)
					{
						num = 59;
						break;
					}
					goto IL_0701;
				case 0:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num3 = 0;
					goto IL_0120;
				case 22:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 39;
						break;
					}
					goto IL_0a22;
				case 39:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 54;
						break;
					}
					goto IL_0a22;
				case 26:
					value._ID = iD;
					goto IL_0604;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 8;
					goto IL_0a22;
				case 31:
					value._grouptag = grouptag;
					goto IL_01a6;
				case 36:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 40;
						break;
					}
					goto IL_0a22;
				case 41:
					if (4 <= b)
					{
						num = 28;
						break;
					}
					goto IL_068f;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 61;
						break;
					}
					goto IL_0a22;
				case 29:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0160;
				case 1:
					if ((1) <= b)
					{
						num = 30;
						break;
					}
					goto IL_02ab;
				case 12:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.slotIndex = num2;
					value.nodeIndex = num3;
					return;
				case 34:
					if (8 <= b)
					{
						num = 24;
						break;
					}
					return;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 5;
						break;
					}
					goto IL_0a22;
				case 40:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 27;
						break;
					}
					goto IL_0a22;
				case 57:
					if (6 <= b)
					{
						num = 6;
						break;
					}
					goto IL_012b;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
						num = 21;
						break;
					}
					goto IL_0a22;
				case 3:
					if (3 <= b)
					{
						num = 31;
						break;
					}
					goto IL_01a6;
				case 28:
					value._tag = text;
					goto IL_068f;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 38;
						break;
					}
					goto IL_0a22;
				case 58:
					value._grouptag = grouptag;
					goto IL_082d;
				case 51:
					value._inputPortValues = inputPortValues;
					goto IL_0725;
				case 18:
					num = ((b <= b2) ? 9 : 43);
					break;
				case 60:
					if (3 <= b)
					{
						num = 58;
						break;
					}
					goto IL_082d;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 37;
						break;
					}
					goto IL_0a22;
				case 14:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.slotIndex;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_070d;
				case 24:
					value.nodeIndex = num3;
					return;
				case 32:
					value.slotIndex = num2;
					goto IL_0719;
				case 13:
					value = new DisplayAvatarTransitionNode();
					num = (MemoryPackSerializer.release ? 46 : 1);
					break;
				case 33:
					num = ((value == null) ? 45 : 14);
					break;
				case 7:
					value.nodeIndex = num3;
					return;
				case 49:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 56;
						break;
					}
					goto IL_0a22;
				case 38:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 36;
						break;
					}
					goto IL_0a22;
				case 25:
					value = null;
					return;
				case 17:
					if (5 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0604;
				case 59:
					value.slotIndex = num2;
					goto IL_0701;
				case 2:
					if (5 <= b)
					{
						num = 42;
						break;
					}
					goto IL_010b;
				case 55:
					if (4 <= b)
					{
						num = 44;
						break;
					}
					goto IL_090d;
				case 50:
					if (6 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0725;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
						num = 11;
						break;
					}
					goto IL_0a22;
				case 46:
					if ((1) <= b)
					{
						num = 16;
						break;
					}
					goto IL_0597;
				case 56:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 22;
						break;
					}
					goto IL_0a22;
				case 9:
					num = ((value == null) ? 0 : 47);
					break;
				case 44:
					value._tag = text;
					goto IL_090d;
				case 52:
					{
						if (2 <= b)
						{
							num = 4;
							break;
						}
						goto IL_047e;
					}
					IL_0176:
					num = 13;
					break;
					IL_070d:
					num = 12;
					break;
					IL_0701:
					num = 34;
					break;
					IL_090d:
					num = 17;
					break;
					IL_047e:
					num = 60;
					break;
					IL_0719:
					num = 53;
					break;
					IL_012b:
					num = 20;
					break;
					IL_0120:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 15 : 49);
						break;
					}
					goto IL_0a22;
					IL_0597:
					num = 52;
					break;
					IL_0725:
					num = 35;
					break;
					IL_082d:
					num = 55;
					break;
					IL_0160:
					num = 3;
					break;
					IL_0a22:
					num = 10;
					break;
					IL_02ab:
					num = 29;
					break;
					IL_010b:
					num = 57;
					break;
					IL_068f:
					num = 2;
					break;
					IL_01a6:
					num = 41;
					break;
					IL_0604:
					num = 50;
					break;
				}
			}
		}
	}
}
