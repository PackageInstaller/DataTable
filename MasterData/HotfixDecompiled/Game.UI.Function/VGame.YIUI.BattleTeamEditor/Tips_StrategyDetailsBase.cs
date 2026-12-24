namespace VGame.YIUI.BattleTeamEditor
{
	public abstract class Tips_StrategyDetailsBase : BaseComponent
	{
		public enum EFlip
		{
			Blue,
			Red
		}

		public const string PkgName = "BattleTeamEditor";

		public const string ResName = "Tips_StrategyDetails";

		public const string ResLoadPath = "VGameUI/BattleTeamEditor/Prefabs/Tips_StrategyDetails.prefab";

		public Animator u_ComTips_StrategyDetailsAnimator { get; private set; }

		public UIStateBinder u_ComTips_StrategyDetailsUIStateBinder { get; private set; }

		public TextMeshProUGUI u_ComTxt_SubTitleTextMeshProUGUI { get; private set; }

		public DragItemSlot u_ComSlot1DragItemSlot { get; private set; }

		public DragItemSlot u_ComSlot2DragItemSlot { get; private set; }

		public DragItemSlot u_ComSlot3DragItemSlot { get; private set; }

		public DragItemSlot u_ComSlot4DragItemSlot { get; private set; }

		public RectTransform u_ComImg_LineRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((Tips_StrategyDetailsBase)(this)).u_ComTips_StrategyDetailsAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComTips_StrategyDetailsAnimator")));
			((Tips_StrategyDetailsBase)(this)).u_ComTips_StrategyDetailsUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTips_StrategyDetailsUIStateBinder")));
			((Tips_StrategyDetailsBase)(this)).u_ComTxt_SubTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SubTitleTextMeshProUGUI")));
			((Tips_StrategyDetailsBase)(this)).u_ComSlot1DragItemSlot = (DragItemSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<DragItemSlot>((string)("u_ComSlot1DragItemSlot")));
			((Tips_StrategyDetailsBase)(this)).u_ComSlot2DragItemSlot = (DragItemSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<DragItemSlot>((string)("u_ComSlot2DragItemSlot")));
			((Tips_StrategyDetailsBase)(this)).u_ComSlot3DragItemSlot = (DragItemSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<DragItemSlot>((string)("u_ComSlot3DragItemSlot")));
			((Tips_StrategyDetailsBase)(this)).u_ComSlot4DragItemSlot = (DragItemSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<DragItemSlot>((string)("u_ComSlot4DragItemSlot")));
			((Tips_StrategyDetailsBase)(this)).u_ComImg_LineRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_LineRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateFlip(EFlip stateEnum)
		{
			((UIStateBinder)(((Tips_StrategyDetailsBase)(this)).u_ComTips_StrategyDetailsUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
