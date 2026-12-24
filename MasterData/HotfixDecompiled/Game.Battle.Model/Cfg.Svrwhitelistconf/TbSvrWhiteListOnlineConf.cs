namespace Cfg.Svrwhitelistconf
{
	public sealed class TbSvrWhiteListOnlineConf : IMessage<TbSvrWhiteListOnlineConf>, IMessage, IEquatable<TbSvrWhiteListOnlineConf>, IDeepCloneable<TbSvrWhiteListOnlineConf>, IBufferMessage
	{
		private static readonly MessageParser<TbSvrWhiteListOnlineConf> _parser = new MessageParser<TbSvrWhiteListOnlineConf>(() => new TbSvrWhiteListOnlineConf());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CSvrWhiteListOnlineConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<CSvrWhiteListOnlineConf>)(CSvrWhiteListOnlineConf.Parser));

		private readonly RepeatedField<CSvrWhiteListOnlineConf> dataList_ = new RepeatedField<CSvrWhiteListOnlineConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TbSvrWhiteListOnlineConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSvrwhitelistconfReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbSvrWhiteListOnlineConf.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CSvrWhiteListOnlineConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbSvrWhiteListOnlineConf()
		{
		}

		[DebuggerNonUserCode]
		public TbSvrWhiteListOnlineConf(TbSvrWhiteListOnlineConf other)
			: this()
		{
			dataList_ = ((RepeatedField<CSvrWhiteListOnlineConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbSvrWhiteListOnlineConf Clone()
		{
			return new TbSvrWhiteListOnlineConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbSvrWhiteListOnlineConf)(this)).Equals((TbSvrWhiteListOnlineConf)(other as TbSvrWhiteListOnlineConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbSvrWhiteListOnlineConf other)
		{
			int num = ((other != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = (((RepeatedField<CSvrWhiteListOnlineConf>)(dataList_)).Equals((RepeatedField<CSvrWhiteListOnlineConf>)(other.dataList_)) ? 0 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other == this) ? 4 : 5);
					break;
				case 0:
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
						goto IL_005b;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_005b:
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
					((RepeatedField<CSvrWhiteListOnlineConf>)(dataList_)).WriteTo(ref output, (FieldCodec<CSvrWhiteListOnlineConf>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CSvrWhiteListOnlineConf>)(dataList_)).CalculateSize((FieldCodec<CSvrWhiteListOnlineConf>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_006a;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_006a:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbSvrWhiteListOnlineConf other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CSvrWhiteListOnlineConf>)(dataList_)).Add((IEnumerable<CSvrWhiteListOnlineConf>)(other.dataList_));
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
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 3);
						continue;
					case 3:
						((RepeatedField<CSvrWhiteListOnlineConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CSvrWhiteListOnlineConf>)(_repeated_dataList_codec));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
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
