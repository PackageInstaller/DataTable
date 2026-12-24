namespace VGame.FunctionView
{
	public class DisplayMainInterfaceNodeHandler : AExecTriggerNodeHandler<DisplayMainInterfaceNode>
	{
		protected override bool RegisterDefaultOutput => (byte)(0) != 0;

		protected override void RegisterCustomPorts(DisplayMainInterfaceNode node)
		{
			TraceRt.ViewEnter((385603595));
			FlowOutput triggerOutput = ((FlowNode)(node)).AddFlowOutput((string)("TriggerOut"), (string)(""));
			TraceRt.ViewExit();
			node.triggerOutput = triggerOutput;
			TraceRt.ViewEnter((387977348));
			FlowOutput output = ((FlowNode)(node)).AddFlowOutput((string)("Out1"), (string)(""));
			TraceRt.ViewExit();
			node.output1 = output;
			TraceRt.ViewEnter((9040245));
			FlowOutput output2 = ((FlowNode)(node)).AddFlowOutput((string)("Out2"), (string)(""));
			TraceRt.ViewExit();
			node.output2 = output2;
			TraceRt.ViewEnter((178603630));
			FlowOutput avatarOutput = ((FlowNode)(node)).AddFlowOutput((string)("AvatarOut"), (string)(""));
			TraceRt.ViewExit();
			node.avatarOutput = avatarOutput;
		}

		protected unsafe override void Exec(Flow flow, DisplayMainInterfaceNode node)
		{
			int num = 3;
			LobbySlotPlan lobbySlotPlan = default;
			LobbySlotPlan.SlotData slotData = default;
			int num4 = default;
			CPerformance cPerformance = default;
			bool flag = default;
			FlowOutput flowOutput2 = default;
			Cutscene cutscene = default;
			DisplaySlotContext displaySlotContext = default;
			object obj2 = default;
			DisplayContext displayContext = default;
			int num2 = default;
			while (true)
			{
				int num3;
				object obj;
				switch (num)
				{
				case 11:
					num3 = (((LobbySlotPlan)(lobbySlotPlan)).TryGetSlot((node.slotIndex), out *(LobbySlotPlan.SlotData*)((UIntPtr)(&slotData))) ? 1 : 0);
					goto IL_0416;
				case 20:
					if (num4 > ((CPerformance)(cPerformance)).Show2SplitFrame)
					{
						num = 22;
						break;
					}
					goto IL_0392;
				case 14:
					if (DisplayUtility.IsTouchBlockedByCameraOut())
					{
						return;
					}
					if (flag)
					{
						num = 8;
						break;
					}
					goto IL_01c3;
				default:
					if (((Node)(node)).graph == null)
					{
						return;
					}
					num = 13;
					break;
				case 21:
					num3 = 0;
					goto IL_0416;
				case 18:
					obj = ((TbPerformance)(((Tables)(CfgManager.tables)).TbPerformance)).GetOrDefault((slotData.PerformID));
					goto IL_0424;
				case 10:
					if (((CPerformance)(cPerformance)).HasShow2())
					{
						num = 20;
						break;
					}
					goto IL_0392;
				case 7:
					flowOutput2 = node.output2;
					goto IL_0392;
				case 5:
				{
					DisplayUtility.KeepMainInterfaceCutsceneActive();
					FlowOutput avatarOutput = node.avatarOutput;
					TraceRt.ViewEnter((39173690));
					((FlowOutput)(avatarOutput)).Call((flow));
					TraceRt.ViewExit();
					return;
				}
				case 22:
					if (node.output2 != null)
					{
						num = 7;
						break;
					}
					goto IL_0392;
				case 19:
					if (lobbySlotPlan.AvatarTransitionRunning)
					{
						return;
					}
					goto IL_01db;
				case 15:
					num4 = Mathf.RoundToInt((((Cutscene)(cutscene)).currentTime * -954085569));
					if (!((CPerformance)(cPerformance)).IsTouchIgnored((num4)))
					{
						num = 10;
						break;
					}
					return;
				case 1:
					cutscene = ((DisplaySlotContext)(displaySlotContext)).Cutscene;
					if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_01b6;
				case 17:
					if (((LobbySlotPlan.SlotData*)((nint)(&slotData)))->HasClickStory)
					{
						num = 5;
						break;
					}
					goto IL_040a;
				case 2:
				{
					FlowOutput triggerOutput2 = node.triggerOutput;
					TraceRt.ViewEnter((414353517));
					((FlowOutput)(triggerOutput2)).Call((flow));
					TraceRt.ViewExit();
					FlowOutput output = node.output1;
					TraceRt.ViewEnter((ExprUtility.Xor((-1812223461), (-1663168381))));
					((FlowOutput)(output)).Call((flow));
					TraceRt.ViewExit();
					return;
				}
				case 4:
					cPerformance = (CPerformance)obj2;
					num = ((cPerformance == null) ? 2 : 9);
					break;
				case 13:
					displayContext = ((DisplayComponent)(((Entity)(((Node)(node)).ClientScene())).GetComponent<DisplayComponent>())).GetActiveContext();
					if (!((DisplayContext)(displayContext)).GetSlotContext((node.slotIndex), out *(DisplaySlotContext*)((UIntPtr)(&displaySlotContext))))
					{
						return;
					}
					num = 1;
					break;
				case 12:
					if (!((Cutscene)(cutscene)).isActive)
					{
						cutscene = null;
					}
					goto IL_01b6;
				case 0:
					lobbySlotPlan = ((DisplayContext)(displayContext)).GetExtra<LobbySlotPlan>();
					slotData = default;
					num = ((lobbySlotPlan != null) ? 11 : 21);
					break;
				case 8:
					if (slotData.IsLobbyLive)
					{
						return;
					}
					goto IL_01c3;
				case 9:
					flowOutput2 = node.output1;
					if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					goto IL_0392;
				case 6:
					flag = (byte)num2 != 0;
					if (lobbySlotPlan != null)
					{
						num = 19;
						break;
					}
					goto IL_01db;
				case 16:
					{
						FlowOutput triggerOutput = node.triggerOutput;
						TraceRt.ViewEnter((525926458));
						((FlowOutput)(triggerOutput)).Call((flow));
						TraceRt.ViewExit();
						FlowOutput flowOutput = flowOutput2;
						TraceRt.ViewEnter((110302799));
						((FlowOutput)(flowOutput)).Call((flow));
						TraceRt.ViewExit();
						return;
					}
					IL_0392:
					num = 16;
					break;
					IL_0424:
					obj2 = obj;
					num = 4;
					break;
					IL_01c3:
					if (flag)
					{
						num = 17;
						break;
					}
					goto IL_040a;
					IL_01b6:
					num = 0;
					break;
					IL_0416:
					num2 = num3;
					num = 6;
					break;
					IL_01db:
					num = 14;
					break;
					IL_040a:
					if (!flag)
					{
						obj = null;
						goto IL_0424;
					}
					num = 18;
					break;
				}
			}
		}
	}
}
