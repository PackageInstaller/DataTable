namespace VGame.FunctionView
{
	[FriendOf(typeof(StoryComponent))]
	public class CultivationAnimMarkPlayedNodeHandler : AExecTriggerNodeHandler<CultivationAnimMarkPlayedNode>
	{
		protected override void Exec(Flow flow, CultivationAnimMarkPlayedNode node)
		{
			int num = 2;
			Scene scene = default;
			StoryComponent storyComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
					if (!((FlowNode)(node)).isPreparing)
					{
						num = 3;
						break;
					}
					goto IL_0072;
				case 6:
					obj = ((Entity)(scene)).GetComponent<StoryComponent>();
					goto IL_00df;
				case 7:
				{
					Scene scene2 = ((Node)(node)).ClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 5;
					}
					else
					{
						scene = scene2;
						num = 6;
					}
					break;
				}
				case 1:
					storyComponent.SkipNextCharacterAnimStateClear = (byte)(1) != 0;
					goto IL_0072;
				case 0:
					storyComponent = (StoryComponent)obj2;
					if (storyComponent != null)
					{
						num = 1;
						break;
					}
					goto IL_0072;
				case 3:
					CultivationAnimPlaybackTracker.MarkPlayed((ECultivationAnimState)((int)node.animState), (node.characterID));
					if (node.skipNextCharacterAnimStateClear)
					{
						num = 7;
						break;
					}
					goto IL_0072;
				case 5:
					obj = null;
					goto IL_00df;
				case 4:
					{
						FlowOutput output = node.output;
						TraceRt.ViewEnter((454563927));
						((FlowOutput)(output)).Call((flow));
						TraceRt.ViewExit();
						return;
					}
					IL_00df:
					obj2 = obj;
					num = 0;
					break;
					IL_0072:
					num = 4;
					break;
				}
			}
		}
	}
}
