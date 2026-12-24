namespace VGame.YIUI.Common
{
	public abstract class DescriptionItemBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "DescriptionItem";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/DescriptionItem.prefab";

		public TextMeshProUGUI u_ComTxt_LabelTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((DescriptionItemBase)(this)).u_ComTxt_LabelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LabelTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
