namespace VGame.YIUI.BattleGM
{
	public abstract class BattleGMBuffViewBase : BaseView
	{
		public const string PkgName = "BattleGM";

		public const string ResName = "BattleGMBuffView";

		public const string ResLoadPath = "VGameUI/BattleGM/Prefabs/BattleGMBuffView.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EViewWindowType ViewWindowType => (EViewWindowType)ExprUtility.Xor((-2097817526), (-2097817525));

		public override EViewStackOption StackOption => (EViewStackOption)ExprUtility.Multiply((-1691519837), (0));

		public UIButton u_ComButtonCloseButton { get; private set; }

		public TMP_Dropdown u_ComTeamDropdownTMP_Dropdown { get; private set; }

		public TMP_Dropdown u_ComPlayerDropdownTMP_Dropdown { get; private set; }

		public UIButton u_ComConfirmButtonUIButton { get; private set; }

		public TextMeshProUGUI u_ComConfirmTextTextMeshProUGUI { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComLoopScrollVerticalLoopVerticalScrollRect { get; private set; }

		public TMP_Dropdown u_ComBuffDropdownTMP_Dropdown { get; private set; }

		protected sealed override void UIBind()
		{
			((BattleGMBuffViewBase)(this)).u_ComButtonCloseButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComButtonCloseButton")));
			((BattleGMBuffViewBase)(this)).u_ComTeamDropdownTMP_Dropdown = (TMP_Dropdown)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_Dropdown>((string)("u_ComTeamDropdownTMP_Dropdown")));
			((BattleGMBuffViewBase)(this)).u_ComPlayerDropdownTMP_Dropdown = (TMP_Dropdown)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_Dropdown>((string)("u_ComPlayerDropdownTMP_Dropdown")));
			((BattleGMBuffViewBase)(this)).u_ComConfirmButtonUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComConfirmButtonUIButton")));
			((BattleGMBuffViewBase)(this)).u_ComConfirmTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComConfirmTextTextMeshProUGUI")));
			((BattleGMBuffViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComLoopScrollVerticalLoopVerticalScrollRect")));
			((BattleGMBuffViewBase)(this)).u_ComBuffDropdownTMP_Dropdown = (TMP_Dropdown)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TMP_Dropdown>((string)("u_ComBuffDropdownTMP_Dropdown")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
