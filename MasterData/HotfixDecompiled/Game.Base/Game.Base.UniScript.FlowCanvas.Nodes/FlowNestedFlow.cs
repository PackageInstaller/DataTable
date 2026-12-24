namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Name("Sub Flow", 0)]
	[DropReferenceType(typeof(FlowGraph))]
	[Game.Base.UniScript.CanvasCore.Design.Icon("FS", false, "")]
	[MemoryPackable(GenerateType.Object)]
	public class FlowNestedFlow : FlowNestedBase<FlowGraph>, IMemoryPackable<FlowNestedFlow>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FlowNestedFlowFormatter : MemoryPackFormatter<FlowNestedFlow>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FlowNestedFlow value)
			{
				FlowNestedFlow.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FlowNestedFlow value)
			{
				FlowNestedFlow.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(FlowNestedFlow?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		static FlowNestedFlow()
		{
			FlowNestedFlow.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_182_default;
			__obf_state_182_3:
				if (!MemoryPackFormatterProvider.IsRegistered<List<BBMappingParameter>>())
				{
					goto __obf_state_182_5;
				}
				goto IL_00a0;
			__obf_state_182_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_182_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<BBMappingParameter>>)(new ListFormatter<BBMappingParameter>()));
				goto IL_00a0;
			__obf_state_182_default:
				if (!MemoryPackFormatterProvider.IsRegistered<FlowNestedFlow>())
				{
					goto __obf_state_182_0;
				}
				goto IL_0071;
			__obf_state_182_7:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_182_4;
				}
				return;
			__obf_state_182_6:
				if (!MemoryPackFormatterProvider.IsRegistered<FlowNestedFlow[]>())
				{
					goto __obf_state_182_1;
				}
				goto IL_00c4;
			__obf_state_182_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FlowNestedFlow[]>)(new ArrayFormatter<FlowNestedFlow>()));
				goto IL_00c4;
			__obf_state_182_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<FlowNestedFlow>)(new FlowNestedFlowFormatter()));
					goto IL_0071;
				}
			IL_00c4:
				goto __obf_state_182_3;
			IL_00a0:
				goto __obf_state_182_7;
			IL_0071:
				goto __obf_state_182_6;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FlowNestedFlow? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			ListFormatter.SerializePackable(ref writer, value._variablesMap);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FlowNestedFlow? value)
		{
			int num = 50;
			List<BBMappingParameter> list = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			int num2 = default;
			int iD = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 27:
					value = null;
					return;
				case 17:
					value._variablesMap = list;
					goto IL_05e1;
				case 32:
					value._grouptag = grouptag;
					goto IL_054c;
				case 0:
					if (7 <= b)
					{
						num = 31;
						break;
					}
					return;
				case 44:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 7)
					{
					}
					goto IL_081d;
				case 48:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 46;
						break;
					}
					goto IL_081d;
				case 9:
					b2 = (byte)num2;
					num = ((b != b2) ? 7 : 39);
					break;
				case 2:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 40;
						break;
					}
					goto IL_081d;
				case 43:
					ListFormatter.DeserializePackable(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(List<BBMappingParameter?>?*)((UIntPtr)(&list)));
					if (b != 2)
					{
						num = 20;
						break;
					}
					goto IL_081d;
				case 13:
					value = new FlowNestedFlow();
					num = ((!MemoryPackSerializer.release) ? 11 : 3);
					break;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 6)
					{
						num = 52;
						break;
					}
					goto IL_081d;
				case 12:
					uID = value._UID;
					list = value._variablesMap;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					goto IL_0558;
				case 24:
					value._ID = iD;
					goto IL_0703;
				case 38:
					value._ID = iD;
					goto IL_07db;
				case 52:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					_ = 7;
					goto IL_081d;
				case 19:
					if (7 <= b)
					{
						num = 42;
						break;
					}
					return;
				case 6:
					uID = value._UID;
					list = value._variablesMap;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					ListFormatter.DeserializePackable(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(List<BBMappingParameter?>?*)((UIntPtr)(&list)));
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					goto IL_0483;
				case 28:
					ListFormatter.DeserializePackable(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(List<BBMappingParameter?>?*)((UIntPtr)(&list)));
					if (b != 2)
					{
						num = 48;
						break;
					}
					goto IL_081d;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 27;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 9;
					break;
				case 25:
					num = ((value != null) ? 12 : 51);
					break;
				case 3:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_0528;
				case 18:
					value._variablesMap = list;
					goto IL_0630;
				case 1:
					value._UID = uID;
					value._variablesMap = list;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					return;
				case 49:
					if (value != null)
					{
						goto IL_0483;
					}
					goto IL_0585;
				case 10:
					if (5 <= b)
					{
						num = 30;
						break;
					}
					goto IL_03c7;
				case 47:
					if (4 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0763;
				case 11:
					if ((1) <= b)
					{
						num = 8;
						break;
					}
					goto IL_0900;
				case 40:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 6)
					{
						num = 44;
						break;
					}
					goto IL_081d;
				case 39:
					num = ((value != null) ? 6 : 15);
					break;
				case 8:
					value._UID = uID;
					goto IL_0900;
				case 37:
					value._grouptag = grouptag;
					goto IL_0763;
				case 20:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 5;
						break;
					}
					goto IL_081d;
				case 35:
					value._name = text;
					goto IL_02c2;
				case 30:
					value._tag = text2;
					goto IL_03c7;
				case 21:
					if (4 <= b)
					{
						num = 32;
						break;
					}
					goto IL_054c;
				case 4:
					if (5 <= b)
					{
						num = 29;
						break;
					}
					goto IL_029c;
				case 51:
					uID = null;
					list = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					goto IL_0558;
				case 45:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(FlowNestedFlow)), ((b2)), ((b)));
					return;
				case 22:
					if (2 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0630;
				case 54:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 43;
						break;
					}
					goto IL_081d;
				case 42:
					value._inputPortValues = inputPortValues;
					return;
				case 7:
					num = ((b > b2) ? 45 : 25);
					break;
				case 53:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_014e;
				case 5:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 16;
						break;
					}
					goto IL_081d;
				case 14:
					value._UID = uID;
					goto IL_0528;
				case 34:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_02c2;
				case 29:
					value._tag = text2;
					goto IL_029c;
				case 33:
					if (6 <= b)
					{
						num = 38;
						break;
					}
					goto IL_07db;
				case 23:
					value._name = text;
					goto IL_014e;
				case 31:
					value._inputPortValues = inputPortValues;
					return;
				case 41:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_05e1;
				case 46:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 2;
						break;
					}
					goto IL_081d;
				case 16:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 26;
						break;
					}
					goto IL_081d;
				case 15:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					list = ListFormatter.DeserializePackable<BBMappingParameter>(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)));
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					goto IL_0585;
				case 36:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 28;
						break;
					}
					goto IL_081d;
				case 55:
					{
						if (6 <= b)
						{
							num = 24;
							break;
						}
						goto IL_0703;
					}
					IL_0483:
					num = 1;
					break;
					IL_014e:
					num = 47;
					break;
					IL_054c:
					num = 4;
					break;
					IL_07db:
					num = 0;
					break;
					IL_029c:
					num = 33;
					break;
					IL_02c2:
					num = 21;
					break;
					IL_0703:
					num = 19;
					break;
					IL_0558:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 36 : 54);
						break;
					}
					goto IL_081d;
					IL_0900:
					num = 41;
					break;
					IL_05e1:
					num = 34;
					break;
					IL_0763:
					num = 10;
					break;
					IL_03c7:
					num = 55;
					break;
					IL_0585:
					num = 13;
					break;
					IL_0630:
					num = 53;
					break;
					IL_0528:
					num = 22;
					break;
					IL_081d:
					num = 49;
					break;
				}
			}
		}
	}
}
