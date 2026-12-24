namespace Vcm.Protocol
{
	public sealed class PlayerFightDetail : IMessage<PlayerFightDetail>, IMessage, IEquatable<PlayerFightDetail>, IDeepCloneable<PlayerFightDetail>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PlayerFightDetail> _parser = new MessageParser<PlayerFightDetail>(() => new PlayerFightDetail());

		private UnknownFieldSet _unknownFields;

		public const int BasicInfoFieldNumber = 1;

		private PlayerBasicInfo basicInfo_;

		public const int ResultFieldNumber = 2;

		private int result_;

		public const int BonusFieldNumber = 3;

		private static readonly FieldCodec<ItemMsg> _repeated_bonus_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((2138361805), (-2138361779))), (MessageParser<ItemMsg>)(ItemMsg.Parser));

		private readonly RepeatedField<ItemMsg> bonus_;

		public const int GroupBonusFieldNumber = 4;

		private static readonly FieldCodec<ItemMsg> _repeated_groupBonus_codec = FieldCodec.ForMessage(((uint)34), (MessageParser<ItemMsg>)(ItemMsg.Parser));

		private readonly RepeatedField<ItemMsg> groupBonus_;

		public const int FightDetailFieldNumber = 5;

		private FightDetail fightDetail_;

		public const int PassTimeFieldNumber = 6;

		private int passTime_;

		public const int FastestPassTimeFieldNumber = 7;

		private int fastestPassTime_;

		public const int ScoreFieldNumber = 8;

		private int score_;

		public const int PrivilegeFieldNumber = 9;

		private DungeonPrivilege privilege_;

		public const int StateFieldNumber = 10;

		private int state_;

		[DebuggerNonUserCode]
		public static MessageParser<PlayerFightDetail> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModulePveReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PlayerFightDetail.Descriptor;

		[DebuggerNonUserCode]
		public PlayerBasicInfo BasicInfo
		{
			get
			{
				return basicInfo_;
			}
			set
			{
				basicInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Result
		{
			get
			{
				return result_;
			}
			set
			{
				result_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ItemMsg> Bonus => bonus_;

		[DebuggerNonUserCode]
		public RepeatedField<ItemMsg> GroupBonus => groupBonus_;

		[DebuggerNonUserCode]
		public FightDetail FightDetail
		{
			get
			{
				return fightDetail_;
			}
			set
			{
				fightDetail_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PassTime
		{
			get
			{
				return passTime_;
			}
			set
			{
				passTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FastestPassTime
		{
			get
			{
				return fastestPassTime_;
			}
			set
			{
				fastestPassTime_ = value;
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
		public DungeonPrivilege Privilege
		{
			get
			{
				return privilege_;
			}
			set
			{
				privilege_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int State
		{
			get
			{
				return state_;
			}
			set
			{
				state_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PlayerFightDetail()
		{
			bonus_ = new RepeatedField<ItemMsg>();
			groupBonus_ = new RepeatedField<ItemMsg>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public PlayerFightDetail(PlayerFightDetail other)
		{
			int num = 9;
			PlayerFightDetail playerFightDetail4 = default;
			object obj3 = default;
			PlayerFightDetail playerFightDetail8 = default;
			PlayerFightDetail playerFightDetail3 = default;
			PlayerFightDetail playerFightDetail9 = default;
			object obj6 = default;
			PlayerFightDetail playerFightDetail6 = default;
			PlayerFightDetail playerFightDetail = default;
			object obj = default;
			while (true)
			{
				PlayerFightDetail playerFightDetail7;
				object obj5;
				PlayerFightDetail playerFightDetail5;
				object obj4;
				PlayerFightDetail playerFightDetail2;
				object obj2;
				switch (num)
				{
				case 2:
					playerFightDetail4.basicInfo_ = (PlayerBasicInfo)obj3;
					result_ = other.result_;
					bonus_ = ((RepeatedField<ItemMsg>)(other.bonus_)).Clone();
					groupBonus_ = ((RepeatedField<ItemMsg>)(other.groupBonus_)).Clone();
					if (other.fightDetail_ == null)
					{
						playerFightDetail8 = this;
						num = 5;
					}
					else
					{
						playerFightDetail8 = this;
						num = 7;
					}
					break;
				default:
					this..ctor();
					if (other.basicInfo_ == null)
					{
						playerFightDetail3 = this;
						num = 1;
					}
					else
					{
						playerFightDetail3 = this;
						num = 3;
					}
					break;
				case 4:
					playerFightDetail9.fightDetail_ = (FightDetail)obj6;
					passTime_ = other.passTime_;
					fastestPassTime_ = other.fastestPassTime_;
					score_ = other.score_;
					if (other.privilege_ == null)
					{
						playerFightDetail6 = this;
						num = 8;
					}
					else
					{
						playerFightDetail6 = this;
						num = 6;
					}
					break;
				case 7:
					playerFightDetail7 = playerFightDetail8;
					obj5 = ((FightDetail)(other.fightDetail_)).Clone();
					goto IL_0174;
				case 8:
					playerFightDetail5 = playerFightDetail6;
					obj4 = null;
					goto IL_019d;
				case 5:
					playerFightDetail7 = playerFightDetail8;
					obj5 = null;
					goto IL_0174;
				case 6:
					playerFightDetail5 = playerFightDetail6;
					obj4 = ((DungeonPrivilege)(other.privilege_)).Clone();
					goto IL_019d;
				case 1:
					playerFightDetail2 = playerFightDetail3;
					obj2 = null;
					goto IL_014d;
				case 3:
					playerFightDetail2 = playerFightDetail3;
					obj2 = ((PlayerBasicInfo)(other.basicInfo_)).Clone();
					goto IL_014d;
				case 0:
					{
						playerFightDetail.privilege_ = (DungeonPrivilege)obj;
						state_ = other.state_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_014d:
					obj3 = obj2;
					playerFightDetail4 = playerFightDetail2;
					num = 2;
					break;
					IL_019d:
					obj = obj4;
					playerFightDetail = playerFightDetail5;
					num = 0;
					break;
					IL_0174:
					obj6 = obj5;
					playerFightDetail9 = playerFightDetail7;
					num = 4;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public PlayerFightDetail Clone()
		{
			return new PlayerFightDetail(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PlayerFightDetail)(this)).Equals((PlayerFightDetail)(other as PlayerFightDetail));
		}

		[DebuggerNonUserCode]
		public bool Equals(PlayerFightDetail other)
		{
			int num = ((other == null) ? 21 : 6);
			while (true)
			{
				switch (num)
				{
				case 19:
					num = ((!object.Equals(((PlayerFightDetail)(this)).FightDetail, ((PlayerFightDetail)(other)).FightDetail)) ? 18 : 0);
					break;
				case 6:
					num = ((other != this) ? 10 : 2);
					break;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)(0) != 0;
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					num = ((((PlayerFightDetail)(this)).FastestPassTime != ((PlayerFightDetail)(other)).FastestPassTime) ? 1 : 7);
					break;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 16:
					return (byte)(0) != 0;
				case 22:
					return (byte)(0) != 0;
				case 15:
					num = ((!object.Equals(((PlayerFightDetail)(this)).Privilege, ((PlayerFightDetail)(other)).Privilege)) ? 16 : 20);
					break;
				case 23:
					num = ((!((RepeatedField<ItemMsg>)(groupBonus_)).Equals((RepeatedField<ItemMsg>)(other.groupBonus_))) ? 3 : 19);
					break;
				case 4:
					num = (((RepeatedField<ItemMsg>)(bonus_)).Equals((RepeatedField<ItemMsg>)(other.bonus_)) ? 23 : 12);
					break;
				case 18:
					return (byte)(0) != 0;
				case 8:
					num = ((((PlayerFightDetail)(this)).Result == ((PlayerFightDetail)(other)).Result) ? 4 : 14);
					break;
				default:
					return (byte)(0) != 0;
				case 10:
					num = (object.Equals(((PlayerFightDetail)(this)).BasicInfo, ((PlayerFightDetail)(other)).BasicInfo) ? 8 : 5);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((PlayerFightDetail)(this)).Score == ((PlayerFightDetail)(other)).Score) ? 15 : 22);
					break;
				case 20:
					num = ((((PlayerFightDetail)(this)).State == ((PlayerFightDetail)(other)).State) ? 11 : 17);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
					num = ((((PlayerFightDetail)(this)).PassTime != ((PlayerFightDetail)(other)).PassTime) ? 9 : 13);
					break;
				case 3:
					return (byte)(0) != 0;
				case 11:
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
				default:
					num2 = 1;
					if (basicInfo_ != null)
					{
						num = 15;
						continue;
					}
					goto IL_024e;
				case 2:
					num2 ^= ((PlayerFightDetail)(this)).Score.GetHashCode();
					goto IL_0259;
				case 8:
					num2 ^= ((PlayerFightDetail)(this)).FightDetail.GetHashCode();
					goto IL_01dd;
				case 0:
					if (((PlayerFightDetail)(this)).Score != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0259;
				case 7:
					num2 = ExprUtility.Xor((num2), (((PlayerFightDetail)(this)).PassTime.GetHashCode()));
					goto IL_026f;
				case 3:
					if (privilege_ != null)
					{
						num = 12;
						continue;
					}
					goto IL_0188;
				case 10:
					num2 ^= ((PlayerFightDetail)(this)).FastestPassTime.GetHashCode();
					goto IL_0216;
				case 15:
					num2 ^= ((PlayerFightDetail)(this)).BasicInfo.GetHashCode();
					goto IL_024e;
				case 6:
					if (((PlayerFightDetail)(this)).FastestPassTime != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0216;
				case 11:
					if (((PlayerFightDetail)(this)).State != 0)
					{
						num = 13;
						continue;
					}
					goto IL_02ab;
				case 14:
					if (((PlayerFightDetail)(this)).PassTime != 0)
					{
						num = 7;
						continue;
					}
					goto IL_026f;
				case 16:
					num2 ^= bonus_.GetHashCode();
					num2 ^= groupBonus_.GetHashCode();
					if (fightDetail_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_01dd;
				case 12:
					num2 ^= ((PlayerFightDetail)(this)).Privilege.GetHashCode();
					goto IL_0188;
				case 1:
					if (((PlayerFightDetail)(this)).Result != 0)
					{
						num = 4;
						continue;
					}
					goto IL_017d;
				case 4:
					num2 ^= ((PlayerFightDetail)(this)).Result.GetHashCode();
					goto IL_017d;
				case 5:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 13:
					num2 ^= ((PlayerFightDetail)(this)).State.GetHashCode();
					goto IL_02ab;
				case 9:
					{
						if (_unknownFields != null)
						{
							num = 5;
							continue;
						}
						break;
					}
					IL_024e:
					num = 1;
					continue;
					IL_017d:
					num = 16;
					continue;
					IL_01dd:
					num = 14;
					continue;
					IL_02ab:
					num = 9;
					continue;
					IL_0259:
					num = 3;
					continue;
					IL_0216:
					num = 0;
					continue;
					IL_0188:
					num = 11;
					continue;
					IL_026f:
					num = 6;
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
						goto __obf_state_1023_default;
			__obf_state_1023_default:
				if (basicInfo_ != null)
				{
					goto __obf_state_1023_15;
				}
				goto IL_00d3;
			__obf_state_1023_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerFightDetail)(this)).PassTime));
				goto IL_005e;
			__obf_state_1023_8:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1023_10:
				if (privilege_ != null)
				{
					goto __obf_state_1023_1;
				}
				goto IL_00f3;
			__obf_state_1023_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x21E7AF9D ^ 568831959))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((PlayerFightDetail)(this)).Privilege));
				goto IL_00f3;
			__obf_state_1023_14:
				if (_unknownFields != null)
				{
					goto __obf_state_1023_8;
				}
				return;
			__obf_state_1023_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-890109571), (890109613)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((PlayerFightDetail)(this)).FightDetail));
				goto IL_0189;
			__obf_state_1023_5:
				((RepeatedField<ItemMsg>)(bonus_)).WriteTo(ref output, (FieldCodec<ItemMsg>)(_repeated_bonus_codec));
				((RepeatedField<ItemMsg>)(groupBonus_)).WriteTo(ref output, (FieldCodec<ItemMsg>)(_repeated_groupBonus_codec));
				if (fightDetail_ != null)
				{
					goto __obf_state_1023_13;
				}
				goto IL_0189;
			__obf_state_1023_4:
				if (((PlayerFightDetail)(this)).Score != 0)
				{
					goto __obf_state_1023_0;
				}
				goto IL_0315;
			__obf_state_1023_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerFightDetail)(this)).Score));
				goto IL_0315;
			__obf_state_1023_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((PlayerFightDetail)(this)).BasicInfo));
				goto IL_00d3;
			__obf_state_1023_3:
				if (((PlayerFightDetail)(this)).FastestPassTime != 0)
				{
					goto __obf_state_1023_12;
				}
				goto IL_0073;
			__obf_state_1023_17:
				if (((PlayerFightDetail)(this)).State != 0)
				{
					goto __obf_state_1023_16;
				}
				goto IL_0348;
			__obf_state_1023_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerFightDetail)(this)).FastestPassTime));
				goto IL_0073;
			__obf_state_1023_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerFightDetail)(this)).Result));
				goto IL_026f;
			__obf_state_1023_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerFightDetail)(this)).State));
				goto IL_0348;
			__obf_state_1023_6:
				if (((PlayerFightDetail)(this)).Result != 0)
				{
					goto __obf_state_1023_2;
				}
				goto IL_026f;
			__obf_state_1023_11:
				{
					if (((PlayerFightDetail)(this)).PassTime != 0)
					{
						goto __obf_state_1023_7;
					}
					goto IL_005e;
				}
			IL_00d3:
				goto __obf_state_1023_6;
			IL_026f:
				goto __obf_state_1023_5;
			IL_00f3:
				goto __obf_state_1023_17;
			IL_0348:
				goto __obf_state_1023_14;
			IL_0073:
				goto __obf_state_1023_4;
			IL_0315:
				goto __obf_state_1023_10;
			IL_005e:
				goto __obf_state_1023_3;
			IL_0189:
				goto __obf_state_1023_11;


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
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PlayerFightDetail)(this)).FastestPassTime))));
					goto IL_0059;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PlayerFightDetail)(this)).State))));
					goto IL_019a;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PlayerFightDetail)(this)).PassTime));
					goto IL_012c;
				case 11:
					if (((PlayerFightDetail)(this)).State != 0)
					{
						num = 4;
						continue;
					}
					goto IL_019a;
				default:
					num2 = 0;
					if (basicInfo_ != null)
					{
						num = 13;
						continue;
					}
					goto IL_0305;
				case 5:
					if (privilege_ != null)
					{
						num = 15;
						continue;
					}
					goto IL_0112;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((PlayerFightDetail)(this)).Result))));
					goto IL_0231;
				case 3:
					if (_unknownFields != null)
					{
						num = 14;
						continue;
					}
					break;
				case 6:
					if (((PlayerFightDetail)(this)).FastestPassTime != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0059;
				case 2:
					if (((PlayerFightDetail)(this)).Result != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0231;
				case 15:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((PlayerFightDetail)(this)).Privilege));
					goto IL_0112;
				case 14:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 13:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((PlayerFightDetail)(this)).BasicInfo));
					goto IL_0305;
				case 9:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PlayerFightDetail)(this)).Score))));
					goto IL_02bd;
				case 16:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((PlayerFightDetail)(this)).FightDetail))));
					goto IL_01a5;
				case 1:
					if (((PlayerFightDetail)(this)).PassTime != 0)
					{
						num = 0;
						continue;
					}
					goto IL_012c;
				case 12:
					num2 += ((RepeatedField<ItemMsg>)(bonus_)).CalculateSize((FieldCodec<ItemMsg>)(_repeated_bonus_codec));
					num2 += ((RepeatedField<ItemMsg>)(groupBonus_)).CalculateSize((FieldCodec<ItemMsg>)(_repeated_groupBonus_codec));
					if (fightDetail_ != null)
					{
						num = 16;
						continue;
					}
					goto IL_01a5;
				case 17:
					{
						if (((PlayerFightDetail)(this)).Score != 0)
						{
							num = 9;
							continue;
						}
						goto IL_02bd;
					}
					IL_0305:
					num = 2;
					continue;
					IL_0059:
					num = 17;
					continue;
					IL_01a5:
					num = 1;
					continue;
					IL_02bd:
					num = 5;
					continue;
					IL_012c:
					num = 6;
					continue;
					IL_0231:
					num = 12;
					continue;
					IL_019a:
					num = 3;
					continue;
					IL_0112:
					num = 11;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PlayerFightDetail other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1024_default;
			__obf_state_1024_22:
				((PlayerFightDetail)(this)).BasicInfo = (PlayerBasicInfo)(new PlayerBasicInfo());
				goto IL_0173;
			__obf_state_1024_4:
				if (privilege_ == null)
				{
					goto __obf_state_1024_9;
				}
				goto IL_0168;
			__obf_state_1024_16:
				((PlayerBasicInfo)(((PlayerFightDetail)(this)).BasicInfo)).MergeFrom((PlayerBasicInfo)(((PlayerFightDetail)(other)).BasicInfo));
				goto IL_0365;
			__obf_state_1024_18:
				((PlayerFightDetail)(this)).Score = (((PlayerFightDetail)(other)).Score);
				goto IL_008f;
			__obf_state_1024_20:
				((FightDetail)(((PlayerFightDetail)(this)).FightDetail)).MergeFrom((FightDetail)(((PlayerFightDetail)(other)).FightDetail));
				goto IL_0072;
			__obf_state_1024_14:
				((PlayerFightDetail)(this)).State = (((PlayerFightDetail)(other)).State);
				goto IL_02ef;
			__obf_state_1024_15:
				((PlayerFightDetail)(this)).PassTime = (((PlayerFightDetail)(other)).PassTime);
				goto IL_0138;
			__obf_state_1024_1:
				if (((PlayerFightDetail)(other)).PassTime != 0)
				{
					goto __obf_state_1024_15;
				}
				goto IL_0138;
			__obf_state_1024_8:
				((PlayerFightDetail)(this)).FastestPassTime = (((PlayerFightDetail)(other)).FastestPassTime);
				goto IL_02b3;
			__obf_state_1024_5:
				if (((PlayerFightDetail)(other)).Result != 0)
				{
					goto __obf_state_1024_10;
				}
				goto IL_022e;
			__obf_state_1024_default:
				if (other.basicInfo_ != null)
				{
					goto __obf_state_1024_3;
				}
				goto IL_0365;
			__obf_state_1024_13:
				((PlayerFightDetail)(this)).FightDetail = (FightDetail)(new FightDetail());
				goto IL_00d6;
			__obf_state_1024_0:
				((RepeatedField<ItemMsg>)(bonus_)).Add((IEnumerable<ItemMsg>)(other.bonus_));
				((RepeatedField<ItemMsg>)(groupBonus_)).Add((IEnumerable<ItemMsg>)(other.groupBonus_));
				if (other.fightDetail_ != null)
				{
					goto __obf_state_1024_19;
				}
				goto IL_0072;
			__obf_state_1024_10:
				((PlayerFightDetail)(this)).Result = (((PlayerFightDetail)(other)).Result);
				goto IL_022e;
			__obf_state_1024_19:
				if (fightDetail_ == null)
				{
					goto __obf_state_1024_13;
				}
				goto IL_00d6;
			__obf_state_1024_12:
				if (((PlayerFightDetail)(other)).State != 0)
				{
					goto __obf_state_1024_14;
				}
				goto IL_02ef;
			__obf_state_1024_3:
				if (basicInfo_ == null)
				{
					goto __obf_state_1024_22;
				}
				goto IL_0173;
			__obf_state_1024_9:
				((PlayerFightDetail)(this)).Privilege = (DungeonPrivilege)(new DungeonPrivilege());
				goto IL_0168;
			__obf_state_1024_6:
				((DungeonPrivilege)(((PlayerFightDetail)(this)).Privilege)).MergeFrom((DungeonPrivilege)(((PlayerFightDetail)(other)).Privilege));
				goto IL_0223;
			__obf_state_1024_7:
				if (other.privilege_ != null)
				{
					goto __obf_state_1024_4;
				}
				goto IL_0223;
			__obf_state_1024_17:
				if (((PlayerFightDetail)(other)).FastestPassTime != 0)
				{
					goto __obf_state_1024_8;
				}
				goto IL_02b3;
			__obf_state_1024_2:
				if (((PlayerFightDetail)(other)).Score != 0)
				{
					goto __obf_state_1024_18;
				}
				goto IL_008f;
			__obf_state_1024_11:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0072:
				goto __obf_state_1024_1;
			IL_0223:
				goto __obf_state_1024_12;
			IL_008f:
				goto __obf_state_1024_7;
			IL_0365:
				goto __obf_state_1024_5;
			IL_00d6:
				goto __obf_state_1024_20;
			IL_0173:
				goto __obf_state_1024_16;
			IL_0168:
				goto __obf_state_1024_6;
			IL_022e:
				goto __obf_state_1024_0;
			IL_02b3:
				goto __obf_state_1024_2;
			IL_0138:
				goto __obf_state_1024_17;
			IL_02ef:
				goto __obf_state_1024_11;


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
				int num = 22;
				while (true)
				{
					switch (num)
					{
					case 24:
						if (privilege_ == null)
						{
							num = 3;
							continue;
						}
						goto IL_00ca;
					case 25:
						((PlayerFightDetail)(this)).BasicInfo = (PlayerBasicInfo)(new PlayerBasicInfo());
						goto IL_0355;
					case 2:
						((RepeatedField<ItemMsg>)(bonus_)).AddEntriesFrom(ref input, (FieldCodec<ItemMsg>)(_repeated_bonus_codec));
						break;
					case 9:
						if (num2 != (uint)16)
						{
							goto IL_00e0;
						}
						num = 5;
						continue;
					case 22:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 18;
							continue;
						}
						return;
					case 21:
						if (num2 != (uint)(42))
						{
							goto IL_00e0;
						}
						num = 1;
						continue;
					case 20:
						num = ((num2 <= (uint)16) ? 4 : 16);
						continue;
					case 29:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((PlayerFightDetail)(this)).BasicInfo));
						break;
					case 7:
						num = ((num2 != (uint)34) ? 21 : 15);
						continue;
					case 23:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((PlayerFightDetail)(this)).FightDetail));
						break;
					case 6:
						((PlayerFightDetail)(this)).PassTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						if (num2 != (uint)56)
						{
							goto IL_00e0;
						}
						num = 14;
						continue;
					case 1:
						if (fightDetail_ == null)
						{
							num = 17;
							continue;
						}
						goto IL_02b9;
					case 28:
						num = ((num2 != (uint)(2107430259 ^ 0x7D9CD543)) ? 13 : 6);
						continue;
					case 4:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 10 : 9);
						continue;
					case 26:
						num = ((num2 <= (uint)56) ? 28 : 30);
						continue;
					case 0:
						num = ((num2 != (uint)(0x21E7AF9D ^ 568831959)) ? 12 : 24);
						continue;
					case 30:
						num = ((num2 != (uint)64) ? 0 : 11);
						continue;
					case 3:
						((PlayerFightDetail)(this)).Privilege = (DungeonPrivilege)(new DungeonPrivilege());
						goto IL_00ca;
					case 11:
						((PlayerFightDetail)(this)).Score = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						if (num2 != (uint)80)
						{
							goto IL_00e0;
						}
						num = 19;
						continue;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 27:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((PlayerFightDetail)(this)).Privilege));
						break;
					case 10:
						if (basicInfo_ == null)
						{
							num = 25;
							continue;
						}
						goto IL_0355;
					case 19:
						((PlayerFightDetail)(this)).State = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						num = ((num2 == (uint)(26)) ? 2 : 7);
						continue;
					default:
						num = ((num2 <= (uint)(42)) ? 20 : 26);
						continue;
					case 14:
						((PlayerFightDetail)(this)).FastestPassTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						((RepeatedField<ItemMsg>)(groupBonus_)).AddEntriesFrom(ref input, (FieldCodec<ItemMsg>)(_repeated_groupBonus_codec));
						break;
					case 5:
						((PlayerFightDetail)(this)).Result = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						{
							((PlayerFightDetail)(this)).FightDetail = (FightDetail)(new FightDetail());
							goto IL_02b9;
						}
						IL_02b9:
						num = 23;
						continue;
						IL_00e0:
						num = 8;
						continue;
						IL_00ca:
						num = 27;
						continue;
						IL_0355:
						num = 29;
						continue;
					}
					break;
				}
			}
		}
	}
}
