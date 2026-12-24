namespace VGame.FunctionView
{
	public class DisplayAvatarTransitionNodeHandler : AExecTriggerNodeHandler<DisplayAvatarTransitionNode>
	{
		protected override bool RegisterDefaultOutput => (byte)(0) != 0;

		protected unsafe override void Exec(Flow flow, DisplayAvatarTransitionNode node)
		{
			int num = 2;
			object obj9 = default;
			int num4 = default;
			LobbySlotFlow lobbySlotFlow = default;
			LobbyActivityPerformanceFlow lobbyActivityPerformanceFlow = default;
			LobbySlotFlow flow2 = default;
			DisplayComponent displayComponent2 = default;
			LobbySlotPlan lobbySlotPlan = default;
			object obj11 = default;
			LobbySlotPlan.SlotData slotData = default;
			LobbyPersonalStoryAvatarFlow lobbyPersonalStoryAvatarFlow = default;
			object obj7 = default;
			object obj6 = default;
			object obj = default;
			int num2 = default;
			object obj2 = default;
			while (true)
			{
				object obj8;
				int num3;
				object obj10;
				object obj4;
				object obj3;
				switch (num)
				{
				case 11:
					obj8 = obj9;
					num3 = num4;
					obj10 = lobbySlotFlow.GetType().Name;
					goto IL_02af;
				case 9:
					lobbyActivityPerformanceFlow = flow2 as LobbyActivityPerformanceFlow;
					num = ((lobbyActivityPerformanceFlow == null) ? 15 : 1);
					break;
				case 4:
					obj4 = ((DisplayComponent)(displayComponent2)).GetActiveContext();
					goto IL_0253;
				case 5:
					lobbySlotPlan = (LobbySlotPlan)obj11;
					if (lobbySlotPlan != null)
					{
						num = 0;
						break;
					}
					goto IL_00b3;
				default:
				{
					DisplayComponent displayComponent = ((Entity)(((Node)(node)).ClientScene())).GetComponent<DisplayComponent>();
					if (displayComponent == null)
					{
						displayComponent2 = displayComponent;
						num = 6;
					}
					else
					{
						displayComponent2 = displayComponent;
						num = 4;
					}
					break;
				}
				case 7:
					obj8 = obj9;
					num3 = num4;
					obj10 = null;
					goto IL_02af;
				case 14:
					flow2 = slotData.Flow;
					lobbyPersonalStoryAvatarFlow = flow2 as LobbyPersonalStoryAvatarFlow;
					num = ((lobbyPersonalStoryAvatarFlow == null) ? 9 : 8);
					break;
				case 15:
				{
					int slotIndex = node.slotIndex;
					LobbySlotFlow flow3 = slotData.Flow;
					if (flow3 == null)
					{
						lobbySlotFlow = flow3;
						num4 = slotIndex;
						obj9 = "[StoryAvatar] 槽位 {0} 的流程类型 {1} 未处理点击";
						num = 7;
					}
					else
					{
						lobbySlotFlow = flow3;
						num4 = slotIndex;
						obj9 = "[StoryAvatar] 槽位 {0} 的流程类型 {1} 未处理点击";
						num = 11;
					}
					break;
				}
				case 13:
					if (((LobbySlotPlan.SlotData*)((nint)(&slotData)))->HasClickStory)
					{
						num = 14;
						break;
					}
					goto IL_00b3;
				case 1:
					LobbyAvatarTransition.StartActivity((LobbySlotPlan)(lobbySlotPlan), (((LobbyActivityPerformanceFlow)(lobbyActivityPerformanceFlow)).ActivityPerformID), (((LobbySlotFlow)(lobbyActivityPerformanceFlow)).TransitionLogicID), (((LobbyActivityPerformanceFlow)(lobbyActivityPerformanceFlow)).StoryLogicID));
					return;
				case 10:
					Log.LogError((string)(ZString.Format((string)("[StoryAvatar] 槽位 {0} 不是剧情替代物 / 活动表演，忽略过渡"), (node.slotIndex))));
					return;
				case 16:
					obj3 = ((DisplayContext)(obj7)).GetExtra<LobbySlotPlan>();
					goto IL_027d;
				case 17:
				{
					object obj5 = obj6;
					if (obj5 == null)
					{
						obj7 = obj5;
						num = 3;
					}
					else
					{
						obj7 = obj5;
						num = 16;
					}
					break;
				}
				case 8:
					LobbyAvatarTransition.Start((LobbySlotPlan)(lobbySlotPlan), (((LobbyPersonalStoryAvatarFlow)(lobbyPersonalStoryAvatarFlow)).StoryID), (((LobbySlotFlow)(lobbyPersonalStoryAvatarFlow)).TransitionLogicID));
					return;
				case 6:
					obj4 = null;
					goto IL_0253;
				case 0:
					if (((LobbySlotPlan)(lobbySlotPlan)).TryGetSlot((node.slotIndex), out *(LobbySlotPlan.SlotData*)((UIntPtr)(&slotData))))
					{
						num = 13;
						break;
					}
					goto IL_00b3;
				case 3:
					obj3 = null;
					goto IL_027d;
				case 12:
					{
						Log.LogError((string)(ZString.Format((string)(obj), (num2), (string)(obj2))));
						return;
					}
					IL_027d:
					obj11 = obj3;
					num = 5;
					break;
					IL_02af:
					obj2 = obj10;
					num2 = num3;
					obj = obj8;
					num = 12;
					break;
					IL_00b3:
					num = 10;
					break;
					IL_0253:
					obj6 = obj4;
					num = 17;
					break;
				}
			}
		}
	}
}
