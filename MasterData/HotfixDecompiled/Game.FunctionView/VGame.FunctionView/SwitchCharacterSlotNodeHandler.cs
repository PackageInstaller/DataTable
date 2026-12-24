namespace VGame.FunctionView
{
	public class SwitchCharacterSlotNodeHandler : AExecTriggerNodeHandler<SwitchCharacterSlotNode>
	{
		protected override void Exec(Flow flow, SwitchCharacterSlotNode flowNode)
		{
			int num = 5;
			int num2 = default;
			StoryComponent storyComponent = default;
			int[] array = default;
			List<CultivationCharacterData> list = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 >= flowNode.newTeamIndexList.Count)
					{
						if (storyComponent != null)
						{
							num = 0;
							break;
						}
						goto IL_0045;
					}
					num = 6;
					break;
				case 4:
				{
					FlowOutput output2 = flowNode.output;
					TraceRt.ViewEnter((0x3B2AF57C ^ 1048282815));
					((FlowOutput)(output2)).Call((flow));
					TraceRt.ViewExit();
					return;
				}
				default:
					Log.LogInfo((string)("SwitchCharacterSlotNode executed"));
					num = ((!((FlowNode)(flowNode)).isPreparing) ? 3 : 4);
					break;
				case 0:
					((StoryComponent)(storyComponent)).SetCharacterSlots((array));
					goto IL_0045;
				case 3:
				{
					storyComponent = ((Entity)(((Node)(flowNode)).ClientScene())).GetComponent<StoryComponent>();
					CultivationScriptComponent cultivationScriptComponent = ((CultivationComponent)(((Entity)(((Node)(flowNode)).ClientScene())).CultivationComp())).ScriptComp();
					list = new List<CultivationCharacterData>();
					array = new int[flowNode.newTeamIndexList.Count];
					((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacters((List<CultivationCharacterData>)(list), (Func<CultivationCharacterData, bool>)(null));
					num2 = 0;
					goto IL_0097;
				}
				case 6:
					array[num2] = list[flowNode.newTeamIndexList[num2]].StoryCharacterID;
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0097;
				case 1:
					{
						FlowOutput output = flowNode.output;
						TraceRt.ViewEnter((86058429));
						((FlowOutput)(output)).Call((flow));
						TraceRt.ViewExit();
						return;
					}
					IL_0097:
					num = 2;
					break;
					IL_0045:
					num = 1;
					break;
				}
			}
		}
	}
}
