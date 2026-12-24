namespace VGame.Model
{
	public static class CultivationEffectSnapshotUtil
	{
		public static bool ShouldInspectEffect(ECultivationEffectInspectType inspectType, CultivationEffectBase effect)
		{
			int num = 4;
			CultivationEffectBase.ValueOneofCase valueOneofCase = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (valueOneofCase != (CultivationEffectBase.ValueOneofCase)23)
					{
						num = 9;
						break;
					}
					goto IL_00dd;
				case 8:
					num = ((valueOneofCase == (CultivationEffectBase.ValueOneofCase)9) ? 3 : 10);
					break;
				default:
					valueOneofCase = ((CultivationEffectBase)(effect)).ValueCase;
					num = (((int)valueOneofCase > 21) ? 2 : 8);
					break;
				case 0:
					return inspectType == (ECultivationEffectInspectType)8;
				case 10:
					if (valueOneofCase == (CultivationEffectBase.ValueOneofCase)(21))
					{
						num = 5;
						break;
					}
					goto IL_013a;
				case 5:
					return inspectType == (ECultivationEffectInspectType)2;
				case 9:
					num = ((valueOneofCase != (CultivationEffectBase.ValueOneofCase)ExprUtility.Xor((886044102), (886044123))) ? 6 : 0);
					break;
				case 3:
					return inspectType == (ECultivationEffectInspectType)(4);
				case 6:
					if (valueOneofCase == (CultivationEffectBase.ValueOneofCase)ExprUtility.Multiply((-1468429859), (1466438143)))
					{
						goto IL_00dd;
					}
					goto IL_013a;
				case 1:
					return inspectType == (ECultivationEffectInspectType)ExprUtility.Xor((-2097817526), (-2097817525));
				case 7:
					{
						return (byte)(0) != 0;
					}
					IL_00dd:
					num = 1;
					break;
					IL_013a:
					num = 7;
					break;
				}
			}
		}

		public static bool IsEffectModeMatch(int effectModeType)
		{
			return ((effectModeType == 0) ? 0 : 1) switch
			{
				0 => (byte)(1) != 0, 
				_ => effectModeType == ExprUtility.Xor((-2097817526), (-2097817525)), 
			};
		}

		public static bool IsEffectRewardMatch(int effectRewardType, cfg.Cultivation.ERewardType targetRewardType)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				case 2:
					return effectRewardType == (int)targetRewardType;
				}
				num = ((effectRewardType == -1) ? 0 : 2);
			}
		}

		public static bool IsEffectScheduleIDMatch(int effectScheduleID, IScheduleDetailData targetSchedule)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				case 1:
					return effectScheduleID == ((IScheduleDetailData)(targetSchedule)).ScheduleID;
				}
				num = ((effectScheduleID == -1) ? 2 : 1);
			}
		}

		public static bool IsEffectScheduleTypeMatch(int effectScheduleType, int effectScheduleSubType, IScheduleDetailData targetSchedule)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 4:
					num = ((effectScheduleType != (int)((IScheduleDetailData)(targetSchedule)).ScheduleType) ? 6 : 0);
					break;
				case 2:
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				default:
					num = ((effectScheduleType == -1) ? 2 : 4);
					break;
				case 0:
					num = ((effectScheduleSubType == -1) ? 3 : 5);
					break;
				case 5:
					return effectScheduleSubType == ((IScheduleDetailData)(targetSchedule)).ScheduleSubType;
				}
			}
		}

		public static void AggregateEffectValue(Cfg.Cultivation.EValueModifierType effectModifierType, int effectValue, ref int basicValue, ref int multiplier, ref int fixedValue)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					multiplier = ExprUtility.Add((multiplier), (effectValue));
					return;
				case 2:
					fixedValue += effectValue;
					return;
				case 1:
					basicValue = effectValue;
					multiplier = 0;
					fixedValue = 0;
					return;
				}
				switch (effectModifierType - (1))
				{
				case Cfg.Cultivation.EValueModifierType.Percentage:
					num = 2;
					break;
				default:
					return;
				case Cfg.Cultivation.EValueModifierType.Absolute:
					num = 1;
					break;
				case Cfg.Cultivation.EValueModifierType.EmptyPlaceholder:
					num = 3;
					break;
				}
			}
		}

		public static int ApplyEffectFormula(int basicValue, int multiplier, int fixedValue)
		{
			return (int)Math.Round(ExprUtility.Multiply((basicValue), (1908845755 + (float)multiplier / -606114301)) + (float)fixedValue, (MidpointRounding)ExprUtility.Xor((-2097817526), (-2097817525)));
		}
	}
}
