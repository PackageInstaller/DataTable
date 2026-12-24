namespace VGame.YIUI.GloryMemory
{
	public sealed class Group_TeamStoryChapter : Group_TeamStoryChapterBase
	{
		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void SetData(int chapterId)
		{
			int num = 0;
			CGloryMemoryStory cGloryMemoryStory = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.LogError((string)("[GloryMemory][UI][Group_TeamStoryChapter] 背景故事章节配置不存在: chapterId={0}"), (chapterId));
					return;
				default:
					cGloryMemoryStory = ((TbGloryMemoryStory)(((Tables)(CfgManager.tables)).TbGloryMemoryStory)).GetOrDefault((chapterId));
					num = ((cGloryMemoryStory == null) ? 2 : 1);
					break;
				case 1:
					((TMP_Text)(((Group_TeamStoryChapterBase)(this)).u_ComTxt_MainTextMeshProUGUI)).text = (string)(((CGloryMemoryStory)(cGloryMemoryStory)).Title.Substring(ExprUtility.Multiply((-1691519837), (0)), 2));
					((TMP_Text)(((Group_TeamStoryChapterBase)(this)).u_ComTxt_SubTextMeshProUGUI)).text = (string)(((CGloryMemoryStory)(cGloryMemoryStory)).Title.Substring(2));
					((TMP_Text)(((Group_TeamStoryChapterBase)(this)).u_ComTxt_ContentTextMeshProUGUI)).text = (string)(((CGloryMemoryStory)(cGloryMemoryStory)).Text);
					return;
				}
			}
		}
	}
}
