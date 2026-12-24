namespace Vcm.Protocol
{
	public sealed class FightPatchConfigInfoMsg : IMessage<FightPatchConfigInfoMsg>, IMessage, IEquatable<FightPatchConfigInfoMsg>, IDeepCloneable<FightPatchConfigInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<FightPatchConfigInfoMsg> _parser = new MessageParser<FightPatchConfigInfoMsg>(() => new FightPatchConfigInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int ItemsFieldNumber = 1;

		private static readonly FieldCodec<FightPatchConfigInfoItem> _repeated_items_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<FightPatchConfigInfoItem>)(FightPatchConfigInfoItem.Parser));

		private readonly RepeatedField<FightPatchConfigInfoItem> items_ = new RepeatedField<FightPatchConfigInfoItem>();

		[DebuggerNonUserCode]
		public static MessageParser<FightPatchConfigInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[150];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => FightPatchConfigInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<FightPatchConfigInfoItem> Items => items_;

		[DebuggerNonUserCode]
		public FightPatchConfigInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public FightPatchConfigInfoMsg(FightPatchConfigInfoMsg other)
			: this()
		{
			items_ = ((RepeatedField<FightPatchConfigInfoItem>)(other.items_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public FightPatchConfigInfoMsg Clone()
		{
			return new FightPatchConfigInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((FightPatchConfigInfoMsg)(this)).Equals((FightPatchConfigInfoMsg)(other as FightPatchConfigInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(FightPatchConfigInfoMsg other)
		{
			int num = ((other != null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((other == this) ? 4 : 1);
					break;
				case 1:
					num = ((!((RepeatedField<FightPatchConfigInfoItem>)(items_)).Equals((RepeatedField<FightPatchConfigInfoItem>)(other.items_))) ? 3 : 0);
					break;
				case 4:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 0:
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
					num2 ^= items_.GetHashCode();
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
				((RepeatedField<FightPatchConfigInfoItem>)(items_)).WriteTo(ref output, (FieldCodec<FightPatchConfigInfoItem>)(_repeated_items_codec));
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
				default:
					num2 = 0;
					num2 += ((RepeatedField<FightPatchConfigInfoItem>)(items_)).CalculateSize((FieldCodec<FightPatchConfigInfoItem>)(_repeated_items_codec));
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
		public void MergeFrom(FightPatchConfigInfoMsg other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<FightPatchConfigInfoItem>)(items_)).Add((IEnumerable<FightPatchConfigInfoItem>)(other.items_));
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
						((RepeatedField<FightPatchConfigInfoItem>)(items_)).AddEntriesFrom(ref input, (FieldCodec<FightPatchConfigInfoItem>)(_repeated_items_codec));
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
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
