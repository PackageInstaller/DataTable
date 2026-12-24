namespace Cfg.Cultivation
{
	public sealed class TbInquiryStory : IMessage<TbInquiryStory>, IMessage, IEquatable<TbInquiryStory>, IDeepCloneable<TbInquiryStory>, IBufferMessage
	{
		private static readonly MessageParser<TbInquiryStory> _parser = new MessageParser<TbInquiryStory>(() => new TbInquiryStory());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CInquiryStory> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Cultivation.CInquiryStory>)(Cfg.Cultivation.CInquiryStory.Parser));

		private readonly RepeatedField<CInquiryStory> dataList_ = new RepeatedField<CInquiryStory>();

		[DebuggerNonUserCode]
		public static MessageParser<TbInquiryStory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[117];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.TbInquiryStory.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CInquiryStory> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbInquiryStory()
		{
		}

		[DebuggerNonUserCode]
		public TbInquiryStory(TbInquiryStory other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Cultivation.CInquiryStory>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbInquiryStory Clone()
		{
			return new TbInquiryStory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.TbInquiryStory)(this)).Equals((Cfg.Cultivation.TbInquiryStory)(other as TbInquiryStory));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbInquiryStory other)
		{
			int num = ((other != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 5 : 3);
					break;
				case 5:
					return (byte)(1) != 0;
				case 3:
					num = (((RepeatedField<Cfg.Cultivation.CInquiryStory>)(dataList_)).Equals((RepeatedField<Cfg.Cultivation.CInquiryStory>)(other.dataList_)) ? 2 : 4);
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0037;
					}
					break;
				}
				break;
				IL_0037:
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
				((RepeatedField<Cfg.Cultivation.CInquiryStory>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.CInquiryStory>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.Cultivation.CInquiryStory>)(dataList_)).CalculateSize((FieldCodec<Cfg.Cultivation.CInquiryStory>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbInquiryStory other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Cultivation.CInquiryStory>)(dataList_)).Add((IEnumerable<Cfg.Cultivation.CInquiryStory>)(other.dataList_));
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
						num = ((num2 != (uint)(10)) ? 3 : 1);
						continue;
					case 1:
						((RepeatedField<Cfg.Cultivation.CInquiryStory>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.CInquiryStory>)(_repeated_dataList_codec));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
