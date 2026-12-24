namespace Cfg.Script
{
	public sealed class CActionTask : IMessage<CActionTask>, IMessage, IEquatable<CActionTask>, IDeepCloneable<CActionTask>, IBufferMessage
	{
		public enum ValueOneofCase
		{
			None = 0,
			ATAddTeamHpByBoardStar = 15,
			ATFeatureAddStar = 11,
			ATChangeChessNumMultiple = 1,
			ATBattlePointVfx = 6,
			ATAddStarBySpecialSlot = 13,
			ATForceAddAp = 8,
			ATForceUseAp = 7,
			ATAddBuff = 3,
			ATAddBoardStarByCharacterCount = 14,
			ATChangeOldMemberSlot = 9,
			ATFirePointEvent = 4,
			ATRemoveBuff = 5,
			ATFeatureAddStarInterval = 12,
			ATAttackDamage = 10,
			ATNumericFormulaCalc = 2
		}

		private static readonly MessageParser<CActionTask> _parser = new MessageParser<CActionTask>(() => new CActionTask());

		private UnknownFieldSet _unknownFields;

		public const int ATAddTeamHpByBoardStarFieldNumber = 15;

		public const int ATFeatureAddStarFieldNumber = 11;

		public const int ATChangeChessNumMultipleFieldNumber = 1;

		public const int ATBattlePointVfxFieldNumber = 6;

		public const int ATAddStarBySpecialSlotFieldNumber = 13;

		public const int ATForceAddApFieldNumber = 8;

		public const int ATForceUseApFieldNumber = 7;

		public const int ATAddBuffFieldNumber = 3;

		public const int ATAddBoardStarByCharacterCountFieldNumber = 14;

		public const int ATChangeOldMemberSlotFieldNumber = 9;

		public const int ATFirePointEventFieldNumber = 4;

		public const int ATRemoveBuffFieldNumber = 5;

		public const int ATFeatureAddStarIntervalFieldNumber = 12;

		public const int ATAttackDamageFieldNumber = 10;

		public const int ATNumericFormulaCalcFieldNumber = 2;

		private object value_;

		private ValueOneofCase valueCase_;

		[DebuggerNonUserCode]
		public static MessageParser<CActionTask> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CActionTask.Descriptor;

		[DebuggerNonUserCode]
		public AT_AddTeamHpByBoardStar ATAddTeamHpByBoardStar
		{
			get
			{
				int num = 0;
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
					case 1:
						return (AT_AddTeamHpByBoardStar)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 3;
				CActionTask cActionTask3 = default;
				CActionTask cActionTask = default;
				int num2 = default;
				while (true)
				{
					CActionTask cActionTask2;
					int num3;
					switch (num)
					{
					case 2:
						cActionTask2 = cActionTask3;
						num3 = 0;
						goto IL_006a;
					case 1:
						cActionTask2 = cActionTask3;
						num3 = ExprUtility.Xor((2145438344), (2145438343));
						goto IL_006a;
					case 0:
						{
							cActionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cActionTask = cActionTask2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cActionTask3 = this;
						num = 1;
					}
					else
					{
						cActionTask3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public AT_FeatureAddStar ATFeatureAddStar
		{
			get
			{
				int num = 0;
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
					case 1:
						return (AT_FeatureAddStar)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 1;
				CActionTask cActionTask3 = default;
				CActionTask cActionTask = default;
				int num2 = default;
				while (true)
				{
					CActionTask cActionTask2;
					int num3;
					switch (num)
					{
					case 3:
						cActionTask2 = cActionTask3;
						num3 = ExprUtility.Multiply((-1698596379), (-1555418321));
						goto IL_006a;
					case 0:
						cActionTask2 = cActionTask3;
						num3 = 0;
						goto IL_006a;
					case 2:
						{
							cActionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cActionTask = cActionTask2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cActionTask3 = this;
						num = 3;
					}
					else
					{
						cActionTask3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public AT_ChangeChessNumMultiple ATChangeChessNumMultiple
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							return null;
						}
						break;
					case 1:
						return (AT_ChangeChessNumMultiple)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 0;
				CActionTask cActionTask3 = default;
				CActionTask cActionTask = default;
				int num2 = default;
				while (true)
				{
					CActionTask cActionTask2;
					int num3;
					switch (num)
					{
					case 3:
						cActionTask2 = cActionTask3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0073;
					case 2:
						cActionTask2 = cActionTask3;
						num3 = ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0073;
					case 1:
						{
							cActionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0073:
						num2 = num3;
						cActionTask = cActionTask2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cActionTask3 = this;
						num = 2;
					}
					else
					{
						cActionTask3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public AT_BattlePointVfx ATBattlePointVfx
		{
			get
			{
				int num = 0;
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
					case 1:
						return (AT_BattlePointVfx)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 3;
				CActionTask cActionTask3 = default;
				CActionTask cActionTask = default;
				int num2 = default;
				while (true)
				{
					CActionTask cActionTask2;
					int num3;
					switch (num)
					{
					case 2:
						cActionTask2 = cActionTask3;
						num3 = 0;
						goto IL_005b;
					case 1:
						cActionTask2 = cActionTask3;
						num3 = 6;
						goto IL_005b;
					case 0:
						{
							cActionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cActionTask = cActionTask2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cActionTask3 = this;
						num = 1;
					}
					else
					{
						cActionTask3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public AT_AddStarBySpecialSlot ATAddStarBySpecialSlot
		{
			get
			{
				int num = 0;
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
					case 1:
						return (AT_AddStarBySpecialSlot)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 0;
				CActionTask cActionTask3 = default;
				CActionTask cActionTask = default;
				int num2 = default;
				while (true)
				{
					CActionTask cActionTask2;
					int num3;
					switch (num)
					{
					case 1:
						cActionTask2 = cActionTask3;
						num3 = 13;
						goto IL_005b;
					case 3:
						cActionTask2 = cActionTask3;
						num3 = 0;
						goto IL_005b;
					case 2:
						{
							cActionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cActionTask = cActionTask2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cActionTask3 = this;
						num = 1;
					}
					else
					{
						cActionTask3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public AT_ForceAddAp ATForceAddAp
		{
			get
			{
				int num = 0;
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
					case 1:
						return (AT_ForceAddAp)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 2;
				CActionTask cActionTask3 = default;
				CActionTask cActionTask = default;
				int num2 = default;
				while (true)
				{
					CActionTask cActionTask2;
					int num3;
					switch (num)
					{
					case 1:
						cActionTask2 = cActionTask3;
						num3 = 8;
						goto IL_005b;
					case 3:
						cActionTask2 = cActionTask3;
						num3 = 0;
						goto IL_005b;
					case 0:
						{
							cActionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cActionTask = cActionTask2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cActionTask3 = this;
						num = 1;
					}
					else
					{
						cActionTask3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public AT_ForceUseAp ATForceUseAp
		{
			get
			{
				int num = 0;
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
					case 1:
						return (AT_ForceUseAp)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 3;
				CActionTask cActionTask3 = default;
				CActionTask cActionTask = default;
				int num2 = default;
				while (true)
				{
					CActionTask cActionTask2;
					int num3;
					switch (num)
					{
					case 0:
						cActionTask2 = cActionTask3;
						num3 = 0;
						goto IL_005b;
					case 1:
						cActionTask2 = cActionTask3;
						num3 = 7;
						goto IL_005b;
					case 2:
						{
							cActionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cActionTask = cActionTask2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cActionTask3 = this;
						num = 1;
					}
					else
					{
						cActionTask3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public AT_AddBuff ATAddBuff
		{
			get
			{
				int num = 0;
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
					case 1:
						return (AT_AddBuff)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 0;
				CActionTask cActionTask3 = default;
				CActionTask cActionTask = default;
				int num2 = default;
				while (true)
				{
					CActionTask cActionTask2;
					int num3;
					switch (num)
					{
					case 3:
						cActionTask2 = cActionTask3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 2:
						cActionTask2 = cActionTask3;
						num3 = 3;
						goto IL_0064;
					case 1:
						{
							cActionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						cActionTask = cActionTask2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cActionTask3 = this;
						num = 2;
					}
					else
					{
						cActionTask3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public AT_AddBoardStarByCharacterCount ATAddBoardStarByCharacterCount
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((1343776737), (-1343776723)))
						{
							return null;
						}
						break;
					case 1:
						return (AT_AddBoardStarByCharacterCount)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 2;
				CActionTask cActionTask3 = default;
				CActionTask cActionTask = default;
				int num2 = default;
				while (true)
				{
					CActionTask cActionTask2;
					int num3;
					switch (num)
					{
					case 3:
						cActionTask2 = cActionTask3;
						num3 = ExprUtility.Add((1343776737), (-1343776723));
						goto IL_006a;
					case 1:
						cActionTask2 = cActionTask3;
						num3 = 0;
						goto IL_006a;
					case 0:
						{
							cActionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cActionTask = cActionTask2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cActionTask3 = this;
						num = 3;
					}
					else
					{
						cActionTask3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public AT_ChangeOldMemberSlot ATChangeOldMemberSlot
		{
			get
			{
				int num = 0;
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
					case 1:
						return (AT_ChangeOldMemberSlot)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 2;
				CActionTask cActionTask3 = default;
				CActionTask cActionTask = default;
				int num2 = default;
				while (true)
				{
					CActionTask cActionTask2;
					int num3;
					switch (num)
					{
					case 1:
						cActionTask2 = cActionTask3;
						num3 = 9;
						goto IL_005b;
					case 3:
						cActionTask2 = cActionTask3;
						num3 = 0;
						goto IL_005b;
					case 0:
						{
							cActionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cActionTask = cActionTask2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cActionTask3 = this;
						num = 1;
					}
					else
					{
						cActionTask3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public AT_FirePointEvent ATFirePointEvent
		{
			get
			{
				int num = 0;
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
					case 1:
						return (AT_FirePointEvent)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 1;
				CActionTask cActionTask3 = default;
				CActionTask cActionTask = default;
				int num2 = default;
				while (true)
				{
					CActionTask cActionTask2;
					int num3;
					switch (num)
					{
					case 0:
						cActionTask2 = cActionTask3;
						num3 = ExprUtility.Add((2018297415), (-2018297411));
						goto IL_006a;
					case 2:
						cActionTask2 = cActionTask3;
						num3 = 0;
						goto IL_006a;
					case 3:
						{
							cActionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cActionTask = cActionTask2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cActionTask3 = this;
						num = 0;
					}
					else
					{
						cActionTask3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public AT_RemoveBuff ATRemoveBuff
		{
			get
			{
				int num = 0;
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
					case 1:
						return (AT_RemoveBuff)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 3;
				CActionTask cActionTask3 = default;
				CActionTask cActionTask = default;
				int num2 = default;
				while (true)
				{
					CActionTask cActionTask2;
					int num3;
					switch (num)
					{
					case 1:
						cActionTask2 = cActionTask3;
						num3 = 0;
						goto IL_005b;
					case 2:
						cActionTask2 = cActionTask3;
						num3 = 5;
						goto IL_005b;
					case 0:
						{
							cActionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cActionTask = cActionTask2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cActionTask3 = this;
						num = 2;
					}
					else
					{
						cActionTask3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public AT_FeatureAddStarInterval ATFeatureAddStarInterval
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((-2121671537), (-2121671549)))
						{
							return null;
						}
						break;
					case 1:
						return (AT_FeatureAddStarInterval)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 1;
				CActionTask cActionTask3 = default;
				CActionTask cActionTask = default;
				int num2 = default;
				while (true)
				{
					CActionTask cActionTask2;
					int num3;
					switch (num)
					{
					case 3:
						cActionTask2 = cActionTask3;
						num3 = ExprUtility.Xor((-2121671537), (-2121671549));
						goto IL_006a;
					case 0:
						cActionTask2 = cActionTask3;
						num3 = 0;
						goto IL_006a;
					case 2:
						{
							cActionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cActionTask = cActionTask2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cActionTask3 = this;
						num = 3;
					}
					else
					{
						cActionTask3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public AT_AttackDamage ATAttackDamage
		{
			get
			{
				int num = 0;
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
					case 1:
						return (AT_AttackDamage)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 3;
				CActionTask cActionTask3 = default;
				CActionTask cActionTask = default;
				int num2 = default;
				while (true)
				{
					CActionTask cActionTask2;
					int num3;
					switch (num)
					{
					case 2:
						cActionTask2 = cActionTask3;
						num3 = 0;
						goto IL_0061;
					case 1:
						cActionTask2 = cActionTask3;
						num3 = 10;
						goto IL_0061;
					case 0:
						{
							cActionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cActionTask = cActionTask2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cActionTask3 = this;
						num = 1;
					}
					else
					{
						cActionTask3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public AT_NumericFormulaCalc ATNumericFormulaCalc
		{
			get
			{
				int num = 0;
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
					case 1:
						return (AT_NumericFormulaCalc)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 2;
				CActionTask cActionTask3 = default;
				CActionTask cActionTask = default;
				int num2 = default;
				while (true)
				{
					CActionTask cActionTask2;
					int num3;
					switch (num)
					{
					case 1:
						cActionTask2 = cActionTask3;
						num3 = 0;
						goto IL_005b;
					case 3:
						cActionTask2 = cActionTask3;
						num3 = 2;
						goto IL_005b;
					case 0:
						{
							cActionTask.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cActionTask = cActionTask2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cActionTask3 = this;
						num = 3;
					}
					else
					{
						cActionTask3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ValueOneofCase ValueCase => valueCase_;

		[DebuggerNonUserCode]
		public CActionTask()
		{
		}

		[DebuggerNonUserCode]
		public CActionTask(CActionTask other)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 7:
					((Cfg.Script.CActionTask)(this)).ATAttackDamage = (Cfg.Script.AT_AttackDamage)(((Cfg.Script.AT_AttackDamage)(((Cfg.Script.CActionTask)(other)).ATAttackDamage)).Clone());
					goto IL_030a;
				case 10:
					((Cfg.Script.CActionTask)(this)).ATFeatureAddStar = (Cfg.Script.AT_FeatureAddStar)(((Cfg.Script.AT_FeatureAddStar)(((Cfg.Script.CActionTask)(other)).ATFeatureAddStar)).Clone());
					goto IL_030a;
				case 11:
					((Cfg.Script.CActionTask)(this)).ATChangeChessNumMultiple = (Cfg.Script.AT_ChangeChessNumMultiple)(((Cfg.Script.AT_ChangeChessNumMultiple)(((Cfg.Script.CActionTask)(other)).ATChangeChessNumMultiple)).Clone());
					goto IL_030a;
				default:
				{
					this..ctor();
					ValueOneofCase valueOneofCase = ((Cfg.Script.CActionTask)(other)).ValueCase;
					switch (valueOneofCase - (1))
					{
					case ValueOneofCase.None:
						num = 11;
						goto end_IL_0007;
					case ValueOneofCase.ATFirePointEvent:
						num = 5;
						goto end_IL_0007;
					case ValueOneofCase.ATBattlePointVfx:
						num = 16;
						goto end_IL_0007;
					case ValueOneofCase.ATChangeChessNumMultiple:
						num = 13;
						goto end_IL_0007;
					case ValueOneofCase.ATChangeOldMemberSlot:
						num = 7;
						goto end_IL_0007;
					case ValueOneofCase.ATForceUseAp:
						num = 9;
						goto end_IL_0007;
					case ValueOneofCase.ATAddBuff:
						num = 2;
						goto end_IL_0007;
					case ValueOneofCase.ATForceAddAp:
						num = 8;
						goto end_IL_0007;
					case ValueOneofCase.ATAttackDamage:
						num = 10;
						goto end_IL_0007;
					case ValueOneofCase.ATFeatureAddStarInterval:
						num = 15;
						goto end_IL_0007;
					case ValueOneofCase.ATNumericFormulaCalc:
						num = 14;
						goto end_IL_0007;
					case ValueOneofCase.ATFeatureAddStar:
						num = 6;
						goto end_IL_0007;
					case ValueOneofCase.ATAddStarBySpecialSlot:
						num = 12;
						goto end_IL_0007;
					case ValueOneofCase.ATRemoveBuff:
						num = 1;
						goto end_IL_0007;
					case ValueOneofCase.ATAddBoardStarByCharacterCount:
						num = 4;
						goto end_IL_0007;
					}
					goto IL_030a;
				}
				case 15:
					((Cfg.Script.CActionTask)(this)).ATAddStarBySpecialSlot = (Cfg.Script.AT_AddStarBySpecialSlot)(((Cfg.Script.AT_AddStarBySpecialSlot)(((Cfg.Script.CActionTask)(other)).ATAddStarBySpecialSlot)).Clone());
					goto IL_030a;
				case 2:
					((Cfg.Script.CActionTask)(this)).ATFirePointEvent = (Cfg.Script.AT_FirePointEvent)(((Cfg.Script.AT_FirePointEvent)(((Cfg.Script.CActionTask)(other)).ATFirePointEvent)).Clone());
					goto IL_030a;
				case 9:
					((Cfg.Script.CActionTask)(this)).ATForceAddAp = (Cfg.Script.AT_ForceAddAp)(((Cfg.Script.AT_ForceAddAp)(((Cfg.Script.CActionTask)(other)).ATForceAddAp)).Clone());
					goto IL_030a;
				case 6:
					((Cfg.Script.CActionTask)(this)).ATFeatureAddStarInterval = (Cfg.Script.AT_FeatureAddStarInterval)(((Cfg.Script.AT_FeatureAddStarInterval)(((Cfg.Script.CActionTask)(other)).ATFeatureAddStarInterval)).Clone());
					goto IL_030a;
				case 8:
					((Cfg.Script.CActionTask)(this)).ATChangeOldMemberSlot = (Cfg.Script.AT_ChangeOldMemberSlot)(((Cfg.Script.AT_ChangeOldMemberSlot)(((Cfg.Script.CActionTask)(other)).ATChangeOldMemberSlot)).Clone());
					goto IL_030a;
				case 13:
					((Cfg.Script.CActionTask)(this)).ATNumericFormulaCalc = (Cfg.Script.AT_NumericFormulaCalc)(((Cfg.Script.AT_NumericFormulaCalc)(((Cfg.Script.CActionTask)(other)).ATNumericFormulaCalc)).Clone());
					goto IL_030a;
				case 16:
					((Cfg.Script.CActionTask)(this)).ATForceUseAp = (Cfg.Script.AT_ForceUseAp)(((Cfg.Script.AT_ForceUseAp)(((Cfg.Script.CActionTask)(other)).ATForceUseAp)).Clone());
					goto IL_030a;
				case 4:
					((Cfg.Script.CActionTask)(this)).ATAddTeamHpByBoardStar = (Cfg.Script.AT_AddTeamHpByBoardStar)(((Cfg.Script.AT_AddTeamHpByBoardStar)(((Cfg.Script.CActionTask)(other)).ATAddTeamHpByBoardStar)).Clone());
					goto IL_030a;
				case 12:
					((Cfg.Script.CActionTask)(this)).ATAddBoardStarByCharacterCount = (Cfg.Script.AT_AddBoardStarByCharacterCount)(((Cfg.Script.AT_AddBoardStarByCharacterCount)(((Cfg.Script.CActionTask)(other)).ATAddBoardStarByCharacterCount)).Clone());
					goto IL_030a;
				case 1:
					((Cfg.Script.CActionTask)(this)).ATBattlePointVfx = (Cfg.Script.AT_BattlePointVfx)(((Cfg.Script.AT_BattlePointVfx)(((Cfg.Script.CActionTask)(other)).ATBattlePointVfx)).Clone());
					goto IL_030a;
				case 5:
					((Cfg.Script.CActionTask)(this)).ATRemoveBuff = (Cfg.Script.AT_RemoveBuff)(((Cfg.Script.AT_RemoveBuff)(((Cfg.Script.CActionTask)(other)).ATRemoveBuff)).Clone());
					goto IL_030a;
				case 14:
					((Cfg.Script.CActionTask)(this)).ATAddBuff = (Cfg.Script.AT_AddBuff)(((Cfg.Script.AT_AddBuff)(((Cfg.Script.CActionTask)(other)).ATAddBuff)).Clone());
					goto IL_030a;
				case 0:
					{
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_030a:
					num = 0;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public CActionTask Clone()
		{
			return new CActionTask(this);
		}

		[DebuggerNonUserCode]
		public void ClearValue()
		{
			valueCase_ = (ValueOneofCase)(0);
			value_ = null;
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CActionTask)(this)).Equals((Cfg.Script.CActionTask)(other as CActionTask));
		}

		[DebuggerNonUserCode]
		public bool Equals(CActionTask other)
		{
			int num = ((other != null) ? 32 : 29);
			while (true)
			{
				switch (num)
				{
				case 20:
					return (byte)(0) != 0;
				case 15:
					return (byte)(0) != 0;
				case 35:
					num = ((!object.Equals(((Cfg.Script.CActionTask)(this)).ATRemoveBuff, ((Cfg.Script.CActionTask)(other)).ATRemoveBuff)) ? 15 : 7);
					break;
				case 24:
					return (byte)(0) != 0;
				case 30:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 34:
					num = (object.Equals(((Cfg.Script.CActionTask)(this)).ATFirePointEvent, ((Cfg.Script.CActionTask)(other)).ATFirePointEvent) ? 35 : 20);
					break;
				case 33:
					num = (object.Equals(((Cfg.Script.CActionTask)(this)).ATNumericFormulaCalc, ((Cfg.Script.CActionTask)(other)).ATNumericFormulaCalc) ? 14 : 4);
					break;
				case 9:
					num = ((!object.Equals(((Cfg.Script.CActionTask)(this)).ATAddBoardStarByCharacterCount, ((Cfg.Script.CActionTask)(other)).ATAddBoardStarByCharacterCount)) ? 27 : 10);
					break;
				case 19:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 10:
					num = ((!object.Equals(((Cfg.Script.CActionTask)(this)).ATChangeOldMemberSlot, ((Cfg.Script.CActionTask)(other)).ATChangeOldMemberSlot)) ? 28 : 34);
					break;
				case 3:
					num = (object.Equals(((Cfg.Script.CActionTask)(this)).ATForceUseAp, ((Cfg.Script.CActionTask)(other)).ATForceUseAp) ? 6 : 21);
					break;
				case 7:
					num = ((!object.Equals(((Cfg.Script.CActionTask)(this)).ATFeatureAddStarInterval, ((Cfg.Script.CActionTask)(other)).ATFeatureAddStarInterval)) ? 25 : 23);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 21:
					return (byte)(0) != 0;
				case 14:
					num = ((((Cfg.Script.CActionTask)(this)).ValueCase == ((Cfg.Script.CActionTask)(other)).ValueCase) ? 26 : 19);
					break;
				case 28:
					return (byte)(0) != 0;
				case 31:
					return (byte)(0) != 0;
				case 12:
					num = ((!object.Equals(((Cfg.Script.CActionTask)(this)).ATAddTeamHpByBoardStar, ((Cfg.Script.CActionTask)(other)).ATAddTeamHpByBoardStar)) ? 2 : 22);
					break;
				case 4:
					return (byte)(0) != 0;
				case 27:
					return (byte)(0) != 0;
				case 25:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 22:
					num = (object.Equals(((Cfg.Script.CActionTask)(this)).ATFeatureAddStar, ((Cfg.Script.CActionTask)(other)).ATFeatureAddStar) ? 17 : 30);
					break;
				case 23:
					num = (object.Equals(((Cfg.Script.CActionTask)(this)).ATAttackDamage, ((Cfg.Script.CActionTask)(other)).ATAttackDamage) ? 33 : 13);
					break;
				case 6:
					num = ((!object.Equals(((Cfg.Script.CActionTask)(this)).ATAddBuff, ((Cfg.Script.CActionTask)(other)).ATAddBuff)) ? 5 : 9);
					break;
				case 18:
					num = ((!object.Equals(((Cfg.Script.CActionTask)(this)).ATBattlePointVfx, ((Cfg.Script.CActionTask)(other)).ATBattlePointVfx)) ? 31 : 8);
					break;
				case 32:
					num = ((other == this) ? 16 : 12);
					break;
				case 17:
					num = (object.Equals(((Cfg.Script.CActionTask)(this)).ATChangeChessNumMultiple, ((Cfg.Script.CActionTask)(other)).ATChangeChessNumMultiple) ? 18 : 11);
					break;
				case 0:
					num = ((!object.Equals(((Cfg.Script.CActionTask)(this)).ATForceAddAp, ((Cfg.Script.CActionTask)(other)).ATForceAddAp)) ? 1 : 3);
					break;
				case 8:
					num = (object.Equals(((Cfg.Script.CActionTask)(this)).ATAddStarBySpecialSlot, ((Cfg.Script.CActionTask)(other)).ATAddStarBySpecialSlot) ? 0 : 24);
					break;
				default:
					return (byte)(0) != 0;
				case 16:
					return (byte)(1) != 0;
				case 26:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 21;
						continue;
					}
					goto IL_024b;
				case 27:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CActionTask)(this)).ATAddStarBySpecialSlot.GetHashCode()));
					goto IL_033c;
				case 17:
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 6;
						continue;
					}
					goto IL_0521;
				case 15:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 31;
						continue;
					}
					goto IL_020a;
				case 12:
					if (valueCase_ == (ValueOneofCase)(12))
					{
						num = 30;
						continue;
					}
					goto IL_0516;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CActionTask)(this)).ATAttackDamage.GetHashCode()));
					goto IL_0184;
				case 14:
					if (valueCase_ == (ValueOneofCase)13)
					{
						num = 27;
						continue;
					}
					goto IL_033c;
				case 13:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 26:
					num2 ^= ((Cfg.Script.CActionTask)(this)).ATNumericFormulaCalc.GetHashCode();
					goto IL_022a;
				case 6:
					num2 ^= ((Cfg.Script.CActionTask)(this)).ATChangeChessNumMultiple.GetHashCode();
					goto IL_0521;
				case 22:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 26;
						continue;
					}
					goto IL_022a;
				case 31:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CActionTask)(this)).ATAddBuff.GetHashCode()));
					goto IL_020a;
				case 18:
					if (valueCase_ == (ValueOneofCase)8)
					{
						num = 8;
						continue;
					}
					goto IL_0331;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CActionTask)(this)).ATAddBoardStarByCharacterCount.GetHashCode()));
					goto IL_0235;
				case 2:
					num2 = ExprUtility.Xor((num2), ((int)valueCase_));
					if (_unknownFields != null)
					{
						num = 13;
						continue;
					}
					break;
				case 21:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CActionTask)(this)).ATBattlePointVfx.GetHashCode()));
					goto IL_024b;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (valueCase_ == (ValueOneofCase)(0x7FE0CA88 ^ 2145438343))
					{
						num = 20;
						continue;
					}
					goto IL_0149;
				case 9:
					if (valueCase_ == (ValueOneofCase)(11))
					{
						num = 3;
						continue;
					}
					goto IL_02a9;
				case 29:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-201418147), (201418157)))
					{
						num = 4;
						continue;
					}
					goto IL_0184;
				case 28:
					if (valueCase_ == (ValueOneofCase)7)
					{
						num = 7;
						continue;
					}
					goto IL_00a6;
				case 16:
					if (valueCase_ == (ValueOneofCase)(14))
					{
						num = 1;
						continue;
					}
					goto IL_0235;
				case 20:
					num2 ^= ((Cfg.Script.CActionTask)(this)).ATAddTeamHpByBoardStar.GetHashCode();
					goto IL_0149;
				case 23:
					num2 ^= ((Cfg.Script.CActionTask)(this)).ATRemoveBuff.GetHashCode();
					goto IL_0133;
				case 5:
					num2 ^= ((Cfg.Script.CActionTask)(this)).ATChangeOldMemberSlot.GetHashCode();
					goto IL_04d6;
				case 24:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CActionTask)(this)).ATFirePointEvent.GetHashCode()));
					goto IL_042a;
				case 0:
					if (valueCase_ == (ValueOneofCase)(4))
					{
						num = 24;
						continue;
					}
					goto IL_042a;
				case 8:
					num2 ^= ((Cfg.Script.CActionTask)(this)).ATForceAddAp.GetHashCode();
					goto IL_0331;
				case 7:
					num2 ^= ((Cfg.Script.CActionTask)(this)).ATForceUseAp.GetHashCode();
					goto IL_00a6;
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CActionTask)(this)).ATFeatureAddStar.GetHashCode()));
					goto IL_02a9;
				case 25:
					if (valueCase_ == (ValueOneofCase)9)
					{
						num = 5;
						continue;
					}
					goto IL_04d6;
				case 19:
					if (valueCase_ == (ValueOneofCase)5)
					{
						num = 23;
						continue;
					}
					goto IL_0133;
				case 30:
					{
						num2 ^= ((Cfg.Script.CActionTask)(this)).ATFeatureAddStarInterval.GetHashCode();
						goto IL_0516;
					}
					IL_0184:
					num = 22;
					continue;
					IL_042a:
					num = 19;
					continue;
					IL_04d6:
					num = 0;
					continue;
					IL_0133:
					num = 12;
					continue;
					IL_033c:
					num = 18;
					continue;
					IL_0516:
					num = 29;
					continue;
					IL_00a6:
					num = 15;
					continue;
					IL_02a9:
					num = 17;
					continue;
					IL_020a:
					num = 16;
					continue;
					IL_0149:
					num = 9;
					continue;
					IL_0235:
					num = 25;
					continue;
					IL_024b:
					num = 14;
					continue;
					IL_0331:
					num = 28;
					continue;
					IL_0521:
					num = 11;
					continue;
					IL_022a:
					num = 2;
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
						goto __obf_state_453_default;
			__obf_state_453_8:
				if (valueCase_ == (ValueOneofCase)(10))
				{
					goto __obf_state_453_3;
				}
				goto IL_03b8;
			__obf_state_453_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(114))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CActionTask)(this)).ATAddBoardStarByCharacterCount));
				goto IL_054f;
			__obf_state_453_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x21E7AF9D ^ 568831959))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CActionTask)(this)).ATChangeOldMemberSlot));
				goto IL_023a;
			__obf_state_453_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CActionTask)(this)).ATFirePointEvent));
				goto IL_05e9;
			__obf_state_453_28:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CActionTask)(this)).ATChangeChessNumMultiple));
				goto IL_02a3;
			__obf_state_453_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)82)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CActionTask)(this)).ATAttackDamage));
				goto IL_03b8;
			__obf_state_453_16:
				if (valueCase_ == (ValueOneofCase)7)
				{
					goto __obf_state_453_27;
				}
				goto IL_048a;
			__obf_state_453_17:
				if (valueCase_ == (ValueOneofCase)(4))
				{
					goto __obf_state_453_18;
				}
				goto IL_05e9;
			__obf_state_453_29:
				if (valueCase_ == (ValueOneofCase)(12))
				{
					goto __obf_state_453_5;
				}
				goto IL_0495;
			__obf_state_453_default:
				if (valueCase_ == (ValueOneofCase)(1))
				{
					goto __obf_state_453_28;
				}
				goto IL_02a3;
			__obf_state_453_0:
				if (valueCase_ == (ValueOneofCase)13)
				{
					goto __obf_state_453_6;
				}
				goto IL_0091;
			__obf_state_453_22:
				if (valueCase_ == (ValueOneofCase)5)
				{
					goto __obf_state_453_7;
				}
				goto IL_0180;
			__obf_state_453_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CActionTask)(this)).ATRemoveBuff));
				goto IL_0180;
			__obf_state_453_15:
				if (valueCase_ == (ValueOneofCase)8)
				{
					goto __obf_state_453_23;
				}
				goto IL_0627;
			__obf_state_453_21:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((2145438344), (2145438343)))
				{
					goto __obf_state_453_13;
				}
				goto IL_0632;
			__obf_state_453_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-2075063251), (2075063373)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CActionTask)(this)).ATAddTeamHpByBoardStar));
				goto IL_0632;
			__obf_state_453_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((204414885), (71198922)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CActionTask)(this)).ATBattlePointVfx));
				goto IL_0544;
			__obf_state_453_11:
				if (valueCase_ == (ValueOneofCase)6)
				{
					goto __obf_state_453_2;
				}
				goto IL_0544;
			__obf_state_453_20:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CActionTask)(this)).ATAddBuff));
				goto IL_018b;
			__obf_state_453_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)90)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CActionTask)(this)).ATFeatureAddStar));
				goto IL_027b;
			__obf_state_453_26:
				if (_unknownFields != null)
				{
					goto __obf_state_453_31;
				}
				return;
			__obf_state_453_19:
				if (valueCase_ == (ValueOneofCase)9)
				{
					goto __obf_state_453_9;
				}
				goto IL_023a;
			__obf_state_453_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)98)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CActionTask)(this)).ATFeatureAddStarInterval));
				goto IL_0495;
			__obf_state_453_30:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1698596379), (-1555418321)))
				{
					goto __obf_state_453_14;
				}
				goto IL_027b;
			__obf_state_453_1:
				if (valueCase_ == (ValueOneofCase)3)
				{
					goto __obf_state_453_20;
				}
				goto IL_018b;
			__obf_state_453_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)106)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CActionTask)(this)).ATAddStarBySpecialSlot));
				goto IL_0091;
			__obf_state_453_24:
				if (valueCase_ == (ValueOneofCase)(14))
				{
					goto __obf_state_453_4;
				}
				goto IL_054f;
			__obf_state_453_27:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(58))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CActionTask)(this)).ATForceUseAp));
				goto IL_048a;
			__obf_state_453_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CActionTask)(this)).ATNumericFormulaCalc));
				goto IL_022f;
			__obf_state_453_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)66)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Script.CActionTask)(this)).ATForceAddAp));
				goto IL_0627;
			__obf_state_453_31:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_453_25:
				{
					if (valueCase_ == (ValueOneofCase)2)
					{
						goto __obf_state_453_12;
					}
					goto IL_022f;
				}
			IL_022f:
				goto __obf_state_453_1;
			IL_03b8:
				goto __obf_state_453_30;
			IL_048a:
				goto __obf_state_453_15;
			IL_027b:
				goto __obf_state_453_29;
			IL_018b:
				goto __obf_state_453_17;
			IL_02a3:
				goto __obf_state_453_25;
			IL_0544:
				goto __obf_state_453_16;
			IL_0632:
				goto __obf_state_453_26;
			IL_05e9:
				goto __obf_state_453_22;
			IL_0627:
				goto __obf_state_453_19;
			IL_0180:
				goto __obf_state_453_11;
			IL_023a:
				goto __obf_state_453_8;
			IL_0091:
				goto __obf_state_453_24;
			IL_054f:
				goto __obf_state_453_21;
			IL_0495:
				goto __obf_state_453_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 25;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 23:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CActionTask)(this)).ATFeatureAddStar))));
					goto IL_064e;
				case 28:
					if (valueCase_ == (ValueOneofCase)9)
					{
						num = 15;
						continue;
					}
					goto IL_0091;
				case 31:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CActionTask)(this)).ATForceAddAp))))));
					goto IL_0226;
				case 15:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CActionTask)(this)).ATChangeOldMemberSlot))));
					goto IL_0091;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CActionTask)(this)).ATAttackDamage));
					goto IL_03e0;
				case 18:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CActionTask)(this)).ATAddBoardStarByCharacterCount))));
					goto IL_048d;
				case 0:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 21;
						continue;
					}
					goto IL_02cb;
				case 19:
					if (valueCase_ == (ValueOneofCase)(14))
					{
						num = 18;
						continue;
					}
					goto IL_048d;
				case 13:
					if (valueCase_ == (ValueOneofCase)13)
					{
						num = 27;
						continue;
					}
					goto IL_0465;
				case 7:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 8;
						continue;
					}
					goto IL_05e6;
				case 22:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 24;
						continue;
					}
					goto IL_05f1;
				case 17:
					if (_unknownFields != null)
					{
						num = 23;
						continue;
					}
					break;
				case 27:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CActionTask)(this)).ATAddStarBySpecialSlot))));
					goto IL_0465;
				default:
					num2 = 0;
					if (valueCase_ == (ValueOneofCase)(0x7FE0CA88 ^ 2145438343))
					{
						num = 2;
						continue;
					}
					goto IL_02d6;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CActionTask)(this)).ATAddBuff))))));
					goto IL_0498;
				case 14:
					if (valueCase_ == (ValueOneofCase)7)
					{
						num = 6;
						continue;
					}
					goto IL_0393;
				case 29:
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 3;
						continue;
					}
					goto IL_0165;
				case 11:
					if (valueCase_ == (ValueOneofCase)(11))
					{
						num = 5;
						continue;
					}
					goto IL_064e;
				case 3:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CActionTask)(this)).ATChangeChessNumMultiple))));
					goto IL_0165;
				case 24:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CActionTask)(this)).ATNumericFormulaCalc));
					goto IL_05f1;
				case 16:
					if (valueCase_ == (ValueOneofCase)8)
					{
						num = 31;
						continue;
					}
					goto IL_0226;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CActionTask)(this)).ATAddTeamHpByBoardStar))));
					goto IL_02d6;
				case 12:
					if (valueCase_ == (ValueOneofCase)5)
					{
						num = 20;
						continue;
					}
					goto IL_0144;
				case 4:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-201418147), (201418157)))
					{
						num = 10;
						continue;
					}
					goto IL_03e0;
				case 20:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CActionTask)(this)).ATRemoveBuff))));
					goto IL_0144;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CActionTask)(this)).ATFirePointEvent));
					goto IL_05e6;
				case 30:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CActionTask)(this)).ATFeatureAddStarInterval))))));
					goto IL_02c0;
				case 9:
					if (valueCase_ == (ValueOneofCase)(12))
					{
						num = 30;
						continue;
					}
					goto IL_02c0;
				case 26:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 1;
						continue;
					}
					goto IL_0498;
				case 21:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CActionTask)(this)).ATBattlePointVfx));
					goto IL_02cb;
				case 6:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Script.CActionTask)(this)).ATForceUseAp))));
						goto IL_0393;
					}
					IL_064e:
					num = 29;
					continue;
					IL_02c0:
					num = 4;
					continue;
					IL_02cb:
					num = 13;
					continue;
					IL_0144:
					num = 9;
					continue;
					IL_048d:
					num = 28;
					continue;
					IL_03e0:
					num = 22;
					continue;
					IL_0165:
					num = 0;
					continue;
					IL_0393:
					num = 26;
					continue;
					IL_0498:
					num = 19;
					continue;
					IL_02d6:
					num = 11;
					continue;
					IL_0226:
					num = 14;
					continue;
					IL_05f1:
					num = 17;
					continue;
					IL_05e6:
					num = 12;
					continue;
					IL_0091:
					num = 7;
					continue;
					IL_0465:
					num = 16;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CActionTask other)
		{
			if (other == null)
			{
				return;
			}
			int num = 41;
			while (true)
			{
				switch (num)
				{
				case 23:
					if (((Cfg.Script.CActionTask)(this)).ATBattlePointVfx == null)
					{
						num = 8;
						break;
					}
					goto IL_021b;
				default:
				{
					ValueOneofCase valueOneofCase = ((Cfg.Script.CActionTask)(other)).ValueCase;
					switch (valueOneofCase - (1))
					{
					case ValueOneofCase.ATForceUseAp:
						num = 10;
						goto end_IL_000c;
					case ValueOneofCase.ATChangeOldMemberSlot:
						num = 13;
						goto end_IL_000c;
					case ValueOneofCase.ATForceAddAp:
						num = 17;
						goto end_IL_000c;
					case ValueOneofCase.ATChangeChessNumMultiple:
						num = 28;
						goto end_IL_000c;
					case ValueOneofCase.None:
						num = 42;
						goto end_IL_000c;
					case ValueOneofCase.ATNumericFormulaCalc:
						num = 2;
						goto end_IL_000c;
					case ValueOneofCase.ATAddStarBySpecialSlot:
						num = 33;
						goto end_IL_000c;
					case ValueOneofCase.ATFeatureAddStarInterval:
						num = 15;
						goto end_IL_000c;
					case ValueOneofCase.ATAddBuff:
						num = 21;
						goto end_IL_000c;
					case ValueOneofCase.ATRemoveBuff:
						num = 23;
						goto end_IL_000c;
					case ValueOneofCase.ATAddBoardStarByCharacterCount:
						num = 31;
						goto end_IL_000c;
					case ValueOneofCase.ATFeatureAddStar:
						num = 43;
						goto end_IL_000c;
					case ValueOneofCase.ATAttackDamage:
						num = 25;
						goto end_IL_000c;
					case ValueOneofCase.ATFirePointEvent:
						num = 7;
						goto end_IL_000c;
					case ValueOneofCase.ATBattlePointVfx:
						num = 35;
						goto end_IL_000c;
					}
					goto IL_051d;
				}
				case 31:
					if (((Cfg.Script.CActionTask)(this)).ATAddTeamHpByBoardStar == null)
					{
						num = 45;
						break;
					}
					goto IL_0490;
				case 46:
					((Cfg.Script.CActionTask)(this)).ATAddBuff = (Cfg.Script.AT_AddBuff)(new AT_AddBuff());
					goto IL_04e8;
				case 29:
					((Cfg.Script.CActionTask)(this)).ATForceAddAp = (Cfg.Script.AT_ForceAddAp)(new AT_ForceAddAp());
					goto IL_05e2;
				case 43:
					if (((Cfg.Script.CActionTask)(this)).ATFeatureAddStarInterval == null)
					{
						num = 37;
						break;
					}
					goto IL_0602;
				case 21:
					if (((Cfg.Script.CActionTask)(this)).ATFirePointEvent == null)
					{
						num = 6;
						break;
					}
					goto IL_067d;
				case 32:
					((Cfg.Script.AT_ChangeOldMemberSlot)(((Cfg.Script.CActionTask)(this)).ATChangeOldMemberSlot)).MergeFrom((Cfg.Script.AT_ChangeOldMemberSlot)(((Cfg.Script.CActionTask)(other)).ATChangeOldMemberSlot));
					goto IL_051d;
				case 11:
					((Cfg.Script.CActionTask)(this)).ATAttackDamage = (Cfg.Script.AT_AttackDamage)(new AT_AttackDamage());
					goto IL_02b9;
				case 22:
					((Cfg.Script.CActionTask)(this)).ATChangeChessNumMultiple = (Cfg.Script.AT_ChangeChessNumMultiple)(new AT_ChangeChessNumMultiple());
					goto IL_045a;
				case 14:
					((Cfg.Script.CActionTask)(this)).ATNumericFormulaCalc = (Cfg.Script.AT_NumericFormulaCalc)(new AT_NumericFormulaCalc());
					goto IL_0667;
				case 2:
					if (((Cfg.Script.CActionTask)(this)).ATAddBuff == null)
					{
						num = 46;
						break;
					}
					goto IL_04e8;
				case 10:
					if (((Cfg.Script.CActionTask)(this)).ATForceAddAp == null)
					{
						num = 29;
						break;
					}
					goto IL_05e2;
				case 33:
					if (((Cfg.Script.CActionTask)(this)).ATAddBoardStarByCharacterCount == null)
					{
						num = 26;
						break;
					}
					goto IL_00da;
				case 39:
					((Cfg.Script.AT_FeatureAddStarInterval)(((Cfg.Script.CActionTask)(this)).ATFeatureAddStarInterval)).MergeFrom((Cfg.Script.AT_FeatureAddStarInterval)(((Cfg.Script.CActionTask)(other)).ATFeatureAddStarInterval));
					goto IL_051d;
				case 25:
					if (((Cfg.Script.CActionTask)(this)).ATFeatureAddStar == null)
					{
						num = 38;
						break;
					}
					goto IL_01cb;
				case 5:
					((Cfg.Script.AT_AddBuff)(((Cfg.Script.CActionTask)(this)).ATAddBuff)).MergeFrom((Cfg.Script.AT_AddBuff)(((Cfg.Script.CActionTask)(other)).ATAddBuff));
					goto IL_051d;
				case 16:
					((Cfg.Script.CActionTask)(this)).ATRemoveBuff = (Cfg.Script.AT_RemoveBuff)(new AT_RemoveBuff());
					goto IL_016e;
				case 15:
					if (((Cfg.Script.CActionTask)(this)).ATAddStarBySpecialSlot == null)
					{
						num = 40;
						break;
					}
					goto IL_01c0;
				case 28:
					if (((Cfg.Script.CActionTask)(this)).ATNumericFormulaCalc == null)
					{
						num = 14;
						break;
					}
					goto IL_0667;
				case 40:
					((Cfg.Script.CActionTask)(this)).ATAddStarBySpecialSlot = (Cfg.Script.AT_AddStarBySpecialSlot)(new AT_AddStarBySpecialSlot());
					goto IL_01c0;
				case 12:
					((Cfg.Script.AT_ChangeChessNumMultiple)(((Cfg.Script.CActionTask)(this)).ATChangeChessNumMultiple)).MergeFrom((Cfg.Script.AT_ChangeChessNumMultiple)(((Cfg.Script.CActionTask)(other)).ATChangeChessNumMultiple));
					goto IL_051d;
				case 34:
					((Cfg.Script.AT_AddStarBySpecialSlot)(((Cfg.Script.CActionTask)(this)).ATAddStarBySpecialSlot)).MergeFrom((Cfg.Script.AT_AddStarBySpecialSlot)(((Cfg.Script.CActionTask)(other)).ATAddStarBySpecialSlot));
					goto IL_051d;
				case 35:
					if (((Cfg.Script.CActionTask)(this)).ATForceUseAp == null)
					{
						num = 4;
						break;
					}
					goto IL_039a;
				case 26:
					((Cfg.Script.CActionTask)(this)).ATAddBoardStarByCharacterCount = (Cfg.Script.AT_AddBoardStarByCharacterCount)(new AT_AddBoardStarByCharacterCount());
					goto IL_00da;
				case 6:
					((Cfg.Script.CActionTask)(this)).ATFirePointEvent = (Cfg.Script.AT_FirePointEvent)(new AT_FirePointEvent());
					goto IL_067d;
				case 44:
					((Cfg.Script.AT_AddTeamHpByBoardStar)(((Cfg.Script.CActionTask)(this)).ATAddTeamHpByBoardStar)).MergeFrom((Cfg.Script.AT_AddTeamHpByBoardStar)(((Cfg.Script.CActionTask)(other)).ATAddTeamHpByBoardStar));
					goto IL_051d;
				case 17:
					if (((Cfg.Script.CActionTask)(this)).ATChangeOldMemberSlot == null)
					{
						num = 36;
						break;
					}
					goto IL_07b4;
				case 37:
					((Cfg.Script.CActionTask)(this)).ATFeatureAddStarInterval = (Cfg.Script.AT_FeatureAddStarInterval)(new AT_FeatureAddStarInterval());
					goto IL_0602;
				case 13:
					if (((Cfg.Script.CActionTask)(this)).ATAttackDamage == null)
					{
						num = 11;
						break;
					}
					goto IL_02b9;
				case 18:
					((Cfg.Script.AT_NumericFormulaCalc)(((Cfg.Script.CActionTask)(this)).ATNumericFormulaCalc)).MergeFrom((Cfg.Script.AT_NumericFormulaCalc)(((Cfg.Script.CActionTask)(other)).ATNumericFormulaCalc));
					goto IL_051d;
				case 0:
					((Cfg.Script.AT_AddBoardStarByCharacterCount)(((Cfg.Script.CActionTask)(this)).ATAddBoardStarByCharacterCount)).MergeFrom((Cfg.Script.AT_AddBoardStarByCharacterCount)(((Cfg.Script.CActionTask)(other)).ATAddBoardStarByCharacterCount));
					goto IL_051d;
				case 24:
					((Cfg.Script.AT_AttackDamage)(((Cfg.Script.CActionTask)(this)).ATAttackDamage)).MergeFrom((Cfg.Script.AT_AttackDamage)(((Cfg.Script.CActionTask)(other)).ATAttackDamage));
					goto IL_051d;
				case 9:
					((Cfg.Script.AT_ForceUseAp)(((Cfg.Script.CActionTask)(this)).ATForceUseAp)).MergeFrom((Cfg.Script.AT_ForceUseAp)(((Cfg.Script.CActionTask)(other)).ATForceUseAp));
					goto IL_051d;
				case 8:
					((Cfg.Script.CActionTask)(this)).ATBattlePointVfx = (Cfg.Script.AT_BattlePointVfx)(new AT_BattlePointVfx());
					goto IL_021b;
				case 7:
					if (((Cfg.Script.CActionTask)(this)).ATRemoveBuff == null)
					{
						num = 16;
						break;
					}
					goto IL_016e;
				case 42:
					if (((Cfg.Script.CActionTask)(this)).ATChangeChessNumMultiple == null)
					{
						num = 22;
						break;
					}
					goto IL_045a;
				case 1:
					((Cfg.Script.AT_FirePointEvent)(((Cfg.Script.CActionTask)(this)).ATFirePointEvent)).MergeFrom((Cfg.Script.AT_FirePointEvent)(((Cfg.Script.CActionTask)(other)).ATFirePointEvent));
					goto IL_051d;
				case 30:
					((Cfg.Script.AT_FeatureAddStar)(((Cfg.Script.CActionTask)(this)).ATFeatureAddStar)).MergeFrom((Cfg.Script.AT_FeatureAddStar)(((Cfg.Script.CActionTask)(other)).ATFeatureAddStar));
					goto IL_051d;
				case 19:
					((Cfg.Script.AT_RemoveBuff)(((Cfg.Script.CActionTask)(this)).ATRemoveBuff)).MergeFrom((Cfg.Script.AT_RemoveBuff)(((Cfg.Script.CActionTask)(other)).ATRemoveBuff));
					goto IL_051d;
				case 45:
					((Cfg.Script.CActionTask)(this)).ATAddTeamHpByBoardStar = (Cfg.Script.AT_AddTeamHpByBoardStar)(new AT_AddTeamHpByBoardStar());
					goto IL_0490;
				case 27:
					((Cfg.Script.AT_BattlePointVfx)(((Cfg.Script.CActionTask)(this)).ATBattlePointVfx)).MergeFrom((Cfg.Script.AT_BattlePointVfx)(((Cfg.Script.CActionTask)(other)).ATBattlePointVfx));
					goto IL_051d;
				case 4:
					((Cfg.Script.CActionTask)(this)).ATForceUseAp = (Cfg.Script.AT_ForceUseAp)(new AT_ForceUseAp());
					goto IL_039a;
				case 20:
					((Cfg.Script.AT_ForceAddAp)(((Cfg.Script.CActionTask)(this)).ATForceAddAp)).MergeFrom((Cfg.Script.AT_ForceAddAp)(((Cfg.Script.CActionTask)(other)).ATForceAddAp));
					goto IL_051d;
				case 38:
					((Cfg.Script.CActionTask)(this)).ATFeatureAddStar = (Cfg.Script.AT_FeatureAddStar)(new AT_FeatureAddStar());
					goto IL_01cb;
				case 36:
					((Cfg.Script.CActionTask)(this)).ATChangeOldMemberSlot = (Cfg.Script.AT_ChangeOldMemberSlot)(new AT_ChangeOldMemberSlot());
					goto IL_07b4;
				case 3:
					{
						_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0602:
					num = 39;
					break;
					IL_07b4:
					num = 32;
					break;
					IL_05e2:
					num = 20;
					break;
					IL_039a:
					num = 9;
					break;
					IL_04e8:
					num = 5;
					break;
					IL_01c0:
					num = 34;
					break;
					IL_016e:
					num = 19;
					break;
					IL_01cb:
					num = 30;
					break;
					IL_021b:
					num = 27;
					break;
					IL_00da:
					num = 0;
					break;
					IL_0490:
					num = 44;
					break;
					IL_0667:
					num = 18;
					break;
					IL_045a:
					num = 12;
					break;
					IL_02b9:
					num = 24;
					break;
					IL_051d:
					num = 3;
					break;
					IL_067d:
					num = 1;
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
			uint num2 = default;
			AT_ForceAddAp aT_ForceAddAp = default;
			AT_FeatureAddStar aT_FeatureAddStar = default;
			AT_ForceUseAp aT_ForceUseAp = default;
			AT_FeatureAddStarInterval aT_FeatureAddStarInterval = default;
			AT_NumericFormulaCalc aT_NumericFormulaCalc = default;
			AT_FirePointEvent aT_FirePointEvent = default;
			AT_AttackDamage aT_AttackDamage = default;
			AT_BattlePointVfx aT_BattlePointVfx = default;
			AT_ChangeChessNumMultiple aT_ChangeChessNumMultiple = default;
			AT_AddStarBySpecialSlot aT_AddStarBySpecialSlot = default;
			AT_ChangeOldMemberSlot aT_ChangeOldMemberSlot = default;
			AT_AddBuff aT_AddBuff = default;
			AT_AddBoardStarByCharacterCount aT_AddBoardStarByCharacterCount = default;
			AT_AddTeamHpByBoardStar aT_AddTeamHpByBoardStar = default;
			AT_RemoveBuff aT_RemoveBuff = default;
			while (true)
			{
				int num = 48;
				while (true)
				{
					switch (num)
					{
					case 23:
						num = ((num2 == (uint)18) ? 10 : 28);
						continue;
					case 57:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(aT_ForceAddAp));
						((Cfg.Script.CActionTask)(this)).ATForceAddAp = (Cfg.Script.AT_ForceAddAp)(aT_ForceAddAp);
						break;
					case 64:
						num = ((num2 == (uint)34) ? 33 : 15);
						continue;
					default:
						num = ((num2 <= (uint)ExprUtility.Multiply((1449687789), (-2044524574))) ? 5 : 61);
						continue;
					case 44:
						((Cfg.Script.AT_FeatureAddStar)(aT_FeatureAddStar)).MergeFrom((Cfg.Script.AT_FeatureAddStar)(((Cfg.Script.CActionTask)(this)).ATFeatureAddStar));
						goto IL_0496;
					case 14:
						num = ((num2 > (uint)106) ? 8 : 6);
						continue;
					case 48:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 18;
						continue;
					case 54:
						aT_ForceUseAp = new AT_ForceUseAp();
						if (valueCase_ == (ValueOneofCase)7)
						{
							num = 11;
							continue;
						}
						goto IL_029d;
					case 51:
						aT_FeatureAddStarInterval = new AT_FeatureAddStarInterval();
						if (valueCase_ == (ValueOneofCase)(12))
						{
							num = 40;
							continue;
						}
						goto IL_0b6f;
					case 28:
						if (num2 == (uint)(26))
						{
							num = 59;
							continue;
						}
						goto IL_03ee;
					case 31:
						((Cfg.Script.AT_NumericFormulaCalc)(aT_NumericFormulaCalc)).MergeFrom((Cfg.Script.AT_NumericFormulaCalc)(((Cfg.Script.CActionTask)(this)).ATNumericFormulaCalc));
						goto IL_0952;
					case 17:
						((Cfg.Script.AT_FirePointEvent)(aT_FirePointEvent)).MergeFrom((Cfg.Script.AT_FirePointEvent)(((Cfg.Script.CActionTask)(this)).ATFirePointEvent));
						goto IL_0a64;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(aT_AttackDamage));
						((Cfg.Script.CActionTask)(this)).ATAttackDamage = (Cfg.Script.AT_AttackDamage)(aT_AttackDamage);
						break;
					case 66:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(aT_BattlePointVfx));
						((Cfg.Script.CActionTask)(this)).ATBattlePointVfx = (Cfg.Script.AT_BattlePointVfx)(aT_BattlePointVfx);
						break;
					case 5:
						num = ((num2 <= (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 13 : 46);
						continue;
					case 46:
						num = ((num2 <= (uint)ExprUtility.Add((-890109571), (890109613))) ? 64 : 25);
						continue;
					case 36:
						((Cfg.Script.AT_ForceAddAp)(aT_ForceAddAp)).MergeFrom((Cfg.Script.AT_ForceAddAp)(((Cfg.Script.CActionTask)(this)).ATForceAddAp));
						goto IL_0285;
					case 26:
						if (num2 == (uint)ExprUtility.Add((-2075063251), (2075063373)))
						{
							num = 67;
							continue;
						}
						goto IL_03ee;
					case 52:
						num = ((num2 <= (uint)(0x21E7AF9D ^ 568831959)) ? 43 : 16);
						continue;
					case 37:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(aT_FirePointEvent));
						((Cfg.Script.CActionTask)(this)).ATFirePointEvent = (Cfg.Script.AT_FirePointEvent)(aT_FirePointEvent);
						break;
					case 60:
						((Cfg.Script.AT_ChangeChessNumMultiple)(aT_ChangeChessNumMultiple)).MergeFrom((Cfg.Script.AT_ChangeChessNumMultiple)(((Cfg.Script.CActionTask)(this)).ATChangeChessNumMultiple));
						goto IL_0b3f;
					case 47:
						aT_AddStarBySpecialSlot = new AT_AddStarBySpecialSlot();
						if (valueCase_ == (ValueOneofCase)13)
						{
							num = 55;
							continue;
						}
						goto IL_020e;
					case 19:
						((Cfg.Script.AT_BattlePointVfx)(aT_BattlePointVfx)).MergeFrom((Cfg.Script.AT_BattlePointVfx)(((Cfg.Script.CActionTask)(this)).ATBattlePointVfx));
						goto IL_04f4;
					case 10:
						aT_NumericFormulaCalc = new AT_NumericFormulaCalc();
						if (valueCase_ == (ValueOneofCase)2)
						{
							num = 31;
							continue;
						}
						goto IL_0952;
					case 42:
						aT_ChangeChessNumMultiple = new AT_ChangeChessNumMultiple();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							num = 60;
							continue;
						}
						goto IL_0b3f;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(aT_ForceUseAp));
						((Cfg.Script.CActionTask)(this)).ATForceUseAp = (Cfg.Script.AT_ForceUseAp)(aT_ForceUseAp);
						break;
					case 38:
						((Cfg.Script.AT_ChangeOldMemberSlot)(aT_ChangeOldMemberSlot)).MergeFrom((Cfg.Script.AT_ChangeOldMemberSlot)(((Cfg.Script.CActionTask)(this)).ATChangeOldMemberSlot));
						goto IL_08f5;
					case 30:
						if (num2 != (uint)(0x21E7AF9D ^ 568831959))
						{
							goto IL_03ee;
						}
						num = 32;
						continue;
					case 49:
						((Cfg.Script.AT_AddBuff)(aT_AddBuff)).MergeFrom((Cfg.Script.AT_AddBuff)(((Cfg.Script.CActionTask)(this)).ATAddBuff));
						goto IL_0afb;
					case 15:
						if (num2 != (uint)ExprUtility.Add((-890109571), (890109613)))
						{
							goto IL_03ee;
						}
						num = 62;
						continue;
					case 43:
						num = ((num2 == (uint)66) ? 1 : 30);
						continue;
					case 32:
						aT_ChangeOldMemberSlot = new AT_ChangeOldMemberSlot();
						if (valueCase_ == (ValueOneofCase)9)
						{
							num = 38;
							continue;
						}
						goto IL_08f5;
					case 39:
						aT_AddBoardStarByCharacterCount = new AT_AddBoardStarByCharacterCount();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((1343776737), (-1343776723)))
						{
							num = 22;
							continue;
						}
						goto IL_0644;
					case 24:
						if (num2 == (uint)90)
						{
							num = 2;
							continue;
						}
						goto IL_03ee;
					case 25:
						num = ((num2 == (uint)(50)) ? 27 : 58);
						continue;
					case 6:
						num = ((num2 == (uint)98) ? 51 : 20);
						continue;
					case 4:
						((Cfg.Script.AT_AttackDamage)(aT_AttackDamage)).MergeFrom((Cfg.Script.AT_AttackDamage)(((Cfg.Script.CActionTask)(this)).ATAttackDamage));
						goto IL_03d6;
					case 2:
						aT_FeatureAddStar = new AT_FeatureAddStar();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1698596379), (-1555418321)))
						{
							num = 44;
							continue;
						}
						goto IL_0496;
					case 67:
						aT_AddTeamHpByBoardStar = new AT_AddTeamHpByBoardStar();
						if (valueCase_ == (ValueOneofCase)(0x7FE0CA88 ^ 2145438343))
						{
							num = 9;
							continue;
						}
						goto IL_0505;
					case 34:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(aT_NumericFormulaCalc));
						((Cfg.Script.CActionTask)(this)).ATNumericFormulaCalc = (Cfg.Script.AT_NumericFormulaCalc)(aT_NumericFormulaCalc);
						break;
					case 63:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(aT_FeatureAddStarInterval));
						((Cfg.Script.CActionTask)(this)).ATFeatureAddStarInterval = (Cfg.Script.AT_FeatureAddStarInterval)(aT_FeatureAddStarInterval);
						break;
					case 9:
						((Cfg.Script.AT_AddTeamHpByBoardStar)(aT_AddTeamHpByBoardStar)).MergeFrom((Cfg.Script.AT_AddTeamHpByBoardStar)(((Cfg.Script.CActionTask)(this)).ATAddTeamHpByBoardStar));
						goto IL_0505;
					case 53:
						aT_AttackDamage = new AT_AttackDamage();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-201418147), (201418157)))
						{
							num = 4;
							continue;
						}
						goto IL_03d6;
					case 21:
						((Cfg.Script.AT_RemoveBuff)(aT_RemoveBuff)).MergeFrom((Cfg.Script.AT_RemoveBuff)(((Cfg.Script.CActionTask)(this)).ATRemoveBuff));
						goto IL_0b33;
					case 16:
						num = ((num2 == (uint)82) ? 53 : 24);
						continue;
					case 45:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 40:
						((Cfg.Script.AT_FeatureAddStarInterval)(aT_FeatureAddStarInterval)).MergeFrom((Cfg.Script.AT_FeatureAddStarInterval)(((Cfg.Script.CActionTask)(this)).ATFeatureAddStarInterval));
						goto IL_0b6f;
					case 27:
						aT_BattlePointVfx = new AT_BattlePointVfx();
						if (valueCase_ == (ValueOneofCase)6)
						{
							num = 19;
							continue;
						}
						goto IL_04f4;
					case 56:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(aT_AddBuff));
						((Cfg.Script.CActionTask)(this)).ATAddBuff = (Cfg.Script.AT_AddBuff)(aT_AddBuff);
						break;
					case 61:
						num = ((num2 <= (uint)90) ? 52 : 14);
						continue;
					case 13:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 42 : 23);
						continue;
					case 58:
						if (num2 != (uint)(58))
						{
							goto IL_03ee;
						}
						num = 54;
						continue;
					case 59:
						aT_AddBuff = new AT_AddBuff();
						if (valueCase_ == (ValueOneofCase)3)
						{
							num = 49;
							continue;
						}
						goto IL_0afb;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(aT_AddBoardStarByCharacterCount));
						((Cfg.Script.CActionTask)(this)).ATAddBoardStarByCharacterCount = (Cfg.Script.AT_AddBoardStarByCharacterCount)(aT_AddBoardStarByCharacterCount);
						break;
					case 62:
						aT_RemoveBuff = new AT_RemoveBuff();
						if (valueCase_ == (ValueOneofCase)5)
						{
							num = 21;
							continue;
						}
						goto IL_0b33;
					case 41:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(aT_ChangeChessNumMultiple));
						((Cfg.Script.CActionTask)(this)).ATChangeChessNumMultiple = (Cfg.Script.AT_ChangeChessNumMultiple)(aT_ChangeChessNumMultiple);
						break;
					case 22:
						((Cfg.Script.AT_AddBoardStarByCharacterCount)(aT_AddBoardStarByCharacterCount)).MergeFrom((Cfg.Script.AT_AddBoardStarByCharacterCount)(((Cfg.Script.CActionTask)(this)).ATAddBoardStarByCharacterCount));
						goto IL_0644;
					case 33:
						aT_FirePointEvent = new AT_FirePointEvent();
						if (valueCase_ == (ValueOneofCase)(4))
						{
							num = 17;
							continue;
						}
						goto IL_0a64;
					case 65:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(aT_AddStarBySpecialSlot));
						((Cfg.Script.CActionTask)(this)).ATAddStarBySpecialSlot = (Cfg.Script.AT_AddStarBySpecialSlot)(aT_AddStarBySpecialSlot);
						break;
					case 35:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(aT_ChangeOldMemberSlot));
						((Cfg.Script.CActionTask)(this)).ATChangeOldMemberSlot = (Cfg.Script.AT_ChangeOldMemberSlot)(aT_ChangeOldMemberSlot);
						break;
					case 29:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(aT_AddTeamHpByBoardStar));
						((Cfg.Script.CActionTask)(this)).ATAddTeamHpByBoardStar = (Cfg.Script.AT_AddTeamHpByBoardStar)(aT_AddTeamHpByBoardStar);
						break;
					case 8:
						num = ((num2 != (uint)(114)) ? 26 : 39);
						continue;
					case 50:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(aT_RemoveBuff));
						((Cfg.Script.CActionTask)(this)).ATRemoveBuff = (Cfg.Script.AT_RemoveBuff)(aT_RemoveBuff);
						break;
					case 55:
						((Cfg.Script.AT_AddStarBySpecialSlot)(aT_AddStarBySpecialSlot)).MergeFrom((Cfg.Script.AT_AddStarBySpecialSlot)(((Cfg.Script.CActionTask)(this)).ATAddStarBySpecialSlot));
						goto IL_020e;
					case 20:
						if (num2 == (uint)106)
						{
							num = 47;
							continue;
						}
						goto IL_03ee;
					case 12:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(aT_FeatureAddStar));
						((Cfg.Script.CActionTask)(this)).ATFeatureAddStar = (Cfg.Script.AT_FeatureAddStar)(aT_FeatureAddStar);
						break;
					case 11:
						((Cfg.Script.AT_ForceUseAp)(aT_ForceUseAp)).MergeFrom((Cfg.Script.AT_ForceUseAp)(((Cfg.Script.CActionTask)(this)).ATForceUseAp));
						goto IL_029d;
					case 1:
						{
							aT_ForceAddAp = new AT_ForceAddAp();
							if (valueCase_ == (ValueOneofCase)8)
							{
								num = 36;
								continue;
							}
							goto IL_0285;
						}
						IL_020e:
						num = 65;
						continue;
						IL_0b3f:
						num = 41;
						continue;
						IL_029d:
						num = 0;
						continue;
						IL_0285:
						num = 57;
						continue;
						IL_0b33:
						num = 50;
						continue;
						IL_0505:
						num = 29;
						continue;
						IL_03d6:
						num = 7;
						continue;
						IL_0a64:
						num = 37;
						continue;
						IL_0644:
						num = 3;
						continue;
						IL_0952:
						num = 34;
						continue;
						IL_03ee:
						num = 45;
						continue;
						IL_0afb:
						num = 56;
						continue;
						IL_08f5:
						num = 35;
						continue;
						IL_0496:
						num = 12;
						continue;
						IL_0b6f:
						num = 63;
						continue;
						IL_04f4:
						num = 66;
						continue;
					}
					break;
				}
			}
		}
	}
}
