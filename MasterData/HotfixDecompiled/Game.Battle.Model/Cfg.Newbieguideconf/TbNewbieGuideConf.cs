namespace Cfg.Newbieguideconf
{
	public sealed class TbNewbieGuideConf : IMessage<TbNewbieGuideConf>, IMessage, IEquatable<TbNewbieGuideConf>, IDeepCloneable<TbNewbieGuideConf>, IBufferMessage
	{
		private static readonly MessageParser<TbNewbieGuideConf> _parser = new MessageParser<TbNewbieGuideConf>(() => new TbNewbieGuideConf());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CNewbieGuideConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Newbieguideconf.CNewbieGuideConf>)(Cfg.Newbieguideconf.CNewbieGuideConf.Parser));

		private readonly RepeatedField<CNewbieGuideConf> dataList_ = new RepeatedField<CNewbieGuideConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TbNewbieGuideConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgNewbieguideconfReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Newbieguideconf.TbNewbieGuideConf.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CNewbieGuideConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbNewbieGuideConf()
		{
		}

		[DebuggerNonUserCode]
		public TbNewbieGuideConf(TbNewbieGuideConf other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Newbieguideconf.CNewbieGuideConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbNewbieGuideConf Clone()
		{
			return new TbNewbieGuideConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Newbieguideconf.TbNewbieGuideConf)(this)).Equals((Cfg.Newbieguideconf.TbNewbieGuideConf)(other as TbNewbieGuideConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbNewbieGuideConf other)
		{
			int num = ((other == null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (((RepeatedField<Cfg.Newbieguideconf.CNewbieGuideConf>)(dataList_)).Equals((RepeatedField<Cfg.Newbieguideconf.CNewbieGuideConf>)(other.dataList_)) ? 4 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = ((other != this) ? 2 : 3);
					break;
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
				default:
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0016:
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
					((RepeatedField<Cfg.Newbieguideconf.CNewbieGuideConf>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Newbieguideconf.CNewbieGuideConf>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<Cfg.Newbieguideconf.CNewbieGuideConf>)(dataList_)).CalculateSize((FieldCodec<Cfg.Newbieguideconf.CNewbieGuideConf>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0055;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_0055:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbNewbieGuideConf other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Newbieguideconf.CNewbieGuideConf>)(dataList_)).Add((IEnumerable<Cfg.Newbieguideconf.CNewbieGuideConf>)(other.dataList_));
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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						num = ((num2 == (uint)(10)) ? 0 : 2);
						continue;
					case 0:
						((RepeatedField<Cfg.Newbieguideconf.CNewbieGuideConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Newbieguideconf.CNewbieGuideConf>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
