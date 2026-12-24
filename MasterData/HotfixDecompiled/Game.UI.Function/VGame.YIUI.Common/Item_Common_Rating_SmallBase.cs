namespace VGame.YIUI.Common
{
	public abstract class Item_Common_Rating_SmallBase : BaseComponent
	{
		public enum ERating
		{
			Gray,
			Green,
			Blue,
			Pirple,
			Yellow
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_Common_Rating_Small";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_Common_Rating_Small.prefab";

		public UIStateBinder u_ComItem_Common_Rating_SmallUIStateBinder { get; private set; }

		public ProceduralImage u_ComBg_RatingProceduralImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_RatingTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Common_Rating_SmallBase)(this)).u_ComItem_Common_Rating_SmallUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_Common_Rating_SmallUIStateBinder")));
			((Item_Common_Rating_SmallBase)(this)).u_ComBg_RatingProceduralImage = (ProceduralImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ProceduralImage>((string)("u_ComBg_RatingProceduralImage")));
			((Item_Common_Rating_SmallBase)(this)).u_ComTxt_RatingTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RatingTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateRating(ERating stateEnum)
		{
			((UIStateBinder)(((Item_Common_Rating_SmallBase)(this)).u_ComItem_Common_Rating_SmallUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
