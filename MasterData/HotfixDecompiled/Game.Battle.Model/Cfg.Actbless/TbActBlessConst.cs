namespace Cfg.Actbless
{
	public sealed class TbActBlessConst : IMessage<TbActBlessConst>, IMessage, IEquatable<TbActBlessConst>, IDeepCloneable<TbActBlessConst>, IBufferMessage
	{
		private static readonly MessageParser<TbActBlessConst> _parser = new MessageParser<TbActBlessConst>(() => new TbActBlessConst());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CActBlessConst> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CActBlessConst>)(CActBlessConst.Parser));

		private readonly RepeatedField<CActBlessConst> dataList_ = new RepeatedField<CActBlessConst>();

		[DebuggerNonUserCode]
		public static MessageParser<TbActBlessConst> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgActblessReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbActBlessConst.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CActBlessConst> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbActBlessConst()
		{
		}

		[DebuggerNonUserCode]
		public TbActBlessConst(TbActBlessConst other)
			: this()
		{
			dataList_ = ((RepeatedField<CActBlessConst>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbActBlessConst Clone()
		{
			return new TbActBlessConst(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbActBlessConst)(this)).Equals((TbActBlessConst)(other as TbActBlessConst));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbActBlessConst other)
		{
			int num = ((other != null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					num = ((other != this) ? 1 : 2);
					break;
				case 1:
					num = (((RepeatedField<CActBlessConst>)(dataList_)).Equals((RepeatedField<CActBlessConst>)(other.dataList_)) ? 0 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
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
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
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
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<CActBlessConst>)(dataList_)).WriteTo(ref output, (FieldCodec<CActBlessConst>)(_repeated_dataList_codec));
				if (_unknownFields != null)
				{
					num = 0;
					continue;
				}
				return;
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
					num2 += ((RepeatedField<CActBlessConst>)(dataList_)).CalculateSize((FieldCodec<CActBlessConst>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0044;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_0044:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbActBlessConst other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CActBlessConst>)(dataList_)).Add((IEnumerable<CActBlessConst>)(other.dataList_));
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
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 2 : 1);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((RepeatedField<CActBlessConst>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CActBlessConst>)(_repeated_dataList_codec));
						break;
					case 0:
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
