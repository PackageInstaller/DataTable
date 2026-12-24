namespace VGame.YIUI.VtuberBlessMain
{
	public abstract class Item_Festival_BlessingFlowBase : BaseComponent
	{
		public const string PkgName = "VtuberBlessMain";

		public const string ResName = "Item_Festival_BlessingFlow";

		public const string ResLoadPath = "VGameUI/VtuberBlessMain/Prefabs/DependentRes/Item_Festival_BlessingFlow.prefab";

		public RectTransform u_ComNodeRectTransform { get; private set; }

		public RectTransform u_ComMaskRectTransform { get; private set; }

		public Image u_ComImg_RoleImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_ToWhoTextMeshProUGUI { get; private set; }

		public RectTransform u_ComTxt_BlessingContentRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_BlessingContentTextMeshProUGUI { get; private set; }

		public RectTransform u_ComLikeRateRectTransform { get; private set; }

		public RectTransform u_ComTxt_LikeRateRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_LikeRateTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Festival_BlessingFlowBase)(this)).u_ComNodeRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNodeRectTransform")));
			((Item_Festival_BlessingFlowBase)(this)).u_ComMaskRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMaskRectTransform")));
			((Item_Festival_BlessingFlowBase)(this)).u_ComImg_RoleImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_RoleImage")));
			((Item_Festival_BlessingFlowBase)(this)).u_ComTxt_ToWhoTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ToWhoTextMeshProUGUI")));
			((Item_Festival_BlessingFlowBase)(this)).u_ComTxt_BlessingContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTxt_BlessingContentRectTransform")));
			((Item_Festival_BlessingFlowBase)(this)).u_ComTxt_BlessingContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_BlessingContentTextMeshProUGUI")));
			((Item_Festival_BlessingFlowBase)(this)).u_ComLikeRateRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLikeRateRectTransform")));
			((Item_Festival_BlessingFlowBase)(this)).u_ComTxt_LikeRateRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTxt_LikeRateRectTransform")));
			((Item_Festival_BlessingFlowBase)(this)).u_ComTxt_LikeRateTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LikeRateTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
