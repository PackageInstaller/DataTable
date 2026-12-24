namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Collections/Lists")]
	[ContextDefinedInputs(new Type[] { typeof(Enum) })]
	[MemoryPackable(GenerateType.Object)]
	public class GetListEnum : FlowControlNode, IMemoryPackable<GetListEnum>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GetListEnumFormatter : MemoryPackFormatter<GetListEnum>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetListEnum value)
			{
				GetListEnum.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GetListEnum value)
			{
				GetListEnum.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(GetListEnum?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public ValueInput list;

			public ValueInput<int> index;

			internal object <RegisterPorts>b__0()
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
					return ((List<Enum>)((ValueInput)(list)).value)[((ValueInput<int>)(index)).value];
				}
				TraceRt.E0((258127804));
				goto IL_0020;
			}
		}

		[fsSerializeAs("_type")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		internal SerializedTypeInfo _type;

		private Type type
		{
			get
			{
				return (SerializedTypeInfo)(_type);
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_00b1;
				IL_00b1:
				num = 3;
				goto IL_0008;
				IL_0008:
				GetListEnum getListEnum2 = default;
				SerializedTypeInfo serializedTypeInfo2 = default;
				while (true)
				{
					GetListEnum getListEnum;
					SerializedTypeInfo serializedTypeInfo;
					switch (num)
					{
					case 0:
						getListEnum = getListEnum2;
						serializedTypeInfo = serializedTypeInfo2;
						TraceRt.WO((serializedTypeInfo), (191024890));
						goto IL_00c9;
					case 1:
						getListEnum2._type = serializedTypeInfo2;
						return;
					case 3:
						if ((SerializedTypeInfo)(_type) != value)
						{
							num = 4;
							continue;
						}
						return;
					case 4:
						{
							getListEnum = this;
							serializedTypeInfo = new SerializedTypeInfo(value);
							if (TraceRt.On)
							{
								serializedTypeInfo2 = serializedTypeInfo;
								getListEnum2 = getListEnum;
								num = 0;
								continue;
							}
							goto IL_00c9;
						}
						IL_00c9:
						serializedTypeInfo2 = serializedTypeInfo;
						getListEnum2 = getListEnum;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Add((-1202434328), (1584375431))));
				goto IL_00b1;
			}
		}

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_012b;
			IL_012b:
			num = 3;
			goto IL_000b;
			IL_000b:
			<>c__DisplayClass4_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					obj.list = ((FlowNode)(this)).AddValueInput((string)("list"), (Type)(((GetListEnum)(this)).type), (string)("list"));
					obj.index = ((FlowNode)(this)).AddValueInput<int>((string)("index"), (string)(""));
					if (((GetListEnum)(this)).type != typeof(List<Enum>))
					{
						num = 4;
						continue;
					}
					return;
				case 4:
					((FlowNode)(this)).AddValueOutput((string)("Item"), (Type)(((Type)(((GetListEnum)(this)).type)).RTGetGenericArguments()[0]), (ValueHandlerObject)(new ValueHandlerObject(obj.<RegisterPorts>b__0)), (string)(""));
					return;
				case 2:
					((GetListEnum)(this)).type = (Type)(typeof(List<Enum>));
					goto IL_008f;
				case 3:
					{
						obj = new <>c__DisplayClass4_0();
						if (((GetListEnum)(this)).type == null)
						{
							num = 2;
							continue;
						}
						goto IL_008f;
					}
					IL_008f:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((176162764));
			goto IL_012b;
		}

		static GetListEnum()
		{
			GetListEnum.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_115_default;
			__obf_state_115_1:
				if (!MemoryPackFormatterProvider.IsRegistered<GetListEnum[]>())
				{
					goto __obf_state_115_4;
				}
				goto IL_009d;
			__obf_state_115_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GetListEnum[]>)(new ArrayFormatter<GetListEnum>()));
				goto IL_009d;
			__obf_state_115_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GetListEnum>())
				{
					goto __obf_state_115_5;
				}
				goto IL_0063;
			__obf_state_115_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_115_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GetListEnum>)(new GetListEnumFormatter()));
				goto IL_0063;
			__obf_state_115_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_115_0;
					}
					return;
				}
			IL_009d:
				goto __obf_state_115_2;
			IL_0063:
				goto __obf_state_115_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetListEnum? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WritePackable(in value._type);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GetListEnum? value)
		{
			int num = 26;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			SerializedTypeInfo serializedTypeInfo = default;
			byte b2 = default;
			int num3 = default;
			int iD = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 38:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 32;
						break;
					}
					goto IL_04f1;
				case 50:
					if (4 <= b)
					{
						num = 42;
						break;
					}
					goto IL_014f;
				case 1:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 27;
						break;
					}
					goto IL_04f1;
				case 15:
					value._name = text;
					goto IL_03f6;
				case 39:
					value._inputPortValues = inputPortValues;
					goto IL_03de;
				case 36:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_04f1;
				case 55:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(SerializedTypeInfo?*)((UIntPtr)(&serializedTypeInfo)));
					if (b != 7)
					{
						num = 36;
						break;
					}
					goto IL_04f1;
				case 24:
					value._type = serializedTypeInfo;
					goto IL_0461;
				case 29:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_04f1;
				case 32:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 52;
						break;
					}
					goto IL_04f1;
				case 49:
					if (7 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0937;
				case 59:
					b2 = (byte)num3;
					num = ((b != b2) ? 14 : 31);
					break;
				case 9:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 10;
						break;
					}
					goto IL_04f1;
				case 25:
					value = new GetListEnum();
					num = ((!MemoryPackSerializer.release) ? 23 : 54);
					break;
				case 19:
					if (6 <= b)
					{
						num = 39;
						break;
					}
					goto IL_03de;
				case 0:
					value._UID = uID;
					goto IL_076f;
				case 27:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 47;
						break;
					}
					goto IL_04f1;
				case 58:
					if (2 <= b)
					{
						num = 15;
						break;
					}
					goto IL_03f6;
				case 22:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 46;
						break;
					}
					goto IL_04f1;
				case 5:
					if (3 <= b)
					{
						num = 61;
						break;
					}
					goto IL_07e4;
				case 53:
					value._ID = iD;
					goto IL_0655;
				case 3:
					if (4 <= b)
					{
						num = 57;
						break;
					}
					goto IL_0a23;
				case 46:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(SerializedTypeInfo?*)((UIntPtr)(&serializedTypeInfo)));
					if (b != 7)
					{
						num = 29;
						break;
					}
					goto IL_04f1;
				case 12:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value._type = serializedTypeInfo;
					value.nodeIndex = num2;
					return;
				case 31:
					num = ((value == null) ? 17 : 56);
					break;
				case 57:
					value._tag = text2;
					goto IL_0a23;
				case 51:
					value = null;
					return;
				case 56:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					serializedTypeInfo = value._type;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(SerializedTypeInfo?*)((UIntPtr)(&serializedTypeInfo)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_07d8;
				case 21:
					if (8 <= b)
					{
						num = 35;
						break;
					}
					return;
				case 23:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 44;
						break;
					}
					goto IL_0684;
				case 2:
					value._ID = iD;
					goto IL_050b;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 51;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 8 : 8);
					num = 59;
					break;
				case 45:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 38;
						break;
					}
					goto IL_04f1;
				case 8:
					value._inputPortValues = inputPortValues;
					goto IL_034f;
				case 52:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 30;
						break;
					}
					goto IL_04f1;
				case 14:
					num = ((b > b2) ? 6 : 60);
					break;
				case 17:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					serializedTypeInfo = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<SerializedTypeInfo>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0455;
				case 61:
					value._grouptag = grouptag;
					goto IL_07e4;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(GetListEnum)), ((b2)), ((b)));
					return;
				case 60:
					num = ((value == null) ? 40 : 37);
					break;
				case 4:
					if (2 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0690;
				case 54:
					if ((1) <= b)
					{
						num = 0;
						break;
					}
					goto IL_076f;
				case 20:
					value._grouptag = grouptag;
					goto IL_05fe;
				case 16:
					if (8 <= b)
					{
						num = 7;
						break;
					}
					return;
				case 48:
					if (7 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0461;
				case 11:
					if (5 <= b)
					{
						num = 2;
						break;
					}
					goto IL_050b;
				case 42:
					value._tag = text2;
					goto IL_014f;
				case 13:
					value._type = serializedTypeInfo;
					goto IL_0937;
				case 34:
					if (6 <= b)
					{
						num = 8;
						break;
					}
					goto IL_034f;
				case 10:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 1;
						break;
					}
					goto IL_04f1;
				case 30:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 33;
						break;
					}
					goto IL_04f1;
				case 18:
					if (5 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0655;
				case 7:
					value.nodeIndex = num2;
					return;
				case 37:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					serializedTypeInfo = value._type;
					num2 = value.nodeIndex;
					goto IL_08c1;
				case 41:
					if (value == null)
					{
						goto IL_0455;
					}
					goto IL_07d8;
				case 44:
					value._UID = uID;
					goto IL_0684;
				case 33:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 55;
						break;
					}
					goto IL_04f1;
				case 43:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_05fe;
				case 28:
					value._name = text;
					goto IL_0690;
				case 40:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					serializedTypeInfo = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_08c1;
				case 47:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 22;
						break;
					}
					goto IL_04f1;
				case 35:
					{
						value.nodeIndex = num2;
						return;
					}
					IL_0a23:
					num = 11;
					break;
					IL_08c1:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 45 : 9);
						break;
					}
					goto IL_04f1;
					IL_0655:
					num = 34;
					break;
					IL_0461:
					num = 21;
					break;
					IL_07e4:
					num = 50;
					break;
					IL_014f:
					num = 18;
					break;
					IL_05fe:
					num = 3;
					break;
					IL_076f:
					num = 4;
					break;
					IL_0690:
					num = 5;
					break;
					IL_0455:
					num = 25;
					break;
					IL_03de:
					num = 48;
					break;
					IL_034f:
					num = 49;
					break;
					IL_03f6:
					num = 43;
					break;
					IL_050b:
					num = 19;
					break;
					IL_0684:
					num = 58;
					break;
					IL_0937:
					num = 16;
					break;
					IL_07d8:
					num = 12;
					break;
					IL_04f1:
					num = 41;
					break;
				}
			}
		}
	}
}
