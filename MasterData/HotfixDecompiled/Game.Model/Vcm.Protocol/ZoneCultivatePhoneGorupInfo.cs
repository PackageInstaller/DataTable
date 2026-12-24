namespace Vcm.Protocol
{
	public sealed class ZoneCultivatePhoneGorupInfo : IMessage<ZoneCultivatePhoneGorupInfo>, IMessage, IEquatable<ZoneCultivatePhoneGorupInfo>, IDeepCloneable<ZoneCultivatePhoneGorupInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivatePhoneGorupInfo> _parser = new MessageParser<ZoneCultivatePhoneGorupInfo>(() => new ZoneCultivatePhoneGorupInfo());

		private UnknownFieldSet _unknownFields;

		public const int GroupIdFieldNumber = 1;

		private int groupId_;

		public const int CharacterListFieldNumber = 2;

		private static readonly FieldCodec<ZoneCultivatePhoneGorupCharacterInfo> _repeated_characterList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ZoneCultivatePhoneGorupCharacterInfo>)(ZoneCultivatePhoneGorupCharacterInfo.Parser));

		private readonly RepeatedField<ZoneCultivatePhoneGorupCharacterInfo> characterList_ = new RepeatedField<ZoneCultivatePhoneGorupCharacterInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivatePhoneGorupInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[169];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivatePhoneGorupInfo.Descriptor;

		[DebuggerNonUserCode]
		public int GroupId
		{
			get
			{
				return groupId_;
			}
			set
			{
				groupId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivatePhoneGorupCharacterInfo> CharacterList => characterList_;

		[DebuggerNonUserCode]
		public ZoneCultivatePhoneGorupInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePhoneGorupInfo(ZoneCultivatePhoneGorupInfo other)
			: this()
		{
			groupId_ = other.groupId_;
			characterList_ = ((RepeatedField<ZoneCultivatePhoneGorupCharacterInfo>)(other.characterList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePhoneGorupInfo Clone()
		{
			return new ZoneCultivatePhoneGorupInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivatePhoneGorupInfo)(this)).Equals((ZoneCultivatePhoneGorupInfo)(other as ZoneCultivatePhoneGorupInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivatePhoneGorupInfo other)
		{
			int num = ((other == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((!((RepeatedField<ZoneCultivatePhoneGorupCharacterInfo>)(characterList_)).Equals((RepeatedField<ZoneCultivatePhoneGorupCharacterInfo>)(other.characterList_))) ? 2 : 4);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 7:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				case 5:
					num = ((((ZoneCultivatePhoneGorupInfo)(this)).GroupId != ((ZoneCultivatePhoneGorupInfo)(other)).GroupId) ? 3 : 6);
					break;
				case 0:
					num = ((other != this) ? 5 : 7);
					break;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1;
					if (((ZoneCultivatePhoneGorupInfo)(this)).GroupId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0041;
				case 0:
					num2 ^= characterList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					{
						num2 ^= ((ZoneCultivatePhoneGorupInfo)(this)).GroupId.GetHashCode();
						goto IL_0041;
					}
					IL_0041:
					num = 0;
					continue;
				}
				break;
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
						goto __obf_state_866_default;
			__obf_state_866_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_866_default:
				if (((ZoneCultivatePhoneGorupInfo)(this)).GroupId != 0)
				{
					goto __obf_state_866_0;
				}
				goto IL_0039;
			__obf_state_866_1:
				((RepeatedField<ZoneCultivatePhoneGorupCharacterInfo>)(characterList_)).WriteTo(ref output, (FieldCodec<ZoneCultivatePhoneGorupCharacterInfo>)(_repeated_characterList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_866_2;
				}
				return;
			__obf_state_866_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivatePhoneGorupInfo)(this)).GroupId));
					goto IL_0039;
				}
			IL_0039:
				goto __obf_state_866_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneCultivatePhoneGorupCharacterInfo>)(characterList_)).CalculateSize((FieldCodec<ZoneCultivatePhoneGorupCharacterInfo>)(_repeated_characterList_codec))));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivatePhoneGorupInfo)(this)).GroupId))));
					goto IL_00bd;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneCultivatePhoneGorupInfo)(this)).GroupId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00bd;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00bd:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivatePhoneGorupInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_867_default;
			__obf_state_867_default:
				if (((ZoneCultivatePhoneGorupInfo)(other)).GroupId != 0)
				{
					goto __obf_state_867_1;
				}
				goto IL_0051;
			__obf_state_867_1:
				((ZoneCultivatePhoneGorupInfo)(this)).GroupId = (((ZoneCultivatePhoneGorupInfo)(other)).GroupId);
				goto IL_0051;
			__obf_state_867_2:
				{
					((RepeatedField<ZoneCultivatePhoneGorupCharacterInfo>)(characterList_)).Add((IEnumerable<ZoneCultivatePhoneGorupCharacterInfo>)(other.characterList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0051:
				goto __obf_state_867_2;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 0:
						num = ((num2 != (uint)18) ? 3 : 5);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 2);
						continue;
					case 2:
						((ZoneCultivatePhoneGorupInfo)(this)).GroupId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 5:
						((RepeatedField<ZoneCultivatePhoneGorupCharacterInfo>)(characterList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivatePhoneGorupCharacterInfo>)(_repeated_characterList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
