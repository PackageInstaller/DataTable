namespace Cfg.Cultivation
{
	public sealed class TbCultivationStatusTriggerInfo : IMessage<TbCultivationStatusTriggerInfo>, IMessage, IEquatable<TbCultivationStatusTriggerInfo>, IDeepCloneable<TbCultivationStatusTriggerInfo>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationStatusTriggerInfo> _parser = new MessageParser<TbCultivationStatusTriggerInfo>(() => new TbCultivationStatusTriggerInfo());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationStatusTriggerInfo> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<CCultivationStatusTriggerInfo>)(CCultivationStatusTriggerInfo.Parser));

		private readonly RepeatedField<CCultivationStatusTriggerInfo> dataList_ = new RepeatedField<CCultivationStatusTriggerInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationStatusTriggerInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[108];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbCultivationStatusTriggerInfo.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationStatusTriggerInfo> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationStatusTriggerInfo()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationStatusTriggerInfo(TbCultivationStatusTriggerInfo other)
			: this()
		{
			dataList_ = ((RepeatedField<CCultivationStatusTriggerInfo>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationStatusTriggerInfo Clone()
		{
			return new TbCultivationStatusTriggerInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbCultivationStatusTriggerInfo)(this)).Equals((TbCultivationStatusTriggerInfo)(other as TbCultivationStatusTriggerInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationStatusTriggerInfo other)
		{
			int num = ((other == null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = (((RepeatedField<CCultivationStatusTriggerInfo>)(dataList_)).Equals((RepeatedField<CCultivationStatusTriggerInfo>)(other.dataList_)) ? 0 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				case 2:
					num = ((other == this) ? 1 : 4);
					break;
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
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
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
				((RepeatedField<CCultivationStatusTriggerInfo>)(dataList_)).WriteTo(ref output, (FieldCodec<CCultivationStatusTriggerInfo>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<CCultivationStatusTriggerInfo>)(dataList_)).CalculateSize((FieldCodec<CCultivationStatusTriggerInfo>)(_repeated_dataList_codec))));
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
		public void MergeFrom(TbCultivationStatusTriggerInfo other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CCultivationStatusTriggerInfo>)(dataList_)).Add((IEnumerable<CCultivationStatusTriggerInfo>)(other.dataList_));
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
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 3 : 0);
						continue;
					case 0:
						((RepeatedField<CCultivationStatusTriggerInfo>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CCultivationStatusTriggerInfo>)(_repeated_dataList_codec));
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
