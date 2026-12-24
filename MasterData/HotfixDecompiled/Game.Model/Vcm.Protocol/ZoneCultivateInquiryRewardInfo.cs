namespace Vcm.Protocol
{
	public sealed class ZoneCultivateInquiryRewardInfo : IMessage<ZoneCultivateInquiryRewardInfo>, IMessage, IEquatable<ZoneCultivateInquiryRewardInfo>, IDeepCloneable<ZoneCultivateInquiryRewardInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateInquiryRewardInfo> _parser = new MessageParser<ZoneCultivateInquiryRewardInfo>(() => new ZoneCultivateInquiryRewardInfo());

		private UnknownFieldSet _unknownFields;

		public const int InquiryRewardListFieldNumber = 1;

		private static readonly FieldCodec<Cfg.Cultivation.InquiryRewardBase> _repeated_inquiryRewardList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Cultivation.InquiryRewardBase>)(Cfg.Cultivation.InquiryRewardBase.Parser));

		private readonly RepeatedField<Cfg.Cultivation.InquiryRewardBase> inquiryRewardList_ = new RepeatedField<Cfg.Cultivation.InquiryRewardBase>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateInquiryRewardInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[20];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateInquiryRewardInfo.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<Cfg.Cultivation.InquiryRewardBase> InquiryRewardList => inquiryRewardList_;

		[DebuggerNonUserCode]
		public ZoneCultivateInquiryRewardInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateInquiryRewardInfo(ZoneCultivateInquiryRewardInfo other)
			: this()
		{
			inquiryRewardList_ = ((RepeatedField<Cfg.Cultivation.InquiryRewardBase>)(other.inquiryRewardList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateInquiryRewardInfo Clone()
		{
			return new ZoneCultivateInquiryRewardInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateInquiryRewardInfo)(this)).Equals((ZoneCultivateInquiryRewardInfo)(other as ZoneCultivateInquiryRewardInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateInquiryRewardInfo other)
		{
			int num = ((other != null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				case 5:
					num = ((other != this) ? 1 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((!((RepeatedField<Cfg.Cultivation.InquiryRewardBase>)(inquiryRewardList_)).Equals((RepeatedField<Cfg.Cultivation.InquiryRewardBase>)(other.inquiryRewardList_))) ? 0 : 2);
					break;
				case 2:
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (inquiryRewardList_.GetHashCode()));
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
				default:
					((RepeatedField<Cfg.Cultivation.InquiryRewardBase>)(inquiryRewardList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.InquiryRewardBase>)(_repeated_inquiryRewardList_codec));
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
					num2 += ((RepeatedField<Cfg.Cultivation.InquiryRewardBase>)(inquiryRewardList_)).CalculateSize((FieldCodec<Cfg.Cultivation.InquiryRewardBase>)(_repeated_inquiryRewardList_codec));
					if (_unknownFields != null)
					{
						goto IL_0061;
					}
					break;
				}
				break;
				IL_0061:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateInquiryRewardInfo other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Cultivation.InquiryRewardBase>)(inquiryRewardList_)).Add((IEnumerable<Cfg.Cultivation.InquiryRewardBase>)(other.inquiryRewardList_));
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
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 3);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((RepeatedField<Cfg.Cultivation.InquiryRewardBase>)(inquiryRewardList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.InquiryRewardBase>)(_repeated_inquiryRewardList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
