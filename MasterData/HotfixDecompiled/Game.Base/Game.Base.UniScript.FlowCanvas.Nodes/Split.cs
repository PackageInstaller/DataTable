namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Description("Split the Flow in multiple directions. Calls all outputs in the same frame but in order", "")]
	[Name("Split", 90)]
	[MemoryPackable(GenerateType.Object)]
	public class Split : FlowControlNode, IMemoryPackable<Split>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SplitFormatter : MemoryPackFormatter<Split>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Split value)
			{
				Split.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Split value)
			{
				Split.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Split?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public List<FlowOutput> outs;

			public Split <>4__this;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0087;
				IL_0087:
				num = 0;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						((FlowOutput)(outs[num2])).Call((f));
						num2 += 1;
						goto IL_0031;
					case 0:
						num2 = 0;
						goto IL_0031;
					case 3:
						{
							if (num2 < <>4__this._portCount)
							{
								num = 1;
								continue;
							}
							return;
						}
						IL_0031:
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Multiply((-1486893203), (1052424290))));
				goto IL_0087;
			}
		}

		[ExposeField]
		[fsSerializeAs("_portCount")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		[GatherPortsCallback]
		[DelayedField]
		internal int _portCount = 4;

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_00cf;
			IL_00cf:
			num = 4;
			goto IL_000b;
			IL_000b:
			List<FlowOutput> list = default;
			FlowOutput flowOutput = default;
			<>c__DisplayClass1_0 obj = default;
			int num2 = default;
			while (true)
			{
				List<FlowOutput> list2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 5:
					list2 = list;
					flowOutput2 = flowOutput;
					TraceRt.WS((533394976));
					goto IL_012d;
				case 1:
					list2 = obj.outs;
					flowOutput2 = ((FlowNode)(this)).AddFlowOutput((string)(num2.ToString()), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						list = list2;
						num = 5;
						continue;
					}
					goto IL_012d;
				case 4:
					obj = new <>c__DisplayClass1_0();
					obj.<>4__this = this;
					obj.outs = new List<FlowOutput>();
					num2 = 0;
					goto IL_0046;
				case 3:
					list.Add(flowOutput);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0046;
				case 2:
					num = ((num2 < _portCount) ? 1 : 0);
					continue;
				case 0:
					{
						((FlowNode)(this)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_012d:
					flowOutput = flowOutput2;
					list = list2;
					num = 3;
					continue;
					IL_0046:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((249320811));
			goto IL_00cf;
		}

		static Split()
		{
			Split.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_99_default;
			__obf_state_99_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Split[]>)(new ArrayFormatter<Split>()));
				goto IL_003f;
			__obf_state_99_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_99_0;
				}
				return;
			__obf_state_99_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_99_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Split>)(new SplitFormatter()));
				goto IL_008d;
			__obf_state_99_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Split[]>())
				{
					goto __obf_state_99_3;
				}
				goto IL_003f;
			__obf_state_99_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Split>())
					{
						goto __obf_state_99_4;
					}
					goto IL_008d;
				}
			IL_003f:
				goto __obf_state_99_1;
			IL_008d:
				goto __obf_state_99_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Split? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value._portCount, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Split? value)
		{
			int num = 41;
			byte b = default;
			int num2 = default;
			int portCount = default;
			int iD = default;
			int num3 = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 52;
						break;
					}
					goto IL_01ff;
				case 35:
					value.nodeIndex = num2;
					return;
				case 37:
					value = null;
					return;
				case 56:
					value._tag = text2;
					goto IL_059b;
				case 46:
					value._portCount = portCount;
					goto IL_03bd;
				case 20:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 42;
						break;
					}
					goto IL_01ff;
				case 24:
					value._ID = iD;
					goto IL_0696;
				case 58:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&portCount)));
					if (b != 7)
					{
						num = 8;
						break;
					}
					goto IL_01ff;
				case 13:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0882;
				case 45:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_01ff;
				case 61:
					if (6 <= b)
					{
						num = 53;
						break;
					}
					goto IL_02b8;
				case 40:
					value._grouptag = grouptag;
					goto IL_03d5;
				case 27:
					if ((1) <= b)
					{
						num = 59;
						break;
					}
					goto IL_0672;
				case 28:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 11;
						break;
					}
					goto IL_01ff;
				case 1:
					if (4 <= b)
					{
						num = 16;
						break;
					}
					goto IL_056d;
				case 6:
					num = ((value == null) ? 14 : 25);
					break;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
						num = 54;
					}
					else
					{
						num = 37;
					}
					break;
				case 55:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value._portCount = portCount;
					value.nodeIndex = num2;
					return;
				case 44:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Split)), ((b2)), ((b)));
					return;
				case 42:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 12;
						break;
					}
					goto IL_01ff;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 29;
						break;
					}
					goto IL_01ff;
				case 25:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					portCount = value._portCount;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&portCount)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_02d0;
				case 11:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 32;
						break;
					}
					goto IL_01ff;
				case 31:
					value._grouptag = grouptag;
					goto IL_06ec;
				case 7:
					value.nodeIndex = num2;
					return;
				case 23:
					if (5 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0696;
				case 36:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 22;
						break;
					}
					goto IL_01ff;
				case 0:
					value = new Split();
					num = ((!MemoryPackSerializer.release) ? 27 : 33);
					break;
				case 29:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&portCount)));
					if (b != 7)
					{
						num = 45;
						break;
					}
					goto IL_01ff;
				case 51:
					num = ((value != null) ? 4 : 34);
					break;
				case 39:
					value._UID = uID;
					goto IL_082f;
				case 4:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					portCount = value._portCount;
					num2 = value.nodeIndex;
					goto IL_01e7;
				case 5:
					if (6 <= b)
					{
						num = 15;
						break;
					}
					goto IL_07aa;
				case 19:
					if (5 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0170;
				case 53:
					value._inputPortValues = inputPortValues;
					goto IL_02b8;
				case 50:
					if (8 <= b)
					{
						num = 35;
						break;
					}
					return;
				case 57:
					num = ((b <= b2) ? 51 : 44);
					break;
				case 12:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 26;
						break;
					}
					goto IL_01ff;
				case 43:
					value._ID = iD;
					goto IL_0170;
				case 60:
					value._portCount = portCount;
					goto IL_0977;
				case 30:
					if (8 <= b)
					{
						num = 7;
						break;
					}
					return;
				case 3:
					if (2 <= b)
					{
						num = 38;
						break;
					}
					goto IL_076c;
				case 22:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 17;
						break;
					}
					goto IL_01ff;
				case 47:
					if (7 <= b)
					{
						num = 60;
						break;
					}
					goto IL_0977;
				case 18:
					if (value != null)
					{
						goto IL_02d0;
					}
					goto IL_0381;
				case 34:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					portCount = 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01e7;
				case 10:
					if (3 <= b)
					{
						num = 31;
						break;
					}
					goto IL_06ec;
				case 54:
					b2 = (byte)num3;
					num = ((b == b2) ? 6 : 57);
					break;
				case 59:
					value._UID = uID;
					goto IL_0672;
				case 52:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 20;
						break;
					}
					goto IL_01ff;
				case 9:
					value._name = text;
					goto IL_0882;
				case 21:
					if (4 <= b)
					{
						num = 56;
						break;
					}
					goto IL_059b;
				case 48:
					if (7 <= b)
					{
						num = 46;
						break;
					}
					goto IL_03bd;
				case 33:
					if ((1) <= b)
					{
						num = 39;
						break;
					}
					goto IL_082f;
				case 14:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&portCount)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0381;
				case 16:
					value._tag = text2;
					goto IL_056d;
				case 17:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 28;
						break;
					}
					goto IL_01ff;
				case 8:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_01ff;
				case 32:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 58;
						break;
					}
					goto IL_01ff;
				case 49:
					if (3 <= b)
					{
						num = 40;
						break;
					}
					goto IL_03d5;
				case 38:
					value._name = text;
					goto IL_076c;
				case 15:
					{
						value._inputPortValues = inputPortValues;
						goto IL_07aa;
					}
					IL_02d0:
					num = 55;
					break;
					IL_0882:
					num = 10;
					break;
					IL_0381:
					num = 0;
					break;
					IL_0696:
					num = 61;
					break;
					IL_076c:
					num = 49;
					break;
					IL_0977:
					num = 30;
					break;
					IL_01ff:
					num = 18;
					break;
					IL_03bd:
					num = 50;
					break;
					IL_056d:
					num = 19;
					break;
					IL_0170:
					num = 5;
					break;
					IL_07aa:
					num = 47;
					break;
					IL_01e7:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 2 : 36);
						break;
					}
					goto IL_01ff;
					IL_059b:
					num = 23;
					break;
					IL_082f:
					num = 3;
					break;
					IL_0672:
					num = 13;
					break;
					IL_03d5:
					num = 21;
					break;
					IL_02b8:
					num = 48;
					break;
					IL_06ec:
					num = 1;
					break;
				}
			}
		}
	}
}
