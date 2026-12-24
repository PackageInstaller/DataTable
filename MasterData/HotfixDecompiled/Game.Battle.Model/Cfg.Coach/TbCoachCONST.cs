namespace Cfg.Coach
{
	public sealed class TbCoachCONST : IMessage<TbCoachCONST>, IMessage, IEquatable<TbCoachCONST>, IDeepCloneable<TbCoachCONST>, IBufferMessage
	{
		private static readonly MessageParser<TbCoachCONST> _parser = new MessageParser<TbCoachCONST>(() => new TbCoachCONST());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCoachCONST> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CCoachCONST>)(CCoachCONST.Parser));

		private readonly RepeatedField<CCoachCONST> dataList_ = new RepeatedField<CCoachCONST>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCoachCONST> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCoachReflection.Descriptor)).MessageTypes[0x7FE0CA88 ^ 2145438343];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbCoachCONST.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCoachCONST> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCoachCONST()
		{
		}

		[DebuggerNonUserCode]
		public TbCoachCONST(TbCoachCONST other)
			: this()
		{
			dataList_ = ((RepeatedField<CCoachCONST>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCoachCONST Clone()
		{
			return new TbCoachCONST(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbCoachCONST)(this)).Equals((TbCoachCONST)(other as TbCoachCONST));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCoachCONST other)
		{
			int num = ((other != null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((!((RepeatedField<CCoachCONST>)(dataList_)).Equals((RepeatedField<CCoachCONST>)(other.dataList_))) ? 0 : 1);
					break;
				case 3:
					num = ((other == this) ? 5 : 2);
					break;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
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
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0052;
					}
					break;
				}
				break;
				IL_0052:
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
					((RepeatedField<CCoachCONST>)(dataList_)).WriteTo(ref output, (FieldCodec<CCoachCONST>)(_repeated_dataList_codec));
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
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<CCoachCONST>)(dataList_)).CalculateSize((FieldCodec<CCoachCONST>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_006a;
					}
					break;
				}
				break;
				IL_006a:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCoachCONST other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CCoachCONST>)(dataList_)).Add((IEnumerable<CCoachCONST>)(other.dataList_));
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
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 3 : 1);
						continue;
					case 3:
						((RepeatedField<CCoachCONST>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CCoachCONST>)(_repeated_dataList_codec));
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
