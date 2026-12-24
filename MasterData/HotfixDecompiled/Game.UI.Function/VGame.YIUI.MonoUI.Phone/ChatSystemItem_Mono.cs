namespace VGame.YIUI.MonoUI.Phone
{
	public class ChatSystemItem_Mono : VGameMonoUIBase, IChatItem
	{
		public const string ResPath = "VGameUI/Phone_New/Prefabs/DependentRes/Item/ChatSystemItem_Mono.prefab";

		public const string PkgName = "Phone";

		public const string ResName = "ChatSystemItem";

		public TextMeshProUGUI u_ComSystemTextTextMeshProUGUI;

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
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((((ChatSystemItem_Mono)(this)).ChatItemData == null) ? 0 : 2);
					break;
				case 0:
					((TMP_Text)(u_ComSystemTextTextMeshProUGUI)).text = (string)("空");
					return;
				case 2:
					((TMP_Text)(u_ComSystemTextTextMeshProUGUI)).text = (string)(EscapeCharUtil.ToEscape((string)((string)(PhoneTxt)(((ChatSystemItem_Mono)(this)).ChatItemData.PhoneMsg))));
					return;
				}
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
