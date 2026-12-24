namespace Cfg.Memorycard
{
	public sealed class TbMemoryCardEffect : IMessage<TbMemoryCardEffect>, IMessage, IEquatable<TbMemoryCardEffect>, IDeepCloneable<TbMemoryCardEffect>, IBufferMessage
	{
		private static readonly MessageParser<TbMemoryCardEffect> _parser = new MessageParser<TbMemoryCardEffect>(() => new TbMemoryCardEffect());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CMemoryCardEffect> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Memorycard.CMemoryCardEffect>)(Cfg.Memorycard.CMemoryCardEffect.Parser));

		private readonly RepeatedField<CMemoryCardEffect> dataList_ = new RepeatedField<CMemoryCardEffect>();

		[DebuggerNonUserCode]
		public static MessageParser<TbMemoryCardEffect> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMemorycardReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Memorycard.TbMemoryCardEffect.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CMemoryCardEffect> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbMemoryCardEffect()
		{
		}

		[DebuggerNonUserCode]
		public TbMemoryCardEffect(TbMemoryCardEffect other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Memorycard.CMemoryCardEffect>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbMemoryCardEffect Clone()
		{
			return new TbMemoryCardEffect(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Memorycard.TbMemoryCardEffect)(this)).Equals((Cfg.Memorycard.TbMemoryCardEffect)(other as TbMemoryCardEffect));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbMemoryCardEffect other)
		{
			int num = ((other == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 3:
					num = ((!((RepeatedField<Cfg.Memorycard.CMemoryCardEffect>)(dataList_)).Equals((RepeatedField<Cfg.Memorycard.CMemoryCardEffect>)(other.dataList_))) ? 4 : 1);
					break;
				case 2:
					num = ((other != this) ? 3 : 5);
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
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_0064;
					}
					break;
				}
				break;
				IL_0064:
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
				((RepeatedField<Cfg.Memorycard.CMemoryCardEffect>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Memorycard.CMemoryCardEffect>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Memorycard.CMemoryCardEffect>)(dataList_)).CalculateSize((FieldCodec<Cfg.Memorycard.CMemoryCardEffect>)(_repeated_dataList_codec))));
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
		public void MergeFrom(TbMemoryCardEffect other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Memorycard.CMemoryCardEffect>)(dataList_)).Add((IEnumerable<Cfg.Memorycard.CMemoryCardEffect>)(other.dataList_));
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
						num = 2;
						continue;
					case 3:
						((RepeatedField<Cfg.Memorycard.CMemoryCardEffect>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Memorycard.CMemoryCardEffect>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 3);
						continue;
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
