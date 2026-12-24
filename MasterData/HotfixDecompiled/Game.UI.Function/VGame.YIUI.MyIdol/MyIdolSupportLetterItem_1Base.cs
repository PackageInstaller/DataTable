namespace VGame.YIUI.MyIdol
{
	public abstract class MyIdolSupportLetterItem_1Base : BaseComponent
	{
		public enum EQuantityStatistics
		{
			First,
			Second,
			Third
		}

		public const string PkgName = "MyIdol";

		public const string ResName = "MyIdolSupportLetterItem_1";

		public const string ResLoadPath = "VGameUI/MyIdol/Prefabs/Items/MyIdolSupportLetterItem_1.prefab";

		public UIStateBinder u_ComMyIdolSupportLetterItem_1UIStateBinder { get; private set; }

		public TextMeshProUGUI u_ComTopTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComNameTexTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComNumTexTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((MyIdolSupportLetterItem_1Base)(this)).u_ComMyIdolSupportLetterItem_1UIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComMyIdolSupportLetterItem_1UIStateBinder")));
			((MyIdolSupportLetterItem_1Base)(this)).u_ComTopTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTopTextMeshProUGUI")));
			((MyIdolSupportLetterItem_1Base)(this)).u_ComNameTexTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComNameTexTextMeshProUGUI")));
			((MyIdolSupportLetterItem_1Base)(this)).u_ComNumTexTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComNumTexTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateQuantityStatistics(EQuantityStatistics stateEnum)
		{
			((UIStateBinder)(((MyIdolSupportLetterItem_1Base)(this)).u_ComMyIdolSupportLetterItem_1UIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
