namespace Cfg.IpCharacter
{
	public sealed class TbPersonalStoryReward : IMessage<TbPersonalStoryReward>, IMessage, IEquatable<TbPersonalStoryReward>, IDeepCloneable<TbPersonalStoryReward>, IBufferMessage
	{
		private static readonly MessageParser<TbPersonalStoryReward> _parser = new MessageParser<TbPersonalStoryReward>(() => new TbPersonalStoryReward());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CPersonalStoryReward> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<CPersonalStoryReward>)(CPersonalStoryReward.Parser));

		private readonly RepeatedField<CPersonalStoryReward> dataList_ = new RepeatedField<CPersonalStoryReward>();

		[DebuggerNonUserCode]
		public static MessageParser<TbPersonalStoryReward> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[42];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbPersonalStoryReward.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CPersonalStoryReward> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbPersonalStoryReward()
		{
		}

		[DebuggerNonUserCode]
		public TbPersonalStoryReward(TbPersonalStoryReward other)
			: this()
		{
			dataList_ = ((RepeatedField<CPersonalStoryReward>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbPersonalStoryReward Clone()
		{
			return new TbPersonalStoryReward(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbPersonalStoryReward)(this)).Equals((TbPersonalStoryReward)(other as TbPersonalStoryReward));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbPersonalStoryReward other)
		{
			int num = ((other != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(1) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((!((RepeatedField<CPersonalStoryReward>)(dataList_)).Equals((RepeatedField<CPersonalStoryReward>)(other.dataList_))) ? 4 : 1);
					break;
				case 3:
					num = ((other != this) ? 2 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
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
				((RepeatedField<CPersonalStoryReward>)(dataList_)).WriteTo(ref output, (FieldCodec<CPersonalStoryReward>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CPersonalStoryReward>)(dataList_)).CalculateSize((FieldCodec<CPersonalStoryReward>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbPersonalStoryReward other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CPersonalStoryReward>)(dataList_)).Add((IEnumerable<CPersonalStoryReward>)(other.dataList_));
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
					case 2:
						((RepeatedField<CPersonalStoryReward>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CPersonalStoryReward>)(_repeated_dataList_codec));
						break;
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
					}
					break;
				}
			}
		}
	}
}
