namespace VGame.UniScript.Impl
{
	public class CT_RandomProbabilityHandler : AConditionTaskHandler<CT_RandomProbability>
	{
		protected override bool OnCheck(CT_RandomProbability task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				FP fP = (1);
				Unit unit = ((Task)(task)).Agent<Unit>();
				(0);
				TSRandom tSRandom = ((EngineRuntime)(((ITaskSystem)(((Task)(task)).ownerSystem)).engine)).random;
				TraceRt.Rand((272675457));
				FP fP2 = ((TSRandom)(tSRandom)).NextFP();
				FP fP3 = ((NumericComponent)(((Entity)(unit)).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)((int)task.numericID));
				return (fP2) >= ((fP) - (fP3));
			}
			}
			TraceRt.E0((201163388));
			goto IL_0018;
		}
	}
}
