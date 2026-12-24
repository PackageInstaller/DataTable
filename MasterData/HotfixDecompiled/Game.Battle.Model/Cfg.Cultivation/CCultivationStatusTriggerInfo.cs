namespace Cfg.Cultivation
{
	public sealed class CCultivationStatusTriggerInfo : IMessage<CCultivationStatusTriggerInfo>, IMessage, IEquatable<CCultivationStatusTriggerInfo>, IDeepCloneable<CCultivationStatusTriggerInfo>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationStatusTriggerInfo> _parser = new MessageParser<CCultivationStatusTriggerInfo>(() => new CCultivationStatusTriggerInfo());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int TriggerTypeFieldNumber = 2;

		private EStatusTriggerType triggerType_;

		public const int StageParamFieldNumber = 3;

		private EScheduleStageType stageParam_;

		public const int StageTypeFieldNumber = 4;

		private int stageType_;

		public const int ConditionListFieldNumber = 5;

		private static readonly FieldCodec<global::Cfg.Commoncondition.CultivationStatusConditionBase> _repeated_conditionList_codec = FieldCodec.ForMessage(((uint)(42)), (MessageParser<Cfg.Commoncondition.CultivationStatusConditionBase>)(Cfg.Commoncondition.CultivationStatusConditionBase.Parser));

		private readonly RepeatedField<global::Cfg.Commoncondition.CultivationStatusConditionBase> conditionList_ = new RepeatedField<global::Cfg.Commoncondition.CultivationStatusConditionBase>();

		public const int ProbabilityFieldNumber = 6;

		private int probability_;

		public const int UnifiedFieldNumber = 7;

		private int unified_;

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationStatusTriggerInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[55];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CCultivationStatusTriggerInfo.Descriptor;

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
		public EStatusTriggerType TriggerType
		{
			get
			{
				return triggerType_;
			}
			set
			{
				triggerType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EScheduleStageType StageParam
		{
			get
			{
				return stageParam_;
			}
			set
			{
				stageParam_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StageType
		{
			get
			{
				return stageType_;
			}
			set
			{
				stageType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Commoncondition.CultivationStatusConditionBase> ConditionList => conditionList_;

		[DebuggerNonUserCode]
		public int Probability
		{
			get
			{
				return probability_;
			}
			set
			{
				probability_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Unified
		{
			get
			{
				return unified_;
			}
			set
			{
				unified_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CCultivationStatusTriggerInfo()
		{
		}

		[DebuggerNonUserCode]
		public CCultivationStatusTriggerInfo(CCultivationStatusTriggerInfo other)
			: this()
		{
			id_ = other.id_;
			triggerType_ = other.triggerType_;
			stageParam_ = other.stageParam_;
			stageType_ = other.stageType_;
			conditionList_ = ((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(other.conditionList_)).Clone();
			probability_ = other.probability_;
			unified_ = other.unified_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCultivationStatusTriggerInfo Clone()
		{
			return new CCultivationStatusTriggerInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CCultivationStatusTriggerInfo)(this)).Equals((CCultivationStatusTriggerInfo)(other as CCultivationStatusTriggerInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationStatusTriggerInfo other)
		{
			int num = ((other == null) ? 10 : 4);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other == this) ? 15 : 0);
					break;
				case 9:
					num = ((((CCultivationStatusTriggerInfo)(this)).StageType == ((CCultivationStatusTriggerInfo)(other)).StageType) ? 14 : 2);
					break;
				case 14:
					num = ((!((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(conditionList_)).Equals((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(other.conditionList_))) ? 13 : 17);
					break;
				case 13:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 0:
					num = ((((CCultivationStatusTriggerInfo)(this)).Id == ((CCultivationStatusTriggerInfo)(other)).Id) ? 11 : 7);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 12:
					num = ((((CCultivationStatusTriggerInfo)(this)).StageParam == ((CCultivationStatusTriggerInfo)(other)).StageParam) ? 9 : 8);
					break;
				case 11:
					num = ((((CCultivationStatusTriggerInfo)(this)).TriggerType != ((CCultivationStatusTriggerInfo)(other)).TriggerType) ? 5 : 12);
					break;
				case 16:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 3:
					num = ((((CCultivationStatusTriggerInfo)(this)).Unified != ((CCultivationStatusTriggerInfo)(other)).Unified) ? 16 : 1);
					break;
				case 7:
					return (byte)(0) != 0;
				case 15:
					return (byte)(1) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					num = ((((CCultivationStatusTriggerInfo)(this)).Probability != ((CCultivationStatusTriggerInfo)(other)).Probability) ? 6 : 3);
					break;
				case 1:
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
				case 8:
					if (((CCultivationStatusTriggerInfo)(this)).StageType != 0)
					{
						num = 6;
						continue;
					}
					goto IL_008d;
				case 7:
					if (((CCultivationStatusTriggerInfo)(this)).Unified != 0)
					{
						num = 4;
						continue;
					}
					goto IL_004b;
				case 2:
					num2 ^= ((CCultivationStatusTriggerInfo)(this)).Probability.GetHashCode();
					goto IL_006f;
				case 0:
					num2 ^= ((CCultivationStatusTriggerInfo)(this)).TriggerType.GetHashCode();
					goto IL_0226;
				case 13:
					num2 ^= ((CCultivationStatusTriggerInfo)(this)).Id.GetHashCode();
					goto IL_021a;
				case 12:
					num2 ^= ((CCultivationStatusTriggerInfo)(this)).StageParam.GetHashCode();
					goto IL_0232;
				case 6:
					num2 ^= ((CCultivationStatusTriggerInfo)(this)).StageType.GetHashCode();
					goto IL_008d;
				case 10:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 5:
					num2 ^= conditionList_.GetHashCode();
					if (((CCultivationStatusTriggerInfo)(this)).Probability != 0)
					{
						num = 2;
						continue;
					}
					goto IL_006f;
				case 3:
					if (((CCultivationStatusTriggerInfo)(this)).TriggerType != EStatusTriggerType.EmptyPlaceholder)
					{
						num = 0;
						continue;
					}
					goto IL_0226;
				case 9:
					if (((CCultivationStatusTriggerInfo)(this)).StageParam != EScheduleStageType.EmptyPlaceholder)
					{
						num = 12;
						continue;
					}
					goto IL_0232;
				case 4:
					num2 ^= ((CCultivationStatusTriggerInfo)(this)).Unified.GetHashCode();
					goto IL_004b;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CCultivationStatusTriggerInfo)(this)).Id != 0)
					{
						num = 13;
						continue;
					}
					goto IL_021a;
				case 11:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_006f:
					num = 7;
					continue;
					IL_008d:
					num = 5;
					continue;
					IL_004b:
					num = 10;
					continue;
					IL_0232:
					num = 8;
					continue;
					IL_021a:
					num = 3;
					continue;
					IL_0226:
					num = 9;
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
						goto __obf_state_1005_default;
			__obf_state_1005_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CCultivationStatusTriggerInfo)(this)).StageParam));
				goto IL_0133;
			__obf_state_1005_6:
				if (_unknownFields != null)
				{
					goto __obf_state_1005_13;
				}
				return;
			__obf_state_1005_4:
				((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(conditionList_)).WriteTo(ref output, (FieldCodec<Cfg.Commoncondition.CultivationStatusConditionBase>)(_repeated_conditionList_codec));
				if (((CCultivationStatusTriggerInfo)(this)).Probability != 0)
				{
					goto __obf_state_1005_11;
				}
				goto IL_0083;
			__obf_state_1005_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationStatusTriggerInfo)(this)).Unified));
				goto IL_026d;
			__obf_state_1005_13:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1005_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationStatusTriggerInfo)(this)).Id));
				goto IL_029d;
			__obf_state_1005_1:
				if (((CCultivationStatusTriggerInfo)(this)).StageType != 0)
				{
					goto __obf_state_1005_2;
				}
				goto IL_01b8;
			__obf_state_1005_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CCultivationStatusTriggerInfo)(this)).TriggerType));
				goto IL_0216;
			__obf_state_1005_8:
				if (((CCultivationStatusTriggerInfo)(this)).Unified != 0)
				{
					goto __obf_state_1005_3;
				}
				goto IL_026d;
			__obf_state_1005_12:
				if (((CCultivationStatusTriggerInfo)(this)).StageParam != EScheduleStageType.EmptyPlaceholder)
				{
					goto __obf_state_1005_7;
				}
				goto IL_0133;
			__obf_state_1005_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationStatusTriggerInfo)(this)).StageType));
				goto IL_01b8;
			__obf_state_1005_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationStatusTriggerInfo)(this)).Probability));
				goto IL_0083;
			__obf_state_1005_9:
				if (((CCultivationStatusTriggerInfo)(this)).TriggerType != EStatusTriggerType.EmptyPlaceholder)
				{
					goto __obf_state_1005_0;
				}
				goto IL_0216;
			__obf_state_1005_default:
				{
					if (((CCultivationStatusTriggerInfo)(this)).Id != 0)
					{
						goto __obf_state_1005_5;
					}
					goto IL_029d;
				}
			IL_0083:
				goto __obf_state_1005_8;
			IL_0216:
				goto __obf_state_1005_12;
			IL_0133:
				goto __obf_state_1005_1;
			IL_01b8:
				goto __obf_state_1005_4;
			IL_029d:
				goto __obf_state_1005_9;
			IL_026d:
				goto __obf_state_1005_6;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((CCultivationStatusTriggerInfo)(this)).StageType != 0)
					{
						num = 2;
						continue;
					}
					goto IL_006b;
				case 8:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					if (((CCultivationStatusTriggerInfo)(this)).StageParam != EScheduleStageType.EmptyPlaceholder)
					{
						num = 10;
						continue;
					}
					goto IL_012b;
				case 3:
					if (((CCultivationStatusTriggerInfo)(this)).TriggerType != EStatusTriggerType.EmptyPlaceholder)
					{
						num = 6;
						continue;
					}
					goto IL_00af;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((CCultivationStatusTriggerInfo)(this)).Id != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0049;
				case 12:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CCultivationStatusTriggerInfo)(this)).Unified))))));
					goto IL_019f;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CCultivationStatusTriggerInfo)(this)).StageType));
					goto IL_006b;
				case 7:
					num2 += ((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(conditionList_)).CalculateSize((FieldCodec<Cfg.Commoncondition.CultivationStatusConditionBase>)(_repeated_conditionList_codec));
					if (((CCultivationStatusTriggerInfo)(this)).Probability != 0)
					{
						num = 13;
						continue;
					}
					goto IL_01aa;
				case 13:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CCultivationStatusTriggerInfo)(this)).Probability));
					goto IL_01aa;
				case 11:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CCultivationStatusTriggerInfo)(this)).Id))));
					goto IL_0049;
				case 4:
					if (((CCultivationStatusTriggerInfo)(this)).Unified != 0)
					{
						num = 12;
						continue;
					}
					goto IL_019f;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((CCultivationStatusTriggerInfo)(this)).StageParam));
					goto IL_012b;
				case 6:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((CCultivationStatusTriggerInfo)(this)).TriggerType))));
						goto IL_00af;
					}
					IL_012b:
					num = 5;
					continue;
					IL_01aa:
					num = 4;
					continue;
					IL_019f:
					num = 8;
					continue;
					IL_0049:
					num = 3;
					continue;
					IL_006b:
					num = 7;
					continue;
					IL_00af:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationStatusTriggerInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1006_default;
			__obf_state_1006_2:
				((CCultivationStatusTriggerInfo)(this)).Probability = (((CCultivationStatusTriggerInfo)(other)).Probability);
				goto IL_00f6;
			__obf_state_1006_10:
				((CCultivationStatusTriggerInfo)(this)).TriggerType = (Cfg.Cultivation.EStatusTriggerType)((int)((CCultivationStatusTriggerInfo)(other)).TriggerType);
				goto IL_012d;
			__obf_state_1006_6:
				if (((CCultivationStatusTriggerInfo)(other)).Unified != 0)
				{
					goto __obf_state_1006_7;
				}
				goto IL_017f;
			__obf_state_1006_1:
				((CCultivationStatusTriggerInfo)(this)).Id = (((CCultivationStatusTriggerInfo)(other)).Id);
				goto IL_018a;
			__obf_state_1006_12:
				((CCultivationStatusTriggerInfo)(this)).StageType = (((CCultivationStatusTriggerInfo)(other)).StageType);
				goto IL_0174;
			__obf_state_1006_3:
				((CCultivationStatusTriggerInfo)(this)).StageParam = (Cfg.Cultivation.EScheduleStageType)((int)((CCultivationStatusTriggerInfo)(other)).StageParam);
				goto IL_0122;
			__obf_state_1006_default:
				if (((CCultivationStatusTriggerInfo)(other)).Id != 0)
				{
					goto __obf_state_1006_1;
				}
				goto IL_018a;
			__obf_state_1006_0:
				if (((CCultivationStatusTriggerInfo)(other)).StageType != 0)
				{
					goto __obf_state_1006_12;
				}
				goto IL_0174;
			__obf_state_1006_5:
				if (((CCultivationStatusTriggerInfo)(other)).TriggerType != EStatusTriggerType.EmptyPlaceholder)
				{
					goto __obf_state_1006_10;
				}
				goto IL_012d;
			__obf_state_1006_7:
				((CCultivationStatusTriggerInfo)(this)).Unified = (((CCultivationStatusTriggerInfo)(other)).Unified);
				goto IL_017f;
			__obf_state_1006_9:
				if (((CCultivationStatusTriggerInfo)(other)).StageParam != EScheduleStageType.EmptyPlaceholder)
				{
					goto __obf_state_1006_3;
				}
				goto IL_0122;
			__obf_state_1006_11:
				((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(conditionList_)).Add((IEnumerable<Cfg.Commoncondition.CultivationStatusConditionBase>)(other.conditionList_));
				if (((CCultivationStatusTriggerInfo)(other)).Probability != 0)
				{
					goto __obf_state_1006_2;
				}
				goto IL_00f6;
			__obf_state_1006_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00f6:
				goto __obf_state_1006_6;
			IL_017f:
				goto __obf_state_1006_8;
			IL_012d:
				goto __obf_state_1006_9;
			IL_0122:
				goto __obf_state_1006_0;
			IL_0174:
				goto __obf_state_1006_11;
			IL_018a:
				goto __obf_state_1006_5;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 > (uint)(24)) ? 11 : 1);
						continue;
					case 4:
						num = ((num2 != (uint)(2107430259 ^ 0x7D9CD543)) ? 6 : 5);
						continue;
					case 12:
						((RepeatedField<Cfg.Commoncondition.CultivationStatusConditionBase>)(conditionList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Commoncondition.CultivationStatusConditionBase>)(_repeated_conditionList_codec));
						break;
					case 14:
						num = ((num2 == (uint)16) ? 16 : 15);
						continue;
					case 1:
						num = ((num2 != (uint)8) ? 14 : 8);
						continue;
					case 17:
						((CCultivationStatusTriggerInfo)(this)).StageParam = (Cfg.Cultivation.EScheduleStageType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 5:
						((CCultivationStatusTriggerInfo)(this)).Probability = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						((CCultivationStatusTriggerInfo)(this)).TriggerType = (Cfg.Cultivation.EStatusTriggerType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 15:
						if (num2 != (uint)(24))
						{
							goto IL_0161;
						}
						num = 17;
						continue;
					case 9:
						((CCultivationStatusTriggerInfo)(this)).StageType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 0:
						if (num2 == (uint)(42))
						{
							num = 12;
							continue;
						}
						goto IL_0161;
					case 3:
						num = ((num2 == (uint)32) ? 9 : 0);
						continue;
					case 11:
						num = ((num2 > (uint)(42)) ? 4 : 3);
						continue;
					case 10:
						((CCultivationStatusTriggerInfo)(this)).Unified = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						((CCultivationStatusTriggerInfo)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						{
							if (num2 == (uint)56)
							{
								num = 10;
								continue;
							}
							goto IL_0161;
						}
						IL_0161:
						num = 13;
						continue;
					}
					break;
				}
			}
		}
	}
}
