namespace VGame.Model
{
	public class StoryComponent : Entity, IAwake<bool>, IDestroy, IUpdate
	{
		public readonly List<Story> StoryList = new List<Story>();

		public readonly List<Story> PrepareStoryList = new List<Story>();

		[NonSerialized]
		public readonly HashSet<int> CrossStagePreloadStoryIds = new HashSet<int>();

		[NonSerialized]
		public readonly HashSet<int> HandedOffPreloadStoryIds = new HashSet<int>();

		public readonly List<string> RunningCutsceneNameList = new List<string>();

		public bool bGlobalMode = (byte)(1) != 0;

		public Dictionary<int, CharacterTeamSlot> InBattleCharacterSlots = new Dictionary<int, CharacterTeamSlot>();

		[NonSerialized]
		public bool SkipNextCharacterAnimStateClear;

		[NonSerialized]
		public int TakenOverCharacterPosition = -1;

		[NonSerialized]
		public int ReviewScopeDepth;

		public StringReplacer StoryStringReplacer;

		public PhoneStoryInfo PhoneStoryInfo;

		public Dictionary<int, List<int>> SenderPhoneStories = new Dictionary<int, List<int>>();

		public List<BubbleDialogue> TriggerBubbleLs;

		public List<string> CutscenePrefabPaths = new List<string>();

		public List<string> StationTemplatePrefabPaths = new List<string>();

		public int? PreStoryID;

		public int? PreStorySceneID;

		public int? LoadStoryID;

		public int? LoadStorySceneID;

		public int? LastSceneStoryID;

		public int? CurrentNodeID;

		public int? PreviousNodeID;

		public cfg.Cultivation.SceneSubLevel CurSceneSubLevel;

		public List<ConversationData> ConversationRecordLs = new List<ConversationData>(100);

		public bool GlobalMode => bGlobalMode;

		public List<CharacterTeamSlot> CharacterSlots { get; set; } = new List<CharacterTeamSlot>();

		public List<CharacterTeamSlot> PreloadCharacterSlots { get; set; } = new List<CharacterTeamSlot>();

		public ALoader GetActiveStoryLoader(Story story)
		{
			if (story != null)
			{
				int num = 0;
				StoryResourceScopeComponent storyResourceScopeComponent = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return null;
					case 2:
						return ((StoryResourceScopeComponent)(storyResourceScopeComponent)).GetActiveLoader();
					}
					StoryResourceScopeComponent storyResourceScopeComponent2 = ((Entity)(story)).GetComponent<StoryResourceScopeComponent>();
					if (storyResourceScopeComponent2 == null)
					{
						storyResourceScopeComponent = storyResourceScopeComponent2;
						num = 1;
					}
					else
					{
						storyResourceScopeComponent = storyResourceScopeComponent2;
						num = 2;
					}
				}
			}
			return null;
		}

		public ALoader GetCurrentStoryOwnedLoader()
		{
			int num = 0;
			int num2 = default;
			Story story2 = default;
			int value = default;
			int num3 = default;
			Story story = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 < PrepareStoryList.Count)
					{
						num = 6;
						break;
					}
					return null;
				case 9:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_01dd;
				case 7:
					return ((StoryComponent)(this)).GetActiveStoryLoader((Story)(story2));
				case 12:
					if (((Story)(story2)).StoryId == value)
					{
						num = 7;
						break;
					}
					goto IL_006f;
				case 4:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_00e7;
				case 10:
					num2 = 0;
					goto IL_01dd;
				case 5:
					num = ((num3 >= StoryList.Count) ? 10 : 8);
					break;
				case 1:
					value = LoadStoryID.Value;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00e7;
				case 8:
					story = StoryList[num3];
					if (story != null)
					{
						num = 2;
						break;
					}
					goto IL_0170;
				case 6:
					story2 = PrepareStoryList[num2];
					if (story2 != null)
					{
						num = 12;
						break;
					}
					goto IL_006f;
				case 11:
					return ((StoryComponent)(this)).GetActiveStoryLoader((Story)(story));
				default:
					if (LoadStoryID.HasValue)
					{
						num = 1;
						break;
					}
					return null;
				case 2:
					{
						if (((Story)(story)).StoryId == value)
						{
							num = 11;
							break;
						}
						goto IL_0170;
					}
					IL_00e7:
					num = 5;
					break;
					IL_006f:
					num = 9;
					break;
					IL_0170:
					num = 4;
					break;
					IL_01dd:
					num = 3;
					break;
				}
			}
		}
	}
}
