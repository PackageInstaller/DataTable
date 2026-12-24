namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("清空手机记录", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[StoryType(1, 0)]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class ClearPhoneHistoryNode : TriggerNode, IMemoryPackable<ClearPhoneHistoryNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class ClearPhoneHistoryNodeFormatter : MemoryPackFormatter<ClearPhoneHistoryNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ClearPhoneHistoryNode value)
			{
				ClearPhoneHistoryNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ClearPhoneHistoryNode value)
			{
				ClearPhoneHistoryNode.Deserialize(ref reader, ref value);
			}
		}

		public override bool blockOnPrepare => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		static ClearPhoneHistoryNode()
		{
			ClearPhoneHistoryNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_975_default;
			__obf_state_975_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ClearPhoneHistoryNode[]>)(new ArrayFormatter<ClearPhoneHistoryNode>()));
				goto IL_0055;
			__obf_state_975_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_975_0;
				}
				return;
			__obf_state_975_default:
				if (!MemoryPackFormatterProvider.IsRegistered<ClearPhoneHistoryNode>())
				{
					goto __obf_state_975_3;
				}
				goto IL_00a6;
			__obf_state_975_4:
				if (!MemoryPackFormatterProvider.IsRegistered<ClearPhoneHistoryNode[]>())
				{
					goto __obf_state_975_2;
				}
				goto IL_0055;
			__obf_state_975_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ClearPhoneHistoryNode>)(new ClearPhoneHistoryNodeFormatter()));
				goto IL_00a6;
			__obf_state_975_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_0055:
				goto __obf_state_975_1;
			IL_00a6:
				goto __obf_state_975_4;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ClearPhoneHistoryNode? value) where TBufferWriter : class, IBufferWriter<byte>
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

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ClearPhoneHistoryNode? value)
		{
			int num = 43;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 37:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 34;
						break;
					}
					goto IL_0315;
				case 13:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 31;
						break;
					}
					goto IL_0315;
				case 18:
					num = ((value == null) ? 5 : 38);
					break;
				case 4:
					value._inputPortValues = inputPortValues;
					goto IL_027a;
				case 5:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0531;
				case 3:
					value._grouptag = grouptag;
					goto IL_07aa;
				case 22:
					value._ID = iD;
					goto IL_07c2;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_0315;
				case 7:
					value._UID = uID;
					goto IL_03ba;
				case 20:
					if (5 <= b)
					{
						num = 22;
						break;
					}
					goto IL_07c2;
				case 52:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_010f;
				case 2:
					b2 = (byte)num3;
					num = ((b == b2) ? 18 : 51);
					break;
				case 8:
					if (3 <= b)
					{
						num = 3;
						break;
					}
					goto IL_07aa;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 25;
						break;
					}
					goto IL_0315;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 10;
						break;
					}
					goto IL_0315;
				case 31:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 35;
						break;
					}
					goto IL_0315;
				case 48:
					value._tag = text;
					goto IL_050c;
				case 14:
					if (6 <= b)
					{
						num = 4;
						break;
					}
					goto IL_027a;
				case 1:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_010f;
				case 6:
					value._ID = iD;
					goto IL_08c4;
				case 11:
					value.nodeIndex = num2;
					return;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 30;
						break;
					}
					goto IL_0315;
				case 45:
					if (2 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0171;
				case 46:
					if (7 <= b)
					{
						num = 11;
						break;
					}
					return;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 33;
						break;
					}
					goto IL_0315;
				case 19:
					if ((1) <= b)
					{
						num = 7;
						break;
					}
					goto IL_03ba;
				case 27:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_01ad;
				case 12:
					if (7 <= b)
					{
						num = 55;
						break;
					}
					return;
				case 29:
					value._name = text2;
					goto IL_01ad;
				case 50:
					num = ((value != null) ? 1 : 52);
					break;
				case 47:
					if (3 <= b)
					{
						num = 32;
						break;
					}
					goto IL_042f;
				case 0:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 23:
					if (4 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0549;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_0315;
				case 41:
					if (6 <= b)
					{
						num = 9;
						break;
					}
					goto IL_062f;
				case 55:
					value.nodeIndex = num2;
					return;
				case 36:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_0315;
				case 9:
					value._inputPortValues = inputPortValues;
					goto IL_062f;
				case 42:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(ClearPhoneHistoryNode)), ((b2)), ((b)));
					return;
				case 51:
					num = ((b <= b2) ? 50 : 42);
					break;
				case 54:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_08c4;
				case 32:
					value._grouptag = grouptag;
					goto IL_042f;
				case 34:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 44;
						break;
					}
					goto IL_0315;
				case 28:
					value = null;
					return;
				case 16:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 13;
						break;
					}
					goto IL_0315;
				case 21:
					if (value != null)
					{
						goto IL_0292;
					}
					goto IL_0531;
				case 26:
					value._name = text2;
					goto IL_0171;
				case 24:
					if (4 <= b)
					{
						num = 48;
						break;
					}
					goto IL_050c;
				case 38:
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
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0292;
				case 39:
					value._UID = uID;
					goto IL_076c;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 28;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 2;
					break;
				case 35:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 53;
						break;
					}
					goto IL_0315;
				case 17:
					value = new ClearPhoneHistoryNode();
					num = (MemoryPackSerializer.release ? 15 : 19);
					break;
				case 40:
					value._tag = text;
					goto IL_0549;
				case 15:
					if ((1) <= b)
					{
						num = 39;
						break;
					}
					goto IL_076c;
				case 49:
					{
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							num = 36;
							break;
						}
						goto IL_0315;
					}
					IL_08c4:
					num = 14;
					break;
					IL_07c2:
					num = 41;
					break;
					IL_050c:
					num = 54;
					break;
					IL_076c:
					num = 27;
					break;
					IL_07aa:
					num = 24;
					break;
					IL_0292:
					num = 0;
					break;
					IL_0531:
					num = 17;
					break;
					IL_027a:
					num = 46;
					break;
					IL_062f:
					num = 12;
					break;
					IL_0549:
					num = 20;
					break;
					IL_010f:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 16 : 49);
						break;
					}
					goto IL_0315;
					IL_042f:
					num = 23;
					break;
					IL_0315:
					num = 21;
					break;
					IL_01ad:
					num = 47;
					break;
					IL_03ba:
					num = 45;
					break;
					IL_0171:
					num = 8;
					break;
				}
			}
		}
	}
}
