namespace VGame.YIUI.Phone
{
	public abstract class FriendHeadIconBase : BaseComponent
	{
		public const string PkgName = "Phone";

		public const string ResName = "FriendHeadIcon";

		public const string ResLoadPath = "VGameUI/Phone/Prefabs/FriendHeadIcon.prefab";

		public RectTransform u_ComHeadBgRectTransform { get; private set; }

		public RectTransform u_ComImageHeadIconGroupBgRectTransform { get; private set; }

		public RawImage u_ComImgHeadRawImage { get; private set; }

		protected sealed override void UIBind()
		{
			((FriendHeadIconBase)(this)).u_ComHeadBgRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComHeadBgRectTransform")));
			((FriendHeadIconBase)(this)).u_ComImageHeadIconGroupBgRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImageHeadIconGroupBgRectTransform")));
			((FriendHeadIconBase)(this)).u_ComImgHeadRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComImgHeadRawImage")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
