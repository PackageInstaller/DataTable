namespace Cfg.Cultivation
{
	public sealed class TBDanceSotry : IMessage<TBDanceSotry>, IMessage, IEquatable<TBDanceSotry>, IDeepCloneable<TBDanceSotry>, IBufferMessage
	{
		private static readonly MessageParser<TBDanceSotry> _parser = new MessageParser<TBDanceSotry>(() => new TBDanceSotry());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CDanceSotry> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Cultivation.CDanceSotry>)(Cfg.Cultivation.CDanceSotry.Parser));

		private readonly RepeatedField<CDanceSotry> dataList_ = new RepeatedField<CDanceSotry>();

		[DebuggerNonUserCode]
		public static MessageParser<TBDanceSotry> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[111];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.TBDanceSotry.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CDanceSotry> DataList => dataList_;

		[DebuggerNonUserCode]
		public TBDanceSotry()
		{
		}

		[DebuggerNonUserCode]
		public TBDanceSotry(TBDanceSotry other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Cultivation.CDanceSotry>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TBDanceSotry Clone()
		{
			return new TBDanceSotry(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.TBDanceSotry)(this)).Equals((Cfg.Cultivation.TBDanceSotry)(other as TBDanceSotry));
		}

		[DebuggerNonUserCode]
		public bool Equals(TBDanceSotry other)
		{
			int num = ((other != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 1:
					num = ((other != this) ? 3 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = (((RepeatedField<Cfg.Cultivation.CDanceSotry>)(dataList_)).Equals((RepeatedField<Cfg.Cultivation.CDanceSotry>)(other.dataList_)) ? 4 : 0);
					break;
				case 4:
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_0037;
					}
					break;
				}
				break;
				IL_0037:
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
				((RepeatedField<Cfg.Cultivation.CDanceSotry>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.CDanceSotry>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.Cultivation.CDanceSotry>)(dataList_)).CalculateSize((FieldCodec<Cfg.Cultivation.CDanceSotry>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TBDanceSotry other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Cultivation.CDanceSotry>)(dataList_)).Add((IEnumerable<Cfg.Cultivation.CDanceSotry>)(other.dataList_));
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
					case 2:
						((RepeatedField<Cfg.Cultivation.CDanceSotry>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.CDanceSotry>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 == (uint)(10)) ? 2 : 3);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
