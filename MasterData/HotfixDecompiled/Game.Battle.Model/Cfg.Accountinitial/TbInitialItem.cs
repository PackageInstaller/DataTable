namespace Cfg.Accountinitial
{
	public sealed class TbInitialItem : IMessage<TbInitialItem>, IMessage, IEquatable<TbInitialItem>, IDeepCloneable<TbInitialItem>, IBufferMessage
	{
		private static readonly MessageParser<TbInitialItem> _parser = new MessageParser<TbInitialItem>(() => new TbInitialItem());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CInitialItem> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CInitialItem>)(CInitialItem.Parser));

		private readonly RepeatedField<CInitialItem> dataList_ = new RepeatedField<CInitialItem>();

		[DebuggerNonUserCode]
		public static MessageParser<TbInitialItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgAccountinitialReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbInitialItem.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CInitialItem> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbInitialItem()
		{
		}

		[DebuggerNonUserCode]
		public TbInitialItem(TbInitialItem other)
			: this()
		{
			dataList_ = ((RepeatedField<CInitialItem>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbInitialItem Clone()
		{
			return new TbInitialItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbInitialItem)(this)).Equals((TbInitialItem)(other as TbInitialItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbInitialItem other)
		{
			int num = ((other != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!((RepeatedField<CInitialItem>)(dataList_)).Equals((RepeatedField<CInitialItem>)(other.dataList_))) ? 4 : 5);
					break;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 1 : 2);
					break;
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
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
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<CInitialItem>)(dataList_)).WriteTo(ref output, (FieldCodec<CInitialItem>)(_repeated_dataList_codec));
				if (_unknownFields != null)
				{
					num = 1;
					continue;
				}
				return;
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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<CInitialItem>)(dataList_)).CalculateSize((FieldCodec<CInitialItem>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				}
				break;
				IL_001e:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbInitialItem other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CInitialItem>)(dataList_)).Add((IEnumerable<CInitialItem>)(other.dataList_));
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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 == (uint)(10)) ? 2 : 3);
						continue;
					case 2:
						((RepeatedField<CInitialItem>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CInitialItem>)(_repeated_dataList_codec));
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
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
