namespace Vcm.Protocol
{
	public sealed class ZoneCultivateArrangeReq : IMessage<ZoneCultivateArrangeReq>, IMessage, IEquatable<ZoneCultivateArrangeReq>, IDeepCloneable<ZoneCultivateArrangeReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateArrangeReq> _parser = new MessageParser<ZoneCultivateArrangeReq>(() => new ZoneCultivateArrangeReq());

		private UnknownFieldSet _unknownFields;

		public const int CharacterListFieldNumber = 1;

		private static readonly FieldCodec<ZoneCultivateCharacterInfo> _repeated_characterList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<ZoneCultivateCharacterInfo>)(ZoneCultivateCharacterInfo.Parser));

		private readonly RepeatedField<ZoneCultivateCharacterInfo> characterList_ = new RepeatedField<ZoneCultivateCharacterInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateArrangeReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[57];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateArrangeReq.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateCharacterInfo> CharacterList => characterList_;

		[DebuggerNonUserCode]
		public ZoneCultivateArrangeReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateArrangeReq(ZoneCultivateArrangeReq other)
			: this()
		{
			characterList_ = ((RepeatedField<ZoneCultivateCharacterInfo>)(other.characterList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateArrangeReq Clone()
		{
			return new ZoneCultivateArrangeReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateArrangeReq)(this)).Equals((ZoneCultivateArrangeReq)(other as ZoneCultivateArrangeReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateArrangeReq other)
		{
			int num = ((other != null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other == this) ? 0 : 4);
					break;
				case 4:
					num = (((RepeatedField<ZoneCultivateCharacterInfo>)(characterList_)).Equals((RepeatedField<ZoneCultivateCharacterInfo>)(other.characterList_)) ? 1 : 5);
					break;
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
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
					num2 ^= characterList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_003a;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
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
					((RepeatedField<ZoneCultivateCharacterInfo>)(characterList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateCharacterInfo>)(_repeated_characterList_codec));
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
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<ZoneCultivateCharacterInfo>)(characterList_)).CalculateSize((FieldCodec<ZoneCultivateCharacterInfo>)(_repeated_characterList_codec));
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateArrangeReq other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<ZoneCultivateCharacterInfo>)(characterList_)).Add((IEnumerable<ZoneCultivateCharacterInfo>)(other.characterList_));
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
						((RepeatedField<ZoneCultivateCharacterInfo>)(characterList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateCharacterInfo>)(_repeated_characterList_codec));
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 2 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
