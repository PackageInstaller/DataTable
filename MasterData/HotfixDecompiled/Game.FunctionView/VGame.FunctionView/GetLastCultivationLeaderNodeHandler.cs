namespace VGame.FunctionView
{
	public class GetLastCultivationLeaderNodeHandler : ATriggerNodeHandler<GetLastCultivationLeaderNode>
	{
		public override void RegisterPorts(GetLastCultivationLeaderNode flowNode)
		{
			GetLastCultivationLeaderNode getLastCultivationLeaderNode = flowNode;
			GetLastCultivationLeaderNode getLastCultivationLeaderNode2 = flowNode;
			ValueHandler<int> valueHandler = () => ((GetLastCultivationLeaderNodeHandler)(this)).GetLastCultivationLeader((GetLastCultivationLeaderNode)(flowNode));
			TraceRt.ViewEnter((357419621));
			ValueOutput<int> output = ((FlowNode)(getLastCultivationLeaderNode2)).AddValueOutput((string)("队长IP"), (ValueHandler<int>)(valueHandler), (string)(""));
			TraceRt.ViewExit();
			getLastCultivationLeaderNode.output = output;
		}

		private int GetLastCultivationLeader(GetLastCultivationLeaderNode flowNode)
		{
			int num = 2;
			IReadOnlyList<CultivationCharacterBriefData> readOnlyList = default;
			CultivationCharacterBriefData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					readOnlyList = ((CultivationComponent)(((Entity)(((Node)(flowNode)).Domain())).CultivationComp())).GetCharacters();
					num = ((readOnlyList.Count != 0) ? 0 : 1);
					break;
				case 1:
					return 0;
				case 0:
				{
					using (IEnumerator<CultivationCharacterBriefData> enumerator = readOnlyList.GetEnumerator())
					{
						while (true)
						{
							IL_00ca:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_007d;
									}
									num = 2;
									continue;
								case 1:
									return (int)current.IP;
								}
								current = enumerator.Current;
								if (current.IsLeader)
								{
									num = 1;
									continue;
								}
								goto IL_00ca;
								continue;
								end_IL_007d:
								break;
							}
							break;
						}
					}
					return 0 switch
					{
						_ => 0, 
					};
				}
				}
			}
		}
	}
}
