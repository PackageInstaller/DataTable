namespace VGame.Model
{
	public static class StoryCharacterDataExtensions
	{
		public static void ConvertFrom(this StoryCharacterData self, CultivationCharacterData data, bool isCycleScript)
		{
			if (data == null)
			{
				return;
			}
			int num = 1;
			StoryCharacterData storyCharacterData3 = default;
			StoryCharacterData storyCharacterData = default;
			int pendantUnlocked = default;
			while (true)
			{
				StoryCharacterData storyCharacterData2;
				int num2;
				switch (num)
				{
				case 3:
					storyCharacterData2 = storyCharacterData3;
					num2 = 0;
					goto IL_009f;
				case 0:
					storyCharacterData2 = storyCharacterData3;
					num2 = (data.PendantUnlocked ? 1 : 0);
					goto IL_009f;
				case 2:
					{
						storyCharacterData.PendantUnlocked = (byte)pendantUnlocked != 0;
						return;
					}
					IL_009f:
					pendantUnlocked = num2;
					storyCharacterData = storyCharacterData2;
					num = 2;
					continue;
				}
				self.CharacterEnum = data.IP;
				self.CharacterID = data.StoryCharacterID;
				self.Position = data.Position;
				self.IsLeader = data.IsLeader;
				self.FormInTeam = data.FormInTeam;
				if (isCycleScript)
				{
					storyCharacterData3 = self;
					num = 0;
				}
				else
				{
					storyCharacterData3 = self;
					num = 3;
				}
			}
		}

		public static void ConvertFrom(this StoryCharacterData self, CultivationCharacterBriefData data, bool isCycleScript)
		{
			if (data == null)
			{
				return;
			}
			int num = 0;
			StoryCharacterData storyCharacterData3 = default;
			StoryCharacterData storyCharacterData = default;
			int pendantUnlocked = default;
			while (true)
			{
				StoryCharacterData storyCharacterData2;
				int num2;
				switch (num)
				{
				case 3:
					storyCharacterData2 = storyCharacterData3;
					num2 = (data.PendantUnlocked ? 1 : 0);
					goto IL_009f;
				case 1:
					storyCharacterData2 = storyCharacterData3;
					num2 = 0;
					goto IL_009f;
				case 2:
					{
						storyCharacterData.PendantUnlocked = (byte)pendantUnlocked != 0;
						return;
					}
					IL_009f:
					pendantUnlocked = num2;
					storyCharacterData = storyCharacterData2;
					num = 2;
					continue;
				}
				self.CharacterEnum = data.IP;
				self.CharacterID = data.StoryCharacterID;
				self.Position = data.Position;
				self.IsLeader = data.IsLeader;
				self.FormInTeam = data.FormInTeam;
				if (isCycleScript)
				{
					storyCharacterData3 = self;
					num = 3;
				}
				else
				{
					storyCharacterData3 = self;
					num = 1;
				}
			}
		}
	}
}
