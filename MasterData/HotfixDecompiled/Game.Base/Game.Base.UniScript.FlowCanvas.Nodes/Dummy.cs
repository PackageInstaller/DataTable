namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Name("Identity", 100)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Use for organization.", "")]
	[MemoryPackable(GenerateType.Object)]
	public class Dummy : FlowControlNode, IMemoryPackable<Dummy>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class DummyFormatter : MemoryPackFormatter<Dummy>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Dummy value)
			{
				Dummy.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Dummy value)
			{
				Dummy.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Dummy?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override string name => null;

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				FlowOutput fOut = ((FlowNode)(this)).AddFlowOutput((string)(" "), (string)("Out"));
				((FlowNode)(this)).AddFlowInput((string)(" "), (string)("In"), (FlowHandler)((FlowHandler)((Flow f) =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 1;
						goto IL_0008;
					}
					goto IL_0037;
					IL_0037:
					num2 = 0;
					goto IL_0008;
					IL_0008:
					switch (num2)
					{
					case 0:
						((FlowOutput)(fOut)).Call((f));
						return;
					}
					TraceRt.E0((476133753));
					goto IL_0037;
				})));
				return;
			}
			}
			TraceRt.E0((391197775));
			goto IL_0029;
		}

		static Dummy()
		{
			Dummy.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_93_default;
			__obf_state_93_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dummy>)(new DummyFormatter()));
				goto IL_00b4;
			__obf_state_93_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dummy[]>)(new ArrayFormatter<Dummy>()));
				goto IL_009e;
			__obf_state_93_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_93_1;
				}
				return;
			__obf_state_93_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_93_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dummy[]>())
				{
					goto __obf_state_93_4;
				}
				goto IL_009e;
			__obf_state_93_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dummy>())
					{
						goto __obf_state_93_2;
					}
					goto IL_00b4;
				}
			IL_009e:
				goto __obf_state_93_3;
			IL_00b4:
				goto __obf_state_93_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Dummy? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Dummy? value)
		{
			int num = 35;
			int num2 = default;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string text2 = default;
			string grouptag = default;
			while (true)
			{
				switch (num)
				{
				case 33:
					value._UID = uID;
					goto IL_08a0;
				case 27:
					value.nodeIndex = num2;
					return;
				case 20:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 30;
						break;
					}
					goto IL_0117;
				case 1:
					value.nodeIndex = num2;
					return;
				case 47:
					if (7 <= b)
					{
						num = 27;
						break;
					}
					return;
				case 53:
					value._UID = uID;
					goto IL_0718;
				case 6:
					value._ID = iD;
					goto IL_0230;
				case 23:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0230;
				case 5:
					value._tag = text2;
					goto IL_07bf;
				case 54:
					value._inputPortValues = inputPortValues;
					goto IL_085f;
				case 34:
					value._tag = text2;
					goto IL_0353;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 15;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 29;
					break;
				case 13:
					if (2 <= b)
					{
						num = 21;
						break;
					}
					goto IL_056d;
				case 25:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 12;
						break;
					}
					goto IL_0117;
				case 48:
					if (4 <= b)
					{
						num = 5;
						break;
					}
					goto IL_07bf;
				case 21:
					value._name = text;
					goto IL_056d;
				case 15:
					value = null;
					return;
				case 50:
					value = new Dummy();
					num = (MemoryPackSerializer.release ? 38 : 51);
					break;
				case 36:
					value._ID = iD;
					goto IL_035f;
				case 29:
					b2 = (byte)num3;
					num = ((b == b2) ? 46 : 3);
					break;
				case 45:
					if (3 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0658;
				case 40:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_0117;
				case 16:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0294;
				case 39:
					if (6 <= b)
					{
						num = 54;
						break;
					}
					goto IL_085f;
				case 31:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 17;
						break;
					}
					goto IL_0117;
				case 19:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Dummy)), ((b2)), ((b)));
					return;
				case 37:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 44;
						break;
					}
					goto IL_0117;
				case 51:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 53;
						break;
					}
					goto IL_0718;
				case 14:
					if (2 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0561;
				case 26:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 4;
						break;
					}
					goto IL_0117;
				case 52:
					value._grouptag = grouptag;
					goto IL_091a;
				case 30:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 8;
						break;
					}
					goto IL_0117;
				case 11:
					if (value != null)
					{
						goto IL_0294;
					}
					goto IL_0579;
				case 2:
					value._name = text;
					goto IL_0561;
				case 18:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 24:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 34;
						break;
					}
					goto IL_0353;
				case 42:
					if (6 <= b)
					{
						num = 28;
						break;
					}
					goto IL_01ca;
				case 4:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 0;
						break;
					}
					goto IL_0117;
				case 17:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_0117;
				case 38:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 33;
						break;
					}
					goto IL_08a0;
				case 43:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0348;
				case 28:
					value._inputPortValues = inputPortValues;
					goto IL_01ca;
				case 8:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 40;
						break;
					}
					goto IL_0117;
				case 7:
					if (3 <= b)
					{
						num = 52;
						break;
					}
					goto IL_091a;
				case 3:
					num = ((b <= b2) ? 32 : 19);
					break;
				case 12:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 20;
						break;
					}
					goto IL_0117;
				case 32:
					num = ((value == null) ? 10 : 43);
					break;
				case 49:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 25;
						break;
					}
					goto IL_0117;
				case 22:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0579;
				case 0:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 37;
						break;
					}
					goto IL_0117;
				case 41:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					return;
				case 10:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0348;
				case 46:
					num = ((value != null) ? 16 : 22);
					break;
				case 9:
					if (5 <= b)
					{
						num = 36;
						break;
					}
					goto IL_035f;
				case 55:
					value._grouptag = grouptag;
					goto IL_0658;
				case 44:
					{
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
						if (b != 7)
						{
						}
						goto IL_0117;
					}
					IL_035f:
					num = 39;
					break;
					IL_0230:
					num = 42;
					break;
					IL_0348:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 49 : 31);
						break;
					}
					goto IL_0117;
					IL_0718:
					num = 14;
					break;
					IL_056d:
					num = 7;
					break;
					IL_01ca:
					num = 41;
					break;
					IL_08a0:
					num = 13;
					break;
					IL_0579:
					num = 50;
					break;
					IL_0117:
					num = 11;
					break;
					IL_091a:
					num = 48;
					break;
					IL_0561:
					num = 45;
					break;
					IL_0353:
					num = 9;
					break;
					IL_085f:
					num = 47;
					break;
					IL_0294:
					num = 18;
					break;
					IL_07bf:
					num = 23;
					break;
					IL_0658:
					num = 24;
					break;
				}
			}
		}
	}
}
