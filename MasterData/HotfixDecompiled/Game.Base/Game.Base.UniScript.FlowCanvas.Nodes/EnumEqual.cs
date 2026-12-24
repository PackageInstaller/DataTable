namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/Enum")]
	[ContextDefinedInputs(new Type[] { typeof(Enum) })]
	[MemoryPackable(GenerateType.Object)]
	public class EnumEqual : FlowControlNode, IMemoryPackable<EnumEqual>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class EnumEqualFormatter : MemoryPackFormatter<EnumEqual>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref EnumEqual value)
			{
				EnumEqual.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref EnumEqual value)
			{
				EnumEqual.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(EnumEqual?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public ValueInput selector;

			public ValueInput value;

			internal bool <RegisterPorts>b__0()
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return Convert.ToInt32(((ValueInput)(selector)).value) == Convert.ToInt32(((ValueInput)(value)).value);
				}
				TraceRt.E0((101648544));
				goto IL_0029;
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
					num = 1;
					goto IL_0008;
				}
				goto IL_003d;
				IL_003d:
				num = 3;
				goto IL_0008;
				IL_0008:
				EnumEqual enumEqual = default;
				SerializedTypeInfo serializedTypeInfo = default;
				while (true)
				{
					EnumEqual enumEqual2;
					SerializedTypeInfo serializedTypeInfo2;
					switch (num)
					{
					case 3:
						if ((SerializedTypeInfo)(_type) != value)
						{
							num = 4;
							continue;
						}
						return;
					case 0:
						enumEqual2 = enumEqual;
						serializedTypeInfo2 = serializedTypeInfo;
						TraceRt.WO((serializedTypeInfo2), (373202131));
						goto IL_00b1;
					case 4:
						enumEqual2 = this;
						serializedTypeInfo2 = new SerializedTypeInfo(value);
						if (TraceRt.On)
						{
							serializedTypeInfo = serializedTypeInfo2;
							enumEqual = enumEqual2;
							num = 0;
							continue;
						}
						goto IL_00b1;
					case 2:
						{
							enumEqual._type = serializedTypeInfo;
							return;
						}
						IL_00b1:
						serializedTypeInfo = serializedTypeInfo2;
						enumEqual = enumEqual2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((146185713));
				goto IL_003d;
			}
		}

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0035;
			IL_0035:
			num = 3;
			goto IL_0008;
			IL_0008:
			<>c__DisplayClass4_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					obj = new <>c__DisplayClass4_0();
					if (((EnumEqual)(this)).type == null)
					{
						num = 0;
						continue;
					}
					goto IL_00c1;
				case 2:
					obj.selector = ((FlowNode)(this)).AddValueInput((string)(((EnumEqual)(this)).type.Name), (Type)(((EnumEqual)(this)).type), (string)("Enum"));
					if (((EnumEqual)(this)).type != typeof(Enum))
					{
						num = 1;
						continue;
					}
					return;
				case 0:
					((EnumEqual)(this)).type = (Type)(typeof(Enum));
					goto IL_00c1;
				case 1:
					{
						obj.value = ((FlowNode)(this)).AddValueInput((string)("Value"), (Type)(((EnumEqual)(this)).type), (string)(""));
						((FlowNode)(this)).AddValueOutput((string)("Equal"), (ValueHandler<bool>)(new ValueHandler<bool>(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_00c1:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((317442566));
			goto IL_0035;
		}

		static EnumEqual()
		{
			EnumEqual.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_170_default;
			__obf_state_170_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EnumEqual>)(new EnumEqualFormatter()));
				goto IL_006d;
			__obf_state_170_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_170_0;
				}
				return;
			__obf_state_170_default:
				if (!MemoryPackFormatterProvider.IsRegistered<EnumEqual>())
				{
					goto __obf_state_170_5;
				}
				goto IL_006d;
			__obf_state_170_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EnumEqual[]>)(new ArrayFormatter<EnumEqual>()));
				goto IL_0026;
			__obf_state_170_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_170_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<EnumEqual[]>())
					{
						goto __obf_state_170_1;
					}
					goto IL_0026;
				}
			IL_006d:
				goto __obf_state_170_4;
			IL_0026:
				goto __obf_state_170_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref EnumEqual? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref EnumEqual? value)
		{
			int num = 35;
			SerializedTypeInfo serializedTypeInfo = default;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 32:
					value._type = serializedTypeInfo;
					goto IL_02cf;
				case 34:
					value._name = text;
					goto IL_08a0;
				case 56:
					if (3 <= b)
					{
						num = 26;
						break;
					}
					goto IL_048c;
				case 2:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_08ea;
				case 59:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					serializedTypeInfo = null;
					num2 = 0;
					goto IL_0437;
				case 19:
					value._UID = uID;
					goto IL_058f;
				case 60:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 42;
						break;
					}
					goto IL_0166;
				case 49:
					value._type = serializedTypeInfo;
					goto IL_09c0;
				case 41:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 8;
					goto IL_0166;
				case 20:
					value._ID = iD;
					goto IL_02e7;
				case 13:
					if (7 <= b)
					{
						num = 32;
						break;
					}
					goto IL_02cf;
				case 27:
					value.nodeIndex = num2;
					return;
				case 30:
					value._ID = iD;
					goto IL_05d0;
				case 33:
					value._inputPortValues = inputPortValues;
					goto IL_0498;
				case 12:
					if (8 <= b)
					{
						num = 0;
						break;
					}
					return;
				case 36:
					if (7 <= b)
					{
						num = 49;
						break;
					}
					goto IL_09c0;
				case 5:
					if (value != null)
					{
						goto IL_0131;
					}
					goto IL_0269;
				case 51:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					serializedTypeInfo = value._type;
					num2 = value.nodeIndex;
					goto IL_0437;
				case 29:
					if (5 <= b)
					{
						num = 30;
						break;
					}
					goto IL_05d0;
				case 14:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(SerializedTypeInfo?*)((UIntPtr)(&serializedTypeInfo)));
					if (b != 7)
					{
						num = 11;
						break;
					}
					goto IL_0166;
				case 58:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 9;
						break;
					}
					goto IL_0166;
				case 39:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					serializedTypeInfo = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<SerializedTypeInfo>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0269;
				case 52:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0299;
				case 7:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 53;
						break;
					}
					goto IL_0166;
				case 3:
					if (8 <= b)
					{
						num = 27;
						break;
					}
					return;
				case 1:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 37;
						break;
					}
					goto IL_0781;
				case 50:
					value._UID = uID;
					goto IL_08b8;
				case 25:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(EnumEqual)), ((b2)), ((b)));
					return;
				case 6:
					num = ((value != null) ? 28 : 39);
					break;
				case 54:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 19;
						break;
					}
					goto IL_058f;
				case 23:
					value._grouptag = grouptag;
					goto IL_08ea;
				case 18:
					if (6 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0498;
				case 0:
					value.nodeIndex = num2;
					return;
				case 38:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 21;
						break;
					}
					goto IL_0166;
				case 9:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_0166;
				case 40:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value._type = serializedTypeInfo;
					value.nodeIndex = num2;
					return;
				case 28:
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
					goto IL_0131;
				case 37:
					value._tag = text2;
					goto IL_0781;
				case 8:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 38;
						break;
					}
					goto IL_0166;
				case 24:
					value._inputPortValues = inputPortValues;
					goto IL_0182;
				case 61:
					if (4 <= b)
					{
						num = 31;
						break;
					}
					goto IL_025d;
				case 55:
					num = ((b <= b2) ? 4 : 25);
					break;
				case 47:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 44;
						break;
					}
					goto IL_0166;
				case 26:
					value._grouptag = grouptag;
					goto IL_048c;
				case 10:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_0166;
				case 43:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 60;
						break;
					}
					goto IL_0166;
				case 44:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(SerializedTypeInfo?*)((UIntPtr)(&serializedTypeInfo)));
					if (b != 7)
					{
						num = 41;
						break;
					}
					goto IL_0166;
				case 42:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 47;
						break;
					}
					goto IL_0166;
				case 45:
					if (2 <= b)
					{
						num = 34;
						break;
					}
					goto IL_08a0;
				case 48:
					if (6 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0182;
				case 31:
					value._tag = text2;
					goto IL_025d;
				case 16:
					value._name = text;
					goto IL_0299;
				case 46:
					value = new EnumEqual();
					num = (MemoryPackSerializer.release ? 54 : 22);
					break;
				case 11:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 8)
					{
					}
					goto IL_0166;
				case 15:
					b2 = (byte)num3;
					num = ((b != b2) ? 55 : 6);
					break;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = (MemoryPackSerializer.release ? 8 : 8);
						num = 15;
					}
					else
					{
						num = 17;
					}
					break;
				case 4:
					num = ((value == null) ? 59 : 51);
					break;
				case 17:
					value = null;
					return;
				case 21:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 14;
						break;
					}
					goto IL_0166;
				case 22:
					if ((1) <= b)
					{
						num = 50;
						break;
					}
					goto IL_08b8;
				case 53:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 43;
						break;
					}
					goto IL_0166;
				case 57:
					{
						if (5 <= b)
						{
							num = 20;
							break;
						}
						goto IL_02e7;
					}
					IL_0299:
					num = 56;
					break;
					IL_08a0:
					num = 2;
					break;
					IL_0166:
					num = 5;
					break;
					IL_0131:
					num = 40;
					break;
					IL_0269:
					num = 46;
					break;
					IL_08ea:
					num = 1;
					break;
					IL_0498:
					num = 13;
					break;
					IL_05d0:
					num = 48;
					break;
					IL_02e7:
					num = 18;
					break;
					IL_025d:
					num = 57;
					break;
					IL_0182:
					num = 36;
					break;
					IL_09c0:
					num = 3;
					break;
					IL_02cf:
					num = 12;
					break;
					IL_058f:
					num = 52;
					break;
					IL_08b8:
					num = 45;
					break;
					IL_0781:
					num = 29;
					break;
					IL_0437:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 58 : 7);
						break;
					}
					goto IL_0166;
					IL_048c:
					num = 61;
					break;
				}
			}
		}
	}
}
