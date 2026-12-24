namespace VGame.Battle.Function
{
	public static class TG_BoardBuildEvtSystem
	{
		public static void OnFireEvent(this TG_BoardBuildEvt self, Evt_BoardBuildEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((FlowOutput)(self.exec)).Call((default));
				return;
			}
			TraceRt.E0((18995464));
			goto IL_0021;
		}
	}
}
