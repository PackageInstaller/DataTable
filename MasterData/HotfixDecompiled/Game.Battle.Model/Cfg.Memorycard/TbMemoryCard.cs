namespace Cfg.Memorycard
{
	public sealed class TbMemoryCard : IMessage<TbMemoryCard>, IMessage, IEquatable<TbMemoryCard>, IDeepCloneable<TbMemoryCard>, IBufferMessage
	{
		private static readonly MessageParser<TbMemoryCard> _parser = new MessageParser<TbMemoryCard>(() => new TbMemoryCard());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CMemoryCard> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Memorycard.CMemoryCard>)(Cfg.Memorycard.CMemoryCard.Parser));

		private readonly RepeatedField<CMemoryCard> dataList_ = new RepeatedField<CMemoryCard>();

		[DebuggerNonUserCode]
		public static MessageParser<TbMemoryCard> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMemorycardReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Memorycard.TbMemoryCard.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CMemoryCard> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbMemoryCard()
		{
		}

		[DebuggerNonUserCode]
		public TbMemoryCard(TbMemoryCard other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Memorycard.CMemoryCard>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbMemoryCard Clone()
		{
			return new TbMemoryCard(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Memorycard.TbMemoryCard)(this)).Equals((Cfg.Memorycard.TbMemoryCard)(other as TbMemoryCard));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbMemoryCard other)
		{
			int num = ((other == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (((RepeatedField<Cfg.Memorycard.CMemoryCard>)(dataList_)).Equals((RepeatedField<Cfg.Memorycard.CMemoryCard>)(other.dataList_)) ? 4 : 5);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 3:
					num = ((other == this) ? 1 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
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
						goto IL_001e;
					}
					break;
				}
				break;
				IL_001e:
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
				((RepeatedField<Cfg.Memorycard.CMemoryCard>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Memorycard.CMemoryCard>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<Cfg.Memorycard.CMemoryCard>)(dataList_)).CalculateSize((FieldCodec<Cfg.Memorycard.CMemoryCard>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbMemoryCard other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Memorycard.CMemoryCard>)(dataList_)).Add((IEnumerable<Cfg.Memorycard.CMemoryCard>)(other.dataList_));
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
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)(10)) ? 0 : 3);
						continue;
					case 0:
						((RepeatedField<Cfg.Memorycard.CMemoryCard>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Memorycard.CMemoryCard>)(_repeated_dataList_codec));
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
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
