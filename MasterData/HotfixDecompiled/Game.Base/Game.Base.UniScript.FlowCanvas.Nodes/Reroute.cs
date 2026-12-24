namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Description("整理连线.", "")]
	[Name("Reroute", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class Reroute : FlowControlNode, IMemoryPackable<Reroute>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class RerouteFormatter : MemoryPackFormatter<Reroute>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Reroute value)
			{
				Reroute.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Reroute value)
			{
				Reroute.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Reroute?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				FlowOutput flowOutput = ((FlowNode)(this)).AddFlowOutput((string)("Out"), (string)(""));
				((FlowNode)(this)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(flowOutput.Call)), (string)(""));
				return;
			}
			}
			TraceRt.E0((ExprUtility.Add((1194467134), (-950106249))));
			goto IL_0020;
		}

		static Reroute()
		{
			Reroute.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_98_default;
			__obf_state_98_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Reroute[]>)(new ArrayFormatter<Reroute>()));
				goto IL_0071;
			__obf_state_98_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Reroute[]>())
				{
					goto __obf_state_98_1;
				}
				goto IL_0071;
			__obf_state_98_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_98_2;
				}
				return;
			__obf_state_98_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Reroute>())
				{
					goto __obf_state_98_3;
				}
				goto IL_009b;
			__obf_state_98_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Reroute>)(new RerouteFormatter()));
				goto IL_009b;
			__obf_state_98_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_0071:
				goto __obf_state_98_0;
			IL_009b:
				goto __obf_state_98_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Reroute? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Reroute? value)
		{
			int num = 20;
			byte b = default;
			int num2 = default;
			int num3 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 35:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 19;
						break;
					}
					goto IL_03d4;
				case 9:
					if (6 <= b)
					{
						num = 34;
						break;
					}
					goto IL_01b7;
				case 44:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_03d4;
				case 0:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 38;
						break;
					}
					goto IL_03d4;
				case 53:
					value.nodeIndex = num2;
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 11;
					}
					else
					{
						num = 47;
					}
					break;
				case 38:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 26;
						break;
					}
					goto IL_03d4;
				case 49:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					goto IL_026a;
				case 54:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 36;
						break;
					}
					goto IL_03d4;
				case 23:
					value._grouptag = grouptag;
					goto IL_0704;
				case 31:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 7;
						break;
					}
					goto IL_03d4;
				case 46:
					value._tag = text2;
					goto IL_0760;
				case 40:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_026a;
				case 24:
					if (6 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0801;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 45;
						break;
					}
					goto IL_03d4;
				case 55:
					num = ((value == null) ? 49 : 40);
					break;
				case 34:
					value._inputPortValues = inputPortValues;
					goto IL_01b7;
				case 41:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 35;
						break;
					}
					goto IL_03d4;
				case 13:
					if ((1) <= b)
					{
						num = 29;
						break;
					}
					goto IL_079a;
				case 30:
					value._ID = iD;
					goto IL_02cf;
				case 17:
					if (4 <= b)
					{
						num = 5;
						break;
					}
					goto IL_057b;
				case 43:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0704;
				case 1:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 12:
					value._inputPortValues = inputPortValues;
					goto IL_0801;
				case 48:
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
					goto IL_0118;
				case 22:
					if (5 <= b)
					{
						num = 30;
						break;
					}
					goto IL_02cf;
				case 11:
					b2 = (byte)num3;
					num = ((b == b2) ? 50 : 25);
					break;
				case 27:
					value._grouptag = grouptag;
					goto IL_083c;
				case 5:
					value._tag = text2;
					goto IL_057b;
				case 18:
					value = new Reroute();
					num = ((!MemoryPackSerializer.release) ? 14 : 13);
					break;
				case 42:
					if (2 <= b)
					{
						num = 52;
						break;
					}
					goto IL_02fd;
				case 39:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Reroute)), ((b2)), ((b)));
					return;
				case 14:
					if ((1) <= b)
					{
						num = 37;
						break;
					}
					goto IL_08e8;
				case 28:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_03d4;
				case 3:
					if (5 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0891;
				case 7:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_03d4;
				case 33:
					if (value != null)
					{
						goto IL_0118;
					}
					goto IL_0404;
				case 21:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 41;
						break;
					}
					goto IL_03d4;
				case 4:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0404;
				case 15:
					if (4 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0760;
				case 16:
					if (7 <= b)
					{
						num = 53;
						break;
					}
					return;
				case 25:
					num = ((b <= b2) ? 55 : 39);
					break;
				case 8:
					if (7 <= b)
					{
						num = 2;
						break;
					}
					return;
				case 36:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 44;
						break;
					}
					goto IL_03d4;
				case 29:
					value._UID = uID;
					goto IL_079a;
				case 37:
					value._UID = uID;
					goto IL_08e8;
				case 51:
					value._name = text;
					goto IL_0209;
				case 6:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_083c;
				case 2:
					value.nodeIndex = num2;
					return;
				case 52:
					value._name = text;
					goto IL_02fd;
				case 45:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 28;
						break;
					}
					goto IL_03d4;
				case 32:
					value._ID = iD;
					goto IL_0891;
				case 10:
					if (2 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0209;
				case 19:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 54;
						break;
					}
					goto IL_03d4;
				case 50:
					num = ((value != null) ? 48 : 4);
					break;
				case 47:
					{
						value = null;
						return;
					}
					IL_079a:
					num = 10;
					break;
					IL_0209:
					num = 43;
					break;
					IL_0801:
					num = 8;
					break;
					IL_0404:
					num = 18;
					break;
					IL_0760:
					num = 22;
					break;
					IL_0891:
					num = 9;
					break;
					IL_08e8:
					num = 42;
					break;
					IL_02fd:
					num = 6;
					break;
					IL_0704:
					num = 17;
					break;
					IL_083c:
					num = 15;
					break;
					IL_03d4:
					num = 33;
					break;
					IL_0118:
					num = 1;
					break;
					IL_026a:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 21 : 31);
						break;
					}
					goto IL_03d4;
					IL_01b7:
					num = 16;
					break;
					IL_057b:
					num = 3;
					break;
					IL_02cf:
					num = 24;
					break;
				}
			}
		}
	}
}
