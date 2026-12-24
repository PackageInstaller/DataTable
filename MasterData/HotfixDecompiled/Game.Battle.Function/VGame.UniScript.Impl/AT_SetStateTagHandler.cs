namespace VGame.UniScript.Impl
{
	public class AT_SetStateTagHandler : ASimpleTaskHandler<AT_SetStateTag>
	{
		protected override void OnExecute(AT_SetStateTag task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 0;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			BattleScriptComponent battleScriptComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					unit = ((Task)(task)).Agent<Unit>();
					battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					num = ((((Unit)(unit)).Type == (EEntityType)3) ? 3 : 1);
					continue;
				case 3:
					((PuppetOwnerComponent)(((Entity)(((Unit)(unit)).RootUnit)).GetComponent<PuppetOwnerComponent>())).SetPuppetState((Unit)(unit), (EStateTag)((int)task.StateTag), ((task.bSet ? ((byte)1) : ((byte)0))) != 0);
					((BattleScriptComponent)(battleScriptComponent)).SetStateTag((Unit)(((Unit)(unit)).RootUnit), (EStateTag)((int)task.StateTag), ((task.bSet ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 1:
					((BattleScriptComponent)(battleScriptComponent)).SetStateTag((Unit)(unit), (EStateTag)((int)task.StateTag), ((task.bSet ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				break;
			}
			TraceRt.E0((19876375));
			goto IL_0031;
		}
	}
}
