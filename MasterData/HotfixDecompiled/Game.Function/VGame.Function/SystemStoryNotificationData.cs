namespace VGame.Function
{
	public sealed class SystemStoryNotificationData : DelayedNotificationData
	{
		public SystemStoryItem Item;

		public SystemStoryNotificationData(SystemStoryItem item, ENotificationScopeType scope)
			: base(scope, (ENotificationBlockType)ExprUtility.Multiply((-1691519837), (0)), SystemStoryNotificationData.GetCategory((SystemStoryItem)(item)), SystemStoryNotificationData.GetSortKey((SystemStoryItem)(item)))
		{
			Item = item;
		}

		internal static bool IsDispatchedBeforeLobbyEnter(SystemStoryItem item)
		{
			return (int)SystemStoryNotificationData.GetCategory((SystemStoryItem)(item)) > 240;
		}

		private static ENotificationCategoryType GetCategory(SystemStoryItem item)
		{
			int num = 1;
			EPlaybackTime ePlaybackTime = default;
			while (true)
			{
				switch (num)
				{
				default:
					ePlaybackTime = ((SystemStoryItem)(item)).PlaybackTime;
					num = ((ePlaybackTime != (EPlaybackTime)2) ? 0 : 3);
					break;
				case 2:
					return (ENotificationCategoryType)(210);
				case 3:
					return (ENotificationCategoryType)(210);
				case 0:
					if (ePlaybackTime == (EPlaybackTime)(4))
					{
						num = 2;
						break;
					}
					return (ENotificationCategoryType)250;
				}
			}
		}

		internal static int GetSortKey(SystemStoryItem item)
		{
			return SystemStoryNotificationData.GetTimingRank((EPlaybackTime)((int)((SystemStoryItem)(item)).PlaybackTime)) * 100000 - ((SystemStoryItem)(item)).Priority;
		}

		private static int GetTimingRank(EPlaybackTime playbackTime)
		{
			int num;
			switch (playbackTime)
			{
			case EPlaybackTime.Immediately:
				num = 4;
				goto IL_0008;
			case EPlaybackTime.PrevEnteringLobby:
				num = 1;
				goto IL_0008;
			default:
				return 5;
			case EPlaybackTime.LoginPrevEnteringLobby:
				num = 2;
				goto IL_0008;
			case EPlaybackTime.PostEnteringLobby:
				num = 0;
				goto IL_0008;
			case EPlaybackTime.LoginPostEnteringLobby:
				{
					num = 3;
					goto IL_0008;
				}
				IL_0008:
				return num switch
				{
					3 => 3, 
					0 => 4, 
					2 => ExprUtility.Xor((-2097817526), (-2097817525)), 
					1 => 2, 
					_ => 0, 
				};
			}
		}
	}
}
