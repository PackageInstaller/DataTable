namespace VGame.Model
{
	public class StoryFinishInfo
	{
		public int StoryId;

		public int BranchId;

		public int DiaryId;

		public int EndType;

		public readonly List<int> TriggeredCmdNodes = new List<int>();

		public readonly List<IStoryTipsData> TriggeredTips = new List<IStoryTipsData>();

		public readonly List<int> TriggeredNodes = new List<int>();

		public readonly List<int> SelectedDynamicChoiceChoice = new List<int>();

		public StoryFinishInfo(int storyId)
		{
			StoryId = storyId;
		}

		public override string ToString()
		{
			int num = 1;
			int num15 = default;
			object obj16 = default;
			object obj11 = default;
			int num13 = default;
			object obj13 = default;
			List<IStoryTipsData> list = default;
			object obj14 = default;
			int num14 = default;
			object obj15 = default;
			object obj9 = default;
			int num11 = default;
			object obj8 = default;
			int num10 = default;
			int num9 = default;
			object obj5 = default;
			int num6 = default;
			object obj7 = default;
			int num8 = default;
			object obj = default;
			int num2 = default;
			object obj2 = default;
			int num3 = default;
			int num4 = default;
			object obj3 = default;
			while (true)
			{
				object obj20;
				int num19;
				object obj21;
				int num20;
				int num21;
				string text2;
				object obj17;
				int num16;
				string text;
				object obj18;
				int num17;
				object obj19;
				int num18;
				switch (num)
				{
				default:
				{
					int storyId = StoryId;
					if (TriggeredCmdNodes == null)
					{
						num15 = storyId;
						obj16 = "StoryId: {0}, TriggeredCmdNodes: {1}, TriggeredTipsCount: {2}, BranchId: {3}, TiggeredNodes: {4}";
						num = 8;
					}
					else
					{
						num15 = storyId;
						obj16 = "StoryId: {0}, TriggeredCmdNodes: {1}, TriggeredTipsCount: {2}, BranchId: {3}, TiggeredNodes: {4}";
						num = 7;
					}
					break;
				}
				case 4:
				{
					object obj10 = obj11;
					int num12 = num13;
					object obj12 = obj13;
					List<IStoryTipsData> triggeredTips = TriggeredTips;
					if (triggeredTips == null)
					{
						list = triggeredTips;
						obj14 = obj12;
						num14 = num12;
						obj15 = obj10;
						num = 0;
					}
					else
					{
						list = triggeredTips;
						obj14 = obj12;
						num14 = num12;
						obj15 = obj10;
						num = 9;
					}
					break;
				}
				case 5:
					obj20 = obj9;
					num19 = num11;
					obj21 = obj8;
					num20 = num10;
					num21 = num9;
					text2 = ZString.Join((string)(","), (List<int>)(TriggeredNodes));
					goto IL_019f;
				case 7:
					obj17 = obj16;
					num16 = num15;
					text = ZString.Join((string)(","), (List<int>)(TriggeredCmdNodes));
					goto IL_012c;
				case 2:
					obj20 = obj9;
					num19 = num11;
					obj21 = obj8;
					num20 = num10;
					num21 = num9;
					text2 = string.Empty;
					goto IL_019f;
				case 9:
					obj18 = obj15;
					num17 = num14;
					obj19 = obj14;
					num18 = list.Count;
					goto IL_0162;
				case 0:
					obj18 = obj15;
					num17 = num14;
					obj19 = obj14;
					num18 = 0;
					goto IL_0162;
				case 8:
					obj17 = obj16;
					num16 = num15;
					text = string.Empty;
					goto IL_012c;
				case 6:
				{
					object obj4 = obj5;
					int num5 = num6;
					object obj6 = obj7;
					int num7 = num8;
					int branchId = BranchId;
					if (TriggeredNodes == null)
					{
						num9 = branchId;
						num10 = num7;
						obj8 = obj6;
						num11 = num5;
						obj9 = obj4;
						num = 2;
					}
					else
					{
						num9 = branchId;
						num10 = num7;
						obj8 = obj6;
						num11 = num5;
						obj9 = obj4;
						num = 5;
					}
					break;
				}
				case 3:
					{
						return ZString.Format((string)(obj), (num2), (string)(obj2), (num3), (num4), (string)(obj3));
					}
					IL_0162:
					num8 = num18;
					obj7 = obj19;
					num6 = num17;
					obj5 = obj18;
					num = 6;
					break;
					IL_012c:
					obj13 = text;
					num13 = num16;
					obj11 = obj17;
					num = 4;
					break;
					IL_019f:
					obj3 = text2;
					num4 = num21;
					num3 = num20;
					obj2 = obj21;
					num2 = num19;
					obj = obj20;
					num = 3;
					break;
				}
			}
		}
	}
}
