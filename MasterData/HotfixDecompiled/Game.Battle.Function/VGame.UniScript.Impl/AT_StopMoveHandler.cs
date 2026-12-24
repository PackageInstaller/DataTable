namespace VGame.UniScript.Impl
{
	public class AT_StopMoveHandler : ASimpleTaskHandler<AT_StopMove>
	{
		protected override void OnExecute(AT_StopMove task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((PhysicsComponent)(((Entity)(((Task)(task)).Agent<Entity>())).GetComponent<PhysicsComponent>())).Stop();
				return;
			}
			TraceRt.E0((ExprUtility.Xor((-919676128), (-920157497))));
			goto IL_0038;
		}
	}
}
