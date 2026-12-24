namespace Cfg.Svrwhitelistconf
{
	public sealed class TbSvrWhiteListConf : IMessage<TbSvrWhiteListConf>, IMessage, IEquatable<TbSvrWhiteListConf>, IDeepCloneable<TbSvrWhiteListConf>, IBufferMessage
	{
		private static readonly MessageParser<TbSvrWhiteListConf> _parser = new MessageParser<TbSvrWhiteListConf>(() => new TbSvrWhiteListConf());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CSvrSvrWhiteListConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CSvrSvrWhiteListConf>)(CSvrSvrWhiteListConf.Parser));

		private readonly RepeatedField<CSvrSvrWhiteListConf> dataList_ = new RepeatedField<CSvrSvrWhiteListConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TbSvrWhiteListConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSvrwhitelistconfReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbSvrWhiteListConf.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CSvrSvrWhiteListConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbSvrWhiteListConf()
		{
		}

		[DebuggerNonUserCode]
		public TbSvrWhiteListConf(TbSvrWhiteListConf other)
			: this()
		{
			dataList_ = ((RepeatedField<CSvrSvrWhiteListConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbSvrWhiteListConf Clone()
		{
			return new TbSvrWhiteListConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbSvrWhiteListConf)(this)).Equals((TbSvrWhiteListConf)(other as TbSvrWhiteListConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbSvrWhiteListConf other)
		{
			int num = ((other != null) ? 4 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 0:
					num = (((RepeatedField<CSvrSvrWhiteListConf>)(dataList_)).Equals((RepeatedField<CSvrSvrWhiteListConf>)(other.dataList_)) ? 5 : 2);
					break;
				case 3:
					return (byte)(1) != 0;
				case 4:
					num = ((other != this) ? 0 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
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
					((RepeatedField<CSvrSvrWhiteListConf>)(dataList_)).WriteTo(ref output, (FieldCodec<CSvrSvrWhiteListConf>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CSvrSvrWhiteListConf>)(dataList_)).CalculateSize((FieldCodec<CSvrSvrWhiteListConf>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbSvrWhiteListConf other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CSvrSvrWhiteListConf>)(dataList_)).Add((IEnumerable<CSvrSvrWhiteListConf>)(other.dataList_));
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
						((RepeatedField<CSvrSvrWhiteListConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CSvrSvrWhiteListConf>)(_repeated_dataList_codec));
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
