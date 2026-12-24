namespace VGame.Battle.Function
{
	public class AT_ChangeChessNumMultipleHandler : ASimpleTaskHandler<AT_ChangeChessNumMultiple>
	{
		protected override void OnExecute(AT_ChangeChessNumMultiple task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 0;
			goto IL_0008;
			IL_0008:
			DetailChess detailChess = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((DetailChess)(detailChess)).SetNumMultiple((task.Value));
					return;
				case 0:
					detailChess = ((Task)(task)).Agent<DetailChess>();
					if (detailChess != null)
					{
						goto IL_0059;
					}
					return;
				}
				break;
				IL_0059:
				num = 2;
			}
			TraceRt.E0((45336104));
			goto IL_001c;
		}
	}
}
