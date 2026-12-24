namespace Vcm.Protocol
{
	public sealed class DungeonParam : IMessage<DungeonParam>, IMessage, IEquatable<DungeonParam>, IDeepCloneable<DungeonParam>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<DungeonParam> _parser = new MessageParser<DungeonParam>(() => new DungeonParam());

		private UnknownFieldSet _unknownFields;

		public const int GameStartTimeFieldNumber = 1;

		private uint gameStartTime_;

		public const int CurRoundFieldNumber = 2;

		private uint curRound_;

		public const int WinGroupFieldNumber = 3;

		private static readonly FieldCodec<int> _repeated_winGroup_codec = FieldCodec.ForInt32(((uint)(26)));

		private readonly RepeatedField<int> winGroup_;

		public const int PlayersFieldNumber = 4;

		private static readonly FieldCodec<FightPlayer> _repeated_players_codec = FieldCodec.ForMessage(((uint)34), (MessageParser<FightPlayer>)(FightPlayer.Parser));

		private readonly RepeatedField<FightPlayer> players_;

		public const int ExtraPlayerInfoFieldNumber = 5;

		private static readonly FieldCodec<DungeonParamExtraPlayerInfo> _repeated_extraPlayerInfo_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-890109571), (890109613))), (MessageParser<DungeonParamExtraPlayerInfo>)(DungeonParamExtraPlayerInfo.Parser));

		private readonly RepeatedField<DungeonParamExtraPlayerInfo> extraPlayerInfo_;

		public const int MonsterPackFieldNumber = 6;

		private ClientMonsterPack monsterPack_;

		public const int SettingFieldNumber = 7;

		private PvpGameSetting setting_;

		public const int ServerWinGroupFieldNumber = 8;

		private int serverWinGroup_;

		public const int LastRoundServerWinGroupFieldNumber = 9;

		private int lastRoundServerWinGroup_;

		public const int EndFrameFieldNumber = 11;

		private int endFrame_;

		[DebuggerNonUserCode]
		public static MessageParser<DungeonParam> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ClientValidCmdReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => DungeonParam.Descriptor;

		[DebuggerNonUserCode]
		public uint GameStartTime
		{
			get
			{
				return gameStartTime_;
			}
			set
			{
				gameStartTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public uint CurRound
		{
			get
			{
				return curRound_;
			}
			set
			{
				curRound_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> WinGroup => winGroup_;

		[DebuggerNonUserCode]
		public RepeatedField<FightPlayer> Players => players_;

		[DebuggerNonUserCode]
		public RepeatedField<DungeonParamExtraPlayerInfo> ExtraPlayerInfo => extraPlayerInfo_;

		[DebuggerNonUserCode]
		public ClientMonsterPack MonsterPack
		{
			get
			{
				return monsterPack_;
			}
			set
			{
				monsterPack_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PvpGameSetting Setting
		{
			get
			{
				return setting_;
			}
			set
			{
				setting_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ServerWinGroup
		{
			get
			{
				return serverWinGroup_;
			}
			set
			{
				serverWinGroup_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LastRoundServerWinGroup
		{
			get
			{
				return lastRoundServerWinGroup_;
			}
			set
			{
				lastRoundServerWinGroup_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int EndFrame
		{
			get
			{
				return endFrame_;
			}
			set
			{
				endFrame_ = value;
			}
		}

		[DebuggerNonUserCode]
		public DungeonParam()
		{
			winGroup_ = new RepeatedField<int>();
			players_ = new RepeatedField<FightPlayer>();
			extraPlayerInfo_ = new RepeatedField<DungeonParamExtraPlayerInfo>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public DungeonParam(DungeonParam other)
		{
			int num = 1;
			DungeonParam dungeonParam5 = default;
			DungeonParam dungeonParam3 = default;
			DungeonParam dungeonParam2 = default;
			object obj2 = default;
			DungeonParam dungeonParam = default;
			object obj = default;
			while (true)
			{
				DungeonParam dungeonParam4;
				object obj3;
				DungeonParam dungeonParam6;
				object obj4;
				switch (num)
				{
				case 4:
					dungeonParam4 = dungeonParam5;
					obj3 = ((ClientMonsterPack)(other.monsterPack_)).Clone();
					goto IL_00fd;
				case 0:
					dungeonParam6 = dungeonParam3;
					obj4 = ((PvpGameSetting)(other.setting_)).Clone();
					goto IL_0124;
				case 5:
					dungeonParam4 = dungeonParam5;
					obj3 = null;
					goto IL_00fd;
				case 6:
					dungeonParam6 = dungeonParam3;
					obj4 = null;
					goto IL_0124;
				case 3:
					dungeonParam2.monsterPack_ = (ClientMonsterPack)obj2;
					if (other.setting_ == null)
					{
						dungeonParam3 = this;
						num = 6;
					}
					else
					{
						dungeonParam3 = this;
						num = 0;
					}
					continue;
				case 2:
					{
						dungeonParam.setting_ = (PvpGameSetting)obj;
						serverWinGroup_ = other.serverWinGroup_;
						lastRoundServerWinGroup_ = other.lastRoundServerWinGroup_;
						endFrame_ = other.endFrame_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00fd:
					obj2 = obj3;
					dungeonParam2 = dungeonParam4;
					num = 3;
					continue;
					IL_0124:
					obj = obj4;
					dungeonParam = dungeonParam6;
					num = 2;
					continue;
				}
				this..ctor();
				gameStartTime_ = other.gameStartTime_;
				curRound_ = other.curRound_;
				winGroup_ = ((RepeatedField<int>)(other.winGroup_)).Clone();
				players_ = ((RepeatedField<FightPlayer>)(other.players_)).Clone();
				extraPlayerInfo_ = ((RepeatedField<DungeonParamExtraPlayerInfo>)(other.extraPlayerInfo_)).Clone();
				if (other.monsterPack_ == null)
				{
					dungeonParam5 = this;
					num = 5;
				}
				else
				{
					dungeonParam5 = this;
					num = 4;
				}
			}
		}

		[DebuggerNonUserCode]
		public DungeonParam Clone()
		{
			return new DungeonParam(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((DungeonParam)(this)).Equals((DungeonParam)(other as DungeonParam));
		}

		[DebuggerNonUserCode]
		public bool Equals(DungeonParam other)
		{
			int num = ((other != null) ? 1 : 6);
			while (true)
			{
				switch (num)
				{
				case 21:
					num = ((((DungeonParam)(this)).CurRound == ((DungeonParam)(other)).CurRound) ? 2 : 23);
					break;
				case 23:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 20:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((DungeonParam)(this)).GameStartTime == ((DungeonParam)(other)).GameStartTime) ? 21 : 19);
					break;
				case 22:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					return (byte)(0) != 0;
				case 9:
					num = ((((DungeonParam)(this)).EndFrame == ((DungeonParam)(other)).EndFrame) ? 11 : 12);
					break;
				case 2:
					num = ((!((RepeatedField<int>)(winGroup_)).Equals((RepeatedField<int>)(other.winGroup_))) ? 18 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					num = ((((DungeonParam)(this)).LastRoundServerWinGroup != ((DungeonParam)(other)).LastRoundServerWinGroup) ? 7 : 9);
					break;
				case 1:
					num = ((other == this) ? 10 : 5);
					break;
				case 4:
					num = ((!((RepeatedField<DungeonParamExtraPlayerInfo>)(extraPlayerInfo_)).Equals((RepeatedField<DungeonParamExtraPlayerInfo>)(other.extraPlayerInfo_))) ? 15 : 14);
					break;
				case 14:
					num = ((!object.Equals(((DungeonParam)(this)).MonsterPack, ((DungeonParam)(other)).MonsterPack)) ? 16 : 3);
					break;
				case 17:
					num = ((((DungeonParam)(this)).ServerWinGroup != ((DungeonParam)(other)).ServerWinGroup) ? 8 : 13);
					break;
				case 3:
					num = (object.Equals(((DungeonParam)(this)).Setting, ((DungeonParam)(other)).Setting) ? 17 : 22);
					break;
				case 19:
					return (byte)(0) != 0;
				case 10:
					return (byte)(1) != 0;
				case 0:
					num = (((RepeatedField<FightPlayer>)(players_)).Equals((RepeatedField<FightPlayer>)(other.players_)) ? 4 : 20);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 11:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					if (((DungeonParam)(this)).ServerWinGroup != 0)
					{
						num = 13;
						continue;
					}
					goto IL_016f;
				case 11:
					num2 ^= ((DungeonParam)(this)).Setting.GetHashCode();
					goto IL_01c5;
				case 10:
					num2 ^= ((DungeonParam)(this)).LastRoundServerWinGroup.GetHashCode();
					goto IL_014c;
				case 4:
					num2 = ExprUtility.Xor((num2), (((DungeonParam)(this)).CurRound.GetHashCode()));
					goto IL_021f;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 8:
					num2 ^= winGroup_.GetHashCode();
					num2 ^= players_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (extraPlayerInfo_.GetHashCode()));
					if (monsterPack_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0051;
				case 2:
					num2 ^= ((DungeonParam)(this)).EndFrame.GetHashCode();
					goto IL_01ba;
				case 5:
					num2 ^= ((DungeonParam)(this)).MonsterPack.GetHashCode();
					goto IL_0051;
				case 3:
					num2 ^= ((DungeonParam)(this)).GameStartTime.GetHashCode();
					goto IL_017a;
				case 14:
					if (((DungeonParam)(this)).CurRound != 0)
					{
						num = 4;
						continue;
					}
					goto IL_021f;
				case 6:
					if (((DungeonParam)(this)).EndFrame != 0)
					{
						num = 2;
						continue;
					}
					goto IL_01ba;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((DungeonParam)(this)).GameStartTime != 0)
					{
						num = 3;
						continue;
					}
					goto IL_017a;
				case 15:
					if (setting_ != null)
					{
						num = 11;
						continue;
					}
					goto IL_01c5;
				case 13:
					num2 = ExprUtility.Xor((num2), (((DungeonParam)(this)).ServerWinGroup.GetHashCode()));
					goto IL_016f;
				case 1:
					if (((DungeonParam)(this)).LastRoundServerWinGroup != 0)
					{
						num = 10;
						continue;
					}
					goto IL_014c;
				case 7:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_021f:
					num = 8;
					continue;
					IL_014c:
					num = 6;
					continue;
					IL_01c5:
					num = 12;
					continue;
					IL_017a:
					num = 14;
					continue;
					IL_01ba:
					num = 7;
					continue;
					IL_016f:
					num = 1;
					continue;
					IL_0051:
					num = 15;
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
						goto __obf_state_21_default;
			__obf_state_21_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_21_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((1449687789), (-2044524574)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((DungeonParam)(this)).Setting));
				goto IL_00a6;
			__obf_state_21_14:
				if (_unknownFields != null)
				{
					goto __obf_state_21_9;
				}
				return;
			__obf_state_21_10:
				if (((DungeonParam)(this)).LastRoundServerWinGroup != 0)
				{
					goto __obf_state_21_1;
				}
				goto IL_00cc;
			__obf_state_21_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((DungeonParam)(this)).ServerWinGroup));
				goto IL_00e9;
			__obf_state_21_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1630708005), (1630708093)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((DungeonParam)(this)).EndFrame));
				goto IL_02d1;
			__obf_state_21_2:
				if (((DungeonParam)(this)).ServerWinGroup != 0)
				{
					goto __obf_state_21_6;
				}
				goto IL_00e9;
			__obf_state_21_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((DungeonParam)(this)).MonsterPack));
				goto IL_0177;
			__obf_state_21_15:
				if (setting_ != null)
				{
					goto __obf_state_21_13;
				}
				goto IL_00a6;
			__obf_state_21_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((DungeonParam)(this)).LastRoundServerWinGroup));
				goto IL_00cc;
			__obf_state_21_0:
				((RepeatedField<int>)(winGroup_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_winGroup_codec));
				((RepeatedField<FightPlayer>)(players_)).WriteTo(ref output, (FieldCodec<FightPlayer>)(_repeated_players_codec));
				((RepeatedField<DungeonParamExtraPlayerInfo>)(extraPlayerInfo_)).WriteTo(ref output, (FieldCodec<DungeonParamExtraPlayerInfo>)(_repeated_extraPlayerInfo_codec));
				if (monsterPack_ != null)
				{
					goto __obf_state_21_4;
				}
				goto IL_0177;
			__obf_state_21_default:
				if (((DungeonParam)(this)).GameStartTime != 0)
				{
					goto __obf_state_21_12;
				}
				goto IL_00f4;
			__obf_state_21_3:
				if (((DungeonParam)(this)).EndFrame != 0)
				{
					goto __obf_state_21_11;
				}
				goto IL_02d1;
			__obf_state_21_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((DungeonParam)(this)).CurRound));
				goto IL_02e7;
			__obf_state_21_7:
				if (((DungeonParam)(this)).CurRound != 0)
				{
					goto __obf_state_21_5;
				}
				goto IL_02e7;
			__obf_state_21_12:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((DungeonParam)(this)).GameStartTime));
					goto IL_00f4;
				}
			IL_02e7:
				goto __obf_state_21_0;
			IL_00a6:
				goto __obf_state_21_2;
			IL_00cc:
				goto __obf_state_21_3;
			IL_00f4:
				goto __obf_state_21_7;
			IL_0177:
				goto __obf_state_21_15;
			IL_02d1:
				goto __obf_state_21_14;
			IL_00e9:
				goto __obf_state_21_10;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (((DungeonParam)(this)).GameStartTime != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0311;
				case 14:
					num2 += (1) + CodedOutputStream.ComputeUInt32Size((((DungeonParam)(this)).CurRound));
					goto IL_009a;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeUInt32Size((((DungeonParam)(this)).GameStartTime));
					goto IL_0311;
				case 1:
					if (((DungeonParam)(this)).EndFrame != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00b0;
				case 9:
					if (((DungeonParam)(this)).LastRoundServerWinGroup != 0)
					{
						num = 13;
						continue;
					}
					goto IL_00c6;
				case 8:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += ((RepeatedField<int>)(winGroup_)).CalculateSize((FieldCodec<int>)(_repeated_winGroup_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<FightPlayer>)(players_)).CalculateSize((FieldCodec<FightPlayer>)(_repeated_players_codec))));
					num2 += ((RepeatedField<DungeonParamExtraPlayerInfo>)(extraPlayerInfo_)).CalculateSize((FieldCodec<DungeonParamExtraPlayerInfo>)(_repeated_extraPlayerInfo_codec));
					if (monsterPack_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0236;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((DungeonParam)(this)).MonsterPack));
					goto IL_0236;
				case 11:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((DungeonParam)(this)).Setting))));
					goto IL_0157;
				case 4:
					if (((DungeonParam)(this)).ServerWinGroup != 0)
					{
						num = 12;
						continue;
					}
					goto IL_02c9;
				case 12:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((DungeonParam)(this)).ServerWinGroup));
					goto IL_02c9;
				case 15:
					if (((DungeonParam)(this)).CurRound != 0)
					{
						num = 14;
						continue;
					}
					goto IL_009a;
				case 2:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((DungeonParam)(this)).EndFrame))));
					goto IL_00b0;
				case 13:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((DungeonParam)(this)).LastRoundServerWinGroup))));
					goto IL_00c6;
				case 7:
					{
						if (setting_ != null)
						{
							num = 11;
							continue;
						}
						goto IL_0157;
					}
					IL_0311:
					num = 15;
					continue;
					IL_00b0:
					num = 2;
					continue;
					IL_02c9:
					num = 9;
					continue;
					IL_0157:
					num = 4;
					continue;
					IL_009a:
					num = 0;
					continue;
					IL_0236:
					num = 7;
					continue;
					IL_00c6:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DungeonParam other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_22_default;
			__obf_state_22_7:
				if (other.setting_ != null)
				{
					goto __obf_state_22_5;
				}
				goto IL_016d;
			__obf_state_22_4:
				if (((DungeonParam)(other)).CurRound != 0)
				{
					goto __obf_state_22_9;
				}
				goto IL_0280;
			__obf_state_22_5:
				if (setting_ == null)
				{
					goto __obf_state_22_3;
				}
				goto IL_01d8;
			__obf_state_22_13:
				((PvpGameSetting)(((DungeonParam)(this)).Setting)).MergeFrom((PvpGameSetting)(((DungeonParam)(other)).Setting));
				goto IL_016d;
			__obf_state_22_6:
				if (((DungeonParam)(other)).ServerWinGroup != 0)
				{
					goto __obf_state_22_15;
				}
				goto IL_0226;
			__obf_state_22_8:
				if (((DungeonParam)(other)).EndFrame != 0)
				{
					goto __obf_state_22_12;
				}
				goto IL_02d0;
			__obf_state_22_14:
				((DungeonParam)(this)).GameStartTime = (((DungeonParam)(other)).GameStartTime);
				goto IL_02db;
			__obf_state_22_18:
				((ClientMonsterPack)(((DungeonParam)(this)).MonsterPack)).MergeFrom((ClientMonsterPack)(((DungeonParam)(other)).MonsterPack));
				goto IL_0178;
			__obf_state_22_12:
				((DungeonParam)(this)).EndFrame = (((DungeonParam)(other)).EndFrame);
				goto IL_02d0;
			__obf_state_22_1:
				if (monsterPack_ == null)
				{
					goto __obf_state_22_16;
				}
				goto IL_0072;
			__obf_state_22_3:
				((DungeonParam)(this)).Setting = (PvpGameSetting)(new PvpGameSetting());
				goto IL_01d8;
			__obf_state_22_default:
				if (((DungeonParam)(other)).GameStartTime != 0)
				{
					goto __obf_state_22_14;
				}
				goto IL_02db;
			__obf_state_22_2:
				if (((DungeonParam)(other)).LastRoundServerWinGroup != 0)
				{
					goto __obf_state_22_10;
				}
				goto IL_0183;
			__obf_state_22_10:
				((DungeonParam)(this)).LastRoundServerWinGroup = (((DungeonParam)(other)).LastRoundServerWinGroup);
				goto IL_0183;
			__obf_state_22_11:
				((RepeatedField<int>)(winGroup_)).Add((IEnumerable<int>)(other.winGroup_));
				((RepeatedField<FightPlayer>)(players_)).Add((IEnumerable<FightPlayer>)(other.players_));
				((RepeatedField<DungeonParamExtraPlayerInfo>)(extraPlayerInfo_)).Add((IEnumerable<DungeonParamExtraPlayerInfo>)(other.extraPlayerInfo_));
				if (other.monsterPack_ != null)
				{
					goto __obf_state_22_1;
				}
				goto IL_0178;
			__obf_state_22_15:
				((DungeonParam)(this)).ServerWinGroup = (((DungeonParam)(other)).ServerWinGroup);
				goto IL_0226;
			__obf_state_22_16:
				((DungeonParam)(this)).MonsterPack = (ClientMonsterPack)(new ClientMonsterPack());
				goto IL_0072;
			__obf_state_22_9:
				((DungeonParam)(this)).CurRound = (((DungeonParam)(other)).CurRound);
				goto IL_0280;
			__obf_state_22_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0183:
				goto __obf_state_22_8;
			IL_01d8:
				goto __obf_state_22_13;
			IL_0072:
				goto __obf_state_22_18;
			IL_0178:
				goto __obf_state_22_7;
			IL_02db:
				goto __obf_state_22_4;
			IL_016d:
				goto __obf_state_22_6;
			IL_02d0:
				goto __obf_state_22_0;
			IL_0280:
				goto __obf_state_22_11;
			IL_0226:
				goto __obf_state_22_2;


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
					case 10:
						num = ((num2 > (uint)16) ? 22 : 13);
						continue;
					case 16:
						((DungeonParam)(this)).MonsterPack = (ClientMonsterPack)(new ClientMonsterPack());
						goto IL_026f;
					case 25:
						((DungeonParam)(this)).GameStartTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 21:
						((DungeonParam)(this)).EndFrame = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 == (uint)(42)) ? 19 : 6);
						continue;
					case 17:
						((DungeonParam)(this)).ServerWinGroup = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 28:
						num = ((num2 != (uint)64) ? 15 : 17);
						continue;
					case 3:
						if (num2 == (uint)(58))
						{
							num = 26;
							continue;
						}
						goto IL_024e;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 27;
						continue;
					case 23:
						((RepeatedField<FightPlayer>)(players_)).AddEntriesFrom(ref input, (FieldCodec<FightPlayer>)(_repeated_players_codec));
						break;
					case 29:
						if (num2 != (uint)(26))
						{
							num = 7;
							continue;
						}
						goto IL_03fb;
					case 13:
						num = ((num2 != (uint)8) ? 4 : 25);
						continue;
					default:
						num = ((num2 <= (uint)34) ? 10 : 24);
						continue;
					case 11:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((DungeonParam)(this)).MonsterPack));
						break;
					case 15:
						num = ((num2 == (uint)72) ? 18 : 9);
						continue;
					case 4:
						if (num2 != (uint)16)
						{
							goto IL_024e;
						}
						num = 8;
						continue;
					case 24:
						num = ((num2 > (uint)(58)) ? 28 : 1);
						continue;
					case 6:
						num = ((num2 == (uint)(50)) ? 20 : 3);
						continue;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((DungeonParam)(this)).Setting));
						break;
					case 18:
						((DungeonParam)(this)).LastRoundServerWinGroup = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						((RepeatedField<int>)(winGroup_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_winGroup_codec));
						break;
					case 19:
						((RepeatedField<DungeonParamExtraPlayerInfo>)(extraPlayerInfo_)).AddEntriesFrom(ref input, (FieldCodec<DungeonParamExtraPlayerInfo>)(_repeated_extraPlayerInfo_codec));
						break;
					case 22:
						if (num2 != (uint)(24))
						{
							num = 29;
							continue;
						}
						goto IL_03fb;
					case 8:
						((DungeonParam)(this)).CurRound = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 9:
						if (num2 != (uint)(88))
						{
							goto IL_024e;
						}
						num = 21;
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 26:
						if (setting_ == null)
						{
							num = 14;
							continue;
						}
						goto IL_022b;
					case 20:
						if (monsterPack_ == null)
						{
							num = 16;
							continue;
						}
						goto IL_026f;
					case 14:
						((DungeonParam)(this)).Setting = (PvpGameSetting)(new PvpGameSetting());
						goto IL_022b;
					case 7:
						{
							if (num2 != (uint)34)
							{
								goto IL_024e;
							}
							num = 23;
							continue;
						}
						IL_022b:
						num = 0;
						continue;
						IL_026f:
						num = 11;
						continue;
						IL_03fb:
						num = 12;
						continue;
						IL_024e:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
