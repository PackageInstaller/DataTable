namespace VGame.YIUI.Achievement
{
	public abstract class StoryViewBase : BaseView
	{
		public const string PkgName = "Achievement";

		public const string ResName = "StoryView";

		public const string ResLoadPath = "VGameUI/Achievement/Prefabs/StoryView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)ExprUtility.Multiply((-1691519837), (0));

		public override EViewStackOption StackOption => (EViewStackOption)ExprUtility.Xor((-2097817526), (-2097817525));

		public override EUICategory Category => (EUICategory)(0);

		public TextMeshProUGUI u_ComTxt_InfoTextMeshProUGUI { get; private set; }

		public UnityEngine.UI.Slider u_ComSliderItemSlider { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalGroupLoopVerticalScrollRect { get; private set; }

		public UIDataValueInt u_DataCurrentNum { get; private set; }

		public UIDataValueInt u_DataNeedNum { get; private set; }

		public AchievementItem u_UIAchievementItem { get; private set; }

		public AchievementItem u_UIAchievementItem_1 { get; private set; }

		public AchievementItem u_UIAchievementItem_2 { get; private set; }

		public AchievementItem u_UIAchievementItem_3 { get; private set; }

		public List<AchievementItem> AchievementItemList { get; private set; }

		protected sealed override void UIBind()
		{
			((VGame.YIUI.Achievement.StoryViewBase)(this)).u_ComTxt_InfoTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_InfoTextMeshProUGUI")));
			((VGame.YIUI.Achievement.StoryViewBase)(this)).u_ComSliderItemSlider = (UnityEngine.UI.Slider)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.Slider>((string)("u_ComSliderItemSlider")));
			((VGame.YIUI.Achievement.StoryViewBase)(this)).u_ComLoopScrollVerticalGroupLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalGroupLoopVerticalScrollRect")));
			((VGame.YIUI.Achievement.StoryViewBase)(this)).u_DataCurrentNum = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataCurrentNum")));
			((VGame.YIUI.Achievement.StoryViewBase)(this)).u_DataNeedNum = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataNeedNum")));
			((VGame.YIUI.Achievement.StoryViewBase)(this)).u_UIAchievementItem = (AchievementItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<AchievementItem>((string)("AchievementItem")));
			((VGame.YIUI.Achievement.StoryViewBase)(this)).u_UIAchievementItem_1 = (AchievementItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<AchievementItem>((string)("AchievementItem_1")));
			((VGame.YIUI.Achievement.StoryViewBase)(this)).u_UIAchievementItem_2 = (AchievementItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<AchievementItem>((string)("AchievementItem_2")));
			((VGame.YIUI.Achievement.StoryViewBase)(this)).u_UIAchievementItem_3 = (AchievementItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<AchievementItem>((string)("AchievementItem_3")));
			((VGame.YIUI.Achievement.StoryViewBase)(this)).AchievementItemList = (List<AchievementItem>)(new List<AchievementItem>(ExprUtility.Add((2018297415), (-2018297411)))
			{
				((VGame.YIUI.Achievement.StoryViewBase)(this)).u_UIAchievementItem,
				((VGame.YIUI.Achievement.StoryViewBase)(this)).u_UIAchievementItem_1,
				((VGame.YIUI.Achievement.StoryViewBase)(this)).u_UIAchievementItem_2,
				((VGame.YIUI.Achievement.StoryViewBase)(this)).u_UIAchievementItem_3
			});
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
