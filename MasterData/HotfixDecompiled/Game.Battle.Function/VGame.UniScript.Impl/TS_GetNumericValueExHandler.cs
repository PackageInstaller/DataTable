namespace VGame.UniScript.Impl
{
	public class TS_GetNumericValueExHandler : AFlowNodeHandler<TS_GetNumericValue>
	{
		public override void RegisterPorts(TS_GetNumericValue flowNode)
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
				((FlowNode)(flowNode)).AddValueOutput((string)("Value"), (ValueHandler<FP>)((ValueHandler<FP>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 1;
						goto IL_000c;
					}
					goto IL_00b8;
					IL_00b8:
					num2 = 8;
					goto IL_000c;
					IL_000c:
					ENumericOwner eNumericOwner = default;
					Numeric numeric = default;
					bool flag = default;
					NumericComponent numericComponent = default;
					Entity entity = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							if (eNumericOwner == (ENumericOwner)2)
							{
								num2 = 0;
								continue;
							}
							goto IL_0275;
						case 6:
							Log.Error((string)(ZString.Format((string)("TS_GetNumericValue isTeam配置错误 {0}是队伍属性 GraphID {1}"), (string)(((Numeric)(numeric)).Name), (((Node)(flowNode)).graph._graphId))));
							flag = (byte)(1) != 0;
							goto IL_0275;
						case 7:
							return ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)((int)flowNode.numericId));
						case 11:
							if (flowNode.isTeam)
							{
								num2 = 3;
								continue;
							}
							goto IL_0275;
						case 8:
							entity = ((ATargetScriptBase)(flowNode)).Owner<Entity>();
							num2 = ((entity == null) ? 10 : 9);
							continue;
						case 4:
							numericComponent = ((Entity)(((Entity)(entity)).GetRelativeEntity(((flag ? ((byte)1) : ((byte)0))) != 0, ((flowNode.isEnemy ? ((byte)1) : ((byte)0))) != 0))).GetComponent<NumericComponent>();
							num2 = ((!flowNode.isPercent) ? 7 : 2);
							continue;
						case 9:
							flag = flowNode.isTeam;
							numeric = ((TbNumeric)(((Tables)(CfgManager.tables)).TbNumeric)).GetOrDefault((ENumericId)((int)flowNode.numericId));
							eNumericOwner = ((Numeric)(numeric)).Owner;
							num2 = ((eNumericOwner != (ENumericOwner)(1)) ? 5 : 11);
							continue;
						case 3:
							Log.Error((string)(ZString.Format((string)("TS_GetNumericValue isTeam配置错误 {0}不是队伍属性 GraphID {1}"), (string)(((Numeric)(numeric)).Name), (((Node)(flowNode)).graph._graphId))));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							goto IL_0275;
						case 10:
							return (ExprUtility.Multiply((-1691519837), (0)));
						case 0:
							if (!flowNode.isTeam)
							{
								num2 = 6;
								continue;
							}
							goto IL_0275;
						case 2:
							{
								return ((NumericComponent)(numericComponent)).GetCurrentPercent(((int)flowNode.numericId));
							}
							IL_0275:
							num2 = 4;
							continue;
						}
						break;
					}
					TraceRt.E0((442025306));
					goto IL_00b8;
				})), (string)(""));
				return;
			}
			TraceRt.E0((168029201));
			goto IL_0031;
		}
	}
}
