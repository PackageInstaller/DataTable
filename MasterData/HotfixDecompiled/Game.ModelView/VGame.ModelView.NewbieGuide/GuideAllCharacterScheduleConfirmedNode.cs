namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("全部角色已确认安排", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Condition")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("009038", "eed9a7")]
	public class GuideAllCharacterScheduleConfirmedNode : GuideBoolCondNodeBase, IMemoryPackable<GuideAllCharacterScheduleConfirmedNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideAllCharacterScheduleConfirmedNodeFormatter : MemoryPackFormatter<GuideAllCharacterScheduleConfirmedNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideAllCharacterScheduleConfirmedNode value)
			{
				GuideAllCharacterScheduleConfirmedNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideAllCharacterScheduleConfirmedNode value)
			{
				GuideAllCharacterScheduleConfirmedNode.Deserialize(ref reader, ref value);
			}
		}

		static GuideAllCharacterScheduleConfirmedNode()
		{
			GuideAllCharacterScheduleConfirmedNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1206_default;
			__obf_state_1206_1:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideAllCharacterScheduleConfirmedNode[]>())
				{
					goto __obf_state_1206_2;
				}
				goto IL_00a0;
			__obf_state_1206_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideAllCharacterScheduleConfirmedNode[]>)(new ArrayFormatter<GuideAllCharacterScheduleConfirmedNode>()));
				goto IL_00a0;
			__obf_state_1206_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_1206_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideAllCharacterScheduleConfirmedNode>())
				{
					goto __obf_state_1206_4;
				}
				goto IL_0084;
			__obf_state_1206_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideAllCharacterScheduleConfirmedNode>)(new GuideAllCharacterScheduleConfirmedNodeFormatter()));
				goto IL_0084;
			__obf_state_1206_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_1206_5;
					}
					return;
				}
			IL_00a0:
				goto __obf_state_1206_0;
			IL_0084:
				goto __obf_state_1206_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideAllCharacterScheduleConfirmedNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideAllCharacterScheduleConfirmedNode? value)
		{
			int num = 44;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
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
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_08bc;
				case 29:
					value._UID = uID;
					goto IL_024e;
				case 39:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideAllCharacterScheduleConfirmedNode)), ((b)), ((b2)));
					return;
				case 33:
					value.nodeIndex = num3;
					return;
				case 35:
					if (7 <= b2)
					{
						num = 33;
						break;
					}
					return;
				case 18:
					if (5 <= b2)
					{
						num = 40;
						break;
					}
					goto IL_05c7;
				case 10:
					value._name = text;
					goto IL_01b4;
				case 22:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 46;
						break;
					}
					goto IL_0291;
				case 1:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_0480;
				case 7:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_020a;
				case 51:
					value._tag = text2;
					goto IL_032a;
				case 54:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_020a;
				case 41:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 3;
						break;
					}
					goto IL_0291;
				case 30:
					num = ((b2 > b) ? 39 : 20);
					break;
				case 16:
					if ((1) <= b2)
					{
						num = 6;
						break;
					}
					goto IL_076f;
				case 17:
					value._tag = text2;
					goto IL_06fa;
				case 8:
					if (3 <= b2)
					{
						num = 45;
						break;
					}
					goto IL_050d;
				case 46:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 14;
						break;
					}
					goto IL_0291;
				case 40:
					value._ID = iD;
					goto IL_05c7;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b2 != 6)
					{
						num = 48;
						break;
					}
					goto IL_0291;
				case 24:
					if (3 <= b2)
					{
						num = 50;
						break;
					}
					goto IL_0939;
				case 14:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 41;
						break;
					}
					goto IL_0291;
				case 23:
					if (4 <= b2)
					{
						num = 17;
						break;
					}
					goto IL_06fa;
				case 12:
					value.nodeIndex = num3;
					return;
				case 28:
					value._inputPortValues = inputPortValues;
					goto IL_031e;
				case 13:
					num = ((value != null) ? 52 : 1);
					break;
				case 50:
					value._grouptag = grouptag;
					goto IL_0939;
				case 15:
					if (6 <= b2)
					{
						num = 21;
						break;
					}
					goto IL_03ff;
				case 53:
					if (2 <= b2)
					{
						num = 26;
						break;
					}
					goto IL_0235;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b2 != 5)
					{
						num = 9;
						break;
					}
					goto IL_0291;
				case 34:
					value = null;
					return;
				case 38:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 36;
						break;
					}
					goto IL_0291;
				case 0:
					if (5 <= b2)
					{
						num = 27;
						break;
					}
					goto IL_02fa;
				case 26:
					value._name = text;
					goto IL_0235;
				case 32:
					if (4 <= b2)
					{
						num = 51;
						break;
					}
					goto IL_032a;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b2 != 6)
					{
						num = 47;
						break;
					}
					goto IL_0291;
				case 37:
					if (6 <= b2)
					{
						num = 28;
						break;
					}
					goto IL_031e;
				case 27:
					value._ID = iD;
					goto IL_02fa;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b2 != 5)
					{
						num = 43;
						break;
					}
					goto IL_0291;
				case 2:
					if (2 <= b2)
					{
						num = 10;
						break;
					}
					goto IL_01b4;
				case 21:
					value._inputPortValues = inputPortValues;
					goto IL_03ff;
				case 25:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 49;
						break;
					}
					goto IL_0291;
				case 42:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 20:
					num = ((value == null) ? 54 : 7);
					break;
				case 55:
					if (7 <= b2)
					{
						num = 12;
						break;
					}
					return;
				case 36:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 5;
						break;
					}
					goto IL_0291;
				case 6:
					value._UID = uID;
					goto IL_076f;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num2 = (MemoryPackSerializer.release ? 7 : 7);
						num = 31;
					}
					else
					{
						num = 34;
					}
					break;
				case 11:
					if (value == null)
					{
						goto IL_0480;
					}
					goto IL_08bc;
				case 45:
					value._grouptag = grouptag;
					goto IL_050d;
				case 19:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 29;
						break;
					}
					goto IL_024e;
				case 4:
					value = new GuideAllCharacterScheduleConfirmedNode();
					num = (MemoryPackSerializer.release ? 16 : 19);
					break;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 7;
					goto IL_0291;
				case 49:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 38;
						break;
					}
					goto IL_0291;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b2 != 7)
					{
					}
					goto IL_0291;
				case 31:
					{
						b = (byte)num2;
						num = ((b2 != b) ? 30 : 13);
						break;
					}
					IL_01b4:
					num = 8;
					break;
					IL_050d:
					num = 32;
					break;
					IL_06fa:
					num = 0;
					break;
					IL_076f:
					num = 2;
					break;
					IL_05c7:
					num = 37;
					break;
					IL_08bc:
					num = 42;
					break;
					IL_032a:
					num = 18;
					break;
					IL_02fa:
					num = 15;
					break;
					IL_020a:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 22 : 25);
						break;
					}
					goto IL_0291;
					IL_0235:
					num = 24;
					break;
					IL_03ff:
					num = 55;
					break;
					IL_0480:
					num = 4;
					break;
					IL_031e:
					num = 35;
					break;
					IL_024e:
					num = 53;
					break;
					IL_0291:
					num = 11;
					break;
					IL_0939:
					num = 23;
					break;
				}
			}
		}
	}
}
