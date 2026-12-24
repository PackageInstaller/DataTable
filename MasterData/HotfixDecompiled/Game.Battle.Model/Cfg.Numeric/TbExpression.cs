namespace Cfg.Numeric
{
	public sealed class TbExpression : IMessage<TbExpression>, IMessage, IEquatable<TbExpression>, IDeepCloneable<TbExpression>, IBufferMessage
	{
		private static readonly MessageParser<TbExpression> _parser = new MessageParser<TbExpression>(() => new TbExpression());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CExpression> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Numeric.CExpression>)(Cfg.Numeric.CExpression.Parser));

		private readonly RepeatedField<CExpression> dataList_ = new RepeatedField<CExpression>();

		[DebuggerNonUserCode]
		public static MessageParser<TbExpression> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgNumericReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Numeric.TbExpression.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CExpression> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbExpression()
		{
		}

		[DebuggerNonUserCode]
		public TbExpression(TbExpression other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Numeric.CExpression>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbExpression Clone()
		{
			return new TbExpression(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Numeric.TbExpression)(this)).Equals((Cfg.Numeric.TbExpression)(other as TbExpression));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbExpression other)
		{
			int num = ((other == null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				case 2:
					num = (((RepeatedField<Cfg.Numeric.CExpression>)(dataList_)).Equals((RepeatedField<Cfg.Numeric.CExpression>)(other.dataList_)) ? 5 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 2 : 3);
					break;
				case 5:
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_0064;
					}
					break;
				}
				break;
				IL_0064:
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
					((RepeatedField<Cfg.Numeric.CExpression>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Numeric.CExpression>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.Numeric.CExpression>)(dataList_)).CalculateSize((FieldCodec<Cfg.Numeric.CExpression>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0061;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0061:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbExpression other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Numeric.CExpression>)(dataList_)).Add((IEnumerable<Cfg.Numeric.CExpression>)(other.dataList_));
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
						((RepeatedField<Cfg.Numeric.CExpression>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Numeric.CExpression>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 == (uint)(10)) ? 3 : 2);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
