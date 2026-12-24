namespace VGame.UniScript.Impl
{
	public class GS_UnitActiveHandler : AFlowNodeHandler<GS_UnitActive>
	{
		public override void RegisterPorts(GS_UnitActive flowNode)
		{
			TraceRt.ViewEnter((ExprUtility.Add((-250403813), (570247293))));
			ValueInput<Entity> target = ((FlowNode)(flowNode)).AddValueInput<Entity>((string)("目标"), (string)("target"));
			TraceRt.ViewExit();
			flowNode.target = target;
			TraceRt.ViewEnter((ExprUtility.Multiply((1411288973), (310375679))));
			ValueInput<bool> active = ((FlowNode)(flowNode)).AddValueInput<bool>((string)("T:显示, F:隐藏"), (string)("active"));
			TraceRt.ViewExit();
			flowNode.active = active;
			TraceRt.ViewEnter((64731923));
			FlowOutput output = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
			TraceRt.ViewExit();
			flowNode.output = output;
			FlowHandler flowHandler = Exec;
			TraceRt.ViewEnter((136015356));
			((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(flowHandler), (string)(""));
			TraceRt.ViewExit();
		}

		private unsafe void Exec(Flow flow)
		{
			int num = 3;
			GameObjectComponent gameObjectComponent = default;
			UnitView unitView2 = default;
			IViewMirrorSource viewMirrorSource = default;
			Entity entity = default;
			GS_UnitActive gS_UnitActive = default;
			object obj = default;
			int num2 = default;
			while (true)
			{
				object obj2;
				int num3;
				switch (num)
				{
				case 4:
					if ((UnityEngine.Object)(((GameObjectComponent)(gameObjectComponent)).GameObject) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_00fc;
				case 9:
					obj2 = ((Entity)(unitView2)).GetComponent<GameObjectComponent>();
					goto IL_0182;
				case 8:
					viewMirrorSource = entity as IViewMirrorSource;
					num = ((viewMirrorSource != null) ? 5 : 2);
					break;
				default:
					gS_UnitActive = ((Flow*)((nint)(&flow)))->node as GS_UnitActive;
					entity = ((ValueInput<Entity>)(gS_UnitActive.target)).value;
					if (entity != null)
					{
						num = 8;
						break;
					}
					goto IL_00fc;
				case 7:
					obj2 = null;
					goto IL_0182;
				case 1:
					gameObjectComponent = (GameObjectComponent)obj;
					if (gameObjectComponent != null)
					{
						num = 4;
						break;
					}
					goto IL_00fc;
				case 2:
					num3 = 0;
					goto IL_0158;
				case 5:
					num3 = ((IViewMirrorSource)(viewMirrorSource)).ViewId;
					goto IL_0158;
				case 6:
				{
					UnitView unitView = UnitViewRegistry.ViewOf((num2));
					if (unitView == null)
					{
						unitView2 = unitView;
						num = 7;
					}
					else
					{
						unitView2 = unitView;
						num = 9;
					}
					break;
				}
				case 0:
					((GameObject)(((GameObjectComponent)(gameObjectComponent)).GameObject)).Active(((((ValueInput<bool>)(gS_UnitActive.active)).value ? ((byte)1) : ((byte)0))) != 0);
					goto IL_00fc;
				case 10:
					{
						FlowOutput output = gS_UnitActive.output;
						Flow flow2 = flow;
						TraceRt.ViewEnter((157890789));
						((FlowOutput)(output)).Call((flow2));
						TraceRt.ViewExit();
						return;
					}
					IL_00fc:
					num = 10;
					break;
					IL_0158:
					num2 = num3;
					num = 6;
					break;
					IL_0182:
					obj = obj2;
					num = 1;
					break;
				}
			}
		}
	}
}
