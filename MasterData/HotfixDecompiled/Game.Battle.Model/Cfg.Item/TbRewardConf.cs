namespace Cfg.Item
{
	public sealed class TbRewardConf : IMessage<TbRewardConf>, IMessage, IEquatable<TbRewardConf>, IDeepCloneable<TbRewardConf>, IBufferMessage
	{
		private static readonly MessageParser<TbRewardConf> _parser = new MessageParser<TbRewardConf>(() => new TbRewardConf());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CRewradConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CRewradConf>)(CRewradConf.Parser));

		private readonly RepeatedField<CRewradConf> dataList_ = new RepeatedField<CRewradConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TbRewardConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgItemReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbRewardConf.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CRewradConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbRewardConf()
		{
		}

		[DebuggerNonUserCode]
		public TbRewardConf(TbRewardConf other)
			: this()
		{
			dataList_ = ((RepeatedField<CRewradConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbRewardConf Clone()
		{
			return new TbRewardConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbRewardConf)(this)).Equals((TbRewardConf)(other as TbRewardConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbRewardConf other)
		{
			int num = ((other != null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((!((RepeatedField<CRewradConf>)(dataList_)).Equals((RepeatedField<CRewradConf>)(other.dataList_))) ? 4 : 2);
					break;
				case 3:
					return (byte)(1) != 0;
				case 5:
					num = ((other == this) ? 3 : 0);
					break;
				case 2:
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
					((RepeatedField<CRewradConf>)(dataList_)).WriteTo(ref output, (FieldCodec<CRewradConf>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CRewradConf>)(dataList_)).CalculateSize((FieldCodec<CRewradConf>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_001e:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbRewardConf other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CRewradConf>)(dataList_)).Add((IEnumerable<CRewradConf>)(other.dataList_));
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
						((RepeatedField<CRewradConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CRewradConf>)(_repeated_dataList_codec));
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 0 : 1);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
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
