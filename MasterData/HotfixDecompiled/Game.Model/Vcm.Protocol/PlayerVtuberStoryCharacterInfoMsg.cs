namespace Vcm.Protocol
{
	public sealed class PlayerVtuberStoryCharacterInfoMsg : IMessage<PlayerVtuberStoryCharacterInfoMsg>, IMessage, IEquatable<PlayerVtuberStoryCharacterInfoMsg>, IDeepCloneable<PlayerVtuberStoryCharacterInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PlayerVtuberStoryCharacterInfoMsg> _parser = new MessageParser<PlayerVtuberStoryCharacterInfoMsg>(() => new PlayerVtuberStoryCharacterInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int CharacterIdFieldNumber = 1;

		private int characterId_;

		public const int UnlockStatusFieldNumber = 2;

		private int unlockStatus_;

		[DebuggerNonUserCode]
		public static MessageParser<PlayerVtuberStoryCharacterInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[83];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PlayerVtuberStoryCharacterInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public int CharacterId
		{
			get
			{
				return characterId_;
			}
			set
			{
				characterId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int UnlockStatus
		{
			get
			{
				return unlockStatus_;
			}
			set
			{
				unlockStatus_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PlayerVtuberStoryCharacterInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public PlayerVtuberStoryCharacterInfoMsg(PlayerVtuberStoryCharacterInfoMsg other)
			: this()
		{
			characterId_ = other.characterId_;
			unlockStatus_ = other.unlockStatus_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PlayerVtuberStoryCharacterInfoMsg Clone()
		{
			return new PlayerVtuberStoryCharacterInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PlayerVtuberStoryCharacterInfoMsg)(this)).Equals((PlayerVtuberStoryCharacterInfoMsg)(other as PlayerVtuberStoryCharacterInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(PlayerVtuberStoryCharacterInfoMsg other)
		{
			int num = ((other != null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((PlayerVtuberStoryCharacterInfoMsg)(this)).CharacterId != ((PlayerVtuberStoryCharacterInfoMsg)(other)).CharacterId) ? 3 : 7);
					break;
				case 6:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((other != this) ? 2 : 6);
					break;
				case 7:
					num = ((((PlayerVtuberStoryCharacterInfoMsg)(this)).UnlockStatus == ((PlayerVtuberStoryCharacterInfoMsg)(other)).UnlockStatus) ? 1 : 5);
					break;
				case 5:
					return (byte)(0) != 0;
				case 1:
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
					if (((PlayerVtuberStoryCharacterInfoMsg)(this)).CharacterId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0062;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 4:
					num2 ^= ((PlayerVtuberStoryCharacterInfoMsg)(this)).CharacterId.GetHashCode();
					goto IL_0062;
				case 0:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					num2 ^= ((PlayerVtuberStoryCharacterInfoMsg)(this)).UnlockStatus.GetHashCode();
					goto IL_0097;
				case 1:
					{
						if (((PlayerVtuberStoryCharacterInfoMsg)(this)).UnlockStatus != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0097;
					}
					IL_0097:
					num = 0;
					continue;
					IL_0062:
					num = 1;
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
						goto __obf_state_175_default;
			__obf_state_175_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberStoryCharacterInfoMsg)(this)).CharacterId));
				goto IL_0039;
			__obf_state_175_3:
				if (_unknownFields != null)
				{
					goto __obf_state_175_5;
				}
				return;
			__obf_state_175_2:
				if (((PlayerVtuberStoryCharacterInfoMsg)(this)).UnlockStatus != 0)
				{
					goto __obf_state_175_1;
				}
				goto IL_0069;
			__obf_state_175_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_175_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberStoryCharacterInfoMsg)(this)).UnlockStatus));
				goto IL_0069;
			__obf_state_175_default:
				{
					if (((PlayerVtuberStoryCharacterInfoMsg)(this)).CharacterId != 0)
					{
						goto __obf_state_175_0;
					}
					goto IL_0039;
				}
			IL_0039:
				goto __obf_state_175_2;
			IL_0069:
				goto __obf_state_175_3;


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
				case 1:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 4:
					if (((PlayerVtuberStoryCharacterInfoMsg)(this)).UnlockStatus != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0036;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberStoryCharacterInfoMsg)(this)).UnlockStatus));
					goto IL_0036;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberStoryCharacterInfoMsg)(this)).CharacterId))));
					goto IL_008e;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((PlayerVtuberStoryCharacterInfoMsg)(this)).CharacterId != 0)
						{
							num = 0;
							continue;
						}
						goto IL_008e;
					}
					IL_0036:
					num = 1;
					continue;
					IL_008e:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PlayerVtuberStoryCharacterInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_176_default;
			__obf_state_176_0:
				((PlayerVtuberStoryCharacterInfoMsg)(this)).UnlockStatus = (((PlayerVtuberStoryCharacterInfoMsg)(other)).UnlockStatus);
				goto IL_003c;
			__obf_state_176_3:
				((PlayerVtuberStoryCharacterInfoMsg)(this)).CharacterId = (((PlayerVtuberStoryCharacterInfoMsg)(other)).CharacterId);
				goto IL_0078;
			__obf_state_176_4:
				if (((PlayerVtuberStoryCharacterInfoMsg)(other)).UnlockStatus != 0)
				{
					goto __obf_state_176_0;
				}
				goto IL_003c;
			__obf_state_176_default:
				if (((PlayerVtuberStoryCharacterInfoMsg)(other)).CharacterId != 0)
				{
					goto __obf_state_176_3;
				}
				goto IL_0078;
			__obf_state_176_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003c:
				goto __obf_state_176_2;
			IL_0078:
				goto __obf_state_176_4;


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
					default:
						num = ((num2 == (uint)8) ? 1 : 2);
						continue;
					case 1:
						((PlayerVtuberStoryCharacterInfoMsg)(this)).CharacterId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 4:
						((PlayerVtuberStoryCharacterInfoMsg)(this)).UnlockStatus = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 != (uint)16) ? 0 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}
