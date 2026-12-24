namespace Cfg.Svrglobalconf
{
	public sealed class CSvrGlobalConf : IMessage<CSvrGlobalConf>, IMessage, IEquatable<CSvrGlobalConf>, IDeepCloneable<CSvrGlobalConf>, IBufferMessage
	{
		private static readonly MessageParser<CSvrGlobalConf> _parser = new MessageParser<CSvrGlobalConf>(() => new CSvrGlobalConf());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private string iD_ = "";

		public const int ValueFieldNumber = 2;

		private string value_ = "";

		public const int ValueTypeFieldNumber = 3;

		private EValueType valueType_;

		public const int DescFieldNumber = 4;

		private string desc_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<CSvrGlobalConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSvrglobalconfReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CSvrGlobalConf.Descriptor;

		[DebuggerNonUserCode]
		public string ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Value
		{
			get
			{
				return value_;
			}
			set
			{
				value_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public EValueType ValueType
		{
			get
			{
				return valueType_;
			}
			set
			{
				valueType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Desc
		{
			get
			{
				return desc_;
			}
			set
			{
				desc_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public CSvrGlobalConf()
		{
		}

		[DebuggerNonUserCode]
		public CSvrGlobalConf(CSvrGlobalConf other)
			: this()
		{
			iD_ = other.iD_;
			value_ = other.value_;
			valueType_ = other.valueType_;
			desc_ = other.desc_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CSvrGlobalConf Clone()
		{
			return new CSvrGlobalConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CSvrGlobalConf)(this)).Equals((CSvrGlobalConf)(other as CSvrGlobalConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CSvrGlobalConf other)
		{
			int num = ((other != null) ? 9 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((CSvrGlobalConf)(this)).Value != ((CSvrGlobalConf)(other)).Value) ? 4 : 11);
					break;
				case 8:
					return (byte)(1) != 0;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((((CSvrGlobalConf)(this)).ValueType != ((CSvrGlobalConf)(other)).ValueType) ? 7 : 3);
					break;
				case 6:
					num = ((!(((CSvrGlobalConf)(this)).ID != ((CSvrGlobalConf)(other)).ID)) ? 0 : 5);
					break;
				case 3:
					num = ((((CSvrGlobalConf)(this)).Desc != ((CSvrGlobalConf)(other)).Desc) ? 10 : 1);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((other == this) ? 8 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 5:
					if (((CSvrGlobalConf)(this)).Value.Length != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0061;
				case 7:
					num2 ^= ((CSvrGlobalConf)(this)).Value.GetHashCode();
					goto IL_0061;
				case 4:
					num2 = ExprUtility.Xor((num2), (((CSvrGlobalConf)(this)).Desc.GetHashCode()));
					goto IL_0041;
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					if (((CSvrGlobalConf)(this)).ValueType != EValueType.Digit)
					{
						num = 9;
						continue;
					}
					goto IL_0039;
				case 2:
					if (((CSvrGlobalConf)(this)).Desc.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0041;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CSvrGlobalConf)(this)).ID.Length != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0051;
				case 8:
					num2 ^= ((CSvrGlobalConf)(this)).ID.GetHashCode();
					goto IL_0051;
				case 9:
					{
						num2 = ExprUtility.Xor((num2), (((CSvrGlobalConf)(this)).ValueType.GetHashCode()));
						goto IL_0039;
					}
					IL_0051:
					num = 5;
					continue;
					IL_0061:
					num = 1;
					continue;
					IL_0039:
					num = 2;
					continue;
					IL_0041:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public override string ToString()
		{
			return JsonFormatter.ToDiagnosticString((IMessage)(this));
		}

		[DebuggerNonUserCode]
		public void WriteTo(CodedOutputStream output)
		{
			((CodedOutputStream)(output)).WriteRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
						goto __obf_state_389_default;
			__obf_state_389_1:
				if (_unknownFields != null)
				{
					goto __obf_state_389_7;
				}
				return;
			__obf_state_389_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_389_3:
				if (((CSvrGlobalConf)(this)).Value.Length != 0)
				{
					goto __obf_state_389_9;
				}
				goto IL_0056;
			__obf_state_389_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CSvrGlobalConf)(this)).ValueType));
				goto IL_01b1;
			__obf_state_389_default:
				if (((CSvrGlobalConf)(this)).ID.Length != 0)
				{
					goto __obf_state_389_6;
				}
				goto IL_00f7;
			__obf_state_389_2:
				if (((CSvrGlobalConf)(this)).Desc.Length != 0)
				{
					goto __obf_state_389_4;
				}
				goto IL_007c;
			__obf_state_389_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrGlobalConf)(this)).Desc));
				goto IL_007c;
			__obf_state_389_8:
				if (((CSvrGlobalConf)(this)).ValueType != EValueType.Digit)
				{
					goto __obf_state_389_0;
				}
				goto IL_01b1;
			__obf_state_389_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrGlobalConf)(this)).ID));
				goto IL_00f7;
			__obf_state_389_9:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrGlobalConf)(this)).Value));
					goto IL_0056;
				}
			IL_0056:
				goto __obf_state_389_8;
			IL_007c:
				goto __obf_state_389_1;
			IL_00f7:
				goto __obf_state_389_3;
			IL_01b1:
				goto __obf_state_389_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 8:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((CSvrGlobalConf)(this)).ValueType));
					goto IL_0145;
				case 5:
					if (((CSvrGlobalConf)(this)).ValueType != EValueType.Digit)
					{
						num = 8;
						continue;
					}
					goto IL_0145;
				case 4:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((CSvrGlobalConf)(this)).ID.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_013a;
				case 3:
					if (((CSvrGlobalConf)(this)).Value.Length != 0)
					{
						num = 9;
						continue;
					}
					goto IL_008c;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CSvrGlobalConf)(this)).Desc));
					goto IL_00c4;
				case 2:
					if (((CSvrGlobalConf)(this)).Desc.Length != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00c4;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((CSvrGlobalConf)(this)).ID))));
					goto IL_013a;
				case 9:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((CSvrGlobalConf)(this)).Value))));
						goto IL_008c;
					}
					IL_00c4:
					num = 4;
					continue;
					IL_008c:
					num = 5;
					continue;
					IL_013a:
					num = 3;
					continue;
					IL_0145:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CSvrGlobalConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_390_default;
			__obf_state_390_8:
				((CSvrGlobalConf)(this)).Desc = (string)(((CSvrGlobalConf)(other)).Desc);
				goto IL_0075;
			__obf_state_390_0:
				if (((CSvrGlobalConf)(other)).Desc.Length != 0)
				{
					goto __obf_state_390_8;
				}
				goto IL_0075;
			__obf_state_390_2:
				if (((CSvrGlobalConf)(other)).ValueType != EValueType.Digit)
				{
					goto __obf_state_390_5;
				}
				goto IL_0085;
			__obf_state_390_3:
				if (((CSvrGlobalConf)(other)).Value.Length != 0)
				{
					goto __obf_state_390_1;
				}
				goto IL_0113;
			__obf_state_390_5:
				((CSvrGlobalConf)(this)).ValueType = (EValueType)((int)((CSvrGlobalConf)(other)).ValueType);
				goto IL_0085;
			__obf_state_390_6:
				((CSvrGlobalConf)(this)).ID = (string)(((CSvrGlobalConf)(other)).ID);
				goto IL_00ef;
			__obf_state_390_1:
				((CSvrGlobalConf)(this)).Value = (string)(((CSvrGlobalConf)(other)).Value);
				goto IL_0113;
			__obf_state_390_default:
				if (((CSvrGlobalConf)(other)).ID.Length != 0)
				{
					goto __obf_state_390_6;
				}
				goto IL_00ef;
			__obf_state_390_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00ef:
				goto __obf_state_390_3;
			IL_0075:
				goto __obf_state_390_7;
			IL_0113:
				goto __obf_state_390_2;
			IL_0085:
				goto __obf_state_390_0;


		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			uint num2 = default;
			while (true)
			{
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 10;
						continue;
					case 5:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 4 : 9);
						continue;
					default:
						num = ((num2 > (uint)18) ? 2 : 5);
						continue;
					case 1:
						if (num2 != (uint)34)
						{
							goto IL_00ae;
						}
						num = 7;
						continue;
					case 4:
						((CSvrGlobalConf)(this)).ID = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 6:
						((CSvrGlobalConf)(this)).ValueType = (EValueType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 2:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 6 : 1);
						continue;
					case 7:
						((CSvrGlobalConf)(this)).Desc = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((CSvrGlobalConf)(this)).Value = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 9:
						{
							if (num2 != (uint)18)
							{
								goto IL_00ae;
							}
							num = 0;
							continue;
						}
						IL_00ae:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
