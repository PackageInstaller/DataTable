namespace Cfg.Cultivation
{
	public sealed class TbCultivationCompetition : IMessage<TbCultivationCompetition>, IMessage, IEquatable<TbCultivationCompetition>, IDeepCloneable<TbCultivationCompetition>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationCompetition> _parser = new MessageParser<TbCultivationCompetition>(() => new TbCultivationCompetition());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationCompetition> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CCultivationCompetition>)(CCultivationCompetition.Parser));

		private readonly RepeatedField<CCultivationCompetition> dataList_ = new RepeatedField<CCultivationCompetition>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationCompetition> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[87];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbCultivationCompetition.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationCompetition> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationCompetition()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationCompetition(TbCultivationCompetition other)
			: this()
		{
			dataList_ = ((RepeatedField<CCultivationCompetition>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationCompetition Clone()
		{
			return new TbCultivationCompetition(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbCultivationCompetition)(this)).Equals((TbCultivationCompetition)(other as TbCultivationCompetition));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationCompetition other)
		{
			int num = ((other == null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((other == this) ? 5 : 3);
					break;
				case 5:
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				case 3:
					num = ((!((RepeatedField<CCultivationCompetition>)(dataList_)).Equals((RepeatedField<CCultivationCompetition>)(other.dataList_))) ? 1 : 2);
					break;
				case 2:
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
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
					((RepeatedField<CCultivationCompetition>)(dataList_)).WriteTo(ref output, (FieldCodec<CCultivationCompetition>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CCultivationCompetition>)(dataList_)).CalculateSize((FieldCodec<CCultivationCompetition>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0061;
					}
					break;
				}
				break;
				IL_0061:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCultivationCompetition other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CCultivationCompetition>)(dataList_)).Add((IEnumerable<CCultivationCompetition>)(other.dataList_));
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
					case 3:
						((RepeatedField<CCultivationCompetition>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CCultivationCompetition>)(_repeated_dataList_codec));
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num = ((num2 == (uint)(10)) ? 3 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
