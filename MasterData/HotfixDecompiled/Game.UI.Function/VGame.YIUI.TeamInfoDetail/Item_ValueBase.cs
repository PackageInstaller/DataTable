namespace VGame.YIUI.TeamInfoDetail
{
	public abstract class Item_ValueBase : BaseComponent
	{
		public const string PkgName = "TeamInfoDetail";

		public const string ResName = "Item_Value";

		public const string ResLoadPath = "VGameUI/TeamInfoDetail/Prefabs/Item/Item_Value.prefab";

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ValueBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Item_ValueBase)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
