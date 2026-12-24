namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Iterators")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Can be used within a For Loop or For Each node, to Break the iteration.", "")]
	[MemoryPackable(GenerateType.Object)]
	public class Break : FlowControlNode, IMemoryPackable<Break>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class BreakFormatter : MemoryPackFormatter<Break>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Break value)
			{
				Break.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Break value)
			{
				Break.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Break?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		protected unsafe override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((FlowNode)(this)).AddFlowInput((string)("Break"), (FlowHandler)((FlowHandler)((Flow f) =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 0;
						goto IL_0008;
					}
					goto IL_0032;
					IL_0032:
					num2 = 1;
					goto IL_0008;
					IL_0008:
					switch (num2)
					{
					case 1:
						((Flow*)((nint)(&f)))->Break((FlowNode)(this));
						return;
					}
					TraceRt.E0((480545003));
					goto IL_0032;
				})), (string)(""));
				return;
			}
			TraceRt.E0((424113566));
			goto IL_003a;
		}

		static Break()
		{
			Break.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_88_default;
			__obf_state_88_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Break>)(new BreakFormatter()));
				goto IL_0070;
			__obf_state_88_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Break[]>)(new ArrayFormatter<Break>()));
				goto IL_0068;
			__obf_state_88_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_88_1;
				}
				return;
			__obf_state_88_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Break[]>())
				{
					goto __obf_state_88_5;
				}
				goto IL_0068;
			__obf_state_88_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_88_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Break>())
					{
						goto __obf_state_88_2;
					}
					goto IL_0070;
				}
			IL_0068:
				goto __obf_state_88_4;
			IL_0070:
				goto __obf_state_88_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Break? value) where TBufferWriter : class, IBufferWriter<byte>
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

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Break? value)
		{
			int num = 41;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			int iD = default;
			int num3 = default;
			byte b2 = default;
			int num2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 50:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 45;
						break;
					}
					goto IL_083f;
				case 12:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_04fe;
				case 5:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_08cc;
				case 45:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 7)
					{
					}
					goto IL_083f;
				case 18:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 22;
						break;
					}
					goto IL_083f;
				case 13:
					if (7 <= b)
					{
						num = 9;
						break;
					}
					return;
				case 38:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_083f;
				case 44:
					if (4 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0491;
				case 16:
					value._name = text2;
					goto IL_06e1;
				case 21:
					value._ID = iD;
					goto IL_03fc;
				case 49:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Break)), ((b2)), ((b)));
					return;
				case 39:
					value._inputPortValues = inputPortValues;
					goto IL_0816;
				case 4:
					if (6 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0816;
				case 48:
					value = null;
					return;
				case 46:
					value._UID = uID;
					goto IL_0604;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 1;
					}
					else
					{
						num = 48;
					}
					break;
				case 1:
					b2 = (byte)num2;
					num = ((b != b2) ? 15 : 27);
					break;
				case 23:
					value._tag = text;
					goto IL_06f7;
				case 11:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 18;
						break;
					}
					goto IL_083f;
				case 47:
					value._name = text2;
					goto IL_0227;
				case 51:
					value._inputPortValues = inputPortValues;
					goto IL_0371;
				case 33:
					value._grouptag = grouptag;
					goto IL_072a;
				case 8:
					if (2 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0227;
				case 53:
					if ((1) <= b)
					{
						num = 42;
						break;
					}
					goto IL_0668;
				case 35:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 50;
						break;
					}
					goto IL_083f;
				case 6:
					if ((1) <= b)
					{
						num = 46;
						break;
					}
					goto IL_0604;
				case 40:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 52:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_06e1;
				case 55:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 35;
						break;
					}
					goto IL_083f;
				case 28:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 55;
						break;
					}
					goto IL_083f;
				case 2:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 25;
						break;
					}
					goto IL_083f;
				case 42:
					value._UID = uID;
					goto IL_0668;
				case 0:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 31;
						break;
					}
					goto IL_083f;
				case 3:
					if (5 <= b)
					{
						num = 21;
						break;
					}
					goto IL_03fc;
				case 36:
					if (6 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0371;
				case 9:
					value.nodeIndex = num3;
					return;
				case 34:
					value = new Break();
					num = (MemoryPackSerializer.release ? 53 : 6);
					break;
				case 14:
					num = ((value == null) ? 43 : 5);
					break;
				case 10:
					if (5 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0110;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 2;
						break;
					}
					goto IL_083f;
				case 43:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num3 = 0;
					goto IL_08cc;
				case 19:
					value.nodeIndex = num3;
					return;
				case 17:
					value._ID = iD;
					goto IL_0110;
				case 7:
					value._grouptag = grouptag;
					goto IL_0620;
				case 22:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 26;
						break;
					}
					goto IL_083f;
				case 32:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_0736;
				case 29:
					value._tag = text;
					goto IL_0491;
				case 54:
					if (7 <= b)
					{
						num = 19;
						break;
					}
					return;
				case 25:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 7;
					goto IL_083f;
				case 24:
					if (3 <= b)
					{
						num = 33;
						break;
					}
					goto IL_072a;
				case 31:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 28;
						break;
					}
					goto IL_083f;
				case 30:
					if (3 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0620;
				case 37:
					if (value == null)
					{
						goto IL_04fe;
					}
					goto IL_0736;
				case 15:
					num = ((b > b2) ? 49 : 14);
					break;
				case 20:
					if (4 <= b)
					{
						num = 23;
						break;
					}
					goto IL_06f7;
				case 27:
					{
						num = ((value != null) ? 32 : 12);
						break;
					}
					IL_06f7:
					num = 10;
					break;
					IL_083f:
					num = 37;
					break;
					IL_0736:
					num = 40;
					break;
					IL_0620:
					num = 20;
					break;
					IL_0110:
					num = 36;
					break;
					IL_0604:
					num = 8;
					break;
					IL_08cc:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 0 : 38);
						break;
					}
					goto IL_083f;
					IL_0816:
					num = 13;
					break;
					IL_03fc:
					num = 4;
					break;
					IL_06e1:
					num = 24;
					break;
					IL_04fe:
					num = 34;
					break;
					IL_0668:
					num = 52;
					break;
					IL_0491:
					num = 3;
					break;
					IL_072a:
					num = 44;
					break;
					IL_0371:
					num = 54;
					break;
					IL_0227:
					num = 30;
					break;
				}
			}
		}
	}
}
