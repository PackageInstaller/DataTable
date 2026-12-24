namespace Cfg.Actquestioncollect
{
	public sealed class TbQuestionnaire : IMessage<TbQuestionnaire>, IMessage, IEquatable<TbQuestionnaire>, IDeepCloneable<TbQuestionnaire>, IBufferMessage
	{
		private static readonly MessageParser<TbQuestionnaire> _parser = new MessageParser<TbQuestionnaire>(() => new TbQuestionnaire());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CQuestionnaire> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<CQuestionnaire>)(CQuestionnaire.Parser));

		private readonly RepeatedField<CQuestionnaire> dataList_ = new RepeatedField<CQuestionnaire>();

		[DebuggerNonUserCode]
		public static MessageParser<TbQuestionnaire> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgActquestioncollectReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbQuestionnaire.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CQuestionnaire> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbQuestionnaire()
		{
		}

		[DebuggerNonUserCode]
		public TbQuestionnaire(TbQuestionnaire other)
			: this()
		{
			dataList_ = ((RepeatedField<CQuestionnaire>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbQuestionnaire Clone()
		{
			return new TbQuestionnaire(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbQuestionnaire)(this)).Equals((TbQuestionnaire)(other as TbQuestionnaire));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbQuestionnaire other)
		{
			int num = ((other == null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((other == this) ? 1 : 3);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(1) != 0;
				case 3:
					num = (((RepeatedField<CQuestionnaire>)(dataList_)).Equals((RepeatedField<CQuestionnaire>)(other.dataList_)) ? 2 : 5);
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
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_005b;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_005b:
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
					((RepeatedField<CQuestionnaire>)(dataList_)).WriteTo(ref output, (FieldCodec<CQuestionnaire>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<CQuestionnaire>)(dataList_)).CalculateSize((FieldCodec<CQuestionnaire>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_006a;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_006a:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbQuestionnaire other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CQuestionnaire>)(dataList_)).Add((IEnumerable<CQuestionnaire>)(other.dataList_));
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
					case 3:
						((RepeatedField<CQuestionnaire>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CQuestionnaire>)(_repeated_dataList_codec));
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
