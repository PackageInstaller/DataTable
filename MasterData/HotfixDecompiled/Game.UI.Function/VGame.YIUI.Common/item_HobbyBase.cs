namespace VGame.YIUI.Common
{
	public abstract class item_HobbyBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "item_Hobby";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/item_Hobby.prefab";

		public TextMeshProUGUI u_ComTxt_HobbyTextTextMeshProUGUI { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public RectTransform u_ComImg_UpRectTransform { get; private set; }

		public RectTransform u_ComImg_DownRectTransform { get; private set; }

		public RectTransform u_ComImg_BalanceRectTransform { get; private set; }

		public UIStateBinder u_ComIconStates { get; private set; }

		protected sealed override void UIBind()
		{
			((item_HobbyBase)(this)).u_ComTxt_HobbyTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_HobbyTextTextMeshProUGUI")));
			((item_HobbyBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((item_HobbyBase)(this)).u_ComImg_UpRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_UpRectTransform")));
			((item_HobbyBase)(this)).u_ComImg_DownRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_DownRectTransform")));
			((item_HobbyBase)(this)).u_ComImg_BalanceRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_BalanceRectTransform")));
			((item_HobbyBase)(this)).u_ComIconStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIconStates")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
