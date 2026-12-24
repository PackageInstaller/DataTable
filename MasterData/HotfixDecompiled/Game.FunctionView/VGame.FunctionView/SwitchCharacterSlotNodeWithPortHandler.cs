namespace VGame.FunctionView
{
	public class SwitchCharacterSlotNodeWithPortHandler : AExecTriggerNodeHandler<SwitchCharacterSlotWithPortNode>
	{
		protected override void RegisterCustomPorts(SwitchCharacterSlotWithPortNode flowNode)
		{
			int num2 = default;
						goto __obf_state_270_default;
			__obf_state_270_default:
				num2 = 0;
				goto IL_0038;
			__obf_state_270_2:
				if (num2 < flowNode.teamCount)
				{
					goto __obf_state_270_0;
				}
				return;
			__obf_state_270_0:
				{
					List<ValueInput<int>> slotInputLs = flowNode.slotInputLs;
					string text = ZString.Format((string)("演员{0}号位"), (num2 + ExprUtility.Xor((-2097817526), (-2097817525))));
					TraceRt.ViewEnter((492484132));
					ValueInput<int> item = ((FlowNode)(flowNode)).AddValueInput<int>((string)(text), (string)(""));
					TraceRt.ViewExit();
					slotInputLs.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0038;
				}
			IL_0038:
				goto __obf_state_270_2;


		}

		protected override void Exec(Flow flow, SwitchCharacterSlotWithPortNode flowNode)
		{
			int num = 6;
			StoryComponent storyComponent = default;
			int[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((StoryComponent)(storyComponent)).SetCharacterSlots((array));
					goto IL_0140;
				case 2:
					array[num2] = ((ValueInput<int>)(flowNode.slotInputLs[num2])).GetValue();
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0039;
				case 0:
					storyComponent = ((Entity)(((Node)(flowNode)).ClientScene())).GetComponent<StoryComponent>();
					if (storyComponent != null)
					{
						num = 5;
						break;
					}
					goto IL_0140;
				case 7:
				{
					FlowOutput output2 = flowNode.output;
					TraceRt.ViewEnter((473685757));
					((FlowOutput)(output2)).Call((flow));
					TraceRt.ViewExit();
					return;
				}
				default:
					Log.LogInfo((string)("SwitchCharacterSlotWithPortNode executed"));
					num = ((!((FlowNode)(flowNode)).isPreparing) ? 0 : 7);
					break;
				case 5:
					array = new int[flowNode.teamCount];
					num2 = 0;
					goto IL_0039;
				case 4:
					num = ((num2 < flowNode.teamCount) ? 2 : 3);
					break;
				case 1:
					{
						FlowOutput output = flowNode.output;
						TraceRt.ViewEnter((475052839));
						((FlowOutput)(output)).Call((flow));
						TraceRt.ViewExit();
						return;
					}
					IL_0140:
					num = 1;
					break;
					IL_0039:
					num = 4;
					break;
				}
			}
		}
	}
}
