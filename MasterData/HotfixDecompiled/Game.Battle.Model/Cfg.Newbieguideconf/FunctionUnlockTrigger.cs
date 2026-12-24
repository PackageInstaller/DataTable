namespace Cfg.Newbieguideconf
{
	public sealed class FunctionUnlockTrigger : IMessage<FunctionUnlockTrigger>, IMessage, IEquatable<FunctionUnlockTrigger>, IDeepCloneable<FunctionUnlockTrigger>, IBufferMessage
	{
		private static readonly MessageParser<FunctionUnlockTrigger> _parser = new MessageParser<FunctionUnlockTrigger>(() => new FunctionUnlockTrigger());

		private UnknownFieldSet _unknownFields;

		public const int FunctionTypeFieldNumber = 1;

		private global::Cfg.Syscommon.ESystemType functionType_;

		[DebuggerNonUserCode]
		public static MessageParser<FunctionUnlockTrigger> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgNewbieguideconfReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Newbieguideconf.FunctionUnlockTrigger.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Syscommon.ESystemType FunctionType
		{
			get
			{
				return functionType_;
			}
			set
			{
				functionType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public FunctionUnlockTrigger()
		{
		}

		[DebuggerNonUserCode]
		public FunctionUnlockTrigger(FunctionUnlockTrigger other)
			: this()
		{
			functionType_ = other.functionType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public FunctionUnlockTrigger Clone()
		{
			return new FunctionUnlockTrigger(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Newbieguideconf.FunctionUnlockTrigger)(this)).Equals((Cfg.Newbieguideconf.FunctionUnlockTrigger)(other as FunctionUnlockTrigger));
		}

		[DebuggerNonUserCode]
		public bool Equals(FunctionUnlockTrigger other)
		{
			int num = ((other != null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = ((other == this) ? 4 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((Cfg.Newbieguideconf.FunctionUnlockTrigger)(this)).FunctionType != ((Cfg.Newbieguideconf.FunctionUnlockTrigger)(other)).FunctionType) ? 1 : 0);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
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
				case 0:
					num2 ^= ((Cfg.Newbieguideconf.FunctionUnlockTrigger)(this)).FunctionType.GetHashCode();
					goto IL_0065;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Newbieguideconf.FunctionUnlockTrigger)(this)).FunctionType != global::Cfg.Syscommon.ESystemType.Unknown)
					{
						num = 0;
						continue;
					}
					goto IL_0065;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0065:
					num = 3;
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
						goto __obf_state_680_default;
			__obf_state_680_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Newbieguideconf.FunctionUnlockTrigger)(this)).FunctionType));
				goto IL_0065;
			__obf_state_680_default:
				if (((Cfg.Newbieguideconf.FunctionUnlockTrigger)(this)).FunctionType != global::Cfg.Syscommon.ESystemType.Unknown)
				{
					goto __obf_state_680_0;
				}
				goto IL_0065;
			__obf_state_680_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_680_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_680_2;
					}
					return;
				}
			IL_0065:
				goto __obf_state_680_3;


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
				case 0:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Newbieguideconf.FunctionUnlockTrigger)(this)).FunctionType));
					goto IL_001e;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					{
						num2 = 0;
						if (((Cfg.Newbieguideconf.FunctionUnlockTrigger)(this)).FunctionType != global::Cfg.Syscommon.ESystemType.Unknown)
						{
							num = 0;
							continue;
						}
						goto IL_001e;
					}
					IL_001e:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(FunctionUnlockTrigger other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_681_default;
			__obf_state_681_default:
				if (((Cfg.Newbieguideconf.FunctionUnlockTrigger)(other)).FunctionType != global::Cfg.Syscommon.ESystemType.Unknown)
				{
					goto __obf_state_681_1;
				}
				goto IL_0050;
			__obf_state_681_1:
				((Cfg.Newbieguideconf.FunctionUnlockTrigger)(this)).FunctionType = (Cfg.Syscommon.ESystemType)((int)((Cfg.Newbieguideconf.FunctionUnlockTrigger)(other)).FunctionType);
				goto IL_0050;
			__obf_state_681_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0050:
				goto __obf_state_681_0;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 != (uint)8) ? 3 : 2);
						continue;
					case 2:
						((Cfg.Newbieguideconf.FunctionUnlockTrigger)(this)).FunctionType = (Cfg.Syscommon.ESystemType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
