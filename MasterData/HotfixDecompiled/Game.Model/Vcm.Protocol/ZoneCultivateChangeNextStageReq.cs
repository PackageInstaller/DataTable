namespace Vcm.Protocol
{
	public sealed class ZoneCultivateChangeNextStageReq : IMessage<ZoneCultivateChangeNextStageReq>, IMessage, IEquatable<ZoneCultivateChangeNextStageReq>, IDeepCloneable<ZoneCultivateChangeNextStageReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateChangeNextStageReq> _parser = new MessageParser<ZoneCultivateChangeNextStageReq>(() => new ZoneCultivateChangeNextStageReq());

		private UnknownFieldSet _unknownFields;

		public const int WatchingIpIdFieldNumber = 1;

		private int watchingIpId_;

		public const int InvestigateFlagFieldNumber = 2;

		private int investigateFlag_;

		public const int MercenaryFlagFieldNumber = 3;

		private int mercenaryFlag_;

		public const int MercenaryIdFieldNumber = 4;

		private int mercenaryId_;

		public const int ScheduleIdFieldNumber = 5;

		private int scheduleId_;

		public const int ScheduleStageFieldNumber = 6;

		private int scheduleStage_;

		public const int NextStageInfoFieldNumber = 8;

		private ZoneCultivateChangeNextStageMsg nextStageInfo_;

		public const int AutoCompleteSkipTwoStoryFieldNumber = 9;

		private bool autoCompleteSkipTwoStory_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateChangeNextStageReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[45];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateChangeNextStageReq.Descriptor;

		[DebuggerNonUserCode]
		public int WatchingIpId
		{
			get
			{
				return watchingIpId_;
			}
			set
			{
				watchingIpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InvestigateFlag
		{
			get
			{
				return investigateFlag_;
			}
			set
			{
				investigateFlag_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MercenaryFlag
		{
			get
			{
				return mercenaryFlag_;
			}
			set
			{
				mercenaryFlag_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MercenaryId
		{
			get
			{
				return mercenaryId_;
			}
			set
			{
				mercenaryId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScheduleId
		{
			get
			{
				return scheduleId_;
			}
			set
			{
				scheduleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScheduleStage
		{
			get
			{
				return scheduleStage_;
			}
			set
			{
				scheduleStage_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateChangeNextStageMsg NextStageInfo
		{
			get
			{
				return nextStageInfo_;
			}
			set
			{
				nextStageInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool AutoCompleteSkipTwoStory
		{
			get
			{
				return autoCompleteSkipTwoStory_;
			}
			set
			{
				autoCompleteSkipTwoStory_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateChangeNextStageReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateChangeNextStageReq(ZoneCultivateChangeNextStageReq other)
		{
			int num = 2;
			ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq3 = default;
			ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateChangeNextStageReq zoneCultivateChangeNextStageReq2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneCultivateChangeNextStageReq2 = zoneCultivateChangeNextStageReq3;
					obj2 = null;
					goto IL_00b1;
				case 1:
					zoneCultivateChangeNextStageReq2 = zoneCultivateChangeNextStageReq3;
					obj2 = ((ZoneCultivateChangeNextStageMsg)(other.nextStageInfo_)).Clone();
					goto IL_00b1;
				case 0:
					{
						zoneCultivateChangeNextStageReq.nextStageInfo_ = (ZoneCultivateChangeNextStageMsg)obj;
						autoCompleteSkipTwoStory_ = other.autoCompleteSkipTwoStory_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00b1:
					obj = obj2;
					zoneCultivateChangeNextStageReq = zoneCultivateChangeNextStageReq2;
					num = 0;
					continue;
				}
				this..ctor();
				watchingIpId_ = other.watchingIpId_;
				investigateFlag_ = other.investigateFlag_;
				mercenaryFlag_ = other.mercenaryFlag_;
				mercenaryId_ = other.mercenaryId_;
				scheduleId_ = other.scheduleId_;
				scheduleStage_ = other.scheduleStage_;
				if (other.nextStageInfo_ == null)
				{
					zoneCultivateChangeNextStageReq3 = this;
					num = 3;
				}
				else
				{
					zoneCultivateChangeNextStageReq3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateChangeNextStageReq Clone()
		{
			return new ZoneCultivateChangeNextStageReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateChangeNextStageReq)(this)).Equals((ZoneCultivateChangeNextStageReq)(other as ZoneCultivateChangeNextStageReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateChangeNextStageReq other)
		{
			int num = ((other != null) ? 17 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((((ZoneCultivateChangeNextStageReq)(this)).WatchingIpId != ((ZoneCultivateChangeNextStageReq)(other)).WatchingIpId) ? 19 : 7);
					break;
				case 3:
					num = ((((ZoneCultivateChangeNextStageReq)(this)).AutoCompleteSkipTwoStory == ((ZoneCultivateChangeNextStageReq)(other)).AutoCompleteSkipTwoStory) ? 9 : 13);
					break;
				case 13:
					return (byte)(0) != 0;
				case 16:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 6:
					return (byte)(1) != 0;
				case 1:
					num = ((((ZoneCultivateChangeNextStageReq)(this)).ScheduleId == ((ZoneCultivateChangeNextStageReq)(other)).ScheduleId) ? 14 : 18);
					break;
				case 17:
					num = ((other != this) ? 11 : 6);
					break;
				case 8:
					return (byte)(0) != 0;
				case 7:
					num = ((((ZoneCultivateChangeNextStageReq)(this)).InvestigateFlag == ((ZoneCultivateChangeNextStageReq)(other)).InvestigateFlag) ? 15 : 4);
					break;
				case 5:
					return (byte)(0) != 0;
				case 10:
					num = ((((ZoneCultivateChangeNextStageReq)(this)).MercenaryId == ((ZoneCultivateChangeNextStageReq)(other)).MercenaryId) ? 1 : 16);
					break;
				case 12:
					num = ((!object.Equals(((ZoneCultivateChangeNextStageReq)(this)).NextStageInfo, ((ZoneCultivateChangeNextStageReq)(other)).NextStageInfo)) ? 5 : 3);
					break;
				case 15:
					num = ((((ZoneCultivateChangeNextStageReq)(this)).MercenaryFlag == ((ZoneCultivateChangeNextStageReq)(other)).MercenaryFlag) ? 10 : 8);
					break;
				case 19:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 14:
					num = ((((ZoneCultivateChangeNextStageReq)(this)).ScheduleStage != ((ZoneCultivateChangeNextStageReq)(other)).ScheduleStage) ? 2 : 12);
					break;
				case 9:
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
				case 3:
					if (((ZoneCultivateChangeNextStageReq)(this)).MercenaryId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00c9;
				case 16:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 1:
					num2 ^= ((ZoneCultivateChangeNextStageReq)(this)).AutoCompleteSkipTwoStory.GetHashCode();
					goto IL_0225;
				case 2:
					num2 ^= ((ZoneCultivateChangeNextStageReq)(this)).ScheduleStage.GetHashCode();
					goto IL_0245;
				case 0:
					num2 ^= ((ZoneCultivateChangeNextStageReq)(this)).MercenaryId.GetHashCode();
					goto IL_00c9;
				case 9:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 15:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateChangeNextStageReq)(this)).NextStageInfo.GetHashCode()));
					goto IL_0192;
				case 8:
					if (((ZoneCultivateChangeNextStageReq)(this)).ScheduleId != 0)
					{
						num = 14;
						continue;
					}
					goto IL_020f;
				case 13:
					if (((ZoneCultivateChangeNextStageReq)(this)).AutoCompleteSkipTwoStory)
					{
						num = 1;
						continue;
					}
					goto IL_0225;
				case 4:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateChangeNextStageReq)(this)).WatchingIpId.GetHashCode()));
					goto IL_025b;
				case 6:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateChangeNextStageReq)(this)).MercenaryFlag.GetHashCode()));
					goto IL_0250;
				case 14:
					num2 ^= ((ZoneCultivateChangeNextStageReq)(this)).ScheduleId.GetHashCode();
					goto IL_020f;
				case 5:
					if (nextStageInfo_ != null)
					{
						num = 15;
						continue;
					}
					goto IL_0192;
				case 10:
					if (((ZoneCultivateChangeNextStageReq)(this)).InvestigateFlag != 0)
					{
						num = 7;
						continue;
					}
					goto IL_019d;
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateChangeNextStageReq)(this)).InvestigateFlag.GetHashCode()));
					goto IL_019d;
				case 11:
					if (((ZoneCultivateChangeNextStageReq)(this)).ScheduleStage != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0245;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneCultivateChangeNextStageReq)(this)).WatchingIpId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_025b;
				case 12:
					{
						if (((ZoneCultivateChangeNextStageReq)(this)).MercenaryFlag != 0)
						{
							num = 6;
							continue;
						}
						goto IL_0250;
					}
					IL_0245:
					num = 5;
					continue;
					IL_0225:
					num = 16;
					continue;
					IL_019d:
					num = 12;
					continue;
					IL_0250:
					num = 3;
					continue;
					IL_025b:
					num = 10;
					continue;
					IL_00c9:
					num = 8;
					continue;
					IL_020f:
					num = 11;
					continue;
					IL_0192:
					num = 13;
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
						goto __obf_state_682_default;
			__obf_state_682_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateChangeNextStageReq)(this)).InvestigateFlag));
				goto IL_020c;
			__obf_state_682_11:
				if (((ZoneCultivateChangeNextStageReq)(this)).AutoCompleteSkipTwoStory)
				{
					goto __obf_state_682_5;
				}
				goto IL_0166;
			__obf_state_682_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneCultivateChangeNextStageReq)(this)).AutoCompleteSkipTwoStory ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0166;
			__obf_state_682_12:
				if (((ZoneCultivateChangeNextStageReq)(this)).InvestigateFlag != 0)
				{
					goto __obf_state_682_7;
				}
				goto IL_020c;
			__obf_state_682_0:
				if (_unknownFields != null)
				{
					goto __obf_state_682_16;
				}
				return;
			__obf_state_682_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateChangeNextStageReq)(this)).WatchingIpId));
				goto IL_0171;
			__obf_state_682_4:
				if (((ZoneCultivateChangeNextStageReq)(this)).MercenaryId != 0)
				{
					goto __obf_state_682_10;
				}
				goto IL_0234;
			__obf_state_682_default:
				if (((ZoneCultivateChangeNextStageReq)(this)).WatchingIpId != 0)
				{
					goto __obf_state_682_3;
				}
				goto IL_0171;
			__obf_state_682_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateChangeNextStageReq)(this)).MercenaryId));
				goto IL_0234;
			__obf_state_682_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateChangeNextStageReq)(this)).ScheduleStage));
				goto IL_017c;
			__obf_state_682_6:
				if (((ZoneCultivateChangeNextStageReq)(this)).ScheduleStage != 0)
				{
					goto __obf_state_682_8;
				}
				goto IL_017c;
			__obf_state_682_16:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_682_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateChangeNextStageReq)(this)).ScheduleId));
				goto IL_02be;
			__obf_state_682_17:
				if (((ZoneCultivateChangeNextStageReq)(this)).ScheduleId != 0)
				{
					goto __obf_state_682_13;
				}
				goto IL_02be;
			__obf_state_682_2:
				if (((ZoneCultivateChangeNextStageReq)(this)).MercenaryFlag != 0)
				{
					goto __obf_state_682_1;
				}
				goto IL_01ba;
			__obf_state_682_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateChangeNextStageReq)(this)).MercenaryFlag));
				goto IL_01ba;
			__obf_state_682_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)66)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateChangeNextStageReq)(this)).NextStageInfo));
				goto IL_00ec;
			__obf_state_682_14:
				{
					if (nextStageInfo_ != null)
					{
						goto __obf_state_682_15;
					}
					goto IL_00ec;
				}
			IL_0166:
				goto __obf_state_682_0;
			IL_00ec:
				goto __obf_state_682_11;
			IL_01ba:
				goto __obf_state_682_4;
			IL_02be:
				goto __obf_state_682_6;
			IL_017c:
				goto __obf_state_682_14;
			IL_020c:
				goto __obf_state_682_2;
			IL_0234:
				goto __obf_state_682_17;
			IL_0171:
				goto __obf_state_682_12;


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
				case 5:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_00e8;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateChangeNextStageReq)(this)).NextStageInfo));
					goto IL_0198;
				case 10:
					if (((ZoneCultivateChangeNextStageReq)(this)).InvestigateFlag != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0061;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateChangeNextStageReq)(this)).MercenaryId));
					goto IL_00b7;
				case 7:
					if (((ZoneCultivateChangeNextStageReq)(this)).ScheduleId != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0246;
				case 9:
					if (((ZoneCultivateChangeNextStageReq)(this)).MercenaryFlag != 0)
					{
						num = 4;
						continue;
					}
					goto IL_018d;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateChangeNextStageReq)(this)).WatchingIpId));
					goto IL_011a;
				case 2:
					if (_unknownFields != null)
					{
						num = 14;
						continue;
					}
					break;
				case 13:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateChangeNextStageReq)(this)).InvestigateFlag))));
					goto IL_0061;
				case 11:
					if (((ZoneCultivateChangeNextStageReq)(this)).AutoCompleteSkipTwoStory)
					{
						num = 5;
						continue;
					}
					goto IL_00e8;
				default:
					num2 = 0;
					if (((ZoneCultivateChangeNextStageReq)(this)).WatchingIpId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_011a;
				case 15:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateChangeNextStageReq)(this)).ScheduleId));
					goto IL_0246;
				case 12:
					if (((ZoneCultivateChangeNextStageReq)(this)).MercenaryId != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00b7;
				case 16:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateChangeNextStageReq)(this)).ScheduleStage))));
					goto IL_02eb;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateChangeNextStageReq)(this)).MercenaryFlag))));
					goto IL_018d;
				case 17:
					if (((ZoneCultivateChangeNextStageReq)(this)).ScheduleStage != 0)
					{
						num = 16;
						continue;
					}
					goto IL_02eb;
				case 14:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					{
						if (nextStageInfo_ != null)
						{
							num = 6;
							continue;
						}
						goto IL_0198;
					}
					IL_00b7:
					num = 7;
					continue;
					IL_02eb:
					num = 0;
					continue;
					IL_00e8:
					num = 2;
					continue;
					IL_0061:
					num = 9;
					continue;
					IL_011a:
					num = 10;
					continue;
					IL_0198:
					num = 11;
					continue;
					IL_018d:
					num = 12;
					continue;
					IL_0246:
					num = 17;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateChangeNextStageReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_683_default;
			__obf_state_683_8:
				((ZoneCultivateChangeNextStageReq)(this)).InvestigateFlag = (((ZoneCultivateChangeNextStageReq)(other)).InvestigateFlag);
				goto IL_00e5;
			__obf_state_683_16:
				((ZoneCultivateChangeNextStageReq)(this)).ScheduleId = (((ZoneCultivateChangeNextStageReq)(other)).ScheduleId);
				goto IL_0294;
			__obf_state_683_12:
				if (((ZoneCultivateChangeNextStageReq)(other)).AutoCompleteSkipTwoStory)
				{
					goto __obf_state_683_10;
				}
				goto IL_013c;
			__obf_state_683_10:
				((ZoneCultivateChangeNextStageReq)(this)).AutoCompleteSkipTwoStory = ((((ZoneCultivateChangeNextStageReq)(other)).AutoCompleteSkipTwoStory ? ((byte)1) : ((byte)0))) != 0;
				goto IL_013c;
			__obf_state_683_13:
				if (((ZoneCultivateChangeNextStageReq)(other)).MercenaryFlag != 0)
				{
					goto __obf_state_683_18;
				}
				goto IL_00da;
			__obf_state_683_15:
				if (((ZoneCultivateChangeNextStageReq)(other)).InvestigateFlag != 0)
				{
					goto __obf_state_683_8;
				}
				goto IL_00e5;
			__obf_state_683_default:
				if (((ZoneCultivateChangeNextStageReq)(other)).WatchingIpId != 0)
				{
					goto __obf_state_683_17;
				}
				goto IL_0288;
			__obf_state_683_17:
				((ZoneCultivateChangeNextStageReq)(this)).WatchingIpId = (((ZoneCultivateChangeNextStageReq)(other)).WatchingIpId);
				goto IL_0288;
			__obf_state_683_7:
				if (((ZoneCultivateChangeNextStageReq)(other)).ScheduleStage != 0)
				{
					goto __obf_state_683_3;
				}
				goto IL_01a4;
			__obf_state_683_4:
				if (((ZoneCultivateChangeNextStageReq)(other)).ScheduleId != 0)
				{
					goto __obf_state_683_16;
				}
				goto IL_0294;
			__obf_state_683_9:
				if (nextStageInfo_ == null)
				{
					goto __obf_state_683_0;
				}
				goto IL_00cf;
			__obf_state_683_5:
				if (other.nextStageInfo_ != null)
				{
					goto __obf_state_683_9;
				}
				goto IL_0267;
			__obf_state_683_11:
				((ZoneCultivateChangeNextStageReq)(this)).MercenaryId = (((ZoneCultivateChangeNextStageReq)(other)).MercenaryId);
				goto IL_01fa;
			__obf_state_683_18:
				((ZoneCultivateChangeNextStageReq)(this)).MercenaryFlag = (((ZoneCultivateChangeNextStageReq)(other)).MercenaryFlag);
				goto IL_00da;
			__obf_state_683_6:
				((ZoneCultivateChangeNextStageMsg)(((ZoneCultivateChangeNextStageReq)(this)).NextStageInfo)).MergeFrom((ZoneCultivateChangeNextStageMsg)(((ZoneCultivateChangeNextStageReq)(other)).NextStageInfo));
				goto IL_0267;
			__obf_state_683_1:
				if (((ZoneCultivateChangeNextStageReq)(other)).MercenaryId != 0)
				{
					goto __obf_state_683_11;
				}
				goto IL_01fa;
			__obf_state_683_3:
				((ZoneCultivateChangeNextStageReq)(this)).ScheduleStage = (((ZoneCultivateChangeNextStageReq)(other)).ScheduleStage);
				goto IL_01a4;
			__obf_state_683_0:
				((ZoneCultivateChangeNextStageReq)(this)).NextStageInfo = (ZoneCultivateChangeNextStageMsg)(new ZoneCultivateChangeNextStageMsg());
				goto IL_00cf;
			__obf_state_683_14:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00da:
				goto __obf_state_683_1;
			IL_01fa:
				goto __obf_state_683_4;
			IL_0267:
				goto __obf_state_683_12;
			IL_00cf:
				goto __obf_state_683_6;
			IL_00e5:
				goto __obf_state_683_13;
			IL_013c:
				goto __obf_state_683_14;
			IL_01a4:
				goto __obf_state_683_5;
			IL_0288:
				goto __obf_state_683_15;
			IL_0294:
				goto __obf_state_683_7;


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
					case 14:
						((ZoneCultivateChangeNextStageReq)(this)).MercenaryId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						((ZoneCultivateChangeNextStageReq)(this)).MercenaryFlag = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if (num2 != (uint)16)
						{
							goto IL_02ab;
						}
						num = 12;
						continue;
					case 17:
						num = ((num2 != (uint)8) ? 2 : 10);
						continue;
					case 7:
						if (num2 != (uint)72)
						{
							goto IL_02ab;
						}
						num = 18;
						continue;
					case 16:
						num = ((num2 == (uint)(24)) ? 19 : 0);
						continue;
					case 22:
						if (nextStageInfo_ == null)
						{
							num = 15;
							continue;
						}
						goto IL_01d3;
					case 18:
						((ZoneCultivateChangeNextStageReq)(this)).AutoCompleteSkipTwoStory = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 10:
						((ZoneCultivateChangeNextStageReq)(this)).WatchingIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						num = ((num2 == (uint)(40)) ? 21 : 20);
						continue;
					case 0:
						if (num2 != (uint)32)
						{
							goto IL_02ab;
						}
						num = 14;
						continue;
					case 8:
						num = ((num2 <= (uint)16) ? 17 : 16);
						continue;
					default:
						num = ((num2 > (uint)32) ? 3 : 8);
						continue;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 6;
						continue;
					case 13:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 15:
						((ZoneCultivateChangeNextStageReq)(this)).NextStageInfo = (ZoneCultivateChangeNextStageMsg)(new ZoneCultivateChangeNextStageMsg());
						goto IL_01d3;
					case 11:
						num = ((num2 != (uint)66) ? 7 : 22);
						continue;
					case 3:
						num = ((num2 <= (uint)(2107430259 ^ 0x7D9CD543)) ? 9 : 11);
						continue;
					case 20:
						if (num2 == (uint)ExprUtility.Xor((2107430259), (2107430211)))
						{
							num = 4;
							continue;
						}
						goto IL_02ab;
					case 4:
						((ZoneCultivateChangeNextStageReq)(this)).ScheduleStage = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						((ZoneCultivateChangeNextStageReq)(this)).InvestigateFlag = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateChangeNextStageReq)(this)).NextStageInfo));
						break;
					case 21:
						{
							((ZoneCultivateChangeNextStageReq)(this)).ScheduleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_02ab:
						num = 13;
						continue;
						IL_01d3:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
