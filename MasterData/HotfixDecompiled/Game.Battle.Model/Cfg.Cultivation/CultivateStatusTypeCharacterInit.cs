namespace Cfg.Cultivation
{
	public sealed class CultivateStatusTypeCharacterInit : IMessage<CultivateStatusTypeCharacterInit>, IMessage, IEquatable<CultivateStatusTypeCharacterInit>, IDeepCloneable<CultivateStatusTypeCharacterInit>, IBufferMessage
	{
		private static readonly MessageParser<CultivateStatusTypeCharacterInit> _parser = new MessageParser<CultivateStatusTypeCharacterInit>(() => new CultivateStatusTypeCharacterInit());

		private UnknownFieldSet _unknownFields;

		public const int CharacterIdFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum characterId_;

		[DebuggerNonUserCode]
		public static MessageParser<CultivateStatusTypeCharacterInit> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[51];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.CultivateStatusTypeCharacterInit.Descriptor;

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
		public CultivateStatusTypeCharacterInit()
		{
		}

		[DebuggerNonUserCode]
		public CultivateStatusTypeCharacterInit(CultivateStatusTypeCharacterInit other)
			: this()
		{
			characterId_ = other.characterId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CultivateStatusTypeCharacterInit Clone()
		{
			return new CultivateStatusTypeCharacterInit(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.CultivateStatusTypeCharacterInit)(this)).Equals((Cfg.Cultivation.CultivateStatusTypeCharacterInit)(other as CultivateStatusTypeCharacterInit));
		}

		[DebuggerNonUserCode]
		public bool Equals(CultivateStatusTypeCharacterInit other)
		{
			int num = ((other != null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((Cfg.Cultivation.CultivateStatusTypeCharacterInit)(this)).CharacterId != ((Cfg.Cultivation.CultivateStatusTypeCharacterInit)(other)).CharacterId) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					num = ((other != this) ? 1 : 0);
					break;
				case 3:
					return (byte)(0) != 0;
				case 2:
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
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CultivateStatusTypeCharacterInit)(this)).CharacterId.GetHashCode()));
					goto IL_0055;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Cultivation.CultivateStatusTypeCharacterInit)(this)).CharacterId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 0;
						continue;
					}
					goto IL_0055;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0055:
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
						goto __obf_state_1001_default;
			__obf_state_1001_default:
				if (((Cfg.Cultivation.CultivateStatusTypeCharacterInit)(this)).CharacterId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1001_0;
				}
				goto IL_0026;
			__obf_state_1001_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Cultivation.CultivateStatusTypeCharacterInit)(this)).CharacterId));
				goto IL_0026;
			__obf_state_1001_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1001_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1001_1;
					}
					return;
				}
			IL_0026:
				goto __obf_state_1001_3;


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
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Cultivation.CultivateStatusTypeCharacterInit)(this)).CharacterId))))));
					goto IL_005c;
				default:
					{
						num2 = 0;
						if (((Cfg.Cultivation.CultivateStatusTypeCharacterInit)(this)).CharacterId != global::Cfg.IpCharacter.IPCharacterEnum.None)
						{
							num = 2;
							continue;
						}
						goto IL_005c;
					}
					IL_005c:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CultivateStatusTypeCharacterInit other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1002_default;
			__obf_state_1002_default:
				if (((Cfg.Cultivation.CultivateStatusTypeCharacterInit)(other)).CharacterId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1002_2;
				}
				goto IL_0059;
			__obf_state_1002_2:
				((Cfg.Cultivation.CultivateStatusTypeCharacterInit)(this)).CharacterId = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Cultivation.CultivateStatusTypeCharacterInit)(other)).CharacterId);
				goto IL_0059;
			__obf_state_1002_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_1002_0;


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
						((Cfg.Cultivation.CultivateStatusTypeCharacterInit)(this)).CharacterId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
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
