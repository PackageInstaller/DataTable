namespace Cfg.Glorymemory
{
	public sealed class TbBattleStatusProbability : IMessage<TbBattleStatusProbability>, IMessage, IEquatable<TbBattleStatusProbability>, IDeepCloneable<TbBattleStatusProbability>, IBufferMessage
	{
		private static readonly MessageParser<TbBattleStatusProbability> _parser = new MessageParser<TbBattleStatusProbability>(() => new TbBattleStatusProbability());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CBattleStatusProbability> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CBattleStatusProbability>)(CBattleStatusProbability.Parser));

		private readonly RepeatedField<CBattleStatusProbability> dataList_ = new RepeatedField<CBattleStatusProbability>();

		[DebuggerNonUserCode]
		public static MessageParser<TbBattleStatusProbability> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgGlorymemoryReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbBattleStatusProbability.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CBattleStatusProbability> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbBattleStatusProbability()
		{
		}

		[DebuggerNonUserCode]
		public TbBattleStatusProbability(TbBattleStatusProbability other)
			: this()
		{
			dataList_ = ((RepeatedField<CBattleStatusProbability>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbBattleStatusProbability Clone()
		{
			return new TbBattleStatusProbability(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbBattleStatusProbability)(this)).Equals((TbBattleStatusProbability)(other as TbBattleStatusProbability));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbBattleStatusProbability other)
		{
			int num = ((other != null) ? 4 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((!((RepeatedField<CBattleStatusProbability>)(dataList_)).Equals((RepeatedField<CBattleStatusProbability>)(other.dataList_))) ? 0 : 5);
					break;
				case 4:
					num = ((other == this) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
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
					((RepeatedField<CBattleStatusProbability>)(dataList_)).WriteTo(ref output, (FieldCodec<CBattleStatusProbability>)(_repeated_dataList_codec));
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
					num2 = 0;
					num2 += ((RepeatedField<CBattleStatusProbability>)(dataList_)).CalculateSize((FieldCodec<CBattleStatusProbability>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0061;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0061:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbBattleStatusProbability other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CBattleStatusProbability>)(dataList_)).Add((IEnumerable<CBattleStatusProbability>)(other.dataList_));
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
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 3:
						((RepeatedField<CBattleStatusProbability>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CBattleStatusProbability>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 2 : 3);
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
