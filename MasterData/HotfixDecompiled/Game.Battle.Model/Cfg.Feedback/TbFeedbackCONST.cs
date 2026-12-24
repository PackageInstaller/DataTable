namespace Cfg.Feedback
{
	public sealed class TbFeedbackCONST : IMessage<TbFeedbackCONST>, IMessage, IEquatable<TbFeedbackCONST>, IDeepCloneable<TbFeedbackCONST>, IBufferMessage
	{
		private static readonly MessageParser<TbFeedbackCONST> _parser = new MessageParser<TbFeedbackCONST>(() => new TbFeedbackCONST());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CFeedbackCONST> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<CFeedbackCONST>)(CFeedbackCONST.Parser));

		private readonly RepeatedField<CFeedbackCONST> dataList_ = new RepeatedField<CFeedbackCONST>();

		[DebuggerNonUserCode]
		public static MessageParser<TbFeedbackCONST> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgFeedbackReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2097817526), (-2097817525))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbFeedbackCONST.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CFeedbackCONST> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbFeedbackCONST()
		{
		}

		[DebuggerNonUserCode]
		public TbFeedbackCONST(TbFeedbackCONST other)
			: this()
		{
			dataList_ = ((RepeatedField<CFeedbackCONST>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbFeedbackCONST Clone()
		{
			return new TbFeedbackCONST(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbFeedbackCONST)(this)).Equals((TbFeedbackCONST)(other as TbFeedbackCONST));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbFeedbackCONST other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((other == this) ? 4 : 5);
					break;
				case 4:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 5:
					num = (((RepeatedField<CFeedbackCONST>)(dataList_)).Equals((RepeatedField<CFeedbackCONST>)(other.dataList_)) ? 2 : 1);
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
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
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
					((RepeatedField<CFeedbackCONST>)(dataList_)).WriteTo(ref output, (FieldCodec<CFeedbackCONST>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<CFeedbackCONST>)(dataList_)).CalculateSize((FieldCodec<CFeedbackCONST>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_0062;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0062:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbFeedbackCONST other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CFeedbackCONST>)(dataList_)).Add((IEnumerable<CFeedbackCONST>)(other.dataList_));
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
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 0 : 1);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((RepeatedField<CFeedbackCONST>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CFeedbackCONST>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
