namespace VGame.YIUI.Common
{
	public abstract class item_AwardBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "item_Award";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/item_Award.prefab";

		public Image u_ComBgImage { get; private set; }

		public TextMeshProUGUI u_ComNameTextMeshProUGUI { get; private set; }

		public Image u_ComIconImage { get; private set; }

		protected sealed override void UIBind()
		{
			((item_AwardBase)(this)).u_ComBgImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBgImage")));
			((item_AwardBase)(this)).u_ComNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComNameTextMeshProUGUI")));
			((item_AwardBase)(this)).u_ComIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIconImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
