namespace VGame.FunctionView
{
	public class DisplayCameraJumpRouteNodeHandler : AExecTriggerNodeHandler<DisplayCameraJumpRouteNode>
	{
		protected override bool RegisterDefaultOutput => (byte)(0) != 0;

		protected override void RegisterCustomPorts(DisplayCameraJumpRouteNode flowNode)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					flowNode.slotOutputs = new FlowOutput[flowNode.outputCount];
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 1:
				{
					FlowOutput[] slotOutputs = flowNode.slotOutputs;
					int num3 = num2;
					string text = ZString.Format((string)("Out{0}"), (num2));
					TraceRt.ViewEnter((ExprUtility.Add((453818871), (-187001827))));
					FlowOutput flowOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)(text), (string)(""));
					TraceRt.ViewExit();
					slotOutputs[num3] = flowOutput;
					num2 += 1;
					break;
				}
				case 0:
					if (num2 < flowNode.outputCount)
					{
						num = 1;
						continue;
					}
					return;
				}
				num = 0;
			}
		}

		protected override void Exec(Flow flow, DisplayCameraJumpRouteNode node)
		{
			int num = 0;
			int pendingTargetSlotIndex = default;
			FlowOutput flowOutput2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					Log.Warning((string)(ZString.Format((string)("[DisplayCameraJumpRoute]槽位 {0} 的出口未注册，跳转中断"), (pendingTargetSlotIndex))));
					return;
				case 5:
					if (pendingTargetSlotIndex >= 0)
					{
						num = 6;
						continue;
					}
					goto IL_0046;
				case 2:
					if (node.slotOutputs.Length == 0)
					{
						return;
					}
					num = 5;
					continue;
				case 6:
					if (pendingTargetSlotIndex < node.slotOutputs.Length)
					{
						num = 1;
						continue;
					}
					goto IL_0046;
				case 3:
					Log.Warning((string)(ZString.Format((string)("[DisplayCameraJumpRoute]目标槽位 {0} 超出出口范围 [0,{1})，跳转中断"), (pendingTargetSlotIndex), (node.slotOutputs.Length))));
					return;
				case 1:
					flowOutput2 = node.slotOutputs[pendingTargetSlotIndex];
					num = ((flowOutput2 != null) ? 7 : 4);
					continue;
				case 7:
					{
						FlowOutput flowOutput = flowOutput2;
						TraceRt.ViewEnter((ExprUtility.Xor((1042415705), (907315199))));
						((FlowOutput)(flowOutput)).Call((flow));
						TraceRt.ViewExit();
						return;
					}
					IL_0046:
					num = 3;
					continue;
				}
				pendingTargetSlotIndex = DisplayCameraJumpRouter.PendingTargetSlotIndex;
				DisplayCameraJumpRouter.PendingTargetSlotIndex = -1;
				if (node.slotOutputs != null)
				{
					num = 2;
					continue;
				}
				return;
			}
		}
	}
}
