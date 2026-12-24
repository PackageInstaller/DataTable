namespace VGame.Function
{
	public static class ActivityStatusChecker
	{
		public static bool IsShowInCenter(CActConfig cfg)
		{
			int num = ((cfg == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return ((CActConfig)(cfg)).Hidden == 0;
				case 3:
					num = ((((CActConfig)(cfg)).IsOpen != 0) ? 2 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public static bool IsInShowTime(CActConfig cfg)
		{
			long num2 = default;
						goto __obf_state_6_default;
			__obf_state_6_default:
				num2 = TimeHelper.ServerNow();
				if (((CActConfig)(cfg)).BeginTime > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_6_5;
				}
				goto IL_0032;
			__obf_state_6_3:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_6_1:
				return (byte)(0) != 0;
			__obf_state_6_5:
				if (num2 < ((CActConfig)(cfg)).BeginTime * ExprUtility.Multiply((654786763), (-1431824712)))
				{
					goto __obf_state_6_1;
				}
				goto IL_0032;
			__obf_state_6_6:
				if (num2 > ((CActConfig)(cfg)).EndTime * (1000))
				{
					goto __obf_state_6_3;
				}
				goto IL_003a;
			__obf_state_6_0:
				if (((CActConfig)(cfg)).EndTime > 0)
				{
					goto __obf_state_6_6;
				}
				goto IL_003a;
			__obf_state_6_2:
				{
					return (byte)(1) != 0;
				}
			IL_003a:
				goto __obf_state_6_2;
			IL_0032:
				goto __obf_state_6_0;


		}

		public static bool IsVisibleInCenter(ActivityData data)
		{
			int num;
			if (data != null)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_00a4;
			IL_00a4:
			num = 2;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				default:
					if (data.IsServerVisible)
					{
						num = 5;
						continue;
					}
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					if (!ActivityStatusChecker.IsShowInCenter((CActConfig)(data.Cfg)))
					{
						break;
					}
					num = 4;
					continue;
				case 4:
					num = ((!data.IsCompleted) ? 1 : 0);
					continue;
				case 1:
					return (byte)(1) != 0;
				case 0:
					return ((IActivityLifecycleRule)(ActivityLifecycleRules.Get((ActivityData)(data)))).IsVisibleWhenCompleted((ActivityData)(data));
				}
				break;
			}
			goto IL_00a4;
		}
	}
}
