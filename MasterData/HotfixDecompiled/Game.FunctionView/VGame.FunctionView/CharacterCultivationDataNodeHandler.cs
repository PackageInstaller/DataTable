namespace VGame.FunctionView
{
	public class CharacterCultivationDataNodeHandler : AFlowNodeHandler<CharacterCultivationDataNode>
	{
		private CharacterCultivationDataNode flowNode;

		public override void RegisterPorts(CharacterCultivationDataNode flowNode)
		{
			this.flowNode = flowNode;
			ValueHandler<int> valueHandler = GetCharacterCultivationData;
			TraceRt.ViewEnter((62204613));
			((FlowNode)(flowNode)).AddValueOutput((string)("Value"), (ValueHandler<int>)(valueHandler), (string)(""));
			TraceRt.ViewExit();
		}

		private int GetCharacterCultivationData()
		{
			int num = 1;
			ECultivationDataType dataType = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((CharacterCultivationDataNodeHandler)(this)).GetFavorabilityData((CharacterCultivationDataNode)(flowNode));
				case 0:
					if (dataType == (ECultivationDataType)2)
					{
						num = 3;
						break;
					}
					return -1;
				default:
					dataType = flowNode.DataType;
					num = ((dataType != (ECultivationDataType)(1)) ? 0 : 2);
					break;
				case 3:
					return ((CharacterCultivationDataNodeHandler)(this)).GetStressData((CharacterCultivationDataNode)(flowNode));
				}
			}
		}

		private int GetFavorabilityData(CharacterCultivationDataNode flowNode)
		{
			int num = 2;
			IStoryDataProvider storyDataProvider = default;
			IPCharacterEnum iPCharacterEnum3 = default;
			IPCharacterEnum iPCharacterEnum4 = default;
			IPCharacterEnum iPCharacterEnum2 = default;
			IPCharacterEnum iPCharacterEnum = default;
			bool flag2 = default;
			int num2 = default;
			int num6;
			int num5 = default;
			while (true)
			{
				int num4;
				int num3;
				switch (num)
				{
				case 5:
					num4 = ((IStoryDataProvider)(storyDataProvider)).GetRelationToPlayer((IPCharacterEnum)((int)iPCharacterEnum3));
					goto IL_01af;
				case 1:
					num4 = ((IStoryDataProvider)(storyDataProvider)).GetRelationToCharacter((IPCharacterEnum)((int)iPCharacterEnum3), (IPCharacterEnum)((int)iPCharacterEnum4));
					goto IL_01af;
				default:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					if (storyDataProvider != null)
					{
						num = 4;
						continue;
					}
					return -1;
				case 0:
					iPCharacterEnum3 = iPCharacterEnum2;
					iPCharacterEnum4 = (IPCharacterEnum)(0);
					goto IL_018c;
				case 6:
					iPCharacterEnum3 = iPCharacterEnum;
					if (!flag2)
					{
						num = 8;
						continue;
					}
					num3 = (int)iPCharacterEnum2;
					goto IL_01a1;
				case 3:
					iPCharacterEnum4 = (IPCharacterEnum)num2;
					goto IL_018c;
				case 8:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01a1;
				case 7:
					num6 = num5;
					if (num6 == 0)
					{
						num6 = -1;
					}
					break;
				case 4:
					{
						iPCharacterEnum = ((CharacterCultivationDataNodeHandler)(this)).GetIPFromSelection((IStoryDataProvider)(storyDataProvider), (ECharacterSelectionType)((int)flowNode.SelectionType1), (Position)((int)flowNode.Position1), (IPCharacterEnum)((int)flowNode.CharacterIP1));
						iPCharacterEnum2 = ((CharacterCultivationDataNodeHandler)(this)).GetIPFromSelection((IStoryDataProvider)(storyDataProvider), (ECharacterSelectionType)((int)flowNode.SelectionType2), (Position)((int)flowNode.Position2), (IPCharacterEnum)((int)flowNode.CharacterIP2));
						bool flag = ((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((IPCharacterEnum)((int)iPCharacterEnum));
						flag2 = ((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((IPCharacterEnum)((int)iPCharacterEnum2));
						if (!flag && !flag2)
						{
							return -1;
						}
						num = ((!flag) ? 0 : 6);
						continue;
					}
					IL_01a1:
					num2 = num3;
					num = 3;
					continue;
					IL_018c:
					num = ((iPCharacterEnum4 != IPCharacterEnum.None) ? 1 : 5);
					continue;
					IL_01af:
					num5 = num4;
					num = 7;
					continue;
				}
				break;
			}
			return num6;
		}

		private int GetStressData(CharacterCultivationDataNode flowNode)
		{
			IPCharacterEnum iPCharacterEnum = default;
			IStoryDataProvider storyDataProvider = default;
						goto __obf_state_148_default;
			__obf_state_148_1:
				iPCharacterEnum = ((CharacterCultivationDataNodeHandler)(this)).GetIPFromSelection((IStoryDataProvider)(storyDataProvider), (ECharacterSelectionType)((int)flowNode.SelectionType1), (Position)((int)flowNode.Position1), (IPCharacterEnum)((int)flowNode.CharacterIP1));
				if (!((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((IPCharacterEnum)((int)iPCharacterEnum)))
				{
					return -1;
				}
				goto __obf_state_148_0;
			__obf_state_148_default:
				storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
				if (storyDataProvider == null)
				{
					return -1;
				}
				goto __obf_state_148_1;
			__obf_state_148_0:
				return ((IStoryDataProvider)(storyDataProvider)).GetCharacterPressureByIP((IPCharacterEnum)((int)iPCharacterEnum));


		}

		private IPCharacterEnum GetIPFromSelection(IStoryDataProvider dataProvider, ECharacterSelectionType selectionType, Position position, IPCharacterEnum characterIP)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((IStoryDataProvider)(dataProvider)).GetCharacterIpIdByPosition(((int)position));
				}
				if (selectionType == (ECharacterSelectionType)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					num = 0;
					continue;
				}
				return characterIP;
			}
		}
	}
}
