namespace Cfg.Cultivation
{
	public sealed class TbCultivationPressureGrade : IMessage<TbCultivationPressureGrade>, IMessage, IEquatable<TbCultivationPressureGrade>, IDeepCloneable<TbCultivationPressureGrade>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationPressureGrade> _parser = new MessageParser<TbCultivationPressureGrade>(() => new TbCultivationPressureGrade());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationPressureGrade> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Cultivation.CCultivationPressureGrade>)(Cfg.Cultivation.CCultivationPressureGrade.Parser));

		private readonly RepeatedField<CCultivationPressureGrade> dataList_ = new RepeatedField<CCultivationPressureGrade>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationPressureGrade> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[537900291 ^ 0x200FB563];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.TbCultivationPressureGrade.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationPressureGrade> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationPressureGrade()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationPressureGrade(TbCultivationPressureGrade other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Cultivation.CCultivationPressureGrade>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationPressureGrade Clone()
		{
			return new TbCultivationPressureGrade(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.TbCultivationPressureGrade)(this)).Equals((Cfg.Cultivation.TbCultivationPressureGrade)(other as TbCultivationPressureGrade));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationPressureGrade other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other == this) ? 0 : 3);
					break;
				case 3:
					num = (((RepeatedField<Cfg.Cultivation.CCultivationPressureGrade>)(dataList_)).Equals((RepeatedField<Cfg.Cultivation.CCultivationPressureGrade>)(other.dataList_)) ? 4 : 2);
					break;
				case 0:
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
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
				((RepeatedField<Cfg.Cultivation.CCultivationPressureGrade>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.CCultivationPressureGrade>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<Cfg.Cultivation.CCultivationPressureGrade>)(dataList_)).CalculateSize((FieldCodec<Cfg.Cultivation.CCultivationPressureGrade>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbCultivationPressureGrade other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Cultivation.CCultivationPressureGrade>)(dataList_)).Add((IEnumerable<Cfg.Cultivation.CCultivationPressureGrade>)(other.dataList_));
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
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						num = ((num2 == (uint)(10)) ? 2 : 3);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((RepeatedField<Cfg.Cultivation.CCultivationPressureGrade>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.CCultivationPressureGrade>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
