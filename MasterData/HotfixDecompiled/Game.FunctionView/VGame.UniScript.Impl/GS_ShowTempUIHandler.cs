namespace VGame.UniScript.Impl
{
	public class GS_ShowTempUIHandler : AExecTriggerNodeHandler<GS_ShowTempUI>
	{
		protected override void RegisterCustomPorts(GS_ShowTempUI node)
		{
			TraceRt.ViewEnter((190804703));
			ValueInput<bool> show = ((FlowNode)(node)).AddValueInput<bool>((string)("显示还是隐藏"), (string)("show"));
			TraceRt.ViewExit();
			node.show = show;
			TraceRt.ViewEnter((138215276));
			ValueInput<string> panel = ((FlowNode)(node)).AddValueInput<string>((string)("Panel"), (string)(""));
			TraceRt.ViewExit();
			node.Panel = panel;
			TraceRt.ViewEnter((125034557));
			ValueInput<Entity> target = ((FlowNode)(node)).AddValueInput<Entity>((string)("Target"), (string)(""));
			TraceRt.ViewExit();
			node.target = target;
		}

		protected override void Exec(Flow flow, GS_ShowTempUI node)
		{
			int num = 9;
			IViewMirrorSource viewMirrorSource = default;
			Entity entity = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 4:
					viewMirrorSource = entity as IViewMirrorSource;
					num = ((viewMirrorSource != null) ? 6 : 2);
					break;
				case 8:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync((string)(((ValueInput<string>)(node.Panel)).value), (EWindowOpenOption)(0)))).Coroutine();
					goto IL_00c3;
				case 5:
					entity = ((ValueInput<Entity>)(node.target)).value;
					num = ((entity != null) ? 4 : 8);
					break;
				case 1:
				{
					int p = num3;
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene = ((Node)(node)).ClientScene();
					Evt_ShowUIPanel<int> evt_ShowUIPanel = new Evt_ShowUIPanel<int>
					{
						PanelName = ((ValueInput<string>)(node.Panel)).value,
						p1 = p
					};
					TraceRt.ViewEnter((406700465));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowUIPanel));
					TraceRt.ViewExit();
					goto IL_00c3;
				}
				default:
					if (!((FlowNode)(node)).isPreparing)
					{
						num = 0;
						break;
					}
					return;
				case 0:
					num = (((ValueInput<bool>)(node.show)).value ? 5 : 7);
					break;
				case 2:
					num2 = 0;
					goto IL_0209;
				case 6:
					num2 = ((IViewMirrorSource)(viewMirrorSource)).ViewId;
					goto IL_0209;
				case 7:
					((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanel((string)(((ValueInput<string>)(node.Panel)).value), (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
					goto IL_00c3;
				case 3:
					{
						FlowOutput output = node.output;
						TraceRt.ViewEnter((39396557));
						((FlowOutput)(output)).Call((flow));
						TraceRt.ViewExit();
						return;
					}
					IL_0209:
					num3 = num2;
					num = 1;
					break;
					IL_00c3:
					num = 3;
					break;
				}
			}
		}
	}
}
