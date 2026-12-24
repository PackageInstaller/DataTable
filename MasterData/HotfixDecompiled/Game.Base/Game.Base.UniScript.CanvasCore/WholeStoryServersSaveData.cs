namespace Game.Base.UniScript.CanvasCore
{
	public class WholeStoryServersSaveData
	{
		public List<StoryServersSaveData> data;

		public void Add(StoryServersSaveData _data)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_003f;
			IL_003f:
			num = 6;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			StoryServersSaveData storyServersSaveData4 = default;
			int num4 = default;
			List<StoryServersSaveData> list4 = default;
			StoryServersSaveData storyServersSaveData = default;
			List<StoryServersSaveData> list = default;
			while (true)
			{
				List<StoryServersSaveData> list3;
				int num3;
				StoryServersSaveData storyServersSaveData3;
				List<StoryServersSaveData> list2;
				StoryServersSaveData storyServersSaveData2;
				switch (num)
				{
				case 6:
					num2 = 0;
					goto IL_0056;
				case 5:
					list3 = data;
					num3 = num2;
					storyServersSaveData3 = _data;
					if (TraceRt.On)
					{
						storyServersSaveData4 = storyServersSaveData3;
						num4 = num3;
						list4 = list3;
						num = 7;
						continue;
					}
					goto IL_0172;
				case 9:
					num = ((num2 < data.Count) ? 1 : 8);
					continue;
				case 3:
					list4[num4] = storyServersSaveData4;
					return;
				case 7:
					list3 = list4;
					num3 = num4;
					storyServersSaveData3 = storyServersSaveData4;
					TraceRt.WS((465725486));
					goto IL_0172;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0056;
				case 1:
					num = ((data[num2].storyID != _data.storyID) ? 2 : 5);
					continue;
				case 8:
					list2 = data;
					storyServersSaveData2 = _data;
					if (TraceRt.On)
					{
						storyServersSaveData = storyServersSaveData2;
						list = list2;
						num = 10;
						continue;
					}
					goto IL_0190;
				case 10:
					list2 = list;
					storyServersSaveData2 = storyServersSaveData;
					TraceRt.WS((323828765));
					goto IL_0190;
				case 0:
					{
						list.Add(storyServersSaveData);
						return;
					}
					IL_0190:
					storyServersSaveData = storyServersSaveData2;
					list = list2;
					num = 0;
					continue;
					IL_0056:
					num = 9;
					continue;
					IL_0172:
					storyServersSaveData4 = storyServersSaveData3;
					num4 = num3;
					list4 = list3;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((199082245));
			goto IL_003f;
		}

		public void Remove(int storyID)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_007a;
			IL_007a:
			num = 6;
			goto IL_000b;
			IL_000b:
			List<StoryServersSaveData> list = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				List<StoryServersSaveData> list2;
				int num4;
				switch (num)
				{
				case 1:
					list.RemoveAt(num3);
					return;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00e2;
				case 2:
					if (num2 >= data.Count)
					{
						return;
					}
					num = 4;
					continue;
				case 7:
					list2 = list;
					num4 = num3;
					TraceRt.WS((435785196));
					goto IL_0131;
				case 0:
					list2 = data;
					num4 = num2;
					if (TraceRt.On)
					{
						num3 = num4;
						list = list2;
						num = 7;
						continue;
					}
					goto IL_0131;
				case 6:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00e2;
				case 4:
					{
						num = ((data[num2].storyID != storyID) ? 3 : 0);
						continue;
					}
					IL_00e2:
					num = 2;
					continue;
					IL_0131:
					num3 = num4;
					list = list2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E1((279245358), (storyID));
			goto IL_007a;
		}

		public void Sort()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0049;
			IL_0049:
			num = 3;
			goto IL_0008;
			IL_0008:
			List<StoryServersSaveData> list = default;
			while (true)
			{
				List<StoryServersSaveData> list2;
				switch (num)
				{
				case 2:
					list2 = list;
					TraceRt.WS((ExprUtility.Add((1879332890), (-1649031145))));
					goto IL_0084;
				case 3:
					list2 = data;
					if (TraceRt.On)
					{
						list = list2;
						num = 2;
						continue;
					}
					goto IL_0084;
				case 1:
					{
						list.Sort();
						return;
					}
					IL_0084:
					list = list2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((244739211));
			goto IL_0049;
		}
	}
}
