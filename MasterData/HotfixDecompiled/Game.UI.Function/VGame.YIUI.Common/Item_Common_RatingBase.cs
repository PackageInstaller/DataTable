namespace VGame.YIUI.Common
{
	public abstract class Item_Common_RatingBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_Common_Rating";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_Common_Rating.prefab";

		public ProceduralImage u_ComBg_RatingProceduralImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_RatingTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Common_RatingBase)(this)).u_ComBg_RatingProceduralImage = (ProceduralImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ProceduralImage>((string)("u_ComBg_RatingProceduralImage")));
			((Item_Common_RatingBase)(this)).u_ComTxt_RatingTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RatingTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
