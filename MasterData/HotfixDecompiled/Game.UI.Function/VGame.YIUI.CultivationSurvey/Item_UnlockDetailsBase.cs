namespace VGame.YIUI.CultivationSurvey
{
	public abstract class Item_UnlockDetailsBase : BaseComponent
	{
		public const string PkgName = "CultivationSurvey";

		public const string ResName = "Item_UnlockDetails";

		public const string ResLoadPath = "VGameUI/CultivationSurvey/Prefabs/DependentRes/Item_UnlockDetails.prefab";

		public TextMeshProUGUI u_ComDetails_textTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComItemStates { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_UnlockDetailsBase)(this)).u_ComDetails_textTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComDetails_textTextMeshProUGUI")));
			((Item_UnlockDetailsBase)(this)).u_ComItemStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItemStates")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
