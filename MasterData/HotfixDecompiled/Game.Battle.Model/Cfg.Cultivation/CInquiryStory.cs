namespace Cfg.Cultivation
{
	public sealed class CInquiryStory : IMessage<CInquiryStory>, IMessage, IEquatable<CInquiryStory>, IDeepCloneable<CInquiryStory>, IBufferMessage
	{
		private static readonly MessageParser<CInquiryStory> _parser = new MessageParser<CInquiryStory>(() => new CInquiryStory());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int ScriptIDFieldNumber = 2;

		private int scriptID_;

		public const int StoryTextIDFieldNumber = 3;

		private int storyTextID_;

		public const int UnlockTaskIDFieldNumber = 4;

		private int unlockTaskID_;

		public const int InquiryTaskTextIDFieldNumber = 5;

		private int inquiryTaskTextID_;

		public const int PreStoryIDFieldNumber = 6;

		private int preStoryID_;

		public const int IsAutoSendRewardFieldNumber = 7;

		private int isAutoSendReward_;

		public const int PreStoryStageFieldNumber = 8;

		private EScheduleStageType preStoryStage_;

		public const int StoryChapterListFieldNumber = 9;

		private static readonly FieldCodec<StoryChapterList> _repeated_storyChapterList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Xor((568831901), (568831959))), (MessageParser<Cfg.Cultivation.StoryChapterList>)(Cfg.Cultivation.StoryChapterList.Parser));

		private readonly RepeatedField<StoryChapterList> storyChapterList_ = new RepeatedField<StoryChapterList>();

		public const int InquiryRewardListFieldNumber = 10;

		private static readonly FieldCodec<InquiryRewardBase> _repeated_inquiryRewardList_codec = FieldCodec.ForMessage(((uint)82), (MessageParser<Cfg.Cultivation.InquiryRewardBase>)(Cfg.Cultivation.InquiryRewardBase.Parser));

		private readonly RepeatedField<InquiryRewardBase> inquiryRewardList_ = new RepeatedField<InquiryRewardBase>();

		public const int TimeLimitFieldNumber = 11;

		private int timeLimit_;

		public const int StartScheduleIDFieldNumber = 12;

		private int startScheduleID_;

		public const int EndScheduleIDFieldNumber = 13;

		private int endScheduleID_;

		[DebuggerNonUserCode]
		public static MessageParser<CInquiryStory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[73];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.CInquiryStory.Descriptor;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScriptID
		{
			get
			{
				return scriptID_;
			}
			set
			{
				scriptID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StoryTextID
		{
			get
			{
				return storyTextID_;
			}
			set
			{
				storyTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int UnlockTaskID
		{
			get
			{
				return unlockTaskID_;
			}
			set
			{
				unlockTaskID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InquiryTaskTextID
		{
			get
			{
				return inquiryTaskTextID_;
			}
			set
			{
				inquiryTaskTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PreStoryID
		{
			get
			{
				return preStoryID_;
			}
			set
			{
				preStoryID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IsAutoSendReward
		{
			get
			{
				return isAutoSendReward_;
			}
			set
			{
				isAutoSendReward_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EScheduleStageType PreStoryStage
		{
			get
			{
				return preStoryStage_;
			}
			set
			{
				preStoryStage_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<StoryChapterList> StoryChapterList => storyChapterList_;

		[DebuggerNonUserCode]
		public RepeatedField<InquiryRewardBase> InquiryRewardList => inquiryRewardList_;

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
		public int StartScheduleID
		{
			get
			{
				return startScheduleID_;
			}
			set
			{
				startScheduleID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int EndScheduleID
		{
			get
			{
				return endScheduleID_;
			}
			set
			{
				endScheduleID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CInquiryStory()
		{
		}

		[DebuggerNonUserCode]
		public CInquiryStory(CInquiryStory other)
			: this()
		{
			iD_ = other.iD_;
			scriptID_ = other.scriptID_;
			storyTextID_ = other.storyTextID_;
			unlockTaskID_ = other.unlockTaskID_;
			inquiryTaskTextID_ = other.inquiryTaskTextID_;
			preStoryID_ = other.preStoryID_;
			isAutoSendReward_ = other.isAutoSendReward_;
			preStoryStage_ = other.preStoryStage_;
			storyChapterList_ = ((RepeatedField<Cfg.Cultivation.StoryChapterList>)(other.storyChapterList_)).Clone();
			inquiryRewardList_ = ((RepeatedField<Cfg.Cultivation.InquiryRewardBase>)(other.inquiryRewardList_)).Clone();
			timeLimit_ = other.timeLimit_;
			startScheduleID_ = other.startScheduleID_;
			endScheduleID_ = other.endScheduleID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CInquiryStory Clone()
		{
			return new CInquiryStory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.CInquiryStory)(this)).Equals((Cfg.Cultivation.CInquiryStory)(other as CInquiryStory));
		}

		[DebuggerNonUserCode]
		public bool Equals(CInquiryStory other)
		{
			int num = ((other != null) ? 21 : 22);
			while (true)
			{
				switch (num)
				{
				case 28:
					num = ((((Cfg.Cultivation.CInquiryStory)(this)).TimeLimit != ((Cfg.Cultivation.CInquiryStory)(other)).TimeLimit) ? 3 : 2);
					break;
				case 21:
					num = ((other != this) ? 12 : 20);
					break;
				case 7:
					num = ((((Cfg.Cultivation.CInquiryStory)(this)).InquiryTaskTextID != ((Cfg.Cultivation.CInquiryStory)(other)).InquiryTaskTextID) ? 16 : 11);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Cultivation.CInquiryStory)(this)).IsAutoSendReward != ((Cfg.Cultivation.CInquiryStory)(other)).IsAutoSendReward) ? 26 : 25);
					break;
				case 17:
					num = (((RepeatedField<Cfg.Cultivation.InquiryRewardBase>)(inquiryRewardList_)).Equals((RepeatedField<Cfg.Cultivation.InquiryRewardBase>)(other.inquiryRewardList_)) ? 28 : 13);
					break;
				case 3:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 8:
					num = ((((Cfg.Cultivation.CInquiryStory)(this)).ScriptID != ((Cfg.Cultivation.CInquiryStory)(other)).ScriptID) ? 19 : 29);
					break;
				case 1:
					return (byte)(0) != 0;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
					num = ((((Cfg.Cultivation.CInquiryStory)(this)).UnlockTaskID != ((Cfg.Cultivation.CInquiryStory)(other)).UnlockTaskID) ? 0 : 7);
					break;
				case 10:
					num = ((((Cfg.Cultivation.CInquiryStory)(this)).EndScheduleID == ((Cfg.Cultivation.CInquiryStory)(other)).EndScheduleID) ? 18 : 24);
					break;
				case 2:
					num = ((((Cfg.Cultivation.CInquiryStory)(this)).StartScheduleID == ((Cfg.Cultivation.CInquiryStory)(other)).StartScheduleID) ? 10 : 27);
					break;
				case 26:
					return (byte)(0) != 0;
				case 23:
					return (byte)(0) != 0;
				case 29:
					num = ((((Cfg.Cultivation.CInquiryStory)(this)).StoryTextID != ((Cfg.Cultivation.CInquiryStory)(other)).StoryTextID) ? 1 : 14);
					break;
				case 11:
					num = ((((Cfg.Cultivation.CInquiryStory)(this)).PreStoryID == ((Cfg.Cultivation.CInquiryStory)(other)).PreStoryID) ? 4 : 6);
					break;
				case 13:
					return (byte)(0) != 0;
				case 24:
					return (byte)(0) != 0;
				case 19:
					return (byte)(0) != 0;
				case 25:
					num = ((((Cfg.Cultivation.CInquiryStory)(this)).PreStoryStage == ((Cfg.Cultivation.CInquiryStory)(other)).PreStoryStage) ? 5 : 15);
					break;
				case 27:
					return (byte)(0) != 0;
				case 20:
					return (byte)(1) != 0;
				case 16:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((!((RepeatedField<Cfg.Cultivation.StoryChapterList>)(storyChapterList_)).Equals((RepeatedField<Cfg.Cultivation.StoryChapterList>)(other.storyChapterList_))) ? 23 : 17);
					break;
				case 12:
					num = ((((Cfg.Cultivation.CInquiryStory)(this)).ID == ((Cfg.Cultivation.CInquiryStory)(other)).ID) ? 8 : 9);
					break;
				case 18:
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
				case 14:
					num2 ^= ((Cfg.Cultivation.CInquiryStory)(this)).ScriptID.GetHashCode();
					goto IL_006e;
				case 2:
					if (((Cfg.Cultivation.CInquiryStory)(this)).PreStoryID != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0101;
				case 8:
					if (((Cfg.Cultivation.CInquiryStory)(this)).ScriptID != 0)
					{
						num = 14;
						continue;
					}
					goto IL_006e;
				case 9:
					num2 ^= ((Cfg.Cultivation.CInquiryStory)(this)).TimeLimit.GetHashCode();
					goto IL_014e;
				default:
					num2 = 1;
					if (((Cfg.Cultivation.CInquiryStory)(this)).ID != 0)
					{
						num = 20;
						continue;
					}
					goto IL_0264;
				case 3:
					num2 ^= ((Cfg.Cultivation.CInquiryStory)(this)).PreStoryStage.GetHashCode();
					goto IL_0337;
				case 16:
					num2 ^= ((Cfg.Cultivation.CInquiryStory)(this)).StoryTextID.GetHashCode();
					goto IL_034d;
				case 11:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 10:
					if (((Cfg.Cultivation.CInquiryStory)(this)).PreStoryStage != EScheduleStageType.EmptyPlaceholder)
					{
						num = 3;
						continue;
					}
					goto IL_0337;
				case 19:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CInquiryStory)(this)).IsAutoSendReward.GetHashCode()));
					goto IL_0238;
				case 15:
					if (((Cfg.Cultivation.CInquiryStory)(this)).EndScheduleID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_02f4;
				case 17:
					if (((Cfg.Cultivation.CInquiryStory)(this)).UnlockTaskID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_010c;
				case 23:
					num2 ^= ((Cfg.Cultivation.CInquiryStory)(this)).StartScheduleID.GetHashCode();
					goto IL_0117;
				case 20:
					num2 ^= ((Cfg.Cultivation.CInquiryStory)(this)).ID.GetHashCode();
					goto IL_0264;
				case 18:
					num2 ^= storyChapterList_.GetHashCode();
					num2 ^= inquiryRewardList_.GetHashCode();
					if (((Cfg.Cultivation.CInquiryStory)(this)).TimeLimit != 0)
					{
						num = 9;
						continue;
					}
					goto IL_014e;
				case 13:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CInquiryStory)(this)).PreStoryID.GetHashCode()));
					goto IL_0101;
				case 7:
					num2 ^= ((Cfg.Cultivation.CInquiryStory)(this)).UnlockTaskID.GetHashCode();
					goto IL_010c;
				case 4:
					if (((Cfg.Cultivation.CInquiryStory)(this)).IsAutoSendReward != 0)
					{
						num = 19;
						continue;
					}
					goto IL_0238;
				case 6:
					num2 ^= ((Cfg.Cultivation.CInquiryStory)(this)).InquiryTaskTextID.GetHashCode();
					goto IL_03ba;
				case 22:
					if (((Cfg.Cultivation.CInquiryStory)(this)).InquiryTaskTextID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_03ba;
				case 21:
					if (((Cfg.Cultivation.CInquiryStory)(this)).StartScheduleID != 0)
					{
						num = 23;
						continue;
					}
					goto IL_0117;
				case 12:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 5:
					if (((Cfg.Cultivation.CInquiryStory)(this)).StoryTextID != 0)
					{
						num = 16;
						continue;
					}
					goto IL_034d;
				case 0:
					{
						num2 ^= ((Cfg.Cultivation.CInquiryStory)(this)).EndScheduleID.GetHashCode();
						goto IL_02f4;
					}
					IL_0101:
					num = 4;
					continue;
					IL_0264:
					num = 8;
					continue;
					IL_03ba:
					num = 2;
					continue;
					IL_014e:
					num = 21;
					continue;
					IL_0117:
					num = 15;
					continue;
					IL_010c:
					num = 22;
					continue;
					IL_02f4:
					num = 12;
					continue;
					IL_0238:
					num = 10;
					continue;
					IL_006e:
					num = 5;
					continue;
					IL_034d:
					num = 17;
					continue;
					IL_0337:
					num = 18;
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
						goto __obf_state_1036_default;
			__obf_state_1036_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CInquiryStory)(this)).ID));
				goto IL_0071;
			__obf_state_1036_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CInquiryStory)(this)).TimeLimit));
				goto IL_0486;
			__obf_state_1036_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CInquiryStory)(this)).StartScheduleID));
				goto IL_0106;
			__obf_state_1036_2:
				if (((Cfg.Cultivation.CInquiryStory)(this)).PreStoryID != 0)
				{
					goto __obf_state_1036_12;
				}
				goto IL_03cb;
			__obf_state_1036_18:
				if (((Cfg.Cultivation.CInquiryStory)(this)).UnlockTaskID != 0)
				{
					goto __obf_state_1036_7;
				}
				goto IL_013f;
			__obf_state_1036_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Cultivation.CInquiryStory)(this)).PreStoryStage));
				goto IL_00fb;
			__obf_state_1036_20:
				if (((Cfg.Cultivation.CInquiryStory)(this)).IsAutoSendReward != 0)
				{
					goto __obf_state_1036_6;
				}
				goto IL_01de;
			__obf_state_1036_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CInquiryStory)(this)).IsAutoSendReward));
				goto IL_01de;
			__obf_state_1036_0:
				if (((Cfg.Cultivation.CInquiryStory)(this)).PreStoryStage != EScheduleStageType.EmptyPlaceholder)
				{
					goto __obf_state_1036_13;
				}
				goto IL_00fb;
			__obf_state_1036_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CInquiryStory)(this)).StoryTextID));
				goto IL_0318;
			__obf_state_1036_default:
				if (((Cfg.Cultivation.CInquiryStory)(this)).ID != 0)
				{
					goto __obf_state_1036_19;
				}
				goto IL_0071;
			__obf_state_1036_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CInquiryStory)(this)).PreStoryID));
				goto IL_03cb;
			__obf_state_1036_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1036_8;
				}
				return;
			__obf_state_1036_22:
				if (((Cfg.Cultivation.CInquiryStory)(this)).ScriptID != 0)
				{
					goto __obf_state_1036_23;
				}
				goto IL_01e9;
			__obf_state_1036_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CInquiryStory)(this)).ScriptID));
				goto IL_01e9;
			__obf_state_1036_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CInquiryStory)(this)).UnlockTaskID));
				goto IL_013f;
			__obf_state_1036_8:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1036_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CInquiryStory)(this)).InquiryTaskTextID));
				goto IL_00a9;
			__obf_state_1036_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CInquiryStory)(this)).EndScheduleID));
				goto IL_00f0;
			__obf_state_1036_5:
				((RepeatedField<Cfg.Cultivation.StoryChapterList>)(storyChapterList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.StoryChapterList>)(_repeated_storyChapterList_codec));
				((RepeatedField<Cfg.Cultivation.InquiryRewardBase>)(inquiryRewardList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.InquiryRewardBase>)(_repeated_inquiryRewardList_codec));
				if (((Cfg.Cultivation.CInquiryStory)(this)).TimeLimit != 0)
				{
					goto __obf_state_1036_14;
				}
				goto IL_0486;
			__obf_state_1036_21:
				if (((Cfg.Cultivation.CInquiryStory)(this)).EndScheduleID != 0)
				{
					goto __obf_state_1036_11;
				}
				goto IL_00f0;
			__obf_state_1036_9:
				if (((Cfg.Cultivation.CInquiryStory)(this)).StoryTextID != 0)
				{
					goto __obf_state_1036_4;
				}
				goto IL_0318;
			__obf_state_1036_3:
				if (((Cfg.Cultivation.CInquiryStory)(this)).StartScheduleID != 0)
				{
					goto __obf_state_1036_15;
				}
				goto IL_0106;
			__obf_state_1036_17:
				{
					if (((Cfg.Cultivation.CInquiryStory)(this)).InquiryTaskTextID != 0)
					{
						goto __obf_state_1036_10;
					}
					goto IL_00a9;
				}
			IL_013f:
				goto __obf_state_1036_17;
			IL_0071:
				goto __obf_state_1036_22;
			IL_00f0:
				goto __obf_state_1036_1;
			IL_00a9:
				goto __obf_state_1036_2;
			IL_03cb:
				goto __obf_state_1036_20;
			IL_01e9:
				goto __obf_state_1036_9;
			IL_0106:
				goto __obf_state_1036_21;
			IL_0318:
				goto __obf_state_1036_18;
			IL_0486:
				goto __obf_state_1036_3;
			IL_01de:
				goto __obf_state_1036_0;
			IL_00fb:
				goto __obf_state_1036_5;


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
				case 7:
					num2 += ((RepeatedField<Cfg.Cultivation.StoryChapterList>)(storyChapterList_)).CalculateSize((FieldCodec<Cfg.Cultivation.StoryChapterList>)(_repeated_storyChapterList_codec));
					num2 += ((RepeatedField<Cfg.Cultivation.InquiryRewardBase>)(inquiryRewardList_)).CalculateSize((FieldCodec<Cfg.Cultivation.InquiryRewardBase>)(_repeated_inquiryRewardList_codec));
					if (((Cfg.Cultivation.CInquiryStory)(this)).TimeLimit != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0232;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Cultivation.CInquiryStory)(this)).PreStoryStage));
					goto IL_012a;
				case 17:
					if (((Cfg.Cultivation.CInquiryStory)(this)).PreStoryID != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0291;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CInquiryStory)(this)).TimeLimit));
					goto IL_0232;
				case 20:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CInquiryStory)(this)).StartScheduleID));
					goto IL_04c1;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CInquiryStory)(this)).UnlockTaskID))));
					goto IL_029c;
				case 23:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					if (((Cfg.Cultivation.CInquiryStory)(this)).UnlockTaskID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_029c;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CInquiryStory)(this)).ID));
					goto IL_0079;
				case 22:
					if (((Cfg.Cultivation.CInquiryStory)(this)).StoryTextID != 0)
					{
						num = 15;
						continue;
					}
					goto IL_024f;
				case 9:
					if (((Cfg.Cultivation.CInquiryStory)(this)).PreStoryStage != EScheduleStageType.EmptyPlaceholder)
					{
						num = 4;
						continue;
					}
					goto IL_012a;
				case 11:
					if (((Cfg.Cultivation.CInquiryStory)(this)).EndScheduleID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_025a;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Cultivation.CInquiryStory)(this)).ID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0079;
				case 13:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CInquiryStory)(this)).PreStoryID));
					goto IL_0291;
				case 21:
					if (_unknownFields != null)
					{
						num = 23;
						continue;
					}
					break;
				case 19:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CInquiryStory)(this)).IsAutoSendReward));
					goto IL_0270;
				case 18:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CInquiryStory)(this)).ScriptID))));
					goto IL_0365;
				case 14:
					if (((Cfg.Cultivation.CInquiryStory)(this)).InquiryTaskTextID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_02a7;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CInquiryStory)(this)).EndScheduleID))));
					goto IL_025a;
				case 16:
					if (((Cfg.Cultivation.CInquiryStory)(this)).IsAutoSendReward != 0)
					{
						num = 19;
						continue;
					}
					goto IL_0270;
				case 2:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CInquiryStory)(this)).InquiryTaskTextID))));
					goto IL_02a7;
				case 15:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CInquiryStory)(this)).StoryTextID));
					goto IL_024f;
				case 1:
					if (((Cfg.Cultivation.CInquiryStory)(this)).ScriptID != 0)
					{
						num = 18;
						continue;
					}
					goto IL_0365;
				case 12:
					{
						if (((Cfg.Cultivation.CInquiryStory)(this)).StartScheduleID != 0)
						{
							num = 20;
							continue;
						}
						goto IL_04c1;
					}
					IL_029c:
					num = 14;
					continue;
					IL_04c1:
					num = 11;
					continue;
					IL_02a7:
					num = 17;
					continue;
					IL_0365:
					num = 22;
					continue;
					IL_0270:
					num = 9;
					continue;
					IL_0232:
					num = 12;
					continue;
					IL_0291:
					num = 16;
					continue;
					IL_025a:
					num = 21;
					continue;
					IL_012a:
					num = 7;
					continue;
					IL_024f:
					num = 5;
					continue;
					IL_0079:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CInquiryStory other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1037_default;
			__obf_state_1037_12:
				((Cfg.Cultivation.CInquiryStory)(this)).ScriptID = (((Cfg.Cultivation.CInquiryStory)(other)).ScriptID);
				goto IL_0109;
			__obf_state_1037_16:
				((Cfg.Cultivation.CInquiryStory)(this)).PreStoryID = (((Cfg.Cultivation.CInquiryStory)(other)).PreStoryID);
				goto IL_00f3;
			__obf_state_1037_20:
				if (((Cfg.Cultivation.CInquiryStory)(other)).PreStoryID != 0)
				{
					goto __obf_state_1037_16;
				}
				goto IL_00f3;
			__obf_state_1037_4:
				if (((Cfg.Cultivation.CInquiryStory)(other)).StoryTextID != 0)
				{
					goto __obf_state_1037_19;
				}
				goto IL_038e;
			__obf_state_1037_0:
				((Cfg.Cultivation.CInquiryStory)(this)).UnlockTaskID = (((Cfg.Cultivation.CInquiryStory)(other)).UnlockTaskID);
				goto IL_0190;
			__obf_state_1037_13:
				if (((Cfg.Cultivation.CInquiryStory)(other)).IsAutoSendReward != 0)
				{
					goto __obf_state_1037_10;
				}
				goto IL_008a;
			__obf_state_1037_9:
				((Cfg.Cultivation.CInquiryStory)(this)).TimeLimit = (((Cfg.Cultivation.CInquiryStory)(other)).TimeLimit);
				goto IL_02f7;
			__obf_state_1037_18:
				if (((Cfg.Cultivation.CInquiryStory)(other)).ScriptID != 0)
				{
					goto __obf_state_1037_12;
				}
				goto IL_0109;
			__obf_state_1037_10:
				((Cfg.Cultivation.CInquiryStory)(this)).IsAutoSendReward = (((Cfg.Cultivation.CInquiryStory)(other)).IsAutoSendReward);
				goto IL_008a;
			__obf_state_1037_22:
				((Cfg.Cultivation.CInquiryStory)(this)).PreStoryStage = (Cfg.Cultivation.EScheduleStageType)((int)((Cfg.Cultivation.CInquiryStory)(other)).PreStoryStage);
				goto IL_0095;
			__obf_state_1037_default:
				if (((Cfg.Cultivation.CInquiryStory)(other)).ID != 0)
				{
					goto __obf_state_1037_7;
				}
				goto IL_011f;
			__obf_state_1037_11:
				if (((Cfg.Cultivation.CInquiryStory)(other)).PreStoryStage != EScheduleStageType.EmptyPlaceholder)
				{
					goto __obf_state_1037_22;
				}
				goto IL_0095;
			__obf_state_1037_7:
				((Cfg.Cultivation.CInquiryStory)(this)).ID = (((Cfg.Cultivation.CInquiryStory)(other)).ID);
				goto IL_011f;
			__obf_state_1037_5:
				((Cfg.Cultivation.CInquiryStory)(this)).EndScheduleID = (((Cfg.Cultivation.CInquiryStory)(other)).EndScheduleID);
				goto IL_0302;
			__obf_state_1037_17:
				if (((Cfg.Cultivation.CInquiryStory)(other)).UnlockTaskID != 0)
				{
					goto __obf_state_1037_0;
				}
				goto IL_0190;
			__obf_state_1037_1:
				((Cfg.Cultivation.CInquiryStory)(this)).StartScheduleID = (((Cfg.Cultivation.CInquiryStory)(other)).StartScheduleID);
				goto IL_016a;
			__obf_state_1037_21:
				if (((Cfg.Cultivation.CInquiryStory)(other)).StartScheduleID != 0)
				{
					goto __obf_state_1037_1;
				}
				goto IL_016a;
			__obf_state_1037_14:
				if (((Cfg.Cultivation.CInquiryStory)(other)).InquiryTaskTextID != 0)
				{
					goto __obf_state_1037_15;
				}
				goto IL_036e;
			__obf_state_1037_19:
				((Cfg.Cultivation.CInquiryStory)(this)).StoryTextID = (((Cfg.Cultivation.CInquiryStory)(other)).StoryTextID);
				goto IL_038e;
			__obf_state_1037_3:
				((RepeatedField<Cfg.Cultivation.StoryChapterList>)(storyChapterList_)).Add((IEnumerable<Cfg.Cultivation.StoryChapterList>)(other.storyChapterList_));
				((RepeatedField<Cfg.Cultivation.InquiryRewardBase>)(inquiryRewardList_)).Add((IEnumerable<Cfg.Cultivation.InquiryRewardBase>)(other.inquiryRewardList_));
				if (((Cfg.Cultivation.CInquiryStory)(other)).TimeLimit != 0)
				{
					goto __obf_state_1037_9;
				}
				goto IL_02f7;
			__obf_state_1037_15:
				((Cfg.Cultivation.CInquiryStory)(this)).InquiryTaskTextID = (((Cfg.Cultivation.CInquiryStory)(other)).InquiryTaskTextID);
				goto IL_036e;
			__obf_state_1037_8:
				if (((Cfg.Cultivation.CInquiryStory)(other)).EndScheduleID != 0)
				{
					goto __obf_state_1037_5;
				}
				goto IL_0302;
			__obf_state_1037_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0190:
				goto __obf_state_1037_14;
			IL_036e:
				goto __obf_state_1037_20;
			IL_016a:
				goto __obf_state_1037_8;
			IL_038e:
				goto __obf_state_1037_17;
			IL_0302:
				goto __obf_state_1037_2;
			IL_0109:
				goto __obf_state_1037_4;
			IL_011f:
				goto __obf_state_1037_18;
			IL_0095:
				goto __obf_state_1037_3;
			IL_02f7:
				goto __obf_state_1037_21;
			IL_00f3:
				goto __obf_state_1037_13;
			IL_008a:
				goto __obf_state_1037_11;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 28:
						if (num2 != (uint)(0x21E7AF9D ^ 568831959))
						{
							goto IL_0201;
						}
						num = 22;
						continue;
					case 15:
						((Cfg.Cultivation.CInquiryStory)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 23:
						num = ((num2 == (uint)56) ? 11 : 18);
						continue;
					default:
						num = ((num2 > (uint)(2107430259 ^ 0x7D9CD543)) ? 17 : 31);
						continue;
					case 10:
						((Cfg.Cultivation.CInquiryStory)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						num = ((num2 == (uint)82) ? 25 : 2);
						continue;
					case 8:
						num = ((num2 == (uint)(40)) ? 5 : 27);
						continue;
					case 0:
						num = ((num2 == (uint)16) ? 15 : 20);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						if (num2 == (uint)104)
						{
							num = 30;
							continue;
						}
						goto IL_0201;
					case 12:
						num = ((num2 > (uint)(88)) ? 26 : 16);
						continue;
					case 26:
						num = ((num2 != (uint)(537900291 ^ 0x200FB563)) ? 7 : 1);
						continue;
					case 30:
						((Cfg.Cultivation.CInquiryStory)(this)).EndScheduleID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						((Cfg.Cultivation.CInquiryStory)(this)).PreStoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 25:
						((RepeatedField<Cfg.Cultivation.InquiryRewardBase>)(inquiryRewardList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.InquiryRewardBase>)(_repeated_inquiryRewardList_codec));
						break;
					case 20:
						if (num2 == (uint)(24))
						{
							num = 24;
							continue;
						}
						goto IL_0201;
					case 6:
						((Cfg.Cultivation.CInquiryStory)(this)).PreStoryStage = (Cfg.Cultivation.EScheduleStageType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 31:
						num = ((num2 > (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 21 : 13);
						continue;
					case 14:
						((Cfg.Cultivation.CInquiryStory)(this)).UnlockTaskID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						num = ((num2 == (uint)8) ? 10 : 0);
						continue;
					case 29:
						((Cfg.Cultivation.CInquiryStory)(this)).TimeLimit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if (num2 == (uint)ExprUtility.Add((-1630708005), (1630708093)))
						{
							num = 29;
							continue;
						}
						goto IL_0201;
					case 22:
						((RepeatedField<Cfg.Cultivation.StoryChapterList>)(storyChapterList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.StoryChapterList>)(_repeated_storyChapterList_codec));
						break;
					case 5:
						((Cfg.Cultivation.CInquiryStory)(this)).InquiryTaskTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((Cfg.Cultivation.CInquiryStory)(this)).StartScheduleID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 9;
							continue;
						}
						return;
					case 18:
						num = ((num2 != (uint)64) ? 28 : 6);
						continue;
					case 21:
						num = ((num2 == (uint)32) ? 14 : 8);
						continue;
					case 17:
						num = ((num2 <= (uint)(0x21E7AF9D ^ 568831959)) ? 23 : 12);
						continue;
					case 11:
						((Cfg.Cultivation.CInquiryStory)(this)).IsAutoSendReward = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 24:
						((Cfg.Cultivation.CInquiryStory)(this)).StoryTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 27:
						{
							if (num2 == (uint)(2107430259 ^ 0x7D9CD543))
							{
								num = 19;
								continue;
							}
							goto IL_0201;
						}
						IL_0201:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
