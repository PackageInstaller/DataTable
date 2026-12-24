namespace Vcm.Protocol
{
	public sealed class PlayerVtuberIpCharacterBriefInfoMsg : IMessage<PlayerVtuberIpCharacterBriefInfoMsg>, IMessage, IEquatable<PlayerVtuberIpCharacterBriefInfoMsg>, IDeepCloneable<PlayerVtuberIpCharacterBriefInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PlayerVtuberIpCharacterBriefInfoMsg> _parser = new MessageParser<PlayerVtuberIpCharacterBriefInfoMsg>(() => new PlayerVtuberIpCharacterBriefInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int VtuberIpIdFieldNumber = 1;

		private int vtuberIpId_;

		public const int UnlockStatusFieldNumber = 2;

		private int unlockStatus_;

		public const int CurrentStoryIdFieldNumber = 3;

		private int currentStoryId_;

		public const int CurrentBattleIdFieldNumber = 4;

		private int currentBattleId_;

		public const int FavorabilityExpFieldNumber = 5;

		private int favorabilityExp_;

		public const int StarLevelFieldNumber = 6;

		private int starLevel_;

		public const int FavorabilityLevelFieldNumber = 7;

		private int favorabilityLevel_;

		public const int PendantUnlockedFieldNumber = 8;

		private bool pendantUnlocked_;

		public const int NextFavorabilityLevelExpFieldNumber = 9;

		private int nextFavorabilityLevelExp_;

		public const int PersonalRpFieldNumber = 10;

		private int personalRp_;

		[DebuggerNonUserCode]
		public static MessageParser<PlayerVtuberIpCharacterBriefInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[94];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PlayerVtuberIpCharacterBriefInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public int VtuberIpId
		{
			get
			{
				return vtuberIpId_;
			}
			set
			{
				vtuberIpId_ = value;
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
		public int CurrentStoryId
		{
			get
			{
				return currentStoryId_;
			}
			set
			{
				currentStoryId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CurrentBattleId
		{
			get
			{
				return currentBattleId_;
			}
			set
			{
				currentBattleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FavorabilityExp
		{
			get
			{
				return favorabilityExp_;
			}
			set
			{
				favorabilityExp_ = value;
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
		public int FavorabilityLevel
		{
			get
			{
				return favorabilityLevel_;
			}
			set
			{
				favorabilityLevel_ = value;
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
		public int NextFavorabilityLevelExp
		{
			get
			{
				return nextFavorabilityLevelExp_;
			}
			set
			{
				nextFavorabilityLevelExp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PersonalRp
		{
			get
			{
				return personalRp_;
			}
			set
			{
				personalRp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PlayerVtuberIpCharacterBriefInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public PlayerVtuberIpCharacterBriefInfoMsg(PlayerVtuberIpCharacterBriefInfoMsg other)
			: this()
		{
			vtuberIpId_ = other.vtuberIpId_;
			unlockStatus_ = other.unlockStatus_;
			currentStoryId_ = other.currentStoryId_;
			currentBattleId_ = other.currentBattleId_;
			favorabilityExp_ = other.favorabilityExp_;
			starLevel_ = other.starLevel_;
			favorabilityLevel_ = other.favorabilityLevel_;
			pendantUnlocked_ = other.pendantUnlocked_;
			nextFavorabilityLevelExp_ = other.nextFavorabilityLevelExp_;
			personalRp_ = other.personalRp_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PlayerVtuberIpCharacterBriefInfoMsg Clone()
		{
			return new PlayerVtuberIpCharacterBriefInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PlayerVtuberIpCharacterBriefInfoMsg)(this)).Equals((PlayerVtuberIpCharacterBriefInfoMsg)(other as PlayerVtuberIpCharacterBriefInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(PlayerVtuberIpCharacterBriefInfoMsg other)
		{
			int num = ((other == null) ? 5 : 16);
			while (true)
			{
				switch (num)
				{
				case 19:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 21:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 8:
					num = ((((PlayerVtuberIpCharacterBriefInfoMsg)(this)).StarLevel != ((PlayerVtuberIpCharacterBriefInfoMsg)(other)).StarLevel) ? 21 : 18);
					break;
				case 4:
					return (byte)(1) != 0;
				case 6:
					num = ((((PlayerVtuberIpCharacterBriefInfoMsg)(this)).UnlockStatus == ((PlayerVtuberIpCharacterBriefInfoMsg)(other)).UnlockStatus) ? 22 : 9);
					break;
				case 16:
					num = ((other != this) ? 3 : 4);
					break;
				case 7:
					return (byte)(0) != 0;
				case 15:
					return (byte)(0) != 0;
				case 1:
					num = ((((PlayerVtuberIpCharacterBriefInfoMsg)(this)).CurrentBattleId == ((PlayerVtuberIpCharacterBriefInfoMsg)(other)).CurrentBattleId) ? 13 : 12);
					break;
				case 22:
					num = ((((PlayerVtuberIpCharacterBriefInfoMsg)(this)).CurrentStoryId != ((PlayerVtuberIpCharacterBriefInfoMsg)(other)).CurrentStoryId) ? 7 : 1);
					break;
				case 13:
					num = ((((PlayerVtuberIpCharacterBriefInfoMsg)(this)).FavorabilityExp == ((PlayerVtuberIpCharacterBriefInfoMsg)(other)).FavorabilityExp) ? 8 : 2);
					break;
				case 0:
					return (byte)(0) != 0;
				case 12:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 20:
					num = ((((PlayerVtuberIpCharacterBriefInfoMsg)(this)).NextFavorabilityLevelExp != ((PlayerVtuberIpCharacterBriefInfoMsg)(other)).NextFavorabilityLevelExp) ? 19 : 23);
					break;
				case 23:
					num = ((((PlayerVtuberIpCharacterBriefInfoMsg)(this)).PersonalRp != ((PlayerVtuberIpCharacterBriefInfoMsg)(other)).PersonalRp) ? 15 : 17);
					break;
				case 3:
					num = ((((PlayerVtuberIpCharacterBriefInfoMsg)(this)).VtuberIpId != ((PlayerVtuberIpCharacterBriefInfoMsg)(other)).VtuberIpId) ? 0 : 6);
					break;
				case 2:
					return (byte)(0) != 0;
				case 14:
					num = ((((PlayerVtuberIpCharacterBriefInfoMsg)(this)).PendantUnlocked == ((PlayerVtuberIpCharacterBriefInfoMsg)(other)).PendantUnlocked) ? 20 : 10);
					break;
				case 18:
					num = ((((PlayerVtuberIpCharacterBriefInfoMsg)(this)).FavorabilityLevel == ((PlayerVtuberIpCharacterBriefInfoMsg)(other)).FavorabilityLevel) ? 14 : 11);
					break;
				case 11:
					return (byte)(0) != 0;
				case 17:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 17;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 ^= ((PlayerVtuberIpCharacterBriefInfoMsg)(this)).CurrentBattleId.GetHashCode();
					goto IL_02e5;
				case 16:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					if (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).UnlockStatus != 0)
					{
						num = 10;
						continue;
					}
					goto IL_015e;
				case 12:
					num2 = ExprUtility.Xor((num2), (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).StarLevel.GetHashCode()));
					goto IL_02a2;
				case 10:
					num2 ^= ((PlayerVtuberIpCharacterBriefInfoMsg)(this)).UnlockStatus.GetHashCode();
					goto IL_015e;
				case 11:
					if (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).PendantUnlocked)
					{
						num = 14;
						continue;
					}
					goto IL_00b7;
				case 18:
					num2 ^= ((PlayerVtuberIpCharacterBriefInfoMsg)(this)).VtuberIpId.GetHashCode();
					goto IL_0234;
				case 7:
					num2 ^= ((PlayerVtuberIpCharacterBriefInfoMsg)(this)).NextFavorabilityLevelExp.GetHashCode();
					goto IL_02fb;
				case 9:
					if (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).FavorabilityExp != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0201;
				case 1:
					num2 ^= ((PlayerVtuberIpCharacterBriefInfoMsg)(this)).CurrentStoryId.GetHashCode();
					goto IL_0169;
				case 6:
					if (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).CurrentBattleId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_02e5;
				case 15:
					num2 ^= ((PlayerVtuberIpCharacterBriefInfoMsg)(this)).FavorabilityExp.GetHashCode();
					goto IL_0201;
				case 14:
					num2 ^= ((PlayerVtuberIpCharacterBriefInfoMsg)(this)).PendantUnlocked.GetHashCode();
					goto IL_00b7;
				case 21:
					if (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).FavorabilityLevel != 0)
					{
						num = 8;
						continue;
					}
					goto IL_02f0;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 19:
					num2 ^= ((PlayerVtuberIpCharacterBriefInfoMsg)(this)).PersonalRp.GetHashCode();
					goto IL_0079;
				case 20:
					if (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).CurrentStoryId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0169;
				case 2:
					if (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).NextFavorabilityLevelExp != 0)
					{
						num = 7;
						continue;
					}
					goto IL_02fb;
				case 3:
					if (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).PersonalRp != 0)
					{
						num = 19;
						continue;
					}
					goto IL_0079;
				case 8:
					num2 ^= ((PlayerVtuberIpCharacterBriefInfoMsg)(this)).FavorabilityLevel.GetHashCode();
					goto IL_02f0;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).VtuberIpId != 0)
					{
						num = 18;
						continue;
					}
					goto IL_0234;
				case 13:
					{
						if (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).StarLevel != 0)
						{
							num = 12;
							continue;
						}
						goto IL_02a2;
					}
					IL_00b7:
					num = 2;
					continue;
					IL_02a2:
					num = 21;
					continue;
					IL_0079:
					num = 16;
					continue;
					IL_02f0:
					num = 11;
					continue;
					IL_015e:
					num = 20;
					continue;
					IL_0169:
					num = 6;
					continue;
					IL_0201:
					num = 13;
					continue;
					IL_02fb:
					num = 3;
					continue;
					IL_0234:
					num = 4;
					continue;
					IL_02e5:
					num = 9;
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
						goto __obf_state_193_default;
			__obf_state_193_5:
				if (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).CurrentStoryId != 0)
				{
					goto __obf_state_193_11;
				}
				goto IL_015f;
			__obf_state_193_3:
				if (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).FavorabilityExp != 0)
				{
					goto __obf_state_193_15;
				}
				goto IL_018b;
			__obf_state_193_20:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberIpCharacterBriefInfoMsg)(this)).StarLevel));
				goto IL_00e8;
			__obf_state_193_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberIpCharacterBriefInfoMsg)(this)).FavorabilityExp));
				goto IL_018b;
			__obf_state_193_18:
				if (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).UnlockStatus != 0)
				{
					goto __obf_state_193_4;
				}
				goto IL_026c;
			__obf_state_193_14:
				if (_unknownFields != null)
				{
					goto __obf_state_193_16;
				}
				return;
			__obf_state_193_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberIpCharacterBriefInfoMsg)(this)).VtuberIpId));
				goto IL_03bc;
			__obf_state_193_16:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_193_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberIpCharacterBriefInfoMsg)(this)).UnlockStatus));
				goto IL_026c;
			__obf_state_193_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberIpCharacterBriefInfoMsg)(this)).PersonalRp));
				goto IL_03c7;
			__obf_state_193_default:
				if (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).VtuberIpId != 0)
				{
					goto __obf_state_193_8;
				}
				goto IL_03bc;
			__obf_state_193_9:
				if (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).PersonalRp != 0)
				{
					goto __obf_state_193_2;
				}
				goto IL_03c7;
			__obf_state_193_0:
				if (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).PendantUnlocked)
				{
					goto __obf_state_193_12;
				}
				goto IL_031d;
			__obf_state_193_10:
				if (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).StarLevel != 0)
				{
					goto __obf_state_193_20;
				}
				goto IL_00e8;
			__obf_state_193_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberIpCharacterBriefInfoMsg)(this)).NextFavorabilityLevelExp));
				goto IL_0133;
			__obf_state_193_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberIpCharacterBriefInfoMsg)(this)).CurrentStoryId));
				goto IL_015f;
			__obf_state_193_17:
				if (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).CurrentBattleId != 0)
				{
					goto __obf_state_193_19;
				}
				goto IL_013e;
			__obf_state_193_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberIpCharacterBriefInfoMsg)(this)).CurrentBattleId));
				goto IL_013e;
			__obf_state_193_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((PlayerVtuberIpCharacterBriefInfoMsg)(this)).PendantUnlocked ? ((byte)1) : ((byte)0))) != 0);
				goto IL_031d;
			__obf_state_193_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerVtuberIpCharacterBriefInfoMsg)(this)).FavorabilityLevel));
				goto IL_00dd;
			__obf_state_193_13:
				if (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).FavorabilityLevel != 0)
				{
					goto __obf_state_193_6;
				}
				goto IL_00dd;
			__obf_state_193_7:
				{
					if (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).NextFavorabilityLevelExp != 0)
					{
						goto __obf_state_193_1;
					}
					goto IL_0133;
				}
			IL_026c:
				goto __obf_state_193_5;
			IL_00dd:
				goto __obf_state_193_0;
			IL_013e:
				goto __obf_state_193_3;
			IL_0133:
				goto __obf_state_193_9;
			IL_00e8:
				goto __obf_state_193_13;
			IL_031d:
				goto __obf_state_193_7;
			IL_015f:
				goto __obf_state_193_17;
			IL_03c7:
				goto __obf_state_193_14;
			IL_03bc:
				goto __obf_state_193_18;
			IL_018b:
				goto __obf_state_193_10;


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
				case 18:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 12:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberIpCharacterBriefInfoMsg)(this)).CurrentBattleId))));
					goto IL_02ce;
				case 11:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_0337;
				case 10:
					if (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).FavorabilityExp != 0)
					{
						num = 14;
						continue;
					}
					goto IL_014d;
				case 14:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberIpCharacterBriefInfoMsg)(this)).FavorabilityExp));
					goto IL_014d;
				case 21:
					if (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).CurrentStoryId != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0158;
				case 5:
					if (_unknownFields != null)
					{
						num = 18;
						continue;
					}
					break;
				case 19:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((PlayerVtuberIpCharacterBriefInfoMsg)(this)).UnlockStatus))))));
					goto IL_03ee;
				case 9:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberIpCharacterBriefInfoMsg)(this)).FavorabilityLevel))));
					goto IL_0242;
				case 8:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberIpCharacterBriefInfoMsg)(this)).VtuberIpId));
					goto IL_017e;
				case 3:
					if (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).CurrentBattleId != 0)
					{
						num = 12;
						continue;
					}
					goto IL_02ce;
				case 17:
					if (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).UnlockStatus != 0)
					{
						num = 19;
						continue;
					}
					goto IL_03ee;
				case 16:
					if (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).PendantUnlocked)
					{
						num = 11;
						continue;
					}
					goto IL_0337;
				case 13:
					if (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).StarLevel != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0163;
				case 20:
					if (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).FavorabilityLevel != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0242;
				case 15:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberIpCharacterBriefInfoMsg)(this)).CurrentStoryId))));
					goto IL_0158;
				default:
					num2 = 0;
					if (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).VtuberIpId != 0)
					{
						num = 8;
						continue;
					}
					goto IL_017e;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberIpCharacterBriefInfoMsg)(this)).PersonalRp));
					goto IL_0205;
				case 6:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberIpCharacterBriefInfoMsg)(this)).StarLevel))));
					goto IL_0163;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PlayerVtuberIpCharacterBriefInfoMsg)(this)).NextFavorabilityLevelExp));
					goto IL_0286;
				case 7:
					if (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).PersonalRp != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0205;
				case 4:
					{
						if (((PlayerVtuberIpCharacterBriefInfoMsg)(this)).NextFavorabilityLevelExp != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0286;
					}
					IL_02ce:
					num = 10;
					continue;
					IL_0158:
					num = 3;
					continue;
					IL_0286:
					num = 7;
					continue;
					IL_0205:
					num = 5;
					continue;
					IL_0163:
					num = 20;
					continue;
					IL_014d:
					num = 13;
					continue;
					IL_0337:
					num = 4;
					continue;
					IL_017e:
					num = 17;
					continue;
					IL_0242:
					num = 16;
					continue;
					IL_03ee:
					num = 21;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PlayerVtuberIpCharacterBriefInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_194_default;
			__obf_state_194_17:
				((PlayerVtuberIpCharacterBriefInfoMsg)(this)).StarLevel = (((PlayerVtuberIpCharacterBriefInfoMsg)(other)).StarLevel);
				goto IL_00d9;
			__obf_state_194_18:
				if (((PlayerVtuberIpCharacterBriefInfoMsg)(other)).NextFavorabilityLevelExp != 0)
				{
					goto __obf_state_194_8;
				}
				goto IL_02c3;
			__obf_state_194_19:
				if (((PlayerVtuberIpCharacterBriefInfoMsg)(other)).StarLevel != 0)
				{
					goto __obf_state_194_17;
				}
				goto IL_00d9;
			__obf_state_194_default:
				if (((PlayerVtuberIpCharacterBriefInfoMsg)(other)).VtuberIpId != 0)
				{
					goto __obf_state_194_6;
				}
				goto IL_01e6;
			__obf_state_194_16:
				if (((PlayerVtuberIpCharacterBriefInfoMsg)(other)).FavorabilityLevel != 0)
				{
					goto __obf_state_194_0;
				}
				goto IL_00ef;
			__obf_state_194_6:
				((PlayerVtuberIpCharacterBriefInfoMsg)(this)).VtuberIpId = (((PlayerVtuberIpCharacterBriefInfoMsg)(other)).VtuberIpId);
				goto IL_01e6;
			__obf_state_194_2:
				((PlayerVtuberIpCharacterBriefInfoMsg)(this)).PersonalRp = (((PlayerVtuberIpCharacterBriefInfoMsg)(other)).PersonalRp);
				goto IL_0092;
			__obf_state_194_1:
				if (((PlayerVtuberIpCharacterBriefInfoMsg)(other)).PersonalRp != 0)
				{
					goto __obf_state_194_2;
				}
				goto IL_0092;
			__obf_state_194_20:
				if (((PlayerVtuberIpCharacterBriefInfoMsg)(other)).FavorabilityExp != 0)
				{
					goto __obf_state_194_3;
				}
				goto IL_013d;
			__obf_state_194_4:
				((PlayerVtuberIpCharacterBriefInfoMsg)(this)).UnlockStatus = (((PlayerVtuberIpCharacterBriefInfoMsg)(other)).UnlockStatus);
				goto IL_0153;
			__obf_state_194_0:
				((PlayerVtuberIpCharacterBriefInfoMsg)(this)).FavorabilityLevel = (((PlayerVtuberIpCharacterBriefInfoMsg)(other)).FavorabilityLevel);
				goto IL_00ef;
			__obf_state_194_13:
				((PlayerVtuberIpCharacterBriefInfoMsg)(this)).CurrentBattleId = (((PlayerVtuberIpCharacterBriefInfoMsg)(other)).CurrentBattleId);
				goto IL_01db;
			__obf_state_194_12:
				if (((PlayerVtuberIpCharacterBriefInfoMsg)(other)).CurrentBattleId != 0)
				{
					goto __obf_state_194_13;
				}
				goto IL_01db;
			__obf_state_194_3:
				((PlayerVtuberIpCharacterBriefInfoMsg)(this)).FavorabilityExp = (((PlayerVtuberIpCharacterBriefInfoMsg)(other)).FavorabilityExp);
				goto IL_013d;
			__obf_state_194_9:
				((PlayerVtuberIpCharacterBriefInfoMsg)(this)).CurrentStoryId = (((PlayerVtuberIpCharacterBriefInfoMsg)(other)).CurrentStoryId);
				goto IL_027a;
			__obf_state_194_8:
				((PlayerVtuberIpCharacterBriefInfoMsg)(this)).NextFavorabilityLevelExp = (((PlayerVtuberIpCharacterBriefInfoMsg)(other)).NextFavorabilityLevelExp);
				goto IL_02c3;
			__obf_state_194_5:
				((PlayerVtuberIpCharacterBriefInfoMsg)(this)).PendantUnlocked = ((((PlayerVtuberIpCharacterBriefInfoMsg)(other)).PendantUnlocked ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0214;
			__obf_state_194_15:
				if (((PlayerVtuberIpCharacterBriefInfoMsg)(other)).PendantUnlocked)
				{
					goto __obf_state_194_5;
				}
				goto IL_0214;
			__obf_state_194_7:
				if (((PlayerVtuberIpCharacterBriefInfoMsg)(other)).CurrentStoryId != 0)
				{
					goto __obf_state_194_9;
				}
				goto IL_027a;
			__obf_state_194_14:
				if (((PlayerVtuberIpCharacterBriefInfoMsg)(other)).UnlockStatus != 0)
				{
					goto __obf_state_194_4;
				}
				goto IL_0153;
			__obf_state_194_11:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_02c3:
				goto __obf_state_194_1;
			IL_01e6:
				goto __obf_state_194_14;
			IL_0214:
				goto __obf_state_194_18;
			IL_027a:
				goto __obf_state_194_12;
			IL_01db:
				goto __obf_state_194_20;
			IL_0153:
				goto __obf_state_194_7;
			IL_013d:
				goto __obf_state_194_19;
			IL_0092:
				goto __obf_state_194_11;
			IL_00d9:
				goto __obf_state_194_16;
			IL_00ef:
				goto __obf_state_194_15;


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
				int num = 10;
				while (true)
				{
					switch (num)
					{
					case 8:
						((PlayerVtuberIpCharacterBriefInfoMsg)(this)).PendantUnlocked = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 24:
						num = ((num2 <= (uint)16) ? 5 : 12);
						continue;
					case 3:
						num = ((num2 == (uint)(2107430259 ^ 0x7D9CD543)) ? 17 : 22);
						continue;
					case 13:
						((PlayerVtuberIpCharacterBriefInfoMsg)(this)).VtuberIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)ExprUtility.Add((878968331), (-878968291))) ? 24 : 18);
						continue;
					case 19:
						if (num2 != (uint)16)
						{
							goto IL_019b;
						}
						num = 1;
						continue;
					case 12:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 11 : 6);
						continue;
					case 16:
						((PlayerVtuberIpCharacterBriefInfoMsg)(this)).PersonalRp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 22:
						if (num2 == (uint)56)
						{
							num = 4;
							continue;
						}
						goto IL_019b;
					case 21:
						if (num2 != (uint)(40))
						{
							goto IL_019b;
						}
						num = 14;
						continue;
					case 14:
						((PlayerVtuberIpCharacterBriefInfoMsg)(this)).FavorabilityExp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((PlayerVtuberIpCharacterBriefInfoMsg)(this)).FavorabilityLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						((PlayerVtuberIpCharacterBriefInfoMsg)(this)).StarLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((PlayerVtuberIpCharacterBriefInfoMsg)(this)).CurrentStoryId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						((PlayerVtuberIpCharacterBriefInfoMsg)(this)).CurrentBattleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 23:
						if (num2 == (uint)80)
						{
							num = 16;
							continue;
						}
						goto IL_019b;
					case 9:
						num = ((num2 == (uint)72) ? 15 : 23);
						continue;
					case 15:
						((PlayerVtuberIpCharacterBriefInfoMsg)(this)).NextFavorabilityLevelExp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((PlayerVtuberIpCharacterBriefInfoMsg)(this)).UnlockStatus = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						num = ((num2 == (uint)32) ? 20 : 21);
						continue;
					case 18:
						num = ((num2 <= (uint)56) ? 3 : 7);
						continue;
					case 5:
						num = ((num2 == (uint)8) ? 13 : 19);
						continue;
					case 7:
						{
							num = ((num2 != (uint)64) ? 9 : 8);
							continue;
						}
						IL_019b:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
