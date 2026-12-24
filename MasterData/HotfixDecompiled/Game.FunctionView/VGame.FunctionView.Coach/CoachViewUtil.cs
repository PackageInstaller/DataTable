namespace VGame.FunctionView.Coach
{
	public static class CoachViewUtil
	{
		public static List<string> GetUnlockRewardTexts(int coachLevel)
		{
			int num = 2;
			CCoachLevel cCoachLevel7 = default;
			CCoachLevel cCoachLevel4 = default;
			CCoachLevel cCoachLevel9 = default;
			bool flag = default;
			CCoachLevel cCoachLevel5 = default;
			CCoachLevel cCoachLevel3 = default;
			CCoachLevel cCoachLevel6 = default;
			CCoachLevel cCoachLevel8 = default;
			CCoachLevel cCoachLevel2 = default;
			int num2 = default;
			int num4 = default;
			List<string> list = default;
			int num3 = default;
			CCoachLevel cCoachLevel = default;
			object obj = default;
			string text = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					cCoachLevel7 = cCoachLevel4;
					cCoachLevel9 = (flag ? cCoachLevel5 : cCoachLevel3);
					num = 10;
					continue;
				case 10:
					cCoachLevel6 = cCoachLevel9;
					cCoachLevel8 = ((!flag) ? cCoachLevel5 : cCoachLevel2);
					num = 3;
					continue;
				case 12:
					num2 = ((CCoachLevel)(cCoachLevel6)).MaxPrivilegePoint - ((CCoachLevel)(cCoachLevel7)).MaxPrivilegePoint;
					if (num2 > 0)
					{
						num = 5;
						continue;
					}
					goto IL_034f;
				case 6:
					num4 = ExprUtility.Subtract((((CCoachLevel)(cCoachLevel7)).RankPercent), (((CCoachLevel)(cCoachLevel6)).RankPercent));
					if (num4 > 0)
					{
						num = 4;
						continue;
					}
					goto IL_033d;
				case 13:
					list.Add(ZString.Concat((string)(Lang.GetText((300156), (((byte)(0))) != 0)), (num3)));
					goto IL_00a2;
				case 9:
					obj2 = ((TbCoachLevel)(((Tables)(CfgManager.tables)).TbCoachLevel)).GetOrDefault((coachLevel - ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0370;
				case 5:
					list.Add(ZString.Concat((string)(Lang.GetText((300155), (((byte)(0))) != 0)), (num2)));
					goto IL_034f;
				case 7:
					if (((CCoachLevel)(cCoachLevel)).UnlockExtraRewardList != null)
					{
						num = 0;
						continue;
					}
					break;
				case 8:
					cCoachLevel3 = ((TbCoachLevel)(((Tables)(CfgManager.tables)).TbCoachLevel)).GetOrDefault((coachLevel + (1)));
					if (!CoachUtil.IsChallengeLevel((CCoachLevel)(cCoachLevel3)))
					{
						cCoachLevel3 = null;
					}
					num = 11;
					continue;
				case 4:
					list.Add(ZString.Concat((string)(Lang.GetText((ExprUtility.Multiply((2054571559), (-2055095621))), (((byte)(0))) != 0)), (string)(ZString.Format((string)("{0}%"), (num4)))));
					goto IL_033d;
				default:
					list = new List<string>();
					cCoachLevel5 = ((TbCoachLevel)(((Tables)(CfgManager.tables)).TbCoachLevel)).GetOrDefault((coachLevel));
					if (cCoachLevel5 != null)
					{
						num = 8;
						continue;
					}
					return list;
				case 11:
					if (coachLevel <= (1))
					{
						obj2 = null;
						goto IL_0370;
					}
					num = 9;
					continue;
				case 3:
					cCoachLevel = cCoachLevel8;
					num3 = ExprUtility.Subtract((((CCoachLevel)(cCoachLevel6)).MaxActivateCount), (((CCoachLevel)(cCoachLevel7)).MaxActivateCount));
					if (num3 > 0)
					{
						num = 13;
						continue;
					}
					goto IL_00a2;
				case 14:
					cCoachLevel2 = (CCoachLevel)obj;
					flag = cCoachLevel3 == null;
					if (flag && cCoachLevel2 == null)
					{
						return list;
					}
					cCoachLevel4 = (flag ? cCoachLevel2 : cCoachLevel5);
					num = 1;
					continue;
				case 0:
					{
						List<int>.Enumerator enumerator = ((CCoachLevel)(cCoachLevel)).UnlockExtraRewardList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_042b:
								num = 1;
								while (true)
								{
									switch (num)
									{
									default:
										text = Lang.GetText((enumerator.Current), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
										if (!string.IsNullOrEmpty(text))
										{
											num = 2;
											continue;
										}
										break;
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_03c4;
										}
										num = 0;
										continue;
									case 2:
										list.Add(text);
										break;
									}
									goto IL_042b;
									continue;
									end_IL_03c4:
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
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						break;
					}
					IL_034f:
					num = 6;
					continue;
					IL_0370:
					obj = obj2;
					num = 14;
					continue;
					IL_00a2:
					num = 12;
					continue;
					IL_033d:
					num = 7;
					continue;
				}
				break;
			}
			return list;
		}
	}
}
