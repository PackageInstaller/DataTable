namespace Cfg.Svrglobalconf
{
	public sealed class CSvrFirstNameConf : IMessage<CSvrFirstNameConf>, IMessage, IEquatable<CSvrFirstNameConf>, IDeepCloneable<CSvrFirstNameConf>, IBufferMessage
	{
		private static readonly MessageParser<CSvrFirstNameConf> _parser = new MessageParser<CSvrFirstNameConf>(() => new CSvrFirstNameConf());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int ValueFieldNumber = 2;

		private string value_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<CSvrFirstNameConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSvrglobalconfReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CSvrFirstNameConf.Descriptor;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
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
		public CSvrFirstNameConf()
		{
		}

		[DebuggerNonUserCode]
		public CSvrFirstNameConf(CSvrFirstNameConf other)
			: this()
		{
			iD_ = other.iD_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CSvrFirstNameConf Clone()
		{
			return new CSvrFirstNameConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CSvrFirstNameConf)(this)).Equals((CSvrFirstNameConf)(other as CSvrFirstNameConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CSvrFirstNameConf other)
		{
			int num = ((other != null) ? 5 : 4);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((CSvrFirstNameConf)(this)).Value != ((CSvrFirstNameConf)(other)).Value) ? 2 : 3);
					break;
				case 5:
					num = ((other == this) ? 0 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 1:
					num = ((((CSvrFirstNameConf)(this)).ID == ((CSvrFirstNameConf)(other)).ID) ? 6 : 7);
					break;
				case 0:
					return (byte)(1) != 0;
				case 3:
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
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 5:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (((CSvrFirstNameConf)(this)).ID.GetHashCode()));
					goto IL_00f1;
				default:
					num2 = 1;
					if (((CSvrFirstNameConf)(this)).ID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00f1;
				case 3:
					num2 = ExprUtility.Xor((num2), (((CSvrFirstNameConf)(this)).Value.GetHashCode()));
					goto IL_0042;
				case 1:
					{
						if (((CSvrFirstNameConf)(this)).Value.Length != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0042;
					}
					IL_0042:
					num = 5;
					continue;
					IL_00f1:
					num = 1;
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
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					return;
				default:
					if (((CSvrFirstNameConf)(this)).ID != 0)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrFirstNameConf)(this)).Value));
					goto IL_0075;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrFirstNameConf)(this)).ID));
					break;
				case 4:
					if (((CSvrFirstNameConf)(this)).Value.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0075;
				case 0:
					{
						((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
						return;
					}
					IL_0075:
					num = 2;
					continue;
				}
				num = 4;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CSvrFirstNameConf)(this)).Value));
					goto IL_00f9;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CSvrFirstNameConf)(this)).ID))));
					goto IL_0118;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CSvrFirstNameConf)(this)).ID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0118;
				case 0:
					{
						if (((CSvrFirstNameConf)(this)).Value.Length != 0)
						{
							num = 3;
							continue;
						}
						goto IL_00f9;
					}
					IL_00f9:
					num = 1;
					continue;
					IL_0118:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CSvrFirstNameConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_388_default;
			__obf_state_388_default:
				if (((CSvrFirstNameConf)(other)).ID != 0)
				{
					goto __obf_state_388_1;
				}
				goto IL_002c;
			__obf_state_388_3:
				if (((CSvrFirstNameConf)(other)).Value.Length != 0)
				{
					goto __obf_state_388_4;
				}
				goto IL_0034;
			__obf_state_388_4:
				((CSvrFirstNameConf)(this)).Value = (string)(((CSvrFirstNameConf)(other)).Value);
				goto IL_0034;
			__obf_state_388_1:
				((CSvrFirstNameConf)(this)).ID = (((CSvrFirstNameConf)(other)).ID);
				goto IL_002c;
			__obf_state_388_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002c:
				goto __obf_state_388_3;
			IL_0034:
				goto __obf_state_388_2;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 5:
						num = ((num2 == (uint)18) ? 1 : 2);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						((CSvrFirstNameConf)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((CSvrFirstNameConf)(this)).Value = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)8) ? 5 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}
