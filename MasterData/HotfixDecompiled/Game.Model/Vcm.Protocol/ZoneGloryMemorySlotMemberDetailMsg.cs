namespace Vcm.Protocol
{
	public sealed class ZoneGloryMemorySlotMemberDetailMsg : IMessage<ZoneGloryMemorySlotMemberDetailMsg>, IMessage, IEquatable<ZoneGloryMemorySlotMemberDetailMsg>, IDeepCloneable<ZoneGloryMemorySlotMemberDetailMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneGloryMemorySlotMemberDetailMsg> _parser = new MessageParser<ZoneGloryMemorySlotMemberDetailMsg>(() => new ZoneGloryMemorySlotMemberDetailMsg());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private int ipId_;

		public const int PressureFieldNumber = 2;

		private int pressure_;

		public const int OverPressureTimesFieldNumber = 3;

		private int overPressureTimes_;

		public const int StarLevelFieldNumber = 4;

		private int starLevel_;

		public const int ShowPosFieldNumber = 5;

		private int showPos_;

		public const int IsLeaderFieldNumber = 6;

		private bool isLeader_;

		public const int IsChampionColorFieldNumber = 7;

		private bool isChampionColor_;

		public const int FormInTeamFieldNumber = 8;

		private int formInTeam_;

		public const int LikeToOwnerFieldNumber = 9;

		private int likeToOwner_;

		public const int FavorLevelFieldNumber = 10;

		private int favorLevel_;

		public const int VtypeFieldNumber = 11;

		private int vtype_;

		public const int BattleSkillIdFieldNumber = 12;

		private int battleSkillId_;

		public const int DancePerformanceFieldNumber = 13;

		private int dancePerformance_;

		public const int BattleSkillTypeFieldNumber = 14;

		private int battleSkillType_;

		public const int AttrListFieldNumber = 21;

		private static readonly FieldCodec<IntKV> _repeated_attrList_codec = FieldCodec.ForMessage(((uint)170), (MessageParser<IntKV>)(IntKV.Parser));

		private readonly RepeatedField<IntKV> attrList_ = new RepeatedField<IntKV>();

		public const int SpecialListFieldNumber = 22;

		private static readonly FieldCodec<IntKV> _repeated_specialList_codec = FieldCodec.ForMessage(((uint)(178)), (MessageParser<IntKV>)(IntKV.Parser));

		private readonly RepeatedField<IntKV> specialList_ = new RepeatedField<IntKV>();

		public const int LikeToCharacterListFieldNumber = 23;

		private static readonly FieldCodec<ZoneGloryMemoryCharacterLikeInfoMsg> _repeated_likeToCharacterList_codec = FieldCodec.ForMessage(((uint)186), (MessageParser<ZoneGloryMemoryCharacterLikeInfoMsg>)(ZoneGloryMemoryCharacterLikeInfoMsg.Parser));

		private readonly RepeatedField<ZoneGloryMemoryCharacterLikeInfoMsg> likeToCharacterList_ = new RepeatedField<ZoneGloryMemoryCharacterLikeInfoMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGloryMemorySlotMemberDetailMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleGloryMemoryReflection.Descriptor)).MessageTypes[10];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGloryMemorySlotMemberDetailMsg.Descriptor;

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
		public int Pressure
		{
			get
			{
				return pressure_;
			}
			set
			{
				pressure_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int OverPressureTimes
		{
			get
			{
				return overPressureTimes_;
			}
			set
			{
				overPressureTimes_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StarLevel
		{
			get
			{
				return starLevel_;
			}
			set
			{
				starLevel_ = value;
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
		public bool IsChampionColor
		{
			get
			{
				return isChampionColor_;
			}
			set
			{
				isChampionColor_ = value;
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
		public int LikeToOwner
		{
			get
			{
				return likeToOwner_;
			}
			set
			{
				likeToOwner_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FavorLevel
		{
			get
			{
				return favorLevel_;
			}
			set
			{
				favorLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Vtype
		{
			get
			{
				return vtype_;
			}
			set
			{
				vtype_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BattleSkillId
		{
			get
			{
				return battleSkillId_;
			}
			set
			{
				battleSkillId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DancePerformance
		{
			get
			{
				return dancePerformance_;
			}
			set
			{
				dancePerformance_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BattleSkillType
		{
			get
			{
				return battleSkillType_;
			}
			set
			{
				battleSkillType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<IntKV> AttrList => attrList_;

		[DebuggerNonUserCode]
		public RepeatedField<IntKV> SpecialList => specialList_;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneGloryMemoryCharacterLikeInfoMsg> LikeToCharacterList => likeToCharacterList_;

		[DebuggerNonUserCode]
		public ZoneGloryMemorySlotMemberDetailMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemorySlotMemberDetailMsg(ZoneGloryMemorySlotMemberDetailMsg other)
			: this()
		{
			ipId_ = other.ipId_;
			pressure_ = other.pressure_;
			overPressureTimes_ = other.overPressureTimes_;
			starLevel_ = other.starLevel_;
			showPos_ = other.showPos_;
			isLeader_ = other.isLeader_;
			isChampionColor_ = other.isChampionColor_;
			formInTeam_ = other.formInTeam_;
			likeToOwner_ = other.likeToOwner_;
			favorLevel_ = other.favorLevel_;
			vtype_ = other.vtype_;
			battleSkillId_ = other.battleSkillId_;
			dancePerformance_ = other.dancePerformance_;
			battleSkillType_ = other.battleSkillType_;
			attrList_ = ((RepeatedField<IntKV>)(other.attrList_)).Clone();
			specialList_ = ((RepeatedField<IntKV>)(other.specialList_)).Clone();
			likeToCharacterList_ = ((RepeatedField<ZoneGloryMemoryCharacterLikeInfoMsg>)(other.likeToCharacterList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemorySlotMemberDetailMsg Clone()
		{
			return new ZoneGloryMemorySlotMemberDetailMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGloryMemorySlotMemberDetailMsg)(this)).Equals((ZoneGloryMemorySlotMemberDetailMsg)(other as ZoneGloryMemorySlotMemberDetailMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGloryMemorySlotMemberDetailMsg other)
		{
			int num = ((other != null) ? 24 : 10);
			while (true)
			{
				switch (num)
				{
				case 15:
					return (byte)(0) != 0;
				case 25:
					num = ((!((RepeatedField<IntKV>)(specialList_)).Equals((RepeatedField<IntKV>)(other.specialList_))) ? 13 : 33);
					break;
				case 30:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 29:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 37:
					return (byte)(0) != 0;
				case 0:
					num = ((((ZoneGloryMemorySlotMemberDetailMsg)(this)).Vtype != ((ZoneGloryMemorySlotMemberDetailMsg)(other)).Vtype) ? 21 : 2);
					break;
				case 21:
					return (byte)(0) != 0;
				case 24:
					num = ((other != this) ? 18 : 22);
					break;
				case 1:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 34:
					num = ((((ZoneGloryMemorySlotMemberDetailMsg)(this)).FavorLevel != ((ZoneGloryMemorySlotMemberDetailMsg)(other)).FavorLevel) ? 9 : 0);
					break;
				case 18:
					num = ((((ZoneGloryMemorySlotMemberDetailMsg)(this)).IpId != ((ZoneGloryMemorySlotMemberDetailMsg)(other)).IpId) ? 15 : 23);
					break;
				case 6:
					num = ((((ZoneGloryMemorySlotMemberDetailMsg)(this)).ShowPos != ((ZoneGloryMemorySlotMemberDetailMsg)(other)).ShowPos) ? 30 : 7);
					break;
				case 7:
					num = ((((ZoneGloryMemorySlotMemberDetailMsg)(this)).IsLeader != ((ZoneGloryMemorySlotMemberDetailMsg)(other)).IsLeader) ? 17 : 14);
					break;
				case 14:
					num = ((((ZoneGloryMemorySlotMemberDetailMsg)(this)).IsChampionColor != ((ZoneGloryMemorySlotMemberDetailMsg)(other)).IsChampionColor) ? 29 : 4);
					break;
				case 27:
					return (byte)(0) != 0;
				case 2:
					num = ((((ZoneGloryMemorySlotMemberDetailMsg)(this)).BattleSkillId == ((ZoneGloryMemorySlotMemberDetailMsg)(other)).BattleSkillId) ? 12 : 27);
					break;
				case 22:
					return (byte)(1) != 0;
				case 32:
					num = ((((ZoneGloryMemorySlotMemberDetailMsg)(this)).OverPressureTimes == ((ZoneGloryMemorySlotMemberDetailMsg)(other)).OverPressureTimes) ? 26 : 31);
					break;
				case 11:
					num = (((RepeatedField<IntKV>)(attrList_)).Equals((RepeatedField<IntKV>)(other.attrList_)) ? 25 : 3);
					break;
				case 35:
					return (byte)(0) != 0;
				case 16:
					return (byte)(0) != 0;
				case 4:
					num = ((((ZoneGloryMemorySlotMemberDetailMsg)(this)).FormInTeam != ((ZoneGloryMemorySlotMemberDetailMsg)(other)).FormInTeam) ? 37 : 5);
					break;
				case 26:
					num = ((((ZoneGloryMemorySlotMemberDetailMsg)(this)).StarLevel != ((ZoneGloryMemorySlotMemberDetailMsg)(other)).StarLevel) ? 1 : 6);
					break;
				case 12:
					num = ((((ZoneGloryMemorySlotMemberDetailMsg)(this)).DancePerformance != ((ZoneGloryMemorySlotMemberDetailMsg)(other)).DancePerformance) ? 20 : 36);
					break;
				case 23:
					num = ((((ZoneGloryMemorySlotMemberDetailMsg)(this)).Pressure == ((ZoneGloryMemorySlotMemberDetailMsg)(other)).Pressure) ? 32 : 8);
					break;
				case 8:
					return (byte)(0) != 0;
				case 31:
					return (byte)(0) != 0;
				case 33:
					num = ((!((RepeatedField<ZoneGloryMemoryCharacterLikeInfoMsg>)(likeToCharacterList_)).Equals((RepeatedField<ZoneGloryMemoryCharacterLikeInfoMsg>)(other.likeToCharacterList_))) ? 16 : 19);
					break;
				case 20:
					return (byte)(0) != 0;
				case 36:
					num = ((((ZoneGloryMemorySlotMemberDetailMsg)(this)).BattleSkillType == ((ZoneGloryMemorySlotMemberDetailMsg)(other)).BattleSkillType) ? 11 : 28);
					break;
				case 3:
					return (byte)(0) != 0;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					return (byte)(0) != 0;
				case 28:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((ZoneGloryMemorySlotMemberDetailMsg)(this)).LikeToOwner != ((ZoneGloryMemorySlotMemberDetailMsg)(other)).LikeToOwner) ? 35 : 34);
					break;
				case 19:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 12;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 23:
					num2 ^= attrList_.GetHashCode();
					num2 ^= specialList_.GetHashCode();
					num2 ^= likeToCharacterList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 26:
					if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).StarLevel != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0200;
				case 7:
					if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).Vtype != 0)
					{
						num = 27;
						continue;
					}
					goto IL_02f9;
				case 18:
					if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).BattleSkillType != 0)
					{
						num = 4;
						continue;
					}
					goto IL_01bc;
				case 3:
					if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).FavorLevel != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0355;
				case 17:
					if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).FormInTeam != 0)
					{
						num = 28;
						continue;
					}
					goto IL_01ea;
				case 25:
					if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).OverPressureTimes != 0)
					{
						num = 14;
						continue;
					}
					goto IL_045e;
				case 8:
					num2 ^= ((ZoneGloryMemorySlotMemberDetailMsg)(this)).FavorLevel.GetHashCode();
					goto IL_0355;
				case 4:
					num2 = ExprUtility.Xor((num2), (((ZoneGloryMemorySlotMemberDetailMsg)(this)).BattleSkillType.GetHashCode()));
					goto IL_01bc;
				case 28:
					num2 ^= ((ZoneGloryMemorySlotMemberDetailMsg)(this)).FormInTeam.GetHashCode();
					goto IL_01ea;
				case 16:
					if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).LikeToOwner != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0154;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					num2 ^= ((ZoneGloryMemorySlotMemberDetailMsg)(this)).BattleSkillId.GetHashCode();
					goto IL_0134;
				case 22:
					num2 = ExprUtility.Xor((num2), (((ZoneGloryMemorySlotMemberDetailMsg)(this)).Pressure.GetHashCode()));
					goto IL_0417;
				case 15:
					if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).DancePerformance != 0)
					{
						num = 24;
						continue;
					}
					goto IL_02b6;
				case 27:
					num2 ^= ((ZoneGloryMemorySlotMemberDetailMsg)(this)).Vtype.GetHashCode();
					goto IL_02f9;
				case 1:
					if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).Pressure != 0)
					{
						num = 22;
						continue;
					}
					goto IL_0417;
				case 10:
					num2 = ExprUtility.Xor((num2), (((ZoneGloryMemorySlotMemberDetailMsg)(this)).IpId.GetHashCode()));
					goto IL_01f5;
				case 29:
					if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).ShowPos != 0)
					{
						num = 6;
						continue;
					}
					goto IL_01c7;
				case 19:
					num2 ^= ((ZoneGloryMemorySlotMemberDetailMsg)(this)).IsChampionColor.GetHashCode();
					goto IL_0360;
				default:
					num2 = 1;
					if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).IpId != 0)
					{
						num = 10;
						continue;
					}
					goto IL_01f5;
				case 21:
					if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).IsChampionColor)
					{
						num = 19;
						continue;
					}
					goto IL_0360;
				case 20:
					if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).BattleSkillId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0134;
				case 14:
					num2 ^= ((ZoneGloryMemorySlotMemberDetailMsg)(this)).OverPressureTimes.GetHashCode();
					goto IL_045e;
				case 11:
					num2 ^= ((ZoneGloryMemorySlotMemberDetailMsg)(this)).IsLeader.GetHashCode();
					goto IL_042d;
				case 24:
					num2 ^= ((ZoneGloryMemorySlotMemberDetailMsg)(this)).DancePerformance.GetHashCode();
					goto IL_02b6;
				case 13:
					num2 ^= ((ZoneGloryMemorySlotMemberDetailMsg)(this)).StarLevel.GetHashCode();
					goto IL_0200;
				case 9:
					num2 ^= ((ZoneGloryMemorySlotMemberDetailMsg)(this)).LikeToOwner.GetHashCode();
					goto IL_0154;
				case 6:
					num2 ^= ((ZoneGloryMemorySlotMemberDetailMsg)(this)).ShowPos.GetHashCode();
					goto IL_01c7;
				case 5:
					{
						if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).IsLeader)
						{
							num = 11;
							continue;
						}
						goto IL_042d;
					}
					IL_01ea:
					num = 16;
					continue;
					IL_042d:
					num = 21;
					continue;
					IL_0355:
					num = 7;
					continue;
					IL_0360:
					num = 17;
					continue;
					IL_01c7:
					num = 5;
					continue;
					IL_01f5:
					num = 1;
					continue;
					IL_01bc:
					num = 23;
					continue;
					IL_02b6:
					num = 18;
					continue;
					IL_0417:
					num = 25;
					continue;
					IL_0134:
					num = 15;
					continue;
					IL_0154:
					num = 3;
					continue;
					IL_0200:
					num = 29;
					continue;
					IL_045e:
					num = 26;
					continue;
					IL_02f9:
					num = 20;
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
						goto __obf_state_904_default;
			__obf_state_904_26:
				if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).LikeToOwner != 0)
				{
					goto __obf_state_904_28;
				}
				goto IL_0474;
			__obf_state_904_20:
				if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).DancePerformance != 0)
				{
					goto __obf_state_904_15;
				}
				goto IL_0339;
			__obf_state_904_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySlotMemberDetailMsg)(this)).FormInTeam));
				goto IL_00c9;
			__obf_state_904_5:
				if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).BattleSkillType != 0)
				{
					goto __obf_state_904_14;
				}
				goto IL_036b;
			__obf_state_904_27:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySlotMemberDetailMsg)(this)).Vtype));
				goto IL_030e;
			__obf_state_904_28:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySlotMemberDetailMsg)(this)).LikeToOwner));
				goto IL_0474;
			__obf_state_904_25:
				if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).OverPressureTimes != 0)
				{
					goto __obf_state_904_22;
				}
				goto IL_01c2;
			__obf_state_904_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySlotMemberDetailMsg)(this)).IpId));
				goto IL_0513;
			__obf_state_904_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneGloryMemorySlotMemberDetailMsg)(this)).IsChampionColor ? ((byte)1) : ((byte)0))) != 0);
				goto IL_054f;
			__obf_state_904_1:
				if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).FavorLevel != 0)
				{
					goto __obf_state_904_9;
				}
				goto IL_00fc;
			__obf_state_904_7:
				if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).IsChampionColor)
				{
					goto __obf_state_904_10;
				}
				goto IL_054f;
			__obf_state_904_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySlotMemberDetailMsg)(this)).ShowPos));
				goto IL_0469;
			__obf_state_904_6:
				((RepeatedField<IntKV>)(attrList_)).WriteTo(ref output, (FieldCodec<IntKV>)(_repeated_attrList_codec));
				((RepeatedField<IntKV>)(specialList_)).WriteTo(ref output, (FieldCodec<IntKV>)(_repeated_specialList_codec));
				((RepeatedField<ZoneGloryMemoryCharacterLikeInfoMsg>)(likeToCharacterList_)).WriteTo(ref output, (FieldCodec<ZoneGloryMemoryCharacterLikeInfoMsg>)(_repeated_likeToCharacterList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_904_21;
				}
				return;
			__obf_state_904_2:
				if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).FormInTeam != 0)
				{
					goto __obf_state_904_8;
				}
				goto IL_00c9;
			__obf_state_904_24:
				if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).Vtype != 0)
				{
					goto __obf_state_904_27;
				}
				goto IL_030e;
			__obf_state_904_default:
				if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).IpId != 0)
				{
					goto __obf_state_904_13;
				}
				goto IL_0513;
			__obf_state_904_21:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_904_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySlotMemberDetailMsg)(this)).OverPressureTimes));
				goto IL_01c2;
			__obf_state_904_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySlotMemberDetailMsg)(this)).FavorLevel));
				goto IL_00fc;
			__obf_state_904_19:
				if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).BattleSkillId != 0)
				{
					goto __obf_state_904_4;
				}
				goto IL_0155;
			__obf_state_904_16:
				if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).StarLevel != 0)
				{
					goto __obf_state_904_23;
				}
				goto IL_01df;
			__obf_state_904_17:
				if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).IsLeader)
				{
					goto __obf_state_904_12;
				}
				goto IL_032e;
			__obf_state_904_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneGloryMemorySlotMemberDetailMsg)(this)).IsLeader ? ((byte)1) : ((byte)0))) != 0);
				goto IL_032e;
			__obf_state_904_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySlotMemberDetailMsg)(this)).Pressure));
				goto IL_0094;
			__obf_state_904_18:
				if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).ShowPos != 0)
				{
					goto __obf_state_904_3;
				}
				goto IL_0469;
			__obf_state_904_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySlotMemberDetailMsg)(this)).StarLevel));
				goto IL_01df;
			__obf_state_904_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySlotMemberDetailMsg)(this)).BattleSkillId));
				goto IL_0155;
			__obf_state_904_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySlotMemberDetailMsg)(this)).DancePerformance));
				goto IL_0339;
			__obf_state_904_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(112))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySlotMemberDetailMsg)(this)).BattleSkillType));
				goto IL_036b;
			__obf_state_904_0:
				{
					if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).Pressure != 0)
					{
						goto __obf_state_904_11;
					}
					goto IL_0094;
				}
			IL_01c2:
				goto __obf_state_904_16;
			IL_0094:
				goto __obf_state_904_25;
			IL_032e:
				goto __obf_state_904_7;
			IL_030e:
				goto __obf_state_904_19;
			IL_01df:
				goto __obf_state_904_18;
			IL_0155:
				goto __obf_state_904_20;
			IL_036b:
				goto __obf_state_904_6;
			IL_00c9:
				goto __obf_state_904_26;
			IL_0469:
				goto __obf_state_904_17;
			IL_0474:
				goto __obf_state_904_1;
			IL_00fc:
				goto __obf_state_904_24;
			IL_054f:
				goto __obf_state_904_2;
			IL_0513:
				goto __obf_state_904_0;
			IL_0339:
				goto __obf_state_904_5;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).IsChampionColor)
					{
						num = 13;
						continue;
					}
					goto IL_04f9;
				case 15:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySlotMemberDetailMsg)(this)).DancePerformance));
					goto IL_051a;
				case 21:
					if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).FavorLevel != 0)
					{
						num = 23;
						continue;
					}
					goto IL_04e3;
				case 27:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySlotMemberDetailMsg)(this)).Vtype))));
					goto IL_0127;
				case 0:
					if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).OverPressureTimes != 0)
					{
						num = 19;
						continue;
					}
					goto IL_050f;
				case 13:
					num2 += 2;
					goto IL_04f9;
				case 1:
					if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).Vtype != 0)
					{
						num = 27;
						continue;
					}
					goto IL_0127;
				case 29:
					if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).StarLevel != 0)
					{
						num = 22;
						continue;
					}
					goto IL_0545;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySlotMemberDetailMsg)(this)).BattleSkillId));
					goto IL_0089;
				case 24:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySlotMemberDetailMsg)(this)).ShowPos))));
					goto IL_0419;
				case 16:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySlotMemberDetailMsg)(this)).FormInTeam));
					goto IL_047c;
				case 22:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySlotMemberDetailMsg)(this)).StarLevel))));
					goto IL_0545;
				case 4:
					if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).LikeToOwner != 0)
					{
						num = 5;
						continue;
					}
					goto IL_009f;
				case 20:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySlotMemberDetailMsg)(this)).LikeToOwner))));
					goto IL_009f;
				case 28:
					if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).ShowPos != 0)
					{
						num = 24;
						continue;
					}
					goto IL_0419;
				case 19:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySlotMemberDetailMsg)(this)).OverPressureTimes));
					goto IL_050f;
				case 10:
					if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).FormInTeam != 0)
					{
						num = 16;
						continue;
					}
					goto IL_047c;
				case 18:
					if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).BattleSkillId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0089;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).IpId != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0373;
				case 25:
					num2 += ((RepeatedField<IntKV>)(attrList_)).CalculateSize((FieldCodec<IntKV>)(_repeated_attrList_codec));
					num2 += ((RepeatedField<IntKV>)(specialList_)).CalculateSize((FieldCodec<IntKV>)(_repeated_specialList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneGloryMemoryCharacterLikeInfoMsg>)(likeToCharacterList_)).CalculateSize((FieldCodec<ZoneGloryMemoryCharacterLikeInfoMsg>)(_repeated_likeToCharacterList_codec))));
					if (_unknownFields != null)
					{
						num = 20;
						continue;
					}
					break;
				case 17:
					if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).IsLeader)
					{
						num = 9;
						continue;
					}
					goto IL_04b0;
				case 11:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySlotMemberDetailMsg)(this)).BattleSkillType))))));
					goto IL_0161;
				case 14:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySlotMemberDetailMsg)(this)).IpId));
					goto IL_0373;
				case 6:
					if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).BattleSkillType != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0161;
				case 9:
					num2 += 2;
					goto IL_04b0;
				case 7:
					if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).DancePerformance != 0)
					{
						num = 15;
						continue;
					}
					goto IL_051a;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySlotMemberDetailMsg)(this)).Pressure));
					goto IL_0094;
				case 23:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySlotMemberDetailMsg)(this)).FavorLevel));
					goto IL_04e3;
				case 26:
					{
						if (((ZoneGloryMemorySlotMemberDetailMsg)(this)).Pressure != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0094;
					}
					IL_051a:
					num = 6;
					continue;
					IL_0094:
					num = 0;
					continue;
					IL_0161:
					num = 25;
					continue;
					IL_04b0:
					num = 12;
					continue;
					IL_050f:
					num = 29;
					continue;
					IL_0373:
					num = 26;
					continue;
					IL_0127:
					num = 18;
					continue;
					IL_04f9:
					num = 10;
					continue;
					IL_04e3:
					num = 1;
					continue;
					IL_009f:
					num = 21;
					continue;
					IL_047c:
					num = 4;
					continue;
					IL_0419:
					num = 17;
					continue;
					IL_0089:
					num = 7;
					continue;
					IL_0545:
					num = 28;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGloryMemorySlotMemberDetailMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_905_default;
			__obf_state_905_28:
				if (((ZoneGloryMemorySlotMemberDetailMsg)(other)).LikeToOwner != 0)
				{
					goto __obf_state_905_12;
				}
				goto IL_03f4;
			__obf_state_905_4:
				((ZoneGloryMemorySlotMemberDetailMsg)(this)).FavorLevel = (((ZoneGloryMemorySlotMemberDetailMsg)(other)).FavorLevel);
				goto IL_01d3;
			__obf_state_905_11:
				((ZoneGloryMemorySlotMemberDetailMsg)(this)).Pressure = (((ZoneGloryMemorySlotMemberDetailMsg)(other)).Pressure);
				goto IL_0300;
			__obf_state_905_15:
				((ZoneGloryMemorySlotMemberDetailMsg)(this)).BattleSkillId = (((ZoneGloryMemorySlotMemberDetailMsg)(other)).BattleSkillId);
				goto IL_0172;
			__obf_state_905_17:
				((ZoneGloryMemorySlotMemberDetailMsg)(this)).IpId = (((ZoneGloryMemorySlotMemberDetailMsg)(other)).IpId);
				goto IL_022f;
			__obf_state_905_0:
				if (((ZoneGloryMemorySlotMemberDetailMsg)(other)).FavorLevel != 0)
				{
					goto __obf_state_905_4;
				}
				goto IL_01d3;
			__obf_state_905_12:
				((ZoneGloryMemorySlotMemberDetailMsg)(this)).LikeToOwner = (((ZoneGloryMemorySlotMemberDetailMsg)(other)).LikeToOwner);
				goto IL_03f4;
			__obf_state_905_6:
				((ZoneGloryMemorySlotMemberDetailMsg)(this)).BattleSkillType = (((ZoneGloryMemorySlotMemberDetailMsg)(other)).BattleSkillType);
				goto IL_03bd;
			__obf_state_905_22:
				if (((ZoneGloryMemorySlotMemberDetailMsg)(other)).ShowPos != 0)
				{
					goto __obf_state_905_20;
				}
				goto IL_0101;
			__obf_state_905_9:
				((ZoneGloryMemorySlotMemberDetailMsg)(this)).StarLevel = (((ZoneGloryMemorySlotMemberDetailMsg)(other)).StarLevel);
				goto IL_00d0;
			__obf_state_905_2:
				if (((ZoneGloryMemorySlotMemberDetailMsg)(other)).FormInTeam != 0)
				{
					goto __obf_state_905_21;
				}
				goto IL_03c8;
			__obf_state_905_3:
				if (((ZoneGloryMemorySlotMemberDetailMsg)(other)).Vtype != 0)
				{
					goto __obf_state_905_13;
				}
				goto IL_020f;
			__obf_state_905_18:
				((ZoneGloryMemorySlotMemberDetailMsg)(this)).DancePerformance = (((ZoneGloryMemorySlotMemberDetailMsg)(other)).DancePerformance);
				goto IL_00db;
			__obf_state_905_13:
				((ZoneGloryMemorySlotMemberDetailMsg)(this)).Vtype = (((ZoneGloryMemorySlotMemberDetailMsg)(other)).Vtype);
				goto IL_020f;
			__obf_state_905_21:
				((ZoneGloryMemorySlotMemberDetailMsg)(this)).FormInTeam = (((ZoneGloryMemorySlotMemberDetailMsg)(other)).FormInTeam);
				goto IL_03c8;
			__obf_state_905_27:
				if (((ZoneGloryMemorySlotMemberDetailMsg)(other)).OverPressureTimes != 0)
				{
					goto __obf_state_905_5;
				}
				goto IL_0382;
			__obf_state_905_default:
				if (((ZoneGloryMemorySlotMemberDetailMsg)(other)).IpId != 0)
				{
					goto __obf_state_905_17;
				}
				goto IL_022f;
			__obf_state_905_5:
				((ZoneGloryMemorySlotMemberDetailMsg)(this)).OverPressureTimes = (((ZoneGloryMemorySlotMemberDetailMsg)(other)).OverPressureTimes);
				goto IL_0382;
			__obf_state_905_26:
				if (((ZoneGloryMemorySlotMemberDetailMsg)(other)).IsChampionColor)
				{
					goto __obf_state_905_25;
				}
				goto IL_02da;
			__obf_state_905_24:
				if (((ZoneGloryMemorySlotMemberDetailMsg)(other)).StarLevel != 0)
				{
					goto __obf_state_905_9;
				}
				goto IL_00d0;
			__obf_state_905_19:
				if (((ZoneGloryMemorySlotMemberDetailMsg)(other)).Pressure != 0)
				{
					goto __obf_state_905_11;
				}
				goto IL_0300;
			__obf_state_905_1:
				if (((ZoneGloryMemorySlotMemberDetailMsg)(other)).DancePerformance != 0)
				{
					goto __obf_state_905_18;
				}
				goto IL_00db;
			__obf_state_905_8:
				((ZoneGloryMemorySlotMemberDetailMsg)(this)).IsLeader = ((((ZoneGloryMemorySlotMemberDetailMsg)(other)).IsLeader ? ((byte)1) : ((byte)0))) != 0;
				goto IL_008a;
			__obf_state_905_7:
				if (((ZoneGloryMemorySlotMemberDetailMsg)(other)).IsLeader)
				{
					goto __obf_state_905_8;
				}
				goto IL_008a;
			__obf_state_905_10:
				if (((ZoneGloryMemorySlotMemberDetailMsg)(other)).BattleSkillType != 0)
				{
					goto __obf_state_905_6;
				}
				goto IL_03bd;
			__obf_state_905_20:
				((ZoneGloryMemorySlotMemberDetailMsg)(this)).ShowPos = (((ZoneGloryMemorySlotMemberDetailMsg)(other)).ShowPos);
				goto IL_0101;
			__obf_state_905_25:
				((ZoneGloryMemorySlotMemberDetailMsg)(this)).IsChampionColor = ((((ZoneGloryMemorySlotMemberDetailMsg)(other)).IsChampionColor ? ((byte)1) : ((byte)0))) != 0;
				goto IL_02da;
			__obf_state_905_14:
				if (((ZoneGloryMemorySlotMemberDetailMsg)(other)).BattleSkillId != 0)
				{
					goto __obf_state_905_15;
				}
				goto IL_0172;
			__obf_state_905_23:
				{
					((RepeatedField<IntKV>)(attrList_)).Add((IEnumerable<IntKV>)(other.attrList_));
					((RepeatedField<IntKV>)(specialList_)).Add((IEnumerable<IntKV>)(other.specialList_));
					((RepeatedField<ZoneGloryMemoryCharacterLikeInfoMsg>)(likeToCharacterList_)).Add((IEnumerable<ZoneGloryMemoryCharacterLikeInfoMsg>)(other.likeToCharacterList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_03f4:
				goto __obf_state_905_0;
			IL_008a:
				goto __obf_state_905_26;
			IL_022f:
				goto __obf_state_905_19;
			IL_0172:
				goto __obf_state_905_1;
			IL_02da:
				goto __obf_state_905_2;
			IL_0300:
				goto __obf_state_905_27;
			IL_0382:
				goto __obf_state_905_24;
			IL_00db:
				goto __obf_state_905_10;
			IL_020f:
				goto __obf_state_905_14;
			IL_01d3:
				goto __obf_state_905_3;
			IL_03c8:
				goto __obf_state_905_28;
			IL_00d0:
				goto __obf_state_905_22;
			IL_0101:
				goto __obf_state_905_7;
			IL_03bd:
				goto __obf_state_905_23;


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
				int num = 40;
				while (true)
				{
					switch (num)
					{
					case 19:
						num = ((num2 <= (uint)(112)) ? 41 : 6);
						continue;
					case 13:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_05bf;
						}
						num = 0;
						continue;
					case 21:
						((RepeatedField<IntKV>)(specialList_)).AddEntriesFrom(ref input, (FieldCodec<IntKV>)(_repeated_specialList_codec));
						break;
					case 24:
						((ZoneGloryMemorySlotMemberDetailMsg)(this)).FormInTeam = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 33:
						if (num2 != (uint)(537900291 ^ 0x200FB563))
						{
							goto IL_05bf;
						}
						num = 11;
						continue;
					case 42:
						((ZoneGloryMemorySlotMemberDetailMsg)(this)).Vtype = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 != (uint)56) ? 3 : 36);
						continue;
					case 8:
						((ZoneGloryMemorySlotMemberDetailMsg)(this)).ShowPos = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 22:
						if (num2 != (uint)16)
						{
							goto IL_05bf;
						}
						num = 12;
						continue;
					case 6:
						num = ((num2 != (uint)170) ? 5 : 16);
						continue;
					case 3:
						if (num2 != (uint)64)
						{
							goto IL_05bf;
						}
						num = 24;
						continue;
					case 18:
						((ZoneGloryMemorySlotMemberDetailMsg)(this)).LikeToOwner = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 == (uint)(178)) ? 21 : 25);
						continue;
					case 7:
						((ZoneGloryMemorySlotMemberDetailMsg)(this)).BattleSkillType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 27:
						((RepeatedField<ZoneGloryMemoryCharacterLikeInfoMsg>)(likeToCharacterList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneGloryMemoryCharacterLikeInfoMsg>)(_repeated_likeToCharacterList_codec));
						break;
					case 0:
						((ZoneGloryMemorySlotMemberDetailMsg)(this)).IsLeader = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 15:
						num = ((num2 == (uint)8) ? 10 : 22);
						continue;
					case 28:
						num = ((num2 != (uint)(24)) ? 20 : 1);
						continue;
					case 34:
						num = ((num2 <= (uint)(2107430259 ^ 0x7D9CD543)) ? 38 : 2);
						continue;
					case 23:
						if (num2 == (uint)80)
						{
							num = 31;
							continue;
						}
						goto IL_05bf;
					default:
						num = ((num2 <= (uint)64) ? 29 : 9);
						continue;
					case 10:
						((ZoneGloryMemorySlotMemberDetailMsg)(this)).IpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 31:
						((ZoneGloryMemorySlotMemberDetailMsg)(this)).FavorLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 41:
						num = ((num2 == (uint)104) ? 37 : 4);
						continue;
					case 37:
						((ZoneGloryMemorySlotMemberDetailMsg)(this)).DancePerformance = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 26:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 40:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 35;
						continue;
					case 9:
						num = ((num2 > (uint)(537900291 ^ 0x200FB563)) ? 19 : 30);
						continue;
					case 32:
						num = ((num2 == (uint)72) ? 18 : 23);
						continue;
					case 25:
						if (num2 != (uint)186)
						{
							goto IL_05bf;
						}
						num = 27;
						continue;
					case 16:
						((RepeatedField<IntKV>)(attrList_)).AddEntriesFrom(ref input, (FieldCodec<IntKV>)(_repeated_attrList_codec));
						break;
					case 17:
						num = ((num2 <= (uint)16) ? 15 : 28);
						continue;
					case 39:
						num = ((num2 != (uint)ExprUtility.Add((-1630708005), (1630708093))) ? 33 : 42);
						continue;
					case 36:
						((ZoneGloryMemorySlotMemberDetailMsg)(this)).IsChampionColor = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 30:
						num = ((num2 <= (uint)80) ? 32 : 39);
						continue;
					case 1:
						((ZoneGloryMemorySlotMemberDetailMsg)(this)).OverPressureTimes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((ZoneGloryMemorySlotMemberDetailMsg)(this)).BattleSkillId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 38:
						num = ((num2 != (uint)(40)) ? 13 : 8);
						continue;
					case 4:
						if (num2 != (uint)(112))
						{
							goto IL_05bf;
						}
						num = 7;
						continue;
					case 29:
						num = ((num2 <= (uint)32) ? 17 : 34);
						continue;
					case 14:
						((ZoneGloryMemorySlotMemberDetailMsg)(this)).StarLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						if (num2 != (uint)32)
						{
							goto IL_05bf;
						}
						num = 14;
						continue;
					case 12:
						{
							((ZoneGloryMemorySlotMemberDetailMsg)(this)).Pressure = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_05bf:
						num = 26;
						continue;
					}
					break;
				}
			}
		}
	}
}
