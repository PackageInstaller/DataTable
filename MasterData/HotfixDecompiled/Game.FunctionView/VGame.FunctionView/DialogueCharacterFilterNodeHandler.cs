namespace VGame.FunctionView
{
	public class DialogueCharacterFilterNodeHandler : AExecTriggerNodeHandler<DialogueCharacterFilterNode>
	{
		protected override void RegisterCustomPorts(DialogueCharacterFilterNode flowNode)
		{
			int num2 = default;
						goto __obf_state_172_default;
			__obf_state_172_1:
				if (num2 >= flowNode.characterBranches.Count)
				{
					return;
				}
				goto __obf_state_172_0;
			__obf_state_172_default:
				if (flowNode.characterBranches.Count > 0)
				{
					goto __obf_state_172_2;
				}
				return;
			__obf_state_172_0:
				{
					List<FlowOutput> outSelectionFlows = flowNode.outSelectionFlows;
					string text = flowNode.characterBranches[num2].ToString();
					TraceRt.ViewEnter((47590694));
					FlowOutput item = ((FlowNode)(flowNode)).AddFlowOutput((string)(text), (string)(""));
					TraceRt.ViewExit();
					outSelectionFlows.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_001e;
				}
			__obf_state_172_2:
				{
					flowNode.outSelectionFlows = new List<FlowOutput>();
					num2 = 0;
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_172_1;


		}

		protected override void Exec(Flow flow, DialogueCharacterFilterNode flowNode)
		{
			int num = 0;
			FlowOutput flowOutput2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
				{
					FlowOutput flowOutput = flowOutput2;
					TraceRt.ViewEnter((ExprUtility.Multiply((-366367851), (-1743374086))));
					((FlowOutput)(flowOutput)).Call((flow));
					TraceRt.ViewExit();
					return;
				}
				}
				flowNode.cachedFlow = flow;
				FlowOutput flowOutput3 = ((ATriggerNodeHandler)(this)).ResolveOutputPort((FlowNode)(flowNode), (Func<FlowOutput>)((Func<FlowOutput>)(() => ((DialogueCharacterFilterNodeHandler)(this)).SelectOutputPort((DialogueCharacterFilterNode)(flowNode)))));
				if (flowOutput3 == null)
				{
					flowOutput2 = flowOutput3;
					num = 2;
				}
				else
				{
					flowOutput2 = flowOutput3;
					num = 1;
				}
			}
		}

		private FlowOutput SelectOutputPort(DialogueCharacterFilterNode flowNode)
		{
			int num = 2;
			FlowOutput result = default;
			while (true)
			{
				FlowOutput flowOutput;
				switch (num)
				{
				default:
					flowOutput = DialogueCharacterFilterNodeHandler.GetMatchedOutputPin((DialogueCharacterFilterNode)(flowNode));
					if (flowOutput == null)
					{
						result = flowOutput;
						num = 1;
						break;
					}
					goto IL_0045;
				case 1:
					flowOutput = flowNode.output;
					goto IL_0045;
				case 0:
					{
						return result;
					}
					IL_0045:
					result = flowOutput;
					num = 0;
					break;
				}
			}
		}

		public override FlowNode GetSimulatedNextNode(DialogueCharacterFilterNode flowNode)
		{
			return ((ATriggerNodeHandler)(this)).GetNextNodeByPort((FlowOutput)(((DialogueCharacterFilterNodeHandler)(this)).SelectOutputPort((DialogueCharacterFilterNode)(flowNode))));
		}

		private static FlowOutput GetMatchedOutputPin(DialogueCharacterFilterNode flowNode)
		{
			int num = 13;
			int num4 = default;
			List<IPCharacterEnum> characterBranches = default;
			List<FlowOutput> outSelectionFlows = default;
			int num3 = default;
			ECharacterFilterSlot eCharacterFilterSlot = default;
			int num5 = default;
			IPCharacterEnum iPCharacterEnum2 = default;
			IPCharacterEnum iPCharacterEnum = default;
			FlowOutput result = default;
			IPCharacterEnum iPCharacterEnum3 = default;
			bool flag = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (num4 >= characterBranches.Count)
					{
						goto IL_0316;
					}
					num = 6;
					break;
				case 19:
					if (characterBranches.Count == 0)
					{
						goto IL_022a;
					}
					if (outSelectionFlows != null)
					{
						num = 7;
						break;
					}
					goto IL_015b;
				case 2:
					if (num3 < characterBranches.Count)
					{
						num = 15;
						break;
					}
					return null;
				case 9:
					return DialogueCharacterFilterNodeHandler.GetPinByIndex((List<FlowOutput>)(outSelectionFlows), (num3));
				case 22:
					return DialogueCharacterFilterNodeHandler.GetPinByIndex((List<FlowOutput>)(outSelectionFlows), (num3));
				case 8:
				{
					int num6 = (int)eCharacterFilterSlot;
					num5 = DialogueCharacterFilterNodeHandler.GetCharacterIDAtSlot((DialogueCharacterFilterNode)(flowNode), (num6));
					if (num5 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return null;
					}
					num = 10;
					break;
				}
				case 12:
					num = ((iPCharacterEnum2 == (IPCharacterEnum)-1) ? 9 : 0);
					break;
				case 6:
					num = (DialogueCharacterFilterNode.IsValidRoleBranch((IPCharacterEnum)((int)characterBranches[num4])) ? 21 : 20);
					break;
				case 15:
					iPCharacterEnum2 = characterBranches[num3];
					if (DialogueCharacterFilterNode.IsValidRoleBranch((IPCharacterEnum)((int)iPCharacterEnum2)))
					{
						num = 12;
						break;
					}
					goto IL_0078;
				case 7:
					if (outSelectionFlows.Count != 0)
					{
						num = 18;
						break;
					}
					goto IL_015b;
				case 11:
					eCharacterFilterSlot = ((DialogueCharacterFilterNode)(flowNode)).GetEffectiveSlot();
					if (!DialogueCharacterFilterNode.IsValidSlot((ECharacterFilterSlot)((int)eCharacterFilterSlot)))
					{
						return null;
					}
					num = 1;
					break;
				case 4:
					if (!DialogueCharacterFilterNodeHandler.TeamContainsRole((DialogueCharacterFilterNode)(flowNode), (IPCharacterEnum)((int)iPCharacterEnum)))
					{
						return null;
					}
					return result;
				case 16:
					num3 = 0;
					goto IL_0201;
				case 10:
					iPCharacterEnum3 = DialogueUtil.GetCharacterEnum((num5));
					if (iPCharacterEnum3 == IPCharacterEnum.None)
					{
						return null;
					}
					num = 16;
					break;
				case 17:
					num3 += 1;
					goto IL_0201;
				case 1:
					num = ((eCharacterFilterSlot != (ECharacterFilterSlot)-1) ? 8 : 14);
					break;
				default:
					characterBranches = flowNode.characterBranches;
					outSelectionFlows = flowNode.outSelectionFlows;
					if (characterBranches != null)
					{
						num = 19;
						break;
					}
					goto IL_022a;
				case 18:
					flag = (byte)(0) != 0;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_03a0;
				case 0:
					if (iPCharacterEnum2 == iPCharacterEnum3)
					{
						num = 22;
						break;
					}
					goto IL_0078;
				case 21:
					flag = (byte)(1) != 0;
					goto IL_0316;
				case 20:
					num4 += 1;
					goto IL_03a0;
				case 3:
					iPCharacterEnum = characterBranches[num2];
					result = DialogueCharacterFilterNodeHandler.GetPinByIndex((List<FlowOutput>)(outSelectionFlows), (num2));
					if (iPCharacterEnum != (IPCharacterEnum)-1)
					{
						num = 4;
						break;
					}
					return result;
				case 14:
					{
						num2 = DialogueCharacterFilterNodeHandler.FindFirstValidBranchIndex((List<IPCharacterEnum>)(characterBranches));
						if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 3;
							break;
						}
						return null;
					}
					IL_0078:
					num = 17;
					break;
					IL_03a0:
					num = 5;
					break;
					IL_0316:
					if (flag)
					{
						num = 11;
						break;
					}
					return null;
					IL_015b:
					return null;
					IL_0201:
					num = 2;
					break;
					IL_022a:
					return null;
				}
			}
		}

		private static int FindFirstValidBranchIndex(List<IPCharacterEnum> branches)
		{
			int num2 = default;
						goto __obf_state_173_default;
			__obf_state_173_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0037;
			__obf_state_173_0:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_0037;
			__obf_state_173_2:
				if (DialogueCharacterFilterNode.IsValidRoleBranch((IPCharacterEnum)((int)branches[num2])))
				{
					return num2;
				}
				goto __obf_state_173_0;
			__obf_state_173_3:
				{
					if (num2 < branches.Count)
					{
						goto __obf_state_173_2;
					}
					return -1;
				}
			IL_0037:
				goto __obf_state_173_3;


		}

		private static FlowOutput GetPinByIndex(List<FlowOutput> pins, int index)
		{
			if (pins != null)
			{
								goto __obf_state_174_default;
				__obf_state_174_default:
					if (index >= ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_174_1;
					}
					goto IL_004a;
				__obf_state_174_1:
					if (index < pins.Count)
					{
						goto __obf_state_174_2;
					}
					goto IL_004a;
				__obf_state_174_2:
					{
						return pins[index];
					}
				IL_004a:
					return null;


			}
			return null;
		}

		private static int GetCharacterIDAtSlot(DialogueCharacterFilterNode flowNode, int slotIndex)
		{
			int num = 0;
			IStoryDataProvider storyDataProvider = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					if (storyDataProvider == null)
					{
						return -1;
					}
					break;
				case 1:
					return ((IStoryDataProvider)(storyDataProvider)).GetStoryCharacterIdByPosition((slotIndex));
				}
				num = 1;
			}
		}

		private static bool TeamContainsRole(DialogueCharacterFilterNode flowNode, IPCharacterEnum targetRole)
		{
			int num;
			if (targetRole != IPCharacterEnum.None)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_0083;
			IL_0083:
			num = 3;
			goto IL_0009;
			IL_0009:
			int num3 = default;
			int num2 = default;
			int num4 = default;
			StoryComponent storyComponent = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (DialogueUtil.GetCharacterEnum((num3)) == targetRole)
					{
						num = 8;
						continue;
					}
					goto IL_0120;
				case 1:
					return (byte)(0) != 0;
				case 6:
					num = ((num2 < num4) ? 0 : 7);
					continue;
				case 3:
					return (byte)(0) != 0;
				case 5:
					num4 = ((StoryComponent)(storyComponent)).GetCharacterSlotsCount();
					num2 = 0;
					goto IL_0144;
				case 0:
					num3 = ((StoryComponent)(storyComponent)).GetCharacterID((num2));
					if (num3 > 0)
					{
						num = 10;
						continue;
					}
					goto IL_0120;
				case 9:
					storyComponent = ((Entity)(((Node)(flowNode)).ClientScene())).GetComponent<StoryComponent>();
					num = ((storyComponent != null) ? 5 : 1);
					continue;
				case 8:
					return (byte)(1) != 0;
				case 4:
					num2 += 1;
					goto IL_0144;
				case 7:
					{
						return (byte)(0) != 0;
					}
					IL_0120:
					num = 4;
					continue;
					IL_0144:
					num = 6;
					continue;
				}
				if (targetRole != (IPCharacterEnum)-1)
				{
					num = 9;
					continue;
				}
				break;
			}
			goto IL_0083;
		}
	}
}
