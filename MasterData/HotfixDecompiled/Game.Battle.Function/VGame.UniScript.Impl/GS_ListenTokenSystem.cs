namespace VGame.UniScript.Impl
{
	public static class GS_ListenTokenSystem
	{
		public static void OnTokenCommon(this GS_ListenToken self, Evt_TokenCommon argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002d;
			IL_002d:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (argv.pSkill != null)
					{
						goto IL_0041;
					}
					return;
				case 2:
					((FlowOutput)(self.output)).Call((default));
					return;
				}
				break;
				IL_0041:
				num = 2;
			}
			TraceRt.E0((460102795));
			goto IL_002d;
		}
	}
}
