namespace Vcm.Protocol
{
	public sealed class CultivateNightMeetingShowInfo : IMessage<CultivateNightMeetingShowInfo>, IMessage, IEquatable<CultivateNightMeetingShowInfo>, IDeepCloneable<CultivateNightMeetingShowInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<CultivateNightMeetingShowInfo> _parser = new MessageParser<CultivateNightMeetingShowInfo>(() => new CultivateNightMeetingShowInfo());

		private UnknownFieldSet _unknownFields;

		public const int CharacterListFieldNumber = 1;

		private static readonly FieldCodec<CultivateNightMeetingCharacterInfo> _repeated_characterList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CultivateNightMeetingCharacterInfo>)(CultivateNightMeetingCharacterInfo.Parser));

		private readonly RepeatedField<CultivateNightMeetingCharacterInfo> characterList_ = new RepeatedField<CultivateNightMeetingCharacterInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<CultivateNightMeetingShowInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[40];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CultivateNightMeetingShowInfo.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CultivateNightMeetingCharacterInfo> CharacterList => characterList_;

		[DebuggerNonUserCode]
		public CultivateNightMeetingShowInfo()
		{
		}

		[DebuggerNonUserCode]
		public CultivateNightMeetingShowInfo(CultivateNightMeetingShowInfo other)
			: this()
		{
			characterList_ = ((RepeatedField<CultivateNightMeetingCharacterInfo>)(other.characterList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CultivateNightMeetingShowInfo Clone()
		{
			return new CultivateNightMeetingShowInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CultivateNightMeetingShowInfo)(this)).Equals((CultivateNightMeetingShowInfo)(other as CultivateNightMeetingShowInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(CultivateNightMeetingShowInfo other)
		{
			int num = ((other != null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((other != this) ? 0 : 3);
					break;
				case 0:
					num = ((!((RepeatedField<CultivateNightMeetingCharacterInfo>)(characterList_)).Equals((RepeatedField<CultivateNightMeetingCharacterInfo>)(other.characterList_))) ? 1 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(1) != 0;
				case 1:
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= characterList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0043;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0043:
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
					((RepeatedField<CultivateNightMeetingCharacterInfo>)(characterList_)).WriteTo(ref output, (FieldCodec<CultivateNightMeetingCharacterInfo>)(_repeated_characterList_codec));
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
					num2 += ((RepeatedField<CultivateNightMeetingCharacterInfo>)(characterList_)).CalculateSize((FieldCodec<CultivateNightMeetingCharacterInfo>)(_repeated_characterList_codec));
					if (_unknownFields != null)
					{
						goto IL_0062;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_0062:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CultivateNightMeetingShowInfo other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CultivateNightMeetingCharacterInfo>)(characterList_)).Add((IEnumerable<CultivateNightMeetingCharacterInfo>)(other.characterList_));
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
					case 0:
						((RepeatedField<CultivateNightMeetingCharacterInfo>)(characterList_)).AddEntriesFrom(ref input, (FieldCodec<CultivateNightMeetingCharacterInfo>)(_repeated_characterList_codec));
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 0);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
