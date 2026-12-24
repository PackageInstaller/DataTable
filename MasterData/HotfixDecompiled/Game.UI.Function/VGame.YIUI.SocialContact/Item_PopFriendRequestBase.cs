namespace VGame.YIUI.SocialContact
{
	public abstract class Item_PopFriendRequestBase : BaseComponent
	{
		public const string PkgName = "SocialContact";

		public const string ResName = "Item_PopFriendRequest";

		public const string ResLoadPath = "VGameUI/SocialContact/Prefabs/DependentRes/Item/Item_PopFriendRequest.prefab";

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComU_RequestFriendlist { get; private set; }

		public RectTransform u_ComLoopScrollObj { get; private set; }

		public RectTransform u_ComEmptyObj { get; private set; }

		public FriendListItem u_UIFriendListItem { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_PopFriendRequestBase)(this)).u_ComU_RequestFriendlist = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComU_RequestFriendlist")));
			((Item_PopFriendRequestBase)(this)).u_ComLoopScrollObj = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLoopScrollObj")));
			((Item_PopFriendRequestBase)(this)).u_ComEmptyObj = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEmptyObj")));
			((Item_PopFriendRequestBase)(this)).u_UIFriendListItem = (FriendListItem)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<FriendListItem>((string)("FriendListItem")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
