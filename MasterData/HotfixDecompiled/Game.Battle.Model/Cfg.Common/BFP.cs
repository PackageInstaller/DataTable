namespace Cfg.Common
{
	public sealed class BFP : IMessage<BFP>, IMessage, IEquatable<BFP>, IDeepCloneable<BFP>, IBufferMessage
	{
		private static readonly MessageParser<BFP> _parser = new MessageParser<BFP>(() => new BFP());

		private UnknownFieldSet _unknownFields;

		public const int NameFieldNumber = 1;

		private string name_ = "";

		public const int ValueFieldNumber = 2;

		private long value_;

		[DebuggerNonUserCode]
		public static MessageParser<BFP> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Common.BFP.Descriptor;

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
		public long Value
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
		public BFP()
		{
		}

		[DebuggerNonUserCode]
		public BFP(BFP other)
			: this()
		{
			name_ = other.name_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public BFP Clone()
		{
			return new BFP(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Common.BFP)(this)).Equals((Cfg.Common.BFP)(other as BFP));
		}

		[DebuggerNonUserCode]
		public bool Equals(BFP other)
		{
			int num = ((other == null) ? 0 : 6);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((Cfg.Common.BFP)(this)).Name != ((Cfg.Common.BFP)(other)).Name) ? 5 : 7);
					break;
				case 4:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Common.BFP)(this)).Value == ((Cfg.Common.BFP)(other)).Value) ? 3 : 4);
					break;
				case 5:
					return (byte)(0) != 0;
				case 6:
					num = ((other != this) ? 2 : 1);
					break;
				case 1:
					return (byte)(1) != 0;
				case 3:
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
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Common.BFP)(this)).Name.GetHashCode()));
					goto IL_003c;
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					if (((Cfg.Common.BFP)(this)).Value != 0L)
					{
						num = 3;
						continue;
					}
					goto IL_0044;
				case 3:
					num2 ^= ((Cfg.Common.BFP)(this)).Value.GetHashCode();
					goto IL_0044;
				default:
					{
						num2 = 1;
						if (((Cfg.Common.BFP)(this)).Name.Length != 0)
						{
							num = 1;
							continue;
						}
						goto IL_003c;
					}
					IL_003c:
					num = 4;
					continue;
					IL_0044:
					num = 2;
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
						goto __obf_state_1326_default;
			__obf_state_1326_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1326_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)17)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteSFixed64((((Cfg.Common.BFP)(this)).Value));
				goto IL_0074;
			__obf_state_1326_default:
				if (((Cfg.Common.BFP)(this)).Name.Length != 0)
				{
					goto __obf_state_1326_1;
				}
				goto IL_003c;
			__obf_state_1326_4:
				if (_unknownFields != null)
				{
					goto __obf_state_1326_2;
				}
				return;
			__obf_state_1326_5:
				if (((Cfg.Common.BFP)(this)).Value != 0L)
				{
					goto __obf_state_1326_3;
				}
				goto IL_0074;
			__obf_state_1326_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Common.BFP)(this)).Name));
					goto IL_003c;
				}
			IL_0074:
				goto __obf_state_1326_4;
			IL_003c:
				goto __obf_state_1326_5;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Common.BFP)(this)).Name))));
					goto IL_008a;
				case 4:
					num2 += 9;
					goto IL_007f;
				default:
					num2 = 0;
					if (((Cfg.Common.BFP)(this)).Name.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_008a;
				case 5:
					if (((Cfg.Common.BFP)(this)).Value != 0L)
					{
						num = 4;
						continue;
					}
					goto IL_007f;
				case 0:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_008a:
					num = 5;
					continue;
					IL_007f:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(BFP other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1327_default;
			__obf_state_1327_0:
				if (((Cfg.Common.BFP)(other)).Value != 0L)
				{
					goto __obf_state_1327_2;
				}
				goto IL_0061;
			__obf_state_1327_2:
				((Cfg.Common.BFP)(this)).Value = (((Cfg.Common.BFP)(other)).Value);
				goto IL_0061;
			__obf_state_1327_default:
				if (((Cfg.Common.BFP)(other)).Name.Length != 0)
				{
					goto __obf_state_1327_3;
				}
				goto IL_007d;
			__obf_state_1327_3:
				((Cfg.Common.BFP)(this)).Name = (string)(((Cfg.Common.BFP)(other)).Name);
				goto IL_007d;
			__obf_state_1327_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0061:
				goto __obf_state_1327_4;
			IL_007d:
				goto __obf_state_1327_0;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 3:
						num = ((num2 != (uint)17) ? 1 : 4);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((Cfg.Common.BFP)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 4:
						((Cfg.Common.BFP)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadSFixed64());
						break;
					default:
						num = ((num2 != (uint)(10)) ? 3 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
