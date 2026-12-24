namespace VGame.YIUI.Common
{
	public abstract class HeadSmallItemBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "HeadSmallItem";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/HeadSmallItem.prefab";

		public Image u_ComIcon_HostImage { get; private set; }

		protected sealed override void UIBind()
		{
			((HeadSmallItemBase)(this)).u_ComIcon_HostImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIcon_HostImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
