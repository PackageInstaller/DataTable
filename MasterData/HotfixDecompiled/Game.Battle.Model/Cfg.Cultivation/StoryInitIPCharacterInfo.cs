namespace Cfg.Cultivation
{
	public sealed class StoryInitIPCharacterInfo : IMessage<StoryInitIPCharacterInfo>, IMessage, IEquatable<StoryInitIPCharacterInfo>, IDeepCloneable<StoryInitIPCharacterInfo>, IBufferMessage
	{
		private static readonly MessageParser<StoryInitIPCharacterInfo> _parser = new MessageParser<StoryInitIPCharacterInfo>(() => new StoryInitIPCharacterInfo());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum ipId_;

		public const int LeaderStatusIDFieldNumber = 2;

		private int leaderStatusID_;

		public const int CharacterStatusListFieldNumber = 3;

		private static readonly FieldCodec<int> _repeated_characterStatusList_codec = FieldCodec.ForInt32(((uint)(26)));

		private readonly RepeatedField<int> characterStatusList_ = new RepeatedField<int>();

		public const int AppearanceFieldNumber = 4;

		private int appearance_;

		public const int VTypeIDFieldNumber = 5;

		private int vTypeID_;

		public const int InitPressureFieldNumber = 6;

		private int initPressure_;

		public const int InitWillPowerFieldNumber = 7;

		private int initWillPower_;

		public const int InitLogicFieldNumber = 8;

		private int initLogic_;

		public const int InitPerceptionFieldNumber = 9;

		private int initPerception_;

		public const int InitSingLevelFieldNumber = 10;

		private int initSingLevel_;

		public const int InitDanceLevelFieldNumber = 11;

		private int initDanceLevel_;

		public const int InitGameLevelFieldNumber = 12;

		private int initGameLevel_;

		public const int InitTalkLevelFieldNumber = 13;

		private int initTalkLevel_;

		public const int AvailableStyleIDsFieldNumber = 14;

		private static readonly FieldCodec<int> _repeated_availableStyleIDs_codec = FieldCodec.ForInt32(((uint)ExprUtility.Add((1108619749), (-1108619635))));

		private readonly RepeatedField<int> availableStyleIDs_ = new RepeatedField<int>();

		public const int AvailableSkillIDsFieldNumber = 15;

		private static readonly FieldCodec<int> _repeated_availableSkillIDs_codec = FieldCodec.ForInt32(((uint)(122)));

		private readonly RepeatedField<int> availableSkillIDs_ = new RepeatedField<int>();

		public const int CharacterRelationListFieldNumber = 16;

		private static readonly FieldCodec<CharacterRelationInfo> _repeated_characterRelationList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Multiply((-846042475), (-2037088262))), (MessageParser<CharacterRelationInfo>)(CharacterRelationInfo.Parser));

		private readonly RepeatedField<CharacterRelationInfo> characterRelationList_ = new RepeatedField<CharacterRelationInfo>();

		public const int NumericSkillIDFieldNumber = 17;

		private int numericSkillID_;

		[DebuggerNonUserCode]
		public static MessageParser<StoryInitIPCharacterInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2121671537), (-2121671549))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => StoryInitIPCharacterInfo.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LeaderStatusID
		{
			get
			{
				return leaderStatusID_;
			}
			set
			{
				leaderStatusID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> CharacterStatusList => characterStatusList_;

		[DebuggerNonUserCode]
		public int Appearance
		{
			get
			{
				return appearance_;
			}
			set
			{
				appearance_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int VTypeID
		{
			get
			{
				return vTypeID_;
			}
			set
			{
				vTypeID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InitPressure
		{
			get
			{
				return initPressure_;
			}
			set
			{
				initPressure_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InitWillPower
		{
			get
			{
				return initWillPower_;
			}
			set
			{
				initWillPower_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InitLogic
		{
			get
			{
				return initLogic_;
			}
			set
			{
				initLogic_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InitPerception
		{
			get
			{
				return initPerception_;
			}
			set
			{
				initPerception_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InitSingLevel
		{
			get
			{
				return initSingLevel_;
			}
			set
			{
				initSingLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InitDanceLevel
		{
			get
			{
				return initDanceLevel_;
			}
			set
			{
				initDanceLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InitGameLevel
		{
			get
			{
				return initGameLevel_;
			}
			set
			{
				initGameLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InitTalkLevel
		{
			get
			{
				return initTalkLevel_;
			}
			set
			{
				initTalkLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> AvailableStyleIDs => availableStyleIDs_;

		[DebuggerNonUserCode]
		public RepeatedField<int> AvailableSkillIDs => availableSkillIDs_;

		[DebuggerNonUserCode]
		public RepeatedField<CharacterRelationInfo> CharacterRelationList => characterRelationList_;

		[DebuggerNonUserCode]
		public int NumericSkillID
		{
			get
			{
				return numericSkillID_;
			}
			set
			{
				numericSkillID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public StoryInitIPCharacterInfo()
		{
		}

		[DebuggerNonUserCode]
		public StoryInitIPCharacterInfo(StoryInitIPCharacterInfo other)
			: this()
		{
			ipId_ = other.ipId_;
			leaderStatusID_ = other.leaderStatusID_;
			characterStatusList_ = ((RepeatedField<int>)(other.characterStatusList_)).Clone();
			appearance_ = other.appearance_;
			vTypeID_ = other.vTypeID_;
			initPressure_ = other.initPressure_;
			initWillPower_ = other.initWillPower_;
			initLogic_ = other.initLogic_;
			initPerception_ = other.initPerception_;
			initSingLevel_ = other.initSingLevel_;
			initDanceLevel_ = other.initDanceLevel_;
			initGameLevel_ = other.initGameLevel_;
			initTalkLevel_ = other.initTalkLevel_;
			availableStyleIDs_ = ((RepeatedField<int>)(other.availableStyleIDs_)).Clone();
			availableSkillIDs_ = ((RepeatedField<int>)(other.availableSkillIDs_)).Clone();
			characterRelationList_ = ((RepeatedField<CharacterRelationInfo>)(other.characterRelationList_)).Clone();
			numericSkillID_ = other.numericSkillID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public StoryInitIPCharacterInfo Clone()
		{
			return new StoryInitIPCharacterInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((StoryInitIPCharacterInfo)(this)).Equals((StoryInitIPCharacterInfo)(other as StoryInitIPCharacterInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(StoryInitIPCharacterInfo other)
		{
			int num = ((other != null) ? 28 : 20);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!((RepeatedField<int>)(availableStyleIDs_)).Equals((RepeatedField<int>)(other.availableStyleIDs_))) ? 32 : 31);
					break;
				case 14:
					return (byte)(0) != 0;
				case 30:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((StoryInitIPCharacterInfo)(this)).NumericSkillID != ((StoryInitIPCharacterInfo)(other)).NumericSkillID) ? 34 : 17);
					break;
				case 36:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((((StoryInitIPCharacterInfo)(this)).VTypeID != ((StoryInitIPCharacterInfo)(other)).VTypeID) ? 5 : 18);
					break;
				case 2:
					num = ((((StoryInitIPCharacterInfo)(this)).InitTalkLevel != ((StoryInitIPCharacterInfo)(other)).InitTalkLevel) ? 24 : 1);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 26:
					return (byte)(0) != 0;
				case 29:
					num = ((((StoryInitIPCharacterInfo)(this)).InitWillPower != ((StoryInitIPCharacterInfo)(other)).InitWillPower) ? 6 : 33);
					break;
				case 6:
					return (byte)(0) != 0;
				case 33:
					num = ((((StoryInitIPCharacterInfo)(this)).InitLogic == ((StoryInitIPCharacterInfo)(other)).InitLogic) ? 35 : 23);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 28:
					num = ((other == this) ? 22 : 37);
					break;
				case 35:
					num = ((((StoryInitIPCharacterInfo)(this)).InitPerception != ((StoryInitIPCharacterInfo)(other)).InitPerception) ? 36 : 16);
					break;
				case 18:
					num = ((((StoryInitIPCharacterInfo)(this)).InitPressure == ((StoryInitIPCharacterInfo)(other)).InitPressure) ? 29 : 8);
					break;
				case 16:
					num = ((((StoryInitIPCharacterInfo)(this)).InitSingLevel == ((StoryInitIPCharacterInfo)(other)).InitSingLevel) ? 12 : 14);
					break;
				case 22:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 31:
					num = ((!((RepeatedField<int>)(availableSkillIDs_)).Equals((RepeatedField<int>)(other.availableSkillIDs_))) ? 30 : 15);
					break;
				case 23:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 21:
					return (byte)(0) != 0;
				case 25:
					num = ((((StoryInitIPCharacterInfo)(this)).Appearance == ((StoryInitIPCharacterInfo)(other)).Appearance) ? 11 : 7);
					break;
				case 19:
					num = ((((StoryInitIPCharacterInfo)(this)).InitGameLevel == ((StoryInitIPCharacterInfo)(other)).InitGameLevel) ? 2 : 26);
					break;
				case 34:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				case 9:
					num = ((!((RepeatedField<int>)(characterStatusList_)).Equals((RepeatedField<int>)(other.characterStatusList_))) ? 21 : 25);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(0) != 0;
				case 27:
					num = ((((StoryInitIPCharacterInfo)(this)).LeaderStatusID == ((StoryInitIPCharacterInfo)(other)).LeaderStatusID) ? 9 : 10);
					break;
				case 32:
					return (byte)(0) != 0;
				case 37:
					num = ((((StoryInitIPCharacterInfo)(this)).IpId != ((StoryInitIPCharacterInfo)(other)).IpId) ? 13 : 27);
					break;
				case 24:
					return (byte)(0) != 0;
				case 15:
					num = (((RepeatedField<CharacterRelationInfo>)(characterRelationList_)).Equals((RepeatedField<CharacterRelationInfo>)(other.characterRelationList_)) ? 3 : 0);
					break;
				case 5:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					num = ((((StoryInitIPCharacterInfo)(this)).InitDanceLevel != ((StoryInitIPCharacterInfo)(other)).InitDanceLevel) ? 4 : 19);
					break;
				case 17:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 18;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 ^= ((StoryInitIPCharacterInfo)(this)).InitGameLevel.GetHashCode();
					goto IL_01e3;
				case 14:
					num2 = ExprUtility.Xor((num2), (characterStatusList_.GetHashCode()));
					if (((StoryInitIPCharacterInfo)(this)).Appearance != 0)
					{
						num = 4;
						continue;
					}
					goto IL_02c6;
				case 17:
					num2 ^= availableStyleIDs_.GetHashCode();
					num2 ^= availableSkillIDs_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (characterRelationList_.GetHashCode()));
					if (((StoryInitIPCharacterInfo)(this)).NumericSkillID != 0)
					{
						num = 12;
						continue;
					}
					goto IL_03b1;
				case 10:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 4:
					num2 ^= ((StoryInitIPCharacterInfo)(this)).Appearance.GetHashCode();
					goto IL_02c6;
				case 5:
					if (((StoryInitIPCharacterInfo)(this)).InitDanceLevel != 0)
					{
						num = 11;
						continue;
					}
					goto IL_024e;
				case 24:
					if (((StoryInitIPCharacterInfo)(this)).LeaderStatusID != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0243;
				case 15:
					num2 ^= ((StoryInitIPCharacterInfo)(this)).LeaderStatusID.GetHashCode();
					goto IL_0243;
				case 3:
					if (((StoryInitIPCharacterInfo)(this)).InitGameLevel != 0)
					{
						num = 0;
						continue;
					}
					goto IL_01e3;
				case 21:
					if (((StoryInitIPCharacterInfo)(this)).VTypeID != 0)
					{
						num = 27;
						continue;
					}
					goto IL_01cd;
				case 25:
					num2 ^= ((StoryInitIPCharacterInfo)(this)).InitTalkLevel.GetHashCode();
					goto IL_03ef;
				case 2:
					if (((StoryInitIPCharacterInfo)(this)).InitPressure != 0)
					{
						num = 19;
						continue;
					}
					goto IL_01c2;
				case 16:
					num2 ^= ((StoryInitIPCharacterInfo)(this)).IpId.GetHashCode();
					goto IL_02d1;
				case 27:
					num2 = ExprUtility.Xor((num2), (((StoryInitIPCharacterInfo)(this)).VTypeID.GetHashCode()));
					goto IL_01cd;
				case 12:
					num2 = ExprUtility.Xor((num2), (((StoryInitIPCharacterInfo)(this)).NumericSkillID.GetHashCode()));
					goto IL_03b1;
				case 23:
					num2 ^= ((StoryInitIPCharacterInfo)(this)).InitSingLevel.GetHashCode();
					goto IL_01ee;
				case 7:
					if (((StoryInitIPCharacterInfo)(this)).InitLogic != 0)
					{
						num = 20;
						continue;
					}
					goto IL_0405;
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 9:
					if (((StoryInitIPCharacterInfo)(this)).InitTalkLevel != 0)
					{
						num = 25;
						continue;
					}
					goto IL_03ef;
				case 26:
					if (((StoryInitIPCharacterInfo)(this)).InitWillPower != 0)
					{
						num = 22;
						continue;
					}
					goto IL_0380;
				case 11:
					num2 ^= ((StoryInitIPCharacterInfo)(this)).InitDanceLevel.GetHashCode();
					goto IL_024e;
				case 1:
					num2 ^= ((StoryInitIPCharacterInfo)(this)).InitPerception.GetHashCode();
					goto IL_0191;
				case 20:
					num2 ^= ((StoryInitIPCharacterInfo)(this)).InitLogic.GetHashCode();
					goto IL_0405;
				default:
					num2 = 1;
					if (((StoryInitIPCharacterInfo)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 16;
						continue;
					}
					goto IL_02d1;
				case 8:
					if (((StoryInitIPCharacterInfo)(this)).InitSingLevel != 0)
					{
						num = 23;
						continue;
					}
					goto IL_01ee;
				case 22:
					num2 ^= ((StoryInitIPCharacterInfo)(this)).InitWillPower.GetHashCode();
					goto IL_0380;
				case 13:
					if (((StoryInitIPCharacterInfo)(this)).InitPerception != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0191;
				case 19:
					{
						num2 ^= ((StoryInitIPCharacterInfo)(this)).InitPressure.GetHashCode();
						goto IL_01c2;
					}
					IL_01e3:
					num = 9;
					continue;
					IL_024e:
					num = 3;
					continue;
					IL_0191:
					num = 8;
					continue;
					IL_0380:
					num = 7;
					continue;
					IL_02c6:
					num = 21;
					continue;
					IL_0405:
					num = 13;
					continue;
					IL_01ee:
					num = 5;
					continue;
					IL_02d1:
					num = 24;
					continue;
					IL_01c2:
					num = 26;
					continue;
					IL_03ef:
					num = 17;
					continue;
					IL_01cd:
					num = 2;
					continue;
					IL_03b1:
					num = 10;
					continue;
					IL_0243:
					num = 14;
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
						goto __obf_state_925_default;
			__obf_state_925_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((StoryInitIPCharacterInfo)(this)).InitTalkLevel));
				goto IL_055b;
			__obf_state_925_27:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((StoryInitIPCharacterInfo)(this)).InitPerception));
				goto IL_01ba;
			__obf_state_925_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((StoryInitIPCharacterInfo)(this)).InitPressure));
				goto IL_03d5;
			__obf_state_925_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_925_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((StoryInitIPCharacterInfo)(this)).InitGameLevel));
				goto IL_047a;
			__obf_state_925_1:
				((RepeatedField<int>)(characterStatusList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_characterStatusList_codec));
				if (((StoryInitIPCharacterInfo)(this)).Appearance != 0)
				{
					goto __obf_state_925_19;
				}
				goto IL_03e0;
			__obf_state_925_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((StoryInitIPCharacterInfo)(this)).Appearance));
				goto IL_03e0;
			__obf_state_925_5:
				if (((StoryInitIPCharacterInfo)(this)).InitWillPower != 0)
				{
					goto __obf_state_925_14;
				}
				goto IL_0278;
			__obf_state_925_17:
				if (((StoryInitIPCharacterInfo)(this)).InitLogic != 0)
				{
					goto __obf_state_925_8;
				}
				goto IL_031c;
			__obf_state_925_4:
				if (((StoryInitIPCharacterInfo)(this)).InitGameLevel != 0)
				{
					goto __obf_state_925_16;
				}
				goto IL_047a;
			__obf_state_925_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((StoryInitIPCharacterInfo)(this)).InitSingLevel));
				goto IL_02f1;
			__obf_state_925_12:
				if (((StoryInitIPCharacterInfo)(this)).InitTalkLevel != 0)
				{
					goto __obf_state_925_3;
				}
				goto IL_055b;
			__obf_state_925_default:
				if (((StoryInitIPCharacterInfo)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_925_0;
				}
				goto IL_03ca;
			__obf_state_925_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((StoryInitIPCharacterInfo)(this)).LeaderStatusID));
				goto IL_0566;
			__obf_state_925_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((StoryInitIPCharacterInfo)(this)).InitLogic));
				goto IL_031c;
			__obf_state_925_26:
				if (_unknownFields != null)
				{
					goto __obf_state_925_2;
				}
				return;
			__obf_state_925_21:
				if (((StoryInitIPCharacterInfo)(this)).VTypeID != 0)
				{
					goto __obf_state_925_25;
				}
				goto IL_0485;
			__obf_state_925_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((StoryInitIPCharacterInfo)(this)).InitWillPower));
				goto IL_0278;
			__obf_state_925_6:
				if (((StoryInitIPCharacterInfo)(this)).InitPressure != 0)
				{
					goto __obf_state_925_11;
				}
				goto IL_03d5;
			__obf_state_925_24:
				if (((StoryInitIPCharacterInfo)(this)).InitDanceLevel != 0)
				{
					goto __obf_state_925_9;
				}
				goto IL_0352;
			__obf_state_925_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((StoryInitIPCharacterInfo)(this)).IpId));
				goto IL_03ca;
			__obf_state_925_22:
				if (((StoryInitIPCharacterInfo)(this)).InitPerception != 0)
				{
					goto __obf_state_925_27;
				}
				goto IL_01ba;
			__obf_state_925_20:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(136))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((StoryInitIPCharacterInfo)(this)).NumericSkillID));
				goto IL_02d6;
			__obf_state_925_13:
				if (((StoryInitIPCharacterInfo)(this)).InitSingLevel != 0)
				{
					goto __obf_state_925_23;
				}
				goto IL_02f1;
			__obf_state_925_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((StoryInitIPCharacterInfo)(this)).VTypeID));
				goto IL_0485;
			__obf_state_925_7:
				if (((StoryInitIPCharacterInfo)(this)).LeaderStatusID != 0)
				{
					goto __obf_state_925_15;
				}
				goto IL_0566;
			__obf_state_925_18:
				((RepeatedField<int>)(availableStyleIDs_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_availableStyleIDs_codec));
				((RepeatedField<int>)(availableSkillIDs_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_availableSkillIDs_codec));
				((RepeatedField<CharacterRelationInfo>)(characterRelationList_)).WriteTo(ref output, (FieldCodec<CharacterRelationInfo>)(_repeated_characterRelationList_codec));
				if (((StoryInitIPCharacterInfo)(this)).NumericSkillID != 0)
				{
					goto __obf_state_925_20;
				}
				goto IL_02d6;
			__obf_state_925_9:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((StoryInitIPCharacterInfo)(this)).InitDanceLevel));
					goto IL_0352;
				}
			IL_0278:
				goto __obf_state_925_17;
			IL_02d6:
				goto __obf_state_925_26;
			IL_055b:
				goto __obf_state_925_18;
			IL_03e0:
				goto __obf_state_925_21;
			IL_0352:
				goto __obf_state_925_4;
			IL_047a:
				goto __obf_state_925_12;
			IL_0485:
				goto __obf_state_925_6;
			IL_0566:
				goto __obf_state_925_1;
			IL_03ca:
				goto __obf_state_925_7;
			IL_03d5:
				goto __obf_state_925_5;
			IL_02f1:
				goto __obf_state_925_24;
			IL_01ba:
				goto __obf_state_925_13;
			IL_031c:
				goto __obf_state_925_22;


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
				case 12:
					if (((StoryInitIPCharacterInfo)(this)).InitPerception != 0)
					{
						num = 15;
						continue;
					}
					goto IL_03a8;
				case 14:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 9:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 16:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((StoryInitIPCharacterInfo)(this)).InitSingLevel))))));
					goto IL_05c5;
				case 26:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((StoryInitIPCharacterInfo)(this)).LeaderStatusID))));
					goto IL_043d;
				case 21:
					num2 += ((RepeatedField<int>)(characterStatusList_)).CalculateSize((FieldCodec<int>)(_repeated_characterStatusList_codec));
					if (((StoryInitIPCharacterInfo)(this)).Appearance != 0)
					{
						num = 25;
						continue;
					}
					goto IL_021d;
				case 27:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((StoryInitIPCharacterInfo)(this)).InitTalkLevel))));
					goto IL_048f;
				case 10:
					if (((StoryInitIPCharacterInfo)(this)).InitTalkLevel != 0)
					{
						num = 27;
						continue;
					}
					goto IL_048f;
				case 24:
					if (((StoryInitIPCharacterInfo)(this)).VTypeID != 0)
					{
						num = 22;
						continue;
					}
					goto IL_0102;
				case 3:
					if (((StoryInitIPCharacterInfo)(this)).InitSingLevel != 0)
					{
						num = 16;
						continue;
					}
					goto IL_05c5;
				case 6:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((StoryInitIPCharacterInfo)(this)).InitGameLevel))));
					goto IL_0534;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((StoryInitIPCharacterInfo)(this)).InitWillPower))));
					goto IL_03c9;
				case 2:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((StoryInitIPCharacterInfo)(this)).NumericSkillID));
					goto IL_031e;
				default:
					num2 = 0;
					if (((StoryInitIPCharacterInfo)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 18;
						continue;
					}
					goto IL_05ba;
				case 15:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((StoryInitIPCharacterInfo)(this)).InitPerception))));
					goto IL_03a8;
				case 23:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((StoryInitIPCharacterInfo)(this)).InitLogic));
					goto IL_03be;
				case 13:
					if (((StoryInitIPCharacterInfo)(this)).InitGameLevel != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0534;
				case 25:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((StoryInitIPCharacterInfo)(this)).Appearance))))));
					goto IL_021d;
				case 18:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((StoryInitIPCharacterInfo)(this)).IpId))));
					goto IL_05ba;
				case 1:
					if (((StoryInitIPCharacterInfo)(this)).InitLogic != 0)
					{
						num = 23;
						continue;
					}
					goto IL_03be;
				case 19:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((StoryInitIPCharacterInfo)(this)).InitPressure));
					goto IL_03df;
				case 7:
					num2 += ((RepeatedField<int>)(availableStyleIDs_)).CalculateSize((FieldCodec<int>)(_repeated_availableStyleIDs_codec));
					num2 += ((RepeatedField<int>)(availableSkillIDs_)).CalculateSize((FieldCodec<int>)(_repeated_availableSkillIDs_codec));
					num2 += ((RepeatedField<CharacterRelationInfo>)(characterRelationList_)).CalculateSize((FieldCodec<CharacterRelationInfo>)(_repeated_characterRelationList_codec));
					if (((StoryInitIPCharacterInfo)(this)).NumericSkillID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_031e;
				case 20:
					if (((StoryInitIPCharacterInfo)(this)).InitWillPower != 0)
					{
						num = 5;
						continue;
					}
					goto IL_03c9;
				case 0:
					if (((StoryInitIPCharacterInfo)(this)).InitDanceLevel != 0)
					{
						num = 11;
						continue;
					}
					goto IL_015e;
				case 11:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((StoryInitIPCharacterInfo)(this)).InitDanceLevel))));
					goto IL_015e;
				case 8:
					if (((StoryInitIPCharacterInfo)(this)).LeaderStatusID != 0)
					{
						num = 26;
						continue;
					}
					goto IL_043d;
				case 22:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((StoryInitIPCharacterInfo)(this)).VTypeID));
					goto IL_0102;
				case 4:
					{
						if (((StoryInitIPCharacterInfo)(this)).InitPressure != 0)
						{
							num = 19;
							continue;
						}
						goto IL_03df;
					}
					IL_048f:
					num = 7;
					continue;
					IL_015e:
					num = 13;
					continue;
					IL_021d:
					num = 24;
					continue;
					IL_03df:
					num = 20;
					continue;
					IL_043d:
					num = 21;
					continue;
					IL_03be:
					num = 12;
					continue;
					IL_05c5:
					num = 0;
					continue;
					IL_05ba:
					num = 8;
					continue;
					IL_031e:
					num = 14;
					continue;
					IL_03c9:
					num = 1;
					continue;
					IL_0534:
					num = 10;
					continue;
					IL_0102:
					num = 4;
					continue;
					IL_03a8:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(StoryInitIPCharacterInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_926_default;
			__obf_state_926_7:
				if (((StoryInitIPCharacterInfo)(other)).InitTalkLevel != 0)
				{
					goto __obf_state_926_24;
				}
				goto IL_045f;
			__obf_state_926_5:
				if (((StoryInitIPCharacterInfo)(other)).LeaderStatusID != 0)
				{
					goto __obf_state_926_8;
				}
				goto IL_03b8;
			__obf_state_926_8:
				((StoryInitIPCharacterInfo)(this)).LeaderStatusID = (((StoryInitIPCharacterInfo)(other)).LeaderStatusID);
				goto IL_03b8;
			__obf_state_926_19:
				if (((StoryInitIPCharacterInfo)(other)).InitLogic != 0)
				{
					goto __obf_state_926_16;
				}
				goto IL_02c1;
			__obf_state_926_0:
				if (((StoryInitIPCharacterInfo)(other)).InitPressure != 0)
				{
					goto __obf_state_926_17;
				}
				goto IL_0152;
			__obf_state_926_15:
				if (((StoryInitIPCharacterInfo)(other)).InitWillPower != 0)
				{
					goto __obf_state_926_13;
				}
				goto IL_0339;
			__obf_state_926_2:
				if (((StoryInitIPCharacterInfo)(other)).InitGameLevel != 0)
				{
					goto __obf_state_926_23;
				}
				goto IL_0220;
			__obf_state_926_23:
				((StoryInitIPCharacterInfo)(this)).InitGameLevel = (((StoryInitIPCharacterInfo)(other)).InitGameLevel);
				goto IL_0220;
			__obf_state_926_4:
				((StoryInitIPCharacterInfo)(this)).InitSingLevel = (((StoryInitIPCharacterInfo)(other)).InitSingLevel);
				goto IL_0433;
			__obf_state_926_22:
				((RepeatedField<int>)(availableStyleIDs_)).Add((IEnumerable<int>)(other.availableStyleIDs_));
				((RepeatedField<int>)(availableSkillIDs_)).Add((IEnumerable<int>)(other.availableSkillIDs_));
				((RepeatedField<CharacterRelationInfo>)(characterRelationList_)).Add((IEnumerable<CharacterRelationInfo>)(other.characterRelationList_));
				if (((StoryInitIPCharacterInfo)(other)).NumericSkillID != 0)
				{
					goto __obf_state_926_10;
				}
				goto IL_0454;
			__obf_state_926_1:
				if (((StoryInitIPCharacterInfo)(other)).InitDanceLevel != 0)
				{
					goto __obf_state_926_11;
				}
				goto IL_0097;
			__obf_state_926_26:
				((StoryInitIPCharacterInfo)(this)).VTypeID = (((StoryInitIPCharacterInfo)(other)).VTypeID);
				goto IL_032e;
			__obf_state_926_20:
				if (((StoryInitIPCharacterInfo)(other)).InitSingLevel != 0)
				{
					goto __obf_state_926_4;
				}
				goto IL_0433;
			__obf_state_926_21:
				((StoryInitIPCharacterInfo)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((StoryInitIPCharacterInfo)(other)).IpId);
				goto IL_0416;
			__obf_state_926_24:
				((StoryInitIPCharacterInfo)(this)).InitTalkLevel = (((StoryInitIPCharacterInfo)(other)).InitTalkLevel);
				goto IL_045f;
			__obf_state_926_25:
				((StoryInitIPCharacterInfo)(this)).InitPerception = (((StoryInitIPCharacterInfo)(other)).InitPerception);
				goto IL_028c;
			__obf_state_926_14:
				if (((StoryInitIPCharacterInfo)(other)).VTypeID != 0)
				{
					goto __obf_state_926_26;
				}
				goto IL_032e;
			__obf_state_926_11:
				((StoryInitIPCharacterInfo)(this)).InitDanceLevel = (((StoryInitIPCharacterInfo)(other)).InitDanceLevel);
				goto IL_0097;
			__obf_state_926_6:
				((StoryInitIPCharacterInfo)(this)).Appearance = (((StoryInitIPCharacterInfo)(other)).Appearance);
				goto IL_0178;
			__obf_state_926_13:
				((StoryInitIPCharacterInfo)(this)).InitWillPower = (((StoryInitIPCharacterInfo)(other)).InitWillPower);
				goto IL_0339;
			__obf_state_926_16:
				((StoryInitIPCharacterInfo)(this)).InitLogic = (((StoryInitIPCharacterInfo)(other)).InitLogic);
				goto IL_02c1;
			__obf_state_926_10:
				((StoryInitIPCharacterInfo)(this)).NumericSkillID = (((StoryInitIPCharacterInfo)(other)).NumericSkillID);
				goto IL_0454;
			__obf_state_926_17:
				((StoryInitIPCharacterInfo)(this)).InitPressure = (((StoryInitIPCharacterInfo)(other)).InitPressure);
				goto IL_0152;
			__obf_state_926_3:
				if (((StoryInitIPCharacterInfo)(other)).InitPerception != 0)
				{
					goto __obf_state_926_25;
				}
				goto IL_028c;
			__obf_state_926_12:
				((RepeatedField<int>)(characterStatusList_)).Add((IEnumerable<int>)(other.characterStatusList_));
				if (((StoryInitIPCharacterInfo)(other)).Appearance != 0)
				{
					goto __obf_state_926_6;
				}
				goto IL_0178;
			__obf_state_926_default:
				if (((StoryInitIPCharacterInfo)(other)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_926_21;
				}
				goto IL_0416;
			__obf_state_926_9:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_03b8:
				goto __obf_state_926_12;
			IL_0152:
				goto __obf_state_926_15;
			IL_0178:
				goto __obf_state_926_14;
			IL_028c:
				goto __obf_state_926_20;
			IL_0416:
				goto __obf_state_926_5;
			IL_032e:
				goto __obf_state_926_0;
			IL_02c1:
				goto __obf_state_926_3;
			IL_0097:
				goto __obf_state_926_2;
			IL_0454:
				goto __obf_state_926_9;
			IL_0433:
				goto __obf_state_926_1;
			IL_0220:
				goto __obf_state_926_7;
			IL_045f:
				goto __obf_state_926_22;
			IL_0339:
				goto __obf_state_926_19;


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
				int num = 19;
				while (true)
				{
					switch (num)
					{
					case 43:
						if (num2 != (uint)16)
						{
							goto IL_057c;
						}
						num = 22;
						continue;
					case 30:
						num = ((num2 != (uint)ExprUtility.Multiply((-846042475), (-2037088262))) ? 9 : 33);
						continue;
					case 15:
						((StoryInitIPCharacterInfo)(this)).InitPerception = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 37:
						num = ((num2 <= (uint)(120)) ? 6 : 3);
						continue;
					case 22:
						((StoryInitIPCharacterInfo)(this)).LeaderStatusID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if (num2 != (uint)(122))
						{
							num = 30;
							continue;
						}
						goto IL_0587;
					case 31:
						((StoryInitIPCharacterInfo)(this)).VTypeID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						if (num2 != (uint)(88))
						{
							goto IL_057c;
						}
						num = 24;
						continue;
					case 33:
						((RepeatedField<CharacterRelationInfo>)(characterRelationList_)).AddEntriesFrom(ref input, (FieldCodec<CharacterRelationInfo>)(_repeated_characterRelationList_codec));
						break;
					case 40:
						num = ((num2 <= (uint)32) ? 14 : 34);
						continue;
					case 1:
						num = ((num2 > (uint)(88)) ? 18 : 23);
						continue;
					case 20:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_057c;
						}
						num = 35;
						continue;
					case 44:
						if (num2 != (uint)(26))
						{
							num = 11;
							continue;
						}
						goto IL_0201;
					case 38:
						((StoryInitIPCharacterInfo)(this)).NumericSkillID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 35:
						((StoryInitIPCharacterInfo)(this)).InitPressure = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if (num2 != (uint)(112))
						{
							goto IL_057c;
						}
						goto IL_0656;
					case 9:
						if (num2 != (uint)(136))
						{
							goto IL_057c;
						}
						num = 38;
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 29:
						num = ((num2 == (uint)56) ? 27 : 17);
						continue;
					case 25:
						((StoryInitIPCharacterInfo)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 11:
						if (num2 != (uint)32)
						{
							goto IL_057c;
						}
						num = 2;
						continue;
					case 21:
						if (num2 != (uint)72)
						{
							goto IL_057c;
						}
						num = 15;
						continue;
					case 19:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 13;
						continue;
					case 6:
						if (num2 != (uint)(114))
						{
							num = 16;
							continue;
						}
						goto IL_0656;
					case 36:
						((RepeatedField<int>)(availableStyleIDs_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_availableStyleIDs_codec));
						break;
					case 8:
						((StoryInitIPCharacterInfo)(this)).InitSingLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 28:
						((RepeatedField<int>)(availableSkillIDs_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_availableSkillIDs_codec));
						break;
					default:
						num = ((num2 > (uint)72) ? 41 : 40);
						continue;
					case 23:
						num = ((num2 != (uint)80) ? 10 : 8);
						continue;
					case 2:
						((StoryInitIPCharacterInfo)(this)).Appearance = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 34:
						num = ((num2 <= (uint)(2107430259 ^ 0x7D9CD543)) ? 12 : 29);
						continue;
					case 17:
						num = ((num2 == (uint)64) ? 7 : 21);
						continue;
					case 24:
						((StoryInitIPCharacterInfo)(this)).InitDanceLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						num = ((num2 > (uint)16) ? 39 : 45);
						continue;
					case 16:
						if (num2 != (uint)ExprUtility.Add((-171522565), (171522685)))
						{
							goto IL_057c;
						}
						goto IL_0587;
					case 41:
						num = ((num2 > (uint)(112)) ? 37 : 1);
						continue;
					case 18:
						num = ((num2 == (uint)(537900291 ^ 0x200FB563)) ? 26 : 0);
						continue;
					case 45:
						num = ((num2 == (uint)8) ? 25 : 43);
						continue;
					case 0:
						num = ((num2 == (uint)104) ? 32 : 4);
						continue;
					case 12:
						num = ((num2 != (uint)(40)) ? 20 : 31);
						continue;
					case 27:
						((StoryInitIPCharacterInfo)(this)).InitWillPower = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 39:
						if (num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							num = 44;
							continue;
						}
						goto IL_0201;
					case 32:
						((StoryInitIPCharacterInfo)(this)).InitTalkLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 26:
						((StoryInitIPCharacterInfo)(this)).InitGameLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 42:
						((RepeatedField<int>)(characterStatusList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_characterStatusList_codec));
						break;
					case 7:
						{
							((StoryInitIPCharacterInfo)(this)).InitLogic = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0656:
						num = 36;
						continue;
						IL_0201:
						num = 42;
						continue;
						IL_0587:
						num = 28;
						continue;
						IL_057c:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
