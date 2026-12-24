namespace VGame.YIUI.Common
{
	public abstract class HeadItemBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "HeadItem";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/HeadItem.prefab";

		public Image u_ComIcon_HostImage { get; private set; }

		protected sealed override void UIBind()
		{
			((HeadItemBase)(this)).u_ComIcon_HostImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIcon_HostImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
