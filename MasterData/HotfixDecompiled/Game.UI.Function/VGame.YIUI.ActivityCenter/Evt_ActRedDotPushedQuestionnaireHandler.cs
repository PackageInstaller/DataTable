namespace VGame.YIUI.ActivityCenter
{
	[Event(SceneType.Client)]
	public class Evt_ActRedDotPushedQuestionnaireHandler : AEvent<Evt_RedDotPushed>
	{
		protected override void Run(Scene scene, Evt_RedDotPushed a)
		{
			int num = 1;
			int num2 = default;
			List<int> list = default;
			RepeatedField<int> repeatedField = default;
			ZoneRedPoint zoneRedPoint = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 >= a.RedPoints.Count)
					{
						if (list == null)
						{
							return;
						}
						num = 6;
					}
					else
					{
						num = 7;
					}
					continue;
				default:
					if (a.RedPoints == null)
					{
						return;
					}
					num = 9;
					continue;
				case 0:
					repeatedField = ((ZoneRedPoint)(zoneRedPoint)).RedSysList;
					if (repeatedField != null)
					{
						num = 8;
						continue;
					}
					goto IL_011e;
				case 8:
					if (((RepeatedField<int>)(repeatedField)).Count == 0)
					{
						goto IL_011e;
					}
					if (list == null)
					{
						num = 4;
						continue;
					}
					goto IL_0155;
				case 6:
					QuestionnaireCollectActivity.OnActRedDotPushed((List<int>)(list));
					return;
				case 2:
					if (((ZoneRedPoint)(zoneRedPoint)).RedPointId == 51)
					{
						num = 0;
						continue;
					}
					goto IL_011e;
				case 4:
					list = new List<int>(((RepeatedField<int>)(repeatedField)).Count);
					goto IL_0155;
				case 7:
					zoneRedPoint = a.RedPoints[num2];
					if (zoneRedPoint != null)
					{
						num = 2;
						continue;
					}
					goto IL_011e;
				case 5:
					list.AddRange(repeatedField);
					goto IL_011e;
				case 9:
					list = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 10:
					{
						num2 = ExprUtility.Add((num2), (1));
						break;
					}
					IL_011e:
					num = 10;
					continue;
					IL_0155:
					num = 5;
					continue;
				}
				num = 3;
			}
		}
	}
}
