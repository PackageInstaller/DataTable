namespace Vcm.Protocol
{
	public sealed class ZoneCoachTowerMainInfoResp : IMessage<ZoneCoachTowerMainInfoResp>, IMessage, IEquatable<ZoneCoachTowerMainInfoResp>, IDeepCloneable<ZoneCoachTowerMainInfoResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCoachTowerMainInfoResp> _parser = new MessageParser<ZoneCoachTowerMainInfoResp>(() => new ZoneCoachTowerMainInfoResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int CoachLvFieldNumber = 2;

		private int coachLv_;

		public const int RankPerFieldNumber = 3;

		private int rankPer_;

		public const int TodaySupplyTimesFieldNumber = 4;

		private int todaySupplyTimes_;

		public const int LastSupplyTsFieldNumber = 5;

		private long lastSupplyTs_;

		public const int IsSupplySendFieldNumber = 6;

		private bool isSupplySend_;

		public const int LastSeasonLvFieldNumber = 7;

		private int lastSeasonLv_;

		public const int LastSeasonRankPerFieldNumber = 8;

		private int lastSeasonRankPer_;

		public const int NewSeasonFlagFieldNumber = 9;

		private int newSeasonFlag_;

		public const int MaxPrivilegePointFieldNumber = 11;

		private int maxPrivilegePoint_;

		public const int MaxPrivilegeNumFieldNumber = 12;

		private int maxPrivilegeNum_;

		public const int SupplyDeliveryTimeFieldNumber = 13;

		private int supplyDeliveryTime_;

		public const int SupplyDeliveryItemIdFieldNumber = 14;

		private int supplyDeliveryItemId_;

		public const int SupplyDeliveryItemCountFieldNumber = 15;

		private int supplyDeliveryItemCount_;

		public const int NoRankingFieldNumber = 16;

		private int noRanking_;

		public const int PrivilegeListFieldNumber = 21;

		private static readonly FieldCodec<ZoneCoachTowerPrivilegeInfo> _repeated_privilegeList_codec = FieldCodec.ForMessage(((uint)170), (MessageParser<ZoneCoachTowerPrivilegeInfo>)(ZoneCoachTowerPrivilegeInfo.Parser));

		private readonly RepeatedField<ZoneCoachTowerPrivilegeInfo> privilegeList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCoachTowerMainInfoResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCoachTowerReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCoachTowerMainInfoResp.Descriptor;

		[DebuggerNonUserCode]
		public RetInfo RetInfo
		{
			get
			{
				return retInfo_;
			}
			set
			{
				retInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CoachLv
		{
			get
			{
				return coachLv_;
			}
			set
			{
				coachLv_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RankPer
		{
			get
			{
				return rankPer_;
			}
			set
			{
				rankPer_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TodaySupplyTimes
		{
			get
			{
				return todaySupplyTimes_;
			}
			set
			{
				todaySupplyTimes_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long LastSupplyTs
		{
			get
			{
				return lastSupplyTs_;
			}
			set
			{
				lastSupplyTs_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool IsSupplySend
		{
			get
			{
				return isSupplySend_;
			}
			set
			{
				isSupplySend_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LastSeasonLv
		{
			get
			{
				return lastSeasonLv_;
			}
			set
			{
				lastSeasonLv_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LastSeasonRankPer
		{
			get
			{
				return lastSeasonRankPer_;
			}
			set
			{
				lastSeasonRankPer_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NewSeasonFlag
		{
			get
			{
				return newSeasonFlag_;
			}
			set
			{
				newSeasonFlag_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxPrivilegePoint
		{
			get
			{
				return maxPrivilegePoint_;
			}
			set
			{
				maxPrivilegePoint_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxPrivilegeNum
		{
			get
			{
				return maxPrivilegeNum_;
			}
			set
			{
				maxPrivilegeNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SupplyDeliveryTime
		{
			get
			{
				return supplyDeliveryTime_;
			}
			set
			{
				supplyDeliveryTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SupplyDeliveryItemId
		{
			get
			{
				return supplyDeliveryItemId_;
			}
			set
			{
				supplyDeliveryItemId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SupplyDeliveryItemCount
		{
			get
			{
				return supplyDeliveryItemCount_;
			}
			set
			{
				supplyDeliveryItemCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NoRanking
		{
			get
			{
				return noRanking_;
			}
			set
			{
				noRanking_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCoachTowerPrivilegeInfo> PrivilegeList => privilegeList_;

		[DebuggerNonUserCode]
		public ZoneCoachTowerMainInfoResp()
		{
			privilegeList_ = new RepeatedField<ZoneCoachTowerPrivilegeInfo>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneCoachTowerMainInfoResp(ZoneCoachTowerMainInfoResp other)
		{
			int num = 2;
			ZoneCoachTowerMainInfoResp zoneCoachTowerMainInfoResp2 = default;
			ZoneCoachTowerMainInfoResp zoneCoachTowerMainInfoResp = default;
			object obj = default;
			while (true)
			{
				ZoneCoachTowerMainInfoResp zoneCoachTowerMainInfoResp3;
				object obj2;
				switch (num)
				{
				case 3:
					zoneCoachTowerMainInfoResp3 = zoneCoachTowerMainInfoResp2;
					obj2 = null;
					goto IL_0060;
				case 1:
					zoneCoachTowerMainInfoResp3 = zoneCoachTowerMainInfoResp2;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneCoachTowerMainInfoResp2 = this;
						num = 3;
					}
					else
					{
						zoneCoachTowerMainInfoResp2 = this;
						num = 1;
					}
					break;
				case 0:
					{
						zoneCoachTowerMainInfoResp.retInfo_ = (RetInfo)obj;
						coachLv_ = other.coachLv_;
						rankPer_ = other.rankPer_;
						todaySupplyTimes_ = other.todaySupplyTimes_;
						lastSupplyTs_ = other.lastSupplyTs_;
						isSupplySend_ = other.isSupplySend_;
						lastSeasonLv_ = other.lastSeasonLv_;
						lastSeasonRankPer_ = other.lastSeasonRankPer_;
						newSeasonFlag_ = other.newSeasonFlag_;
						maxPrivilegePoint_ = other.maxPrivilegePoint_;
						maxPrivilegeNum_ = other.maxPrivilegeNum_;
						supplyDeliveryTime_ = other.supplyDeliveryTime_;
						supplyDeliveryItemId_ = other.supplyDeliveryItemId_;
						supplyDeliveryItemCount_ = other.supplyDeliveryItemCount_;
						noRanking_ = other.noRanking_;
						privilegeList_ = ((RepeatedField<ZoneCoachTowerPrivilegeInfo>)(other.privilegeList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneCoachTowerMainInfoResp = zoneCoachTowerMainInfoResp3;
					num = 0;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCoachTowerMainInfoResp Clone()
		{
			return new ZoneCoachTowerMainInfoResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCoachTowerMainInfoResp)(this)).Equals((ZoneCoachTowerMainInfoResp)(other as ZoneCoachTowerMainInfoResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCoachTowerMainInfoResp other)
		{
			int num = ((other == null) ? 0 : 17);
			while (true)
			{
				switch (num)
				{
				case 18:
					return (byte)(0) != 0;
				case 11:
					num = ((((ZoneCoachTowerMainInfoResp)(this)).NewSeasonFlag != ((ZoneCoachTowerMainInfoResp)(other)).NewSeasonFlag) ? 14 : 19);
					break;
				case 31:
					return (byte)(0) != 0;
				case 16:
					num = ((!object.Equals(((ZoneCoachTowerMainInfoResp)(this)).RetInfo, ((ZoneCoachTowerMainInfoResp)(other)).RetInfo)) ? 18 : 33);
					break;
				case 7:
					num = ((((ZoneCoachTowerMainInfoResp)(this)).LastSeasonRankPer == ((ZoneCoachTowerMainInfoResp)(other)).LastSeasonRankPer) ? 11 : 13);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					num = ((other == this) ? 27 : 16);
					break;
				case 33:
					num = ((((ZoneCoachTowerMainInfoResp)(this)).CoachLv == ((ZoneCoachTowerMainInfoResp)(other)).CoachLv) ? 6 : 21);
					break;
				case 10:
					return (byte)(0) != 0;
				case 6:
					num = ((((ZoneCoachTowerMainInfoResp)(this)).RankPer == ((ZoneCoachTowerMainInfoResp)(other)).RankPer) ? 5 : 29);
					break;
				case 30:
					num = ((((ZoneCoachTowerMainInfoResp)(this)).SupplyDeliveryItemCount != ((ZoneCoachTowerMainInfoResp)(other)).SupplyDeliveryItemCount) ? 1 : 25);
					break;
				case 24:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				case 8:
					num = (((RepeatedField<ZoneCoachTowerPrivilegeInfo>)(privilegeList_)).Equals((RepeatedField<ZoneCoachTowerPrivilegeInfo>)(other.privilegeList_)) ? 15 : 22);
					break;
				case 9:
					num = ((((ZoneCoachTowerMainInfoResp)(this)).IsSupplySend == ((ZoneCoachTowerMainInfoResp)(other)).IsSupplySend) ? 35 : 4);
					break;
				case 32:
					num = ((((ZoneCoachTowerMainInfoResp)(this)).SupplyDeliveryItemId == ((ZoneCoachTowerMainInfoResp)(other)).SupplyDeliveryItemId) ? 30 : 24);
					break;
				case 22:
					return (byte)(0) != 0;
				case 34:
					num = ((((ZoneCoachTowerMainInfoResp)(this)).MaxPrivilegeNum == ((ZoneCoachTowerMainInfoResp)(other)).MaxPrivilegeNum) ? 26 : 10);
					break;
				case 19:
					num = ((((ZoneCoachTowerMainInfoResp)(this)).MaxPrivilegePoint != ((ZoneCoachTowerMainInfoResp)(other)).MaxPrivilegePoint) ? 3 : 34);
					break;
				case 20:
					num = ((((ZoneCoachTowerMainInfoResp)(this)).LastSupplyTs != ((ZoneCoachTowerMainInfoResp)(other)).LastSupplyTs) ? 2 : 9);
					break;
				case 12:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 25:
					num = ((((ZoneCoachTowerMainInfoResp)(this)).NoRanking != ((ZoneCoachTowerMainInfoResp)(other)).NoRanking) ? 23 : 8);
					break;
				case 3:
					return (byte)(0) != 0;
				case 27:
					return (byte)(1) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 14:
					return (byte)(0) != 0;
				case 5:
					num = ((((ZoneCoachTowerMainInfoResp)(this)).TodaySupplyTimes != ((ZoneCoachTowerMainInfoResp)(other)).TodaySupplyTimes) ? 28 : 20);
					break;
				case 21:
					return (byte)(0) != 0;
				case 29:
					return (byte)(0) != 0;
				case 23:
					return (byte)(0) != 0;
				case 35:
					num = ((((ZoneCoachTowerMainInfoResp)(this)).LastSeasonLv != ((ZoneCoachTowerMainInfoResp)(other)).LastSeasonLv) ? 31 : 7);
					break;
				case 28:
					return (byte)(0) != 0;
				case 26:
					num = ((((ZoneCoachTowerMainInfoResp)(this)).SupplyDeliveryTime != ((ZoneCoachTowerMainInfoResp)(other)).SupplyDeliveryTime) ? 12 : 32);
					break;
				case 15:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 29:
					num2 = ExprUtility.Xor((num2), (((ZoneCoachTowerMainInfoResp)(this)).MaxPrivilegePoint.GetHashCode()));
					goto IL_0217;
				case 17:
					num2 = ExprUtility.Xor((num2), (((ZoneCoachTowerMainInfoResp)(this)).TodaySupplyTimes.GetHashCode()));
					goto IL_03d7;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 10;
						continue;
					}
					goto IL_038f;
				case 7:
					num2 ^= ((ZoneCoachTowerMainInfoResp)(this)).LastSeasonLv.GetHashCode();
					goto IL_0359;
				case 21:
					if (((ZoneCoachTowerMainInfoResp)(this)).SupplyDeliveryItemCount != 0)
					{
						num = 26;
						continue;
					}
					goto IL_03cb;
				case 25:
					num2 ^= ((ZoneCoachTowerMainInfoResp)(this)).NewSeasonFlag.GetHashCode();
					goto IL_0365;
				case 31:
					if (((ZoneCoachTowerMainInfoResp)(this)).LastSeasonRankPer != 0)
					{
						num = 15;
						continue;
					}
					goto IL_04c7;
				case 14:
					num2 ^= ((ZoneCoachTowerMainInfoResp)(this)).MaxPrivilegeNum.GetHashCode();
					goto IL_01ae;
				case 3:
					if (((ZoneCoachTowerMainInfoResp)(this)).MaxPrivilegePoint != 0)
					{
						num = 29;
						continue;
					}
					goto IL_0217;
				case 11:
					num2 ^= ((ZoneCoachTowerMainInfoResp)(this)).IsSupplySend.GetHashCode();
					goto IL_0163;
				case 9:
					num2 ^= ((ZoneCoachTowerMainInfoResp)(this)).NoRanking.GetHashCode();
					goto IL_0223;
				case 23:
					if (((ZoneCoachTowerMainInfoResp)(this)).SupplyDeliveryItemId != 0)
					{
						num = 28;
						continue;
					}
					goto IL_0419;
				case 5:
					num2 ^= ((ZoneCoachTowerMainInfoResp)(this)).SupplyDeliveryTime.GetHashCode();
					goto IL_046a;
				case 20:
					if (((ZoneCoachTowerMainInfoResp)(this)).NewSeasonFlag != 0)
					{
						num = 25;
						continue;
					}
					goto IL_0365;
				case 6:
					num2 ^= ((ZoneCoachTowerMainInfoResp)(this)).RankPer.GetHashCode();
					goto IL_01ea;
				case 8:
					num2 = ExprUtility.Xor((num2), (((ZoneCoachTowerMainInfoResp)(this)).CoachLv.GetHashCode()));
					goto IL_0509;
				case 15:
					num2 ^= ((ZoneCoachTowerMainInfoResp)(this)).LastSeasonRankPer.GetHashCode();
					goto IL_04c7;
				case 13:
					num2 = ExprUtility.Xor((num2), (((ZoneCoachTowerMainInfoResp)(this)).LastSupplyTs.GetHashCode()));
					goto IL_0090;
				case 2:
					if (((ZoneCoachTowerMainInfoResp)(this)).LastSupplyTs != 0L)
					{
						num = 13;
						continue;
					}
					goto IL_0090;
				case 24:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 26:
					num2 = ExprUtility.Xor((num2), (((ZoneCoachTowerMainInfoResp)(this)).SupplyDeliveryItemCount.GetHashCode()));
					goto IL_03cb;
				case 16:
					if (((ZoneCoachTowerMainInfoResp)(this)).TodaySupplyTimes != 0)
					{
						num = 17;
						continue;
					}
					goto IL_03d7;
				case 4:
					num2 ^= privilegeList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 24;
						continue;
					}
					break;
				case 22:
					if (((ZoneCoachTowerMainInfoResp)(this)).SupplyDeliveryTime != 0)
					{
						num = 5;
						continue;
					}
					goto IL_046a;
				case 1:
					if (((ZoneCoachTowerMainInfoResp)(this)).IsSupplySend)
					{
						num = 11;
						continue;
					}
					goto IL_0163;
				case 18:
					if (((ZoneCoachTowerMainInfoResp)(this)).MaxPrivilegeNum != 0)
					{
						num = 14;
						continue;
					}
					goto IL_01ae;
				case 28:
					num2 = ExprUtility.Xor((num2), (((ZoneCoachTowerMainInfoResp)(this)).SupplyDeliveryItemId.GetHashCode()));
					goto IL_0419;
				case 19:
					if (((ZoneCoachTowerMainInfoResp)(this)).NoRanking != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0223;
				case 30:
					if (((ZoneCoachTowerMainInfoResp)(this)).CoachLv != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0509;
				case 27:
					if (((ZoneCoachTowerMainInfoResp)(this)).RankPer != 0)
					{
						num = 6;
						continue;
					}
					goto IL_01ea;
				case 12:
					if (((ZoneCoachTowerMainInfoResp)(this)).LastSeasonLv != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0359;
				case 10:
					{
						num2 ^= ((ZoneCoachTowerMainInfoResp)(this)).RetInfo.GetHashCode();
						goto IL_038f;
					}
					IL_03d7:
					num = 2;
					continue;
					IL_04c7:
					num = 20;
					continue;
					IL_0365:
					num = 3;
					continue;
					IL_03cb:
					num = 19;
					continue;
					IL_0359:
					num = 31;
					continue;
					IL_0090:
					num = 1;
					continue;
					IL_0509:
					num = 27;
					continue;
					IL_01ea:
					num = 16;
					continue;
					IL_0217:
					num = 18;
					continue;
					IL_046a:
					num = 23;
					continue;
					IL_038f:
					num = 30;
					continue;
					IL_0419:
					num = 21;
					continue;
					IL_0223:
					num = 4;
					continue;
					IL_0163:
					num = 12;
					continue;
					IL_01ae:
					num = 22;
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
						goto __obf_state_603_default;
			__obf_state_603_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(128))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCoachTowerMainInfoResp)(this)).NoRanking));
				goto IL_016a;
			__obf_state_603_16:
				if (((ZoneCoachTowerMainInfoResp)(this)).SupplyDeliveryItemId != 0)
				{
					goto __obf_state_603_28;
				}
				goto IL_0529;
			__obf_state_603_3:
				if (((ZoneCoachTowerMainInfoResp)(this)).LastSeasonRankPer != 0)
				{
					goto __obf_state_603_15;
				}
				goto IL_00e1;
			__obf_state_603_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCoachTowerMainInfoResp)(this)).RankPer));
				goto IL_026e;
			__obf_state_603_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCoachTowerMainInfoResp)(this)).NewSeasonFlag));
				goto IL_04d5;
			__obf_state_603_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneCoachTowerMainInfoResp)(this)).IsSupplySend ? ((byte)1) : ((byte)0))) != 0);
				goto IL_03ae;
			__obf_state_603_23:
				if (((ZoneCoachTowerMainInfoResp)(this)).SupplyDeliveryItemCount != 0)
				{
					goto __obf_state_603_20;
				}
				goto IL_0091;
			__obf_state_603_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCoachTowerMainInfoResp)(this)).CoachLv));
				goto IL_043a;
			__obf_state_603_26:
				if (((ZoneCoachTowerMainInfoResp)(this)).TodaySupplyTimes != 0)
				{
					goto __obf_state_603_11;
				}
				goto IL_0230;
			__obf_state_603_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ZoneCoachTowerMainInfoResp)(this)).LastSupplyTs));
				goto IL_024d;
			__obf_state_603_31:
				((RepeatedField<ZoneCoachTowerPrivilegeInfo>)(privilegeList_)).WriteTo(ref output, (FieldCodec<ZoneCoachTowerPrivilegeInfo>)(_repeated_privilegeList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_603_8;
				}
				return;
			__obf_state_603_27:
				if (((ZoneCoachTowerMainInfoResp)(this)).LastSeasonLv != 0)
				{
					goto __obf_state_603_9;
				}
				goto IL_04eb;
			__obf_state_603_5:
				if (((ZoneCoachTowerMainInfoResp)(this)).RankPer != 0)
				{
					goto __obf_state_603_0;
				}
				goto IL_026e;
			__obf_state_603_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCoachTowerMainInfoResp)(this)).SupplyDeliveryTime));
				goto IL_0501;
			__obf_state_603_default:
				if (retInfo_ != null)
				{
					goto __obf_state_603_24;
				}
				goto IL_0225;
			__obf_state_603_1:
				if (((ZoneCoachTowerMainInfoResp)(this)).LastSupplyTs != 0L)
				{
					goto __obf_state_603_18;
				}
				goto IL_024d;
			__obf_state_603_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCoachTowerMainInfoResp)(this)).MaxPrivilegeNum));
				goto IL_01a0;
			__obf_state_603_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCoachTowerMainInfoResp)(this)).LastSeasonRankPer));
				goto IL_00e1;
			__obf_state_603_6:
				if (((ZoneCoachTowerMainInfoResp)(this)).IsSupplySend)
				{
					goto __obf_state_603_7;
				}
				goto IL_03ae;
			__obf_state_603_30:
				if (((ZoneCoachTowerMainInfoResp)(this)).MaxPrivilegeNum != 0)
				{
					goto __obf_state_603_14;
				}
				goto IL_01a0;
			__obf_state_603_22:
				if (((ZoneCoachTowerMainInfoResp)(this)).NoRanking != 0)
				{
					goto __obf_state_603_13;
				}
				goto IL_016a;
			__obf_state_603_12:
				if (((ZoneCoachTowerMainInfoResp)(this)).NewSeasonFlag != 0)
				{
					goto __obf_state_603_25;
				}
				goto IL_04d5;
			__obf_state_603_21:
				if (((ZoneCoachTowerMainInfoResp)(this)).CoachLv != 0)
				{
					goto __obf_state_603_17;
				}
				goto IL_043a;
			__obf_state_603_8:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_603_29:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCoachTowerMainInfoResp)(this)).MaxPrivilegePoint));
				goto IL_04f6;
			__obf_state_603_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCoachTowerMainInfoResp)(this)).TodaySupplyTimes));
				goto IL_0230;
			__obf_state_603_19:
				if (((ZoneCoachTowerMainInfoResp)(this)).SupplyDeliveryTime != 0)
				{
					goto __obf_state_603_2;
				}
				goto IL_0501;
			__obf_state_603_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCoachTowerMainInfoResp)(this)).LastSeasonLv));
				goto IL_04eb;
			__obf_state_603_20:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(120))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCoachTowerMainInfoResp)(this)).SupplyDeliveryItemCount));
				goto IL_0091;
			__obf_state_603_24:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCoachTowerMainInfoResp)(this)).RetInfo));
				goto IL_0225;
			__obf_state_603_10:
				if (((ZoneCoachTowerMainInfoResp)(this)).MaxPrivilegePoint != 0)
				{
					goto __obf_state_603_29;
				}
				goto IL_04f6;
			__obf_state_603_28:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(112))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCoachTowerMainInfoResp)(this)).SupplyDeliveryItemId));
					goto IL_0529;
				}
			IL_0529:
				goto __obf_state_603_23;
			IL_0091:
				goto __obf_state_603_22;
			IL_04f6:
				goto __obf_state_603_30;
			IL_03ae:
				goto __obf_state_603_27;
			IL_04d5:
				goto __obf_state_603_10;
			IL_01a0:
				goto __obf_state_603_19;
			IL_026e:
				goto __obf_state_603_26;
			IL_0225:
				goto __obf_state_603_21;
			IL_0501:
				goto __obf_state_603_16;
			IL_00e1:
				goto __obf_state_603_12;
			IL_04eb:
				goto __obf_state_603_3;
			IL_024d:
				goto __obf_state_603_6;
			IL_016a:
				goto __obf_state_603_31;
			IL_0230:
				goto __obf_state_603_1;
			IL_043a:
				goto __obf_state_603_5;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCoachTowerMainInfoResp)(this)).CoachLv));
					goto IL_029a;
				case 21:
					if (((ZoneCoachTowerMainInfoResp)(this)).MaxPrivilegePoint != 0)
					{
						num = 25;
						continue;
					}
					goto IL_0561;
				case 12:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCoachTowerMainInfoResp)(this)).LastSeasonLv));
					goto IL_021e;
				case 22:
					if (((ZoneCoachTowerMainInfoResp)(this)).CoachLv != 0)
					{
						num = 7;
						continue;
					}
					goto IL_029a;
				case 9:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCoachTowerMainInfoResp)(this)).RankPer))));
					goto IL_04f3;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCoachTowerMainInfoResp)(this)).TodaySupplyTimes));
					goto IL_05f0;
				case 28:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt64Size((((ZoneCoachTowerMainInfoResp)(this)).LastSupplyTs));
					goto IL_0173;
				case 26:
					if (((ZoneCoachTowerMainInfoResp)(this)).LastSeasonRankPer != 0)
					{
						num = 17;
						continue;
					}
					goto IL_040e;
				case 17:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCoachTowerMainInfoResp)(this)).LastSeasonRankPer))));
					goto IL_040e;
				case 20:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCoachTowerMainInfoResp)(this)).SupplyDeliveryTime))));
					goto IL_0556;
				case 8:
					if (((ZoneCoachTowerMainInfoResp)(this)).TodaySupplyTimes != 0)
					{
						num = 11;
						continue;
					}
					goto IL_05f0;
				case 18:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCoachTowerMainInfoResp)(this)).MaxPrivilegeNum))))));
					goto IL_0540;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCoachTowerMainInfoResp)(this)).SupplyDeliveryItemId));
					goto IL_04fe;
				case 15:
					num2 += 2;
					goto IL_054b;
				case 25:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCoachTowerMainInfoResp)(this)).MaxPrivilegePoint));
					goto IL_0561;
				case 30:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 27:
					if (((ZoneCoachTowerMainInfoResp)(this)).NewSeasonFlag != 0)
					{
						num = 19;
						continue;
					}
					goto IL_0509;
				case 19:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneCoachTowerMainInfoResp)(this)).NewSeasonFlag))));
					goto IL_0509;
				case 3:
					if (((ZoneCoachTowerMainInfoResp)(this)).SupplyDeliveryTime != 0)
					{
						num = 20;
						continue;
					}
					goto IL_0556;
				case 23:
					num2 += ((RepeatedField<ZoneCoachTowerPrivilegeInfo>)(privilegeList_)).CalculateSize((FieldCodec<ZoneCoachTowerPrivilegeInfo>)(_repeated_privilegeList_codec));
					if (_unknownFields != null)
					{
						num = 30;
						continue;
					}
					break;
				case 24:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCoachTowerMainInfoResp)(this)).RetInfo))));
					goto IL_05a5;
				case 1:
					if (((ZoneCoachTowerMainInfoResp)(this)).RankPer != 0)
					{
						num = 9;
						continue;
					}
					goto IL_04f3;
				case 16:
					if (((ZoneCoachTowerMainInfoResp)(this)).NoRanking != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0213;
				case 31:
					if (((ZoneCoachTowerMainInfoResp)(this)).IsSupplySend)
					{
						num = 15;
						continue;
					}
					goto IL_054b;
				case 0:
					if (((ZoneCoachTowerMainInfoResp)(this)).MaxPrivilegeNum != 0)
					{
						num = 18;
						continue;
					}
					goto IL_0540;
				case 4:
					if (((ZoneCoachTowerMainInfoResp)(this)).SupplyDeliveryItemId != 0)
					{
						num = 10;
						continue;
					}
					goto IL_04fe;
				case 13:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((ZoneCoachTowerMainInfoResp)(this)).NoRanking))));
					goto IL_0213;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 24;
						continue;
					}
					goto IL_05a5;
				case 6:
					if (((ZoneCoachTowerMainInfoResp)(this)).SupplyDeliveryItemCount != 0)
					{
						num = 29;
						continue;
					}
					goto IL_027a;
				case 2:
					if (((ZoneCoachTowerMainInfoResp)(this)).LastSupplyTs != 0L)
					{
						num = 28;
						continue;
					}
					goto IL_0173;
				case 14:
					if (((ZoneCoachTowerMainInfoResp)(this)).LastSeasonLv != 0)
					{
						num = 12;
						continue;
					}
					goto IL_021e;
				case 29:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCoachTowerMainInfoResp)(this)).SupplyDeliveryItemCount));
						goto IL_027a;
					}
					IL_040e:
					num = 27;
					continue;
					IL_0173:
					num = 31;
					continue;
					IL_027a:
					num = 16;
					continue;
					IL_05f0:
					num = 2;
					continue;
					IL_04f3:
					num = 8;
					continue;
					IL_0213:
					num = 23;
					continue;
					IL_05a5:
					num = 22;
					continue;
					IL_021e:
					num = 26;
					continue;
					IL_0509:
					num = 21;
					continue;
					IL_054b:
					num = 14;
					continue;
					IL_04fe:
					num = 6;
					continue;
					IL_0540:
					num = 3;
					continue;
					IL_029a:
					num = 1;
					continue;
					IL_0556:
					num = 4;
					continue;
					IL_0561:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCoachTowerMainInfoResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_604_default;
			__obf_state_604_26:
				if (((ZoneCoachTowerMainInfoResp)(other)).TodaySupplyTimes != 0)
				{
					goto __obf_state_604_6;
				}
				goto IL_02c9;
			__obf_state_604_15:
				if (((ZoneCoachTowerMainInfoResp)(other)).MaxPrivilegePoint != 0)
				{
					goto __obf_state_604_29;
				}
				goto IL_0214;
			__obf_state_604_0:
				if (((ZoneCoachTowerMainInfoResp)(other)).RankPer != 0)
				{
					goto __obf_state_604_23;
				}
				goto IL_021f;
			__obf_state_604_21:
				if (((ZoneCoachTowerMainInfoResp)(other)).SupplyDeliveryTime != 0)
				{
					goto __obf_state_604_10;
				}
				goto IL_010d;
			__obf_state_604_13:
				((ZoneCoachTowerMainInfoResp)(this)).LastSeasonRankPer = (((ZoneCoachTowerMainInfoResp)(other)).LastSeasonRankPer);
				goto IL_03f5;
			__obf_state_604_23:
				((ZoneCoachTowerMainInfoResp)(this)).RankPer = (((ZoneCoachTowerMainInfoResp)(other)).RankPer);
				goto IL_021f;
			__obf_state_604_11:
				((ZoneCoachTowerMainInfoResp)(this)).CoachLv = (((ZoneCoachTowerMainInfoResp)(other)).CoachLv);
				goto IL_043d;
			__obf_state_604_9:
				((ZoneCoachTowerMainInfoResp)(this)).NoRanking = (((ZoneCoachTowerMainInfoResp)(other)).NoRanking);
				goto IL_00a5;
			__obf_state_604_25:
				if (((ZoneCoachTowerMainInfoResp)(other)).MaxPrivilegeNum != 0)
				{
					goto __obf_state_604_24;
				}
				goto IL_033e;
			__obf_state_604_7:
				if (((ZoneCoachTowerMainInfoResp)(other)).SupplyDeliveryItemCount != 0)
				{
					goto __obf_state_604_2;
				}
				goto IL_009a;
			__obf_state_604_1:
				((RetInfo)(((ZoneCoachTowerMainInfoResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCoachTowerMainInfoResp)(other)).RetInfo));
				goto IL_02be;
			__obf_state_604_4:
				((ZoneCoachTowerMainInfoResp)(this)).NewSeasonFlag = (((ZoneCoachTowerMainInfoResp)(other)).NewSeasonFlag);
				goto IL_0480;
			__obf_state_604_10:
				((ZoneCoachTowerMainInfoResp)(this)).SupplyDeliveryTime = (((ZoneCoachTowerMainInfoResp)(other)).SupplyDeliveryTime);
				goto IL_010d;
			__obf_state_604_14:
				((ZoneCoachTowerMainInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0298;
			__obf_state_604_27:
				if (((ZoneCoachTowerMainInfoResp)(other)).LastSeasonRankPer != 0)
				{
					goto __obf_state_604_13;
				}
				goto IL_03f5;
			__obf_state_604_24:
				((ZoneCoachTowerMainInfoResp)(this)).MaxPrivilegeNum = (((ZoneCoachTowerMainInfoResp)(other)).MaxPrivilegeNum);
				goto IL_033e;
			__obf_state_604_22:
				if (((ZoneCoachTowerMainInfoResp)(other)).NewSeasonFlag != 0)
				{
					goto __obf_state_604_4;
				}
				goto IL_0480;
			__obf_state_604_5:
				if (((ZoneCoachTowerMainInfoResp)(other)).SupplyDeliveryItemId != 0)
				{
					goto __obf_state_604_12;
				}
				goto IL_0370;
			__obf_state_604_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_604_19;
				}
				goto IL_02be;
			__obf_state_604_29:
				((ZoneCoachTowerMainInfoResp)(this)).MaxPrivilegePoint = (((ZoneCoachTowerMainInfoResp)(other)).MaxPrivilegePoint);
				goto IL_0214;
			__obf_state_604_28:
				if (((ZoneCoachTowerMainInfoResp)(other)).IsSupplySend)
				{
					goto __obf_state_604_30;
				}
				goto IL_03a1;
			__obf_state_604_20:
				if (((ZoneCoachTowerMainInfoResp)(other)).NoRanking != 0)
				{
					goto __obf_state_604_9;
				}
				goto IL_00a5;
			__obf_state_604_19:
				if (retInfo_ == null)
				{
					goto __obf_state_604_14;
				}
				goto IL_0298;
			__obf_state_604_32:
				((ZoneCoachTowerMainInfoResp)(this)).LastSeasonLv = (((ZoneCoachTowerMainInfoResp)(other)).LastSeasonLv);
				goto IL_0475;
			__obf_state_604_30:
				((ZoneCoachTowerMainInfoResp)(this)).IsSupplySend = ((((ZoneCoachTowerMainInfoResp)(other)).IsSupplySend ? ((byte)1) : ((byte)0))) != 0;
				goto IL_03a1;
			__obf_state_604_3:
				if (((ZoneCoachTowerMainInfoResp)(other)).CoachLv != 0)
				{
					goto __obf_state_604_11;
				}
				goto IL_043d;
			__obf_state_604_8:
				if (((ZoneCoachTowerMainInfoResp)(other)).LastSupplyTs != 0L)
				{
					goto __obf_state_604_17;
				}
				goto IL_04a6;
			__obf_state_604_2:
				((ZoneCoachTowerMainInfoResp)(this)).SupplyDeliveryItemCount = (((ZoneCoachTowerMainInfoResp)(other)).SupplyDeliveryItemCount);
				goto IL_009a;
			__obf_state_604_31:
				if (((ZoneCoachTowerMainInfoResp)(other)).LastSeasonLv != 0)
				{
					goto __obf_state_604_32;
				}
				goto IL_0475;
			__obf_state_604_6:
				((ZoneCoachTowerMainInfoResp)(this)).TodaySupplyTimes = (((ZoneCoachTowerMainInfoResp)(other)).TodaySupplyTimes);
				goto IL_02c9;
			__obf_state_604_12:
				((ZoneCoachTowerMainInfoResp)(this)).SupplyDeliveryItemId = (((ZoneCoachTowerMainInfoResp)(other)).SupplyDeliveryItemId);
				goto IL_0370;
			__obf_state_604_17:
				((ZoneCoachTowerMainInfoResp)(this)).LastSupplyTs = (((ZoneCoachTowerMainInfoResp)(other)).LastSupplyTs);
				goto IL_04a6;
			__obf_state_604_18:
				{
					((RepeatedField<ZoneCoachTowerPrivilegeInfo>)(privilegeList_)).Add((IEnumerable<ZoneCoachTowerPrivilegeInfo>)(other.privilegeList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_043d:
				goto __obf_state_604_0;
			IL_04a6:
				goto __obf_state_604_28;
			IL_0475:
				goto __obf_state_604_27;
			IL_03f5:
				goto __obf_state_604_22;
			IL_0214:
				goto __obf_state_604_25;
			IL_03a1:
				goto __obf_state_604_31;
			IL_010d:
				goto __obf_state_604_5;
			IL_0370:
				goto __obf_state_604_7;
			IL_021f:
				goto __obf_state_604_26;
			IL_0298:
				goto __obf_state_604_1;
			IL_0480:
				goto __obf_state_604_15;
			IL_02be:
				goto __obf_state_604_3;
			IL_009a:
				goto __obf_state_604_20;
			IL_02c9:
				goto __obf_state_604_8;
			IL_033e:
				goto __obf_state_604_21;
			IL_00a5:
				goto __obf_state_604_18;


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
				int num = 25;
				while (true)
				{
					switch (num)
					{
					case 30:
						num = ((num2 != (uint)(112)) ? 6 : 11);
						continue;
					case 0:
						num = ((num2 != (uint)(24)) ? 39 : 42);
						continue;
					case 34:
						if (num2 != (uint)16)
						{
							goto IL_03ba;
						}
						num = 23;
						continue;
					default:
						num = ((num2 <= (uint)64) ? 27 : 10);
						continue;
					case 31:
						((ZoneCoachTowerMainInfoResp)(this)).LastSeasonRankPer = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 != (uint)(128)) ? 12 : 35);
						continue;
					case 40:
						((ZoneCoachTowerMainInfoResp)(this)).SupplyDeliveryItemCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						if (num2 != (uint)(88))
						{
							goto IL_03ba;
						}
						num = 37;
						continue;
					case 37:
						((ZoneCoachTowerMainInfoResp)(this)).MaxPrivilegePoint = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 22:
						if (num2 != (uint)104)
						{
							goto IL_03ba;
						}
						num = 8;
						continue;
					case 27:
						num = ((num2 <= (uint)32) ? 17 : 7);
						continue;
					case 6:
						if (num2 != (uint)ExprUtility.Add((-171522565), (171522685)))
						{
							goto IL_03ba;
						}
						num = 40;
						continue;
					case 14:
						if (retInfo_ == null)
						{
							num = 33;
							continue;
						}
						goto IL_03f1;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCoachTowerMainInfoResp)(this)).RetInfo));
						break;
					case 32:
						((ZoneCoachTowerMainInfoResp)(this)).MaxPrivilegeNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 > (uint)(2107430259 ^ 0x7D9CD543)) ? 5 : 4);
						continue;
					case 8:
						((ZoneCoachTowerMainInfoResp)(this)).SupplyDeliveryTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						if (num2 == (uint)170)
						{
							num = 28;
							continue;
						}
						goto IL_03ba;
					case 41:
						((ZoneCoachTowerMainInfoResp)(this)).TodaySupplyTimes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						num = ((num2 == (uint)(537900291 ^ 0x200FB563)) ? 32 : 22);
						continue;
					case 42:
						((ZoneCoachTowerMainInfoResp)(this)).RankPer = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						num = ((num2 > (uint)16) ? 0 : 18);
						continue;
					case 4:
						num = ((num2 != (uint)ExprUtility.Add((878968331), (-878968291))) ? 38 : 36);
						continue;
					case 33:
						((ZoneCoachTowerMainInfoResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_03f1;
					case 3:
						if (num2 == (uint)64)
						{
							num = 31;
							continue;
						}
						goto IL_03ba;
					case 23:
						((ZoneCoachTowerMainInfoResp)(this)).CoachLv = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						num = ((num2 > (uint)(88)) ? 19 : 21);
						continue;
					case 18:
						num = ((num2 != (uint)(10)) ? 34 : 14);
						continue;
					case 13:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 24:
						((ZoneCoachTowerMainInfoResp)(this)).IsSupplySend = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 25:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 20;
							continue;
						}
						return;
					case 10:
						num = ((num2 <= (uint)104) ? 15 : 9);
						continue;
					case 28:
						((RepeatedField<ZoneCoachTowerPrivilegeInfo>)(privilegeList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCoachTowerPrivilegeInfo>)(_repeated_privilegeList_codec));
						break;
					case 9:
						num = ((num2 > (uint)ExprUtility.Add((-171522565), (171522685))) ? 1 : 30);
						continue;
					case 39:
						if (num2 != (uint)32)
						{
							goto IL_03ba;
						}
						num = 41;
						continue;
					case 36:
						((ZoneCoachTowerMainInfoResp)(this)).LastSupplyTs = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 38:
						if (num2 != (uint)ExprUtility.Xor((2107430259), (2107430211)))
						{
							goto IL_03ba;
						}
						num = 24;
						continue;
					case 26:
						((ZoneCoachTowerMainInfoResp)(this)).NewSeasonFlag = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 35:
						((ZoneCoachTowerMainInfoResp)(this)).NoRanking = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 21:
						num = ((num2 == (uint)72) ? 26 : 16);
						continue;
					case 11:
						((ZoneCoachTowerMainInfoResp)(this)).SupplyDeliveryItemId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 29:
						((ZoneCoachTowerMainInfoResp)(this)).LastSeasonLv = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						{
							num = ((num2 != (uint)56) ? 3 : 29);
							continue;
						}
						IL_03f1:
						num = 2;
						continue;
						IL_03ba:
						num = 13;
						continue;
					}
					break;
				}
			}
		}
	}
}
