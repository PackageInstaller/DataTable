namespace Cfg.Myidol
{
	public sealed class TbAccountLevelAward : IMessage<TbAccountLevelAward>, IMessage, IEquatable<TbAccountLevelAward>, IDeepCloneable<TbAccountLevelAward>, IBufferMessage
	{
		private static readonly MessageParser<TbAccountLevelAward> _parser = new MessageParser<TbAccountLevelAward>(() => new TbAccountLevelAward());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CAccountLevelAward> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CAccountLevelAward>)(CAccountLevelAward.Parser));

		private readonly RepeatedField<CAccountLevelAward> dataList_ = new RepeatedField<CAccountLevelAward>();

		[DebuggerNonUserCode]
		public static MessageParser<TbAccountLevelAward> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMyidolReflection.Descriptor)).MessageTypes[10];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbAccountLevelAward.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CAccountLevelAward> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbAccountLevelAward()
		{
		}

		[DebuggerNonUserCode]
		public TbAccountLevelAward(TbAccountLevelAward other)
			: this()
		{
			dataList_ = ((RepeatedField<CAccountLevelAward>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbAccountLevelAward Clone()
		{
			return new TbAccountLevelAward(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbAccountLevelAward)(this)).Equals((TbAccountLevelAward)(other as TbAccountLevelAward));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbAccountLevelAward other)
		{
			int num = ((other != null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((other != this) ? 4 : 3);
					break;
				case 4:
					num = ((!((RepeatedField<CAccountLevelAward>)(dataList_)).Equals((RepeatedField<CAccountLevelAward>)(other.dataList_))) ? 1 : 0);
					break;
				case 3:
					return (byte)(1) != 0;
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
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
					((RepeatedField<CAccountLevelAward>)(dataList_)).WriteTo(ref output, (FieldCodec<CAccountLevelAward>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<CAccountLevelAward>)(dataList_)).CalculateSize((FieldCodec<CAccountLevelAward>)(_repeated_dataList_codec))));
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
		public void MergeFrom(TbAccountLevelAward other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CAccountLevelAward>)(dataList_)).Add((IEnumerable<CAccountLevelAward>)(other.dataList_));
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
						num = ((num2 == (uint)(10)) ? 2 : 0);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 2:
						((RepeatedField<CAccountLevelAward>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CAccountLevelAward>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
