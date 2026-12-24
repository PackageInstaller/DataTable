namespace VGame.UniScript.Impl
{
	public class AT_UpdateTacticUIHandler : ASimpleTaskHandler<AT_UpdateTacticUI>
	{
		public override bool AllowOnWorker => (byte)(0) != 0;

		protected override void OnExecute(AT_UpdateTacticUI task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_0120;
			IL_0120:
			num = 0;
			goto IL_000c;
			IL_000c:
			TacticPassiveSkill tacticPassiveSkill = default;
			TeamEntity teamEntity = default;
			int teamNum = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					TacticPassiveSkill tacticPassiveSkill2 = tacticPassiveSkill;
					((EventDispatcherComponent)(((Entity)(((Entity)(teamEntity)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_TacticUIView
					{
						team = teamEntity,
						TeamId = ((TeamEntity)(teamEntity)).TeamId,
						teamNum = teamNum,
						text = ((PassiveSkill)(tacticPassiveSkill2)).Name,
						maxNum = task.maxNum,
						curNum = task.curNum,
						anim = task.anim,
						type = ((TacticPassiveSkill)(tacticPassiveSkill2)).TactiUIType
					}));
					return;
				}
				case 0:
					buffGraph = ((Task)(task)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (buffGraph != null)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					teamEntity = ((Entity)(((Task)(task)).Agent<Entity>())).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0) as TeamEntity;
					teamNum = ((BattleScriptComponent)(((Entity)(((Entity)(teamEntity)).CurrentScene())).GetComponent<BattleScriptComponent>())).GetTeamIdx((TeamEntity)(teamEntity));
					tacticPassiveSkill = ((PassiveSkillInstance)(buffGraph.buff.ownerSkill)).GetConf() as TacticPassiveSkill;
					if (tacticPassiveSkill != null)
					{
						num = 3;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((421808915));
			goto IL_0120;
		}
	}
}
