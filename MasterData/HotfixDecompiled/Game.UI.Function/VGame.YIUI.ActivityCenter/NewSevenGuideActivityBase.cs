namespace VGame.YIUI.ActivityCenter
{
	public abstract class NewSevenGuideActivityBase : BaseComponent
	{
		public const string PkgName = "ActivityCenter";

		public const string ResName = "NewSevenGuideActivity";

		public const string ResLoadPath = "VGameUI/ActivityCenter/Prefabs/NewSevenGuideActivity.prefab";

		public UIButton u_ComBtn_HelpUIButton { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect u_ComLoopScrollHorizontalLoopHorizontalScrollRect { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		public Item_Manual_CardRarity u_UIItem_Manual_CardRarity { get; private set; }

		public Item_Manual_DailyBonus u_UIItem_Manual_DailyBonus { get; private set; }

		protected sealed override void UIBind()
		{
			((NewSevenGuideActivityBase)(this)).u_ComBtn_HelpUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_HelpUIButton")));
			((NewSevenGuideActivityBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect>((string)("u_ComLoopScrollHorizontalLoopHorizontalScrollRect")));
			((NewSevenGuideActivityBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
			((NewSevenGuideActivityBase)(this)).u_UIItem_Manual_CardRarity = (Item_Manual_CardRarity)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Manual_CardRarity>((string)("Item_Manual_CardRarity")));
			((NewSevenGuideActivityBase)(this)).u_UIItem_Manual_DailyBonus = (Item_Manual_DailyBonus)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_Manual_DailyBonus>((string)("Item_Manual_DailyBonus")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
