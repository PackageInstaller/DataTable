namespace Game.Base.UniScript.FlowCanvas
{
	public static class FlowReviewBranchSelector
	{
		public static bool TryGet(IUniAgent agent, out IFlowReviewAgent review)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 3;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((IFlowReviewAgent)(review)).ShouldReviewSelectReachableBranch;
				case 3:
					review = agent as IFlowReviewAgent;
					num = ((review == null) ? 1 : 0);
					continue;
				case 1:
					return (byte)(0) != 0;
				}
				break;
			}
			TraceRt.E0((0x288915BA ^ 733889643));
			goto IL_0029;
		}

		public static FlowOutput Resolve(IFlowReviewAgent review, FlowOutput natural, FlowOutput a, FlowOutput b)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0076;
			IL_0076:
			num = 3;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (FlowReviewBranchSelector.IsReachable((IFlowReviewAgent)(review), (FlowOutput)(b)))
					{
						return b;
					}
					return natural;
				case 3:
					if (FlowReviewBranchSelector.IsReachable((IFlowReviewAgent)(review), (FlowOutput)(natural)))
					{
						return natural;
					}
					num = 2;
					continue;
				case 2:
					if (!FlowReviewBranchSelector.IsReachable((IFlowReviewAgent)(review), (FlowOutput)(a)))
					{
						num = 0;
						continue;
					}
					return a;
				}
				break;
			}
			TraceRt.E0((137215763));
			goto IL_0076;
		}

		public static FlowOutput Resolve(IFlowReviewAgent review, FlowOutput natural, FlowOutput[] cases, FlowOutput defaultCase)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0033;
			IL_0033:
			num = 0;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = (FlowReviewBranchSelector.IsReachable((IFlowReviewAgent)(review), (FlowOutput)(cases[num2])) ? 3 : 7);
					continue;
				case 0:
					if (FlowReviewBranchSelector.IsReachable((IFlowReviewAgent)(review), (FlowOutput)(natural)))
					{
						return natural;
					}
					if (cases != null)
					{
						num = 2;
						continue;
					}
					goto IL_0077;
				case 1:
					if (FlowReviewBranchSelector.IsReachable((IFlowReviewAgent)(review), (FlowOutput)(defaultCase)))
					{
						return defaultCase;
					}
					return natural;
				case 3:
					return cases[num2];
				case 2:
					num2 = 0;
					goto IL_004c;
				case 5:
					if (num2 < cases.Length)
					{
						num = 6;
						continue;
					}
					goto IL_0077;
				case 7:
					{
						num2 = ExprUtility.Add((num2), (1));
						goto IL_004c;
					}
					IL_004c:
					num = 5;
					continue;
					IL_0077:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((215180767));
			goto IL_0033;
		}

		public static FlowOutput Resolve(IFlowReviewAgent review, FlowOutput natural, List<FlowOutput> cases)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0058;
			IL_0058:
			num = 4;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (!FlowReviewBranchSelector.IsReachable((IFlowReviewAgent)(review), (FlowOutput)(natural)))
					{
						if (cases != null)
						{
							num = 3;
							continue;
						}
						goto IL_00e6;
					}
					return natural;
				case 5:
					if (num2 >= cases.Count)
					{
						goto IL_00e6;
					}
					num = 6;
					continue;
				case 6:
					num = (FlowReviewBranchSelector.IsReachable((IFlowReviewAgent)(review), (FlowOutput)(cases[num2])) ? 0 : 2);
					continue;
				case 2:
					num2 += 1;
					goto IL_0060;
				case 3:
					num2 = 0;
					goto IL_0060;
				case 0:
					{
						return cases[num2];
					}
					IL_0060:
					num = 5;
					continue;
					IL_00e6:
					return natural;
				}
				break;
			}
			TraceRt.E0((359993652));
			goto IL_0058;
		}

		private static bool IsReachable(IFlowReviewAgent review, FlowOutput pin)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0039;
			IL_0039:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((pin == null) ? 3 : 2);
					continue;
				case 2:
					return ((IFlowReviewAgent)(review)).IsReviewPinReachable((FlowOutput)(pin));
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				break;
			}
			TraceRt.E0((347979768));
			goto IL_0039;
		}
	}
}
