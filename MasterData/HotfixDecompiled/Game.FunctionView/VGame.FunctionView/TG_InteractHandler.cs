namespace VGame.FunctionView
{
	public class TG_InteractHandler : AFlowNodeHandler<TG_Interact>
	{
		public override void RegisterPorts(TG_Interact flowNode)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 >= flowNode.choiceIds.Count)
					{
						return;
					}
					num = 2;
					continue;
				default:
					((TG_InteractHandler)(this)).GatherCutsceneInfo((TG_Interact)(flowNode));
					flowNode.outSelectionFlows.Clear();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 2:
				{
					List<FlowOutput> outSelectionFlows = flowNode.outSelectionFlows;
					string text = flowNode.choiceIds[num2];
					TraceRt.ViewEnter((91574354));
					FlowOutput item = ((FlowNode)(flowNode)).AddFlowOutput((string)(text), (string)(""));
					TraceRt.ViewExit();
					outSelectionFlows.Add(item);
					num2 += 1;
					break;
				}
				}
				num = 1;
			}
		}

		public override void OnGraphStarted(TG_Interact flowNode)
		{
			((EventDispatcherComponent)(((Entity)(((Node)(flowNode)).Domain())).RootDispatcher())).RegisterEvent((Action<Evt_CultivationInteract>)(new Action<Evt_CultivationInteract>(flowNode.OnCultivationInteract)), (((byte)(0))) != 0);
		}

		public override void OnGraphStoped(TG_Interact flowNode)
		{
			((EventDispatcherComponent)(((Entity)(((Node)(flowNode)).Domain())).RootDispatcher())).UnRegisterEvent((Action<Evt_CultivationInteract>)(new Action<Evt_CultivationInteract>(flowNode.OnCultivationInteract)));
		}

		private void GatherCutsceneInfo(TG_Interact flowNode)
		{
			int num2 = default;
						goto __obf_state_272_default;
			__obf_state_272_1:
				{
					string text = ZString.Format((string)("Interact-{0}"), (num2));
					flowNode.choiceIds.Add(text);
					List<FlowOutput> outSelectionFlows = flowNode.outSelectionFlows;
					TraceRt.ViewEnter((55547626));
					FlowOutput item = ((FlowNode)(flowNode)).AddFlowOutput((string)(text), (string)(""));
					TraceRt.ViewExit();
					outSelectionFlows.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00bd;
				}
			__obf_state_272_default:
				flowNode.outSelectionFlows.Clear();
				flowNode.choiceIds.Clear();
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00bd;
			__obf_state_272_2:
				{
					if (num2 >= flowNode.characterNum)
					{
						return;
					}
					goto __obf_state_272_1;
				}
			IL_00bd:
				goto __obf_state_272_2;


		}

		public void OnInteract(TG_Interact node, Evt_CultivationInteract param)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					FlowOutput flowOutput = node.outSelectionFlows[param.CharacterPosition];
					TraceRt.ViewEnter((518700488));
					((FlowOutput)(flowOutput)).Call((default));
					TraceRt.ViewExit();
					return;
				}
				case 0:
					if (param.CharacterPosition < node.outSelectionFlows.Count)
					{
						num = 2;
						continue;
					}
					return;
				}
				TraceRt.ViewEnter((474216504));
				string text = ((Node)(node)).name;
				TraceRt.ViewExit();
				Log.LogInfo((string)("CultivationInteractNodeHandler.OnInteract {0} index={1}"), (string)(text), (param.CharacterPosition));
				((EventDispatcherComponent)(((Entity)(((Node)(node)).Domain())).RootDispatcher())).FireEvent((Evt_CultivationInteractCancel)(new Evt_CultivationInteractCancel()));
				if (param.CharacterPosition >= 0)
				{
					num = 0;
					continue;
				}
				return;
			}
		}
	}
}
