namespace Cfg.Pvparena
{
	public sealed class TbTacticCard : IMessage<TbTacticCard>, IMessage, IEquatable<TbTacticCard>, IDeepCloneable<TbTacticCard>, IBufferMessage
	{
		private static readonly MessageParser<TbTacticCard> _parser = new MessageParser<TbTacticCard>(() => new TbTacticCard());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CTbTacticCard> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CTbTacticCard>)(CTbTacticCard.Parser));

		private readonly RepeatedField<CTbTacticCard> dataList_ = new RepeatedField<CTbTacticCard>();

		[DebuggerNonUserCode]
		public static MessageParser<TbTacticCard> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPvparenaReflection.Descriptor)).MessageTypes[0x7FE0CA88 ^ 2145438343];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbTacticCard.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CTbTacticCard> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbTacticCard()
		{
		}

		[DebuggerNonUserCode]
		public TbTacticCard(TbTacticCard other)
			: this()
		{
			dataList_ = ((RepeatedField<CTbTacticCard>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbTacticCard Clone()
		{
			return new TbTacticCard(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbTacticCard)(this)).Equals((TbTacticCard)(other as TbTacticCard));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbTacticCard other)
		{
			int num = ((other != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 5:
					num = (((RepeatedField<CTbTacticCard>)(dataList_)).Equals((RepeatedField<CTbTacticCard>)(other.dataList_)) ? 1 : 4);
					break;
				case 0:
					num = ((other == this) ? 2 : 5);
					break;
				case 1:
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
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0052;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0052:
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
				((RepeatedField<CTbTacticCard>)(dataList_)).WriteTo(ref output, (FieldCodec<CTbTacticCard>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Add((num2), (((RepeatedField<CTbTacticCard>)(dataList_)).CalculateSize((FieldCodec<CTbTacticCard>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_0073;
					}
					break;
				}
				break;
				IL_0073:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbTacticCard other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CTbTacticCard>)(dataList_)).Add((IEnumerable<CTbTacticCard>)(other.dataList_));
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
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 3:
						((RepeatedField<CTbTacticCard>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CTbTacticCard>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 == (uint)(10)) ? 3 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
