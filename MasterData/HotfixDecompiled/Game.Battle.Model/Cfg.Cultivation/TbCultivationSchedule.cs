namespace Cfg.Cultivation
{
	public sealed class TbCultivationSchedule : IMessage<TbCultivationSchedule>, IMessage, IEquatable<TbCultivationSchedule>, IDeepCloneable<TbCultivationSchedule>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationSchedule> _parser = new MessageParser<TbCultivationSchedule>(() => new TbCultivationSchedule());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationSchedule> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Cultivation.CCultivationSchedule>)(Cfg.Cultivation.CCultivationSchedule.Parser));

		private readonly RepeatedField<CCultivationSchedule> dataList_ = new RepeatedField<CCultivationSchedule>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationSchedule> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[101];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.TbCultivationSchedule.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationSchedule> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationSchedule()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationSchedule(TbCultivationSchedule other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Cultivation.CCultivationSchedule>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationSchedule Clone()
		{
			return new TbCultivationSchedule(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.TbCultivationSchedule)(this)).Equals((Cfg.Cultivation.TbCultivationSchedule)(other as TbCultivationSchedule));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationSchedule other)
		{
			int num = ((other != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!((RepeatedField<Cfg.Cultivation.CCultivationSchedule>)(dataList_)).Equals((RepeatedField<Cfg.Cultivation.CCultivationSchedule>)(other.dataList_))) ? 2 : 4);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((other == this) ? 5 : 1);
					break;
				case 5:
					return (byte)(1) != 0;
				case 4:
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
					((RepeatedField<Cfg.Cultivation.CCultivationSchedule>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.CCultivationSchedule>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Cultivation.CCultivationSchedule>)(dataList_)).CalculateSize((FieldCodec<Cfg.Cultivation.CCultivationSchedule>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_007c;
					}
					break;
				}
				break;
				IL_007c:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCultivationSchedule other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Cultivation.CCultivationSchedule>)(dataList_)).Add((IEnumerable<Cfg.Cultivation.CCultivationSchedule>)(other.dataList_));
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
						num = 2;
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((RepeatedField<Cfg.Cultivation.CCultivationSchedule>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.CCultivationSchedule>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
