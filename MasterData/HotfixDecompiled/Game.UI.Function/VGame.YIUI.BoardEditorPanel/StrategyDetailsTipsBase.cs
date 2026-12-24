namespace VGame.YIUI.BoardEditorPanel
{
	public abstract class StrategyDetailsTipsBase : BaseComponent
	{
		public const string PkgName = "BoardEditorPanel";

		public const string ResName = "StrategyDetailsTips";

		public const string ResLoadPath = "VGameUI/BoardEditorPanel/Prefabs/StrategyDetailsTips.prefab";

		public DragItemSlot u_ComSlot1DragItemSlot { get; private set; }

		public DragItemSlot u_ComSlot2DragItemSlot { get; private set; }

		public DragItemSlot u_ComSlot3DragItemSlot { get; private set; }

		public DragItemSlot u_ComSlot4DragItemSlot { get; private set; }

		public RectTransform u_ComImg_LineRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_SubTitleTextMeshProUGUI { get; private set; }

		public Animator u_ComStrategyDetailsTipsAnimator { get; private set; }

		public RectTransform u_ComIdxRootRectTransform { get; private set; }

		public RectTransform u_ComMemberSlotRectTransform { get; private set; }

		public Btn_Battle_CommonBig u_UIBtn_Sequence { get; private set; }

		protected sealed override void UIBind()
		{
			((StrategyDetailsTipsBase)(this)).u_ComSlot1DragItemSlot = (DragItemSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<DragItemSlot>((string)("u_ComSlot1DragItemSlot")));
			((StrategyDetailsTipsBase)(this)).u_ComSlot2DragItemSlot = (DragItemSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<DragItemSlot>((string)("u_ComSlot2DragItemSlot")));
			((StrategyDetailsTipsBase)(this)).u_ComSlot3DragItemSlot = (DragItemSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<DragItemSlot>((string)("u_ComSlot3DragItemSlot")));
			((StrategyDetailsTipsBase)(this)).u_ComSlot4DragItemSlot = (DragItemSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<DragItemSlot>((string)("u_ComSlot4DragItemSlot")));
			((StrategyDetailsTipsBase)(this)).u_ComImg_LineRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_LineRectTransform")));
			((StrategyDetailsTipsBase)(this)).u_ComTxt_SubTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SubTitleTextMeshProUGUI")));
			((StrategyDetailsTipsBase)(this)).u_ComStrategyDetailsTipsAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComStrategyDetailsTipsAnimator")));
			((StrategyDetailsTipsBase)(this)).u_ComIdxRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIdxRootRectTransform")));
			((StrategyDetailsTipsBase)(this)).u_ComMemberSlotRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMemberSlotRectTransform")));
			((StrategyDetailsTipsBase)(this)).u_UIBtn_Sequence = (Btn_Battle_CommonBig)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Battle_CommonBig>((string)("Btn_Sequence")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
