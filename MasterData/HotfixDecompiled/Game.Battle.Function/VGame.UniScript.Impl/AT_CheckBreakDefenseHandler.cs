namespace VGame.UniScript.Impl
{
	public class AT_CheckBreakDefenseHandler : ASimpleTaskHandler<AT_CheckBreakDefense>
	{
		protected override void OnExecute(AT_CheckBreakDefense task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 1;
			goto IL_0008;
			IL_0008:
			FSMComponent fSMComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((FSMComponent)(fSMComponent)).DoBreakDefense = (((byte)(0))) != 0;
					((FSMComponent)(fSMComponent)).TryManualCondition((EInputKey)(28));
					return;
				case 1:
					fSMComponent = ((Entity)(((Task)(task)).Agent<Entity>())).GetComponent<FSMComponent>();
					if (((FSMComponent)(fSMComponent)).DoBreakDefense)
					{
						goto IL_004d;
					}
					return;
				}
				break;
				IL_004d:
				num = 0;
			}
			TraceRt.E0((22877443));
			goto IL_001c;
		}
	}
}
