namespace Cfg.Cultivation
{
	public sealed class CCultivationStageSkip : IMessage<CCultivationStageSkip>, IMessage, IEquatable<CCultivationStageSkip>, IDeepCloneable<CCultivationStageSkip>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationStageSkip> _parser = new MessageParser<CCultivationStageSkip>(() => new CCultivationStageSkip());

		private UnknownFieldSet _unknownFields;

		public const int ScheduleIDFieldNumber = 1;

		private int scheduleID_;

		public const int StageSkipFieldNumber = 2;

		private EScheduleStageType stageSkip_;

		public const int EnterStageFieldNumber = 3;

		private EScheduleStageType enterStage_;

		public const int BattleResultFieldNumber = 4;

		private global::Cfg.Dungeonconf.EBattleResultType battleResult_;

		public const int AssistStarEffectListFieldNumber = 5;

		private static readonly FieldCodec<StageSkipBase> _repeated_assistStarEffectList_codec = FieldCodec.ForMessage(((uint)(42)), (MessageParser<StageSkipBase>)(StageSkipBase.Parser));

		private readonly RepeatedField<StageSkipBase> assistStarEffectList_ = new RepeatedField<StageSkipBase>();

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationStageSkip> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[43];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CCultivationStageSkip.Descriptor;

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
		public EScheduleStageType StageSkip
		{
			get
			{
				return stageSkip_;
			}
			set
			{
				stageSkip_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EScheduleStageType EnterStage
		{
			get
			{
				return enterStage_;
			}
			set
			{
				enterStage_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Dungeonconf.EBattleResultType BattleResult
		{
			get
			{
				return battleResult_;
			}
			set
			{
				battleResult_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<StageSkipBase> AssistStarEffectList => assistStarEffectList_;

		[DebuggerNonUserCode]
		public CCultivationStageSkip()
		{
		}

		[DebuggerNonUserCode]
		public CCultivationStageSkip(CCultivationStageSkip other)
			: this()
		{
			scheduleID_ = other.scheduleID_;
			stageSkip_ = other.stageSkip_;
			enterStage_ = other.enterStage_;
			battleResult_ = other.battleResult_;
			assistStarEffectList_ = ((RepeatedField<StageSkipBase>)(other.assistStarEffectList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCultivationStageSkip Clone()
		{
			return new CCultivationStageSkip(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CCultivationStageSkip)(this)).Equals((CCultivationStageSkip)(other as CCultivationStageSkip));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationStageSkip other)
		{
			int num = ((other != null) ? 7 : 9);
			while (true)
			{
				switch (num)
				{
				case 11:
					num = ((((CCultivationStageSkip)(this)).StageSkip == ((CCultivationStageSkip)(other)).StageSkip) ? 12 : 0);
					break;
				case 4:
					return (byte)(0) != 0;
				case 13:
					num = ((((CCultivationStageSkip)(this)).BattleResult != ((CCultivationStageSkip)(other)).BattleResult) ? 8 : 5);
					break;
				case 7:
					num = ((other == this) ? 3 : 1);
					break;
				case 8:
					return (byte)(0) != 0;
				case 1:
					num = ((((CCultivationStageSkip)(this)).ScheduleID != ((CCultivationStageSkip)(other)).ScheduleID) ? 10 : 11);
					break;
				case 6:
					return (byte)(0) != 0;
				case 12:
					num = ((((CCultivationStageSkip)(this)).EnterStage != ((CCultivationStageSkip)(other)).EnterStage) ? 4 : 13);
					break;
				default:
					return (byte)(0) != 0;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(1) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((!((RepeatedField<StageSkipBase>)(assistStarEffectList_)).Equals((RepeatedField<StageSkipBase>)(other.assistStarEffectList_))) ? 6 : 2);
					break;
				case 2:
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
					if (((CCultivationStageSkip)(this)).StageSkip != EScheduleStageType.EmptyPlaceholder)
					{
						num = 5;
						continue;
					}
					goto IL_0141;
				case 0:
					num2 = ExprUtility.Xor((num2), (((CCultivationStageSkip)(this)).ScheduleID.GetHashCode()));
					goto IL_0159;
				case 9:
					if (((CCultivationStageSkip)(this)).EnterStage != EScheduleStageType.EmptyPlaceholder)
					{
						num = 6;
						continue;
					}
					goto IL_00ff;
				case 2:
					num2 = ExprUtility.Xor((num2), (assistStarEffectList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					num2 ^= ((CCultivationStageSkip)(this)).BattleResult.GetHashCode();
					goto IL_014d;
				case 6:
					num2 ^= ((CCultivationStageSkip)(this)).EnterStage.GetHashCode();
					goto IL_00ff;
				case 5:
					num2 ^= ((CCultivationStageSkip)(this)).StageSkip.GetHashCode();
					goto IL_0141;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CCultivationStageSkip)(this)).ScheduleID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0159;
				case 7:
					{
						if (((CCultivationStageSkip)(this)).BattleResult != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
						{
							num = 4;
							continue;
						}
						goto IL_014d;
					}
					IL_0159:
					num = 8;
					continue;
					IL_014d:
					num = 2;
					continue;
					IL_0141:
					num = 9;
					continue;
					IL_00ff:
					num = 7;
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
						goto __obf_state_987_default;
			__obf_state_987_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationStageSkip)(this)).ScheduleID));
				goto IL_0161;
			__obf_state_987_4:
				if (((CCultivationStageSkip)(this)).StageSkip != EScheduleStageType.EmptyPlaceholder)
				{
					goto __obf_state_987_3;
				}
				goto IL_00da;
			__obf_state_987_2:
				((RepeatedField<StageSkipBase>)(assistStarEffectList_)).WriteTo(ref output, (FieldCodec<StageSkipBase>)(_repeated_assistStarEffectList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_987_7;
				}
				return;
			__obf_state_987_1:
				if (((CCultivationStageSkip)(this)).EnterStage != EScheduleStageType.EmptyPlaceholder)
				{
					goto __obf_state_987_5;
				}
				goto IL_014b;
			__obf_state_987_9:
				if (((CCultivationStageSkip)(this)).BattleResult != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
				{
					goto __obf_state_987_0;
				}
				goto IL_0156;
			__obf_state_987_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CCultivationStageSkip)(this)).StageSkip));
				goto IL_00da;
			__obf_state_987_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CCultivationStageSkip)(this)).BattleResult));
				goto IL_0156;
			__obf_state_987_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CCultivationStageSkip)(this)).EnterStage));
				goto IL_014b;
			__obf_state_987_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_987_default:
				{
					if (((CCultivationStageSkip)(this)).ScheduleID != 0)
					{
						goto __obf_state_987_6;
					}
					goto IL_0161;
				}
			IL_0161:
				goto __obf_state_987_4;
			IL_0156:
				goto __obf_state_987_2;
			IL_00da:
				goto __obf_state_987_1;
			IL_014b:
				goto __obf_state_987_9;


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
				case 4:
					if (((CCultivationStageSkip)(this)).BattleResult != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
					{
						num = 1;
						continue;
					}
					goto IL_01d7;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CCultivationStageSkip)(this)).ScheduleID));
					goto IL_017d;
				case 7:
					if (((CCultivationStageSkip)(this)).StageSkip != EScheduleStageType.EmptyPlaceholder)
					{
						num = 8;
						continue;
					}
					goto IL_0188;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((CCultivationStageSkip)(this)).BattleResult))));
					goto IL_01d7;
				case 6:
					if (((CCultivationStageSkip)(this)).EnterStage != EScheduleStageType.EmptyPlaceholder)
					{
						num = 5;
						continue;
					}
					goto IL_00fc;
				case 3:
					num2 = ExprUtility.Add((num2), (((RepeatedField<StageSkipBase>)(assistStarEffectList_)).CalculateSize((FieldCodec<StageSkipBase>)(_repeated_assistStarEffectList_codec))));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((CCultivationStageSkip)(this)).EnterStage))));
					goto IL_00fc;
				case 8:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((CCultivationStageSkip)(this)).StageSkip))));
					goto IL_0188;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = 0;
						if (((CCultivationStageSkip)(this)).ScheduleID != 0)
						{
							num = 0;
							continue;
						}
						goto IL_017d;
					}
					IL_017d:
					num = 7;
					continue;
					IL_00fc:
					num = 4;
					continue;
					IL_01d7:
					num = 3;
					continue;
					IL_0188:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationStageSkip other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_988_default;
			__obf_state_988_5:
				if (((CCultivationStageSkip)(other)).StageSkip != EScheduleStageType.EmptyPlaceholder)
				{
					goto __obf_state_988_2;
				}
				goto IL_0070;
			__obf_state_988_3:
				((CCultivationStageSkip)(this)).ScheduleID = (((CCultivationStageSkip)(other)).ScheduleID);
				goto IL_0137;
			__obf_state_988_4:
				if (((CCultivationStageSkip)(other)).BattleResult != global::Cfg.Dungeonconf.EBattleResultType.NotCare)
				{
					goto __obf_state_988_0;
				}
				goto IL_00c1;
			__obf_state_988_0:
				((CCultivationStageSkip)(this)).BattleResult = (Cfg.Dungeonconf.EBattleResultType)((int)((CCultivationStageSkip)(other)).BattleResult);
				goto IL_00c1;
			__obf_state_988_default:
				if (((CCultivationStageSkip)(other)).ScheduleID != 0)
				{
					goto __obf_state_988_3;
				}
				goto IL_0137;
			__obf_state_988_1:
				((CCultivationStageSkip)(this)).EnterStage = (Cfg.Cultivation.EScheduleStageType)((int)((CCultivationStageSkip)(other)).EnterStage);
				goto IL_0098;
			__obf_state_988_2:
				((CCultivationStageSkip)(this)).StageSkip = (Cfg.Cultivation.EScheduleStageType)((int)((CCultivationStageSkip)(other)).StageSkip);
				goto IL_0070;
			__obf_state_988_8:
				if (((CCultivationStageSkip)(other)).EnterStage != EScheduleStageType.EmptyPlaceholder)
				{
					goto __obf_state_988_1;
				}
				goto IL_0098;
			__obf_state_988_7:
				{
					((RepeatedField<StageSkipBase>)(assistStarEffectList_)).Add((IEnumerable<StageSkipBase>)(other.assistStarEffectList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0137:
				goto __obf_state_988_5;
			IL_0098:
				goto __obf_state_988_4;
			IL_0070:
				goto __obf_state_988_8;
			IL_00c1:
				goto __obf_state_988_7;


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
				int num = 11;
				while (true)
				{
					switch (num)
					{
					case 1:
						((CCultivationStageSkip)(this)).StageSkip = (Cfg.Cultivation.EScheduleStageType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 10:
						((RepeatedField<StageSkipBase>)(assistStarEffectList_)).AddEntriesFrom(ref input, (FieldCodec<StageSkipBase>)(_repeated_assistStarEffectList_codec));
						break;
					case 6:
						((CCultivationStageSkip)(this)).ScheduleID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						num = ((num2 != (uint)8) ? 4 : 6);
						continue;
					case 4:
						if (num2 != (uint)16)
						{
							goto IL_0199;
						}
						num = 1;
						continue;
					case 5:
						((CCultivationStageSkip)(this)).EnterStage = (Cfg.Cultivation.EScheduleStageType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 <= (uint)16) ? 3 : 8);
						continue;
					case 8:
						num = ((num2 != (uint)(24)) ? 2 : 5);
						continue;
					case 7:
						if (num2 == (uint)(42))
						{
							num = 10;
							continue;
						}
						goto IL_0199;
					case 12:
						((CCultivationStageSkip)(this)).BattleResult = (Cfg.Dungeonconf.EBattleResultType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 2:
						{
							num = ((num2 != (uint)32) ? 7 : 12);
							continue;
						}
						IL_0199:
						num = 9;
						continue;
					}
					break;
				}
			}
		}
	}
}
