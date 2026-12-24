namespace VGame.UniScript.Impl
{
	public class CT_CheckVkeyInputHandler : AConditionTaskHandler<CT_CheckVkeyInput>
	{
		protected override bool OnCheck(CT_CheckVkeyInput task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_0164;
			IL_0164:
			num = 4;
			goto IL_000c;
			IL_000c:
			SkillComponent skillComponent = default;
			EInputKey eInputKey = default;
			FSMComponent fSMComponent = default;
			Entity entity = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 2:
					return ((HashSet<EInputKey>)(((SkillComponent)(skillComponent)).AbortInput)).Contains((EInputKey)((int)eInputKey));
				case 5:
					fSMComponent = ((Entity)(entity)).GetComponent<FSMComponent>();
					skillComponent = ((Entity)(entity)).GetComponent<SkillComponent>();
					eInputKey = BattleScriptComponentSystem.GetInputKey((string)(task.VKey));
					if (((FSM)(((FSMComponent)(fSMComponent)).Fsm)).currentState.tag != (1))
					{
						num = 0;
						continue;
					}
					goto IL_0126;
				case 4:
					entity = ((Entity)(((Task)(task)).Agent<Entity>())).GetRelativeEntity((((byte)(0))) != 0, ((task.BEnemy ? ((byte)1) : ((byte)0))) != 0);
					num = ((entity == null) ? 6 : 5);
					continue;
				case 0:
					if (((FSM)(((FSMComponent)(fSMComponent)).Fsm)).currentState.tag != 2)
					{
						num = 2;
						continue;
					}
					goto IL_0126;
				case 6:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0126:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((388397492));
			goto IL_0164;
		}
	}
}
