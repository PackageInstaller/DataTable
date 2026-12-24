namespace VGame.YIUI.StoryStatusDisplayTips
{
	public abstract class StoryStatusDisplayTipsItemBase : BaseComponent
	{
		public const string PkgName = "StoryStatusDisplayTips";

		public const string ResName = "StoryStatusDisplayTipsItem";

		public const string ResLoadPath = "VGameUI/StoryStatusDisplayTips/Prefabs/DependentRes/StoryStatusDisplayTipsItem.prefab";

		public TextMeshProUGUI u_ComStoryStatusDisplayTipsTxtRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((StoryStatusDisplayTipsItemBase)(this)).u_ComStoryStatusDisplayTipsTxtRectTransform = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComStoryStatusDisplayTipsTxtRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
