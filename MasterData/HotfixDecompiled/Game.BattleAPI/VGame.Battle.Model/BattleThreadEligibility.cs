namespace VGame.Battle.Model
{
	public static class BattleThreadEligibility
	{
		public static BattleThreadEligibilityReport Evaluate(BattleExecutionContext context)
		{
			int num = 11;
			BattleThreadBlockReason battleThreadBlockReason = default;
			int num10 = default;
			int num8 = default;
			int num5 = default;
			int num13 = default;
			int num7 = default;
			int num3 = default;
			while (true)
			{
				int num11;
				int num9;
				int num4;
				int num12;
				int num6;
				int num2;
				switch (num)
				{
				default:
					battleThreadBlockReason = (BattleThreadBlockReason)ExprUtility.Multiply((-1691519837), (0));
					num = ((context != null) ? 12 : 14);
					break;
				case 15:
					num11 = num10;
					if ((num11 & 32) != 0)
					{
						num8 = num11;
						num = 8;
						break;
					}
					goto IL_03a0;
				case 3:
					num9 = num10;
					battleThreadBlockReason = (BattleThreadBlockReason)((int)battleThreadBlockReason | (128));
					goto IL_0386;
				case 2:
					num4 = (int)((BattleExecutionContext)(context)).EnabledLegacyServices;
					if ((num4 & (1)) != 0)
					{
						num5 = num4;
						num = 19;
						break;
					}
					goto IL_0321;
				case 5:
					if (((BattleExecutionContext)(context)).State != (BattleExecutionContextState)ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 21;
						break;
					}
					goto IL_017c;
				case 23:
					num12 = num5;
					if ((num12 & 2) != 0)
					{
						num13 = num12;
						num = 20;
						break;
					}
					goto IL_0339;
				case 4:
					num6 = num13;
					if ((num6 & (4)) != 0)
					{
						num7 = num6;
						num = 24;
						break;
					}
					goto IL_0352;
				case 22:
					if (((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).ViolationCount != 0L)
					{
						num = 7;
						break;
					}
					goto IL_02ea;
				case 20:
					num12 = num13;
					battleThreadBlockReason = (BattleThreadBlockReason)((int)battleThreadBlockReason | 16);
					goto IL_0339;
				case 14:
					return BattleThreadEligibility.Build((BattleThreadBlockReason)(2));
				case 12:
					if (((BattleExecutionContext)(context)).State != (BattleExecutionContextState)3)
					{
						num = 5;
						break;
					}
					goto IL_017c;
				case 0:
					battleThreadBlockReason = (BattleThreadBlockReason)((int)battleThreadBlockReason | (32768));
					goto IL_0072;
				case 8:
					num11 = num8;
					battleThreadBlockReason = (BattleThreadBlockReason)ExprUtility.Or(((int)battleThreadBlockReason), (256));
					goto IL_03a0;
				case 10:
					battleThreadBlockReason = (BattleThreadBlockReason)ExprUtility.Or(((int)battleThreadBlockReason), (4));
					goto IL_029c;
				case 18:
					battleThreadBlockReason = (BattleThreadBlockReason)((int)battleThreadBlockReason | 512);
					goto IL_0147;
				case 7:
					battleThreadBlockReason = (BattleThreadBlockReason)ExprUtility.Or(((int)battleThreadBlockReason), (8192));
					goto IL_02ea;
				case 9:
					if (((BattleExecutionContext)(context)).LegacyLoadingWorkerAccessCount != 0L)
					{
						num = 0;
						break;
					}
					goto IL_0072;
				case 21:
					if (((BattleExecutionContext)(context)).State == (BattleExecutionContextState)5)
					{
						goto IL_017c;
					}
					goto IL_029c;
				case 16:
					num9 = num3;
					if ((num9 & 16) != 0)
					{
						num10 = num9;
						num = 3;
						break;
					}
					goto IL_0386;
				case 6:
					num2 = num7;
					if (ExprUtility.And((num2), (8)) != 0)
					{
						num3 = num2;
						num = 13;
						break;
					}
					goto IL_036c;
				case 1:
					if ((num8 & 64) != 0)
					{
						num = 18;
						break;
					}
					goto IL_0147;
				case 24:
					num6 = num7;
					battleThreadBlockReason = (BattleThreadBlockReason)ExprUtility.Or(((int)battleThreadBlockReason), (32));
					goto IL_0352;
				case 19:
					num4 = num5;
					battleThreadBlockReason = (BattleThreadBlockReason)ExprUtility.Or(((int)battleThreadBlockReason), (8));
					goto IL_0321;
				case 13:
					num2 = num3;
					battleThreadBlockReason = (BattleThreadBlockReason)((int)battleThreadBlockReason | 64);
					goto IL_036c;
				case 17:
					{
						return BattleThreadEligibility.Build((BattleThreadBlockReason)((int)battleThreadBlockReason));
					}
					IL_017c:
					num = 10;
					break;
					IL_036c:
					num3 = num2;
					num = 16;
					break;
					IL_03a0:
					num8 = num11;
					num = 1;
					break;
					IL_0147:
					num = 22;
					break;
					IL_029c:
					num = 2;
					break;
					IL_0072:
					num = 17;
					break;
					IL_0321:
					num5 = num4;
					num = 23;
					break;
					IL_02ea:
					num = 9;
					break;
					IL_0386:
					num10 = num9;
					num = 15;
					break;
					IL_0352:
					num7 = num6;
					num = 6;
					break;
					IL_0339:
					num13 = num12;
					num = 4;
					break;
				}
			}
		}

		private static BattleThreadEligibilityReport Build(BattleThreadBlockReason reasons)
		{
			switch ((reasons == BattleThreadBlockReason.None) ? 0 : 1)
			{
			default:
				return new BattleThreadEligibilityReport(reasons, "Eligible");
			case 1:
			{
				StringBuilder stringBuilder = new StringBuilder(128);
				IEnumerator enumerator = Enum.GetValues(typeof(BattleThreadBlockReason)).GetEnumerator();
				try
				{
					BattleThreadBlockReason battleThreadBlockReason = default;
					while (true)
					{
						IL_0101:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 2:
								stringBuilder.Append(battleThreadBlockReason);
								break;
							case 3:
								stringBuilder.Append((char)(44));
								goto IL_00a8;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 5;
									continue;
								}
								goto end_IL_006c;
							case 4:
								if (stringBuilder.Length > ExprUtility.Multiply((-1691519837), (0)))
								{
									num = 3;
									continue;
								}
								goto IL_00a8;
							default:
								battleThreadBlockReason = (BattleThreadBlockReason)enumerator.Current;
								if (battleThreadBlockReason != BattleThreadBlockReason.None)
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								{
									if ((reasons & battleThreadBlockReason) != 0)
									{
										num = 4;
										continue;
									}
									break;
								}
								IL_00a8:
								num = 2;
								continue;
							}
							goto IL_0101;
							continue;
							end_IL_006c:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						if (enumerator is IDisposable disposable)
						{
							disposable.Dispose();
						}
						break;
					}
				}
				return 0 switch
				{
					_ => new BattleThreadEligibilityReport(reasons, stringBuilder.ToString()), 
				};
			}
			}
		}
	}
}
