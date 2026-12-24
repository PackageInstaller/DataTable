namespace Cfg.Common
{
	public sealed class BInt : IMessage<BInt>, IMessage, IEquatable<BInt>, IDeepCloneable<BInt>, IBufferMessage
	{
		private static readonly MessageParser<BInt> _parser = new MessageParser<BInt>(() => new BInt());

		private UnknownFieldSet _unknownFields;

		public const int NameFieldNumber = 1;

		private string name_ = "";

		public const int ValueFieldNumber = 2;

		private int value_;

		[DebuggerNonUserCode]
		public static MessageParser<BInt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2097817526), (-2097817525))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Common.BInt.Descriptor;

		[DebuggerNonUserCode]
		public string Name
		{
			get
			{
				return name_;
			}
			set
			{
				name_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int Value
		{
			get
			{
				return value_;
			}
			set
			{
				value_ = value;
			}
		}

		[DebuggerNonUserCode]
		public BInt()
		{
		}

		[DebuggerNonUserCode]
		public BInt(BInt other)
			: this()
		{
			name_ = other.name_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public BInt Clone()
		{
			return new BInt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Common.BInt)(this)).Equals((Cfg.Common.BInt)(other as BInt));
		}

		[DebuggerNonUserCode]
		public bool Equals(BInt other)
		{
			int num = ((other != null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((Cfg.Common.BInt)(this)).Name != ((Cfg.Common.BInt)(other)).Name) ? 3 : 0);
					break;
				case 0:
					num = ((((Cfg.Common.BInt)(this)).Value != ((Cfg.Common.BInt)(other)).Value) ? 7 : 6);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(1) != 0;
				case 5:
					num = ((other == this) ? 4 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((Cfg.Common.BInt)(this)).Value != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0072;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Common.BInt)(this)).Name.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0050;
				case 5:
					num2 ^= ((Cfg.Common.BInt)(this)).Value.GetHashCode();
					goto IL_0072;
				case 0:
					{
						num2 ^= ((Cfg.Common.BInt)(this)).Name.GetHashCode();
						goto IL_0050;
					}
					IL_0050:
					num = 3;
					continue;
					IL_0072:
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
						goto __obf_state_1321_default;
			__obf_state_1321_3:
				if (((Cfg.Common.BInt)(this)).Value != 0)
				{
					goto __obf_state_1321_2;
				}
				goto IL_0040;
			__obf_state_1321_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Common.BInt)(this)).Value));
				goto IL_0040;
			__obf_state_1321_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1321_5;
				}
				return;
			__obf_state_1321_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1321_default:
				if (((Cfg.Common.BInt)(this)).Name.Length != 0)
				{
					goto __obf_state_1321_0;
				}
				goto IL_0078;
			__obf_state_1321_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Common.BInt)(this)).Name));
					goto IL_0078;
				}
			IL_0078:
				goto __obf_state_1321_3;
			IL_0040:
				goto __obf_state_1321_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Common.BInt)(this)).Name.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_008d;
				case 3:
					if (((Cfg.Common.BInt)(this)).Value != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00a3;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Common.BInt)(this)).Name));
					goto IL_008d;
				case 5:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Common.BInt)(this)).Value));
						goto IL_00a3;
					}
					IL_00a3:
					num = 0;
					continue;
					IL_008d:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(BInt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1322_default;
			__obf_state_1322_2:
				((Cfg.Common.BInt)(this)).Name = (string)(((Cfg.Common.BInt)(other)).Name);
				goto IL_0085;
			__obf_state_1322_default:
				if (((Cfg.Common.BInt)(other)).Name.Length != 0)
				{
					goto __obf_state_1322_2;
				}
				goto IL_0085;
			__obf_state_1322_4:
				if (((Cfg.Common.BInt)(other)).Value != 0)
				{
					goto __obf_state_1322_0;
				}
				goto IL_0029;
			__obf_state_1322_0:
				((Cfg.Common.BInt)(this)).Value = (((Cfg.Common.BInt)(other)).Value);
				goto IL_0029;
			__obf_state_1322_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0029:
				goto __obf_state_1322_1;
			IL_0085:
				goto __obf_state_1322_4;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 5:
						((Cfg.Common.BInt)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						num = ((num2 != (uint)16) ? 3 : 5);
						continue;
					case 4:
						((Cfg.Common.BInt)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					default:
						num = ((num2 != (uint)(10)) ? 0 : 4);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
