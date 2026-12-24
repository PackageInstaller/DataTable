namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("手机结束节点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[StoryType(1)]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class PhoneFinishNode : TriggerNode, IFinishNode, IMemoryPackable<PhoneFinishNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class PhoneFinishNodeFormatter : MemoryPackFormatter<PhoneFinishNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PhoneFinishNode value)
			{
				PhoneFinishNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref PhoneFinishNode value)
			{
				PhoneFinishNode.Deserialize(ref reader, ref value);
			}
		}

		public override bool blockOnPrepare => (byte)(1) != 0;

		static PhoneFinishNode()
		{
			PhoneFinishNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_986_default;
			__obf_state_986_default:
				if (!MemoryPackFormatterProvider.IsRegistered<PhoneFinishNode>())
				{
					goto __obf_state_986_3;
				}
				goto IL_009e;
			__obf_state_986_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_986_4;
				}
				return;
			__obf_state_986_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_986_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<PhoneFinishNode>)(new PhoneFinishNodeFormatter()));
				goto IL_009e;
			__obf_state_986_0:
				if (!MemoryPackFormatterProvider.IsRegistered<PhoneFinishNode[]>())
				{
					goto __obf_state_986_1;
				}
				goto IL_0026;
			__obf_state_986_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<PhoneFinishNode[]>)(new ArrayFormatter<PhoneFinishNode>()));
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_986_5;
			IL_009e:
				goto __obf_state_986_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PhoneFinishNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref PhoneFinishNode? value)
		{
			int num = 48;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 18:
					if (3 <= b)
					{
						num = 2;
						break;
					}
					goto IL_05a4;
				case 15:
					if (5 <= b)
					{
						num = 47;
						break;
					}
					goto IL_081a;
				case 37:
					value._inputPortValues = inputPortValues;
					goto IL_0140;
				case 52:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 28;
						break;
					}
					goto IL_0315;
				case 14:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 16;
						break;
					}
					goto IL_0315;
				case 28:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 46;
						break;
					}
					goto IL_0315;
				case 8:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 45;
						break;
					}
					goto IL_0315;
				case 22:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0826;
				case 44:
					value.nodeIndex = num2;
					return;
				case 6:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_0315;
				case 26:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_01f8;
				case 41:
					if (7 <= b)
					{
						num = 44;
						break;
					}
					return;
				case 39:
					value = new PhoneFinishNode();
					num = ((!MemoryPackSerializer.release) ? 22 : 11);
					break;
				case 7:
					value.nodeIndex = num2;
					return;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_0315;
				case 20:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_07e7;
				case 21:
					value = null;
					return;
				case 51:
					value._name = text;
					goto IL_076f;
				case 33:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 30;
						break;
					}
					goto IL_0315;
				case 10:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_07e7;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_0315;
				case 55:
					if (6 <= b)
					{
						num = 42;
						break;
					}
					goto IL_07cf;
				case 29:
					value._UID = uID;
					goto IL_03df;
				case 32:
					value._name = text;
					goto IL_014c;
				case 31:
					if (4 <= b)
					{
						num = 9;
						break;
					}
					goto IL_01ec;
				case 46:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 14;
						break;
					}
					goto IL_0315;
				case 43:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(PhoneFinishNode)), ((b2)), ((b)));
					return;
				case 47:
					value._ID = iD;
					goto IL_081a;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 50;
						break;
					}
					goto IL_0315;
				case 4:
					num = ((value == null) ? 20 : 10);
					break;
				case 5:
					value._UID = uID;
					goto IL_0826;
				case 54:
					if (6 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0140;
				case 53:
					if (5 <= b)
					{
						num = 17;
						break;
					}
					goto IL_06a4;
				case 17:
					value._ID = iD;
					goto IL_06a4;
				case 23:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_04da;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 35;
						break;
					}
					goto IL_0315;
				case 36:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_014c;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 38;
						break;
					}
					goto IL_0315;
				case 25:
					if (4 <= b)
					{
						num = 3;
						break;
					}
					goto IL_058c;
				case 42:
					value._inputPortValues = inputPortValues;
					goto IL_07cf;
				case 30:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 6;
						break;
					}
					goto IL_0315;
				case 40:
					if (2 <= b)
					{
						num = 51;
						break;
					}
					goto IL_076f;
				case 49:
					num = ((value == null) ? 26 : 23);
					break;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 21;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 19;
					break;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 13;
						break;
					}
					goto IL_0315;
				case 24:
					if (3 <= b)
					{
						num = 0;
						break;
					}
					goto IL_091b;
				case 11:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 29;
						break;
					}
					goto IL_03df;
				case 34:
					num = ((b <= b2) ? 4 : 43);
					break;
				case 0:
					value._grouptag = grouptag;
					goto IL_091b;
				case 19:
					b2 = (byte)num3;
					num = ((b != b2) ? 34 : 49);
					break;
				case 3:
					value._tag = text2;
					goto IL_058c;
				case 2:
					value._grouptag = grouptag;
					goto IL_05a4;
				case 9:
					value._tag = text2;
					goto IL_01ec;
				case 1:
					if (7 <= b)
					{
						num = 7;
						break;
					}
					return;
				case 27:
					{
						if (value == null)
						{
							goto IL_01f8;
						}
						goto IL_04da;
					}
					IL_081a:
					num = 54;
					break;
					IL_076f:
					num = 24;
					break;
					IL_091b:
					num = 25;
					break;
					IL_07e7:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 33 : 52);
						break;
					}
					goto IL_0315;
					IL_0315:
					num = 27;
					break;
					IL_058c:
					num = 53;
					break;
					IL_01f8:
					num = 39;
					break;
					IL_04da:
					num = 12;
					break;
					IL_0140:
					num = 41;
					break;
					IL_06a4:
					num = 55;
					break;
					IL_0826:
					num = 36;
					break;
					IL_05a4:
					num = 31;
					break;
					IL_01ec:
					num = 15;
					break;
					IL_014c:
					num = 18;
					break;
					IL_03df:
					num = 40;
					break;
					IL_07cf:
					num = 1;
					break;
				}
			}
		}
	}
}
