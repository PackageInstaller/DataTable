namespace VGame.YIUI.BattleTopHud
{
	public abstract class Item_Head_SmallBase : BaseComponent
	{
		public enum ESmallHeadState
		{
			Normal,
			Ban
		}

		public enum EIsEmpty
		{
			Has,
			Empty
		}

		public enum Etype
		{
			blue,
			red
		}

		public const string PkgName = "BattleTopHud";

		public const string ResName = "Item_Head_Small";

		public const string ResLoadPath = "VGameUI/BattleTopHud/Prefabs/DependentRes/Item/Item_Head_Small.prefab";

		public UIStateBinder u_ComItem_Head_SmallUIStateBinder { get; private set; }

		public UIStateBinder u_ComItem_Head_SmallUIStateBinder_1 { get; private set; }

		public UIStateBinder u_ComItem_Head_SmallUIStateBinder_2 { get; private set; }

		public Animator u_ComItem_Head_SmallAnimator { get; private set; }

		public Image u_ComImg_Head_GreyImage { get; private set; }

		public Image u_ComImg_HeadImage { get; private set; }

		public RectTransform u_ComGuard_WidgetRectTransform { get; private set; }

		public Image u_ComImg_GuardImage { get; private set; }

		public RectTransform u_ComImg_FrameRectTransform { get; private set; }

		public RectTransform u_ComNode_SealRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_PrgTextMeshProUGUI { get; private set; }

		public RectTransform u_ComNode_JumpTextRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Head_SmallBase)(this)).u_ComItem_Head_SmallUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_Head_SmallUIStateBinder")));
			((Item_Head_SmallBase)(this)).u_ComItem_Head_SmallUIStateBinder_1 = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_Head_SmallUIStateBinder_1")));
			((Item_Head_SmallBase)(this)).u_ComItem_Head_SmallUIStateBinder_2 = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_Head_SmallUIStateBinder_2")));
			((Item_Head_SmallBase)(this)).u_ComItem_Head_SmallAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_Head_SmallAnimator")));
			((Item_Head_SmallBase)(this)).u_ComImg_Head_GreyImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Head_GreyImage")));
			((Item_Head_SmallBase)(this)).u_ComImg_HeadImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_HeadImage")));
			((Item_Head_SmallBase)(this)).u_ComGuard_WidgetRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComGuard_WidgetRectTransform")));
			((Item_Head_SmallBase)(this)).u_ComImg_GuardImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_GuardImage")));
			((Item_Head_SmallBase)(this)).u_ComImg_FrameRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_FrameRectTransform")));
			((Item_Head_SmallBase)(this)).u_ComNode_SealRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_SealRectTransform")));
			((Item_Head_SmallBase)(this)).u_ComTxt_PrgTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_PrgTextMeshProUGUI")));
			((Item_Head_SmallBase)(this)).u_ComNode_JumpTextRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_JumpTextRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateSmallHeadState(ESmallHeadState stateEnum)
		{
			((UIStateBinder)(((Item_Head_SmallBase)(this)).u_ComItem_Head_SmallUIStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsEmpty(EIsEmpty stateEnum)
		{
			((UIStateBinder)(((Item_Head_SmallBase)(this)).u_ComItem_Head_SmallUIStateBinder_1)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStatetype(Etype stateEnum)
		{
			((UIStateBinder)(((Item_Head_SmallBase)(this)).u_ComItem_Head_SmallUIStateBinder_2)).ApplyState(((int)stateEnum));
		}
	}
}
