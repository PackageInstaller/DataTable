namespace VGame.FunctionView
{
	public class CheckLocalEventCompleteNodeHandler : AExecTriggerNodeHandler<CheckLocalEventCompleteNode>
	{
		protected override bool RegisterDefaultOutput => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		protected override void RegisterCustomPorts(CheckLocalEventCompleteNode flowNode)
		{
			TraceRt.ViewEnter((351180961));
			FlowOutput completeOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)("完成"), (string)(""));
			TraceRt.ViewExit();
			flowNode.completeOutput = completeOutput;
			TraceRt.ViewEnter((0x4EE58967 ^ 1235520835));
			FlowOutput incompleteOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)("未完成"), (string)(""));
			TraceRt.ViewExit();
			flowNode.incompleteOutput = incompleteOutput;
		}

		protected override void Exec(Flow flow, CheckLocalEventCompleteNode flowNode)
		{
			int num = 2;
			FlowOutput flowOutput2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
				{
					FlowOutput flowOutput = flowOutput2;
					TraceRt.ViewEnter((175190325));
					((FlowOutput)(flowOutput)).Call((flow));
					TraceRt.ViewExit();
					return;
				}
				}
				FlowOutput flowOutput3 = ((ATriggerNodeHandler)(this)).ResolveOutputPort((FlowNode)(flowNode), (Func<FlowOutput>)((Func<FlowOutput>)(() => ((CheckLocalEventCompleteNodeHandler)(this)).SelectOutputPort((CheckLocalEventCompleteNode)(flowNode)))));
				if (flowOutput3 == null)
				{
					flowOutput2 = flowOutput3;
					num = 0;
				}
				else
				{
					flowOutput2 = flowOutput3;
					num = 1;
				}
			}
		}

		private FlowOutput SelectOutputPort(CheckLocalEventCompleteNode flowNode)
		{
			int num = 6;
			IStoryDataProvider storyDataProvider = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!((CheckLocalEventCompleteNodeHandler)(this)).IsLocalEventComplete((IStoryDataProvider)(storyDataProvider), (CheckLocalEventCompleteNode)(flowNode))) ? 2 : 7);
					break;
				case 0:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider != null) ? 1 : 3);
					break;
				case 5:
					if (flowNode.CharacterIP == IPCharacterEnum.None)
					{
						num = 4;
						break;
					}
					goto IL_00c5;
				default:
					if (flowNode.MatchMode == CheckLocalEventCompleteNode.ECharacterMatchMode.Single)
					{
						num = 5;
						break;
					}
					goto IL_00c5;
				case 4:
					Log.LogWarning((string)("[CheckLocalEventCompleteNode] 角色未配置(None)，该节点未生效，走未完成引脚"));
					return flowNode.incompleteOutput;
				case 3:
					Log.LogWarning((string)("[CheckLocalEventCompleteNode] StoryDataProvider 为空，走未完成引脚"));
					return flowNode.incompleteOutput;
				case 2:
					return flowNode.incompleteOutput;
				case 7:
					{
						return flowNode.completeOutput;
					}
					IL_00c5:
					num = 0;
					break;
				}
			}
		}

		public override FlowNode GetSimulatedNextNode(CheckLocalEventCompleteNode flowNode)
		{
			return ((ATriggerNodeHandler)(this)).GetNextNodeByPort((FlowOutput)(((CheckLocalEventCompleteNodeHandler)(this)).SelectOutputPort((CheckLocalEventCompleteNode)(flowNode))));
		}

		private bool IsLocalEventComplete(IStoryDataProvider dataProvider, CheckLocalEventCompleteNode flowNode)
		{
			int num = 0;
			List<IPCharacterEnum> list = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (list.Count == 0)
					{
						goto IL_00ad;
					}
					num = 3;
					break;
				case 2:
					Log.LogWarning((string)("[CheckLocalEventCompleteNode] 队伍角色列表为空，走未完成引脚"));
					return (byte)(0) != 0;
				case 4:
					list = ((IStoryDataProvider)(dataProvider)).GetCharacters();
					if (list != null)
					{
						num = 1;
						break;
					}
					goto IL_00ad;
				case 5:
					return ((IStoryDataProvider)(dataProvider)).GetCharacterLocalEventCompleted((IPCharacterEnum)((int)flowNode.CharacterIP));
				default:
					num = ((flowNode.MatchMode == CheckLocalEventCompleteNode.ECharacterMatchMode.Single) ? 5 : 4);
					break;
				case 3:
					{
						bool flag = flowNode.MatchMode == (CheckLocalEventCompleteNode.ECharacterMatchMode)2;
						bool flag2 = (byte)(0) != 0;
						List<IPCharacterEnum>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0153:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 0:
										return (flag ? 1 : 0) == 0;
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00e3;
										}
										num = 1;
										continue;
									}
									IPCharacterEnum current = enumerator.Current;
									flag2 = (byte)(1) != 0;
									if (((IStoryDataProvider)(dataProvider)).GetCharacterLocalEventCompleted((IPCharacterEnum)((int)current)) != flag)
									{
										num = 0;
										continue;
									}
									goto IL_0153;
									continue;
									end_IL_00e3:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						return 0 switch
						{
							_ => flag & flag2, 
						};
					}
					IL_00ad:
					num = 2;
					break;
				}
			}
		}
	}
}
