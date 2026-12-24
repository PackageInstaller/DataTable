namespace Cfg.Svrglobalconf
{
	public sealed class TbSvrFirstNameConf : IMessage<TbSvrFirstNameConf>, IMessage, IEquatable<TbSvrFirstNameConf>, IDeepCloneable<TbSvrFirstNameConf>, IBufferMessage
	{
		private static readonly MessageParser<TbSvrFirstNameConf> _parser = new MessageParser<TbSvrFirstNameConf>(() => new TbSvrFirstNameConf());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CSvrFirstNameConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<CSvrFirstNameConf>)(CSvrFirstNameConf.Parser));

		private readonly RepeatedField<CSvrFirstNameConf> dataList_ = new RepeatedField<CSvrFirstNameConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TbSvrFirstNameConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSvrglobalconfReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbSvrFirstNameConf.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CSvrFirstNameConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbSvrFirstNameConf()
		{
		}

		[DebuggerNonUserCode]
		public TbSvrFirstNameConf(TbSvrFirstNameConf other)
			: this()
		{
			dataList_ = ((RepeatedField<CSvrFirstNameConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbSvrFirstNameConf Clone()
		{
			return new TbSvrFirstNameConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbSvrFirstNameConf)(this)).Equals((TbSvrFirstNameConf)(other as TbSvrFirstNameConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbSvrFirstNameConf other)
		{
			int num = ((other == null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((!((RepeatedField<CSvrFirstNameConf>)(dataList_)).Equals((RepeatedField<CSvrFirstNameConf>)(other.dataList_))) ? 4 : 0);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = ((other == this) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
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
					num2 ^= dataList_.GetHashCode();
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
					((RepeatedField<CSvrFirstNameConf>)(dataList_)).WriteTo(ref output, (FieldCodec<CSvrFirstNameConf>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CSvrFirstNameConf>)(dataList_)).CalculateSize((FieldCodec<CSvrFirstNameConf>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbSvrFirstNameConf other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CSvrFirstNameConf>)(dataList_)).Add((IEnumerable<CSvrFirstNameConf>)(other.dataList_));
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
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 0 : 2);
						continue;
					case 2:
						((RepeatedField<CSvrFirstNameConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CSvrFirstNameConf>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
