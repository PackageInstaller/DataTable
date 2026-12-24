namespace Cfg.Coach
{
	public sealed class CoachEvaluationPrivilegeBase : IMessage<CoachEvaluationPrivilegeBase>, IMessage, IEquatable<CoachEvaluationPrivilegeBase>, IDeepCloneable<CoachEvaluationPrivilegeBase>, IBufferMessage
	{
		public enum ValueOneofCase
		{
			None = 0,
			InstantModeChallengeCountIncrease = 9,
			ProtocolCardExpGainBoost = 8,
			InsightCardPrivilegeBagUnlocked = 6,
			QuickChallengeTimeReduction = 10,
			PhysicalRecoverSpeed = 1,
			FanBadgeExpBoost = 4,
			ProtocolCardSkillExclusiveEnergyLimit = 11,
			GloryMemoryTeamSlotLimitIncrease = 5,
			PhysicalMaxLimit = 2,
			AffectionGainBoost = 7,
			SupplyDeliveryLimitIncrease = 3
		}

		private static readonly MessageParser<CoachEvaluationPrivilegeBase> _parser = new MessageParser<CoachEvaluationPrivilegeBase>(() => new CoachEvaluationPrivilegeBase());

		private UnknownFieldSet _unknownFields;

		public const int InstantModeChallengeCountIncreaseFieldNumber = 9;

		public const int ProtocolCardExpGainBoostFieldNumber = 8;

		public const int InsightCardPrivilegeBagUnlockedFieldNumber = 6;

		public const int QuickChallengeTimeReductionFieldNumber = 10;

		public const int PhysicalRecoverSpeedFieldNumber = 1;

		public const int FanBadgeExpBoostFieldNumber = 4;

		public const int ProtocolCardSkillExclusiveEnergyLimitFieldNumber = 11;

		public const int GloryMemoryTeamSlotLimitIncreaseFieldNumber = 5;

		public const int PhysicalMaxLimitFieldNumber = 2;

		public const int AffectionGainBoostFieldNumber = 7;

		public const int SupplyDeliveryLimitIncreaseFieldNumber = 3;

		private object value_;

		private ValueOneofCase valueCase_;

		[DebuggerNonUserCode]
		public static MessageParser<CoachEvaluationPrivilegeBase> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCoachReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Coach.CoachEvaluationPrivilegeBase.Descriptor;

		[DebuggerNonUserCode]
		public InstantModeChallengeCountIncrease InstantModeChallengeCountIncrease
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
						return (InstantModeChallengeCountIncrease)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase3 = default;
				CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase = default;
				int num2 = default;
				while (true)
				{
					CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase2;
					int num3;
					switch (num)
					{
					case 2:
						coachEvaluationPrivilegeBase2 = coachEvaluationPrivilegeBase3;
						num3 = 0;
						goto IL_005b;
					case 1:
						coachEvaluationPrivilegeBase2 = coachEvaluationPrivilegeBase3;
						num3 = 9;
						goto IL_005b;
					case 0:
						{
							coachEvaluationPrivilegeBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						coachEvaluationPrivilegeBase = coachEvaluationPrivilegeBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						coachEvaluationPrivilegeBase3 = this;
						num = 1;
					}
					else
					{
						coachEvaluationPrivilegeBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ProtocolCardExpGainBoost ProtocolCardExpGainBoost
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
						return (ProtocolCardExpGainBoost)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase3 = default;
				CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase = default;
				int num2 = default;
				while (true)
				{
					CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase2;
					int num3;
					switch (num)
					{
					case 2:
						coachEvaluationPrivilegeBase2 = coachEvaluationPrivilegeBase3;
						num3 = 8;
						goto IL_005b;
					case 0:
						coachEvaluationPrivilegeBase2 = coachEvaluationPrivilegeBase3;
						num3 = 0;
						goto IL_005b;
					case 3:
						{
							coachEvaluationPrivilegeBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						coachEvaluationPrivilegeBase = coachEvaluationPrivilegeBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						coachEvaluationPrivilegeBase3 = this;
						num = 2;
					}
					else
					{
						coachEvaluationPrivilegeBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public InsightCardPrivilegeBagUnlocked InsightCardPrivilegeBagUnlocked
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
						return (InsightCardPrivilegeBagUnlocked)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase3 = default;
				CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase = default;
				int num2 = default;
				while (true)
				{
					CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase2;
					int num3;
					switch (num)
					{
					case 0:
						coachEvaluationPrivilegeBase2 = coachEvaluationPrivilegeBase3;
						num3 = 6;
						goto IL_005b;
					case 2:
						coachEvaluationPrivilegeBase2 = coachEvaluationPrivilegeBase3;
						num3 = 0;
						goto IL_005b;
					case 3:
						{
							coachEvaluationPrivilegeBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						coachEvaluationPrivilegeBase = coachEvaluationPrivilegeBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						coachEvaluationPrivilegeBase3 = this;
						num = 0;
					}
					else
					{
						coachEvaluationPrivilegeBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public QuickChallengeTimeReduction QuickChallengeTimeReduction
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
						return (QuickChallengeTimeReduction)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase3 = default;
				CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase = default;
				int num2 = default;
				while (true)
				{
					CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase2;
					int num3;
					switch (num)
					{
					case 1:
						coachEvaluationPrivilegeBase2 = coachEvaluationPrivilegeBase3;
						num3 = 0;
						goto IL_006a;
					case 2:
						coachEvaluationPrivilegeBase2 = coachEvaluationPrivilegeBase3;
						num3 = ExprUtility.Add((-201418147), (201418157));
						goto IL_006a;
					case 0:
						{
							coachEvaluationPrivilegeBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						coachEvaluationPrivilegeBase = coachEvaluationPrivilegeBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						coachEvaluationPrivilegeBase3 = this;
						num = 2;
					}
					else
					{
						coachEvaluationPrivilegeBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public PhysicalRecoverSpeed PhysicalRecoverSpeed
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
						return (PhysicalRecoverSpeed)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase3 = default;
				CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase = default;
				int num2 = default;
				while (true)
				{
					CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase2;
					int num3;
					switch (num)
					{
					case 1:
						coachEvaluationPrivilegeBase2 = coachEvaluationPrivilegeBase3;
						num3 = 1;
						goto IL_0061;
					case 3:
						coachEvaluationPrivilegeBase2 = coachEvaluationPrivilegeBase3;
						num3 = 0;
						goto IL_0061;
					case 0:
						{
							coachEvaluationPrivilegeBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						coachEvaluationPrivilegeBase = coachEvaluationPrivilegeBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						coachEvaluationPrivilegeBase3 = this;
						num = 1;
					}
					else
					{
						coachEvaluationPrivilegeBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public FanBadgeExpBoost FanBadgeExpBoost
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
						return (FanBadgeExpBoost)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase3 = default;
				CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase = default;
				int num2 = default;
				while (true)
				{
					CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase2;
					int num3;
					switch (num)
					{
					case 2:
						coachEvaluationPrivilegeBase2 = coachEvaluationPrivilegeBase3;
						num3 = 4;
						goto IL_0061;
					case 3:
						coachEvaluationPrivilegeBase2 = coachEvaluationPrivilegeBase3;
						num3 = 0;
						goto IL_0061;
					case 1:
						{
							coachEvaluationPrivilegeBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						coachEvaluationPrivilegeBase = coachEvaluationPrivilegeBase2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						coachEvaluationPrivilegeBase3 = this;
						num = 2;
					}
					else
					{
						coachEvaluationPrivilegeBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ProtocolCardSkillExclusiveEnergyLimit ProtocolCardSkillExclusiveEnergyLimit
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
						return (ProtocolCardSkillExclusiveEnergyLimit)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase3 = default;
				CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase = default;
				int num2 = default;
				while (true)
				{
					CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase2;
					int num3;
					switch (num)
					{
					case 3:
						coachEvaluationPrivilegeBase2 = coachEvaluationPrivilegeBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 2:
						coachEvaluationPrivilegeBase2 = coachEvaluationPrivilegeBase3;
						num3 = 11;
						goto IL_006a;
					case 1:
						{
							coachEvaluationPrivilegeBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						coachEvaluationPrivilegeBase = coachEvaluationPrivilegeBase2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						coachEvaluationPrivilegeBase3 = this;
						num = 2;
					}
					else
					{
						coachEvaluationPrivilegeBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public GloryMemoryTeamSlotLimitIncrease GloryMemoryTeamSlotLimitIncrease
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
						return (GloryMemoryTeamSlotLimitIncrease)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase3 = default;
				CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase = default;
				int num2 = default;
				while (true)
				{
					CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase2;
					int num3;
					switch (num)
					{
					case 0:
						coachEvaluationPrivilegeBase2 = coachEvaluationPrivilegeBase3;
						num3 = 5;
						goto IL_0064;
					case 2:
						coachEvaluationPrivilegeBase2 = coachEvaluationPrivilegeBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 3:
						{
							coachEvaluationPrivilegeBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						coachEvaluationPrivilegeBase = coachEvaluationPrivilegeBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						coachEvaluationPrivilegeBase3 = this;
						num = 0;
					}
					else
					{
						coachEvaluationPrivilegeBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public PhysicalMaxLimit PhysicalMaxLimit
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
						return (PhysicalMaxLimit)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase3 = default;
				CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase = default;
				int num2 = default;
				while (true)
				{
					CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase2;
					int num3;
					switch (num)
					{
					case 3:
						coachEvaluationPrivilegeBase2 = coachEvaluationPrivilegeBase3;
						num3 = 2;
						goto IL_0064;
					case 2:
						coachEvaluationPrivilegeBase2 = coachEvaluationPrivilegeBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 0:
						{
							coachEvaluationPrivilegeBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						coachEvaluationPrivilegeBase = coachEvaluationPrivilegeBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						coachEvaluationPrivilegeBase3 = this;
						num = 3;
					}
					else
					{
						coachEvaluationPrivilegeBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public AffectionGainBoost AffectionGainBoost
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
						return (AffectionGainBoost)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase3 = default;
				CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase = default;
				int num2 = default;
				while (true)
				{
					CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase2;
					int num3;
					switch (num)
					{
					case 1:
						coachEvaluationPrivilegeBase2 = coachEvaluationPrivilegeBase3;
						num3 = 7;
						goto IL_005b;
					case 3:
						coachEvaluationPrivilegeBase2 = coachEvaluationPrivilegeBase3;
						num3 = 0;
						goto IL_005b;
					case 2:
						{
							coachEvaluationPrivilegeBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						coachEvaluationPrivilegeBase = coachEvaluationPrivilegeBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						coachEvaluationPrivilegeBase3 = this;
						num = 1;
					}
					else
					{
						coachEvaluationPrivilegeBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public SupplyDeliveryLimitIncrease SupplyDeliveryLimitIncrease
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
						return (SupplyDeliveryLimitIncrease)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase3 = default;
				CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase = default;
				int num2 = default;
				while (true)
				{
					CoachEvaluationPrivilegeBase coachEvaluationPrivilegeBase2;
					int num3;
					switch (num)
					{
					case 2:
						coachEvaluationPrivilegeBase2 = coachEvaluationPrivilegeBase3;
						num3 = 3;
						goto IL_005b;
					case 3:
						coachEvaluationPrivilegeBase2 = coachEvaluationPrivilegeBase3;
						num3 = 0;
						goto IL_005b;
					case 1:
						{
							coachEvaluationPrivilegeBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						coachEvaluationPrivilegeBase = coachEvaluationPrivilegeBase2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						coachEvaluationPrivilegeBase3 = this;
						num = 2;
					}
					else
					{
						coachEvaluationPrivilegeBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ValueOneofCase ValueCase => valueCase_;

		[DebuggerNonUserCode]
		public CoachEvaluationPrivilegeBase()
		{
		}

		[DebuggerNonUserCode]
		public CoachEvaluationPrivilegeBase(CoachEvaluationPrivilegeBase other)
		{
			int num = 11;
			while (true)
			{
				switch (num)
				{
				case 8:
					((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).FanBadgeExpBoost = (Cfg.Coach.FanBadgeExpBoost)(((Cfg.Coach.FanBadgeExpBoost)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).FanBadgeExpBoost)).Clone());
					goto IL_0283;
				case 0:
					((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).PhysicalRecoverSpeed = (Cfg.Coach.PhysicalRecoverSpeed)(((Cfg.Coach.PhysicalRecoverSpeed)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).PhysicalRecoverSpeed)).Clone());
					goto IL_0283;
				case 10:
					((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).GloryMemoryTeamSlotLimitIncrease = (Cfg.Coach.GloryMemoryTeamSlotLimitIncrease)(((Cfg.Coach.GloryMemoryTeamSlotLimitIncrease)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).GloryMemoryTeamSlotLimitIncrease)).Clone());
					goto IL_0283;
				default:
				{
					this..ctor();
					ValueOneofCase valueOneofCase = ((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).ValueCase;
					switch (valueOneofCase - (1))
					{
					case ValueOneofCase.PhysicalMaxLimit:
						num = 4;
						goto end_IL_0007;
					case ValueOneofCase.QuickChallengeTimeReduction:
						num = 7;
						goto end_IL_0007;
					case ValueOneofCase.ProtocolCardExpGainBoost:
						num = 2;
						goto end_IL_0007;
					case ValueOneofCase.FanBadgeExpBoost:
						num = 10;
						goto end_IL_0007;
					case ValueOneofCase.AffectionGainBoost:
						num = 5;
						goto end_IL_0007;
					case ValueOneofCase.InstantModeChallengeCountIncrease:
						num = 3;
						goto end_IL_0007;
					case ValueOneofCase.PhysicalRecoverSpeed:
						num = 12;
						goto end_IL_0007;
					case ValueOneofCase.SupplyDeliveryLimitIncrease:
						num = 8;
						goto end_IL_0007;
					case ValueOneofCase.None:
						num = 0;
						goto end_IL_0007;
					case ValueOneofCase.InsightCardPrivilegeBagUnlocked:
						num = 6;
						goto end_IL_0007;
					case ValueOneofCase.GloryMemoryTeamSlotLimitIncrease:
						num = 1;
						goto end_IL_0007;
					}
					goto IL_0283;
				}
				case 2:
					((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).InstantModeChallengeCountIncrease = (Cfg.Coach.InstantModeChallengeCountIncrease)(((Cfg.Coach.InstantModeChallengeCountIncrease)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).InstantModeChallengeCountIncrease)).Clone());
					goto IL_0283;
				case 4:
					((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).SupplyDeliveryLimitIncrease = (Cfg.Coach.SupplyDeliveryLimitIncrease)(((Cfg.Coach.SupplyDeliveryLimitIncrease)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).SupplyDeliveryLimitIncrease)).Clone());
					goto IL_0283;
				case 1:
					((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).InsightCardPrivilegeBagUnlocked = (Cfg.Coach.InsightCardPrivilegeBagUnlocked)(((Cfg.Coach.InsightCardPrivilegeBagUnlocked)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).InsightCardPrivilegeBagUnlocked)).Clone());
					goto IL_0283;
				case 6:
					((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).AffectionGainBoost = (Cfg.Coach.AffectionGainBoost)(((Cfg.Coach.AffectionGainBoost)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).AffectionGainBoost)).Clone());
					goto IL_0283;
				case 7:
					((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).ProtocolCardSkillExclusiveEnergyLimit = (Cfg.Coach.ProtocolCardSkillExclusiveEnergyLimit)(((Cfg.Coach.ProtocolCardSkillExclusiveEnergyLimit)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).ProtocolCardSkillExclusiveEnergyLimit)).Clone());
					goto IL_0283;
				case 12:
					((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).PhysicalMaxLimit = (Cfg.Coach.PhysicalMaxLimit)(((Cfg.Coach.PhysicalMaxLimit)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).PhysicalMaxLimit)).Clone());
					goto IL_0283;
				case 3:
					((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).QuickChallengeTimeReduction = (Cfg.Coach.QuickChallengeTimeReduction)(((Cfg.Coach.QuickChallengeTimeReduction)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).QuickChallengeTimeReduction)).Clone());
					goto IL_0283;
				case 5:
					((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).ProtocolCardExpGainBoost = (Cfg.Coach.ProtocolCardExpGainBoost)(((Cfg.Coach.ProtocolCardExpGainBoost)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).ProtocolCardExpGainBoost)).Clone());
					goto IL_0283;
				case 9:
					{
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0283:
					num = 9;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public CoachEvaluationPrivilegeBase Clone()
		{
			return new CoachEvaluationPrivilegeBase(this);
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
			return ((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).Equals((Cfg.Coach.CoachEvaluationPrivilegeBase)(other as CoachEvaluationPrivilegeBase));
		}

		[DebuggerNonUserCode]
		public bool Equals(CoachEvaluationPrivilegeBase other)
		{
			int num = ((other != null) ? 3 : 19);
			while (true)
			{
				switch (num)
				{
				case 10:
					num = ((!object.Equals(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).QuickChallengeTimeReduction, ((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).QuickChallengeTimeReduction)) ? 22 : 4);
					break;
				case 12:
					return (byte)(0) != 0;
				case 9:
					num = ((!object.Equals(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).ProtocolCardSkillExclusiveEnergyLimit, ((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).ProtocolCardSkillExclusiveEnergyLimit)) ? 25 : 21);
					break;
				case 11:
					num = (object.Equals(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).PhysicalMaxLimit, ((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).PhysicalMaxLimit) ? 26 : 1);
					break;
				case 23:
					return (byte)(0) != 0;
				case 3:
					num = ((other == this) ? 27 : 17);
					break;
				case 27:
					return (byte)(1) != 0;
				case 14:
					num = (object.Equals(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).FanBadgeExpBoost, ((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).FanBadgeExpBoost) ? 9 : 12);
					break;
				case 5:
					num = ((((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).ValueCase == ((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).ValueCase) ? 0 : 20);
					break;
				case 7:
					return (byte)(0) != 0;
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((!object.Equals(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).ProtocolCardExpGainBoost, ((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).ProtocolCardExpGainBoost)) ? 18 : 13);
					break;
				case 17:
					num = ((!object.Equals(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).InstantModeChallengeCountIncrease, ((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).InstantModeChallengeCountIncrease)) ? 2 : 8);
					break;
				case 20:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 26:
					num = ((!object.Equals(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).AffectionGainBoost, ((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).AffectionGainBoost)) ? 6 : 24);
					break;
				case 15:
					return (byte)(0) != 0;
				case 13:
					num = (object.Equals(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).InsightCardPrivilegeBagUnlocked, ((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).InsightCardPrivilegeBagUnlocked) ? 10 : 16);
					break;
				case 21:
					num = (object.Equals(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).GloryMemoryTeamSlotLimitIncrease, ((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).GloryMemoryTeamSlotLimitIncrease) ? 11 : 15);
					break;
				case 6:
					return (byte)(0) != 0;
				case 18:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 25:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 22:
					return (byte)(0) != 0;
				case 24:
					num = ((!object.Equals(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).SupplyDeliveryLimitIncrease, ((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).SupplyDeliveryLimitIncrease)) ? 7 : 5);
					break;
				case 4:
					num = (object.Equals(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).PhysicalRecoverSpeed, ((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).PhysicalRecoverSpeed) ? 14 : 23);
					break;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 13;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= ((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).PhysicalMaxLimit.GetHashCode();
					goto IL_0099;
				case 7:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 18;
						continue;
					}
					goto IL_016f;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).InstantModeChallengeCountIncrease.GetHashCode()));
					goto IL_02ee;
				case 11:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 20;
						continue;
					}
					goto IL_02d1;
				case 10:
					num2 ^= ((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).AffectionGainBoost.GetHashCode();
					goto IL_0299;
				case 5:
					num2 = ExprUtility.Xor((num2), ((int)valueCase_));
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (valueCase_ == (ValueOneofCase)9)
					{
						num = 6;
						continue;
					}
					goto IL_02ee;
				case 9:
					num2 ^= ((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).QuickChallengeTimeReduction.GetHashCode();
					goto IL_02f9;
				case 16:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 2;
						continue;
					}
					goto IL_0099;
				case 15:
					if (valueCase_ == (ValueOneofCase)5)
					{
						num = 17;
						continue;
					}
					goto IL_0350;
				case 12:
					if (valueCase_ == (ValueOneofCase)8)
					{
						num = 22;
						continue;
					}
					goto IL_00c5;
				case 1:
					if (valueCase_ == (ValueOneofCase)(10))
					{
						num = 9;
						continue;
					}
					goto IL_02f9;
				case 20:
					num2 = ExprUtility.Xor((num2), (((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).SupplyDeliveryLimitIncrease.GetHashCode()));
					goto IL_02d1;
				case 14:
					num2 ^= ((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).InsightCardPrivilegeBagUnlocked.GetHashCode();
					goto IL_035b;
				case 3:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 21;
						continue;
					}
					goto IL_031a;
				case 19:
					if (valueCase_ == (ValueOneofCase)(4))
					{
						num = 8;
						continue;
					}
					goto IL_037e;
				case 21:
					num2 ^= ((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).ProtocolCardSkillExclusiveEnergyLimit.GetHashCode();
					goto IL_031a;
				case 0:
					if (valueCase_ == (ValueOneofCase)7)
					{
						num = 10;
						continue;
					}
					goto IL_0299;
				case 8:
					num2 ^= ((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).FanBadgeExpBoost.GetHashCode();
					goto IL_037e;
				case 18:
					num2 ^= ((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).PhysicalRecoverSpeed.GetHashCode();
					goto IL_016f;
				case 17:
					num2 ^= ((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).GloryMemoryTeamSlotLimitIncrease.GetHashCode();
					goto IL_0350;
				case 22:
					num2 ^= ((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).ProtocolCardExpGainBoost.GetHashCode();
					goto IL_00c5;
				case 23:
					{
						if (valueCase_ == (ValueOneofCase)6)
						{
							num = 14;
							continue;
						}
						goto IL_035b;
					}
					IL_0299:
					num = 11;
					continue;
					IL_0099:
					num = 0;
					continue;
					IL_037e:
					num = 3;
					continue;
					IL_02d1:
					num = 5;
					continue;
					IL_031a:
					num = 15;
					continue;
					IL_035b:
					num = 1;
					continue;
					IL_02ee:
					num = 12;
					continue;
					IL_00c5:
					num = 23;
					continue;
					IL_0350:
					num = 16;
					continue;
					IL_02f9:
					num = 7;
					continue;
					IL_016f:
					num = 19;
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
						goto __obf_state_1342_default;
			__obf_state_1342_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)90)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).ProtocolCardSkillExclusiveEnergyLimit));
				goto IL_01d4;
			__obf_state_1342_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)66)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).ProtocolCardExpGainBoost));
				goto IL_0298;
			__obf_state_1342_16:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
				{
					goto __obf_state_1342_10;
				}
				goto IL_0071;
			__obf_state_1342_4:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-201418147), (201418157)))
				{
					goto __obf_state_1342_8;
				}
				goto IL_01df;
			__obf_state_1342_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).PhysicalMaxLimit));
				goto IL_031d;
			__obf_state_1342_12:
				if (_unknownFields != null)
				{
					goto __obf_state_1342_20;
				}
				return;
			__obf_state_1342_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).PhysicalRecoverSpeed));
				goto IL_0248;
			__obf_state_1342_2:
				if (valueCase_ == (ValueOneofCase)3)
				{
					goto __obf_state_1342_9;
				}
				goto IL_01ea;
			__obf_state_1342_13:
				if (valueCase_ == (ValueOneofCase)6)
				{
					goto __obf_state_1342_22;
				}
				goto IL_012d;
			__obf_state_1342_3:
				if (valueCase_ == (ValueOneofCase)7)
				{
					goto __obf_state_1342_18;
				}
				goto IL_036f;
			__obf_state_1342_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-890109571), (890109613)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).GloryMemoryTeamSlotLimitIncrease));
				goto IL_0170;
			__obf_state_1342_14:
				if (valueCase_ == (ValueOneofCase)5)
				{
					goto __obf_state_1342_6;
				}
				goto IL_0170;
			__obf_state_1342_15:
				if (valueCase_ == (ValueOneofCase)8)
				{
					goto __obf_state_1342_11;
				}
				goto IL_0298;
			__obf_state_1342_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)82)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).QuickChallengeTimeReduction));
				goto IL_01df;
			__obf_state_1342_1:
				if (valueCase_ == (ValueOneofCase)9)
				{
					goto __obf_state_1342_0;
				}
				goto IL_00cf;
			__obf_state_1342_20:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1342_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x21E7AF9D ^ 568831959))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).InstantModeChallengeCountIncrease));
				goto IL_00cf;
			__obf_state_1342_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).InsightCardPrivilegeBagUnlocked));
				goto IL_012d;
			__obf_state_1342_default:
				if (valueCase_ == (ValueOneofCase)(1))
				{
					goto __obf_state_1342_5;
				}
				goto IL_0248;
			__obf_state_1342_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(58))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).AffectionGainBoost));
				goto IL_036f;
			__obf_state_1342_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).FanBadgeExpBoost));
				goto IL_0071;
			__obf_state_1342_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).SupplyDeliveryLimitIncrease));
				goto IL_01ea;
			__obf_state_1342_19:
				if (valueCase_ == (ValueOneofCase)2)
				{
					goto __obf_state_1342_17;
				}
				goto IL_031d;
			__obf_state_1342_23:
				{
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						goto __obf_state_1342_21;
					}
					goto IL_01d4;
				}
			IL_031d:
				goto __obf_state_1342_2;
			IL_00cf:
				goto __obf_state_1342_4;
			IL_01df:
				goto __obf_state_1342_23;
			IL_0170:
				goto __obf_state_1342_13;
			IL_01d4:
				goto __obf_state_1342_12;
			IL_036f:
				goto __obf_state_1342_15;
			IL_0071:
				goto __obf_state_1342_14;
			IL_012d:
				goto __obf_state_1342_3;
			IL_01ea:
				goto __obf_state_1342_16;
			IL_0248:
				goto __obf_state_1342_19;
			IL_0298:
				goto __obf_state_1342_1;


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
				case 14:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).SupplyDeliveryLimitIncrease))));
					goto IL_013a;
				case 17:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).PhysicalRecoverSpeed))));
					goto IL_0104;
				case 6:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 1;
						continue;
					}
					goto IL_037e;
				case 12:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).ProtocolCardExpGainBoost))));
					goto IL_03d1;
				default:
					num2 = 0;
					if (valueCase_ == (ValueOneofCase)9)
					{
						num = 5;
						continue;
					}
					goto IL_0223;
				case 7:
					if (_unknownFields != null)
					{
						num = 20;
						continue;
					}
					break;
				case 9:
					if (valueCase_ == (ValueOneofCase)(11))
					{
						num = 3;
						continue;
					}
					goto IL_03c6;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).InsightCardPrivilegeBagUnlocked))));
					goto IL_0071;
				case 23:
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 17;
						continue;
					}
					goto IL_0104;
				case 15:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).AffectionGainBoost));
					goto IL_02e7;
				case 2:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 14;
						continue;
					}
					goto IL_013a;
				case 20:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).ProtocolCardSkillExclusiveEnergyLimit))));
					goto IL_03c6;
				case 19:
					if (valueCase_ == (ValueOneofCase)8)
					{
						num = 12;
						continue;
					}
					goto IL_03d1;
				case 11:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 4;
						continue;
					}
					goto IL_0071;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).PhysicalMaxLimit));
					goto IL_037e;
				case 21:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).GloryMemoryTeamSlotLimitIncrease))));
					goto IL_010f;
				case 8:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).QuickChallengeTimeReduction))));
					goto IL_0447;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).InstantModeChallengeCountIncrease));
					goto IL_0223;
				case 16:
					if (valueCase_ == (ValueOneofCase)(4))
					{
						num = 22;
						continue;
					}
					goto IL_0419;
				case 22:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).FanBadgeExpBoost));
					goto IL_0419;
				case 18:
					if (valueCase_ == (ValueOneofCase)(10))
					{
						num = 8;
						continue;
					}
					goto IL_0447;
				case 0:
					if (valueCase_ == (ValueOneofCase)7)
					{
						num = 15;
						continue;
					}
					goto IL_02e7;
				case 13:
					{
						if (valueCase_ == (ValueOneofCase)5)
						{
							num = 21;
							continue;
						}
						goto IL_010f;
					}
					IL_0223:
					num = 19;
					continue;
					IL_0419:
					num = 9;
					continue;
					IL_0447:
					num = 23;
					continue;
					IL_010f:
					num = 6;
					continue;
					IL_03d1:
					num = 11;
					continue;
					IL_013a:
					num = 7;
					continue;
					IL_02e7:
					num = 2;
					continue;
					IL_037e:
					num = 0;
					continue;
					IL_0071:
					num = 18;
					continue;
					IL_03c6:
					num = 13;
					continue;
					IL_0104:
					num = 16;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CoachEvaluationPrivilegeBase other)
		{
			if (other == null)
			{
				return;
			}
			int num = 11;
			while (true)
			{
				switch (num)
				{
				case 26:
					if (((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).ProtocolCardExpGainBoost == null)
					{
						num = 25;
						break;
					}
					goto IL_0393;
				case 10:
					if (((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).PhysicalMaxLimit == null)
					{
						num = 8;
						break;
					}
					goto IL_04c9;
				case 29:
					((Cfg.Coach.InsightCardPrivilegeBagUnlocked)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).InsightCardPrivilegeBagUnlocked)).MergeFrom((Cfg.Coach.InsightCardPrivilegeBagUnlocked)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).InsightCardPrivilegeBagUnlocked));
					goto IL_0165;
				case 14:
					((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).InstantModeChallengeCountIncrease = (Cfg.Coach.InstantModeChallengeCountIncrease)(new InstantModeChallengeCountIncrease());
					goto IL_0238;
				case 17:
					((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).PhysicalRecoverSpeed = (Cfg.Coach.PhysicalRecoverSpeed)(new PhysicalRecoverSpeed());
					goto IL_0498;
				case 28:
					((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).FanBadgeExpBoost = (Cfg.Coach.FanBadgeExpBoost)(new FanBadgeExpBoost());
					goto IL_053e;
				case 34:
					((Cfg.Coach.PhysicalMaxLimit)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).PhysicalMaxLimit)).MergeFrom((Cfg.Coach.PhysicalMaxLimit)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).PhysicalMaxLimit));
					goto IL_0165;
				default:
				{
					ValueOneofCase valueOneofCase = ((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).ValueCase;
					switch (valueOneofCase - (1))
					{
					case ValueOneofCase.AffectionGainBoost:
						num = 26;
						goto end_IL_000c;
					case ValueOneofCase.None:
						num = 2;
						goto end_IL_000c;
					case ValueOneofCase.QuickChallengeTimeReduction:
						num = 6;
						goto end_IL_000c;
					case ValueOneofCase.FanBadgeExpBoost:
						num = 13;
						goto end_IL_000c;
					case ValueOneofCase.PhysicalMaxLimit:
						num = 7;
						goto end_IL_000c;
					case ValueOneofCase.GloryMemoryTeamSlotLimitIncrease:
						num = 9;
						goto end_IL_000c;
					case ValueOneofCase.SupplyDeliveryLimitIncrease:
						num = 16;
						goto end_IL_000c;
					case ValueOneofCase.InsightCardPrivilegeBagUnlocked:
						num = 3;
						goto end_IL_000c;
					case ValueOneofCase.PhysicalRecoverSpeed:
						num = 10;
						goto end_IL_000c;
					case ValueOneofCase.InstantModeChallengeCountIncrease:
						num = 1;
						goto end_IL_000c;
					case ValueOneofCase.ProtocolCardExpGainBoost:
						num = 30;
						goto end_IL_000c;
					}
					goto IL_0165;
				}
				case 25:
					((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).ProtocolCardExpGainBoost = (Cfg.Coach.ProtocolCardExpGainBoost)(new ProtocolCardExpGainBoost());
					goto IL_0393;
				case 12:
					((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).AffectionGainBoost = (Cfg.Coach.AffectionGainBoost)(new AffectionGainBoost());
					goto IL_015a;
				case 2:
					if (((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).PhysicalRecoverSpeed == null)
					{
						num = 17;
						break;
					}
					goto IL_0498;
				case 27:
					((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).QuickChallengeTimeReduction = (Cfg.Coach.QuickChallengeTimeReduction)(new QuickChallengeTimeReduction());
					goto IL_00a2;
				case 21:
					((Cfg.Coach.AffectionGainBoost)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).AffectionGainBoost)).MergeFrom((Cfg.Coach.AffectionGainBoost)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).AffectionGainBoost));
					goto IL_0165;
				case 20:
					((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).InsightCardPrivilegeBagUnlocked = (Cfg.Coach.InsightCardPrivilegeBagUnlocked)(new InsightCardPrivilegeBagUnlocked());
					goto IL_02aa;
				case 23:
					((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).SupplyDeliveryLimitIncrease = (Cfg.Coach.SupplyDeliveryLimitIncrease)(new SupplyDeliveryLimitIncrease());
					goto IL_00b8;
				case 18:
					((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).GloryMemoryTeamSlotLimitIncrease = (Cfg.Coach.GloryMemoryTeamSlotLimitIncrease)(new GloryMemoryTeamSlotLimitIncrease());
					goto IL_0554;
				case 30:
					if (((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).InstantModeChallengeCountIncrease == null)
					{
						num = 14;
						break;
					}
					goto IL_0238;
				case 8:
					((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).PhysicalMaxLimit = (Cfg.Coach.PhysicalMaxLimit)(new PhysicalMaxLimit());
					goto IL_04c9;
				case 33:
					((Cfg.Coach.SupplyDeliveryLimitIncrease)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).SupplyDeliveryLimitIncrease)).MergeFrom((Cfg.Coach.SupplyDeliveryLimitIncrease)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).SupplyDeliveryLimitIncrease));
					goto IL_0165;
				case 22:
					((Cfg.Coach.ProtocolCardExpGainBoost)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).ProtocolCardExpGainBoost)).MergeFrom((Cfg.Coach.ProtocolCardExpGainBoost)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).ProtocolCardExpGainBoost));
					goto IL_0165;
				case 24:
					((Cfg.Coach.QuickChallengeTimeReduction)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).QuickChallengeTimeReduction)).MergeFrom((Cfg.Coach.QuickChallengeTimeReduction)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).QuickChallengeTimeReduction));
					goto IL_0165;
				case 15:
					((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).ProtocolCardSkillExclusiveEnergyLimit = (Cfg.Coach.ProtocolCardSkillExclusiveEnergyLimit)(new ProtocolCardSkillExclusiveEnergyLimit());
					goto IL_0549;
				case 9:
					if (((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).InsightCardPrivilegeBagUnlocked == null)
					{
						num = 20;
						break;
					}
					goto IL_02aa;
				case 1:
					if (((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).QuickChallengeTimeReduction == null)
					{
						num = 27;
						break;
					}
					goto IL_00a2;
				case 6:
					if (((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).ProtocolCardSkillExclusiveEnergyLimit == null)
					{
						num = 15;
						break;
					}
					goto IL_0549;
				case 13:
					if (((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).GloryMemoryTeamSlotLimitIncrease == null)
					{
						num = 18;
						break;
					}
					goto IL_0554;
				case 31:
					((Cfg.Coach.PhysicalRecoverSpeed)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).PhysicalRecoverSpeed)).MergeFrom((Cfg.Coach.PhysicalRecoverSpeed)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).PhysicalRecoverSpeed));
					goto IL_0165;
				case 32:
					((Cfg.Coach.GloryMemoryTeamSlotLimitIncrease)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).GloryMemoryTeamSlotLimitIncrease)).MergeFrom((Cfg.Coach.GloryMemoryTeamSlotLimitIncrease)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).GloryMemoryTeamSlotLimitIncrease));
					goto IL_0165;
				case 3:
					if (((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).AffectionGainBoost == null)
					{
						num = 12;
						break;
					}
					goto IL_015a;
				case 19:
					((Cfg.Coach.FanBadgeExpBoost)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).FanBadgeExpBoost)).MergeFrom((Cfg.Coach.FanBadgeExpBoost)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).FanBadgeExpBoost));
					goto IL_0165;
				case 0:
					((Cfg.Coach.ProtocolCardSkillExclusiveEnergyLimit)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).ProtocolCardSkillExclusiveEnergyLimit)).MergeFrom((Cfg.Coach.ProtocolCardSkillExclusiveEnergyLimit)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).ProtocolCardSkillExclusiveEnergyLimit));
					goto IL_0165;
				case 7:
					if (((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).SupplyDeliveryLimitIncrease == null)
					{
						num = 23;
						break;
					}
					goto IL_00b8;
				case 16:
					if (((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).FanBadgeExpBoost == null)
					{
						num = 28;
						break;
					}
					goto IL_053e;
				case 5:
					((Cfg.Coach.InstantModeChallengeCountIncrease)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).InstantModeChallengeCountIncrease)).MergeFrom((Cfg.Coach.InstantModeChallengeCountIncrease)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(other)).InstantModeChallengeCountIncrease));
					goto IL_0165;
				case 4:
					{
						_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0498:
					num = 31;
					break;
					IL_0238:
					num = 5;
					break;
					IL_0165:
					num = 4;
					break;
					IL_0393:
					num = 22;
					break;
					IL_0549:
					num = 0;
					break;
					IL_04c9:
					num = 34;
					break;
					IL_0554:
					num = 32;
					break;
					IL_00b8:
					num = 33;
					break;
					IL_02aa:
					num = 29;
					break;
					IL_00a2:
					num = 24;
					break;
					IL_015a:
					num = 21;
					break;
					IL_053e:
					num = 19;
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
			FanBadgeExpBoost fanBadgeExpBoost = default;
			uint num2 = default;
			InsightCardPrivilegeBagUnlocked insightCardPrivilegeBagUnlocked = default;
			InstantModeChallengeCountIncrease instantModeChallengeCountIncrease = default;
			PhysicalMaxLimit physicalMaxLimit = default;
			ProtocolCardSkillExclusiveEnergyLimit protocolCardSkillExclusiveEnergyLimit = default;
			SupplyDeliveryLimitIncrease supplyDeliveryLimitIncrease = default;
			PhysicalRecoverSpeed physicalRecoverSpeed = default;
			GloryMemoryTeamSlotLimitIncrease gloryMemoryTeamSlotLimitIncrease = default;
			ProtocolCardExpGainBoost protocolCardExpGainBoost = default;
			AffectionGainBoost affectionGainBoost = default;
			QuickChallengeTimeReduction quickChallengeTimeReduction = default;
			while (true)
			{
				int num = 30;
				while (true)
				{
					switch (num)
					{
					case 39:
						((Cfg.Coach.FanBadgeExpBoost)(fanBadgeExpBoost)).MergeFrom((Cfg.Coach.FanBadgeExpBoost)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).FanBadgeExpBoost));
						goto IL_0442;
					case 8:
						num = ((num2 != (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 7 : 40);
						continue;
					case 0:
						((Cfg.Coach.InsightCardPrivilegeBagUnlocked)(insightCardPrivilegeBagUnlocked)).MergeFrom((Cfg.Coach.InsightCardPrivilegeBagUnlocked)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).InsightCardPrivilegeBagUnlocked));
						goto IL_019b;
					case 38:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 15:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(instantModeChallengeCountIncrease));
						((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).InstantModeChallengeCountIncrease = (Cfg.Coach.InstantModeChallengeCountIncrease)(instantModeChallengeCountIncrease);
						break;
					case 30:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 35;
						continue;
					case 21:
						((Cfg.Coach.PhysicalMaxLimit)(physicalMaxLimit)).MergeFrom((Cfg.Coach.PhysicalMaxLimit)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).PhysicalMaxLimit));
						goto IL_0839;
					case 24:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(insightCardPrivilegeBagUnlocked));
						((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).InsightCardPrivilegeBagUnlocked = (Cfg.Coach.InsightCardPrivilegeBagUnlocked)(insightCardPrivilegeBagUnlocked);
						break;
					case 34:
						num = ((num2 > (uint)66) ? 29 : 2);
						continue;
					case 23:
						((Cfg.Coach.InstantModeChallengeCountIncrease)(instantModeChallengeCountIncrease)).MergeFrom((Cfg.Coach.InstantModeChallengeCountIncrease)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).InstantModeChallengeCountIncrease));
						goto IL_02ec;
					case 42:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(fanBadgeExpBoost));
						((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).FanBadgeExpBoost = (Cfg.Coach.FanBadgeExpBoost)(fanBadgeExpBoost);
						break;
					case 29:
						num = ((num2 != (uint)(0x21E7AF9D ^ 568831959)) ? 16 : 3);
						continue;
					case 32:
						((Cfg.Coach.ProtocolCardSkillExclusiveEnergyLimit)(protocolCardSkillExclusiveEnergyLimit)).MergeFrom((Cfg.Coach.ProtocolCardSkillExclusiveEnergyLimit)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).ProtocolCardSkillExclusiveEnergyLimit));
						goto IL_03f3;
					case 3:
						instantModeChallengeCountIncrease = new InstantModeChallengeCountIncrease();
						if (valueCase_ == (ValueOneofCase)9)
						{
							num = 23;
							continue;
						}
						goto IL_02ec;
					case 10:
						fanBadgeExpBoost = new FanBadgeExpBoost();
						if (valueCase_ == (ValueOneofCase)(4))
						{
							num = 39;
							continue;
						}
						goto IL_0442;
					case 31:
						physicalMaxLimit = new PhysicalMaxLimit();
						if (valueCase_ == (ValueOneofCase)2)
						{
							num = 21;
							continue;
						}
						goto IL_0839;
					case 6:
						insightCardPrivilegeBagUnlocked = new InsightCardPrivilegeBagUnlocked();
						if (valueCase_ == (ValueOneofCase)6)
						{
							num = 0;
							continue;
						}
						goto IL_019b;
					case 40:
						supplyDeliveryLimitIncrease = new SupplyDeliveryLimitIncrease();
						if (valueCase_ == (ValueOneofCase)3)
						{
							num = 46;
							continue;
						}
						goto IL_061f;
					case 11:
						((Cfg.Coach.PhysicalRecoverSpeed)(physicalRecoverSpeed)).MergeFrom((Cfg.Coach.PhysicalRecoverSpeed)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).PhysicalRecoverSpeed));
						goto IL_0637;
					case 43:
						gloryMemoryTeamSlotLimitIncrease = new GloryMemoryTeamSlotLimitIncrease();
						if (valueCase_ == (ValueOneofCase)5)
						{
							num = 14;
							continue;
						}
						goto IL_01ee;
					default:
						num = ((num2 > (uint)ExprUtility.Add((-890109571), (890109613))) ? 34 : 17);
						continue;
					case 27:
						if (num2 != (uint)90)
						{
							goto IL_0211;
						}
						num = 19;
						continue;
					case 46:
						((Cfg.Coach.SupplyDeliveryLimitIncrease)(supplyDeliveryLimitIncrease)).MergeFrom((Cfg.Coach.SupplyDeliveryLimitIncrease)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).SupplyDeliveryLimitIncrease));
						goto IL_061f;
					case 13:
						((Cfg.Coach.ProtocolCardExpGainBoost)(protocolCardExpGainBoost)).MergeFrom((Cfg.Coach.ProtocolCardExpGainBoost)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).ProtocolCardExpGainBoost));
						goto IL_0181;
					case 37:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(protocolCardSkillExclusiveEnergyLimit));
						((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).ProtocolCardSkillExclusiveEnergyLimit = (Cfg.Coach.ProtocolCardSkillExclusiveEnergyLimit)(protocolCardSkillExclusiveEnergyLimit);
						break;
					case 18:
						affectionGainBoost = new AffectionGainBoost();
						if (valueCase_ == (ValueOneofCase)7)
						{
							num = 12;
							continue;
						}
						goto IL_0250;
					case 22:
						num = ((num2 == (uint)(58)) ? 18 : 26);
						continue;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(protocolCardExpGainBoost));
						((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).ProtocolCardExpGainBoost = (Cfg.Coach.ProtocolCardExpGainBoost)(protocolCardExpGainBoost);
						break;
					case 14:
						((Cfg.Coach.GloryMemoryTeamSlotLimitIncrease)(gloryMemoryTeamSlotLimitIncrease)).MergeFrom((Cfg.Coach.GloryMemoryTeamSlotLimitIncrease)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).GloryMemoryTeamSlotLimitIncrease));
						goto IL_01ee;
					case 48:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(gloryMemoryTeamSlotLimitIncrease));
						((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).GloryMemoryTeamSlotLimitIncrease = (Cfg.Coach.GloryMemoryTeamSlotLimitIncrease)(gloryMemoryTeamSlotLimitIncrease);
						break;
					case 17:
						num = ((num2 <= (uint)18) ? 36 : 8);
						continue;
					case 28:
						protocolCardExpGainBoost = new ProtocolCardExpGainBoost();
						if (valueCase_ == (ValueOneofCase)8)
						{
							num = 13;
							continue;
						}
						goto IL_0181;
					case 36:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 47 : 41);
						continue;
					case 16:
						num = ((num2 != (uint)82) ? 27 : 33);
						continue;
					case 25:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(supplyDeliveryLimitIncrease));
						((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).SupplyDeliveryLimitIncrease = (Cfg.Coach.SupplyDeliveryLimitIncrease)(supplyDeliveryLimitIncrease);
						break;
					case 12:
						((Cfg.Coach.AffectionGainBoost)(affectionGainBoost)).MergeFrom((Cfg.Coach.AffectionGainBoost)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).AffectionGainBoost));
						goto IL_0250;
					case 9:
						if (num2 != (uint)ExprUtility.Add((-890109571), (890109613)))
						{
							goto IL_0211;
						}
						num = 43;
						continue;
					case 20:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(physicalMaxLimit));
						((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).PhysicalMaxLimit = (Cfg.Coach.PhysicalMaxLimit)(physicalMaxLimit);
						break;
					case 45:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(affectionGainBoost));
						((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).AffectionGainBoost = (Cfg.Coach.AffectionGainBoost)(affectionGainBoost);
						break;
					case 33:
						quickChallengeTimeReduction = new QuickChallengeTimeReduction();
						if (valueCase_ == (ValueOneofCase)(10))
						{
							num = 44;
							continue;
						}
						goto IL_05da;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(quickChallengeTimeReduction));
						((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).QuickChallengeTimeReduction = (Cfg.Coach.QuickChallengeTimeReduction)(quickChallengeTimeReduction);
						break;
					case 2:
						num = ((num2 == (uint)(50)) ? 6 : 22);
						continue;
					case 47:
						physicalRecoverSpeed = new PhysicalRecoverSpeed();
						if (valueCase_ == (ValueOneofCase)(1))
						{
							num = 11;
							continue;
						}
						goto IL_0637;
					case 19:
						protocolCardSkillExclusiveEnergyLimit = new ProtocolCardSkillExclusiveEnergyLimit();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1698596379), (-1555418321)))
						{
							num = 32;
							continue;
						}
						goto IL_03f3;
					case 7:
						num = ((num2 == (uint)34) ? 10 : 9);
						continue;
					case 41:
						if (num2 == (uint)18)
						{
							num = 31;
							continue;
						}
						goto IL_0211;
					case 44:
						((Cfg.Coach.QuickChallengeTimeReduction)(quickChallengeTimeReduction)).MergeFrom((Cfg.Coach.QuickChallengeTimeReduction)(((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).QuickChallengeTimeReduction));
						goto IL_05da;
					case 26:
						if (num2 == (uint)66)
						{
							num = 28;
							continue;
						}
						goto IL_0211;
					case 4:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(physicalRecoverSpeed));
							((Cfg.Coach.CoachEvaluationPrivilegeBase)(this)).PhysicalRecoverSpeed = (Cfg.Coach.PhysicalRecoverSpeed)(physicalRecoverSpeed);
							break;
						}
						IL_0839:
						num = 20;
						continue;
						IL_061f:
						num = 25;
						continue;
						IL_0442:
						num = 42;
						continue;
						IL_05da:
						num = 5;
						continue;
						IL_03f3:
						num = 37;
						continue;
						IL_019b:
						num = 24;
						continue;
						IL_02ec:
						num = 15;
						continue;
						IL_0250:
						num = 45;
						continue;
						IL_0181:
						num = 1;
						continue;
						IL_0211:
						num = 38;
						continue;
						IL_01ee:
						num = 48;
						continue;
						IL_0637:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
