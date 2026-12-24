namespace VGame.UniScript.Impl
{
	public class AT_PushEnemyHandler : ASimpleTaskHandler<AT_PushEnemy>
	{
		protected override void OnExecute(AT_PushEnemy task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_00ba;
			IL_00ba:
			num = 1;
			goto IL_000c;
			IL_000c:
			Unit unit = default;
			Unit unit2 = default;
			SimpleMoveComponent simpleMoveComponent = default;
			TSVector tSVector2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					unit = ((Task)(task)).Agent<Unit>();
					unit2 = BattleUtil.GetEnemyTarget((Unit)(unit));
					((PhysicsComponent)(((Entity)(unit2)).GetComponent<PhysicsComponent>())).Stop();
					simpleMoveComponent = ((Entity)(unit2)).GetComponent<SimpleMoveComponent>();
					tSVector2 = (((Unit)(unit2)).Position) - (((Unit)(unit)).Position);
					if ((tSVector2) == (TSVector.zero))
					{
						num = 2;
						continue;
					}
					goto IL_00c6;
				case 2:
					tSVector2 = ((-1)) * (((Unit)(unit2)).Forward);
					goto IL_00c6;
				case 3:
					{
						TSVector tSVector = ((TSMath.Abs((task.powerXz))) * (tSVector2)) + ((task.powerY) * (TSVector.up));
						((SimpleMoveComponent)(simpleMoveComponent)).FrictionRate = ((task.friction) / (((SimpleMoveComponent)(simpleMoveComponent)).FrictionAcceleration));
						((SimpleMoveComponent)(simpleMoveComponent)).AddForceVelocity((tSVector), (EVelocitySource)(0));
						((PhysicsComponent)(((Entity)(unit)).GetComponent<PhysicsComponent>())).Stop();
						return;
					}
					IL_00c6:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((103304951));
			goto IL_00ba;
		}
	}
}
