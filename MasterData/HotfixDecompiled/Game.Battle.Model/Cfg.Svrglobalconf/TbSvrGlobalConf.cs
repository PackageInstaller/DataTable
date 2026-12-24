namespace Cfg.Svrglobalconf
{
	public sealed class TbSvrGlobalConf : IMessage<TbSvrGlobalConf>, IMessage, IEquatable<TbSvrGlobalConf>, IDeepCloneable<TbSvrGlobalConf>, IBufferMessage
	{
		private static readonly MessageParser<TbSvrGlobalConf> _parser = new MessageParser<TbSvrGlobalConf>(() => new TbSvrGlobalConf());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CSvrGlobalConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CSvrGlobalConf>)(CSvrGlobalConf.Parser));

		private readonly RepeatedField<CSvrGlobalConf> dataList_ = new RepeatedField<CSvrGlobalConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TbSvrGlobalConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSvrglobalconfReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbSvrGlobalConf.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CSvrGlobalConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbSvrGlobalConf()
		{
		}

		[DebuggerNonUserCode]
		public TbSvrGlobalConf(TbSvrGlobalConf other)
			: this()
		{
			dataList_ = ((RepeatedField<CSvrGlobalConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbSvrGlobalConf Clone()
		{
			return new TbSvrGlobalConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbSvrGlobalConf)(this)).Equals((TbSvrGlobalConf)(other as TbSvrGlobalConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbSvrGlobalConf other)
		{
			int num = ((other != null) ? 2 : 5);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(1) != 0;
				case 2:
					num = ((other != this) ? 3 : 4);
					break;
				case 3:
					num = (((RepeatedField<CSvrGlobalConf>)(dataList_)).Equals((RepeatedField<CSvrGlobalConf>)(other.dataList_)) ? 0 : 1);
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
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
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
				default:
					((RepeatedField<CSvrGlobalConf>)(dataList_)).WriteTo(ref output, (FieldCodec<CSvrGlobalConf>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CSvrGlobalConf>)(dataList_)).CalculateSize((FieldCodec<CSvrGlobalConf>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_001e:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbSvrGlobalConf other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CSvrGlobalConf>)(dataList_)).Add((IEnumerable<CSvrGlobalConf>)(other.dataList_));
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
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 0 : 2);
						continue;
					case 2:
						((RepeatedField<CSvrGlobalConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CSvrGlobalConf>)(_repeated_dataList_codec));
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
