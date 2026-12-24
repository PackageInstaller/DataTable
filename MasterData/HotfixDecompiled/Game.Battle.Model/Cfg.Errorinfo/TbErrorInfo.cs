namespace Cfg.Errorinfo
{
	public sealed class TbErrorInfo : IMessage<TbErrorInfo>, IMessage, IEquatable<TbErrorInfo>, IDeepCloneable<TbErrorInfo>, IBufferMessage
	{
		private static readonly MessageParser<TbErrorInfo> _parser = new MessageParser<TbErrorInfo>(() => new TbErrorInfo());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CErrorInfo> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Errorinfo.CErrorInfo>)(Cfg.Errorinfo.CErrorInfo.Parser));

		private readonly RepeatedField<CErrorInfo> dataList_ = new RepeatedField<CErrorInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<TbErrorInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgErrorinfoReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Errorinfo.TbErrorInfo.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CErrorInfo> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbErrorInfo()
		{
		}

		[DebuggerNonUserCode]
		public TbErrorInfo(TbErrorInfo other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Errorinfo.CErrorInfo>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbErrorInfo Clone()
		{
			return new TbErrorInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Errorinfo.TbErrorInfo)(this)).Equals((Cfg.Errorinfo.TbErrorInfo)(other as TbErrorInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbErrorInfo other)
		{
			int num = ((other != null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				case 5:
					num = ((other == this) ? 4 : 1);
					break;
				case 3:
					return (byte)(0) != 0;
				case 1:
					num = ((!((RepeatedField<Cfg.Errorinfo.CErrorInfo>)(dataList_)).Equals((RepeatedField<Cfg.Errorinfo.CErrorInfo>)(other.dataList_))) ? 3 : 0);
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
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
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
					((RepeatedField<Cfg.Errorinfo.CErrorInfo>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Errorinfo.CErrorInfo>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.Errorinfo.CErrorInfo>)(dataList_)).CalculateSize((FieldCodec<Cfg.Errorinfo.CErrorInfo>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0055;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_0055:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbErrorInfo other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Errorinfo.CErrorInfo>)(dataList_)).Add((IEnumerable<Cfg.Errorinfo.CErrorInfo>)(other.dataList_));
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
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 2:
						((RepeatedField<Cfg.Errorinfo.CErrorInfo>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Errorinfo.CErrorInfo>)(_repeated_dataList_codec));
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 0 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
