namespace VGame.YIUI.MyIdol
{
	public abstract class MyIdolSupportLetterItemBase : BaseComponent
	{
		public enum EQuantityStatistics
		{
			First,
			Second,
			Third,
			Other
		}

		public const string PkgName = "MyIdol";

		public const string ResName = "MyIdolSupportLetterItem";

		public const string ResLoadPath = "VGameUI/MyIdol/Prefabs/Items/MyIdolSupportLetterItem.prefab";

		public UIStateBinder u_ComQuantityStatistics { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTopText { get; private set; }

		public TextMeshProUGUI u_ComNameTex { get; private set; }

		public TextMeshProUGUI u_ComNumTex { get; private set; }

		protected sealed override void UIBind()
		{
			((MyIdolSupportLetterItemBase)(this)).u_ComQuantityStatistics = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComQuantityStatistics")));
			((MyIdolSupportLetterItemBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((MyIdolSupportLetterItemBase)(this)).u_ComTopText = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTopText")));
			((MyIdolSupportLetterItemBase)(this)).u_ComNameTex = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComNameTex")));
			((MyIdolSupportLetterItemBase)(this)).u_ComNumTex = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComNumTex")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateQuantityStatistics(EQuantityStatistics stateEnum)
		{
			((UIStateBinder)(((MyIdolSupportLetterItemBase)(this)).u_ComQuantityStatistics)).ApplyState(((int)stateEnum));
		}
	}
}
