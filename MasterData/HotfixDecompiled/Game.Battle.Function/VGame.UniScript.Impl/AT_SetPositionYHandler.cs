namespace VGame.UniScript.Impl
{
	public class AT_SetPositionYHandler : ASimpleTaskHandler<AT_SetPositionY>
	{
		protected override void OnExecute(AT_SetPositionY task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				Unit unit = ((Task)(task)).Agent<Unit>();
				TSVector tSVector = ((Unit)(unit)).Position;
				tSVector.y = task.y;
				((PhysicsComponent)(((Entity)(unit)).GetComponent<PhysicsComponent>())).SetPosition((tSVector), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				return;
			}
			}
			TraceRt.E0((0x1D89A7A ^ 202535403));
			goto IL_002f;
		}
	}
}
