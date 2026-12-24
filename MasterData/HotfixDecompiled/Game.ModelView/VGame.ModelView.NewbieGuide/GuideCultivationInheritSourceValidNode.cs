namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("继承数据有效判断", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Condition")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("009038", "eed9a7")]
	public class GuideCultivationInheritSourceValidNode : GuideBoolCondNodeBase, IMemoryPackable<GuideCultivationInheritSourceValidNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideCultivationInheritSourceValidNodeFormatter : MemoryPackFormatter<GuideCultivationInheritSourceValidNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideCultivationInheritSourceValidNode value)
			{
				GuideCultivationInheritSourceValidNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideCultivationInheritSourceValidNode value)
			{
				GuideCultivationInheritSourceValidNode.Deserialize(ref reader, ref value);
			}
		}

		static GuideCultivationInheritSourceValidNode()
		{
			GuideCultivationInheritSourceValidNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1216_default;
			__obf_state_1216_0:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideCultivationInheritSourceValidNode[]>())
				{
					goto __obf_state_1216_5;
				}
				goto IL_003c;
			__obf_state_1216_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideCultivationInheritSourceValidNode>)(new GuideCultivationInheritSourceValidNodeFormatter()));
				goto IL_007c;
			__obf_state_1216_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideCultivationInheritSourceValidNode[]>)(new ArrayFormatter<GuideCultivationInheritSourceValidNode>()));
				goto IL_003c;
			__obf_state_1216_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideCultivationInheritSourceValidNode>())
				{
					goto __obf_state_1216_2;
				}
				goto IL_007c;
			__obf_state_1216_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_1216_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_1216_1;
					}
					return;
				}
			IL_003c:
				goto __obf_state_1216_4;
			IL_007c:
				goto __obf_state_1216_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideCultivationInheritSourceValidNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideCultivationInheritSourceValidNode? value)
		{
			int num = 31;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b2 = default;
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
				case 44:
					if (3 <= b)
					{
						num = 37;
						break;
					}
					goto IL_092d;
				case 23:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 20;
						break;
					}
					goto IL_02a7;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 25;
						break;
					}
					goto IL_02a7;
				case 13:
					value.nodeIndex = num2;
					return;
				case 52:
					value._grouptag = grouptag;
					goto IL_04e8;
				case 2:
					value.nodeIndex = num2;
					return;
				case 40:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideCultivationInheritSourceValidNode)), ((b2)), ((b)));
					return;
				case 50:
					value._inputPortValues = inputPortValues;
					goto IL_0434;
				case 14:
					if (5 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0180;
				case 45:
					if (value != null)
					{
						goto IL_0258;
					}
					goto IL_0939;
				case 47:
					num = ((value != null) ? 34 : 1);
					break;
				case 6:
					if (3 <= b)
					{
						num = 52;
						break;
					}
					goto IL_04e8;
				case 22:
					value._UID = uID;
					goto IL_08e1;
				case 9:
					num = ((b <= b2) ? 0 : 40);
					break;
				case 39:
					value._tag = text2;
					goto IL_0395;
				case 12:
					if (6 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0434;
				case 1:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0939;
				case 29:
					if (7 <= b)
					{
						num = 2;
						break;
					}
					return;
				case 10:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0103;
				case 43:
					value._ID = iD;
					goto IL_01f6;
				case 17:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 22;
						break;
					}
					goto IL_08e1;
				case 27:
					value._ID = iD;
					goto IL_0180;
				case 55:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 38;
						break;
					}
					goto IL_02a7;
				case 28:
					if (6 <= b)
					{
						num = 11;
						break;
					}
					goto IL_080e;
				case 33:
					value = null;
					return;
				case 8:
					b2 = (byte)num3;
					num = ((b != b2) ? 9 : 47);
					break;
				case 0:
					num = ((value == null) ? 10 : 15);
					break;
				case 3:
					if ((1) <= b)
					{
						num = 49;
						break;
					}
					goto IL_075f;
				case 4:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 51;
						break;
					}
					goto IL_061b;
				case 46:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 39;
						break;
					}
					goto IL_0395;
				case 49:
					value._UID = uID;
					goto IL_075f;
				case 30:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_029b;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 8;
					}
					else
					{
						num = 33;
					}
					break;
				case 37:
					value._grouptag = grouptag;
					goto IL_092d;
				case 5:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 48:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 35;
						break;
					}
					goto IL_02a7;
				case 51:
					value._tag = text2;
					goto IL_061b;
				case 7:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 48;
						break;
					}
					goto IL_02a7;
				case 41:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_014d;
				case 24:
					value._name = text;
					goto IL_014d;
				case 20:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 7;
						break;
					}
					goto IL_02a7;
				case 21:
					value = new GuideCultivationInheritSourceValidNode();
					num = (MemoryPackSerializer.release ? 17 : 3);
					break;
				case 54:
					if (7 <= b)
					{
						num = 13;
						break;
					}
					return;
				case 16:
					value._name = text;
					goto IL_029b;
				case 34:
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
					goto IL_0258;
				case 15:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0103;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 36;
						break;
					}
					goto IL_02a7;
				case 53:
					if (5 <= b)
					{
						num = 43;
						break;
					}
					goto IL_01f6;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 18;
						break;
					}
					goto IL_02a7;
				case 32:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 42;
						break;
					}
					goto IL_02a7;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 26;
						break;
					}
					goto IL_02a7;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_02a7;
				case 19:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 32;
						break;
					}
					goto IL_02a7;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_02a7;
				case 11:
					value._inputPortValues = inputPortValues;
					goto IL_080e;
				case 38:
					{
						text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 2)
						{
							num = 19;
							break;
						}
						goto IL_02a7;
					}
					IL_01f6:
					num = 12;
					break;
					IL_0103:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 23 : 55);
						break;
					}
					goto IL_02a7;
					IL_0434:
					num = 29;
					break;
					IL_04e8:
					num = 4;
					break;
					IL_014d:
					num = 6;
					break;
					IL_0395:
					num = 14;
					break;
					IL_08e1:
					num = 30;
					break;
					IL_029b:
					num = 44;
					break;
					IL_061b:
					num = 53;
					break;
					IL_092d:
					num = 46;
					break;
					IL_075f:
					num = 41;
					break;
					IL_0258:
					num = 5;
					break;
					IL_0939:
					num = 21;
					break;
					IL_02a7:
					num = 45;
					break;
					IL_080e:
					num = 54;
					break;
					IL_0180:
					num = 28;
					break;
				}
			}
		}
	}
}
