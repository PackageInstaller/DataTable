namespace VGame.UniScript.Impl
{
	public class GS_SetUILayerActiveHandler : AFlowNodeHandler<GS_SetUILayerActive>
	{
		public override void RegisterPorts(GS_SetUILayerActive flowNode)
		{
			TraceRt.ViewEnter((234139756));
			ValueInput<int> uIChannel = ((FlowNode)(flowNode)).AddValueInput<int>((string)("ui层（1-default,2-talk"), (string)("uiChannel"));
			TraceRt.ViewExit();
			flowNode.UIChannel = uIChannel;
			TraceRt.ViewEnter((85599963));
			ValueInput<bool> active = ((FlowNode)(flowNode)).AddValueInput<bool>((string)("是否显示"), (string)("active"));
			TraceRt.ViewExit();
			flowNode.active = active;
			TraceRt.ViewEnter((545192836 ^ 0x2939232F));
			FlowOutput output = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
			TraceRt.ViewExit();
			flowNode.output = output;
			FlowHandler flowHandler = Exec;
			TraceRt.ViewEnter((263323032));
			((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(flowHandler), (string)(""));
			TraceRt.ViewExit();
		}

		public unsafe void Exec(Flow flow)
		{
			int num = 3;
			GS_SetUILayerActive gS_SetUILayerActive = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((InputComponent)(InputComponent.Instance)).ActivateUI();
					goto IL_004b;
				case 1:
					num = ((!((ValueInput<bool>)(gS_SetUILayerActive.active)).value) ? 4 : 2);
					break;
				case 4:
					((InputComponent)(InputComponent.Instance)).DeactivateUI((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_004b;
				default:
				{
					gS_SetUILayerActive = ((Flow*)((nint)(&flow)))->node as GS_SetUILayerActive;
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene = ((Node)(gS_SetUILayerActive)).ClientScene();
					Evt_SetUILayerActive evt_SetUILayerActive = new Evt_SetUILayerActive
					{
						value = ((ValueInput<bool>)(gS_SetUILayerActive.active)).value,
						layer = ((ValueInput<int>)(gS_SetUILayerActive.UIChannel)).value
					};
					TraceRt.ViewEnter((86488033));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_SetUILayerActive));
					TraceRt.ViewExit();
					if (gS_SetUILayerActive.controlInput)
					{
						num = 1;
						break;
					}
					goto IL_004b;
				}
				case 0:
					{
						FlowOutput output = gS_SetUILayerActive.output;
						Flow flow2 = flow;
						TraceRt.ViewEnter((299556261));
						((FlowOutput)(output)).Call((flow2));
						TraceRt.ViewExit();
						return;
					}
					IL_004b:
					num = 0;
					break;
				}
			}
		}
	}
}
