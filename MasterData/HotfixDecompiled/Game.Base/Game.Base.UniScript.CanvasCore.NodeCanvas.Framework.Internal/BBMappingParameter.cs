namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Internal
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class BBMappingParameter : BBObjectParameter, IMemoryPackable<BBMappingParameter>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class BBMappingParameterFormatter : MemoryPackFormatter<BBMappingParameter>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BBMappingParameter value)
			{
				BBMappingParameter.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref BBMappingParameter value)
			{
				BBMappingParameter.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(BBMappingParameter?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("_targetSubGraphVariableID")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		private string _targetSubGraphVariableID;

		[fsSerializeAs("_canRead")]
		[MemoryPackOrder(1)]
		[MemoryPackInclude]
		private bool _canRead;

		[fsSerializeAs("_canWrite")]
		[MemoryPackOrder(2)]
		[MemoryPackInclude]
		private bool _canWrite;

		public string targetSubGraphVariableID => _targetSubGraphVariableID;

		public bool canRead
		{
			get
			{
				return _canRead;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 3;
				goto IL_0008;
				IL_0008:
				BBMappingParameter bBMappingParameter = default;
				int num2 = default;
				while (true)
				{
					BBMappingParameter bBMappingParameter2;
					int num3;
					switch (num)
					{
					case 1:
						bBMappingParameter2 = bBMappingParameter;
						num3 = TraceRt.WI((num2), (1412822653 ^ 0x54DCC157));
						goto IL_0080;
					case 3:
						bBMappingParameter2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							bBMappingParameter = bBMappingParameter2;
							num = 1;
							continue;
						}
						goto IL_0080;
					case 2:
						{
							bBMappingParameter._canRead = (byte)num2 != 0;
							return;
						}
						IL_0080:
						num2 = num3;
						bBMappingParameter = bBMappingParameter2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E1((1576854589 ^ 0x4C9E4AD7), (value ? 1 : 0));
				goto IL_0020;
			}
		}

		public bool canWrite
		{
			get
			{
				return _canWrite;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0068;
				IL_0068:
				num = 0;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				BBMappingParameter bBMappingParameter = default;
				while (true)
				{
					BBMappingParameter bBMappingParameter2;
					int num3;
					switch (num)
					{
					case 0:
						bBMappingParameter2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							bBMappingParameter = bBMappingParameter2;
							num = 2;
							continue;
						}
						goto IL_007a;
					case 2:
						bBMappingParameter2 = bBMappingParameter;
						num3 = TraceRt.WI((num2), (279129161));
						goto IL_007a;
					case 1:
						{
							bBMappingParameter._canWrite = (byte)num2 != 0;
							return;
						}
						IL_007a:
						num2 = num3;
						bBMappingParameter = bBMappingParameter2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E1((378317393), (value ? 1 : 0));
				goto IL_0068;
			}
		}

		[MemoryPackConstructor]
		public BBMappingParameter()
		{
		}

		public BBMappingParameter(Variable subVariable)
		{
			_targetSubGraphVariableID = ((Variable)(subVariable)).ID;
			((BBObjectParameter)(this)).SetType((Type)(((Variable)(subVariable)).varType));
		}

		static BBMappingParameter()
		{
			BBMappingParameter.RegisterFormatter();
		}

		[Preserve]
		public new static void RegisterFormatter()
		{
						goto __obf_state_253_default;
			__obf_state_253_default:
				if (!MemoryPackFormatterProvider.IsRegistered<BBMappingParameter>())
				{
					goto __obf_state_253_1;
				}
				goto IL_006c;
			__obf_state_253_2:
				if (!MemoryPackFormatterProvider.IsRegistered<BBMappingParameter[]>())
				{
					goto __obf_state_253_3;
				}
				return;
			__obf_state_253_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<BBMappingParameter>)(new BBMappingParameterFormatter()));
				goto IL_006c;
			__obf_state_253_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<BBMappingParameter[]>)(new ArrayFormatter<BBMappingParameter>()));
					return;
				}
			IL_006c:
				goto __obf_state_253_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BBMappingParameter? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			BBMappingParameter? obj = value;
			if (obj != null)
			{
				((BBObjectParameter)(obj)).OnBeforeMemoryPackSerialize();
			}
			BBMappingParameter? obj2 = value;
			if (obj2 != null)
			{
				((BBParameter)(obj2)).OnBeforeSerialize();
			}
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._name);
			writer.WriteString(value._targetVariableID);
			writer.WriteString(value._type);
			writer.WriteValue(in value._value);
			writer.WriteString(value._targetSubGraphVariableID);
			writer.WriteUnmanaged(in value._canRead, in value._canWrite);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref BBMappingParameter? value)
		{
			int num = 33;
			byte b = default;
			object obj = default;
			bool flag = default;
			bool flag2 = default;
			byte b2 = default;
			int num2 = default;
			BBMappingParameter bBMappingParameter2 = default;
			BBMappingParameter bBMappingParameter = default;
			string text = default;
			string text2 = default;
			string text3 = default;
			string text4 = default;
			while (true)
			{
				switch (num)
				{
				case 41:
					if (6 <= b)
					{
						num = 56;
						break;
					}
					goto IL_088e;
				case 43:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(object?*)((UIntPtr)(&obj)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 49;
						break;
					}
					goto IL_0457;
				case 22:
					text3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 43;
						break;
					}
					goto IL_0457;
				case 51:
					text = value._name;
					text2 = value._targetVariableID;
					text3 = value._type;
					obj = value._value;
					text4 = value._targetSubGraphVariableID;
					flag = value._canRead;
					flag2 = value._canWrite;
					goto IL_05cf;
				case 37:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(BBMappingParameter)), ((b2)), ((b)));
					goto IL_0950;
				case 31:
					if (5 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0882;
				case 39:
					if (7 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0950;
				case 48:
					value = new BBMappingParameter();
					num = ((!MemoryPackSerializer.release) ? 30 : 19);
					break;
				case 54:
					text = null;
					text2 = null;
					text3 = null;
					obj = null;
					text4 = null;
					flag = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					goto IL_05cf;
				case 18:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 29;
						break;
					}
					goto IL_0457;
				case 12:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(object?*)((UIntPtr)(&obj)));
					if (b != 4)
					{
						num = 36;
						break;
					}
					goto IL_0457;
				case 52:
					b2 = (byte)num2;
					num = ((b == b2) ? 53 : 38);
					break;
				case 0:
					if (value != null)
					{
						goto IL_02d0;
					}
					goto IL_075a;
				case 24:
					if (7 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0950;
				case 38:
					num = ((b > b2) ? 37 : 3);
					break;
				case 36:
					text4 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 28;
						break;
					}
					goto IL_0457;
				case 28:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 6)
					{
						num = 2;
						break;
					}
					goto IL_0457;
				case 11:
					value = null;
					goto IL_0950;
				case 3:
					num = ((value != null) ? 51 : 54);
					break;
				case 53:
					num = ((value != null) ? 16 : 15);
					break;
				case 32:
					if (5 <= b)
					{
						num = 45;
						break;
					}
					goto IL_06b5;
				case 58:
					value._name = text;
					goto IL_0147;
				case 5:
					value._targetVariableID = text2;
					goto IL_0968;
				case 45:
					value._targetSubGraphVariableID = text4;
					goto IL_06b5;
				case 34:
					value._targetSubGraphVariableID = text4;
					goto IL_0882;
				case 57:
					value._canRead = flag;
					goto IL_031a;
				case 2:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 7)
					{
					}
					goto IL_0457;
				case 40:
					return;
				case 44:
					value._value = obj;
					goto IL_0520;
				case 50:
					value._canWrite = flag2;
					goto IL_0950;
				case 9:
					value._name = text;
					goto IL_074e;
				case 23:
					((BBObjectParameter)(bBMappingParameter2)).OnAfterMemoryPackDeserialize();
					goto case 21;
				case 7:
					value._name = text;
					value._targetVariableID = text2;
					value._type = text3;
					value._value = obj;
					value._targetSubGraphVariableID = text4;
					value._canRead = flag;
					value._canWrite = flag2;
					goto IL_0950;
				case 27:
				{
					BBMappingParameter? obj3 = value;
					if (obj3 == null)
					{
						bBMappingParameter = obj3;
						num = 40;
					}
					else
					{
						bBMappingParameter = obj3;
						num = 59;
					}
					break;
				}
				case 26:
					value._type = text3;
					goto IL_095c;
				case 47:
					value._type = text3;
					goto IL_0772;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 11;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 52;
					break;
				case 25:
					value._canWrite = flag2;
					goto IL_0950;
				case 49:
					text4 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 8;
						break;
					}
					goto IL_0457;
				case 29:
					text3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 12;
						break;
					}
					goto IL_0457;
				case 19:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 58;
						break;
					}
					goto IL_0147;
				case 42:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0612;
				case 35:
					if (3 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0772;
				case 1:
					if (4 <= b)
					{
						num = 6;
						break;
					}
					goto IL_01e3;
				case 20:
					value._targetVariableID = text2;
					goto IL_0612;
				case 6:
					value._value = obj;
					goto IL_01e3;
				case 4:
					if (6 <= b)
					{
						num = 57;
						break;
					}
					goto IL_031a;
				case 30:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 9;
						break;
					}
					goto IL_074e;
				case 10:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0968;
				case 21:
					num = 27;
					break;
				case 17:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 13;
						break;
					}
					goto IL_0457;
				case 61:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 44;
						break;
					}
					goto IL_0520;
				case 14:
					if (3 <= b)
					{
						num = 26;
						break;
					}
					goto IL_095c;
				case 16:
					text = value._name;
					text2 = value._targetVariableID;
					text3 = value._type;
					obj = value._value;
					text4 = value._targetSubGraphVariableID;
					flag = value._canRead;
					flag2 = value._canWrite;
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(object?*)((UIntPtr)(&obj)));
					text4 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					goto IL_02d0;
				case 55:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 18;
						break;
					}
					goto IL_0457;
				case 8:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 6)
					{
						num = 60;
						break;
					}
					goto IL_0457;
				case 56:
					value._canRead = flag;
					goto IL_088e;
				case 46:
				{
					BBMappingParameter? obj2 = value;
					if (obj2 == null)
					{
						bBMappingParameter2 = obj2;
						num = 21;
					}
					else
					{
						bBMappingParameter2 = obj2;
						num = 23;
					}
					break;
				}
				case 13:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 22;
						break;
					}
					goto IL_0457;
				case 60:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					_ = 7;
					goto IL_0457;
				case 15:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					obj = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<object>();
					text4 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&flag)), out *(bool*)((UIntPtr)(&flag2)));
					goto IL_075a;
				case 59:
					{
						((BBParameter)(bBMappingParameter)).OnAfterDeserialize();
						return;
					}
					IL_088e:
					num = 39;
					break;
					IL_0457:
					num = 0;
					break;
					IL_0882:
					num = 41;
					break;
					IL_01e3:
					num = 31;
					break;
					IL_0612:
					num = 35;
					break;
					IL_02d0:
					num = 7;
					break;
					IL_075a:
					num = 48;
					break;
					IL_0950:
					num = 46;
					break;
					IL_05cf:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 55 : 17);
						break;
					}
					goto IL_0457;
					IL_0772:
					num = 61;
					break;
					IL_095c:
					num = 1;
					break;
					IL_074e:
					num = 42;
					break;
					IL_0520:
					num = 32;
					break;
					IL_031a:
					num = 24;
					break;
					IL_0968:
					num = 14;
					break;
					IL_0147:
					num = 10;
					break;
					IL_06b5:
					num = 4;
					break;
				}
			}
		}
	}
}
