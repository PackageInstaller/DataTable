namespace VGame.Function
{
	public sealed class GuideNotificationData : DelayedNotificationData
	{
		public List<GuideIndexEntry> Candidates;

		public int GuideId;

		public TriggerContext Ctx;

		public EGuideTriggerType TriggerType;

		public GuideTriggerArgs TriggerArgs;

		public Func<bool> TriggerAliveChecker;

		public GuideNotificationData(List<GuideIndexEntry> candidates, TriggerContext ctx)
		{
			int num = 1;
			GuideNotificationData guideNotificationData5 = default;
			int num3 = default;
			int num5 = default;
			int num7 = default;
			GuideNotificationData guideNotificationData8 = default;
			GuideNotificationData guideNotificationData3 = default;
			List<GuideIndexEntry> candidates2 = default;
			GuideNotificationData guideNotificationData9 = default;
			int scopeType = default;
			int blockType = default;
			int categoryType = default;
			int priority = default;
			GuideNotificationData guideNotificationData = default;
			int guideId = default;
			while (true)
			{
				GuideNotificationData guideNotificationData6;
				int num8;
				int num9;
				int num10;
				int num11;
				GuideNotificationData guideNotificationData7;
				int num12;
				GuideNotificationData guideNotificationData2;
				List<GuideIndexEntry> list;
				GuideNotificationData guideNotificationData4;
				int num2;
				int num4;
				int num6;
				switch (num)
				{
				case 6:
					guideNotificationData6 = guideNotificationData5;
					num8 = num3;
					num9 = num5;
					num10 = num7;
					num11 = candidates[ExprUtility.Multiply((-1691519837), (0))].Priority;
					goto IL_0179;
				case 2:
					guideNotificationData7 = guideNotificationData8;
					num12 = 0;
					goto IL_01c6;
				case 0:
					guideNotificationData6 = guideNotificationData5;
					num8 = num3;
					num9 = num5;
					num10 = num7;
					num11 = 0;
					goto IL_0179;
				case 7:
					guideNotificationData3.Candidates = candidates2;
					if (Candidates.Count <= 0)
					{
						guideNotificationData8 = this;
						num = 2;
					}
					else
					{
						guideNotificationData8 = this;
						num = 3;
					}
					break;
				case 8:
					guideNotificationData9..ctor((ENotificationScopeType)scopeType, (ENotificationBlockType)blockType, (ENotificationCategoryType)categoryType, priority);
					guideNotificationData2 = this;
					list = candidates;
					if (list == null)
					{
						candidates2 = list;
						guideNotificationData3 = guideNotificationData2;
						num = 4;
						break;
					}
					goto IL_019d;
				default:
					guideNotificationData4 = this;
					num2 = -1;
					num4 = 0;
					num6 = 200;
					if (candidates != null)
					{
						num7 = num6;
						num5 = num4;
						num3 = num2;
						guideNotificationData5 = guideNotificationData4;
						num = 5;
						break;
					}
					goto IL_0159;
				case 3:
					guideNotificationData7 = guideNotificationData8;
					num12 = Candidates[ExprUtility.Multiply((-1691519837), (0))].GuideId;
					goto IL_01c6;
				case 5:
					guideNotificationData4 = guideNotificationData5;
					num2 = num3;
					num4 = num5;
					num6 = num7;
					if (candidates.Count <= 0)
					{
						goto IL_0159;
					}
					num7 = num6;
					num5 = num4;
					num3 = num2;
					guideNotificationData5 = guideNotificationData4;
					num = 6;
					break;
				case 4:
					guideNotificationData2 = guideNotificationData3;
					list = new List<GuideIndexEntry>();
					goto IL_019d;
				case 9:
					{
						guideNotificationData.GuideId = guideId;
						Ctx = ctx;
						return;
					}
					IL_0159:
					num7 = num6;
					num5 = num4;
					num3 = num2;
					guideNotificationData5 = guideNotificationData4;
					num = 0;
					break;
					IL_01c6:
					guideId = num12;
					guideNotificationData = guideNotificationData7;
					num = 9;
					break;
					IL_019d:
					candidates2 = list;
					guideNotificationData3 = guideNotificationData2;
					num = 7;
					break;
					IL_0179:
					priority = num11;
					categoryType = num10;
					blockType = num9;
					scopeType = num8;
					guideNotificationData9 = guideNotificationData6;
					num = 8;
					break;
				}
			}
		}
	}
}
