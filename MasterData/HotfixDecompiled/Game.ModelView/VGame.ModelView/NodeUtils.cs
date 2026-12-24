namespace VGame.ModelView
{
	public static class NodeUtils
	{
		public static IPCharacterEnum GetActuallyIP(ETeamMate teamMate, IPCharacterEnum expectedIP)
		{
			int num = 2;
			StoryComponent storyComponent = default;
			int num2 = default;
			IPCharacterEnum result = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					storyComponent = ((Entity)(SceneUtil.FirstClientScene())).GetComponent<StoryComponent>();
					num2 = (int)teamMate;
					if (((StoryComponent)(storyComponent)).CharacterSlots.Count > num2)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					result = ((CharacterTeamSlot)(((StoryComponent)(storyComponent)).CharacterSlots[num2])).GetCharacterEnum();
					break;
				case 1:
					result = expectedIP;
					break;
				default:
					result = (IPCharacterEnum)(0);
					num = ((teamMate == (ETeamMate)ExprUtility.Multiply((-996003215), (1729716958))) ? 1 : 0);
					continue;
				}
				break;
			}
			return result;
		}

		public static int GetActuallyIP(ETeamMateWithPlayer teamMate, IPCharacterEnum expectedIP)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return -2;
				case 0:
					return (int)NodeUtils.GetActuallyIP((ETeamMate)((int)teamMate), (IPCharacterEnum)((int)expectedIP));
				}
				num = ((teamMate == (ETeamMateWithPlayer)-1) ? 1 : 0);
			}
		}

		public static int GetActuallyIP_ShowOrder(int showOrder, IPCharacterEnum expectedIP)
		{
			int num = 1;
			int result = default;
			StoryComponent storyComponent = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					result = ExprUtility.Multiply((-996003215), (1729716958));
					break;
				case 0:
					result = (int)((CharacterTeamSlot)(((StoryComponent)(storyComponent)).CharacterSlots[num2])).GetCharacterEnum();
					break;
				case 2:
					if (expectedIP == (IPCharacterEnum)-1 || expectedIP == IPCharacterEnum.None)
					{
						num = 3;
						continue;
					}
					goto IL_0144;
				case 5:
					Log.Error((string)(ZString.Format((string)("[Story]ShowOrder must be greater than 0, cur: {0}"), (showOrder))));
					return 0;
				case 6:
					result = (int)expectedIP;
					break;
				case 4:
					storyComponent = ((Entity)(SceneUtil.FirstClientScene())).GetComponent<StoryComponent>();
					num2 = showOrder - ExprUtility.Xor((-2097817526), (-2097817525));
					if (((StoryComponent)(storyComponent)).CharacterSlots.Count > num2)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num = ((showOrder < 0) ? 5 : 7);
					continue;
				case 7:
					{
						result = 0;
						if (showOrder == 0)
						{
							num = 2;
							continue;
						}
						goto IL_0144;
					}
					IL_0144:
					num = ((showOrder == 0) ? 6 : 4);
					continue;
				}
				break;
			}
			return result;
		}
	}
}
