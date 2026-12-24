namespace Cfg.IpCharacter
{
	public sealed class CUnlockIPCharacterRule : IMessage<CUnlockIPCharacterRule>, IMessage, IEquatable<CUnlockIPCharacterRule>, IDeepCloneable<CUnlockIPCharacterRule>, IBufferMessage
	{
		private static readonly MessageParser<CUnlockIPCharacterRule> _parser = new MessageParser<CUnlockIPCharacterRule>(() => new CUnlockIPCharacterRule());

		private UnknownFieldSet _unknownFields;

		public const int FirstCircleFieldNumber = 1;

		private static readonly FieldCodec<IPCharacterEnum> _repeated_firstCircle_codec = FieldCodec.ForEnum(((uint)8), (Func<Cfg.IpCharacter.IPCharacterEnum, int>)((Func<IPCharacterEnum, int>)((IPCharacterEnum x) => (int)x)), (Func<int, Cfg.IpCharacter.IPCharacterEnum>)((Func<int, IPCharacterEnum>)((int x) => (IPCharacterEnum)x)));

		private readonly RepeatedField<IPCharacterEnum> firstCircle_ = new RepeatedField<IPCharacterEnum>();

		[DebuggerNonUserCode]
		public static MessageParser<CUnlockIPCharacterRule> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[ExprUtility.Xor((1470916642), (1470916667))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CUnlockIPCharacterRule.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<IPCharacterEnum> FirstCircle => firstCircle_;

		[DebuggerNonUserCode]
		public CUnlockIPCharacterRule()
		{
		}

		[DebuggerNonUserCode]
		public CUnlockIPCharacterRule(CUnlockIPCharacterRule other)
			: this()
		{
			firstCircle_ = ((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(other.firstCircle_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CUnlockIPCharacterRule Clone()
		{
			return new CUnlockIPCharacterRule(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CUnlockIPCharacterRule)(this)).Equals((CUnlockIPCharacterRule)(other as CUnlockIPCharacterRule));
		}

		[DebuggerNonUserCode]
		public bool Equals(CUnlockIPCharacterRule other)
		{
			int num = ((other != null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other != this) ? 1 : 3);
					break;
				case 4:
					return (byte)(0) != 0;
				case 1:
					num = (((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(firstCircle_)).Equals((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(other.firstCircle_)) ? 0 : 4);
					break;
				case 3:
					return (byte)(1) != 0;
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
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 ^= firstCircle_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
				num = 0;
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
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(firstCircle_)).WriteTo(ref output, (FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_firstCircle_codec));
				if (_unknownFields != null)
				{
					num = 0;
					continue;
				}
				return;
			}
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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(firstCircle_)).CalculateSize((FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_firstCircle_codec))));
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CUnlockIPCharacterRule other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(firstCircle_)).Add((IEnumerable<Cfg.IpCharacter.IPCharacterEnum>)(other.firstCircle_));
				_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
			}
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
						((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(firstCircle_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_firstCircle_codec));
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 4:
						if (num2 != (uint)(10))
						{
							num = 3;
							continue;
						}
						goto IL_0037;
					default:
						{
							if (num2 != (uint)8)
							{
								num = 4;
								continue;
							}
							goto IL_0037;
						}
						IL_0037:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
