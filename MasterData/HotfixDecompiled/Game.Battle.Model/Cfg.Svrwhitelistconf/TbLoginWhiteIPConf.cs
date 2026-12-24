namespace Cfg.Svrwhitelistconf
{
	public sealed class TbLoginWhiteIPConf : IMessage<TbLoginWhiteIPConf>, IMessage, IEquatable<TbLoginWhiteIPConf>, IDeepCloneable<TbLoginWhiteIPConf>, IBufferMessage
	{
		private static readonly MessageParser<TbLoginWhiteIPConf> _parser = new MessageParser<TbLoginWhiteIPConf>(() => new TbLoginWhiteIPConf());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<LoginWhiteIPConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<LoginWhiteIPConf>)(LoginWhiteIPConf.Parser));

		private readonly RepeatedField<LoginWhiteIPConf> dataList_ = new RepeatedField<LoginWhiteIPConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TbLoginWhiteIPConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSvrwhitelistconfReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbLoginWhiteIPConf.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<LoginWhiteIPConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbLoginWhiteIPConf()
		{
		}

		[DebuggerNonUserCode]
		public TbLoginWhiteIPConf(TbLoginWhiteIPConf other)
			: this()
		{
			dataList_ = ((RepeatedField<LoginWhiteIPConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbLoginWhiteIPConf Clone()
		{
			return new TbLoginWhiteIPConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbLoginWhiteIPConf)(this)).Equals((TbLoginWhiteIPConf)(other as TbLoginWhiteIPConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbLoginWhiteIPConf other)
		{
			int num = ((other == null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 5:
					num = ((other != this) ? 0 : 3);
					break;
				case 3:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = (((RepeatedField<LoginWhiteIPConf>)(dataList_)).Equals((RepeatedField<LoginWhiteIPConf>)(other.dataList_)) ? 2 : 4);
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
					((RepeatedField<LoginWhiteIPConf>)(dataList_)).WriteTo(ref output, (FieldCodec<LoginWhiteIPConf>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<LoginWhiteIPConf>)(dataList_)).CalculateSize((FieldCodec<LoginWhiteIPConf>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0061;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0061:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbLoginWhiteIPConf other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<LoginWhiteIPConf>)(dataList_)).Add((IEnumerable<LoginWhiteIPConf>)(other.dataList_));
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
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 3);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 3:
						((RepeatedField<LoginWhiteIPConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<LoginWhiteIPConf>)(_repeated_dataList_codec));
						break;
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
