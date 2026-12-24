namespace VGame.FunctionView
{
	public class DispatchDisplayEventNodeHandler : AExecTriggerNodeHandler<DispatchDisplayEventNode>
	{
		protected override void Exec(Flow flow, DispatchDisplayEventNode node)
		{
			int num = 10;
			Scene scene2 = default;
			object obj3 = default;
			int num2 = default;
			object obj8 = default;
			object obj2 = default;
			object obj5 = default;
			int eventType2 = default;
			object slotIndex = default;
			List<int> list = default;
			while (true)
			{
				object obj6;
				int num3;
				object obj4;
				object obj7;
				switch (num)
				{
				case 1:
				{
					Scene scene = ((Node)(node)).ClientScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 3;
					}
					else
					{
						scene2 = scene;
						num = 5;
					}
					break;
				}
				case 2:
					obj6 = obj3;
					num3 = num2;
					obj4 = null;
					goto IL_0141;
				case 8:
				{
					object obj9 = obj8;
					if (obj9 == null)
					{
						obj2 = obj9;
						num = 6;
					}
					else
					{
						obj2 = obj9;
						num = 0;
					}
					break;
				}
				default:
					if (!((FlowNode)(node)).isPreparing)
					{
						num = 1;
						break;
					}
					return;
				case 6:
					num = 9;
					break;
				case 5:
					obj7 = ((Entity)(scene2)).GetComponent<EventDispatcherComponent>();
					goto IL_00fb;
				case 3:
					obj7 = null;
					goto IL_00fb;
				case 4:
					((EventDispatcherComponent)(obj5)).Dispatch((new DisplayEvent((DisplayEventType)eventType2, (int[])slotIndex)));
					goto case 6;
				case 7:
					obj6 = obj3;
					num3 = num2;
					obj4 = list.ToArray();
					goto IL_0141;
				case 0:
				{
					object obj = obj2;
					DisplayEventType eventType = node.eventType;
					List<int> slotIndices = node.slotIndices;
					if (slotIndices == null)
					{
						list = slotIndices;
						num2 = (int)eventType;
						obj3 = obj;
						num = 2;
					}
					else
					{
						list = slotIndices;
						num2 = (int)eventType;
						obj3 = obj;
						num = 7;
					}
					break;
				}
				case 9:
					{
						FlowOutput output = node.output;
						TraceRt.ViewEnter((0x70CF2EAA ^ 1732464843));
						((FlowOutput)(output)).Call((flow));
						TraceRt.ViewExit();
						return;
					}
					IL_0141:
					slotIndex = obj4;
					eventType2 = num3;
					obj5 = obj6;
					num = 4;
					break;
					IL_00fb:
					obj8 = obj7;
					num = 8;
					break;
				}
			}
		}
	}
}
