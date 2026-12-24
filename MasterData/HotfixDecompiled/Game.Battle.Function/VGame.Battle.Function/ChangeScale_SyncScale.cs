namespace VGame.Battle.Function
{
	[Event(SceneType.Current)]
	public class ChangeScale_SyncScale : AEvent<ChangeScale>
	{
		protected override void Run(Scene scene, ChangeScale args)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0052;
			IL_0052:
			num = 2;
			goto IL_0008;
			IL_0008:
			PhysicsComponent physicsComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					physicsComponent = ((Entity)(args.Unit)).GetComponent<PhysicsComponent>();
					if (physicsComponent != null)
					{
						goto IL_001c;
					}
					return;
				case 0:
					((PhysicsComponent)(physicsComponent)).SetCapsuleDimensions((((PhysicsComponent)(physicsComponent)).CapsuleRadius), (((PhysicsComponent)(physicsComponent)).CapsuleHeight), (((PhysicsComponent)(physicsComponent)).CapsuleYOffset));
					return;
				}
				break;
				IL_001c:
				num = 0;
			}
			TraceRt.E0((376616445));
			goto IL_0052;
		}
	}
}
