namespace Cfg.Svrwhitelistconf
{
	public sealed class LoginWhiteIPConf : IMessage<LoginWhiteIPConf>, IMessage, IEquatable<LoginWhiteIPConf>, IDeepCloneable<LoginWhiteIPConf>, IBufferMessage
	{
		private static readonly MessageParser<LoginWhiteIPConf> _parser = new MessageParser<LoginWhiteIPConf>(() => new LoginWhiteIPConf());

		private UnknownFieldSet _unknownFields;

		public const int IPFieldNumber = 1;

		private string iP_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<LoginWhiteIPConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSvrwhitelistconfReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => LoginWhiteIPConf.Descriptor;

		[DebuggerNonUserCode]
		public string IP
		{
			get
			{
				return iP_;
			}
			set
			{
				iP_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public LoginWhiteIPConf()
		{
		}

		[DebuggerNonUserCode]
		public LoginWhiteIPConf(LoginWhiteIPConf other)
			: this()
		{
			iP_ = other.iP_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public LoginWhiteIPConf Clone()
		{
			return new LoginWhiteIPConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((LoginWhiteIPConf)(this)).Equals((LoginWhiteIPConf)(other as LoginWhiteIPConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(LoginWhiteIPConf other)
		{
			int num = ((other != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 3 : 5);
					break;
				case 5:
					num = ((!(((LoginWhiteIPConf)(this)).IP != ((LoginWhiteIPConf)(other)).IP)) ? 4 : 1);
					break;
				case 3:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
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
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					num2 ^= ((LoginWhiteIPConf)(this)).IP.GetHashCode();
					goto IL_0091;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						num2 = 1;
						if (((LoginWhiteIPConf)(this)).IP.Length != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0091;
					}
					IL_0091:
					num = 0;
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
						goto __obf_state_376_default;
			__obf_state_376_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((LoginWhiteIPConf)(this)).IP));
				goto IL_0095;
			__obf_state_376_2:
				if (_unknownFields != null)
				{
					goto __obf_state_376_1;
				}
				return;
			__obf_state_376_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_376_default:
				{
					if (((LoginWhiteIPConf)(this)).IP.Length != 0)
					{
						goto __obf_state_376_3;
					}
					goto IL_0095;
				}
			IL_0095:
				goto __obf_state_376_2;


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
				case 3:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((LoginWhiteIPConf)(this)).IP));
					goto IL_007d;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((LoginWhiteIPConf)(this)).IP.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_007d;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_007d:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(LoginWhiteIPConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_377_default;
			__obf_state_377_default:
				if (((LoginWhiteIPConf)(other)).IP.Length != 0)
				{
					goto __obf_state_377_1;
				}
				goto IL_0039;
			__obf_state_377_1:
				((LoginWhiteIPConf)(this)).IP = (string)(((LoginWhiteIPConf)(other)).IP);
				goto IL_0039;
			__obf_state_377_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0039:
				goto __obf_state_377_0;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((LoginWhiteIPConf)(this)).IP = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}
