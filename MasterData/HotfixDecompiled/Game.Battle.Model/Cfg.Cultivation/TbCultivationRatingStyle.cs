namespace Cfg.Cultivation
{
	public sealed class TbCultivationRatingStyle : IMessage<TbCultivationRatingStyle>, IMessage, IEquatable<TbCultivationRatingStyle>, IDeepCloneable<TbCultivationRatingStyle>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationRatingStyle> _parser = new MessageParser<TbCultivationRatingStyle>(() => new TbCultivationRatingStyle());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationRatingStyle> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Cultivation.CCultivationRatingStyle>)(Cfg.Cultivation.CCultivationRatingStyle.Parser));

		private readonly RepeatedField<CCultivationRatingStyle> dataList_ = new RepeatedField<CCultivationRatingStyle>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationRatingStyle> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1637440739), (-1612686977))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.TbCultivationRatingStyle.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationRatingStyle> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationRatingStyle()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationRatingStyle(TbCultivationRatingStyle other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Cultivation.CCultivationRatingStyle>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationRatingStyle Clone()
		{
			return new TbCultivationRatingStyle(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.TbCultivationRatingStyle)(this)).Equals((Cfg.Cultivation.TbCultivationRatingStyle)(other as TbCultivationRatingStyle));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationRatingStyle other)
		{
			int num = ((other != null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				case 4:
					num = (((RepeatedField<Cfg.Cultivation.CCultivationRatingStyle>)(dataList_)).Equals((RepeatedField<Cfg.Cultivation.CCultivationRatingStyle>)(other.dataList_)) ? 2 : 1);
					break;
				case 3:
					num = ((other != this) ? 4 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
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
				((RepeatedField<Cfg.Cultivation.CCultivationRatingStyle>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.CCultivationRatingStyle>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.Cultivation.CCultivationRatingStyle>)(dataList_)).CalculateSize((FieldCodec<Cfg.Cultivation.CCultivationRatingStyle>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbCultivationRatingStyle other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Cultivation.CCultivationRatingStyle>)(dataList_)).Add((IEnumerable<Cfg.Cultivation.CCultivationRatingStyle>)(other.dataList_));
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
					default:
						num = ((num2 == (uint)(10)) ? 1 : 3);
						continue;
					case 1:
						((RepeatedField<Cfg.Cultivation.CCultivationRatingStyle>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.CCultivationRatingStyle>)(_repeated_dataList_codec));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
