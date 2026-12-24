namespace Vcm.Protocol
{
	public sealed class RoleLoginCoachTowerInfoMsg : IMessage<RoleLoginCoachTowerInfoMsg>, IMessage, IEquatable<RoleLoginCoachTowerInfoMsg>, IDeepCloneable<RoleLoginCoachTowerInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<RoleLoginCoachTowerInfoMsg> _parser = new MessageParser<RoleLoginCoachTowerInfoMsg>(() => new RoleLoginCoachTowerInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int CoachLvFieldNumber = 1;

		private int coachLv_;

		public const int TodaySupplyTimesFieldNumber = 2;

		private int todaySupplyTimes_;

		public const int LastSupplyTsFieldNumber = 3;

		private long lastSupplyTs_;

		public const int SupplyDeliveryTimeFieldNumber = 4;

		private int supplyDeliveryTime_;

		public const int PrivilegeListFieldNumber = 11;

		private static readonly FieldCodec<PlayerCoachTowerEnablePrivilegeInfo> _repeated_privilegeList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<PlayerCoachTowerEnablePrivilegeInfo>)(PlayerCoachTowerEnablePrivilegeInfo.Parser));

		private readonly RepeatedField<PlayerCoachTowerEnablePrivilegeInfo> privilegeList_ = new RepeatedField<PlayerCoachTowerEnablePrivilegeInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<RoleLoginCoachTowerInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Add((-1954998829), (1954998973))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => RoleLoginCoachTowerInfoMsg.Descriptor;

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
		public RepeatedField<PlayerCoachTowerEnablePrivilegeInfo> PrivilegeList => privilegeList_;

		[DebuggerNonUserCode]
		public RoleLoginCoachTowerInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public RoleLoginCoachTowerInfoMsg(RoleLoginCoachTowerInfoMsg other)
			: this()
		{
			coachLv_ = other.coachLv_;
			todaySupplyTimes_ = other.todaySupplyTimes_;
			lastSupplyTs_ = other.lastSupplyTs_;
			supplyDeliveryTime_ = other.supplyDeliveryTime_;
			privilegeList_ = ((RepeatedField<PlayerCoachTowerEnablePrivilegeInfo>)(other.privilegeList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public RoleLoginCoachTowerInfoMsg Clone()
		{
			return new RoleLoginCoachTowerInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((RoleLoginCoachTowerInfoMsg)(this)).Equals((RoleLoginCoachTowerInfoMsg)(other as RoleLoginCoachTowerInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(RoleLoginCoachTowerInfoMsg other)
		{
			int num = ((other == null) ? 1 : 7);
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((other == this) ? 12 : 5);
					break;
				case 4:
					num = ((((RoleLoginCoachTowerInfoMsg)(this)).LastSupplyTs != ((RoleLoginCoachTowerInfoMsg)(other)).LastSupplyTs) ? 3 : 11);
					break;
				case 11:
					num = ((((RoleLoginCoachTowerInfoMsg)(this)).SupplyDeliveryTime != ((RoleLoginCoachTowerInfoMsg)(other)).SupplyDeliveryTime) ? 8 : 10);
					break;
				case 12:
					return (byte)(1) != 0;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				case 5:
					num = ((((RoleLoginCoachTowerInfoMsg)(this)).CoachLv != ((RoleLoginCoachTowerInfoMsg)(other)).CoachLv) ? 0 : 13);
					break;
				default:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 10:
					num = (((RepeatedField<PlayerCoachTowerEnablePrivilegeInfo>)(privilegeList_)).Equals((RepeatedField<PlayerCoachTowerEnablePrivilegeInfo>)(other.privilegeList_)) ? 6 : 9);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					num = ((((RoleLoginCoachTowerInfoMsg)(this)).TodaySupplyTimes != ((RoleLoginCoachTowerInfoMsg)(other)).TodaySupplyTimes) ? 2 : 4);
					break;
				case 6:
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
				case 1:
					num2 ^= privilegeList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					if (((RoleLoginCoachTowerInfoMsg)(this)).SupplyDeliveryTime != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00cd;
				case 8:
					num2 ^= ((RoleLoginCoachTowerInfoMsg)(this)).SupplyDeliveryTime.GetHashCode();
					goto IL_00cd;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 9:
					num2 ^= ((RoleLoginCoachTowerInfoMsg)(this)).TodaySupplyTimes.GetHashCode();
					goto IL_0189;
				case 3:
					if (((RoleLoginCoachTowerInfoMsg)(this)).LastSupplyTs != 0L)
					{
						num = 6;
						continue;
					}
					goto IL_00c2;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((RoleLoginCoachTowerInfoMsg)(this)).CoachLv != 0)
					{
						num = 7;
						continue;
					}
					goto IL_019f;
				case 7:
					num2 = ExprUtility.Xor((num2), (((RoleLoginCoachTowerInfoMsg)(this)).CoachLv.GetHashCode()));
					goto IL_019f;
				case 6:
					num2 = ExprUtility.Xor((num2), (((RoleLoginCoachTowerInfoMsg)(this)).LastSupplyTs.GetHashCode()));
					goto IL_00c2;
				case 5:
					{
						if (((RoleLoginCoachTowerInfoMsg)(this)).TodaySupplyTimes != 0)
						{
							num = 9;
							continue;
						}
						goto IL_0189;
					}
					IL_019f:
					num = 5;
					continue;
					IL_00cd:
					num = 1;
					continue;
					IL_00c2:
					num = 2;
					continue;
					IL_0189:
					num = 3;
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
						goto __obf_state_279_default;
			__obf_state_279_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((RoleLoginCoachTowerInfoMsg)(this)).SupplyDeliveryTime));
				goto IL_0081;
			__obf_state_279_2:
				if (((RoleLoginCoachTowerInfoMsg)(this)).LastSupplyTs != 0L)
				{
					goto __obf_state_279_3;
				}
				goto IL_0179;
			__obf_state_279_0:
				if (((RoleLoginCoachTowerInfoMsg)(this)).SupplyDeliveryTime != 0)
				{
					goto __obf_state_279_4;
				}
				goto IL_0081;
			__obf_state_279_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((RoleLoginCoachTowerInfoMsg)(this)).TodaySupplyTimes));
				goto IL_01bd;
			__obf_state_279_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_279_1:
				((RepeatedField<PlayerCoachTowerEnablePrivilegeInfo>)(privilegeList_)).WriteTo(ref output, (FieldCodec<PlayerCoachTowerEnablePrivilegeInfo>)(_repeated_privilegeList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_279_9;
				}
				return;
			__obf_state_279_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((RoleLoginCoachTowerInfoMsg)(this)).CoachLv));
				goto IL_0079;
			__obf_state_279_default:
				if (((RoleLoginCoachTowerInfoMsg)(this)).CoachLv != 0)
				{
					goto __obf_state_279_7;
				}
				goto IL_0079;
			__obf_state_279_8:
				if (((RoleLoginCoachTowerInfoMsg)(this)).TodaySupplyTimes != 0)
				{
					goto __obf_state_279_6;
				}
				goto IL_01bd;
			__obf_state_279_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((RoleLoginCoachTowerInfoMsg)(this)).LastSupplyTs));
					goto IL_0179;
				}
			IL_0081:
				goto __obf_state_279_1;
			IL_0079:
				goto __obf_state_279_8;
			IL_0179:
				goto __obf_state_279_0;
			IL_01bd:
				goto __obf_state_279_2;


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
				default:
					num2 = 0;
					if (((RoleLoginCoachTowerInfoMsg)(this)).CoachLv != 0)
					{
						num = 2;
						continue;
					}
					goto IL_01e4;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((RoleLoginCoachTowerInfoMsg)(this)).CoachLv))))));
					goto IL_01e4;
				case 9:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt64Size((((RoleLoginCoachTowerInfoMsg)(this)).LastSupplyTs))));
					goto IL_0077;
				case 6:
					if (((RoleLoginCoachTowerInfoMsg)(this)).TodaySupplyTimes != 0)
					{
						num = 4;
						continue;
					}
					goto IL_01ef;
				case 8:
					if (((RoleLoginCoachTowerInfoMsg)(this)).SupplyDeliveryTime != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0046;
				case 1:
					num2 += ((RepeatedField<PlayerCoachTowerEnablePrivilegeInfo>)(privilegeList_)).CalculateSize((FieldCodec<PlayerCoachTowerEnablePrivilegeInfo>)(_repeated_privilegeList_codec));
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((RoleLoginCoachTowerInfoMsg)(this)).TodaySupplyTimes));
					goto IL_01ef;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((RoleLoginCoachTowerInfoMsg)(this)).SupplyDeliveryTime))));
					goto IL_0046;
				case 5:
					if (((RoleLoginCoachTowerInfoMsg)(this)).LastSupplyTs != 0L)
					{
						num = 9;
						continue;
					}
					goto IL_0077;
				case 7:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_0077:
					num = 8;
					continue;
					IL_0046:
					num = 1;
					continue;
					IL_01e4:
					num = 6;
					continue;
					IL_01ef:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(RoleLoginCoachTowerInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_280_default;
			__obf_state_280_1:
				((RoleLoginCoachTowerInfoMsg)(this)).TodaySupplyTimes = (((RoleLoginCoachTowerInfoMsg)(other)).TodaySupplyTimes);
				goto IL_00e3;
			__obf_state_280_3:
				((RoleLoginCoachTowerInfoMsg)(this)).CoachLv = (((RoleLoginCoachTowerInfoMsg)(other)).CoachLv);
				goto IL_00ee;
			__obf_state_280_4:
				if (((RoleLoginCoachTowerInfoMsg)(other)).SupplyDeliveryTime != 0)
				{
					goto __obf_state_280_5;
				}
				goto IL_0113;
			__obf_state_280_6:
				if (((RoleLoginCoachTowerInfoMsg)(other)).TodaySupplyTimes != 0)
				{
					goto __obf_state_280_1;
				}
				goto IL_00e3;
			__obf_state_280_default:
				if (((RoleLoginCoachTowerInfoMsg)(other)).CoachLv != 0)
				{
					goto __obf_state_280_3;
				}
				goto IL_00ee;
			__obf_state_280_2:
				((RoleLoginCoachTowerInfoMsg)(this)).LastSupplyTs = (((RoleLoginCoachTowerInfoMsg)(other)).LastSupplyTs);
				goto IL_00bb;
			__obf_state_280_7:
				if (((RoleLoginCoachTowerInfoMsg)(other)).LastSupplyTs != 0L)
				{
					goto __obf_state_280_2;
				}
				goto IL_00bb;
			__obf_state_280_5:
				((RoleLoginCoachTowerInfoMsg)(this)).SupplyDeliveryTime = (((RoleLoginCoachTowerInfoMsg)(other)).SupplyDeliveryTime);
				goto IL_0113;
			__obf_state_280_8:
				{
					((RepeatedField<PlayerCoachTowerEnablePrivilegeInfo>)(privilegeList_)).Add((IEnumerable<PlayerCoachTowerEnablePrivilegeInfo>)(other.privilegeList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00bb:
				goto __obf_state_280_4;
			IL_00ee:
				goto __obf_state_280_6;
			IL_00e3:
				goto __obf_state_280_7;
			IL_0113:
				goto __obf_state_280_8;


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
					case 3:
						if (num2 != (uint)90)
						{
							goto IL_00a0;
						}
						num = 8;
						continue;
					case 10:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 9:
						num = ((num2 == (uint)8) ? 0 : 12);
						continue;
					case 12:
						if (num2 != (uint)16)
						{
							goto IL_00a0;
						}
						num = 2;
						continue;
					case 2:
						((RoleLoginCoachTowerInfoMsg)(this)).TodaySupplyTimes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((RoleLoginCoachTowerInfoMsg)(this)).CoachLv = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((RoleLoginCoachTowerInfoMsg)(this)).LastSupplyTs = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 1:
						((RoleLoginCoachTowerInfoMsg)(this)).SupplyDeliveryTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						((RepeatedField<PlayerCoachTowerEnablePrivilegeInfo>)(privilegeList_)).AddEntriesFrom(ref input, (FieldCodec<PlayerCoachTowerEnablePrivilegeInfo>)(_repeated_privilegeList_codec));
						break;
					case 11:
						num = ((num2 == (uint)(24)) ? 4 : 7);
						continue;
					case 7:
						num = ((num2 != (uint)32) ? 3 : 1);
						continue;
					default:
						{
							num = ((num2 > (uint)16) ? 11 : 9);
							continue;
						}
						IL_00a0:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
