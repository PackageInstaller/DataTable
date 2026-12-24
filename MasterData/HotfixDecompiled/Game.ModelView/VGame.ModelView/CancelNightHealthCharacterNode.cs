namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("取消当前选中的疗愈角色", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/ServersCmd")]
	[Color("3a8c21", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class CancelNightHealthCharacterNode : TriggerNode, IMemoryPackable<CancelNightHealthCharacterNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CancelNightHealthCharacterNodeFormatter : MemoryPackFormatter<CancelNightHealthCharacterNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CancelNightHealthCharacterNode value)
			{
				CancelNightHealthCharacterNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CancelNightHealthCharacterNode value)
			{
				CancelNightHealthCharacterNode.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public new FlowInput input;

		[NonSerialized]
		public new FlowOutput output;

		static CancelNightHealthCharacterNode()
		{
			CancelNightHealthCharacterNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_891_default;
			__obf_state_891_0:
				if (!MemoryPackFormatterProvider.IsRegistered<CancelNightHealthCharacterNode[]>())
				{
					goto __obf_state_891_4;
				}
				goto IL_004d;
			__obf_state_891_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CancelNightHealthCharacterNode>)(new CancelNightHealthCharacterNodeFormatter()));
				goto IL_00a6;
			__obf_state_891_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CancelNightHealthCharacterNode>())
				{
					goto __obf_state_891_3;
				}
				goto IL_00a6;
			__obf_state_891_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_891_2;
				}
				return;
			__obf_state_891_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CancelNightHealthCharacterNode[]>)(new ArrayFormatter<CancelNightHealthCharacterNode>()));
				goto IL_004d;
			__obf_state_891_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_004d:
				goto __obf_state_891_1;
			IL_00a6:
				goto __obf_state_891_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CancelNightHealthCharacterNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CancelNightHealthCharacterNode? value)
		{
			int num = 18;
			int iD = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 38;
						break;
					}
					goto IL_02d5;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 14;
						break;
					}
					goto IL_02d5;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 26;
						break;
					}
					goto IL_02d5;
				case 5:
					if (6 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0242;
				case 10:
					if (5 <= b)
					{
						num = 51;
						break;
					}
					goto IL_041a;
				case 17:
					value = null;
					return;
				case 42:
					if (6 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0206;
				case 6:
					if (7 <= b)
					{
						num = 37;
						break;
					}
					return;
				case 33:
					value._name = text;
					goto IL_04c2;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 17;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 52;
					break;
				case 7:
					if (value == null)
					{
						goto IL_029e;
					}
					goto IL_04b6;
				case 55:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_04c2;
				case 19:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 9;
						break;
					}
					goto IL_02d5;
				case 27:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_063a;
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
					goto IL_04b6;
				case 9:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 1;
						break;
					}
					goto IL_02d5;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_02d5;
				case 11:
					if (3 <= b)
					{
						num = 8;
						break;
					}
					goto IL_093f;
				case 20:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 3;
						break;
					}
					goto IL_0683;
				case 36:
					value._name = text;
					goto IL_0426;
				case 49:
					value._tag = text2;
					goto IL_05ef;
				case 32:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_063a;
				case 29:
					value._ID = iD;
					goto IL_0139;
				case 37:
					value.nodeIndex = num2;
					return;
				case 51:
					value._ID = iD;
					goto IL_041a;
				case 54:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 47;
						break;
					}
					goto IL_02d5;
				case 40:
					value = new CancelNightHealthCharacterNode();
					num = (MemoryPackSerializer.release ? 20 : 41);
					break;
				case 47:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 16;
						break;
					}
					goto IL_02d5;
				case 21:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 50;
						break;
					}
					goto IL_02d5;
				case 31:
					if (2 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0426;
				case 46:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 4;
						break;
					}
					goto IL_066b;
				case 16:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 12;
						break;
					}
					goto IL_02d5;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_02d5;
				case 28:
					num = ((b <= b2) ? 30 : 13);
					break;
				case 15:
					value._inputPortValues = inputPortValues;
					goto IL_0206;
				case 13:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CancelNightHealthCharacterNode)), ((b2)), ((b)));
					return;
				case 3:
					value._UID = uID;
					goto IL_0683;
				case 2:
					if (5 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0139;
				case 24:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_029e;
				case 45:
					value._UID = uID;
					goto IL_084c;
				case 25:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_08e4;
				case 34:
					if (4 <= b)
					{
						num = 49;
						break;
					}
					goto IL_05ef;
				case 43:
					num = ((value != null) ? 23 : 24);
					break;
				case 52:
					b2 = (byte)num3;
					num = ((b != b2) ? 28 : 43);
					break;
				case 39:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 54;
						break;
					}
					goto IL_02d5;
				case 4:
					value._tag = text2;
					goto IL_066b;
				case 41:
					if ((1) <= b)
					{
						num = 45;
						break;
					}
					goto IL_084c;
				case 53:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 0:
					if (7 <= b)
					{
						num = 48;
						break;
					}
					return;
				case 8:
					value._grouptag = grouptag;
					goto IL_093f;
				case 1:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 21;
						break;
					}
					goto IL_02d5;
				case 30:
					num = ((value != null) ? 32 : 27);
					break;
				case 48:
					value.nodeIndex = num2;
					return;
				case 35:
					value._grouptag = grouptag;
					goto IL_08e4;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 22;
						break;
					}
					goto IL_02d5;
				case 44:
					{
						value._inputPortValues = inputPortValues;
						goto IL_0242;
					}
					IL_093f:
					num = 34;
					break;
					IL_063a:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 39 : 19);
						break;
					}
					goto IL_02d5;
					IL_0206:
					num = 6;
					break;
					IL_08e4:
					num = 46;
					break;
					IL_084c:
					num = 31;
					break;
					IL_04b6:
					num = 53;
					break;
					IL_029e:
					num = 40;
					break;
					IL_066b:
					num = 2;
					break;
					IL_041a:
					num = 5;
					break;
					IL_02d5:
					num = 7;
					break;
					IL_0242:
					num = 0;
					break;
					IL_0139:
					num = 42;
					break;
					IL_05ef:
					num = 10;
					break;
					IL_0426:
					num = 11;
					break;
					IL_04c2:
					num = 25;
					break;
					IL_0683:
					num = 55;
					break;
				}
			}
		}
	}
}
