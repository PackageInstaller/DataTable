namespace Vcm.Protocol
{
	public sealed class PlayerCultivateSimpleCharacterInfoMsg : IMessage<PlayerCultivateSimpleCharacterInfoMsg>, IMessage, IEquatable<PlayerCultivateSimpleCharacterInfoMsg>, IDeepCloneable<PlayerCultivateSimpleCharacterInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PlayerCultivateSimpleCharacterInfoMsg> _parser = new MessageParser<PlayerCultivateSimpleCharacterInfoMsg>(() => new PlayerCultivateSimpleCharacterInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		public const int IsLeaderFieldNumber = 2;

		private bool isLeader_;

		public const int ShowPosFieldNumber = 3;

		private int showPos_;

		public const int FormInTeamFieldNumber = 4;

		private int formInTeam_;

		public const int CharacterStoryIdFieldNumber = 5;

		private int characterStoryId_;

		public const int PendantUnlockedFieldNumber = 6;

		private bool pendantUnlocked_;

		[DebuggerNonUserCode]
		public static MessageParser<PlayerCultivateSimpleCharacterInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[76];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PlayerCultivateSimpleCharacterInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public int IpId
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
		public bool IsLeader
		{
			get
			{
				return isLeader_;
			}
			set
			{
				isLeader_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ShowPos
		{
			get
			{
				return showPos_;
			}
			set
			{
				showPos_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FormInTeam
		{
			get
			{
				return formInTeam_;
			}
			set
			{
				formInTeam_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CharacterStoryId
		{
			get
			{
				return characterStoryId_;
			}
			set
			{
				characterStoryId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool PendantUnlocked
		{
			get
			{
				return pendantUnlocked_;
			}
			set
			{
				pendantUnlocked_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PlayerCultivateSimpleCharacterInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public PlayerCultivateSimpleCharacterInfoMsg(PlayerCultivateSimpleCharacterInfoMsg other)
			: this()
		{
			ipId_ = other.ipId_;
			isLeader_ = other.isLeader_;
			showPos_ = other.showPos_;
			formInTeam_ = other.formInTeam_;
			characterStoryId_ = other.characterStoryId_;
			pendantUnlocked_ = other.pendantUnlocked_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PlayerCultivateSimpleCharacterInfoMsg Clone()
		{
			return new PlayerCultivateSimpleCharacterInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PlayerCultivateSimpleCharacterInfoMsg)(this)).Equals((PlayerCultivateSimpleCharacterInfoMsg)(other as PlayerCultivateSimpleCharacterInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(PlayerCultivateSimpleCharacterInfoMsg other)
		{
			int num = ((other == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 14:
					num = ((((PlayerCultivateSimpleCharacterInfoMsg)(this)).PendantUnlocked == ((PlayerCultivateSimpleCharacterInfoMsg)(other)).PendantUnlocked) ? 0 : 3);
					break;
				case 12:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 11:
					num = ((((PlayerCultivateSimpleCharacterInfoMsg)(this)).FormInTeam != ((PlayerCultivateSimpleCharacterInfoMsg)(other)).FormInTeam) ? 8 : 10);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 10:
					num = ((((PlayerCultivateSimpleCharacterInfoMsg)(this)).CharacterStoryId != ((PlayerCultivateSimpleCharacterInfoMsg)(other)).CharacterStoryId) ? 12 : 14);
					break;
				case 2:
					num = ((other != this) ? 5 : 9);
					break;
				case 13:
					num = ((((PlayerCultivateSimpleCharacterInfoMsg)(this)).IsLeader != ((PlayerCultivateSimpleCharacterInfoMsg)(other)).IsLeader) ? 4 : 6);
					break;
				case 9:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					return (byte)(0) != 0;
				case 6:
					num = ((((PlayerCultivateSimpleCharacterInfoMsg)(this)).ShowPos != ((PlayerCultivateSimpleCharacterInfoMsg)(other)).ShowPos) ? 15 : 11);
					break;
				case 5:
					num = ((((PlayerCultivateSimpleCharacterInfoMsg)(this)).IpId == ((PlayerCultivateSimpleCharacterInfoMsg)(other)).IpId) ? 13 : 7);
					break;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Xor((num2), (((PlayerCultivateSimpleCharacterInfoMsg)(this)).ShowPos.GetHashCode()));
					goto IL_009c;
				case 5:
					if (((PlayerCultivateSimpleCharacterInfoMsg)(this)).CharacterStoryId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_01d0;
				case 9:
					num2 ^= ((PlayerCultivateSimpleCharacterInfoMsg)(this)).CharacterStoryId.GetHashCode();
					goto IL_01d0;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((PlayerCultivateSimpleCharacterInfoMsg)(this)).IpId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_020f;
				case 1:
					num2 = ExprUtility.Xor((num2), (((PlayerCultivateSimpleCharacterInfoMsg)(this)).IsLeader.GetHashCode()));
					goto IL_012a;
				case 12:
					if (((PlayerCultivateSimpleCharacterInfoMsg)(this)).IsLeader)
					{
						num = 1;
						continue;
					}
					goto IL_012a;
				case 11:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 13:
					if (((PlayerCultivateSimpleCharacterInfoMsg)(this)).ShowPos != 0)
					{
						num = 2;
						continue;
					}
					goto IL_009c;
				case 3:
					num2 ^= ((PlayerCultivateSimpleCharacterInfoMsg)(this)).IpId.GetHashCode();
					goto IL_020f;
				case 0:
					if (((PlayerCultivateSimpleCharacterInfoMsg)(this)).PendantUnlocked)
					{
						num = 8;
						continue;
					}
					goto IL_0105;
				case 8:
					num2 ^= ((PlayerCultivateSimpleCharacterInfoMsg)(this)).PendantUnlocked.GetHashCode();
					goto IL_0105;
				case 6:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 10:
					num2 ^= ((PlayerCultivateSimpleCharacterInfoMsg)(this)).FormInTeam.GetHashCode();
					goto IL_0163;
				case 7:
					{
						if (((PlayerCultivateSimpleCharacterInfoMsg)(this)).FormInTeam != 0)
						{
							num = 10;
							continue;
						}
						goto IL_0163;
					}
					IL_020f:
					num = 12;
					continue;
					IL_0163:
					num = 5;
					continue;
					IL_0105:
					num = 11;
					continue;
					IL_009c:
					num = 7;
					continue;
					IL_01d0:
					num = 0;
					continue;
					IL_012a:
					num = 13;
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
						goto __obf_state_162_default;
			__obf_state_162_2:
				if (((PlayerCultivateSimpleCharacterInfoMsg)(this)).CharacterStoryId != 0)
				{
					goto __obf_state_162_9;
				}
				goto IL_021b;
			__obf_state_162_13:
				if (((PlayerCultivateSimpleCharacterInfoMsg)(this)).ShowPos != 0)
				{
					goto __obf_state_162_0;
				}
				goto IL_0231;
			__obf_state_162_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateSimpleCharacterInfoMsg)(this)).ShowPos));
				goto IL_0231;
			__obf_state_162_12:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_162_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateSimpleCharacterInfoMsg)(this)).FormInTeam));
				goto IL_0051;
			__obf_state_162_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((PlayerCultivateSimpleCharacterInfoMsg)(this)).PendantUnlocked ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00e2;
			__obf_state_162_4:
				if (((PlayerCultivateSimpleCharacterInfoMsg)(this)).IsLeader)
				{
					goto __obf_state_162_1;
				}
				goto IL_0073;
			__obf_state_162_default:
				if (((PlayerCultivateSimpleCharacterInfoMsg)(this)).IpId != 0)
				{
					goto __obf_state_162_3;
				}
				goto IL_0226;
			__obf_state_162_11:
				if (((PlayerCultivateSimpleCharacterInfoMsg)(this)).PendantUnlocked)
				{
					goto __obf_state_162_7;
				}
				goto IL_00e2;
			__obf_state_162_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateSimpleCharacterInfoMsg)(this)).CharacterStoryId));
				goto IL_021b;
			__obf_state_162_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateSimpleCharacterInfoMsg)(this)).IpId));
				goto IL_0226;
			__obf_state_162_10:
				if (((PlayerCultivateSimpleCharacterInfoMsg)(this)).FormInTeam != 0)
				{
					goto __obf_state_162_5;
				}
				goto IL_0051;
			__obf_state_162_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((PlayerCultivateSimpleCharacterInfoMsg)(this)).IsLeader ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0073;
			__obf_state_162_6:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_162_12;
					}
					return;
				}
			IL_021b:
				goto __obf_state_162_11;
			IL_0231:
				goto __obf_state_162_10;
			IL_0226:
				goto __obf_state_162_4;
			IL_0073:
				goto __obf_state_162_13;
			IL_00e2:
				goto __obf_state_162_6;
			IL_0051:
				goto __obf_state_162_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((PlayerCultivateSimpleCharacterInfoMsg)(this)).ShowPos != 0)
					{
						num = 10;
						continue;
					}
					goto IL_00e6;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 10:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PlayerCultivateSimpleCharacterInfoMsg)(this)).ShowPos))))));
					goto IL_00e6;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PlayerCultivateSimpleCharacterInfoMsg)(this)).IpId))));
					goto IL_014f;
				case 12:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((PlayerCultivateSimpleCharacterInfoMsg)(this)).CharacterStoryId))));
					goto IL_0120;
				case 1:
					if (((PlayerCultivateSimpleCharacterInfoMsg)(this)).PendantUnlocked)
					{
						num = 7;
						continue;
					}
					goto IL_012b;
				case 7:
					num2 += 2;
					goto IL_012b;
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 += 2;
					goto IL_0200;
				case 9:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PlayerCultivateSimpleCharacterInfoMsg)(this)).FormInTeam))));
					goto IL_0216;
				default:
					num2 = 0;
					if (((PlayerCultivateSimpleCharacterInfoMsg)(this)).IpId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_014f;
				case 11:
					if (((PlayerCultivateSimpleCharacterInfoMsg)(this)).IsLeader)
					{
						num = 2;
						continue;
					}
					goto IL_0200;
				case 13:
					if (((PlayerCultivateSimpleCharacterInfoMsg)(this)).CharacterStoryId != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0120;
				case 8:
					{
						if (((PlayerCultivateSimpleCharacterInfoMsg)(this)).FormInTeam != 0)
						{
							num = 9;
							continue;
						}
						goto IL_0216;
					}
					IL_014f:
					num = 11;
					continue;
					IL_0216:
					num = 13;
					continue;
					IL_0200:
					num = 5;
					continue;
					IL_00e6:
					num = 8;
					continue;
					IL_012b:
					num = 4;
					continue;
					IL_0120:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PlayerCultivateSimpleCharacterInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_163_default;
			__obf_state_163_3:
				if (((PlayerCultivateSimpleCharacterInfoMsg)(other)).CharacterStoryId != 0)
				{
					goto __obf_state_163_8;
				}
				goto IL_016b;
			__obf_state_163_10:
				if (((PlayerCultivateSimpleCharacterInfoMsg)(other)).PendantUnlocked)
				{
					goto __obf_state_163_0;
				}
				goto IL_0101;
			__obf_state_163_6:
				((PlayerCultivateSimpleCharacterInfoMsg)(this)).ShowPos = (((PlayerCultivateSimpleCharacterInfoMsg)(other)).ShowPos);
				goto IL_00d3;
			__obf_state_163_4:
				if (((PlayerCultivateSimpleCharacterInfoMsg)(other)).FormInTeam != 0)
				{
					goto __obf_state_163_7;
				}
				goto IL_00de;
			__obf_state_163_12:
				if (((PlayerCultivateSimpleCharacterInfoMsg)(other)).ShowPos != 0)
				{
					goto __obf_state_163_6;
				}
				goto IL_00d3;
			__obf_state_163_7:
				((PlayerCultivateSimpleCharacterInfoMsg)(this)).FormInTeam = (((PlayerCultivateSimpleCharacterInfoMsg)(other)).FormInTeam);
				goto IL_00de;
			__obf_state_163_2:
				((PlayerCultivateSimpleCharacterInfoMsg)(this)).IpId = (((PlayerCultivateSimpleCharacterInfoMsg)(other)).IpId);
				goto IL_005f;
			__obf_state_163_8:
				((PlayerCultivateSimpleCharacterInfoMsg)(this)).CharacterStoryId = (((PlayerCultivateSimpleCharacterInfoMsg)(other)).CharacterStoryId);
				goto IL_016b;
			__obf_state_163_0:
				((PlayerCultivateSimpleCharacterInfoMsg)(this)).PendantUnlocked = ((((PlayerCultivateSimpleCharacterInfoMsg)(other)).PendantUnlocked ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0101;
			__obf_state_163_1:
				((PlayerCultivateSimpleCharacterInfoMsg)(this)).IsLeader = ((((PlayerCultivateSimpleCharacterInfoMsg)(other)).IsLeader ? ((byte)1) : ((byte)0))) != 0;
				goto IL_007c;
			__obf_state_163_default:
				if (((PlayerCultivateSimpleCharacterInfoMsg)(other)).IpId != 0)
				{
					goto __obf_state_163_2;
				}
				goto IL_005f;
			__obf_state_163_9:
				if (((PlayerCultivateSimpleCharacterInfoMsg)(other)).IsLeader)
				{
					goto __obf_state_163_1;
				}
				goto IL_007c;
			__obf_state_163_11:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_016b:
				goto __obf_state_163_10;
			IL_007c:
				goto __obf_state_163_12;
			IL_005f:
				goto __obf_state_163_9;
			IL_0101:
				goto __obf_state_163_11;
			IL_00de:
				goto __obf_state_163_3;
			IL_00d3:
				goto __obf_state_163_4;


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
					case 3:
						num = ((num2 != (uint)16) ? 12 : 2);
						continue;
					case 10:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_00b1;
						}
						num = 9;
						continue;
					case 6:
						num = ((num2 == (uint)(40)) ? 1 : 10);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 7:
						((PlayerCultivateSimpleCharacterInfoMsg)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((PlayerCultivateSimpleCharacterInfoMsg)(this)).PendantUnlocked = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 13:
						((PlayerCultivateSimpleCharacterInfoMsg)(this)).FormInTeam = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						num = ((num2 == (uint)8) ? 7 : 3);
						continue;
					case 5:
						num = ((num2 != (uint)32) ? 6 : 13);
						continue;
					case 12:
						if (num2 != (uint)(24))
						{
							goto IL_00b1;
						}
						num = 14;
						continue;
					case 2:
						((PlayerCultivateSimpleCharacterInfoMsg)(this)).IsLeader = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 <= (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 11 : 5);
						continue;
					case 1:
						((PlayerCultivateSimpleCharacterInfoMsg)(this)).CharacterStoryId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						{
							((PlayerCultivateSimpleCharacterInfoMsg)(this)).ShowPos = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_00b1:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
