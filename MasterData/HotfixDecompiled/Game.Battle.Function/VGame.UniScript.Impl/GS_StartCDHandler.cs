namespace VGame.UniScript.Impl
{
	public class GS_StartCDHandler : AFlowNodeHandler<GS_StartCD>
	{
		public override void RegisterPorts(GS_StartCD flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				FlowOutput outPut = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
				((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)((FlowHandler)((Flow f) =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 1;
						goto IL_0008;
					}
					goto IL_0029;
					IL_0029:
					num2 = 0;
					goto IL_0008;
					IL_0008:
					switch (num2)
					{
					case 0:
						((BBParameter<FP>)(flowNode.RefTime)).value = (((Node)(flowNode)).BattleMainFixedTime());
						((FlowOutput)(outPut)).Call((f));
						return;
					}
					TraceRt.E0((384839072));
					goto IL_0029;
				})), (string)(""));
				return;
			}
			}
			TraceRt.E0((228569398));
			goto IL_0031;
		}
	}
}
