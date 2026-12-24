namespace Cfg.Svrmailconf
{
	public sealed class TbSvrExcelMailConf : IMessage<TbSvrExcelMailConf>, IMessage, IEquatable<TbSvrExcelMailConf>, IDeepCloneable<TbSvrExcelMailConf>, IBufferMessage
	{
		private static readonly MessageParser<TbSvrExcelMailConf> _parser = new MessageParser<TbSvrExcelMailConf>(() => new TbSvrExcelMailConf());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CSvrExcelMailConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CSvrExcelMailConf>)(CSvrExcelMailConf.Parser));

		private readonly RepeatedField<CSvrExcelMailConf> dataList_ = new RepeatedField<CSvrExcelMailConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TbSvrExcelMailConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSvrmailconfReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbSvrExcelMailConf.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CSvrExcelMailConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbSvrExcelMailConf()
		{
		}

		[DebuggerNonUserCode]
		public TbSvrExcelMailConf(TbSvrExcelMailConf other)
			: this()
		{
			dataList_ = ((RepeatedField<CSvrExcelMailConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbSvrExcelMailConf Clone()
		{
			return new TbSvrExcelMailConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbSvrExcelMailConf)(this)).Equals((TbSvrExcelMailConf)(other as TbSvrExcelMailConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbSvrExcelMailConf other)
		{
			int num = ((other == null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!((RepeatedField<CSvrExcelMailConf>)(dataList_)).Equals((RepeatedField<CSvrExcelMailConf>)(other.dataList_))) ? 0 : 2);
					break;
				case 4:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other != this) ? 1 : 4);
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
				default:
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0052;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0052:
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
					((RepeatedField<CSvrExcelMailConf>)(dataList_)).WriteTo(ref output, (FieldCodec<CSvrExcelMailConf>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CSvrExcelMailConf>)(dataList_)).CalculateSize((FieldCodec<CSvrExcelMailConf>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbSvrExcelMailConf other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CSvrExcelMailConf>)(dataList_)).Add((IEnumerable<CSvrExcelMailConf>)(other.dataList_));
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
					case 3:
						((RepeatedField<CSvrExcelMailConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CSvrExcelMailConf>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 3);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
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
