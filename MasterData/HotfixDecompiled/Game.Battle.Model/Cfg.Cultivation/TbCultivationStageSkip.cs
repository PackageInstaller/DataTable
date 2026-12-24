namespace Cfg.Cultivation
{
	public sealed class TbCultivationStageSkip : IMessage<TbCultivationStageSkip>, IMessage, IEquatable<TbCultivationStageSkip>, IDeepCloneable<TbCultivationStageSkip>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationStageSkip> _parser = new MessageParser<TbCultivationStageSkip>(() => new TbCultivationStageSkip());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationStageSkip> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CCultivationStageSkip>)(CCultivationStageSkip.Parser));

		private readonly RepeatedField<CCultivationStageSkip> dataList_ = new RepeatedField<CCultivationStageSkip>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationStageSkip> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[106];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbCultivationStageSkip.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationStageSkip> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationStageSkip()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationStageSkip(TbCultivationStageSkip other)
			: this()
		{
			dataList_ = ((RepeatedField<CCultivationStageSkip>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationStageSkip Clone()
		{
			return new TbCultivationStageSkip(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbCultivationStageSkip)(this)).Equals((TbCultivationStageSkip)(other as TbCultivationStageSkip));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationStageSkip other)
		{
			int num = ((other == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 4 : 5);
					break;
				case 5:
					num = (((RepeatedField<CCultivationStageSkip>)(dataList_)).Equals((RepeatedField<CCultivationStageSkip>)(other.dataList_)) ? 1 : 3);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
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
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<CCultivationStageSkip>)(dataList_)).WriteTo(ref output, (FieldCodec<CCultivationStageSkip>)(_repeated_dataList_codec));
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
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<CCultivationStageSkip>)(dataList_)).CalculateSize((FieldCodec<CCultivationStageSkip>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbCultivationStageSkip other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CCultivationStageSkip>)(dataList_)).Add((IEnumerable<CCultivationStageSkip>)(other.dataList_));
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
						((RepeatedField<CCultivationStageSkip>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CCultivationStageSkip>)(_repeated_dataList_codec));
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 3 : 2);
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
