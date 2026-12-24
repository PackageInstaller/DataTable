namespace Cfg.Actbless
{
	public sealed class TbGiftStoryMail : IMessage<TbGiftStoryMail>, IMessage, IEquatable<TbGiftStoryMail>, IDeepCloneable<TbGiftStoryMail>, IBufferMessage
	{
		private static readonly MessageParser<TbGiftStoryMail> _parser = new MessageParser<TbGiftStoryMail>(() => new TbGiftStoryMail());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CGiftStoryMail> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CGiftStoryMail>)(CGiftStoryMail.Parser));

		private readonly RepeatedField<CGiftStoryMail> dataList_ = new RepeatedField<CGiftStoryMail>();

		[DebuggerNonUserCode]
		public static MessageParser<TbGiftStoryMail> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgActblessReflection.Descriptor)).MessageTypes[ExprUtility.Add((-201418147), (201418157))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbGiftStoryMail.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CGiftStoryMail> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbGiftStoryMail()
		{
		}

		[DebuggerNonUserCode]
		public TbGiftStoryMail(TbGiftStoryMail other)
			: this()
		{
			dataList_ = ((RepeatedField<CGiftStoryMail>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbGiftStoryMail Clone()
		{
			return new TbGiftStoryMail(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbGiftStoryMail)(this)).Equals((TbGiftStoryMail)(other as TbGiftStoryMail));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbGiftStoryMail other)
		{
			int num = ((other != null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = (((RepeatedField<CGiftStoryMail>)(dataList_)).Equals((RepeatedField<CGiftStoryMail>)(other.dataList_)) ? 1 : 3);
					break;
				case 2:
					num = ((other == this) ? 0 : 5);
					break;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_006d;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_006d:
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
					((RepeatedField<CGiftStoryMail>)(dataList_)).WriteTo(ref output, (FieldCodec<CGiftStoryMail>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<CGiftStoryMail>)(dataList_)).CalculateSize((FieldCodec<CGiftStoryMail>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_0073;
					}
					break;
				}
				break;
				IL_0073:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbGiftStoryMail other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CGiftStoryMail>)(dataList_)).Add((IEnumerable<CGiftStoryMail>)(other.dataList_));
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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 3:
						((RepeatedField<CGiftStoryMail>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CGiftStoryMail>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 2 : 3);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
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
