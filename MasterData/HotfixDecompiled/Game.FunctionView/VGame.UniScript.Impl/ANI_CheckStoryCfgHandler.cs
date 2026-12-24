namespace VGame.UniScript.Impl
{
	public class ANI_CheckStoryCfgHandler : AFlowNodeHandler<ANI_CheckStoryCfg>
	{
		public override void RegisterPorts(ANI_CheckStoryCfg flowNode)
		{
			FlowHandler flowHandler = Exec;
			TraceRt.ViewEnter((200757488));
			((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(flowHandler), (string)(""));
			TraceRt.ViewExit();
			TraceRt.ViewEnter((299882248));
			FlowOutput output = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
			TraceRt.ViewExit();
			flowNode.output = output;
		}

		public unsafe void Exec(Flow flow)
		{
			int num = 0;
			ANI_CheckStoryCfg aNI_CheckStoryCfg = default;
			while (true)
			{
				switch (num)
				{
				default:
					aNI_CheckStoryCfg = ((Flow*)((nint)(&flow)))->node as ANI_CheckStoryCfg;
					if (!(((Node)(((Flow*)((nint)(&flow)))->node)).rootGraph is BAnimationGraph))
					{
						return;
					}
					break;
				case 1:
				{
					new StoryData();
					new StoryDialogueNode().dialogueID = aNI_CheckStoryCfg.DialogueNodeID;
					FlowOutput output = aNI_CheckStoryCfg.output;
					Flow flow2 = flow;
					TraceRt.ViewEnter((232409768));
					((FlowOutput)(output)).Call((flow2));
					TraceRt.ViewExit();
					return;
				}
				}
				num = 1;
			}
		}
	}
}
