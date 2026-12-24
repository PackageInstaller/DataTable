namespace VGame.Battle.Function
{
	public static class TTG_PSkillUnInitEvtSystem
	{
		public static void OnFireEvent(this TG_PSkillUnInitEvt self, Evt_PSkillUnInitEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0050;
			IL_0050:
			num = 2;
			goto IL_0008;
			IL_0008:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					buffGraph = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (buffGraph != null)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					if (buffGraph.buff == argv.buff)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((FlowOutput)(self.exec)).Call((default));
					return;
				}
				break;
			}
			TraceRt.E0((279509804));
			goto IL_0050;
		}
	}
}
