namespace VGame.YIUI.Phone
{
	public abstract class FriendHeadIconItemBase : BaseComponent
	{
		public const string PkgName = "Phone";

		public const string ResName = "FriendHeadIconItem";

		public const string ResLoadPath = "VGameUI/Phone/Prefabs/DependentRes/Item/FriendHeadIconItem.prefab";

		public RawImage u_ComFriendHeadIconItemRawImage { get; private set; }

		protected sealed override void UIBind()
		{
			((FriendHeadIconItemBase)(this)).u_ComFriendHeadIconItemRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComFriendHeadIconItemRawImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
