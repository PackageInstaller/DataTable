namespace Cfg.Cultivation
{
	public sealed class NightChatStory : IMessage<NightChatStory>, IMessage, IEquatable<NightChatStory>, IDeepCloneable<NightChatStory>, IBufferMessage
	{
		private static readonly MessageParser<NightChatStory> _parser = new MessageParser<NightChatStory>(() => new NightChatStory());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum ipId_;

		public const int InviteLogicIDFieldNumber = 2;

		private int inviteLogicID_;

		public const int StoryLogicIDFieldNumber = 3;

		private int storyLogicID_;

		[DebuggerNonUserCode]
		public static MessageParser<NightChatStory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-875938825), (1760768908))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => NightChatStory.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InviteLogicID
		{
			get
			{
				return inviteLogicID_;
			}
			set
			{
				inviteLogicID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StoryLogicID
		{
			get
			{
				return storyLogicID_;
			}
			set
			{
				storyLogicID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public NightChatStory()
		{
		}

		[DebuggerNonUserCode]
		public NightChatStory(NightChatStory other)
			: this()
		{
			ipId_ = other.ipId_;
			inviteLogicID_ = other.inviteLogicID_;
			storyLogicID_ = other.storyLogicID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public NightChatStory Clone()
		{
			return new NightChatStory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((NightChatStory)(this)).Equals((NightChatStory)(other as NightChatStory));
		}

		[DebuggerNonUserCode]
		public bool Equals(NightChatStory other)
		{
			int num = ((other != null) ? 6 : 8);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((NightChatStory)(this)).StoryLogicID != ((NightChatStory)(other)).StoryLogicID) ? 1 : 7);
					break;
				case 0:
					num = ((((NightChatStory)(this)).IpId != ((NightChatStory)(other)).IpId) ? 9 : 5);
					break;
				case 5:
					num = ((((NightChatStory)(this)).InviteLogicID != ((NightChatStory)(other)).InviteLogicID) ? 3 : 4);
					break;
				case 6:
					num = ((other == this) ? 2 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Xor((num2), (((NightChatStory)(this)).StoryLogicID.GetHashCode()));
					goto IL_0126;
				case 4:
					num2 ^= ((NightChatStory)(this)).InviteLogicID.GetHashCode();
					goto IL_0065;
				case 1:
					num2 ^= ((NightChatStory)(this)).IpId.GetHashCode();
					goto IL_0131;
				case 0:
					if (((NightChatStory)(this)).InviteLogicID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0065;
				case 6:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((NightChatStory)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 1;
						continue;
					}
					goto IL_0131;
				case 3:
					if (((NightChatStory)(this)).StoryLogicID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0126;
				case 7:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0065:
					num = 3;
					continue;
					IL_0126:
					num = 6;
					continue;
					IL_0131:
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
						goto __obf_state_941_default;
			__obf_state_941_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((NightChatStory)(this)).InviteLogicID));
				goto IL_0100;
			__obf_state_941_5:
				if (((NightChatStory)(this)).InviteLogicID != 0)
				{
					goto __obf_state_941_4;
				}
				goto IL_0100;
			__obf_state_941_6:
				if (_unknownFields != null)
				{
					goto __obf_state_941_7;
				}
				return;
			__obf_state_941_default:
				if (((NightChatStory)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_941_2;
				}
				goto IL_014f;
			__obf_state_941_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((NightChatStory)(this)).IpId));
				goto IL_014f;
			__obf_state_941_3:
				if (((NightChatStory)(this)).StoryLogicID != 0)
				{
					goto __obf_state_941_1;
				}
				goto IL_0031;
			__obf_state_941_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_941_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((NightChatStory)(this)).StoryLogicID));
					goto IL_0031;
				}
			IL_0031:
				goto __obf_state_941_6;
			IL_0100:
				goto __obf_state_941_3;
			IL_014f:
				goto __obf_state_941_5;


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
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((NightChatStory)(this)).StoryLogicID))));
					goto IL_00de;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((NightChatStory)(this)).IpId))));
					goto IL_014e;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((NightChatStory)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 2;
						continue;
					}
					goto IL_014e;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((NightChatStory)(this)).InviteLogicID));
					goto IL_0166;
				case 6:
					if (((NightChatStory)(this)).InviteLogicID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0166;
				case 5:
					if (((NightChatStory)(this)).StoryLogicID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00de;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_014e:
					num = 6;
					continue;
					IL_0166:
					num = 5;
					continue;
					IL_00de:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(NightChatStory other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_942_default;
			__obf_state_942_4:
				((NightChatStory)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((NightChatStory)(other)).IpId);
				goto IL_00ae;
			__obf_state_942_3:
				if (((NightChatStory)(other)).InviteLogicID != 0)
				{
					goto __obf_state_942_1;
				}
				goto IL_0047;
			__obf_state_942_default:
				if (((NightChatStory)(other)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_942_4;
				}
				goto IL_00ae;
			__obf_state_942_5:
				((NightChatStory)(this)).StoryLogicID = (((NightChatStory)(other)).StoryLogicID);
				goto IL_002f;
			__obf_state_942_2:
				if (((NightChatStory)(other)).StoryLogicID != 0)
				{
					goto __obf_state_942_5;
				}
				goto IL_002f;
			__obf_state_942_1:
				((NightChatStory)(this)).InviteLogicID = (((NightChatStory)(other)).InviteLogicID);
				goto IL_0047;
			__obf_state_942_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0047:
				goto __obf_state_942_2;
			IL_002f:
				goto __obf_state_942_6;
			IL_00ae:
				goto __obf_state_942_3;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 0:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 4 : 3);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 5 : 2);
						continue;
					case 2:
						num = ((num2 == (uint)16) ? 7 : 0);
						continue;
					case 3:
						((NightChatStory)(this)).StoryLogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((NightChatStory)(this)).InviteLogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((NightChatStory)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					}
					break;
				}
			}
		}
	}
}
