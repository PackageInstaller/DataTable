namespace Cfg.IpCharacter
{
	public sealed class CharacterExclusiveStatus : IMessage<CharacterExclusiveStatus>, IMessage, IEquatable<CharacterExclusiveStatus>, IDeepCloneable<CharacterExclusiveStatus>, IBufferMessage
	{
		private static readonly MessageParser<CharacterExclusiveStatus> _parser = new MessageParser<CharacterExclusiveStatus>(() => new CharacterExclusiveStatus());

		private UnknownFieldSet _unknownFields;

		public const int StateIDFieldNumber = 1;

		private int stateID_;

		[DebuggerNonUserCode]
		public static MessageParser<CharacterExclusiveStatus> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[12];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.IpCharacter.CharacterExclusiveStatus.Descriptor;

		[DebuggerNonUserCode]
		public int StateID
		{
			get
			{
				return stateID_;
			}
			set
			{
				stateID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CharacterExclusiveStatus()
		{
		}

		[DebuggerNonUserCode]
		public CharacterExclusiveStatus(CharacterExclusiveStatus other)
			: this()
		{
			stateID_ = other.stateID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CharacterExclusiveStatus Clone()
		{
			return new CharacterExclusiveStatus(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.IpCharacter.CharacterExclusiveStatus)(this)).Equals((Cfg.IpCharacter.CharacterExclusiveStatus)(other as CharacterExclusiveStatus));
		}

		[DebuggerNonUserCode]
		public bool Equals(CharacterExclusiveStatus other)
		{
			int num = ((other == null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((other == this) ? 1 : 4);
					break;
				case 4:
					num = ((((Cfg.IpCharacter.CharacterExclusiveStatus)(this)).StateID == ((Cfg.IpCharacter.CharacterExclusiveStatus)(other)).StateID) ? 0 : 3);
					break;
				case 1:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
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
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.IpCharacter.CharacterExclusiveStatus)(this)).StateID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0084;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.IpCharacter.CharacterExclusiveStatus)(this)).StateID.GetHashCode()));
						goto IL_0084;
					}
					IL_0084:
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
						goto __obf_state_826_default;
			__obf_state_826_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_826_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CharacterExclusiveStatus)(this)).StateID));
				goto IL_0078;
			__obf_state_826_default:
				if (((Cfg.IpCharacter.CharacterExclusiveStatus)(this)).StateID != 0)
				{
					goto __obf_state_826_1;
				}
				goto IL_0078;
			__obf_state_826_0:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_826_3;
					}
					return;
				}
			IL_0078:
				goto __obf_state_826_0;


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
				default:
					num2 = 0;
					if (((Cfg.IpCharacter.CharacterExclusiveStatus)(this)).StateID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0026;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CharacterExclusiveStatus)(this)).StateID))));
						goto IL_0026;
					}
					IL_0026:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CharacterExclusiveStatus other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_827_default;
			__obf_state_827_default:
				if (((Cfg.IpCharacter.CharacterExclusiveStatus)(other)).StateID != 0)
				{
					goto __obf_state_827_0;
				}
				goto IL_0039;
			__obf_state_827_0:
				((Cfg.IpCharacter.CharacterExclusiveStatus)(this)).StateID = (((Cfg.IpCharacter.CharacterExclusiveStatus)(other)).StateID);
				goto IL_0039;
			__obf_state_827_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0039:
				goto __obf_state_827_2;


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
					case 3:
						((Cfg.IpCharacter.CharacterExclusiveStatus)(this)).StateID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 3 : 1);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
