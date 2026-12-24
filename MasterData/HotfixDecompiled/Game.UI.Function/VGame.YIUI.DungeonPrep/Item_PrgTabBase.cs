namespace VGame.YIUI.DungeonPrep
{
	public abstract class Item_PrgTabBase : BaseComponent
	{
		public enum ETabSeq
		{
			Team,
			Record,
			Space,
			Grade,
			Protocol
		}

		public enum ETabStates
		{
			Warning,
			Lock,
			Compelete,
			InCompelete
		}

		public const string PkgName = "DungeonPrep";

		public const string ResName = "Item_PrgTab";

		public const string ResLoadPath = "VGameUI/DungeonPrep/Prefabs/DependentRes/Item_PrgTab.prefab";

		public UIStateBinder u_ComTabSeq { get; private set; }

		public UIStateBinder u_ComTabStates { get; private set; }

		public YIUIButton u_ComNodeYIUIButton { get; private set; }

		public Animator u_ComNodeAnimator { get; private set; }

		public RectTransform u_ComSubInfoRectTransform { get; private set; }

		public RectTransform u_ComRatingRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ValueTextMeshProUGUI { get; private set; }

		public RectTransform u_ComRaidLevelRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_LevelTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_PrgTabBase)(this)).u_ComTabSeq = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTabSeq")));
			((Item_PrgTabBase)(this)).u_ComTabStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTabStates")));
			((Item_PrgTabBase)(this)).u_ComNodeYIUIButton = (YIUIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIButton>((string)("u_ComNodeYIUIButton")));
			((Item_PrgTabBase)(this)).u_ComNodeAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComNodeAnimator")));
			((Item_PrgTabBase)(this)).u_ComSubInfoRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSubInfoRectTransform")));
			((Item_PrgTabBase)(this)).u_ComRatingRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRatingRectTransform")));
			((Item_PrgTabBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Item_PrgTabBase)(this)).u_ComTxt_ValueTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ValueTextMeshProUGUI")));
			((Item_PrgTabBase)(this)).u_ComRaidLevelRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRaidLevelRectTransform")));
			((Item_PrgTabBase)(this)).u_ComTxt_LevelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LevelTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateTabSeq(ETabSeq stateEnum)
		{
			((UIStateBinder)(((Item_PrgTabBase)(this)).u_ComTabSeq)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateTabStates(ETabStates stateEnum)
		{
			((UIStateBinder)(((Item_PrgTabBase)(this)).u_ComTabStates)).ApplyState(((int)stateEnum));
		}
	}
}
