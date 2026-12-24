namespace VGame.UniScript.Impl
{
	public static class TG_OnHitSystem
	{
		public static void Execute(this TG_OnHit self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((FlowOutput)(self.Out)).Call((default));
				return;
			}
			TraceRt.E0((170973621));
			goto IL_0020;
		}
	}
}
