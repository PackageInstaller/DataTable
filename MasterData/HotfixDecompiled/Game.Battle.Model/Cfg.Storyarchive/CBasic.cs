namespace Cfg.Storyarchive
{
	public sealed class CBasic : IMessage<CBasic>, IMessage, IEquatable<CBasic>, IDeepCloneable<CBasic>, IBufferMessage
	{
		private static readonly MessageParser<CBasic> _parser = new MessageParser<CBasic>(() => new CBasic());

		private UnknownFieldSet _unknownFields;

		public const int StoryIDFieldNumber = 1;

		private int storyID_;

		public const int IpIdsFieldNumber = 2;

		private static readonly FieldCodec<global::Cfg.IpCharacter.IPCharacterEnum> _repeated_ipIds_codec = FieldCodec.ForEnum(((uint)16), (Func<Cfg.IpCharacter.IPCharacterEnum, int>)((Func<global::Cfg.IpCharacter.IPCharacterEnum, int>)((global::Cfg.IpCharacter.IPCharacterEnum x) => (int)x)), (Func<int, Cfg.IpCharacter.IPCharacterEnum>)((Func<int, global::Cfg.IpCharacter.IPCharacterEnum>)((int x) => (global::Cfg.IpCharacter.IPCharacterEnum)x)));

		private readonly RepeatedField<global::Cfg.IpCharacter.IPCharacterEnum> ipIds_ = new RepeatedField<global::Cfg.IpCharacter.IPCharacterEnum>();

		public const int IpInTeamStatesFieldNumber = 3;

		private static readonly FieldCodec<global::Cfg.Cultivation.EFormInTeam> _repeated_ipInTeamStates_codec = FieldCodec.ForEnum(((uint)ExprUtility.Xor((-1461353317), (-1461353341))), (Func<Cfg.Cultivation.EFormInTeam, int>)((Func<global::Cfg.Cultivation.EFormInTeam, int>)((global::Cfg.Cultivation.EFormInTeam x) => (int)x)), (Func<int, Cfg.Cultivation.EFormInTeam>)((Func<int, global::Cfg.Cultivation.EFormInTeam>)((int x) => (global::Cfg.Cultivation.EFormInTeam)x)));

		private readonly RepeatedField<global::Cfg.Cultivation.EFormInTeam> ipInTeamStates_ = new RepeatedField<global::Cfg.Cultivation.EFormInTeam>();

		public const int ScriptIDFieldNumber = 4;

		private int scriptID_;

		public const int TagListFieldNumber = 5;

		private static readonly FieldCodec<TagType> _repeated_tagList_codec = FieldCodec.ForEnum(((uint)(40)), (Func<Cfg.Storyarchive.TagType, int>)((Func<TagType, int>)((TagType x) => (int)x)), (Func<int, Cfg.Storyarchive.TagType>)((Func<int, TagType>)((int x) => (TagType)x)));

		private readonly RepeatedField<TagType> tagList_ = new RepeatedField<TagType>();

		public const int UnCheckNodeReadedFieldNumber = 6;

		private bool unCheckNodeReaded_;

		public const int StoryTitleFieldNumber = 7;

		private int storyTitle_;

		public const int StoryDesFieldNumber = 8;

		private int storyDes_;

		public const int IconFieldNumber = 9;

		private string icon_ = "";

		public const int LockedTitleFieldNumber = 10;

		private int lockedTitle_;

		public const int LockedTextFieldNumber = 11;

		private int lockedText_;

		public const int SubscriptTextIDFieldNumber = 12;

		private int subscriptTextID_;

		public const int AdditionStoryIdFieldNumber = 13;

		private int additionStoryId_;

		public const int ScheduleIDFieldNumber = 14;

		private int scheduleID_;

		public const int ScheduleTypeFieldNumber = 15;

		private global::Cfg.Cultivation.EScheduleStageType scheduleType_;

		public const int RegionIDFieldNumber = 16;

		private int regionID_;

		public const int WeatherIDFieldNumber = 17;

		private int weatherID_;

		[DebuggerNonUserCode]
		public static MessageParser<CBasic> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryarchiveReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Storyarchive.CBasic.Descriptor;

		[DebuggerNonUserCode]
		public int StoryID
		{
			get
			{
				return storyID_;
			}
			set
			{
				storyID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.IpCharacter.IPCharacterEnum> IpIds => ipIds_;

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Cultivation.EFormInTeam> IpInTeamStates => ipInTeamStates_;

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
		public RepeatedField<TagType> TagList => tagList_;

		[DebuggerNonUserCode]
		public bool UnCheckNodeReaded
		{
			get
			{
				return unCheckNodeReaded_;
			}
			set
			{
				unCheckNodeReaded_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StoryTitle
		{
			get
			{
				return storyTitle_;
			}
			set
			{
				storyTitle_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StoryDes
		{
			get
			{
				return storyDes_;
			}
			set
			{
				storyDes_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Icon
		{
			get
			{
				return icon_;
			}
			set
			{
				icon_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int LockedTitle
		{
			get
			{
				return lockedTitle_;
			}
			set
			{
				lockedTitle_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LockedText
		{
			get
			{
				return lockedText_;
			}
			set
			{
				lockedText_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SubscriptTextID
		{
			get
			{
				return subscriptTextID_;
			}
			set
			{
				subscriptTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AdditionStoryId
		{
			get
			{
				return additionStoryId_;
			}
			set
			{
				additionStoryId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScheduleID
		{
			get
			{
				return scheduleID_;
			}
			set
			{
				scheduleID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.EScheduleStageType ScheduleType
		{
			get
			{
				return scheduleType_;
			}
			set
			{
				scheduleType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RegionID
		{
			get
			{
				return regionID_;
			}
			set
			{
				regionID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int WeatherID
		{
			get
			{
				return weatherID_;
			}
			set
			{
				weatherID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CBasic()
		{
		}

		[DebuggerNonUserCode]
		public CBasic(CBasic other)
			: this()
		{
			storyID_ = other.storyID_;
			ipIds_ = ((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(other.ipIds_)).Clone();
			ipInTeamStates_ = ((RepeatedField<Cfg.Cultivation.EFormInTeam>)(other.ipInTeamStates_)).Clone();
			scriptID_ = other.scriptID_;
			tagList_ = ((RepeatedField<Cfg.Storyarchive.TagType>)(other.tagList_)).Clone();
			unCheckNodeReaded_ = other.unCheckNodeReaded_;
			storyTitle_ = other.storyTitle_;
			storyDes_ = other.storyDes_;
			icon_ = other.icon_;
			lockedTitle_ = other.lockedTitle_;
			lockedText_ = other.lockedText_;
			subscriptTextID_ = other.subscriptTextID_;
			additionStoryId_ = other.additionStoryId_;
			scheduleID_ = other.scheduleID_;
			scheduleType_ = other.scheduleType_;
			regionID_ = other.regionID_;
			weatherID_ = other.weatherID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CBasic Clone()
		{
			return new CBasic(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Storyarchive.CBasic)(this)).Equals((Cfg.Storyarchive.CBasic)(other as CBasic));
		}

		[DebuggerNonUserCode]
		public bool Equals(CBasic other)
		{
			int num = ((other != null) ? 7 : 17);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((!((RepeatedField<Cfg.Cultivation.EFormInTeam>)(ipInTeamStates_)).Equals((RepeatedField<Cfg.Cultivation.EFormInTeam>)(other.ipInTeamStates_))) ? 9 : 26);
					break;
				case 16:
					return (byte)(0) != 0;
				case 8:
					num = ((((Cfg.Storyarchive.CBasic)(this)).StoryID != ((Cfg.Storyarchive.CBasic)(other)).StoryID) ? 11 : 23);
					break;
				case 32:
					return (byte)(0) != 0;
				case 37:
					return (byte)(0) != 0;
				case 19:
					return (byte)(0) != 0;
				case 36:
					num = ((((Cfg.Storyarchive.CBasic)(this)).ScheduleID != ((Cfg.Storyarchive.CBasic)(other)).ScheduleID) ? 30 : 5);
					break;
				case 23:
					num = ((!((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIds_)).Equals((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(other.ipIds_))) ? 37 : 4);
					break;
				case 11:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				case 14:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Storyarchive.CBasic)(this)).ScheduleType == ((Cfg.Storyarchive.CBasic)(other)).ScheduleType) ? 25 : 34);
					break;
				case 33:
					return (byte)(0) != 0;
				case 21:
					num = ((((Cfg.Storyarchive.CBasic)(this)).LockedText != ((Cfg.Storyarchive.CBasic)(other)).LockedText) ? 35 : 1);
					break;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 29:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((other != this) ? 8 : 20);
					break;
				case 20:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 18:
					num = ((((Cfg.Storyarchive.CBasic)(this)).StoryDes == ((Cfg.Storyarchive.CBasic)(other)).StoryDes) ? 12 : 33);
					break;
				case 2:
					num = ((((Cfg.Storyarchive.CBasic)(this)).LockedTitle == ((Cfg.Storyarchive.CBasic)(other)).LockedTitle) ? 21 : 29);
					break;
				case 28:
					return (byte)(0) != 0;
				case 34:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Storyarchive.CBasic)(this)).SubscriptTextID != ((Cfg.Storyarchive.CBasic)(other)).SubscriptTextID) ? 28 : 22);
					break;
				case 25:
					num = ((((Cfg.Storyarchive.CBasic)(this)).RegionID != ((Cfg.Storyarchive.CBasic)(other)).RegionID) ? 14 : 3);
					break;
				case 24:
					num = ((!((RepeatedField<Cfg.Storyarchive.TagType>)(tagList_)).Equals((RepeatedField<Cfg.Storyarchive.TagType>)(other.tagList_))) ? 15 : 10);
					break;
				case 6:
					num = ((((Cfg.Storyarchive.CBasic)(this)).StoryTitle != ((Cfg.Storyarchive.CBasic)(other)).StoryTitle) ? 31 : 18);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Storyarchive.CBasic)(this)).WeatherID != ((Cfg.Storyarchive.CBasic)(other)).WeatherID) ? 19 : 27);
					break;
				case 12:
					num = ((((Cfg.Storyarchive.CBasic)(this)).Icon != ((Cfg.Storyarchive.CBasic)(other)).Icon) ? 0 : 2);
					break;
				case 30:
					return (byte)(0) != 0;
				case 31:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 35:
					return (byte)(0) != 0;
				case 26:
					num = ((((Cfg.Storyarchive.CBasic)(this)).ScriptID == ((Cfg.Storyarchive.CBasic)(other)).ScriptID) ? 24 : 16);
					break;
				case 22:
					num = ((((Cfg.Storyarchive.CBasic)(this)).AdditionStoryId != ((Cfg.Storyarchive.CBasic)(other)).AdditionStoryId) ? 13 : 36);
					break;
				case 10:
					num = ((((Cfg.Storyarchive.CBasic)(this)).UnCheckNodeReaded != ((Cfg.Storyarchive.CBasic)(other)).UnCheckNodeReaded) ? 32 : 6);
					break;
				case 27:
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
				case 12:
					num2 ^= ((Cfg.Storyarchive.CBasic)(this)).Icon.GetHashCode();
					goto IL_011d;
				case 11:
					num2 = ExprUtility.Xor((num2), (((Cfg.Storyarchive.CBasic)(this)).ScheduleType.GetHashCode()));
					goto IL_01f3;
				case 2:
					num2 ^= tagList_.GetHashCode();
					if (((Cfg.Storyarchive.CBasic)(this)).UnCheckNodeReaded)
					{
						num = 18;
						continue;
					}
					goto IL_041c;
				case 27:
					num2 ^= ((Cfg.Storyarchive.CBasic)(this)).ScriptID.GetHashCode();
					goto IL_0428;
				case 22:
					if (_unknownFields != null)
					{
						num = 25;
						continue;
					}
					break;
				case 23:
					num2 = ExprUtility.Xor((num2), (((Cfg.Storyarchive.CBasic)(this)).StoryDes.GetHashCode()));
					goto IL_020b;
				case 6:
					if (((Cfg.Storyarchive.CBasic)(this)).StoryTitle != 0)
					{
						num = 20;
						continue;
					}
					goto IL_0154;
				case 24:
					num2 = ExprUtility.Xor((num2), (((Cfg.Storyarchive.CBasic)(this)).RegionID.GetHashCode()));
					goto IL_00e2;
				case 9:
					num2 = ExprUtility.Xor((num2), (((Cfg.Storyarchive.CBasic)(this)).ScheduleID.GetHashCode()));
					goto IL_03f2;
				case 25:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 17:
					if (((Cfg.Storyarchive.CBasic)(this)).LockedText != 0)
					{
						num = 4;
						continue;
					}
					goto IL_01ff;
				case 10:
					if (((Cfg.Storyarchive.CBasic)(this)).ScheduleID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_03f2;
				case 16:
					num2 ^= ((Cfg.Storyarchive.CBasic)(this)).AdditionStoryId.GetHashCode();
					goto IL_0440;
				case 28:
					num2 ^= ((Cfg.Storyarchive.CBasic)(this)).WeatherID.GetHashCode();
					goto IL_0278;
				case 14:
					if (((Cfg.Storyarchive.CBasic)(this)).LockedTitle != 0)
					{
						num = 13;
						continue;
					}
					goto IL_03fe;
				case 8:
					num2 = ExprUtility.Xor((num2), (((Cfg.Storyarchive.CBasic)(this)).StoryID.GetHashCode()));
					goto IL_04d3;
				case 1:
					if (((Cfg.Storyarchive.CBasic)(this)).StoryDes != 0)
					{
						num = 23;
						continue;
					}
					goto IL_020b;
				case 15:
					num2 ^= ipIds_.GetHashCode();
					num2 ^= ipInTeamStates_.GetHashCode();
					if (((Cfg.Storyarchive.CBasic)(this)).ScriptID != 0)
					{
						num = 27;
						continue;
					}
					goto IL_0428;
				case 29:
					if (((Cfg.Storyarchive.CBasic)(this)).Icon.Length != 0)
					{
						num = 12;
						continue;
					}
					goto IL_011d;
				case 13:
					num2 ^= ((Cfg.Storyarchive.CBasic)(this)).LockedTitle.GetHashCode();
					goto IL_03fe;
				case 26:
					if (((Cfg.Storyarchive.CBasic)(this)).WeatherID != 0)
					{
						num = 28;
						continue;
					}
					goto IL_0278;
				case 7:
					if (((Cfg.Storyarchive.CBasic)(this)).AdditionStoryId != 0)
					{
						num = 16;
						continue;
					}
					goto IL_0440;
				case 18:
					num2 ^= ((Cfg.Storyarchive.CBasic)(this)).UnCheckNodeReaded.GetHashCode();
					goto IL_041c;
				case 21:
					if (((Cfg.Storyarchive.CBasic)(this)).RegionID != 0)
					{
						num = 24;
						continue;
					}
					goto IL_00e2;
				case 19:
					if (((Cfg.Storyarchive.CBasic)(this)).ScheduleType != global::Cfg.Cultivation.EScheduleStageType.EmptyPlaceholder)
					{
						num = 11;
						continue;
					}
					goto IL_01f3;
				default:
					num2 = 1;
					if (((Cfg.Storyarchive.CBasic)(this)).StoryID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_04d3;
				case 3:
					num2 ^= ((Cfg.Storyarchive.CBasic)(this)).SubscriptTextID.GetHashCode();
					goto IL_046a;
				case 5:
					if (((Cfg.Storyarchive.CBasic)(this)).SubscriptTextID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_046a;
				case 4:
					num2 ^= ((Cfg.Storyarchive.CBasic)(this)).LockedText.GetHashCode();
					goto IL_01ff;
				case 20:
					{
						num2 ^= ((Cfg.Storyarchive.CBasic)(this)).StoryTitle.GetHashCode();
						goto IL_0154;
					}
					IL_01f3:
					num = 21;
					continue;
					IL_046a:
					num = 7;
					continue;
					IL_0154:
					num = 1;
					continue;
					IL_020b:
					num = 29;
					continue;
					IL_0428:
					num = 2;
					continue;
					IL_04d3:
					num = 15;
					continue;
					IL_011d:
					num = 14;
					continue;
					IL_03fe:
					num = 17;
					continue;
					IL_0278:
					num = 22;
					continue;
					IL_0440:
					num = 10;
					continue;
					IL_041c:
					num = 6;
					continue;
					IL_01ff:
					num = 5;
					continue;
					IL_03f2:
					num = 19;
					continue;
					IL_00e2:
					num = 26;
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
						goto __obf_state_418_default;
			__obf_state_418_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x21E7AF9D ^ 568831959))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Storyarchive.CBasic)(this)).Icon));
				goto IL_01c8;
			__obf_state_418_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyarchive.CBasic)(this)).StoryID));
				goto IL_043b;
			__obf_state_418_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyarchive.CBasic)(this)).AdditionStoryId));
				goto IL_026e;
			__obf_state_418_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((537900291), (537900387)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyarchive.CBasic)(this)).SubscriptTextID));
				goto IL_04d5;
			__obf_state_418_27:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(136))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyarchive.CBasic)(this)).WeatherID));
				goto IL_049e;
			__obf_state_418_2:
				if (_unknownFields != null)
				{
					goto __obf_state_418_3;
				}
				return;
			__obf_state_418_22:
				if (((Cfg.Storyarchive.CBasic)(this)).LockedText != 0)
				{
					goto __obf_state_418_19;
				}
				goto IL_00db;
			__obf_state_418_17:
				if (((Cfg.Storyarchive.CBasic)(this)).AdditionStoryId != 0)
				{
					goto __obf_state_418_1;
				}
				goto IL_026e;
			__obf_state_418_24:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(120))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Storyarchive.CBasic)(this)).ScheduleType));
				goto IL_00c5;
			__obf_state_418_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyarchive.CBasic)(this)).StoryDes));
				goto IL_00e6;
			__obf_state_418_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyarchive.CBasic)(this)).LockedText));
				goto IL_00db;
			__obf_state_418_21:
				((RepeatedField<Cfg.Storyarchive.TagType>)(tagList_)).WriteTo(ref output, (FieldCodec<Cfg.Storyarchive.TagType>)(_repeated_tagList_codec));
				if (((Cfg.Storyarchive.CBasic)(this)).UnCheckNodeReaded)
				{
					goto __obf_state_418_7;
				}
				goto IL_04b4;
			__obf_state_418_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Storyarchive.CBasic)(this)).UnCheckNodeReaded ? ((byte)1) : ((byte)0))) != 0);
				goto IL_04b4;
			__obf_state_418_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyarchive.CBasic)(this)).LockedTitle));
				goto IL_00ba;
			__obf_state_418_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyarchive.CBasic)(this)).ScriptID));
				goto IL_0455;
			__obf_state_418_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_418_28:
				if (((Cfg.Storyarchive.CBasic)(this)).Icon.Length != 0)
				{
					goto __obf_state_418_5;
				}
				goto IL_01c8;
			__obf_state_418_29:
				if (((Cfg.Storyarchive.CBasic)(this)).LockedTitle != 0)
				{
					goto __obf_state_418_13;
				}
				goto IL_00ba;
			__obf_state_418_11:
				if (((Cfg.Storyarchive.CBasic)(this)).RegionID != 0)
				{
					goto __obf_state_418_12;
				}
				goto IL_037d;
			__obf_state_418_16:
				((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIds_)).WriteTo(ref output, (FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_ipIds_codec));
				((RepeatedField<Cfg.Cultivation.EFormInTeam>)(ipInTeamStates_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.EFormInTeam>)(_repeated_ipInTeamStates_codec));
				if (((Cfg.Storyarchive.CBasic)(this)).ScriptID != 0)
				{
					goto __obf_state_418_6;
				}
				goto IL_0455;
			__obf_state_418_default:
				if (((Cfg.Storyarchive.CBasic)(this)).StoryID != 0)
				{
					goto __obf_state_418_23;
				}
				goto IL_043b;
			__obf_state_418_26:
				if (((Cfg.Storyarchive.CBasic)(this)).StoryTitle != 0)
				{
					goto __obf_state_418_14;
				}
				goto IL_04bf;
			__obf_state_418_8:
				if (((Cfg.Storyarchive.CBasic)(this)).StoryDes != 0)
				{
					goto __obf_state_418_9;
				}
				goto IL_00e6;
			__obf_state_418_4:
				if (((Cfg.Storyarchive.CBasic)(this)).ScheduleID != 0)
				{
					goto __obf_state_418_0;
				}
				goto IL_04ca;
			__obf_state_418_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(128))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyarchive.CBasic)(this)).RegionID));
				goto IL_037d;
			__obf_state_418_18:
				if (((Cfg.Storyarchive.CBasic)(this)).SubscriptTextID != 0)
				{
					goto __obf_state_418_15;
				}
				goto IL_04d5;
			__obf_state_418_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((-1283068237), (-1515113008)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyarchive.CBasic)(this)).ScheduleID));
				goto IL_04ca;
			__obf_state_418_25:
				if (((Cfg.Storyarchive.CBasic)(this)).WeatherID != 0)
				{
					goto __obf_state_418_27;
				}
				goto IL_049e;
			__obf_state_418_10:
				if (((Cfg.Storyarchive.CBasic)(this)).ScheduleType != global::Cfg.Cultivation.EScheduleStageType.EmptyPlaceholder)
				{
					goto __obf_state_418_24;
				}
				goto IL_00c5;
			__obf_state_418_14:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyarchive.CBasic)(this)).StoryTitle));
					goto IL_04bf;
				}
			IL_00db:
				goto __obf_state_418_18;
			IL_04ca:
				goto __obf_state_418_10;
			IL_01c8:
				goto __obf_state_418_29;
			IL_04bf:
				goto __obf_state_418_8;
			IL_049e:
				goto __obf_state_418_2;
			IL_04d5:
				goto __obf_state_418_17;
			IL_037d:
				goto __obf_state_418_25;
			IL_026e:
				goto __obf_state_418_4;
			IL_0455:
				goto __obf_state_418_21;
			IL_00ba:
				goto __obf_state_418_22;
			IL_04b4:
				goto __obf_state_418_26;
			IL_00e6:
				goto __obf_state_418_28;
			IL_00c5:
				goto __obf_state_418_11;
			IL_043b:
				goto __obf_state_418_16;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Storyarchive.CBasic)(this)).LockedTitle))));
					goto IL_0556;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 6:
					num2 += ((RepeatedField<Cfg.Storyarchive.TagType>)(tagList_)).CalculateSize((FieldCodec<Cfg.Storyarchive.TagType>)(_repeated_tagList_codec));
					if (((Cfg.Storyarchive.CBasic)(this)).UnCheckNodeReaded)
					{
						num = 23;
						continue;
					}
					goto IL_0257;
				case 9:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Storyarchive.CBasic)(this)).Icon))));
					goto IL_0501;
				case 17:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Storyarchive.CBasic)(this)).ScheduleID))));
					goto IL_04eb;
				case 22:
					num2 += ((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIds_)).CalculateSize((FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_ipIds_codec));
					num2 += ((RepeatedField<Cfg.Cultivation.EFormInTeam>)(ipInTeamStates_)).CalculateSize((FieldCodec<Cfg.Cultivation.EFormInTeam>)(_repeated_ipInTeamStates_codec));
					if (((Cfg.Storyarchive.CBasic)(this)).ScriptID != 0)
					{
						num = 12;
						continue;
					}
					goto IL_02fb;
				case 29:
					if (((Cfg.Storyarchive.CBasic)(this)).WeatherID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_04e0;
				case 11:
					if (((Cfg.Storyarchive.CBasic)(this)).LockedText != 0)
					{
						num = 28;
						continue;
					}
					goto IL_017f;
				case 1:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Storyarchive.CBasic)(this)).WeatherID));
					goto IL_04e0;
				case 25:
					if (((Cfg.Storyarchive.CBasic)(this)).LockedTitle != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0556;
				case 19:
					if (((Cfg.Storyarchive.CBasic)(this)).ScheduleID != 0)
					{
						num = 17;
						continue;
					}
					goto IL_04eb;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Storyarchive.CBasic)(this)).StoryDes));
					goto IL_0523;
				case 12:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Storyarchive.CBasic)(this)).ScriptID));
					goto IL_02fb;
				case 26:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Storyarchive.CBasic)(this)).SubscriptTextID));
					goto IL_0169;
				case 21:
					if (((Cfg.Storyarchive.CBasic)(this)).ScheduleType != global::Cfg.Cultivation.EScheduleStageType.EmptyPlaceholder)
					{
						num = 13;
						continue;
					}
					goto IL_0237;
				case 28:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Storyarchive.CBasic)(this)).LockedText))));
					goto IL_017f;
				case 14:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Storyarchive.CBasic)(this)).StoryID));
					goto IL_01c7;
				case 18:
					if (((Cfg.Storyarchive.CBasic)(this)).StoryDes != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0523;
				default:
					num2 = 0;
					if (((Cfg.Storyarchive.CBasic)(this)).StoryID != 0)
					{
						num = 14;
						continue;
					}
					goto IL_01c7;
				case 27:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Storyarchive.CBasic)(this)).AdditionStoryId))))));
					goto IL_05b4;
				case 24:
					if (((Cfg.Storyarchive.CBasic)(this)).AdditionStoryId != 0)
					{
						num = 27;
						continue;
					}
					goto IL_05b4;
				case 13:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Storyarchive.CBasic)(this)).ScheduleType))));
					goto IL_0237;
				case 8:
					if (((Cfg.Storyarchive.CBasic)(this)).SubscriptTextID != 0)
					{
						num = 26;
						continue;
					}
					goto IL_0169;
				case 3:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Storyarchive.CBasic)(this)).RegionID));
					goto IL_0121;
				case 5:
					if (((Cfg.Storyarchive.CBasic)(this)).Icon.Length != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0501;
				case 16:
					if (((Cfg.Storyarchive.CBasic)(this)).RegionID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0121;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Storyarchive.CBasic)(this)).StoryTitle));
					goto IL_04b2;
				case 20:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 15:
					if (((Cfg.Storyarchive.CBasic)(this)).StoryTitle != 0)
					{
						num = 10;
						continue;
					}
					goto IL_04b2;
				case 23:
					{
						num2 += 2;
						goto IL_0257;
					}
					IL_04e0:
					num = 20;
					continue;
					IL_04b2:
					num = 18;
					continue;
					IL_0121:
					num = 29;
					continue;
					IL_02fb:
					num = 6;
					continue;
					IL_05b4:
					num = 19;
					continue;
					IL_04eb:
					num = 21;
					continue;
					IL_01c7:
					num = 22;
					continue;
					IL_0501:
					num = 25;
					continue;
					IL_0237:
					num = 16;
					continue;
					IL_0169:
					num = 24;
					continue;
					IL_0523:
					num = 5;
					continue;
					IL_0556:
					num = 11;
					continue;
					IL_0257:
					num = 15;
					continue;
					IL_017f:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CBasic other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_419_default;
			__obf_state_419_7:
				((Cfg.Storyarchive.CBasic)(this)).RegionID = (((Cfg.Storyarchive.CBasic)(other)).RegionID);
				goto IL_030f;
			__obf_state_419_18:
				((Cfg.Storyarchive.CBasic)(this)).Icon = (string)(((Cfg.Storyarchive.CBasic)(other)).Icon);
				goto IL_016c;
			__obf_state_419_1:
				((Cfg.Storyarchive.CBasic)(this)).ScriptID = (((Cfg.Storyarchive.CBasic)(other)).ScriptID);
				goto IL_0372;
			__obf_state_419_9:
				if (((Cfg.Storyarchive.CBasic)(other)).SubscriptTextID != 0)
				{
					goto __obf_state_419_6;
				}
				goto IL_0439;
			__obf_state_419_28:
				if (((Cfg.Storyarchive.CBasic)(other)).LockedTitle != 0)
				{
					goto __obf_state_419_12;
				}
				goto IL_02d6;
			__obf_state_419_25:
				((Cfg.Storyarchive.CBasic)(this)).StoryDes = (((Cfg.Storyarchive.CBasic)(other)).StoryDes);
				goto IL_01f7;
			__obf_state_419_20:
				if (((Cfg.Storyarchive.CBasic)(other)).StoryTitle != 0)
				{
					goto __obf_state_419_11;
				}
				goto IL_0416;
			__obf_state_419_17:
				((Cfg.Storyarchive.CBasic)(this)).LockedText = (((Cfg.Storyarchive.CBasic)(other)).LockedText);
				goto IL_0202;
			__obf_state_419_4:
				if (((Cfg.Storyarchive.CBasic)(other)).ScheduleType != global::Cfg.Cultivation.EScheduleStageType.EmptyPlaceholder)
				{
					goto __obf_state_419_10;
				}
				goto IL_02e1;
			__obf_state_419_26:
				if (((Cfg.Storyarchive.CBasic)(other)).RegionID != 0)
				{
					goto __obf_state_419_7;
				}
				goto IL_030f;
			__obf_state_419_2:
				((RepeatedField<Cfg.Storyarchive.TagType>)(tagList_)).Add((IEnumerable<Cfg.Storyarchive.TagType>)(other.tagList_));
				if (((Cfg.Storyarchive.CBasic)(other)).UnCheckNodeReaded)
				{
					goto __obf_state_419_21;
				}
				goto IL_0260;
			__obf_state_419_13:
				((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIds_)).Add((IEnumerable<Cfg.IpCharacter.IPCharacterEnum>)(other.ipIds_));
				((RepeatedField<Cfg.Cultivation.EFormInTeam>)(ipInTeamStates_)).Add((IEnumerable<Cfg.Cultivation.EFormInTeam>)(other.ipInTeamStates_));
				if (((Cfg.Storyarchive.CBasic)(other)).ScriptID != 0)
				{
					goto __obf_state_419_1;
				}
				goto IL_0372;
			__obf_state_419_27:
				if (((Cfg.Storyarchive.CBasic)(other)).StoryDes != 0)
				{
					goto __obf_state_419_25;
				}
				goto IL_01f7;
			__obf_state_419_3:
				((Cfg.Storyarchive.CBasic)(this)).AdditionStoryId = (((Cfg.Storyarchive.CBasic)(other)).AdditionStoryId);
				goto IL_0111;
			__obf_state_419_5:
				((Cfg.Storyarchive.CBasic)(this)).ScheduleID = (((Cfg.Storyarchive.CBasic)(other)).ScheduleID);
				goto IL_0106;
			__obf_state_419_default:
				if (((Cfg.Storyarchive.CBasic)(other)).StoryID != 0)
				{
					goto __obf_state_419_16;
				}
				goto IL_014c;
			__obf_state_419_0:
				if (((Cfg.Storyarchive.CBasic)(other)).ScheduleID != 0)
				{
					goto __obf_state_419_5;
				}
				goto IL_0106;
			__obf_state_419_12:
				((Cfg.Storyarchive.CBasic)(this)).LockedTitle = (((Cfg.Storyarchive.CBasic)(other)).LockedTitle);
				goto IL_02d6;
			__obf_state_419_14:
				if (((Cfg.Storyarchive.CBasic)(other)).Icon.Length != 0)
				{
					goto __obf_state_419_18;
				}
				goto IL_016c;
			__obf_state_419_15:
				((Cfg.Storyarchive.CBasic)(this)).WeatherID = (((Cfg.Storyarchive.CBasic)(other)).WeatherID);
				goto IL_0476;
			__obf_state_419_10:
				((Cfg.Storyarchive.CBasic)(this)).ScheduleType = (Cfg.Cultivation.EScheduleStageType)((int)((Cfg.Storyarchive.CBasic)(other)).ScheduleType);
				goto IL_02e1;
			__obf_state_419_16:
				((Cfg.Storyarchive.CBasic)(this)).StoryID = (((Cfg.Storyarchive.CBasic)(other)).StoryID);
				goto IL_014c;
			__obf_state_419_11:
				((Cfg.Storyarchive.CBasic)(this)).StoryTitle = (((Cfg.Storyarchive.CBasic)(other)).StoryTitle);
				goto IL_0416;
			__obf_state_419_19:
				if (((Cfg.Storyarchive.CBasic)(other)).AdditionStoryId != 0)
				{
					goto __obf_state_419_3;
				}
				goto IL_0111;
			__obf_state_419_24:
				if (((Cfg.Storyarchive.CBasic)(other)).LockedText != 0)
				{
					goto __obf_state_419_17;
				}
				goto IL_0202;
			__obf_state_419_6:
				((Cfg.Storyarchive.CBasic)(this)).SubscriptTextID = (((Cfg.Storyarchive.CBasic)(other)).SubscriptTextID);
				goto IL_0439;
			__obf_state_419_21:
				((Cfg.Storyarchive.CBasic)(this)).UnCheckNodeReaded = ((((Cfg.Storyarchive.CBasic)(other)).UnCheckNodeReaded ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0260;
			__obf_state_419_22:
				if (((Cfg.Storyarchive.CBasic)(other)).WeatherID != 0)
				{
					goto __obf_state_419_15;
				}
				goto IL_0476;
			__obf_state_419_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01f7:
				goto __obf_state_419_14;
			IL_0476:
				goto __obf_state_419_8;
			IL_02d6:
				goto __obf_state_419_24;
			IL_014c:
				goto __obf_state_419_13;
			IL_0106:
				goto __obf_state_419_4;
			IL_0111:
				goto __obf_state_419_0;
			IL_030f:
				goto __obf_state_419_22;
			IL_0439:
				goto __obf_state_419_19;
			IL_0260:
				goto __obf_state_419_20;
			IL_0372:
				goto __obf_state_419_2;
			IL_02e1:
				goto __obf_state_419_26;
			IL_0202:
				goto __obf_state_419_9;
			IL_016c:
				goto __obf_state_419_28;
			IL_0416:
				goto __obf_state_419_27;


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
				int num = 40;
				while (true)
				{
					switch (num)
					{
					case 23:
						if (num2 == (uint)(26))
						{
							goto IL_0255;
						}
						goto IL_05d5;
					case 44:
						((Cfg.Storyarchive.CBasic)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((Cfg.Storyarchive.CBasic)(this)).AdditionStoryId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if (num2 != (uint)18)
						{
							num = 37;
							continue;
						}
						goto IL_016e;
					case 2:
						((Cfg.Storyarchive.CBasic)(this)).RegionID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIds_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_ipIds_codec));
						break;
					case 7:
						if (num2 == (uint)(0x21E7AF9D ^ 568831959))
						{
							num = 11;
							continue;
						}
						goto IL_05d5;
					case 42:
						((RepeatedField<Cfg.Cultivation.EFormInTeam>)(ipInTeamStates_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.EFormInTeam>)(_repeated_ipInTeamStates_codec));
						break;
					case 36:
						if (num2 != (uint)(136))
						{
							goto IL_05d5;
						}
						num = 41;
						continue;
					case 37:
						if (num2 != (uint)(24))
						{
							num = 23;
							continue;
						}
						goto IL_0255;
					case 24:
						num = ((num2 != (uint)64) ? 7 : 26);
						continue;
					case 30:
						if (num2 != (uint)(537900291 ^ 0x200FB563))
						{
							goto IL_05d5;
						}
						num = 20;
						continue;
					case 43:
						num = ((num2 <= (uint)(0x21E7AF9D ^ 568831959)) ? 24 : 45);
						continue;
					case 40:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 14;
							continue;
						}
						return;
					case 9:
						((Cfg.Storyarchive.CBasic)(this)).ScheduleID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 28:
						num = ((num2 > (uint)16) ? 0 : 17);
						continue;
					case 10:
						if (num2 != (uint)56)
						{
							goto IL_05d5;
						}
						num = 39;
						continue;
					case 38:
						num = ((num2 != (uint)32) ? 34 : 44);
						continue;
					case 13:
						num = ((num2 <= (uint)(26)) ? 28 : 1);
						continue;
					case 17:
						num = ((num2 != (uint)8) ? 25 : 6);
						continue;
					case 41:
						((Cfg.Storyarchive.CBasic)(this)).WeatherID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 26:
						((Cfg.Storyarchive.CBasic)(this)).StoryDes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						if (num2 == (uint)ExprUtility.Multiply((-1283068237), (-1515113008)))
						{
							num = 9;
							continue;
						}
						goto IL_05d5;
					case 25:
						if (num2 == (uint)16)
						{
							goto IL_016e;
						}
						goto IL_05d5;
					case 32:
						num = ((num2 == (uint)ExprUtility.Multiply((1057169443), (1866974592))) ? 2 : 36);
						continue;
					case 8:
						num = ((num2 == (uint)104) ? 5 : 12);
						continue;
					case 20:
						((Cfg.Storyarchive.CBasic)(this)).SubscriptTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 21:
						num = ((num2 != (uint)(120)) ? 32 : 29);
						continue;
					case 39:
						((Cfg.Storyarchive.CBasic)(this)).StoryTitle = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						((RepeatedField<Cfg.Storyarchive.TagType>)(tagList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Storyarchive.TagType>)(_repeated_tagList_codec));
						break;
					case 35:
						num = ((num2 <= (uint)ExprUtility.Xor((537900291), (537900387))) ? 43 : 33);
						continue;
					case 34:
						if (num2 == (uint)(40))
						{
							goto IL_058f;
						}
						goto IL_05d5;
					case 11:
						((Cfg.Storyarchive.CBasic)(this)).Icon = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					default:
						num = ((num2 <= (uint)56) ? 13 : 35);
						continue;
					case 27:
						num = ((num2 != (uint)(88)) ? 30 : 15);
						continue;
					case 16:
						if (num2 != (uint)(42))
						{
							num = 3;
							continue;
						}
						goto IL_058f;
					case 6:
						((Cfg.Storyarchive.CBasic)(this)).StoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						((Cfg.Storyarchive.CBasic)(this)).LockedText = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 33:
						num = ((num2 <= (uint)ExprUtility.Multiply((-1283068237), (-1515113008))) ? 8 : 21);
						continue;
					case 1:
						num = ((num2 <= (uint)ExprUtility.Add((878968331), (-878968291))) ? 38 : 16);
						continue;
					case 31:
						((Cfg.Storyarchive.CBasic)(this)).LockedTitle = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 != (uint)(2107430259 ^ 0x7D9CD543)) ? 10 : 22);
						continue;
					case 22:
						((Cfg.Storyarchive.CBasic)(this)).UnCheckNodeReaded = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 29:
						((Cfg.Storyarchive.CBasic)(this)).ScheduleType = (Cfg.Cultivation.EScheduleStageType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 45:
						{
							num = ((num2 == (uint)80) ? 31 : 27);
							continue;
						}
						IL_016e:
						num = 18;
						continue;
						IL_05d5:
						num = 4;
						continue;
						IL_058f:
						num = 19;
						continue;
						IL_0255:
						num = 42;
						continue;
					}
					break;
				}
			}
		}
	}
}
