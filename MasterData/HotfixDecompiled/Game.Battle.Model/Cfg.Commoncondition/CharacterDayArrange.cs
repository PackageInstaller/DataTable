namespace Cfg.Commoncondition
{
	public sealed class CharacterDayArrange : IMessage<CharacterDayArrange>, IMessage, IEquatable<CharacterDayArrange>, IDeepCloneable<CharacterDayArrange>, IBufferMessage
	{
		private static readonly MessageParser<CharacterDayArrange> _parser = new MessageParser<CharacterDayArrange>(() => new CharacterDayArrange());

		private UnknownFieldSet _unknownFields;

		[DebuggerNonUserCode]
		public static MessageParser<CharacterDayArrange> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-1379296056), (-1379296121))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.CharacterDayArrange.Descriptor;

		[DebuggerNonUserCode]
		public CharacterDayArrange()
		{
		}

		[DebuggerNonUserCode]
		public CharacterDayArrange(CharacterDayArrange other)
			: this()
		{
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CharacterDayArrange Clone()
		{
			return new CharacterDayArrange(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.CharacterDayArrange)(this)).Equals((Cfg.Commoncondition.CharacterDayArrange)(other as CharacterDayArrange));
		}

		[DebuggerNonUserCode]
		public bool Equals(CharacterDayArrange other)
		{
			int num = ((other == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 2:
					num = ((other != this) ? 0 : 3);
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (_unknownFields != null)
					{
						goto IL_004d;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_004d:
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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (_unknownFields != null)
					{
						goto IL_0049;
					}
					break;
				}
				break;
				IL_0049:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CharacterDayArrange other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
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
			while (true)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 1:
						if (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag() != 0)
						{
							num = 0;
							continue;
						}
						return;
					}
					break;
				}
				_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
			}
		}
	}
}
