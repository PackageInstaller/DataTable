namespace Cfg.Svrannounceconf
{
	public sealed class TbSvrLoginAdvConf : IMessage<TbSvrLoginAdvConf>, IMessage, IEquatable<TbSvrLoginAdvConf>, IDeepCloneable<TbSvrLoginAdvConf>, IBufferMessage
	{
		private static readonly MessageParser<TbSvrLoginAdvConf> _parser = new MessageParser<TbSvrLoginAdvConf>(() => new TbSvrLoginAdvConf());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CSvrLoginAdvConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CSvrLoginAdvConf>)(CSvrLoginAdvConf.Parser));

		private readonly RepeatedField<CSvrLoginAdvConf> dataList_ = new RepeatedField<CSvrLoginAdvConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TbSvrLoginAdvConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSvrannounceconfReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2097817526), (-2097817525))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbSvrLoginAdvConf.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CSvrLoginAdvConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbSvrLoginAdvConf()
		{
		}

		[DebuggerNonUserCode]
		public TbSvrLoginAdvConf(TbSvrLoginAdvConf other)
			: this()
		{
			dataList_ = ((RepeatedField<CSvrLoginAdvConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbSvrLoginAdvConf Clone()
		{
			return new TbSvrLoginAdvConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbSvrLoginAdvConf)(this)).Equals((TbSvrLoginAdvConf)(other as TbSvrLoginAdvConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbSvrLoginAdvConf other)
		{
			int num = ((other != null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((other == this) ? 5 : 2);
					break;
				case 2:
					num = ((!((RepeatedField<CSvrLoginAdvConf>)(dataList_)).Equals((RepeatedField<CSvrLoginAdvConf>)(other.dataList_))) ? 0 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 1:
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
						goto IL_0043;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_0043:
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
					((RepeatedField<CSvrLoginAdvConf>)(dataList_)).WriteTo(ref output, (FieldCodec<CSvrLoginAdvConf>)(_repeated_dataList_codec));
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
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<CSvrLoginAdvConf>)(dataList_)).CalculateSize((FieldCodec<CSvrLoginAdvConf>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_004d;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_004d:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbSvrLoginAdvConf other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CSvrLoginAdvConf>)(dataList_)).Add((IEnumerable<CSvrLoginAdvConf>)(other.dataList_));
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
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 1:
						((RepeatedField<CSvrLoginAdvConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CSvrLoginAdvConf>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
