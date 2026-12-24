namespace VGame.Battle.Function
{
	[VKeyProcess(18)]
	public class MoveHandler : IVKeyHandler
	{
		public void Handle(VKeyProcessorContext comp, SyncFrame frame, SyncCmd cmd, TeamEntity team)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0054;
			IL_0054:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (team != null)
					{
						goto IL_004c;
					}
					return;
				case 0:
				{
					TSVector tSVector = new TSVector(cmd.args[0], cmd.args[1], cmd.args[2]);
					tSVector = (tSVector) / ((10000));
					((TeamInputComponent)(((Entity)(team)).GetComponent<TeamInputComponent>())).SetInputValue((EInputKey)(cmd.vkey), (tSVector));
					return;
				}
				}
				break;
				IL_004c:
				num = 0;
			}
			TraceRt.E0((0x18BCD98E ^ 530516779));
			goto IL_0054;
		}
	}
}
