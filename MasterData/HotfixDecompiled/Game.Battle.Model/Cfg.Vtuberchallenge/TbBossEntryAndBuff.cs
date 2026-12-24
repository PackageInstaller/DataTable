namespace Cfg.Vtuberchallenge
{
	public sealed class TbBossEntryAndBuff : IMessage<TbBossEntryAndBuff>, IMessage, IEquatable<TbBossEntryAndBuff>, IDeepCloneable<TbBossEntryAndBuff>, IBufferMessage
	{
		private static readonly MessageParser<TbBossEntryAndBuff> _parser = new MessageParser<TbBossEntryAndBuff>(() => new TbBossEntryAndBuff());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CBossEntryAndBuff> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<CBossEntryAndBuff>)(CBossEntryAndBuff.Parser));

		private readonly RepeatedField<CBossEntryAndBuff> dataList_ = new RepeatedField<CBossEntryAndBuff>();

		[DebuggerNonUserCode]
		public static MessageParser<TbBossEntryAndBuff> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgVtuberchallengeReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbBossEntryAndBuff.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CBossEntryAndBuff> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbBossEntryAndBuff()
		{
		}

		[DebuggerNonUserCode]
		public TbBossEntryAndBuff(TbBossEntryAndBuff other)
			: this()
		{
			dataList_ = ((RepeatedField<CBossEntryAndBuff>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbBossEntryAndBuff Clone()
		{
			return new TbBossEntryAndBuff(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbBossEntryAndBuff)(this)).Equals((TbBossEntryAndBuff)(other as TbBossEntryAndBuff));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbBossEntryAndBuff other)
		{
			int num = ((other == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((other == this) ? 5 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					num = (((RepeatedField<CBossEntryAndBuff>)(dataList_)).Equals((RepeatedField<CBossEntryAndBuff>)(other.dataList_)) ? 1 : 3);
					break;
				case 3:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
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
				((RepeatedField<CBossEntryAndBuff>)(dataList_)).WriteTo(ref output, (FieldCodec<CBossEntryAndBuff>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CBossEntryAndBuff>)(dataList_)).CalculateSize((FieldCodec<CBossEntryAndBuff>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbBossEntryAndBuff other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CBossEntryAndBuff>)(dataList_)).Add((IEnumerable<CBossEntryAndBuff>)(other.dataList_));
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
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 3);
						continue;
					case 1:
						((RepeatedField<CBossEntryAndBuff>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CBossEntryAndBuff>)(_repeated_dataList_codec));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
