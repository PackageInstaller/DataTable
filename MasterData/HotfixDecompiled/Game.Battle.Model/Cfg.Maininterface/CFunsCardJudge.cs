namespace Cfg.Maininterface
{
	public sealed class CFunsCardJudge : IMessage<CFunsCardJudge>, IMessage, IEquatable<CFunsCardJudge>, IDeepCloneable<CFunsCardJudge>, IBufferMessage
	{
		private static readonly MessageParser<CFunsCardJudge> _parser = new MessageParser<CFunsCardJudge>(() => new CFunsCardJudge());

		private UnknownFieldSet _unknownFields;

		public const int IPIDFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum iPID_;

		[DebuggerNonUserCode]
		public static MessageParser<CFunsCardJudge> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMaininterfaceReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Maininterface.CFunsCardJudge.Descriptor;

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
		public CFunsCardJudge()
		{
		}

		[DebuggerNonUserCode]
		public CFunsCardJudge(CFunsCardJudge other)
			: this()
		{
			iPID_ = other.iPID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CFunsCardJudge Clone()
		{
			return new CFunsCardJudge(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Maininterface.CFunsCardJudge)(this)).Equals((Cfg.Maininterface.CFunsCardJudge)(other as CFunsCardJudge));
		}

		[DebuggerNonUserCode]
		public bool Equals(CFunsCardJudge other)
		{
			int num = ((other == null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Maininterface.CFunsCardJudge)(this)).IPID != ((Cfg.Maininterface.CFunsCardJudge)(other)).IPID) ? 4 : 0);
					break;
				case 5:
					num = ((other == this) ? 2 : 1);
					break;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Maininterface.CFunsCardJudge)(this)).IPID.GetHashCode()));
					goto IL_001e;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Maininterface.CFunsCardJudge)(this)).IPID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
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
						goto __obf_state_726_default;
			__obf_state_726_default:
				if (((Cfg.Maininterface.CFunsCardJudge)(this)).IPID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_726_0;
				}
				goto IL_001e;
			__obf_state_726_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_726_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Maininterface.CFunsCardJudge)(this)).IPID));
				goto IL_001e;
			__obf_state_726_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_726_1;
					}
					return;
				}
			IL_001e:
				goto __obf_state_726_3;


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
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Maininterface.CFunsCardJudge)(this)).IPID));
					goto IL_0072;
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
						if (((Cfg.Maininterface.CFunsCardJudge)(this)).IPID != global::Cfg.IpCharacter.IPCharacterEnum.None)
						{
							num = 0;
							continue;
						}
						goto IL_0072;
					}
					IL_0072:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CFunsCardJudge other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_727_default;
			__obf_state_727_1:
				((Cfg.Maininterface.CFunsCardJudge)(this)).IPID = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Maininterface.CFunsCardJudge)(other)).IPID);
				goto IL_0035;
			__obf_state_727_default:
				if (((Cfg.Maininterface.CFunsCardJudge)(other)).IPID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_727_1;
				}
				goto IL_0035;
			__obf_state_727_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0035:
				goto __obf_state_727_2;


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
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((Cfg.Maininterface.CFunsCardJudge)(this)).IPID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						num = ((num2 != (uint)8) ? 3 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
