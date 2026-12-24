namespace VGame.YIUI.StoryStatusDisplayTips
{
	public sealed class StoryStatusDisplayTipsItem : StoryStatusDisplayTipsItemBase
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

		public void UpdateStoryStatusDisplayTipsItemData(StoryStatusDisplayTipsItemData data)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((data.storyStatusDisplayID != 0) ? 1 : 0);
					break;
				case 0:
					((TMP_Text)(((StoryStatusDisplayTipsItemBase)(this)).u_ComStoryStatusDisplayTipsTxtRectTransform)).text = (string)(data.storyStatusDisplayTipsName + "与你的命运链接有所改变...");
					return;
				case 1:
				{
					string text = Lang.GetText((data.storyStatusDisplayID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((TMP_Text)(((StoryStatusDisplayTipsItemBase)(this)).u_ComStoryStatusDisplayTipsTxtRectTransform)).text = (string)(data.storyStatusDisplayTipsName + "获得状态 " + text);
					return;
				}
				}
			}
		}
	}
}
