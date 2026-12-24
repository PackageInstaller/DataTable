namespace VGame.YIUI.MatchRecord
{
	public abstract class TeamIconItemBase : BaseComponent
	{
		public const string PkgName = "MatchRecord";

		public const string ResName = "TeamIconItem";

		public const string ResLoadPath = "VGameUI/MatchRecord/Prefabs/DependentRes/TeamIconItem.prefab";

		public Image u_ComIcon_DetaiImage { get; private set; }

		public UIButton u_ComIcon_DetaiUIButton { get; private set; }

		protected sealed override void UIBind()
		{
			((TeamIconItemBase)(this)).u_ComIcon_DetaiImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIcon_DetaiImage")));
			((TeamIconItemBase)(this)).u_ComIcon_DetaiUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComIcon_DetaiUIButton")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
