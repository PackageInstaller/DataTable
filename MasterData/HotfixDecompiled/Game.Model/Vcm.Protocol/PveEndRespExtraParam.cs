namespace Vcm.Protocol
{
	public sealed class PveEndRespExtraParam : IMessage<PveEndRespExtraParam>, IMessage, IEquatable<PveEndRespExtraParam>, IDeepCloneable<PveEndRespExtraParam>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PveEndRespExtraParam> _parser = new MessageParser<PveEndRespExtraParam>(() => new PveEndRespExtraParam());

		private UnknownFieldSet _unknownFields;

		public const int CultivatePointFieldNumber = 1;

		private int cultivatePoint_;

		public const int CultivateFunsFieldNumber = 2;

		private int cultivateFuns_;

		public const int CultivateShopUnlockLevelFieldNumber = 4;

		private int cultivateShopUnlockLevel_;

		public const int UnlockSysIdListFieldNumber = 5;

		private static readonly FieldCodec<int> _repeated_unlockSysIdList_codec = FieldCodec.ForInt32(((uint)(42)));

		private readonly RepeatedField<int> unlockSysIdList_ = new RepeatedField<int>();

		public const int RemainTimesFieldNumber = 6;

		private int remainTimes_;

		public const int CultivateScoreFieldNumber = 7;

		private int cultivateScore_;

		public const int CultivateScoreDeltaFieldNumber = 8;

		private int cultivateScoreDelta_;

		public const int IsPromotionPassFieldNumber = 9;

		private bool isPromotionPass_;

		public const int MaxDayFreeTimesFieldNumber = 12;

		private int maxDayFreeTimes_;

		public const int TicketIdFieldNumber = 15;

		private static readonly FieldCodec<uint> _repeated_ticketId_codec = FieldCodec.ForUInt32(((uint)ExprUtility.Add((-2075063251), (2075063373))));

		private readonly RepeatedField<uint> ticketId_ = new RepeatedField<uint>();

		public const int TicketCountFieldNumber = 16;

		private int ticketCount_;

		public const int VerifyResultFieldNumber = 21;

		private int verifyResult_;

		public const int VerifyRecordNameFieldNumber = 22;

		private string verifyRecordName_ = "";

		public const int VerifyRespFieldNumber = 23;

		private ByteString verifyResp_ = ByteString.Empty;

		[DebuggerNonUserCode]
		public static MessageParser<PveEndRespExtraParam> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[56];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PveEndRespExtraParam.Descriptor;

		[DebuggerNonUserCode]
		public int CultivatePoint
		{
			get
			{
				return cultivatePoint_;
			}
			set
			{
				cultivatePoint_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CultivateFuns
		{
			get
			{
				return cultivateFuns_;
			}
			set
			{
				cultivateFuns_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CultivateShopUnlockLevel
		{
			get
			{
				return cultivateShopUnlockLevel_;
			}
			set
			{
				cultivateShopUnlockLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> UnlockSysIdList => unlockSysIdList_;

		[DebuggerNonUserCode]
		public int RemainTimes
		{
			get
			{
				return remainTimes_;
			}
			set
			{
				remainTimes_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CultivateScore
		{
			get
			{
				return cultivateScore_;
			}
			set
			{
				cultivateScore_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CultivateScoreDelta
		{
			get
			{
				return cultivateScoreDelta_;
			}
			set
			{
				cultivateScoreDelta_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool IsPromotionPass
		{
			get
			{
				return isPromotionPass_;
			}
			set
			{
				isPromotionPass_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxDayFreeTimes
		{
			get
			{
				return maxDayFreeTimes_;
			}
			set
			{
				maxDayFreeTimes_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<uint> TicketId => ticketId_;

		[DebuggerNonUserCode]
		public int TicketCount
		{
			get
			{
				return ticketCount_;
			}
			set
			{
				ticketCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int VerifyResult
		{
			get
			{
				return verifyResult_;
			}
			set
			{
				verifyResult_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string VerifyRecordName
		{
			get
			{
				return verifyRecordName_;
			}
			set
			{
				verifyRecordName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ByteString VerifyResp
		{
			get
			{
				return verifyResp_;
			}
			set
			{
				verifyResp_ = ProtoPreconditions.CheckNotNull((ByteString)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public PveEndRespExtraParam()
		{
		}

		[DebuggerNonUserCode]
		public PveEndRespExtraParam(PveEndRespExtraParam other)
			: this()
		{
			cultivatePoint_ = other.cultivatePoint_;
			cultivateFuns_ = other.cultivateFuns_;
			cultivateShopUnlockLevel_ = other.cultivateShopUnlockLevel_;
			unlockSysIdList_ = ((RepeatedField<int>)(other.unlockSysIdList_)).Clone();
			remainTimes_ = other.remainTimes_;
			cultivateScore_ = other.cultivateScore_;
			cultivateScoreDelta_ = other.cultivateScoreDelta_;
			isPromotionPass_ = other.isPromotionPass_;
			maxDayFreeTimes_ = other.maxDayFreeTimes_;
			ticketId_ = ((RepeatedField<uint>)(other.ticketId_)).Clone();
			ticketCount_ = other.ticketCount_;
			verifyResult_ = other.verifyResult_;
			verifyRecordName_ = other.verifyRecordName_;
			verifyResp_ = other.verifyResp_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PveEndRespExtraParam Clone()
		{
			return new PveEndRespExtraParam(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PveEndRespExtraParam)(this)).Equals((PveEndRespExtraParam)(other as PveEndRespExtraParam));
		}

		[DebuggerNonUserCode]
		public bool Equals(PveEndRespExtraParam other)
		{
			int num = ((other == null) ? 7 : 23);
			while (true)
			{
				switch (num)
				{
				case 24:
					return (byte)(0) != 0;
				case 5:
					num = ((((PveEndRespExtraParam)(this)).CultivateScoreDelta == ((PveEndRespExtraParam)(other)).CultivateScoreDelta) ? 12 : 13);
					break;
				default:
					return (byte)(0) != 0;
				case 17:
					return (byte)(0) != 0;
				case 0:
					num = ((((PveEndRespExtraParam)(this)).CultivatePoint == ((PveEndRespExtraParam)(other)).CultivatePoint) ? 8 : 30);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((PveEndRespExtraParam)(this)).TicketCount == ((PveEndRespExtraParam)(other)).TicketCount) ? 26 : 25);
					break;
				case 20:
					num = ((!(ByteString)(((PveEndRespExtraParam)(this)).VerifyResp) != (ByteString)(((PveEndRespExtraParam)(other)).VerifyResp)) ? 21 : 17);
					break;
				case 12:
					num = ((((PveEndRespExtraParam)(this)).IsPromotionPass != ((PveEndRespExtraParam)(other)).IsPromotionPass) ? 1 : 18);
					break;
				case 19:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 25:
					return (byte)(0) != 0;
				case 14:
					num = ((((PveEndRespExtraParam)(this)).RemainTimes != ((PveEndRespExtraParam)(other)).RemainTimes) ? 11 : 22);
					break;
				case 2:
					num = ((((PveEndRespExtraParam)(this)).CultivateShopUnlockLevel == ((PveEndRespExtraParam)(other)).CultivateShopUnlockLevel) ? 31 : 15);
					break;
				case 23:
					num = ((other != this) ? 0 : 29);
					break;
				case 26:
					num = ((((PveEndRespExtraParam)(this)).VerifyResult != ((PveEndRespExtraParam)(other)).VerifyResult) ? 4 : 27);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 29:
					return (byte)(1) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					num = ((((PveEndRespExtraParam)(this)).MaxDayFreeTimes == ((PveEndRespExtraParam)(other)).MaxDayFreeTimes) ? 28 : 16);
					break;
				case 8:
					num = ((((PveEndRespExtraParam)(this)).CultivateFuns == ((PveEndRespExtraParam)(other)).CultivateFuns) ? 2 : 9);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 30:
					return (byte)(0) != 0;
				case 27:
					num = ((((PveEndRespExtraParam)(this)).VerifyRecordName != ((PveEndRespExtraParam)(other)).VerifyRecordName) ? 10 : 20);
					break;
				case 15:
					return (byte)(0) != 0;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					return (byte)(0) != 0;
				case 31:
					num = ((!((RepeatedField<int>)(unlockSysIdList_)).Equals((RepeatedField<int>)(other.unlockSysIdList_))) ? 6 : 14);
					break;
				case 22:
					num = ((((PveEndRespExtraParam)(this)).CultivateScore != ((PveEndRespExtraParam)(other)).CultivateScore) ? 19 : 5);
					break;
				case 28:
					num = (((RepeatedField<uint>)(ticketId_)).Equals((RepeatedField<uint>)(other.ticketId_)) ? 3 : 24);
					break;
				case 16:
					return (byte)(0) != 0;
				case 21:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num2 = ExprUtility.Xor((num2), (((PveEndRespExtraParam)(this)).MaxDayFreeTimes.GetHashCode()));
					goto IL_0315;
				case 10:
					if (((ByteString)(((PveEndRespExtraParam)(this)).VerifyResp)).Length != 0)
					{
						num = 9;
						continue;
					}
					goto IL_043f;
				case 19:
					num2 = ExprUtility.Xor((num2), (((PveEndRespExtraParam)(this)).CultivateScoreDelta.GetHashCode()));
					goto IL_00a8;
				case 16:
					num2 ^= ticketId_.GetHashCode();
					if (((PveEndRespExtraParam)(this)).TicketCount != 0)
					{
						num = 17;
						continue;
					}
					goto IL_044a;
				case 25:
					num2 ^= ((PveEndRespExtraParam)(this)).CultivatePoint.GetHashCode();
					goto IL_0434;
				case 24:
					if (((PveEndRespExtraParam)(this)).VerifyRecordName.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_01a7;
				case 9:
					num2 ^= ((PveEndRespExtraParam)(this)).VerifyResp.GetHashCode();
					goto IL_043f;
				case 22:
					num2 ^= ((PveEndRespExtraParam)(this)).RemainTimes.GetHashCode();
					goto IL_00b3;
				case 18:
					num2 = ExprUtility.Xor((num2), (((PveEndRespExtraParam)(this)).CultivateScore.GetHashCode()));
					goto IL_0152;
				case 13:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					if (((PveEndRespExtraParam)(this)).MaxDayFreeTimes != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0315;
				case 6:
					num2 = ExprUtility.Xor((num2), (((PveEndRespExtraParam)(this)).VerifyResult.GetHashCode()));
					goto IL_0368;
				case 20:
					num2 ^= unlockSysIdList_.GetHashCode();
					if (((PveEndRespExtraParam)(this)).RemainTimes != 0)
					{
						num = 22;
						continue;
					}
					goto IL_00b3;
				case 17:
					num2 = ExprUtility.Xor((num2), (((PveEndRespExtraParam)(this)).TicketCount.GetHashCode()));
					goto IL_044a;
				case 4:
					num2 = ExprUtility.Xor((num2), (((PveEndRespExtraParam)(this)).VerifyRecordName.GetHashCode()));
					goto IL_01a7;
				case 2:
					if (((PveEndRespExtraParam)(this)).IsPromotionPass)
					{
						num = 21;
						continue;
					}
					goto IL_0109;
				case 21:
					num2 ^= ((PveEndRespExtraParam)(this)).IsPromotionPass.GetHashCode();
					goto IL_0109;
				case 7:
					if (_unknownFields != null)
					{
						num = 13;
						continue;
					}
					break;
				case 15:
					if (((PveEndRespExtraParam)(this)).CultivateFuns != 0)
					{
						num = 14;
						continue;
					}
					goto IL_035d;
				case 14:
					num2 = ExprUtility.Xor((num2), (((PveEndRespExtraParam)(this)).CultivateFuns.GetHashCode()));
					goto IL_035d;
				case 12:
					if (((PveEndRespExtraParam)(this)).VerifyResult != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0368;
				case 5:
					num2 ^= ((PveEndRespExtraParam)(this)).CultivateShopUnlockLevel.GetHashCode();
					goto IL_027c;
				default:
					num2 = 1;
					if (((PveEndRespExtraParam)(this)).CultivatePoint != 0)
					{
						num = 25;
						continue;
					}
					goto IL_0434;
				case 11:
					if (((PveEndRespExtraParam)(this)).CultivateShopUnlockLevel != 0)
					{
						num = 5;
						continue;
					}
					goto IL_027c;
				case 23:
					if (((PveEndRespExtraParam)(this)).CultivateScoreDelta != 0)
					{
						num = 19;
						continue;
					}
					goto IL_00a8;
				case 0:
					{
						if (((PveEndRespExtraParam)(this)).CultivateScore != 0)
						{
							num = 18;
							continue;
						}
						goto IL_0152;
					}
					IL_01a7:
					num = 10;
					continue;
					IL_0434:
					num = 15;
					continue;
					IL_027c:
					num = 20;
					continue;
					IL_044a:
					num = 12;
					continue;
					IL_035d:
					num = 11;
					continue;
					IL_00a8:
					num = 2;
					continue;
					IL_0109:
					num = 3;
					continue;
					IL_0368:
					num = 24;
					continue;
					IL_0315:
					num = 16;
					continue;
					IL_0152:
					num = 23;
					continue;
					IL_00b3:
					num = 0;
					continue;
					IL_043f:
					num = 7;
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
						goto __obf_state_130_default;
			__obf_state_130_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_130_7:
				((RepeatedField<uint>)(ticketId_)).WriteTo(ref output, (FieldCodec<uint>)(_repeated_ticketId_codec));
				if (((PveEndRespExtraParam)(this)).TicketCount != 0)
				{
					goto __obf_state_130_25;
				}
				goto IL_03d4;
			__obf_state_130_9:
				if (((PveEndRespExtraParam)(this)).IsPromotionPass)
				{
					goto __obf_state_130_18;
				}
				goto IL_03be;
			__obf_state_130_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PveEndRespExtraParam)(this)).CultivateScoreDelta));
				goto IL_0540;
			__obf_state_130_8:
				if (_unknownFields != null)
				{
					goto __obf_state_130_5;
				}
				return;
			__obf_state_130_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(168))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PveEndRespExtraParam)(this)).VerifyResult));
				goto IL_0535;
			__obf_state_130_15:
				if (((PveEndRespExtraParam)(this)).CultivateFuns != 0)
				{
					goto __obf_state_130_10;
				}
				goto IL_008f;
			__obf_state_130_20:
				if (((PveEndRespExtraParam)(this)).VerifyRecordName.Length != 0)
				{
					goto __obf_state_130_1;
				}
				goto IL_00f0;
			__obf_state_130_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((1057169443), (1866974592)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PveEndRespExtraParam)(this)).TicketCount));
				goto IL_03d4;
			__obf_state_130_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PveEndRespExtraParam)(this)).RemainTimes));
				goto IL_009a;
			__obf_state_130_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PveEndRespExtraParam)(this)).CultivateScore));
				goto IL_01a8;
			__obf_state_130_12:
				if (((PveEndRespExtraParam)(this)).VerifyResult != 0)
				{
					goto __obf_state_130_19;
				}
				goto IL_0535;
			__obf_state_130_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PveEndRespExtraParam)(this)).CultivatePoint));
				goto IL_0429;
			__obf_state_130_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PveEndRespExtraParam)(this)).CultivateFuns));
				goto IL_008f;
			__obf_state_130_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(178))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((PveEndRespExtraParam)(this)).VerifyRecordName));
				goto IL_00f0;
			__obf_state_130_24:
				if (((PveEndRespExtraParam)(this)).CultivateShopUnlockLevel != 0)
				{
					goto __obf_state_130_22;
				}
				goto IL_019d;
			__obf_state_130_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)186)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBytes((ByteString)(((PveEndRespExtraParam)(this)).VerifyResp));
				goto IL_0172;
			__obf_state_130_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PveEndRespExtraParam)(this)).CultivateShopUnlockLevel));
				goto IL_019d;
			__obf_state_130_17:
				if (((ByteString)(((PveEndRespExtraParam)(this)).VerifyResp)).Length != 0)
				{
					goto __obf_state_130_3;
				}
				goto IL_0172;
			__obf_state_130_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PveEndRespExtraParam)(this)).MaxDayFreeTimes));
				goto IL_0192;
			__obf_state_130_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((PveEndRespExtraParam)(this)).IsPromotionPass ? ((byte)1) : ((byte)0))) != 0);
				goto IL_03be;
			__obf_state_130_6:
				if (((PveEndRespExtraParam)(this)).CultivateScore != 0)
				{
					goto __obf_state_130_2;
				}
				goto IL_01a8;
			__obf_state_130_23:
				if (((PveEndRespExtraParam)(this)).CultivateScoreDelta != 0)
				{
					goto __obf_state_130_21;
				}
				goto IL_0540;
			__obf_state_130_16:
				if (((PveEndRespExtraParam)(this)).MaxDayFreeTimes != 0)
				{
					goto __obf_state_130_0;
				}
				goto IL_0192;
			__obf_state_130_default:
				if (((PveEndRespExtraParam)(this)).CultivatePoint != 0)
				{
					goto __obf_state_130_13;
				}
				goto IL_0429;
			__obf_state_130_14:
				{
					((RepeatedField<int>)(unlockSysIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_unlockSysIdList_codec));
					if (((PveEndRespExtraParam)(this)).RemainTimes != 0)
					{
						goto __obf_state_130_4;
					}
					goto IL_009a;
				}
			IL_0535:
				goto __obf_state_130_20;
			IL_0192:
				goto __obf_state_130_7;
			IL_0540:
				goto __obf_state_130_9;
			IL_0172:
				goto __obf_state_130_8;
			IL_019d:
				goto __obf_state_130_14;
			IL_0429:
				goto __obf_state_130_15;
			IL_03d4:
				goto __obf_state_130_12;
			IL_01a8:
				goto __obf_state_130_23;
			IL_009a:
				goto __obf_state_130_6;
			IL_03be:
				goto __obf_state_130_16;
			IL_00f0:
				goto __obf_state_130_17;
			IL_008f:
				goto __obf_state_130_24;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 21:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PveEndRespExtraParam)(this)).CultivatePoint));
					goto IL_00ef;
				case 14:
					if (((PveEndRespExtraParam)(this)).CultivateScoreDelta != 0)
					{
						num = 13;
						continue;
					}
					goto IL_04d9;
				case 19:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PveEndRespExtraParam)(this)).RemainTimes))));
					goto IL_01a5;
				case 23:
					if (((PveEndRespExtraParam)(this)).MaxDayFreeTimes != 0)
					{
						num = 3;
						continue;
					}
					goto IL_010c;
				case 1:
					if (((PveEndRespExtraParam)(this)).VerifyRecordName.Length != 0)
					{
						num = 25;
						continue;
					}
					goto IL_03b5;
				case 16:
					if (((PveEndRespExtraParam)(this)).CultivateScore != 0)
					{
						num = 12;
						continue;
					}
					goto IL_015a;
				case 5:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_0378;
				case 20:
					num2 += ((RepeatedField<uint>)(ticketId_)).CalculateSize((FieldCodec<uint>)(_repeated_ticketId_codec));
					if (((PveEndRespExtraParam)(this)).TicketCount != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0165;
				case 10:
					if (((PveEndRespExtraParam)(this)).CultivateFuns != 0)
					{
						num = 9;
						continue;
					}
					goto IL_027a;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 11:
					if (((PveEndRespExtraParam)(this)).CultivateShopUnlockLevel != 0)
					{
						num = 17;
						continue;
					}
					goto IL_012e;
				case 22:
					if (((ByteString)(((PveEndRespExtraParam)(this)).VerifyResp)).Length != 0)
					{
						num = 18;
						continue;
					}
					goto IL_04ef;
				case 8:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((PveEndRespExtraParam)(this)).VerifyResult));
					goto IL_0264;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((PveEndRespExtraParam)(this)).CultivatePoint != 0)
					{
						num = 21;
						continue;
					}
					goto IL_00ef;
				case 18:
					num2 += 2 + CodedOutputStream.ComputeBytesSize((ByteString)(((PveEndRespExtraParam)(this)).VerifyResp));
					goto IL_04ef;
				case 13:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PveEndRespExtraParam)(this)).CultivateScoreDelta));
					goto IL_04d9;
				case 24:
					if (((PveEndRespExtraParam)(this)).IsPromotionPass)
					{
						num = 4;
						continue;
					}
					goto IL_0378;
				case 15:
					num2 += ((RepeatedField<int>)(unlockSysIdList_)).CalculateSize((FieldCodec<int>)(_repeated_unlockSysIdList_codec));
					if (((PveEndRespExtraParam)(this)).RemainTimes != 0)
					{
						num = 19;
						continue;
					}
					goto IL_01a5;
				case 12:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PveEndRespExtraParam)(this)).CultivateScore));
					goto IL_015a;
				case 6:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((PveEndRespExtraParam)(this)).TicketCount))));
					goto IL_0165;
				case 9:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((PveEndRespExtraParam)(this)).CultivateFuns))));
					goto IL_027a;
				case 25:
					num2 += 2 + CodedOutputStream.ComputeStringSize((string)(((PveEndRespExtraParam)(this)).VerifyRecordName));
					goto IL_03b5;
				case 3:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((PveEndRespExtraParam)(this)).MaxDayFreeTimes))));
					goto IL_010c;
				case 7:
					if (((PveEndRespExtraParam)(this)).VerifyResult != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0264;
				case 17:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PveEndRespExtraParam)(this)).CultivateShopUnlockLevel));
						goto IL_012e;
					}
					IL_04d9:
					num = 24;
					continue;
					IL_03b5:
					num = 22;
					continue;
					IL_0264:
					num = 1;
					continue;
					IL_04ef:
					num = 5;
					continue;
					IL_010c:
					num = 20;
					continue;
					IL_012e:
					num = 15;
					continue;
					IL_027a:
					num = 11;
					continue;
					IL_01a5:
					num = 16;
					continue;
					IL_0165:
					num = 7;
					continue;
					IL_0378:
					num = 23;
					continue;
					IL_00ef:
					num = 10;
					continue;
					IL_015a:
					num = 14;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PveEndRespExtraParam other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_131_default;
			__obf_state_131_22:
				((PveEndRespExtraParam)(this)).VerifyResult = (((PveEndRespExtraParam)(other)).VerifyResult);
				goto IL_0159;
			__obf_state_131_13:
				if (((PveEndRespExtraParam)(other)).VerifyRecordName.Length != 0)
				{
					goto __obf_state_131_6;
				}
				goto IL_01c8;
			__obf_state_131_10:
				((PveEndRespExtraParam)(this)).MaxDayFreeTimes = (((PveEndRespExtraParam)(other)).MaxDayFreeTimes);
				goto IL_021e;
			__obf_state_131_default:
				if (((PveEndRespExtraParam)(other)).CultivatePoint != 0)
				{
					goto __obf_state_131_0;
				}
				goto IL_0333;
			__obf_state_131_19:
				((PveEndRespExtraParam)(this)).VerifyResp = (ByteString)(((PveEndRespExtraParam)(other)).VerifyResp);
				goto IL_0176;
			__obf_state_131_4:
				((RepeatedField<int>)(unlockSysIdList_)).Add((IEnumerable<int>)(other.unlockSysIdList_));
				if (((PveEndRespExtraParam)(other)).RemainTimes != 0)
				{
					goto __obf_state_131_9;
				}
				goto IL_0077;
			__obf_state_131_8:
				((PveEndRespExtraParam)(this)).CultivateScore = (((PveEndRespExtraParam)(other)).CultivateScore);
				goto IL_0208;
			__obf_state_131_12:
				if (((PveEndRespExtraParam)(other)).CultivateShopUnlockLevel != 0)
				{
					goto __obf_state_131_5;
				}
				goto IL_027e;
			__obf_state_131_16:
				((PveEndRespExtraParam)(this)).TicketCount = (((PveEndRespExtraParam)(other)).TicketCount);
				goto IL_03b5;
			__obf_state_131_11:
				if (((PveEndRespExtraParam)(other)).VerifyResult != 0)
				{
					goto __obf_state_131_22;
				}
				goto IL_0159;
			__obf_state_131_21:
				((PveEndRespExtraParam)(this)).IsPromotionPass = ((((PveEndRespExtraParam)(other)).IsPromotionPass ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0273;
			__obf_state_131_2:
				((RepeatedField<uint>)(ticketId_)).Add((IEnumerable<uint>)(other.ticketId_));
				if (((PveEndRespExtraParam)(other)).TicketCount != 0)
				{
					goto __obf_state_131_16;
				}
				goto IL_03b5;
			__obf_state_131_17:
				if (((ByteString)(((PveEndRespExtraParam)(other)).VerifyResp)).Length != 0)
				{
					goto __obf_state_131_19;
				}
				goto IL_0176;
			__obf_state_131_14:
				if (((PveEndRespExtraParam)(other)).IsPromotionPass)
				{
					goto __obf_state_131_21;
				}
				goto IL_0273;
			__obf_state_131_3:
				if (((PveEndRespExtraParam)(other)).CultivateFuns != 0)
				{
					goto __obf_state_131_20;
				}
				goto IL_01bd;
			__obf_state_131_1:
				if (((PveEndRespExtraParam)(other)).CultivateScore != 0)
				{
					goto __obf_state_131_8;
				}
				goto IL_0208;
			__obf_state_131_6:
				((PveEndRespExtraParam)(this)).VerifyRecordName = (string)(((PveEndRespExtraParam)(other)).VerifyRecordName);
				goto IL_01c8;
			__obf_state_131_24:
				if (((PveEndRespExtraParam)(other)).MaxDayFreeTimes != 0)
				{
					goto __obf_state_131_10;
				}
				goto IL_021e;
			__obf_state_131_0:
				((PveEndRespExtraParam)(this)).CultivatePoint = (((PveEndRespExtraParam)(other)).CultivatePoint);
				goto IL_0333;
			__obf_state_131_5:
				((PveEndRespExtraParam)(this)).CultivateShopUnlockLevel = (((PveEndRespExtraParam)(other)).CultivateShopUnlockLevel);
				goto IL_027e;
			__obf_state_131_20:
				((PveEndRespExtraParam)(this)).CultivateFuns = (((PveEndRespExtraParam)(other)).CultivateFuns);
				goto IL_01bd;
			__obf_state_131_18:
				if (((PveEndRespExtraParam)(other)).CultivateScoreDelta != 0)
				{
					goto __obf_state_131_7;
				}
				goto IL_02d5;
			__obf_state_131_9:
				((PveEndRespExtraParam)(this)).RemainTimes = (((PveEndRespExtraParam)(other)).RemainTimes);
				goto IL_0077;
			__obf_state_131_7:
				((PveEndRespExtraParam)(this)).CultivateScoreDelta = (((PveEndRespExtraParam)(other)).CultivateScoreDelta);
				goto IL_02d5;
			__obf_state_131_15:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_02d5:
				goto __obf_state_131_14;
			IL_0176:
				goto __obf_state_131_15;
			IL_01bd:
				goto __obf_state_131_12;
			IL_0333:
				goto __obf_state_131_3;
			IL_021e:
				goto __obf_state_131_2;
			IL_0273:
				goto __obf_state_131_24;
			IL_03b5:
				goto __obf_state_131_11;
			IL_0159:
				goto __obf_state_131_13;
			IL_027e:
				goto __obf_state_131_4;
			IL_0208:
				goto __obf_state_131_18;
			IL_01c8:
				goto __obf_state_131_17;
			IL_0077:
				goto __obf_state_131_1;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 28:
						((PveEndRespExtraParam)(this)).TicketCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 31:
						num = ((num2 > (uint)16) ? 16 : 6);
						continue;
					case 14:
						if (num2 != (uint)16)
						{
							goto IL_01ee;
						}
						num = 27;
						continue;
					case 21:
						((PveEndRespExtraParam)(this)).MaxDayFreeTimes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((PveEndRespExtraParam)(this)).CultivateShopUnlockLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 32:
						num = ((num2 != (uint)56) ? 36 : 25);
						continue;
					case 22:
						if (num2 == (uint)186)
						{
							num = 2;
							continue;
						}
						goto IL_01ee;
					case 26:
						((PveEndRespExtraParam)(this)).CultivateScoreDelta = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 18:
						num = ((num2 <= (uint)(537900291 ^ 0x200FB563)) ? 29 : 17);
						continue;
					case 38:
						num = ((num2 <= (uint)(40)) ? 31 : 7);
						continue;
					case 36:
						if (num2 != (uint)64)
						{
							goto IL_01ee;
						}
						num = 26;
						continue;
					case 27:
						((PveEndRespExtraParam)(this)).CultivateFuns = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						if (num2 != (uint)(40))
						{
							goto IL_01ee;
						}
						goto IL_049f;
					case 35:
						if (num2 == (uint)(168))
						{
							num = 11;
							continue;
						}
						goto IL_01ee;
					case 30:
						((PveEndRespExtraParam)(this)).CultivatePoint = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 37:
						((PveEndRespExtraParam)(this)).VerifyRecordName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 13:
						if (num2 != (uint)(42))
						{
							num = 10;
							continue;
						}
						goto IL_049f;
					case 4:
						((RepeatedField<uint>)(ticketId_)).AddEntriesFrom(ref input, (FieldCodec<uint>)(_repeated_ticketId_codec));
						break;
					case 8:
						if (num2 != (uint)ExprUtility.Xor((537900291), (537900387)))
						{
							goto IL_01ee;
						}
						num = 21;
						continue;
					case 11:
						((PveEndRespExtraParam)(this)).VerifyResult = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						((PveEndRespExtraParam)(this)).IsPromotionPass = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 25:
						((PveEndRespExtraParam)(this)).CultivateScore = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 <= (uint)(2107430259 ^ 0x7D9CD543)) ? 13 : 32);
						continue;
					case 17:
						if (num2 != (uint)(120))
						{
							num = 23;
							continue;
						}
						goto IL_03fa;
					case 6:
						num = ((num2 != (uint)8) ? 14 : 30);
						continue;
					case 10:
						if (num2 == (uint)(2107430259 ^ 0x7D9CD543))
						{
							num = 33;
							continue;
						}
						goto IL_01ee;
					case 24:
						num = ((num2 > (uint)(168)) ? 15 : 34);
						continue;
					case 15:
						num = ((num2 == (uint)(178)) ? 37 : 22);
						continue;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 12;
						continue;
					case 3:
						((RepeatedField<int>)(unlockSysIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_unlockSysIdList_codec));
						break;
					case 23:
						if (num2 != (uint)(122))
						{
							goto IL_01ee;
						}
						goto IL_03fa;
					case 1:
						num = ((num2 > (uint)(122)) ? 24 : 18);
						continue;
					default:
						num = ((num2 <= (uint)64) ? 38 : 1);
						continue;
					case 33:
						((PveEndRespExtraParam)(this)).RemainTimes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((PveEndRespExtraParam)(this)).VerifyResp = (ByteString)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBytes());
						break;
					case 34:
						num = ((num2 != (uint)ExprUtility.Multiply((1057169443), (1866974592))) ? 35 : 28);
						continue;
					case 16:
						num = ((num2 == (uint)32) ? 0 : 20);
						continue;
					case 29:
						{
							num = ((num2 == (uint)72) ? 19 : 8);
							continue;
						}
						IL_01ee:
						num = 9;
						continue;
						IL_049f:
						num = 3;
						continue;
						IL_03fa:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
