namespace VGame.Battle.Function
{
	public static class TTG_PSkillInitEvtSystem
	{
		public static void OnFireEvent(this TG_PSkillInitEvt self, Evt_PSkillInitEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_003f;
			IL_003f:
			num = 1;
			goto IL_0008;
			IL_0008:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((FlowOutput)(self.exec)).Call((default));
					return;
				case 1:
					buffGraph = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (buffGraph != null)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					if (buffGraph.buff == argv.buff)
					{
						num = 0;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((409239245));
			goto IL_003f;
		}
	}
}
