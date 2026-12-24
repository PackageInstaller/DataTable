namespace Cfg.Vtuberchallenge
{
	public sealed class TbActivityInfo : IMessage<TbActivityInfo>, IMessage, IEquatable<TbActivityInfo>, IDeepCloneable<TbActivityInfo>, IBufferMessage
	{
		private static readonly MessageParser<TbActivityInfo> _parser = new MessageParser<TbActivityInfo>(() => new TbActivityInfo());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CActivityInfo> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CActivityInfo>)(CActivityInfo.Parser));

		private readonly RepeatedField<CActivityInfo> dataList_ = new RepeatedField<CActivityInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<TbActivityInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgVtuberchallengeReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbActivityInfo.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CActivityInfo> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbActivityInfo()
		{
		}

		[DebuggerNonUserCode]
		public TbActivityInfo(TbActivityInfo other)
			: this()
		{
			dataList_ = ((RepeatedField<CActivityInfo>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbActivityInfo Clone()
		{
			return new TbActivityInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbActivityInfo)(this)).Equals((TbActivityInfo)(other as TbActivityInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbActivityInfo other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 1:
					num = (((RepeatedField<CActivityInfo>)(dataList_)).Equals((RepeatedField<CActivityInfo>)(other.dataList_)) ? 5 : 4);
					break;
				case 0:
					num = ((other != this) ? 1 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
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
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0042;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0042:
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
					((RepeatedField<CActivityInfo>)(dataList_)).WriteTo(ref output, (FieldCodec<CActivityInfo>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<CActivityInfo>)(dataList_)).CalculateSize((FieldCodec<CActivityInfo>)(_repeated_dataList_codec))));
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
		public void MergeFrom(TbActivityInfo other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CActivityInfo>)(dataList_)).Add((IEnumerable<CActivityInfo>)(other.dataList_));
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
						num = ((num2 != (uint)(10)) ? 0 : 1);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 1:
						((RepeatedField<CActivityInfo>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CActivityInfo>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
