namespace Cfg.Svrglobalconf
{
	public sealed class CSvrSecondNameConf : IMessage<CSvrSecondNameConf>, IMessage, IEquatable<CSvrSecondNameConf>, IDeepCloneable<CSvrSecondNameConf>, IBufferMessage
	{
		private static readonly MessageParser<CSvrSecondNameConf> _parser = new MessageParser<CSvrSecondNameConf>(() => new CSvrSecondNameConf());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int ValueFieldNumber = 2;

		private string value_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<CSvrSecondNameConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSvrglobalconfReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CSvrSecondNameConf.Descriptor;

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
		public CSvrSecondNameConf()
		{
		}

		[DebuggerNonUserCode]
		public CSvrSecondNameConf(CSvrSecondNameConf other)
			: this()
		{
			iD_ = other.iD_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CSvrSecondNameConf Clone()
		{
			return new CSvrSecondNameConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CSvrSecondNameConf)(this)).Equals((CSvrSecondNameConf)(other as CSvrSecondNameConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CSvrSecondNameConf other)
		{
			int num = ((other != null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 7:
					num = ((((CSvrSecondNameConf)(this)).Value != ((CSvrSecondNameConf)(other)).Value) ? 0 : 6);
					break;
				case 1:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 4:
					num = ((((CSvrSecondNameConf)(this)).ID != ((CSvrSecondNameConf)(other)).ID) ? 1 : 7);
					break;
				case 3:
					num = ((other != this) ? 4 : 2);
					break;
				case 0:
					return (byte)(0) != 0;
				case 6:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= ((CSvrSecondNameConf)(this)).ID.GetHashCode();
					goto IL_009b;
				default:
					num2 = 1;
					if (((CSvrSecondNameConf)(this)).ID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_009b;
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					if (((CSvrSecondNameConf)(this)).Value.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00c6;
				case 1:
					{
						num2 ^= ((CSvrSecondNameConf)(this)).Value.GetHashCode();
						goto IL_00c6;
					}
					IL_009b:
					num = 0;
					continue;
					IL_00c6:
					num = 4;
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
						goto __obf_state_395_default;
			__obf_state_395_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrSecondNameConf)(this)).ID));
				goto IL_0051;
			__obf_state_395_5:
				if (_unknownFields != null)
				{
					goto __obf_state_395_0;
				}
				return;
			__obf_state_395_4:
				if (((CSvrSecondNameConf)(this)).Value.Length != 0)
				{
					goto __obf_state_395_1;
				}
				goto IL_0082;
			__obf_state_395_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrSecondNameConf)(this)).Value));
				goto IL_0082;
			__obf_state_395_default:
				if (((CSvrSecondNameConf)(this)).ID != 0)
				{
					goto __obf_state_395_3;
				}
				goto IL_0051;
			__obf_state_395_0:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0051:
				goto __obf_state_395_4;
			IL_0082:
				goto __obf_state_395_5;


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
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					if (((CSvrSecondNameConf)(this)).Value.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_006a;
				case 5:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CSvrSecondNameConf)(this)).ID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_010d;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CSvrSecondNameConf)(this)).ID))));
					goto IL_010d;
				case 1:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((CSvrSecondNameConf)(this)).Value));
						goto IL_006a;
					}
					IL_010d:
					num = 4;
					continue;
					IL_006a:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CSvrSecondNameConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_396_default;
			__obf_state_396_4:
				((CSvrSecondNameConf)(this)).Value = (string)(((CSvrSecondNameConf)(other)).Value);
				goto IL_003c;
			__obf_state_396_1:
				if (((CSvrSecondNameConf)(other)).Value.Length != 0)
				{
					goto __obf_state_396_4;
				}
				goto IL_003c;
			__obf_state_396_default:
				if (((CSvrSecondNameConf)(other)).ID != 0)
				{
					goto __obf_state_396_3;
				}
				goto IL_0065;
			__obf_state_396_3:
				((CSvrSecondNameConf)(this)).ID = (((CSvrSecondNameConf)(other)).ID);
				goto IL_0065;
			__obf_state_396_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0065:
				goto __obf_state_396_1;
			IL_003c:
				goto __obf_state_396_0;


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
					case 4:
						((CSvrSecondNameConf)(this)).Value = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 2:
						num = ((num2 != (uint)18) ? 1 : 4);
						continue;
					default:
						num = ((num2 == (uint)8) ? 5 : 2);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 5:
						((CSvrSecondNameConf)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
