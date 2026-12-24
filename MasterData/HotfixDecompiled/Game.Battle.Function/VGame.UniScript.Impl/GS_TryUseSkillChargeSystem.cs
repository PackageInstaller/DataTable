namespace VGame.UniScript.Impl
{
	public static class GS_TryUseSkillChargeSystem
	{
		public static void OnTriggerPSkill(this GS_TryUseSkillCharge flowNode, Evt_TriggerPSkillEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_00e0;
			IL_00e0:
			num = 3;
			goto IL_0008;
			IL_0008:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (buffGraph != null)
					{
						num = 4;
						continue;
					}
					return;
				case 5:
					if (flowNode.bNeedLevel)
					{
						num = 2;
						continue;
					}
					goto IL_00b1;
				case 1:
					((GS_TryUseSkillCharge)(flowNode)).TriggerPSkill();
					return;
				case 4:
					if (argv.owner == buffGraph.buff.ownerSkill)
					{
						num = 5;
						continue;
					}
					return;
				case 2:
					{
						if (flowNode.levels.Contains(((PassiveSkillInstance)(buffGraph.buff.ownerSkill)).level))
						{
							goto IL_00b1;
						}
						return;
					}
					IL_00b1:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((117006849));
			goto IL_00e0;
		}

		public static void TriggerPSkill(this GS_TryUseSkillCharge flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0077;
			IL_0077:
			num = 3;
			goto IL_000b;
			IL_000b:
			PassiveSkillInstance ownerSkill = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((PassiveSkillInstance)(ownerSkill)).ForceUseCharge((((ValueInput<int>)(flowNode.Value)).value));
					goto IL_006f;
				case 3:
					ownerSkill = (((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph).buff.ownerSkill;
					if (ownerSkill != null)
					{
						num = 0;
						continue;
					}
					goto IL_006f;
				case 4:
					((PassiveSkillInstance)(ownerSkill)).TryUseCharge((-1));
					goto IL_006f;
				case 0:
					num = (flowNode.bOverride ? 1 : 4);
					continue;
				case 2:
					{
						((FlowOutput)(flowNode.successOutput)).Call((Flow.New));
						return;
					}
					IL_006f:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((9200367));
			goto IL_0077;
		}
	}
}
