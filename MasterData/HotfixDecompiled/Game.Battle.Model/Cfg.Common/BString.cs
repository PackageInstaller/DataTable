namespace Cfg.Common
{
	public sealed class BString : IMessage<BString>, IMessage, IEquatable<BString>, IDeepCloneable<BString>, IBufferMessage
	{
		private static readonly MessageParser<BString> _parser = new MessageParser<BString>(() => new BString());

		private UnknownFieldSet _unknownFields;

		public const int NameFieldNumber = 1;

		private string name_ = "";

		public const int ValueFieldNumber = 2;

		private string value_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<BString> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Common.BString.Descriptor;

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
		public BString()
		{
		}

		[DebuggerNonUserCode]
		public BString(BString other)
			: this()
		{
			name_ = other.name_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public BString Clone()
		{
			return new BString(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Common.BString)(this)).Equals((Cfg.Common.BString)(other as BString));
		}

		[DebuggerNonUserCode]
		public bool Equals(BString other)
		{
			int num = ((other == null) ? 7 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 2:
					num = ((!(((Cfg.Common.BString)(this)).Value != ((Cfg.Common.BString)(other)).Value)) ? 6 : 4);
					break;
				case 0:
					num = ((other != this) ? 5 : 1);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((!(((Cfg.Common.BString)(this)).Name != ((Cfg.Common.BString)(other)).Name)) ? 2 : 3);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 6:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((Cfg.Common.BString)(this)).Value.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00d1;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Common.BString)(this)).Name.GetHashCode()));
					goto IL_0045;
				default:
					num2 = 1;
					if (((Cfg.Common.BString)(this)).Name.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0045;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 ^= ((Cfg.Common.BString)(this)).Value.GetHashCode();
					goto IL_00d1;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 5;
							continue;
						}
						break;
					}
					IL_00d1:
					num = 0;
					continue;
					IL_0045:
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
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					return;
				case 0:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Common.BString)(this)).Name));
					goto IL_0036;
				case 5:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				default:
					if (((Cfg.Common.BString)(this)).Name.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0036;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Common.BString)(this)).Value));
					break;
				case 2:
					{
						if (((Cfg.Common.BString)(this)).Value.Length != 0)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0036:
					num = 2;
					continue;
				}
				num = 3;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Common.BString)(this)).Name.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00c8;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Common.BString)(this)).Name))));
					goto IL_00c8;
				case 0:
					if (((Cfg.Common.BString)(this)).Value.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00a9;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Common.BString)(this)).Value));
					goto IL_00a9;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_00c8:
					num = 0;
					continue;
					IL_00a9:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(BString other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1325_default;
			__obf_state_1325_3:
				if (((Cfg.Common.BString)(other)).Value.Length != 0)
				{
					goto __obf_state_1325_0;
				}
				goto IL_0088;
			__obf_state_1325_default:
				if (((Cfg.Common.BString)(other)).Name.Length != 0)
				{
					goto __obf_state_1325_1;
				}
				goto IL_0027;
			__obf_state_1325_1:
				((Cfg.Common.BString)(this)).Name = (string)(((Cfg.Common.BString)(other)).Name);
				goto IL_0027;
			__obf_state_1325_0:
				((Cfg.Common.BString)(this)).Value = (string)(((Cfg.Common.BString)(other)).Value);
				goto IL_0088;
			__obf_state_1325_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0088:
				goto __obf_state_1325_4;
			IL_0027:
				goto __obf_state_1325_3;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 0);
						continue;
					case 5:
						((Cfg.Common.BString)(this)).Value = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 0:
						num = ((num2 != (uint)18) ? 2 : 5);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((Cfg.Common.BString)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					}
					break;
				}
			}
		}
	}
}
