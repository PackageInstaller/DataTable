namespace VGame.YIUI.Common
{
	public abstract class Show_StarBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Show_Star";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Show_Star.prefab";

		public UIStateBinder u_ComRarity { get; private set; }

		public UIStateBinder u_ComStarCount { get; private set; }

		public UIStateBinder u_ComMaxStarLv { get; private set; }

		protected sealed override void UIBind()
		{
			((Show_StarBase)(this)).u_ComRarity = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComRarity")));
			((Show_StarBase)(this)).u_ComStarCount = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComStarCount")));
			((Show_StarBase)(this)).u_ComMaxStarLv = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComMaxStarLv")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
