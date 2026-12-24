namespace Cfg.Vtuberchallenge
{
	public sealed class ActivityMemberInfoItem : IMessage<ActivityMemberInfoItem>, IMessage, IEquatable<ActivityMemberInfoItem>, IDeepCloneable<ActivityMemberInfoItem>, IBufferMessage
	{
		private static readonly MessageParser<ActivityMemberInfoItem> _parser = new MessageParser<ActivityMemberInfoItem>(() => new ActivityMemberInfoItem());

		private UnknownFieldSet _unknownFields;

		public const int IpidFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum ipid_;

		public const int BeginTimeFieldNumber = 2;

		private long beginTime_;

		public const int EndTimeFieldNumber = 3;

		private long endTime_;

		public const int LiveUrlFieldNumber = 4;

		private string liveUrl_ = "";

		public const int QuestUrlFieldNumber = 5;

		private string questUrl_ = "";

		public const int TextIDListFieldNumber = 6;

		private static readonly FieldCodec<int> _repeated_textIDList_codec = FieldCodec.ForInt32(((uint)(50)));

		private readonly RepeatedField<int> textIDList_ = new RepeatedField<int>();

		public const int AfterQuestTextIDListFieldNumber = 7;

		private static readonly FieldCodec<int> _repeated_afterQuestTextIDList_codec = FieldCodec.ForInt32(((uint)(58)));

		private readonly RepeatedField<int> afterQuestTextIDList_ = new RepeatedField<int>();

		public const int LiveTimeTextIDFieldNumber = 8;

		private int liveTimeTextID_;

		public const int ScoreTextIDFieldNumber = 9;

		private int scoreTextID_;

		public const int TeammateTextIDFieldNumber = 10;

		private int teammateTextID_;

		public const int EntryTextIDFieldNumber = 11;

		private int entryTextID_;

		public const int OnlyoneTextIDFieldNumber = 12;

		private int onlyoneTextID_;

		public const int DefaultGloryMemoryIDFieldNumber = 13;

		private int defaultGloryMemoryID_;

		public const int DefaultChessBoardIDFieldNumber = 14;

		private int defaultChessBoardID_;

		[DebuggerNonUserCode]
		public static MessageParser<ActivityMemberInfoItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgVtuberchallengeReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ActivityMemberInfoItem.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum Ipid
		{
			get
			{
				return ipid_;
			}
			set
			{
				ipid_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long BeginTime
		{
			get
			{
				return beginTime_;
			}
			set
			{
				beginTime_ = value;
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
		public string LiveUrl
		{
			get
			{
				return liveUrl_;
			}
			set
			{
				liveUrl_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string QuestUrl
		{
			get
			{
				return questUrl_;
			}
			set
			{
				questUrl_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> TextIDList => textIDList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> AfterQuestTextIDList => afterQuestTextIDList_;

		[DebuggerNonUserCode]
		public int LiveTimeTextID
		{
			get
			{
				return liveTimeTextID_;
			}
			set
			{
				liveTimeTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScoreTextID
		{
			get
			{
				return scoreTextID_;
			}
			set
			{
				scoreTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TeammateTextID
		{
			get
			{
				return teammateTextID_;
			}
			set
			{
				teammateTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int EntryTextID
		{
			get
			{
				return entryTextID_;
			}
			set
			{
				entryTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int OnlyoneTextID
		{
			get
			{
				return onlyoneTextID_;
			}
			set
			{
				onlyoneTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DefaultGloryMemoryID
		{
			get
			{
				return defaultGloryMemoryID_;
			}
			set
			{
				defaultGloryMemoryID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DefaultChessBoardID
		{
			get
			{
				return defaultChessBoardID_;
			}
			set
			{
				defaultChessBoardID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ActivityMemberInfoItem()
		{
		}

		[DebuggerNonUserCode]
		public ActivityMemberInfoItem(ActivityMemberInfoItem other)
			: this()
		{
			ipid_ = other.ipid_;
			beginTime_ = other.beginTime_;
			endTime_ = other.endTime_;
			liveUrl_ = other.liveUrl_;
			questUrl_ = other.questUrl_;
			textIDList_ = ((RepeatedField<int>)(other.textIDList_)).Clone();
			afterQuestTextIDList_ = ((RepeatedField<int>)(other.afterQuestTextIDList_)).Clone();
			liveTimeTextID_ = other.liveTimeTextID_;
			scoreTextID_ = other.scoreTextID_;
			teammateTextID_ = other.teammateTextID_;
			entryTextID_ = other.entryTextID_;
			onlyoneTextID_ = other.onlyoneTextID_;
			defaultGloryMemoryID_ = other.defaultGloryMemoryID_;
			defaultChessBoardID_ = other.defaultChessBoardID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ActivityMemberInfoItem Clone()
		{
			return new ActivityMemberInfoItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ActivityMemberInfoItem)(this)).Equals((ActivityMemberInfoItem)(other as ActivityMemberInfoItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(ActivityMemberInfoItem other)
		{
			int num = ((other != null) ? 14 : 30);
			while (true)
			{
				switch (num)
				{
				case 26:
					return (byte)(0) != 0;
				case 8:
					return (byte)(1) != 0;
				case 18:
					num = ((((ActivityMemberInfoItem)(this)).DefaultGloryMemoryID != ((ActivityMemberInfoItem)(other)).DefaultGloryMemoryID) ? 13 : 19);
					break;
				case 19:
					num = ((((ActivityMemberInfoItem)(this)).DefaultChessBoardID == ((ActivityMemberInfoItem)(other)).DefaultChessBoardID) ? 31 : 2);
					break;
				case 20:
					num = ((((ActivityMemberInfoItem)(this)).OnlyoneTextID == ((ActivityMemberInfoItem)(other)).OnlyoneTextID) ? 18 : 11);
					break;
				case 7:
					return (byte)(0) != 0;
				case 28:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					num = ((((ActivityMemberInfoItem)(this)).LiveTimeTextID == ((ActivityMemberInfoItem)(other)).LiveTimeTextID) ? 21 : 7);
					break;
				case 25:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((((ActivityMemberInfoItem)(this)).TeammateTextID != ((ActivityMemberInfoItem)(other)).TeammateTextID) ? 25 : 23);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((!((RepeatedField<int>)(afterQuestTextIDList_)).Equals((RepeatedField<int>)(other.afterQuestTextIDList_))) ? 10 : 15);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 24:
					num = ((!(((ActivityMemberInfoItem)(this)).LiveUrl != ((ActivityMemberInfoItem)(other)).LiveUrl)) ? 5 : 26);
					break;
				default:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 0:
					num = ((((ActivityMemberInfoItem)(this)).EndTime == ((ActivityMemberInfoItem)(other)).EndTime) ? 24 : 22);
					break;
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					num = ((((ActivityMemberInfoItem)(this)).BeginTime != ((ActivityMemberInfoItem)(other)).BeginTime) ? 28 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
					num = ((other == this) ? 8 : 4);
					break;
				case 21:
					num = ((((ActivityMemberInfoItem)(this)).ScoreTextID == ((ActivityMemberInfoItem)(other)).ScoreTextID) ? 9 : 29);
					break;
				case 29:
					return (byte)(0) != 0;
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 22:
					return (byte)(0) != 0;
				case 5:
					num = ((!(((ActivityMemberInfoItem)(this)).QuestUrl != ((ActivityMemberInfoItem)(other)).QuestUrl)) ? 27 : 16);
					break;
				case 4:
					num = ((((ActivityMemberInfoItem)(this)).Ipid == ((ActivityMemberInfoItem)(other)).Ipid) ? 12 : 3);
					break;
				case 23:
					num = ((((ActivityMemberInfoItem)(this)).EntryTextID == ((ActivityMemberInfoItem)(other)).EntryTextID) ? 20 : 1);
					break;
				case 27:
					num = (((RepeatedField<int>)(textIDList_)).Equals((RepeatedField<int>)(other.textIDList_)) ? 6 : 17);
					break;
				case 31:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 11;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num2 = ExprUtility.Xor((num2), (((ActivityMemberInfoItem)(this)).Ipid.GetHashCode()));
					goto IL_030b;
				case 3:
					num2 ^= ((ActivityMemberInfoItem)(this)).DefaultChessBoardID.GetHashCode();
					goto IL_029b;
				case 17:
					num2 = ExprUtility.Xor((num2), (((ActivityMemberInfoItem)(this)).LiveTimeTextID.GetHashCode()));
					goto IL_00d8;
				case 13:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					if (((ActivityMemberInfoItem)(this)).EndTime != 0L)
					{
						num = 6;
						continue;
					}
					goto IL_026b;
				case 21:
					num2 = ExprUtility.Xor((num2), (((ActivityMemberInfoItem)(this)).OnlyoneTextID.GetHashCode()));
					goto IL_0346;
				case 0:
					if (((ActivityMemberInfoItem)(this)).EntryTextID != 0)
					{
						num = 14;
						continue;
					}
					goto IL_028f;
				case 14:
					num2 ^= ((ActivityMemberInfoItem)(this)).EntryTextID.GetHashCode();
					goto IL_028f;
				case 16:
					if (((ActivityMemberInfoItem)(this)).DefaultGloryMemoryID != 0)
					{
						num = 25;
						continue;
					}
					goto IL_01d5;
				case 25:
					num2 ^= ((ActivityMemberInfoItem)(this)).DefaultGloryMemoryID.GetHashCode();
					goto IL_01d5;
				case 1:
					if (_unknownFields != null)
					{
						num = 13;
						continue;
					}
					break;
				case 5:
					num2 ^= ((ActivityMemberInfoItem)(this)).ScoreTextID.GetHashCode();
					goto IL_045d;
				default:
					num2 = 1;
					if (((ActivityMemberInfoItem)(this)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 9;
						continue;
					}
					goto IL_030b;
				case 23:
					if (((ActivityMemberInfoItem)(this)).LiveUrl.Length != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0190;
				case 20:
					num2 = ExprUtility.Xor((num2), (textIDList_.GetHashCode()));
					num2 = ExprUtility.Xor((num2), (afterQuestTextIDList_.GetHashCode()));
					if (((ActivityMemberInfoItem)(this)).LiveTimeTextID != 0)
					{
						num = 17;
						continue;
					}
					goto IL_00d8;
				case 12:
					if (((ActivityMemberInfoItem)(this)).DefaultChessBoardID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_029b;
				case 2:
					if (((ActivityMemberInfoItem)(this)).QuestUrl.Length != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00cc;
				case 6:
					num2 = ExprUtility.Xor((num2), (((ActivityMemberInfoItem)(this)).EndTime.GetHashCode()));
					goto IL_026b;
				case 8:
					num2 ^= ((ActivityMemberInfoItem)(this)).QuestUrl.GetHashCode();
					goto IL_00cc;
				case 22:
					if (((ActivityMemberInfoItem)(this)).ScoreTextID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_045d;
				case 24:
					num2 ^= ((ActivityMemberInfoItem)(this)).TeammateTextID.GetHashCode();
					goto IL_0111;
				case 19:
					num2 ^= ((ActivityMemberInfoItem)(this)).BeginTime.GetHashCode();
					goto IL_0277;
				case 18:
					if (((ActivityMemberInfoItem)(this)).OnlyoneTextID != 0)
					{
						num = 21;
						continue;
					}
					goto IL_0346;
				case 7:
					if (((ActivityMemberInfoItem)(this)).BeginTime != 0L)
					{
						num = 19;
						continue;
					}
					goto IL_0277;
				case 15:
					if (((ActivityMemberInfoItem)(this)).TeammateTextID != 0)
					{
						num = 24;
						continue;
					}
					goto IL_0111;
				case 10:
					{
						num2 ^= ((ActivityMemberInfoItem)(this)).LiveUrl.GetHashCode();
						goto IL_0190;
					}
					IL_028f:
					num = 18;
					continue;
					IL_0346:
					num = 16;
					continue;
					IL_0277:
					num = 4;
					continue;
					IL_0111:
					num = 0;
					continue;
					IL_030b:
					num = 7;
					continue;
					IL_00cc:
					num = 20;
					continue;
					IL_026b:
					num = 23;
					continue;
					IL_0190:
					num = 2;
					continue;
					IL_00d8:
					num = 22;
					continue;
					IL_045d:
					num = 15;
					continue;
					IL_029b:
					num = 1;
					continue;
					IL_01d5:
					num = 12;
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
						goto __obf_state_20_default;
			__obf_state_20_22:
				if (((ActivityMemberInfoItem)(this)).DefaultGloryMemoryID != 0)
				{
					goto __obf_state_20_4;
				}
				goto IL_0186;
			__obf_state_20_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((ActivityMemberInfoItem)(this)).Ipid));
				goto IL_01d2;
			__obf_state_20_20:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ActivityMemberInfoItem)(this)).EndTime));
				goto IL_0360;
			__obf_state_20_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ActivityMemberInfoItem)(this)).TeammateTextID));
				goto IL_0079;
			__obf_state_20_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_20_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ActivityMemberInfoItem)(this)).LiveUrl));
				goto IL_0500;
			__obf_state_20_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ActivityMemberInfoItem)(this)).QuestUrl));
				goto IL_04ea;
			__obf_state_20_17:
				if (((ActivityMemberInfoItem)(this)).OnlyoneTextID != 0)
				{
					goto __obf_state_20_13;
				}
				goto IL_030a;
			__obf_state_20_23:
				if (((ActivityMemberInfoItem)(this)).DefaultChessBoardID != 0)
				{
					goto __obf_state_20_16;
				}
				goto IL_01dd;
			__obf_state_20_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ActivityMemberInfoItem)(this)).OnlyoneTextID));
				goto IL_030a;
			__obf_state_20_3:
				if (_unknownFields != null)
				{
					goto __obf_state_20_5;
				}
				return;
			__obf_state_20_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ActivityMemberInfoItem)(this)).ScoreTextID));
				goto IL_0165;
			__obf_state_20_9:
				if (((ActivityMemberInfoItem)(this)).ScoreTextID != 0)
				{
					goto __obf_state_20_14;
				}
				goto IL_0165;
			__obf_state_20_7:
				if (((ActivityMemberInfoItem)(this)).BeginTime != 0L)
				{
					goto __obf_state_20_10;
				}
				goto IL_0239;
			__obf_state_20_default:
				if (((ActivityMemberInfoItem)(this)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_20_25;
				}
				goto IL_01d2;
			__obf_state_20_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ActivityMemberInfoItem)(this)).BeginTime));
				goto IL_0239;
			__obf_state_20_2:
				if (((ActivityMemberInfoItem)(this)).EndTime != 0L)
				{
					goto __obf_state_20_20;
				}
				goto IL_0360;
			__obf_state_20_0:
				if (((ActivityMemberInfoItem)(this)).EntryTextID != 0)
				{
					goto __obf_state_20_12;
				}
				goto IL_00df;
			__obf_state_20_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ActivityMemberInfoItem)(this)).EntryTextID));
				goto IL_00df;
			__obf_state_20_24:
				if (((ActivityMemberInfoItem)(this)).LiveUrl.Length != 0)
				{
					goto __obf_state_20_19;
				}
				goto IL_0500;
			__obf_state_20_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ActivityMemberInfoItem)(this)).LiveTimeTextID));
				goto IL_0315;
			__obf_state_20_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(112))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ActivityMemberInfoItem)(this)).DefaultChessBoardID));
				goto IL_01dd;
			__obf_state_20_11:
				if (((ActivityMemberInfoItem)(this)).QuestUrl.Length != 0)
				{
					goto __obf_state_20_18;
				}
				goto IL_04ea;
			__obf_state_20_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ActivityMemberInfoItem)(this)).DefaultGloryMemoryID));
				goto IL_0186;
			__obf_state_20_15:
				if (((ActivityMemberInfoItem)(this)).TeammateTextID != 0)
				{
					goto __obf_state_20_8;
				}
				goto IL_0079;
			__obf_state_20_6:
				{
					((RepeatedField<int>)(textIDList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_textIDList_codec));
					((RepeatedField<int>)(afterQuestTextIDList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_afterQuestTextIDList_codec));
					if (((ActivityMemberInfoItem)(this)).LiveTimeTextID != 0)
					{
						goto __obf_state_20_21;
					}
					goto IL_0315;
				}
			IL_04ea:
				goto __obf_state_20_6;
			IL_0500:
				goto __obf_state_20_11;
			IL_0315:
				goto __obf_state_20_9;
			IL_00df:
				goto __obf_state_20_17;
			IL_0079:
				goto __obf_state_20_0;
			IL_0360:
				goto __obf_state_20_24;
			IL_0239:
				goto __obf_state_20_2;
			IL_0165:
				goto __obf_state_20_15;
			IL_01d2:
				goto __obf_state_20_7;
			IL_01dd:
				goto __obf_state_20_3;
			IL_0186:
				goto __obf_state_20_23;
			IL_030a:
				goto __obf_state_20_22;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 11;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					if (((ActivityMemberInfoItem)(this)).TeammateTextID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_055e;
				case 21:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((ActivityMemberInfoItem)(this)).QuestUrl));
					goto IL_0081;
				case 0:
					if (((ActivityMemberInfoItem)(this)).OnlyoneTextID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_035e;
				case 19:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt64Size((((ActivityMemberInfoItem)(this)).BeginTime))));
					goto IL_0353;
				case 15:
					if (((ActivityMemberInfoItem)(this)).DefaultGloryMemoryID != 0)
					{
						num = 14;
						continue;
					}
					goto IL_028f;
				case 18:
					if (_unknownFields != null)
					{
						num = 17;
						continue;
					}
					break;
				case 14:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ActivityMemberInfoItem)(this)).DefaultGloryMemoryID));
					goto IL_028f;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ActivityMemberInfoItem)(this)).TeammateTextID));
					goto IL_055e;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ActivityMemberInfoItem)(this)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 5;
						continue;
					}
					goto IL_049f;
				case 4:
					if (((ActivityMemberInfoItem)(this)).EntryTextID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_022d;
				case 23:
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(textIDList_)).CalculateSize((FieldCodec<int>)(_repeated_textIDList_codec))));
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(afterQuestTextIDList_)).CalculateSize((FieldCodec<int>)(_repeated_afterQuestTextIDList_codec))));
					if (((ActivityMemberInfoItem)(this)).LiveTimeTextID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_053e;
				case 16:
					if (((ActivityMemberInfoItem)(this)).DefaultChessBoardID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_016a;
				case 24:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt64Size((((ActivityMemberInfoItem)(this)).EndTime))))));
					goto IL_0569;
				case 7:
					if (((ActivityMemberInfoItem)(this)).LiveUrl.Length != 0)
					{
						num = 25;
						continue;
					}
					goto IL_0320;
				case 20:
					if (((ActivityMemberInfoItem)(this)).BeginTime != 0L)
					{
						num = 19;
						continue;
					}
					goto IL_0353;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((ActivityMemberInfoItem)(this)).Ipid))));
					goto IL_049f;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ActivityMemberInfoItem)(this)).DefaultChessBoardID))))));
					goto IL_016a;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ActivityMemberInfoItem)(this)).LiveTimeTextID))))));
					goto IL_053e;
				case 25:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((ActivityMemberInfoItem)(this)).LiveUrl));
					goto IL_0320;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ActivityMemberInfoItem)(this)).OnlyoneTextID))));
					goto IL_035e;
				case 10:
					if (((ActivityMemberInfoItem)(this)).ScoreTextID != 0)
					{
						num = 13;
						continue;
					}
					goto IL_00cd;
				case 22:
					if (((ActivityMemberInfoItem)(this)).EndTime != 0L)
					{
						num = 24;
						continue;
					}
					goto IL_0569;
				case 13:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ActivityMemberInfoItem)(this)).ScoreTextID))));
					goto IL_00cd;
				case 9:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ActivityMemberInfoItem)(this)).EntryTextID));
					goto IL_022d;
				case 6:
					if (((ActivityMemberInfoItem)(this)).QuestUrl.Length != 0)
					{
						num = 21;
						continue;
					}
					goto IL_0081;
				case 17:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_028f:
					num = 16;
					continue;
					IL_00cd:
					num = 12;
					continue;
					IL_0353:
					num = 22;
					continue;
					IL_0320:
					num = 6;
					continue;
					IL_0569:
					num = 7;
					continue;
					IL_016a:
					num = 18;
					continue;
					IL_055e:
					num = 4;
					continue;
					IL_053e:
					num = 10;
					continue;
					IL_035e:
					num = 15;
					continue;
					IL_022d:
					num = 0;
					continue;
					IL_049f:
					num = 20;
					continue;
					IL_0081:
					num = 23;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ActivityMemberInfoItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_21_default;
			__obf_state_21_20:
				((ActivityMemberInfoItem)(this)).ScoreTextID = (((ActivityMemberInfoItem)(other)).ScoreTextID);
				goto IL_015d;
			__obf_state_21_6:
				((ActivityMemberInfoItem)(this)).Ipid = (Cfg.IpCharacter.IPCharacterEnum)((int)((ActivityMemberInfoItem)(other)).Ipid);
				goto IL_0387;
			__obf_state_21_13:
				((ActivityMemberInfoItem)(this)).LiveTimeTextID = (((ActivityMemberInfoItem)(other)).LiveTimeTextID);
				goto IL_03c3;
			__obf_state_21_17:
				if (((ActivityMemberInfoItem)(other)).QuestUrl.Length != 0)
				{
					goto __obf_state_21_21;
				}
				goto IL_0195;
			__obf_state_21_default:
				if (((ActivityMemberInfoItem)(other)).Ipid != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_21_6;
				}
				goto IL_0387;
			__obf_state_21_2:
				((ActivityMemberInfoItem)(this)).TeammateTextID = (((ActivityMemberInfoItem)(other)).TeammateTextID);
				goto IL_010f;
			__obf_state_21_15:
				if (((ActivityMemberInfoItem)(other)).ScoreTextID != 0)
				{
					goto __obf_state_21_20;
				}
				goto IL_015d;
			__obf_state_21_11:
				((ActivityMemberInfoItem)(this)).OnlyoneTextID = (((ActivityMemberInfoItem)(other)).OnlyoneTextID);
				goto IL_00ea;
			__obf_state_21_8:
				if (((ActivityMemberInfoItem)(other)).LiveUrl.Length != 0)
				{
					goto __obf_state_21_9;
				}
				goto IL_00a9;
			__obf_state_21_14:
				if (((ActivityMemberInfoItem)(other)).DefaultChessBoardID != 0)
				{
					goto __obf_state_21_10;
				}
				goto IL_009e;
			__obf_state_21_4:
				if (((ActivityMemberInfoItem)(other)).EntryTextID != 0)
				{
					goto __obf_state_21_7;
				}
				goto IL_02e4;
			__obf_state_21_0:
				((RepeatedField<int>)(textIDList_)).Add((IEnumerable<int>)(other.textIDList_));
				((RepeatedField<int>)(afterQuestTextIDList_)).Add((IEnumerable<int>)(other.afterQuestTextIDList_));
				if (((ActivityMemberInfoItem)(other)).LiveTimeTextID != 0)
				{
					goto __obf_state_21_13;
				}
				goto IL_03c3;
			__obf_state_21_7:
				((ActivityMemberInfoItem)(this)).EntryTextID = (((ActivityMemberInfoItem)(other)).EntryTextID);
				goto IL_02e4;
			__obf_state_21_9:
				((ActivityMemberInfoItem)(this)).LiveUrl = (string)(((ActivityMemberInfoItem)(other)).LiveUrl);
				goto IL_00a9;
			__obf_state_21_24:
				if (((ActivityMemberInfoItem)(other)).OnlyoneTextID != 0)
				{
					goto __obf_state_21_11;
				}
				goto IL_00ea;
			__obf_state_21_1:
				if (((ActivityMemberInfoItem)(other)).DefaultGloryMemoryID != 0)
				{
					goto __obf_state_21_12;
				}
				goto IL_0319;
			__obf_state_21_16:
				((ActivityMemberInfoItem)(this)).EndTime = (((ActivityMemberInfoItem)(other)).EndTime);
				goto IL_01a0;
			__obf_state_21_12:
				((ActivityMemberInfoItem)(this)).DefaultGloryMemoryID = (((ActivityMemberInfoItem)(other)).DefaultGloryMemoryID);
				goto IL_0319;
			__obf_state_21_18:
				if (((ActivityMemberInfoItem)(other)).EndTime != 0L)
				{
					goto __obf_state_21_16;
				}
				goto IL_01a0;
			__obf_state_21_22:
				if (((ActivityMemberInfoItem)(other)).TeammateTextID != 0)
				{
					goto __obf_state_21_2;
				}
				goto IL_010f;
			__obf_state_21_23:
				if (((ActivityMemberInfoItem)(other)).BeginTime != 0L)
				{
					goto __obf_state_21_5;
				}
				goto IL_0356;
			__obf_state_21_10:
				((ActivityMemberInfoItem)(this)).DefaultChessBoardID = (((ActivityMemberInfoItem)(other)).DefaultChessBoardID);
				goto IL_009e;
			__obf_state_21_21:
				((ActivityMemberInfoItem)(this)).QuestUrl = (string)(((ActivityMemberInfoItem)(other)).QuestUrl);
				goto IL_0195;
			__obf_state_21_5:
				((ActivityMemberInfoItem)(this)).BeginTime = (((ActivityMemberInfoItem)(other)).BeginTime);
				goto IL_0356;
			__obf_state_21_19:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_010f:
				goto __obf_state_21_4;
			IL_0356:
				goto __obf_state_21_18;
			IL_01a0:
				goto __obf_state_21_8;
			IL_0319:
				goto __obf_state_21_14;
			IL_015d:
				goto __obf_state_21_22;
			IL_0195:
				goto __obf_state_21_0;
			IL_02e4:
				goto __obf_state_21_24;
			IL_03c3:
				goto __obf_state_21_15;
			IL_009e:
				goto __obf_state_21_19;
			IL_00a9:
				goto __obf_state_21_17;
			IL_00ea:
				goto __obf_state_21_1;
			IL_0387:
				goto __obf_state_21_23;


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
				int num = 23;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (num2 != (uint)16)
						{
							goto IL_0220;
						}
						num = 32;
						continue;
					case 25:
						if (num2 != (uint)ExprUtility.Xor((537900291), (537900387)))
						{
							goto IL_0220;
						}
						num = 2;
						continue;
					case 37:
						((ActivityMemberInfoItem)(this)).Ipid = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 7:
						num = ((num2 != (uint)8) ? 3 : 37);
						continue;
					case 28:
						if (num2 != (uint)56)
						{
							goto IL_0220;
						}
						goto IL_02b9;
					case 16:
						((ActivityMemberInfoItem)(this)).DefaultGloryMemoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((ActivityMemberInfoItem)(this)).OnlyoneTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						if (num2 != (uint)(50))
						{
							num = 28;
							continue;
						}
						goto IL_0215;
					case 27:
						num = ((num2 != (uint)(24)) ? 17 : 29);
						continue;
					default:
						num = ((num2 <= (uint)56) ? 14 : 22);
						continue;
					case 19:
						((ActivityMemberInfoItem)(this)).DefaultChessBoardID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						num = ((num2 <= (uint)(2107430259 ^ 0x7D9CD543)) ? 4 : 13);
						continue;
					case 11:
						if (num2 != (uint)ExprUtility.Multiply((-1283068237), (-1515113008)))
						{
							goto IL_0220;
						}
						num = 19;
						continue;
					case 10:
						if (num2 == (uint)64)
						{
							num = 21;
							continue;
						}
						goto IL_0220;
					case 14:
						num = ((num2 <= (uint)34) ? 8 : 9);
						continue;
					case 1:
						if (num2 == (uint)ExprUtility.Xor((2107430259), (2107430211)))
						{
							goto IL_0215;
						}
						goto IL_0220;
					case 20:
						num = ((num2 != (uint)ExprUtility.Add((-1630708005), (1630708093))) ? 25 : 12);
						continue;
					case 38:
						num = ((num2 != (uint)104) ? 11 : 16);
						continue;
					case 36:
						if (num2 == (uint)80)
						{
							num = 34;
							continue;
						}
						goto IL_0220;
					case 23:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 35;
							continue;
						}
						return;
					case 6:
						((ActivityMemberInfoItem)(this)).QuestUrl = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 24:
						num = ((num2 <= (uint)(537900291 ^ 0x200FB563)) ? 20 : 38);
						continue;
					case 15:
						num = ((num2 == (uint)72) ? 33 : 36);
						continue;
					case 29:
						((ActivityMemberInfoItem)(this)).EndTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 22:
						num = ((num2 > (uint)80) ? 24 : 18);
						continue;
					case 32:
						((ActivityMemberInfoItem)(this)).BeginTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 31:
						if (num2 != (uint)(58))
						{
							num = 10;
							continue;
						}
						goto IL_02b9;
					case 5:
						((RepeatedField<int>)(afterQuestTextIDList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_afterQuestTextIDList_codec));
						break;
					case 34:
						((ActivityMemberInfoItem)(this)).TeammateTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 21:
						((ActivityMemberInfoItem)(this)).LiveTimeTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						((ActivityMemberInfoItem)(this)).EntryTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						num = ((num2 <= (uint)16) ? 7 : 27);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 30:
						((RepeatedField<int>)(textIDList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_textIDList_codec));
						break;
					case 17:
						if (num2 == (uint)34)
						{
							num = 26;
							continue;
						}
						goto IL_0220;
					case 26:
						((ActivityMemberInfoItem)(this)).LiveUrl = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 4:
						num = ((num2 == (uint)ExprUtility.Add((-890109571), (890109613))) ? 6 : 1);
						continue;
					case 33:
						((ActivityMemberInfoItem)(this)).ScoreTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						{
							num = ((num2 > (uint)64) ? 15 : 31);
							continue;
						}
						IL_0215:
						num = 30;
						continue;
						IL_02b9:
						num = 5;
						continue;
						IL_0220:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
