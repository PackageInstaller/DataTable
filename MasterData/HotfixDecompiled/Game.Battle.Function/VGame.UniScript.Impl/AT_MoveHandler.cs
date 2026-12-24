namespace VGame.UniScript.Impl
{
	public class AT_MoveHandler : ASimpleTaskHandler<AT_Move>
	{
		protected override void OnExecute(AT_Move task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0061;
			IL_0061:
			num = 1;
			goto IL_0008;
			IL_0008:
			Entity entity = default;
			SimpleMoveComponent simpleMoveComponent2 = default;
			TSVector velocity = default;
			while (true)
			{
				SimpleMoveComponent simpleMoveComponent3;
				switch (num)
				{
				case 3:
					((PhysicsComponent)(((Entity)(entity)).GetComponent<PhysicsComponent>())).Stop();
					goto IL_0042;
				case 1:
					entity = ((Task)(task)).Agent<Entity>();
					if (task.overrideVelocity)
					{
						num = 3;
						continue;
					}
					goto IL_0042;
				case 4:
				{
					simpleMoveComponent3 = simpleMoveComponent2;
					TSRandom tSRandom = ((EngineRuntime)(((ITaskSystem)(((Task)(task)).ownerSystem)).engine)).random;
					FP x = task.minVelocity.x;
					FP x2 = task.maxVelocity.x;
					TraceRt.Rand((327494594));
					velocity.x = ((TSRandom)(tSRandom)).RandBetween((x), (x2));
					TSRandom tSRandom2 = ((EngineRuntime)(((ITaskSystem)(((Task)(task)).ownerSystem)).engine)).random;
					FP y = task.minVelocity.y;
					FP y2 = task.maxVelocity.y;
					TraceRt.Rand((ExprUtility.Xor((-1960672180), (-2010134657))));
					velocity.y = ((TSRandom)(tSRandom2)).RandBetween((y), (y2));
					TSRandom tSRandom3 = ((EngineRuntime)(((ITaskSystem)(((Task)(task)).ownerSystem)).engine)).random;
					FP z = task.minVelocity.z;
					FP z2 = task.maxVelocity.z;
					TraceRt.Rand((495938304));
					velocity.z = ((TSRandom)(tSRandom3)).RandBetween((z), (z2));
					goto IL_01db;
				}
				case 0:
					simpleMoveComponent3 = ((Entity)(entity)).GetComponent<SimpleMoveComponent>();
					velocity = task.velocity;
					if (task.randomVelocity)
					{
						simpleMoveComponent2 = simpleMoveComponent3;
						num = 4;
						continue;
					}
					goto IL_01db;
				case 5:
					{
						SimpleMoveComponent simpleMoveComponent = simpleMoveComponent2;
						((SimpleMoveComponent)(simpleMoveComponent)).AddForceVelocityRelative((velocity), (EVelocitySource)(ExprUtility.Multiply((-1691519837), (0))));
						((SimpleMoveComponent)(simpleMoveComponent)).GravityRate = (task.gravityRate);
						((SimpleMoveComponent)(simpleMoveComponent)).FrictionRate = (task.fRate);
						return;
					}
					IL_01db:
					simpleMoveComponent2 = simpleMoveComponent3;
					num = 5;
					continue;
					IL_0042:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((139388055));
			goto IL_0061;
		}
	}
}
