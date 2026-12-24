namespace Cfg.Cultivation
{
	public sealed class TbCultivationCycleStoryInitInfo : IMessage<TbCultivationCycleStoryInitInfo>, IMessage, IEquatable<TbCultivationCycleStoryInitInfo>, IDeepCloneable<TbCultivationCycleStoryInitInfo>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationCycleStoryInitInfo> _parser = new MessageParser<TbCultivationCycleStoryInitInfo>(() => new TbCultivationCycleStoryInitInfo());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationCycleStoryInitInfo> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CCultivationCycleStoryInitInfo>)(CCultivationCycleStoryInitInfo.Parser));

		private readonly RepeatedField<CCultivationCycleStoryInitInfo> dataList_ = new RepeatedField<CCultivationCycleStoryInitInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationCycleStoryInitInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[89];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbCultivationCycleStoryInitInfo.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationCycleStoryInitInfo> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationCycleStoryInitInfo()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationCycleStoryInitInfo(TbCultivationCycleStoryInitInfo other)
			: this()
		{
			dataList_ = ((RepeatedField<CCultivationCycleStoryInitInfo>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationCycleStoryInitInfo Clone()
		{
			return new TbCultivationCycleStoryInitInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbCultivationCycleStoryInitInfo)(this)).Equals((TbCultivationCycleStoryInitInfo)(other as TbCultivationCycleStoryInitInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationCycleStoryInitInfo other)
		{
			int num = ((other == null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				case 1:
					num = (((RepeatedField<CCultivationCycleStoryInitInfo>)(dataList_)).Equals((RepeatedField<CCultivationCycleStoryInitInfo>)(other.dataList_)) ? 3 : 5);
					break;
				case 4:
					num = ((other == this) ? 2 : 1);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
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
						goto IL_003a;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_003a:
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
					((RepeatedField<CCultivationCycleStoryInitInfo>)(dataList_)).WriteTo(ref output, (FieldCodec<CCultivationCycleStoryInitInfo>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<CCultivationCycleStoryInitInfo>)(dataList_)).CalculateSize((FieldCodec<CCultivationCycleStoryInitInfo>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_004d;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_004d:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCultivationCycleStoryInitInfo other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CCultivationCycleStoryInitInfo>)(dataList_)).Add((IEnumerable<CCultivationCycleStoryInitInfo>)(other.dataList_));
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
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 2 : 1);
						continue;
					case 1:
						((RepeatedField<CCultivationCycleStoryInitInfo>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CCultivationCycleStoryInitInfo>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
