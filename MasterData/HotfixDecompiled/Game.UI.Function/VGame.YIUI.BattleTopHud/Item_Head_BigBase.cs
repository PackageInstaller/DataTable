namespace VGame.YIUI.BattleTopHud
{
	public abstract class Item_Head_BigBase : BaseComponent
	{
		public enum Etype
		{
			blue,
			red,
			empty
		}

		public const string PkgName = "BattleTopHud";

		public const string ResName = "Item_Head_Big";

		public const string ResLoadPath = "VGameUI/BattleTopHud/Prefabs/DependentRes/Item/Item_Head_Big.prefab";

		public UIStateBinder u_ComType { get; private set; }

		public Animator u_ComItem_Head_BigAnimator { get; private set; }

		public Image u_ComImg_HeadImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_Action_RedTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Action_BlueTextMeshProUGUI { get; private set; }

		public RectTransform u_ComNode_JumpTextRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Head_BigBase)(this)).u_ComType = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComType")));
			((Item_Head_BigBase)(this)).u_ComItem_Head_BigAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_Head_BigAnimator")));
			((Item_Head_BigBase)(this)).u_ComImg_HeadImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_HeadImage")));
			((Item_Head_BigBase)(this)).u_ComTxt_Action_RedTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Action_RedTextMeshProUGUI")));
			((Item_Head_BigBase)(this)).u_ComTxt_Action_BlueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Action_BlueTextMeshProUGUI")));
			((Item_Head_BigBase)(this)).u_ComNode_JumpTextRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_JumpTextRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStatetype(Etype stateEnum)
		{
			((UIStateBinder)(((Item_Head_BigBase)(this)).u_ComType)).ApplyState(((int)stateEnum));
		}
	}
}
