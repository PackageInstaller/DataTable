namespace Cfg.Svrmailconf
{
	public sealed class TbSvrTemplateMailConf : IMessage<TbSvrTemplateMailConf>, IMessage, IEquatable<TbSvrTemplateMailConf>, IDeepCloneable<TbSvrTemplateMailConf>, IBufferMessage
	{
		private static readonly MessageParser<TbSvrTemplateMailConf> _parser = new MessageParser<TbSvrTemplateMailConf>(() => new TbSvrTemplateMailConf());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CSvrTemplateMailConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CSvrTemplateMailConf>)(CSvrTemplateMailConf.Parser));

		private readonly RepeatedField<CSvrTemplateMailConf> dataList_ = new RepeatedField<CSvrTemplateMailConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TbSvrTemplateMailConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSvrmailconfReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbSvrTemplateMailConf.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CSvrTemplateMailConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbSvrTemplateMailConf()
		{
		}

		[DebuggerNonUserCode]
		public TbSvrTemplateMailConf(TbSvrTemplateMailConf other)
			: this()
		{
			dataList_ = ((RepeatedField<CSvrTemplateMailConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbSvrTemplateMailConf Clone()
		{
			return new TbSvrTemplateMailConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbSvrTemplateMailConf)(this)).Equals((TbSvrTemplateMailConf)(other as TbSvrTemplateMailConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbSvrTemplateMailConf other)
		{
			int num = ((other == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = ((other != this) ? 4 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = (((RepeatedField<CSvrTemplateMailConf>)(dataList_)).Equals((RepeatedField<CSvrTemplateMailConf>)(other.dataList_)) ? 2 : 3);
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
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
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
				((RepeatedField<CSvrTemplateMailConf>)(dataList_)).WriteTo(ref output, (FieldCodec<CSvrTemplateMailConf>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Add((num2), (((RepeatedField<CSvrTemplateMailConf>)(dataList_)).CalculateSize((FieldCodec<CSvrTemplateMailConf>)(_repeated_dataList_codec))));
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
		public void MergeFrom(TbSvrTemplateMailConf other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CSvrTemplateMailConf>)(dataList_)).Add((IEnumerable<CSvrTemplateMailConf>)(other.dataList_));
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
						num = 2;
						continue;
					case 1:
						((RepeatedField<CSvrTemplateMailConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CSvrTemplateMailConf>)(_repeated_dataList_codec));
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)(10)) ? 1 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
