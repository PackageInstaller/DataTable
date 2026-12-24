namespace VGame.YIUI.MonoUI.Phone
{
	public class ChatWithdrawItem_Mono : VGameMonoUIBase, IChatItem
	{
		public const string ResPath = "VGameUI/Phone_New/Prefabs/DependentRes/Item/ChatWithdrawItem_Mono.prefab";

		public const string PkgName = "Phone";

		public const string ResName = "ChatWithdrawItem";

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
					if (((ChatWithdrawItem_Mono)(this)).ChatItemData == null)
					{
						return;
					}
					break;
				case 0:
					((TMP_Text)(u_ComSystemTextTextMeshProUGUI)).text = (string)(EscapeCharUtil.ToEscape((string)((string)(PhoneTxt)(((ChatWithdrawItem_Mono)(this)).ChatItemData.PhoneMsg))));
					return;
				}
				num = 0;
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
