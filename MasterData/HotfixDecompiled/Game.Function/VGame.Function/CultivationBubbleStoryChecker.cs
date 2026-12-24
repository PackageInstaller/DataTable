namespace VGame.Function
{
	[CultivationTeamCheckerBinding(ECultivationTeamPropertyType.BubbleStory)]
	public class CultivationBubbleStoryChecker : CultivationTeamPropertyChecker<CultivationBubbleStoryChangeInfo, Evt_CultivationBubbleStoryChanged>
	{
		public override void CheckAndApply(ZoneCultivatInfoMsg nextTeamInfo, int notifyCmdID)
		{
			int num = 1;
			ZoneCultivateNotifyStoryInfo zoneCultivateNotifyStoryInfo = default;
			RepeatedField<ZoneCultivatePlotStoryInfoMsg> repeatedField = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					obj2 = ((ZoneCultivateNotifyStoryInfo)(zoneCultivateNotifyStoryInfo)).BubbleStoryList;
					goto IL_006e;
				case 0:
					repeatedField = (RepeatedField<ZoneCultivatePlotStoryInfoMsg>)obj;
					if (repeatedField == null)
					{
						return;
					}
					num = 2;
					continue;
				case 4:
					obj2 = null;
					goto IL_006e;
				case 2:
					{
						CultivationStoryComponent cultivationStoryComponent = ((CultivationCheckerComponent)(((CultivationTeamPropertyChecker<CultivationBubbleStoryChangeInfo, Evt_CultivationBubbleStoryChanged>)(this)).Owner)).StoryComp();
						((CultivationTeamPropertyChecker<CultivationBubbleStoryChangeInfo, Evt_CultivationBubbleStoryChanged>)(this)).Changed = (((byte)(1))) != 0;
						ChangeInfo = default;
						((CultivationStoryComponent)(cultivationStoryComponent)).SyncFromCultivateNotify((IReadOnlyList<ZoneCultivatePlotStoryInfoMsg>)(repeatedField));
						return;
					}
					IL_006e:
					obj = obj2;
					num = 0;
					continue;
				}
				ZoneCultivateNotifyStoryInfo zoneCultivateNotifyStoryInfo2 = ((ZoneCultivatInfoMsg)(nextTeamInfo)).StoryInfo;
				if (zoneCultivateNotifyStoryInfo2 == null)
				{
					zoneCultivateNotifyStoryInfo = zoneCultivateNotifyStoryInfo2;
					num = 4;
				}
				else
				{
					zoneCultivateNotifyStoryInfo = zoneCultivateNotifyStoryInfo2;
					num = 3;
				}
			}
		}
	}
}
