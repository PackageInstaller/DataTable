namespace Cfg.Cultivation
{
	public sealed class TbInquiryTask : IMessage<TbInquiryTask>, IMessage, IEquatable<TbInquiryTask>, IDeepCloneable<TbInquiryTask>, IBufferMessage
	{
		private static readonly MessageParser<TbInquiryTask> _parser = new MessageParser<TbInquiryTask>(() => new TbInquiryTask());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CInquiryTask> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Cultivation.CInquiryTask>)(Cfg.Cultivation.CInquiryTask.Parser));

		private readonly RepeatedField<CInquiryTask> dataList_ = new RepeatedField<CInquiryTask>();

		[DebuggerNonUserCode]
		public static MessageParser<TbInquiryTask> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[118];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.TbInquiryTask.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CInquiryTask> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbInquiryTask()
		{
		}

		[DebuggerNonUserCode]
		public TbInquiryTask(TbInquiryTask other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Cultivation.CInquiryTask>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbInquiryTask Clone()
		{
			return new TbInquiryTask(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.TbInquiryTask)(this)).Equals((Cfg.Cultivation.TbInquiryTask)(other as TbInquiryTask));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbInquiryTask other)
		{
			int num = ((other == null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 5:
					num = ((other != this) ? 2 : 1);
					break;
				case 2:
					num = ((!((RepeatedField<Cfg.Cultivation.CInquiryTask>)(dataList_)).Equals((RepeatedField<Cfg.Cultivation.CInquiryTask>)(other.dataList_))) ? 4 : 0);
					break;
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_004b;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_004b:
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
				default:
					((RepeatedField<Cfg.Cultivation.CInquiryTask>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.CInquiryTask>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						break;
					}
					return;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 1;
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
				default:
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Cultivation.CInquiryTask>)(dataList_)).CalculateSize((FieldCodec<Cfg.Cultivation.CInquiryTask>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0016:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbInquiryTask other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Cultivation.CInquiryTask>)(dataList_)).Add((IEnumerable<Cfg.Cultivation.CInquiryTask>)(other.dataList_));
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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 0 : 2);
						continue;
					case 2:
						((RepeatedField<Cfg.Cultivation.CInquiryTask>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.CInquiryTask>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
