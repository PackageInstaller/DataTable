namespace Vcm.Protocol
{
	public sealed class ZoneCultivateChangeNextStageResp : IMessage<ZoneCultivateChangeNextStageResp>, IMessage, IEquatable<ZoneCultivateChangeNextStageResp>, IDeepCloneable<ZoneCultivateChangeNextStageResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateChangeNextStageResp> _parser = new MessageParser<ZoneCultivateChangeNextStageResp>(() => new ZoneCultivateChangeNextStageResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int ScheduleIdFieldNumber = 2;

		private int scheduleId_;

		public const int ScheduleStageFieldNumber = 3;

		private int scheduleStage_;

		public const int WatchingIpIdFieldNumber = 4;

		private int watchingIpId_;

		public const int InvestigateFlagFieldNumber = 5;

		private int investigateFlag_;

		public const int MercenaryFlagFieldNumber = 6;

		private int mercenaryFlag_;

		public const int StoryInfoFieldNumber = 7;

		private ZoneCultivateStoryInfoMsg storyInfo_;

		public const int VideoKeyInfoFieldNumber = 8;

		private VideoSecretKeyInfoMsg videoKeyInfo_;

		public const int OtherChangeLogicFieldNumber = 9;

		private ZoneCultivateChangeLogicMsg otherChangeLogic_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateChangeNextStageResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-1358065151), (-1358065105))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateChangeNextStageResp.Descriptor;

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
		public ZoneCultivateStoryInfoMsg StoryInfo
		{
			get
			{
				return storyInfo_;
			}
			set
			{
				storyInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public VideoSecretKeyInfoMsg VideoKeyInfo
		{
			get
			{
				return videoKeyInfo_;
			}
			set
			{
				videoKeyInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateChangeLogicMsg OtherChangeLogic
		{
			get
			{
				return otherChangeLogic_;
			}
			set
			{
				otherChangeLogic_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateChangeNextStageResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateChangeNextStageResp(ZoneCultivateChangeNextStageResp other)
		{
			int num = 3;
			ZoneCultivateChangeNextStageResp zoneCultivateChangeNextStageResp6 = default;
			ZoneCultivateChangeNextStageResp zoneCultivateChangeNextStageResp4 = default;
			ZoneCultivateChangeNextStageResp zoneCultivateChangeNextStageResp12 = default;
			object obj8 = default;
			ZoneCultivateChangeNextStageResp zoneCultivateChangeNextStageResp8 = default;
			ZoneCultivateChangeNextStageResp zoneCultivateChangeNextStageResp10 = default;
			object obj6 = default;
			ZoneCultivateChangeNextStageResp zoneCultivateChangeNextStageResp3 = default;
			ZoneCultivateChangeNextStageResp zoneCultivateChangeNextStageResp7 = default;
			object obj4 = default;
			ZoneCultivateChangeNextStageResp zoneCultivateChangeNextStageResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateChangeNextStageResp zoneCultivateChangeNextStageResp5;
				object obj3;
				ZoneCultivateChangeNextStageResp zoneCultivateChangeNextStageResp9;
				object obj5;
				ZoneCultivateChangeNextStageResp zoneCultivateChangeNextStageResp11;
				object obj7;
				ZoneCultivateChangeNextStageResp zoneCultivateChangeNextStageResp2;
				object obj2;
				switch (num)
				{
				case 5:
					zoneCultivateChangeNextStageResp5 = zoneCultivateChangeNextStageResp6;
					obj3 = ((ZoneCultivateChangeLogicMsg)(other.otherChangeLogic_)).Clone();
					goto IL_01e2;
				case 9:
					zoneCultivateChangeNextStageResp5 = zoneCultivateChangeNextStageResp6;
					obj3 = null;
					goto IL_01e2;
				case 2:
					zoneCultivateChangeNextStageResp9 = zoneCultivateChangeNextStageResp4;
					obj5 = null;
					goto IL_0169;
				case 11:
					zoneCultivateChangeNextStageResp9 = zoneCultivateChangeNextStageResp4;
					obj5 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0169;
				case 12:
					zoneCultivateChangeNextStageResp12.videoKeyInfo_ = (VideoSecretKeyInfoMsg)obj8;
					if (other.otherChangeLogic_ == null)
					{
						zoneCultivateChangeNextStageResp6 = this;
						num = 9;
					}
					else
					{
						zoneCultivateChangeNextStageResp6 = this;
						num = 5;
					}
					break;
				case 10:
					zoneCultivateChangeNextStageResp11 = zoneCultivateChangeNextStageResp8;
					obj7 = ((VideoSecretKeyInfoMsg)(other.videoKeyInfo_)).Clone();
					goto IL_01b9;
				case 7:
					zoneCultivateChangeNextStageResp11 = zoneCultivateChangeNextStageResp8;
					obj7 = null;
					goto IL_01b9;
				case 4:
					zoneCultivateChangeNextStageResp10.retInfo_ = (RetInfo)obj6;
					scheduleId_ = other.scheduleId_;
					scheduleStage_ = other.scheduleStage_;
					watchingIpId_ = other.watchingIpId_;
					investigateFlag_ = other.investigateFlag_;
					mercenaryFlag_ = other.mercenaryFlag_;
					if (other.storyInfo_ == null)
					{
						zoneCultivateChangeNextStageResp3 = this;
						num = 0;
					}
					else
					{
						zoneCultivateChangeNextStageResp3 = this;
						num = 8;
					}
					break;
				case 1:
					zoneCultivateChangeNextStageResp7.storyInfo_ = (ZoneCultivateStoryInfoMsg)obj4;
					if (other.videoKeyInfo_ == null)
					{
						zoneCultivateChangeNextStageResp8 = this;
						num = 7;
					}
					else
					{
						zoneCultivateChangeNextStageResp8 = this;
						num = 10;
					}
					break;
				case 8:
					zoneCultivateChangeNextStageResp2 = zoneCultivateChangeNextStageResp3;
					obj2 = ((ZoneCultivateStoryInfoMsg)(other.storyInfo_)).Clone();
					goto IL_0190;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneCultivateChangeNextStageResp4 = this;
						num = 2;
					}
					else
					{
						zoneCultivateChangeNextStageResp4 = this;
						num = 11;
					}
					break;
				case 0:
					zoneCultivateChangeNextStageResp2 = zoneCultivateChangeNextStageResp3;
					obj2 = null;
					goto IL_0190;
				case 6:
					{
						zoneCultivateChangeNextStageResp.otherChangeLogic_ = (ZoneCultivateChangeLogicMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_01e2:
					obj = obj3;
					zoneCultivateChangeNextStageResp = zoneCultivateChangeNextStageResp5;
					num = 6;
					break;
					IL_0190:
					obj4 = obj2;
					zoneCultivateChangeNextStageResp7 = zoneCultivateChangeNextStageResp2;
					num = 1;
					break;
					IL_0169:
					obj6 = obj5;
					zoneCultivateChangeNextStageResp10 = zoneCultivateChangeNextStageResp9;
					num = 4;
					break;
					IL_01b9:
					obj8 = obj7;
					zoneCultivateChangeNextStageResp12 = zoneCultivateChangeNextStageResp11;
					num = 12;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateChangeNextStageResp Clone()
		{
			return new ZoneCultivateChangeNextStageResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateChangeNextStageResp)(this)).Equals((ZoneCultivateChangeNextStageResp)(other as ZoneCultivateChangeNextStageResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateChangeNextStageResp other)
		{
			int num = ((other != null) ? 7 : 11);
			while (true)
			{
				switch (num)
				{
				case 9:
					num = ((((ZoneCultivateChangeNextStageResp)(this)).MercenaryFlag != ((ZoneCultivateChangeNextStageResp)(other)).MercenaryFlag) ? 13 : 12);
					break;
				case 14:
					num = (object.Equals(((ZoneCultivateChangeNextStageResp)(this)).VideoKeyInfo, ((ZoneCultivateChangeNextStageResp)(other)).VideoKeyInfo) ? 1 : 15);
					break;
				case 2:
					num = ((!object.Equals(((ZoneCultivateChangeNextStageResp)(this)).RetInfo, ((ZoneCultivateChangeNextStageResp)(other)).RetInfo)) ? 16 : 6);
					break;
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((other == this) ? 10 : 2);
					break;
				case 12:
					num = ((!object.Equals(((ZoneCultivateChangeNextStageResp)(this)).StoryInfo, ((ZoneCultivateChangeNextStageResp)(other)).StoryInfo)) ? 3 : 14);
					break;
				case 20:
					return (byte)(0) != 0;
				case 10:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 21:
					num = ((((ZoneCultivateChangeNextStageResp)(this)).ScheduleStage != ((ZoneCultivateChangeNextStageResp)(other)).ScheduleStage) ? 18 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 15:
					return (byte)(0) != 0;
				case 5:
					num = ((((ZoneCultivateChangeNextStageResp)(this)).WatchingIpId != ((ZoneCultivateChangeNextStageResp)(other)).WatchingIpId) ? 20 : 4);
					break;
				case 6:
					num = ((((ZoneCultivateChangeNextStageResp)(this)).ScheduleId == ((ZoneCultivateChangeNextStageResp)(other)).ScheduleId) ? 21 : 19);
					break;
				case 3:
					return (byte)(0) != 0;
				case 1:
					num = ((!object.Equals(((ZoneCultivateChangeNextStageResp)(this)).OtherChangeLogic, ((ZoneCultivateChangeNextStageResp)(other)).OtherChangeLogic)) ? 0 : 17);
					break;
				case 4:
					num = ((((ZoneCultivateChangeNextStageResp)(this)).InvestigateFlag != ((ZoneCultivateChangeNextStageResp)(other)).InvestigateFlag) ? 8 : 9);
					break;
				case 18:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 19:
					return (byte)(0) != 0;
				case 17:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 19:
					num2 ^= ((ZoneCultivateChangeNextStageResp)(this)).InvestigateFlag.GetHashCode();
					goto IL_0205;
				case 2:
					if (videoKeyInfo_ != null)
					{
						num = 11;
						continue;
					}
					goto IL_024e;
				case 12:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateChangeNextStageResp)(this)).ScheduleId.GetHashCode()));
					goto IL_0293;
				case 9:
					num2 ^= ((ZoneCultivateChangeNextStageResp)(this)).StoryInfo.GetHashCode();
					goto IL_017f;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 10;
						continue;
					}
					goto IL_0120;
				case 11:
					num2 ^= ((ZoneCultivateChangeNextStageResp)(this)).VideoKeyInfo.GetHashCode();
					goto IL_024e;
				case 15:
					if (((ZoneCultivateChangeNextStageResp)(this)).MercenaryFlag != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0243;
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateChangeNextStageResp)(this)).OtherChangeLogic.GetHashCode()));
					goto IL_01bd;
				case 5:
					num2 ^= ((ZoneCultivateChangeNextStageResp)(this)).ScheduleStage.GetHashCode();
					goto IL_007c;
				case 13:
					num2 ^= ((ZoneCultivateChangeNextStageResp)(this)).WatchingIpId.GetHashCode();
					goto IL_0223;
				case 10:
					num2 ^= ((ZoneCultivateChangeNextStageResp)(this)).RetInfo.GetHashCode();
					goto IL_0120;
				case 16:
					if (((ZoneCultivateChangeNextStageResp)(this)).WatchingIpId != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0223;
				case 18:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 8:
					if (((ZoneCultivateChangeNextStageResp)(this)).ScheduleStage != 0)
					{
						num = 5;
						continue;
					}
					goto IL_007c;
				case 17:
					if (((ZoneCultivateChangeNextStageResp)(this)).InvestigateFlag != 0)
					{
						num = 19;
						continue;
					}
					goto IL_0205;
				case 0:
					if (((ZoneCultivateChangeNextStageResp)(this)).ScheduleId != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0293;
				case 4:
					if (_unknownFields != null)
					{
						num = 18;
						continue;
					}
					break;
				case 1:
					if (storyInfo_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_017f;
				case 6:
					if (otherChangeLogic_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_01bd;
				case 14:
					{
						num2 ^= ((ZoneCultivateChangeNextStageResp)(this)).MercenaryFlag.GetHashCode();
						goto IL_0243;
					}
					IL_0120:
					num = 0;
					continue;
					IL_017f:
					num = 2;
					continue;
					IL_0293:
					num = 8;
					continue;
					IL_0205:
					num = 15;
					continue;
					IL_0223:
					num = 17;
					continue;
					IL_007c:
					num = 16;
					continue;
					IL_01bd:
					num = 4;
					continue;
					IL_024e:
					num = 6;
					continue;
					IL_0243:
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
						goto __obf_state_684_default;
			__obf_state_684_4:
				if (((ZoneCultivateChangeNextStageResp)(this)).ScheduleStage != 0)
				{
					goto __obf_state_684_6;
				}
				goto IL_033a;
			__obf_state_684_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateChangeNextStageResp)(this)).RetInfo));
				goto IL_0296;
			__obf_state_684_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateChangeNextStageResp)(this)).ScheduleId));
				goto IL_010e;
			__obf_state_684_16:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_684_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateChangeNextStageResp)(this)).MercenaryFlag));
				goto IL_0076;
			__obf_state_684_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x21E7AF9D ^ 568831959))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateChangeNextStageResp)(this)).OtherChangeLogic));
				goto IL_0319;
			__obf_state_684_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((1449687789), (-2044524574)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateChangeNextStageResp)(this)).StoryInfo));
				goto IL_02a1;
			__obf_state_684_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateChangeNextStageResp)(this)).WatchingIpId));
				goto IL_00ba;
			__obf_state_684_10:
				if (storyInfo_ != null)
				{
					goto __obf_state_684_8;
				}
				goto IL_02a1;
			__obf_state_684_1:
				if (otherChangeLogic_ != null)
				{
					goto __obf_state_684_19;
				}
				goto IL_0319;
			__obf_state_684_2:
				if (_unknownFields != null)
				{
					goto __obf_state_684_16;
				}
				return;
			__obf_state_684_15:
				if (((ZoneCultivateChangeNextStageResp)(this)).MercenaryFlag != 0)
				{
					goto __obf_state_684_0;
				}
				goto IL_0076;
			__obf_state_684_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateChangeNextStageResp)(this)).InvestigateFlag));
				goto IL_02c7;
			__obf_state_684_7:
				if (videoKeyInfo_ != null)
				{
					goto __obf_state_684_12;
				}
				goto IL_0204;
			__obf_state_684_11:
				if (((ZoneCultivateChangeNextStageResp)(this)).WatchingIpId != 0)
				{
					goto __obf_state_684_13;
				}
				goto IL_00ba;
			__obf_state_684_default:
				if (retInfo_ != null)
				{
					goto __obf_state_684_5;
				}
				goto IL_0296;
			__obf_state_684_17:
				if (((ZoneCultivateChangeNextStageResp)(this)).ScheduleId != 0)
				{
					goto __obf_state_684_9;
				}
				goto IL_010e;
			__obf_state_684_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateChangeNextStageResp)(this)).ScheduleStage));
				goto IL_033a;
			__obf_state_684_3:
				if (((ZoneCultivateChangeNextStageResp)(this)).InvestigateFlag != 0)
				{
					goto __obf_state_684_18;
				}
				goto IL_02c7;
			__obf_state_684_12:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)66)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateChangeNextStageResp)(this)).VideoKeyInfo));
					goto IL_0204;
				}
			IL_0076:
				goto __obf_state_684_10;
			IL_010e:
				goto __obf_state_684_4;
			IL_0204:
				goto __obf_state_684_1;
			IL_02c7:
				goto __obf_state_684_15;
			IL_0296:
				goto __obf_state_684_17;
			IL_033a:
				goto __obf_state_684_11;
			IL_00ba:
				goto __obf_state_684_3;
			IL_02a1:
				goto __obf_state_684_7;
			IL_0319:
				goto __obf_state_684_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 17;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 15:
					if (videoKeyInfo_ != null)
					{
						num = 14;
						continue;
					}
					goto IL_00bc;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateChangeNextStageResp)(this)).OtherChangeLogic))));
					goto IL_00b1;
				case 14:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateChangeNextStageResp)(this)).VideoKeyInfo))));
					goto IL_00bc;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateChangeNextStageResp)(this)).InvestigateFlag))));
					goto IL_0272;
				case 4:
					if (storyInfo_ != null)
					{
						num = 13;
						continue;
					}
					goto IL_02a3;
				case 8:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateChangeNextStageResp)(this)).ScheduleStage))));
					goto IL_0079;
				case 19:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateChangeNextStageResp)(this)).RetInfo));
					goto IL_02ee;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 19;
						continue;
					}
					goto IL_02ee;
				case 12:
					if (((ZoneCultivateChangeNextStageResp)(this)).InvestigateFlag != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0272;
				case 16:
					if (((ZoneCultivateChangeNextStageResp)(this)).ScheduleStage != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0079;
				case 10:
					if (otherChangeLogic_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00b1;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateChangeNextStageResp)(this)).WatchingIpId));
					goto IL_023a;
				case 6:
					if (((ZoneCultivateChangeNextStageResp)(this)).WatchingIpId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_023a;
				case 18:
					if (((ZoneCultivateChangeNextStageResp)(this)).ScheduleId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00c7;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateChangeNextStageResp)(this)).MercenaryFlag))))));
					goto IL_01ac;
				case 9:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateChangeNextStageResp)(this)).ScheduleId))));
					goto IL_00c7;
				case 11:
					if (((ZoneCultivateChangeNextStageResp)(this)).MercenaryFlag != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01ac;
				case 13:
					{
						num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateChangeNextStageResp)(this)).StoryInfo));
						goto IL_02a3;
					}
					IL_0272:
					num = 11;
					continue;
					IL_01ac:
					num = 4;
					continue;
					IL_00c7:
					num = 16;
					continue;
					IL_023a:
					num = 12;
					continue;
					IL_00b1:
					num = 0;
					continue;
					IL_02ee:
					num = 18;
					continue;
					IL_0079:
					num = 6;
					continue;
					IL_00bc:
					num = 10;
					continue;
					IL_02a3:
					num = 15;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateChangeNextStageResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_685_default;
			__obf_state_685_5:
				((ZoneCultivateChangeNextStageResp)(this)).InvestigateFlag = (((ZoneCultivateChangeNextStageResp)(other)).InvestigateFlag);
				goto IL_009a;
			__obf_state_685_6:
				if (other.videoKeyInfo_ != null)
				{
					goto __obf_state_685_11;
				}
				goto IL_0305;
			__obf_state_685_0:
				if (((ZoneCultivateChangeNextStageResp)(other)).WatchingIpId != 0)
				{
					goto __obf_state_685_16;
				}
				goto IL_00c0;
			__obf_state_685_4:
				((ZoneCultivateChangeNextStageResp)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
				goto IL_0163;
			__obf_state_685_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_685_14;
				}
				goto IL_0222;
			__obf_state_685_16:
				((ZoneCultivateChangeNextStageResp)(this)).WatchingIpId = (((ZoneCultivateChangeNextStageResp)(other)).WatchingIpId);
				goto IL_00c0;
			__obf_state_685_15:
				((ZoneCultivateChangeNextStageResp)(this)).StoryInfo = (ZoneCultivateStoryInfoMsg)(new ZoneCultivateStoryInfoMsg());
				goto IL_02fa;
			__obf_state_685_18:
				((ZoneCultivateChangeNextStageResp)(this)).OtherChangeLogic = (ZoneCultivateChangeLogicMsg)(new ZoneCultivateChangeLogicMsg());
				goto IL_034d;
			__obf_state_685_9:
				if (((ZoneCultivateChangeNextStageResp)(other)).ScheduleStage != 0)
				{
					goto __obf_state_685_2;
				}
				goto IL_02e4;
			__obf_state_685_20:
				((ZoneCultivateChangeNextStageResp)(this)).MercenaryFlag = (((ZoneCultivateChangeNextStageResp)(other)).MercenaryFlag);
				goto IL_0198;
			__obf_state_685_1:
				((ZoneCultivateChangeNextStageResp)(this)).ScheduleId = (((ZoneCultivateChangeNextStageResp)(other)).ScheduleId);
				goto IL_036d;
			__obf_state_685_2:
				((ZoneCultivateChangeNextStageResp)(this)).ScheduleStage = (((ZoneCultivateChangeNextStageResp)(other)).ScheduleStage);
				goto IL_02e4;
			__obf_state_685_26:
				((ZoneCultivateChangeNextStageResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00b5;
			__obf_state_685_13:
				if (((ZoneCultivateChangeNextStageResp)(other)).ScheduleId != 0)
				{
					goto __obf_state_685_1;
				}
				goto IL_036d;
			__obf_state_685_19:
				((RetInfo)(((ZoneCultivateChangeNextStageResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateChangeNextStageResp)(other)).RetInfo));
				goto IL_0222;
			__obf_state_685_3:
				if (other.storyInfo_ != null)
				{
					goto __obf_state_685_24;
				}
				goto IL_03d1;
			__obf_state_685_22:
				((VideoSecretKeyInfoMsg)(((ZoneCultivateChangeNextStageResp)(this)).VideoKeyInfo)).MergeFrom((VideoSecretKeyInfoMsg)(((ZoneCultivateChangeNextStageResp)(other)).VideoKeyInfo));
				goto IL_0305;
			__obf_state_685_24:
				if (storyInfo_ == null)
				{
					goto __obf_state_685_15;
				}
				goto IL_02fa;
			__obf_state_685_23:
				if (other.otherChangeLogic_ != null)
				{
					goto __obf_state_685_10;
				}
				goto IL_0342;
			__obf_state_685_11:
				if (videoKeyInfo_ == null)
				{
					goto __obf_state_685_4;
				}
				goto IL_0163;
			__obf_state_685_17:
				((ZoneCultivateChangeLogicMsg)(((ZoneCultivateChangeNextStageResp)(this)).OtherChangeLogic)).MergeFrom((ZoneCultivateChangeLogicMsg)(((ZoneCultivateChangeNextStageResp)(other)).OtherChangeLogic));
				goto IL_0342;
			__obf_state_685_10:
				if (otherChangeLogic_ == null)
				{
					goto __obf_state_685_18;
				}
				goto IL_034d;
			__obf_state_685_14:
				if (retInfo_ == null)
				{
					goto __obf_state_685_26;
				}
				goto IL_00b5;
			__obf_state_685_21:
				if (((ZoneCultivateChangeNextStageResp)(other)).MercenaryFlag != 0)
				{
					goto __obf_state_685_20;
				}
				goto IL_0198;
			__obf_state_685_8:
				((ZoneCultivateStoryInfoMsg)(((ZoneCultivateChangeNextStageResp)(this)).StoryInfo)).MergeFrom((ZoneCultivateStoryInfoMsg)(((ZoneCultivateChangeNextStageResp)(other)).StoryInfo));
				goto IL_03d1;
			__obf_state_685_12:
				if (((ZoneCultivateChangeNextStageResp)(other)).InvestigateFlag != 0)
				{
					goto __obf_state_685_5;
				}
				goto IL_009a;
			__obf_state_685_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0305:
				goto __obf_state_685_23;
			IL_0222:
				goto __obf_state_685_13;
			IL_0163:
				goto __obf_state_685_22;
			IL_0342:
				goto __obf_state_685_7;
			IL_00c0:
				goto __obf_state_685_12;
			IL_03d1:
				goto __obf_state_685_6;
			IL_00b5:
				goto __obf_state_685_19;
			IL_036d:
				goto __obf_state_685_9;
			IL_0198:
				goto __obf_state_685_3;
			IL_009a:
				goto __obf_state_685_21;
			IL_02e4:
				goto __obf_state_685_0;
			IL_034d:
				goto __obf_state_685_17;
			IL_02fa:
				goto __obf_state_685_8;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 29:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						num = ((num2 != (uint)(24)) ? 5 : 6);
						continue;
					case 14:
						num = ((num2 <= (uint)16) ? 26 : 3);
						continue;
					case 27:
						((ZoneCultivateChangeNextStageResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0457;
					case 20:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateChangeNextStageResp)(this)).VideoKeyInfo));
						break;
					case 22:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateChangeNextStageResp)(this)).StoryInfo));
						break;
					case 26:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 13 : 7);
						continue;
					case 15:
						if (videoKeyInfo_ == null)
						{
							num = 25;
							continue;
						}
						goto IL_0188;
					case 7:
						if (retInfo_ == null)
						{
							num = 27;
							continue;
						}
						goto IL_0457;
					default:
						num = ((num2 > (uint)32) ? 11 : 14);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 12:
						num = ((num2 != (uint)ExprUtility.Add((878968331), (-878968291))) ? 23 : 24);
						continue;
					case 9:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateChangeNextStageResp)(this)).OtherChangeLogic));
						break;
					case 30:
						if (num2 == (uint)(0x21E7AF9D ^ 568831959))
						{
							num = 17;
							continue;
						}
						goto IL_00ae;
					case 18:
						((ZoneCultivateChangeNextStageResp)(this)).WatchingIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 23:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_00ae;
						}
						num = 19;
						continue;
					case 24:
						((ZoneCultivateChangeNextStageResp)(this)).InvestigateFlag = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 21:
						((ZoneCultivateChangeNextStageResp)(this)).ScheduleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						if (num2 != (uint)16)
						{
							goto IL_00ae;
						}
						num = 21;
						continue;
					case 19:
						((ZoneCultivateChangeNextStageResp)(this)).MercenaryFlag = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if (storyInfo_ == null)
						{
							num = 10;
							continue;
						}
						goto IL_0305;
					case 2:
						num = ((num2 == (uint)ExprUtility.Multiply((1449687789), (-2044524574))) ? 1 : 8);
						continue;
					case 16:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateChangeNextStageResp)(this)).RetInfo));
						break;
					case 28:
						((ZoneCultivateChangeNextStageResp)(this)).OtherChangeLogic = (ZoneCultivateChangeLogicMsg)(new ZoneCultivateChangeLogicMsg());
						goto IL_00b9;
					case 6:
						((ZoneCultivateChangeNextStageResp)(this)).ScheduleStage = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						num = ((num2 != (uint)66) ? 30 : 15);
						continue;
					case 17:
						if (otherChangeLogic_ == null)
						{
							num = 28;
							continue;
						}
						goto IL_00b9;
					case 10:
						((ZoneCultivateChangeNextStageResp)(this)).StoryInfo = (ZoneCultivateStoryInfoMsg)(new ZoneCultivateStoryInfoMsg());
						goto IL_0305;
					case 25:
						((ZoneCultivateChangeNextStageResp)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
						goto IL_0188;
					case 11:
						num = ((num2 <= (uint)(2107430259 ^ 0x7D9CD543)) ? 12 : 2);
						continue;
					case 5:
						{
							if (num2 != (uint)32)
							{
								goto IL_00ae;
							}
							num = 18;
							continue;
						}
						IL_00b9:
						num = 9;
						continue;
						IL_0457:
						num = 16;
						continue;
						IL_0305:
						num = 22;
						continue;
						IL_0188:
						num = 20;
						continue;
						IL_00ae:
						num = 29;
						continue;
					}
					break;
				}
			}
		}
	}
}
