namespace Cfg.Cultivation
{
	public sealed class TbCultivationTraining : IMessage<TbCultivationTraining>, IMessage, IEquatable<TbCultivationTraining>, IDeepCloneable<TbCultivationTraining>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationTraining> _parser = new MessageParser<TbCultivationTraining>(() => new TbCultivationTraining());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationTraining> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CCultivationTraining>)(CCultivationTraining.Parser));

		private readonly RepeatedField<CCultivationTraining> dataList_ = new RepeatedField<CCultivationTraining>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationTraining> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[110];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbCultivationTraining.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationTraining> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationTraining()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationTraining(TbCultivationTraining other)
			: this()
		{
			dataList_ = ((RepeatedField<CCultivationTraining>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationTraining Clone()
		{
			return new TbCultivationTraining(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbCultivationTraining)(this)).Equals((TbCultivationTraining)(other as TbCultivationTraining));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationTraining other)
		{
			int num = ((other != null) ? 4 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 1:
					num = ((!((RepeatedField<CCultivationTraining>)(dataList_)).Equals((RepeatedField<CCultivationTraining>)(other.dataList_))) ? 0 : 5);
					break;
				case 4:
					num = ((other == this) ? 2 : 1);
					break;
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
				((RepeatedField<CCultivationTraining>)(dataList_)).WriteTo(ref output, (FieldCodec<CCultivationTraining>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<CCultivationTraining>)(dataList_)).CalculateSize((FieldCodec<CCultivationTraining>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbCultivationTraining other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CCultivationTraining>)(dataList_)).Add((IEnumerable<CCultivationTraining>)(other.dataList_));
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
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((RepeatedField<CCultivationTraining>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CCultivationTraining>)(_repeated_dataList_codec));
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
