namespace VGame.YIUI.DungeonPrep
{
	public abstract class Item_Dungeon_DifficultyBase : BaseComponent
	{
		public enum ERaidStates
		{
			Normal,
			Lock
		}

		public const string PkgName = "DungeonPrep";

		public const string ResName = "Item_Dungeon_Difficulty";

		public const string ResLoadPath = "VGameUI/DungeonPrep/Prefabs/DependentRes/Item_Dungeon_Difficulty.prefab";

		public UIStateBinder u_ComItem_Dungeon_DifficultyUIStateBinder { get; private set; }

		public UIAnimationAdapter u_ComItem_Dungeon_DifficultyUIAnimationAdapter { get; private set; }

		public UIButton u_ComClickNodeUIButton { get; private set; }

		public Animator u_ComClickNodeAnimator { get; private set; }

		public RectTransform u_ComSelectRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_LevelTextMeshProUGUI_Selected { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI_Selected { get; private set; }

		public TextMeshProUGUI u_ComTxt_RewardTextMeshProUGUI_Selected { get; private set; }

		public TextMeshProUGUI u_ComTxt_RatingTextMeshProUGUI_Selected { get; private set; }

		public TextMeshProUGUI u_ComTxt_RatingTextMeshProUGUI_Selected_Lock { get; private set; }

		public UIButton u_ComBtn_TipsUIButton { get; private set; }

		public RectTransform u_ComImg_MaskRectTransform_1 { get; private set; }

		public RectTransform u_ComNormalRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_Level_NormalTextMeshProUGUI_Normal { get; private set; }

		public TextMeshProUGUI u_ComTxt_Level_LockTextMeshProUGUI_Normal_Lock { get; private set; }

		public TextMeshProUGUI u_ComTxt_RatingTextMeshProUGUI_Normal { get; private set; }

		public TextMeshProUGUI u_ComTxt_RatingTextMeshProUGUI_Normal_Lock { get; private set; }

		public RectTransform u_ComImg_MaskRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Dungeon_DifficultyBase)(this)).u_ComItem_Dungeon_DifficultyUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_Dungeon_DifficultyUIStateBinder")));
			((Item_Dungeon_DifficultyBase)(this)).u_ComItem_Dungeon_DifficultyUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_Dungeon_DifficultyUIAnimationAdapter")));
			((Item_Dungeon_DifficultyBase)(this)).u_ComClickNodeUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickNodeUIButton")));
			((Item_Dungeon_DifficultyBase)(this)).u_ComClickNodeAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComClickNodeAnimator")));
			((Item_Dungeon_DifficultyBase)(this)).u_ComSelectRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSelectRectTransform")));
			((Item_Dungeon_DifficultyBase)(this)).u_ComTxt_LevelTextMeshProUGUI_Selected = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LevelTextMeshProUGUI_Selected")));
			((Item_Dungeon_DifficultyBase)(this)).u_ComTxt_ContentTextMeshProUGUI_Selected = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI_Selected")));
			((Item_Dungeon_DifficultyBase)(this)).u_ComTxt_RewardTextMeshProUGUI_Selected = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RewardTextMeshProUGUI_Selected")));
			((Item_Dungeon_DifficultyBase)(this)).u_ComTxt_RatingTextMeshProUGUI_Selected = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RatingTextMeshProUGUI_Selected")));
			((Item_Dungeon_DifficultyBase)(this)).u_ComTxt_RatingTextMeshProUGUI_Selected_Lock = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RatingTextMeshProUGUI_Selected_Lock")));
			((Item_Dungeon_DifficultyBase)(this)).u_ComBtn_TipsUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_TipsUIButton")));
			((Item_Dungeon_DifficultyBase)(this)).u_ComImg_MaskRectTransform_1 = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_MaskRectTransform_1")));
			((Item_Dungeon_DifficultyBase)(this)).u_ComNormalRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNormalRectTransform")));
			((Item_Dungeon_DifficultyBase)(this)).u_ComTxt_Level_NormalTextMeshProUGUI_Normal = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Level_NormalTextMeshProUGUI_Normal")));
			((Item_Dungeon_DifficultyBase)(this)).u_ComTxt_Level_LockTextMeshProUGUI_Normal_Lock = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Level_LockTextMeshProUGUI_Normal_Lock")));
			((Item_Dungeon_DifficultyBase)(this)).u_ComTxt_RatingTextMeshProUGUI_Normal = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RatingTextMeshProUGUI_Normal")));
			((Item_Dungeon_DifficultyBase)(this)).u_ComTxt_RatingTextMeshProUGUI_Normal_Lock = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_RatingTextMeshProUGUI_Normal_Lock")));
			((Item_Dungeon_DifficultyBase)(this)).u_ComImg_MaskRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_MaskRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateRaidStates(ERaidStates stateEnum)
		{
			((UIStateBinder)(((Item_Dungeon_DifficultyBase)(this)).u_ComItem_Dungeon_DifficultyUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
