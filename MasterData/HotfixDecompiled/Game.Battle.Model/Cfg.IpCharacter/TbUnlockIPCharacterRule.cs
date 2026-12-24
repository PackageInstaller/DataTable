namespace Cfg.IpCharacter
{
	public sealed class TbUnlockIPCharacterRule : IMessage<TbUnlockIPCharacterRule>, IMessage, IEquatable<TbUnlockIPCharacterRule>, IDeepCloneable<TbUnlockIPCharacterRule>, IBufferMessage
	{
		private static readonly MessageParser<TbUnlockIPCharacterRule> _parser = new MessageParser<TbUnlockIPCharacterRule>(() => new TbUnlockIPCharacterRule());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CUnlockIPCharacterRule> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CUnlockIPCharacterRule>)(CUnlockIPCharacterRule.Parser));

		private readonly RepeatedField<CUnlockIPCharacterRule> dataList_ = new RepeatedField<CUnlockIPCharacterRule>();

		[DebuggerNonUserCode]
		public static MessageParser<TbUnlockIPCharacterRule> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-2142949513), (1299177083))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbUnlockIPCharacterRule.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CUnlockIPCharacterRule> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbUnlockIPCharacterRule()
		{
		}

		[DebuggerNonUserCode]
		public TbUnlockIPCharacterRule(TbUnlockIPCharacterRule other)
			: this()
		{
			dataList_ = ((RepeatedField<CUnlockIPCharacterRule>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbUnlockIPCharacterRule Clone()
		{
			return new TbUnlockIPCharacterRule(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbUnlockIPCharacterRule)(this)).Equals((TbUnlockIPCharacterRule)(other as TbUnlockIPCharacterRule));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbUnlockIPCharacterRule other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other == this) ? 4 : 3);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = (((RepeatedField<CUnlockIPCharacterRule>)(dataList_)).Equals((RepeatedField<CUnlockIPCharacterRule>)(other.dataList_)) ? 2 : 0);
					break;
				case 2:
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
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
				num = 1;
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<CUnlockIPCharacterRule>)(dataList_)).WriteTo(ref output, (FieldCodec<CUnlockIPCharacterRule>)(_repeated_dataList_codec));
				if (_unknownFields != null)
				{
					num = 1;
					continue;
				}
				return;
			}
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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<CUnlockIPCharacterRule>)(dataList_)).CalculateSize((FieldCodec<CUnlockIPCharacterRule>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbUnlockIPCharacterRule other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CUnlockIPCharacterRule>)(dataList_)).Add((IEnumerable<CUnlockIPCharacterRule>)(other.dataList_));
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
				int num = 0;
				while (true)
				{
					switch (num)
					{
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
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 3 : 2);
						continue;
					case 2:
						((RepeatedField<CUnlockIPCharacterRule>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CUnlockIPCharacterRule>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
