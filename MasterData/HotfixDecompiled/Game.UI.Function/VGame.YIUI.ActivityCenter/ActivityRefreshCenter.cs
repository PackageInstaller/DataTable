namespace VGame.YIUI.ActivityCenter
{
	internal sealed class ActivityRefreshCenter
	{
		private readonly List<IActivityRefreshRule> m_Rules = new List<IActivityRefreshRule>();

		public ActivityRefreshCenter(System.Action onExpired)
		{
			m_Rules.Add(new ActivityCrossDayRule(onExpired));
		}

		public void Sync(List<ActivityData> activities)
		{
			if (activities == null)
			{
				return;
			}
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					break;
				case 2:
					if (num2 < m_Rules.Count)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((IActivityRefreshRule)(m_Rules[num2])).Sync((List<ActivityData>)(activities));
					num2 += 1;
					break;
				}
				num = 2;
			}
		}

		public void Release()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((IActivityRefreshRule)(m_Rules[num2])).Release();
					num2 += 1;
					break;
				default:
					num2 = 0;
					break;
				case 1:
					if (num2 < m_Rules.Count)
					{
						num = 2;
						continue;
					}
					return;
				}
				num = 1;
			}
		}
	}
}
