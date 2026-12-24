namespace Vcm.Protocol
{
	public sealed class ZoneCultivateNotifyCharacterInfoMsg : IMessage<ZoneCultivateNotifyCharacterInfoMsg>, IMessage, IEquatable<ZoneCultivateNotifyCharacterInfoMsg>, IDeepCloneable<ZoneCultivateNotifyCharacterInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateNotifyCharacterInfoMsg> _parser = new MessageParser<ZoneCultivateNotifyCharacterInfoMsg>(() => new ZoneCultivateNotifyCharacterInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int CharacterListFieldNumber = 1;

		private static readonly FieldCodec<ZoneCultivateNotifyCharacterInfoDetailInfo> _repeated_characterList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<ZoneCultivateNotifyCharacterInfoDetailInfo>)(ZoneCultivateNotifyCharacterInfoDetailInfo.Parser));

		private readonly RepeatedField<ZoneCultivateNotifyCharacterInfoDetailInfo> characterList_ = new RepeatedField<ZoneCultivateNotifyCharacterInfoDetailInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateNotifyCharacterInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[70];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateNotifyCharacterInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateNotifyCharacterInfoDetailInfo> CharacterList => characterList_;

		[DebuggerNonUserCode]
		public ZoneCultivateNotifyCharacterInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateNotifyCharacterInfoMsg(ZoneCultivateNotifyCharacterInfoMsg other)
			: this()
		{
			characterList_ = ((RepeatedField<ZoneCultivateNotifyCharacterInfoDetailInfo>)(other.characterList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateNotifyCharacterInfoMsg Clone()
		{
			return new ZoneCultivateNotifyCharacterInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateNotifyCharacterInfoMsg)(this)).Equals((ZoneCultivateNotifyCharacterInfoMsg)(other as ZoneCultivateNotifyCharacterInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateNotifyCharacterInfoMsg other)
		{
			int num = ((other == null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 5:
					num = ((!((RepeatedField<ZoneCultivateNotifyCharacterInfoDetailInfo>)(characterList_)).Equals((RepeatedField<ZoneCultivateNotifyCharacterInfoDetailInfo>)(other.characterList_))) ? 0 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((other != this) ? 5 : 3);
					break;
				case 3:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 = ExprUtility.Xor((num2), (characterList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_0054;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0054:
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
					((RepeatedField<ZoneCultivateNotifyCharacterInfoDetailInfo>)(characterList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateNotifyCharacterInfoDetailInfo>)(_repeated_characterList_codec));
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
					num2 += ((RepeatedField<ZoneCultivateNotifyCharacterInfoDetailInfo>)(characterList_)).CalculateSize((FieldCodec<ZoneCultivateNotifyCharacterInfoDetailInfo>)(_repeated_characterList_codec));
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0016:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateNotifyCharacterInfoMsg other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<ZoneCultivateNotifyCharacterInfoDetailInfo>)(characterList_)).Add((IEnumerable<ZoneCultivateNotifyCharacterInfoDetailInfo>)(other.characterList_));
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
					case 2:
						((RepeatedField<ZoneCultivateNotifyCharacterInfoDetailInfo>)(characterList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateNotifyCharacterInfoDetailInfo>)(_repeated_characterList_codec));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 0 : 2);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
