namespace Cfg.Matchrule
{
	public sealed class TBMatchRule : IMessage<TBMatchRule>, IMessage, IEquatable<TBMatchRule>, IDeepCloneable<TBMatchRule>, IBufferMessage
	{
		private static readonly MessageParser<TBMatchRule> _parser = new MessageParser<TBMatchRule>(() => new TBMatchRule());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CMatchRule> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<CMatchRule>)(CMatchRule.Parser));

		private readonly RepeatedField<CMatchRule> dataList_ = new RepeatedField<CMatchRule>();

		[DebuggerNonUserCode]
		public static MessageParser<TBMatchRule> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMatchruleReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TBMatchRule.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CMatchRule> DataList => dataList_;

		[DebuggerNonUserCode]
		public TBMatchRule()
		{
		}

		[DebuggerNonUserCode]
		public TBMatchRule(TBMatchRule other)
			: this()
		{
			dataList_ = ((RepeatedField<CMatchRule>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TBMatchRule Clone()
		{
			return new TBMatchRule(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TBMatchRule)(this)).Equals((TBMatchRule)(other as TBMatchRule));
		}

		[DebuggerNonUserCode]
		public bool Equals(TBMatchRule other)
		{
			int num = ((other != null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other == this) ? 0 : 1);
					break;
				case 1:
					num = ((!((RepeatedField<CMatchRule>)(dataList_)).Equals((RepeatedField<CMatchRule>)(other.dataList_))) ? 4 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_002e;
					}
					break;
				}
				break;
				IL_002e:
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
				((RepeatedField<CMatchRule>)(dataList_)).WriteTo(ref output, (FieldCodec<CMatchRule>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CMatchRule>)(dataList_)).CalculateSize((FieldCodec<CMatchRule>)(_repeated_dataList_codec));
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
		public void MergeFrom(TBMatchRule other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CMatchRule>)(dataList_)).Add((IEnumerable<CMatchRule>)(other.dataList_));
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
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 3 : 0);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((RepeatedField<CMatchRule>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CMatchRule>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
