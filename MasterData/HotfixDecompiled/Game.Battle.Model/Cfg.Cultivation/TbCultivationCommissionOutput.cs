namespace Cfg.Cultivation
{
	public sealed class TbCultivationCommissionOutput : IMessage<TbCultivationCommissionOutput>, IMessage, IEquatable<TbCultivationCommissionOutput>, IDeepCloneable<TbCultivationCommissionOutput>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationCommissionOutput> _parser = new MessageParser<TbCultivationCommissionOutput>(() => new TbCultivationCommissionOutput());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationCommissionOutput> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Cultivation.CCultivationCommissionOutput>)(Cfg.Cultivation.CCultivationCommissionOutput.Parser));

		private readonly RepeatedField<CCultivationCommissionOutput> dataList_ = new RepeatedField<CCultivationCommissionOutput>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationCommissionOutput> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[86];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.TbCultivationCommissionOutput.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationCommissionOutput> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationCommissionOutput()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationCommissionOutput(TbCultivationCommissionOutput other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Cultivation.CCultivationCommissionOutput>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationCommissionOutput Clone()
		{
			return new TbCultivationCommissionOutput(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.TbCultivationCommissionOutput)(this)).Equals((Cfg.Cultivation.TbCultivationCommissionOutput)(other as TbCultivationCommissionOutput));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationCommissionOutput other)
		{
			int num = ((other != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((other == this) ? 3 : 1);
					break;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					num = (((RepeatedField<Cfg.Cultivation.CCultivationCommissionOutput>)(dataList_)).Equals((RepeatedField<Cfg.Cultivation.CCultivationCommissionOutput>)(other.dataList_)) ? 5 : 4);
					break;
				case 3:
					return (byte)(1) != 0;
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
				default:
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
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
				default:
					((RepeatedField<Cfg.Cultivation.CCultivationCommissionOutput>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.CCultivationCommissionOutput>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						break;
					}
					return;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 1;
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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<Cfg.Cultivation.CCultivationCommissionOutput>)(dataList_)).CalculateSize((FieldCodec<Cfg.Cultivation.CCultivationCommissionOutput>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_001e:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCultivationCommissionOutput other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Cultivation.CCultivationCommissionOutput>)(dataList_)).Add((IEnumerable<Cfg.Cultivation.CCultivationCommissionOutput>)(other.dataList_));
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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 2:
						((RepeatedField<Cfg.Cultivation.CCultivationCommissionOutput>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.CCultivationCommissionOutput>)(_repeated_dataList_codec));
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 0 : 2);
						continue;
					case 3:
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
