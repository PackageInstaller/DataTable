namespace Cfg.Syscommon
{
	public sealed class TbSysConditionConf : IMessage<TbSysConditionConf>, IMessage, IEquatable<TbSysConditionConf>, IDeepCloneable<TbSysConditionConf>, IBufferMessage
	{
		private static readonly MessageParser<TbSysConditionConf> _parser = new MessageParser<TbSysConditionConf>(() => new TbSysConditionConf());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CSysConditionConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CSysConditionConf>)(CSysConditionConf.Parser));

		private readonly RepeatedField<CSysConditionConf> dataList_ = new RepeatedField<CSysConditionConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TbSysConditionConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSyscommonReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbSysConditionConf.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CSysConditionConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbSysConditionConf()
		{
		}

		[DebuggerNonUserCode]
		public TbSysConditionConf(TbSysConditionConf other)
			: this()
		{
			dataList_ = ((RepeatedField<CSysConditionConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbSysConditionConf Clone()
		{
			return new TbSysConditionConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbSysConditionConf)(this)).Equals((TbSysConditionConf)(other as TbSysConditionConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbSysConditionConf other)
		{
			int num = ((other != null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = (((RepeatedField<CSysConditionConf>)(dataList_)).Equals((RepeatedField<CSysConditionConf>)(other.dataList_)) ? 4 : 0);
					break;
				case 1:
					num = ((other != this) ? 3 : 2);
					break;
				case 4:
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
					((RepeatedField<CSysConditionConf>)(dataList_)).WriteTo(ref output, (FieldCodec<CSysConditionConf>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<CSysConditionConf>)(dataList_)).CalculateSize((FieldCodec<CSysConditionConf>)(_repeated_dataList_codec))));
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
		public void MergeFrom(TbSysConditionConf other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CSysConditionConf>)(dataList_)).Add((IEnumerable<CSysConditionConf>)(other.dataList_));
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
					case 1:
						((RepeatedField<CSysConditionConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CSysConditionConf>)(_repeated_dataList_codec));
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					default:
						num = ((num2 != (uint)(10)) ? 0 : 1);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
