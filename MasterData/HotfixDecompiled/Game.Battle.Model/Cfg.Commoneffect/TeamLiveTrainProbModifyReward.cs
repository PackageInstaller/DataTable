namespace Cfg.Commoneffect
{
	public sealed class TeamLiveTrainProbModifyReward : IMessage<TeamLiveTrainProbModifyReward>, IMessage, IEquatable<TeamLiveTrainProbModifyReward>, IDeepCloneable<TeamLiveTrainProbModifyReward>, IBufferMessage
	{
		private static readonly MessageParser<TeamLiveTrainProbModifyReward> _parser = new MessageParser<TeamLiveTrainProbModifyReward>(() => new TeamLiveTrainProbModifyReward());

		private UnknownFieldSet _unknownFields;

		public const int LiveProbabilityFieldNumber = 1;

		private int liveProbability_;

		public const int LiveRewardTypeFieldNumber = 2;

		private global::Cfg.Cultivation.ERewardType liveRewardType_;

		public const int LiveRewardModeFieldNumber = 3;

		private int liveRewardMode_;

		public const int LiveModifierTypeFieldNumber = 4;

		private global::Cfg.Cultivation.EValueModifierType liveModifierType_;

		public const int LiveValueFieldNumber = 5;

		private int liveValue_;

		public const int TrainProbabilityFieldNumber = 6;

		private int trainProbability_;

		public const int TrainRewardTypeFieldNumber = 7;

		private global::Cfg.Cultivation.ERewardType trainRewardType_;

		public const int TrainRewardModeFieldNumber = 8;

		private int trainRewardMode_;

		public const int TrainModifierTypeFieldNumber = 9;

		private global::Cfg.Cultivation.EValueModifierType trainModifierType_;

		public const int TrainValueFieldNumber = 10;

		private int trainValue_;

		[DebuggerNonUserCode]
		public static MessageParser<TeamLiveTrainProbModifyReward> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[78];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.TeamLiveTrainProbModifyReward.Descriptor;

		[DebuggerNonUserCode]
		public int LiveProbability
		{
			get
			{
				return liveProbability_;
			}
			set
			{
				liveProbability_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.ERewardType LiveRewardType
		{
			get
			{
				return liveRewardType_;
			}
			set
			{
				liveRewardType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LiveRewardMode
		{
			get
			{
				return liveRewardMode_;
			}
			set
			{
				liveRewardMode_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.EValueModifierType LiveModifierType
		{
			get
			{
				return liveModifierType_;
			}
			set
			{
				liveModifierType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LiveValue
		{
			get
			{
				return liveValue_;
			}
			set
			{
				liveValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TrainProbability
		{
			get
			{
				return trainProbability_;
			}
			set
			{
				trainProbability_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.ERewardType TrainRewardType
		{
			get
			{
				return trainRewardType_;
			}
			set
			{
				trainRewardType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TrainRewardMode
		{
			get
			{
				return trainRewardMode_;
			}
			set
			{
				trainRewardMode_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.EValueModifierType TrainModifierType
		{
			get
			{
				return trainModifierType_;
			}
			set
			{
				trainModifierType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TrainValue
		{
			get
			{
				return trainValue_;
			}
			set
			{
				trainValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TeamLiveTrainProbModifyReward()
		{
		}

		[DebuggerNonUserCode]
		public TeamLiveTrainProbModifyReward(TeamLiveTrainProbModifyReward other)
			: this()
		{
			liveProbability_ = other.liveProbability_;
			liveRewardType_ = other.liveRewardType_;
			liveRewardMode_ = other.liveRewardMode_;
			liveModifierType_ = other.liveModifierType_;
			liveValue_ = other.liveValue_;
			trainProbability_ = other.trainProbability_;
			trainRewardType_ = other.trainRewardType_;
			trainRewardMode_ = other.trainRewardMode_;
			trainModifierType_ = other.trainModifierType_;
			trainValue_ = other.trainValue_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TeamLiveTrainProbModifyReward Clone()
		{
			return new TeamLiveTrainProbModifyReward(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).Equals((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other as TeamLiveTrainProbModifyReward));
		}

		[DebuggerNonUserCode]
		public bool Equals(TeamLiveTrainProbModifyReward other)
		{
			int num = ((other == null) ? 4 : 18);
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainValue == ((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other)).TrainValue) ? 3 : 9);
					break;
				case 16:
					num = ((((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainProbability == ((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other)).TrainProbability) ? 11 : 23);
					break;
				case 23:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 20:
					num = ((((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainModifierType == ((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other)).TrainModifierType) ? 7 : 15);
					break;
				case 19:
					return (byte)(0) != 0;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					num = ((other != this) ? 0 : 12);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)(0) != 0;
				case 8:
					num = ((((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveRewardMode != ((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other)).LiveRewardMode) ? 10 : 22);
					break;
				case 5:
					num = ((((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveRewardType != ((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other)).LiveRewardType) ? 13 : 8);
					break;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					return (byte)(1) != 0;
				case 0:
					num = ((((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveProbability != ((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other)).LiveProbability) ? 14 : 5);
					break;
				case 11:
					num = ((((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainRewardType != ((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other)).TrainRewardType) ? 1 : 21);
					break;
				case 17:
					num = ((((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveValue == ((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other)).LiveValue) ? 16 : 19);
					break;
				case 22:
					num = ((((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveModifierType != ((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other)).LiveModifierType) ? 6 : 17);
					break;
				case 21:
					num = ((((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainRewardMode != ((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other)).TrainRewardMode) ? 2 : 20);
					break;
				case 10:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				case 3:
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
				case 1:
					if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveRewardType != global::Cfg.Cultivation.ERewardType.Fans)
					{
						num = 20;
						continue;
					}
					goto IL_010e;
				case 5:
					if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainModifierType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
					{
						num = 12;
						continue;
					}
					goto IL_00ea;
				case 15:
					if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainRewardType != global::Cfg.Cultivation.ERewardType.Fans)
					{
						num = 4;
						continue;
					}
					goto IL_0367;
				case 16:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 8:
					if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveValue != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00de;
				case 17:
					num2 ^= ((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainProbability.GetHashCode();
					goto IL_017d;
				case 19:
					if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainProbability != 0)
					{
						num = 17;
						continue;
					}
					goto IL_017d;
				case 14:
					if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveRewardMode != 0)
					{
						num = 7;
						continue;
					}
					goto IL_023b;
				case 20:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveRewardType.GetHashCode()));
					goto IL_010e;
				case 2:
					if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainRewardMode != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0277;
				case 0:
					if (_unknownFields != null)
					{
						num = 16;
						continue;
					}
					break;
				case 4:
					num2 ^= ((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainRewardType.GetHashCode();
					goto IL_0367;
				case 9:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveValue.GetHashCode()));
					goto IL_00de;
				case 7:
					num2 ^= ((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveRewardMode.GetHashCode();
					goto IL_023b;
				case 10:
					num2 ^= ((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainValue.GetHashCode();
					goto IL_02bf;
				case 6:
					if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveModifierType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
					{
						num = 21;
						continue;
					}
					goto IL_02e9;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveProbability != 0)
					{
						num = 18;
						continue;
					}
					goto IL_011a;
				case 21:
					num2 ^= ((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveModifierType.GetHashCode();
					goto IL_02e9;
				case 18:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveProbability.GetHashCode()));
					goto IL_011a;
				case 12:
					num2 ^= ((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainModifierType.GetHashCode();
					goto IL_00ea;
				case 13:
					if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainValue != 0)
					{
						num = 10;
						continue;
					}
					goto IL_02bf;
				case 3:
					{
						num2 ^= ((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainRewardMode.GetHashCode();
						goto IL_0277;
					}
					IL_00de:
					num = 19;
					continue;
					IL_011a:
					num = 1;
					continue;
					IL_02e9:
					num = 8;
					continue;
					IL_02bf:
					num = 0;
					continue;
					IL_0367:
					num = 2;
					continue;
					IL_0277:
					num = 5;
					continue;
					IL_023b:
					num = 6;
					continue;
					IL_010e:
					num = 14;
					continue;
					IL_017d:
					num = 15;
					continue;
					IL_00ea:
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
						goto __obf_state_1170_default;
			__obf_state_1170_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainValue));
				goto IL_02d6;
			__obf_state_1170_11:
				if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveRewardMode != 0)
				{
					goto __obf_state_1170_7;
				}
				goto IL_01bf;
			__obf_state_1170_18:
				if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveRewardType != global::Cfg.Cultivation.ERewardType.Fans)
				{
					goto __obf_state_1170_17;
				}
				goto IL_01f5;
			__obf_state_1170_15:
				if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainRewardType != global::Cfg.Cultivation.ERewardType.Fans)
				{
					goto __obf_state_1170_13;
				}
				goto IL_0385;
			__obf_state_1170_8:
				if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveModifierType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
				{
					goto __obf_state_1170_21;
				}
				goto IL_0324;
			__obf_state_1170_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveModifierType));
				goto IL_0324;
			__obf_state_1170_5:
				if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveValue != 0)
				{
					goto __obf_state_1170_9;
				}
				goto IL_03d6;
			__obf_state_1170_default:
				if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveProbability != 0)
				{
					goto __obf_state_1170_16;
				}
				goto IL_00f5;
			__obf_state_1170_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1170_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainModifierType));
				goto IL_026d;
			__obf_state_1170_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainRewardType));
				goto IL_0385;
			__obf_state_1170_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainProbability));
				goto IL_0189;
			__obf_state_1170_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveValue));
				goto IL_03d6;
			__obf_state_1170_6:
				if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainProbability != 0)
				{
					goto __obf_state_1170_3;
				}
				goto IL_0189;
			__obf_state_1170_0:
				if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainValue != 0)
				{
					goto __obf_state_1170_4;
				}
				goto IL_02d6;
			__obf_state_1170_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveRewardType));
				goto IL_01f5;
			__obf_state_1170_10:
				if (_unknownFields != null)
				{
					goto __obf_state_1170_1;
				}
				return;
			__obf_state_1170_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainRewardMode));
				goto IL_0278;
			__obf_state_1170_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveProbability));
				goto IL_00f5;
			__obf_state_1170_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveRewardMode));
				goto IL_01bf;
			__obf_state_1170_20:
				if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainModifierType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
				{
					goto __obf_state_1170_2;
				}
				goto IL_026d;
			__obf_state_1170_19:
				{
					if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainRewardMode != 0)
					{
						goto __obf_state_1170_14;
					}
					goto IL_0278;
				}
			IL_01bf:
				goto __obf_state_1170_8;
			IL_0278:
				goto __obf_state_1170_20;
			IL_0385:
				goto __obf_state_1170_19;
			IL_0189:
				goto __obf_state_1170_15;
			IL_026d:
				goto __obf_state_1170_0;
			IL_01f5:
				goto __obf_state_1170_11;
			IL_00f5:
				goto __obf_state_1170_18;
			IL_03d6:
				goto __obf_state_1170_6;
			IL_02d6:
				goto __obf_state_1170_10;
			IL_0324:
				goto __obf_state_1170_5;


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
				case 16:
					if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveRewardMode != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0378;
				case 19:
					if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveRewardType != global::Cfg.Cultivation.ERewardType.Fans)
					{
						num = 2;
						continue;
					}
					goto IL_00f3;
				case 13:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveModifierType));
					goto IL_00e8;
				case 6:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveProbability != 0)
					{
						num = 17;
						continue;
					}
					goto IL_02ac;
				case 12:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveRewardMode))))));
					goto IL_0378;
				case 20:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainRewardType))));
					goto IL_02c2;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainModifierType));
					goto IL_0119;
				case 10:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainValue))));
					goto IL_00d2;
				case 11:
					if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainModifierType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
					{
						num = 7;
						continue;
					}
					goto IL_0119;
				case 17:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveProbability))));
					goto IL_02ac;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveRewardType));
					goto IL_00f3;
				case 9:
					if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainRewardMode != 0)
					{
						num = 8;
						continue;
					}
					goto IL_036d;
				case 8:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainRewardMode))));
					goto IL_036d;
				case 14:
					if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainValue != 0)
					{
						num = 10;
						continue;
					}
					goto IL_00d2;
				case 18:
					if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainRewardType != global::Cfg.Cultivation.ERewardType.Fans)
					{
						num = 20;
						continue;
					}
					goto IL_02c2;
				case 15:
					if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveValue != 0)
					{
						num = 21;
						continue;
					}
					goto IL_02b7;
				case 0:
					if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainProbability != 0)
					{
						num = 4;
						continue;
					}
					goto IL_026d;
				case 21:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveValue))));
					goto IL_02b7;
				case 1:
					if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveModifierType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
					{
						num = 13;
						continue;
					}
					goto IL_00e8;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainProbability));
					goto IL_026d;
				case 5:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_02ac:
					num = 19;
					continue;
					IL_026d:
					num = 18;
					continue;
					IL_02b7:
					num = 0;
					continue;
					IL_00e8:
					num = 15;
					continue;
					IL_036d:
					num = 11;
					continue;
					IL_0378:
					num = 1;
					continue;
					IL_00d2:
					num = 6;
					continue;
					IL_0119:
					num = 14;
					continue;
					IL_02c2:
					num = 9;
					continue;
					IL_00f3:
					num = 16;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TeamLiveTrainProbModifyReward other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1171_default;
			__obf_state_1171_default:
				if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other)).LiveProbability != 0)
				{
					goto __obf_state_1171_2;
				}
				goto IL_0079;
			__obf_state_1171_8:
				if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other)).TrainProbability != 0)
				{
					goto __obf_state_1171_12;
				}
				goto IL_01e2;
			__obf_state_1171_6:
				((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveValue = (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other)).LiveValue);
				goto IL_00d4;
			__obf_state_1171_3:
				((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainRewardMode = (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other)).TrainRewardMode);
				goto IL_02e9;
			__obf_state_1171_19:
				((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveRewardType = (Cfg.Cultivation.ERewardType)((int)((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other)).LiveRewardType);
				goto IL_022a;
			__obf_state_1171_20:
				if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other)).TrainModifierType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
				{
					goto __obf_state_1171_7;
				}
				goto IL_01f8;
			__obf_state_1171_14:
				if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other)).LiveModifierType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
				{
					goto __obf_state_1171_15;
				}
				goto IL_02f4;
			__obf_state_1171_7:
				((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainModifierType = (Cfg.Cultivation.EValueModifierType)((int)((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other)).TrainModifierType);
				goto IL_01f8;
			__obf_state_1171_16:
				if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other)).TrainRewardMode != 0)
				{
					goto __obf_state_1171_3;
				}
				goto IL_02e9;
			__obf_state_1171_0:
				((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainRewardType = (Cfg.Cultivation.ERewardType)((int)((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other)).TrainRewardType);
				goto IL_02ff;
			__obf_state_1171_13:
				if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other)).LiveRewardType != global::Cfg.Cultivation.ERewardType.Fans)
				{
					goto __obf_state_1171_19;
				}
				goto IL_022a;
			__obf_state_1171_18:
				((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainValue = (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other)).TrainValue);
				goto IL_01ad;
			__obf_state_1171_4:
				if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other)).LiveRewardMode != 0)
				{
					goto __obf_state_1171_11;
				}
				goto IL_02de;
			__obf_state_1171_1:
				if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other)).LiveValue != 0)
				{
					goto __obf_state_1171_6;
				}
				goto IL_00d4;
			__obf_state_1171_12:
				((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainProbability = (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other)).TrainProbability);
				goto IL_01e2;
			__obf_state_1171_5:
				if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other)).TrainValue != 0)
				{
					goto __obf_state_1171_18;
				}
				goto IL_01ad;
			__obf_state_1171_11:
				((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveRewardMode = (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other)).LiveRewardMode);
				goto IL_02de;
			__obf_state_1171_2:
				((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveProbability = (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other)).LiveProbability);
				goto IL_0079;
			__obf_state_1171_15:
				((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveModifierType = (Cfg.Cultivation.EValueModifierType)((int)((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other)).LiveModifierType);
				goto IL_02f4;
			__obf_state_1171_17:
				if (((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(other)).TrainRewardType != global::Cfg.Cultivation.ERewardType.Fans)
				{
					goto __obf_state_1171_0;
				}
				goto IL_02ff;
			__obf_state_1171_10:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_02e9:
				goto __obf_state_1171_20;
			IL_00d4:
				goto __obf_state_1171_8;
			IL_02de:
				goto __obf_state_1171_14;
			IL_01ad:
				goto __obf_state_1171_10;
			IL_02ff:
				goto __obf_state_1171_16;
			IL_0079:
				goto __obf_state_1171_13;
			IL_01e2:
				goto __obf_state_1171_17;
			IL_02f4:
				goto __obf_state_1171_1;
			IL_01f8:
				goto __obf_state_1171_5;
			IL_022a:
				goto __obf_state_1171_4;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 19:
						num = ((num2 == (uint)(24)) ? 17 : 6);
						continue;
					case 22:
						((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainProbability = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						if (num2 != (uint)80)
						{
							goto IL_03a1;
						}
						num = 20;
						continue;
					case 24:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						num = ((num2 == (uint)64) ? 9 : 11);
						continue;
					case 23:
						if (num2 != (uint)16)
						{
							goto IL_03a1;
						}
						num = 18;
						continue;
					case 16:
						if (num2 != (uint)(40))
						{
							goto IL_03a1;
						}
						num = 14;
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 3:
						num = ((num2 <= (uint)16) ? 13 : 19);
						continue;
					case 7:
						((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveModifierType = (Cfg.Cultivation.EValueModifierType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 > (uint)ExprUtility.Add((878968331), (-878968291))) ? 8 : 3);
						continue;
					case 9:
						((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainRewardMode = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						num = ((num2 == (uint)8) ? 15 : 23);
						continue;
					case 21:
						if (num2 == (uint)56)
						{
							num = 12;
							continue;
						}
						goto IL_03a1;
					case 11:
						num = ((num2 == (uint)72) ? 4 : 10);
						continue;
					case 1:
						num = ((num2 != (uint)(2107430259 ^ 0x7D9CD543)) ? 21 : 22);
						continue;
					case 12:
						((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainRewardType = (Cfg.Cultivation.ERewardType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 14:
						((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						num = ((num2 <= (uint)56) ? 1 : 5);
						continue;
					case 20:
						((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 == (uint)32) ? 7 : 16);
						continue;
					case 18:
						((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveRewardType = (Cfg.Cultivation.ERewardType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 4:
						((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).TrainModifierType = (Cfg.Cultivation.EValueModifierType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 17:
						((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveRewardMode = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						{
							((Cfg.Commoneffect.TeamLiveTrainProbModifyReward)(this)).LiveProbability = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_03a1:
						num = 24;
						continue;
					}
					break;
				}
			}
		}
	}
}
