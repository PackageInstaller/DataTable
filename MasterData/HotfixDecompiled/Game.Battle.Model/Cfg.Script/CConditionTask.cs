namespace Cfg.Script
{
	public sealed class CConditionTask : IMessage<CConditionTask>, IMessage, IEquatable<CConditionTask>, IDeepCloneable<CConditionTask>, IBufferMessage
	{
		public enum ValueOneofCase
		{
			None = 0,
			CTCheckBoardTotalStar = 34,
			CTCheckBoardLogic = 48,
			CTCheckRoundSceneFeature = 28,
			CTCheckLinkCharacterAttr = 1,
			CTCheckAnyTeamApZero = 27,
			CTCheckBuffChessValueCheck = 40,
			CTCheckTeamPerception = 49,
			CTCheckCharacterRangeChessCnt = 43,
			CTCheckChessBuffCell = 41,
			CTCompareNumeric = 2,
			CTCheckRange = 17,
			CTCheckRound = 9,
			CTCheckState = 15,
			CTOnAir = 10,
			CTCheckBuffCellAllUnlock = 47,
			CTCheckTurnCnt = 19,
			CTLastBeHitSkillTag = 20,
			CTCheckPerform = 24,
			CTIsCharacterActive = 11,
			CTCheckTeamMemberCnt = 26,
			CTCheckBuffCharacterCnt = 42,
			CTCheckPuppetShowState = 31,
			CTCheckVkeyInput = 30,
			CTCheckChessCnt = 32,
			CTCheckChessTag = 38,
			CTCheckEnemyCurMemberConfigID = 14,
			CTCompareTwoNumeric = 6,
			CTCompareExpression = 5,
			CTCompareTeamMemberNumericByVType = 4,
			CTCheckRoundFirstTurn = 22,
			CTCheckCharacterMaxOrMin = 45,
			CTCheckSpChapter = 8,
			CTCheckSpChapterTurnNum = 25,
			CTCheckRoundStart = 23,
			CTCompareTeamMemberNum = 7,
			CTCompareTeamMemberNumericByIdx = 3,
			CTCheckFirstAttack = 21,
			CTCheckCharacterArea = 46,
			CTCheckCharacterAttr = 44,
			CTCheckCurMemberConfigID = 13,
			CTCheckExecutant = 12,
			CTCheckCharacterChessCnt = 33,
			CTCheckEventState = 29,
			CTCheckBattleEnd = 39,
			CTLastTurnPerform = 18,
			CTCheckChessLevel = 36,
			CTCheckCharacterChessNumeric = 37,
			CTCheckRecovery = 16,
			CTCheckFeatureActivated = 35
		}

		private static readonly MessageParser<CConditionTask> _parser = new MessageParser<CConditionTask>(() => new CConditionTask());

		private UnknownFieldSet _unknownFields;

		public const int CTCheckBoardTotalStarFieldNumber = 34;

		public const int CTCheckBoardLogicFieldNumber = 48;

		public const int CTCheckRoundSceneFeatureFieldNumber = 28;

		public const int CTCheckLinkCharacterAttrFieldNumber = 1;

		public const int CTCheckAnyTeamApZeroFieldNumber = 27;

		public const int CTCheckBuffChessValueCheckFieldNumber = 40;

		public const int CTCheckTeamPerceptionFieldNumber = 49;

		public const int CTCheckCharacterRangeChessCntFieldNumber = 43;

		public const int CTCheckChessBuffCellFieldNumber = 41;

		public const int CTCompareNumericFieldNumber = 2;

		public const int CTCheckRangeFieldNumber = 17;

		public const int CTCheckRoundFieldNumber = 9;

		public const int CTCheckStateFieldNumber = 15;

		public const int CTOnAirFieldNumber = 10;

		public const int CTCheckBuffCellAllUnlockFieldNumber = 47;

		public const int CTCheckTurnCntFieldNumber = 19;

		public const int CTLastBeHitSkillTagFieldNumber = 20;

		public const int CTCheckPerformFieldNumber = 24;

		public const int CTIsCharacterActiveFieldNumber = 11;

		public const int CTCheckTeamMemberCntFieldNumber = 26;

		public const int CTCheckBuffCharacterCntFieldNumber = 42;

		public const int CTCheckPuppetShowStateFieldNumber = 31;

		public const int CTCheckVkeyInputFieldNumber = 30;

		public const int CTCheckChessCntFieldNumber = 32;

		public const int CTCheckChessTagFieldNumber = 38;

		public const int CTCheckEnemyCurMemberConfigIDFieldNumber = 14;

		public const int CTCompareTwoNumericFieldNumber = 6;

		public const int CTCompareExpressionFieldNumber = 5;

		public const int CTCompareTeamMemberNumericByVTypeFieldNumber = 4;

		public const int CTCheckRoundFirstTurnFieldNumber = 22;

		public const int CTCheckCharacterMaxOrMinFieldNumber = 45;

		public const int CTCheckSpChapterFieldNumber = 8;

		public const int CTCheckSpChapterTurnNumFieldNumber = 25;

		public const int CTCheckRoundStartFieldNumber = 23;

		public const int CTCompareTeamMemberNumFieldNumber = 7;

		public const int CTCompareTeamMemberNumericByIdxFieldNumber = 3;

		public const int CTCheckFirstAttackFieldNumber = 21;

		public const int CTCheckCharacterAreaFieldNumber = 46;

		public const int CTCheckCharacterAttrFieldNumber = 44;

		public const int CTCheckCurMemberConfigIDFieldNumber = 13;

		public const int CTCheckExecutantFieldNumber = 12;

		public const int CTCheckCharacterChessCntFieldNumber = 33;

		public const int CTCheckEventStateFieldNumber = 29;

		public const int CTCheckBattleEndFieldNumber = 39;

		public const int CTLastTurnPerformFieldNumber = 18;

		public const int CTCheckChessLevelFieldNumber = 36;

		public const int CTCheckCharacterChessNumericFieldNumber = 37;

		public const int CTCheckRecoveryFieldNumber = 16;

		public const int CTCheckFeatureActivatedFieldNumber = 35;

		private object value_;

		private ValueOneofCase valueCase_;

		[DebuggerNonUserCode]
		public static MessageParser<CConditionTask> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[16];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CConditionTask.Descriptor;

		[DebuggerNonUserCode]
		public CT_CheckBoardTotalStar CTCheckBoardTotalStar
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)34)
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckBoardTotalStar)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 3:
						cConditionTask2 = cConditionTask3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 2:
						cConditionTask2 = cConditionTask3;
						num3 = 34;
						goto IL_0064;
					case 1:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 2;
					}
					else
					{
						cConditionTask3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckBoardLogic CTCheckBoardLogic
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((2107430259), (2107430211)))
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckBoardLogic)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 2:
						cConditionTask2 = cConditionTask3;
						num3 = 2107430259 ^ 0x7D9CD543;
						goto IL_0061;
					case 0:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_0061;
					case 3:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 2;
					}
					else
					{
						cConditionTask3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckRoundSceneFeature CTCheckRoundSceneFeature
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)28)
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckRoundSceneFeature)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 1:
						cConditionTask2 = cConditionTask3;
						num3 = 28;
						goto IL_0064;
					case 3:
						cConditionTask2 = cConditionTask3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 2:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 1;
					}
					else
					{
						cConditionTask3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckLinkCharacterAttr CTCheckLinkCharacterAttr
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(1))
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckLinkCharacterAttr)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 0:
						cConditionTask2 = cConditionTask3;
						num3 = ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0073;
					case 1:
						cConditionTask2 = cConditionTask3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0073;
					case 3:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0073:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 0;
					}
					else
					{
						cConditionTask3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckAnyTeamApZero CTCheckAnyTeamApZero
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(0x663CB294 ^ 1715253903))
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckAnyTeamApZero)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 3:
						cConditionTask2 = cConditionTask3;
						num3 = 0x663CB294 ^ 1715253903;
						goto IL_0061;
					case 0:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_0061;
					case 2:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 3;
					}
					else
					{
						cConditionTask3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckBuffChessValueCheck CTCheckBuffChessValueCheck
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(40))
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckBuffChessValueCheck)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 1:
						cConditionTask2 = cConditionTask3;
						num3 = 40;
						goto IL_006a;
					case 3:
						cConditionTask2 = cConditionTask3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 0:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 1;
					}
					else
					{
						cConditionTask3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckTeamPerception CTCheckTeamPerception
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Multiply((1701099547), (-457783901)))
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckTeamPerception)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 0:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_0061;
					case 1:
						cConditionTask2 = cConditionTask3;
						num3 = 49;
						goto IL_0061;
					case 2:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 1;
					}
					else
					{
						cConditionTask3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckCharacterRangeChessCnt CTCheckCharacterRangeChessCnt
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(43))
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckCharacterRangeChessCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 1:
						cConditionTask2 = cConditionTask3;
						num3 = 43;
						goto IL_0061;
					case 3:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_0061;
					case 2:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 1;
					}
					else
					{
						cConditionTask3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckChessBuffCell CTCheckChessBuffCell
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(41))
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckChessBuffCell)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 0:
						cConditionTask2 = cConditionTask3;
						num3 = 41;
						goto IL_0061;
					case 2:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_0061;
					case 3:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 0;
					}
					else
					{
						cConditionTask3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CompareNumeric CTCompareNumeric
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)2)
						{
							return null;
						}
						break;
					case 0:
						return (CT_CompareNumeric)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 0:
						cConditionTask2 = cConditionTask3;
						num3 = 2;
						goto IL_005b;
					case 2:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_005b;
					case 3:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 0;
					}
					else
					{
						cConditionTask3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckRange CTCheckRange
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)17)
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckRange)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 0:
						cConditionTask2 = cConditionTask3;
						num3 = 17;
						goto IL_005b;
					case 1:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_005b;
					case 3:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 0;
					}
					else
					{
						cConditionTask3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckRound CTCheckRound
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)9)
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckRound)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 3:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_005b;
					case 2:
						cConditionTask2 = cConditionTask3;
						num3 = 9;
						goto IL_005b;
					case 1:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 2;
					}
					else
					{
						cConditionTask3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckState CTCheckState
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(0x7FE0CA88 ^ 2145438343))
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckState)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 2:
						cConditionTask2 = cConditionTask3;
						num3 = ExprUtility.Xor((2145438344), (2145438343));
						goto IL_006a;
					case 0:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_006a;
					case 3:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 2;
					}
					else
					{
						cConditionTask3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_OnAir CTOnAir
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(10))
						{
							return null;
						}
						break;
					case 0:
						return (CT_OnAir)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 0:
						cConditionTask2 = cConditionTask3;
						num3 = ExprUtility.Add((-201418147), (201418157));
						goto IL_006a;
					case 2:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_006a;
					case 3:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 0;
					}
					else
					{
						cConditionTask3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckBuffCellAllUnlock CTCheckBuffCellAllUnlock
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)47)
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckBuffCellAllUnlock)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 2:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_005b;
					case 1:
						cConditionTask2 = cConditionTask3;
						num3 = 47;
						goto IL_005b;
					case 0:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 1;
					}
					else
					{
						cConditionTask3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckTurnCnt CTCheckTurnCnt
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(19))
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckTurnCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 0:
						cConditionTask2 = cConditionTask3;
						num3 = 19;
						goto IL_006a;
					case 1:
						cConditionTask2 = cConditionTask3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 3:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 0;
					}
					else
					{
						cConditionTask3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_LastBeHitSkillTag CTLastBeHitSkillTag
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Multiply((-875938825), (1760768908)))
						{
							return null;
						}
						break;
					case 0:
						return (CT_LastBeHitSkillTag)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 3:
						cConditionTask2 = cConditionTask3;
						num3 = 20;
						goto IL_0061;
					case 0:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_0061;
					case 2:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 3;
					}
					else
					{
						cConditionTask3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckPerform CTCheckPerform
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckPerform)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 2:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_0061;
					case 3:
						cConditionTask2 = cConditionTask3;
						num3 = 24;
						goto IL_0061;
					case 0:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 3;
					}
					else
					{
						cConditionTask3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_IsCharacterActive CTIsCharacterActive
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(11))
						{
							return null;
						}
						break;
					case 0:
						return (CT_IsCharacterActive)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 0:
						cConditionTask2 = cConditionTask3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 3:
						cConditionTask2 = cConditionTask3;
						num3 = 11;
						goto IL_006a;
					case 2:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 3;
					}
					else
					{
						cConditionTask3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckTeamMemberCnt CTCheckTeamMemberCnt
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(26))
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckTeamMemberCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 1:
						cConditionTask2 = cConditionTask3;
						num3 = ExprUtility.Add((2138361805), (-2138361779));
						goto IL_006a;
					case 3:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_006a;
					case 2:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 1;
					}
					else
					{
						cConditionTask3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckBuffCharacterCnt CTCheckBuffCharacterCnt
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(42))
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckBuffCharacterCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 0:
						cConditionTask2 = cConditionTask3;
						num3 = 42;
						goto IL_0061;
					case 1:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_0061;
					case 3:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 0;
					}
					else
					{
						cConditionTask3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckPuppetShowState CTCheckPuppetShowState
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(31))
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckPuppetShowState)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 1:
						cConditionTask2 = cConditionTask3;
						num3 = ExprUtility.Add((-883016648), (883016679));
						goto IL_006a;
					case 3:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_006a;
					case 2:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 1;
					}
					else
					{
						cConditionTask3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckVkeyInput CTCheckVkeyInput
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(0x23965891 ^ 597055631))
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckVkeyInput)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 0:
						cConditionTask2 = cConditionTask3;
						num3 = 0x23965891 ^ 597055631;
						goto IL_006a;
					case 2:
						cConditionTask2 = cConditionTask3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 3:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 0;
					}
					else
					{
						cConditionTask3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckChessCnt CTCheckChessCnt
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)32)
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckChessCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 0:
						cConditionTask2 = cConditionTask3;
						num3 = 32;
						goto IL_005b;
					case 1:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_005b;
					case 3:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 0;
					}
					else
					{
						cConditionTask3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckChessTag CTCheckChessTag
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)38)
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckChessTag)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 1:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_005b;
					case 3:
						cConditionTask2 = cConditionTask3;
						num3 = 38;
						goto IL_005b;
					case 0:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 3;
					}
					else
					{
						cConditionTask3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckEnemyCurMemberConfigID CTCheckEnemyCurMemberConfigID
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(14))
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckEnemyCurMemberConfigID)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 0:
						cConditionTask2 = cConditionTask3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 1:
						cConditionTask2 = cConditionTask3;
						num3 = 14;
						goto IL_006a;
					case 2:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 1;
					}
					else
					{
						cConditionTask3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CompareTwoNumeric CTCompareTwoNumeric
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)6)
						{
							return null;
						}
						break;
					case 0:
						return (CT_CompareTwoNumeric)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 1:
						cConditionTask2 = cConditionTask3;
						num3 = 6;
						goto IL_005b;
					case 3:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_005b;
					case 2:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 1;
					}
					else
					{
						cConditionTask3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CompareExpression CTCompareExpression
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)5)
						{
							return null;
						}
						break;
					case 0:
						return (CT_CompareExpression)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 3:
						cConditionTask2 = cConditionTask3;
						num3 = 5;
						goto IL_005b;
					case 1:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_005b;
					case 0:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 3;
					}
					else
					{
						cConditionTask3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CompareTeamMemberNumericByVType CTCompareTeamMemberNumericByVType
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(4))
						{
							return null;
						}
						break;
					case 0:
						return (CT_CompareTeamMemberNumericByVType)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 1:
						cConditionTask2 = cConditionTask3;
						num3 = ExprUtility.Add((2018297415), (-2018297411));
						goto IL_006a;
					case 3:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_006a;
					case 2:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 1;
					}
					else
					{
						cConditionTask3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckRoundFirstTurn CTCheckRoundFirstTurn
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(22))
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckRoundFirstTurn)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 2:
						cConditionTask2 = cConditionTask3;
						num3 = ExprUtility.Multiply((-1705688535), (-2088206810));
						goto IL_006a;
					case 0:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_006a;
					case 3:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 2;
					}
					else
					{
						cConditionTask3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckCharacterMaxOrMin CTCheckCharacterMaxOrMin
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(45))
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckCharacterMaxOrMin)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 0:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_0061;
					case 1:
						cConditionTask2 = cConditionTask3;
						num3 = 45;
						goto IL_0061;
					case 2:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 1;
					}
					else
					{
						cConditionTask3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckSpChapter CTCheckSpChapter
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)8)
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckSpChapter)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 0:
						cConditionTask2 = cConditionTask3;
						num3 = 8;
						goto IL_005b;
					case 1:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_005b;
					case 3:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 0;
					}
					else
					{
						cConditionTask3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckSpChapterTurnNum CTCheckSpChapterTurnNum
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(25))
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckSpChapterTurnNum)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 2:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_0061;
					case 1:
						cConditionTask2 = cConditionTask3;
						num3 = 25;
						goto IL_0061;
					case 0:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 1;
					}
					else
					{
						cConditionTask3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckRoundStart CTCheckRoundStart
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)23)
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckRoundStart)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 2:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_005b;
					case 1:
						cConditionTask2 = cConditionTask3;
						num3 = 23;
						goto IL_005b;
					case 0:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 1;
					}
					else
					{
						cConditionTask3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CompareTeamMemberNum CTCompareTeamMemberNum
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)7)
						{
							return null;
						}
						break;
					case 0:
						return (CT_CompareTeamMemberNum)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 3:
						cConditionTask2 = cConditionTask3;
						num3 = 7;
						goto IL_005b;
					case 0:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_005b;
					case 2:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 3;
					}
					else
					{
						cConditionTask3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CompareTeamMemberNumericByIdx CTCompareTeamMemberNumericByIdx
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)3)
						{
							return null;
						}
						break;
					case 0:
						return (CT_CompareTeamMemberNumericByIdx)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 0:
						cConditionTask2 = cConditionTask3;
						num3 = 3;
						goto IL_005b;
					case 1:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_005b;
					case 3:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 0;
					}
					else
					{
						cConditionTask3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckFirstAttack CTCheckFirstAttack
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((-225272162), (225272183)))
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckFirstAttack)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 3:
						cConditionTask2 = cConditionTask3;
						num3 = 21;
						goto IL_0061;
					case 2:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_0061;
					case 0:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 3;
					}
					else
					{
						cConditionTask3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckCharacterArea CTCheckCharacterArea
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(46))
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckCharacterArea)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 2:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_0061;
					case 1:
						cConditionTask2 = cConditionTask3;
						num3 = 46;
						goto IL_0061;
					case 0:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 1;
					}
					else
					{
						cConditionTask3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckCharacterAttr CTCheckCharacterAttr
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((-1719841873), (-1719841917)))
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckCharacterAttr)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 3:
						cConditionTask2 = cConditionTask3;
						num3 = 44;
						goto IL_0061;
					case 1:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_0061;
					case 0:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 3;
					}
					else
					{
						cConditionTask3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckCurMemberConfigID CTCheckCurMemberConfigID
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)13)
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckCurMemberConfigID)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 2:
						cConditionTask2 = cConditionTask3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 3:
						cConditionTask2 = cConditionTask3;
						num3 = 13;
						goto IL_0064;
					case 0:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 3;
					}
					else
					{
						cConditionTask3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckExecutant CTCheckExecutant
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(12))
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckExecutant)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 0:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_0061;
					case 3:
						cConditionTask2 = cConditionTask3;
						num3 = 12;
						goto IL_0061;
					case 2:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 3;
					}
					else
					{
						cConditionTask3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckCharacterChessCnt CTCheckCharacterChessCnt
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(33))
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckCharacterChessCnt)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 0:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_006a;
					case 1:
						cConditionTask2 = cConditionTask3;
						num3 = ExprUtility.Add((-1712765078), (1712765111));
						goto IL_006a;
					case 2:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 1;
					}
					else
					{
						cConditionTask3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckEventState CTCheckEventState
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((886044102), (886044123)))
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckEventState)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 2:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_0061;
					case 1:
						cConditionTask2 = cConditionTask3;
						num3 = 29;
						goto IL_0061;
					case 0:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 1;
					}
					else
					{
						cConditionTask3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckBattleEnd CTCheckBattleEnd
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((211491680), (-211491641)))
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckBattleEnd)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 1:
						cConditionTask2 = cConditionTask3;
						num3 = 39;
						goto IL_006a;
					case 3:
						cConditionTask2 = cConditionTask3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 2:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 1;
					}
					else
					{
						cConditionTask3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_LastTurnPerform CTLastTurnPerform
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)18)
						{
							return null;
						}
						break;
					case 0:
						return (CT_LastTurnPerform)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 3:
						cConditionTask2 = cConditionTask3;
						num3 = 18;
						goto IL_005b;
					case 2:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_005b;
					case 0:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 3;
					}
					else
					{
						cConditionTask3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckChessLevel CTCheckChessLevel
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)36)
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckChessLevel)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 0:
						cConditionTask2 = cConditionTask3;
						num3 = 36;
						goto IL_005b;
					case 2:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_005b;
					case 3:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 0;
					}
					else
					{
						cConditionTask3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckCharacterChessNumeric CTCheckCharacterChessNumeric
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)37)
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckCharacterChessNumeric)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 3:
						cConditionTask2 = cConditionTask3;
						num3 = 37;
						goto IL_005b;
					case 0:
						cConditionTask2 = cConditionTask3;
						num3 = 0;
						goto IL_005b;
					case 2:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 3;
					}
					else
					{
						cConditionTask3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckRecovery CTCheckRecovery
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)16)
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckRecovery)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 2:
						cConditionTask2 = cConditionTask3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 1:
						cConditionTask2 = cConditionTask3;
						num3 = 16;
						goto IL_0064;
					case 0:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 1;
					}
					else
					{
						cConditionTask3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckFeatureActivated CTCheckFeatureActivated
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Multiply((-1468429859), (1466438143)))
						{
							return null;
						}
						break;
					case 0:
						return (CT_CheckFeatureActivated)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CConditionTask cConditionTask3 = default;
				CConditionTask cConditionTask = default;
				int num2 = default;
				while (true)
				{
					CConditionTask cConditionTask2;
					int num3;
					switch (num)
					{
					case 2:
						cConditionTask2 = cConditionTask3;
						num3 = ExprUtility.Multiply((-1468429859), (1466438143));
						goto IL_0073;
					case 0:
						cConditionTask2 = cConditionTask3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0073;
					case 3:
						{
							cConditionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0073:
						num2 = num3;
						cConditionTask = cConditionTask2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cConditionTask3 = this;
						num = 2;
					}
					else
					{
						cConditionTask3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ValueOneofCase ValueCase => valueCase_;

		[DebuggerNonUserCode]
		public CConditionTask()
		{
		}

		[DebuggerNonUserCode]
		public CConditionTask(CConditionTask other)
		{
			int num = 46;
			while (true)
			{
				switch (num)
				{
				case 22:
					((Cfg.Script.CConditionTask)(this)).CTCheckCharacterAttr = (Cfg.Script.CT_CheckCharacterAttr)(((Cfg.Script.CT_CheckCharacterAttr)(((Cfg.Script.CConditionTask)(other)).CTCheckCharacterAttr)).Clone());
					goto IL_09cc;
				case 19:
					((Cfg.Script.CConditionTask)(this)).CTLastTurnPerform = (Cfg.Script.CT_LastTurnPerform)(((Cfg.Script.CT_LastTurnPerform)(((Cfg.Script.CConditionTask)(other)).CTLastTurnPerform)).Clone());
					goto IL_09cc;
				default:
				{
					this..ctor();
					ValueOneofCase valueOneofCase = ((Cfg.Script.CConditionTask)(other)).ValueCase;
					switch (valueOneofCase - ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					case ValueOneofCase.CTCheckChessLevel:
						num = 39;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckFirstAttack:
						num = 40;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckCurMemberConfigID:
						num = 30;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckAnyTeamApZero:
						num = 11;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckBuffChessValueCheck:
						num = 50;
						goto end_IL_0007;
					case ValueOneofCase.CTCompareTeamMemberNum:
						num = 4;
						goto end_IL_0007;
					case ValueOneofCase.CTCompareNumeric:
						num = 16;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckState:
						num = 24;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckChessBuffCell:
						num = 42;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckFeatureActivated:
						num = 36;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckBattleEnd:
						num = 44;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckRecovery:
						num = 2;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckChessTag:
						num = 12;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckPerform:
						num = 21;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckVkeyInput:
						num = 23;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckTeamMemberCnt:
						num = 0;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckExecutant:
						num = 43;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckCharacterArea:
						num = 10;
						goto end_IL_0007;
					case ValueOneofCase.CTCompareTeamMemberNumericByIdx:
						num = 25;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckCharacterChessCnt:
						num = 35;
						goto end_IL_0007;
					case ValueOneofCase.CTCompareExpression:
						num = 34;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckBoardLogic:
						num = 1;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckSpChapter:
						num = 48;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckRange:
						num = 19;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckRoundSceneFeature:
						num = 13;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckEventState:
						num = 15;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckCharacterRangeChessCnt:
						num = 22;
						goto end_IL_0007;
					case ValueOneofCase.None:
						num = 26;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckBoardTotalStar:
						num = 9;
						goto end_IL_0007;
					case ValueOneofCase.CTCompareTwoNumeric:
						num = 6;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckChessCnt:
						num = 18;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckBuffCellAllUnlock:
						num = 17;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckBuffCharacterCnt:
						num = 47;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckLinkCharacterAttr:
						num = 38;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckTurnCnt:
						num = 32;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckEnemyCurMemberConfigID:
						num = 14;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckRoundStart:
						num = 7;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckRound:
						num = 20;
						goto end_IL_0007;
					case ValueOneofCase.CTIsCharacterActive:
						num = 8;
						goto end_IL_0007;
					case ValueOneofCase.CTLastBeHitSkillTag:
						num = 29;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckCharacterMaxOrMin:
						num = 45;
						goto end_IL_0007;
					case ValueOneofCase.CTOnAir:
						num = 33;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckCharacterChessNumeric:
						num = 5;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckCharacterAttr:
						num = 37;
						goto end_IL_0007;
					case ValueOneofCase.CTLastTurnPerform:
						num = 49;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckRoundFirstTurn:
						num = 41;
						goto end_IL_0007;
					case ValueOneofCase.CTCompareTeamMemberNumericByVType:
						num = 31;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckSpChapterTurnNum:
						num = 27;
						goto end_IL_0007;
					case ValueOneofCase.CTCheckPuppetShowState:
						num = 28;
						goto end_IL_0007;
					}
					goto IL_09cc;
				}
				case 38:
					((Cfg.Script.CConditionTask)(this)).CTCompareNumeric = (Cfg.Script.CT_CompareNumeric)(((Cfg.Script.CT_CompareNumeric)(((Cfg.Script.CConditionTask)(other)).CTCompareNumeric)).Clone());
					goto IL_09cc;
				case 15:
					((Cfg.Script.CConditionTask)(this)).CTCheckVkeyInput = (Cfg.Script.CT_CheckVkeyInput)(((Cfg.Script.CT_CheckVkeyInput)(((Cfg.Script.CConditionTask)(other)).CTCheckVkeyInput)).Clone());
					goto IL_09cc;
				case 28:
					((Cfg.Script.CConditionTask)(this)).CTCheckChessCnt = (Cfg.Script.CT_CheckChessCnt)(((Cfg.Script.CT_CheckChessCnt)(((Cfg.Script.CConditionTask)(other)).CTCheckChessCnt)).Clone());
					goto IL_09cc;
				case 17:
					((Cfg.Script.CConditionTask)(this)).CTCheckBoardLogic = (Cfg.Script.CT_CheckBoardLogic)(((Cfg.Script.CT_CheckBoardLogic)(((Cfg.Script.CConditionTask)(other)).CTCheckBoardLogic)).Clone());
					goto IL_09cc;
				case 11:
					((Cfg.Script.CConditionTask)(this)).CTCheckRoundSceneFeature = (Cfg.Script.CT_CheckRoundSceneFeature)(((Cfg.Script.CT_CheckRoundSceneFeature)(((Cfg.Script.CConditionTask)(other)).CTCheckRoundSceneFeature)).Clone());
					goto IL_09cc;
				case 6:
					((Cfg.Script.CConditionTask)(this)).CTCompareTeamMemberNum = (Cfg.Script.CT_CompareTeamMemberNum)(((Cfg.Script.CT_CompareTeamMemberNum)(((Cfg.Script.CConditionTask)(other)).CTCompareTeamMemberNum)).Clone());
					goto IL_09cc;
				case 4:
					((Cfg.Script.CConditionTask)(this)).CTCheckSpChapter = (Cfg.Script.CT_CheckSpChapter)(((Cfg.Script.CT_CheckSpChapter)(((Cfg.Script.CConditionTask)(other)).CTCheckSpChapter)).Clone());
					goto IL_09cc;
				case 20:
					((Cfg.Script.CConditionTask)(this)).CTOnAir = (Cfg.Script.CT_OnAir)(((Cfg.Script.CT_OnAir)(((Cfg.Script.CConditionTask)(other)).CTOnAir)).Clone());
					goto IL_09cc;
				case 44:
					((Cfg.Script.CConditionTask)(this)).CTCheckBuffChessValueCheck = (Cfg.Script.CT_CheckBuffChessValueCheck)(((Cfg.Script.CT_CheckBuffChessValueCheck)(((Cfg.Script.CConditionTask)(other)).CTCheckBuffChessValueCheck)).Clone());
					goto IL_09cc;
				case 21:
					((Cfg.Script.CConditionTask)(this)).CTCheckSpChapterTurnNum = (Cfg.Script.CT_CheckSpChapterTurnNum)(((Cfg.Script.CT_CheckSpChapterTurnNum)(((Cfg.Script.CConditionTask)(other)).CTCheckSpChapterTurnNum)).Clone());
					goto IL_09cc;
				case 35:
					((Cfg.Script.CConditionTask)(this)).CTCheckBoardTotalStar = (Cfg.Script.CT_CheckBoardTotalStar)(((Cfg.Script.CT_CheckBoardTotalStar)(((Cfg.Script.CConditionTask)(other)).CTCheckBoardTotalStar)).Clone());
					goto IL_09cc;
				case 8:
					((Cfg.Script.CConditionTask)(this)).CTCheckExecutant = (Cfg.Script.CT_CheckExecutant)(((Cfg.Script.CT_CheckExecutant)(((Cfg.Script.CConditionTask)(other)).CTCheckExecutant)).Clone());
					goto IL_09cc;
				case 32:
					((Cfg.Script.CConditionTask)(this)).CTLastBeHitSkillTag = (Cfg.Script.CT_LastBeHitSkillTag)(((Cfg.Script.CT_LastBeHitSkillTag)(((Cfg.Script.CConditionTask)(other)).CTLastBeHitSkillTag)).Clone());
					goto IL_09cc;
				case 5:
					((Cfg.Script.CConditionTask)(this)).CTCheckChessTag = (Cfg.Script.CT_CheckChessTag)(((Cfg.Script.CT_CheckChessTag)(((Cfg.Script.CConditionTask)(other)).CTCheckChessTag)).Clone());
					goto IL_09cc;
				case 30:
					((Cfg.Script.CConditionTask)(this)).CTCheckEnemyCurMemberConfigID = (Cfg.Script.CT_CheckEnemyCurMemberConfigID)(((Cfg.Script.CT_CheckEnemyCurMemberConfigID)(((Cfg.Script.CConditionTask)(other)).CTCheckEnemyCurMemberConfigID)).Clone());
					goto IL_09cc;
				case 7:
					((Cfg.Script.CConditionTask)(this)).CTCheckPerform = (Cfg.Script.CT_CheckPerform)(((Cfg.Script.CT_CheckPerform)(((Cfg.Script.CConditionTask)(other)).CTCheckPerform)).Clone());
					goto IL_09cc;
				case 42:
					((Cfg.Script.CConditionTask)(this)).CTCheckBuffCharacterCnt = (Cfg.Script.CT_CheckBuffCharacterCnt)(((Cfg.Script.CT_CheckBuffCharacterCnt)(((Cfg.Script.CConditionTask)(other)).CTCheckBuffCharacterCnt)).Clone());
					goto IL_09cc;
				case 26:
					((Cfg.Script.CConditionTask)(this)).CTCheckLinkCharacterAttr = (Cfg.Script.CT_CheckLinkCharacterAttr)(((Cfg.Script.CT_CheckLinkCharacterAttr)(((Cfg.Script.CConditionTask)(other)).CTCheckLinkCharacterAttr)).Clone());
					goto IL_09cc;
				case 1:
					((Cfg.Script.CConditionTask)(this)).CTCheckTeamPerception = (Cfg.Script.CT_CheckTeamPerception)(((Cfg.Script.CT_CheckTeamPerception)(((Cfg.Script.CConditionTask)(other)).CTCheckTeamPerception)).Clone());
					goto IL_09cc;
				case 36:
					((Cfg.Script.CConditionTask)(this)).CTCheckChessLevel = (Cfg.Script.CT_CheckChessLevel)(((Cfg.Script.CT_CheckChessLevel)(((Cfg.Script.CConditionTask)(other)).CTCheckChessLevel)).Clone());
					goto IL_09cc;
				case 33:
					((Cfg.Script.CConditionTask)(this)).CTIsCharacterActive = (Cfg.Script.CT_IsCharacterActive)(((Cfg.Script.CT_IsCharacterActive)(((Cfg.Script.CConditionTask)(other)).CTIsCharacterActive)).Clone());
					goto IL_09cc;
				case 37:
					((Cfg.Script.CConditionTask)(this)).CTCheckCharacterMaxOrMin = (Cfg.Script.CT_CheckCharacterMaxOrMin)(((Cfg.Script.CT_CheckCharacterMaxOrMin)(((Cfg.Script.CConditionTask)(other)).CTCheckCharacterMaxOrMin)).Clone());
					goto IL_09cc;
				case 16:
					((Cfg.Script.CConditionTask)(this)).CTCompareTeamMemberNumericByIdx = (Cfg.Script.CT_CompareTeamMemberNumericByIdx)(((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(((Cfg.Script.CConditionTask)(other)).CTCompareTeamMemberNumericByIdx)).Clone());
					goto IL_09cc;
				case 45:
					((Cfg.Script.CConditionTask)(this)).CTCheckCharacterArea = (Cfg.Script.CT_CheckCharacterArea)(((Cfg.Script.CT_CheckCharacterArea)(((Cfg.Script.CConditionTask)(other)).CTCheckCharacterArea)).Clone());
					goto IL_09cc;
				case 10:
					((Cfg.Script.CConditionTask)(this)).CTCheckBuffCellAllUnlock = (Cfg.Script.CT_CheckBuffCellAllUnlock)(((Cfg.Script.CT_CheckBuffCellAllUnlock)(((Cfg.Script.CConditionTask)(other)).CTCheckBuffCellAllUnlock)).Clone());
					goto IL_09cc;
				case 25:
					((Cfg.Script.CConditionTask)(this)).CTCompareTeamMemberNumericByVType = (Cfg.Script.CT_CompareTeamMemberNumericByVType)(((Cfg.Script.CT_CompareTeamMemberNumericByVType)(((Cfg.Script.CConditionTask)(other)).CTCompareTeamMemberNumericByVType)).Clone());
					goto IL_09cc;
				case 34:
					((Cfg.Script.CConditionTask)(this)).CTCompareTwoNumeric = (Cfg.Script.CT_CompareTwoNumeric)(((Cfg.Script.CT_CompareTwoNumeric)(((Cfg.Script.CConditionTask)(other)).CTCompareTwoNumeric)).Clone());
					goto IL_09cc;
				case 13:
					((Cfg.Script.CConditionTask)(this)).CTCheckEventState = (Cfg.Script.CT_CheckEventState)(((Cfg.Script.CT_CheckEventState)(((Cfg.Script.CConditionTask)(other)).CTCheckEventState)).Clone());
					goto IL_09cc;
				case 48:
					((Cfg.Script.CConditionTask)(this)).CTCheckRound = (Cfg.Script.CT_CheckRound)(((Cfg.Script.CT_CheckRound)(((Cfg.Script.CConditionTask)(other)).CTCheckRound)).Clone());
					goto IL_09cc;
				case 14:
					((Cfg.Script.CConditionTask)(this)).CTCheckState = (Cfg.Script.CT_CheckState)(((Cfg.Script.CT_CheckState)(((Cfg.Script.CConditionTask)(other)).CTCheckState)).Clone());
					goto IL_09cc;
				case 18:
					((Cfg.Script.CConditionTask)(this)).CTCheckCharacterChessCnt = (Cfg.Script.CT_CheckCharacterChessCnt)(((Cfg.Script.CT_CheckCharacterChessCnt)(((Cfg.Script.CConditionTask)(other)).CTCheckCharacterChessCnt)).Clone());
					goto IL_09cc;
				case 50:
					((Cfg.Script.CConditionTask)(this)).CTCheckChessBuffCell = (Cfg.Script.CT_CheckChessBuffCell)(((Cfg.Script.CT_CheckChessBuffCell)(((Cfg.Script.CConditionTask)(other)).CTCheckChessBuffCell)).Clone());
					goto IL_09cc;
				case 40:
					((Cfg.Script.CConditionTask)(this)).CTCheckRoundFirstTurn = (Cfg.Script.CT_CheckRoundFirstTurn)(((Cfg.Script.CT_CheckRoundFirstTurn)(((Cfg.Script.CConditionTask)(other)).CTCheckRoundFirstTurn)).Clone());
					goto IL_09cc;
				case 31:
					((Cfg.Script.CConditionTask)(this)).CTCompareExpression = (Cfg.Script.CT_CompareExpression)(((Cfg.Script.CT_CompareExpression)(((Cfg.Script.CConditionTask)(other)).CTCompareExpression)).Clone());
					goto IL_09cc;
				case 12:
					((Cfg.Script.CConditionTask)(this)).CTCheckBattleEnd = (Cfg.Script.CT_CheckBattleEnd)(((Cfg.Script.CT_CheckBattleEnd)(((Cfg.Script.CConditionTask)(other)).CTCheckBattleEnd)).Clone());
					goto IL_09cc;
				case 49:
					((Cfg.Script.CConditionTask)(this)).CTCheckTurnCnt = (Cfg.Script.CT_CheckTurnCnt)(((Cfg.Script.CT_CheckTurnCnt)(((Cfg.Script.CConditionTask)(other)).CTCheckTurnCnt)).Clone());
					goto IL_09cc;
				case 27:
					((Cfg.Script.CConditionTask)(this)).CTCheckTeamMemberCnt = (Cfg.Script.CT_CheckTeamMemberCnt)(((Cfg.Script.CT_CheckTeamMemberCnt)(((Cfg.Script.CConditionTask)(other)).CTCheckTeamMemberCnt)).Clone());
					goto IL_09cc;
				case 29:
					((Cfg.Script.CConditionTask)(this)).CTCheckFirstAttack = (Cfg.Script.CT_CheckFirstAttack)(((Cfg.Script.CT_CheckFirstAttack)(((Cfg.Script.CConditionTask)(other)).CTCheckFirstAttack)).Clone());
					goto IL_09cc;
				case 39:
					((Cfg.Script.CConditionTask)(this)).CTCheckCharacterChessNumeric = (Cfg.Script.CT_CheckCharacterChessNumeric)(((Cfg.Script.CT_CheckCharacterChessNumeric)(((Cfg.Script.CConditionTask)(other)).CTCheckCharacterChessNumeric)).Clone());
					goto IL_09cc;
				case 9:
					((Cfg.Script.CConditionTask)(this)).CTCheckFeatureActivated = (Cfg.Script.CT_CheckFeatureActivated)(((Cfg.Script.CT_CheckFeatureActivated)(((Cfg.Script.CConditionTask)(other)).CTCheckFeatureActivated)).Clone());
					goto IL_09cc;
				case 41:
					((Cfg.Script.CConditionTask)(this)).CTCheckRoundStart = (Cfg.Script.CT_CheckRoundStart)(((Cfg.Script.CT_CheckRoundStart)(((Cfg.Script.CConditionTask)(other)).CTCheckRoundStart)).Clone());
					goto IL_09cc;
				case 43:
					((Cfg.Script.CConditionTask)(this)).CTCheckCurMemberConfigID = (Cfg.Script.CT_CheckCurMemberConfigID)(((Cfg.Script.CT_CheckCurMemberConfigID)(((Cfg.Script.CConditionTask)(other)).CTCheckCurMemberConfigID)).Clone());
					goto IL_09cc;
				case 47:
					((Cfg.Script.CConditionTask)(this)).CTCheckCharacterRangeChessCnt = (Cfg.Script.CT_CheckCharacterRangeChessCnt)(((Cfg.Script.CT_CheckCharacterRangeChessCnt)(((Cfg.Script.CConditionTask)(other)).CTCheckCharacterRangeChessCnt)).Clone());
					goto IL_09cc;
				case 23:
					((Cfg.Script.CConditionTask)(this)).CTCheckPuppetShowState = (Cfg.Script.CT_CheckPuppetShowState)(((Cfg.Script.CT_CheckPuppetShowState)(((Cfg.Script.CConditionTask)(other)).CTCheckPuppetShowState)).Clone());
					goto IL_09cc;
				case 2:
					((Cfg.Script.CConditionTask)(this)).CTCheckRange = (Cfg.Script.CT_CheckRange)(((Cfg.Script.CT_CheckRange)(((Cfg.Script.CConditionTask)(other)).CTCheckRange)).Clone());
					goto IL_09cc;
				case 0:
					((Cfg.Script.CConditionTask)(this)).CTCheckAnyTeamApZero = (Cfg.Script.CT_CheckAnyTeamApZero)(((Cfg.Script.CT_CheckAnyTeamApZero)(((Cfg.Script.CConditionTask)(other)).CTCheckAnyTeamApZero)).Clone());
					goto IL_09cc;
				case 24:
					((Cfg.Script.CConditionTask)(this)).CTCheckRecovery = (Cfg.Script.CT_CheckRecovery)(((Cfg.Script.CT_CheckRecovery)(((Cfg.Script.CConditionTask)(other)).CTCheckRecovery)).Clone());
					goto IL_09cc;
				case 3:
					{
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_09cc:
					num = 3;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public CConditionTask Clone()
		{
			return new CConditionTask(this);
		}

		[DebuggerNonUserCode]
		public void ClearValue()
		{
			valueCase_ = (ValueOneofCase)ExprUtility.Multiply((-1691519837), (0));
			value_ = null;
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CConditionTask)(this)).Equals((Cfg.Script.CConditionTask)(other as CConditionTask));
		}

		[DebuggerNonUserCode]
		public bool Equals(CConditionTask other)
		{
			int num = ((other == null) ? 19 : 101);
			while (true)
			{
				switch (num)
				{
				case 18:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckRoundSceneFeature, ((Cfg.Script.CConditionTask)(other)).CTCheckRoundSceneFeature)) ? 79 : 23);
					break;
				case 87:
					return (byte)(0) != 0;
				case 38:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckFeatureActivated, ((Cfg.Script.CConditionTask)(other)).CTCheckFeatureActivated)) ? 4 : 10);
					break;
				case 54:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckCharacterChessCnt, ((Cfg.Script.CConditionTask)(other)).CTCheckCharacterChessCnt)) ? 33 : 45);
					break;
				case 83:
					num = (object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckPuppetShowState, ((Cfg.Script.CConditionTask)(other)).CTCheckPuppetShowState) ? 30 : 44);
					break;
				case 6:
					num = (object.Equals(((Cfg.Script.CConditionTask)(this)).CTCompareTeamMemberNumericByVType, ((Cfg.Script.CConditionTask)(other)).CTCompareTeamMemberNumericByVType) ? 34 : 60);
					break;
				case 52:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckTurnCnt, ((Cfg.Script.CConditionTask)(other)).CTCheckTurnCnt)) ? 74 : 84);
					break;
				case 20:
					num = (object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckRange, ((Cfg.Script.CConditionTask)(other)).CTCheckRange) ? 43 : 56);
					break;
				case 5:
					num = (object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckBoardTotalStar, ((Cfg.Script.CConditionTask)(other)).CTCheckBoardTotalStar) ? 80 : 93);
					break;
				case 99:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)(0) != 0;
				case 84:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTLastBeHitSkillTag, ((Cfg.Script.CConditionTask)(other)).CTLastBeHitSkillTag)) ? 85 : 7);
					break;
				case 100:
					num = (object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckSpChapterTurnNum, ((Cfg.Script.CConditionTask)(other)).CTCheckSpChapterTurnNum) ? 11 : 68);
					break;
				case 72:
					num = (object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckAnyTeamApZero, ((Cfg.Script.CConditionTask)(other)).CTCheckAnyTeamApZero) ? 77 : 49);
					break;
				case 53:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 47:
					return (byte)(0) != 0;
				case 36:
					return (byte)(0) != 0;
				case 27:
					return (byte)(0) != 0;
				case 64:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckChessTag, ((Cfg.Script.CConditionTask)(other)).CTCheckChessTag)) ? 99 : 76);
					break;
				case 96:
					return (byte)(0) != 0;
				case 30:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckVkeyInput, ((Cfg.Script.CConditionTask)(other)).CTCheckVkeyInput)) ? 26 : 89);
					break;
				case 10:
					num = ((((Cfg.Script.CConditionTask)(this)).ValueCase == ((Cfg.Script.CConditionTask)(other)).ValueCase) ? 39 : 91);
					break;
				case 28:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 33:
					return (byte)(0) != 0;
				case 42:
					return (byte)(0) != 0;
				case 50:
					return (byte)(0) != 0;
				case 29:
					num = (object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckTeamPerception, ((Cfg.Script.CConditionTask)(other)).CTCheckTeamPerception) ? 1 : 42);
					break;
				case 0:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckTeamMemberCnt, ((Cfg.Script.CConditionTask)(other)).CTCheckTeamMemberCnt)) ? 41 : 102);
					break;
				case 60:
					return (byte)(0) != 0;
				case 62:
					return (byte)(0) != 0;
				case 91:
					return (byte)(0) != 0;
				case 71:
					return (byte)(0) != 0;
				case 57:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTCompareTeamMemberNum, ((Cfg.Script.CConditionTask)(other)).CTCompareTeamMemberNum)) ? 36 : 22);
					break;
				case 74:
					return (byte)(0) != 0;
				case 40:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckCharacterMaxOrMin, ((Cfg.Script.CConditionTask)(other)).CTCheckCharacterMaxOrMin)) ? 81 : 61);
					break;
				case 69:
					num = (object.Equals(((Cfg.Script.CConditionTask)(this)).CTCompareExpression, ((Cfg.Script.CConditionTask)(other)).CTCompareExpression) ? 6 : 65);
					break;
				case 68:
					return (byte)(0) != 0;
				case 90:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 37:
					return (byte)(0) != 0;
				case 22:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTCompareTeamMemberNumericByIdx, ((Cfg.Script.CConditionTask)(other)).CTCompareTeamMemberNumericByIdx)) ? 82 : 12);
					break;
				case 97:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 26:
					return (byte)(0) != 0;
				case 7:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckPerform, ((Cfg.Script.CConditionTask)(other)).CTCheckPerform)) ? 62 : 51);
					break;
				case 49:
					return (byte)(0) != 0;
				case 13:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckState, ((Cfg.Script.CConditionTask)(other)).CTCheckState)) ? 87 : 8);
					break;
				case 88:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckExecutant, ((Cfg.Script.CConditionTask)(other)).CTCheckExecutant)) ? 37 : 54);
					break;
				case 79:
					return (byte)(0) != 0;
				case 102:
					num = (object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckBuffCharacterCnt, ((Cfg.Script.CConditionTask)(other)).CTCheckBuffCharacterCnt) ? 83 : 47);
					break;
				case 55:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckChessBuffCell, ((Cfg.Script.CConditionTask)(other)).CTCheckChessBuffCell)) ? 17 : 16);
					break;
				case 86:
					return (byte)(0) != 0;
				case 24:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckCharacterChessNumeric, ((Cfg.Script.CConditionTask)(other)).CTCheckCharacterChessNumeric)) ? 86 : 32);
					break;
				case 77:
					num = (object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckBuffChessValueCheck, ((Cfg.Script.CConditionTask)(other)).CTCheckBuffChessValueCheck) ? 29 : 71);
					break;
				case 92:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckCharacterArea, ((Cfg.Script.CConditionTask)(other)).CTCheckCharacterArea)) ? 63 : 75);
					break;
				case 56:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 93:
					return (byte)(0) != 0;
				case 82:
					return (byte)(0) != 0;
				case 31:
					num = (object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckBuffCellAllUnlock, ((Cfg.Script.CConditionTask)(other)).CTCheckBuffCellAllUnlock) ? 52 : 94);
					break;
				case 16:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTCompareNumeric, ((Cfg.Script.CConditionTask)(other)).CTCompareNumeric)) ? 96 : 20);
					break;
				case 73:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 58:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = (object.Equals(((Cfg.Script.CConditionTask)(this)).CTOnAir, ((Cfg.Script.CConditionTask)(other)).CTOnAir) ? 31 : 28);
					break;
				case 59:
					return (byte)(0) != 0;
				case 94:
					return (byte)(0) != 0;
				case 70:
					return (byte)(0) != 0;
				case 63:
					return (byte)(0) != 0;
				case 66:
					num = (object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckCurMemberConfigID, ((Cfg.Script.CConditionTask)(other)).CTCheckCurMemberConfigID) ? 88 : 27);
					break;
				case 61:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckSpChapter, ((Cfg.Script.CConditionTask)(other)).CTCheckSpChapter)) ? 2 : 100);
					break;
				case 25:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 45:
					num = (object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckEventState, ((Cfg.Script.CConditionTask)(other)).CTCheckEventState) ? 46 : 21);
					break;
				case 101:
					num = ((other == this) ? 90 : 5);
					break;
				case 76:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckEnemyCurMemberConfigID, ((Cfg.Script.CConditionTask)(other)).CTCheckEnemyCurMemberConfigID)) ? 70 : 95);
					break;
				case 75:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckCharacterAttr, ((Cfg.Script.CConditionTask)(other)).CTCheckCharacterAttr)) ? 78 : 66);
					break;
				case 44:
					return (byte)(0) != 0;
				case 95:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTCompareTwoNumeric, ((Cfg.Script.CConditionTask)(other)).CTCompareTwoNumeric)) ? 67 : 69);
					break;
				case 65:
					return (byte)(0) != 0;
				case 23:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckLinkCharacterAttr, ((Cfg.Script.CConditionTask)(other)).CTCheckLinkCharacterAttr)) ? 58 : 72);
					break;
				case 17:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 67:
					return (byte)(0) != 0;
				case 21:
					return (byte)(0) != 0;
				case 48:
					return (byte)(0) != 0;
				case 89:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckChessCnt, ((Cfg.Script.CConditionTask)(other)).CTCheckChessCnt)) ? 97 : 64);
					break;
				case 51:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTIsCharacterActive, ((Cfg.Script.CConditionTask)(other)).CTIsCharacterActive)) ? 50 : 0);
					break;
				case 85:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 80:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckBoardLogic, ((Cfg.Script.CConditionTask)(other)).CTCheckBoardLogic)) ? 35 : 18);
					break;
				case 46:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckBattleEnd, ((Cfg.Script.CConditionTask)(other)).CTCheckBattleEnd)) ? 25 : 98);
					break;
				case 41:
					return (byte)(0) != 0;
				case 11:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckRoundStart, ((Cfg.Script.CConditionTask)(other)).CTCheckRoundStart)) ? 9 : 57);
					break;
				case 32:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckRecovery, ((Cfg.Script.CConditionTask)(other)).CTCheckRecovery)) ? 48 : 38);
					break;
				case 98:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTLastTurnPerform, ((Cfg.Script.CConditionTask)(other)).CTLastTurnPerform)) ? 14 : 3);
					break;
				case 14:
					return (byte)(0) != 0;
				case 34:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckRoundFirstTurn, ((Cfg.Script.CConditionTask)(other)).CTCheckRoundFirstTurn)) ? 15 : 40);
					break;
				case 78:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckChessLevel, ((Cfg.Script.CConditionTask)(other)).CTCheckChessLevel)) ? 73 : 24);
					break;
				case 1:
					num = ((!object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckCharacterRangeChessCnt, ((Cfg.Script.CConditionTask)(other)).CTCheckCharacterRangeChessCnt)) ? 59 : 55);
					break;
				case 4:
					return (byte)(0) != 0;
				case 12:
					num = (object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckFirstAttack, ((Cfg.Script.CConditionTask)(other)).CTCheckFirstAttack) ? 92 : 53);
					break;
				case 35:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 103:
					return (byte)(0) != 0;
				case 81:
					return (byte)(0) != 0;
				case 43:
					num = (object.Equals(((Cfg.Script.CConditionTask)(this)).CTCheckRound, ((Cfg.Script.CConditionTask)(other)).CTCheckRound) ? 13 : 103);
					break;
				case 15:
					return (byte)(0) != 0;
				case 39:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 58;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 86:
					if (valueCase_ == (ValueOneofCase)(4))
					{
						num = 22;
						continue;
					}
					goto IL_07c7;
				case 92:
					if (valueCase_ == (ValueOneofCase)(29))
					{
						num = 38;
						continue;
					}
					goto IL_0d40;
				case 83:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCheckCharacterAttr.GetHashCode();
					goto IL_0fc2;
				case 56:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CConditionTask)(this)).CTCheckChessCnt.GetHashCode()));
					goto IL_0f2c;
				case 81:
					if (valueCase_ == (ValueOneofCase)5)
					{
						num = 34;
						continue;
					}
					goto IL_0427;
				case 84:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CConditionTask)(this)).CTCompareNumeric.GetHashCode()));
					goto IL_0821;
				case 41:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTLastBeHitSkillTag.GetHashCode();
					goto IL_045e;
				case 98:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((878968331), (-878968291)))
					{
						num = 11;
						continue;
					}
					goto IL_0eaa;
				case 29:
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 6;
						continue;
					}
					goto IL_0e09;
				case 39:
					if (valueCase_ == (ValueOneofCase)(44))
					{
						num = 83;
						continue;
					}
					goto IL_0fc2;
				case 70:
					if (valueCase_ == (ValueOneofCase)(0x23965891 ^ 597055631))
					{
						num = 0;
						continue;
					}
					goto IL_0ccf;
				case 99:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CConditionTask)(this)).CTIsCharacterActive.GetHashCode()));
					goto IL_07f3;
				case 85:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-890109571), (890109613)))
					{
						num = 21;
						continue;
					}
					goto IL_0f37;
				case 75:
					if (valueCase_ == (ValueOneofCase)(19))
					{
						num = 32;
						continue;
					}
					goto IL_0dd2;
				default:
					num2 = 1;
					if (valueCase_ == (ValueOneofCase)34)
					{
						num = 95;
						continue;
					}
					goto IL_062a;
				case 91:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCheckFeatureActivated.GetHashCode();
					goto IL_0e44;
				case 78:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CConditionTask)(this)).CTCheckBattleEnd.GetHashCode()));
					goto IL_0864;
				case 16:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTLastTurnPerform.GetHashCode();
					goto IL_0778;
				case 30:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCheckChessLevel.GetHashCode();
					goto IL_09e0;
				case 10:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CConditionTask)(this)).CTCompareTwoNumeric.GetHashCode()));
					goto IL_06df;
				case 25:
					if (valueCase_ == (ValueOneofCase)(14))
					{
						num = 57;
						continue;
					}
					goto IL_0d8f;
				case 1:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCheckCurMemberConfigID.GetHashCode();
					goto IL_07bc;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CConditionTask)(this)).CTCheckLinkCharacterAttr.GetHashCode()));
					goto IL_0e09;
				case 19:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CConditionTask)(this)).CTCheckChessBuffCell.GetHashCode()));
					goto IL_01a1;
				case 7:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCheckExecutant.GetHashCode();
					goto IL_0383;
				case 74:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCheckRange.GetHashCode();
					goto IL_0c5f;
				case 40:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 10;
						continue;
					}
					goto IL_06df;
				case 90:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCheckFirstAttack.GetHashCode();
					goto IL_0ffb;
				case 69:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((1715253908), (1715253903)))
					{
						num = 3;
						continue;
					}
					goto IL_0a48;
				case 9:
					if (valueCase_ == (ValueOneofCase)18)
					{
						num = 16;
						continue;
					}
					goto IL_0778;
				case 38:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCheckEventState.GetHashCode();
					goto IL_0d40;
				case 97:
					if (valueCase_ == (ValueOneofCase)(21))
					{
						num = 90;
						continue;
					}
					goto IL_0ffb;
				case 54:
					if (valueCase_ == (ValueOneofCase)(33))
					{
						num = 13;
						continue;
					}
					goto IL_02b6;
				case 95:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCheckBoardTotalStar.GetHashCode();
					goto IL_062a;
				case 36:
					if (valueCase_ == (ValueOneofCase)23)
					{
						num = 33;
						continue;
					}
					goto IL_0a5e;
				case 8:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CConditionTask)(this)).CTCompareTeamMemberNumericByIdx.GetHashCode()));
					goto IL_038e;
				case 14:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CConditionTask)(this)).CTCheckSpChapterTurnNum.GetHashCode()));
					goto IL_0b71;
				case 50:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CConditionTask)(this)).CTCheckPuppetShowState.GetHashCode()));
					goto IL_01d2;
				case 27:
					if (valueCase_ == (ValueOneofCase)16)
					{
						num = 2;
						continue;
					}
					goto IL_0be0;
				case 22:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCompareTeamMemberNumericByVType.GetHashCode();
					goto IL_07c7;
				case 87:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-239410172), (-239410129)))
					{
						num = 51;
						continue;
					}
					goto IL_08fd;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CConditionTask)(this)).CTCheckVkeyInput.GetHashCode()));
					goto IL_0ccf;
				case 57:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCheckEnemyCurMemberConfigID.GetHashCode();
					goto IL_0d8f;
				case 15:
					if (valueCase_ == (ValueOneofCase)(11))
					{
						num = 99;
						continue;
					}
					goto IL_07f3;
				case 45:
					if (valueCase_ == (ValueOneofCase)28)
					{
						num = 44;
						continue;
					}
					goto IL_0b15;
				case 93:
					if (valueCase_ == (ValueOneofCase)(24))
					{
						num = 89;
						continue;
					}
					goto IL_0fcd;
				case 17:
					if (valueCase_ == (ValueOneofCase)36)
					{
						num = 30;
						continue;
					}
					goto IL_09e0;
				case 47:
					if (valueCase_ == (ValueOneofCase)17)
					{
						num = 74;
						continue;
					}
					goto IL_0c5f;
				case 34:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCompareExpression.GetHashCode();
					goto IL_0427;
				case 42:
					if (valueCase_ == (ValueOneofCase)(39))
					{
						num = 78;
						continue;
					}
					goto IL_0864;
				case 24:
					if (valueCase_ == (ValueOneofCase)(31))
					{
						num = 50;
						continue;
					}
					goto IL_01d2;
				case 21:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCheckBuffCharacterCnt.GetHashCode();
					goto IL_0f37;
				case 96:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-2142949513), (1299177083)))
					{
						num = 65;
						continue;
					}
					goto IL_0357;
				case 71:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCheckTeamMemberCnt.GetHashCode();
					goto IL_06d4;
				case 73:
					if (valueCase_ == (ValueOneofCase)(26))
					{
						num = 71;
						continue;
					}
					goto IL_06d4;
				case 20:
					if (valueCase_ == (ValueOneofCase)7)
					{
						num = 59;
						continue;
					}
					goto IL_0404;
				case 76:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCheckState.GetHashCode();
					goto IL_0fd8;
				case 68:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCheckTeamPerception.GetHashCode();
					goto IL_0fb7;
				case 11:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCheckBuffChessValueCheck.GetHashCode();
					goto IL_0eaa;
				case 53:
					if (valueCase_ == (ValueOneofCase)38)
					{
						num = 88;
						continue;
					}
					goto IL_0640;
				case 31:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTOnAir.GetHashCode();
					goto IL_0d35;
				case 88:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCheckChessTag.GetHashCode();
					goto IL_0640;
				case 12:
					if (valueCase_ == (ValueOneofCase)(49))
					{
						num = 68;
						continue;
					}
					goto IL_0fb7;
				case 43:
					if (valueCase_ == (ValueOneofCase)32)
					{
						num = 56;
						continue;
					}
					goto IL_0f2c;
				case 37:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCheckCharacterChessNumeric.GetHashCode();
					goto IL_02fb;
				case 62:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 8;
						continue;
					}
					goto IL_038e;
				case 82:
					if (valueCase_ == (ValueOneofCase)(25))
					{
						num = 14;
						continue;
					}
					goto IL_0b71;
				case 89:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCheckPerform.GetHashCode();
					goto IL_0fcd;
				case 51:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCheckCharacterRangeChessCnt.GetHashCode();
					goto IL_08fd;
				case 52:
					if (valueCase_ == (ValueOneofCase)47)
					{
						num = 48;
						continue;
					}
					goto IL_048c;
				case 77:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CConditionTask)(this)).CTCheckCharacterArea.GetHashCode()));
					goto IL_0545;
				case 33:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCheckRoundStart.GetHashCode();
					goto IL_0a5e;
				case 18:
					if (valueCase_ == (ValueOneofCase)(10))
					{
						num = 31;
						continue;
					}
					goto IL_0d35;
				case 64:
					if (valueCase_ == (ValueOneofCase)37)
					{
						num = 37;
						continue;
					}
					goto IL_02fb;
				case 67:
					num2 ^= (int)valueCase_;
					if (_unknownFields != null)
					{
						num = 79;
						continue;
					}
					break;
				case 72:
					if (valueCase_ == (ValueOneofCase)(12))
					{
						num = 7;
						continue;
					}
					goto IL_0383;
				case 23:
					if (valueCase_ == (ValueOneofCase)(0x7FE0CA88 ^ 2145438343))
					{
						num = 76;
						continue;
					}
					goto IL_0fd8;
				case 66:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCheckRoundFirstTurn.GetHashCode();
					goto IL_0293;
				case 49:
					if (valueCase_ == (ValueOneofCase)9)
					{
						num = 28;
						continue;
					}
					goto IL_0267;
				case 3:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCheckAnyTeamApZero.GetHashCode();
					goto IL_0a48;
				case 13:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCheckCharacterChessCnt.GetHashCode();
					goto IL_02b6;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CConditionTask)(this)).CTCheckRecovery.GetHashCode()));
					goto IL_0be0;
				case 26:
					if (valueCase_ == (ValueOneofCase)13)
					{
						num = 1;
						continue;
					}
					goto IL_07bc;
				case 65:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCheckCharacterMaxOrMin.GetHashCode();
					goto IL_0357;
				case 60:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1468429859), (1466438143)))
					{
						num = 91;
						continue;
					}
					goto IL_0e44;
				case 46:
					if (valueCase_ == (ValueOneofCase)8)
					{
						num = 61;
						continue;
					}
					goto IL_0c83;
				case 80:
					if (valueCase_ == (ValueOneofCase)(20))
					{
						num = 41;
						continue;
					}
					goto IL_045e;
				case 32:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCheckTurnCnt.GetHashCode();
					goto IL_0dd2;
				case 61:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCheckSpChapter.GetHashCode();
					goto IL_0c83;
				case 79:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 59:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCompareTeamMemberNum.GetHashCode();
					goto IL_0404;
				case 28:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CConditionTask)(this)).CTCheckRound.GetHashCode()));
					goto IL_0267;
				case 94:
					if (valueCase_ == (ValueOneofCase)(41))
					{
						num = 19;
						continue;
					}
					goto IL_01a1;
				case 55:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 84;
						continue;
					}
					goto IL_0821;
				case 4:
					if (valueCase_ == (ValueOneofCase)(46))
					{
						num = 77;
						continue;
					}
					goto IL_0545;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CConditionTask)(this)).CTCheckBoardLogic.GetHashCode()));
					goto IL_0aa7;
				case 63:
					if (valueCase_ == (ValueOneofCase)(22))
					{
						num = 66;
						continue;
					}
					goto IL_0293;
				case 48:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCheckBuffCellAllUnlock.GetHashCode();
					goto IL_048c;
				case 44:
					num2 ^= ((Cfg.Script.CConditionTask)(this)).CTCheckRoundSceneFeature.GetHashCode();
					goto IL_0b15;
				case 35:
					{
						if (valueCase_ == (ValueOneofCase)(2107430259 ^ 0x7D9CD543))
						{
							num = 5;
							continue;
						}
						goto IL_0aa7;
					}
					IL_0d8f:
					num = 40;
					continue;
					IL_0aa7:
					num = 45;
					continue;
					IL_06df:
					num = 81;
					continue;
					IL_09e0:
					num = 64;
					continue;
					IL_0778:
					num = 17;
					continue;
					IL_0c83:
					num = 82;
					continue;
					IL_0864:
					num = 9;
					continue;
					IL_0267:
					num = 23;
					continue;
					IL_0293:
					num = 96;
					continue;
					IL_0e44:
					num = 67;
					continue;
					IL_062a:
					num = 35;
					continue;
					IL_0545:
					num = 39;
					continue;
					IL_0f2c:
					num = 53;
					continue;
					IL_048c:
					num = 75;
					continue;
					IL_0dd2:
					num = 80;
					continue;
					IL_02fb:
					num = 27;
					continue;
					IL_0f37:
					num = 24;
					continue;
					IL_0d35:
					num = 52;
					continue;
					IL_0640:
					num = 25;
					continue;
					IL_0fb7:
					num = 87;
					continue;
					IL_0fd8:
					num = 18;
					continue;
					IL_07f3:
					num = 73;
					continue;
					IL_0404:
					num = 62;
					continue;
					IL_06d4:
					num = 85;
					continue;
					IL_0fc2:
					num = 26;
					continue;
					IL_0357:
					num = 46;
					continue;
					IL_0ccf:
					num = 43;
					continue;
					IL_07c7:
					num = 63;
					continue;
					IL_0fcd:
					num = 15;
					continue;
					IL_0e09:
					num = 69;
					continue;
					IL_0b15:
					num = 29;
					continue;
					IL_0d40:
					num = 42;
					continue;
					IL_08fd:
					num = 94;
					continue;
					IL_0eaa:
					num = 12;
					continue;
					IL_0be0:
					num = 60;
					continue;
					IL_01d2:
					num = 70;
					continue;
					IL_0b71:
					num = 36;
					continue;
					IL_038e:
					num = 97;
					continue;
					IL_0a5e:
					num = 20;
					continue;
					IL_045e:
					num = 93;
					continue;
					IL_02b6:
					num = 92;
					continue;
					IL_0821:
					num = 47;
					continue;
					IL_0a48:
					num = 98;
					continue;
					IL_0ffb:
					num = 4;
					continue;
					IL_0c5f:
					num = 49;
					continue;
					IL_0383:
					num = 54;
					continue;
					IL_01a1:
					num = 55;
					continue;
					IL_07bc:
					num = 72;
					continue;
					IL_0427:
					num = 86;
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
						goto __obf_state_483_default;
			__obf_state_483_2:
				if (valueCase_ == (ValueOneofCase)6)
				{
					goto __obf_state_483_31;
				}
				goto IL_056a;
			__obf_state_483_66:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(178))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckRoundFirstTurn));
				goto IL_01a1;
			__obf_state_483_80:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(130))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckBoardLogic));
				goto IL_11b5;
			__obf_state_483_88:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((211491680), (-211491641)))
				{
					goto __obf_state_483_65;
				}
				goto IL_081f;
			__obf_state_483_34:
				if (valueCase_ == (ValueOneofCase)(42))
				{
					goto __obf_state_483_79;
				}
				goto IL_0549;
			__obf_state_483_49:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((597055633), (597055631)))
				{
					goto __obf_state_483_27;
				}
				goto IL_150f;
			__obf_state_483_87:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((878968331), (-878968291)))
				{
					goto __obf_state_483_7;
				}
				goto IL_1041;
			__obf_state_483_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((399458781), (399458647)))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckCharacterChessCnt));
				goto IL_070d;
			__obf_state_483_35:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(154))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckTurnCnt));
				goto IL_0814;
			__obf_state_483_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x17CF41DD ^ 399458647))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckRange));
				goto IL_06ed;
			__obf_state_483_89:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)98)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckExecutant));
				goto IL_01ac;
			__obf_state_483_98:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_483_72:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCompareTeamMemberNumericByVType));
				goto IL_02b9;
			__obf_state_483_11:
				if (valueCase_ == (ValueOneofCase)32)
				{
					goto __obf_state_483_53;
				}
				goto IL_0d37;
			__obf_state_483_41:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)234)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckCharacterMaxOrMin));
				goto IL_115e;
			__obf_state_483_94:
				if (valueCase_ == (ValueOneofCase)5)
				{
					goto __obf_state_483_43;
				}
				goto IL_147d;
			__obf_state_483_28:
				if (valueCase_ == (ValueOneofCase)18)
				{
					goto __obf_state_483_96;
				}
				goto IL_12af;
			__obf_state_483_48:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)250)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckBuffCellAllUnlock));
				goto IL_104c;
			__obf_state_483_65:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)186)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckBattleEnd));
				goto IL_081f;
			__obf_state_483_60:
				if (valueCase_ == (ValueOneofCase)(29))
				{
					goto __obf_state_483_25;
				}
				goto IL_02ae;
			__obf_state_483_45:
				if (valueCase_ == (ValueOneofCase)36)
				{
					goto __obf_state_483_62;
				}
				goto IL_09b2;
			__obf_state_483_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((460106741), (-460106515)))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckCharacterAttr));
				goto IL_0fa4;
			__obf_state_483_75:
				if (valueCase_ == (ValueOneofCase)(4))
				{
					goto __obf_state_483_72;
				}
				goto IL_02b9;
			__obf_state_483_16:
				if (valueCase_ == (ValueOneofCase)47)
				{
					goto __obf_state_483_48;
				}
				goto IL_104c;
			__obf_state_483_53:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(130))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckChessCnt));
				goto IL_0d37;
			__obf_state_483_79:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((-1880000955), (1940949930)))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckBuffCharacterCnt));
				goto IL_0549;
			__obf_state_483_51:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCompareNumeric));
				goto IL_0e49;
			__obf_state_483_84:
				if (valueCase_ == (ValueOneofCase)(22))
				{
					goto __obf_state_483_66;
				}
				goto IL_01a1;
			__obf_state_483_55:
				if (valueCase_ == (ValueOneofCase)2)
				{
					goto __obf_state_483_51;
				}
				goto IL_0e49;
			__obf_state_483_59:
				if (valueCase_ == (ValueOneofCase)(31))
				{
					goto __obf_state_483_4;
				}
				goto IL_127e;
			__obf_state_483_43:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-890109571), (890109613)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCompareExpression));
				goto IL_147d;
			__obf_state_483_68:
				if (valueCase_ == (ValueOneofCase)(46))
				{
					goto __obf_state_483_22;
				}
				goto IL_0f99;
			__obf_state_483_24:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCompareTeamMemberNumericByIdx));
				goto IL_1169;
			__obf_state_483_31:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((204414885), (71198922)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCompareTwoNumeric));
				goto IL_056a;
			__obf_state_483_50:
				if (valueCase_ == (ValueOneofCase)3)
				{
					goto __obf_state_483_24;
				}
				goto IL_1169;
			__obf_state_483_47:
				if (valueCase_ == (ValueOneofCase)(26))
				{
					goto __obf_state_483_46;
				}
				goto IL_1488;
			__obf_state_483_83:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)90)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTIsCharacterActive));
				goto IL_0e54;
			__obf_state_483_40:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckLinkCharacterAttr));
				goto IL_0e75;
			__obf_state_483_67:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-1461353317), (-1461353341)))
				{
					goto __obf_state_483_56;
				}
				goto IL_09a7;
			__obf_state_483_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(218))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckCharacterRangeChessCnt));
				goto IL_1371;
			__obf_state_483_96:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(146))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTLastTurnPerform));
				goto IL_12af;
			__obf_state_483_36:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(58))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCompareTeamMemberNum));
				goto IL_0718;
			__obf_state_483_90:
				if (valueCase_ == (ValueOneofCase)28)
				{
					goto __obf_state_483_29;
				}
				goto IL_0c2f;
			__obf_state_483_29:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(226))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckRoundSceneFeature));
				goto IL_0c2f;
			__obf_state_483_5:
				if (valueCase_ == (ValueOneofCase)(12))
				{
					goto __obf_state_483_89;
				}
				goto IL_01ac;
			__obf_state_483_46:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(210))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckTeamMemberCnt));
				goto IL_1488;
			__obf_state_483_57:
				if (valueCase_ == (ValueOneofCase)(41))
				{
					goto __obf_state_483_69;
				}
				goto IL_0439;
			__obf_state_483_63:
				if (valueCase_ == (ValueOneofCase)(43))
				{
					goto __obf_state_483_14;
				}
				goto IL_1371;
			__obf_state_483_73:
				if (valueCase_ == (ValueOneofCase)(14))
				{
					goto __obf_state_483_78;
				}
				goto IL_1148;
			__obf_state_483_56:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(194))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckPerform));
				goto IL_09a7;
			__obf_state_483_0:
				if (valueCase_ == (ValueOneofCase)17)
				{
					goto __obf_state_483_10;
				}
				goto IL_06ed;
			__obf_state_483_74:
				if (valueCase_ == (ValueOneofCase)38)
				{
					goto __obf_state_483_92;
				}
				goto IL_01cc;
			__obf_state_483_92:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(178))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckChessTag));
				goto IL_01cc;
			__obf_state_483_54:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)186)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckRoundStart));
				goto IL_0ea4;
			__obf_state_483_62:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)162)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckChessLevel));
				goto IL_09b2;
			__obf_state_483_20:
				if (valueCase_ == (ValueOneofCase)(19))
				{
					goto __obf_state_483_35;
				}
				goto IL_0814;
			__obf_state_483_91:
				if (valueCase_ == (ValueOneofCase)23)
				{
					goto __obf_state_483_54;
				}
				goto IL_0ea4;
			__obf_state_483_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(122))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckState));
				goto IL_08ee;
			__obf_state_483_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(242))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckCharacterArea));
				goto IL_0f99;
			__obf_state_483_69:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)202)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckChessBuffCell));
				goto IL_0439;
			__obf_state_483_93:
				if (valueCase_ == (ValueOneofCase)16)
				{
					goto __obf_state_483_1;
				}
				goto IL_0fea;
			__obf_state_483_44:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)82)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTOnAir));
				goto IL_1057;
			__obf_state_483_77:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)106)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckCurMemberConfigID));
				goto IL_0ab5;
			__obf_state_483_9:
				if (valueCase_ == (ValueOneofCase)8)
				{
					goto __obf_state_483_64;
				}
				goto IL_1036;
			__obf_state_483_61:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(146))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckBoardTotalStar));
				goto IL_1258;
			__obf_state_483_81:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((1715253908), (1715253903)))
				{
					goto __obf_state_483_38;
				}
				goto IL_1504;
			__obf_state_483_39:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-225272162), (225272183)))
				{
					goto __obf_state_483_82;
				}
				goto IL_0aaa;
			__obf_state_483_13:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-875938825), (1760768908)))
				{
					goto __obf_state_483_8;
				}
				goto IL_0554;
			__obf_state_483_17:
				if (valueCase_ == (ValueOneofCase)13)
				{
					goto __obf_state_483_77;
				}
				goto IL_0ab5;
			__obf_state_483_default:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_483_40;
				}
				goto IL_0e75;
			__obf_state_483_71:
				if (valueCase_ == (ValueOneofCase)37)
				{
					goto __obf_state_483_42;
				}
				goto IL_0fdf;
			__obf_state_483_32:
				if (valueCase_ == (ValueOneofCase)(49))
				{
					goto __obf_state_483_52;
				}
				goto IL_01d7;
			__obf_state_483_37:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1468429859), (1466438143)))
				{
					goto __obf_state_483_86;
				}
				goto IL_09bd;
			__obf_state_483_18:
				if (valueCase_ == (ValueOneofCase)(11))
				{
					goto __obf_state_483_83;
				}
				goto IL_0e54;
			__obf_state_483_85:
				if (valueCase_ == (ValueOneofCase)(10))
				{
					goto __obf_state_483_44;
				}
				goto IL_1057;
			__obf_state_483_30:
				if (valueCase_ == (ValueOneofCase)9)
				{
					goto __obf_state_483_19;
				}
				goto IL_04de;
			__obf_state_483_86:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(154))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckFeatureActivated));
				goto IL_09bd;
			__obf_state_483_3:
				if (valueCase_ == (ValueOneofCase)34)
				{
					goto __obf_state_483_61;
				}
				goto IL_1258;
			__obf_state_483_76:
				if (valueCase_ == (ValueOneofCase)(0x7FE0CA88 ^ 2145438343))
				{
					goto __obf_state_483_21;
				}
				goto IL_08ee;
			__obf_state_483_82:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)170)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckFirstAttack));
				goto IL_0aaa;
			__obf_state_483_64:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)66)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckSpChapter));
				goto IL_1036;
			__obf_state_483_99:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)202)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckSpChapterTurnNum));
				goto IL_0d42;
			__obf_state_483_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)250)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckPuppetShowState));
				goto IL_127e;
			__obf_state_483_27:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(242))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckVkeyInput));
				goto IL_150f;
			__obf_state_483_95:
				if (_unknownFields != null)
				{
					goto __obf_state_483_98;
				}
				return;
			__obf_state_483_42:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)170)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckCharacterChessNumeric));
				goto IL_0fdf;
			__obf_state_483_6:
				if (valueCase_ == (ValueOneofCase)(44))
				{
					goto __obf_state_483_23;
				}
				goto IL_0fa4;
			__obf_state_483_70:
				if (valueCase_ == (ValueOneofCase)(25))
				{
					goto __obf_state_483_99;
				}
				goto IL_0d42;
			__obf_state_483_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(130))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckRecovery));
				goto IL_0fea;
			__obf_state_483_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)162)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTLastBeHitSkillTag));
				goto IL_0554;
			__obf_state_483_78:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(114))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckEnemyCurMemberConfigID));
				goto IL_1148;
			__obf_state_483_97:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-1712765078), (1712765111)))
				{
					goto __obf_state_483_12;
				}
				goto IL_070d;
			__obf_state_483_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(194))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckBuffChessValueCheck));
				goto IL_1041;
			__obf_state_483_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((568831901), (568831959)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckRound));
				goto IL_04de;
			__obf_state_483_52:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x17CF41DD ^ 399458647))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckTeamPerception));
				goto IL_01d7;
			__obf_state_483_38:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(218))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckAnyTeamApZero));
				goto IL_1504;
			__obf_state_483_58:
				if (valueCase_ == (ValueOneofCase)(45))
				{
					goto __obf_state_483_41;
				}
				goto IL_115e;
			__obf_state_483_26:
				if (valueCase_ == (ValueOneofCase)7)
				{
					goto __obf_state_483_36;
				}
				goto IL_0718;
			__obf_state_483_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)234)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckEventState));
				goto IL_02ae;
			__obf_state_483_15:
				{
					if (valueCase_ == (ValueOneofCase)(2107430259 ^ 0x7D9CD543))
					{
						goto __obf_state_483_80;
					}
					goto IL_11b5;
				}
			IL_09b2:
				goto __obf_state_483_71;
			IL_056a:
				goto __obf_state_483_26;
			IL_02ae:
				goto __obf_state_483_49;
			IL_0d42:
				goto __obf_state_483_47;
			IL_104c:
				goto __obf_state_483_15;
			IL_04de:
				goto __obf_state_483_85;
			IL_081f:
				goto __obf_state_483_87;
			IL_12af:
				goto __obf_state_483_20;
			IL_09bd:
				goto __obf_state_483_45;
			IL_01d7:
				goto __obf_state_483_95;
			IL_147d:
				goto __obf_state_483_2;
			IL_0fdf:
				goto __obf_state_483_74;
			IL_115e:
				goto __obf_state_483_68;
			IL_0554:
				goto __obf_state_483_39;
			IL_11b5:
				goto __obf_state_483_32;
			IL_0aaa:
				goto __obf_state_483_84;
			IL_0d37:
				goto __obf_state_483_97;
			IL_1504:
				goto __obf_state_483_90;
			IL_1258:
				goto __obf_state_483_37;
			IL_1036:
				goto __obf_state_483_30;
			IL_0ab5:
				goto __obf_state_483_73;
			IL_1057:
				goto __obf_state_483_18;
			IL_02b9:
				goto __obf_state_483_94;
			IL_0fea:
				goto __obf_state_483_0;
			IL_08ee:
				goto __obf_state_483_93;
			IL_0ea4:
				goto __obf_state_483_67;
			IL_01ac:
				goto __obf_state_483_17;
			IL_01cc:
				goto __obf_state_483_88;
			IL_06ed:
				goto __obf_state_483_28;
			IL_1148:
				goto __obf_state_483_76;
			IL_0814:
				goto __obf_state_483_13;
			IL_0439:
				goto __obf_state_483_34;
			IL_070d:
				goto __obf_state_483_3;
			IL_0c2f:
				goto __obf_state_483_60;
			IL_0718:
				goto __obf_state_483_9;
			IL_1371:
				goto __obf_state_483_6;
			IL_09a7:
				goto __obf_state_483_70;
			IL_0e75:
				goto __obf_state_483_55;
			IL_0e54:
				goto __obf_state_483_5;
			IL_1488:
				goto __obf_state_483_81;
			IL_1041:
				goto __obf_state_483_57;
			IL_1169:
				goto __obf_state_483_75;
			IL_0f99:
				goto __obf_state_483_16;
			IL_01a1:
				goto __obf_state_483_91;
			IL_127e:
				goto __obf_state_483_11;
			IL_150f:
				goto __obf_state_483_59;
			IL_0e49:
				goto __obf_state_483_50;
			IL_0549:
				goto __obf_state_483_63;
			IL_0fa4:
				goto __obf_state_483_58;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 78;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckCurMemberConfigID))));
					goto IL_1102;
				case 3:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckCharacterAttr));
					goto IL_10c9;
				case 18:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCompareTeamMemberNumericByVType));
					goto IL_0c0d;
				case 2:
					if (valueCase_ == (ValueOneofCase)(29))
					{
						num = 29;
						continue;
					}
					goto IL_12ac;
				case 36:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckFirstAttack));
					goto IL_01b7;
				case 14:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckChessTag))));
					goto IL_0ebd;
				case 29:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckEventState));
					goto IL_12ac;
				case 42:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckPerform));
					goto IL_0381;
				case 71:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-1719841873), (-1719841917)))
					{
						num = 3;
						continue;
					}
					goto IL_10c9;
				case 60:
					if (valueCase_ == (ValueOneofCase)9)
					{
						num = 65;
						continue;
					}
					goto IL_0905;
				case 23:
					if (valueCase_ == (ValueOneofCase)(4))
					{
						num = 18;
						continue;
					}
					goto IL_0c0d;
				case 79:
					if (valueCase_ == (ValueOneofCase)(35))
					{
						num = 26;
						continue;
					}
					goto IL_12da;
				case 82:
					if (valueCase_ == (ValueOneofCase)(12))
					{
						num = 44;
						continue;
					}
					goto IL_0cdb;
				case 93:
					if (valueCase_ == (ValueOneofCase)8)
					{
						num = 50;
						continue;
					}
					goto IL_116f;
				case 72:
					if (valueCase_ == (ValueOneofCase)18)
					{
						num = 80;
						continue;
					}
					goto IL_08ae;
				case 64:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCompareTeamMemberNumericByIdx));
					goto IL_0208;
				case 40:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((2107430259), (2107430211)))
					{
						num = 25;
						continue;
					}
					goto IL_0f6d;
				case 57:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckLinkCharacterAttr))));
					goto IL_040e;
				case 41:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTLastBeHitSkillTag))));
					goto IL_0797;
				case 38:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckBuffChessValueCheck));
					goto IL_05a6;
				case 37:
					if (valueCase_ == (ValueOneofCase)(45))
					{
						num = 99;
						continue;
					}
					goto IL_0eb2;
				case 8:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckCharacterRangeChessCnt))));
					goto IL_08d4;
				case 26:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckFeatureActivated))));
					goto IL_12da;
				case 88:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckState))));
					goto IL_0512;
				case 10:
					if (valueCase_ == (ValueOneofCase)(0x663CB294 ^ 1715253903))
					{
						num = 62;
						continue;
					}
					goto IL_0f9c;
				case 56:
					if (valueCase_ == (ValueOneofCase)(11))
					{
						num = 83;
						continue;
					}
					goto IL_0c02;
				case 12:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckRoundStart))));
					goto IL_0af1;
				case 53:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckBattleEnd));
					goto IL_0819;
				case 84:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckCharacterChessNumeric))));
					goto IL_07b7;
				case 95:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckTeamPerception));
					goto IL_01a1;
				case 28:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckTeamMemberCnt));
					goto IL_0ee8;
				case 80:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTLastTurnPerform));
					goto IL_08ae;
				case 39:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckPuppetShowState));
					goto IL_0f20;
				case 59:
					if (valueCase_ == (ValueOneofCase)28)
					{
						num = 77;
						continue;
					}
					goto IL_117a;
				case 43:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckRecovery))));
					goto IL_0c87;
				case 92:
					if (valueCase_ == (ValueOneofCase)23)
					{
						num = 12;
						continue;
					}
					goto IL_0af1;
				case 22:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckRange));
					goto IL_092b;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCompareTwoNumeric))));
					goto IL_09c2;
				case 73:
					if (valueCase_ == (ValueOneofCase)(41))
					{
						num = 11;
						continue;
					}
					goto IL_0f62;
				case 86:
					if (valueCase_ == (ValueOneofCase)(25))
					{
						num = 31;
						continue;
					}
					goto IL_075e;
				case 70:
					if (valueCase_ == (ValueOneofCase)(39))
					{
						num = 53;
						continue;
					}
					goto IL_0819;
				case 19:
					if (valueCase_ == (ValueOneofCase)47)
					{
						num = 5;
						continue;
					}
					goto IL_121d;
				case 65:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckRound))));
					goto IL_0905;
				case 54:
					if (valueCase_ == (ValueOneofCase)(22))
					{
						num = 34;
						continue;
					}
					goto IL_0213;
				case 33:
					if (valueCase_ == (ValueOneofCase)32)
					{
						num = 45;
						continue;
					}
					goto IL_0a96;
				case 48:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCompareTeamMemberNum));
					goto IL_12e5;
				case 87:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 30;
						continue;
					}
					goto IL_1228;
				case 76:
					if (valueCase_ == (ValueOneofCase)(33))
					{
						num = 9;
						continue;
					}
					goto IL_0b78;
				case 91:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((1701099547), (-457783901)))
					{
						num = 95;
						continue;
					}
					goto IL_01a1;
				case 31:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckSpChapterTurnNum));
					goto IL_075e;
				case 81:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-1461353317), (-1461353341)))
					{
						num = 42;
						continue;
					}
					goto IL_0381;
				case 51:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckTurnCnt))));
					goto IL_11db;
				case 47:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-890109571), (890109613)))
					{
						num = 96;
						continue;
					}
					goto IL_0538;
				case 77:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckRoundSceneFeature))));
					goto IL_117a;
				case 5:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckBuffCellAllUnlock));
					goto IL_121d;
				case 50:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckSpChapter))));
					goto IL_116f;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (valueCase_ == (ValueOneofCase)34)
					{
						num = 66;
						continue;
					}
					goto IL_026a;
				case 45:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckChessCnt))))));
					goto IL_0a96;
				case 61:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-875938825), (1760768908)))
					{
						num = 41;
						continue;
					}
					goto IL_0797;
				case 16:
					if (valueCase_ == (ValueOneofCase)36)
					{
						num = 94;
						continue;
					}
					goto IL_0d45;
				case 32:
					if (valueCase_ == (ValueOneofCase)(46))
					{
						num = 67;
						continue;
					}
					goto IL_1029;
				case 49:
					if (valueCase_ == (ValueOneofCase)38)
					{
						num = 14;
						continue;
					}
					goto IL_0ebd;
				case 46:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCompareExpression))));
					goto IL_0edd;
				case 35:
					if (valueCase_ == (ValueOneofCase)(10))
					{
						num = 89;
						continue;
					}
					goto IL_0dec;
				case 44:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckExecutant))));
					goto IL_0cdb;
				case 55:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 57;
						continue;
					}
					goto IL_040e;
				case 21:
					if (valueCase_ == (ValueOneofCase)17)
					{
						num = 22;
						continue;
					}
					goto IL_092b;
				case 90:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckVkeyInput))));
					goto IL_0c92;
				case 96:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckBuffCharacterCnt));
					goto IL_0538;
				case 89:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTOnAir));
					goto IL_0dec;
				case 85:
					if (valueCase_ == (ValueOneofCase)(0x7FE0CA88 ^ 2145438343))
					{
						num = 88;
						continue;
					}
					goto IL_0512;
				case 7:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 4;
						continue;
					}
					goto IL_09c2;
				case 27:
					if (valueCase_ == (ValueOneofCase)13)
					{
						num = 13;
						continue;
					}
					goto IL_1102;
				case 0:
					if (valueCase_ == (ValueOneofCase)(31))
					{
						num = 39;
						continue;
					}
					goto IL_0f20;
				case 97:
					if (valueCase_ == (ValueOneofCase)37)
					{
						num = 84;
						continue;
					}
					goto IL_07b7;
				case 67:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckCharacterArea))));
					goto IL_1029;
				case 20:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((878968331), (-878968291)))
					{
						num = 38;
						continue;
					}
					goto IL_05a6;
				case 25:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckBoardLogic));
					goto IL_0f6d;
				case 98:
					if (valueCase_ == (ValueOneofCase)7)
					{
						num = 48;
						continue;
					}
					goto IL_12e5;
				case 69:
					if (valueCase_ == (ValueOneofCase)(19))
					{
						num = 51;
						continue;
					}
					goto IL_11db;
				case 83:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTIsCharacterActive))));
					goto IL_0c02;
				case 11:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckChessBuffCell));
					goto IL_0f62;
				case 68:
					if (valueCase_ == (ValueOneofCase)5)
					{
						num = 46;
						continue;
					}
					goto IL_0edd;
				case 74:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckEnemyCurMemberConfigID))));
					goto IL_067a;
				case 58:
					if (valueCase_ == (ValueOneofCase)16)
					{
						num = 43;
						continue;
					}
					goto IL_0c87;
				case 9:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckCharacterChessCnt));
					goto IL_0b78;
				case 62:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckAnyTeamApZero))));
					goto IL_0f9c;
				case 75:
					if (valueCase_ == (ValueOneofCase)(43))
					{
						num = 8;
						continue;
					}
					goto IL_08d4;
				case 63:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 24:
					if (valueCase_ == (ValueOneofCase)(26))
					{
						num = 28;
						continue;
					}
					goto IL_0ee8;
				case 6:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 64;
						continue;
					}
					goto IL_0208;
				case 17:
					if (valueCase_ == (ValueOneofCase)(21))
					{
						num = 36;
						continue;
					}
					goto IL_01b7;
				case 99:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckCharacterMaxOrMin))));
					goto IL_0eb2;
				case 52:
					if (valueCase_ == (ValueOneofCase)(14))
					{
						num = 74;
						continue;
					}
					goto IL_067a;
				case 34:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckRoundFirstTurn))));
					goto IL_0213;
				case 30:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCompareNumeric))));
					goto IL_1228;
				case 94:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckChessLevel));
					goto IL_0d45;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 66:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CConditionTask)(this)).CTCheckBoardTotalStar))));
					goto IL_026a;
				case 15:
					{
						if (valueCase_ == (ValueOneofCase)(0x23965891 ^ 597055631))
						{
							num = 90;
							continue;
						}
						goto IL_0c92;
					}
					IL_08d4:
					num = 73;
					continue;
					IL_01b7:
					num = 32;
					continue;
					IL_0eb2:
					num = 93;
					continue;
					IL_05a6:
					num = 91;
					continue;
					IL_0797:
					num = 81;
					continue;
					IL_067a:
					num = 7;
					continue;
					IL_040e:
					num = 10;
					continue;
					IL_0f6d:
					num = 59;
					continue;
					IL_0208:
					num = 17;
					continue;
					IL_1102:
					num = 82;
					continue;
					IL_0c92:
					num = 33;
					continue;
					IL_08ae:
					num = 16;
					continue;
					IL_12ac:
					num = 70;
					continue;
					IL_0dec:
					num = 19;
					continue;
					IL_0edd:
					num = 23;
					continue;
					IL_116f:
					num = 86;
					continue;
					IL_1029:
					num = 71;
					continue;
					IL_0d45:
					num = 97;
					continue;
					IL_0cdb:
					num = 76;
					continue;
					IL_026a:
					num = 40;
					continue;
					IL_0c0d:
					num = 54;
					continue;
					IL_0538:
					num = 0;
					continue;
					IL_11db:
					num = 61;
					continue;
					IL_12da:
					num = 63;
					continue;
					IL_0b78:
					num = 2;
					continue;
					IL_1228:
					num = 21;
					continue;
					IL_12e5:
					num = 6;
					continue;
					IL_10c9:
					num = 27;
					continue;
					IL_0a96:
					num = 49;
					continue;
					IL_0905:
					num = 85;
					continue;
					IL_0213:
					num = 37;
					continue;
					IL_121d:
					num = 69;
					continue;
					IL_075e:
					num = 92;
					continue;
					IL_0381:
					num = 56;
					continue;
					IL_0f62:
					num = 87;
					continue;
					IL_09c2:
					num = 68;
					continue;
					IL_092b:
					num = 60;
					continue;
					IL_0c87:
					num = 79;
					continue;
					IL_117a:
					num = 55;
					continue;
					IL_0f20:
					num = 15;
					continue;
					IL_0ee8:
					num = 47;
					continue;
					IL_01a1:
					num = 75;
					continue;
					IL_07b7:
					num = 58;
					continue;
					IL_0819:
					num = 72;
					continue;
					IL_0af1:
					num = 98;
					continue;
					IL_0ebd:
					num = 52;
					continue;
					IL_0c02:
					num = 24;
					continue;
					IL_0f9c:
					num = 20;
					continue;
					IL_0512:
					num = 35;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CConditionTask other)
		{
			if (other == null)
			{
				return;
			}
			int num = 93;
			while (true)
			{
				switch (num)
				{
				case 135:
					if (((Cfg.Script.CConditionTask)(this)).CTLastTurnPerform == null)
					{
						num = 112;
						break;
					}
					goto IL_145f;
				case 12:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckTurnCnt == null)
					{
						num = 125;
						break;
					}
					goto IL_0d5b;
				case 118:
					((Cfg.Script.CT_CheckChessLevel)(((Cfg.Script.CConditionTask)(this)).CTCheckChessLevel)).MergeFrom((Cfg.Script.CT_CheckChessLevel)(((Cfg.Script.CConditionTask)(other)).CTCheckChessLevel));
					goto IL_11eb;
				case 59:
					((Cfg.Script.CConditionTask)(this)).CTLastBeHitSkillTag = (Cfg.Script.CT_LastBeHitSkillTag)(new CT_LastBeHitSkillTag());
					goto IL_16fa;
				case 65:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckCharacterRangeChessCnt == null)
					{
						num = 21;
						break;
					}
					goto IL_05b5;
				case 19:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckPuppetShowState == null)
					{
						num = 119;
						break;
					}
					goto IL_05aa;
				case 144:
					((Cfg.Script.CT_CheckRecovery)(((Cfg.Script.CConditionTask)(this)).CTCheckRecovery)).MergeFrom((Cfg.Script.CT_CheckRecovery)(((Cfg.Script.CConditionTask)(other)).CTCheckRecovery));
					goto IL_11eb;
				case 92:
					((Cfg.Script.CT_CheckAnyTeamApZero)(((Cfg.Script.CConditionTask)(this)).CTCheckAnyTeamApZero)).MergeFrom((Cfg.Script.CT_CheckAnyTeamApZero)(((Cfg.Script.CConditionTask)(other)).CTCheckAnyTeamApZero));
					goto IL_11eb;
				case 104:
					((Cfg.Script.CT_CheckExecutant)(((Cfg.Script.CConditionTask)(this)).CTCheckExecutant)).MergeFrom((Cfg.Script.CT_CheckExecutant)(((Cfg.Script.CConditionTask)(other)).CTCheckExecutant));
					goto IL_11eb;
				case 39:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckRange == null)
					{
						num = 140;
						break;
					}
					goto IL_0da0;
				case 42:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckCharacterAttr == null)
					{
						num = 28;
						break;
					}
					goto IL_0cc0;
				case 117:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckCharacterChessCnt == null)
					{
						num = 96;
						break;
					}
					goto IL_17cb;
				default:
				{
					ValueOneofCase valueOneofCase = ((Cfg.Script.CConditionTask)(other)).ValueCase;
					switch (valueOneofCase - (1))
					{
					case ValueOneofCase.CTCheckBuffCellAllUnlock:
						num = 127;
						goto end_IL_000c;
					case ValueOneofCase.CTIsCharacterActive:
						num = 23;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckCharacterArea:
						num = 17;
						goto end_IL_000c;
					case ValueOneofCase.CTCompareExpression:
						num = 113;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckChessTag:
						num = 66;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckEventState:
						num = 137;
						goto end_IL_000c;
					case ValueOneofCase.CTLastTurnPerform:
						num = 12;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckState:
						num = 0;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckBuffChessValueCheck:
						num = 60;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckBoardTotalStar:
						num = 77;
						goto end_IL_000c;
					case ValueOneofCase.CTOnAir:
						num = 29;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckCharacterRangeChessCnt:
						num = 42;
						goto end_IL_000c;
					case ValueOneofCase.CTCompareTeamMemberNumericByIdx:
						num = 81;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckChessLevel:
						num = 86;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckSpChapter:
						num = 50;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckExecutant:
						num = 9;
						goto end_IL_000c;
					case ValueOneofCase.CTCompareNumeric:
						num = 109;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckPuppetShowState:
						num = 57;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckAnyTeamApZero:
						num = 130;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckTeamMemberCnt:
						num = 38;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckRoundSceneFeature:
						num = 53;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckRound:
						num = 35;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckRoundFirstTurn:
						num = 14;
						goto end_IL_000c;
					case ValueOneofCase.CTCompareTeamMemberNum:
						num = 84;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckChessBuffCell:
						num = 124;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckSpChapterTurnNum:
						num = 41;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckRange:
						num = 135;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckCharacterAttr:
						num = 136;
						goto end_IL_000c;
					case ValueOneofCase.CTLastBeHitSkillTag:
						num = 80;
						goto end_IL_000c;
					case ValueOneofCase.CTCompareTwoNumeric:
						num = 68;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckBattleEnd:
						num = 71;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckRoundStart:
						num = 132;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckFeatureActivated:
						num = 123;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckEnemyCurMemberConfigID:
						num = 33;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckBuffCharacterCnt:
						num = 65;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckPerform:
						num = 128;
						goto end_IL_000c;
					case ValueOneofCase.CTCompareTeamMemberNumericByVType:
						num = 51;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckRecovery:
						num = 39;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckCharacterMaxOrMin:
						num = 1;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckCharacterChessNumeric:
						num = 76;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckCurMemberConfigID:
						num = 87;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckBoardLogic:
						num = 145;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckVkeyInput:
						num = 19;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckChessCnt:
						num = 117;
						goto end_IL_000c;
					case ValueOneofCase.None:
						num = 48;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckFirstAttack:
						num = 8;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckLinkCharacterAttr:
						num = 79;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckCharacterChessCnt:
						num = 40;
						goto end_IL_000c;
					case ValueOneofCase.CTCheckTurnCnt:
						num = 142;
						goto end_IL_000c;
					}
					goto IL_11eb;
				}
				case 26:
					((Cfg.Script.CT_CheckPerform)(((Cfg.Script.CConditionTask)(this)).CTCheckPerform)).MergeFrom((Cfg.Script.CT_CheckPerform)(((Cfg.Script.CConditionTask)(other)).CTCheckPerform));
					goto IL_11eb;
				case 79:
					if (((Cfg.Script.CConditionTask)(this)).CTCompareNumeric == null)
					{
						num = 52;
						break;
					}
					goto IL_1347;
				case 133:
					((Cfg.Script.CT_CheckFeatureActivated)(((Cfg.Script.CConditionTask)(this)).CTCheckFeatureActivated)).MergeFrom((Cfg.Script.CT_CheckFeatureActivated)(((Cfg.Script.CConditionTask)(other)).CTCheckFeatureActivated));
					goto IL_11eb;
				case 146:
					((Cfg.Script.CT_CheckCharacterChessNumeric)(((Cfg.Script.CConditionTask)(this)).CTCheckCharacterChessNumeric)).MergeFrom((Cfg.Script.CT_CheckCharacterChessNumeric)(((Cfg.Script.CConditionTask)(other)).CTCheckCharacterChessNumeric));
					goto IL_11eb;
				case 50:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckRound == null)
					{
						num = 98;
						break;
					}
					goto IL_17c0;
				case 68:
					if (((Cfg.Script.CConditionTask)(this)).CTCompareTeamMemberNum == null)
					{
						num = 32;
						break;
					}
					goto IL_0bdf;
				case 62:
					((Cfg.Script.CT_CheckEnemyCurMemberConfigID)(((Cfg.Script.CConditionTask)(this)).CTCheckEnemyCurMemberConfigID)).MergeFrom((Cfg.Script.CT_CheckEnemyCurMemberConfigID)(((Cfg.Script.CConditionTask)(other)).CTCheckEnemyCurMemberConfigID));
					goto IL_11eb;
				case 130:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckRoundSceneFeature == null)
					{
						num = 99;
						break;
					}
					goto IL_0b0c;
				case 88:
					((Cfg.Script.CConditionTask)(this)).CTCheckFeatureActivated = (Cfg.Script.CT_CheckFeatureActivated)(new CT_CheckFeatureActivated());
					goto IL_081b;
				case 1:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckCharacterArea == null)
					{
						num = 30;
						break;
					}
					goto IL_0ac3;
				case 147:
					((Cfg.Script.CConditionTask)(this)).CTCheckState = (Cfg.Script.CT_CheckState)(new CT_CheckState());
					goto IL_1454;
				case 71:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckBuffChessValueCheck == null)
					{
						num = 3;
						break;
					}
					goto IL_079b;
				case 110:
					((Cfg.Script.CConditionTask)(this)).CTCheckRoundFirstTurn = (Cfg.Script.CT_CheckRoundFirstTurn)(new CT_CheckRoundFirstTurn());
					goto IL_05d5;
				case 113:
					if (((Cfg.Script.CConditionTask)(this)).CTCompareTwoNumeric == null)
					{
						num = 72;
						break;
					}
					goto IL_0c14;
				case 8:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckRoundFirstTurn == null)
					{
						num = 110;
						break;
					}
					goto IL_05d5;
				case 148:
					((Cfg.Script.CT_CompareExpression)(((Cfg.Script.CConditionTask)(this)).CTCompareExpression)).MergeFrom((Cfg.Script.CT_CompareExpression)(((Cfg.Script.CConditionTask)(other)).CTCompareExpression));
					goto IL_11eb;
				case 38:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckAnyTeamApZero == null)
					{
						num = 121;
						break;
					}
					goto IL_029f;
				case 94:
					((Cfg.Script.CConditionTask)(this)).CTCheckEventState = (Cfg.Script.CT_CheckEventState)(new CT_CheckEventState());
					goto IL_12e1;
				case 25:
					((Cfg.Script.CT_CheckRange)(((Cfg.Script.CConditionTask)(this)).CTCheckRange)).MergeFrom((Cfg.Script.CT_CheckRange)(((Cfg.Script.CConditionTask)(other)).CTCheckRange));
					goto IL_11eb;
				case 14:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckRoundStart == null)
					{
						num = 85;
						break;
					}
					goto IL_058a;
				case 37:
					((Cfg.Script.CConditionTask)(this)).CTCheckCurMemberConfigID = (Cfg.Script.CT_CheckCurMemberConfigID)(new CT_CheckCurMemberConfigID());
					goto IL_148a;
				case 78:
					((Cfg.Script.CT_CheckTurnCnt)(((Cfg.Script.CConditionTask)(this)).CTCheckTurnCnt)).MergeFrom((Cfg.Script.CT_CheckTurnCnt)(((Cfg.Script.CConditionTask)(other)).CTCheckTurnCnt));
					goto IL_11eb;
				case 74:
					((Cfg.Script.CT_CheckTeamPerception)(((Cfg.Script.CConditionTask)(this)).CTCheckTeamPerception)).MergeFrom((Cfg.Script.CT_CheckTeamPerception)(((Cfg.Script.CConditionTask)(other)).CTCheckTeamPerception));
					goto IL_11eb;
				case 53:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckEventState == null)
					{
						num = 94;
						break;
					}
					goto IL_12e1;
				case 116:
					((Cfg.Script.CT_CheckRoundSceneFeature)(((Cfg.Script.CConditionTask)(this)).CTCheckRoundSceneFeature)).MergeFrom((Cfg.Script.CT_CheckRoundSceneFeature)(((Cfg.Script.CConditionTask)(other)).CTCheckRoundSceneFeature));
					goto IL_11eb;
				case 27:
					((Cfg.Script.CT_CompareTeamMemberNum)(((Cfg.Script.CConditionTask)(this)).CTCompareTeamMemberNum)).MergeFrom((Cfg.Script.CT_CompareTeamMemberNum)(((Cfg.Script.CConditionTask)(other)).CTCompareTeamMemberNum));
					goto IL_11eb;
				case 3:
					((Cfg.Script.CConditionTask)(this)).CTCheckBuffChessValueCheck = (Cfg.Script.CT_CheckBuffChessValueCheck)(new CT_CheckBuffChessValueCheck());
					goto IL_079b;
				case 69:
					((Cfg.Script.CConditionTask)(this)).CTCheckVkeyInput = (Cfg.Script.CT_CheckVkeyInput)(new CT_CheckVkeyInput());
					goto IL_1525;
				case 63:
					((Cfg.Script.CT_OnAir)(((Cfg.Script.CConditionTask)(this)).CTOnAir)).MergeFrom((Cfg.Script.CT_OnAir)(((Cfg.Script.CConditionTask)(other)).CTOnAir));
					goto IL_11eb;
				case 86:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckCharacterChessNumeric == null)
					{
						num = 47;
						break;
					}
					goto IL_0770;
				case 7:
					((Cfg.Script.CT_CompareNumeric)(((Cfg.Script.CConditionTask)(this)).CTCompareNumeric)).MergeFrom((Cfg.Script.CT_CompareNumeric)(((Cfg.Script.CConditionTask)(other)).CTCompareNumeric));
					goto IL_11eb;
				case 43:
					((Cfg.Script.CT_CheckCharacterMaxOrMin)(((Cfg.Script.CConditionTask)(this)).CTCheckCharacterMaxOrMin)).MergeFrom((Cfg.Script.CT_CheckCharacterMaxOrMin)(((Cfg.Script.CConditionTask)(other)).CTCheckCharacterMaxOrMin));
					goto IL_11eb;
				case 49:
					((Cfg.Script.CT_CheckFirstAttack)(((Cfg.Script.CConditionTask)(this)).CTCheckFirstAttack)).MergeFrom((Cfg.Script.CT_CheckFirstAttack)(((Cfg.Script.CConditionTask)(other)).CTCheckFirstAttack));
					goto IL_11eb;
				case 80:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckFirstAttack == null)
					{
						num = 18;
						break;
					}
					goto IL_1027;
				case 41:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckTeamMemberCnt == null)
					{
						num = 58;
						break;
					}
					goto IL_0b01;
				case 128:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckSpChapterTurnNum == null)
					{
						num = 45;
						break;
					}
					goto IL_1619;
				case 48:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckLinkCharacterAttr == null)
					{
						num = 91;
						break;
					}
					goto IL_08c5;
				case 112:
					((Cfg.Script.CConditionTask)(this)).CTLastTurnPerform = (Cfg.Script.CT_LastTurnPerform)(new CT_LastTurnPerform());
					goto IL_145f;
				case 101:
					((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(((Cfg.Script.CConditionTask)(this)).CTCompareTeamMemberNumericByIdx)).MergeFrom((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(((Cfg.Script.CConditionTask)(other)).CTCompareTeamMemberNumericByIdx));
					goto IL_11eb;
				case 115:
					((Cfg.Script.CT_CheckState)(((Cfg.Script.CConditionTask)(this)).CTCheckState)).MergeFrom((Cfg.Script.CT_CheckState)(((Cfg.Script.CConditionTask)(other)).CTCheckState));
					goto IL_11eb;
				case 145:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckTeamPerception == null)
					{
						num = 36;
						break;
					}
					goto IL_0b17;
				case 109:
					if (((Cfg.Script.CConditionTask)(this)).CTCompareTeamMemberNumericByIdx == null)
					{
						num = 15;
						break;
					}
					goto IL_03f4;
				case 22:
					((Cfg.Script.CT_CheckChessBuffCell)(((Cfg.Script.CConditionTask)(this)).CTCheckChessBuffCell)).MergeFrom((Cfg.Script.CT_CheckChessBuffCell)(((Cfg.Script.CConditionTask)(other)).CTCheckChessBuffCell));
					goto IL_11eb;
				case 5:
					((Cfg.Script.CT_CheckCharacterChessCnt)(((Cfg.Script.CConditionTask)(this)).CTCheckCharacterChessCnt)).MergeFrom((Cfg.Script.CT_CheckCharacterChessCnt)(((Cfg.Script.CConditionTask)(other)).CTCheckCharacterChessCnt));
					goto IL_11eb;
				case 84:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckSpChapter == null)
					{
						num = 141;
						break;
					}
					goto IL_0679;
				case 142:
					if (((Cfg.Script.CConditionTask)(this)).CTLastBeHitSkillTag == null)
					{
						num = 59;
						break;
					}
					goto IL_16fa;
				case 9:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckCurMemberConfigID == null)
					{
						num = 37;
						break;
					}
					goto IL_148a;
				case 96:
					((Cfg.Script.CConditionTask)(this)).CTCheckCharacterChessCnt = (Cfg.Script.CT_CheckCharacterChessCnt)(new CT_CheckCharacterChessCnt());
					goto IL_17cb;
				case 51:
					if (((Cfg.Script.CConditionTask)(this)).CTCompareExpression == null)
					{
						num = 6;
						break;
					}
					goto IL_08d0;
				case 139:
					((Cfg.Script.CT_CheckVkeyInput)(((Cfg.Script.CConditionTask)(this)).CTCheckVkeyInput)).MergeFrom((Cfg.Script.CT_CheckVkeyInput)(((Cfg.Script.CConditionTask)(other)).CTCheckVkeyInput));
					goto IL_11eb;
				case 105:
					((Cfg.Script.CT_CheckSpChapter)(((Cfg.Script.CConditionTask)(this)).CTCheckSpChapter)).MergeFrom((Cfg.Script.CT_CheckSpChapter)(((Cfg.Script.CConditionTask)(other)).CTCheckSpChapter));
					goto IL_11eb;
				case 132:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckPerform == null)
					{
						num = 10;
						break;
					}
					goto IL_11e0;
				case 72:
					((Cfg.Script.CConditionTask)(this)).CTCompareTwoNumeric = (Cfg.Script.CT_CompareTwoNumeric)(new CT_CompareTwoNumeric());
					goto IL_0c14;
				case 85:
					((Cfg.Script.CConditionTask)(this)).CTCheckRoundStart = (Cfg.Script.CT_CheckRoundStart)(new CT_CheckRoundStart());
					goto IL_058a;
				case 64:
					((Cfg.Script.CT_LastTurnPerform)(((Cfg.Script.CConditionTask)(this)).CTLastTurnPerform)).MergeFrom((Cfg.Script.CT_LastTurnPerform)(((Cfg.Script.CConditionTask)(other)).CTLastTurnPerform));
					goto IL_11eb;
				case 134:
					((Cfg.Script.CT_CheckPuppetShowState)(((Cfg.Script.CConditionTask)(this)).CTCheckPuppetShowState)).MergeFrom((Cfg.Script.CT_CheckPuppetShowState)(((Cfg.Script.CConditionTask)(other)).CTCheckPuppetShowState));
					goto IL_11eb;
				case 136:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckCharacterMaxOrMin == null)
					{
						num = 126;
						break;
					}
					goto IL_178a;
				case 28:
					((Cfg.Script.CConditionTask)(this)).CTCheckCharacterAttr = (Cfg.Script.CT_CheckCharacterAttr)(new CT_CheckCharacterAttr());
					goto IL_0cc0;
				case 123:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckChessLevel == null)
					{
						num = 107;
						break;
					}
					goto IL_0f87;
				case 121:
					((Cfg.Script.CConditionTask)(this)).CTCheckAnyTeamApZero = (Cfg.Script.CT_CheckAnyTeamApZero)(new CT_CheckAnyTeamApZero());
					goto IL_029f;
				case 91:
					((Cfg.Script.CConditionTask)(this)).CTCheckLinkCharacterAttr = (Cfg.Script.CT_CheckLinkCharacterAttr)(new CT_CheckLinkCharacterAttr());
					goto IL_08c5;
				case 58:
					((Cfg.Script.CConditionTask)(this)).CTCheckTeamMemberCnt = (Cfg.Script.CT_CheckTeamMemberCnt)(new CT_CheckTeamMemberCnt());
					goto IL_0b01;
				case 2:
					((Cfg.Script.CConditionTask)(this)).CTCheckBuffCharacterCnt = (Cfg.Script.CT_CheckBuffCharacterCnt)(new CT_CheckBuffCharacterCnt());
					goto IL_16ef;
				case 40:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckBoardTotalStar == null)
					{
						num = 108;
						break;
					}
					goto IL_0375;
				case 18:
					((Cfg.Script.CConditionTask)(this)).CTCheckFirstAttack = (Cfg.Script.CT_CheckFirstAttack)(new CT_CheckFirstAttack());
					goto IL_1027;
				case 126:
					((Cfg.Script.CConditionTask)(this)).CTCheckCharacterMaxOrMin = (Cfg.Script.CT_CheckCharacterMaxOrMin)(new CT_CheckCharacterMaxOrMin());
					goto IL_178a;
				case 66:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckBattleEnd == null)
					{
						num = 34;
						break;
					}
					goto IL_1317;
				case 140:
					((Cfg.Script.CConditionTask)(this)).CTCheckRange = (Cfg.Script.CT_CheckRange)(new CT_CheckRange());
					goto IL_0da0;
				case 73:
					((Cfg.Script.CT_CheckBuffCellAllUnlock)(((Cfg.Script.CConditionTask)(this)).CTCheckBuffCellAllUnlock)).MergeFrom((Cfg.Script.CT_CheckBuffCellAllUnlock)(((Cfg.Script.CConditionTask)(other)).CTCheckBuffCellAllUnlock));
					goto IL_11eb;
				case 36:
					((Cfg.Script.CConditionTask)(this)).CTCheckTeamPerception = (Cfg.Script.CT_CheckTeamPerception)(new CT_CheckTeamPerception());
					goto IL_0b17;
				case 24:
					((Cfg.Script.CT_CheckRoundStart)(((Cfg.Script.CConditionTask)(this)).CTCheckRoundStart)).MergeFrom((Cfg.Script.CT_CheckRoundStart)(((Cfg.Script.CConditionTask)(other)).CTCheckRoundStart));
					goto IL_11eb;
				case 108:
					((Cfg.Script.CConditionTask)(this)).CTCheckBoardTotalStar = (Cfg.Script.CT_CheckBoardTotalStar)(new CT_CheckBoardTotalStar());
					goto IL_0375;
				case 98:
					((Cfg.Script.CConditionTask)(this)).CTCheckRound = (Cfg.Script.CT_CheckRound)(new CT_CheckRound());
					goto IL_17c0;
				case 15:
					((Cfg.Script.CConditionTask)(this)).CTCompareTeamMemberNumericByIdx = (Cfg.Script.CT_CompareTeamMemberNumericByIdx)(new CT_CompareTeamMemberNumericByIdx());
					goto IL_03f4;
				case 95:
					((Cfg.Script.CT_CheckCharacterArea)(((Cfg.Script.CConditionTask)(this)).CTCheckCharacterArea)).MergeFrom((Cfg.Script.CT_CheckCharacterArea)(((Cfg.Script.CConditionTask)(other)).CTCheckCharacterArea));
					goto IL_11eb;
				case 83:
					((Cfg.Script.CT_CheckTeamMemberCnt)(((Cfg.Script.CConditionTask)(this)).CTCheckTeamMemberCnt)).MergeFrom((Cfg.Script.CT_CheckTeamMemberCnt)(((Cfg.Script.CConditionTask)(other)).CTCheckTeamMemberCnt));
					goto IL_11eb;
				case 111:
					((Cfg.Script.CT_CheckSpChapterTurnNum)(((Cfg.Script.CConditionTask)(this)).CTCheckSpChapterTurnNum)).MergeFrom((Cfg.Script.CT_CheckSpChapterTurnNum)(((Cfg.Script.CConditionTask)(other)).CTCheckSpChapterTurnNum));
					goto IL_11eb;
				case 4:
					((Cfg.Script.CConditionTask)(this)).CTCheckExecutant = (Cfg.Script.CT_CheckExecutant)(new CT_CheckExecutant());
					goto IL_0bd4;
				case 56:
					((Cfg.Script.CT_CheckLinkCharacterAttr)(((Cfg.Script.CConditionTask)(this)).CTCheckLinkCharacterAttr)).MergeFrom((Cfg.Script.CT_CheckLinkCharacterAttr)(((Cfg.Script.CConditionTask)(other)).CTCheckLinkCharacterAttr));
					goto IL_11eb;
				case 81:
					if (((Cfg.Script.CConditionTask)(this)).CTCompareTeamMemberNumericByVType == null)
					{
						num = 131;
						break;
					}
					goto IL_0f0c;
				case 106:
					((Cfg.Script.CConditionTask)(this)).CTIsCharacterActive = (Cfg.Script.CT_IsCharacterActive)(new CT_IsCharacterActive());
					goto IL_062f;
				case 90:
					((Cfg.Script.CT_CheckChessCnt)(((Cfg.Script.CConditionTask)(this)).CTCheckChessCnt)).MergeFrom((Cfg.Script.CT_CheckChessCnt)(((Cfg.Script.CConditionTask)(other)).CTCheckChessCnt));
					goto IL_11eb;
				case 11:
					((Cfg.Script.CT_CompareTwoNumeric)(((Cfg.Script.CConditionTask)(this)).CTCompareTwoNumeric)).MergeFrom((Cfg.Script.CT_CompareTwoNumeric)(((Cfg.Script.CConditionTask)(other)).CTCompareTwoNumeric));
					goto IL_11eb;
				case 35:
					if (((Cfg.Script.CConditionTask)(this)).CTOnAir == null)
					{
						num = 122;
						break;
					}
					goto IL_077b;
				case 119:
					((Cfg.Script.CConditionTask)(this)).CTCheckPuppetShowState = (Cfg.Script.CT_CheckPuppetShowState)(new CT_CheckPuppetShowState());
					goto IL_05aa;
				case 97:
					((Cfg.Script.CT_CheckRoundFirstTurn)(((Cfg.Script.CConditionTask)(this)).CTCheckRoundFirstTurn)).MergeFrom((Cfg.Script.CT_CheckRoundFirstTurn)(((Cfg.Script.CConditionTask)(other)).CTCheckRoundFirstTurn));
					goto IL_11eb;
				case 131:
					((Cfg.Script.CConditionTask)(this)).CTCompareTeamMemberNumericByVType = (Cfg.Script.CT_CompareTeamMemberNumericByVType)(new CT_CompareTeamMemberNumericByVType());
					goto IL_0f0c;
				case 23:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckExecutant == null)
					{
						num = 4;
						break;
					}
					goto IL_0bd4;
				case 114:
					((Cfg.Script.CT_CheckChessTag)(((Cfg.Script.CConditionTask)(this)).CTCheckChessTag)).MergeFrom((Cfg.Script.CT_CheckChessTag)(((Cfg.Script.CConditionTask)(other)).CTCheckChessTag));
					goto IL_11eb;
				case 33:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckState == null)
					{
						num = 147;
						break;
					}
					goto IL_1454;
				case 129:
					((Cfg.Script.CT_CheckBoardLogic)(((Cfg.Script.CConditionTask)(this)).CTCheckBoardLogic)).MergeFrom((Cfg.Script.CT_CheckBoardLogic)(((Cfg.Script.CConditionTask)(other)).CTCheckBoardLogic));
					goto IL_11eb;
				case 17:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckBuffCellAllUnlock == null)
					{
						num = 89;
						break;
					}
					goto IL_1367;
				case 77:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckFeatureActivated == null)
					{
						num = 88;
						break;
					}
					goto IL_081b;
				case 127:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckBoardLogic == null)
					{
						num = 75;
						break;
					}
					goto IL_0b59;
				case 107:
					((Cfg.Script.CConditionTask)(this)).CTCheckChessLevel = (Cfg.Script.CT_CheckChessLevel)(new CT_CheckChessLevel());
					goto IL_0f87;
				case 10:
					((Cfg.Script.CConditionTask)(this)).CTCheckPerform = (Cfg.Script.CT_CheckPerform)(new CT_CheckPerform());
					goto IL_11e0;
				case 137:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckVkeyInput == null)
					{
						num = 69;
						break;
					}
					goto IL_1525;
				case 124:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckBuffCharacterCnt == null)
					{
						num = 2;
						break;
					}
					goto IL_16ef;
				case 87:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckEnemyCurMemberConfigID == null)
					{
						num = 31;
						break;
					}
					goto IL_159f;
				case 82:
					((Cfg.Script.CT_CheckBoardTotalStar)(((Cfg.Script.CConditionTask)(this)).CTCheckBoardTotalStar)).MergeFrom((Cfg.Script.CT_CheckBoardTotalStar)(((Cfg.Script.CConditionTask)(other)).CTCheckBoardTotalStar));
					goto IL_11eb;
				case 31:
					((Cfg.Script.CConditionTask)(this)).CTCheckEnemyCurMemberConfigID = (Cfg.Script.CT_CheckEnemyCurMemberConfigID)(new CT_CheckEnemyCurMemberConfigID());
					goto IL_159f;
				case 100:
					((Cfg.Script.CT_CheckRound)(((Cfg.Script.CConditionTask)(this)).CTCheckRound)).MergeFrom((Cfg.Script.CT_CheckRound)(((Cfg.Script.CConditionTask)(other)).CTCheckRound));
					goto IL_11eb;
				case 46:
					((Cfg.Script.CT_CheckEventState)(((Cfg.Script.CConditionTask)(this)).CTCheckEventState)).MergeFrom((Cfg.Script.CT_CheckEventState)(((Cfg.Script.CConditionTask)(other)).CTCheckEventState));
					goto IL_11eb;
				case 13:
					((Cfg.Script.CConditionTask)(this)).CTCheckChessTag = (Cfg.Script.CT_CheckChessTag)(new CT_CheckChessTag());
					goto IL_14df;
				case 32:
					((Cfg.Script.CConditionTask)(this)).CTCompareTeamMemberNum = (Cfg.Script.CT_CompareTeamMemberNum)(new CT_CompareTeamMemberNum());
					goto IL_0bdf;
				case 44:
					((Cfg.Script.CConditionTask)(this)).CTCheckRecovery = (Cfg.Script.CT_CheckRecovery)(new CT_CheckRecovery());
					goto IL_1710;
				case 67:
					((Cfg.Script.CT_CheckCharacterRangeChessCnt)(((Cfg.Script.CConditionTask)(this)).CTCheckCharacterRangeChessCnt)).MergeFrom((Cfg.Script.CT_CheckCharacterRangeChessCnt)(((Cfg.Script.CConditionTask)(other)).CTCheckCharacterRangeChessCnt));
					goto IL_11eb;
				case 16:
					((Cfg.Script.CT_CheckBuffChessValueCheck)(((Cfg.Script.CConditionTask)(this)).CTCheckBuffChessValueCheck)).MergeFrom((Cfg.Script.CT_CheckBuffChessValueCheck)(((Cfg.Script.CConditionTask)(other)).CTCheckBuffChessValueCheck));
					goto IL_11eb;
				case 138:
					((Cfg.Script.CT_CheckBuffCharacterCnt)(((Cfg.Script.CConditionTask)(this)).CTCheckBuffCharacterCnt)).MergeFrom((Cfg.Script.CT_CheckBuffCharacterCnt)(((Cfg.Script.CConditionTask)(other)).CTCheckBuffCharacterCnt));
					goto IL_11eb;
				case 55:
					((Cfg.Script.CT_CheckBattleEnd)(((Cfg.Script.CConditionTask)(this)).CTCheckBattleEnd)).MergeFrom((Cfg.Script.CT_CheckBattleEnd)(((Cfg.Script.CConditionTask)(other)).CTCheckBattleEnd));
					goto IL_11eb;
				case 30:
					((Cfg.Script.CConditionTask)(this)).CTCheckCharacterArea = (Cfg.Script.CT_CheckCharacterArea)(new CT_CheckCharacterArea());
					goto IL_0ac3;
				case 103:
					((Cfg.Script.CConditionTask)(this)).CTCheckChessBuffCell = (Cfg.Script.CT_CheckChessBuffCell)(new CT_CheckChessBuffCell());
					goto IL_0e5c;
				case 75:
					((Cfg.Script.CConditionTask)(this)).CTCheckBoardLogic = (Cfg.Script.CT_CheckBoardLogic)(new CT_CheckBoardLogic());
					goto IL_0b59;
				case 102:
					((Cfg.Script.CT_LastBeHitSkillTag)(((Cfg.Script.CConditionTask)(this)).CTLastBeHitSkillTag)).MergeFrom((Cfg.Script.CT_LastBeHitSkillTag)(((Cfg.Script.CConditionTask)(other)).CTLastBeHitSkillTag));
					goto IL_11eb;
				case 54:
					((Cfg.Script.CT_CheckCharacterAttr)(((Cfg.Script.CConditionTask)(this)).CTCheckCharacterAttr)).MergeFrom((Cfg.Script.CT_CheckCharacterAttr)(((Cfg.Script.CConditionTask)(other)).CTCheckCharacterAttr));
					goto IL_11eb;
				case 61:
					((Cfg.Script.CT_CompareTeamMemberNumericByVType)(((Cfg.Script.CConditionTask)(this)).CTCompareTeamMemberNumericByVType)).MergeFrom((Cfg.Script.CT_CompareTeamMemberNumericByVType)(((Cfg.Script.CConditionTask)(other)).CTCompareTeamMemberNumericByVType));
					goto IL_11eb;
				case 89:
					((Cfg.Script.CConditionTask)(this)).CTCheckBuffCellAllUnlock = (Cfg.Script.CT_CheckBuffCellAllUnlock)(new CT_CheckBuffCellAllUnlock());
					goto IL_1367;
				case 52:
					((Cfg.Script.CConditionTask)(this)).CTCompareNumeric = (Cfg.Script.CT_CompareNumeric)(new CT_CompareNumeric());
					goto IL_1347;
				case 6:
					((Cfg.Script.CConditionTask)(this)).CTCompareExpression = (Cfg.Script.CT_CompareExpression)(new CT_CompareExpression());
					goto IL_08d0;
				case 29:
					if (((Cfg.Script.CConditionTask)(this)).CTIsCharacterActive == null)
					{
						num = 106;
						break;
					}
					goto IL_062f;
				case 60:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckChessBuffCell == null)
					{
						num = 103;
						break;
					}
					goto IL_0e5c;
				case 141:
					((Cfg.Script.CConditionTask)(this)).CTCheckSpChapter = (Cfg.Script.CT_CheckSpChapter)(new CT_CheckSpChapter());
					goto IL_0679;
				case 34:
					((Cfg.Script.CConditionTask)(this)).CTCheckBattleEnd = (Cfg.Script.CT_CheckBattleEnd)(new CT_CheckBattleEnd());
					goto IL_1317;
				case 0:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckRecovery == null)
					{
						num = 44;
						break;
					}
					goto IL_1710;
				case 122:
					((Cfg.Script.CConditionTask)(this)).CTOnAir = (Cfg.Script.CT_OnAir)(new CT_OnAir());
					goto IL_077b;
				case 120:
					((Cfg.Script.CT_IsCharacterActive)(((Cfg.Script.CConditionTask)(this)).CTIsCharacterActive)).MergeFrom((Cfg.Script.CT_IsCharacterActive)(((Cfg.Script.CConditionTask)(other)).CTIsCharacterActive));
					goto IL_11eb;
				case 21:
					((Cfg.Script.CConditionTask)(this)).CTCheckCharacterRangeChessCnt = (Cfg.Script.CT_CheckCharacterRangeChessCnt)(new CT_CheckCharacterRangeChessCnt());
					goto IL_05b5;
				case 47:
					((Cfg.Script.CConditionTask)(this)).CTCheckCharacterChessNumeric = (Cfg.Script.CT_CheckCharacterChessNumeric)(new CT_CheckCharacterChessNumeric());
					goto IL_0770;
				case 45:
					((Cfg.Script.CConditionTask)(this)).CTCheckSpChapterTurnNum = (Cfg.Script.CT_CheckSpChapterTurnNum)(new CT_CheckSpChapterTurnNum());
					goto IL_1619;
				case 70:
					((Cfg.Script.CConditionTask)(this)).CTCheckChessCnt = (Cfg.Script.CT_CheckChessCnt)(new CT_CheckChessCnt());
					goto IL_17ec;
				case 125:
					((Cfg.Script.CConditionTask)(this)).CTCheckTurnCnt = (Cfg.Script.CT_CheckTurnCnt)(new CT_CheckTurnCnt());
					goto IL_0d5b;
				case 76:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckChessTag == null)
					{
						num = 13;
						break;
					}
					goto IL_14df;
				case 99:
					((Cfg.Script.CConditionTask)(this)).CTCheckRoundSceneFeature = (Cfg.Script.CT_CheckRoundSceneFeature)(new CT_CheckRoundSceneFeature());
					goto IL_0b0c;
				case 20:
					((Cfg.Script.CT_CheckCurMemberConfigID)(((Cfg.Script.CConditionTask)(this)).CTCheckCurMemberConfigID)).MergeFrom((Cfg.Script.CT_CheckCurMemberConfigID)(((Cfg.Script.CConditionTask)(other)).CTCheckCurMemberConfigID));
					goto IL_11eb;
				case 57:
					if (((Cfg.Script.CConditionTask)(this)).CTCheckChessCnt == null)
					{
						num = 70;
						break;
					}
					goto IL_17ec;
				case 143:
					{
						_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0ac3:
					num = 95;
					break;
					IL_17ec:
					num = 90;
					break;
					IL_081b:
					num = 133;
					break;
					IL_0e5c:
					num = 22;
					break;
					IL_1710:
					num = 144;
					break;
					IL_14df:
					num = 114;
					break;
					IL_05b5:
					num = 67;
					break;
					IL_159f:
					num = 62;
					break;
					IL_0b0c:
					num = 116;
					break;
					IL_0b59:
					num = 129;
					break;
					IL_0bdf:
					num = 27;
					break;
					IL_1367:
					num = 73;
					break;
					IL_16fa:
					num = 102;
					break;
					IL_17c0:
					num = 100;
					break;
					IL_077b:
					num = 63;
					break;
					IL_062f:
					num = 120;
					break;
					IL_0f0c:
					num = 61;
					break;
					IL_0bd4:
					num = 104;
					break;
					IL_1317:
					num = 55;
					break;
					IL_0375:
					num = 82;
					break;
					IL_16ef:
					num = 138;
					break;
					IL_0f87:
					num = 118;
					break;
					IL_1347:
					num = 7;
					break;
					IL_178a:
					num = 43;
					break;
					IL_11e0:
					num = 26;
					break;
					IL_08d0:
					num = 148;
					break;
					IL_11eb:
					num = 143;
					break;
					IL_17cb:
					num = 5;
					break;
					IL_0679:
					num = 105;
					break;
					IL_03f4:
					num = 101;
					break;
					IL_0b17:
					num = 74;
					break;
					IL_0cc0:
					num = 54;
					break;
					IL_08c5:
					num = 56;
					break;
					IL_1619:
					num = 111;
					break;
					IL_145f:
					num = 64;
					break;
					IL_0b01:
					num = 83;
					break;
					IL_0da0:
					num = 25;
					break;
					IL_1027:
					num = 49;
					break;
					IL_0770:
					num = 146;
					break;
					IL_1525:
					num = 139;
					break;
					IL_148a:
					num = 20;
					break;
					IL_058a:
					num = 24;
					break;
					IL_12e1:
					num = 46;
					break;
					IL_029f:
					num = 92;
					break;
					IL_0d5b:
					num = 78;
					break;
					IL_05aa:
					num = 134;
					break;
					IL_0c14:
					num = 11;
					break;
					IL_05d5:
					num = 97;
					break;
					IL_079b:
					num = 16;
					break;
					IL_1454:
					num = 115;
					break;
					end_IL_000c:
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			CT_CheckSpChapterTurnNum cT_CheckSpChapterTurnNum = default;
			uint num2 = default;
			CT_CheckCurMemberConfigID cT_CheckCurMemberConfigID = default;
			CT_CheckCharacterMaxOrMin cT_CheckCharacterMaxOrMin = default;
			CT_CheckRange cT_CheckRange = default;
			CT_CheckEventState cT_CheckEventState = default;
			CT_CheckLinkCharacterAttr cT_CheckLinkCharacterAttr = default;
			CT_CheckCharacterAttr cT_CheckCharacterAttr = default;
			CT_CheckAnyTeamApZero cT_CheckAnyTeamApZero = default;
			CT_CheckPerform cT_CheckPerform = default;
			CT_CheckRoundStart cT_CheckRoundStart = default;
			CT_CheckCharacterChessNumeric cT_CheckCharacterChessNumeric = default;
			CT_CheckExecutant cT_CheckExecutant = default;
			CT_CheckPuppetShowState cT_CheckPuppetShowState = default;
			CT_CheckChessTag cT_CheckChessTag = default;
			CT_CheckTeamPerception cT_CheckTeamPerception = default;
			CT_CheckCharacterArea cT_CheckCharacterArea = default;
			CT_CheckRoundFirstTurn cT_CheckRoundFirstTurn = default;
			CT_CheckTeamMemberCnt cT_CheckTeamMemberCnt = default;
			CT_CheckChessLevel cT_CheckChessLevel = default;
			CT_CheckRecovery cT_CheckRecovery = default;
			CT_CheckRoundSceneFeature cT_CheckRoundSceneFeature = default;
			CT_CheckBattleEnd cT_CheckBattleEnd = default;
			CT_CheckCharacterChessCnt cT_CheckCharacterChessCnt = default;
			CT_CheckChessCnt cT_CheckChessCnt = default;
			CT_LastBeHitSkillTag cT_LastBeHitSkillTag = default;
			CT_CompareNumeric cT_CompareNumeric = default;
			CT_CheckSpChapter cT_CheckSpChapter = default;
			CT_CheckBuffCellAllUnlock cT_CheckBuffCellAllUnlock = default;
			CT_IsCharacterActive cT_IsCharacterActive = default;
			CT_CheckBoardLogic cT_CheckBoardLogic = default;
			CT_CheckBuffCharacterCnt cT_CheckBuffCharacterCnt = default;
			CT_CompareTwoNumeric cT_CompareTwoNumeric = default;
			CT_CheckRound cT_CheckRound = default;
			CT_CheckTurnCnt cT_CheckTurnCnt = default;
			CT_OnAir cT_OnAir = default;
			CT_CheckFeatureActivated cT_CheckFeatureActivated = default;
			CT_CompareTeamMemberNumericByIdx cT_CompareTeamMemberNumericByIdx = default;
			CT_CheckBuffChessValueCheck cT_CheckBuffChessValueCheck = default;
			CT_CompareTeamMemberNumericByVType cT_CompareTeamMemberNumericByVType = default;
			CT_CheckVkeyInput cT_CheckVkeyInput = default;
			CT_CheckCharacterRangeChessCnt cT_CheckCharacterRangeChessCnt = default;
			CT_CompareExpression cT_CompareExpression = default;
			CT_CompareTeamMemberNum cT_CompareTeamMemberNum = default;
			CT_CheckChessBuffCell cT_CheckChessBuffCell = default;
			CT_CheckFirstAttack cT_CheckFirstAttack = default;
			CT_CheckEnemyCurMemberConfigID cT_CheckEnemyCurMemberConfigID = default;
			CT_CheckState cT_CheckState = default;
			CT_CheckBoardTotalStar cT_CheckBoardTotalStar = default;
			CT_LastTurnPerform cT_LastTurnPerform = default;
			while (true)
			{
				int num = 53;
				while (true)
				{
					switch (num)
					{
					case 32:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckSpChapterTurnNum));
						((Cfg.Script.CConditionTask)(this)).CTCheckSpChapterTurnNum = (Cfg.Script.CT_CheckSpChapterTurnNum)(cT_CheckSpChapterTurnNum);
						break;
					case 51:
						num = ((num2 > (uint)170) ? 160 : 191);
						continue;
					case 76:
						((Cfg.Script.CT_CheckCurMemberConfigID)(cT_CheckCurMemberConfigID)).MergeFrom((Cfg.Script.CT_CheckCurMemberConfigID)(((Cfg.Script.CConditionTask)(this)).CTCheckCurMemberConfigID));
						goto IL_0af2;
					case 48:
						cT_CheckCharacterMaxOrMin = new CT_CheckCharacterMaxOrMin();
						if (valueCase_ == (ValueOneofCase)(45))
						{
							num = 97;
							continue;
						}
						goto IL_0aba;
					case 36:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckRange));
						((Cfg.Script.CConditionTask)(this)).CTCheckRange = (Cfg.Script.CT_CheckRange)(cT_CheckRange);
						break;
					case 184:
						num = ((num2 != (uint)(42)) ? 41 : 42);
						continue;
					case 154:
						((Cfg.Script.CT_CheckEventState)(cT_CheckEventState)).MergeFrom((Cfg.Script.CT_CheckEventState)(((Cfg.Script.CConditionTask)(this)).CTCheckEventState));
						goto IL_04c8;
					case 115:
						cT_CheckLinkCharacterAttr = new CT_CheckLinkCharacterAttr();
						if (valueCase_ == (ValueOneofCase)(1))
						{
							num = 150;
							continue;
						}
						goto IL_22c1;
					case 64:
						((Cfg.Script.CT_CheckCharacterAttr)(cT_CheckCharacterAttr)).MergeFrom((Cfg.Script.CT_CheckCharacterAttr)(((Cfg.Script.CConditionTask)(this)).CTCheckCharacterAttr));
						goto IL_0559;
					case 47:
						num = ((num2 == (uint)(322)) ? 84 : 61);
						continue;
					case 66:
						cT_CheckAnyTeamApZero = new CT_CheckAnyTeamApZero();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((1715253908), (1715253903)))
						{
							num = 208;
							continue;
						}
						goto IL_24b4;
					case 126:
						cT_CheckPerform = new CT_CheckPerform();
						if (valueCase_ == (ValueOneofCase)(24))
						{
							num = 156;
							continue;
						}
						goto IL_103f;
					case 71:
						num = ((num2 != (uint)(298)) ? 206 : 204);
						continue;
					case 107:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckRoundStart));
						((Cfg.Script.CConditionTask)(this)).CTCheckRoundStart = (Cfg.Script.CT_CheckRoundStart)(cT_CheckRoundStart);
						break;
					case 179:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckCharacterChessNumeric));
						((Cfg.Script.CConditionTask)(this)).CTCheckCharacterChessNumeric = (Cfg.Script.CT_CheckCharacterChessNumeric)(cT_CheckCharacterChessNumeric);
						break;
					case 134:
						if (num2 != (uint)(194))
						{
							goto IL_0515;
						}
						num = 126;
						continue;
					case 73:
						cT_CheckExecutant = new CT_CheckExecutant();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2121671537), (-2121671549)))
						{
							num = 146;
							continue;
						}
						goto IL_1ae0;
					case 176:
						cT_CheckPuppetShowState = new CT_CheckPuppetShowState();
						if (valueCase_ == (ValueOneofCase)(31))
						{
							num = 104;
							continue;
						}
						goto IL_127d;
					case 95:
						((Cfg.Script.CT_CheckChessTag)(cT_CheckChessTag)).MergeFrom((Cfg.Script.CT_CheckChessTag)(((Cfg.Script.CConditionTask)(this)).CTCheckChessTag));
						goto IL_0ba9;
					case 9:
						cT_CheckTeamPerception = new CT_CheckTeamPerception();
						if (valueCase_ == (ValueOneofCase)(49))
						{
							num = 79;
							continue;
						}
						goto IL_0b9d;
					case 204:
						cT_CheckCharacterChessNumeric = new CT_CheckCharacterChessNumeric();
						if (valueCase_ == (ValueOneofCase)37)
						{
							num = 93;
							continue;
						}
						goto IL_09f8;
					case 153:
						num = ((num2 != (uint)186) ? 134 : 167);
						continue;
					case 59:
						((Cfg.Script.CT_CheckCharacterArea)(cT_CheckCharacterArea)).MergeFrom((Cfg.Script.CT_CheckCharacterArea)(((Cfg.Script.CConditionTask)(this)).CTCheckCharacterArea));
						goto IL_084b;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckRoundFirstTurn));
						((Cfg.Script.CConditionTask)(this)).CTCheckRoundFirstTurn = (Cfg.Script.CT_CheckRoundFirstTurn)(cT_CheckRoundFirstTurn);
						break;
					case 130:
						num = ((num2 <= (uint)ExprUtility.Xor((-1048678979), (-1048679209))) ? 33 : 8);
						continue;
					case 120:
						num = ((num2 != (uint)34) ? 184 : 149);
						continue;
					case 123:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckTeamMemberCnt));
						((Cfg.Script.CConditionTask)(this)).CTCheckTeamMemberCnt = (Cfg.Script.CT_CheckTeamMemberCnt)(cT_CheckTeamMemberCnt);
						break;
					case 177:
						((Cfg.Script.CT_CheckChessLevel)(cT_CheckChessLevel)).MergeFrom((Cfg.Script.CT_CheckChessLevel)(((Cfg.Script.CConditionTask)(this)).CTCheckChessLevel));
						goto IL_170c;
					case 10:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckRecovery));
						((Cfg.Script.CConditionTask)(this)).CTCheckRecovery = (Cfg.Script.CT_CheckRecovery)(cT_CheckRecovery);
						break;
					case 180:
						((Cfg.Script.CT_CheckRoundSceneFeature)(cT_CheckRoundSceneFeature)).MergeFrom((Cfg.Script.CT_CheckRoundSceneFeature)(((Cfg.Script.CConditionTask)(this)).CTCheckRoundSceneFeature));
						goto IL_1b87;
					case 213:
						((Cfg.Script.CT_CheckBattleEnd)(cT_CheckBattleEnd)).MergeFrom((Cfg.Script.CT_CheckBattleEnd)(((Cfg.Script.CConditionTask)(this)).CTCheckBattleEnd));
						goto IL_2438;
					case 175:
						cT_CheckCharacterArea = new CT_CheckCharacterArea();
						if (valueCase_ == (ValueOneofCase)(46))
						{
							num = 59;
							continue;
						}
						goto IL_084b;
					case 19:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckCharacterChessCnt));
						((Cfg.Script.CConditionTask)(this)).CTCheckCharacterChessCnt = (Cfg.Script.CT_CheckCharacterChessCnt)(cT_CheckCharacterChessCnt);
						break;
					case 139:
						num = ((num2 == (uint)(226)) ? 117 : 173);
						continue;
					case 208:
						((Cfg.Script.CT_CheckAnyTeamApZero)(cT_CheckAnyTeamApZero)).MergeFrom((Cfg.Script.CT_CheckAnyTeamApZero)(((Cfg.Script.CConditionTask)(this)).CTCheckAnyTeamApZero));
						goto IL_24b4;
					case 90:
						num = ((num2 == (uint)(386)) ? 178 : 45);
						continue;
					case 77:
						((Cfg.Script.CT_CheckRange)(cT_CheckRange)).MergeFrom((Cfg.Script.CT_CheckRange)(((Cfg.Script.CConditionTask)(this)).CTCheckRange));
						goto IL_1092;
					case 191:
						num = ((num2 == (uint)(154)) ? 163 : 143);
						continue;
					case 136:
						cT_CheckCharacterChessCnt = new CT_CheckCharacterChessCnt();
						if (valueCase_ == (ValueOneofCase)(33))
						{
							num = 118;
							continue;
						}
						goto IL_1ab7;
					case 127:
						((Cfg.Script.CT_CheckChessCnt)(cT_CheckChessCnt)).MergeFrom((Cfg.Script.CT_CheckChessCnt)(((Cfg.Script.CConditionTask)(this)).CTCheckChessCnt));
						goto IL_2249;
					case 106:
						cT_LastBeHitSkillTag = new CT_LastBeHitSkillTag();
						if (valueCase_ == (ValueOneofCase)(20))
						{
							num = 183;
							continue;
						}
						goto IL_0c9f;
					case 27:
						cT_CompareNumeric = new CT_CompareNumeric();
						if (valueCase_ == (ValueOneofCase)2)
						{
							num = 70;
							continue;
						}
						goto IL_17cb;
					case 35:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckSpChapter));
						((Cfg.Script.CConditionTask)(this)).CTCheckSpChapter = (Cfg.Script.CT_CheckSpChapter)(cT_CheckSpChapter);
						break;
					case 131:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckEventState));
						((Cfg.Script.CConditionTask)(this)).CTCheckEventState = (Cfg.Script.CT_CheckEventState)(cT_CheckEventState);
						break;
					case 6:
						((Cfg.Script.CT_CheckBuffCellAllUnlock)(cT_CheckBuffCellAllUnlock)).MergeFrom((Cfg.Script.CT_CheckBuffCellAllUnlock)(((Cfg.Script.CConditionTask)(this)).CTCheckBuffCellAllUnlock));
						goto IL_1914;
					case 119:
						((Cfg.Script.CT_IsCharacterActive)(cT_IsCharacterActive)).MergeFrom((Cfg.Script.CT_IsCharacterActive)(((Cfg.Script.CConditionTask)(this)).CTIsCharacterActive));
						goto IL_0370;
					case 137:
						num = ((num2 != (uint)(58)) ? 16 : 133);
						continue;
					case 173:
						num = ((num2 == (uint)234) ? 102 : 62);
						continue;
					case 125:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckBoardLogic));
						((Cfg.Script.CConditionTask)(this)).CTCheckBoardLogic = (Cfg.Script.CT_CheckBoardLogic)(cT_CheckBoardLogic);
						break;
					case 87:
						num = ((num2 != (uint)106) ? 211 : 88);
						continue;
					case 146:
						((Cfg.Script.CT_CheckExecutant)(cT_CheckExecutant)).MergeFrom((Cfg.Script.CT_CheckExecutant)(((Cfg.Script.CConditionTask)(this)).CTCheckExecutant));
						goto IL_1ae0;
					case 96:
						num = ((num2 > (uint)ExprUtility.Add((1493720069), (-1493719923))) ? 51 : 138);
						continue;
					case 99:
						((Cfg.Script.CT_CheckBuffCharacterCnt)(cT_CheckBuffCharacterCnt)).MergeFrom((Cfg.Script.CT_CheckBuffCharacterCnt)(((Cfg.Script.CConditionTask)(this)).CTCheckBuffCharacterCnt));
						goto IL_1edc;
					case 68:
						cT_CheckBuffCharacterCnt = new CT_CheckBuffCharacterCnt();
						if (valueCase_ == (ValueOneofCase)(42))
						{
							num = 99;
							continue;
						}
						goto IL_1edc;
					case 105:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckTeamPerception));
						((Cfg.Script.CConditionTask)(this)).CTCheckTeamPerception = (Cfg.Script.CT_CheckTeamPerception)(cT_CheckTeamPerception);
						break;
					case 198:
						num = ((num2 != (uint)82) ? 202 : 109);
						continue;
					case 0:
						cT_CheckRoundFirstTurn = new CT_CheckRoundFirstTurn();
						if (valueCase_ == (ValueOneofCase)(22))
						{
							num = 157;
							continue;
						}
						goto IL_2488;
					case 205:
						cT_CompareTwoNumeric = new CT_CompareTwoNumeric();
						if (valueCase_ == (ValueOneofCase)6)
						{
							num = 158;
							continue;
						}
						goto IL_0438;
					case 121:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CompareNumeric));
						((Cfg.Script.CConditionTask)(this)).CTCompareNumeric = (Cfg.Script.CT_CompareNumeric)(cT_CompareNumeric);
						break;
					case 135:
						cT_CheckRound = new CT_CheckRound();
						if (valueCase_ == (ValueOneofCase)9)
						{
							num = 165;
							continue;
						}
						goto IL_0a23;
					case 143:
						num = ((num2 != (uint)162) ? 197 : 106);
						continue;
					case 163:
						cT_CheckTurnCnt = new CT_CheckTurnCnt();
						if (valueCase_ == (ValueOneofCase)(19))
						{
							num = 101;
							continue;
						}
						goto IL_1a93;
					case 186:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckChessTag));
						((Cfg.Script.CConditionTask)(this)).CTCheckChessTag = (Cfg.Script.CT_CheckChessTag)(cT_CheckChessTag);
						break;
					case 122:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_OnAir));
						((Cfg.Script.CConditionTask)(this)).CTOnAir = (Cfg.Script.CT_OnAir)(cT_OnAir);
						break;
					case 21:
						num = ((num2 == (uint)18) ? 27 : 67);
						continue;
					case 26:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 194:
						((Cfg.Script.CT_CheckFeatureActivated)(cT_CheckFeatureActivated)).MergeFrom((Cfg.Script.CT_CheckFeatureActivated)(((Cfg.Script.CConditionTask)(this)).CTCheckFeatureActivated));
						goto IL_2023;
					case 113:
						((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(cT_CompareTeamMemberNumericByIdx)).MergeFrom((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(((Cfg.Script.CConditionTask)(this)).CTCompareTeamMemberNumericByIdx));
						goto IL_158e;
					case 102:
						cT_CheckEventState = new CT_CheckEventState();
						if (valueCase_ == (ValueOneofCase)(29))
						{
							num = 154;
							continue;
						}
						goto IL_04c8;
					case 167:
						cT_CheckRoundStart = new CT_CheckRoundStart();
						if (valueCase_ == (ValueOneofCase)23)
						{
							num = 114;
							continue;
						}
						goto IL_173a;
					case 31:
						((Cfg.Script.CT_CheckBuffChessValueCheck)(cT_CheckBuffChessValueCheck)).MergeFrom((Cfg.Script.CT_CheckBuffChessValueCheck)(((Cfg.Script.CConditionTask)(this)).CTCheckBuffChessValueCheck));
						goto IL_0d3a;
					case 98:
						cT_CheckBuffCellAllUnlock = new CT_CheckBuffCellAllUnlock();
						if (valueCase_ == (ValueOneofCase)47)
						{
							num = 6;
							continue;
						}
						goto IL_1914;
					case 85:
						num = ((num2 != (uint)370) ? 212 : 175);
						continue;
					case 34:
						num = ((num2 == (uint)354) ? 110 : 155);
						continue;
					case 37:
						((Cfg.Script.CT_CheckRecovery)(cT_CheckRecovery)).MergeFrom((Cfg.Script.CT_CheckRecovery)(((Cfg.Script.CConditionTask)(this)).CTCheckRecovery));
						goto IL_149e;
					case 58:
						num = ((num2 != (uint)282) ? 189 : 141);
						continue;
					case 182:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckExecutant));
						((Cfg.Script.CConditionTask)(this)).CTCheckExecutant = (Cfg.Script.CT_CheckExecutant)(cT_CheckExecutant);
						break;
					case 43:
						num = ((num2 <= (uint)(26)) ? 196 : 120);
						continue;
					case 166:
						if (num2 == (uint)314)
						{
							num = 13;
							continue;
						}
						goto IL_0515;
					case 108:
						cT_CheckChessCnt = new CT_CheckChessCnt();
						if (valueCase_ == (ValueOneofCase)32)
						{
							num = 127;
							continue;
						}
						goto IL_2249;
					case 149:
						cT_CompareTeamMemberNumericByVType = new CT_CompareTeamMemberNumericByVType();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
						{
							num = 190;
							continue;
						}
						goto IL_2006;
					case 50:
						((Cfg.Script.CT_CheckVkeyInput)(cT_CheckVkeyInput)).MergeFrom((Cfg.Script.CT_CheckVkeyInput)(((Cfg.Script.CConditionTask)(this)).CTCheckVkeyInput));
						goto IL_1ce2;
					case 70:
						((Cfg.Script.CT_CompareNumeric)(cT_CompareNumeric)).MergeFrom((Cfg.Script.CT_CompareNumeric)(((Cfg.Script.CConditionTask)(this)).CTCompareNumeric));
						goto IL_17cb;
					case 185:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckRound));
						((Cfg.Script.CConditionTask)(this)).CTCheckRound = (Cfg.Script.CT_CheckRound)(cT_CheckRound);
						break;
					case 145:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckPerform));
						((Cfg.Script.CConditionTask)(this)).CTCheckPerform = (Cfg.Script.CT_CheckPerform)(cT_CheckPerform);
						break;
					case 11:
						cT_CheckRecovery = new CT_CheckRecovery();
						if (valueCase_ == (ValueOneofCase)16)
						{
							num = 37;
							continue;
						}
						goto IL_149e;
					case 129:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckCharacterRangeChessCnt));
						((Cfg.Script.CConditionTask)(this)).CTCheckCharacterRangeChessCnt = (Cfg.Script.CT_CheckCharacterRangeChessCnt)(cT_CheckCharacterRangeChessCnt);
						break;
					case 199:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckRoundSceneFeature));
						((Cfg.Script.CConditionTask)(this)).CTCheckRoundSceneFeature = (Cfg.Script.CT_CheckRoundSceneFeature)(cT_CheckRoundSceneFeature);
						break;
					case 67:
						if (num2 == (uint)(26))
						{
							num = 82;
							continue;
						}
						goto IL_0515;
					case 91:
						num = ((num2 == (uint)ExprUtility.Multiply((-1880000955), (1940949930))) ? 147 : 12);
						continue;
					case 22:
						((Cfg.Script.CT_CompareExpression)(cT_CompareExpression)).MergeFrom((Cfg.Script.CT_CompareExpression)(((Cfg.Script.CConditionTask)(this)).CTCompareExpression));
						goto IL_1f07;
					case 140:
						cT_CheckCharacterRangeChessCnt = new CT_CheckCharacterRangeChessCnt();
						if (valueCase_ == (ValueOneofCase)(43))
						{
							num = 187;
							continue;
						}
						goto IL_2106;
					case 144:
						if (num2 != (uint)98)
						{
							goto IL_0515;
						}
						num = 73;
						continue;
					case 169:
						((Cfg.Script.CT_CheckSpChapter)(cT_CheckSpChapter)).MergeFrom((Cfg.Script.CT_CheckSpChapter)(((Cfg.Script.CConditionTask)(this)).CTCheckSpChapter));
						goto IL_242c;
					case 174:
						num = ((num2 != (uint)(0x17CF41DD ^ 399458647)) ? 210 : 14);
						continue;
					case 40:
						num = ((num2 == (uint)(258)) ? 108 : 78);
						continue;
					case 80:
						cT_CheckSpChapterTurnNum = new CT_CheckSpChapterTurnNum();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((1470916642), (1470916667)))
						{
							num = 100;
							continue;
						}
						goto IL_1672;
					case 46:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckAnyTeamApZero));
						((Cfg.Script.CConditionTask)(this)).CTCheckAnyTeamApZero = (Cfg.Script.CT_CheckAnyTeamApZero)(cT_CheckAnyTeamApZero);
						break;
					case 172:
						num = ((num2 <= (uint)(338)) ? 63 : 130);
						continue;
					case 133:
						cT_CompareTeamMemberNum = new CT_CompareTeamMemberNum();
						if (valueCase_ == (ValueOneofCase)7)
						{
							num = 54;
							continue;
						}
						goto IL_2057;
					case 29:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_LastBeHitSkillTag));
						((Cfg.Script.CConditionTask)(this)).CTLastBeHitSkillTag = (Cfg.Script.CT_LastBeHitSkillTag)(cT_LastBeHitSkillTag);
						break;
					case 1:
						num = ((num2 <= (uint)(0x21E7AF9D ^ 568831959)) ? 137 : 198);
						continue;
					case 7:
						cT_CheckChessBuffCell = new CT_CheckChessBuffCell();
						if (valueCase_ == (ValueOneofCase)(41))
						{
							num = 65;
							continue;
						}
						goto IL_14fe;
					case 75:
						if (num2 != (uint)ExprUtility.Xor((568831901), (568831959)))
						{
							goto IL_0515;
						}
						num = 135;
						continue;
					case 52:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckChessLevel));
						((Cfg.Script.CConditionTask)(this)).CTCheckChessLevel = (Cfg.Script.CT_CheckChessLevel)(cT_CheckChessLevel);
						break;
					case 209:
						num = ((num2 > (uint)(290)) ? 172 : 181);
						continue;
					case 24:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckTurnCnt));
						((Cfg.Script.CConditionTask)(this)).CTCheckTurnCnt = (Cfg.Script.CT_CheckTurnCnt)(cT_CheckTurnCnt);
						break;
					case 142:
						cT_CheckVkeyInput = new CT_CheckVkeyInput();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((597055633), (597055631)))
						{
							num = 50;
							continue;
						}
						goto IL_1ce2;
					case 117:
						cT_CheckRoundSceneFeature = new CT_CheckRoundSceneFeature();
						if (valueCase_ == (ValueOneofCase)28)
						{
							num = 180;
							continue;
						}
						goto IL_1b87;
					case 196:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 115 : 21);
						continue;
					case 15:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckFirstAttack));
						((Cfg.Script.CConditionTask)(this)).CTCheckFirstAttack = (Cfg.Script.CT_CheckFirstAttack)(cT_CheckFirstAttack);
						break;
					case 114:
						((Cfg.Script.CT_CheckRoundStart)(cT_CheckRoundStart)).MergeFrom((Cfg.Script.CT_CheckRoundStart)(((Cfg.Script.CConditionTask)(this)).CTCheckRoundStart));
						goto IL_173a;
					case 104:
						((Cfg.Script.CT_CheckPuppetShowState)(cT_CheckPuppetShowState)).MergeFrom((Cfg.Script.CT_CheckPuppetShowState)(((Cfg.Script.CConditionTask)(this)).CTCheckPuppetShowState));
						goto IL_127d;
					case 150:
						((Cfg.Script.CT_CheckLinkCharacterAttr)(cT_CheckLinkCharacterAttr)).MergeFrom((Cfg.Script.CT_CheckLinkCharacterAttr)(((Cfg.Script.CConditionTask)(this)).CTCheckLinkCharacterAttr));
						goto IL_22c1;
					case 160:
						num = ((num2 == (uint)(178)) ? 0 : 153);
						continue;
					case 97:
						((Cfg.Script.CT_CheckCharacterMaxOrMin)(cT_CheckCharacterMaxOrMin)).MergeFrom((Cfg.Script.CT_CheckCharacterMaxOrMin)(((Cfg.Script.CConditionTask)(this)).CTCheckCharacterMaxOrMin));
						goto IL_0aba;
					case 181:
						num = ((num2 > (uint)ExprUtility.Xor((-420831899), (-420831849))) ? 38 : 188);
						continue;
					case 151:
						num = ((num2 == (uint)(274)) ? 28 : 58);
						continue;
					case 79:
						((Cfg.Script.CT_CheckTeamPerception)(cT_CheckTeamPerception)).MergeFrom((Cfg.Script.CT_CheckTeamPerception)(((Cfg.Script.CConditionTask)(this)).CTCheckTeamPerception));
						goto IL_0b9d;
					case 17:
						num = ((num2 == (uint)250) ? 176 : 40);
						continue;
					case 88:
						cT_CheckCurMemberConfigID = new CT_CheckCurMemberConfigID();
						if (valueCase_ == (ValueOneofCase)13)
						{
							num = 76;
							continue;
						}
						goto IL_0af2;
					case 190:
						((Cfg.Script.CT_CompareTeamMemberNumericByVType)(cT_CompareTeamMemberNumericByVType)).MergeFrom((Cfg.Script.CT_CompareTeamMemberNumericByVType)(((Cfg.Script.CConditionTask)(this)).CTCompareTeamMemberNumericByVType));
						goto IL_2006;
					case 164:
						num = ((num2 == (uint)(130)) ? 11 : 174);
						continue;
					case 62:
						if (num2 == (uint)(242))
						{
							num = 142;
							continue;
						}
						goto IL_0515;
					case 4:
						num = ((num2 <= (uint)98) ? 103 : 96);
						continue;
					case 211:
						num = ((num2 != (uint)(114)) ? 72 : 30);
						continue;
					case 25:
						cT_CheckSpChapter = new CT_CheckSpChapter();
						if (valueCase_ == (ValueOneofCase)8)
						{
							num = 169;
							continue;
						}
						goto IL_242c;
					case 202:
						num = ((num2 != (uint)90) ? 144 : 86);
						continue;
					default:
						num = ((num2 <= (uint)(194)) ? 4 : 209);
						continue;
					case 158:
						((Cfg.Script.CT_CompareTwoNumeric)(cT_CompareTwoNumeric)).MergeFrom((Cfg.Script.CT_CompareTwoNumeric)(((Cfg.Script.CConditionTask)(this)).CTCompareTwoNumeric));
						goto IL_0438;
					case 147:
						cT_CheckTeamMemberCnt = new CT_CheckTeamMemberCnt();
						if (valueCase_ == (ValueOneofCase)(26))
						{
							num = 148;
							continue;
						}
						goto IL_2460;
					case 23:
						num = ((num2 == (uint)202) ? 80 : 91);
						continue;
					case 124:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckEnemyCurMemberConfigID));
						((Cfg.Script.CConditionTask)(this)).CTCheckEnemyCurMemberConfigID = (Cfg.Script.CT_CheckEnemyCurMemberConfigID)(cT_CheckEnemyCurMemberConfigID);
						break;
					case 83:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CompareTeamMemberNumericByVType));
						((Cfg.Script.CConditionTask)(this)).CTCompareTeamMemberNumericByVType = (Cfg.Script.CT_CompareTeamMemberNumericByVType)(cT_CompareTeamMemberNumericByVType);
						break;
					case 189:
						if (num2 == (uint)(290))
						{
							num = 44;
							continue;
						}
						goto IL_0515;
					case 63:
						num = ((num2 > (uint)314) ? 47 : 71);
						continue;
					case 161:
						cT_CheckFirstAttack = new CT_CheckFirstAttack();
						if (valueCase_ == (ValueOneofCase)(21))
						{
							num = 111;
							continue;
						}
						goto IL_23ab;
					case 61:
						num = ((num2 == (uint)330) ? 7 : 162);
						continue;
					case 72:
						if (num2 == (uint)(122))
						{
							num = 49;
							continue;
						}
						goto IL_0515;
					case 39:
						((Cfg.Script.CT_CheckBoardLogic)(cT_CheckBoardLogic)).MergeFrom((Cfg.Script.CT_CheckBoardLogic)(((Cfg.Script.CConditionTask)(this)).CTCheckBoardLogic));
						goto IL_1b93;
					case 103:
						num = ((num2 <= (uint)ExprUtility.Multiply((204414885), (71198922))) ? 43 : 1);
						continue;
					case 141:
						cT_CheckFeatureActivated = new CT_CheckFeatureActivated();
						if (valueCase_ == (ValueOneofCase)(35))
						{
							num = 194;
							continue;
						}
						goto IL_2023;
					case 78:
						if (num2 == (uint)266)
						{
							num = 136;
							continue;
						}
						goto IL_0515;
					case 165:
						((Cfg.Script.CT_CheckRound)(cT_CheckRound)).MergeFrom((Cfg.Script.CT_CheckRound)(((Cfg.Script.CConditionTask)(this)).CTCheckRound));
						goto IL_0a23;
					case 157:
						((Cfg.Script.CT_CheckRoundFirstTurn)(cT_CheckRoundFirstTurn)).MergeFrom((Cfg.Script.CT_CheckRoundFirstTurn)(((Cfg.Script.CConditionTask)(this)).CTCheckRoundFirstTurn));
						goto IL_2488;
					case 84:
						cT_CheckBuffChessValueCheck = new CT_CheckBuffChessValueCheck();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((878968331), (-878968291)))
						{
							num = 31;
							continue;
						}
						goto IL_0d3a;
					case 89:
						((Cfg.Script.CT_CheckState)(cT_CheckState)).MergeFrom((Cfg.Script.CT_CheckState)(((Cfg.Script.CConditionTask)(this)).CTCheckState));
						goto IL_18f0;
					case 45:
						if (num2 == (uint)ExprUtility.Multiply((-663512867), (-1580783086)))
						{
							num = 9;
							continue;
						}
						goto IL_0515;
					case 168:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckBoardTotalStar));
						((Cfg.Script.CConditionTask)(this)).CTCheckBoardTotalStar = (Cfg.Script.CT_CheckBoardTotalStar)(cT_CheckBoardTotalStar);
						break;
					case 69:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckCharacterMaxOrMin));
						((Cfg.Script.CConditionTask)(this)).CTCheckCharacterMaxOrMin = (Cfg.Script.CT_CheckCharacterMaxOrMin)(cT_CheckCharacterMaxOrMin);
						break;
					case 183:
						((Cfg.Script.CT_LastBeHitSkillTag)(cT_LastBeHitSkillTag)).MergeFrom((Cfg.Script.CT_LastBeHitSkillTag)(((Cfg.Script.CConditionTask)(this)).CTLastBeHitSkillTag));
						goto IL_0c9f;
					case 33:
						num = ((num2 != (uint)ExprUtility.Multiply((1962948621), (-342473150))) ? 34 : 140);
						continue;
					case 18:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckLinkCharacterAttr));
						((Cfg.Script.CConditionTask)(this)).CTCheckLinkCharacterAttr = (Cfg.Script.CT_CheckLinkCharacterAttr)(cT_CheckLinkCharacterAttr);
						break;
					case 187:
						((Cfg.Script.CT_CheckCharacterRangeChessCnt)(cT_CheckCharacterRangeChessCnt)).MergeFrom((Cfg.Script.CT_CheckCharacterRangeChessCnt)(((Cfg.Script.CConditionTask)(this)).CTCheckCharacterRangeChessCnt));
						goto IL_2106;
					case 116:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CompareTeamMemberNumericByIdx));
						((Cfg.Script.CConditionTask)(this)).CTCompareTeamMemberNumericByIdx = (Cfg.Script.CT_CompareTeamMemberNumericByIdx)(cT_CompareTeamMemberNumericByIdx);
						break;
					case 92:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckChessCnt));
						((Cfg.Script.CConditionTask)(this)).CTCheckChessCnt = (Cfg.Script.CT_CheckChessCnt)(cT_CheckChessCnt);
						break;
					case 210:
						if (num2 == (uint)ExprUtility.Add((1493720069), (-1493719923)))
						{
							num = 200;
							continue;
						}
						goto IL_0515;
					case 192:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CompareTwoNumeric));
						((Cfg.Script.CConditionTask)(this)).CTCompareTwoNumeric = (Cfg.Script.CT_CompareTwoNumeric)(cT_CompareTwoNumeric);
						break;
					case 148:
						((Cfg.Script.CT_CheckTeamMemberCnt)(cT_CheckTeamMemberCnt)).MergeFrom((Cfg.Script.CT_CheckTeamMemberCnt)(((Cfg.Script.CConditionTask)(this)).CTCheckTeamMemberCnt));
						goto IL_2460;
					case 212:
						if (num2 != (uint)(378))
						{
							goto IL_0515;
						}
						num = 98;
						continue;
					case 20:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckCharacterArea));
						((Cfg.Script.CConditionTask)(this)).CTCheckCharacterArea = (Cfg.Script.CT_CheckCharacterArea)(cT_CheckCharacterArea);
						break;
					case 38:
						num = ((num2 > (uint)266) ? 151 : 17);
						continue;
					case 55:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_LastTurnPerform));
						((Cfg.Script.CConditionTask)(this)).CTLastTurnPerform = (Cfg.Script.CT_LastTurnPerform)(cT_LastTurnPerform);
						break;
					case 200:
						cT_LastTurnPerform = new CT_LastTurnPerform();
						if (valueCase_ == (ValueOneofCase)18)
						{
							num = 74;
							continue;
						}
						goto IL_1230;
					case 74:
						((Cfg.Script.CT_LastTurnPerform)(cT_LastTurnPerform)).MergeFrom((Cfg.Script.CT_LastTurnPerform)(((Cfg.Script.CConditionTask)(this)).CTLastTurnPerform));
						goto IL_1230;
					case 206:
						num = ((num2 != (uint)ExprUtility.Add((-724322651), (724322957))) ? 166 : 5);
						continue;
					case 118:
						((Cfg.Script.CT_CheckCharacterChessCnt)(cT_CheckCharacterChessCnt)).MergeFrom((Cfg.Script.CT_CheckCharacterChessCnt)(((Cfg.Script.CConditionTask)(this)).CTCheckCharacterChessCnt));
						goto IL_1ab7;
					case 197:
						if (num2 == (uint)170)
						{
							num = 161;
							continue;
						}
						goto IL_0515;
					case 110:
						cT_CheckCharacterAttr = new CT_CheckCharacterAttr();
						if (valueCase_ == (ValueOneofCase)(44))
						{
							num = 64;
							continue;
						}
						goto IL_0559;
					case 82:
						cT_CompareTeamMemberNumericByIdx = new CT_CompareTeamMemberNumericByIdx();
						if (valueCase_ == (ValueOneofCase)3)
						{
							num = 113;
							continue;
						}
						goto IL_158e;
					case 5:
						cT_CheckChessTag = new CT_CheckChessTag();
						if (valueCase_ == (ValueOneofCase)38)
						{
							num = 95;
							continue;
						}
						goto IL_0ba9;
					case 132:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckBuffCharacterCnt));
						((Cfg.Script.CConditionTask)(this)).CTCheckBuffCharacterCnt = (Cfg.Script.CT_CheckBuffCharacterCnt)(cT_CheckBuffCharacterCnt);
						break;
					case 56:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_IsCharacterActive));
						((Cfg.Script.CConditionTask)(this)).CTIsCharacterActive = (Cfg.Script.CT_IsCharacterActive)(cT_IsCharacterActive);
						break;
					case 111:
						((Cfg.Script.CT_CheckFirstAttack)(cT_CheckFirstAttack)).MergeFrom((Cfg.Script.CT_CheckFirstAttack)(((Cfg.Script.CConditionTask)(this)).CTCheckFirstAttack));
						goto IL_23ab;
					case 94:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckBuffChessValueCheck));
						((Cfg.Script.CConditionTask)(this)).CTCheckBuffChessValueCheck = (Cfg.Script.CT_CheckBuffChessValueCheck)(cT_CheckBuffChessValueCheck);
						break;
					case 138:
						num = ((num2 > (uint)(122)) ? 164 : 87);
						continue;
					case 93:
						((Cfg.Script.CT_CheckCharacterChessNumeric)(cT_CheckCharacterChessNumeric)).MergeFrom((Cfg.Script.CT_CheckCharacterChessNumeric)(((Cfg.Script.CConditionTask)(this)).CTCheckCharacterChessNumeric));
						goto IL_09f8;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckBattleEnd));
						((Cfg.Script.CConditionTask)(this)).CTCheckBattleEnd = (Cfg.Script.CT_CheckBattleEnd)(cT_CheckBattleEnd);
						break;
					case 109:
						cT_OnAir = new CT_OnAir();
						if (valueCase_ == (ValueOneofCase)(10))
						{
							num = 128;
							continue;
						}
						goto IL_16aa;
					case 201:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckPuppetShowState));
						((Cfg.Script.CConditionTask)(this)).CTCheckPuppetShowState = (Cfg.Script.CT_CheckPuppetShowState)(cT_CheckPuppetShowState);
						break;
					case 152:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckCharacterAttr));
						((Cfg.Script.CConditionTask)(this)).CTCheckCharacterAttr = (Cfg.Script.CT_CheckCharacterAttr)(cT_CheckCharacterAttr);
						break;
					case 53:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 170;
						continue;
					case 101:
						((Cfg.Script.CT_CheckTurnCnt)(cT_CheckTurnCnt)).MergeFrom((Cfg.Script.CT_CheckTurnCnt)(((Cfg.Script.CConditionTask)(this)).CTCheckTurnCnt));
						goto IL_1a93;
					case 30:
						cT_CheckEnemyCurMemberConfigID = new CT_CheckEnemyCurMemberConfigID();
						if (valueCase_ == (ValueOneofCase)(14))
						{
							num = 57;
							continue;
						}
						goto IL_1b44;
					case 49:
						cT_CheckState = new CT_CheckState();
						if (valueCase_ == (ValueOneofCase)(0x7FE0CA88 ^ 2145438343))
						{
							num = 89;
							continue;
						}
						goto IL_18f0;
					case 14:
						cT_CheckRange = new CT_CheckRange();
						if (valueCase_ == (ValueOneofCase)17)
						{
							num = 77;
							continue;
						}
						goto IL_1092;
					case 112:
						((Cfg.Script.CT_CheckBoardTotalStar)(cT_CheckBoardTotalStar)).MergeFrom((Cfg.Script.CT_CheckBoardTotalStar)(((Cfg.Script.CConditionTask)(this)).CTCheckBoardTotalStar));
						goto IL_0b91;
					case 195:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckCurMemberConfigID));
						((Cfg.Script.CConditionTask)(this)).CTCheckCurMemberConfigID = (Cfg.Script.CT_CheckCurMemberConfigID)(cT_CheckCurMemberConfigID);
						break;
					case 193:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckFeatureActivated));
						((Cfg.Script.CConditionTask)(this)).CTCheckFeatureActivated = (Cfg.Script.CT_CheckFeatureActivated)(cT_CheckFeatureActivated);
						break;
					case 207:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CompareTeamMemberNum));
						((Cfg.Script.CConditionTask)(this)).CTCompareTeamMemberNum = (Cfg.Script.CT_CompareTeamMemberNum)(cT_CompareTeamMemberNum);
						break;
					case 188:
						num = ((num2 > (uint)(218)) ? 139 : 23);
						continue;
					case 171:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckChessBuffCell));
						((Cfg.Script.CConditionTask)(this)).CTCheckChessBuffCell = (Cfg.Script.CT_CheckChessBuffCell)(cT_CheckChessBuffCell);
						break;
					case 12:
						if (num2 == (uint)(218))
						{
							num = 66;
							continue;
						}
						goto IL_0515;
					case 13:
						cT_CheckBattleEnd = new CT_CheckBattleEnd();
						if (valueCase_ == (ValueOneofCase)(39))
						{
							num = 213;
							continue;
						}
						goto IL_2438;
					case 16:
						num = ((num2 != (uint)66) ? 75 : 25);
						continue;
					case 155:
						if (num2 == (uint)(362))
						{
							num = 48;
							continue;
						}
						goto IL_0515;
					case 128:
						((Cfg.Script.CT_OnAir)(cT_OnAir)).MergeFrom((Cfg.Script.CT_OnAir)(((Cfg.Script.CConditionTask)(this)).CTOnAir));
						goto IL_16aa;
					case 156:
						((Cfg.Script.CT_CheckPerform)(cT_CheckPerform)).MergeFrom((Cfg.Script.CT_CheckPerform)(((Cfg.Script.CConditionTask)(this)).CTCheckPerform));
						goto IL_103f;
					case 65:
						((Cfg.Script.CT_CheckChessBuffCell)(cT_CheckChessBuffCell)).MergeFrom((Cfg.Script.CT_CheckChessBuffCell)(((Cfg.Script.CConditionTask)(this)).CTCheckChessBuffCell));
						goto IL_14fe;
					case 54:
						((Cfg.Script.CT_CompareTeamMemberNum)(cT_CompareTeamMemberNum)).MergeFrom((Cfg.Script.CT_CompareTeamMemberNum)(((Cfg.Script.CConditionTask)(this)).CTCompareTeamMemberNum));
						goto IL_2057;
					case 162:
						if (num2 != (uint)(338))
						{
							goto IL_0515;
						}
						num = 68;
						continue;
					case 100:
						((Cfg.Script.CT_CheckSpChapterTurnNum)(cT_CheckSpChapterTurnNum)).MergeFrom((Cfg.Script.CT_CheckSpChapterTurnNum)(((Cfg.Script.CConditionTask)(this)).CTCheckSpChapterTurnNum));
						goto IL_1672;
					case 44:
						cT_CheckChessLevel = new CT_CheckChessLevel();
						if (valueCase_ == (ValueOneofCase)36)
						{
							num = 177;
							continue;
						}
						goto IL_170c;
					case 178:
						cT_CheckBoardLogic = new CT_CheckBoardLogic();
						if (valueCase_ == (ValueOneofCase)(2107430259 ^ 0x7D9CD543))
						{
							num = 39;
							continue;
						}
						goto IL_1b93;
					case 159:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CompareExpression));
						((Cfg.Script.CConditionTask)(this)).CTCompareExpression = (Cfg.Script.CT_CompareExpression)(cT_CompareExpression);
						break;
					case 203:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckState));
						((Cfg.Script.CConditionTask)(this)).CTCheckState = (Cfg.Script.CT_CheckState)(cT_CheckState);
						break;
					case 81:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckBuffCellAllUnlock));
						((Cfg.Script.CConditionTask)(this)).CTCheckBuffCellAllUnlock = (Cfg.Script.CT_CheckBuffCellAllUnlock)(cT_CheckBuffCellAllUnlock);
						break;
					case 60:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cT_CheckVkeyInput));
						((Cfg.Script.CConditionTask)(this)).CTCheckVkeyInput = (Cfg.Script.CT_CheckVkeyInput)(cT_CheckVkeyInput);
						break;
					case 86:
						cT_IsCharacterActive = new CT_IsCharacterActive();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1698596379), (-1555418321)))
						{
							num = 119;
							continue;
						}
						goto IL_0370;
					case 8:
						num = ((num2 <= (uint)ExprUtility.Xor((1291167533), (1291167319))) ? 85 : 90);
						continue;
					case 42:
						cT_CompareExpression = new CT_CompareExpression();
						if (valueCase_ == (ValueOneofCase)5)
						{
							num = 22;
							continue;
						}
						goto IL_1f07;
					case 28:
						cT_CheckBoardTotalStar = new CT_CheckBoardTotalStar();
						if (valueCase_ == (ValueOneofCase)34)
						{
							num = 112;
							continue;
						}
						goto IL_0b91;
					case 41:
						if (num2 != (uint)(50))
						{
							goto IL_0515;
						}
						num = 205;
						continue;
					case 57:
						{
							((Cfg.Script.CT_CheckEnemyCurMemberConfigID)(cT_CheckEnemyCurMemberConfigID)).MergeFrom((Cfg.Script.CT_CheckEnemyCurMemberConfigID)(((Cfg.Script.CConditionTask)(this)).CTCheckEnemyCurMemberConfigID));
							goto IL_1b44;
						}
						IL_084b:
						num = 20;
						continue;
						IL_0d3a:
						num = 94;
						continue;
						IL_173a:
						num = 107;
						continue;
						IL_0559:
						num = 152;
						continue;
						IL_158e:
						num = 116;
						continue;
						IL_2023:
						num = 193;
						continue;
						IL_0b91:
						num = 168;
						continue;
						IL_1b44:
						num = 124;
						continue;
						IL_16aa:
						num = 122;
						continue;
						IL_1a93:
						num = 24;
						continue;
						IL_09f8:
						num = 179;
						continue;
						IL_22c1:
						num = 18;
						continue;
						IL_1230:
						num = 55;
						continue;
						IL_0a23:
						num = 185;
						continue;
						IL_0b9d:
						num = 105;
						continue;
						IL_0438:
						num = 192;
						continue;
						IL_18f0:
						num = 203;
						continue;
						IL_2488:
						num = 2;
						continue;
						IL_0ba9:
						num = 186;
						continue;
						IL_1b93:
						num = 125;
						continue;
						IL_1edc:
						num = 132;
						continue;
						IL_23ab:
						num = 15;
						continue;
						IL_127d:
						num = 201;
						continue;
						IL_04c8:
						num = 131;
						continue;
						IL_2460:
						num = 123;
						continue;
						IL_1ae0:
						num = 182;
						continue;
						IL_0515:
						num = 26;
						continue;
						IL_0370:
						num = 56;
						continue;
						IL_1914:
						num = 81;
						continue;
						IL_17cb:
						num = 121;
						continue;
						IL_0c9f:
						num = 29;
						continue;
						IL_2249:
						num = 92;
						continue;
						IL_0af2:
						num = 195;
						continue;
						IL_1ab7:
						num = 19;
						continue;
						IL_14fe:
						num = 171;
						continue;
						IL_1092:
						num = 36;
						continue;
						IL_2057:
						num = 207;
						continue;
						IL_103f:
						num = 145;
						continue;
						IL_1672:
						num = 32;
						continue;
						IL_242c:
						num = 35;
						continue;
						IL_24b4:
						num = 46;
						continue;
						IL_2106:
						num = 129;
						continue;
						IL_1f07:
						num = 159;
						continue;
						IL_2438:
						num = 3;
						continue;
						IL_1b87:
						num = 199;
						continue;
						IL_1ce2:
						num = 60;
						continue;
						IL_2006:
						num = 83;
						continue;
						IL_170c:
						num = 52;
						continue;
						IL_149e:
						num = 10;
						continue;
						IL_0aba:
						num = 69;
						continue;
					}
					break;
				}
			}
		}
	}
}
