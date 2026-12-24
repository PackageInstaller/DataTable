namespace VGame.Battle.Function
{
	[FriendOf(typeof(DetailBoard))]
	public class CT_CheckFeatureActivatedHandler : AConditionTaskHandler<CT_CheckFeatureActivated>
	{
		protected override bool OnCheck(CT_CheckFeatureActivated task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_006a;
			IL_006a:
			num = 3;
			goto IL_0008;
			IL_0008:
			DetailChess detailChess = default;
			DetailBoard detailBoard = default;
			FeatureBuildConf value = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					detailChess = ((Task)(task)).Agent<DetailChess>();
					detailBoard = ((Task)(task)).Agent<DetailBoard>();
					if (detailChess != null)
					{
						num = 1;
						continue;
					}
					goto IL_0079;
				case 2:
					return value.bSelected;
				case 4:
					num = (detailBoard.curData.Features.TryGetValue(task.FeatureID, out value) ? 2 : 0);
					continue;
				case 1:
					detailBoard = ((Entity)(detailChess)).GetParent<DetailBoard>();
					goto IL_0079;
				case 0:
					{
						return (byte)(0) != 0;
					}
					IL_0079:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((506614173));
			goto IL_006a;
		}
	}
}
