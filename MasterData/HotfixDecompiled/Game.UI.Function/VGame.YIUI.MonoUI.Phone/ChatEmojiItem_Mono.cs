namespace VGame.YIUI.MonoUI.Phone
{
	public class ChatEmojiItem_Mono : VGameMonoUIBase, IChatItem
	{
		public const string ResPath = "VGameUI/Phone_New/Prefabs/DependentRes/Item/ChatEmojiItem_Mono.prefab";

		public const string PkgName = "Phone";

		public const string ResName = "ChatEmojiItem";

		public TextMeshProUGUI u_ComTxtNameTextMeshProUGUI;

		public RawImage u_ComImgHeadRawImage;

		public UISpineController u_ComUISpineControllerUISpineController;

		private float scale = -1446002369;

		public ChatItemData ChatItemData { get; set; }

		public override void GetDependentRes(List<string> lstRes)
		{
		}

		protected override void Initialize()
		{
		}

		public void OnRelease()
		{
		}

		public void SetData()
		{
						goto __obf_state_1156_default;
			__obf_state_1156_1:
				if (((ChatEmojiItem_Mono)(this)).ChatItemData.EmojiId == 0)
				{
					return;
				}
				goto __obf_state_1156_0;
			__obf_state_1156_default:
				if (((ChatEmojiItem_Mono)(this)).ChatItemData == null)
				{
					return;
				}
				goto __obf_state_1156_1;
			__obf_state_1156_0:
				{
					Emoji emoji = ((TbEmoji)(((Tables)(CfgManager.tables)).TbEmoji)).Get((((ChatEmojiItem_Mono)(this)).ChatItemData.EmojiId));
					float num2 = scale * ((RectTransform)(((GameObject)(((UnityEngine.Component)(u_ComUISpineControllerUISpineController)).gameObject)).GetComponent<RectTransform>())).sizeDelta.x / -1148162845;
					((UISpineController)(u_ComUISpineControllerUISpineController)).Play((SpineType)(ExprUtility.Multiply((-1691519837), (0))), (string)(((Emoji)(emoji)).Atlas), (string)(((Emoji)(emoji)).AnimName), (((byte)(1))) != 0, (num2), (num2), (0));
					PhoneHelper.SetAvatar((RawImage)(u_ComImgHeadRawImage), (DirectoryFriend)(((ChatEmojiItem_Mono)(this)).ChatItemData.directory), (string)("ChatEmojiItem_Mono"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					PhoneHelper.SetFriendName((TextMeshProUGUI)(u_ComTxtNameTextMeshProUGUI), (DirectoryFriend)(((ChatEmojiItem_Mono)(this)).ChatItemData.directory));
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((VGameMonoUIBase)(this)).OwnerRectTransform));
					return;
				}


		}

		public float GetSize()
		{
			return ((RectTransform)(((VGameMonoUIBase)(this)).OwnerRectTransform)).sizeDelta.y;
		}

		public void UpdateSize(float height)
		{
		}

		public void SetIdx(int idx)
		{
		}
	}
}
