namespace Vcm.Protocol
{
	public sealed class PlayerVtuberBattleCharacterInfoMsg : IMessage<PlayerVtuberBattleCharacterInfoMsg>, IMessage, IEquatable<PlayerVtuberBattleCharacterInfoMsg>, IDeepCloneable<PlayerVtuberBattleCharacterInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PlayerVtuberBattleCharacterInfoMsg> _parser = new MessageParser<PlayerVtuberBattleCharacterInfoMsg>(() => new PlayerVtuberBattleCharacterInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int CharacterIdFieldNumber = 1;

		private int characterId_;

		public const int UnlockStatusFieldNumber = 2;

		private int unlockStatus_;

		public const int LevelFieldNumber = 3;

		private int level_;

		public const int SelectStyleIdFieldNumber = 4;

		private int selectStyleId_;

		public const int AgainstPropertyListFieldNumber = 5;

		private static readonly FieldCodec<int> _repeated_againstPropertyList_codec = FieldCodec.ForInt32(((uint)(42)));

		private readonly RepeatedField<int> againstPropertyList_ = new RepeatedField<int>();

		public const int StyleListFieldNumber = 11;

		private static readonly FieldCodec<PlayerVtuberBattleCharacterStyleMsg> _repeated_styleList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<PlayerVtuberBattleCharacterStyleMsg>)(PlayerVtuberBattleCharacterStyleMsg.Parser));

		private readonly RepeatedField<PlayerVtuberBattleCharacterStyleMsg> styleList_ = new RepeatedField<PlayerVtuberBattleCharacterStyleMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<PlayerVtuberBattleCharacterInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[82];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PlayerVtuberBattleCharacterInfoMsg.Descriptor;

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
		public int Level
		{
			get
			{
				return level_;
			}
			set
			{
				level_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SelectStyleId
		{
			get
			{
				return selectStyleId_;
			}
			set
			{
				selectStyleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> AgainstPropertyList => againstPropertyList_;

		[DebuggerNonUserCode]
		public RepeatedField<PlayerVtuberBattleCharacterStyleMsg> StyleList => styleList_;

		[DebuggerNonUserCode]
		public PlayerVtuberBattleCharacterInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public PlayerVtuberBattleCharacterInfoMsg(PlayerVtuberBattleCharacterInfoMsg other)
			: this()
		{
			characterId_ = other.characterId_;
			unlockStatus_ = other.unlockStatus_;
			level_ = other.level_;
			selectStyleId_ = other.selectStyleId_;
			againstPropertyList_ = ((RepeatedField<int>)(other.againstPropertyList_)).Clone();
			styleList_ = ((RepeatedField<PlayerVtuberBattleCharacterStyleMsg>)(other.styleList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PlayerVtuberBattleCharacterInfoMsg Clone()
		{
			return new PlayerVtuberBattleCharacterInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PlayerVtuberBattleCharacterInfoMsg)(this)).Equals((PlayerVtuberBattleCharacterInfoMsg)(other as PlayerVtuberBattleCharacterInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(PlayerVtuberBattleCharacterInfoMsg other)
		{
			int num = ((other != null) ? 5 : 12);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((PlayerVtuberBattleCharacterInfoMsg)(this)).Level == ((PlayerVtuberBattleCharacterInfoMsg)(other)).Level) ? 11 : 14);
					break;
				case 8:
					return (byte)(0) != 0;
				case 15:
					return (byte)(0) != 0;
				case 6:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 13:
					num = ((((PlayerVtuberBattleCharacterInfoMsg)(this)).CharacterId == ((PlayerVtuberBattleCharacterInfoMsg)(other)).CharacterId) ? 2 : 8);
					break;
				case 10:
					num = (((RepeatedField<PlayerVtuberBattleCharacterStyleMsg>)(styleList_)).Equals((RepeatedField<PlayerVtuberBattleCharacterStyleMsg>)(other.styleList_)) ? 7 : 9);
					break;
				case 11:
					num = ((((PlayerVtuberBattleCharacterInfoMsg)(this)).SelectStyleId != ((PlayerVtuberBattleCharacterInfoMsg)(other)).SelectStyleId) ? 3 : 4);
					break;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((!((RepeatedField<int>)(againstPropertyList_)).Equals((RepeatedField<int>)(other.againstPropertyList_))) ? 15 : 10);
					break;
				case 9:
					return (byte)(0) != 0;
				case 2:
					num = ((((PlayerVtuberBattleCharacterInfoMsg)(this)).UnlockStatus != ((PlayerVtuberBattleCharacterInfoMsg)(other)).UnlockStatus) ? 0 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((other != this) ? 13 : 6);
					break;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1;
					if (((PlayerVtuberBattleCharacterInfoMsg)(this)).CharacterId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01b0;
				case 5:
					num2 = ExprUtility.Xor((num2), (againstPropertyList_.GetHashCode()));
					num2 = ExprUtility.Xor((num2), (styleList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 9:
					num2 = ExprUtility.Xor((num2), (((PlayerVtuberBattleCharacterInfoMsg)(this)).Level.GetHashCode()));
					goto IL_0167;
				case 4:
					if (((PlayerVtuberBattleCharacterInfoMsg)(this)).Level != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0167;
				case 7:
					num2 = ExprUtility.Xor((num2), (((PlayerVtuberBattleCharacterInfoMsg)(this)).CharacterId.GetHashCode()));
					goto IL_01b0;
				case 1:
					if (((PlayerVtuberBattleCharacterInfoMsg)(this)).UnlockStatus != 0)
					{
						num = 0;
						continue;
					}
					goto IL_01d1;
				case 2:
					num2 = ExprUtility.Xor((num2), (((PlayerVtuberBattleCharacterInfoMsg)(this)).SelectStyleId.GetHashCode()));
					goto IL_0095;
				case 0:
					num2 = ExprUtility.Xor((num2), (((PlayerVtuberBattleCharacterInfoMsg)(this)).UnlockStatus.GetHashCode()));
					goto IL_01d1;
				case 8:
					{
						if (((PlayerVtuberBattleCharacterInfoMsg)(this)).SelectStyleId != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0095;
					}
					IL_0095:
					num = 5;
					continue;
					IL_01b0:
					num = 1;
					continue;
					IL_01d1:
					num = 4;
					continue;
					IL_0167:
					num = 8;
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
						goto __obf_state_173_default;
			__obf_state_173_4:
				if (((PlayerVtuberBattleCharacterInfoMsg)(this)).Level != 0)
				{
					goto __obf_state_173_3;
				}
				goto IL_0039;
			__obf_state_173_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberBattleCharacterInfoMsg)(this)).UnlockStatus));
				goto IL_01df;
			__obf_state_173_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberBattleCharacterInfoMsg)(this)).CharacterId));
				goto IL_0063;
			__obf_state_173_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_173_0:
				if (((PlayerVtuberBattleCharacterInfoMsg)(this)).UnlockStatus != 0)
				{
					goto __obf_state_173_8;
				}
				goto IL_01df;
			__obf_state_173_default:
				if (((PlayerVtuberBattleCharacterInfoMsg)(this)).CharacterId != 0)
				{
					goto __obf_state_173_9;
				}
				goto IL_0063;
			__obf_state_173_2:
				((RepeatedField<int>)(againstPropertyList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_againstPropertyList_codec));
				((RepeatedField<PlayerVtuberBattleCharacterStyleMsg>)(styleList_)).WriteTo(ref output, (FieldCodec<PlayerVtuberBattleCharacterStyleMsg>)(_repeated_styleList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_173_7;
				}
				return;
			__obf_state_173_6:
				if (((PlayerVtuberBattleCharacterInfoMsg)(this)).SelectStyleId != 0)
				{
					goto __obf_state_173_1;
				}
				goto IL_014a;
			__obf_state_173_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberBattleCharacterInfoMsg)(this)).SelectStyleId));
				goto IL_014a;
			__obf_state_173_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberBattleCharacterInfoMsg)(this)).Level));
					goto IL_0039;
				}
			IL_014a:
				goto __obf_state_173_2;
			IL_01df:
				goto __obf_state_173_4;
			IL_0039:
				goto __obf_state_173_6;
			IL_0063:
				goto __obf_state_173_0;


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
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberBattleCharacterInfoMsg)(this)).Level));
					goto IL_011c;
				case 4:
					num2 += ((RepeatedField<int>)(againstPropertyList_)).CalculateSize((FieldCodec<int>)(_repeated_againstPropertyList_codec));
					num2 += ((RepeatedField<PlayerVtuberBattleCharacterStyleMsg>)(styleList_)).CalculateSize((FieldCodec<PlayerVtuberBattleCharacterStyleMsg>)(_repeated_styleList_codec));
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 5:
					if (((PlayerVtuberBattleCharacterInfoMsg)(this)).Level != 0)
					{
						num = 7;
						continue;
					}
					goto IL_011c;
				case 9:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 8:
					if (((PlayerVtuberBattleCharacterInfoMsg)(this)).SelectStyleId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00c9;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberBattleCharacterInfoMsg)(this)).CharacterId))));
					goto IL_01d3;
				case 6:
					if (((PlayerVtuberBattleCharacterInfoMsg)(this)).UnlockStatus != 0)
					{
						num = 2;
						continue;
					}
					goto IL_006a;
				default:
					num2 = 0;
					if (((PlayerVtuberBattleCharacterInfoMsg)(this)).CharacterId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01d3;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((PlayerVtuberBattleCharacterInfoMsg)(this)).SelectStyleId))))));
					goto IL_00c9;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberBattleCharacterInfoMsg)(this)).UnlockStatus))));
						goto IL_006a;
					}
					IL_006a:
					num = 5;
					continue;
					IL_01d3:
					num = 6;
					continue;
					IL_011c:
					num = 8;
					continue;
					IL_00c9:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PlayerVtuberBattleCharacterInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_174_default;
			__obf_state_174_8:
				if (((PlayerVtuberBattleCharacterInfoMsg)(other)).SelectStyleId != 0)
				{
					goto __obf_state_174_2;
				}
				goto IL_004a;
			__obf_state_174_2:
				((PlayerVtuberBattleCharacterInfoMsg)(this)).SelectStyleId = (((PlayerVtuberBattleCharacterInfoMsg)(other)).SelectStyleId);
				goto IL_004a;
			__obf_state_174_4:
				if (((PlayerVtuberBattleCharacterInfoMsg)(other)).UnlockStatus != 0)
				{
					goto __obf_state_174_1;
				}
				goto IL_005a;
			__obf_state_174_3:
				((PlayerVtuberBattleCharacterInfoMsg)(this)).CharacterId = (((PlayerVtuberBattleCharacterInfoMsg)(other)).CharacterId);
				goto IL_0052;
			__obf_state_174_5:
				if (((PlayerVtuberBattleCharacterInfoMsg)(other)).Level != 0)
				{
					goto __obf_state_174_6;
				}
				goto IL_0062;
			__obf_state_174_6:
				((PlayerVtuberBattleCharacterInfoMsg)(this)).Level = (((PlayerVtuberBattleCharacterInfoMsg)(other)).Level);
				goto IL_0062;
			__obf_state_174_1:
				((PlayerVtuberBattleCharacterInfoMsg)(this)).UnlockStatus = (((PlayerVtuberBattleCharacterInfoMsg)(other)).UnlockStatus);
				goto IL_005a;
			__obf_state_174_default:
				if (((PlayerVtuberBattleCharacterInfoMsg)(other)).CharacterId != 0)
				{
					goto __obf_state_174_3;
				}
				goto IL_0052;
			__obf_state_174_0:
				{
					((RepeatedField<int>)(againstPropertyList_)).Add((IEnumerable<int>)(other.againstPropertyList_));
					((RepeatedField<PlayerVtuberBattleCharacterStyleMsg>)(styleList_)).Add((IEnumerable<PlayerVtuberBattleCharacterStyleMsg>)(other.styleList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0062:
				goto __obf_state_174_8;
			IL_0052:
				goto __obf_state_174_4;
			IL_004a:
				goto __obf_state_174_0;
			IL_005a:
				goto __obf_state_174_5;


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
				int num = 9;
				while (true)
				{
					switch (num)
					{
					case 15:
						num = ((num2 <= (uint)(40)) ? 10 : 8);
						continue;
					case 2:
						((RepeatedField<int>)(againstPropertyList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_againstPropertyList_codec));
						break;
					case 0:
						((RepeatedField<PlayerVtuberBattleCharacterStyleMsg>)(styleList_)).AddEntriesFrom(ref input, (FieldCodec<PlayerVtuberBattleCharacterStyleMsg>)(_repeated_styleList_codec));
						break;
					case 6:
						num = ((num2 == (uint)8) ? 4 : 7);
						continue;
					case 11:
						((PlayerVtuberBattleCharacterInfoMsg)(this)).Level = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((PlayerVtuberBattleCharacterInfoMsg)(this)).CharacterId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((PlayerVtuberBattleCharacterInfoMsg)(this)).SelectStyleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						if (num2 != (uint)90)
						{
							goto IL_0247;
						}
						num = 0;
						continue;
					case 16:
						if (num2 == (uint)(24))
						{
							num = 11;
							continue;
						}
						goto IL_0247;
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 7:
						num = ((num2 == (uint)16) ? 12 : 16);
						continue;
					case 12:
						((PlayerVtuberBattleCharacterInfoMsg)(this)).UnlockStatus = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)(24)) ? 15 : 6);
						continue;
					case 10:
						num = ((num2 != (uint)32) ? 14 : 1);
						continue;
					case 14:
						if (num2 == (uint)ExprUtility.Add((878968331), (-878968291)))
						{
							goto IL_018d;
						}
						goto IL_0247;
					case 8:
						{
							if (num2 != (uint)ExprUtility.Add((-890109571), (890109613)))
							{
								num = 13;
								continue;
							}
							goto IL_018d;
						}
						IL_0247:
						num = 5;
						continue;
						IL_018d:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
