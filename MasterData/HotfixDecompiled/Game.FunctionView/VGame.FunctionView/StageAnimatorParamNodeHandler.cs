namespace VGame.FunctionView
{
	public class StageAnimatorParamNodeHandler : AExecTriggerNodeHandler<StageAnimatorParamNode>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public StageAnimatorParamNode node;

			public Flow flow;

			internal void <Exec>b__0()
			{
				FlowOutput output = node.output;
				Flow flow = this.flow;
				TraceRt.ViewEnter((191726589));
				((FlowOutput)(output)).Call((flow));
				TraceRt.ViewExit();
			}
		}

		protected override void Exec(Flow flow, StageAnimatorParamNode node)
		{
			int num = 0;
			Stage stage = default;
			<>c__DisplayClass0_0 obj2 = default;
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				case 5:
					Log.LogError((string)("[Stage] 设参时舞台创建失败"));
					return;
				case 6:
					stage = StageManager.GetOrCreate((StageNodeUtil.GetStoryID((FlowNode)(obj2.node))));
					num = ((stage == null) ? 5 : 2);
					continue;
				case 3:
				{
					StageAnimatorParamNode stageAnimatorParamNode = obj2.node;
					TraceRt.ViewEnter((407679910));
					string text3 = ((Node)(stageAnimatorParamNode)).UID;
					TraceRt.ViewExit();
					text2 = ZString.Concat((string)("__node_"), (string)(text3));
					goto IL_012f;
				}
				case 2:
					num = ((!string.IsNullOrEmpty(obj2.node.gateGroup)) ? 1 : 3);
					continue;
				case 1:
					text2 = obj2.node.gateGroup;
					goto IL_012f;
				case 4:
					{
						string text = (string)obj;
						((VGame.FunctionView.Stage)(stage)).SubmitParam((string)(text), (List<string>)(obj2.node.actorKeys), (string)(obj2.node.paramName), (EStageAnimatorParamType)((int)obj2.node.paramType), (obj2.node.intValue), (obj2.node.floatValue), ((obj2.node.boolValue ? ((byte)1) : ((byte)0))) != 0, (string)(obj2.node.gateActorKey), (List<string>)(obj2.node.gateStates), (System.Action)(new System.Action(obj2.<Exec>b__0)));
						return;
					}
					IL_012f:
					obj = text2;
					num = 4;
					continue;
				}
				obj2 = new <>c__DisplayClass0_0();
				obj2.node = node;
				obj2.flow = flow;
				if (!((FlowNode)(obj2.node)).isPreparing)
				{
					num = 6;
					continue;
				}
				return;
			}
		}

		public override void OnGraphStoped(StageAnimatorParamNode node)
		{
			StageManager.Release((StageNodeUtil.GetStoryID((FlowNode)(node))));
		}
	}
}
