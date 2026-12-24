namespace VGame.UniScript.Impl
{
	public class AT_AddBuffHandler : ASimpleTaskHandler<AT_AddBuff>
	{
		protected override void OnExecute(AT_AddBuff task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((BuffComponent)(((Entity)(((Entity)(((Task)(task)).Agent<Unit>())).GetRelativeEntity(((task.IsTeam ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0))).GetComponent<BuffComponent>())).AddBuff((task.BuffId), (1), (IBlackboard)(null), (PassiveSkillInstance)(null), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				return;
			}
			TraceRt.E0((521950197));
			goto IL_0018;
		}
	}
}
