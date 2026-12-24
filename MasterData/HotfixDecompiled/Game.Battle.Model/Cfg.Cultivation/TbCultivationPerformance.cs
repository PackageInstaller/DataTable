namespace Cfg.Cultivation
{
	public sealed class TbCultivationPerformance : IMessage<TbCultivationPerformance>, IMessage, IEquatable<TbCultivationPerformance>, IDeepCloneable<TbCultivationPerformance>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationPerformance> _parser = new MessageParser<TbCultivationPerformance>(() => new TbCultivationPerformance());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationPerformance> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CCultivationPerformance>)(CCultivationPerformance.Parser));

		private readonly RepeatedField<CCultivationPerformance> dataList_ = new RepeatedField<CCultivationPerformance>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationPerformance> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[94];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbCultivationPerformance.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationPerformance> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationPerformance()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationPerformance(TbCultivationPerformance other)
			: this()
		{
			dataList_ = ((RepeatedField<CCultivationPerformance>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationPerformance Clone()
		{
			return new TbCultivationPerformance(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbCultivationPerformance)(this)).Equals((TbCultivationPerformance)(other as TbCultivationPerformance));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationPerformance other)
		{
			int num = ((other == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other != this) ? 1 : 5);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = (((RepeatedField<CCultivationPerformance>)(dataList_)).Equals((RepeatedField<CCultivationPerformance>)(other.dataList_)) ? 0 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_002e;
					}
					break;
				}
				break;
				IL_002e:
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
				((RepeatedField<CCultivationPerformance>)(dataList_)).WriteTo(ref output, (FieldCodec<CCultivationPerformance>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CCultivationPerformance>)(dataList_)).CalculateSize((FieldCodec<CCultivationPerformance>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbCultivationPerformance other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CCultivationPerformance>)(dataList_)).Add((IEnumerable<CCultivationPerformance>)(other.dataList_));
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
						num = 1;
						continue;
					case 0:
						((RepeatedField<CCultivationPerformance>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CCultivationPerformance>)(_repeated_dataList_codec));
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)(10)) ? 0 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
