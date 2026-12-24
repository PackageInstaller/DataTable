namespace VGame.Battle.Function
{
	public class AT_DispatchPSkillEventHandler : ASimpleTaskHandler<AT_DispatchPSkillEvent>
	{
		protected override void OnExecute(AT_DispatchPSkillEvent task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0047;
			IL_0047:
			num = 0;
			goto IL_0008;
			IL_0008:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					PassiveSkillInstance ownerSkill = buffGraph.buff.ownerSkill;
					((EventDispatcherComponent)(((Entity)(((Task)(task)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_PSkillEvent
					{
						slotType = ((PassiveSkillInstance)(ownerSkill)).slotType,
						owner = buffGraph.buff.owner,
						skillID = ((PassiveSkillInstance)(ownerSkill)).skillID,
						level = ((PassiveSkillInstance)(ownerSkill)).level,
						pSkillEvent = task.Event
					}));
					return;
				}
				case 0:
					buffGraph = ((Task)(task)).RootGraph<VGame.Battle.Model.BuffGraph>();
					if (buffGraph != null)
					{
						goto IL_001c;
					}
					return;
				}
				break;
				IL_001c:
				num = 2;
			}
			TraceRt.E0((443647302));
			goto IL_0047;
		}
	}
}
