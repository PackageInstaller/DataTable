namespace Cfg.Svrglobalconf
{
	public sealed class TbSvrSecondNameConf : IMessage<TbSvrSecondNameConf>, IMessage, IEquatable<TbSvrSecondNameConf>, IDeepCloneable<TbSvrSecondNameConf>, IBufferMessage
	{
		private static readonly MessageParser<TbSvrSecondNameConf> _parser = new MessageParser<TbSvrSecondNameConf>(() => new TbSvrSecondNameConf());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CSvrSecondNameConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<CSvrSecondNameConf>)(CSvrSecondNameConf.Parser));

		private readonly RepeatedField<CSvrSecondNameConf> dataList_ = new RepeatedField<CSvrSecondNameConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TbSvrSecondNameConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSvrglobalconfReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbSvrSecondNameConf.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CSvrSecondNameConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbSvrSecondNameConf()
		{
		}

		[DebuggerNonUserCode]
		public TbSvrSecondNameConf(TbSvrSecondNameConf other)
			: this()
		{
			dataList_ = ((RepeatedField<CSvrSecondNameConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbSvrSecondNameConf Clone()
		{
			return new TbSvrSecondNameConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbSvrSecondNameConf)(this)).Equals((TbSvrSecondNameConf)(other as TbSvrSecondNameConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbSvrSecondNameConf other)
		{
			int num = ((other == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					num = (((RepeatedField<CSvrSecondNameConf>)(dataList_)).Equals((RepeatedField<CSvrSecondNameConf>)(other.dataList_)) ? 5 : 4);
					break;
				case 2:
					num = ((other != this) ? 0 : 3);
					break;
				case 3:
					return (byte)(1) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
					((RepeatedField<CSvrSecondNameConf>)(dataList_)).WriteTo(ref output, (FieldCodec<CSvrSecondNameConf>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CSvrSecondNameConf>)(dataList_)).CalculateSize((FieldCodec<CSvrSecondNameConf>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_0016:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbSvrSecondNameConf other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CSvrSecondNameConf>)(dataList_)).Add((IEnumerable<CSvrSecondNameConf>)(other.dataList_));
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
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 0);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 1:
						((RepeatedField<CSvrSecondNameConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CSvrSecondNameConf>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
