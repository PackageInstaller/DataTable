namespace VGame.UniScript.Impl
{
	public static class CLIP_OnGroundedSystem
	{
		public static void OnGroundedState(this CLIP_OnGrounded clip, Evt_GroundedState evt)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0049;
			IL_0049:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((EventClip)(clip)).Trigger();
				return;
			}
			TraceRt.E0((ExprUtility.Multiply((-1634318197), (-949526813))));
			goto IL_0049;
		}
	}
}
