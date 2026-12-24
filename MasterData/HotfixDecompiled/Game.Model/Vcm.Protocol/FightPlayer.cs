namespace Vcm.Protocol
{
	public sealed class FightPlayer : IMessage<FightPlayer>, IMessage, IEquatable<FightPlayer>, IDeepCloneable<FightPlayer>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<FightPlayer> _parser = new MessageParser<FightPlayer>(() => new FightPlayer());

		private UnknownFieldSet _unknownFields;

		public const int GidFieldNumber = 1;

		private ulong gid_;

		public const int ZoneIdFieldNumber = 2;

		private int zoneId_;

		public const int SecretNumFieldNumber = 3;

		private uint secretNum_;

		public const int EncKeyFieldNumber = 4;

		private ByteString encKey_;

		public const int NameFieldNumber = 5;

		private ByteString name_;

		public const int ZoneBusidFieldNumber = 6;

		private int zoneBusid_;

		public const int MatchVersionFieldNumber = 7;

		private long matchVersion_;

		public const int PublicIpPortFieldNumber = 8;

		private ByteString publicIpPort_;

		public const int TconndBusidFieldNumber = 9;

		private int tconndBusid_;

		public const int GroupIdFieldNumber = 10;

		private int groupId_;

		public const int SidFieldNumber = 11;

		private int sid_;

		public const int IsRobotFieldNumber = 12;

		private int isRobot_;

		public const int OrderFieldNumber = 13;

		private int order_;

		public const int ScoreFieldNumber = 14;

		private int score_;

		public const int IconFrameFieldNumber = 15;

		private int iconFrame_;

		public const int PlatPicFieldNumber = 16;

		private string platPic_;

		public const int OssInfoFieldNumber = 17;

		private RoleOssInfo ossInfo_;

		public const int PvpDataFieldNumber = 18;

		private PvpExtraData pvpData_;

		public const int PveDataFieldNumber = 19;

		private PveExtraData pveData_;

		public const int CellBoxTeamFieldNumber = 20;

		private CellBoxTeamInfo cellBoxTeam_;

		public const int ClientVersionFieldNumber = 21;

		private ClientVersionMsg clientVersion_;

		[DebuggerNonUserCode]
		public static MessageParser<FightPlayer> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[34];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => FightPlayer.Descriptor;

		[DebuggerNonUserCode]
		public ulong Gid
		{
			get
			{
				return gid_;
			}
			set
			{
				gid_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ZoneId
		{
			get
			{
				return zoneId_;
			}
			set
			{
				zoneId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public uint SecretNum
		{
			get
			{
				return secretNum_;
			}
			set
			{
				secretNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ByteString EncKey
		{
			get
			{
				return encKey_;
			}
			set
			{
				encKey_ = ProtoPreconditions.CheckNotNull((ByteString)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ByteString Name
		{
			get
			{
				return name_;
			}
			set
			{
				name_ = ProtoPreconditions.CheckNotNull((ByteString)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int ZoneBusid
		{
			get
			{
				return zoneBusid_;
			}
			set
			{
				zoneBusid_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long MatchVersion
		{
			get
			{
				return matchVersion_;
			}
			set
			{
				matchVersion_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ByteString PublicIpPort
		{
			get
			{
				return publicIpPort_;
			}
			set
			{
				publicIpPort_ = ProtoPreconditions.CheckNotNull((ByteString)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int TconndBusid
		{
			get
			{
				return tconndBusid_;
			}
			set
			{
				tconndBusid_ = value;
			}
		}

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
		public int Sid
		{
			get
			{
				return sid_;
			}
			set
			{
				sid_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IsRobot
		{
			get
			{
				return isRobot_;
			}
			set
			{
				isRobot_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Order
		{
			get
			{
				return order_;
			}
			set
			{
				order_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Score
		{
			get
			{
				return score_;
			}
			set
			{
				score_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IconFrame
		{
			get
			{
				return iconFrame_;
			}
			set
			{
				iconFrame_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string PlatPic
		{
			get
			{
				return platPic_;
			}
			set
			{
				platPic_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public RoleOssInfo OssInfo
		{
			get
			{
				return ossInfo_;
			}
			set
			{
				ossInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PvpExtraData PvpData
		{
			get
			{
				return pvpData_;
			}
			set
			{
				pvpData_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PveExtraData PveData
		{
			get
			{
				return pveData_;
			}
			set
			{
				pveData_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CellBoxTeamInfo CellBoxTeam
		{
			get
			{
				return cellBoxTeam_;
			}
			set
			{
				cellBoxTeam_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ClientVersionMsg ClientVersion
		{
			get
			{
				return clientVersion_;
			}
			set
			{
				clientVersion_ = value;
			}
		}

		[DebuggerNonUserCode]
		public FightPlayer()
		{
			encKey_ = ByteString.Empty;
			name_ = ByteString.Empty;
			publicIpPort_ = ByteString.Empty;
			platPic_ = "";
			base..ctor();
		}

		[DebuggerNonUserCode]
		public FightPlayer(FightPlayer other)
		{
			int num = 9;
			FightPlayer fightPlayer15 = default;
			FightPlayer fightPlayer12 = default;
			object obj9 = default;
			FightPlayer fightPlayer5 = default;
			FightPlayer fightPlayer10 = default;
			object obj7 = default;
			FightPlayer fightPlayer7 = default;
			FightPlayer fightPlayer8 = default;
			object obj5 = default;
			FightPlayer fightPlayer14 = default;
			FightPlayer fightPlayer9 = default;
			object obj6 = default;
			FightPlayer fightPlayer3 = default;
			FightPlayer fightPlayer = default;
			object obj = default;
			while (true)
			{
				FightPlayer fightPlayer11;
				object obj8;
				FightPlayer fightPlayer4;
				object obj3;
				FightPlayer fightPlayer6;
				object obj4;
				FightPlayer fightPlayer13;
				object obj10;
				FightPlayer fightPlayer2;
				object obj2;
				switch (num)
				{
				case 12:
					fightPlayer11 = fightPlayer15;
					obj8 = null;
					goto IL_02b4;
				case 1:
					fightPlayer12.ossInfo_ = (RoleOssInfo)obj9;
					if (other.pvpData_ == null)
					{
						fightPlayer5 = this;
						num = 11;
					}
					else
					{
						fightPlayer5 = this;
						num = 13;
					}
					continue;
				case 14:
					fightPlayer10.cellBoxTeam_ = (CellBoxTeamInfo)obj7;
					if (other.clientVersion_ == null)
					{
						fightPlayer7 = this;
						num = 10;
					}
					else
					{
						fightPlayer7 = this;
						num = 7;
					}
					continue;
				case 3:
					fightPlayer11 = fightPlayer15;
					obj8 = ((CellBoxTeamInfo)(other.cellBoxTeam_)).Clone();
					goto IL_02b4;
				case 13:
					fightPlayer4 = fightPlayer5;
					obj3 = ((PvpExtraData)(other.pvpData_)).Clone();
					goto IL_0262;
				case 7:
					fightPlayer6 = fightPlayer7;
					obj4 = ((ClientVersionMsg)(other.clientVersion_)).Clone();
					goto IL_02dd;
				case 4:
					fightPlayer8.pveData_ = (PveExtraData)obj5;
					if (other.cellBoxTeam_ == null)
					{
						fightPlayer15 = this;
						num = 12;
					}
					else
					{
						fightPlayer15 = this;
						num = 3;
					}
					continue;
				case 0:
					fightPlayer13 = fightPlayer14;
					obj10 = ((RoleOssInfo)(other.ossInfo_)).Clone();
					goto IL_023b;
				case 6:
					fightPlayer13 = fightPlayer14;
					obj10 = null;
					goto IL_023b;
				case 8:
					fightPlayer9.pvpData_ = (PvpExtraData)obj6;
					if (other.pveData_ == null)
					{
						fightPlayer3 = this;
						num = 2;
					}
					else
					{
						fightPlayer3 = this;
						num = 15;
					}
					continue;
				case 2:
					fightPlayer2 = fightPlayer3;
					obj2 = null;
					goto IL_028b;
				case 10:
					fightPlayer6 = fightPlayer7;
					obj4 = null;
					goto IL_02dd;
				case 11:
					fightPlayer4 = fightPlayer5;
					obj3 = null;
					goto IL_0262;
				case 15:
					fightPlayer2 = fightPlayer3;
					obj2 = ((PveExtraData)(other.pveData_)).Clone();
					goto IL_028b;
				case 5:
					{
						fightPlayer.clientVersion_ = (ClientVersionMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_028b:
					obj5 = obj2;
					fightPlayer8 = fightPlayer2;
					num = 4;
					continue;
					IL_02b4:
					obj7 = obj8;
					fightPlayer10 = fightPlayer11;
					num = 14;
					continue;
					IL_023b:
					obj9 = obj10;
					fightPlayer12 = fightPlayer13;
					num = 1;
					continue;
					IL_02dd:
					obj = obj4;
					fightPlayer = fightPlayer6;
					num = 5;
					continue;
					IL_0262:
					obj6 = obj3;
					fightPlayer9 = fightPlayer4;
					num = 8;
					continue;
				}
				this..ctor();
				gid_ = other.gid_;
				zoneId_ = other.zoneId_;
				secretNum_ = other.secretNum_;
				encKey_ = other.encKey_;
				name_ = other.name_;
				zoneBusid_ = other.zoneBusid_;
				matchVersion_ = other.matchVersion_;
				publicIpPort_ = other.publicIpPort_;
				tconndBusid_ = other.tconndBusid_;
				groupId_ = other.groupId_;
				sid_ = other.sid_;
				isRobot_ = other.isRobot_;
				order_ = other.order_;
				score_ = other.score_;
				iconFrame_ = other.iconFrame_;
				platPic_ = other.platPic_;
				if (other.ossInfo_ == null)
				{
					fightPlayer14 = this;
					num = 6;
				}
				else
				{
					fightPlayer14 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public FightPlayer Clone()
		{
			return new FightPlayer(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((FightPlayer)(this)).Equals((FightPlayer)(other as FightPlayer));
		}

		[DebuggerNonUserCode]
		public bool Equals(FightPlayer other)
		{
			int num = ((other != null) ? 18 : 44);
			while (true)
			{
				switch (num)
				{
				case 32:
					num = ((!(ByteString)(((FightPlayer)(this)).PublicIpPort) != (ByteString)(((FightPlayer)(other)).PublicIpPort)) ? 22 : 10);
					break;
				case 23:
					num = ((!(ByteString)(((FightPlayer)(this)).EncKey) != (ByteString)(((FightPlayer)(other)).EncKey)) ? 34 : 24);
					break;
				case 26:
					num = ((((FightPlayer)(this)).IsRobot == ((FightPlayer)(other)).IsRobot) ? 28 : 36);
					break;
				case 31:
					num = ((((FightPlayer)(this)).GroupId == ((FightPlayer)(other)).GroupId) ? 12 : 40);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 42:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((FightPlayer)(this)).ZoneId != ((FightPlayer)(other)).ZoneId) ? 9 : 11);
					break;
				case 20:
					num = ((((FightPlayer)(this)).ZoneBusid != ((FightPlayer)(other)).ZoneBusid) ? 13 : 6);
					break;
				case 24:
					return (byte)(0) != 0;
				case 15:
					return (byte)(0) != 0;
				case 27:
					num = ((((FightPlayer)(this)).IconFrame != ((FightPlayer)(other)).IconFrame) ? 21 : 19);
					break;
				case 38:
					return (byte)(1) != 0;
				case 22:
					num = ((((FightPlayer)(this)).TconndBusid == ((FightPlayer)(other)).TconndBusid) ? 31 : 42);
					break;
				case 33:
					num = (object.Equals(((FightPlayer)(this)).PveData, ((FightPlayer)(other)).PveData) ? 16 : 15);
					break;
				case 0:
					return (byte)(0) != 0;
				case 6:
					num = ((((FightPlayer)(this)).MatchVersion != ((FightPlayer)(other)).MatchVersion) ? 35 : 32);
					break;
				case 7:
					return (byte)(0) != 0;
				case 39:
					return (byte)(0) != 0;
				case 3:
					num = (object.Equals(((FightPlayer)(this)).PvpData, ((FightPlayer)(other)).PvpData) ? 33 : 5);
					break;
				case 5:
					return (byte)(0) != 0;
				case 41:
					return (byte)(0) != 0;
				case 30:
					return (byte)(0) != 0;
				case 17:
					return (byte)(0) != 0;
				case 29:
					num = ((((FightPlayer)(this)).Gid == ((FightPlayer)(other)).Gid) ? 2 : 25);
					break;
				case 14:
					num = (object.Equals(((FightPlayer)(this)).ClientVersion, ((FightPlayer)(other)).ClientVersion) ? 1 : 39);
					break;
				case 28:
					num = ((((FightPlayer)(this)).Order != ((FightPlayer)(other)).Order) ? 17 : 37);
					break;
				case 4:
					return (byte)(0) != 0;
				case 40:
					return (byte)(0) != 0;
				case 37:
					num = ((((FightPlayer)(this)).Score == ((FightPlayer)(other)).Score) ? 27 : 41);
					break;
				case 8:
					return (byte)(0) != 0;
				case 18:
					num = ((other == this) ? 38 : 29);
					break;
				default:
					return (byte)(0) != 0;
				case 35:
					return (byte)(0) != 0;
				case 12:
					num = ((((FightPlayer)(this)).Sid != ((FightPlayer)(other)).Sid) ? 4 : 26);
					break;
				case 21:
					return (byte)(0) != 0;
				case 36:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 16:
					num = (object.Equals(((FightPlayer)(this)).CellBoxTeam, ((FightPlayer)(other)).CellBoxTeam) ? 14 : 0);
					break;
				case 10:
					return (byte)(0) != 0;
				case 19:
					num = ((!(((FightPlayer)(this)).PlatPic != ((FightPlayer)(other)).PlatPic)) ? 45 : 43);
					break;
				case 43:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 34:
					num = ((!(ByteString)(((FightPlayer)(this)).Name) != (ByteString)(((FightPlayer)(other)).Name)) ? 20 : 8);
					break;
				case 25:
					return (byte)(0) != 0;
				case 11:
					num = ((((FightPlayer)(this)).SecretNum != ((FightPlayer)(other)).SecretNum) ? 7 : 23);
					break;
				case 45:
					num = ((!object.Equals(((FightPlayer)(this)).OssInfo, ((FightPlayer)(other)).OssInfo)) ? 30 : 3);
					break;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 18;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num2 ^= ((FightPlayer)(this)).IsRobot.GetHashCode();
					goto IL_04d1;
				case 29:
					num2 ^= ((FightPlayer)(this)).PvpData.GetHashCode();
					goto IL_0623;
				case 17:
					num2 ^= ((FightPlayer)(this)).PublicIpPort.GetHashCode();
					goto IL_045f;
				case 21:
					if (((FightPlayer)(this)).IsRobot != 0)
					{
						num = 11;
						continue;
					}
					goto IL_04d1;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((FightPlayer)(this)).Gid != 0L)
					{
						num = 28;
						continue;
					}
					goto IL_01e6;
				case 31:
					num2 ^= ((FightPlayer)(this)).Score.GetHashCode();
					goto IL_0102;
				case 24:
					num2 ^= ((FightPlayer)(this)).EncKey.GetHashCode();
					goto IL_01f2;
				case 9:
					if (((FightPlayer)(this)).ZoneId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_04b9;
				case 37:
					if (((ByteString)(((FightPlayer)(this)).EncKey)).Length != 0)
					{
						num = 24;
						continue;
					}
					goto IL_01f2;
				case 39:
					num2 = ExprUtility.Xor((num2), (((FightPlayer)(this)).SecretNum.GetHashCode()));
					goto IL_050e;
				case 8:
					if (((FightPlayer)(this)).SecretNum != 0)
					{
						num = 39;
						continue;
					}
					goto IL_050e;
				case 13:
					num2 ^= ((FightPlayer)(this)).PveData.GetHashCode();
					goto IL_0370;
				case 5:
					num2 ^= ((FightPlayer)(this)).TconndBusid.GetHashCode();
					goto IL_00c3;
				case 3:
					num2 ^= ((FightPlayer)(this)).ZoneBusid.GetHashCode();
					goto IL_04ad;
				case 33:
					if (((FightPlayer)(this)).TconndBusid != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00c3;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 41:
					num2 ^= ((FightPlayer)(this)).Name.GetHashCode();
					goto IL_02bf;
				case 20:
					if (((FightPlayer)(this)).PlatPic.Length != 0)
					{
						num = 12;
						continue;
					}
					goto IL_01fe;
				case 28:
					num2 ^= ((FightPlayer)(this)).Gid.GetHashCode();
					goto IL_01e6;
				case 34:
					num2 ^= ((FightPlayer)(this)).CellBoxTeam.GetHashCode();
					goto IL_04c5;
				case 6:
					if (pveData_ != null)
					{
						num = 13;
						continue;
					}
					goto IL_0370;
				case 12:
					num2 ^= ((FightPlayer)(this)).PlatPic.GetHashCode();
					goto IL_01fe;
				case 7:
					num2 ^= ((FightPlayer)(this)).ZoneId.GetHashCode();
					goto IL_04b9;
				case 15:
					num2 ^= ((FightPlayer)(this)).MatchVersion.GetHashCode();
					goto IL_00f6;
				case 38:
					num2 ^= ((FightPlayer)(this)).Sid.GetHashCode();
					goto IL_0453;
				case 10:
					if (((FightPlayer)(this)).ZoneBusid != 0)
					{
						num = 3;
						continue;
					}
					goto IL_04ad;
				case 42:
					if (((FightPlayer)(this)).MatchVersion != 0L)
					{
						num = 15;
						continue;
					}
					goto IL_00f6;
				case 2:
					if (((FightPlayer)(this)).GroupId != 0)
					{
						num = 22;
						continue;
					}
					goto IL_021f;
				case 30:
					if (clientVersion_ != null)
					{
						num = 23;
						continue;
					}
					goto IL_05e9;
				case 36:
					if (cellBoxTeam_ != null)
					{
						num = 34;
						continue;
					}
					goto IL_04c5;
				case 22:
					num2 ^= ((FightPlayer)(this)).GroupId.GetHashCode();
					goto IL_021f;
				case 16:
					if (((FightPlayer)(this)).Order != 0)
					{
						num = 40;
						continue;
					}
					goto IL_016b;
				case 26:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 32:
					if (((FightPlayer)(this)).Score != 0)
					{
						num = 31;
						continue;
					}
					goto IL_0102;
				case 35:
					if (((FightPlayer)(this)).Sid != 0)
					{
						num = 38;
						continue;
					}
					goto IL_0453;
				case 43:
					if (((ByteString)(((FightPlayer)(this)).Name)).Length != 0)
					{
						num = 41;
						continue;
					}
					goto IL_02bf;
				case 40:
					num2 ^= ((FightPlayer)(this)).Order.GetHashCode();
					goto IL_016b;
				case 4:
					if (pvpData_ != null)
					{
						num = 29;
						continue;
					}
					goto IL_0623;
				case 25:
					if (((FightPlayer)(this)).IconFrame != 0)
					{
						num = 0;
						continue;
					}
					goto IL_010e;
				case 27:
					num2 = ExprUtility.Xor((num2), (((FightPlayer)(this)).OssInfo.GetHashCode()));
					goto IL_01aa;
				case 0:
					num2 ^= ((FightPlayer)(this)).IconFrame.GetHashCode();
					goto IL_010e;
				case 14:
					if (ossInfo_ != null)
					{
						num = 27;
						continue;
					}
					goto IL_01aa;
				case 23:
					num2 ^= ((FightPlayer)(this)).ClientVersion.GetHashCode();
					goto IL_05e9;
				case 19:
					{
						if (((ByteString)(((FightPlayer)(this)).PublicIpPort)).Length != 0)
						{
							num = 17;
							continue;
						}
						goto IL_045f;
					}
					IL_050e:
					num = 37;
					continue;
					IL_01aa:
					num = 4;
					continue;
					IL_010e:
					num = 20;
					continue;
					IL_0623:
					num = 6;
					continue;
					IL_04b9:
					num = 8;
					continue;
					IL_01f2:
					num = 43;
					continue;
					IL_016b:
					num = 32;
					continue;
					IL_0102:
					num = 25;
					continue;
					IL_05e9:
					num = 26;
					continue;
					IL_021f:
					num = 35;
					continue;
					IL_01e6:
					num = 9;
					continue;
					IL_0453:
					num = 21;
					continue;
					IL_00f6:
					num = 19;
					continue;
					IL_04c5:
					num = 30;
					continue;
					IL_04d1:
					num = 16;
					continue;
					IL_01fe:
					num = 14;
					continue;
					IL_02bf:
					num = 10;
					continue;
					IL_04ad:
					num = 42;
					continue;
					IL_00c3:
					num = 2;
					continue;
					IL_0370:
					num = 36;
					continue;
					IL_045f:
					num = 33;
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
						goto __obf_state_90_default;
			__obf_state_90_19:
				if (((FightPlayer)(this)).IsRobot != 0)
				{
					goto __obf_state_90_5;
				}
				goto IL_0365;
			__obf_state_90_43:
				if (((FightPlayer)(this)).MatchVersion != 0L)
				{
					goto __obf_state_90_39;
				}
				goto IL_042a;
			__obf_state_90_6:
				if (_unknownFields != null)
				{
					goto __obf_state_90_27;
				}
				return;
			__obf_state_90_4:
				if (pveData_ != null)
				{
					goto __obf_state_90_12;
				}
				goto IL_02d3;
			__obf_state_90_40:
				if (ossInfo_ != null)
				{
					goto __obf_state_90_2;
				}
				goto IL_0767;
			__obf_state_90_default:
				if (((FightPlayer)(this)).Gid != 0L)
				{
					goto __obf_state_90_23;
				}
				goto IL_0298;
			__obf_state_90_20:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-890109571), (890109613)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBytes((ByteString)(((FightPlayer)(this)).Name));
				goto IL_06bc;
			__obf_state_90_41:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBytes((ByteString)(((FightPlayer)(this)).EncKey));
				goto IL_046a;
			__obf_state_90_9:
				if (pvpData_ != null)
				{
					goto __obf_state_90_34;
				}
				goto IL_0787;
			__obf_state_90_42:
				if (((FightPlayer)(this)).ZoneBusid != 0)
				{
					goto __obf_state_90_31;
				}
				goto IL_051a;
			__obf_state_90_36:
				if (((FightPlayer)(this)).ZoneId != 0)
				{
					goto __obf_state_90_7;
				}
				goto IL_054d;
			__obf_state_90_34:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1493720069), (-1493719923)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((FightPlayer)(this)).PvpData));
				goto IL_0787;
			__obf_state_90_1:
				if (((FightPlayer)(this)).Score != 0)
				{
					goto __obf_state_90_13;
				}
				goto IL_07c8;
			__obf_state_90_15:
				if (cellBoxTeam_ != null)
				{
					goto __obf_state_90_38;
				}
				goto IL_00ec;
			__obf_state_90_10:
				if (((FightPlayer)(this)).Order != 0)
				{
					goto __obf_state_90_32;
				}
				goto IL_056e;
			__obf_state_90_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x17CF41DD ^ 399458647))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((FightPlayer)(this)).OssInfo));
				goto IL_0767;
			__obf_state_90_39:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((FightPlayer)(this)).MatchVersion));
				goto IL_042a;
			__obf_state_90_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((-1283068237), (-1515113008)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightPlayer)(this)).Score));
				goto IL_07c8;
			__obf_state_90_33:
				if (((FightPlayer)(this)).GroupId != 0)
				{
					goto __obf_state_90_26;
				}
				goto IL_05af;
			__obf_state_90_14:
				if (((ByteString)(((FightPlayer)(this)).EncKey)).Length != 0)
				{
					goto __obf_state_90_41;
				}
				goto IL_046a;
			__obf_state_90_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)170)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((FightPlayer)(this)).ClientVersion));
				goto IL_0158;
			__obf_state_90_22:
				if (((ByteString)(((FightPlayer)(this)).PublicIpPort)).Length != 0)
				{
					goto __obf_state_90_28;
				}
				goto IL_06c7;
			__obf_state_90_35:
				if (((FightPlayer)(this)).TconndBusid != 0)
				{
					goto __obf_state_90_25;
				}
				goto IL_045f;
			__obf_state_90_28:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)66)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBytes((ByteString)(((FightPlayer)(this)).PublicIpPort));
				goto IL_06c7;
			__obf_state_90_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-171522565), (171522685)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightPlayer)(this)).IconFrame));
				goto IL_0658;
			__obf_state_90_31:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightPlayer)(this)).ZoneBusid));
				goto IL_051a;
			__obf_state_90_32:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightPlayer)(this)).Order));
				goto IL_056e;
			__obf_state_90_38:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)162)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((FightPlayer)(this)).CellBoxTeam));
				goto IL_00ec;
			__obf_state_90_30:
				if (clientVersion_ != null)
				{
					goto __obf_state_90_0;
				}
				goto IL_0158;
			__obf_state_90_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightPlayer)(this)).Sid));
				goto IL_0694;
			__obf_state_90_27:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_90_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightPlayer)(this)).IsRobot));
				goto IL_0365;
			__obf_state_90_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((FightPlayer)(this)).SecretNum));
				goto IL_0228;
			__obf_state_90_21:
				if (((FightPlayer)(this)).IconFrame != 0)
				{
					goto __obf_state_90_16;
				}
				goto IL_0658;
			__obf_state_90_18:
				if (((FightPlayer)(this)).PlatPic.Length != 0)
				{
					goto __obf_state_90_17;
				}
				goto IL_0558;
			__obf_state_90_26:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightPlayer)(this)).GroupId));
				goto IL_05af;
			__obf_state_90_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((-846042475), (-2037088262)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((FightPlayer)(this)).PlatPic));
				goto IL_0558;
			__obf_state_90_37:
				if (((FightPlayer)(this)).SecretNum != 0)
				{
					goto __obf_state_90_11;
				}
				goto IL_0228;
			__obf_state_90_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightPlayer)(this)).ZoneId));
				goto IL_054d;
			__obf_state_90_29:
				if (((ByteString)(((FightPlayer)(this)).Name)).Length != 0)
				{
					goto __obf_state_90_20;
				}
				goto IL_06bc;
			__obf_state_90_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((FightPlayer)(this)).Gid));
				goto IL_0298;
			__obf_state_90_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightPlayer)(this)).TconndBusid));
				goto IL_045f;
			__obf_state_90_8:
				if (((FightPlayer)(this)).Sid != 0)
				{
					goto __obf_state_90_3;
				}
				goto IL_0694;
			__obf_state_90_12:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(154))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((FightPlayer)(this)).PveData));
					goto IL_02d3;
				}
			IL_0787:
				goto __obf_state_90_4;
			IL_046a:
				goto __obf_state_90_29;
			IL_0558:
				goto __obf_state_90_40;
			IL_06bc:
				goto __obf_state_90_42;
			IL_0228:
				goto __obf_state_90_14;
			IL_0694:
				goto __obf_state_90_19;
			IL_0658:
				goto __obf_state_90_18;
			IL_045f:
				goto __obf_state_90_33;
			IL_0298:
				goto __obf_state_90_36;
			IL_06c7:
				goto __obf_state_90_35;
			IL_0158:
				goto __obf_state_90_6;
			IL_0365:
				goto __obf_state_90_10;
			IL_05af:
				goto __obf_state_90_8;
			IL_0767:
				goto __obf_state_90_9;
			IL_056e:
				goto __obf_state_90_1;
			IL_00ec:
				goto __obf_state_90_30;
			IL_042a:
				goto __obf_state_90_22;
			IL_07c8:
				goto __obf_state_90_21;
			IL_02d3:
				goto __obf_state_90_15;
			IL_054d:
				goto __obf_state_90_37;
			IL_051a:
				goto __obf_state_90_43;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 20;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (clientVersion_ != null)
					{
						num = 17;
						continue;
					}
					goto IL_0838;
				case 22:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((FightPlayer)(this)).Sid));
					goto IL_054a;
				case 10:
					if (_unknownFields != null)
					{
						num = 24;
						continue;
					}
					break;
				case 38:
					if (((FightPlayer)(this)).PlatPic.Length != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0555;
				case 43:
					if (((FightPlayer)(this)).TconndBusid != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0560;
				case 25:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((FightPlayer)(this)).IsRobot));
					goto IL_02d8;
				case 4:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((FightPlayer)(this)).OssInfo));
					goto IL_07b0;
				case 31:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeBytesSize((ByteString)(((FightPlayer)(this)).EncKey))));
					goto IL_00f2;
				case 15:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeUInt64Size((((FightPlayer)(this)).Gid))))));
					goto IL_0305;
				case 0:
					if (((ByteString)(((FightPlayer)(this)).EncKey)).Length != 0)
					{
						num = 31;
						continue;
					}
					goto IL_00f2;
				case 18:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((FightPlayer)(this)).IconFrame))));
					goto IL_03c5;
				case 35:
					if (((FightPlayer)(this)).SecretNum != 0)
					{
						num = 23;
						continue;
					}
					goto IL_06ce;
				case 13:
					if (((FightPlayer)(this)).IconFrame != 0)
					{
						num = 18;
						continue;
					}
					goto IL_03c5;
				case 40:
					if (cellBoxTeam_ != null)
					{
						num = 36;
						continue;
					}
					goto IL_01b6;
				case 34:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((FightPlayer)(this)).PvpData))));
					goto IL_01ab;
				case 41:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((FightPlayer)(this)).Order));
					goto IL_0843;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeBytesSize((ByteString)(((FightPlayer)(this)).PublicIpPort));
					goto IL_0490;
				case 36:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((FightPlayer)(this)).CellBoxTeam));
					goto IL_01b6;
				default:
					num2 = 0;
					if (((FightPlayer)(this)).Gid != 0L)
					{
						num = 15;
						continue;
					}
					goto IL_0305;
				case 37:
					if (((ByteString)(((FightPlayer)(this)).Name)).Length != 0)
					{
						num = 39;
						continue;
					}
					goto IL_057d;
				case 2:
					if (((FightPlayer)(this)).GroupId != 0)
					{
						num = 26;
						continue;
					}
					goto IL_03ba;
				case 26:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((FightPlayer)(this)).GroupId))));
					goto IL_03ba;
				case 7:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeStringSize((string)(((FightPlayer)(this)).PlatPic))));
					goto IL_0555;
				case 16:
					if (pveData_ != null)
					{
						num = 28;
						continue;
					}
					goto IL_0310;
				case 32:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((FightPlayer)(this)).ZoneId))));
					goto IL_0347;
				case 19:
					if (((FightPlayer)(this)).ZoneBusid != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0645;
				case 21:
					if (((FightPlayer)(this)).IsRobot != 0)
					{
						num = 25;
						continue;
					}
					goto IL_02d8;
				case 27:
					if (((FightPlayer)(this)).Sid != 0)
					{
						num = 22;
						continue;
					}
					goto IL_054a;
				case 29:
					if (((FightPlayer)(this)).Order != 0)
					{
						num = 41;
						continue;
					}
					goto IL_0843;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((FightPlayer)(this)).Score));
					goto IL_052a;
				case 24:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 39:
					num2 += (1) + CodedOutputStream.ComputeBytesSize((ByteString)(((FightPlayer)(this)).Name));
					goto IL_057d;
				case 6:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((FightPlayer)(this)).ZoneBusid))));
					goto IL_0645;
				case 12:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt64Size((((FightPlayer)(this)).MatchVersion))));
					goto IL_025c;
				case 30:
					if (ossInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_07b0;
				case 42:
					if (((FightPlayer)(this)).MatchVersion != 0L)
					{
						num = 12;
						continue;
					}
					goto IL_025c;
				case 9:
					if (pvpData_ != null)
					{
						num = 34;
						continue;
					}
					goto IL_01ab;
				case 33:
					if (((ByteString)(((FightPlayer)(this)).PublicIpPort)).Length != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0490;
				case 8:
					if (((FightPlayer)(this)).ZoneId != 0)
					{
						num = 32;
						continue;
					}
					goto IL_0347;
				case 23:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeUInt32Size((((FightPlayer)(this)).SecretNum))))));
					goto IL_06ce;
				case 28:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((FightPlayer)(this)).PveData));
					goto IL_0310;
				case 3:
					if (((FightPlayer)(this)).Score != 0)
					{
						num = 1;
						continue;
					}
					goto IL_052a;
				case 14:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((FightPlayer)(this)).TconndBusid));
					goto IL_0560;
				case 17:
					{
						num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((FightPlayer)(this)).ClientVersion))));
						goto IL_0838;
					}
					IL_0305:
					num = 8;
					continue;
					IL_00f2:
					num = 37;
					continue;
					IL_025c:
					num = 33;
					continue;
					IL_052a:
					num = 13;
					continue;
					IL_07b0:
					num = 9;
					continue;
					IL_02d8:
					num = 29;
					continue;
					IL_0645:
					num = 42;
					continue;
					IL_0347:
					num = 35;
					continue;
					IL_054a:
					num = 21;
					continue;
					IL_0310:
					num = 40;
					continue;
					IL_0560:
					num = 2;
					continue;
					IL_03ba:
					num = 27;
					continue;
					IL_057d:
					num = 19;
					continue;
					IL_0490:
					num = 43;
					continue;
					IL_0843:
					num = 3;
					continue;
					IL_01ab:
					num = 16;
					continue;
					IL_0555:
					num = 30;
					continue;
					IL_01b6:
					num = 5;
					continue;
					IL_0838:
					num = 10;
					continue;
					IL_06ce:
					num = 0;
					continue;
					IL_03c5:
					num = 38;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(FightPlayer other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_91_default;
			__obf_state_91_33:
				if (((FightPlayer)(other)).Order != 0)
				{
					goto __obf_state_91_15;
				}
				goto IL_0550;
			__obf_state_91_7:
				((FightPlayer)(this)).PveData = (PveExtraData)(new PveExtraData());
				goto IL_0120;
			__obf_state_91_13:
				if (other.pveData_ != null)
				{
					goto __obf_state_91_27;
				}
				goto IL_0275;
			__obf_state_91_21:
				((FightPlayer)(this)).GroupId = (((FightPlayer)(other)).GroupId);
				goto IL_01a0;
			__obf_state_91_16:
				((ClientVersionMsg)(((FightPlayer)(this)).ClientVersion)).MergeFrom((ClientVersionMsg)(((FightPlayer)(other)).ClientVersion));
				goto IL_02dc;
			__obf_state_91_23:
				if (((ByteString)(((FightPlayer)(other)).PublicIpPort)).Length != 0)
				{
					goto __obf_state_91_48;
				}
				goto IL_044a;
			__obf_state_91_31:
				if (other.pvpData_ != null)
				{
					goto __obf_state_91_12;
				}
				goto IL_063b;
			__obf_state_91_25:
				if (((FightPlayer)(other)).ZoneBusid != 0)
				{
					goto __obf_state_91_32;
				}
				goto IL_03c1;
			__obf_state_91_3:
				((FightPlayer)(this)).CellBoxTeam = (CellBoxTeamInfo)(new CellBoxTeamInfo());
				goto IL_010a;
			__obf_state_91_29:
				((FightPlayer)(this)).Gid = (((FightPlayer)(other)).Gid);
				goto IL_0586;
			__obf_state_91_50:
				((CellBoxTeamInfo)(((FightPlayer)(this)).CellBoxTeam)).MergeFrom((CellBoxTeamInfo)(((FightPlayer)(other)).CellBoxTeam));
				goto IL_028b;
			__obf_state_91_11:
				if (cellBoxTeam_ == null)
				{
					goto __obf_state_91_3;
				}
				goto IL_010a;
			__obf_state_91_14:
				((FightPlayer)(this)).PlatPic = (string)(((FightPlayer)(other)).PlatPic);
				goto IL_05cd;
			__obf_state_91_19:
				if (other.ossInfo_ != null)
				{
					goto __obf_state_91_6;
				}
				goto IL_00ff;
			__obf_state_91_39:
				if (((ByteString)(((FightPlayer)(other)).Name)).Length != 0)
				{
					goto __obf_state_91_40;
				}
				goto IL_0280;
			__obf_state_91_4:
				if (((FightPlayer)(other)).GroupId != 0)
				{
					goto __obf_state_91_21;
				}
				goto IL_01a0;
			__obf_state_91_34:
				((FightPlayer)(this)).IconFrame = (((FightPlayer)(other)).IconFrame);
				goto IL_01c7;
			__obf_state_91_2:
				((FightPlayer)(this)).PvpData = (PvpExtraData)(new PvpExtraData());
				goto IL_01d2;
			__obf_state_91_38:
				if (((FightPlayer)(other)).MatchVersion != 0L)
				{
					goto __obf_state_91_41;
				}
				goto IL_066d;
			__obf_state_91_5:
				((FightPlayer)(this)).TconndBusid = (((FightPlayer)(other)).TconndBusid);
				goto IL_04a0;
			__obf_state_91_37:
				((FightPlayer)(this)).SecretNum = (((FightPlayer)(other)).SecretNum);
				goto IL_0739;
			__obf_state_91_12:
				if (pvpData_ == null)
				{
					goto __obf_state_91_2;
				}
				goto IL_01d2;
			__obf_state_91_30:
				((FightPlayer)(this)).ClientVersion = (ClientVersionMsg)(new ClientVersionMsg());
				goto IL_0566;
			__obf_state_91_10:
				if (other.clientVersion_ != null)
				{
					goto __obf_state_91_8;
				}
				goto IL_02dc;
			__obf_state_91_41:
				((FightPlayer)(this)).MatchVersion = (((FightPlayer)(other)).MatchVersion);
				goto IL_066d;
			__obf_state_91_44:
				((FightPlayer)(this)).OssInfo = (RoleOssInfo)(new RoleOssInfo());
				goto IL_0625;
			__obf_state_91_22:
				if (((FightPlayer)(other)).Sid != 0)
				{
					goto __obf_state_91_20;
				}
				goto IL_0115;
			__obf_state_91_32:
				((FightPlayer)(this)).ZoneBusid = (((FightPlayer)(other)).ZoneBusid);
				goto IL_03c1;
			__obf_state_91_27:
				if (pveData_ == null)
				{
					goto __obf_state_91_7;
				}
				goto IL_0120;
			__obf_state_91_28:
				if (((ByteString)(((FightPlayer)(other)).EncKey)).Length != 0)
				{
					goto __obf_state_91_36;
				}
				goto IL_05b7;
			__obf_state_91_36:
				((FightPlayer)(this)).EncKey = (ByteString)(((FightPlayer)(other)).EncKey);
				goto IL_05b7;
			__obf_state_91_24:
				((RoleOssInfo)(((FightPlayer)(this)).OssInfo)).MergeFrom((RoleOssInfo)(((FightPlayer)(other)).OssInfo));
				goto IL_00ff;
			__obf_state_91_47:
				((PvpExtraData)(((FightPlayer)(this)).PvpData)).MergeFrom((PvpExtraData)(((FightPlayer)(other)).PvpData));
				goto IL_063b;
			__obf_state_91_45:
				if (((FightPlayer)(other)).Score != 0)
				{
					goto __obf_state_91_26;
				}
				goto IL_02a6;
			__obf_state_91_18:
				((FightPlayer)(this)).IsRobot = (((FightPlayer)(other)).IsRobot);
				goto IL_038b;
			__obf_state_91_17:
				if (((FightPlayer)(other)).IsRobot != 0)
				{
					goto __obf_state_91_18;
				}
				goto IL_038b;
			__obf_state_91_49:
				if (other.cellBoxTeam_ != null)
				{
					goto __obf_state_91_11;
				}
				goto IL_028b;
			__obf_state_91_35:
				if (((FightPlayer)(other)).ZoneId != 0)
				{
					goto __obf_state_91_52;
				}
				goto IL_012b;
			__obf_state_91_15:
				((FightPlayer)(this)).Order = (((FightPlayer)(other)).Order);
				goto IL_0550;
			__obf_state_91_1:
				((PveExtraData)(((FightPlayer)(this)).PveData)).MergeFrom((PveExtraData)(((FightPlayer)(other)).PveData));
				goto IL_0275;
			__obf_state_91_26:
				((FightPlayer)(this)).Score = (((FightPlayer)(other)).Score);
				goto IL_02a6;
			__obf_state_91_9:
				if (((FightPlayer)(other)).TconndBusid != 0)
				{
					goto __obf_state_91_5;
				}
				goto IL_04a0;
			__obf_state_91_52:
				((FightPlayer)(this)).ZoneId = (((FightPlayer)(other)).ZoneId);
				goto IL_012b;
			__obf_state_91_8:
				if (clientVersion_ == null)
				{
					goto __obf_state_91_30;
				}
				goto IL_0566;
			__obf_state_91_42:
				if (((FightPlayer)(other)).IconFrame != 0)
				{
					goto __obf_state_91_34;
				}
				goto IL_01c7;
			__obf_state_91_default:
				if (((FightPlayer)(other)).Gid != 0L)
				{
					goto __obf_state_91_29;
				}
				goto IL_0586;
			__obf_state_91_20:
				((FightPlayer)(this)).Sid = (((FightPlayer)(other)).Sid);
				goto IL_0115;
			__obf_state_91_0:
				if (((FightPlayer)(other)).PlatPic.Length != 0)
				{
					goto __obf_state_91_14;
				}
				goto IL_05cd;
			__obf_state_91_48:
				((FightPlayer)(this)).PublicIpPort = (ByteString)(((FightPlayer)(other)).PublicIpPort);
				goto IL_044a;
			__obf_state_91_6:
				if (ossInfo_ == null)
				{
					goto __obf_state_91_44;
				}
				goto IL_0625;
			__obf_state_91_40:
				((FightPlayer)(this)).Name = (ByteString)(((FightPlayer)(other)).Name);
				goto IL_0280;
			__obf_state_91_51:
				if (((FightPlayer)(other)).SecretNum != 0)
				{
					goto __obf_state_91_37;
				}
				goto IL_0739;
			__obf_state_91_46:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_028b:
				goto __obf_state_91_10;
			IL_0586:
				goto __obf_state_91_35;
			IL_010a:
				goto __obf_state_91_50;
			IL_03c1:
				goto __obf_state_91_38;
			IL_012b:
				goto __obf_state_91_51;
			IL_0120:
				goto __obf_state_91_1;
			IL_038b:
				goto __obf_state_91_33;
			IL_063b:
				goto __obf_state_91_13;
			IL_02a6:
				goto __obf_state_91_42;
			IL_05b7:
				goto __obf_state_91_39;
			IL_044a:
				goto __obf_state_91_9;
			IL_0115:
				goto __obf_state_91_17;
			IL_0625:
				goto __obf_state_91_24;
			IL_0566:
				goto __obf_state_91_16;
			IL_02dc:
				goto __obf_state_91_46;
			IL_0739:
				goto __obf_state_91_28;
			IL_04a0:
				goto __obf_state_91_4;
			IL_066d:
				goto __obf_state_91_23;
			IL_01d2:
				goto __obf_state_91_47;
			IL_01c7:
				goto __obf_state_91_0;
			IL_01a0:
				goto __obf_state_91_22;
			IL_0280:
				goto __obf_state_91_25;
			IL_0550:
				goto __obf_state_91_45;
			IL_00ff:
				goto __obf_state_91_31;
			IL_05cd:
				goto __obf_state_91_19;
			IL_0275:
				goto __obf_state_91_49;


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
				int num = 59;
				while (true)
				{
					switch (num)
					{
					case 46:
						num = ((num2 != (uint)72) ? 26 : 17);
						continue;
					case 23:
						num = ((num2 <= (uint)16) ? 28 : 29);
						continue;
					case 37:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((FightPlayer)(this)).ClientVersion));
						break;
					case 22:
						num = ((num2 <= (uint)56) ? 49 : 54);
						continue;
					case 34:
						num = ((num2 != (uint)ExprUtility.Xor((-481641651), (-481641513))) ? 6 : 21);
						continue;
					case 35:
						if (clientVersion_ == null)
						{
							num = 52;
							continue;
						}
						goto IL_0184;
					case 24:
						((FightPlayer)(this)).IconFrame = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 58:
						num = ((num2 != (uint)104) ? 36 : 12);
						continue;
					case 50:
						if (num2 != (uint)ExprUtility.Add((-890109571), (890109613)))
						{
							goto IL_04c5;
						}
						num = 13;
						continue;
					case 30:
						if (num2 != (uint)56)
						{
							goto IL_04c5;
						}
						num = 15;
						continue;
					case 41:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((FightPlayer)(this)).OssInfo));
						break;
					case 31:
						((FightPlayer)(this)).IsRobot = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 53:
						((FightPlayer)(this)).ZoneBusid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 21:
						if (pveData_ == null)
						{
							num = 16;
							continue;
						}
						goto IL_08c3;
					case 51:
						if (num2 == (uint)16)
						{
							num = 7;
							continue;
						}
						goto IL_04c5;
					case 16:
						((FightPlayer)(this)).PveData = (PveExtraData)(new PveExtraData());
						goto IL_08c3;
					case 49:
						num = ((num2 == (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 53 : 30);
						continue;
					case 48:
						((FightPlayer)(this)).OssInfo = (RoleOssInfo)(new RoleOssInfo());
						goto IL_056d;
					case 60:
						num = ((num2 <= (uint)(537900291 ^ 0x200FB563)) ? 45 : 58);
						continue;
					case 19:
						((FightPlayer)(this)).GroupId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if (num2 != (uint)ExprUtility.Xor((537900291), (537900387)))
						{
							goto IL_04c5;
						}
						num = 31;
						continue;
					case 5:
						if (num2 != (uint)ExprUtility.Add((-171522565), (171522685)))
						{
							goto IL_04c5;
						}
						num = 24;
						continue;
					case 18:
						((FightPlayer)(this)).Gid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 36:
						num = ((num2 != (uint)(112)) ? 5 : 33);
						continue;
					case 59:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 38;
							continue;
						}
						return;
					case 29:
						num = ((num2 != (uint)(24)) ? 1 : 3);
						continue;
					case 25:
						num = ((num2 > (uint)(146)) ? 34 : 57);
						continue;
					case 12:
						((FightPlayer)(this)).Order = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						((FightPlayer)(this)).MatchVersion = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 10:
						((FightPlayer)(this)).EncKey = (ByteString)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBytes());
						break;
					case 33:
						((FightPlayer)(this)).Score = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 40:
						((FightPlayer)(this)).Sid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 47:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((FightPlayer)(this)).PveData));
						break;
					case 28:
						num = ((num2 != (uint)8) ? 51 : 18);
						continue;
					case 57:
						num = ((num2 == (uint)(130)) ? 56 : 20);
						continue;
					case 14:
						num = ((num2 > (uint)(42)) ? 22 : 23);
						continue;
					case 54:
						num = ((num2 != (uint)66) ? 46 : 55);
						continue;
					case 42:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((FightPlayer)(this)).PvpData));
						break;
					case 32:
						((FightPlayer)(this)).PvpData = (PvpExtraData)(new PvpExtraData());
						goto IL_031f;
					case 43:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((FightPlayer)(this)).CellBoxTeam));
						break;
					case 3:
						((FightPlayer)(this)).SecretNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 52:
						((FightPlayer)(this)).ClientVersion = (ClientVersionMsg)(new ClientVersionMsg());
						goto IL_0184;
					case 39:
						num = ((num2 <= (uint)(120)) ? 60 : 25);
						continue;
					case 20:
						num = ((num2 == (uint)(0x17CF41DD ^ 399458647)) ? 4 : 8);
						continue;
					case 8:
						if (num2 == (uint)(146))
						{
							num = 9;
							continue;
						}
						goto IL_04c5;
					case 1:
						num = ((num2 == (uint)34) ? 10 : 50);
						continue;
					case 27:
						((FightPlayer)(this)).CellBoxTeam = (CellBoxTeamInfo)(new CellBoxTeamInfo());
						goto IL_0287;
					default:
						num = ((num2 <= (uint)80) ? 14 : 39);
						continue;
					case 26:
						if (num2 == (uint)80)
						{
							num = 19;
							continue;
						}
						goto IL_04c5;
					case 4:
						if (ossInfo_ == null)
						{
							num = 48;
							continue;
						}
						goto IL_056d;
					case 17:
						((FightPlayer)(this)).TconndBusid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((FightPlayer)(this)).ZoneId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						if (pvpData_ == null)
						{
							num = 32;
							continue;
						}
						goto IL_031f;
					case 44:
						if (cellBoxTeam_ == null)
						{
							num = 27;
							continue;
						}
						goto IL_0287;
					case 11:
						if (num2 == (uint)170)
						{
							num = 35;
							continue;
						}
						goto IL_04c5;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 56:
						((FightPlayer)(this)).PlatPic = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 6:
						num = ((num2 != (uint)162) ? 11 : 44);
						continue;
					case 55:
						((FightPlayer)(this)).PublicIpPort = (ByteString)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBytes());
						break;
					case 45:
						num = ((num2 == (uint)(88)) ? 40 : 2);
						continue;
					case 13:
						{
							((FightPlayer)(this)).Name = (ByteString)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBytes());
							break;
						}
						IL_04c5:
						num = 0;
						continue;
						IL_0287:
						num = 43;
						continue;
						IL_056d:
						num = 41;
						continue;
						IL_031f:
						num = 42;
						continue;
						IL_0184:
						num = 37;
						continue;
						IL_08c3:
						num = 47;
						continue;
					}
					break;
				}
			}
		}
	}
}
