namespace Cfg.Memorycard
{
	public sealed class TbMemoryCardEffectValue : IMessage<TbMemoryCardEffectValue>, IMessage, IEquatable<TbMemoryCardEffectValue>, IDeepCloneable<TbMemoryCardEffectValue>, IBufferMessage
	{
		private static readonly MessageParser<TbMemoryCardEffectValue> _parser = new MessageParser<TbMemoryCardEffectValue>(() => new TbMemoryCardEffectValue());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CMemoryCardEffectValue> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<CMemoryCardEffectValue>)(CMemoryCardEffectValue.Parser));

		private readonly RepeatedField<CMemoryCardEffectValue> dataList_ = new RepeatedField<CMemoryCardEffectValue>();

		[DebuggerNonUserCode]
		public static MessageParser<TbMemoryCardEffectValue> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMemorycardReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbMemoryCardEffectValue.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CMemoryCardEffectValue> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbMemoryCardEffectValue()
		{
		}

		[DebuggerNonUserCode]
		public TbMemoryCardEffectValue(TbMemoryCardEffectValue other)
			: this()
		{
			dataList_ = ((RepeatedField<CMemoryCardEffectValue>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbMemoryCardEffectValue Clone()
		{
			return new TbMemoryCardEffectValue(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbMemoryCardEffectValue)(this)).Equals((TbMemoryCardEffectValue)(other as TbMemoryCardEffectValue));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbMemoryCardEffectValue other)
		{
			int num = ((other != null) ? 4 : 2);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other == this) ? 3 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 5:
					num = (((RepeatedField<CMemoryCardEffectValue>)(dataList_)).Equals((RepeatedField<CMemoryCardEffectValue>)(other.dataList_)) ? 1 : 0);
					break;
				case 3:
					return (byte)(1) != 0;
				case 1:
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
				((RepeatedField<CMemoryCardEffectValue>)(dataList_)).WriteTo(ref output, (FieldCodec<CMemoryCardEffectValue>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CMemoryCardEffectValue>)(dataList_)).CalculateSize((FieldCodec<CMemoryCardEffectValue>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0033;
					}
					break;
				}
				break;
				IL_0033:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbMemoryCardEffectValue other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CMemoryCardEffectValue>)(dataList_)).Add((IEnumerable<CMemoryCardEffectValue>)(other.dataList_));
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
					case 2:
						((RepeatedField<CMemoryCardEffectValue>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CMemoryCardEffectValue>)(_repeated_dataList_codec));
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 2 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
