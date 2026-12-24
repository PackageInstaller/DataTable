namespace Cfg.Style
{
	public sealed class TBCharacterLogicLevel : IMessage<TBCharacterLogicLevel>, IMessage, IEquatable<TBCharacterLogicLevel>, IDeepCloneable<TBCharacterLogicLevel>, IBufferMessage
	{
		private static readonly MessageParser<TBCharacterLogicLevel> _parser = new MessageParser<TBCharacterLogicLevel>(() => new TBCharacterLogicLevel());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCharacterLogicLevel> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<CCharacterLogicLevel>)(CCharacterLogicLevel.Parser));

		private readonly RepeatedField<CCharacterLogicLevel> dataList_ = new RepeatedField<CCharacterLogicLevel>();

		[DebuggerNonUserCode]
		public static MessageParser<TBCharacterLogicLevel> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStyleReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TBCharacterLogicLevel.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCharacterLogicLevel> DataList => dataList_;

		[DebuggerNonUserCode]
		public TBCharacterLogicLevel()
		{
		}

		[DebuggerNonUserCode]
		public TBCharacterLogicLevel(TBCharacterLogicLevel other)
			: this()
		{
			dataList_ = ((RepeatedField<CCharacterLogicLevel>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TBCharacterLogicLevel Clone()
		{
			return new TBCharacterLogicLevel(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TBCharacterLogicLevel)(this)).Equals((TBCharacterLogicLevel)(other as TBCharacterLogicLevel));
		}

		[DebuggerNonUserCode]
		public bool Equals(TBCharacterLogicLevel other)
		{
			int num = ((other == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = (((RepeatedField<CCharacterLogicLevel>)(dataList_)).Equals((RepeatedField<CCharacterLogicLevel>)(other.dataList_)) ? 1 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 4 : 5);
					break;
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0016:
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
					((RepeatedField<CCharacterLogicLevel>)(dataList_)).WriteTo(ref output, (FieldCodec<CCharacterLogicLevel>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CCharacterLogicLevel>)(dataList_)).CalculateSize((FieldCodec<CCharacterLogicLevel>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_001e:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TBCharacterLogicLevel other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CCharacterLogicLevel>)(dataList_)).Add((IEnumerable<CCharacterLogicLevel>)(other.dataList_));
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
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 0);
						continue;
					case 1:
						((RepeatedField<CCharacterLogicLevel>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CCharacterLogicLevel>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
