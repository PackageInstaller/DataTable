namespace VGame.FunctionView
{
	public class CultivationAnimPlayedCheckNodeHandler : AExecTriggerNodeHandler<CultivationAnimPlayedCheckNode>
	{
		protected override bool RegisterDefaultOutput => (byte)(0) != 0;

		protected override void RegisterCustomPorts(CultivationAnimPlayedCheckNode flowNode)
		{
			TraceRt.ViewEnter((145283068));
			FlowOutput playedOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)("Played"), (string)(""));
			TraceRt.ViewExit();
			flowNode.playedOutput = playedOutput;
			TraceRt.ViewEnter((394232707));
			FlowOutput notPlayedOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)("NotPlayed"), (string)(""));
			TraceRt.ViewExit();
			flowNode.notPlayedOutput = notPlayedOutput;
		}

		protected override void Exec(Flow flow, CultivationAnimPlayedCheckNode node)
		{
			int num = 1;
			FlowOutput flowOutput2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
				{
					FlowOutput flowOutput = flowOutput2;
					TraceRt.ViewEnter((489956278));
					((FlowOutput)(flowOutput)).Call((flow));
					TraceRt.ViewExit();
					return;
				}
				}
				FlowOutput flowOutput3 = ((ATriggerNodeHandler)(this)).ResolveOutputPort((FlowNode)(node), (Func<FlowOutput>)((Func<FlowOutput>)(() => ((CultivationAnimPlayedCheckNodeHandler)(this)).SelectOutputPort((CultivationAnimPlayedCheckNode)(node)))));
				if (flowOutput3 == null)
				{
					flowOutput2 = flowOutput3;
					num = 0;
				}
				else
				{
					flowOutput2 = flowOutput3;
					num = 2;
				}
			}
		}

		private FlowOutput SelectOutputPort(CultivationAnimPlayedCheckNode node)
		{
			int num = 3;
			int num4 = default;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 4:
					num2 = 0;
					goto IL_00be;
				case 2:
				{
					int num3 = num4;
					num = ((!((CultivationAnimPlayedCheckNodeHandler)(this)).Match((CultivationAnimPlayedCheckNode)(node), (num3))) ? 5 : 1);
					continue;
				}
				case 5:
					return node.notPlayedOutput;
				case 0:
					num2 = cultivationCharacterData.StoryCharacterID;
					goto IL_00be;
				case 1:
					{
						return node.playedOutput;
					}
					IL_00be:
					num4 = num2;
					num = 2;
					continue;
				}
				CultivationCharacterData cultivationCharacterData2 = ((CultivationScriptComponent)(((CultivationComponent)(((Entity)(((Node)(node)).ClientScene())).CultivationComp())).ScriptComp())).GetCharacterByIP((IPCharacterEnum)((int)node.characterIP));
				if (cultivationCharacterData2 == null)
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 4;
				}
				else
				{
					cultivationCharacterData = cultivationCharacterData2;
					num = 0;
				}
			}
		}

		public override FlowNode GetSimulatedNextNode(CultivationAnimPlayedCheckNode flowNode)
		{
			return ((ATriggerNodeHandler)(this)).GetNextNodeByPort((FlowOutput)(((CultivationAnimPlayedCheckNodeHandler)(this)).SelectOutputPort((CultivationAnimPlayedCheckNode)(flowNode))));
		}

		private bool Match(CultivationAnimPlayedCheckNode node, int characterID)
		{
			int num = 0;
			int num3 = default;
			List<ECultivationAnimVariant> variants = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					return (byte)(1) != 0;
				case 13:
					num = ((num3 >= variants.Count) ? 5 : 8);
					break;
				case 6:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_019e;
				case 7:
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_019e;
				case 3:
					return (byte)(1) != 0;
				case 9:
					num = ((!CultivationAnimPlaybackTracker.HasPlayedVariant((ECultivationAnimVariant)((int)variants[num2]), (characterID))) ? 15 : 1);
					break;
				default:
					variants = node.variants;
					if (variants != null)
					{
						num = 11;
						break;
					}
					goto IL_0061;
				case 14:
					num = ((node.matchMode != ECultivationAnimVariantMatchMode.All) ? 6 : 2);
					break;
				case 10:
					return (byte)(0) != 0;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_017d;
				case 15:
					return (byte)(0) != 0;
				case 8:
					num = (CultivationAnimPlaybackTracker.HasPlayedVariant((ECultivationAnimVariant)((int)variants[num3]), (characterID)) ? 3 : 7);
					break;
				case 2:
					num2 = 0;
					goto IL_017d;
				case 4:
					num = ((num2 < variants.Count) ? 9 : 12);
					break;
				case 11:
					if (variants.Count != 0)
					{
						num = 14;
						break;
					}
					goto IL_0061;
				case 5:
					{
						return (byte)(0) != 0;
					}
					IL_0061:
					num = 10;
					break;
					IL_017d:
					num = 4;
					break;
					IL_019e:
					num = 13;
					break;
				}
			}
		}
	}
}
