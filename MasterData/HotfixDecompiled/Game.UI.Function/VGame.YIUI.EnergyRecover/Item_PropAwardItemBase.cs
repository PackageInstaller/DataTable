namespace VGame.YIUI.EnergyRecover
{
	public abstract class Item_PropAwardItemBase : BaseComponent
	{
		public enum Edifferenttimebgcolor
		{
			black,
			red
		}

		public const string PkgName = "EnergyRecover";

		public const string ResName = "Item_PropAwardItem";

		public const string ResLoadPath = "VGameUI/EnergyRecover/Prefabs/DependentRes/Item_PropAwardItem.prefab";

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComDifferenttimebgcolor { get; private set; }

		public UIButton u_ComImageUIButton { get; private set; }

		public RectTransform u_ComNode_TimeRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TimeTextMeshProUGUI { get; private set; }

		public Item_CommonItem_2_Big u_UIItem_Award { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_PropAwardItemBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_PropAwardItemBase)(this)).u_ComDifferenttimebgcolor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComDifferenttimebgcolor")));
			((Item_PropAwardItemBase)(this)).u_ComImageUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComImageUIButton")));
			((Item_PropAwardItemBase)(this)).u_ComNode_TimeRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_TimeRectTransform")));
			((Item_PropAwardItemBase)(this)).u_ComTxt_TimeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TimeTextMeshProUGUI")));
			((Item_PropAwardItemBase)(this)).u_UIItem_Award = (Item_CommonItem_2_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_CommonItem_2_Big>((string)("Item_Award")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStatedifferenttimebgcolor(Edifferenttimebgcolor stateEnum)
		{
			((UIStateBinder)(((Item_PropAwardItemBase)(this)).u_ComDifferenttimebgcolor)).ApplyState(((int)stateEnum));
		}
	}
}
