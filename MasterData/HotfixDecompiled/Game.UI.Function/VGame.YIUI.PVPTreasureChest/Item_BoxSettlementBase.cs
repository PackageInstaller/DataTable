namespace VGame.YIUI.PVPTreasureChest
{
	public abstract class Item_BoxSettlementBase : BaseComponent
	{
		public enum ECurrent
		{
			Current,
			UnCurrent
		}

		public const string PkgName = "PVPTreasureChest";

		public const string ResName = "Item_BoxSettlement";

		public const string ResLoadPath = "VGameUI/PVPTreasureChest/Prefabs/DependentRes/Item_BoxSettlement.prefab";

		public UIStateBinder u_ComCurrent { get; private set; }

		public TextMeshProUGUI u_ComTxt_sessionTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_currentTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_boxlevelTextMeshProUGUI { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect u_ComLoopScrollHorizontalLoopHorizontalScrollRect { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_BoxSettlementBase)(this)).u_ComCurrent = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCurrent")));
			((Item_BoxSettlementBase)(this)).u_ComTxt_sessionTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_sessionTextMeshProUGUI")));
			((Item_BoxSettlementBase)(this)).u_ComTxt_currentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_currentTextMeshProUGUI")));
			((Item_BoxSettlementBase)(this)).u_ComTxt_boxlevelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_boxlevelTextMeshProUGUI")));
			((Item_BoxSettlementBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect>((string)("u_ComLoopScrollHorizontalLoopHorizontalScrollRect")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateCurrent(ECurrent stateEnum)
		{
			((UIStateBinder)(((Item_BoxSettlementBase)(this)).u_ComCurrent)).ApplyState(((int)stateEnum));
		}
	}
}
