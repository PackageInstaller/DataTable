namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Description("Utility node to merge the flow. It's exactly the same as connecting multiple Flow outputs to the same Flow input.", "")]
	[Name("Merge", 89)]
	[MemoryPackable(GenerateType.Object)]
	public class Merge : FlowControlNode, IMemoryPackable<Merge>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class MergeFormatter : MemoryPackFormatter<Merge>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Merge value)
			{
				Merge.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Merge value)
			{
				Game.Base.UniScript.FlowCanvas.Nodes.Merge.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Game.Base.UniScript.FlowCanvas.Nodes.Merge?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[ExposeField]
		[fsSerializeAs("_portCount")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		[DelayedField]
		[GatherPortsCallback]
		internal int _portCount = 4;

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_00cb;
			IL_00cb:
			num = 1;
			goto IL_0008;
			IL_0008:
			FlowOutput flowOutput = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					flowOutput = ((FlowNode)(this)).AddFlowOutput((string)("Out"), (string)(""));
					num2 = 0;
					goto IL_006f;
				case 0:
					if (num2 < _portCount)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					{
						((FlowNode)(this)).AddFlowInput((string)(num2.ToString()), (FlowHandler)(new FlowHandler(flowOutput.Call)), (string)(""));
						num2 = ExprUtility.Add((num2), (1));
						goto IL_006f;
					}
					IL_006f:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((415121443));
			goto IL_00cb;
		}

		static Merge()
		{
			Game.Base.UniScript.FlowCanvas.Nodes.Merge.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_97_default;
			__obf_state_97_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_97_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.FlowCanvas.Nodes.Merge>)(new MergeFormatter()));
				goto IL_002e;
			__obf_state_97_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.FlowCanvas.Nodes.Merge>())
				{
					goto __obf_state_97_4;
				}
				goto IL_002e;
			__obf_state_97_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.FlowCanvas.Nodes.Merge[]>())
				{
					goto __obf_state_97_3;
				}
				goto IL_00ae;
			__obf_state_97_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.FlowCanvas.Nodes.Merge[]>)(new ArrayFormatter<Merge>()));
				goto IL_00ae;
			__obf_state_97_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_97_0;
					}
					return;
				}
			IL_002e:
				goto __obf_state_97_2;
			IL_00ae:
				goto __obf_state_97_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Merge? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Merge? value)
		{
			int num = 9;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			int num2 = default;
			int portCount = default;
			int num3 = default;
			string text2 = default;
			int iD = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					value._inputPortValues = inputPortValues;
					goto IL_0771;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 8 : 8);
						num = 42;
					}
					else
					{
						num = 26;
					}
					break;
				case 23:
					if (5 <= b)
					{
						num = 16;
						break;
					}
					goto IL_08e1;
				case 38:
					value._portCount = portCount;
					goto IL_08bd;
				case 34:
					if (3 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0629;
				case 10:
					if (3 <= b)
					{
						num = 54;
						break;
					}
					goto IL_02e4;
				case 24:
					if (8 <= b)
					{
						num = 48;
						break;
					}
					return;
				case 56:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 8)
					{
					}
					goto IL_039e;
				case 19:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 37;
						break;
					}
					goto IL_039e;
				case 44:
					value._tag = text2;
					goto IL_0412;
				case 43:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					portCount = value._portCount;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&portCount)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_0203;
				case 15:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 45;
						break;
					}
					goto IL_06ee;
				case 26:
					value = null;
					return;
				case 35:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_039e;
				case 16:
					value._ID = iD;
					goto IL_08e1;
				case 32:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 7;
						break;
					}
					goto IL_039e;
				case 52:
					if ((1) <= b)
					{
						num = 41;
						break;
					}
					goto IL_0172;
				case 47:
					if (4 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0412;
				case 42:
					b2 = (byte)num2;
					num = ((b != b2) ? 51 : 17);
					break;
				case 30:
					value._UID = uID;
					goto IL_08a5;
				case 3:
					value._grouptag = grouptag;
					goto IL_0629;
				case 2:
					value._inputPortValues = inputPortValues;
					goto IL_08ed;
				case 45:
					value._tag = text2;
					goto IL_06ee;
				case 11:
					if (7 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0956;
				case 55:
					if (6 <= b)
					{
						num = 2;
						break;
					}
					goto IL_08ed;
				case 59:
					value._name = text;
					goto IL_05ed;
				case 4:
					if (7 <= b)
					{
						num = 38;
						break;
					}
					goto IL_08bd;
				case 22:
					if (8 <= b)
					{
						num = 57;
						break;
					}
					return;
				case 6:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&portCount)));
					if (b != 7)
					{
						num = 36;
						break;
					}
					goto IL_039e;
				case 25:
					value = new Merge();
					num = (MemoryPackSerializer.release ? 52 : 53);
					break;
				case 18:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 60;
						break;
					}
					goto IL_039e;
				case 12:
					value._name = text;
					goto IL_01cb;
				case 8:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 6;
						break;
					}
					goto IL_039e;
				case 14:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value._portCount = portCount;
					value.nodeIndex = num3;
					return;
				case 49:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 35;
						break;
					}
					goto IL_039e;
				case 1:
					if (value != null)
					{
						goto IL_0203;
					}
					goto IL_03d8;
				case 61:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					portCount = value._portCount;
					num3 = value.nodeIndex;
					goto IL_0922;
				case 17:
					num = ((value != null) ? 43 : 58);
					break;
				case 29:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&portCount)));
					if (b != 7)
					{
						num = 56;
						break;
					}
					goto IL_039e;
				case 53:
					if ((1) <= b)
					{
						num = 30;
						break;
					}
					goto IL_08a5;
				case 13:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					portCount = 0;
					num3 = 0;
					goto IL_0922;
				case 48:
					value.nodeIndex = num3;
					return;
				case 39:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 29;
						break;
					}
					goto IL_039e;
				case 31:
					num = ((value != null) ? 61 : 13);
					break;
				case 46:
					if (2 <= b)
					{
						num = 59;
						break;
					}
					goto IL_05ed;
				case 36:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 8;
					goto IL_039e;
				case 57:
					value.nodeIndex = num3;
					return;
				case 51:
					num = ((b > b2) ? 5 : 31);
					break;
				case 40:
					value._portCount = portCount;
					goto IL_0956;
				case 33:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 19;
						break;
					}
					goto IL_039e;
				case 50:
					if (6 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0771;
				case 21:
					value._ID = iD;
					goto IL_094a;
				case 58:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&portCount)), out *(int*)((UIntPtr)(&num3)));
					goto IL_03d8;
				case 37:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 39;
						break;
					}
					goto IL_039e;
				case 7:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 8;
						break;
					}
					goto IL_039e;
				case 54:
					value._grouptag = grouptag;
					goto IL_02e4;
				case 5:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Merge)), ((b2)), ((b)));
					return;
				case 20:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 32;
						break;
					}
					goto IL_039e;
				case 28:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_01cb;
				case 60:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 20;
						break;
					}
					goto IL_039e;
				case 41:
					value._UID = uID;
					goto IL_0172;
				case 27:
					{
						if (5 <= b)
						{
							num = 21;
							break;
						}
						goto IL_094a;
					}
					IL_08a5:
					num = 46;
					break;
					IL_02e4:
					num = 47;
					break;
					IL_094a:
					num = 50;
					break;
					IL_0629:
					num = 15;
					break;
					IL_0172:
					num = 28;
					break;
					IL_08bd:
					num = 22;
					break;
					IL_0922:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 49 : 18);
						break;
					}
					goto IL_039e;
					IL_06ee:
					num = 23;
					break;
					IL_0203:
					num = 14;
					break;
					IL_03d8:
					num = 25;
					break;
					IL_0412:
					num = 27;
					break;
					IL_01cb:
					num = 34;
					break;
					IL_0771:
					num = 11;
					break;
					IL_039e:
					num = 1;
					break;
					IL_08e1:
					num = 55;
					break;
					IL_05ed:
					num = 10;
					break;
					IL_0956:
					num = 24;
					break;
					IL_08ed:
					num = 4;
					break;
				}
			}
		}
	}
}
