namespace VGame.UniScript.Impl
{
	public class AT_SetGravityHandler : ASimpleTaskHandler<AT_SetGravity>
	{
		protected override void OnExecute(AT_SetGravity task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0024;
			IL_0024:
			num = 2;
			goto IL_0008;
			IL_0008:
			SimpleMoveComponent simpleMoveComponent3 = default;
			SimpleMoveComponent simpleMoveComponent = default;
			FP fP = default;
			while (true)
			{
				SimpleMoveComponent simpleMoveComponent2;
				FP fP2;
				switch (num)
				{
				case 3:
					simpleMoveComponent2 = simpleMoveComponent3;
					fP2 = ((TbParam)(((Tables)(CfgManager.tables)).TbParam)).JumpGravity;
					goto IL_00b0;
				case 2:
				{
					SimpleMoveComponent simpleMoveComponent4 = ((Entity)(((Task)(task)).Agent<Entity>())).GetComponent<SimpleMoveComponent>();
					if (!task.restoreGravity)
					{
						simpleMoveComponent3 = simpleMoveComponent4;
						num = 4;
					}
					else
					{
						simpleMoveComponent3 = simpleMoveComponent4;
						num = 3;
					}
					continue;
				}
				case 4:
					simpleMoveComponent2 = simpleMoveComponent3;
					fP2 = task.gravity;
					goto IL_00b0;
				case 1:
					{
						((SimpleMoveComponent)(simpleMoveComponent)).Gravity = (fP);
						return;
					}
					IL_00b0:
					fP = fP2;
					simpleMoveComponent = simpleMoveComponent2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((526932025));
			goto IL_0024;
		}
	}
}
