namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("系统功能角色展示节点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("E79038", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class SysFuncCharacterNode : TriggerNode, IMemoryPackable<SysFuncCharacterNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class SysFuncCharacterNodeFormatter : MemoryPackFormatter<SysFuncCharacterNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SysFuncCharacterNode value)
			{
				SysFuncCharacterNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SysFuncCharacterNode value)
			{
				SysFuncCharacterNode.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput interact;

		public EventDispatcherComponent eventDispatcherComp;

		static SysFuncCharacterNode()
		{
			SysFuncCharacterNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1025_default;
			__obf_state_1025_3:
				if (!MemoryPackFormatterProvider.IsRegistered<SysFuncCharacterNode[]>())
				{
					goto __obf_state_1025_4;
				}
				goto IL_0069;
			__obf_state_1025_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SysFuncCharacterNode>)(new SysFuncCharacterNodeFormatter()));
				goto IL_0071;
			__obf_state_1025_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1025_5;
				}
				return;
			__obf_state_1025_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SysFuncCharacterNode>())
				{
					goto __obf_state_1025_0;
				}
				goto IL_0071;
			__obf_state_1025_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SysFuncCharacterNode[]>)(new ArrayFormatter<SysFuncCharacterNode>()));
				goto IL_0069;
			__obf_state_1025_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_0069:
				goto __obf_state_1025_1;
			IL_0071:
				goto __obf_state_1025_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SysFuncCharacterNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SysFuncCharacterNode? value)
		{
			int num = 13;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			int num2 = default;
			string uID = default;
			string text = default;
			int iD = default;
			string text2 = default;
			string grouptag = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					value._inputPortValues = inputPortValues;
					goto IL_0378;
				case 1:
					if (3 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0846;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 39;
						break;
					}
					goto IL_055f;
				case 31:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 23;
						break;
					}
					goto IL_055f;
				case 26:
					value = null;
					return;
				case 15:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_01b0;
				case 21:
					num = ((value == null) ? 18 : 3);
					break;
				case 50:
					value._UID = uID;
					goto IL_0354;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_055f;
				case 14:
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
					goto IL_042f;
				case 18:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0424;
				case 6:
					value._UID = uID;
					goto IL_070a;
				case 36:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 20;
						break;
					}
					goto IL_055f;
				case 48:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 28;
						break;
					}
					goto IL_0716;
				case 34:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 50;
						break;
					}
					goto IL_0354;
				case 49:
					if (7 <= b)
					{
						num = 12;
						break;
					}
					return;
				case 35:
					b2 = (byte)num3;
					num = ((b == b2) ? 54 : 5);
					break;
				case 12:
					value.nodeIndex = num2;
					return;
				case 22:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 36;
						break;
					}
					goto IL_055f;
				case 17:
					value._grouptag = grouptag;
					goto IL_08e5;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 35;
					}
					else
					{
						num = 26;
					}
					break;
				case 51:
					if (2 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0690;
				case 29:
					if (4 <= b)
					{
						num = 41;
						break;
					}
					goto IL_08f1;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 55;
						break;
					}
					goto IL_055f;
				case 43:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_036c;
				case 16:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 32:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 45;
						break;
					}
					goto IL_055f;
				case 0:
					value._ID = iD;
					goto IL_03ac;
				case 27:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 32;
						break;
					}
					goto IL_055f;
				case 3:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0424;
				case 10:
					value._name = text2;
					goto IL_01b0;
				case 41:
					value._tag = text;
					goto IL_08f1;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_055f;
				case 11:
					if ((1) <= b)
					{
						num = 6;
						break;
					}
					goto IL_070a;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 40;
						break;
					}
					goto IL_055f;
				case 28:
					value._tag = text;
					goto IL_0716;
				case 9:
					value = new SysFuncCharacterNode();
					num = (MemoryPackSerializer.release ? 11 : 34);
					break;
				case 4:
					value._name = text2;
					goto IL_0690;
				case 46:
					value._inputPortValues = inputPortValues;
					goto IL_05f6;
				case 24:
					if (5 <= b)
					{
						num = 42;
						break;
					}
					goto IL_06bb;
				case 19:
					if (5 <= b)
					{
						num = 0;
						break;
					}
					goto IL_03ac;
				case 30:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SysFuncCharacterNode)), ((b2)), ((b)));
					return;
				case 2:
					if (7 <= b)
					{
						num = 53;
						break;
					}
					return;
				case 45:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 31;
						break;
					}
					goto IL_055f;
				case 37:
					if (3 <= b)
					{
						num = 17;
						break;
					}
					goto IL_08e5;
				case 5:
					num = ((b > b2) ? 30 : 21);
					break;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 33;
						break;
					}
					goto IL_055f;
				case 38:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 25;
						break;
					}
					goto IL_055f;
				case 20:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 38;
						break;
					}
					goto IL_055f;
				case 44:
					if (value == null)
					{
						goto IL_036c;
					}
					goto IL_042f;
				case 53:
					value.nodeIndex = num2;
					return;
				case 52:
					value._grouptag = grouptag;
					goto IL_0846;
				case 54:
					num = ((value == null) ? 43 : 14);
					break;
				case 42:
					value._ID = iD;
					goto IL_06bb;
				case 7:
					if (6 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0378;
				case 47:
					{
						if (6 <= b)
						{
							num = 46;
							break;
						}
						goto IL_05f6;
					}
					IL_055f:
					num = 44;
					break;
					IL_0378:
					num = 2;
					break;
					IL_01b0:
					num = 1;
					break;
					IL_0716:
					num = 19;
					break;
					IL_06bb:
					num = 47;
					break;
					IL_05f6:
					num = 49;
					break;
					IL_070a:
					num = 15;
					break;
					IL_0424:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 22 : 27);
						break;
					}
					goto IL_055f;
					IL_03ac:
					num = 7;
					break;
					IL_0846:
					num = 48;
					break;
					IL_036c:
					num = 9;
					break;
					IL_08f1:
					num = 24;
					break;
					IL_0690:
					num = 37;
					break;
					IL_042f:
					num = 16;
					break;
					IL_0354:
					num = 51;
					break;
					IL_08e5:
					num = 29;
					break;
				}
			}
		}
	}
}
