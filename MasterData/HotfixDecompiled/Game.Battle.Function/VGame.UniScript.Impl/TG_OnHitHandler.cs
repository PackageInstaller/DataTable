namespace VGame.UniScript.Impl
{
	public class TG_OnHitHandler : AFlowNodeHandler<TG_OnHit>
	{
		public override void RegisterPorts(TG_OnHit self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_005d;
			IL_005d:
			num = 0;
			goto IL_0008;
			IL_0008:
			FlowOutput flowOutput = default;
			TG_OnHit tG_OnHit = default;
			while (true)
			{
				TG_OnHit tG_OnHit2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 0:
					tG_OnHit2 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tG_OnHit = tG_OnHit2;
						num = 2;
						continue;
					}
					goto IL_0088;
				case 2:
					tG_OnHit2 = tG_OnHit;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (448023371));
					goto IL_0088;
				case 1:
					{
						tG_OnHit.Out = flowOutput;
						return;
					}
					IL_0088:
					flowOutput = flowOutput2;
					tG_OnHit = tG_OnHit2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((5712754));
			goto IL_005d;
		}
	}
}
