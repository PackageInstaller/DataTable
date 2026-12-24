namespace Cfg.Memorycard
{
	public sealed class TbMemoryCardEffectVauleAdd : IMessage<TbMemoryCardEffectVauleAdd>, IMessage, IEquatable<TbMemoryCardEffectVauleAdd>, IDeepCloneable<TbMemoryCardEffectVauleAdd>, IBufferMessage
	{
		private static readonly MessageParser<TbMemoryCardEffectVauleAdd> _parser = new MessageParser<TbMemoryCardEffectVauleAdd>(() => new TbMemoryCardEffectVauleAdd());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CMemoryCardEffectVauleAdd> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CMemoryCardEffectVauleAdd>)(CMemoryCardEffectVauleAdd.Parser));

		private readonly RepeatedField<CMemoryCardEffectVauleAdd> dataList_ = new RepeatedField<CMemoryCardEffectVauleAdd>();

		[DebuggerNonUserCode]
		public static MessageParser<TbMemoryCardEffectVauleAdd> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMemorycardReflection.Descriptor)).MessageTypes[ExprUtility.Add((-201418147), (201418157))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbMemoryCardEffectVauleAdd.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CMemoryCardEffectVauleAdd> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbMemoryCardEffectVauleAdd()
		{
		}

		[DebuggerNonUserCode]
		public TbMemoryCardEffectVauleAdd(TbMemoryCardEffectVauleAdd other)
			: this()
		{
			dataList_ = ((RepeatedField<CMemoryCardEffectVauleAdd>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbMemoryCardEffectVauleAdd Clone()
		{
			return new TbMemoryCardEffectVauleAdd(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbMemoryCardEffectVauleAdd)(this)).Equals((TbMemoryCardEffectVauleAdd)(other as TbMemoryCardEffectVauleAdd));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbMemoryCardEffectVauleAdd other)
		{
			int num = ((other == null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((other != this) ? 1 : 2);
					break;
				case 1:
					num = ((!((RepeatedField<CMemoryCardEffectVauleAdd>)(dataList_)).Equals((RepeatedField<CMemoryCardEffectVauleAdd>)(other.dataList_))) ? 0 : 5);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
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
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_005c;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_005c:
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
				default:
					((RepeatedField<CMemoryCardEffectVauleAdd>)(dataList_)).WriteTo(ref output, (FieldCodec<CMemoryCardEffectVauleAdd>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						break;
					}
					return;
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 0;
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
					num2 += ((RepeatedField<CMemoryCardEffectVauleAdd>)(dataList_)).CalculateSize((FieldCodec<CMemoryCardEffectVauleAdd>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbMemoryCardEffectVauleAdd other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CMemoryCardEffectVauleAdd>)(dataList_)).Add((IEnumerable<CMemoryCardEffectVauleAdd>)(other.dataList_));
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
					case 2:
						((RepeatedField<CMemoryCardEffectVauleAdd>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CMemoryCardEffectVauleAdd>)(_repeated_dataList_codec));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)(10)) ? 2 : 1);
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
