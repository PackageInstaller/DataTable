namespace VGame.YIUI.Common
{
	public abstract class Item_BPBuffBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_BPBuff";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_BPBuff.prefab";

		public RectTransform u_ComLayersRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public Animator u_ComItem_BPBuffAnimator { get; private set; }

		public UIStateBinder u_ComBPState { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_BPBuffBase)(this)).u_ComLayersRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLayersRectTransform")));
			((Item_BPBuffBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_BPBuffBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_BPBuffBase)(this)).u_ComItem_BPBuffAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComItem_BPBuffAnimator")));
			((Item_BPBuffBase)(this)).u_ComBPState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBPState")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
