namespace Vcm.Protocol
{
	public sealed class ZoneCultivateScriptPreviewMsg : IMessage<ZoneCultivateScriptPreviewMsg>, IMessage, IEquatable<ZoneCultivateScriptPreviewMsg>, IDeepCloneable<ZoneCultivateScriptPreviewMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateScriptPreviewMsg> _parser = new MessageParser<ZoneCultivateScriptPreviewMsg>(() => new ZoneCultivateScriptPreviewMsg());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIdFieldNumber = 1;

		private int scriptId_;

		public const int ScriptStatusFieldNumber = 2;

		private int scriptStatus_;

		public const int ScriptTypeFieldNumber = 3;

		private int scriptType_;

		public const int VisiableFieldNumber = 4;

		private int visiable_;

		public const int ShowOrderFieldNumber = 5;

		private int showOrder_;

		public const int CommissionStateFieldNumber = 6;

		private int commissionState_;

		public const int CommissionFinishTsFieldNumber = 7;

		private long commissionFinishTs_;

		public const int CommissionUnlockStateFieldNumber = 8;

		private int commissionUnlockState_;

		public const int UnlockTaskIdFieldNumber = 9;

		private int unlockTaskId_;

		public const int StartCountFieldNumber = 10;

		private int startCount_;

		public const int ScheduleListFieldNumber = 11;

		private static readonly FieldCodec<ZoneCultivateSchedulePreviewMsg> _repeated_scheduleList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<ZoneCultivateSchedulePreviewMsg>)(ZoneCultivateSchedulePreviewMsg.Parser));

		private readonly RepeatedField<ZoneCultivateSchedulePreviewMsg> scheduleList_;

		public const int MemoryCardBriefListFieldNumber = 13;

		private static readonly FieldCodec<ZoneMemoryCardBriefInfo> _repeated_memoryCardBriefList_codec = FieldCodec.ForMessage(((uint)106), (MessageParser<ZoneMemoryCardBriefInfo>)(ZoneMemoryCardBriefInfo.Parser));

		private readonly RepeatedField<ZoneMemoryCardBriefInfo> memoryCardBriefList_;

		public const int RewardListFieldNumber = 21;

		private ZoneCultivateScriptRewardPreviewMsg rewardList_;

		public const int PlotRewardListFieldNumber = 22;

		private ZoneCultivatePlotScriptRewardPreviewMsg plotRewardList_;

		public const int ScriptUnlockTaskListFieldNumber = 23;

		private static readonly FieldCodec<ZoneCultivateTaskData> _repeated_scriptUnlockTaskList_codec = FieldCodec.ForMessage(((uint)186), (MessageParser<ZoneCultivateTaskData>)(ZoneCultivateTaskData.Parser));

		private readonly RepeatedField<ZoneCultivateTaskData> scriptUnlockTaskList_;

		public const int InquiryInfoFieldNumber = 24;

		private ZoneCultivateInquiryInfo inquiryInfo_;

		public const int GloryMemoryBriefListFieldNumber = 25;

		private static readonly FieldCodec<ZoneGloryMemoryTeamBriefMsg> _repeated_gloryMemoryBriefList_codec = FieldCodec.ForMessage(((uint)202), (MessageParser<ZoneGloryMemoryTeamBriefMsg>)(ZoneGloryMemoryTeamBriefMsg.Parser));

		private readonly RepeatedField<ZoneGloryMemoryTeamBriefMsg> gloryMemoryBriefList_;

		public const int CycleStoryInitInfoFieldNumber = 26;

		private CCultivationCycleStoryInitInfo cycleStoryInitInfo_;

		public const int InitAssistCardListFieldNumber = 27;

		private static readonly FieldCodec<ZoneAssistCardCardInfo> _repeated_initAssistCardList_codec = FieldCodec.ForMessage(((uint)(218)), (MessageParser<ZoneAssistCardCardInfo>)(ZoneAssistCardCardInfo.Parser));

		private readonly RepeatedField<ZoneAssistCardCardInfo> initAssistCardList_;

		public const int PassMaxDifficultyFieldNumber = 28;

		private int passMaxDifficulty_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateScriptPreviewMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[126];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateScriptPreviewMsg.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptId
		{
			get
			{
				return scriptId_;
			}
			set
			{
				scriptId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScriptStatus
		{
			get
			{
				return scriptStatus_;
			}
			set
			{
				scriptStatus_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScriptType
		{
			get
			{
				return scriptType_;
			}
			set
			{
				scriptType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Visiable
		{
			get
			{
				return visiable_;
			}
			set
			{
				visiable_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ShowOrder
		{
			get
			{
				return showOrder_;
			}
			set
			{
				showOrder_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CommissionState
		{
			get
			{
				return commissionState_;
			}
			set
			{
				commissionState_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long CommissionFinishTs
		{
			get
			{
				return commissionFinishTs_;
			}
			set
			{
				commissionFinishTs_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CommissionUnlockState
		{
			get
			{
				return commissionUnlockState_;
			}
			set
			{
				commissionUnlockState_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int UnlockTaskId
		{
			get
			{
				return unlockTaskId_;
			}
			set
			{
				unlockTaskId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StartCount
		{
			get
			{
				return startCount_;
			}
			set
			{
				startCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateSchedulePreviewMsg> ScheduleList => scheduleList_;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneMemoryCardBriefInfo> MemoryCardBriefList => memoryCardBriefList_;

		[DebuggerNonUserCode]
		public ZoneCultivateScriptRewardPreviewMsg RewardList
		{
			get
			{
				return rewardList_;
			}
			set
			{
				rewardList_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePlotScriptRewardPreviewMsg PlotRewardList
		{
			get
			{
				return plotRewardList_;
			}
			set
			{
				plotRewardList_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateTaskData> ScriptUnlockTaskList => scriptUnlockTaskList_;

		[DebuggerNonUserCode]
		public ZoneCultivateInquiryInfo InquiryInfo
		{
			get
			{
				return inquiryInfo_;
			}
			set
			{
				inquiryInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneGloryMemoryTeamBriefMsg> GloryMemoryBriefList => gloryMemoryBriefList_;

		[DebuggerNonUserCode]
		public CCultivationCycleStoryInitInfo CycleStoryInitInfo
		{
			get
			{
				return cycleStoryInitInfo_;
			}
			set
			{
				cycleStoryInitInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneAssistCardCardInfo> InitAssistCardList => initAssistCardList_;

		[DebuggerNonUserCode]
		public int PassMaxDifficulty
		{
			get
			{
				return passMaxDifficulty_;
			}
			set
			{
				passMaxDifficulty_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScriptPreviewMsg()
		{
			scheduleList_ = new RepeatedField<ZoneCultivateSchedulePreviewMsg>();
			memoryCardBriefList_ = new RepeatedField<ZoneMemoryCardBriefInfo>();
			scriptUnlockTaskList_ = new RepeatedField<ZoneCultivateTaskData>();
			gloryMemoryBriefList_ = new RepeatedField<ZoneGloryMemoryTeamBriefMsg>();
			initAssistCardList_ = new RepeatedField<ZoneAssistCardCardInfo>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScriptPreviewMsg(ZoneCultivateScriptPreviewMsg other)
		{
			int num = 3;
			ZoneCultivateScriptPreviewMsg zoneCultivateScriptPreviewMsg4 = default;
			object obj3 = default;
			ZoneCultivateScriptPreviewMsg zoneCultivateScriptPreviewMsg6 = default;
			ZoneCultivateScriptPreviewMsg zoneCultivateScriptPreviewMsg12 = default;
			object obj8 = default;
			ZoneCultivateScriptPreviewMsg zoneCultivateScriptPreviewMsg3 = default;
			ZoneCultivateScriptPreviewMsg zoneCultivateScriptPreviewMsg11 = default;
			ZoneCultivateScriptPreviewMsg zoneCultivateScriptPreviewMsg8 = default;
			ZoneCultivateScriptPreviewMsg zoneCultivateScriptPreviewMsg9 = default;
			object obj6 = default;
			ZoneCultivateScriptPreviewMsg zoneCultivateScriptPreviewMsg = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateScriptPreviewMsg zoneCultivateScriptPreviewMsg10;
				object obj7;
				ZoneCultivateScriptPreviewMsg zoneCultivateScriptPreviewMsg5;
				object obj4;
				ZoneCultivateScriptPreviewMsg zoneCultivateScriptPreviewMsg7;
				object obj5;
				ZoneCultivateScriptPreviewMsg zoneCultivateScriptPreviewMsg2;
				object obj2;
				switch (num)
				{
				case 10:
					zoneCultivateScriptPreviewMsg4.inquiryInfo_ = (ZoneCultivateInquiryInfo)obj3;
					gloryMemoryBriefList_ = ((RepeatedField<ZoneGloryMemoryTeamBriefMsg>)(other.gloryMemoryBriefList_)).Clone();
					if (other.cycleStoryInitInfo_ == null)
					{
						zoneCultivateScriptPreviewMsg6 = this;
						num = 11;
					}
					else
					{
						zoneCultivateScriptPreviewMsg6 = this;
						num = 5;
					}
					continue;
				case 0:
					zoneCultivateScriptPreviewMsg12.plotRewardList_ = (ZoneCultivatePlotScriptRewardPreviewMsg)obj8;
					scriptUnlockTaskList_ = ((RepeatedField<ZoneCultivateTaskData>)(other.scriptUnlockTaskList_)).Clone();
					if (other.inquiryInfo_ == null)
					{
						zoneCultivateScriptPreviewMsg3 = this;
						num = 7;
					}
					else
					{
						zoneCultivateScriptPreviewMsg3 = this;
						num = 2;
					}
					continue;
				case 12:
					zoneCultivateScriptPreviewMsg10 = zoneCultivateScriptPreviewMsg11;
					obj7 = ((ZoneCultivateScriptRewardPreviewMsg)(other.rewardList_)).Clone();
					goto IL_01fd;
				case 5:
					zoneCultivateScriptPreviewMsg5 = zoneCultivateScriptPreviewMsg6;
					obj4 = ((CCultivationCycleStoryInitInfo)(other.cycleStoryInitInfo_)).Clone();
					goto IL_0276;
				case 8:
					zoneCultivateScriptPreviewMsg10 = zoneCultivateScriptPreviewMsg11;
					obj7 = null;
					goto IL_01fd;
				case 1:
					zoneCultivateScriptPreviewMsg7 = zoneCultivateScriptPreviewMsg8;
					obj5 = null;
					goto IL_0224;
				case 6:
					zoneCultivateScriptPreviewMsg9.rewardList_ = (ZoneCultivateScriptRewardPreviewMsg)obj6;
					if (other.plotRewardList_ == null)
					{
						zoneCultivateScriptPreviewMsg8 = this;
						num = 1;
					}
					else
					{
						zoneCultivateScriptPreviewMsg8 = this;
						num = 4;
					}
					continue;
				case 4:
					zoneCultivateScriptPreviewMsg7 = zoneCultivateScriptPreviewMsg8;
					obj5 = ((ZoneCultivatePlotScriptRewardPreviewMsg)(other.plotRewardList_)).Clone();
					goto IL_0224;
				case 11:
					zoneCultivateScriptPreviewMsg5 = zoneCultivateScriptPreviewMsg6;
					obj4 = null;
					goto IL_0276;
				case 2:
					zoneCultivateScriptPreviewMsg2 = zoneCultivateScriptPreviewMsg3;
					obj2 = ((ZoneCultivateInquiryInfo)(other.inquiryInfo_)).Clone();
					goto IL_024d;
				case 7:
					zoneCultivateScriptPreviewMsg2 = zoneCultivateScriptPreviewMsg3;
					obj2 = null;
					goto IL_024d;
				case 9:
					{
						zoneCultivateScriptPreviewMsg.cycleStoryInitInfo_ = (CCultivationCycleStoryInitInfo)obj;
						initAssistCardList_ = ((RepeatedField<ZoneAssistCardCardInfo>)(other.initAssistCardList_)).Clone();
						passMaxDifficulty_ = other.passMaxDifficulty_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_024d:
					obj3 = obj2;
					zoneCultivateScriptPreviewMsg4 = zoneCultivateScriptPreviewMsg2;
					num = 10;
					continue;
					IL_01fd:
					obj6 = obj7;
					zoneCultivateScriptPreviewMsg9 = zoneCultivateScriptPreviewMsg10;
					num = 6;
					continue;
					IL_0224:
					obj8 = obj5;
					zoneCultivateScriptPreviewMsg12 = zoneCultivateScriptPreviewMsg7;
					num = 0;
					continue;
					IL_0276:
					obj = obj4;
					zoneCultivateScriptPreviewMsg = zoneCultivateScriptPreviewMsg5;
					num = 9;
					continue;
				}
				this..ctor();
				scriptId_ = other.scriptId_;
				scriptStatus_ = other.scriptStatus_;
				scriptType_ = other.scriptType_;
				visiable_ = other.visiable_;
				showOrder_ = other.showOrder_;
				commissionState_ = other.commissionState_;
				commissionFinishTs_ = other.commissionFinishTs_;
				commissionUnlockState_ = other.commissionUnlockState_;
				unlockTaskId_ = other.unlockTaskId_;
				startCount_ = other.startCount_;
				scheduleList_ = ((RepeatedField<ZoneCultivateSchedulePreviewMsg>)(other.scheduleList_)).Clone();
				memoryCardBriefList_ = ((RepeatedField<ZoneMemoryCardBriefInfo>)(other.memoryCardBriefList_)).Clone();
				if (other.rewardList_ == null)
				{
					zoneCultivateScriptPreviewMsg11 = this;
					num = 8;
				}
				else
				{
					zoneCultivateScriptPreviewMsg11 = this;
					num = 12;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScriptPreviewMsg Clone()
		{
			return new ZoneCultivateScriptPreviewMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateScriptPreviewMsg)(this)).Equals((ZoneCultivateScriptPreviewMsg)(other as ZoneCultivateScriptPreviewMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateScriptPreviewMsg other)
		{
			int num = ((other == null) ? 20 : 41);
			while (true)
			{
				switch (num)
				{
				case 32:
					num = ((((ZoneCultivateScriptPreviewMsg)(this)).CommissionState == ((ZoneCultivateScriptPreviewMsg)(other)).CommissionState) ? 11 : 5);
					break;
				case 37:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 35:
					return (byte)(0) != 0;
				case 23:
					num = ((((ZoneCultivateScriptPreviewMsg)(this)).StartCount == ((ZoneCultivateScriptPreviewMsg)(other)).StartCount) ? 2 : 16);
					break;
				case 42:
					num = ((((ZoneCultivateScriptPreviewMsg)(this)).UnlockTaskId == ((ZoneCultivateScriptPreviewMsg)(other)).UnlockTaskId) ? 23 : 29);
					break;
				case 7:
					return (byte)(0) != 0;
				case 27:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					return (byte)(0) != 0;
				case 29:
					return (byte)(0) != 0;
				case 22:
					num = (((RepeatedField<ZoneCultivateTaskData>)(scriptUnlockTaskList_)).Equals((RepeatedField<ZoneCultivateTaskData>)(other.scriptUnlockTaskList_)) ? 30 : 35);
					break;
				case 39:
					num = ((!((RepeatedField<ZoneMemoryCardBriefInfo>)(memoryCardBriefList_)).Equals((RepeatedField<ZoneMemoryCardBriefInfo>)(other.memoryCardBriefList_))) ? 34 : 18);
					break;
				case 36:
					num = ((!((RepeatedField<ZoneGloryMemoryTeamBriefMsg>)(gloryMemoryBriefList_)).Equals((RepeatedField<ZoneGloryMemoryTeamBriefMsg>)(other.gloryMemoryBriefList_))) ? 33 : 9);
					break;
				case 18:
					num = ((!object.Equals(((ZoneCultivateScriptPreviewMsg)(this)).RewardList, ((ZoneCultivateScriptPreviewMsg)(other)).RewardList)) ? 40 : 1);
					break;
				case 11:
					num = ((((ZoneCultivateScriptPreviewMsg)(this)).CommissionFinishTs != ((ZoneCultivateScriptPreviewMsg)(other)).CommissionFinishTs) ? 7 : 14);
					break;
				case 15:
					num = ((((ZoneCultivateScriptPreviewMsg)(this)).PassMaxDifficulty == ((ZoneCultivateScriptPreviewMsg)(other)).PassMaxDifficulty) ? 8 : 10);
					break;
				case 0:
					return (byte)(0) != 0;
				case 30:
					num = ((!object.Equals(((ZoneCultivateScriptPreviewMsg)(this)).InquiryInfo, ((ZoneCultivateScriptPreviewMsg)(other)).InquiryInfo)) ? 38 : 36);
					break;
				case 4:
					num = ((((ZoneCultivateScriptPreviewMsg)(this)).Visiable != ((ZoneCultivateScriptPreviewMsg)(other)).Visiable) ? 12 : 24);
					break;
				case 38:
					return (byte)(0) != 0;
				case 34:
					return (byte)(0) != 0;
				case 19:
					return (byte)(1) != 0;
				case 43:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 25:
					return (byte)(0) != 0;
				case 16:
					return (byte)(0) != 0;
				case 40:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				case 2:
					num = (((RepeatedField<ZoneCultivateSchedulePreviewMsg>)(scheduleList_)).Equals((RepeatedField<ZoneCultivateSchedulePreviewMsg>)(other.scheduleList_)) ? 39 : 21);
					break;
				case 28:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					num = ((((ZoneCultivateScriptPreviewMsg)(this)).ScriptStatus != ((ZoneCultivateScriptPreviewMsg)(other)).ScriptStatus) ? 0 : 31);
					break;
				case 33:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 24:
					num = ((((ZoneCultivateScriptPreviewMsg)(this)).ShowOrder != ((ZoneCultivateScriptPreviewMsg)(other)).ShowOrder) ? 43 : 32);
					break;
				case 13:
					return (byte)(0) != 0;
				case 9:
					num = (object.Equals(((ZoneCultivateScriptPreviewMsg)(this)).CycleStoryInitInfo, ((ZoneCultivateScriptPreviewMsg)(other)).CycleStoryInitInfo) ? 26 : 3);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!object.Equals(((ZoneCultivateScriptPreviewMsg)(this)).PlotRewardList, ((ZoneCultivateScriptPreviewMsg)(other)).PlotRewardList)) ? 28 : 22);
					break;
				case 5:
					return (byte)(0) != 0;
				case 14:
					num = ((((ZoneCultivateScriptPreviewMsg)(this)).CommissionUnlockState == ((ZoneCultivateScriptPreviewMsg)(other)).CommissionUnlockState) ? 42 : 13);
					break;
				case 31:
					num = ((((ZoneCultivateScriptPreviewMsg)(this)).ScriptType == ((ZoneCultivateScriptPreviewMsg)(other)).ScriptType) ? 4 : 27);
					break;
				case 41:
					num = ((other == this) ? 19 : 6);
					break;
				case 6:
					num = ((((ZoneCultivateScriptPreviewMsg)(this)).ScriptId == ((ZoneCultivateScriptPreviewMsg)(other)).ScriptId) ? 17 : 37);
					break;
				case 26:
					num = (((RepeatedField<ZoneAssistCardCardInfo>)(initAssistCardList_)).Equals((RepeatedField<ZoneAssistCardCardInfo>)(other.initAssistCardList_)) ? 15 : 25);
					break;
				case 21:
					return (byte)(0) != 0;
				case 8:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 14;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1;
					if (((ZoneCultivateScriptPreviewMsg)(this)).ScriptId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_025d;
				case 17:
					if (((ZoneCultivateScriptPreviewMsg)(this)).ShowOrder != 0)
					{
						num = 22;
						continue;
					}
					goto IL_03aa;
				case 12:
					num2 ^= ((ZoneCultivateScriptPreviewMsg)(this)).CycleStoryInitInfo.GetHashCode();
					goto IL_02b2;
				case 25:
					if (((ZoneCultivateScriptPreviewMsg)(this)).CommissionUnlockState != 0)
					{
						num = 8;
						continue;
					}
					goto IL_016f;
				case 15:
					if (((ZoneCultivateScriptPreviewMsg)(this)).ScriptType != 0)
					{
						num = 31;
						continue;
					}
					goto IL_0146;
				case 24:
					if (((ZoneCultivateScriptPreviewMsg)(this)).CommissionState != 0)
					{
						num = 16;
						continue;
					}
					goto IL_02c8;
				case 30:
					num2 ^= scriptUnlockTaskList_.GetHashCode();
					if (inquiryInfo_ != null)
					{
						num = 10;
						continue;
					}
					goto IL_022f;
				case 18:
					num2 ^= ((ZoneCultivateScriptPreviewMsg)(this)).PlotRewardList.GetHashCode();
					goto IL_04d7;
				case 2:
					num2 ^= ((ZoneCultivateScriptPreviewMsg)(this)).Visiable.GetHashCode();
					goto IL_013b;
				case 28:
					num2 ^= ((ZoneCultivateScriptPreviewMsg)(this)).CommissionFinishTs.GetHashCode();
					goto IL_04e2;
				case 9:
					if (((ZoneCultivateScriptPreviewMsg)(this)).UnlockTaskId != 0)
					{
						num = 21;
						continue;
					}
					goto IL_046b;
				case 21:
					num2 ^= ((ZoneCultivateScriptPreviewMsg)(this)).UnlockTaskId.GetHashCode();
					goto IL_046b;
				case 3:
					num2 ^= ((ZoneCultivateScriptPreviewMsg)(this)).ScriptId.GetHashCode();
					goto IL_025d;
				case 22:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateScriptPreviewMsg)(this)).ShowOrder.GetHashCode()));
					goto IL_03aa;
				case 26:
					num2 = ExprUtility.Xor((num2), (initAssistCardList_.GetHashCode()));
					if (((ZoneCultivateScriptPreviewMsg)(this)).PassMaxDifficulty != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0321;
				case 13:
					if (((ZoneCultivateScriptPreviewMsg)(this)).ScriptStatus != 0)
					{
						num = 27;
						continue;
					}
					goto IL_02bd;
				case 31:
					num2 ^= ((ZoneCultivateScriptPreviewMsg)(this)).ScriptType.GetHashCode();
					goto IL_0146;
				case 10:
					num2 ^= ((ZoneCultivateScriptPreviewMsg)(this)).InquiryInfo.GetHashCode();
					goto IL_022f;
				case 6:
					if (((ZoneCultivateScriptPreviewMsg)(this)).CommissionFinishTs != 0L)
					{
						num = 28;
						continue;
					}
					goto IL_04e2;
				case 27:
					num2 ^= ((ZoneCultivateScriptPreviewMsg)(this)).ScriptStatus.GetHashCode();
					goto IL_02bd;
				case 16:
					num2 ^= ((ZoneCultivateScriptPreviewMsg)(this)).CommissionState.GetHashCode();
					goto IL_02c8;
				case 29:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateScriptPreviewMsg)(this)).PassMaxDifficulty.GetHashCode()));
					goto IL_0321;
				case 19:
					if (((ZoneCultivateScriptPreviewMsg)(this)).Visiable != 0)
					{
						num = 2;
						continue;
					}
					goto IL_013b;
				case 11:
					num2 ^= ((ZoneCultivateScriptPreviewMsg)(this)).RewardList.GetHashCode();
					goto IL_0359;
				case 7:
					if (plotRewardList_ != null)
					{
						num = 18;
						continue;
					}
					goto IL_04d7;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 20:
					num2 ^= scheduleList_.GetHashCode();
					num2 ^= memoryCardBriefList_.GetHashCode();
					if (rewardList_ != null)
					{
						num = 11;
						continue;
					}
					goto IL_0359;
				case 8:
					num2 ^= ((ZoneCultivateScriptPreviewMsg)(this)).CommissionUnlockState.GetHashCode();
					goto IL_016f;
				case 1:
					if (((ZoneCultivateScriptPreviewMsg)(this)).StartCount != 0)
					{
						num = 5;
						continue;
					}
					goto IL_03ee;
				case 5:
					num2 ^= ((ZoneCultivateScriptPreviewMsg)(this)).StartCount.GetHashCode();
					goto IL_03ee;
				case 23:
					{
						num2 ^= gloryMemoryBriefList_.GetHashCode();
						if (cycleStoryInitInfo_ != null)
						{
							num = 12;
							continue;
						}
						goto IL_02b2;
					}
					IL_025d:
					num = 13;
					continue;
					IL_02c8:
					num = 6;
					continue;
					IL_03ee:
					num = 20;
					continue;
					IL_03aa:
					num = 24;
					continue;
					IL_0359:
					num = 7;
					continue;
					IL_0146:
					num = 19;
					continue;
					IL_016f:
					num = 9;
					continue;
					IL_02bd:
					num = 15;
					continue;
					IL_0321:
					num = 29;
					continue;
					IL_02b2:
					num = 26;
					continue;
					IL_046b:
					num = 1;
					continue;
					IL_04e2:
					num = 25;
					continue;
					IL_013b:
					num = 17;
					continue;
					IL_04d7:
					num = 30;
					continue;
					IL_022f:
					num = 23;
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
						goto __obf_state_791_default;
			__obf_state_791_17:
				if (_unknownFields != null)
				{
					goto __obf_state_791_13;
				}
				return;
			__obf_state_791_27:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(210))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateScriptPreviewMsg)(this)).CycleStoryInitInfo));
				goto IL_0487;
			__obf_state_791_default:
				if (((ZoneCultivateScriptPreviewMsg)(this)).ScriptId != 0)
				{
					goto __obf_state_791_18;
				}
				goto IL_043e;
			__obf_state_791_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScriptPreviewMsg)(this)).ShowOrder));
				goto IL_05b0;
			__obf_state_791_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScriptPreviewMsg)(this)).ScriptType));
				goto IL_0157;
			__obf_state_791_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScriptPreviewMsg)(this)).CommissionState));
				goto IL_0371;
			__obf_state_791_15:
				if (((ZoneCultivateScriptPreviewMsg)(this)).ScriptType != 0)
				{
					goto __obf_state_791_0;
				}
				goto IL_0157;
			__obf_state_791_20:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScriptPreviewMsg)(this)).StartCount));
				goto IL_0649;
			__obf_state_791_22:
				if (((ZoneCultivateScriptPreviewMsg)(this)).CommissionState != 0)
				{
					goto __obf_state_791_7;
				}
				goto IL_0371;
			__obf_state_791_9:
				if (((ZoneCultivateScriptPreviewMsg)(this)).Visiable != 0)
				{
					goto __obf_state_791_28;
				}
				goto IL_031b;
			__obf_state_791_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScriptPreviewMsg)(this)).ScriptId));
				goto IL_043e;
			__obf_state_791_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScriptPreviewMsg)(this)).UnlockTaskId));
				goto IL_021f;
			__obf_state_791_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(224))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScriptPreviewMsg)(this)).PassMaxDifficulty));
				goto IL_04ce;
			__obf_state_791_5:
				if (((ZoneCultivateScriptPreviewMsg)(this)).CommissionUnlockState != 0)
				{
					goto __obf_state_791_21;
				}
				goto IL_009e;
			__obf_state_791_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ZoneCultivateScriptPreviewMsg)(this)).CommissionFinishTs));
				goto IL_022a;
			__obf_state_791_31:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)170)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateScriptPreviewMsg)(this)).RewardList));
				goto IL_0240;
			__obf_state_791_10:
				if (((ZoneCultivateScriptPreviewMsg)(this)).ShowOrder != 0)
				{
					goto __obf_state_791_6;
				}
				goto IL_05b0;
			__obf_state_791_14:
				if (((ZoneCultivateScriptPreviewMsg)(this)).UnlockTaskId != 0)
				{
					goto __obf_state_791_3;
				}
				goto IL_021f;
			__obf_state_791_28:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScriptPreviewMsg)(this)).Visiable));
				goto IL_031b;
			__obf_state_791_2:
				((RepeatedField<ZoneAssistCardCardInfo>)(initAssistCardList_)).WriteTo(ref output, (FieldCodec<ZoneAssistCardCardInfo>)(_repeated_initAssistCardList_codec));
				if (((ZoneCultivateScriptPreviewMsg)(this)).PassMaxDifficulty != 0)
				{
					goto __obf_state_791_19;
				}
				goto IL_04ce;
			__obf_state_791_13:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_791_16:
				((RepeatedField<ZoneCultivateTaskData>)(scriptUnlockTaskList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateTaskData>)(_repeated_scriptUnlockTaskList_codec));
				if (inquiryInfo_ != null)
				{
					goto __obf_state_791_8;
				}
				goto IL_0310;
			__obf_state_791_29:
				if (plotRewardList_ != null)
				{
					goto __obf_state_791_26;
				}
				goto IL_05a5;
			__obf_state_791_4:
				if (((ZoneCultivateScriptPreviewMsg)(this)).ScriptStatus != 0)
				{
					goto __obf_state_791_24;
				}
				goto IL_0235;
			__obf_state_791_25:
				if (((ZoneCultivateScriptPreviewMsg)(this)).CommissionFinishTs != 0L)
				{
					goto __obf_state_791_23;
				}
				goto IL_022a;
			__obf_state_791_30:
				((RepeatedField<ZoneCultivateSchedulePreviewMsg>)(scheduleList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateSchedulePreviewMsg>)(_repeated_scheduleList_codec));
				((RepeatedField<ZoneMemoryCardBriefInfo>)(memoryCardBriefList_)).WriteTo(ref output, (FieldCodec<ZoneMemoryCardBriefInfo>)(_repeated_memoryCardBriefList_codec));
				if (rewardList_ != null)
				{
					goto __obf_state_791_31;
				}
				goto IL_0240;
			__obf_state_791_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1014709461), (-1014709267)))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateScriptPreviewMsg)(this)).InquiryInfo));
				goto IL_0310;
			__obf_state_791_24:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScriptPreviewMsg)(this)).ScriptStatus));
				goto IL_0235;
			__obf_state_791_12:
				if (((ZoneCultivateScriptPreviewMsg)(this)).StartCount != 0)
				{
					goto __obf_state_791_20;
				}
				goto IL_0649;
			__obf_state_791_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScriptPreviewMsg)(this)).CommissionUnlockState));
				goto IL_009e;
			__obf_state_791_11:
				((RepeatedField<ZoneGloryMemoryTeamBriefMsg>)(gloryMemoryBriefList_)).WriteTo(ref output, (FieldCodec<ZoneGloryMemoryTeamBriefMsg>)(_repeated_gloryMemoryBriefList_codec));
				if (cycleStoryInitInfo_ != null)
				{
					goto __obf_state_791_27;
				}
				goto IL_0487;
			__obf_state_791_26:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(178))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateScriptPreviewMsg)(this)).PlotRewardList));
					goto IL_05a5;
				}
			IL_0649:
				goto __obf_state_791_30;
			IL_0487:
				goto __obf_state_791_2;
			IL_0371:
				goto __obf_state_791_25;
			IL_0235:
				goto __obf_state_791_15;
			IL_05a5:
				goto __obf_state_791_16;
			IL_0157:
				goto __obf_state_791_9;
			IL_0310:
				goto __obf_state_791_11;
			IL_05b0:
				goto __obf_state_791_22;
			IL_0240:
				goto __obf_state_791_29;
			IL_022a:
				goto __obf_state_791_5;
			IL_009e:
				goto __obf_state_791_14;
			IL_04ce:
				goto __obf_state_791_17;
			IL_021f:
				goto __obf_state_791_12;
			IL_043e:
				goto __obf_state_791_4;
			IL_031b:
				goto __obf_state_791_10;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 15;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt64Size((((ZoneCultivateScriptPreviewMsg)(this)).CommissionFinishTs));
					goto IL_05a6;
				case 8:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateScriptPreviewMsg)(this)).ShowOrder))));
					goto IL_05b1;
				case 10:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateScriptPreviewMsg)(this)).RewardList));
					goto IL_03ac;
				case 30:
					if (((ZoneCultivateScriptPreviewMsg)(this)).Visiable != 0)
					{
						num = 21;
						continue;
					}
					goto IL_0261;
				case 28:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateScriptPreviewMsg)(this)).ScriptType))));
					goto IL_0312;
				case 14:
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneGloryMemoryTeamBriefMsg>)(gloryMemoryBriefList_)).CalculateSize((FieldCodec<ZoneGloryMemoryTeamBriefMsg>)(_repeated_gloryMemoryBriefList_codec))));
					if (cycleStoryInitInfo_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_0429;
				case 29:
					if (((ZoneCultivateScriptPreviewMsg)(this)).ScriptStatus != 0)
					{
						num = 5;
						continue;
					}
					goto IL_062d;
				case 20:
					if (((ZoneCultivateScriptPreviewMsg)(this)).UnlockTaskId != 0)
					{
						num = 23;
						continue;
					}
					goto IL_012c;
				case 4:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateScriptPreviewMsg)(this)).InquiryInfo))));
					goto IL_027c;
				case 16:
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateScriptPreviewMsg)(this)).PlotRewardList))))));
					goto IL_0142;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateScriptPreviewMsg)(this)).ScriptStatus));
					goto IL_062d;
				case 26:
					if (((ZoneCultivateScriptPreviewMsg)(this)).ScriptType != 0)
					{
						num = 28;
						continue;
					}
					goto IL_0312;
				case 12:
					if (plotRewardList_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0142;
				case 11:
					if (((ZoneCultivateScriptPreviewMsg)(this)).StartCount != 0)
					{
						num = 13;
						continue;
					}
					goto IL_03f3;
				case 22:
					if (((ZoneCultivateScriptPreviewMsg)(this)).CommissionUnlockState != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0256;
				case 17:
					num2 += ((RepeatedField<ZoneCultivateSchedulePreviewMsg>)(scheduleList_)).CalculateSize((FieldCodec<ZoneCultivateSchedulePreviewMsg>)(_repeated_scheduleList_codec));
					num2 += ((RepeatedField<ZoneMemoryCardBriefInfo>)(memoryCardBriefList_)).CalculateSize((FieldCodec<ZoneMemoryCardBriefInfo>)(_repeated_memoryCardBriefList_codec));
					if (rewardList_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_03ac;
				case 19:
					if (((ZoneCultivateScriptPreviewMsg)(this)).CommissionState != 0)
					{
						num = 27;
						continue;
					}
					goto IL_03fe;
				case 31:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateScriptPreviewMsg)(this)).ScriptId));
					goto IL_041e;
				case 24:
					if (((ZoneCultivateScriptPreviewMsg)(this)).CommissionFinishTs != 0L)
					{
						num = 3;
						continue;
					}
					goto IL_05a6;
				case 7:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateScriptPreviewMsg)(this)).CommissionUnlockState))));
					goto IL_0256;
				case 21:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateScriptPreviewMsg)(this)).Visiable));
					goto IL_0261;
				case 6:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateScriptPreviewMsg)(this)).CycleStoryInitInfo))));
					goto IL_0429;
				default:
					num2 = 0;
					if (((ZoneCultivateScriptPreviewMsg)(this)).ScriptId != 0)
					{
						num = 31;
						continue;
					}
					goto IL_041e;
				case 9:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((ZoneCultivateScriptPreviewMsg)(this)).PassMaxDifficulty));
					goto IL_05f0;
				case 25:
					num2 += ((RepeatedField<ZoneCultivateTaskData>)(scriptUnlockTaskList_)).CalculateSize((FieldCodec<ZoneCultivateTaskData>)(_repeated_scriptUnlockTaskList_codec));
					if (inquiryInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_027c;
				case 18:
					if (((ZoneCultivateScriptPreviewMsg)(this)).ShowOrder != 0)
					{
						num = 8;
						continue;
					}
					goto IL_05b1;
				case 23:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateScriptPreviewMsg)(this)).UnlockTaskId));
					goto IL_012c;
				case 13:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateScriptPreviewMsg)(this)).StartCount));
					goto IL_03f3;
				case 27:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateScriptPreviewMsg)(this)).CommissionState))));
					goto IL_03fe;
				case 0:
					{
						num2 += ((RepeatedField<ZoneAssistCardCardInfo>)(initAssistCardList_)).CalculateSize((FieldCodec<ZoneAssistCardCardInfo>)(_repeated_initAssistCardList_codec));
						if (((ZoneCultivateScriptPreviewMsg)(this)).PassMaxDifficulty != 0)
						{
							num = 9;
							continue;
						}
						goto IL_05f0;
					}
					IL_062d:
					num = 26;
					continue;
					IL_05f0:
					num = 16;
					continue;
					IL_0429:
					num = 0;
					continue;
					IL_041e:
					num = 29;
					continue;
					IL_0312:
					num = 30;
					continue;
					IL_03fe:
					num = 24;
					continue;
					IL_05a6:
					num = 22;
					continue;
					IL_0256:
					num = 20;
					continue;
					IL_0261:
					num = 18;
					continue;
					IL_03f3:
					num = 17;
					continue;
					IL_03ac:
					num = 12;
					continue;
					IL_0142:
					num = 25;
					continue;
					IL_027c:
					num = 14;
					continue;
					IL_012c:
					num = 11;
					continue;
					IL_05b1:
					num = 19;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateScriptPreviewMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_792_default;
			__obf_state_792_20:
				((ZoneCultivateScriptPreviewMsg)(this)).PlotRewardList = (ZoneCultivatePlotScriptRewardPreviewMsg)(new ZoneCultivatePlotScriptRewardPreviewMsg());
				goto IL_034c;
			__obf_state_792_21:
				if (cycleStoryInitInfo_ == null)
				{
					goto __obf_state_792_14;
				}
				goto IL_00c4;
			__obf_state_792_16:
				if (((ZoneCultivateScriptPreviewMsg)(other)).CommissionFinishTs != 0L)
				{
					goto __obf_state_792_35;
				}
				goto IL_053d;
			__obf_state_792_default:
				if (((ZoneCultivateScriptPreviewMsg)(other)).ScriptId != 0)
				{
					goto __obf_state_792_15;
				}
				goto IL_03e0;
			__obf_state_792_23:
				((ZoneCultivateScriptPreviewMsg)(this)).CommissionState = (((ZoneCultivateScriptPreviewMsg)(other)).CommissionState);
				goto IL_04ae;
			__obf_state_792_22:
				((ZoneCultivateScriptPreviewMsg)(this)).ScriptType = (((ZoneCultivateScriptPreviewMsg)(other)).ScriptType);
				goto IL_038f;
			__obf_state_792_18:
				((RepeatedField<ZoneCultivateTaskData>)(scriptUnlockTaskList_)).Add((IEnumerable<ZoneCultivateTaskData>)(other.scriptUnlockTaskList_));
				if (other.inquiryInfo_ != null)
				{
					goto __obf_state_792_37;
				}
				goto IL_01a5;
			__obf_state_792_29:
				((CCultivationCycleStoryInitInfo)(((ZoneCultivateScriptPreviewMsg)(this)).CycleStoryInitInfo)).MergeFrom((CCultivationCycleStoryInitInfo)(((ZoneCultivateScriptPreviewMsg)(other)).CycleStoryInitInfo));
				goto IL_0261;
			__obf_state_792_32:
				((ZoneCultivateScriptPreviewMsg)(this)).CommissionUnlockState = (((ZoneCultivateScriptPreviewMsg)(other)).CommissionUnlockState);
				goto IL_04dc;
			__obf_state_792_30:
				if (((ZoneCultivateScriptPreviewMsg)(other)).CommissionUnlockState != 0)
				{
					goto __obf_state_792_32;
				}
				goto IL_04dc;
			__obf_state_792_0:
				((ZoneCultivateScriptPreviewMsg)(this)).ShowOrder = (((ZoneCultivateScriptPreviewMsg)(other)).ShowOrder);
				goto IL_0357;
			__obf_state_792_4:
				((ZoneCultivateScriptPreviewMsg)(this)).RewardList = (ZoneCultivateScriptRewardPreviewMsg)(new ZoneCultivateScriptRewardPreviewMsg());
				goto IL_02c2;
			__obf_state_792_2:
				if (((ZoneCultivateScriptPreviewMsg)(other)).StartCount != 0)
				{
					goto __obf_state_792_26;
				}
				goto IL_02f3;
			__obf_state_792_13:
				((RepeatedField<ZoneCultivateSchedulePreviewMsg>)(scheduleList_)).Add((IEnumerable<ZoneCultivateSchedulePreviewMsg>)(other.scheduleList_));
				((RepeatedField<ZoneMemoryCardBriefInfo>)(memoryCardBriefList_)).Add((IEnumerable<ZoneMemoryCardBriefInfo>)(other.memoryCardBriefList_));
				if (other.rewardList_ != null)
				{
					goto __obf_state_792_19;
				}
				goto IL_040b;
			__obf_state_792_34:
				((RepeatedField<ZoneGloryMemoryTeamBriefMsg>)(gloryMemoryBriefList_)).Add((IEnumerable<ZoneGloryMemoryTeamBriefMsg>)(other.gloryMemoryBriefList_));
				if (other.cycleStoryInitInfo_ != null)
				{
					goto __obf_state_792_21;
				}
				goto IL_0261;
			__obf_state_792_36:
				((ZoneCultivateScriptPreviewMsg)(this)).InquiryInfo = (ZoneCultivateInquiryInfo)(new ZoneCultivateInquiryInfo());
				goto IL_02ac;
			__obf_state_792_10:
				((ZoneCultivateScriptPreviewMsg)(this)).Visiable = (((ZoneCultivateScriptPreviewMsg)(other)).Visiable);
				goto IL_03eb;
			__obf_state_792_6:
				((ZoneCultivateScriptPreviewMsg)(this)).PassMaxDifficulty = (((ZoneCultivateScriptPreviewMsg)(other)).PassMaxDifficulty);
				goto IL_05ef;
			__obf_state_792_11:
				if (((ZoneCultivateScriptPreviewMsg)(other)).ScriptType != 0)
				{
					goto __obf_state_792_22;
				}
				goto IL_038f;
			__obf_state_792_31:
				((ZoneCultivateScriptRewardPreviewMsg)(((ZoneCultivateScriptPreviewMsg)(this)).RewardList)).MergeFrom((ZoneCultivateScriptRewardPreviewMsg)(((ZoneCultivateScriptPreviewMsg)(other)).RewardList));
				goto IL_040b;
			__obf_state_792_14:
				((ZoneCultivateScriptPreviewMsg)(this)).CycleStoryInitInfo = (CCultivationCycleStoryInitInfo)(new CCultivationCycleStoryInitInfo());
				goto IL_00c4;
			__obf_state_792_3:
				if (plotRewardList_ == null)
				{
					goto __obf_state_792_20;
				}
				goto IL_034c;
			__obf_state_792_5:
				if (((ZoneCultivateScriptPreviewMsg)(other)).ShowOrder != 0)
				{
					goto __obf_state_792_0;
				}
				goto IL_0357;
			__obf_state_792_9:
				if (((ZoneCultivateScriptPreviewMsg)(other)).Visiable != 0)
				{
					goto __obf_state_792_10;
				}
				goto IL_03eb;
			__obf_state_792_8:
				if (other.plotRewardList_ != null)
				{
					goto __obf_state_792_3;
				}
				goto IL_0473;
			__obf_state_792_26:
				((ZoneCultivateScriptPreviewMsg)(this)).StartCount = (((ZoneCultivateScriptPreviewMsg)(other)).StartCount);
				goto IL_02f3;
			__obf_state_792_15:
				((ZoneCultivateScriptPreviewMsg)(this)).ScriptId = (((ZoneCultivateScriptPreviewMsg)(other)).ScriptId);
				goto IL_03e0;
			__obf_state_792_35:
				((ZoneCultivateScriptPreviewMsg)(this)).CommissionFinishTs = (((ZoneCultivateScriptPreviewMsg)(other)).CommissionFinishTs);
				goto IL_053d;
			__obf_state_792_28:
				if (((ZoneCultivateScriptPreviewMsg)(other)).ScriptStatus != 0)
				{
					goto __obf_state_792_12;
				}
				goto IL_0548;
			__obf_state_792_12:
				((ZoneCultivateScriptPreviewMsg)(this)).ScriptStatus = (((ZoneCultivateScriptPreviewMsg)(other)).ScriptStatus);
				goto IL_0548;
			__obf_state_792_33:
				((ZoneCultivateScriptPreviewMsg)(this)).UnlockTaskId = (((ZoneCultivateScriptPreviewMsg)(other)).UnlockTaskId);
				goto IL_044d;
			__obf_state_792_24:
				((ZoneCultivatePlotScriptRewardPreviewMsg)(((ZoneCultivateScriptPreviewMsg)(this)).PlotRewardList)).MergeFrom((ZoneCultivatePlotScriptRewardPreviewMsg)(((ZoneCultivateScriptPreviewMsg)(other)).PlotRewardList));
				goto IL_0473;
			__obf_state_792_7:
				((ZoneCultivateInquiryInfo)(((ZoneCultivateScriptPreviewMsg)(this)).InquiryInfo)).MergeFrom((ZoneCultivateInquiryInfo)(((ZoneCultivateScriptPreviewMsg)(other)).InquiryInfo));
				goto IL_01a5;
			__obf_state_792_19:
				if (rewardList_ == null)
				{
					goto __obf_state_792_4;
				}
				goto IL_02c2;
			__obf_state_792_27:
				if (((ZoneCultivateScriptPreviewMsg)(other)).UnlockTaskId != 0)
				{
					goto __obf_state_792_33;
				}
				goto IL_044d;
			__obf_state_792_17:
				((RepeatedField<ZoneAssistCardCardInfo>)(initAssistCardList_)).Add((IEnumerable<ZoneAssistCardCardInfo>)(other.initAssistCardList_));
				if (((ZoneCultivateScriptPreviewMsg)(other)).PassMaxDifficulty != 0)
				{
					goto __obf_state_792_6;
				}
				goto IL_05ef;
			__obf_state_792_37:
				if (inquiryInfo_ == null)
				{
					goto __obf_state_792_36;
				}
				goto IL_02ac;
			__obf_state_792_1:
				if (((ZoneCultivateScriptPreviewMsg)(other)).CommissionState != 0)
				{
					goto __obf_state_792_23;
				}
				goto IL_04ae;
			__obf_state_792_25:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0261:
				goto __obf_state_792_17;
			IL_034c:
				goto __obf_state_792_24;
			IL_01a5:
				goto __obf_state_792_34;
			IL_044d:
				goto __obf_state_792_2;
			IL_038f:
				goto __obf_state_792_9;
			IL_0548:
				goto __obf_state_792_11;
			IL_0473:
				goto __obf_state_792_18;
			IL_04ae:
				goto __obf_state_792_16;
			IL_00c4:
				goto __obf_state_792_29;
			IL_03e0:
				goto __obf_state_792_28;
			IL_05ef:
				goto __obf_state_792_25;
			IL_03eb:
				goto __obf_state_792_5;
			IL_02ac:
				goto __obf_state_792_7;
			IL_040b:
				goto __obf_state_792_8;
			IL_053d:
				goto __obf_state_792_30;
			IL_02f3:
				goto __obf_state_792_13;
			IL_02c2:
				goto __obf_state_792_31;
			IL_0357:
				goto __obf_state_792_1;
			IL_04dc:
				goto __obf_state_792_27;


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
				int num = 28;
				while (true)
				{
					switch (num)
					{
					case 2:
						if (plotRewardList_ == null)
						{
							num = 45;
							continue;
						}
						goto IL_060e;
					case 41:
						((ZoneCultivateScriptPreviewMsg)(this)).UnlockTaskId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if (num2 != (uint)56)
						{
							goto IL_0194;
						}
						num = 35;
						continue;
					case 13:
						((ZoneCultivateScriptPreviewMsg)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 55:
						((ZoneCultivateScriptPreviewMsg)(this)).ScriptType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 37:
						if (num2 == (uint)80)
						{
							num = 12;
							continue;
						}
						goto IL_0194;
					case 18:
						if (rewardList_ == null)
						{
							num = 52;
							continue;
						}
						goto IL_04a7;
					case 3:
						((ZoneCultivateScriptPreviewMsg)(this)).PassMaxDifficulty = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						((ZoneCultivateScriptPreviewMsg)(this)).StartCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 50:
						num = ((num2 <= (uint)202) ? 23 : 7);
						continue;
					case 52:
						((ZoneCultivateScriptPreviewMsg)(this)).RewardList = (ZoneCultivateScriptRewardPreviewMsg)(new ZoneCultivateScriptRewardPreviewMsg());
						goto IL_04a7;
					case 45:
						((ZoneCultivateScriptPreviewMsg)(this)).PlotRewardList = (ZoneCultivatePlotScriptRewardPreviewMsg)(new ZoneCultivatePlotScriptRewardPreviewMsg());
						goto IL_060e;
					case 10:
						num = ((num2 != (uint)8) ? 14 : 13);
						continue;
					case 49:
						if (num2 != (uint)186)
						{
							goto IL_0194;
						}
						num = 16;
						continue;
					case 33:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateScriptPreviewMsg)(this)).PlotRewardList));
						break;
					case 4:
						if (num2 != (uint)ExprUtility.Add((878968331), (-878968291)))
						{
							goto IL_0194;
						}
						num = 25;
						continue;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateScriptPreviewMsg)(this)).InquiryInfo));
						break;
					case 14:
						if (num2 == (uint)16)
						{
							num = 22;
							continue;
						}
						goto IL_0194;
					case 29:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateScriptPreviewMsg)(this)).RewardList));
						break;
					case 15:
						((ZoneCultivateScriptPreviewMsg)(this)).Visiable = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 23:
						num = ((num2 != (uint)(194)) ? 11 : 40);
						continue;
					case 28:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 24;
						continue;
					case 6:
						((ZoneCultivateScriptPreviewMsg)(this)).CommissionState = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 44:
						num = ((num2 != (uint)32) ? 4 : 15);
						continue;
					case 54:
						num = ((num2 == (uint)(218)) ? 46 : 27);
						continue;
					case 56:
						((ZoneCultivateScriptPreviewMsg)(this)).CommissionUnlockState = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 51:
						num = ((num2 == (uint)170) ? 18 : 47);
						continue;
					case 11:
						if (num2 == (uint)202)
						{
							num = 17;
							continue;
						}
						goto IL_0194;
					case 40:
						if (inquiryInfo_ == null)
						{
							num = 5;
							continue;
						}
						goto IL_06d7;
					case 46:
						((RepeatedField<ZoneAssistCardCardInfo>)(initAssistCardList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneAssistCardCardInfo>)(_repeated_initAssistCardList_codec));
						break;
					case 34:
						num = ((num2 != (uint)(2107430259 ^ 0x7D9CD543)) ? 0 : 6);
						continue;
					case 25:
						((ZoneCultivateScriptPreviewMsg)(this)).ShowOrder = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 32:
						num = ((num2 <= (uint)106) ? 39 : 51);
						continue;
					case 30:
						if (cycleStoryInitInfo_ == null)
						{
							num = 31;
							continue;
						}
						goto IL_050e;
					case 38:
						((RepeatedField<ZoneMemoryCardBriefInfo>)(memoryCardBriefList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneMemoryCardBriefInfo>)(_repeated_memoryCardBriefList_codec));
						break;
					case 21:
						num = ((num2 != (uint)(24)) ? 44 : 55);
						continue;
					case 31:
						((ZoneCultivateScriptPreviewMsg)(this)).CycleStoryInitInfo = (CCultivationCycleStoryInitInfo)(new CCultivationCycleStoryInitInfo());
						goto IL_050e;
					case 36:
						num = ((num2 != (uint)64) ? 20 : 56);
						continue;
					case 7:
						num = ((num2 != (uint)(210)) ? 54 : 30);
						continue;
					case 53:
						((RepeatedField<ZoneCultivateSchedulePreviewMsg>)(scheduleList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateSchedulePreviewMsg>)(_repeated_scheduleList_codec));
						break;
					case 39:
						num = ((num2 != (uint)90) ? 48 : 53);
						continue;
					case 19:
						num = ((num2 > (uint)186) ? 50 : 32);
						continue;
					case 16:
						((RepeatedField<ZoneCultivateTaskData>)(scriptUnlockTaskList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateTaskData>)(_repeated_scriptUnlockTaskList_codec));
						break;
					case 47:
						num = ((num2 == (uint)(178)) ? 2 : 49);
						continue;
					case 27:
						if (num2 == (uint)(224))
						{
							num = 3;
							continue;
						}
						goto IL_0194;
					case 43:
						num = ((num2 > (uint)56) ? 36 : 34);
						continue;
					default:
						num = ((num2 <= (uint)80) ? 26 : 19);
						continue;
					case 20:
						num = ((num2 == (uint)72) ? 41 : 37);
						continue;
					case 17:
						((RepeatedField<ZoneGloryMemoryTeamBriefMsg>)(gloryMemoryBriefList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneGloryMemoryTeamBriefMsg>)(_repeated_gloryMemoryBriefList_codec));
						break;
					case 22:
						((ZoneCultivateScriptPreviewMsg)(this)).ScriptStatus = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((ZoneCultivateScriptPreviewMsg)(this)).InquiryInfo = (ZoneCultivateInquiryInfo)(new ZoneCultivateInquiryInfo());
						goto IL_06d7;
					case 9:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateScriptPreviewMsg)(this)).CycleStoryInitInfo));
						break;
					case 35:
						((ZoneCultivateScriptPreviewMsg)(this)).CommissionFinishTs = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 42:
						num = ((num2 > (uint)16) ? 21 : 10);
						continue;
					case 48:
						if (num2 != (uint)106)
						{
							goto IL_0194;
						}
						num = 38;
						continue;
					case 26:
						{
							num = ((num2 <= (uint)(40)) ? 42 : 43);
							continue;
						}
						IL_0194:
						num = 8;
						continue;
						IL_060e:
						num = 33;
						continue;
						IL_04a7:
						num = 29;
						continue;
						IL_050e:
						num = 9;
						continue;
						IL_06d7:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
