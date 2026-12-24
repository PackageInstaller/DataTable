namespace VGame.FunctionView
{
	public class StageAnimatorStateNodeHandler : AExecTriggerNodeHandler<StageAnimatorStateNode>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public StageAnimatorStateNode node;

			public Flow flow;

			internal void <Exec>b__0()
			{
				FlowOutput enterOutput = node.enterOutput;
				Flow flow = this.flow;
				TraceRt.ViewEnter((65440941));
				((FlowOutput)(enterOutput)).Call((flow));
				TraceRt.ViewExit();
			}

			internal void <Exec>b__1()
			{
				FlowOutput exitOutput = node.exitOutput;
				Flow flow = this.flow;
				TraceRt.ViewEnter((76596265));
				((FlowOutput)(exitOutput)).Call((flow));
				TraceRt.ViewExit();
			}
		}

		protected override bool RegisterDefaultOutput => (byte)(0) != 0;

		protected override void RegisterCustomPorts(StageAnimatorStateNode node)
		{
			TraceRt.ViewEnter((286033842));
			FlowOutput enterOutput = ((FlowNode)(node)).AddFlowOutput((string)("Enter"), (string)(""));
			TraceRt.ViewExit();
			node.enterOutput = enterOutput;
			TraceRt.ViewEnter((530511753));
			FlowOutput exitOutput = ((FlowNode)(node)).AddFlowOutput((string)("Exit"), (string)(""));
			TraceRt.ViewExit();
			node.exitOutput = exitOutput;
		}

		protected override void Exec(Flow flow, StageAnimatorStateNode node)
		{
			int num = 2;
			Stage stage = default;
			<>c__DisplayClass3_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					stage = StageManager.GetOrCreate((StageNodeUtil.GetStoryID((FlowNode)(obj.node))));
					num = ((stage != null) ? 1 : 3);
					continue;
				case 3:
					Log.LogError((string)("[Stage] 状态监听时舞台创建失败"));
					return;
				case 1:
					((VGame.FunctionView.Stage)(stage)).AddStateListener((obj.node), (string)(obj.node.actorKey), (List<string>)(obj.node.states), ((obj.node.fireOnStart ? ((byte)1) : ((byte)0))) != 0, (System.Action)(new System.Action(obj.<Exec>b__0)), (System.Action)(new System.Action(obj.<Exec>b__1)));
					return;
				}
				obj = new <>c__DisplayClass3_0();
				obj.node = node;
				obj.flow = flow;
				if (!((FlowNode)(obj.node)).isPreparing)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public override void OnGraphStoped(StageAnimatorStateNode node)
		{
			StageManager.Release((StageNodeUtil.GetStoryID((FlowNode)(node))));
		}
	}
}
