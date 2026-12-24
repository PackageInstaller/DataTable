namespace VGame.YIUI.Common
{
	public static class EnergyRecoverTimeUtil
	{
		private static bool hasLoggedInvalidUpperLimit;

		public static void CalcRecoverRemain(long basePhysical, long baseLastPhysicalTime, long currentTime, int cycleSeconds, int upperLimit, out long energyNum, out long nextRemainSeconds, out long allRemainSeconds)
		{
			int num = 11;
			ref long reference4 = default;
			long num5 = default;
			long num6 = default;
			ref long reference6 = default;
			ref long reference = default;
			long num2 = default;
			ref long reference3 = default;
			long num4 = default;
			while (true)
			{
				ref long reference2;
				long num3;
				ref long reference5;
				long num7;
				switch (num)
				{
				case 1:
					reference2 = ref reference4;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0272;
				case 2:
					reference2 = ref reference4;
					num3 = num5;
					goto IL_0272;
				case 10:
					num5 = baseLastPhysicalTime + ExprUtility.Multiply((num6 + (1)), (cycleSeconds)) - currentTime;
					if (num5 < 0)
					{
						reference4 = ref nextRemainSeconds;
						num = 1;
					}
					else
					{
						reference4 = ref nextRemainSeconds;
						num = 2;
					}
					break;
				case 6:
					allRemainSeconds = 0;
					return;
				case 0:
					if (basePhysical < upperLimit)
					{
						reference6 = ref energyNum;
						num = 4;
					}
					else
					{
						reference6 = ref energyNum;
						num = 5;
					}
					break;
				case 4:
					reference5 = ref reference6;
					num7 = Math.Min(upperLimit, ExprUtility.Add((basePhysical), (num6)));
					goto IL_0249;
				default:
					num6 = 0;
					if (currentTime > baseLastPhysicalTime)
					{
						num = 7;
						break;
					}
					goto IL_0199;
				case 8:
					num6 = ExprUtility.Subtract((currentTime), (baseLastPhysicalTime)) / cycleSeconds;
					goto IL_0199;
				case 5:
					reference5 = ref reference6;
					num7 = basePhysical;
					goto IL_0249;
				case 7:
					if (cycleSeconds > 0)
					{
						num = 8;
						break;
					}
					goto IL_0199;
				case 3:
					reference = num2;
					allRemainSeconds = ExprUtility.Multiply((ExprUtility.Subtract((ExprUtility.Subtract((upperLimit), (energyNum))), (1))), (cycleSeconds)) + num5;
					if (allRemainSeconds < ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 6;
						break;
					}
					return;
				case 9:
					reference3 = num4;
					if (energyNum < upperLimit)
					{
						num = 13;
						break;
					}
					goto IL_00a5;
				case 12:
					nextRemainSeconds = ExprUtility.Multiply((-1691519837), (0));
					allRemainSeconds = ExprUtility.Multiply((-1691519837), (0));
					return;
				case 13:
					{
						if (cycleSeconds > 0)
						{
							num = 10;
							break;
						}
						goto IL_00a5;
					}
					IL_0272:
					num2 = num3;
					reference = ref reference2;
					num = 3;
					break;
					IL_00a5:
					num = 12;
					break;
					IL_0199:
					num = 0;
					break;
					IL_0249:
					num4 = num7;
					reference3 = ref reference5;
					num = 9;
					break;
				}
			}
		}

		public unsafe static long CalcDisplayEnergy(long basePhysical, long lastPhysicalTime, int upperLimit, int cycleSeconds)
		{
			long result = default;
			long num = default;
			long num2 = default;
			EnergyRecoverTimeUtil.CalcRecoverRemain((basePhysical), (lastPhysicalTime), (ServerTimeUtil.GetCurrentUnixSeconds()), (cycleSeconds), (upperLimit), out result, out num, out num2);
			return result;
		}

		public static int GetDisplayUpperLimit()
		{
			int num = 7;
			int num3 = default;
			int num4 = default;
			VGame.Model.PlayerPhysicalInfo playerPhysicalInfo = default;
			Scene scene = default;
			PlayerComponent playerComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				int num5;
				switch (num)
				{
				case 3:
				{
					int num2 = num3;
					Log.LogError((string)("[EnergyRecoverTimeUtil] 体力上限无效 serverUpperLimit={0} configUpperLimit={1}"), (num2), (num4));
					goto IL_00ec;
				}
				case 1:
					obj = null;
					goto IL_01cc;
				case 12:
					num5 = ((VGame.Model.PlayerPhysicalInfo)(playerPhysicalInfo)).MaxPhysical;
					goto IL_01d9;
				case 0:
				{
					PlayerComponent playerComponent2 = ((Entity)(scene)).PlayerComp();
					if (playerComponent2 == null)
					{
						playerComponent = playerComponent2;
						num = 10;
					}
					else
					{
						playerComponent = playerComponent2;
						num = 4;
					}
					break;
				}
				case 5:
					num4 = ((TbEnergyConst)(((Tables)(CfgManager.tables)).TbEnergyConst)).UpperLimit;
					if (num4 > 0)
					{
						return num4;
					}
					if (!hasLoggedInvalidUpperLimit)
					{
						num = 2;
						break;
					}
					goto IL_00ec;
				case 10:
					obj = null;
					goto IL_01cc;
				case 11:
					num5 = 0;
					goto IL_01d9;
				case 2:
					hasLoggedInvalidUpperLimit = (byte)(1) != 0;
					num = ((playerPhysicalInfo == null) ? 11 : 12);
					break;
				case 9:
					playerPhysicalInfo = (VGame.Model.PlayerPhysicalInfo)obj2;
					if (playerPhysicalInfo != null)
					{
						num = 8;
						break;
					}
					goto IL_006f;
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 1;
					}
					else
					{
						scene = clientScene;
						num = 0;
					}
					break;
				}
				case 13:
					return ((VGame.Model.PlayerPhysicalInfo)(playerPhysicalInfo)).MaxPhysical;
				case 4:
					obj = ((PlayerComponent)(playerComponent)).PlayerPhysicalInfo;
					goto IL_01cc;
				case 8:
					if (((VGame.Model.PlayerPhysicalInfo)(playerPhysicalInfo)).MaxPhysical > 0)
					{
						num = 13;
						break;
					}
					goto IL_006f;
				case 6:
					{
						return 1;
					}
					IL_01cc:
					obj2 = obj;
					num = 9;
					break;
					IL_006f:
					num = 5;
					break;
					IL_00ec:
					num = 6;
					break;
					IL_01d9:
					num3 = num5;
					num = 3;
					break;
				}
			}
		}

		public static long GetDisplayEnergy()
		{
			int num = 6;
			Scene scene = default;
			PlayerComponent playerComponent2 = default;
			VGame.Model.PlayerPhysicalInfo playerPhysicalInfo = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					return 0;
				case 4:
					obj2 = null;
					goto IL_00c7;
				case 1:
				{
					PlayerComponent playerComponent = ((Entity)(scene)).PlayerComp();
					if (playerComponent == null)
					{
						playerComponent2 = playerComponent;
						num = 4;
					}
					else
					{
						playerComponent2 = playerComponent;
						num = 7;
					}
					break;
				}
				case 0:
					playerPhysicalInfo = (VGame.Model.PlayerPhysicalInfo)obj;
					num = ((playerPhysicalInfo == null) ? 3 : 2);
					break;
				case 5:
					obj2 = null;
					goto IL_00c7;
				case 7:
					obj2 = ((PlayerComponent)(playerComponent2)).PlayerPhysicalInfo;
					goto IL_00c7;
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 5;
					}
					else
					{
						scene = clientScene;
						num = 1;
					}
					break;
				}
				case 2:
					{
						int num2 = EnergyRecoverTimeUtil.GetRecoverCycleSeconds();
						int num3 = EnergyRecoverTimeUtil.GetDisplayUpperLimit();
						return EnergyRecoverTimeUtil.CalcDisplayEnergy((((VGame.Model.PlayerPhysicalInfo)(playerPhysicalInfo)).Physical), (((VGame.Model.PlayerPhysicalInfo)(playerPhysicalInfo)).LastPhysicalTime), (num3), (num2));
					}
					IL_00c7:
					obj = obj2;
					num = 0;
					break;
				}
			}
		}

		public static int GetRecoverCycleSeconds()
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1207_default;
			__obf_state_1207_default:
				num2 = ((TbEnergyConst)(((Tables)(CfgManager.tables)).TbEnergyConst)).CycleMinutes;
				num3 = EnergyRecoverTimeUtil.GetActivePhysicalRecoverReduceMinutes();
				if (num3 > 0)
				{
					goto __obf_state_1207_1;
				}
				goto IL_0074;
			__obf_state_1207_4:
				if (num2 < (1))
				{
					goto __obf_state_1207_2;
				}
				goto IL_0092;
			__obf_state_1207_1:
				num2 -= num3;
				goto IL_0074;
			__obf_state_1207_2:
				num2 = 1;
				goto IL_0092;
			__obf_state_1207_0:
				{
					return num2 * 60;
				}
			IL_0074:
				goto __obf_state_1207_4;
			IL_0092:
				goto __obf_state_1207_0;


		}

		private static int GetActivePhysicalRecoverReduceMinutes()
		{
			int num = 2;
			Scene scene = default;
			CoachComponent coachComponent = default;
			object obj = default;
			int num4 = default;
			Cfg.Coach.PhysicalRecoverSpeed physicalRecoverSpeed = default;
			ActivatePrivilegeInfo current = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					obj2 = ((Entity)(scene)).CoachComp();
					goto IL_00a8;
				case 6:
					obj2 = null;
					goto IL_00a8;
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 6;
					}
					else
					{
						scene = clientScene;
						num = 0;
					}
					break;
				}
				case 4:
					coachComponent = (CoachComponent)obj;
					if (coachComponent != null)
					{
						num = 3;
						break;
					}
					goto IL_0049;
				case 1:
					return 0;
				case 3:
					if (coachComponent.ActivePrivileges != null)
					{
						num = 5;
						break;
					}
					goto IL_0049;
				case 5:
					{
						long num2 = ServerTimeUtil.GetCurrentUnixSeconds();
						int num3 = 0;
						using IEnumerator<ActivatePrivilegeInfo> enumerator = ((CoachComponent)(coachComponent)).EnumerateActivePrivileges().GetEnumerator();
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 2:
									num4 = 0;
									physicalRecoverSpeed = ((Cfg.Coach.CoachEvaluationPrivilegeBase)(current.Effect)).PhysicalRecoverSpeed;
									if (physicalRecoverSpeed != null)
									{
										num = 8;
										continue;
									}
									goto IL_0246;
								case 7:
									num3 += num4;
									break;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 3;
										continue;
									}
									break;
								case 9:
									if (current.NextEnableTs > 0)
									{
										num = 6;
										continue;
									}
									goto IL_01e5;
								case 0:
									if (num4 > 0)
									{
										num = 7;
										continue;
									}
									break;
								case 8:
									num4 = ((Cfg.Coach.PhysicalRecoverSpeed)(physicalRecoverSpeed)).SpeedParam;
									goto IL_0246;
								case 6:
									if (current.NextEnableTs > num2)
									{
										break;
									}
									goto IL_01e5;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 4;
										continue;
									}
									return num3;
								case 5:
									if (((Cfg.Coach.CoachEvaluationPrivilegeBase)(current.Effect)).ValueCase == (Cfg.Coach.CoachEvaluationPrivilegeBase.ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
									{
										num = 9;
										continue;
									}
									break;
								case 3:
									{
										if (current.Effect != null)
										{
											num = 5;
											continue;
										}
										break;
									}
									IL_01e5:
									num = 2;
									continue;
									IL_0246:
									num = 0;
									continue;
								}
								break;
							}
						}
					}
					IL_00a8:
					obj = obj2;
					num = 4;
					break;
					IL_0049:
					num = 1;
					break;
				}
			}
		}

		public static bool IsDisplayEnergyEnough(int powerCost)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((EnergyRecoverTimeUtil.GetDisplayEnergy() < powerCost) ? 1 : 0) == 0;
				case 2:
					return (byte)(1) != 0;
				}
				num = ((powerCost <= 0) ? 2 : 0);
			}
		}

		public static string FormatTimeToMinutes(long totalSeconds)
		{
			int num = 7;
			long num5 = default;
			long num2 = default;
			long num3 = default;
			while (true)
			{
				long num4;
				switch (num)
				{
				default:
					if (totalSeconds < 0)
					{
						num = 6;
						break;
					}
					goto IL_002e;
				case 6:
					totalSeconds = ExprUtility.Multiply((-1691519837), (0));
					goto IL_002e;
				case 0:
					num4 = 0;
					goto IL_0127;
				case 1:
				{
					long num6 = num5;
					num2 = ExprUtility.Divide((num6), (60));
					num3 = num6 % 60;
					num = ((num2 > 0) ? 5 : 3);
					break;
				}
				case 2:
					num = ((totalSeconds > ExprUtility.Multiply((-1691519837), (0))) ? 4 : 0);
					break;
				case 3:
					return ZString.Format((string)("{0}分钟"), (num3));
				case 4:
					num4 = ExprUtility.Divide((totalSeconds + (0x7D30D9B4 ^ 2100353423)), (60));
					goto IL_0127;
				case 5:
					{
						return ZString.Format((string)("{0:D2}:{1:D2}"), (num2), (num3));
					}
					IL_0127:
					num5 = num4;
					num = 1;
					break;
					IL_002e:
					num = 2;
					break;
				}
			}
		}
	}
}
