namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("Display分发事件", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("99e7cd", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class DisplayEventDispatchNode : TriggerNode, IMemoryPackable<DisplayEventDispatchNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class DisplayEventDispatchNodeFormatter : MemoryPackFormatter<DisplayEventDispatchNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DisplayEventDispatchNode value)
			{
				DisplayEventDispatchNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DisplayEventDispatchNode value)
			{
				DisplayEventDispatchNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("出口数量", 0)]
		[fsSerializeAs("outputCount")]
		[MemoryPackOrder(0)]
		public int outputCount = 1;

		[NonSerialized]
		public ValueInput<int[]> slotIndicesInput;

		[NonSerialized]
		public FlowOutput[] eventOutputs;

		public Flow cachedFlow;

		static DisplayEventDispatchNode()
		{
			DisplayEventDispatchNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_955_default;
			__obf_state_955_4:
				if (!MemoryPackFormatterProvider.IsRegistered<DisplayEventDispatchNode[]>())
				{
					goto __obf_state_955_1;
				}
				goto IL_0037;
			__obf_state_955_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_955_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DisplayEventDispatchNode>)(new DisplayEventDispatchNodeFormatter()));
				goto IL_0082;
			__obf_state_955_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DisplayEventDispatchNode[]>)(new ArrayFormatter<DisplayEventDispatchNode>()));
				goto IL_0037;
			__obf_state_955_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_955_0;
				}
				return;
			__obf_state_955_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<DisplayEventDispatchNode>())
					{
						goto __obf_state_955_5;
					}
					goto IL_0082;
				}
			IL_0037:
				goto __obf_state_955_2;
			IL_0082:
				goto __obf_state_955_4;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DisplayEventDispatchNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.outputCount, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DisplayEventDispatchNode? value)
		{
			int num = 23;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			int num3 = default;
			int num4 = default;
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
				case 51:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0821;
				case 1:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 26;
						break;
					}
					goto IL_0a3d;
				case 12:
					if ((1) <= b)
					{
						num = 15;
						break;
					}
					goto IL_015e;
				case 59:
					value._name = text;
					goto IL_044b;
				case 55:
					if ((1) <= b)
					{
						num = 18;
						break;
					}
					goto IL_0487;
				case 48:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 19;
						break;
					}
					goto IL_0a3d;
				case 5:
					value._inputPortValues = inputPortValues;
					goto IL_02e5;
				case 26:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 38;
						break;
					}
					goto IL_0a3d;
				case 56:
					if (4 <= b)
					{
						num = 39;
						break;
					}
					goto IL_05f2;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 33;
						break;
					}
					goto IL_0a3d;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 14;
						break;
					}
					goto IL_0a3d;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 7)
					{
						num = 34;
						break;
					}
					goto IL_0a3d;
				case 35:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.outputCount = num3;
					value.nodeIndex = num4;
					return;
				case 16:
					value.nodeIndex = num4;
					return;
				case 45:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.outputCount;
					num4 = value.nodeIndex;
					goto IL_041b;
				case 50:
					if (value == null)
					{
						goto IL_0309;
					}
					goto IL_06f3;
				case 44:
					num = ((value != null) ? 45 : 54);
					break;
				case 19:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 11;
						break;
					}
					goto IL_0a3d;
				case 30:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 48;
						break;
					}
					goto IL_0a3d;
				case 4:
					value._grouptag = grouptag;
					goto IL_0821;
				case 43:
					value.outputCount = num3;
					goto IL_06b6;
				case 36:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 25;
						break;
					}
					goto IL_0a3d;
				case 13:
					value._inputPortValues = inputPortValues;
					goto IL_05c2;
				case 49:
					if (5 <= b)
					{
						num = 0;
						break;
					}
					goto IL_04e6;
				case 52:
					num = ((value != null) ? 17 : 57);
					break;
				case 8:
					if (8 <= b)
					{
						num = 16;
						break;
					}
					return;
				case 57:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&num3)), out *(int*)((UIntPtr)(&num4)));
					goto IL_0309;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 8 : 8);
						num = 10;
					}
					else
					{
						num = 20;
					}
					break;
				case 0:
					value._ID = iD;
					goto IL_04e6;
				case 28:
					value = new DisplayEventDispatchNode();
					num = ((!MemoryPackSerializer.release) ? 55 : 12);
					break;
				case 32:
					value.outputCount = num3;
					goto IL_0345;
				case 17:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.outputCount;
					num4 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					goto IL_06f3;
				case 24:
					value._name = text;
					goto IL_09de;
				case 21:
					if (3 <= b)
					{
						num = 31;
						break;
					}
					goto IL_09d2;
				case 9:
					num = ((b > b2) ? 40 : 44);
					break;
				case 29:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_09de;
				case 39:
					value._tag = text2;
					goto IL_05f2;
				case 31:
					value._grouptag = grouptag;
					goto IL_09d2;
				case 15:
					value._UID = uID;
					goto IL_015e;
				case 6:
					if (6 <= b)
					{
						num = 5;
						break;
					}
					goto IL_02e5;
				case 7:
					value._tag = text2;
					goto IL_01a9;
				case 42:
					if (2 <= b)
					{
						num = 59;
						break;
					}
					goto IL_044b;
				case 41:
					value.nodeIndex = num4;
					return;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					_ = 8;
					goto IL_0a3d;
				case 2:
					if (8 <= b)
					{
						num = 41;
						break;
					}
					return;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 8)
					{
					}
					goto IL_0a3d;
				case 40:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(DisplayEventDispatchNode)), ((b2)), ((b)));
					return;
				case 3:
					if (6 <= b)
					{
						num = 13;
						break;
					}
					goto IL_05c2;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 58;
						break;
					}
					goto IL_0a3d;
				case 46:
					value._ID = iD;
					goto IL_032d;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 7)
					{
						num = 22;
						break;
					}
					goto IL_0a3d;
				case 20:
					value = null;
					return;
				case 37:
					if (7 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0345;
				case 38:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 36;
						break;
					}
					goto IL_0a3d;
				case 60:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 30;
						break;
					}
					goto IL_0a3d;
				case 54:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num3 = 0;
					num4 = 0;
					goto IL_041b;
				case 53:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 7;
						break;
					}
					goto IL_01a9;
				case 61:
					if (5 <= b)
					{
						num = 46;
						break;
					}
					goto IL_032d;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 27;
						break;
					}
					goto IL_0a3d;
				case 10:
					b2 = (byte)num2;
					num = ((b != b2) ? 9 : 52);
					break;
				case 18:
					value._UID = uID;
					goto IL_0487;
				case 47:
					{
						if (7 <= b)
						{
							num = 43;
							break;
						}
						goto IL_06b6;
					}
					IL_06b6:
					num = 2;
					break;
					IL_02e5:
					num = 47;
					break;
					IL_0821:
					num = 56;
					break;
					IL_032d:
					num = 3;
					break;
					IL_06f3:
					num = 35;
					break;
					IL_0309:
					num = 28;
					break;
					IL_041b:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 60 : 1);
						break;
					}
					goto IL_0a3d;
					IL_01a9:
					num = 61;
					break;
					IL_0a3d:
					num = 50;
					break;
					IL_0487:
					num = 29;
					break;
					IL_09d2:
					num = 53;
					break;
					IL_09de:
					num = 21;
					break;
					IL_0345:
					num = 8;
					break;
					IL_044b:
					num = 51;
					break;
					IL_015e:
					num = 42;
					break;
					IL_05f2:
					num = 49;
					break;
					IL_04e6:
					num = 6;
					break;
					IL_05c2:
					num = 37;
					break;
				}
			}
		}
	}
}
