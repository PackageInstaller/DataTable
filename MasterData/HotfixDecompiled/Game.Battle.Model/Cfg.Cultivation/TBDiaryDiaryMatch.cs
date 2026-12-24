namespace Cfg.Cultivation
{
	public sealed class TBDiaryDiaryMatch : IMessage<TBDiaryDiaryMatch>, IMessage, IEquatable<TBDiaryDiaryMatch>, IDeepCloneable<TBDiaryDiaryMatch>, IBufferMessage
	{
		private static readonly MessageParser<TBDiaryDiaryMatch> _parser = new MessageParser<TBDiaryDiaryMatch>(() => new TBDiaryDiaryMatch());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CDiaryMatch> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CDiaryMatch>)(CDiaryMatch.Parser));

		private readonly RepeatedField<CDiaryMatch> dataList_ = new RepeatedField<CDiaryMatch>();

		[DebuggerNonUserCode]
		public static MessageParser<TBDiaryDiaryMatch> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[113];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TBDiaryDiaryMatch.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CDiaryMatch> DataList => dataList_;

		[DebuggerNonUserCode]
		public TBDiaryDiaryMatch()
		{
		}

		[DebuggerNonUserCode]
		public TBDiaryDiaryMatch(TBDiaryDiaryMatch other)
			: this()
		{
			dataList_ = ((RepeatedField<CDiaryMatch>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TBDiaryDiaryMatch Clone()
		{
			return new TBDiaryDiaryMatch(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TBDiaryDiaryMatch)(this)).Equals((TBDiaryDiaryMatch)(other as TBDiaryDiaryMatch));
		}

		[DebuggerNonUserCode]
		public bool Equals(TBDiaryDiaryMatch other)
		{
			int num = ((other == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((other == this) ? 4 : 3);
					break;
				case 3:
					num = ((!((RepeatedField<CDiaryMatch>)(dataList_)).Equals((RepeatedField<CDiaryMatch>)(other.dataList_))) ? 5 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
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
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0053;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_0053:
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
					((RepeatedField<CDiaryMatch>)(dataList_)).WriteTo(ref output, (FieldCodec<CDiaryMatch>)(_repeated_dataList_codec));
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
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<CDiaryMatch>)(dataList_)).CalculateSize((FieldCodec<CDiaryMatch>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TBDiaryDiaryMatch other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CDiaryMatch>)(dataList_)).Add((IEnumerable<CDiaryMatch>)(other.dataList_));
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
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((RepeatedField<CDiaryMatch>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CDiaryMatch>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 == (uint)(10)) ? 0 : 1);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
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
