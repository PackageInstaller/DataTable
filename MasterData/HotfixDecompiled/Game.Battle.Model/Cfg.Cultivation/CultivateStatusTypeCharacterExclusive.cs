namespace Cfg.Cultivation
{
	public sealed class CultivateStatusTypeCharacterExclusive : IMessage<CultivateStatusTypeCharacterExclusive>, IMessage, IEquatable<CultivateStatusTypeCharacterExclusive>, IDeepCloneable<CultivateStatusTypeCharacterExclusive>, IBufferMessage
	{
		private static readonly MessageParser<CultivateStatusTypeCharacterExclusive> _parser = new MessageParser<CultivateStatusTypeCharacterExclusive>(() => new CultivateStatusTypeCharacterExclusive());

		private UnknownFieldSet _unknownFields;

		public const int CharacterIdFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum characterId_;

		[DebuggerNonUserCode]
		public static MessageParser<CultivateStatusTypeCharacterExclusive> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((204414885), (71198922))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.CultivateStatusTypeCharacterExclusive.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum CharacterId
		{
			get
			{
				return characterId_;
			}
			set
			{
				characterId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CultivateStatusTypeCharacterExclusive()
		{
		}

		[DebuggerNonUserCode]
		public CultivateStatusTypeCharacterExclusive(CultivateStatusTypeCharacterExclusive other)
			: this()
		{
			characterId_ = other.characterId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CultivateStatusTypeCharacterExclusive Clone()
		{
			return new CultivateStatusTypeCharacterExclusive(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.CultivateStatusTypeCharacterExclusive)(this)).Equals((Cfg.Cultivation.CultivateStatusTypeCharacterExclusive)(other as CultivateStatusTypeCharacterExclusive));
		}

		[DebuggerNonUserCode]
		public bool Equals(CultivateStatusTypeCharacterExclusive other)
		{
			int num = ((other == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((Cfg.Cultivation.CultivateStatusTypeCharacterExclusive)(this)).CharacterId == ((Cfg.Cultivation.CultivateStatusTypeCharacterExclusive)(other)).CharacterId) ? 5 : 0);
					break;
				case 2:
					num = ((other != this) ? 4 : 3);
					break;
				case 3:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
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
				default:
					num2 = 1;
					if (((Cfg.Cultivation.CultivateStatusTypeCharacterExclusive)(this)).CharacterId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 0;
						continue;
					}
					goto IL_0039;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CultivateStatusTypeCharacterExclusive)(this)).CharacterId.GetHashCode()));
						goto IL_0039;
					}
					IL_0039:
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
						goto __obf_state_999_default;
			__obf_state_999_0:
				if (_unknownFields != null)
				{
					goto __obf_state_999_1;
				}
				return;
			__obf_state_999_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_999_default:
				if (((Cfg.Cultivation.CultivateStatusTypeCharacterExclusive)(this)).CharacterId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_999_2;
				}
				goto IL_0043;
			__obf_state_999_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Cultivation.CultivateStatusTypeCharacterExclusive)(this)).CharacterId));
					goto IL_0043;
				}
			IL_0043:
				goto __obf_state_999_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Cultivation.CultivateStatusTypeCharacterExclusive)(this)).CharacterId));
					goto IL_0081;
				default:
					num2 = 0;
					if (((Cfg.Cultivation.CultivateStatusTypeCharacterExclusive)(this)).CharacterId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 2;
						continue;
					}
					goto IL_0081;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0081:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CultivateStatusTypeCharacterExclusive other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1000_default;
			__obf_state_1000_default:
				if (((Cfg.Cultivation.CultivateStatusTypeCharacterExclusive)(other)).CharacterId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1000_1;
				}
				goto IL_0044;
			__obf_state_1000_1:
				((Cfg.Cultivation.CultivateStatusTypeCharacterExclusive)(this)).CharacterId = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Cultivation.CultivateStatusTypeCharacterExclusive)(other)).CharacterId);
				goto IL_0044;
			__obf_state_1000_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0044:
				goto __obf_state_1000_0;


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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 1);
						continue;
					case 1:
						((Cfg.Cultivation.CultivateStatusTypeCharacterExclusive)(this)).CharacterId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					}
					break;
				}
			}
		}
	}
}
