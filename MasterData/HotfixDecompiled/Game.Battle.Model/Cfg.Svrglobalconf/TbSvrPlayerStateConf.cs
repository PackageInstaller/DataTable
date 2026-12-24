namespace Cfg.Svrglobalconf
{
	public sealed class TbSvrPlayerStateConf : IMessage<TbSvrPlayerStateConf>, IMessage, IEquatable<TbSvrPlayerStateConf>, IDeepCloneable<TbSvrPlayerStateConf>, IBufferMessage
	{
		private static readonly MessageParser<TbSvrPlayerStateConf> _parser = new MessageParser<TbSvrPlayerStateConf>(() => new TbSvrPlayerStateConf());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CSvrPlayerStateConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CSvrPlayerStateConf>)(CSvrPlayerStateConf.Parser));

		private readonly RepeatedField<CSvrPlayerStateConf> dataList_ = new RepeatedField<CSvrPlayerStateConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TbSvrPlayerStateConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSvrglobalconfReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbSvrPlayerStateConf.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CSvrPlayerStateConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbSvrPlayerStateConf()
		{
		}

		[DebuggerNonUserCode]
		public TbSvrPlayerStateConf(TbSvrPlayerStateConf other)
			: this()
		{
			dataList_ = ((RepeatedField<CSvrPlayerStateConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbSvrPlayerStateConf Clone()
		{
			return new TbSvrPlayerStateConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbSvrPlayerStateConf)(this)).Equals((TbSvrPlayerStateConf)(other as TbSvrPlayerStateConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbSvrPlayerStateConf other)
		{
			int num = ((other == null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((other != this) ? 4 : 3);
					break;
				case 4:
					num = (((RepeatedField<CSvrPlayerStateConf>)(dataList_)).Equals((RepeatedField<CSvrPlayerStateConf>)(other.dataList_)) ? 2 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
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
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_0053;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0053:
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
					((RepeatedField<CSvrPlayerStateConf>)(dataList_)).WriteTo(ref output, (FieldCodec<CSvrPlayerStateConf>)(_repeated_dataList_codec));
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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<CSvrPlayerStateConf>)(dataList_)).CalculateSize((FieldCodec<CSvrPlayerStateConf>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbSvrPlayerStateConf other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CSvrPlayerStateConf>)(dataList_)).Add((IEnumerable<CSvrPlayerStateConf>)(other.dataList_));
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
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((RepeatedField<CSvrPlayerStateConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CSvrPlayerStateConf>)(_repeated_dataList_codec));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)(10)) ? 2 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
