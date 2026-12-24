namespace VGame.UniScript.Impl
{
	public class CT_CheckTokenFlagHandler : AConditionTaskHandler<CT_CheckTokenFlag>
	{
		protected override bool OnCheck(CT_CheckTokenFlag task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				CToken cToken = ((ETokenType)((int)task.Type)).GetTokenCfg((0));
				return ExprUtility.And(((int)((CToken)(cToken)).TokenFlag), ((int)task.Flag)) == (int)((CToken)(cToken)).TokenFlag;
			}
			}
			TraceRt.E0((ExprUtility.Xor((911537237), (1011163415))));
			goto IL_0029;
		}
	}
}
