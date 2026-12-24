namespace Cfg.Cultivation
{
	public sealed class TbCultivationScheduleStage : IMessage<TbCultivationScheduleStage>, IMessage, IEquatable<TbCultivationScheduleStage>, IDeepCloneable<TbCultivationScheduleStage>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationScheduleStage> _parser = new MessageParser<TbCultivationScheduleStage>(() => new TbCultivationScheduleStage());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationScheduleStage> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<CCultivationScheduleStage>)(CCultivationScheduleStage.Parser));

		private readonly RepeatedField<CCultivationScheduleStage> dataList_ = new RepeatedField<CCultivationScheduleStage>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationScheduleStage> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[103];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbCultivationScheduleStage.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationScheduleStage> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationScheduleStage()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationScheduleStage(TbCultivationScheduleStage other)
			: this()
		{
			dataList_ = ((RepeatedField<CCultivationScheduleStage>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationScheduleStage Clone()
		{
			return new TbCultivationScheduleStage(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbCultivationScheduleStage)(this)).Equals((TbCultivationScheduleStage)(other as TbCultivationScheduleStage));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationScheduleStage other)
		{
			int num = ((other != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = (((RepeatedField<CCultivationScheduleStage>)(dataList_)).Equals((RepeatedField<CCultivationScheduleStage>)(other.dataList_)) ? 1 : 4);
					break;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((other != this) ? 2 : 5);
					break;
				case 4:
					return (byte)(0) != 0;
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
				default:
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0052;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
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
					((RepeatedField<CCultivationScheduleStage>)(dataList_)).WriteTo(ref output, (FieldCodec<CCultivationScheduleStage>)(_repeated_dataList_codec));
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
					num2 = 0;
					num2 += ((RepeatedField<CCultivationScheduleStage>)(dataList_)).CalculateSize((FieldCodec<CCultivationScheduleStage>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbCultivationScheduleStage other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CCultivationScheduleStage>)(dataList_)).Add((IEnumerable<CCultivationScheduleStage>)(other.dataList_));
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
						((RepeatedField<CCultivationScheduleStage>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CCultivationScheduleStage>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 2 : 3);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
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
