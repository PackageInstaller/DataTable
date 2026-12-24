namespace VGame.YIUI.SocialContact
{
	public abstract class Item_ChatBubbleBase : BaseComponent
	{
		public const string PkgName = "SocialContact";

		public const string ResName = "Item_ChatBubble";

		public const string ResLoadPath = "VGameUI/SocialContact/Prefabs/DependentRes/Item/Item_ChatBubble.prefab";

		public UIStateBinder u_ComU_ChatBubbleUIStateBinder { get; private set; }

		public TextMeshProUGUI u_ComU_FriendChatItemMsg { get; private set; }

		public TextMeshProUGUI u_ComU_FriendChatItemMsg_TimeYear { get; private set; }

		public TextMeshProUGUI u_ComU_FriendChatItemMsg_TimeHour { get; private set; }

		public TextMeshProUGUI u_ComU_SelfChatItemMsg { get; private set; }

		public TextMeshProUGUI u_ComU_SelfChatItemMsg_TimeHour { get; private set; }

		public TextMeshProUGUI u_ComU_SelfChatItemMsg_TimeYear { get; private set; }

		public UIStateBinder u_ComColoe { get; private set; }

		public UIStateBinder u_ComColoe_1 { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ChatBubbleBase)(this)).u_ComU_ChatBubbleUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComU_ChatBubbleUIStateBinder")));
			((Item_ChatBubbleBase)(this)).u_ComU_FriendChatItemMsg = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComU_FriendChatItemMsg")));
			((Item_ChatBubbleBase)(this)).u_ComU_FriendChatItemMsg_TimeYear = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComU_FriendChatItemMsg_TimeYear")));
			((Item_ChatBubbleBase)(this)).u_ComU_FriendChatItemMsg_TimeHour = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComU_FriendChatItemMsg_TimeHour")));
			((Item_ChatBubbleBase)(this)).u_ComU_SelfChatItemMsg = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComU_SelfChatItemMsg")));
			((Item_ChatBubbleBase)(this)).u_ComU_SelfChatItemMsg_TimeHour = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComU_SelfChatItemMsg_TimeHour")));
			((Item_ChatBubbleBase)(this)).u_ComU_SelfChatItemMsg_TimeYear = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComU_SelfChatItemMsg_TimeYear")));
			((Item_ChatBubbleBase)(this)).u_ComColoe = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComColoe")));
			((Item_ChatBubbleBase)(this)).u_ComColoe_1 = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComColoe_1")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
