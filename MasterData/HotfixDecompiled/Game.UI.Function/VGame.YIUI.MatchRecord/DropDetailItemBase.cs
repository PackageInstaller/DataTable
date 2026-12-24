namespace VGame.YIUI.MatchRecord
{
	public abstract class DropDetailItemBase : BaseComponent
	{
		public const string PkgName = "MatchRecord";

		public const string ResName = "DropDetailItem";

		public const string ResLoadPath = "VGameUI/MatchRecord/Prefabs/DependentRes/DropDetailItem.prefab";

		public TextMeshProUGUI u_ComTxt_DataTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((DropDetailItemBase)(this)).u_ComTxt_DataTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_DataTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
