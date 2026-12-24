namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("协议卡满级未装备判断", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Condition")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("009038", "eed9a7")]
	public class GuideAssistCardMaxLevelCondNode : GuideBoolCondNodeBase, IMemoryPackable<GuideAssistCardMaxLevelCondNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideAssistCardMaxLevelCondNodeFormatter : MemoryPackFormatter<GuideAssistCardMaxLevelCondNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideAssistCardMaxLevelCondNode value)
			{
				GuideAssistCardMaxLevelCondNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideAssistCardMaxLevelCondNode value)
			{
				GuideAssistCardMaxLevelCondNode.Deserialize(ref reader, ref value);
			}
		}

		static GuideAssistCardMaxLevelCondNode()
		{
			GuideAssistCardMaxLevelCondNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1207_default;
			__obf_state_1207_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideAssistCardMaxLevelCondNode>)(new GuideAssistCardMaxLevelCondNodeFormatter()));
				goto IL_0093;
			__obf_state_1207_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_1207_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1207_3;
				}
				return;
			__obf_state_1207_0:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideAssistCardMaxLevelCondNode[]>())
				{
					goto __obf_state_1207_4;
				}
				goto IL_0037;
			__obf_state_1207_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideAssistCardMaxLevelCondNode[]>)(new ArrayFormatter<GuideAssistCardMaxLevelCondNode>()));
				goto IL_0037;
			__obf_state_1207_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GuideAssistCardMaxLevelCondNode>())
					{
						goto __obf_state_1207_1;
					}
					goto IL_0093;
				}
			IL_0037:
				goto __obf_state_1207_5;
			IL_0093:
				goto __obf_state_1207_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideAssistCardMaxLevelCondNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideAssistCardMaxLevelCondNode? value)
		{
			int num = 5;
			byte b2 = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			int num2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 44:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideAssistCardMaxLevelCondNode)), ((b2)), ((b)));
					return;
				case 49:
					if (4 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0388;
				case 8:
					value._inputPortValues = inputPortValues;
					goto IL_010b;
				case 55:
					value._inputPortValues = inputPortValues;
					goto IL_03e0;
				case 29:
					value._ID = iD;
					goto IL_0168;
				case 19:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0685;
				case 32:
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
					goto IL_05fb;
				case 38:
					if (2 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0756;
				case 12:
					value._grouptag = grouptag;
					goto IL_02f3;
				case 54:
					if (value == null)
					{
						goto IL_02aa;
					}
					goto IL_05fb;
				case 6:
					value._UID = uID;
					goto IL_0174;
				case 14:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 53;
						break;
					}
					goto IL_0715;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 40;
						break;
					}
					goto IL_0715;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 17;
						break;
					}
					goto IL_0715;
				case 51:
					b2 = (byte)num3;
					num = ((b == b2) ? 2 : 37);
					break;
				case 52:
					value = new GuideAssistCardMaxLevelCondNode();
					num = ((!MemoryPackSerializer.release) ? 26 : 16);
					break;
				case 43:
					if (5 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0168;
				case 27:
					value._ID = iD;
					goto IL_03d4;
				case 25:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_02f3;
				case 21:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_0715;
				case 37:
					num = ((b <= b2) ? 13 : 44);
					break;
				case 11:
					value.nodeIndex = num2;
					return;
				case 41:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 14;
						break;
					}
					goto IL_0715;
				case 16:
					if ((1) <= b)
					{
						num = 6;
						break;
					}
					goto IL_0174;
				case 35:
					value._grouptag = grouptag;
					goto IL_02db;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 45;
						break;
					}
					goto IL_0715;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 51;
					}
					else
					{
						num = 48;
					}
					break;
				case 10:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 21;
						break;
					}
					goto IL_0715;
				case 23:
					value._tag = text;
					goto IL_027b;
				case 33:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 41;
						break;
					}
					goto IL_0715;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_0715;
				case 9:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0685;
				case 15:
					if (4 <= b)
					{
						num = 23;
						break;
					}
					goto IL_027b;
				case 13:
					num = ((value != null) ? 9 : 19);
					break;
				case 2:
					num = ((value == null) ? 36 : 32);
					break;
				case 28:
					if (6 <= b)
					{
						num = 55;
						break;
					}
					goto IL_03e0;
				case 24:
					if (5 <= b)
					{
						num = 27;
						break;
					}
					goto IL_03d4;
				case 26:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 31;
						break;
					}
					goto IL_0842;
				case 36:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_02aa;
				case 1:
					if (7 <= b)
					{
						num = 11;
						break;
					}
					return;
				case 30:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 47;
						break;
					}
					goto IL_0715;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 46;
						break;
					}
					goto IL_0715;
				case 53:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 18;
						break;
					}
					goto IL_0715;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_0715;
				case 7:
					if (7 <= b)
					{
						num = 22;
						break;
					}
					return;
				case 48:
					value = null;
					return;
				case 22:
					value.nodeIndex = num2;
					return;
				case 0:
					if (2 <= b)
					{
						num = 3;
						break;
					}
					goto IL_030b;
				case 39:
					value._name = text2;
					goto IL_0756;
				case 3:
					value._name = text2;
					goto IL_030b;
				case 47:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 20;
						break;
					}
					goto IL_0715;
				case 4:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_02db;
				case 31:
					value._UID = uID;
					goto IL_0842;
				case 34:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 42:
					if (6 <= b)
					{
						num = 8;
						break;
					}
					goto IL_010b;
				case 50:
					{
						value._tag = text;
						goto IL_0388;
					}
					IL_03d4:
					num = 42;
					break;
					IL_030b:
					num = 25;
					break;
					IL_0388:
					num = 24;
					break;
					IL_0715:
					num = 54;
					break;
					IL_0842:
					num = 0;
					break;
					IL_0168:
					num = 28;
					break;
					IL_03e0:
					num = 1;
					break;
					IL_027b:
					num = 43;
					break;
					IL_0174:
					num = 38;
					break;
					IL_02aa:
					num = 52;
					break;
					IL_02f3:
					num = 15;
					break;
					IL_010b:
					num = 7;
					break;
					IL_02db:
					num = 49;
					break;
					IL_0756:
					num = 4;
					break;
					IL_05fb:
					num = 34;
					break;
					IL_0685:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 33 : 10);
						break;
					}
					goto IL_0715;
				}
			}
		}
	}
}
