namespace VGame.YIUI.ClaimReward
{
	[FriendOf(typeof(YIUI_ClaimRewardComponent))]
	public static class YIUI_ClaimRewardComponentSystem
	{
		public static YIUI_ClaimRewardComponent GetClaimRewardComp()
		{
			int num = 1;
			YIUIComponent instance = default;
			while (true)
			{
				switch (num)
				{
				default:
					instance = YIUIComponent.Instance;
					if (instance != null)
					{
						break;
					}
					return null;
				case 0:
					return ((YIUIComponent)(instance)).GetUIComponent<YIUI_ClaimRewardComponent>();
				}
				num = 0;
			}
		}

		public static void CacheOpenArgs(this YIUI_ClaimRewardComponent self, int actId, ClaimRewardOpenArgs args)
		{
			if (self == null)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (actId <= ExprUtility.Multiply((-1691519837), (0)) || args == null)
					{
						return;
					}
					break;
				case 0:
					self.PendingOpenArgs[actId] = args;
					return;
				}
				num = 0;
			}
		}

		public static ClaimRewardOpenArgs TakeOpenArgs(this YIUI_ClaimRewardComponent self, int actId)
		{
			if (self != null)
			{
				int num = 2;
				ClaimRewardOpenArgs value = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (self.PendingOpenArgs.TryGetValue(actId, out value))
						{
							num = 1;
							continue;
						}
						return null;
					case 1:
						self.PendingOpenArgs.Remove(actId);
						return value;
					}
					if (actId <= ExprUtility.Multiply((-1691519837), (0)))
					{
						break;
					}
					num = 0;
				}
			}
			return null;
		}
	}
}
