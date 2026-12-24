namespace VGame.UniScript.Impl
{
	public class AT_RotationCorrectionHandler : ASimpleTaskHandler<AT_RotationCorrection>
	{
		protected override void OnExecute(AT_RotationCorrection task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				BattleUtil.RotationCorrection((Unit)(((Task)(task)).Agent<Unit>()), (AT_RotationCorrection.ERotateTarget)((int)task.rotateTargetType), (task.AngleLimit), (task.frames), ((task.Invert ? ((byte)1) : ((byte)0))) != 0, ((task.bHurt ? ((byte)1) : ((byte)0))) != 0);
				return;
			}
			TraceRt.E0((197294841));
			goto IL_0021;
		}
	}
}
