namespace VGame.YIUI.Common
{
	public abstract class Item_Battle_RatingBase : BaseComponent
	{
		public enum ERating
		{
			Grey,
			Green,
			Blue,
			Purple,
			Yellow
		}

		public enum ESymmetry
		{
			Right,
			Left
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_Battle_Rating";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Battle/Item_Battle_Rating.prefab";

		public UIStateBinder u_ComItem_Battle_RatingUIStateBinder { get; private set; }

		public UIAnimationAdapter u_ComItem_Battle_RatingUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComSymmetry { get; private set; }

		public Image u_ComBgImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_LevelTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Battle_RatingBase)(this)).u_ComItem_Battle_RatingUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_Battle_RatingUIStateBinder")));
			((Item_Battle_RatingBase)(this)).u_ComItem_Battle_RatingUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_Battle_RatingUIAnimationAdapter")));
			((Item_Battle_RatingBase)(this)).u_ComSymmetry = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSymmetry")));
			((Item_Battle_RatingBase)(this)).u_ComBgImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBgImage")));
			((Item_Battle_RatingBase)(this)).u_ComTxt_LevelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LevelTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateRating(ERating stateEnum)
		{
			((UIStateBinder)(((Item_Battle_RatingBase)(this)).u_ComItem_Battle_RatingUIStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateSymmetry(ESymmetry stateEnum)
		{
			((UIStateBinder)(((Item_Battle_RatingBase)(this)).u_ComSymmetry)).ApplyState(((int)stateEnum));
		}
	}
}
