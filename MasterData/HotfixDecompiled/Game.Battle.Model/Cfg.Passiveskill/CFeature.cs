namespace Cfg.Passiveskill
{
	public sealed class CFeature : IMessage<CFeature>, IMessage, IEquatable<CFeature>, IDeepCloneable<CFeature>, IBufferMessage
	{
		private static readonly MessageParser<CFeature> _parser = new MessageParser<CFeature>(() => new CFeature());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int CostFieldNumber = 8;

		private int cost_;

		public const int AgainstTagFieldNumber = 9;

		private global::Cfg.Passive.EAgainstTag againstTag_;

		public const int ConditionListFieldNumber = 10;

		private static readonly FieldCodec<global::Cfg.Script.CConditionTask> _repeated_conditionList_codec = FieldCodec.ForMessage(((uint)82), (MessageParser<Cfg.Script.CConditionTask>)(Cfg.Script.CConditionTask.Parser));

		private readonly RepeatedField<global::Cfg.Script.CConditionTask> conditionList_ = new RepeatedField<global::Cfg.Script.CConditionTask>();

		public const int PSkillTargetFieldNumber = 11;

		private global::Cfg.Passive.EPSkillTarget pSkillTarget_;

		public const int PSkillTargetCTFieldNumber = 12;

		private static readonly FieldCodec<global::Cfg.Script.CConditionTask> _repeated_pSkillTargetCT_codec = FieldCodec.ForMessage(((uint)98), (MessageParser<Cfg.Script.CConditionTask>)(Cfg.Script.CConditionTask.Parser));

		private readonly RepeatedField<global::Cfg.Script.CConditionTask> pSkillTargetCT_ = new RepeatedField<global::Cfg.Script.CConditionTask>();

		public const int PSkillTargetValueFieldNumber = 13;

		private static readonly FieldCodec<int> _repeated_pSkillTargetValue_codec = FieldCodec.ForInt32(((uint)106));

		private readonly RepeatedField<int> pSkillTargetValue_ = new RepeatedField<int>();

		public const int PSkillIDFieldNumber = 14;

		private int pSkillID_;

		public const int BuildATTargetFieldNumber = 15;

		private global::Cfg.Passive.EATTarget buildATTarget_;

		public const int BuildTargetCTFieldNumber = 16;

		private static readonly FieldCodec<global::Cfg.Script.CConditionTask> _repeated_buildTargetCT_codec = FieldCodec.ForMessage(((uint)ExprUtility.Multiply((-846042475), (-2037088262))), (MessageParser<Cfg.Script.CConditionTask>)(Cfg.Script.CConditionTask.Parser));

		private readonly RepeatedField<global::Cfg.Script.CConditionTask> buildTargetCT_ = new RepeatedField<global::Cfg.Script.CConditionTask>();

		public const int BuildATFieldNumber = 17;

		private static readonly FieldCodec<global::Cfg.Script.CActionTask> _repeated_buildAT_codec = FieldCodec.ForMessage(((uint)(0x17CF41DD ^ 399458647)), (MessageParser<Cfg.Script.CActionTask>)(Cfg.Script.CActionTask.Parser));

		private readonly RepeatedField<global::Cfg.Script.CActionTask> buildAT_ = new RepeatedField<global::Cfg.Script.CActionTask>();

		public const int NumericTargetFieldNumber = 18;

		private global::Cfg.Passive.EPSkillTarget numericTarget_;

		public const int NumericTargetCTFieldNumber = 19;

		private static readonly FieldCodec<global::Cfg.Script.CConditionTask> _repeated_numericTargetCT_codec = FieldCodec.ForMessage(((uint)ExprUtility.Xor((-481641651), (-481641513))), (MessageParser<Cfg.Script.CConditionTask>)(Cfg.Script.CConditionTask.Parser));

		private readonly RepeatedField<global::Cfg.Script.CConditionTask> numericTargetCT_ = new RepeatedField<global::Cfg.Script.CConditionTask>();

		public const int NumericTargetValueFieldNumber = 20;

		private static readonly FieldCodec<int> _repeated_numericTargetValue_codec = FieldCodec.ForInt32(((uint)162));

		private readonly RepeatedField<int> numericTargetValue_ = new RepeatedField<int>();

		public const int NumFieldNumber = 21;

		private static readonly FieldCodec<NumGroup> _repeated_num_codec = FieldCodec.ForMessage(((uint)170), (MessageParser<Cfg.Passiveskill.NumGroup>)(Cfg.Passiveskill.NumGroup.Parser));

		private readonly RepeatedField<NumGroup> num_ = new RepeatedField<NumGroup>();

		public const int NumericStarIntervalFieldNumber = 23;

		private int numericStarInterval_;

		[DebuggerNonUserCode]
		public static MessageParser<CFeature> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPassiveskillReflection.Descriptor)).MessageTypes[ExprUtility.Add((2018297415), (-2018297411))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Passiveskill.CFeature.Descriptor;

		[DebuggerNonUserCode]
		public int Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Cost
		{
			get
			{
				return cost_;
			}
			set
			{
				cost_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Passive.EAgainstTag AgainstTag
		{
			get
			{
				return againstTag_;
			}
			set
			{
				againstTag_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Script.CConditionTask> ConditionList => conditionList_;

		[DebuggerNonUserCode]
		public global::Cfg.Passive.EPSkillTarget PSkillTarget
		{
			get
			{
				return pSkillTarget_;
			}
			set
			{
				pSkillTarget_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Script.CConditionTask> PSkillTargetCT => pSkillTargetCT_;

		[DebuggerNonUserCode]
		public RepeatedField<int> PSkillTargetValue => pSkillTargetValue_;

		[DebuggerNonUserCode]
		public int PSkillID
		{
			get
			{
				return pSkillID_;
			}
			set
			{
				pSkillID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Passive.EATTarget BuildATTarget
		{
			get
			{
				return buildATTarget_;
			}
			set
			{
				buildATTarget_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Script.CConditionTask> BuildTargetCT => buildTargetCT_;

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Script.CActionTask> BuildAT => buildAT_;

		[DebuggerNonUserCode]
		public global::Cfg.Passive.EPSkillTarget NumericTarget
		{
			get
			{
				return numericTarget_;
			}
			set
			{
				numericTarget_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Script.CConditionTask> NumericTargetCT => numericTargetCT_;

		[DebuggerNonUserCode]
		public RepeatedField<int> NumericTargetValue => numericTargetValue_;

		[DebuggerNonUserCode]
		public RepeatedField<NumGroup> Num => num_;

		[DebuggerNonUserCode]
		public int NumericStarInterval
		{
			get
			{
				return numericStarInterval_;
			}
			set
			{
				numericStarInterval_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CFeature()
		{
		}

		[DebuggerNonUserCode]
		public CFeature(CFeature other)
			: this()
		{
			id_ = other.id_;
			cost_ = other.cost_;
			againstTag_ = other.againstTag_;
			conditionList_ = ((RepeatedField<Cfg.Script.CConditionTask>)(other.conditionList_)).Clone();
			pSkillTarget_ = other.pSkillTarget_;
			pSkillTargetCT_ = ((RepeatedField<Cfg.Script.CConditionTask>)(other.pSkillTargetCT_)).Clone();
			pSkillTargetValue_ = ((RepeatedField<int>)(other.pSkillTargetValue_)).Clone();
			pSkillID_ = other.pSkillID_;
			buildATTarget_ = other.buildATTarget_;
			buildTargetCT_ = ((RepeatedField<Cfg.Script.CConditionTask>)(other.buildTargetCT_)).Clone();
			buildAT_ = ((RepeatedField<Cfg.Script.CActionTask>)(other.buildAT_)).Clone();
			numericTarget_ = other.numericTarget_;
			numericTargetCT_ = ((RepeatedField<Cfg.Script.CConditionTask>)(other.numericTargetCT_)).Clone();
			numericTargetValue_ = ((RepeatedField<int>)(other.numericTargetValue_)).Clone();
			num_ = ((RepeatedField<Cfg.Passiveskill.NumGroup>)(other.num_)).Clone();
			numericStarInterval_ = other.numericStarInterval_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CFeature Clone()
		{
			return new CFeature(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Passiveskill.CFeature)(this)).Equals((Cfg.Passiveskill.CFeature)(other as CFeature));
		}

		[DebuggerNonUserCode]
		public bool Equals(CFeature other)
		{
			int num = ((other != null) ? 32 : 24);
			while (true)
			{
				switch (num)
				{
				case 13:
					return (byte)(0) != 0;
				case 17:
					num = ((((Cfg.Passiveskill.CFeature)(this)).NumericStarInterval != ((Cfg.Passiveskill.CFeature)(other)).NumericStarInterval) ? 11 : 28);
					break;
				case 2:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 14:
					return (byte)(1) != 0;
				case 33:
					num = ((!((RepeatedField<int>)(pSkillTargetValue_)).Equals((RepeatedField<int>)(other.pSkillTargetValue_))) ? 15 : 35);
					break;
				case 27:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Passiveskill.CFeature)(this)).Cost == ((Cfg.Passiveskill.CFeature)(other)).Cost) ? 7 : 22);
					break;
				case 25:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 21:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 30:
					return (byte)(0) != 0;
				case 15:
					return (byte)(0) != 0;
				case 18:
					num = ((((Cfg.Passiveskill.CFeature)(this)).Id != ((Cfg.Passiveskill.CFeature)(other)).Id) ? 26 : 6);
					break;
				case 5:
					num = (((RepeatedField<Cfg.Script.CConditionTask>)(conditionList_)).Equals((RepeatedField<Cfg.Script.CConditionTask>)(other.conditionList_)) ? 9 : 29);
					break;
				case 0:
					num = (((RepeatedField<Cfg.Script.CActionTask>)(buildAT_)).Equals((RepeatedField<Cfg.Script.CActionTask>)(other.buildAT_)) ? 20 : 19);
					break;
				case 16:
					num = ((!((RepeatedField<Cfg.Passiveskill.NumGroup>)(num_)).Equals((RepeatedField<Cfg.Passiveskill.NumGroup>)(other.num_))) ? 30 : 17);
					break;
				case 29:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Passiveskill.CFeature)(this)).BuildATTarget != ((Cfg.Passiveskill.CFeature)(other)).BuildATTarget) ? 25 : 34);
					break;
				case 22:
					return (byte)(0) != 0;
				case 34:
					num = ((!((RepeatedField<Cfg.Script.CConditionTask>)(buildTargetCT_)).Equals((RepeatedField<Cfg.Script.CConditionTask>)(other.buildTargetCT_))) ? 13 : 0);
					break;
				case 12:
					num = ((!((RepeatedField<Cfg.Script.CConditionTask>)(pSkillTargetCT_)).Equals((RepeatedField<Cfg.Script.CConditionTask>)(other.pSkillTargetCT_))) ? 2 : 33);
					break;
				case 35:
					num = ((((Cfg.Passiveskill.CFeature)(this)).PSkillID == ((Cfg.Passiveskill.CFeature)(other)).PSkillID) ? 3 : 10);
					break;
				default:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Passiveskill.CFeature)(this)).AgainstTag != ((Cfg.Passiveskill.CFeature)(other)).AgainstTag) ? 4 : 5);
					break;
				case 26:
					return (byte)(0) != 0;
				case 23:
					num = ((!((RepeatedField<Cfg.Script.CConditionTask>)(numericTargetCT_)).Equals((RepeatedField<Cfg.Script.CConditionTask>)(other.numericTargetCT_))) ? 1 : 8);
					break;
				case 10:
					return (byte)(0) != 0;
				case 8:
					num = (((RepeatedField<int>)(numericTargetValue_)).Equals((RepeatedField<int>)(other.numericTargetValue_)) ? 16 : 31);
					break;
				case 9:
					num = ((((Cfg.Passiveskill.CFeature)(this)).PSkillTarget != ((Cfg.Passiveskill.CFeature)(other)).PSkillTarget) ? 27 : 12);
					break;
				case 32:
					num = ((other != this) ? 18 : 14);
					break;
				case 20:
					num = ((((Cfg.Passiveskill.CFeature)(this)).NumericTarget != ((Cfg.Passiveskill.CFeature)(other)).NumericTarget) ? 21 : 23);
					break;
				case 19:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 31:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 28:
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
				case 17:
					num2 ^= ((Cfg.Passiveskill.CFeature)(this)).PSkillTarget.GetHashCode();
					goto IL_0365;
				case 2:
					num2 ^= ((Cfg.Passiveskill.CFeature)(this)).BuildATTarget.GetHashCode();
					goto IL_0371;
				case 8:
					if (((Cfg.Passiveskill.CFeature)(this)).AgainstTag != global::Cfg.Passive.EAgainstTag.Nan)
					{
						num = 11;
						continue;
					}
					goto IL_02db;
				default:
					num2 = 1;
					if (((Cfg.Passiveskill.CFeature)(this)).Id != 0)
					{
						num = 1;
						continue;
					}
					goto IL_015f;
				case 7:
					num2 ^= pSkillTargetCT_.GetHashCode();
					num2 ^= pSkillTargetValue_.GetHashCode();
					if (((Cfg.Passiveskill.CFeature)(this)).PSkillID != 0)
					{
						num = 10;
						continue;
					}
					goto IL_034d;
				case 3:
					num2 ^= buildTargetCT_.GetHashCode();
					num2 ^= buildAT_.GetHashCode();
					if (((Cfg.Passiveskill.CFeature)(this)).NumericTarget != global::Cfg.Passive.EPSkillTarget.Team)
					{
						num = 6;
						continue;
					}
					goto IL_0196;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.CFeature)(this)).Id.GetHashCode()));
					goto IL_015f;
				case 13:
					num2 = ExprUtility.Xor((num2), (numericTargetCT_.GetHashCode()));
					num2 ^= numericTargetValue_.GetHashCode();
					num2 ^= num_.GetHashCode();
					if (((Cfg.Passiveskill.CFeature)(this)).NumericStarInterval != 0)
					{
						num = 4;
						continue;
					}
					goto IL_010a;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.CFeature)(this)).Cost.GetHashCode()));
					goto IL_00e3;
				case 15:
					if (((Cfg.Passiveskill.CFeature)(this)).BuildATTarget != global::Cfg.Passive.EATTarget.Board)
					{
						num = 2;
						continue;
					}
					goto IL_0371;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.CFeature)(this)).NumericTarget.GetHashCode()));
					goto IL_0196;
				case 11:
					num2 ^= ((Cfg.Passiveskill.CFeature)(this)).AgainstTag.GetHashCode();
					goto IL_02db;
				case 9:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 4:
					num2 ^= ((Cfg.Passiveskill.CFeature)(this)).NumericStarInterval.GetHashCode();
					goto IL_010a;
				case 12:
					num2 ^= conditionList_.GetHashCode();
					if (((Cfg.Passiveskill.CFeature)(this)).PSkillTarget != global::Cfg.Passive.EPSkillTarget.Team)
					{
						num = 17;
						continue;
					}
					goto IL_0365;
				case 10:
					num2 ^= ((Cfg.Passiveskill.CFeature)(this)).PSkillID.GetHashCode();
					goto IL_034d;
				case 16:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 14:
					{
						if (((Cfg.Passiveskill.CFeature)(this)).Cost != 0)
						{
							num = 5;
							continue;
						}
						goto IL_00e3;
					}
					IL_015f:
					num = 14;
					continue;
					IL_0365:
					num = 7;
					continue;
					IL_00e3:
					num = 8;
					continue;
					IL_02db:
					num = 12;
					continue;
					IL_010a:
					num = 16;
					continue;
					IL_0196:
					num = 13;
					continue;
					IL_0371:
					num = 3;
					continue;
					IL_034d:
					num = 15;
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
						goto __obf_state_640_default;
			__obf_state_640_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.CFeature)(this)).PSkillTarget));
				goto IL_00dc;
			__obf_state_640_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-171522565), (171522685)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.CFeature)(this)).BuildATTarget));
				goto IL_00e7;
			__obf_state_640_default:
				if (((Cfg.Passiveskill.CFeature)(this)).Id != 0)
				{
					goto __obf_state_640_17;
				}
				goto IL_0354;
			__obf_state_640_16:
				if (((Cfg.Passiveskill.CFeature)(this)).Cost != 0)
				{
					goto __obf_state_640_10;
				}
				goto IL_018e;
			__obf_state_640_2:
				((RepeatedField<Cfg.Script.CConditionTask>)(numericTargetCT_)).WriteTo(ref output, (FieldCodec<Cfg.Script.CConditionTask>)(_repeated_numericTargetCT_codec));
				((RepeatedField<int>)(numericTargetValue_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_numericTargetValue_codec));
				((RepeatedField<Cfg.Passiveskill.NumGroup>)(num_)).WriteTo(ref output, (FieldCodec<Cfg.Passiveskill.NumGroup>)(_repeated_num_codec));
				if (((Cfg.Passiveskill.CFeature)(this)).NumericStarInterval != 0)
				{
					goto __obf_state_640_0;
				}
				goto IL_0059;
			__obf_state_640_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)184)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.CFeature)(this)).NumericStarInterval));
				goto IL_0059;
			__obf_state_640_8:
				((RepeatedField<Cfg.Script.CConditionTask>)(conditionList_)).WriteTo(ref output, (FieldCodec<Cfg.Script.CConditionTask>)(_repeated_conditionList_codec));
				if (((Cfg.Passiveskill.CFeature)(this)).PSkillTarget != global::Cfg.Passive.EPSkillTarget.Team)
				{
					goto __obf_state_640_3;
				}
				goto IL_00dc;
			__obf_state_640_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.CFeature)(this)).Id));
				goto IL_0354;
			__obf_state_640_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.CFeature)(this)).Cost));
				goto IL_018e;
			__obf_state_640_6:
				((RepeatedField<Cfg.Script.CConditionTask>)(pSkillTargetCT_)).WriteTo(ref output, (FieldCodec<Cfg.Script.CConditionTask>)(_repeated_pSkillTargetCT_codec));
				((RepeatedField<int>)(pSkillTargetValue_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_pSkillTargetValue_codec));
				if (((Cfg.Passiveskill.CFeature)(this)).PSkillID != 0)
				{
					goto __obf_state_640_11;
				}
				goto IL_03f4;
			__obf_state_640_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(112))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.CFeature)(this)).PSkillID));
				goto IL_03f4;
			__obf_state_640_7:
				if (((Cfg.Passiveskill.CFeature)(this)).AgainstTag != global::Cfg.Passive.EAgainstTag.Nan)
				{
					goto __obf_state_640_9;
				}
				goto IL_00c6;
			__obf_state_640_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.CFeature)(this)).AgainstTag));
				goto IL_00c6;
			__obf_state_640_12:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_640_4:
				if (_unknownFields != null)
				{
					goto __obf_state_640_12;
				}
				return;
			__obf_state_640_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(144))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Passiveskill.CFeature)(this)).NumericTarget));
				goto IL_0415;
			__obf_state_640_13:
				((RepeatedField<Cfg.Script.CConditionTask>)(buildTargetCT_)).WriteTo(ref output, (FieldCodec<Cfg.Script.CConditionTask>)(_repeated_buildTargetCT_codec));
				((RepeatedField<Cfg.Script.CActionTask>)(buildAT_)).WriteTo(ref output, (FieldCodec<Cfg.Script.CActionTask>)(_repeated_buildAT_codec));
				if (((Cfg.Passiveskill.CFeature)(this)).NumericTarget != global::Cfg.Passive.EPSkillTarget.Team)
				{
					goto __obf_state_640_5;
				}
				goto IL_0415;
			__obf_state_640_15:
				{
					if (((Cfg.Passiveskill.CFeature)(this)).BuildATTarget != global::Cfg.Passive.EATTarget.Board)
					{
						goto __obf_state_640_1;
					}
					goto IL_00e7;
				}
			IL_018e:
				goto __obf_state_640_7;
			IL_0415:
				goto __obf_state_640_2;
			IL_00dc:
				goto __obf_state_640_6;
			IL_00c6:
				goto __obf_state_640_8;
			IL_0354:
				goto __obf_state_640_16;
			IL_03f4:
				goto __obf_state_640_15;
			IL_00e7:
				goto __obf_state_640_13;
			IL_0059:
				goto __obf_state_640_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.CFeature)(this)).BuildATTarget));
					goto IL_0242;
				case 17:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.CFeature)(this)).AgainstTag))))));
					goto IL_0237;
				case 0:
					if (((Cfg.Passiveskill.CFeature)(this)).AgainstTag != global::Cfg.Passive.EAgainstTag.Nan)
					{
						num = 17;
						continue;
					}
					goto IL_0237;
				case 13:
					num2 += ((RepeatedField<Cfg.Script.CConditionTask>)(numericTargetCT_)).CalculateSize((FieldCodec<Cfg.Script.CConditionTask>)(_repeated_numericTargetCT_codec));
					num2 += ((RepeatedField<int>)(numericTargetValue_)).CalculateSize((FieldCodec<int>)(_repeated_numericTargetValue_codec));
					num2 += ((RepeatedField<Cfg.Passiveskill.NumGroup>)(num_)).CalculateSize((FieldCodec<Cfg.Passiveskill.NumGroup>)(_repeated_num_codec));
					if (((Cfg.Passiveskill.CFeature)(this)).NumericStarInterval != 0)
					{
						num = 14;
						continue;
					}
					goto IL_01eb;
				case 2:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.CFeature)(this)).NumericTarget))));
					goto IL_01f6;
				case 4:
					num2 += ((RepeatedField<Cfg.Script.CConditionTask>)(pSkillTargetCT_)).CalculateSize((FieldCodec<Cfg.Script.CConditionTask>)(_repeated_pSkillTargetCT_codec));
					num2 += ((RepeatedField<int>)(pSkillTargetValue_)).CalculateSize((FieldCodec<int>)(_repeated_pSkillTargetValue_codec));
					if (((Cfg.Passiveskill.CFeature)(this)).PSkillID != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0059;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.Passiveskill.CFeature)(this)).Id != 0)
					{
						num = 16;
						continue;
					}
					goto IL_024d;
				case 12:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 3:
					if (((Cfg.Passiveskill.CFeature)(this)).Cost != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0061;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.CFeature)(this)).Cost))));
					goto IL_0061;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Passiveskill.CFeature)(this)).PSkillTarget))))));
					goto IL_0428;
				case 11:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.CFeature)(this)).PSkillID))));
					goto IL_0059;
				case 15:
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Script.CConditionTask>)(conditionList_)).CalculateSize((FieldCodec<Cfg.Script.CConditionTask>)(_repeated_conditionList_codec))));
					if (((Cfg.Passiveskill.CFeature)(this)).PSkillTarget != global::Cfg.Passive.EPSkillTarget.Team)
					{
						num = 8;
						continue;
					}
					goto IL_0428;
				case 9:
					if (((Cfg.Passiveskill.CFeature)(this)).BuildATTarget != global::Cfg.Passive.EATTarget.Board)
					{
						num = 1;
						continue;
					}
					goto IL_0242;
				case 16:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.CFeature)(this)).Id));
					goto IL_024d;
				case 10:
					num2 += ((RepeatedField<Cfg.Script.CConditionTask>)(buildTargetCT_)).CalculateSize((FieldCodec<Cfg.Script.CConditionTask>)(_repeated_buildTargetCT_codec));
					num2 += ((RepeatedField<Cfg.Script.CActionTask>)(buildAT_)).CalculateSize((FieldCodec<Cfg.Script.CActionTask>)(_repeated_buildAT_codec));
					if (((Cfg.Passiveskill.CFeature)(this)).NumericTarget != global::Cfg.Passive.EPSkillTarget.Team)
					{
						num = 2;
						continue;
					}
					goto IL_01f6;
				case 14:
					{
						num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.CFeature)(this)).NumericStarInterval));
						goto IL_01eb;
					}
					IL_01eb:
					num = 12;
					continue;
					IL_0428:
					num = 4;
					continue;
					IL_0061:
					num = 0;
					continue;
					IL_0242:
					num = 10;
					continue;
					IL_024d:
					num = 3;
					continue;
					IL_0237:
					num = 15;
					continue;
					IL_0059:
					num = 9;
					continue;
					IL_01f6:
					num = 13;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CFeature other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_641_default;
			__obf_state_641_13:
				((Cfg.Passiveskill.CFeature)(this)).AgainstTag = (Cfg.Passive.EAgainstTag)((int)((Cfg.Passiveskill.CFeature)(other)).AgainstTag);
				goto IL_02d3;
			__obf_state_641_5:
				((RepeatedField<Cfg.Script.CConditionTask>)(numericTargetCT_)).Add((IEnumerable<Cfg.Script.CConditionTask>)(other.numericTargetCT_));
				((RepeatedField<int>)(numericTargetValue_)).Add((IEnumerable<int>)(other.numericTargetValue_));
				((RepeatedField<Cfg.Passiveskill.NumGroup>)(num_)).Add((IEnumerable<Cfg.Passiveskill.NumGroup>)(other.num_));
				if (((Cfg.Passiveskill.CFeature)(other)).NumericStarInterval != 0)
				{
					goto __obf_state_641_10;
				}
				goto IL_00ef;
			__obf_state_641_14:
				((Cfg.Passiveskill.CFeature)(this)).Cost = (((Cfg.Passiveskill.CFeature)(other)).Cost);
				goto IL_0249;
			__obf_state_641_7:
				((RepeatedField<Cfg.Script.CConditionTask>)(pSkillTargetCT_)).Add((IEnumerable<Cfg.Script.CConditionTask>)(other.pSkillTargetCT_));
				((RepeatedField<int>)(pSkillTargetValue_)).Add((IEnumerable<int>)(other.pSkillTargetValue_));
				if (((Cfg.Passiveskill.CFeature)(other)).PSkillID != 0)
				{
					goto __obf_state_641_11;
				}
				goto IL_02fe;
			__obf_state_641_default:
				if (((Cfg.Passiveskill.CFeature)(other)).Id != 0)
				{
					goto __obf_state_641_6;
				}
				goto IL_0146;
			__obf_state_641_9:
				((RepeatedField<Cfg.Script.CConditionTask>)(buildTargetCT_)).Add((IEnumerable<Cfg.Script.CConditionTask>)(other.buildTargetCT_));
				((RepeatedField<Cfg.Script.CActionTask>)(buildAT_)).Add((IEnumerable<Cfg.Script.CActionTask>)(other.buildAT_));
				if (((Cfg.Passiveskill.CFeature)(other)).NumericTarget != global::Cfg.Passive.EPSkillTarget.Team)
				{
					goto __obf_state_641_2;
				}
				goto IL_0163;
			__obf_state_641_15:
				if (((Cfg.Passiveskill.CFeature)(other)).AgainstTag != global::Cfg.Passive.EAgainstTag.Nan)
				{
					goto __obf_state_641_13;
				}
				goto IL_02d3;
			__obf_state_641_11:
				((Cfg.Passiveskill.CFeature)(this)).PSkillID = (((Cfg.Passiveskill.CFeature)(other)).PSkillID);
				goto IL_02fe;
			__obf_state_641_10:
				((Cfg.Passiveskill.CFeature)(this)).NumericStarInterval = (((Cfg.Passiveskill.CFeature)(other)).NumericStarInterval);
				goto IL_00ef;
			__obf_state_641_2:
				((Cfg.Passiveskill.CFeature)(this)).NumericTarget = (Cfg.Passive.EPSkillTarget)((int)((Cfg.Passiveskill.CFeature)(other)).NumericTarget);
				goto IL_0163;
			__obf_state_641_8:
				((Cfg.Passiveskill.CFeature)(this)).BuildATTarget = (Cfg.Passive.EATTarget)((int)((Cfg.Passiveskill.CFeature)(other)).BuildATTarget);
				goto IL_01ac;
			__obf_state_641_6:
				((Cfg.Passiveskill.CFeature)(this)).Id = (((Cfg.Passiveskill.CFeature)(other)).Id);
				goto IL_0146;
			__obf_state_641_16:
				if (((Cfg.Passiveskill.CFeature)(other)).Cost != 0)
				{
					goto __obf_state_641_14;
				}
				goto IL_0249;
			__obf_state_641_4:
				((Cfg.Passiveskill.CFeature)(this)).PSkillTarget = (Cfg.Passive.EPSkillTarget)((int)((Cfg.Passiveskill.CFeature)(other)).PSkillTarget);
				goto IL_00c9;
			__obf_state_641_3:
				if (((Cfg.Passiveskill.CFeature)(other)).BuildATTarget != global::Cfg.Passive.EATTarget.Board)
				{
					goto __obf_state_641_8;
				}
				goto IL_01ac;
			__obf_state_641_1:
				((RepeatedField<Cfg.Script.CConditionTask>)(conditionList_)).Add((IEnumerable<Cfg.Script.CConditionTask>)(other.conditionList_));
				if (((Cfg.Passiveskill.CFeature)(other)).PSkillTarget != global::Cfg.Passive.EPSkillTarget.Team)
				{
					goto __obf_state_641_4;
				}
				goto IL_00c9;
			__obf_state_641_12:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_02fe:
				goto __obf_state_641_3;
			IL_00c9:
				goto __obf_state_641_7;
			IL_0249:
				goto __obf_state_641_15;
			IL_01ac:
				goto __obf_state_641_9;
			IL_02d3:
				goto __obf_state_641_1;
			IL_0163:
				goto __obf_state_641_5;
			IL_00ef:
				goto __obf_state_641_12;
			IL_0146:
				goto __obf_state_641_16;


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
				int num = 32;
				while (true)
				{
					switch (num)
					{
					case 13:
						((Cfg.Passiveskill.CFeature)(this)).NumericTarget = (Cfg.Passive.EPSkillTarget)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 39:
						num = ((num2 == (uint)(0x17CF41DD ^ 399458647)) ? 2 : 17);
						continue;
					case 28:
						((RepeatedField<Cfg.Script.CConditionTask>)(numericTargetCT_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Script.CConditionTask>)(_repeated_numericTargetCT_codec));
						break;
					case 0:
						num = ((num2 > (uint)82) ? 16 : 25);
						continue;
					case 9:
						num = ((num2 > (uint)160) ? 31 : 41);
						continue;
					case 34:
						num = ((num2 != (uint)(88)) ? 12 : 1);
						continue;
					default:
						num = ((num2 <= (uint)(112)) ? 0 : 21);
						continue;
					case 22:
						((RepeatedField<Cfg.Script.CConditionTask>)(buildTargetCT_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Script.CConditionTask>)(_repeated_buildTargetCT_codec));
						break;
					case 23:
						if (num2 == (uint)82)
						{
							num = 40;
							continue;
						}
						goto IL_042d;
					case 38:
						((Cfg.Passiveskill.CFeature)(this)).BuildATTarget = (Cfg.Passive.EATTarget)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 31:
						if (num2 != (uint)162)
						{
							num = 11;
							continue;
						}
						goto IL_01f1;
					case 8:
						num = ((num2 <= (uint)(130)) ? 36 : 39);
						continue;
					case 35:
						((RepeatedField<int>)(numericTargetValue_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_numericTargetValue_codec));
						break;
					case 25:
						num = ((num2 <= (uint)64) ? 18 : 24);
						continue;
					case 40:
						((RepeatedField<Cfg.Script.CConditionTask>)(conditionList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Script.CConditionTask>)(_repeated_conditionList_codec));
						break;
					case 11:
						num = ((num2 != (uint)170) ? 30 : 20);
						continue;
					case 19:
						((Cfg.Passiveskill.CFeature)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 24:
						num = ((num2 != (uint)72) ? 23 : 10);
						continue;
					case 17:
						if (num2 == (uint)(144))
						{
							num = 13;
							continue;
						}
						goto IL_042d;
					case 29:
						if (num2 != (uint)(130))
						{
							goto IL_042d;
						}
						num = 22;
						continue;
					case 18:
						num = ((num2 != (uint)8) ? 37 : 19);
						continue;
					case 27:
						((RepeatedField<Cfg.Script.CConditionTask>)(pSkillTargetCT_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Script.CConditionTask>)(_repeated_pSkillTargetCT_codec));
						break;
					case 16:
						num = ((num2 <= (uint)98) ? 34 : 4);
						continue;
					case 15:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						if (num2 == (uint)160)
						{
							goto IL_01f1;
						}
						goto IL_042d;
					case 33:
						((RepeatedField<int>)(pSkillTargetValue_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_pSkillTargetValue_codec));
						break;
					case 21:
						num = ((num2 > (uint)(144)) ? 9 : 8);
						continue;
					case 37:
						if (num2 != (uint)64)
						{
							goto IL_042d;
						}
						num = 5;
						continue;
					case 12:
						if (num2 == (uint)98)
						{
							num = 27;
							continue;
						}
						goto IL_042d;
					case 3:
						((Cfg.Passiveskill.CFeature)(this)).PSkillID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((Cfg.Passiveskill.CFeature)(this)).PSkillTarget = (Cfg.Passive.EPSkillTarget)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 30:
						if (num2 == (uint)184)
						{
							num = 14;
							continue;
						}
						goto IL_042d;
					case 10:
						((Cfg.Passiveskill.CFeature)(this)).AgainstTag = (Cfg.Passive.EAgainstTag)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 2:
						((RepeatedField<Cfg.Script.CActionTask>)(buildAT_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Script.CActionTask>)(_repeated_buildAT_codec));
						break;
					case 42:
						if (num2 == (uint)(112))
						{
							num = 3;
							continue;
						}
						goto IL_042d;
					case 14:
						((Cfg.Passiveskill.CFeature)(this)).NumericStarInterval = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 26:
						if (num2 != (uint)106)
						{
							num = 42;
							continue;
						}
						goto IL_0328;
					case 41:
						num = ((num2 == (uint)ExprUtility.Xor((-481641651), (-481641513))) ? 28 : 6);
						continue;
					case 5:
						((Cfg.Passiveskill.CFeature)(this)).Cost = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 32:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 7;
							continue;
						}
						return;
					case 4:
						if (num2 != (uint)104)
						{
							num = 26;
							continue;
						}
						goto IL_0328;
					case 20:
						((RepeatedField<Cfg.Passiveskill.NumGroup>)(num_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Passiveskill.NumGroup>)(_repeated_num_codec));
						break;
					case 36:
						{
							num = ((num2 == (uint)ExprUtility.Add((-171522565), (171522685))) ? 38 : 29);
							continue;
						}
						IL_042d:
						num = 15;
						continue;
						IL_0328:
						num = 33;
						continue;
						IL_01f1:
						num = 35;
						continue;
					}
					break;
				}
			}
		}
	}
}
