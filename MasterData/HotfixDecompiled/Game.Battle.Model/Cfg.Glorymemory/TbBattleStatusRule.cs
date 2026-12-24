namespace Cfg.Glorymemory
{
	public sealed class TbBattleStatusRule : IMessage<TbBattleStatusRule>, IMessage, IEquatable<TbBattleStatusRule>, IDeepCloneable<TbBattleStatusRule>, IBufferMessage
	{
		private static readonly MessageParser<TbBattleStatusRule> _parser = new MessageParser<TbBattleStatusRule>(() => new TbBattleStatusRule());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CBattleStatusRule> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CBattleStatusRule>)(CBattleStatusRule.Parser));

		private readonly RepeatedField<CBattleStatusRule> dataList_ = new RepeatedField<CBattleStatusRule>();

		[DebuggerNonUserCode]
		public static MessageParser<TbBattleStatusRule> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgGlorymemoryReflection.Descriptor)).MessageTypes[10];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbBattleStatusRule.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CBattleStatusRule> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbBattleStatusRule()
		{
		}

		[DebuggerNonUserCode]
		public TbBattleStatusRule(TbBattleStatusRule other)
			: this()
		{
			dataList_ = ((RepeatedField<CBattleStatusRule>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbBattleStatusRule Clone()
		{
			return new TbBattleStatusRule(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbBattleStatusRule)(this)).Equals((TbBattleStatusRule)(other as TbBattleStatusRule));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbBattleStatusRule other)
		{
			int num = ((other != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 4:
					return (byte)(0) != 0;
				case 5:
					num = ((!((RepeatedField<CBattleStatusRule>)(dataList_)).Equals((RepeatedField<CBattleStatusRule>)(other.dataList_))) ? 4 : 2);
					break;
				case 0:
					num = ((other != this) ? 5 : 1);
					break;
				case 2:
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
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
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
					((RepeatedField<CBattleStatusRule>)(dataList_)).WriteTo(ref output, (FieldCodec<CBattleStatusRule>)(_repeated_dataList_codec));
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
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<CBattleStatusRule>)(dataList_)).CalculateSize((FieldCodec<CBattleStatusRule>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_0055;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_0055:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbBattleStatusRule other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CBattleStatusRule>)(dataList_)).Add((IEnumerable<CBattleStatusRule>)(other.dataList_));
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
					case 0:
						((RepeatedField<CBattleStatusRule>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CBattleStatusRule>)(_repeated_dataList_codec));
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 0 : 2);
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
