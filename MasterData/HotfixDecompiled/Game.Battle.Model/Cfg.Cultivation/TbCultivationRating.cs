namespace Cfg.Cultivation
{
	public sealed class TbCultivationRating : IMessage<TbCultivationRating>, IMessage, IEquatable<TbCultivationRating>, IDeepCloneable<TbCultivationRating>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationRating> _parser = new MessageParser<TbCultivationRating>(() => new TbCultivationRating());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationRating> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Cultivation.CCultivationRating>)(Cfg.Cultivation.CCultivationRating.Parser));

		private readonly RepeatedField<CCultivationRating> dataList_ = new RepeatedField<CCultivationRating>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationRating> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[98];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.TbCultivationRating.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationRating> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationRating()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationRating(TbCultivationRating other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Cultivation.CCultivationRating>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationRating Clone()
		{
			return new TbCultivationRating(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.TbCultivationRating)(this)).Equals((Cfg.Cultivation.TbCultivationRating)(other as TbCultivationRating));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationRating other)
		{
			int num = ((other == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((other == this) ? 4 : 5);
					break;
				case 4:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = (((RepeatedField<Cfg.Cultivation.CCultivationRating>)(dataList_)).Equals((RepeatedField<Cfg.Cultivation.CCultivationRating>)(other.dataList_)) ? 1 : 3);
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0043;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0043:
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
				((RepeatedField<Cfg.Cultivation.CCultivationRating>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.CCultivationRating>)(_repeated_dataList_codec));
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
				default:
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Cultivation.CCultivationRating>)(dataList_)).CalculateSize((FieldCodec<Cfg.Cultivation.CCultivationRating>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_0062;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0062:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCultivationRating other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Cultivation.CCultivationRating>)(dataList_)).Add((IEnumerable<Cfg.Cultivation.CCultivationRating>)(other.dataList_));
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
						num = 3;
						continue;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 2);
						continue;
					case 2:
						((RepeatedField<Cfg.Cultivation.CCultivationRating>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.CCultivationRating>)(_repeated_dataList_codec));
						break;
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
