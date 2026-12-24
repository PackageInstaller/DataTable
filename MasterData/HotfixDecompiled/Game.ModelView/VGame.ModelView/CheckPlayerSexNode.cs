namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("判断账号性别", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class CheckPlayerSexNode : TriggerNode, IMemoryPackable<CheckPlayerSexNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CheckPlayerSexNodeFormatter : MemoryPackFormatter<CheckPlayerSexNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckPlayerSexNode value)
			{
				CheckPlayerSexNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CheckPlayerSexNode value)
			{
				CheckPlayerSexNode.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput manOutput;

		[NonSerialized]
		public FlowOutput womenOutput;

		[NonSerialized]
		public FlowOutput unknowOutput;

		static CheckPlayerSexNode()
		{
			CheckPlayerSexNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_899_default;
			__obf_state_899_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CheckPlayerSexNode>())
				{
					goto __obf_state_899_3;
				}
				goto IL_003c;
			__obf_state_899_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_899_1;
				}
				return;
			__obf_state_899_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_899_2:
				if (!MemoryPackFormatterProvider.IsRegistered<CheckPlayerSexNode[]>())
				{
					goto __obf_state_899_4;
				}
				goto IL_0026;
			__obf_state_899_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CheckPlayerSexNode[]>)(new ArrayFormatter<CheckPlayerSexNode>()));
				goto IL_0026;
			__obf_state_899_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CheckPlayerSexNode>)(new CheckPlayerSexNodeFormatter()));
					goto IL_003c;
				}
			IL_0026:
				goto __obf_state_899_5;
			IL_003c:
				goto __obf_state_899_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckPlayerSexNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CheckPlayerSexNode? value)
		{
			int num = 25;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (6 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0392;
				case 24:
					b2 = (byte)num3;
					num = ((b == b2) ? 48 : 34);
					break;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 27;
						break;
					}
					goto IL_0145;
				case 46:
					if ((1) <= b)
					{
						num = 37;
						break;
					}
					goto IL_0416;
				case 35:
					value._ID = iD;
					goto IL_0217;
				case 26:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_07a4;
				case 37:
					value._UID = uID;
					goto IL_0416;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 11;
						break;
					}
					goto IL_0145;
				case 34:
					num = ((b <= b2) ? 22 : 17);
					break;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_0145;
				case 48:
					num = ((value == null) ? 10 : 23);
					break;
				case 1:
					if (2 <= b)
					{
						num = 42;
						break;
					}
					goto IL_083a;
				case 10:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0861;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_0145;
				case 19:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 16;
						break;
					}
					goto IL_0145;
				case 36:
					if (value != null)
					{
						goto IL_00f3;
					}
					goto IL_0861;
				case 2:
					if (5 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0690;
				case 22:
					num = ((value == null) ? 49 : 41);
					break;
				case 6:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0217;
				case 18:
					value._inputPortValues = inputPortValues;
					goto IL_0392;
				case 21:
					value = new CheckPlayerSexNode();
					num = (MemoryPackSerializer.release ? 28 : 46);
					break;
				case 40:
					value.nodeIndex = num2;
					return;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 32;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 24;
					break;
				case 32:
					value = null;
					return;
				case 30:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 44;
						break;
					}
					goto IL_0145;
				case 52:
					value._tag = text2;
					goto IL_04a7;
				case 4:
					if (7 <= b)
					{
						num = 40;
						break;
					}
					return;
				case 42:
					value._name = text;
					goto IL_083a;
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
					goto IL_00f3;
				case 38:
					if (3 <= b)
					{
						num = 14;
						break;
					}
					goto IL_08e0;
				case 49:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0151;
				case 14:
					value._grouptag = grouptag;
					goto IL_08e0;
				case 55:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 47;
						break;
					}
					goto IL_0145;
				case 47:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 31;
						break;
					}
					goto IL_0145;
				case 45:
					value._grouptag = grouptag;
					goto IL_07a4;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 20;
						break;
					}
					goto IL_0145;
				case 29:
					value._UID = uID;
					goto IL_0939;
				case 15:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_08ec;
				case 17:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CheckPlayerSexNode)), ((b2)), ((b)));
					return;
				case 28:
					if ((1) <= b)
					{
						num = 29;
						break;
					}
					goto IL_0939;
				case 5:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 54:
					if (6 <= b)
					{
						num = 9;
						break;
					}
					goto IL_027b;
				case 0:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 19;
						break;
					}
					goto IL_0145;
				case 44:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_0145;
				case 12:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 33;
						break;
					}
					goto IL_0145;
				case 3:
					value.nodeIndex = num2;
					return;
				case 39:
					if (7 <= b)
					{
						num = 3;
						break;
					}
					return;
				case 33:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 55;
						break;
					}
					goto IL_0145;
				case 53:
					if (4 <= b)
					{
						num = 52;
						break;
					}
					goto IL_04a7;
				case 13:
					value._name = text;
					goto IL_08ec;
				case 7:
					value._ID = iD;
					goto IL_0690;
				case 51:
					value._tag = text2;
					goto IL_0352;
				case 43:
					if (4 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0352;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 50;
						break;
					}
					goto IL_0145;
				case 9:
					value._inputPortValues = inputPortValues;
					goto IL_027b;
				case 41:
					{
						uID = value._UID;
						text = value._name;
						grouptag = value._grouptag;
						text2 = value._tag;
						iD = value._ID;
						inputPortValues = value._inputPortValues;
						num2 = value.nodeIndex;
						goto IL_0151;
					}
					IL_0352:
					num = 2;
					break;
					IL_07a4:
					num = 53;
					break;
					IL_0690:
					num = 54;
					break;
					IL_00f3:
					num = 5;
					break;
					IL_027b:
					num = 39;
					break;
					IL_0217:
					num = 8;
					break;
					IL_08ec:
					num = 38;
					break;
					IL_0939:
					num = 15;
					break;
					IL_0861:
					num = 21;
					break;
					IL_0151:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 30 : 12);
						break;
					}
					goto IL_0145;
					IL_083a:
					num = 26;
					break;
					IL_08e0:
					num = 43;
					break;
					IL_04a7:
					num = 6;
					break;
					IL_0416:
					num = 1;
					break;
					IL_0392:
					num = 4;
					break;
					IL_0145:
					num = 36;
					break;
				}
			}
		}
	}
}
