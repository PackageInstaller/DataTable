namespace VGame.Battle.Function
{
	public static class TG_IvokeAllPSkillFinishSystem
	{
		public static void OnFireEvent(this TG_IvokeAllPSkillFinish self, Evt_IvokeAllPSkillFinish argv)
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
				((FlowOutput)(self.exec)).Call((default));
				return;
			}
			TraceRt.E0((393036601));
			goto IL_0020;
		}
	}
}
