namespace Cfg.Pvparena
{
	public sealed class TbRoundAward : IMessage<TbRoundAward>, IMessage, IEquatable<TbRoundAward>, IDeepCloneable<TbRoundAward>, IBufferMessage
	{
		private static readonly MessageParser<TbRoundAward> _parser = new MessageParser<TbRoundAward>(() => new TbRoundAward());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CRoundAward> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Pvparena.CRoundAward>)(Cfg.Pvparena.CRoundAward.Parser));

		private readonly RepeatedField<CRoundAward> dataList_ = new RepeatedField<CRoundAward>();

		[DebuggerNonUserCode]
		public static MessageParser<TbRoundAward> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPvparenaReflection.Descriptor)).MessageTypes[14];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Pvparena.TbRoundAward.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CRoundAward> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbRoundAward()
		{
		}

		[DebuggerNonUserCode]
		public TbRoundAward(TbRoundAward other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Pvparena.CRoundAward>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbRoundAward Clone()
		{
			return new TbRoundAward(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Pvparena.TbRoundAward)(this)).Equals((Cfg.Pvparena.TbRoundAward)(other as TbRoundAward));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbRoundAward other)
		{
			int num = ((other != null) ? 5 : 4);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((other != this) ? 2 : 3);
					break;
				case 2:
					num = ((!((RepeatedField<Cfg.Pvparena.CRoundAward>)(dataList_)).Equals((RepeatedField<Cfg.Pvparena.CRoundAward>)(other.dataList_))) ? 1 : 0);
					break;
				case 3:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 0:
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
					num2 ^= dataList_.GetHashCode();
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
				((RepeatedField<Cfg.Pvparena.CRoundAward>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Pvparena.CRoundAward>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.Pvparena.CRoundAward>)(dataList_)).CalculateSize((FieldCodec<Cfg.Pvparena.CRoundAward>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbRoundAward other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Pvparena.CRoundAward>)(dataList_)).Add((IEnumerable<Cfg.Pvparena.CRoundAward>)(other.dataList_));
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
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)(10)) ? 1 : 3);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 1:
						((RepeatedField<Cfg.Pvparena.CRoundAward>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Pvparena.CRoundAward>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
