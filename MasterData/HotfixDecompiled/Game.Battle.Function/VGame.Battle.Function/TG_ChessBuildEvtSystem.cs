namespace VGame.Battle.Function
{
	public static class TG_ChessBuildEvtSystem
	{
		public static void OnFireEvent(this TG_ChessBuildEvt self, Evt_ChessBuildEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((FlowOutput)(self.exec)).Call((default));
				return;
			}
			TraceRt.E0((395607412));
			goto IL_003a;
		}
	}
}
