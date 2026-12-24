namespace Cfg.Maininterface
{
	public sealed class CIpUnlockJudge : IMessage<CIpUnlockJudge>, IMessage, IEquatable<CIpUnlockJudge>, IDeepCloneable<CIpUnlockJudge>, IBufferMessage
	{
		private static readonly MessageParser<CIpUnlockJudge> _parser = new MessageParser<CIpUnlockJudge>(() => new CIpUnlockJudge());

		private UnknownFieldSet _unknownFields;

		public const int IPIDFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum iPID_;

		[DebuggerNonUserCode]
		public static MessageParser<CIpUnlockJudge> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMaininterfaceReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Maininterface.CIpUnlockJudge.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IPID
		{
			get
			{
				return iPID_;
			}
			set
			{
				iPID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CIpUnlockJudge()
		{
		}

		[DebuggerNonUserCode]
		public CIpUnlockJudge(CIpUnlockJudge other)
			: this()
		{
			iPID_ = other.iPID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CIpUnlockJudge Clone()
		{
			return new CIpUnlockJudge(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Maininterface.CIpUnlockJudge)(this)).Equals((Cfg.Maininterface.CIpUnlockJudge)(other as CIpUnlockJudge));
		}

		[DebuggerNonUserCode]
		public bool Equals(CIpUnlockJudge other)
		{
			int num = ((other != null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Maininterface.CIpUnlockJudge)(this)).IPID == ((Cfg.Maininterface.CIpUnlockJudge)(other)).IPID) ? 0 : 5);
					break;
				case 5:
					return (byte)(0) != 0;
				case 3:
					num = ((other != this) ? 1 : 2);
					break;
				case 2:
					return (byte)(1) != 0;
				case 0:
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
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Maininterface.CIpUnlockJudge)(this)).IPID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 2;
						continue;
					}
					goto IL_008d;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Maininterface.CIpUnlockJudge)(this)).IPID.GetHashCode()));
						goto IL_008d;
					}
					IL_008d:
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
						goto __obf_state_728_default;
			__obf_state_728_0:
				if (_unknownFields != null)
				{
					goto __obf_state_728_3;
				}
				return;
			__obf_state_728_default:
				if (((Cfg.Maininterface.CIpUnlockJudge)(this)).IPID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_728_1;
				}
				goto IL_0028;
			__obf_state_728_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_728_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Maininterface.CIpUnlockJudge)(this)).IPID));
					goto IL_0028;
				}
			IL_0028:
				goto __obf_state_728_0;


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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Maininterface.CIpUnlockJudge)(this)).IPID));
					goto IL_0040;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((Cfg.Maininterface.CIpUnlockJudge)(this)).IPID != global::Cfg.IpCharacter.IPCharacterEnum.None)
						{
							num = 1;
							continue;
						}
						goto IL_0040;
					}
					IL_0040:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CIpUnlockJudge other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_729_default;
			__obf_state_729_0:
				((Cfg.Maininterface.CIpUnlockJudge)(this)).IPID = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Maininterface.CIpUnlockJudge)(other)).IPID);
				goto IL_0058;
			__obf_state_729_default:
				if (((Cfg.Maininterface.CIpUnlockJudge)(other)).IPID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_729_0;
				}
				goto IL_0058;
			__obf_state_729_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0058:
				goto __obf_state_729_1;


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
					case 3:
						((Cfg.Maininterface.CIpUnlockJudge)(this)).IPID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 != (uint)8) ? 2 : 3);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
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
