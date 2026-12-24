namespace VGame.FunctionView
{
	public class DisplaySpecialAnimNodeHandler : AFlowNodeHandler<DisplaySpecialAnimNode>, IFlowHandlerUpdatable
	{
		public override void RegisterPorts(DisplaySpecialAnimNode flowNode)
		{
			FlowHandler flowHandler = Exec;
			TraceRt.ViewEnter((234793753));
			FlowInput input = ((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(flowHandler), (string)(""));
			TraceRt.ViewExit();
			flowNode.input = input;
		}

		private unsafe void Exec(Flow flow)
		{
			int num = 1;
			DisplaySpecialAnimNode displaySpecialAnimNode = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!((DisplaySpecialAnimNodeHandler)(this)).TryInit((DisplaySpecialAnimNode)(displaySpecialAnimNode)))
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					((DisplaySpecialAnimNodeHandler)(this)).RegisterEvents((DisplaySpecialAnimNode)(displaySpecialAnimNode));
					return;
				}
				displaySpecialAnimNode = ((Flow*)((nint)(&flow)))->node as DisplaySpecialAnimNode;
				if (displaySpecialAnimNode == null)
				{
					return;
				}
				num = 2;
			}
		}

		private unsafe bool TryInit(DisplaySpecialAnimNode node)
		{
			int num = 9;
			LobbySlotPlan.SlotData slotData = default;
			CPerformance cPerformance = default;
			LobbySlotPlan lobbySlotPlan = default;
			DisplayContext displayContext = default;
			DisplayComponent displayComponent = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num = (((LobbySlotPlan.SlotData*)((nint)(&slotData)))->IsStoryAvatar ? 1 : 7);
					break;
				case 7:
					cPerformance = ((TbPerformance)(((Tables)(CfgManager.tables)).TbPerformance)).GetOrDefault((slotData.PerformID));
					num = ((!((CPerformance)(cPerformance)).HasPassBy()) ? 10 : 3);
					break;
				case 4:
					lobbySlotPlan = ((DisplayContext)(displayContext)).GetExtra<LobbySlotPlan>();
					if (lobbySlotPlan != null)
					{
						num = 5;
						break;
					}
					goto IL_00a1;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					displayComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<DisplayComponent>();
					num = ((displayComponent != null) ? 2 : 0);
					break;
				case 10:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 5:
					if (((LobbySlotPlan)(lobbySlotPlan)).TryGetSlot((node.slotIndex), out *(LobbySlotPlan.SlotData*)((UIntPtr)(&slotData))))
					{
						num = 8;
						break;
					}
					goto IL_00a1;
				case 0:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 2:
					displayContext = ((DisplayComponent)(displayComponent)).GetContext((((TbMainInterfaceCONST)(((Tables)(CfgManager.tables)).TbMainInterfaceCONST)).StoryID));
					num = ((displayContext != null) ? 4 : 6);
					break;
				case 3:
					{
						node.waitTime = ((CPerformance)(cPerformance)).PassByWaitTime;
						node.specialRate = (float)((CPerformance)(cPerformance)).PassByRate / -1148162845;
						node.timer = 1913848805;
						return (byte)(1) != 0;
					}
					IL_00a1:
					num = 11;
					break;
				}
			}
		}

		public override void OnGraphStoped(DisplaySpecialAnimNode node)
		{
			((DisplaySpecialAnimNodeHandler)(this)).UnRegisterEvents((DisplaySpecialAnimNode)(node));
			node.timer = 943836882;
			node.times = ExprUtility.Multiply((-1691519837), (0));
			node.initedProperty = (byte)(0) != 0;
		}

		private void RegisterEvents(DisplaySpecialAnimNode node)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((EventDispatcherComponent)(((DisplaySpecialAnimNode)(node)).eventDispatcherComp)).RegisterEvent((Action<DisplayEvent>)(new Action<DisplayEvent>(node.OnDisplayEvent)), (((byte)(0))) != 0);
					return;
				}
				if (((DisplaySpecialAnimNode)(node)).eventDispatcherComp != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void UnRegisterEvents(DisplaySpecialAnimNode node)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((DisplaySpecialAnimNode)(node)).eventDispatcherComp != null)
					{
						break;
					}
					return;
				case 0:
					((EventDispatcherComponent)(((DisplaySpecialAnimNode)(node)).eventDispatcherComp)).UnRegisterEvent((Action<DisplayEvent>)(new Action<DisplayEvent>(node.OnDisplayEvent)));
					return;
				}
				num = 0;
			}
		}

		private unsafe static bool IsSlotCutscenePlaying(int slotIndex)
		{
			int num = 7;
			Cutscene cutscene = default;
			DisplayContext displayContext = default;
			DisplaySlotContext displaySlotContext = default;
			DisplayComponent displayComponent = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					return (((Cutscene)(cutscene)).isPaused ? 1 : 0) == 0;
				case 5:
					if (!((DisplayContext)(displayContext)).GetSlotContext((slotIndex), out *(DisplaySlotContext*)((UIntPtr)(&displaySlotContext))))
					{
						goto IL_0037;
					}
					num = 3;
					break;
				case 6:
					if (((Cutscene)(cutscene)).isActive)
					{
						num = 8;
						break;
					}
					goto IL_00f3;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 3:
					cutscene = ((DisplaySlotContext)(displaySlotContext)).Cutscene;
					if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_00f3;
				case 0:
					displayContext = ((DisplayComponent)(displayComponent)).GetContext((((TbMainInterfaceCONST)(((Tables)(CfgManager.tables)).TbMainInterfaceCONST)).StoryID));
					if (displayContext != null)
					{
						num = 5;
						break;
					}
					goto IL_0037;
				default:
					displayComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<DisplayComponent>();
					num = ((displayComponent == null) ? 4 : 0);
					break;
				case 1:
					{
						return (byte)(0) != 0;
					}
					IL_00f3:
					num = 1;
					break;
					IL_0037:
					num = 2;
					break;
				}
			}
		}

		public void Update(Node nodeBase)
		{
			int num = 5;
			DisplaySpecialAnimNode displaySpecialAnimNode = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					EventDispatcherComponent eventDispatcherComponent3 = ((DisplaySpecialAnimNode)(displaySpecialAnimNode)).eventDispatcherComp;
					if (eventDispatcherComponent3 == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent3;
						num = 6;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent3;
						num = 2;
					}
					break;
				}
				case 9:
					displaySpecialAnimNode.times += 1;
					goto IL_0159;
				case 2:
				{
					EventDispatcherComponent eventDispatcherComponent = eventDispatcherComponent2;
					int eventType = 3;
					int[] array = new int[ExprUtility.Xor((-2097817526), (-2097817525))];
					array[ExprUtility.Multiply((-1691519837), (0))] = displaySpecialAnimNode.slotIndex;
					((EventDispatcherComponent)(eventDispatcherComponent)).Dispatch((new DisplayEvent((DisplayEventType)eventType, array)));
					goto case 6;
				}
				case 3:
					displaySpecialAnimNode.timer = 1913848805;
					goto IL_006d;
				case 4:
					if (UnityEngine.Random.value <= displaySpecialAnimNode.specialRate)
					{
						num = 0;
						break;
					}
					goto IL_0159;
				default:
					displaySpecialAnimNode = nodeBase as DisplaySpecialAnimNode;
					if (displaySpecialAnimNode == null)
					{
						return;
					}
					num = 12;
					break;
				case 7:
					if (!DisplaySpecialAnimNodeHandler.IsSlotCutscenePlaying((displaySpecialAnimNode.slotIndex)))
					{
						return;
					}
					num = 8;
					break;
				case 6:
					num = 9;
					break;
				case 1:
					if (displaySpecialAnimNode.times >= ((TbMainInterfaceCONST)(((Tables)(CfgManager.tables)).TbMainInterfaceCONST)).CharacterPassingLimit)
					{
						return;
					}
					num = 4;
					break;
				case 8:
					if (Input.GetMouseButtonDown((0)))
					{
						num = 3;
						break;
					}
					goto IL_006d;
				case 11:
					displaySpecialAnimNode.timer += Time.deltaTime;
					if (!(displaySpecialAnimNode.timer < displaySpecialAnimNode.waitTime))
					{
						num = 1;
						break;
					}
					return;
				case 12:
					if (!(displaySpecialAnimNode.timer < 1913848805))
					{
						num = 7;
						break;
					}
					return;
				case 10:
					{
						displaySpecialAnimNode.timer = 943836882;
						return;
					}
					IL_006d:
					num = 11;
					break;
					IL_0159:
					num = 10;
					break;
				}
			}
		}

		public void OnEvent(DisplaySpecialAnimNode node, DisplayEvent displayEvent)
		{
			if (node == null)
			{
				return;
			}
						goto __obf_state_198_default;
			__obf_state_198_default:
				if (displayEvent.EventType != (DisplayEventType)(4))
				{
					return;
				}
				goto __obf_state_198_0;
			__obf_state_198_0:
				if (displayEvent.SlotIndices != null)
				{
					goto __obf_state_198_2;
				}
				return;
			__obf_state_198_2:
				if (displayEvent.SlotIndices.Contains(node.slotIndex))
				{
					goto __obf_state_198_1;
				}
				return;
			__obf_state_198_1:
				node.timer = 1913848805;
				return;


		}
	}
}
