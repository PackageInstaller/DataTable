namespace VGame.FunctionView
{
	public static class StoryCmdNodeUtil
	{
		public static bool IsTeamMateValid(ETeamMate teamMate, IPCharacterEnum characterIP)
		{
			int num = 6;
			StoryComponent storyComponent = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return characterIP == ((CharacterTeamSlot)(((StoryComponent)(storyComponent)).CharacterSlots[num2])).GetCharacterEnum();
				case 1:
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					num2 = (int)teamMate;
					num = ((((StoryComponent)(storyComponent)).CharacterSlots.Count > num2) ? 0 : 2);
					break;
				default:
					num = ((teamMate != (ETeamMate)(-2) && characterIP != IPCharacterEnum.None) ? 4 : 5);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					num = ((characterIP != (IPCharacterEnum)-1) ? 1 : 3);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public static bool IsTeamMateValid(ETeamMateWithPlayer teamMate, IPCharacterEnum characterIP)
		{
			int num;
			if (characterIP != IPCharacterEnum.None)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_00e7;
			IL_00e7:
			num = 3;
			goto IL_0008;
			IL_0008:
			StoryComponent storyComponent = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					return characterIP == ((CharacterTeamSlot)(((StoryComponent)(storyComponent)).CharacterSlots[num2])).GetCharacterEnum();
				case 0:
					if (teamMate == (ETeamMateWithPlayer)-1)
					{
						break;
					}
					num = 4;
					continue;
				case 1:
					return (byte)(1) != 0;
				case 4:
					num = ((characterIP == (IPCharacterEnum)-1) ? 1 : 5);
					continue;
				case 5:
					storyComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<StoryComponent>();
					num2 = (int)teamMate;
					num = ((((StoryComponent)(storyComponent)).CharacterSlots.Count <= num2) ? 2 : 7);
					continue;
				default:
					if (teamMate != (ETeamMateWithPlayer)(-2))
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				break;
			}
			goto IL_00e7;
		}
	}
}
