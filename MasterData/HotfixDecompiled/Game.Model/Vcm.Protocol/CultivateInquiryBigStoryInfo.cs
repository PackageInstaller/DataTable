namespace Vcm.Protocol
{
	public sealed class CultivateInquiryBigStoryInfo : IMessage<CultivateInquiryBigStoryInfo>, IMessage, IEquatable<CultivateInquiryBigStoryInfo>, IDeepCloneable<CultivateInquiryBigStoryInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<CultivateInquiryBigStoryInfo> _parser = new MessageParser<CultivateInquiryBigStoryInfo>(() => new CultivateInquiryBigStoryInfo());

		private UnknownFieldSet _unknownFields;

		public const int InquiryStoryIdFieldNumber = 1;

		private int inquiryStoryId_;

		public const int InquiryStoryStatusFieldNumber = 2;

		private int inquiryStoryStatus_;

		public const int CompletePrepositionStoryFieldNumber = 3;

		private int completePrepositionStory_;

		public const int TimeLimitFieldNumber = 4;

		private int timeLimit_;

		public const int StartTimeFieldNumber = 5;

		private long startTime_;

		public const int EndTimeFieldNumber = 6;

		private long endTime_;

		public const int RemainTimeFieldNumber = 7;

		private int remainTime_;

		public const int LittleStoryListFieldNumber = 11;

		private static readonly FieldCodec<CultivateInquiryLittleStoryInfo> _repeated_littleStoryList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<CultivateInquiryLittleStoryInfo>)(CultivateInquiryLittleStoryInfo.Parser));

		private readonly RepeatedField<CultivateInquiryLittleStoryInfo> littleStoryList_ = new RepeatedField<CultivateInquiryLittleStoryInfo>();

		public const int RewardListFieldNumber = 12;

		private static readonly FieldCodec<Cfg.Cultivation.InquiryRewardBase> _repeated_rewardList_codec = FieldCodec.ForMessage(((uint)98), (MessageParser<Cfg.Cultivation.InquiryRewardBase>)(Cfg.Cultivation.InquiryRewardBase.Parser));

		private readonly RepeatedField<Cfg.Cultivation.InquiryRewardBase> rewardList_ = new RepeatedField<Cfg.Cultivation.InquiryRewardBase>();

		[DebuggerNonUserCode]
		public static MessageParser<CultivateInquiryBigStoryInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[18];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CultivateInquiryBigStoryInfo.Descriptor;

		[DebuggerNonUserCode]
		public int InquiryStoryId
		{
			get
			{
				return inquiryStoryId_;
			}
			set
			{
				inquiryStoryId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InquiryStoryStatus
		{
			get
			{
				return inquiryStoryStatus_;
			}
			set
			{
				inquiryStoryStatus_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CompletePrepositionStory
		{
			get
			{
				return completePrepositionStory_;
			}
			set
			{
				completePrepositionStory_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TimeLimit
		{
			get
			{
				return timeLimit_;
			}
			set
			{
				timeLimit_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long StartTime
		{
			get
			{
				return startTime_;
			}
			set
			{
				startTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long EndTime
		{
			get
			{
				return endTime_;
			}
			set
			{
				endTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RemainTime
		{
			get
			{
				return remainTime_;
			}
			set
			{
				remainTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<CultivateInquiryLittleStoryInfo> LittleStoryList => littleStoryList_;

		[DebuggerNonUserCode]
		public RepeatedField<Cfg.Cultivation.InquiryRewardBase> RewardList => rewardList_;

		[DebuggerNonUserCode]
		public CultivateInquiryBigStoryInfo()
		{
		}

		[DebuggerNonUserCode]
		public CultivateInquiryBigStoryInfo(CultivateInquiryBigStoryInfo other)
			: this()
		{
			inquiryStoryId_ = other.inquiryStoryId_;
			inquiryStoryStatus_ = other.inquiryStoryStatus_;
			completePrepositionStory_ = other.completePrepositionStory_;
			timeLimit_ = other.timeLimit_;
			startTime_ = other.startTime_;
			endTime_ = other.endTime_;
			remainTime_ = other.remainTime_;
			littleStoryList_ = ((RepeatedField<CultivateInquiryLittleStoryInfo>)(other.littleStoryList_)).Clone();
			rewardList_ = ((RepeatedField<Cfg.Cultivation.InquiryRewardBase>)(other.rewardList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CultivateInquiryBigStoryInfo Clone()
		{
			return new CultivateInquiryBigStoryInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CultivateInquiryBigStoryInfo)(this)).Equals((CultivateInquiryBigStoryInfo)(other as CultivateInquiryBigStoryInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(CultivateInquiryBigStoryInfo other)
		{
			int num = ((other == null) ? 21 : 20);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((CultivateInquiryBigStoryInfo)(this)).InquiryStoryId == ((CultivateInquiryBigStoryInfo)(other)).InquiryStoryId) ? 15 : 9);
					break;
				case 13:
					return (byte)(0) != 0;
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					num = ((((CultivateInquiryBigStoryInfo)(this)).EndTime != ((CultivateInquiryBigStoryInfo)(other)).EndTime) ? 0 : 11);
					break;
				case 15:
					num = ((((CultivateInquiryBigStoryInfo)(this)).InquiryStoryStatus != ((CultivateInquiryBigStoryInfo)(other)).InquiryStoryStatus) ? 12 : 19);
					break;
				case 20:
					num = ((other != this) ? 2 : 14);
					break;
				case 8:
					return (byte)(0) != 0;
				case 4:
					num = ((((CultivateInquiryBigStoryInfo)(this)).StartTime != ((CultivateInquiryBigStoryInfo)(other)).StartTime) ? 17 : 18);
					break;
				case 10:
					num = ((!((RepeatedField<CultivateInquiryLittleStoryInfo>)(littleStoryList_)).Equals((RepeatedField<CultivateInquiryLittleStoryInfo>)(other.littleStoryList_))) ? 6 : 5);
					break;
				case 12:
					return (byte)(0) != 0;
				case 19:
					num = ((((CultivateInquiryBigStoryInfo)(this)).CompletePrepositionStory != ((CultivateInquiryBigStoryInfo)(other)).CompletePrepositionStory) ? 13 : 7);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				case 14:
					return (byte)(1) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((CultivateInquiryBigStoryInfo)(this)).TimeLimit == ((CultivateInquiryBigStoryInfo)(other)).TimeLimit) ? 4 : 3);
					break;
				case 5:
					num = (((RepeatedField<Cfg.Cultivation.InquiryRewardBase>)(rewardList_)).Equals((RepeatedField<Cfg.Cultivation.InquiryRewardBase>)(other.rewardList_)) ? 1 : 8);
					break;
				case 11:
					num = ((((CultivateInquiryBigStoryInfo)(this)).RemainTime == ((CultivateInquiryBigStoryInfo)(other)).RemainTime) ? 10 : 16);
					break;
				case 17:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 1:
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
				case 11:
					num2 ^= ((CultivateInquiryBigStoryInfo)(this)).RemainTime.GetHashCode();
					goto IL_01e8;
				case 1:
					num2 = ExprUtility.Xor((num2), (littleStoryList_.GetHashCode()));
					num2 ^= rewardList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 0:
					if (((CultivateInquiryBigStoryInfo)(this)).StartTime != 0L)
					{
						num = 13;
						continue;
					}
					goto IL_02a6;
				case 13:
					num2 ^= ((CultivateInquiryBigStoryInfo)(this)).StartTime.GetHashCode();
					goto IL_02a6;
				case 15:
					if (((CultivateInquiryBigStoryInfo)(this)).RemainTime != 0)
					{
						num = 11;
						continue;
					}
					goto IL_01e8;
				case 5:
					num2 ^= ((CultivateInquiryBigStoryInfo)(this)).InquiryStoryId.GetHashCode();
					goto IL_0170;
				case 7:
					num2 ^= ((CultivateInquiryBigStoryInfo)(this)).EndTime.GetHashCode();
					goto IL_0271;
				case 14:
					if (((CultivateInquiryBigStoryInfo)(this)).EndTime != 0L)
					{
						num = 7;
						continue;
					}
					goto IL_0271;
				case 6:
					num2 = ExprUtility.Xor((num2), (((CultivateInquiryBigStoryInfo)(this)).InquiryStoryStatus.GetHashCode()));
					goto IL_0165;
				case 3:
					if (((CultivateInquiryBigStoryInfo)(this)).CompletePrepositionStory != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0246;
				case 2:
					num2 = ExprUtility.Xor((num2), (((CultivateInquiryBigStoryInfo)(this)).TimeLimit.GetHashCode()));
					goto IL_0266;
				case 4:
					if (((CultivateInquiryBigStoryInfo)(this)).TimeLimit != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0266;
				case 8:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 12:
					num2 ^= ((CultivateInquiryBigStoryInfo)(this)).CompletePrepositionStory.GetHashCode();
					goto IL_0246;
				case 10:
					if (((CultivateInquiryBigStoryInfo)(this)).InquiryStoryStatus != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0165;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((CultivateInquiryBigStoryInfo)(this)).InquiryStoryId != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0170;
					}
					IL_0266:
					num = 0;
					continue;
					IL_02a6:
					num = 14;
					continue;
					IL_0246:
					num = 4;
					continue;
					IL_0165:
					num = 3;
					continue;
					IL_0271:
					num = 15;
					continue;
					IL_0170:
					num = 10;
					continue;
					IL_01e8:
					num = 1;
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
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 0:
					((RepeatedField<CultivateInquiryLittleStoryInfo>)(littleStoryList_)).WriteTo(ref output, (FieldCodec<CultivateInquiryLittleStoryInfo>)(_repeated_littleStoryList_codec));
					((RepeatedField<Cfg.Cultivation.InquiryRewardBase>)(rewardList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.InquiryRewardBase>)(_repeated_rewardList_codec));
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					return;
				case 15:
					if (((CultivateInquiryBigStoryInfo)(this)).RemainTime != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00ad;
				case 2:
					if (((CultivateInquiryBigStoryInfo)(this)).InquiryStoryStatus != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0113;
				case 12:
					if (((CultivateInquiryBigStoryInfo)(this)).TimeLimit != 0)
					{
						num = 4;
						continue;
					}
					goto IL_011e;
				default:
					if (((CultivateInquiryBigStoryInfo)(this)).InquiryStoryId != 0)
					{
						num = 10;
						continue;
					}
					break;
				case 11:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((CultivateInquiryBigStoryInfo)(this)).StartTime));
					goto IL_0069;
				case 8:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((CultivateInquiryBigStoryInfo)(this)).EndTime));
					goto IL_0059;
				case 13:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CultivateInquiryBigStoryInfo)(this)).CompletePrepositionStory));
					goto IL_0061;
				case 10:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CultivateInquiryBigStoryInfo)(this)).InquiryStoryId));
					break;
				case 5:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 6:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CultivateInquiryBigStoryInfo)(this)).RemainTime));
					goto IL_00ad;
				case 1:
					if (((CultivateInquiryBigStoryInfo)(this)).StartTime != 0L)
					{
						num = 11;
						continue;
					}
					goto IL_0069;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CultivateInquiryBigStoryInfo)(this)).InquiryStoryStatus));
					goto IL_0113;
				case 14:
					if (((CultivateInquiryBigStoryInfo)(this)).EndTime != 0L)
					{
						num = 8;
						continue;
					}
					goto IL_0059;
				case 9:
					if (((CultivateInquiryBigStoryInfo)(this)).CompletePrepositionStory != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0061;
				case 4:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CultivateInquiryBigStoryInfo)(this)).TimeLimit));
						goto IL_011e;
					}
					IL_00ad:
					num = 0;
					continue;
					IL_0113:
					num = 9;
					continue;
					IL_0061:
					num = 12;
					continue;
					IL_0059:
					num = 15;
					continue;
					IL_0069:
					num = 14;
					continue;
					IL_011e:
					num = 1;
					continue;
				}
				num = 2;
			}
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
				case 8:
					if (((CultivateInquiryBigStoryInfo)(this)).EndTime != 0L)
					{
						num = 1;
						continue;
					}
					goto IL_0159;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CultivateInquiryBigStoryInfo)(this)).InquiryStoryId));
					goto IL_02c4;
				case 11:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CultivateInquiryBigStoryInfo)(this)).RemainTime))))));
					goto IL_00f5;
				case 9:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt64Size((((CultivateInquiryBigStoryInfo)(this)).EndTime))));
					goto IL_0159;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CultivateInquiryBigStoryInfo)(this)).TimeLimit));
					goto IL_01a9;
				case 14:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CultivateInquiryBigStoryInfo)(this)).CompletePrepositionStory))));
					goto IL_008f;
				case 15:
					if (((CultivateInquiryBigStoryInfo)(this)).StartTime != 0L)
					{
						num = 13;
						continue;
					}
					goto IL_00ea;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CultivateInquiryBigStoryInfo)(this)).InquiryStoryStatus));
					goto IL_032d;
				case 5:
					num2 += ((RepeatedField<CultivateInquiryLittleStoryInfo>)(littleStoryList_)).CalculateSize((FieldCodec<CultivateInquiryLittleStoryInfo>)(_repeated_littleStoryList_codec));
					num2 += ((RepeatedField<Cfg.Cultivation.InquiryRewardBase>)(rewardList_)).CalculateSize((FieldCodec<Cfg.Cultivation.InquiryRewardBase>)(_repeated_rewardList_codec));
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 7:
					if (((CultivateInquiryBigStoryInfo)(this)).CompletePrepositionStory != 0)
					{
						num = 14;
						continue;
					}
					goto IL_008f;
				case 4:
					if (((CultivateInquiryBigStoryInfo)(this)).InquiryStoryStatus != 0)
					{
						num = 3;
						continue;
					}
					goto IL_032d;
				default:
					num2 = 0;
					if (((CultivateInquiryBigStoryInfo)(this)).InquiryStoryId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_02c4;
				case 10:
					if (((CultivateInquiryBigStoryInfo)(this)).RemainTime != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00f5;
				case 12:
					if (((CultivateInquiryBigStoryInfo)(this)).TimeLimit != 0)
					{
						num = 6;
						continue;
					}
					goto IL_01a9;
				case 13:
					{
						num2 += (1) + CodedOutputStream.ComputeInt64Size((((CultivateInquiryBigStoryInfo)(this)).StartTime));
						goto IL_00ea;
					}
					IL_00f5:
					num = 5;
					continue;
					IL_02c4:
					num = 4;
					continue;
					IL_032d:
					num = 7;
					continue;
					IL_0159:
					num = 10;
					continue;
					IL_00ea:
					num = 8;
					continue;
					IL_008f:
					num = 12;
					continue;
					IL_01a9:
					num = 15;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CultivateInquiryBigStoryInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_639_default;
			__obf_state_639_12:
				((CultivateInquiryBigStoryInfo)(this)).EndTime = (((CultivateInquiryBigStoryInfo)(other)).EndTime);
				goto IL_0206;
			__obf_state_639_10:
				if (((CultivateInquiryBigStoryInfo)(other)).StartTime != 0L)
				{
					goto __obf_state_639_3;
				}
				goto IL_018c;
			__obf_state_639_4:
				((CultivateInquiryBigStoryInfo)(this)).CompletePrepositionStory = (((CultivateInquiryBigStoryInfo)(other)).CompletePrepositionStory);
				goto IL_0176;
			__obf_state_639_5:
				if (((CultivateInquiryBigStoryInfo)(other)).InquiryStoryStatus != 0)
				{
					goto __obf_state_639_9;
				}
				goto IL_011e;
			__obf_state_639_11:
				if (((CultivateInquiryBigStoryInfo)(other)).RemainTime != 0)
				{
					goto __obf_state_639_0;
				}
				goto IL_0197;
			__obf_state_639_8:
				((CultivateInquiryBigStoryInfo)(this)).TimeLimit = (((CultivateInquiryBigStoryInfo)(other)).TimeLimit);
				goto IL_005a;
			__obf_state_639_3:
				((CultivateInquiryBigStoryInfo)(this)).StartTime = (((CultivateInquiryBigStoryInfo)(other)).StartTime);
				goto IL_018c;
			__obf_state_639_13:
				if (((CultivateInquiryBigStoryInfo)(other)).CompletePrepositionStory != 0)
				{
					goto __obf_state_639_4;
				}
				goto IL_0176;
			__obf_state_639_9:
				((CultivateInquiryBigStoryInfo)(this)).InquiryStoryStatus = (((CultivateInquiryBigStoryInfo)(other)).InquiryStoryStatus);
				goto IL_011e;
			__obf_state_639_default:
				if (((CultivateInquiryBigStoryInfo)(other)).InquiryStoryId != 0)
				{
					goto __obf_state_639_1;
				}
				goto IL_016b;
			__obf_state_639_6:
				if (((CultivateInquiryBigStoryInfo)(other)).EndTime != 0L)
				{
					goto __obf_state_639_12;
				}
				goto IL_0206;
			__obf_state_639_14:
				if (((CultivateInquiryBigStoryInfo)(other)).TimeLimit != 0)
				{
					goto __obf_state_639_8;
				}
				goto IL_005a;
			__obf_state_639_0:
				((CultivateInquiryBigStoryInfo)(this)).RemainTime = (((CultivateInquiryBigStoryInfo)(other)).RemainTime);
				goto IL_0197;
			__obf_state_639_1:
				((CultivateInquiryBigStoryInfo)(this)).InquiryStoryId = (((CultivateInquiryBigStoryInfo)(other)).InquiryStoryId);
				goto IL_016b;
			__obf_state_639_2:
				{
					((RepeatedField<CultivateInquiryLittleStoryInfo>)(littleStoryList_)).Add((IEnumerable<CultivateInquiryLittleStoryInfo>)(other.littleStoryList_));
					((RepeatedField<Cfg.Cultivation.InquiryRewardBase>)(rewardList_)).Add((IEnumerable<Cfg.Cultivation.InquiryRewardBase>)(other.rewardList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0176:
				goto __obf_state_639_14;
			IL_016b:
				goto __obf_state_639_5;
			IL_0206:
				goto __obf_state_639_11;
			IL_005a:
				goto __obf_state_639_10;
			IL_018c:
				goto __obf_state_639_6;
			IL_0197:
				goto __obf_state_639_2;
			IL_011e:
				goto __obf_state_639_13;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						((CultivateInquiryBigStoryInfo)(this)).InquiryStoryStatus = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						if (num2 != (uint)16)
						{
							goto IL_0331;
						}
						num = 2;
						continue;
					case 8:
						((CultivateInquiryBigStoryInfo)(this)).CompletePrepositionStory = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						((CultivateInquiryBigStoryInfo)(this)).EndTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 22;
						continue;
					case 3:
						((CultivateInquiryBigStoryInfo)(this)).TimeLimit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 == (uint)90) ? 15 : 21);
						continue;
					case 6:
						if (num2 != (uint)32)
						{
							goto IL_0331;
						}
						num = 3;
						continue;
					case 9:
						((CultivateInquiryBigStoryInfo)(this)).InquiryStoryId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						num = ((num2 > (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 16 : 4);
						continue;
					case 0:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 6 : 8);
						continue;
					case 17:
						((CultivateInquiryBigStoryInfo)(this)).StartTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 11:
						if (num2 == (uint)(2107430259 ^ 0x7D9CD543))
						{
							num = 18;
							continue;
						}
						goto IL_0331;
					case 12:
						num = ((num2 == (uint)8) ? 9 : 19);
						continue;
					case 14:
						((CultivateInquiryBigStoryInfo)(this)).RemainTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						num = ((num2 <= (uint)16) ? 12 : 0);
						continue;
					case 4:
						num = ((num2 != (uint)(40)) ? 11 : 17);
						continue;
					default:
						num = ((num2 > (uint)32) ? 13 : 10);
						continue;
					case 16:
						num = ((num2 == (uint)56) ? 14 : 5);
						continue;
					case 20:
						((RepeatedField<Cfg.Cultivation.InquiryRewardBase>)(rewardList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.InquiryRewardBase>)(_repeated_rewardList_codec));
						break;
					case 15:
						((RepeatedField<CultivateInquiryLittleStoryInfo>)(littleStoryList_)).AddEntriesFrom(ref input, (FieldCodec<CultivateInquiryLittleStoryInfo>)(_repeated_littleStoryList_codec));
						break;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 21:
						{
							if (num2 == (uint)98)
							{
								num = 20;
								continue;
							}
							goto IL_0331;
						}
						IL_0331:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
